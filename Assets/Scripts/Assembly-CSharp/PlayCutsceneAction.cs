using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
#if UNITY_STANDALONE_WIN || UNITY_EDITOR
using UnityEngine.Video;
#endif

public class PlayCutsceneAction : LevelAction
{
	public float delay;

	public Data.CutsceneTypeId cutsceneTypeId;

	public LevelAction levelActionBefore;

	public LevelAction levelActionAfter;

	private bool invokedVideoPlay;

	private Camera cutsceneCamera;

	private CutsceneType cutsceneType;

	private AudioListener audioListener;

	private ITrigger trigger;

	private bool triggered;

	private int mainCameraCullingMask;

	private UILabel subtitleLabel;

	private PlaySubtitles playSubtitles;

	private List<Renderer> disabledRenderers = new List<Renderer>();

	private float movieLength;

	private LevelGameState levelGameState;

	private MovieTexture movie;

	private AudioSourceSession audioSourceSession;

	private bool pcVideoViaWWW = true;

	private bool started;

	public UniversalMediaPlayer universalMediaPlayer;

#if UNITY_STANDALONE_WIN || UNITY_EDITOR
	private VideoPlayer videoPlayer;

	private AudioSource videoAudioSource;

	private bool videoError;
#endif

	private bool stopped;

	private float startRealTime;

	private UILabel skipLabel;

	private float skipLabelEnabledTime;

	private float skipLabelFadeOutTimer;

	private const float SKIP_LABEL_START_FADEOUT_TIME = 2.5f;

	private const float SKIP_LABEL_FADEOUT_TIME = 0.25f;

	private Camera mainCamera;

	private void Awake()
	{
#if UNITY_STANDALONE_WIN || UNITY_EDITOR
		videoPlayer = base.gameObject.AddComponent<VideoPlayer>();
		videoPlayer.playOnAwake = false;
		videoPlayer.waitForFirstFrame = true;
		videoPlayer.isLooping = false;
		videoPlayer.renderMode = VideoRenderMode.MaterialOverride;
		videoPlayer.targetMaterialRenderer = GetComponent<Renderer>();
		videoPlayer.targetMaterialProperty = "_MainTex";
		videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
		videoPlayer.controlledAudioTrackCount = 1;
		videoPlayer.EnableAudioTrack(0, true);
		videoPlayer.errorReceived += OnVideoError;
		videoAudioSource = base.gameObject.AddComponent<AudioSource>();
		videoAudioSource.playOnAwake = false;
		videoPlayer.SetTargetAudioSource(0, videoAudioSource);
#elif !UNITY_WIIU
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("Prefabs/Misc/UniversalMediaPlayer"));
		universalMediaPlayer = gameObject.GetComponent<UniversalMediaPlayer>();
		universalMediaPlayer.RenderingObjects = new GameObject[1] { base.gameObject };
#endif
		cutsceneType = Data.CutsceneTypeId2Object(cutsceneTypeId);
		GetComponent<Renderer>().enabled = false;
		GetComponent<Renderer>().sortingLayerName = "Foreground";
		GetComponent<Renderer>().sortingOrder = 0;
		cutsceneCamera = GetComponentInChildren<Camera>();
		audioListener = GetComponent<AudioListener>();
	}

	private void Start()
	{
		mainCamera = Camera.main;
	}

	public override void DoAction(ITrigger trigger)
	{
		if (!triggered)
		{
			triggered = true;
			this.trigger = trigger;
			if (levelActionBefore != null)
			{
				levelActionBefore.DoAction(trigger);
			}
			startRealTime = Time.realtimeSinceStartup;
		}
	}

	private void Play()
	{
		invokedVideoPlay = true;
		base.transform.position = mainCamera.transform.position + new Vector3(0f, 0f, 0.5f);
		base.transform.localScale = new Vector3(1.6f, 1f, 0.9f);
		base.transform.rotation = Quaternion.Euler(new Vector3(90f, 180f, 0f));
		levelGameState = LevelGameState.Instance;
		levelGameState.OnStartCutscene(this);
		Time.timeScale = 0f;
		if (audioListener != null)
		{
			mainCamera.GetComponent<AudioListener>().enabled = false;
			mainCameraCullingMask = mainCamera.cullingMask;
			mainCamera.cullingMask = 0;
			audioListener.enabled = true;
		}
		Renderer[] array = UnityEngine.Object.FindObjectsOfType<Renderer>();
		foreach (Renderer renderer in array)
		{
			if (renderer.enabled && renderer != GetComponent<Renderer>() && renderer.gameObject.layer != Data.NGUI_LAYER && renderer.gameObject.layer != Data.CAMERA_LAYER)
			{
				renderer.enabled = false;
				disabledRenderers.Add(renderer);
			}
		}
		PlayViaMovieTexture();
	}

	private void OnMovieStartPlaying()
	{
		if (CameraBehaviour.Instance != null)
		{
			CameraBehaviour.Instance.FadeIn(0f);
		}
		EnableSubtitles();
	}

	private void EnableSubtitles()
	{
		if (SettingsSave.subtitlesEnabled)
		{
			Transform root = UIManager.Instance.FindWindowRoot("Cutscenes");
			subtitleLabel = UIManager.Instance.FindLabel(root, "Subtitles");
			playSubtitles = new PlaySubtitles(subtitleLabel, cutsceneType.SubtitleType);
		}
	}

	private void PlayViaMovieTexture()
	{
#if UNITY_STANDALONE_WIN || UNITY_EDITOR
		GameState.master.StartCoroutine(PlayViaUnityVideoPlayer());
#elif UNITY_WIIU
		GameState.master.StartCoroutine(PlayViaWiiUMovieTexture());
#else
		GameState.master.StartCoroutine(PlayViaUniversalMediaPlayer());
#endif
	}

	public void StopPlaying()
	{
		if (started && movie != null && movie.isPlaying)
		{
			if (audioSourceSession != null)
			{
				audioSourceSession.Stop();
				audioSourceSession = null;
			}
			else if (GetComponent<AudioSource>() != null)
			{
				GetComponent<AudioSource>().Stop();
			}
			movie.Stop();
		}
#if UNITY_STANDALONE_WIN || UNITY_EDITOR
		if (videoPlayer != null)
		{
			if (videoPlayer.isPlaying)
			{
				videoPlayer.Stop();
			}
			if (videoAudioSource != null)
			{
				videoAudioSource.Stop();
			}
		}
#endif
		OnStop();
	}

#if UNITY_STANDALONE_WIN || UNITY_EDITOR
	private void OnVideoError(VideoPlayer source, string message)
	{
		videoError = true;
		Debug.LogError("VideoPlayer error: " + message);
	}

	private IEnumerator PlayViaUnityVideoPlayer()
	{
		CameraBehaviour.Instance.FadeOut(0f);
		string path = cutsceneType.Mp4PathSD;
		if (path.Length == 0)
		{
			path = cutsceneType.Mp4PathHD;
		}
#if UNITY_EDITOR
		string fullPath = Path.GetFullPath(Path.Combine(Path.Combine(Application.dataPath, "Resources"), path));
#else
		string fullPath = Path.GetFullPath(Path.Combine(Application.streamingAssetsPath, path));
#endif
		if (videoAudioSource != null)
		{
			videoAudioSource.volume = SettingsSave.MAX_SFX_VOLUME;
		}
		videoPlayer.source = VideoSource.Url;
		videoPlayer.url = fullPath;
		Debug.Log("VideoPlayer.Path: " + videoPlayer.url);
		videoPlayer.Prepare();
		while (!videoPlayer.isPrepared && !stopped && !videoError)
		{
			yield return null;
		}
		if (stopped || videoError)
		{
			if (!stopped)
			{
				OnStop();
			}
			yield break;
		}
		videoPlayer.Play();
		while (!videoPlayer.isPlaying && !stopped && !videoError)
		{
			yield return null;
		}
		if (stopped || videoError)
		{
			if (!stopped)
			{
				OnStop();
			}
			yield break;
		}
		started = true;
		EnableSubtitles();
		for (int i = 0; i < 8 && !stopped; i++)
		{
			yield return null;
		}
		if (stopped)
		{
			yield break;
		}
		CameraBehaviour.Instance.FadeIn(0f);
		try
		{
			Renderer component = GetComponent<Renderer>();
			if (component != null)
			{
				component.enabled = true;
			}
		}
		catch (Exception)
		{
		}
		if (cutsceneCamera != null)
		{
			cutsceneCamera.enabled = true;
		}
	}
#elif UNITY_WIIU
	private IEnumerator PlayViaWiiUMovieTexture()
	{
		CameraBehaviour.Instance.FadeOut(0f);
		string path = cutsceneType.Mp4PathSD;
		if (string.IsNullOrEmpty(path))
		{
			path = cutsceneType.Mp4PathHD;
		}
		string resourcePath = path;
		if (resourcePath.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase))
		{
			resourcePath = resourcePath.Substring(0, resourcePath.Length - 4);
		}
		movie = Resources.Load<MovieTexture>(resourcePath);
		if (movie == null)
		{
			Debug.LogWarning("Wii U cutscene MovieTexture missing: " + resourcePath);
			OnStop();
			yield break;
		}
		Renderer component = GetComponent<Renderer>();
		if (component != null)
		{
			component.material.mainTexture = movie;
			component.enabled = true;
		}
		movie.Play();
		float playStartTime = Time.realtimeSinceStartup;
		while (!movie.isPlaying && !stopped && Time.realtimeSinceStartup - playStartTime < 3f)
		{
			yield return null;
		}
		if (stopped)
		{
			yield break;
		}
		if (!movie.isPlaying)
		{
			Debug.LogWarning("Wii U cutscene MovieTexture could not start: " + resourcePath);
			OnStop();
			yield break;
		}
		started = true;
		OnMovieStartPlaying();
		if (cutsceneType.SoundType != null)
		{
			audioSourceSession = cutsceneType.SoundType.PlayStationary3DSoundClip(base.transform.position);
			if (audioSourceSession != null)
			{
				audioSourceSession.GlobalMute(false);
			}
		}
		else
		{
			GetComponent<AudioSource>().clip = movie.audioClip;
			GetComponent<AudioSource>().Play();
		}
		if (cutsceneCamera != null)
		{
			cutsceneCamera.enabled = true;
		}
	}
#else
	private IEnumerator PlayViaUniversalMediaPlayer()
	{
		CameraBehaviour.Instance.FadeOut(0f);
		string path = cutsceneType.Mp4PathSD;
		if (path.Length == 0)
		{
			path = cutsceneType.Mp4PathHD;
		}
		universalMediaPlayer.Path = Application.streamingAssetsPath + "/" + path;
		Debug.Log("universalMediaPlayer.Path: " + universalMediaPlayer.Path);
		universalMediaPlayer.enabled = true;
		universalMediaPlayer.Prepare();
		while (!universalMediaPlayer.IsReady)
		{
			yield return null;
		}
		universalMediaPlayer.Play();
		started = true;
		while (!universalMediaPlayer.IsPlaying)
		{
			yield return null;
		}
		universalMediaPlayer.Volume = SettingsSave.MAX_SFX_VOLUME * 100f;
		EnableSubtitles();
		for (int i = 0; i < 8; i++)
		{
			yield return null;
		}
		CameraBehaviour.Instance.FadeIn(0f);
		try
		{
			if (GetComponent<Renderer>() != null)
			{
				GetComponent<Renderer>().enabled = true;
			}
		}
		catch (Exception)
		{
		}
		if (cutsceneCamera != null)
		{
			cutsceneCamera.enabled = true;
		}
	}
#endif

	private IEnumerator PlayViaMovieTextureRoutined()
	{
		GetComponent<Renderer>().enabled = false;
		string path = cutsceneType.OgvPathSD;
		if (path.Length == 0 && cutsceneType.OgvPathHD.Length > 0)
		{
			path = cutsceneType.OgvPathHD;
		}
		if (pcVideoViaWWW)
		{
			string filePath = "file://" + Path.Combine(Application.streamingAssetsPath, path);
			WWW www = new WWW(filePath);
			movie = www.GetMovieTexture();
			if (movie == null)
			{
				Debug.LogWarning("movie is missing!");
			}
			while (!movie.isReadyToPlay)
			{
				yield return null;
			}
		}
		else
		{
			Debug.Log("load movie at: " + path);
			movie = Resources.Load<MovieTexture>(path);
			if (movie == null)
			{
				Debug.LogWarning("movie is missing!");
			}
		}
		GetComponent<Renderer>().enabled = true;
		GetComponent<Renderer>().material.mainTexture = movie;
		if (cutsceneType.SoundType == null)
		{
			GetComponent<AudioSource>().clip = movie.audioClip;
		}
		OnMovieStartPlaying();
		movie.Play();
		started = true;
		CameraBehaviour.Instance.FadeIn(0f);
		if (cutsceneType.SoundType != null)
		{
			audioSourceSession = cutsceneType.SoundType.PlayStationary3DSoundClip(base.transform.position);
			audioSourceSession.GlobalMute(false);
		}
		else
		{
			GetComponent<AudioSource>().Play();
		}
	}

	private void LateUpdate()
	{
		if (!invokedVideoPlay && startRealTime > 0f && Time.realtimeSinceStartup - startRealTime >= delay && !LoadingGameState.LoadingScreenVisible)
		{
			Play();
		}
	}

	private void Update()
	{
		float timeElapsed = -1f;
		if (started && movie != null && !movie.isPlaying)
		{
			OnStop();
		}
#if UNITY_STANDALONE_WIN || UNITY_EDITOR
		if (started && videoPlayer != null && !videoPlayer.isPlaying)
		{
			OnStop();
			return;
		}
#else
		if (started && universalMediaPlayer != null && (float)universalMediaPlayer.Time > 1000f && !universalMediaPlayer.IsPlaying)
		{
			OnStop();
		}
#endif
		if (playSubtitles != null)
		{
			playSubtitles.Update(timeElapsed);
		}
		UpdateSkipLabel();
	}

	private void OnStop()
	{
		if (stopped)
		{
			return;
		}
		stopped = true;
		if (audioSourceSession != null)
		{
			audioSourceSession.Stop();
			audioSourceSession = null;
		}
		if (movie != null && movie.isPlaying)
		{
			movie.Stop();
		}
		for (int i = 0; i < disabledRenderers.Count; i++)
		{
			Renderer renderer = disabledRenderers[i];
			if (renderer != null)
			{
				renderer.enabled = true;
			}
		}
		disabledRenderers.Clear();
		if (audioListener != null)
		{
			audioListener.enabled = false;
			mainCamera.GetComponent<AudioListener>().enabled = true;
			mainCamera.cullingMask = mainCameraCullingMask;
		}
#if UNITY_STANDALONE_WIN || UNITY_EDITOR
		if (videoPlayer != null)
		{
			videoPlayer.Stop();
			videoPlayer.targetMaterialRenderer = null;
		}
		if (videoAudioSource != null)
		{
			videoAudioSource.Stop();
		}
#elif !UNITY_WIIU
		if (universalMediaPlayer != null)
		{
			universalMediaPlayer.Stop();
			UnityEngine.Object.Destroy(universalMediaPlayer.gameObject);
		}
#endif
		if (playSubtitles != null)
		{
			playSubtitles.Stop();
			playSubtitles = null;
			subtitleLabel.text = string.Empty;
			subtitleLabel = null;
		}
		if (skipLabel != null)
		{
			skipLabel.gameObject.SetActive(false);
		}
		if (levelGameState != null)
		{
			Time.timeScale = levelGameState.NormalTimeScale;
		}
		else
		{
			Time.timeScale = 1f;
		}
		if (CameraBehaviour.Instance != null)
		{
			CameraBehaviour.Instance.FadeIn(0f);
		}
		if (levelActionAfter != null)
		{
			levelActionAfter.DoAction(trigger);
		}
		if (levelGameState != null)
		{
			levelGameState.OnStopCutscene(this);
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void ShowSkipLabel(Hero hero)
	{
		skipLabelEnabledTime = Time.realtimeSinceStartup;
		string empty = string.Empty;
		if (skipLabel == null)
		{
			skipLabel = UIManager.Instance.FindLabel(UIManager.Instance.FindWindowRoot("Cutscenes"), "SkipMessage");
			if (skipLabel == null)
			{
				return;
			}
		}
		empty = " " + Language.Get("TO_SKIP_CUTSCENE");
		skipLabel.text = Data.FontButtons.WIIU.BBtn + empty;
		skipLabel.gameObject.SetActive(true);
	}

	private void UpdateSkipLabel()
	{
		if (skipLabel != null && skipLabel.gameObject.activeSelf)
		{
			Color color = skipLabel.color;
			color.a = 1f;
			if (Time.realtimeSinceStartup - skipLabelEnabledTime >= 2.5f)
			{
				float num = Time.realtimeSinceStartup - skipLabelEnabledTime - 2.5f;
				color.a = Mathf.Lerp(1f, 0f, num * 4f);
			}
			skipLabel.color = color;
			if (skipLabel.color.a == 0f)
			{
				skipLabel.gameObject.SetActive(false);
			}
		}
	}

	public bool IsSkipLabelVisible()
	{
		bool result = false;
		if (skipLabel != null && skipLabel.gameObject.activeSelf && skipLabel.color.a > 0f)
		{
			result = true;
		}
		return result;
	}

	public void Pause(bool paused)
	{
	}
}
