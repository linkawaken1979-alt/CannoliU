using UnityEngine;

public class KillUnitAction : LevelAction
{
	public Transform invulnerableUnitsPlaced;

	public override void DoAction(ITrigger trigger)
	{
		if (!(trigger is IUnitTrigger))
		{
			return;
		}
		IUnitTrigger unitTrigger = (IUnitTrigger)trigger;
		if (unitTrigger == null)
		{
			return;
		}
		Unit triggeringUnit = unitTrigger.TriggeringUnit;
		if (triggeringUnit != null && triggeringUnit.IsAlive)
		{
			if (triggeringUnit.Invulnerable)
			{
				triggeringUnit.SetBottomOnPosition(invulnerableUnitsPlaced.position, true);
			}
			else
			{
				triggeringUnit.TakeFatalDamage(Vector2.zero, this);
			}
		}
	}
}
