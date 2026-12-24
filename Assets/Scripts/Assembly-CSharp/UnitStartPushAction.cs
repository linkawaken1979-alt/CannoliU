public class UnitStartPushAction : LevelAction
{
	public UnitPush unitPush;

	public override void DoAction(ITrigger trigger)
	{
		if (trigger is IUnitTrigger)
		{
			unitPush.StartPushing(((IUnitTrigger)trigger).TriggeringUnit);
		}
	}
}
