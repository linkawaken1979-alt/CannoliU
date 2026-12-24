public class LevelMultipleAction : LevelAction
{
	public LevelAction[] levelActions;

	public override void DoAction(ITrigger trigger)
	{
		if (levelActions == null)
		{
			return;
		}
		for (int i = 0; i < levelActions.Length; i++)
		{
			LevelAction levelAction = levelActions[i];
			if (levelAction != null)
			{
				levelAction.DoAction(trigger);
			}
		}
	}
}
