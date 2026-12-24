public class LevelChangeMovingPlatformAction : LevelAction
{
	public enum Mode
	{
		TO_POINT1 = 0,
		TO_POINT2 = 1,
		STOP_MOVING = 2,
		ENABLE_ALWAYS_MOVE = 3,
		DISABLE_ALWAYS_MOVE = 4
	}

	public MovingPlatform platform;

	public Mode mode = Mode.STOP_MOVING;

	public override void DoAction(ITrigger trigger)
	{
		if (platform != null)
		{
			if (mode == Mode.TO_POINT1)
			{
				platform.GoToPosition1();
			}
			else if (mode == Mode.TO_POINT2)
			{
				platform.GoToPosition2();
			}
			else if (mode == Mode.STOP_MOVING)
			{
				platform.StopMoving();
			}
			else if (mode == Mode.ENABLE_ALWAYS_MOVE)
			{
				platform.AlwaysMove(true);
			}
			else if (mode == Mode.DISABLE_ALWAYS_MOVE)
			{
				platform.AlwaysMove(false);
			}
		}
	}
}
