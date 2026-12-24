using UnityEngine;

public class LevelUnitDiesAction : LevelAction, ITrigger, IUnitTrigger
{
	public LevelAction levelAction;

	private Unit lastDeadUnit;

	public Unit TriggeringUnit
	{
		get
		{
			return lastDeadUnit;
		}
	}

	public override void DoAction(ITrigger trigger)
	{
		if (trigger is IUnitTrigger)
		{
			IUnitTrigger unitTrigger = trigger as IUnitTrigger;
			unitTrigger.TriggeringUnit.EventDied += OnUnitDied;
		}
		else
		{
			Debug.LogWarning("Required a IUnitTrigger to monitor a unit to die.");
		}
	}

	private void OnUnitDied(Unit unit)
	{
		if (levelAction != null)
		{
			lastDeadUnit = unit;
			levelAction.DoAction(this);
		}
	}
}
