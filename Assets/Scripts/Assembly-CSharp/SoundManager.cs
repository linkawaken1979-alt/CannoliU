using System.Collections.Generic;
using UnityEngine;

public class SoundManager
{
	private enum FadingState
	{
		FADING_IN = 0,
		FADING_OUT = 1,
		FADED_IN = 2,
		FADED_OUT = 3,
		INITIAL = 4
	}

	public class MusicData
	{
		private string prefabName;

		public bool LoopingEnabled { get; private set; }

		public float VolumeFactor { get; private set; }

		public MusicData(string prefabName, float volumeFactor, bool looping)
		{
			this.prefabName = prefabName;
			VolumeFactor = volumeFactor;
			LoopingEnabled = looping;
		}

		public AudioClip GetAudioClip()
		{
			return GetClip("sound/music/" + prefabName);
		}
	}

	private class MusicChannel
	{
		private AudioSource audioSource;

		private FadingState fadingState = FadingState.INITIAL;

		private float volumeFactor;

		private float fadingT;

		private bool isPaused;

		private MusicData musicData;

		public MusicChannel(GameObject parentObject, MusicData musicData, float volume)
		{
			this.musicData = musicData;
			audioSource = (AudioSource)parentObject.AddComponent(typeof(AudioSource));
			audioSource.playOnAwake = false;
			DisplayModeApply.RegisterAudioSource(audioSource);
			volumeFactor = volume;
			ChangeMusic(musicData);
		}

		public void ChangeMusic(MusicData musicData)
		{
			ChangeFadingState(FadingState.INITIAL);
			this.musicData = musicData;
			audioSource.clip = musicData.GetAudioClip();
			audioSource.volume = volumeFactor;
			audioSource.mute = false;
			audioSource.loop = musicData.LoopingEnabled;
			UpdateVolume();
		}

		public bool IsSongLoaded(MusicData musicData)
		{
			return musicData == this.musicData;
		}

		public void Play()
		{
			ChangeFadingState(FadingState.FADED_IN);
		}

		public void Pause()
		{
			if (fadingState == FadingState.FADED_IN)
			{
				audioSource.Pause();
			}
			else if (fadingState == FadingState.FADING_IN)
			{
				audioSource.Pause();
			}
			else if (fadingState == FadingState.FADING_OUT)
			{
				Stop();
			}
			else if (fadingState != FadingState.FADED_OUT)
			{
			}
		}

		public void UnPause()
		{
			if (isPaused)
			{
				audioSource.Play();
			}
		}

		public void Stop()
		{
			ChangeFadingState(FadingState.FADED_OUT);
		}

		public void FadeIn()
		{
			ChangeFadingState(FadingState.FADING_IN);
		}

		public void FadeOut()
		{
			ChangeFadingState(FadingState.FADING_OUT);
		}

		public void SetVolume(float volume)
		{
			volumeFactor = volume;
			UpdateVolume();
		}

		public bool IsDone()
		{
			return fadingState == FadingState.FADED_OUT || fadingState == FadingState.INITIAL;
		}

		private void UpdateVolume()
		{
			audioSource.volume = volumeFactor * musicData.VolumeFactor * fadingT;
		}

		private void ChangeFadingState(FadingState newFadingState)
		{
			switch (newFadingState)
			{
			case FadingState.FADED_OUT:
				audioSource.Stop();
				fadingT = 0f;
				UpdateVolume();
				break;
			case FadingState.FADING_IN:
				audioSource.Play();
				break;
			case FadingState.FADED_IN:
				fadingT = 1f;
				UpdateVolume();
				audioSource.Play();
				break;
			case FadingState.INITIAL:
				fadingT = 0f;
				break;
			}
			fadingState = newFadingState;
		}

		public void ReleaseUnusedClip()
		{
			if (audioSource != null && !audioSource.isPlaying)
			{
				audioSource.clip = null;
			}
		}

		public void Update()
		{
			if (fadingState == FadingState.FADING_IN)
			{
				fadingT += Time.deltaTime / 0.8f;
				fadingT = Mathf.Min(fadingT, 1f);
				UpdateVolume();
				if (fadingT == 1f)
				{
					ChangeFadingState(FadingState.FADED_IN);
				}
			}
			else if (fadingState == FadingState.FADING_OUT)
			{
				fadingT -= Time.deltaTime / 0.8f;
				fadingT = Mathf.Max(fadingT, 0f);
				UpdateVolume();
				if (fadingT == 0f)
				{
					ChangeFadingState(FadingState.FADED_OUT);
				}
			}
		}
	}

	private const float DEFAULT_FADE_TIME = 0.8f;

	private const int INITIAL_AUDIO_SOURCES = 15;

	public const float MIN_SOUND_DISTANCE = 99999f;

	public const float DEFAULT_MAX_SOUND_DISTANCE = 100000f;

	private const int MAX_AUDIO_SOURCES = 22;

	private const int MAX_SAME_ONESHOT = 2;

	private const float ONE_SHOT_RETRIGGER_TIME = 0.03f;

	private static readonly Dictionary<string, float> lastOneShotTimes = new Dictionary<string, float>();

	private const string SOUND_FOLDER = "SFX/";

	private const string MUSIC_FOLDER = "sound/music/";

	private static SoundManager soundManager;

	private static readonly Dictionary<string, AudioClip> clipCache = new Dictionary<string, AudioClip>();

	private MusicData queuedBackgroundMusicData;

	private List<AudioSourcePoolItem> poolItems = new List<AudioSourcePoolItem>(15);

	private List<MusicChannel> musicChannels = new List<MusicChannel>(4);

	private GameObject audioSourceParent;

	public static AudioClip GetClip(string path)
	{
		AudioClip clip;
		if (!clipCache.TryGetValue(path, out clip) || clip == null)
		{
			clip = (AudioClip)Resources.Load(path);
			if (clip != null)
			{
				clipCache[path] = clip;
			}
		}
		return clip;
	}

	public static void ClearClipCache()
	{
		clipCache.Clear();
		lastOneShotTimes.Clear();
		if (soundManager != null)
		{
			for (int i = 0; i < soundManager.poolItems.Count; i++)
			{
				soundManager.poolItems[i].ReleaseUnusedClip();
			}
			for (int j = 0; j < soundManager.musicChannels.Count; j++)
			{
				soundManager.musicChannels[j].ReleaseUnusedClip();
			}
		}
	}

	public static SoundManager Instance
	{
		get
		{
			if (soundManager == null)
			{
				soundManager = new SoundManager();
			}
			return soundManager;
		}
	}

	private SoundManager()
	{
		audioSourceParent = new GameObject("AudioSources");
		Object.DontDestroyOnLoad(audioSourceParent);
		for (int i = 0; i < 15; i++)
		{
			NewAudioSource();
		}
	}

	public void PauseNonMusic(bool pause)
	{
		for (int i = 0; i < poolItems.Count; i++)
		{
			poolItems[i].PauseNonMusic(pause);
		}
	}

	public void Update()
	{
		for (int i = 0; i < musicChannels.Count; i++)
		{
			musicChannels[i].Update();
		}
		UpdateBackgroundMusicQueue();
		for (int j = 0; j < poolItems.Count; j++)
		{
			AudioSourcePoolItem audioSourcePoolItem = poolItems[j];
			audioSourcePoolItem.UpdateVolume();
		}
	}

	public void FadeOutBackgroundMusic()
	{
		for (int i = 0; i < musicChannels.Count; i++)
		{
			musicChannels[i].FadeOut();
		}
	}

	public void FadeInBackgroundMusic(MusicData musicData)
	{
		MusicChannel musicChannel = null;
		MusicChannel musicChannel2 = null;
		bool flag = false;
		for (int i = 0; i < musicChannels.Count; i++)
		{
			MusicChannel musicChannel3 = musicChannels[i];
			if (musicChannel3.IsDone())
			{
				musicChannel = musicChannel3;
				continue;
			}
			if (musicChannel3.IsSongLoaded(musicData))
			{
				musicChannel2 = musicChannel3;
				continue;
			}
			flag = true;
			musicChannel3.FadeOut();
		}
		if (musicChannel2 != null)
		{
			musicChannel2.FadeIn();
		}
		else if (flag)
		{
			queuedBackgroundMusicData = musicData;
		}
		else if (musicChannel != null)
		{
			musicChannel.ChangeMusic(musicData);
			musicChannel.FadeIn();
		}
		else
		{
			musicChannel = CreateNewMusicChannel(musicData);
			musicChannel.FadeIn();
		}
	}

	public void PlayBackgroundMusic(MusicData musicData)
	{
		foreach (MusicChannel musicChannel2 in musicChannels)
		{
			musicChannel2.Stop();
		}
		MusicChannel musicChannel = ((musicChannels.Count > 0) ? musicChannels[0] : CreateNewMusicChannel(musicData));
		musicChannel.ChangeMusic(musicData);
		musicChannel.Play();
	}

	public void CrossFadeBackgroundMusic(MusicData musicData)
	{
		MusicChannel musicChannel = null;
		MusicChannel musicChannel2 = null;
		foreach (MusicChannel musicChannel4 in musicChannels)
		{
			musicChannel4.FadeOut();
			if (musicChannel4.IsDone())
			{
				musicChannel = musicChannel4;
			}
			else if (musicChannel4.IsSongLoaded(musicData))
			{
				musicChannel2 = musicChannel4;
			}
		}
		if (musicChannel2 != null)
		{
			musicChannel2.FadeIn();
		}
		else if (musicChannel != null)
		{
			musicChannel.ChangeMusic(musicData);
			musicChannel.FadeIn();
		}
		else
		{
			MusicChannel musicChannel3 = CreateNewMusicChannel(musicData);
			musicChannel3.FadeIn();
		}
	}

	public void PauseBackgroundMusic()
	{
		foreach (MusicChannel musicChannel in musicChannels)
		{
			musicChannel.Pause();
		}
	}

	public void UnpauseBackgroundMusic()
	{
		foreach (MusicChannel musicChannel in musicChannels)
		{
			musicChannel.UnPause();
		}
	}

	public void StopBackgroundMusic()
	{
		foreach (MusicChannel musicChannel in musicChannels)
		{
			musicChannel.Stop();
		}
	}

	private void UpdateBackgroundMusicQueue()
	{
		if (queuedBackgroundMusicData == null)
		{
			return;
		}
		MusicChannel musicChannel = null;
		bool flag = true;
		for (int i = 0; i < musicChannels.Count; i++)
		{
			MusicChannel musicChannel2 = musicChannels[i];
			if (musicChannel2.IsDone())
			{
				musicChannel = musicChannel2;
			}
			else
			{
				flag = false;
			}
		}
		if (flag)
		{
			if (musicChannel != null)
			{
				musicChannel.ChangeMusic(queuedBackgroundMusicData);
			}
			else
			{
				musicChannel = CreateNewMusicChannel(queuedBackgroundMusicData);
			}
			musicChannel.Play();
			queuedBackgroundMusicData = null;
		}
	}

	private MusicChannel CreateNewMusicChannel(MusicData musicData)
	{
		MusicChannel musicChannel = new MusicChannel(audioSourceParent, musicData, SettingsSave.MAX_MUSIC_VOLUME);
		musicChannels.Add(musicChannel);
		return musicChannel;
	}

	public void OnMusicVolumeChanged()
	{
		for (int i = 0; i < poolItems.Count; i++)
		{
			poolItems[i].OnMusicVolumeChanged();
		}
	}

	public void StopAllSounds()
	{
		for (int i = 0; i < poolItems.Count; i++)
		{
			AudioSourcePoolItem audioSourcePoolItem = poolItems[i];
			audioSourcePoolItem.GlobalStop();
		}
	}

	public void PreloadSound(string fileLocation)
	{
		GetClip("sound/" + fileLocation);
	}

	private AudioSourcePoolItem NewAudioSource()
	{
		AudioSource audioSource = (AudioSource)new GameObject("AudioSource" + (poolItems.Count + 1)).AddComponent(typeof(AudioSource));
		audioSource.transform.parent = audioSourceParent.transform;
		Object.DontDestroyOnLoad(audioSource);
		audioSource.rolloffMode = AudioRolloffMode.Linear;
		audioSource.minDistance = 99999f;
		audioSource.maxDistance = 100000f;
		DisplayModeApply.RegisterAudioSource(audioSource);
		AudioSourcePoolItem audioSourcePoolItem = new AudioSourcePoolItem(audioSource);
		poolItems.Add(audioSourcePoolItem);
		return audioSourcePoolItem;
	}

	private AudioSourcePoolItem GetAvailablePoolItem()
	{
		for (int i = 0; i < poolItems.Count; i++)
		{
			AudioSourcePoolItem audioSourcePoolItem = poolItems[i];
			if (audioSourcePoolItem.IsAvailable())
			{
				return audioSourcePoolItem;
			}
		}
		if (poolItems.Count < MAX_AUDIO_SOURCES)
		{
			return NewAudioSource();
		}
		AudioSourcePoolItem candidate = null;
		for (int j = 0; j < poolItems.Count; j++)
		{
			AudioSourcePoolItem audioSourcePoolItem2 = poolItems[j];
			if (!audioSourcePoolItem2.CanBeStolen)
			{
				continue;
			}
			if (candidate == null || audioSourcePoolItem2.Priority > candidate.Priority || (audioSourcePoolItem2.Priority == candidate.Priority && audioSourcePoolItem2.UseTime < candidate.UseTime))
			{
				candidate = audioSourcePoolItem2;
			}
		}
		if (candidate != null)
		{
			candidate.ForceStopForReuse();
			return candidate;
		}
		return NewAudioSource();
	}

	private int CountActiveSameClip(string soundPath)
	{
		int num = 0;
		for (int i = 0; i < poolItems.Count; i++)
		{
			if (poolItems[i].IsPlayingPath(soundPath))
			{
				num++;
			}
		}
		return num;
	}

	private AudioSourcePoolItem GetOldestSameClipPoolItem(string soundPath)
	{
		AudioSourcePoolItem oldest = null;
		for (int i = 0; i < poolItems.Count; i++)
		{
			AudioSourcePoolItem audioSourcePoolItem = poolItems[i];
			if (audioSourcePoolItem.IsPlayingPath(soundPath) && audioSourcePoolItem.CanBeStolen && (oldest == null || audioSourcePoolItem.UseTime < oldest.UseTime))
			{
				oldest = audioSourcePoolItem;
			}
		}
		return oldest;
	}

	public AudioSourceSession PlayStationary3DSoundClip(SoundType type, Vector3 position, string fileLocation, SoundRangeType overwritingSoundRangeType = null)
	{
		string text = "sound/" + fileLocation;
		if (type != null && !type.Loops)
		{
			float unscaledTime = Time.unscaledTime;
			float value;
			if (lastOneShotTimes.TryGetValue(text, out value) && unscaledTime - value < ONE_SHOT_RETRIGGER_TIME)
			{
				return new AudioSourceSession(null);
			}
			if (CountActiveSameClip(text) >= MAX_SAME_ONESHOT)
			{
				AudioSourcePoolItem oldestSameClipPoolItem = GetOldestSameClipPoolItem(text);
				if (oldestSameClipPoolItem != null)
				{
					oldestSameClipPoolItem.ForceStopForReuse();
					lastOneShotTimes[text] = unscaledTime;
					return oldestSameClipPoolItem.Use(text, type, position, overwritingSoundRangeType);
				}
			}
			lastOneShotTimes[text] = unscaledTime;
		}
		return GetAvailablePoolItem().Use(text, type, position, overwritingSoundRangeType);
	}

	public void MuteAllSoundEffects(bool mute)
	{
		for (int i = 0; i < poolItems.Count; i++)
		{
			poolItems[i].GlobalMute(mute);
		}
	}

	private float GetPitch(bool isRandom)
	{
		if (isRandom)
		{
			return Random.Range(0.9f, 1.1f);
		}
		return 1f;
	}

	public float GetAudioLength(string clipName)
	{
		AudioClip audioClip = GetClip("sound/" + clipName);
		if (audioClip == null)
		{
			Debug.LogWarning("Trying to get audio length of a null sound clip, name: " + clipName);
			return 0f;
		}
		return audioClip.length;
	}
}
