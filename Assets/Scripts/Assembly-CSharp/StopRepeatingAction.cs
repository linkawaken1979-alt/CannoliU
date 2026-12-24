public class StopRepeatingAction : LevelAction
{
	public RepeatingAction repeatingAction;

	public override void DoAction(ITrigger trigger)
	{
		if (repeatingAction != null)
		{
			repeatingAction.StopDoingRepeatingAction();
		}
	}
}
