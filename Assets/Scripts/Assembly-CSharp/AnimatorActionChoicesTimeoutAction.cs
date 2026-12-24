public class AnimatorActionChoicesTimeoutAction : LevelAction
{
	public AnimatorActionChoices animatorActionChoices;

	public float duration = 1f;

	public override void DoAction(ITrigger trigger)
	{
		if (animatorActionChoices != null)
		{
			animatorActionChoices.IgnoreActions(duration);
		}
	}
}
