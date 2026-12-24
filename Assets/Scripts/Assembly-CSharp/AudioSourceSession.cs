using UnityEngine;

public class AudioSourceSession
{
	private AudioSourcePoolItem audioSourcePoolItem;

	private Transform cachedTransform;

	public AudioSourceSession(AudioSourcePoolItem audioSourcePoolItem)
	{
		this.audioSourcePoolItem = audioSourcePoolItem;
	}

	public void Pause(bool pauseState)
	{
		if (audioSourcePoolItem != null)
		{
			audioSourcePoolItem.Pause(this, pauseState);
		}
	}

	public void Stop()
	{
		if (audioSourcePoolItem != null)
		{
			audioSourcePoolItem.Stop(this);
		}
	}

	public bool IsDonePlaying()
	{
		return audioSourcePoolItem == null || !audioSourcePoolItem.IsUsed(this);
	}

	public bool IsDone()
	{
		return audioSourcePoolItem == null || !audioSourcePoolItem.IsUsed(this);
	}

	public void FadeIn(float time)
	{
		if (audioSourcePoolItem != null)
		{
			audioSourcePoolItem.FadeIn(this, time);
		}
	}

	public void FadeOut(float time)
	{
		if (audioSourcePoolItem != null)
		{
			audioSourcePoolItem.FadeOut(this, time);
		}
	}

	public void Move(Vector3 position)
	{
		if (audioSourcePoolItem != null)
		{
			audioSourcePoolItem.Move(this, position);
		}
	}

	public void SetVolumeFactor(float volumeFactor)
	{
		if (audioSourcePoolItem != null)
		{
			audioSourcePoolItem.SetVolumeFactor(this, volumeFactor);
		}
	}

	public void Mute(bool mute)
	{
		if (audioSourcePoolItem != null)
		{
			audioSourcePoolItem.Mute(this, mute);
		}
	}

	public void GlobalMute(bool mute)
	{
		if (audioSourcePoolItem != null)
		{
			audioSourcePoolItem.GlobalMute(mute);
		}
	}

	public float GetCLipLength()
	{
		if (audioSourcePoolItem != null)
		{
			return audioSourcePoolItem.GetClipLength();
		}
		return 0f;
	}
}
