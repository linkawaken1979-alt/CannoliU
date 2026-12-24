public class ResetLeverAction : LevelAction
{
	public LeverActivator leverActivator;

	public override void DoAction(ITrigger trigger)
	{
		leverActivator.ResetLever();
	}
}
