using UnityEngine;

public class PlaySoundAction : LevelAction, ISoundTrigger, ITrigger
{
	public Data.SoundTypeId soundTypeId;

	public float fadeInTime;

	public bool destroyAfterAction = true;

	public LevelAction onPlay;

	private AudioSourceSession lastAudioSourceSession;

	public AudioSourceSession TriggeringSound
	{
		get
		{
			return lastAudioSourceSession;
		}
	}

	public override void DoAction(ITrigger trigger)
	{
		if (soundTypeId != Data.SoundTypeId.NONE)
		{
			lastAudioSourceSession = Data.GetSoundTypeObject(soundTypeId).PlayStationary3DSoundClip(base.transform.position);
			if (fadeInTime > 0f)
			{
				lastAudioSourceSession.FadeIn(fadeInTime);
			}
			if (onPlay != null)
			{
				onPlay.DoAction(this);
			}
			if (destroyAfterAction)
			{
				Object.Destroy(this);
			}
		}
	}
}
