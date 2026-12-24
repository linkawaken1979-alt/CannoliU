using System.Collections;
using UnityEngine;

public class RepeatingAction : LevelAction, ITrigger
{
	public LevelAction levelAction;

	public int defaultTimesRepeated = 2;

	public float delayBetweenActions = 1f;

	private uint lastActionId;

	private float remainingActions;

	public void DoRepeatingAction(int amount)
	{
		StartCoroutine(DoActions(amount, delayBetweenActions, this));
	}

	public void StartDoingRepeatingAction()
	{
		lastActionId++;
		if (lastActionId >= uint.MaxValue)
		{
			lastActionId = 0u;
		}
		StartCoroutine(DoActionsUntilStopped(lastActionId, delayBetweenActions, this));
	}

	public void StopDoingRepeatingAction()
	{
		lastActionId++;
		if (lastActionId >= uint.MaxValue)
		{
			lastActionId = 0u;
		}
	}

	public override void DoAction(ITrigger trigger)
	{
		StartCoroutine(DoActions(defaultTimesRepeated, delayBetweenActions, trigger));
	}

	private IEnumerator DoActions(int amount, float delayBetweenActions, ITrigger trigger)
	{
		float timeStarted = Time.timeSinceLevelLoad;
		for (int remainingActions = amount; remainingActions > 0; remainingActions--)
		{
			float remainingTime = timeStarted - Time.timeSinceLevelLoad + delayBetweenActions * (float)(amount - remainingActions);
			if (remainingTime > 0f)
			{
				yield return new WaitForSeconds(remainingTime);
			}
			if (levelAction != null)
			{
				if (trigger == null)
				{
					levelAction.DoAction(this);
				}
				else
				{
					levelAction.DoAction(trigger);
				}
			}
		}
	}

	private IEnumerator DoActionsUntilStopped(uint startActionId, float delayBetweenActions, ITrigger trigger)
	{
		float timeStarted = Time.timeSinceLevelLoad;
		int actionsDone = 0;
		while (startActionId == lastActionId)
		{
			if (levelAction != null)
			{
				if (trigger == null)
				{
					levelAction.DoAction(this);
				}
				else
				{
					levelAction.DoAction(trigger);
				}
			}
			actionsDone++;
			float remainingTime = timeStarted - Time.timeSinceLevelLoad + delayBetweenActions * (float)actionsDone;
			if (remainingTime > 0f)
			{
				yield return new WaitForSeconds(remainingTime);
			}
		}
	}
}
