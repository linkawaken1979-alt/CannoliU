public class ToggleUnitColliders : LevelAction
{
	public bool enable;

	public override void DoAction(ITrigger trigger)
	{
		if (trigger != null && trigger is IUnitTrigger)
		{
			IUnitTrigger unitTrigger = trigger as IUnitTrigger;
			Unit triggeringUnit = unitTrigger.TriggeringUnit;
			if (triggeringUnit != null)
			{
				triggeringUnit.EnableColliders(enable);
			}
		}
	}
}
