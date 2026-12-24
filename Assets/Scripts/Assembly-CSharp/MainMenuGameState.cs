using System.Collections;
using UnityEngine;

public class MainMenuGameState : GameState
{
	private Vector3 baseCameraPosition = default(Vector3);

	private Vector3 startCameraPosition = default(Vector3);

	private Vector3 nextCameraPosition = default(Vector3);

	private static float CAMERA_PARALLAX_MOVE_SPEED = 0.1f;

	private float cameraParallaxMaxMoveDistance = 0.45f;

	private float cameraMoveTimer;

	public static bool cameraParallaxEnabled;

	public static int selectedLevelIndex;

	private UIWindow introWindow;

	private bool startWithEngagingPressAnyKey;

	public static MainMenuGameState Instance { get; set; }

	public MainMenuGameState(bool startWithEngagingPressAnyKey = false)
	{
		this.startWithEngagingPressAnyKey = startWithEngagingPressAnyKey;
		Instance = this;
	}

	public override AsyncOperation OnStateEnter()
	{
		Camera.main.transform.position = new Vector3(0f, 1f, -1f);
		CameraBehaviour.Instance.ChangeOrthographicSize(5.75f, false);
		IntroWindow.State startState = IntroWindow.State.SKIP_LOGOS;
		if (startWithEngagingPressAnyKey)
		{
			startState = IntroWindow.State.LOGO_GGC;
		}
		introWindow = new IntroWindow(startState);
		GameObject gameObject = GameObject.Find("logoVAF");
		if (gameObject != null)
		{
			GameState.master.StartCoroutine(DelayedDestroyStartupSplashScreenLogo(gameObject, 10));
		}
		return Application.LoadLevelAsync("MainMenu");
	}

	private IEnumerator DelayedDestroyStartupSplashScreenLogo(GameObject startupSplashScreen, int waitFrames)
	{
		for (int i = 0; i < waitFrames; i++)
		{
			yield return null;
		}
		Object.Destroy(startupSplashScreen);
	}

	public override void OnStateExit()
	{
		base.OnStateExit();
		AudioZone[] array = Object.FindObjectsOfType<AudioZone>();
		AudioZone[] array2 = array;
		foreach (AudioZone audioZone in array2)
		{
			audioZone.StopAllAudio(true);
			Object.Destroy(audioZone.gameObject);
		}
		LevelGameState.StopShakeCameraImediate();
		CameraBehaviour.Instance.ChangeVignettingState(CameraBehaviour.VignettingState.FADING_OUT, true);
		CameraBehaviour.Instance.EnableVignetting(false);
	}

	public override void OnLevelWasLoaded(int level)
	{
		LevelGameState levelGameState = new LevelGameState(Data.normalDifficultyType);
		levelGameState.OnLevelWasLoaded(Application.loadedLevel);
	}

	public override void Update()
	{
		base.Update();
		GameState.uiManager.Update();
		if (!Application.isLoadingLevel)
		{
			if (introWindow != null)
			{
				introWindow.Update();
			}
			if (cameraParallaxEnabled)
			{
				MoveCameraHorizontal();
			}
			NoUserSignedInHandler();
		}
	}

	private void MoveCameraHorizontal()
	{
		if (nextCameraPosition == default(Vector3) || cameraMoveTimer == 1f)
		{
			if (baseCameraPosition == default(Vector3))
			{
				baseCameraPosition = Camera.main.transform.position;
			}
			cameraMoveTimer = 0f;
			Vector3 vector = Random.insideUnitSphere * cameraParallaxMaxMoveDistance;
			nextCameraPosition = baseCameraPosition + new Vector3(vector.x, vector.y, 0f);
			startCameraPosition = Camera.main.transform.position;
		}
		cameraMoveTimer += Time.deltaTime * CAMERA_PARALLAX_MOVE_SPEED;
		cameraMoveTimer = Mathf.Clamp01(cameraMoveTimer);
		Camera.main.transform.position = Mathfx.Hermite(startCameraPosition, nextCameraPosition, cameraMoveTimer);
	}

	public void OnNewGame(LevelType nextLevelType)
	{
		DifficultyType difficultyType = Data.DifficultyTypeId2Object(DifficultyWindow.DifficultyIndex);
		LevelSave levelSave = ((!nextLevelType.IsCoopLevel) ? SaveLoad.GetVersusSave(nextLevelType) : SaveLoad.GetBaseChapterSelectSave(nextLevelType, difficultyType));
		levelSave.difficultyType = difficultyType;
		if (nextLevelType.IsCoopLevel)
		{
			SaveLoad.SaveLevelCheckpoint(levelSave);
		}
		MetricCollector.OnNewGame(difficultyType);
		GameState.master.ChangeGameStateWithLoadingScreen(new LevelGameState(levelSave, difficultyType));
	}

	private void NoUserSignedInHandler()
	{
	}

	private void OnMainUserChangedHandler()
	{
		if (introWindow != null && !introWindow.visible)
		{
			LoadIntroWindow(IntroWindow.State.LOGO_GGC, false);
		}
	}

	private void OnConnectedStorageSyncFailed()
	{
		if (introWindow != null && !introWindow.visible)
		{
			LoadIntroWindow(IntroWindow.State.LOGO_GGC, false);
		}
	}

	private void OnConnectedStorageSyncReady()
	{
	}

	private void LoadIntroWindow(IntroWindow.State state, bool hideMessageWindow)
	{
		VersusSettings.Instance.Reset();
		PlayerContainerManager.Instance.ResetPlayerContainers();
	}
}
