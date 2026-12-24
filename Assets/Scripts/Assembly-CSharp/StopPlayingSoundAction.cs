public class StopPlayingSoundAction : LevelAction
{
	public float fadeTime;

	public override void DoAction(ITrigger trigger)
	{
		if (trigger == null || !(trigger is ISoundTrigger))
		{
			return;
		}
		ISoundTrigger soundTrigger = trigger as ISoundTrigger;
		AudioSourceSession triggeringSound = soundTrigger.TriggeringSound;
		if (triggeringSound != null)
		{
			if (fadeTime <= 0f)
			{
				triggeringSound.Stop();
			}
			else
			{
				triggeringSound.FadeOut(fadeTime);
			}
		}
	}
}
