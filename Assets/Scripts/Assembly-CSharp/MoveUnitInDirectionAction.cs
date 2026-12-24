using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveUnitInDirectionAction : LevelAction
{
	public enum Direction
	{
		LEFT = 0,
		RIGHT = 1
	}

	public Direction direction = Direction.RIGHT;

	public float duration = 1f;

	private List<Unit> triggeredUnits = new List<Unit>();

	public override void DoAction(ITrigger trigger)
	{
		if (trigger is IUnitTrigger)
		{
			IUnitTrigger unitTrigger = trigger as IUnitTrigger;
			Unit triggeringUnit = unitTrigger.TriggeringUnit;
			if (triggeringUnit != null && !triggeredUnits.Contains(triggeringUnit))
			{
				triggeredUnits.Add(triggeringUnit);
				float directionFloat = ((direction != Direction.RIGHT) ? (-1f) : 1f);
				LevelCoroutineHelper.BeginCoroutine(MoveUnitForDuration(triggeringUnit, directionFloat));
			}
		}
	}

	private IEnumerator MoveUnitForDuration(Unit unit, float directionFloat)
	{
		UnitController tempUnitController = new SimpleHeroMoveController(directionFloat);
		UnitController oldUnitController = unit.UnitController;
		unit.UnitController = tempUnitController;
		yield return new WaitForSeconds(duration);
		if (unit != null && unit.IsAlive && tempUnitController == unit.UnitController)
		{
			unit.UnitController = oldUnitController;
		}
	}
}
