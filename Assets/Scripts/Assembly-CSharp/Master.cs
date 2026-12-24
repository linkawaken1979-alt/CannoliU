using System.Collections.Generic;
using UnityEngine;

public class Master : MonoBehaviour
{
	[HideInInspector]
	private GameState activeGameState;

	private FPS fps;

	private UILabel fpsLabel;

	private string overlayText;

#if UNITY_WIIU
	private int ramUsedMB;

	private int ramReservedMB;

	private int ramPeakMB;

	private int monoUsedMB;

	private int monoHeapMB;

	private int aliveEnemies;

	private int zombieLimitCount;

	private float nextRamUpdateTime;

	private float nextMinFpsResetTime;

	private int windowMinFps = int.MaxValue;

	private int displayMinFps;

	private int windowMaxFps;

	private int displayMaxFps;

	private int avgFpsFrames;

	private float avgFpsTime;

	private int displayAvgFps;

	private float smoothedFrameMs;

	private string hardwareLine;
#endif

	public static Collider2D[] colliderHits = new Collider2D[120];

	public static RaycastHit2D[] raycastHits = new RaycastHit2D[60];

	[HideInInspector]
	public int lastPreloadingNumber;

	public static List<RayLine> rayLines = new List<RayLine>();

	public void Awake()
	{
#if !UNITY_PS4
		LoadSettingsFromSafeFile();
#endif
#if UNITY_WIIU
		UnityEngine.WiiU.Core.homeMenuEnabled = true;
#endif
		WiiUOptions.ApplyQuality();
		MetricCollector.Init();
		Input.simulateMouseWithTouches = false;
		Cursor.visible = false;
		GameState.master = this;
		Application.LoadLevelAdditive("NGUI");
	}

	public void OnDrawGizmos()
	{
		foreach (RayLine rayLine in rayLines)
		{
			Gizmos.DrawRay(rayLine.startPos, rayLine.endPos - rayLine.startPos);
		}
	}

	public void Start()
	{
		if (Data.SCREEN_LOGGER_ENABLED)
		{
			GameObject gameObject = (GameObject)Object.Instantiate(Resources.Load("Prefabs/Misc/Logger"));
			Object.DontDestroyOnLoad(gameObject);
			gameObject.name = "Logger";
		}
		Language.Init();
		Language.SwitchLanguage(Language.LanguageNameToCode(Application.systemLanguage));
		UIManager.Instance.UpdateFontAtlas();
		Object.DontDestroyOnLoad(this);
		Object.DontDestroyOnLoad(GameObject.Find("Main Camera"));
		Object.DontDestroyOnLoad(GameObject.Find("UI Root"));
		if (!Data.FORCE_MOVIETEXTURE_CUTSCENES)
		{
		}
		UICamera[] array = Object.FindObjectsOfType<UICamera>();
		foreach (UICamera uICamera in array)
		{
			uICamera.useMouse = false;
			uICamera.useTouch = false;
			uICamera.useKeyboard = false;
			uICamera.useController = true;
		}
		WiiUOptions.ApplyFrameLimit();
		DisplayModeApply.NotifyChanged();
		Time.fixedDeltaTime = 1f / 60f;
		GameState.uiManager = UIManager.Instance;
		fpsLabel = GameObject.Find("FpsLabel").GetComponent<UILabel>();
		fps = new FPS();
#if UNITY_WIIU
		if (fpsLabel != null)
		{
			fpsLabel.overflowMethod = UILabel.Overflow.ShrinkContent;
			fpsLabel.maxLineCount = 1;
			fpsLabel.width = 1330;
			fpsLabel.fontSize = 14;
			UIAnchor fpsAnchor = fpsLabel.GetComponent<UIAnchor>();
			if (fpsAnchor != null)
			{
				fpsAnchor.pixelOffset = new Vector2(fpsAnchor.pixelOffset.x, -6f);
				fpsAnchor.Update();
			}
		}
#endif
		fpsLabel.enabled = WiiUOptions.ShowFps;
		InitializeCinput();
		Data.RegisterDualSenseBindings();
		LevelType levelType = Data.GetLevelType(Application.loadedLevel);
		if (levelType != null && levelType.SceneName != Application.loadedLevelName)
		{
			levelType = null;
		}
		PS4ProfileManager.Instance.Init();
		if (levelType != null && !levelType.IsCoopLevel && !levelType.IsVersusLevel)
		{
			ChangeGameStateWithLoadingScreen(new MainMenuGameState(true));
		}
		else
		{
			ChangeGameStateInstantly(new LevelGameState(levelType, Data.normalDifficultyType));
		}
		if (Data.STEAM_BUILD_ENABLED && SteamManager.Initialized)
		{
			Debug.Log("SteamManager.Initialized");
		}
	}

	public void Update()
	{
		activeGameState.Update();
		if (fpsLabel != null)
		{
			bool showFps = WiiUOptions.ShowFps && !IsCutscenePlaying();
			if (fpsLabel.enabled != showFps)
			{
				fpsLabel.enabled = showFps;
			}
		}
		if (fps != null && fpsLabel != null && fpsLabel.enabled)
		{
#if UNITY_WIIU
			float frameDeltaMs = Time.unscaledDeltaTime * 1000f;
			if (frameDeltaMs > 0f && frameDeltaMs < 1000f)
			{
				smoothedFrameMs = ((smoothedFrameMs <= 0f) ? frameDeltaMs : Mathf.Lerp(smoothedFrameMs, frameDeltaMs, 0.1f));
			}
			avgFpsFrames++;
			avgFpsTime += Time.unscaledDeltaTime;
			if (avgFpsTime >= 0.5f)
			{
				displayAvgFps = Mathf.RoundToInt((float)avgFpsFrames / avgFpsTime);
				avgFpsFrames = 0;
				avgFpsTime = 0f;
			}
#endif
			fps.Update();
			if (Time.frameCount % 5 == 0 && WiiUOptions.OverlayMode == WiiUOptions.OverlayFps)
			{
				string fpsText = "FPS " + fps.Framerate;
				if (fpsText != overlayText)
				{
					overlayText = fpsText;
					fpsLabel.text = fpsText;
				}
			}
			else if (Time.frameCount % 5 == 0)
			{
#if UNITY_WIIU
				if (Time.unscaledTime >= nextRamUpdateTime)
				{
					nextRamUpdateTime = Time.unscaledTime + 0.5f;
					ramUsedMB = (int)(UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() >> 20);
					ramReservedMB = (int)(UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong() >> 20);
					monoUsedMB = (int)(UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong() >> 20);
					monoHeapMB = (int)(UnityEngine.Profiling.Profiler.GetMonoHeapSizeLong() >> 20);
					aliveEnemies = Unit.CountAliveEnemyAI();
					zombieLimitCount = WiiUOptions.ZombieLimitCount;
					if (ramUsedMB > ramPeakMB)
					{
						ramPeakMB = ramUsedMB;
					}
					if (string.IsNullOrEmpty(hardwareLine))
					{
						string cpu = SystemInfo.processorType;
						if (string.IsNullOrEmpty(cpu))
						{
							cpu = "CPU";
						}
						string gpu = SystemInfo.graphicsDeviceName;
						if (string.IsNullOrEmpty(gpu))
						{
							gpu = "GPU";
						}
						hardwareLine = "CPU " + Truncate(cpu, 16) + " x" + SystemInfo.processorCount + " GPU " + Truncate(gpu, 16) + " " + SystemInfo.graphicsMemorySize + "MB";
					}
					if (Time.unscaledTime >= nextMinFpsResetTime)
					{
						nextMinFpsResetTime = Time.unscaledTime + 5f;
						if (windowMinFps != int.MaxValue)
						{
							displayMinFps = windowMinFps;
						}
						windowMinFps = int.MaxValue;
						displayMaxFps = windowMaxFps;
						windowMaxFps = 0;
					}
					if (fps.Framerate > 0 && fps.Framerate < windowMinFps)
					{
						windowMinFps = fps.Framerate;
					}
					if (fps.Framerate > windowMaxFps)
					{
						windowMaxFps = fps.Framerate;
					}
				}
				int minFps = ((windowMinFps < displayMinFps) ? windowMinFps : displayMinFps);
				if (minFps == int.MaxValue)
				{
					minFps = 0;
				}
				int maxFps = ((windowMaxFps > displayMaxFps) ? windowMaxFps : displayMaxFps);
				int preset = WiiUOptions.PerformancePreset;
				string presetName = ((preset == WiiUOptions.PerformanceFast) ? "Fast" : ((preset == WiiUOptions.PerformanceBalanced) ? "Balanced" : ((preset == WiiUOptions.PerformanceQuality) ? "Quality" : "Custom")));
				int effectsQuality = WiiUOptions.EffectsQuality;
				string effectsName = ((effectsQuality == WiiUOptions.EffectsLow) ? "Low" : ((effectsQuality == WiiUOptions.EffectsNormal) ? "Normal" : "High"));
				int textureQuality = WiiUOptions.TextureQuality;
				string textureName = ((textureQuality == WiiUOptions.TextureFull) ? "Full" : ((textureQuality == WiiUOptions.TextureHalf) ? "Half" : ((textureQuality == WiiUOptions.TextureQuarter) ? "Quarter" : "Eighth")));
				string enemiesText = aliveEnemies + ((zombieLimitCount > 0) ? ("/" + zombieLimitCount) : string.Empty);
				string text = "FPS " + fps.Framerate + " avg " + displayAvgFps + " min " + minFps + " max " + maxFps
					+ " | " + smoothedFrameMs.ToString("0.0") + "ms  Script " + WiiUFrameTimer.LastMs.ToString("0.0") + "ms"
					+ " | RAM " + ramUsedMB + "/" + ramReservedMB + "MB peak " + ramPeakMB + " Heap " + monoUsedMB + "/" + monoHeapMB + "MB"
					+ " | E " + enemiesText + " " + presetName + " FX " + effectsName + " TX " + textureName + " " + WiiUOptions.FrameLimit + "fps"
					+ " | " + hardwareLine;
				if (text != overlayText)
				{
					overlayText = text;
					fpsLabel.text = text;
				}
#else
				int preset = WiiUOptions.PerformancePreset;
				string presetName = ((preset == WiiUOptions.PerformanceFast) ? "Fast" : ((preset == WiiUOptions.PerformanceBalanced) ? "Balanced" : ((preset == WiiUOptions.PerformanceQuality) ? "Quality" : "Custom")));
				int effectsQuality = WiiUOptions.EffectsQuality;
				string effectsName = ((effectsQuality == WiiUOptions.EffectsLow) ? "Low" : ((effectsQuality == WiiUOptions.EffectsNormal) ? "Normal" : "High"));
				int textureQuality = WiiUOptions.TextureQuality;
				string textureName = ((textureQuality == WiiUOptions.TextureFull) ? "Full" : ((textureQuality == WiiUOptions.TextureHalf) ? "Half" : ((textureQuality == WiiUOptions.TextureQuarter) ? "Quarter" : "Eighth")));
				int zombieLimitCount = WiiUOptions.ZombieLimitCount;
				int aliveEnemies = Unit.CountAliveEnemyAI();
				string enemiesText = aliveEnemies + ((zombieLimitCount > 0) ? ("/" + zombieLimitCount) : string.Empty);
				string text = "FPS " + fps.Framerate + " | E " + enemiesText + " " + presetName + " FX " + effectsName + " TX " + textureName + " " + WiiUOptions.FrameLimit + "fps";
				if (text != overlayText)
				{
					overlayText = text;
					fpsLabel.text = text;
				}
#endif
			}
		}
		SoundManager.Instance.Update();
		if (Data.STEAM_BUILD_ENABLED && SteamManager.Initialized && SteamConnect.Instance.Allowed)
		{
			SteamConnect.Instance.Update();
		}
		Cursor.visible = false;
		PS4ProfileManager.Instance.Update();
		PS4SaveDataManager.Instance.Update();
	}

	private static bool IsCutscenePlaying()
	{
		return LevelGameState.Instance != null && LevelGameState.Instance.IsCutscenePlaying;
	}

	public void FixedUpdate()
	{
		Fire.OnFixedUpdate();
		activeGameState.FixedUpdate();
	}

	public void OnLevelWasLoaded(int level)
	{
#if UNITY_WIIU
		windowMinFps = int.MaxValue;
		displayMinFps = int.MaxValue;
		windowMaxFps = 0;
		displayMaxFps = 0;
		avgFpsFrames = 0;
		avgFpsTime = 0f;
		displayAvgFps = 0;
		smoothedFrameMs = 0f;
		nextMinFpsResetTime = Time.unscaledTime + 5f;
#endif
		DisplayModeApply.NotifyChanged();
		SoundManager.ClearClipCache();
		if (activeGameState != null)
		{
			activeGameState.OnLevelWasLoaded(level);
		}
	}

	private void LateUpdate()
	{
		Unit.FixDepths();
	}

#if UNITY_WIIU
	private static string Truncate(string text, int maxLength)
	{
		if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
		{
			return text;
		}
		return text.Substring(0, maxLength);
	}
#endif

	public AsyncOperation StartChangingGameState(GameState newGameState)
	{
		return newGameState.OnStateEnter();
	}

	public void FinishChangingGameState(GameState newGameState)
	{
		if (activeGameState != null)
		{
			activeGameState.OnStateExit();
		}
		activeGameState = newGameState;
	}

	public void ChangeGameStateInstantly(GameState newGameState)
	{
		if (activeGameState != null)
		{
			activeGameState.OnStateExit();
		}
		newGameState.OnStateEnter();
		activeGameState = newGameState;
	}

	public void ChangeGameStateWithLoadingScreen(GameState newGameState)
	{
		if (newGameState == null)
		{
			Debug.LogWarning("Trying to switch to a null state");
			return;
		}
		LoadingGameState loadingGameState = new LoadingGameState(activeGameState, newGameState);
		loadingGameState.OnStateEnter();
		activeGameState = loadingGameState;
	}

	public void OnApplicationPause(bool paused)
	{
		if (paused)
		{
		}
	}

	public void OnApplicationFocus(bool focusState)
	{
		if (activeGameState != null)
		{
			activeGameState.OnApplicationFocus(focusState);
		}
	}

	public void OnApplicationQuit()
	{
		if (activeGameState != null)
		{
			activeGameState.OnApplicationQuit();
		}
	}

	public void Preload(int number)
	{
		lastPreloadingNumber = number;
#if UNITY_WIIU
		// Keep the 1 GB Wii U memory budget free for the current scene.
		return;
#else
		GameObject target = (GameObject)Object.Instantiate(Resources.Load("Prefabs/Misc/Preload" + number), new Vector3(-500f, -500f, 0f), Quaternion.identity);
		Object.DontDestroyOnLoad(target);
#endif
	}

	private void InitializeCinput()
	{
		cInput.Init();
		cInput.allowDuplicates = true;
		int num = 5;
		if (!PlayerPrefs.HasKey("cInputVersion") || (PlayerPrefs.HasKey("cInputVersion") && PlayerPrefs.GetInt("cInputVersion") != num))
		{
			Data.ResetControllerKeybindings();
			PlayerPrefs.SetInt("cInputVersion", num);
			PlayerPrefs.SetInt("dualsenseBindingVersion", 1);
		}
	}

	public static void UpdateTextLanguage()
	{
		UITranslatable[] array = Object.FindObjectsOfType<UITranslatable>();
		foreach (UITranslatable uITranslatable in array)
		{
			uITranslatable.UpdateText();
		}
	}

	public static void LoadSettingsFromSafeFile()
	{
		if (!AdvancedPlayerPrefs.LoadMainSave())
		{
			AdvancedPlayerPrefs.LoadBackupSave();
		}
		SettingsSave.Load();
		Stats.Load();
		AchievementManager.Instance.Load();
	}

	private void InitScreenResolutionForPC()
	{
		if (Data.CONVENTION_DEMO || SettingsSave.currentResolution != -1)
		{
			return;
		}
		int num = 99999;
		int num2 = 99999;
		for (int i = 0; i < Data.screenResolutionTypes.Length; i++)
		{
			int num3 = Mathf.Abs(Data.screenResolutionTypes[i].Width - Screen.width);
			int num4 = Mathf.Abs(Data.screenResolutionTypes[i].Height - Screen.height);
			if (num4 <= num && num3 <= num2)
			{
				num = num4;
				num2 = num3;
				SettingsSave.currentResolution = i;
			}
		}
		SettingsSave.WriteSaveSettingsFileToPlayerPrefs();
		Screen.fullScreen = SettingsSave.fullscreenEnabled;
		SettingsSave.UpdateScreenResolution();
	}
}
