using System;
using UnityEngine;

public class Analytics : MonoBehaviour
{
	private const string disableAnalyticsByUserOptOutPrefKey = "GoogleUniversalAnalytics_optOut";

	private string trackingID = "UA-XXXXXXX-Y";

	private string appName = "GGC";

	private string appVersion = "1.2.0";

	public string newLevelAnalyticsEventPrefix = "level-";

	public bool useHTTPS;

	public bool useOfflineCache = true;

	public bool sendSystemInfo = true;

	public bool sendExceptions = true;

	public bool sendExceptionsAlsoFromEditor;

	public static GoogleUniversalAnalytics gua;

	private static Analytics instance;

	private string sceneName = string.Empty;

	private string offlineCacheFileName = "GUA-offline-queue.dat";

	private string prevExceptionLogString = string.Empty;

	private string prevExceptionStrackTrace = string.Empty;

	public static Analytics Instance
	{
		get
		{
			return instance;
		}
	}

	private int getPOSIXTime()
	{
		return (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds;
	}

	public static void setPlayerPref_disableAnalyticsByUserOptOut(bool analyticsDisabled)
	{
		if (gua != null)
		{
			gua.analyticsDisabled = analyticsDisabled;
		}
		PlayerPrefs.SetInt("GoogleUniversalAnalytics_optOut", analyticsDisabled ? 1 : 0);
		PlayerPrefs.Save();
	}

	private void Awake()
	{
		if (Data.PS4_REGION == Data.PS4Region.SCEK || Data.PS4_REGION == Data.PS4Region.SCEJ)
		{
			trackingID = "UA-26276791-9";
		}
		else
		{
			trackingID = "UA-26276791-7";
		}
		if ((bool)instance)
		{
			UnityEngine.Object.DestroyImmediate(base.gameObject);
			return;
		}
		instance = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		string text = string.Empty;
		if (PlayerPrefs.HasKey("GoogleUniversalAnalytics_clientID"))
		{
			text = PlayerPrefs.GetString("GoogleUniversalAnalytics_clientID");
		}
		if (text.Length < 8 || !PlayerPrefs.HasKey("GoogleUniversalAnalytics_clientID"))
		{
			int num = SystemInfo.graphicsDeviceName.GetHashCode() ^ SystemInfo.graphicsDeviceVersion.GetHashCode() ^ SystemInfo.operatingSystem.GetHashCode() ^ SystemInfo.processorType.GetHashCode();
			text = getPOSIXTime().ToString("X8") + UnityEngine.Random.Range(0, int.MaxValue).ToString("x8") + num.ToString("X8");
			PlayerPrefs.SetString("GoogleUniversalAnalytics_clientID", text);
			PlayerPrefs.Save();
		}
		string offlineCacheFilePath = string.Empty;
		if (useOfflineCache && offlineCacheFileName != null && offlineCacheFileName.Length > 0)
		{
			offlineCacheFilePath = Application.persistentDataPath + '/' + offlineCacheFileName;
		}
		if (gua == null)
		{
			gua = GoogleUniversalAnalytics.Instance;
		}
		// Keep analytics off. Its startup WWW request crashes Cemu in UnityWebRequest (TransportCurl).
		gua.analyticsDisabled = true;
		gua.initialize(this, trackingID, text, appName, appVersion, useHTTPS, offlineCacheFilePath);
		gua.analyticsDisabled = true;
		if (!gua.analyticsDisabled)
		{
			gua.beginHit(GoogleUniversalAnalytics.HitType.Screenview);
			gua.addScreenResolution(Screen.currentResolution.width, Screen.currentResolution.height);
			gua.addViewportSize(Screen.width, Screen.height);
			gua.addScreenName(newLevelAnalyticsEventPrefix + Application.loadedLevelName);
			gua.sendHit();
			if (sendSystemInfo && (useOfflineCache || gua.internetReachable) && !PlayerPrefs.HasKey("GoogleUniversalAnalytics_SystemInfo_since_v001"))
			{
				sendSystemInfoEvent("SystemInfo_since_v001", "ScreenResolution", string.Empty + Screen.currentResolution.width + "x" + Screen.currentResolution.height);
				sendSystemInfoEvent("SystemInfo_since_v001", "ViewportSize", string.Empty + Screen.width + "x" + Screen.height);
				sendSystemInfoEvent("SystemInfo_since_v001", "ScreenDPI", ((int)Screen.dpi).ToString(), (int)Screen.dpi);
				sendSystemInfoEvent("SystemInfo_since_v001", "operatingSystem", SystemInfo.operatingSystem);
				sendSystemInfoEvent("SystemInfo_since_v001", "processorType", SystemInfo.processorType);
				sendSystemInfoEvent("SystemInfo_since_v001", "processorCount", SystemInfo.processorCount.ToString(), SystemInfo.processorCount);
				sendSystemInfoEvent("SystemInfo_since_v001", "systemMemorySize", (128 * (SystemInfo.systemMemorySize / 128)).ToString(), SystemInfo.systemMemorySize);
				sendSystemInfoEvent("SystemInfo_since_v001", "graphicsMemorySize", (16 * (SystemInfo.graphicsMemorySize / 16)).ToString(), SystemInfo.graphicsMemorySize);
				sendSystemInfoEvent("SystemInfo_since_v001", "graphicsDeviceName", SystemInfo.graphicsDeviceName);
				sendSystemInfoEvent("SystemInfo_since_v001", "graphicsDeviceVendor", SystemInfo.graphicsDeviceVendor);
				sendSystemInfoEvent("SystemInfo_since_v001", "graphicsDeviceID", SystemInfo.graphicsDeviceID.ToString(), SystemInfo.graphicsDeviceID);
				sendSystemInfoEvent("SystemInfo_since_v001", "graphicsDeviceVendorID", SystemInfo.graphicsDeviceVendorID.ToString(), SystemInfo.graphicsDeviceVendorID);
				sendSystemInfoEvent("SystemInfo_since_v001", "graphicsDeviceVersion", SystemInfo.graphicsDeviceVersion);
				sendSystemInfoEvent("SystemInfo_since_v001", "graphicsShaderLevel", SystemInfo.graphicsShaderLevel.ToString(), SystemInfo.graphicsShaderLevel);
				int num2 = 5000;
				if (SystemInfo.graphicsPixelFillrate < 40000)
				{
					num2 = 2000;
				}
				if (SystemInfo.graphicsPixelFillrate < 10000)
				{
					num2 = 1000;
				}
				else if (SystemInfo.graphicsPixelFillrate < 4000)
				{
					num2 = 500;
				}
				else if (SystemInfo.graphicsPixelFillrate < 1300)
				{
					num2 = 100;
				}
				else if (SystemInfo.graphicsPixelFillrate < 200)
				{
					num2 = 20;
				}
				else if (SystemInfo.graphicsPixelFillrate < 100)
				{
					num2 = 10;
				}
				sendSystemInfoEvent("SystemInfo_since_v001", "graphicsPixelFillrate", (num2 * (SystemInfo.graphicsPixelFillrate / num2)).ToString(), SystemInfo.graphicsPixelFillrate);
				sendSystemInfoEvent("SystemInfo_since_v001", "deviceType", SystemInfo.deviceType.ToString());
				sendSystemInfoEvent("SystemInfo_since_v001", "maxTextureSize", (512 * (SystemInfo.maxTextureSize / 512)).ToString(), SystemInfo.maxTextureSize);
				sendSystemInfoEvent("SystemInfo_since_v001", "supports3DTextures", (!SystemInfo.supports3DTextures) ? "no" : "yes", SystemInfo.supports3DTextures ? 1 : 0);
				sendSystemInfoEvent("SystemInfo_since_v001", "supportsComputeShaders", (!SystemInfo.supportsComputeShaders) ? "no" : "yes", SystemInfo.supportsComputeShaders ? 1 : 0);
				sendSystemInfoEvent("SystemInfo_since_v001", "supportsInstancing", (!SystemInfo.supportsInstancing) ? "no" : "yes", SystemInfo.supportsInstancing ? 1 : 0);
				sendSystemInfoEvent("SystemInfo_since_v001", "npotSupport", SystemInfo.npotSupport.ToString());
				sendSystemInfoEvent("SystemInfo_since_v001", "supportsShadows", (!SystemInfo.supportsShadows) ? "no" : "yes", SystemInfo.supportsShadows ? 1 : 0);
				sendSystemInfoEvent("SystemInfo_since_v001", "supportsRenderTextures", (!SystemInfo.supportsRenderTextures) ? "no" : "yes", SystemInfo.supportsRenderTextures ? 1 : 0);
				sendSystemInfoEvent("SystemInfo_since_v001", "supportedRenderTargetCount", SystemInfo.supportedRenderTargetCount.ToString(), SystemInfo.supportedRenderTargetCount);
				sendSystemInfoEvent("SystemInfo_since_v001", "deviceModel", SystemInfo.deviceModel);
				sendSystemInfoEvent("SystemInfo_since_v001", "supportsAccelerometer", (!SystemInfo.supportsAccelerometer) ? "no" : "yes", SystemInfo.supportsAccelerometer ? 1 : 0);
				sendSystemInfoEvent("SystemInfo_since_v001", "supportsGyroscope", (!SystemInfo.supportsGyroscope) ? "no" : "yes", SystemInfo.supportsGyroscope ? 1 : 0);
				sendSystemInfoEvent("SystemInfo_since_v001", "supportsLocationService", (!SystemInfo.supportsLocationService) ? "no" : "yes", SystemInfo.supportsLocationService ? 1 : 0);
				sendSystemInfoEvent("SystemInfo_since_v001", "supportsVibration", (!SystemInfo.supportsVibration) ? "no" : "yes", SystemInfo.supportsVibration ? 1 : 0);
				sendSystemInfoEvent("SystemInfo_since_v001", "supportsImageEffects", (!SystemInfo.supportsImageEffects) ? "no" : "yes", SystemInfo.supportsImageEffects ? 1 : 0);
				PlayerPrefs.SetInt("GoogleUniversalAnalytics_SystemInfo_since_v001", getPOSIXTime());
				PlayerPrefs.Save();
			}
		}
		if (sendExceptions && (!Application.isEditor || sendExceptionsAlsoFromEditor))
		{
			Application.RegisterLogCallback(Callback_HandleLog);
		}
	}

	private void Callback_HandleLog(string logString, string stackTrace, LogType type)
	{
		if (type != LogType.Log && type != LogType.Warning && (type == LogType.Error || type == LogType.Exception || type == LogType.Assert))
		{
			bool isFatal = type != LogType.Error;
			gua.cancelHit();
			if (!prevExceptionLogString.Equals(logString) || !prevExceptionStrackTrace.Equals(stackTrace))
			{
				gua.sendExceptionHit("(" + type.ToString() + ")" + logString + ":\n" + stackTrace, isFatal);
			}
			prevExceptionLogString = logString ?? string.Empty;
			prevExceptionStrackTrace = stackTrace ?? string.Empty;
		}
	}

	private void OnLevelWasLoaded(int level)
	{
		if (!sceneName.Equals(Application.loadedLevelName))
		{
			sceneName = Application.loadedLevelName;
			GoogleUniversalAnalytics googleUniversalAnalytics = GoogleUniversalAnalytics.Instance;
			googleUniversalAnalytics.sendAppScreenHit(newLevelAnalyticsEventPrefix + sceneName);
		}
	}

	private void OnDisable()
	{
		gua.closeOfflineCacheFile();
		if (sendExceptions && (!Application.isEditor || sendExceptionsAlsoFromEditor))
		{
			Application.RegisterLogCallback(null);
		}
	}

	private void Start()
	{
	}

	public static void changeScreen(string newScreenName)
	{
		gua.sendAppScreenHit(newScreenName);
	}

	public void sendSystemInfoEvent(string eventCategory, string eventAction, string eventLabel = null, int eventValue = -1)
	{
		if (!gua.analyticsDisabled)
		{
			gua.beginHit(GoogleUniversalAnalytics.HitType.Event);
			gua.addEventCategory(eventCategory);
			gua.addEventAction(eventAction);
			if (eventLabel != null)
			{
				gua.addEventLabel(eventLabel);
			}
			if (eventValue >= 0)
			{
				gua.addEventValue(eventValue);
			}
			gua.addNonInteractionHit();
			gua.sendHit();
		}
	}
}
