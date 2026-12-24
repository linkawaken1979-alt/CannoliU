using System;
using UnityEngine;

public class LevelActionPlan : LevelAction
{
	[Serializable]
	public class ActionItem
	{
		public float delay;

		public LevelAction levelAction;
	}

	private enum State
	{
		INITIAL = 0,
		EXECUTING_PLAN = 1,
		DONE = 2
	}

	public bool infiniteLoop;

	public bool repeatable;

	public ActionItem[] plan;

	private State state;

	private float timeTowardsNextAction;

	private int currentSpawnIndex;

	private Unit lastSpawnedUnit;

	private ITrigger trigger;

	private void Update()
	{
		if (state != State.EXECUTING_PLAN)
		{
			return;
		}
		timeTowardsNextAction += Time.deltaTime;
		while (timeTowardsNextAction >= plan[currentSpawnIndex].delay)
		{
			if (plan[currentSpawnIndex].levelAction != null)
			{
				plan[currentSpawnIndex].levelAction.DoAction(trigger);
			}
			timeTowardsNextAction -= plan[currentSpawnIndex].delay;
			currentSpawnIndex++;
			if (plan.Length > currentSpawnIndex)
			{
				continue;
			}
			if (infiniteLoop)
			{
				currentSpawnIndex = 0;
				continue;
			}
			if (repeatable)
			{
				currentSpawnIndex = 0;
				ChangeState(State.INITIAL);
			}
			else
			{
				ChangeState(State.DONE);
			}
			break;
		}
	}

	public override void DoAction(ITrigger trigger)
	{
		if (state == State.INITIAL)
		{
			if (plan == null || plan.Length == 0)
			{
				Debug.LogWarning("Trying to execute a null plan.");
				return;
			}
			this.trigger = trigger;
			ChangeState(State.EXECUTING_PLAN);
		}
	}

	public void Stop()
	{
		if (state == State.EXECUTING_PLAN)
		{
			if (repeatable || infiniteLoop)
			{
				currentSpawnIndex = 0;
				ChangeState(State.INITIAL);
			}
			else
			{
				ChangeState(State.DONE);
			}
		}
	}

	private void ChangeState(State newState)
	{
		switch (newState)
		{
		case State.DONE:
			UnityEngine.Object.Destroy(this);
			break;
		case State.EXECUTING_PLAN:
			timeTowardsNextAction = 0f;
			currentSpawnIndex = 0;
			break;
		}
		state = newState;
	}
}
