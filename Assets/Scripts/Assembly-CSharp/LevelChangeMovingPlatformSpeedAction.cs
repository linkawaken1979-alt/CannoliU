public class LevelChangeMovingPlatformSpeedAction : LevelAction
{
	public MovingPlatform movingPlatform;

	public float meterPerSeconds;

	public override void DoAction(ITrigger trigger)
	{
		if (movingPlatform != null)
		{
			movingPlatform.ChangeSpeed(meterPerSeconds);
		}
	}
}
