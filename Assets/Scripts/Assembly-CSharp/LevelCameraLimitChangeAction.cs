public class LevelCameraLimitChangeAction : LevelAction
{
	public CameraLimit cameraLimit;

	public bool toggleLeft;

	public bool toggleRight;

	public bool toggleTop;

	public bool toggleBottom;

	public override void DoAction(ITrigger trigger)
	{
		if (cameraLimit != null)
		{
			cameraLimit.limitLeft = cameraLimit.limitLeft != toggleLeft;
			cameraLimit.limitRight = cameraLimit.limitRight != toggleRight;
			cameraLimit.limitTop = cameraLimit.limitTop != toggleTop;
			cameraLimit.limitBottom = cameraLimit.limitBottom != toggleBottom;
		}
	}
}
