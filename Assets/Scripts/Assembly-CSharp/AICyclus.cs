using System;
using UnityEngine;

public class AICyclus<T> where T : UnitController
{
	public interface IElementFactory
	{
		IElement CreateElement(T unitController);
	}

	public interface IElement
	{
		Func<T, float> DurationFunc { get; }

		Action<T, AICyclus<T>> Action { get; }

		Action<T, AICyclus<T>> OnEnter { get; }

		Action<T, AICyclus<T>> OnExit { get; }
	}

	public class Element : IElementFactory, IElement
	{
		public Func<T, float> DurationFunc { get; private set; }

		public Action<T, AICyclus<T>> Action { get; private set; }

		public Action<T, AICyclus<T>> OnEnter { get; private set; }

		public Action<T, AICyclus<T>> OnExit { get; private set; }

		public Element(float duration, Action<T, AICyclus<T>> action = null, Action<T, AICyclus<T>> onExit = null, Action<T, AICyclus<T>> onEnter = null)
			: this((Func<T, float>)((T u) => duration), action, onExit, onEnter)
		{
		}

		public Element(Func<T, float> durationFunc, Action<T, AICyclus<T>> action = null, Action<T, AICyclus<T>> onExit = null, Action<T, AICyclus<T>> onEnter = null)
		{
			DurationFunc = durationFunc;
			Action = action;
			OnExit = onExit;
			OnEnter = onEnter;
		}

		public IElement CreateElement(T unitController)
		{
			return this;
		}
	}

	public class ConditionalElementFactory : IElementFactory
	{
		private Predicate<T> condition;

		private IElementFactory factoryIfCondition;

		private IElementFactory factoryIfNotCondition;

		public ConditionalElementFactory(Predicate<T> condition, IElementFactory factoryIfCondition, IElementFactory factoryIfNotCondition)
		{
			this.condition = condition;
			this.factoryIfCondition = factoryIfCondition;
			this.factoryIfNotCondition = factoryIfNotCondition;
		}

		public IElement CreateElement(T unitController)
		{
			if (condition(unitController))
			{
				return factoryIfCondition.CreateElement(unitController);
			}
			return factoryIfNotCondition.CreateElement(unitController);
		}
	}

	private IElementFactory[] elementFactories;

	private float timePassed;

	private int currentElementIndex;

	private T unitController;

	private IElement currentElement;

	private bool doneStateEnter;

	private bool loops;

	public AICyclus(IElementFactory[] elementFactories, T unitController, bool loops = true)
	{
		this.elementFactories = elementFactories;
		this.unitController = unitController;
		this.loops = loops;
		Reset();
	}

	public void Reset()
	{
		timePassed = 0f;
		doneStateEnter = false;
		ChangeCurrentElement(0);
	}

	public bool IsDone()
	{
		return !loops && currentElementIndex >= elementFactories.Length;
	}

	private void GoToNextElement()
	{
		currentElementIndex++;
		if (currentElementIndex >= elementFactories.Length)
		{
			if (loops)
			{
				ChangeCurrentElement(0);
			}
		}
		else
		{
			ChangeCurrentElement(currentElementIndex);
		}
	}

	private void ChangeCurrentElement(int newIndex)
	{
		currentElementIndex = newIndex;
		currentElement = elementFactories[newIndex].CreateElement(unitController);
	}

	public void GoToFirstElement(Predicate<IElement> condition, bool doOnEnter)
	{
		int num = currentElementIndex;
		bool flag = true;
		while (flag || currentElementIndex != num)
		{
			IElement element2;
			if (currentElementIndex == num)
			{
				IElement element = currentElement;
				element2 = element;
			}
			else
			{
				element2 = elementFactories[num].CreateElement(unitController);
			}
			IElement obj = element2;
			if (condition(obj))
			{
				currentElementIndex = num;
				currentElement = obj;
				if (!flag)
				{
					timePassed = 0f;
					if (doOnEnter && currentElement.OnEnter != null)
					{
						currentElement.OnEnter(unitController, this);
					}
				}
				break;
			}
			flag = false;
			num++;
			if (num >= elementFactories.Length)
			{
				if (!loops)
				{
					break;
				}
				num = 0;
			}
		}
	}

	public void Update()
	{
		if (IsDone())
		{
			return;
		}
		timePassed += Time.deltaTime;
		if (!doneStateEnter)
		{
			doneStateEnter = true;
			if (currentElement.OnEnter != null)
			{
				currentElement.OnEnter(unitController, this);
			}
		}
		while (currentElement.DurationFunc(unitController) <= timePassed)
		{
			if (currentElement.OnExit != null)
			{
				currentElement.OnExit(unitController, this);
			}
			if (currentElement.DurationFunc(unitController) > 0f)
			{
				timePassed -= currentElement.DurationFunc(unitController);
			}
			GoToNextElement();
			if (IsDone())
			{
				return;
			}
			if (currentElement.OnEnter != null)
			{
				currentElement.OnEnter(unitController, this);
			}
		}
		if (currentElement.Action != null)
		{
			currentElement.Action(unitController, this);
		}
	}
}
