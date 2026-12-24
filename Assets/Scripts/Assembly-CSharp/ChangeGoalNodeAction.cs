public class ChangeGoalNodeAction : LevelAction
{
	public LevelPathHelper goalLevelPathHelper;

	public override void DoAction(ITrigger trigger)
	{
		if (goalLevelPathHelper != null)
		{
			PathManager.ChangeGoalNode(goalLevelPathHelper);
		}
	}
}
