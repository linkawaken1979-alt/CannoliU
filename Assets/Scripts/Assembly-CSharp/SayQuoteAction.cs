public class SayQuoteAction : LevelAction
{
	public Data.UnitQuoteTypesId id;

	public override void DoAction(ITrigger trigger)
	{
		if (trigger != null && trigger is IUnitTrigger)
		{
			Unit triggeringUnit = ((IUnitTrigger)trigger).TriggeringUnit;
			if (triggeringUnit != null)
			{
				triggeringUnit.SayRandomQuoteFromList(Data.UnitQuoteTypesId2Object(id));
			}
		}
	}
}
