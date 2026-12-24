public class MakeUnitInvulnerableAction : LevelAction
{
	public bool invulnerable;

	public override void DoAction(ITrigger trigger)
	{
		if (trigger != null && trigger is IUnitTrigger)
		{
			IUnitTrigger unitTrigger = trigger as IUnitTrigger;
			Unit triggeringUnit = unitTrigger.TriggeringUnit;
			if (triggeringUnit != null && triggeringUnit.IsAlive)
			{
				triggeringUnit.Invulnerable = invulnerable;
			}
		}
	}
}
