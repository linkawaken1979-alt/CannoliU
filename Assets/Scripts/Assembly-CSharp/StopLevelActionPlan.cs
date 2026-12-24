public class StopLevelActionPlan : LevelAction
{
	public LevelActionPlan levelActionPlan;

	public override void DoAction(ITrigger trigger)
	{
		if (levelActionPlan != null)
		{
			levelActionPlan.Stop();
		}
	}
}
