public class DoActionWithSoundParameter : LevelAction
{
	public LevelAction levelAction;

	public SoundParameter soundParameter;

	public override void DoAction(ITrigger trigger)
	{
		if (levelAction != null && soundParameter != null)
		{
			levelAction.DoAction(soundParameter);
		}
	}
}
