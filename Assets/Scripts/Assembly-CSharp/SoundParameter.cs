public class SoundParameter : LevelAction, ISoundTrigger, ITrigger
{
	private AudioSourceSession storedSound;

	public AudioSourceSession TriggeringSound
	{
		get
		{
			return storedSound;
		}
	}

	public override void DoAction(ITrigger trigger)
	{
		if (trigger != null && trigger is ISoundTrigger)
		{
			ISoundTrigger soundTrigger = trigger as ISoundTrigger;
			storedSound = soundTrigger.TriggeringSound;
		}
	}
}
