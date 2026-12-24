using UnityEngine;
#if UNITY_WIIU
using UnityEngine.WiiU;
#endif

public class DisplayModeApply : MonoBehaviour
{
	private static DisplayModeApply instance;

#if UNITY_WIIU
	// Show the TV picture on the GamePad with output mirroring instead of a second scene render.
	private const bool UseGamePadMirror = true;
#endif

	private Camera tvCover;

	private Camera padGame;

	private Camera padUi;

	private Camera cachedUiSource;

	private int lastMode = -1;

	private bool padShowsGame;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Boot()
	{
		GameObject go = new GameObject("DisplayModeApply");
		Object.DontDestroyOnLoad(go);
		instance = go.AddComponent<DisplayModeApply>();
	}

	public static void NotifyChanged()
	{
		if (instance != null)
		{
			instance.lastMode = -1;
			instance.Apply();
		}
	}

	public static void RegisterAudioSource(AudioSource source)
	{
#if UNITY_WIIU
		if (source != null)
		{
			AssignAudioOutput(source, GetAudioOutput(WiiUOptions.DisplayMode));
		}
#endif
	}

	private void Update()
	{
		Apply();
	}

	private void LateUpdate()
	{
		if (lastMode >= 0 && padShowsGame)
		{
			FollowMainCamera();
			FollowUiCamera(true);
		}
	}

	private void Apply()
	{
		int current = WiiUOptions.DisplayMode;
		if (current == lastMode)
		{
			return;
		}
		lastMode = current;
#if UNITY_WIIU
		ApplyAudio(current);
#endif
		ApplyDisplay(current);
	}

#if UNITY_WIIU
	private static AudioOutput GetAudioOutput(int mode)
	{
		switch (mode)
		{
		case WiiUOptions.DisplayTVOnly:
			return AudioOutput.TV;
		case WiiUOptions.DisplayGamePadOnly:
			return AudioOutput.GamePad;
		default:
			return AudioOutput.TV | AudioOutput.GamePad;
		}
	}

	private static void ApplyAudio(int mode)
	{
		AudioOutput output = GetAudioOutput(mode);
		try
		{
			AudioSourceOutput.SetMainAudioOutput(output);
		}
		catch (System.Exception ex)
		{
			Debug.LogWarning("SetMainAudioOutput failed: " + ex.Message);
		}
		AudioSource[] sources = Object.FindObjectsOfType<AudioSource>();
		for (int i = 0; i < sources.Length; i++)
		{
			AssignAudioOutput(sources[i], output);
		}
	}

	private static void AssignAudioOutput(AudioSource source, AudioOutput output)
	{
		if (source == null)
		{
			return;
		}
		try
		{
			AudioSourceOutput.AssignExclusively(source, output);
		}
		catch (System.Exception ex)
		{
			Debug.LogWarning("AssignExclusively failed: " + ex.Message);
		}
	}

	private static void ApplyOutputMirror(bool mirrorOn)
	{
		try
		{
			if (mirrorOn)
			{
				// GamePad shows the TV output. No second camera renders the scene.
				UnityEngine.WiiU.Core.gamePadSource = UnityEngine.WiiU.DisplayIndex.TV;
			}
			else
			{
				UnityEngine.WiiU.Core.gamePadSource = UnityEngine.WiiU.DisplayIndex.GamePad;
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogWarning("ApplyOutputMirror failed: " + ex.Message);
		}
	}
#endif

	private void ApplyDisplay(int mode)
	{
		// 0: TV + GamePad. Both screens show the game (GamePad mirrors the TV picture on Wii U).
		// 1: TV Only. The TV shows the game, the GamePad stays dark.
		// 2: GamePad Only. The TV is dark, the GamePad shows the game.
#if UNITY_WIIU
		bool mirrorOn = UseGamePadMirror && mode == WiiUOptions.DisplayTVAndGamePad;
		ApplyOutputMirror(mirrorOn);
		if (mirrorOn)
		{
			padShowsGame = false;
			SetEnabled(ref tvCover, false, "DisplayModeTvCover", 1000f);
			SetEnabled(ref padGame, false, "DisplayModePadGame", 0f);
			FollowUiCamera(false);
			return;
		}
#endif
		bool tvBlack = mode == WiiUOptions.DisplayGamePadOnly;
		bool padOn = mode != WiiUOptions.DisplayTVOnly;
		padShowsGame = padOn;
		SetEnabled(ref tvCover, tvBlack, "DisplayModeTvCover", 1000f);
		SetEnabled(ref padGame, padOn, "DisplayModePadGame", 0f);
		if (padOn)
		{
			FollowMainCamera();
			if (padUi == null)
			{
				padUi = CreateCamera("DisplayModePadUi", 0f);
			}
		}
		FollowUiCamera(padOn);
	}

	private void SetEnabled(ref Camera camera, bool on, string name, float depth)
	{
		if (!on)
		{
			if (camera != null)
			{
				camera.enabled = false;
			}
			return;
		}
		if (camera == null)
		{
			camera = CreateCamera(name, depth);
			if (name == "DisplayModeTvCover")
			{
				camera.targetDisplay = 0;
				camera.cullingMask = 0;
			}
			else
			{
				camera.targetDisplay = 1;
			}
		}
		camera.enabled = true;
	}

	private static Camera CreateCamera(string name, float depth)
	{
		GameObject go = new GameObject(name);
		Object.DontDestroyOnLoad(go);
		Camera camera = go.AddComponent<Camera>();
		camera.clearFlags = CameraClearFlags.SolidColor;
		camera.backgroundColor = Color.black;
		camera.depth = depth;
		camera.allowMSAA = false;
		camera.allowHDR = false;
		camera.targetDisplay = 1;
		return camera;
	}

	private void FollowMainCamera()
	{
		Camera main = Camera.main;
		if (main == null || padGame == null)
		{
			return;
		}
		padGame.transform.position = main.transform.position;
		padGame.transform.rotation = main.transform.rotation;
		padGame.fieldOfView = main.fieldOfView;
		padGame.orthographic = main.orthographic;
		padGame.orthographicSize = main.orthographicSize;
		padGame.nearClipPlane = main.nearClipPlane;
		padGame.farClipPlane = main.farClipPlane;
		padGame.cullingMask = main.cullingMask;
		padGame.clearFlags = main.clearFlags;
		padGame.backgroundColor = main.backgroundColor;
		padGame.targetDisplay = 1;
	}

	private void FollowUiCamera(bool on)
	{
		if (!on)
		{
			if (padUi != null)
			{
				padUi.enabled = false;
			}
			return;
		}
		if (cachedUiSource == null || !cachedUiSource.enabled)
		{
			cachedUiSource = null;
			UICamera[] all = Object.FindObjectsOfType<UICamera>();
			Camera bestCamera = null;
			float best = float.MinValue;
			for (int i = 0; i < all.Length; i++)
			{
				Camera candidate = all[i].GetComponent<Camera>();
				if (candidate != null && candidate.enabled && candidate.depth >= best)
				{
					best = candidate.depth;
					bestCamera = candidate;
				}
			}
			cachedUiSource = bestCamera;
		}
		Camera source = cachedUiSource;
		if (source == null)
		{
			if (padUi != null)
			{
				padUi.enabled = false;
			}
			return;
		}
		if (padUi == null)
		{
			padUi = CreateCamera("DisplayModePadUi", 0f);
		}
		padUi.CopyFrom(source);
		padUi.targetTexture = null;
		padUi.clearFlags = CameraClearFlags.Depth;
		padUi.depth = source.depth + 0.5f;
		padUi.targetDisplay = 1;
		padUi.enabled = true;
	}

	private void OnDisable()
	{
		if (tvCover != null)
		{
			tvCover.enabled = false;
		}
		if (padGame != null)
		{
			padGame.enabled = false;
		}
		if (padUi != null)
		{
			padUi.enabled = false;
		}
	}
}
