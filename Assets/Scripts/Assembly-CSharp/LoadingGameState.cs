using System.Collections;
using UnityEngine;

public class LoadingGameState : GameState
{
	private enum State
	{
		INITIAL = 0,
		WAITING_TO_ENTER_NEXT_STATE = 1,
		LOADING_EMPTY_SCENE = 2,
		WAITING_FOR_ASYNC_OPERATION = 3,
		WAITING_FOR_LEVELSTATE_INITED = 4,
		UNLOADING_OLD_ASSETS = 5,
		DONE = 6
	}

	public static bool LoadingScreenVisible;

	private GameObject loadingTexture;

	private GameObject loadingCircle;

	private GameState nextGameState;

	private GameState previousGameState;

	private int enterFrameCount;

	private AsyncOperation asyncOperation;

	private AsyncOperation unloadOperation;

	private bool levelWasLoaded;

	private int loadedLevel;

	private int currentLoadingScreenIndex;

	private State state;

	public LoadingGameState(GameState previousGameState, GameState nextGameState)
	{
		this.previousGameState = previousGameState;
		this.nextGameState = nextGameState;
		ChangeState(State.WAITING_TO_ENTER_NEXT_STATE);
	}

	public override AsyncOperation OnStateEnter()
	{
		LoadingScreenVisible = true;
		LoadLoadingScreen();
		enterFrameCount = Time.frameCount;
		if (previousGameState != null)
		{
			previousGameState.OnStateExit();
		}
		return null;
	}

	public override void OnLevelWasLoaded(int level)
	{
		if (level != Data.emptyLevel.Id)
		{
			levelWasLoaded = true;
			loadedLevel = level;
		}
	}

	public override void Update()
	{
		if (state == State.WAITING_TO_ENTER_NEXT_STATE)
		{
			if (enterFrameCount != Time.frameCount)
			{
				ChangeState(State.LOADING_EMPTY_SCENE);
			}
		}
		else if (state == State.LOADING_EMPTY_SCENE)
		{
			previousGameState = null;
#if UNITY_WIIU
			asyncOperation = GameState.master.StartChangingGameState(nextGameState);
			ChangeState(State.WAITING_FOR_ASYNC_OPERATION);
#else
			System.GC.Collect();
			unloadOperation = Resources.UnloadUnusedAssets();
			ChangeState(State.UNLOADING_OLD_ASSETS);
#endif
		}
		else if (state == State.UNLOADING_OLD_ASSETS)
		{
			if (unloadOperation == null || unloadOperation.isDone)
			{
				unloadOperation = null;
				asyncOperation = GameState.master.StartChangingGameState(nextGameState);
				ChangeState(State.WAITING_FOR_ASYNC_OPERATION);
			}
		}
		else if (state == State.WAITING_FOR_ASYNC_OPERATION)
		{
			if (asyncOperation == null || asyncOperation.isDone)
			{
				if (levelWasLoaded)
				{
					nextGameState.OnLevelWasLoaded(loadedLevel);
				}
				if (nextGameState.GetType() == typeof(LevelGameState))
				{
					ChangeState(State.WAITING_FOR_LEVELSTATE_INITED);
				}
				else
				{
					ChangeState(State.DONE);
				}
			}
		}
		else if (state == State.WAITING_FOR_LEVELSTATE_INITED && nextGameState is LevelGameState && ((LevelGameState)nextGameState).CurrentState != LevelGameState.State.INITIAL)
		{
			ChangeState(State.DONE);
		}
	}

	private IEnumerator DelayedDestroyLoadingTexture()
	{
		yield return null;
		DestroyLoadingTexture();
	}

	private void DestroyLoadingTexture()
	{
		LoadingScreenVisible = false;
		Object.DestroyImmediate(loadingTexture);
		loadingTexture = null;
		Object.DestroyImmediate(loadingCircle);
		loadingCircle = null;
	}

	public override void OnStateExit()
	{
	}

	private void ChangeState(State newState)
	{
		switch (newState)
		{
		case State.LOADING_EMPTY_SCENE:
			Application.LoadLevel(Data.emptyLevel.Id);
			break;
		case State.WAITING_TO_ENTER_NEXT_STATE:
			Time.timeScale = 0f;
			break;
		case State.DONE:
			GameState.master.FinishChangingGameState(nextGameState);
			GameState.master.StartCoroutine(DelayedDestroyLoadingTexture());
			Time.timeScale = LevelGameState.Instance.NormalTimeScale;
			break;
		}
		state = newState;
	}

	private void LoadLoadingScreen()
	{
		currentLoadingScreenIndex = Random.Range(0, 7);
		if (loadingTexture == null)
		{
			loadingTexture = (GameObject)Object.Instantiate(Resources.Load("Prefabs/UI/LoadingScreen"), new Vector3(0f, 1000f, 0f), Quaternion.identity);
			Object.DontDestroyOnLoad(loadingTexture);
			loadingCircle = (GameObject)Object.Instantiate(Resources.Load("Prefabs/UI/LoadingCircle"), new Vector3(0f, 999f, 0f), Quaternion.identity);
			Object.DontDestroyOnLoad(loadingCircle);
			GameState.master.StartCoroutine(UpdateLoadingCircle());
		}
		string path = "Textures/UI/LoadingScreen" + (currentLoadingScreenIndex + 1);
		loadingTexture.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>(path);
		string text = "Textures/UI/LoadingText/";
		if (Language.CurrentLanguage() == LanguageCode.EN)
		{
			text += "LoadingText_EN";
		}
		else if (Language.CurrentLanguage() == LanguageCode.DE)
		{
			text += "LoadingText_DE";
		}
		else if (Language.CurrentLanguage() == LanguageCode.ES)
		{
			text += "LoadingText_ES";
		}
		else if (Language.CurrentLanguage() == LanguageCode.FR)
		{
			text += "LoadingText_FR";
		}
		else if (Language.CurrentLanguage() == LanguageCode.IT)
		{
			text += "LoadingText_IT";
		}
		else if (Language.CurrentLanguage() == LanguageCode.NL)
		{
			text += "LoadingText_NL";
		}
		else if (Language.CurrentLanguage() == LanguageCode.PL)
		{
			text += "LoadingText_PL";
		}
		else if (Language.CurrentLanguage() == LanguageCode.PT)
		{
			text += "LoadingText_PT";
		}
		else if (Language.CurrentLanguage() == LanguageCode.RU)
		{
			text += "LoadingText_RU";
		}
		else if (Language.CurrentLanguage() == LanguageCode.TLH)
		{
			text += "LoadingText_TLH";
		}
		else if (Language.CurrentLanguage() == LanguageCode.TR)
		{
			text += "LoadingText_TR";
		}
		else if (Language.CurrentLanguage() == LanguageCode.JA)
		{
			text += "LoadingText_JA";
		}
		else if (Language.CurrentLanguage() == LanguageCode.KO)
		{
			text += "LoadingText_KO";
		}
		else if (Language.CurrentLanguage() == LanguageCode.ZH)
		{
			text += "LoadingText_ZH";
		}
		loadingTexture.transform.GetChild(0).GetComponentInChildren<SpriteRenderer>().sprite = Resources.Load<Sprite>(text);
	}

	private IEnumerator UpdateLoadingCircle()
	{
		int zAngle = 0;
		int maximumPositions = 8;
		int currentCircleIndex = 0;
		float targetPercentage = 1f / (float)maximumPositions;
		float lastStepUpdateTime = Time.realtimeSinceStartup;
		float animationSpeed = 1f;
		while (loadingCircle != null)
		{
			if ((Time.realtimeSinceStartup - lastStepUpdateTime) * animationSpeed >= targetPercentage)
			{
				currentCircleIndex++;
				currentCircleIndex %= maximumPositions;
				lastStepUpdateTime = Time.realtimeSinceStartup;
			}
			zAngle = Mathf.RoundToInt((float)currentCircleIndex / (float)maximumPositions * -360f);
			loadingCircle.transform.eulerAngles = new Vector3(0f, 0f, zAngle);
			yield return null;
		}
	}
}
