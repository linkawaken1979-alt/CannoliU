using UnityEngine;

public class AudioSourcePoolItem
{
	public enum State
	{
		FADING_IN = 0,
		FADED_IN = 1,
		FADING_OUT = 2,
		FADED_OUT = 3
	}

	private AudioSource audioSource;

	private AudioSourceSession lastAudioSourceSession;

	private float fadeT;

	private State state;

	private Transform cachedTransform;

	private bool sessionMute;

	private bool globalMute;

	private float volumeFactor;

	private float distanceVolumeFactor;

	private float fadeTime;

	private SoundRangeType soundRangeType;

	private SoundType soundType;

	private bool isGlobalPaused;

	private float pauseTime = -1f;

	private bool isLocalPaused;

	private float useTime;

	private string currentPath;

	public float UseTime
	{
		get
		{
			return useTime;
		}
	}

	public int Priority
	{
		get
		{
			return (soundType != null) ? soundType.Priority : 128;
		}
	}

	public bool CanBeStolen
	{
		get
		{
			return lastAudioSourceSession != null && soundType != null && !soundType.IsMusic && !soundType.Loops && !IsPaused;
		}
	}

	public bool IsPaused
	{
		get
		{
			return isLocalPaused || isGlobalPaused;
		}
	}

	public AudioSourcePoolItem(AudioSource audioSource)
	{
		this.audioSource = audioSource;
		cachedTransform = audioSource.transform;
	}

	public void ReleaseUnusedClip()
	{
		if (audioSource != null && !audioSource.isPlaying)
		{
			audioSource.clip = null;
		}
	}

	public bool IsPlayingPath(string path)
	{
		return audioSource != null && audioSource.isPlaying && currentPath == path;
	}

	public void ForceStopForReuse()
	{
		Stop();
	}

	public void PauseNonMusic(bool pause)
	{
		if (lastAudioSourceSession != null && !soundType.IsMusic && isGlobalPaused != pause)
		{
			isGlobalPaused = pause;
			UpdatePauseState();
		}
	}

	public void Pause(AudioSourceSession audioSourceSession, bool pause)
	{
		if (audioSourceSession == lastAudioSourceSession && isLocalPaused != pause)
		{
			isLocalPaused = pause;
			UpdatePauseState();
		}
	}

	private void UpdatePauseState()
	{
		if (IsPaused)
		{
			Pause();
		}
		else
		{
			UnPause();
		}
	}

	private void Pause()
	{
		if (lastAudioSourceSession != null && pauseTime < 0f && IsPlaying())
		{
			audioSource.Pause();
			pauseTime = audioSource.time;
		}
	}

	private void UnPause()
	{
		if (pauseTime >= 0f)
		{
			audioSource.time = pauseTime;
			audioSource.Play();
			pauseTime = -1f;
		}
	}

	public AudioSourceSession Use(string soundPath, SoundType type, Vector3 pos, SoundRangeType overwritingSoundRangeType)
	{
		lastAudioSourceSession = new AudioSourceSession(this);
		fadeT = 1f;
		state = State.FADED_IN;
		volumeFactor = 1f;
		sessionMute = false;
		isGlobalPaused = false;
		isLocalPaused = false;
		pauseTime = -1f;
		UpdateMute();
		Move(pos);
		soundType = type;
		soundRangeType = overwritingSoundRangeType ?? type.SoundRangeType;
		useTime = Time.unscaledTime;
		currentPath = soundPath;
		PlaySoundClip(soundPath, pos);
		return lastAudioSourceSession;
	}

	private void PlaySoundClip(string soundPath, Vector3 pos)
	{
		if (soundType.IsMusic || !(SettingsSave.MAX_SFX_VOLUME <= 0f) || soundType.Loops)
		{
			audioSource.priority = soundType.Priority;
			audioSource.pitch = soundType.RandomPitch;
			audioSource.clip = SoundManager.GetClip(soundPath);
			audioSource.loop = soundType.Loops;
			audioSource.time = 0f;
			distanceVolumeFactor = soundRangeType.GetDistanceFactor(pos);
			UpdateVolumeFactor();
			audioSource.Play();
		}
	}

	public void OnMusicVolumeChanged()
	{
		if (audioSource != null && (audioSource.isPlaying || IsPaused))
		{
			UpdateVolumeFactor();
		}
	}

	public void UpdateVolumeFactor()
	{
		if (audioSource != null)
		{
			audioSource.volume = soundType.VolumeFactor * volumeFactor * Mathf.Max(0f, distanceVolumeFactor + fadeT - 1f) * ((!soundType.IsMusic) ? SettingsSave.MAX_SFX_VOLUME : SettingsSave.MAX_MUSIC_VOLUME);
		}
	}

	public void UpdateVolume()
	{
		if (audioSource != null && audioSource.isPlaying)
		{
			UpdateFading();
			distanceVolumeFactor = soundRangeType.GetDistanceFactor(cachedTransform.position);
			UpdateVolumeFactor();
		}
	}

	private void UpdateFading()
	{
		if (state == State.FADING_IN)
		{
			fadeT += Time.deltaTime / fadeTime;
			if (fadeT >= 1f)
			{
				ChangeState(State.FADED_IN);
			}
		}
		else if (state == State.FADING_OUT)
		{
			fadeT -= Time.deltaTime / fadeTime;
			if (fadeT <= 0f)
			{
				ChangeState(State.FADED_OUT);
			}
		}
	}

	private void UpdateMute()
	{
		if (audioSource != null)
		{
			audioSource.mute = sessionMute || globalMute;
		}
	}

	public bool IsAvailable()
	{
		return lastAudioSourceSession == null || (!IsPlaying() && !IsPaused);
	}

	public bool IsUsed(AudioSourceSession audioSourceSession)
	{
		if (audioSourceSession == lastAudioSourceSession)
		{
			return IsPlaying() || IsPaused;
		}
		return false;
	}

	private bool IsPlaying()
	{
		if (audioSource != null)
		{
			return audioSource.isPlaying;
		}
		return false;
	}

	public bool IsPlaying(AudioSourceSession audioSourceSession)
	{
		if (audioSourceSession == lastAudioSourceSession)
		{
			return IsPlaying();
		}
		return false;
	}

	public void FadeIn(AudioSourceSession audioSourceSession, float time)
	{
		if (audioSourceSession == lastAudioSourceSession)
		{
			fadeT = 0f;
			fadeTime = Mathf.Max(0.001f, time);
			ChangeState(State.FADING_IN);
		}
	}

	public void FadeOut(AudioSourceSession audioSourceSession, float time)
	{
		if (audioSourceSession == lastAudioSourceSession)
		{
			fadeTime = Mathf.Max(0.001f, time);
			ChangeState(State.FADING_OUT);
		}
	}

	public void Stop(AudioSourceSession audioSourceSession)
	{
		if (audioSourceSession == lastAudioSourceSession)
		{
			Stop();
		}
	}

	public void Move(AudioSourceSession audioSourceSession, Vector3 position)
	{
		if (audioSourceSession == lastAudioSourceSession)
		{
			Move(position);
		}
	}

	private void Move(Vector3 position)
	{
		if (cachedTransform != null)
		{
			cachedTransform.position = position;
		}
	}

	public void GlobalMute(bool mute)
	{
		globalMute = mute;
		UpdateMute();
	}

	public void GlobalStop()
	{
		Stop();
	}

	private void Stop()
	{
		if (audioSource != null)
		{
			audioSource.Stop();
		}
		isLocalPaused = false;
		isGlobalPaused = false;
		pauseTime = -1f;
		currentPath = null;
		lastAudioSourceSession = null;
	}

	public void Mute(AudioSourceSession audioSourceSession, bool mute)
	{
		if (audioSourceSession == lastAudioSourceSession)
		{
			sessionMute = mute;
			UpdateMute();
		}
	}

	public void SetVolumeFactor(AudioSourceSession audioSourceSession, float volumeFactor)
	{
		if (audioSourceSession == lastAudioSourceSession)
		{
			this.volumeFactor = volumeFactor;
		}
	}

	private void ChangeState(State newState)
	{
		switch (newState)
		{
		case State.FADED_IN:
			fadeT = 1f;
			break;
		case State.FADED_OUT:
			fadeT = 0f;
			Stop();
			break;
		}
		state = newState;
	}

	public float GetClipLength()
	{
		if (audioSource != null)
		{
			return audioSource.clip.length;
		}
		return 0f;
	}

	public override string ToString()
	{
		string text = ((soundType == null) ? "Null SoundType" : ("Path " + soundType.BaseSoundPath));
		return text + " In use " + (lastAudioSourceSession != null);
	}
}
