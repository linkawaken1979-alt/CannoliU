public class ChangeCameraSizeAction : LevelAction
{
	public float size = 4.5f;

	public bool smoothly;

	public override void DoAction(ITrigger trigger)
	{
		CameraBehaviour.Instance.ChangeOrthographicSize(size, smoothly);
	}
}
