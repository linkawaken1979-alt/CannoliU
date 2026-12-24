using System.Collections.Generic;
using UnityEngine;

public class HintShower
{
	private enum State
	{
		FADING_IN = 0,
		FADED_IN = 1,
		FADING_OUT = 2,
		FADED_OUT = 3
	}

	private class QueueItem
	{
		public HintType hintType;

		public bool fadeOutWhenShownLongEnough;

		public string controlledPrefix;

		public QueueItem(HintType hintType, string controlledPrefix)
		{
			this.hintType = hintType;
			this.controlledPrefix = controlledPrefix;
			fadeOutWhenShownLongEnough = false;
		}
	}

	private const float FADE_IN_SPEED = 5f;

	private const float FADE_OUT_SPEED = 5f;

	private HintType activeHintType;

	private float startTimeShowing;

	private bool fadeOutWhenShownLongEnough;

	private State state;

	private UILabel label;

	private UISprite sprite;

	private float fadeT;

	private List<QueueItem> queue = new List<QueueItem>();

	private UITranslatable translationUI;

	public HintShower(UILabel label, UISprite sprite)
	{
		this.label = label;
		label.alpha = 0f;
		label.spacingY = 1;
		this.sprite = sprite;
		sprite.alpha = 0f;
		state = State.FADED_OUT;
		translationUI = label.GetComponent<UITranslatable>();
	}

	public void Update()
	{
		switch (state)
		{
		case State.FADING_IN:
			fadeT = Mathf.Min(1f, fadeT + 5f * Time.deltaTime);
			UpdateFade();
			if (fadeT >= 1f)
			{
				ChangeState(State.FADED_IN);
			}
			break;
		case State.FADED_IN:
			if (fadeOutWhenShownLongEnough && Time.timeSinceLevelLoad >= startTimeShowing + activeHintType.MinShowTime)
			{
				ChangeState(State.FADING_OUT);
				Update();
			}
			break;
		case State.FADING_OUT:
			fadeT = Mathf.Max(0f, fadeT - 5f * Time.deltaTime);
			UpdateFade();
			if (fadeT <= 0f)
			{
				ChangeState(State.FADED_OUT);
				Update();
			}
			break;
		case State.FADED_OUT:
			if (queue.Count > 0)
			{
				QueueItem queueItem = queue[0];
				ChangeActiveHint(queueItem.hintType, queueItem.controlledPrefix);
				fadeOutWhenShownLongEnough = queueItem.fadeOutWhenShownLongEnough;
				queue.RemoveAt(0);
				ChangeState(State.FADING_IN);
				Update();
			}
			break;
		}
	}

	public void ShowHint(HintType hintType, string controlledPrefix, bool show)
	{
		if (show)
		{
			if (activeHintType == hintType)
			{
				fadeOutWhenShownLongEnough = false;
				if (state == State.FADING_OUT)
				{
					ChangeState(State.FADING_IN);
				}
				else if (state == State.FADED_OUT)
				{
					ChangeState(State.FADING_IN);
				}
			}
			else if (state == State.FADED_OUT)
			{
				ChangeActiveHint(hintType, controlledPrefix);
				ChangeState(State.FADING_IN);
			}
			else
			{
				QueueHint(hintType, controlledPrefix);
			}
		}
		else if (activeHintType == hintType)
		{
			fadeOutWhenShownLongEnough = true;
		}
		else
		{
			QueueItem queueItem = queue.Find((QueueItem i) => i.hintType == hintType);
			if (queueItem != null)
			{
				queueItem.fadeOutWhenShownLongEnough = true;
			}
		}
	}

	public void StopShowingHintInstantly()
	{
		fadeT = 0f;
		UpdateFade();
		queue.Clear();
		fadeOutWhenShownLongEnough = false;
		ChangeState(State.FADED_OUT);
	}

	private void QueueHint(HintType hintType, string controlledPrefix)
	{
		QueueItem queueItem = queue.Find((QueueItem i) => i.hintType == hintType);
		if (queueItem != null)
		{
			queueItem.fadeOutWhenShownLongEnough = false;
			queueItem.controlledPrefix = controlledPrefix;
		}
		else
		{
			queue.Add(new QueueItem(hintType, controlledPrefix));
		}
	}

	private void ChangeActiveHint(HintType hintType, string controlledPrefix)
	{
		activeHintType = hintType;
		startTimeShowing = Time.timeSinceLevelLoad;
		if (translationUI != null)
		{
			translationUI.modifyText = hintType.GetTextFunction(controlledPrefix);
			translationUI.ID = hintType.TextId;
			translationUI.UpdateText();
		}
	}

	private void UpdateFade()
	{
		float alpha = fadeT;
		if (label != null)
		{
			label.alpha = alpha;
		}
		if (sprite != null)
		{
			sprite.alpha = alpha;
		}
	}

	private void ChangeState(State newState)
	{
		if (newState == State.FADED_OUT)
		{
			activeHintType = null;
		}
		state = newState;
	}
}
