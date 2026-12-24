public class EnableRandomQuotesAction : LevelAction
{
	public bool enable = true;

	public override void DoAction(ITrigger trigger)
	{
		if (trigger != null && trigger is IUnitTrigger)
		{
			Unit triggeringUnit = ((IUnitTrigger)trigger).TriggeringUnit;
			if (triggeringUnit != null)
			{
				triggeringUnit.EnableRandomQuotes(enable);
			}
		}
	}
}
