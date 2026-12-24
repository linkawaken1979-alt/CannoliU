using System;
using UnityEngine;

public class AIScientistController : AIController
{
	private enum State
	{
		WAITING_TO_COME_NEAR = 0,
		GOING_TO_NEXT_LOCATION = 1,
		TURNING = 2,
		USING_LEVER = 3,
		DONE = 4
	}

	private State state;

	private ScientistInfo.PlanTracker planTracker;

	private AICyclus<AIScientistController> turnCyclus;

	private AICyclus<AIScientistController> useLeverCyclus;

	private float nextQuote = float.PositiveInfinity;

	private static AICyclus<AIScientistController>.IElementFactory[] turnAroundElements;

	private static AICyclus<AIScientistController>.IElementFactory[] useLeverElements;

	public AIScientistController()
	{
		turnCyclus = new AICyclus<AIScientistController>(turnAroundElements, this, false);
		useLeverCyclus = new AICyclus<AIScientistController>(useLeverElements, this, false);
		ScientistInfo scientistInfo = UnityEngine.Object.FindObjectOfType<ScientistInfo>();
		planTracker = scientistInfo.GetPlanTracker();
	}

	static AIScientistController()
	{
		AICyclus<AIScientistController>.IElementFactory[] obj = new AICyclus<AIScientistController>.IElementFactory[2]
		{
			new AICyclus<AIScientistController>.Element(0.2f),
			null
		};
		Action<AIScientistController, AICyclus<AIScientistController>> onEnter = FlipUnit;
		obj[1] = new AICyclus<AIScientistController>.Element(0.8f, null, null, onEnter);
		turnAroundElements = obj;
		AICyclus<AIScientistController>.IElementFactory[] array = new AICyclus<AIScientistController>.IElementFactory[1];
		onEnter = Kick;
		array[0] = new AICyclus<AIScientistController>.Element(1.2f, null, null, onEnter);
		useLeverElements = array;
	}

	private static void FlipUnit(AIScientistController unitController, AICyclus<AIScientistController> cyclus)
	{
		unitController.WantToFlip = true;
	}

	private static void Kick(AIScientistController unitController, AICyclus<AIScientistController> cyclus)
	{
		unitController.WantToKick = true;
	}

	private float GetMostRightEnemyPosition()
	{
		float num = float.NegativeInfinity;
		if (base.DefaultTargetEnemies != null)
		{
			for (int i = 0; i < base.DefaultTargetEnemies.Count; i++)
			{
				Unit unit = base.DefaultTargetEnemies[i];
				if (unit != null && unit.IsAlive)
				{
					float x = unit.transform.position.x;
					if (num < x)
					{
						num = x;
					}
				}
			}
		}
		return num;
	}

	public override void Update()
	{
		if (state == State.WAITING_TO_COME_NEAR)
		{
			if (planTracker.HasLever())
			{
				if (planTracker.CanPushLever())
				{
					ChangeState(State.USING_LEVER);
				}
				return;
			}
			float mostRightEnemyPosition = GetMostRightEnemyPosition();
			float x = controlledUnit.transform.position.x;
			if (mostRightEnemyPosition + 7f >= x)
			{
				NextPlanItem();
			}
		}
		else if (state == State.GOING_TO_NEXT_LOCATION)
		{
			base.HorizontalMovement = 1f;
			float x2 = controlledUnit.transform.position.x;
			float x3 = planTracker.PositionToGoTo().x;
			nextQuote -= Time.deltaTime;
			if (nextQuote <= 0f)
			{
				nextQuote = float.PositiveInfinity;
				controlledUnit.SayRandomQuote();
			}
			if (x2 >= x3)
			{
				ChangeState(State.TURNING);
			}
		}
		else if (state == State.TURNING)
		{
			turnCyclus.Update();
			if (turnCyclus.IsDone())
			{
				ChangeState(State.WAITING_TO_COME_NEAR);
			}
		}
		else if (state == State.USING_LEVER)
		{
			useLeverCyclus.Update();
			if (useLeverCyclus.IsDone())
			{
				NextPlanItem();
			}
		}
	}

	private void NextPlanItem()
	{
		planTracker.NextPlan();
		if (planTracker.IsDone())
		{
			ChangeState(State.DONE);
		}
		else
		{
			ChangeState(State.GOING_TO_NEXT_LOCATION);
		}
	}

	private void ChangeState(State newState)
	{
		if (state == State.GOING_TO_NEXT_LOCATION)
		{
			base.HorizontalMovement = 0f;
		}
		switch (newState)
		{
		case State.TURNING:
			turnCyclus.Reset();
			break;
		case State.USING_LEVER:
			useLeverCyclus.Reset();
			break;
		case State.GOING_TO_NEXT_LOCATION:
			nextQuote = UnityEngine.Random.Range(0.3f, 0.4f);
			break;
		}
		state = newState;
	}
}
