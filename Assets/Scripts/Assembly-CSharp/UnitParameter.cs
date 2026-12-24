public class UnitParameter : LevelAction, ITrigger, IUnitTrigger
{
	private Unit storedUnit;

	public Unit TriggeringUnit
	{
		get
		{
			return storedUnit;
		}
	}

	public override void DoAction(ITrigger trigger)
	{
		if (trigger != null && trigger is IUnitTrigger)
		{
			IUnitTrigger unitTrigger = trigger as IUnitTrigger;
			storedUnit = unitTrigger.TriggeringUnit;
		}
	}
}
