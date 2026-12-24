public class UnitStopPushAction : LevelAction
{
	public UnitPush unitPush;

	public override void DoAction(ITrigger trigger)
	{
		if (trigger is IUnitTrigger)
		{
			unitPush.StopPushing(((IUnitTrigger)trigger).TriggeringUnit);
		}
	}
}
