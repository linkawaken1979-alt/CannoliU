public class LevelInstantlyMoveMovingPlatform : LevelAction
{
	public enum Mode
	{
		TO_POINT1 = 0,
		TO_POINT2 = 1
	}

	public MovingPlatform platform;

	public Mode mode;

	public override void DoAction(ITrigger trigger)
	{
		if (platform != null)
		{
			if (mode == Mode.TO_POINT1)
			{
				platform.GoToPosition1Instantly();
			}
			else if (mode == Mode.TO_POINT2)
			{
				platform.GoToPosition2Instantly();
			}
		}
	}
}
