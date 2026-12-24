using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LevelGameState : GameState
{
	public enum State
	{
		INITIAL = 0,
		COUNT_DOWN = 1,
		INITED = 2,
		GAME_OVER = 3
	}

	public delegate void ActivePlayerEvent(int newAmount);

	public delegate void FocusEvent(bool focus);

	private List<Hero> heroes = new List<Hero>(4);

	private List<UnitUI> otherUnitUIs = new List<UnitUI>(4);

	private List<Unit> bossUnits = new List<Unit>(2);

	private List<Unit> heroUnits = new List<Unit>(4);

	private List<Hero> heroFriends = new List<Hero>(8);

	private List<Unit> heroFriendUnits = new List<Unit>(8);

	private static Vector3 cameraOriginRotation = default(Vector2);

	private static float cameraShakeDecay;

	private static float cameraShakeIntensity;

	private PlayCutsceneAction activeCutscene;

	private int cutsceneSkippedFrameCount;

	private LevelType levelType;

	private Lightning lightning;

	private NoPullZone[] noPullZones;

	private LevelCheckpoint lastCheckpoint;

	private int lastCheckpointId;

	private LevelSave levelSave;

	private DifficultyType difficultyType;

	private CameraBehaviour cameraBehaviour;

	private HintShower hintShower;

	private UILabel messageLabel;

	private UILabel timeLabel;

	private AIDirector aiDirector;

	private float timeUntilStart;

	private float remainingTime;

	private State state;

	private bool gameOverSuccess = true;

	private bool weaponInViewRestrictionEnabled;

	private PauseWindow pauseWindow;

	private long pauseWindowClosedFrame;

	private bool diedInLevel = true;

	private int killedInFire;

	private int consecutiveHeadshots;

	private int firstCheckpointWhereKilledUnitsWithWeapon = -1;

	private int firstCheckpointWhereNonMagnumWasUsed = -1;

	private int firstCheckpointWhereNonLuparaWasUsed = -1;

	private int pressedStartFrameCount;

	private MessageMenuWindow loginRequestWindow;

	private MessageMenuWindow controllerDisconnectedWindow;

	private bool goToIntroWindowWhenInitialised;

	private VersusScoreWindow versusScoreWindow;

	public List<Hero> Heroes
	{
		get
		{
			return heroes;
		}
	}

	private bool skippedCutsceneThisFrame
	{
		get
		{
			return cutsceneSkippedFrameCount == Time.frameCount;
		}
	}

	public LevelCheckpoint LastCheckpoint
	{
		get
		{
			return lastCheckpoint;
		}
	}

	public DifficultyType DifficultyType
	{
		get
		{
			return difficultyType;
		}
	}

	public bool IsVersus
	{
		get
		{
			if (levelType == null)
			{
				return Application.loadedLevelName.StartsWith("Versus");
			}
			return levelType.IsVersusLevel;
		}
	}

	private bool IsCoop
	{
		get
		{
			return levelType == null || levelType.IsCoopLevel;
		}
	}

	public float NormalTimeScale
	{
		get
		{
			if (IsVersus)
			{
				return 1.4f;
			}
			return 1f;
		}
	}

	public State CurrentState
	{
		get
		{
			return state;
		}
	}

	public bool WeaponInViewRestrictionEnabled
	{
		get
		{
			return weaponInViewRestrictionEnabled;
		}
		private set
		{
			if (weaponInViewRestrictionEnabled != value)
			{
				weaponInViewRestrictionEnabled = value;
				if (cameraBehaviour != null)
				{
					cameraBehaviour.LimitsEnabled = value;
				}
			}
		}
	}

	private bool Paused
	{
		get
		{
			return pauseWindow != null;
		}
	}

	public static LevelGameState Instance { get; set; }

	public bool IsCutscenePlaying
	{
		get
		{
			return activeCutscene != null;
		}
	}

	public event ActivePlayerEvent EventActivePlayerChanged;

	public event FocusEvent EventApplicationFocus;

	public LevelGameState(DifficultyType difficultyType)
	{
		Instance = this;
		levelSave = null;
		this.difficultyType = difficultyType;
		PreInitLevel();
	}

	public LevelGameState(LevelType levelType, DifficultyType difficultyType)
	{
		Instance = this;
		this.levelType = levelType;
		levelSave = null;
		this.difficultyType = difficultyType;
		PreInitLevel();
	}

	public LevelGameState(LevelSave save, DifficultyType difficultyType)
	{
		Instance = this;
		levelSave = save;
		levelType = save.levelType;
		this.difficultyType = difficultyType;
		lastCheckpointId = save.checkpoint;
		PreInitLevel();
	}

	public HeroType GetHeroType(int index, bool isAI = false)
	{
		if (IsVersus)
		{
			if (isAI)
			{
				return Data.versusAIHeroTypes[index];
			}
			return Data.versusHeroTypes[index];
		}
		return Data.heroTypes[index];
	}

	public override AsyncOperation OnStateEnter()
	{
		UserControllerManager.Instance.OnJoystickStateChanged += OnJoystickStateChanged;
		UserControllerManager.Instance.OnUserStateChanged += OnUserStateChanged;
		UserControllerManager.Instance.OnMainUserChanged += OnMainUserChangedHandler;
		PS4ProfileManager.Instance.onConstrainedModeChanged += OnContrainedModeChanged;
		GameObject gameObject = UIManager.Instance.ActivateMenu("HUD", true);
		Transform transform = gameObject.transform.Find("Hints");
		transform.gameObject.SetActive(true);
		hintShower = new HintShower(transform.Find("Label").GetComponent<UILabel>(), transform.Find("Sprite").GetComponent<UISprite>());
		messageLabel = gameObject.transform.Find("BigMessage").GetComponent<UILabel>();
		messageLabel.enabled = false;
		timeLabel = gameObject.transform.Find("Time").GetComponent<UILabel>();
		timeLabel.enabled = false;
		if (levelType != null)
		{
			Camera.main.orthographicSize = levelType.DefaultCameraSize;
		}
		else
		{
			Camera.main.orthographicSize = 4.5f;
		}
		Vector3 vector = Camera.main.ScreenToWorldPoint(new Vector3(0f, Screen.height, 0f));
		Vector3 vector2 = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, 0f, 0f));
		Camera.main.GetComponent<BoxCollider2D>().size = new Vector2(vector2.x - vector.x, vector.y - vector2.y);
		ShowCursor(false);
		if (levelType != null && levelType.Id != Application.loadedLevel)
		{
			return ChangeLevel(levelType, lastCheckpointId, false);
		}
		if (levelType == null)
		{
			OnLevelWasLoaded(-1);
		}
		else
		{
			OnLevelWasLoaded(levelType.Id);
		}
		return null;
	}

	public override void OnStateExit()
	{
		OnLevelExit();
		cameraBehaviour.enabled = false;
		GameObject gameObject = UIManager.Instance.ActivateMenu("HUD", false);
		Transform transform = gameObject.transform.Find("Hints");
		transform.gameObject.SetActive(false);
		ShowCursor(true);
		UserControllerManager.Instance.OnJoystickStateChanged -= OnJoystickStateChanged;
		UserControllerManager.Instance.OnUserStateChanged -= OnUserStateChanged;
		UserControllerManager.Instance.OnMainUserChanged -= OnMainUserChangedHandler;
		PS4ProfileManager.Instance.onConstrainedModeChanged -= OnContrainedModeChanged;
	}

	public void TriggerMessage(string message)
	{
		if (message == "UserGetsHeroControl")
		{
			UserGetsHeroControl();
		}
		else if (message == "LevelComplete")
		{
			if (!IsFailedGameOver())
			{
				if (!IsGameOver())
				{
					ChangeToGameOver(true);
				}
				LevelComplete();
			}
		}
		else if (message.Contains("StartLightning"))
		{
			float result = 0.25f;
			float.TryParse(message.Substring(message.IndexOf("_") + 1), out result);
			CreateLightning(result);
		}
		else if (message == "StopLightning")
		{
			StopLightning();
		}
		else
		{
			Debug.LogWarning("Unknown trigger message received: " + message);
		}
	}

	public override void OnLevelWasLoaded(int level)
	{
		aiDirector.OnLevelWasLoaded(level);
		LevelCoroutineHelper.BeginCoroutine(InitLevel());
	}

	public override void OnApplicationFocus(bool focusState)
	{
		base.OnApplicationFocus(focusState);
		if (!focusState && activeCutscene == null && !Paused)
		{
			OpenPauseWindow();
		}
		if (EventApplicationFocus != null)
		{
			EventApplicationFocus(focusState);
		}
		if (activeCutscene != null)
		{
			activeCutscene.Pause(!focusState);
		}
	}

	private int GetActivePlayers()
	{
		if (heroes.Count == 0)
		{
			return SettingsSave.AMOUNT_PLAYERS;
		}
		int num = 0;
		for (int i = 0; i < heroes.Count; i++)
		{
			Hero hero = heroes[i];
			if (hero.IsActive())
			{
				num++;
			}
		}
		return Mathf.Max(1, num);
	}

	private int GetMaxPlayers()
	{
		return SettingsSave.AMOUNT_PLAYERS;
	}

	private void PreInitLevel()
	{
		if (IsVersus)
		{
			SettingsSave.AMOUNT_PLAYERS = Mathf.Max(2, SettingsSave.AMOUNT_PLAYERS);
			Data.grenadeWeaponType = Data.versusGrenadeWeaponType;
			Data.molotovWeaponType = Data.versusMolotovWeaponType;
			float slowdownFactor = VersusSettings.Instance.aiDifficultyType.SlowdownFactor;
			for (int i = 0; i < Data.versusAIHeroTypes.Length; i++)
			{
				HeroType heroType = Data.versusAIHeroTypes[i];
				UnitType unitType = heroType.UnitType;
				unitType.MaxSpeed = 4.1f * slowdownFactor;
				unitType.MoveVelocity = 60f * slowdownFactor;
				unitType.FallSpeedFactor = 1.3f * slowdownFactor * slowdownFactor;
				UnitJumpType unitJumpType = unitType.UnitJumpType;
				unitType.UnitJumpType = new UnitJumpType(14f * slowdownFactor, unitJumpType.LandSoundType, unitJumpType.JumpSoundType);
			}
			CameraBehaviour.Instance.SetZoomLowAspectRatios(true);
		}
		else
		{
			Data.grenadeWeaponType = Data.normalGrenadeWeaponType;
			Data.molotovWeaponType = Data.normalMolotovWeaponType;
			CameraBehaviour.Instance.SetZoomLowAspectRatios(false);
		}
		heroes.Clear();
		heroUnits.Clear();
		heroFriends.Clear();
		heroFriendUnits.Clear();
		otherUnitUIs.Clear();
		bossUnits.Clear();
		int players = (Data.CONVENTION_DEMO ? 1 : SettingsSave.AMOUNT_PLAYERS);
		aiDirector = new AIDirector(players, new DefaultSpawnInfo(Data.SpawnType.ZOMBIES, Data.SpawnType.ZOMBIES), difficultyType);
		SoundManager.Instance.StopAllSounds();
		AIController.ResetDangers();
	}

	private IEnumerator InitLevel()
	{
		Time.timeScale = 0f;
		if (levelType != null)
		{
			Camera.main.GetComponent<BoxCollider2D>().enabled = false;
		}
#if UNITY_WIIU
		if (GameState.master.lastPreloadingNumber < 2 && levelType != null)
		{
			// Skip persistent effect preloads on Wii U to save memory.
			GameState.master.lastPreloadingNumber = 10;
		}
#else
		if (GameState.master.lastPreloadingNumber < 2 && levelType != null)
		{
			yield return null;
			GameState.master.Preload(1);
			yield return null;
			GameState.master.Preload(2);
			yield return null;
			GameState.master.Preload(3);
			yield return null;
			GameState.master.Preload(4);
			yield return null;
			GameState.master.Preload(5);
			yield return null;
			GameState.master.Preload(6);
			yield return null;
			GameState.master.Preload(7);
			yield return null;
			GameState.master.Preload(8);
			yield return null;
			GameState.master.Preload(9);
			yield return null;
			GameState.master.Preload(10);
			yield return null;
		}
#endif
		LevelSpawnAction[] levelSpawnActions = Object.FindObjectsOfType<LevelSpawnAction>();
		int counter = 0;
		LevelSpawnAction[] array = levelSpawnActions;
		foreach (LevelSpawnAction levelSpawnAction in array)
		{
			if (Quality.PreloadObjects)
			{
				float time1 = Time.realtimeSinceStartup;
				levelSpawnAction.Preload();
				float time2 = Time.realtimeSinceStartup;
				if (time2 - time1 > 0.4f)
				{
					yield return null;
				}
				counter++;
			}
		}
		int activeHeroes = SettingsSave.AMOUNT_PLAYERS;
		Time.timeScale = NormalTimeScale;
		Physics2D.IgnoreLayerCollision(Data.PLAYER_LAYER, Data.PLAYER_PROJECTILES_LAYER, !IsVersus);
		cameraBehaviour = CameraBehaviour.Instance;
		cameraBehaviour.enabled = true;
		cameraBehaviour.FadeIn(0f);
		WeaponInViewRestrictionEnabled = true;
		if (levelType != null)
		{
			cameraBehaviour.ChangeOrthographicSize(levelType.DefaultCameraSize, false);
		}
		yield return null;
		GameObject outOfBounds = GameObject.Find("OutOfBounds");
		if (outOfBounds != null)
		{
			Unit.OutOfBoundsY = outOfBounds.transform.position.y;
		}
		else
		{
			Unit.OutOfBoundsY = -250f;
		}
		int goalNodeId = -1;
		LevelPathHelper goalNode = null;
		LevelCheckpoint[] levelCheckpoints = Object.FindObjectsOfType<LevelCheckpoint>();
		LevelCheckpoint closestLevelCheckpoint = null;
		LevelCheckpoint[] array2 = levelCheckpoints;
		foreach (LevelCheckpoint levelCheckpoint in array2)
		{
			if (levelCheckpoint.id <= lastCheckpointId)
			{
				if (goalNodeId < levelCheckpoint.id && levelCheckpoint.goalNode != null)
				{
					goalNodeId = levelCheckpoint.id;
					goalNode = levelCheckpoint.goalNode;
				}
				if (closestLevelCheckpoint == null)
				{
					closestLevelCheckpoint = levelCheckpoint;
				}
				else if (closestLevelCheckpoint.id < levelCheckpoint.id)
				{
					closestLevelCheckpoint.SpawnPastHere();
					closestLevelCheckpoint = levelCheckpoint;
				}
				else
				{
					levelCheckpoint.SpawnPastHere();
				}
			}
		}
		if (closestLevelCheckpoint != null)
		{
			lastCheckpoint = closestLevelCheckpoint;
			closestLevelCheckpoint.SpawnHere();
		}
		LevelPathHelper[] levelPathHelpers = Object.FindObjectsOfType<LevelPathHelper>();
		foreach (LevelPathHelper levelPathHelper in levelPathHelpers)
		{
			levelPathHelper.Init1();
		}
		foreach (LevelPathHelper levelPathHelper in levelPathHelpers)
		{
			levelPathHelper.Init2();
		}
		PathManager.InitGoalNodes(goalNode);
		if (!Application.loadedLevelName.Contains("MainMenu"))
		{
			Vector3 cameraStart = Vector3.zero;
			float cameraStartWeight = 0f;
			int maxPlayers = GetMaxPlayers();
			LevelSave usedLevelSave = levelSave;
			if (usedLevelSave == null)
			{
				usedLevelSave = ((!IsVersus) ? SaveLoad.GetBaseChapterSelectSave(levelType, difficultyType) : SaveLoad.GetVersusSave(levelType));
			}
			yield return null;
			List<int> usedSpawnLocations = new List<int>();
			for (int heroIndex = 0; heroIndex < maxPlayers; heroIndex++)
			{
				int heroTypeIndex = heroIndex;
				int joystickID = heroIndex;
				UserControllerSettings userControllerSetting = UserControllerManager.Instance.GetUserControllerSetting(heroIndex);
				if (userControllerSetting != null)
				{
					heroTypeIndex = userControllerSetting.heroTypeIndex;
					joystickID = (int)userControllerSetting.joystickID;
				}
				bool isAI = joystickID > 4;
				HeroType heroType = GetHeroType(heroTypeIndex, isAI);
				UnitType unitType = heroType.UnitType;
				UnitSave unitSave = ((heroIndex >= usedLevelSave.heroSaves.Length) ? SaveLoad.GetChapterSelectHeroSave(levelType, heroIndex) : usedLevelSave.heroSaves[heroIndex]);
				if (heroIndex < activeHeroes)
				{
					Vector3 spawnLocation;
					if (lastCheckpoint == null)
					{
						spawnLocation = GameObject.Find("HeroSpawn").transform.position;
					}
					else if (IsVersus)
					{
						int spawnIndex = Random.Range(0, lastCheckpoint.GetSpawnPositionCount() - usedSpawnLocations.Count);
						int m;
						for (m = 0; m < usedSpawnLocations.Count && usedSpawnLocations[m] <= spawnIndex; m++)
						{
							spawnIndex++;
						}
						if (m < usedSpawnLocations.Count)
						{
							usedSpawnLocations.Add(usedSpawnLocations[usedSpawnLocations.Count - 1]);
							for (int j2 = usedSpawnLocations.Count - 2; j2 >= m; j2--)
							{
								usedSpawnLocations[j2 + 1] = usedSpawnLocations[j2];
							}
							usedSpawnLocations[m] = spawnIndex;
						}
						else
						{
							usedSpawnLocations.Add(spawnIndex);
						}
						spawnLocation = lastCheckpoint.GetSpawnPosition(spawnIndex);
					}
					else
					{
						spawnLocation = lastCheckpoint.GetSpawnPosition(heroIndex);
					}
					cameraStartWeight++;
					cameraStart = (cameraStartWeight - 1f) / cameraStartWeight * cameraStart + spawnLocation / cameraStartWeight;
					Unit unit = CreateNewUnit(unitType, null, spawnLocation, true, false);
					unit.ChangeMaxOffset((float)heroIndex * -0.001f);
					unit.SetFriendsGroup(heroFriendUnits);
					heroUnits.Add(unit);
					heroFriendUnits.Add(unit);
					unit.EventUsedWeapon += OnHeroUsesWeapon;
					ApplyDifficultyToHeroUnit(unit, difficultyType, activeHeroes);
					unit.LoadFromUnitSave(unitSave);
					Hero hero = new Hero(unit, heroType, IsVersus, !IsVersus, isAI, !IsVersus, joystickID, heroIndex);
					heroes.Add(hero);
					heroFriends.Add(hero);
					if (lastCheckpoint != null)
					{
						lastCheckpoint.UnitSpawnedHere(unit);
					}
					hero.MakeUnitHittableInstantly(true);
					if (IsVersus)
					{
						unit.DefaultUnitController.DefaultTargetEnemies = heroUnits;
						unit.AddInfiniteAmmo(VersusSettings.Instance.weaponFamilyType.GetWeaponType(0));
						Data.spawnParticleEffectType.Show(unit.BottomPosition, 0f);
						Data.spawnSoundType.PlayStationary3DSoundClip(unit.BottomPosition);
					}
				}
				else
				{
					Hero hero2 = new Hero(null, heroType, IsVersus, !IsVersus, false, !IsVersus, joystickID, heroIndex);
					heroes.Add(hero2);
					heroFriends.Add(hero2);
					hero2.SetUnitSave(unitSave);
				}
			}
			for (int heroUnitIndex = 0; heroUnitIndex < heroUnits.Count; heroUnitIndex++)
			{
				Unit heroUnit = heroUnits[heroUnitIndex];
				heroUnit.EventDied += OnHeroDied;
			}
			if (levelType != null && levelType.FriendlyHeroType != null)
			{
				int unitIndex = activeHeroes;
				Unit unit2 = CreateNewUnit(position: (!(lastCheckpoint == null)) ? lastCheckpoint.GetSpawnPosition(unitIndex) : GameObject.Find("HeroSpawn").transform.position, unitType: levelType.FriendlyHeroType.UnitType, unitController: null, lockToFloor: true, updateAnimator: true);
				unit2.ChangeMaxOffset((float)unitIndex * -0.001f);
				unit2.Invulnerable = true;
				unit2.DefaultUnitController = unit2.UnitType.DefaultUnitController;
				unit2.SetFriendsGroup(heroFriendUnits);
				heroFriendUnits.Add(unit2);
				Hero hero3 = new Hero(unit2, levelType.FriendlyHeroType, false, false, true, true);
				heroFriends.Add(hero3);
				if (lastCheckpoint != null)
				{
					lastCheckpoint.UnitSpawnedHere(unit2);
				}
			}
			cameraStart.z = -5f;
			Camera.main.transform.position = cameraStart;
			AssignCameraLimits();
			LinkCameraToUnits(heroUnits);
			if (levelType != null)
			{
				if (lastCheckpointId <= levelType.HighestStartCheckpointId)
				{
					diedInLevel = false;
					firstCheckpointWhereKilledUnitsWithWeapon = -1;
					firstCheckpointWhereNonLuparaWasUsed = -1;
					firstCheckpointWhereNonMagnumWasUsed = -1;
				}
				else
				{
					diedInLevel = true;
					if (firstCheckpointWhereKilledUnitsWithWeapon >= lastCheckpointId)
					{
						firstCheckpointWhereKilledUnitsWithWeapon = -1;
					}
					if (firstCheckpointWhereNonLuparaWasUsed >= lastCheckpointId)
					{
						firstCheckpointWhereNonLuparaWasUsed = -1;
					}
					if (firstCheckpointWhereNonMagnumWasUsed >= lastCheckpointId)
					{
						firstCheckpointWhereNonMagnumWasUsed = -1;
					}
				}
			}
			consecutiveHeadshots = 0;
			killedInFire = 0;
			if (levelType != null)
			{
				Camera.main.GetComponent<BoxCollider2D>().enabled = true;
			}
			Time.timeScale = NormalTimeScale;
		}
		noPullZones = Object.FindObjectsOfType<NoPullZone>();
		if (Quality.PreloadObjects)
		{
			Pickup[] pickups = Object.FindObjectsOfType<Pickup>();
			Pickup[] array3 = pickups;
			foreach (Pickup pickup in array3)
			{
				pickup.Preload();
			}
		}
		if (IsVersus)
		{
			WeaponFamilyType usedWeaponFamilyType = VersusSettings.Instance.weaponFamilyType;
			GameObject go = new GameObject("Pickup Respawner");
			PickupRespawner pickupRespawner = go.AddComponent<PickupRespawner>();
			pickupRespawner.Init(usedWeaponFamilyType);
			if (Quality.PreloadObjects)
			{
				pickupRespawner.Preload();
			}
		}
		LevelTrigger[] levelTriggers = Object.FindObjectsOfType<LevelTrigger>();
		LevelTrigger[] array4 = levelTriggers;
		foreach (LevelTrigger levelTrigger in array4)
		{
			levelTrigger.Init();
		}
		if (Quality.PreloadObjects)
		{
			Destructable[] destructables = Object.FindObjectsOfType<Destructable>();
			Destructable[] array5 = destructables;
			foreach (Destructable destructable in array5)
			{
				destructable.Preload();
			}
		}
		InitUI();
		if (IsVersus)
		{
			WeaponInViewRestrictionEnabled = false;
			if (VersusSettings.Instance.HasTimeLimit)
			{
				remainingTime = VersusSettings.Instance.GetTimeLimit;
				int time3 = Mathf.CeilToInt(remainingTime);
				int mins = time3 / 60;
				int secs = time3 % 60;
				timeLabel.text = string.Format("{0:0}:{1:00}", mins, secs);
				timeLabel.enabled = true;
			}
		}
		if (IsVersus)
		{
			StartVersusCountdown();
		}
		else
		{
			ChangeState(State.INITED);
		}
	}

	private void InitUI()
	{
	}

	public void SetHealthBarSpeed(Unit unit, float speed)
	{
		for (int i = 0; i < otherUnitUIs.Count; i++)
		{
			UnitUI unitUI = otherUnitUIs[i];
			if (unitUI.Unit == unit)
			{
				unitUI.SetHealthBarSpeed(speed);
				return;
			}
		}
		for (int j = 0; j < heroes.Count; j++)
		{
			Hero hero = heroes[j];
			if (hero.Unit == unit)
			{
				hero.SetHealthBarSpeed(speed);
				break;
			}
		}
	}

	private void DestroyUI()
	{
		for (int i = 0; i < heroes.Count; i++)
		{
			Hero hero = heroes[i];
			hero.DestroyUI();
		}
		for (int j = 0; j < otherUnitUIs.Count; j++)
		{
			UnitUI unitUI = otherUnitUIs[j];
			unitUI.DestroyUI();
		}
	}

	public List<Unit> GetHeroUnits()
	{
		return heroUnits;
	}

	public bool AllowSpawnsInView()
	{
		return Time.timeSinceLevelLoad == 0f;
	}

	public Unit SpawnNewAI(UnitType unitType, Vector3 position, bool alerted, string tag, bool infiniteLoopSpawn, bool spawnedByDirector = false)
	{
		if (!spawnedByDirector && !infiniteLoopSpawn && string.IsNullOrEmpty(tag) && !aiDirector.AllowSpawn(unitType))
		{
			return null;
		}
		AIController aIController = (AIController)unitType.DefaultUnitController;
		Unit unit = CreateNewUnit(unitType, aIController, position, spawnedByDirector, true);
		if (unitType.UnitAllianceType.IsGangster || unitType.UnitAllianceType.IsZombie || unitType.UnitAllianceType.IsArmy)
		{
			aIController.DefaultTargetEnemies = heroUnits;
		}
		aIController.Init();
		if (alerted)
		{
			unit.Alert(false, true);
		}
		if (!string.IsNullOrEmpty(tag) && tag == "boss")
		{
			OnBossSpawn(unit);
		}
		unitType.OnSpawn(unit);
		if (!spawnedByDirector && !infiniteLoopSpawn && string.IsNullOrEmpty(tag))
		{
			aiDirector.OnLevelSpawn(unit);
		}
		return unit;
	}

	public void FailedAISpawn(UnitType unitType, Vector3 position, bool alerted, string tag)
	{
		aiDirector.OnFailedLevelSpawn(unitType);
	}

	public void RegisterArmorToUnit(Unit unit, ZeppelinArmor armor)
	{
		UnitUI unitUI = otherUnitUIs.Find((UnitUI u) => u.Unit == unit);
		if (unitUI != null)
		{
			unitUI.RegisterArmor(armor);
		}
	}

	private void OnBossSpawn(Unit unit)
	{
		WeaponInViewRestrictionEnabled = false;
		UnitUI unitUI = new UnitUI(unit.UnitType.UnitUIType, unit.GetInventoryWeapons());
		unitUI.ChangeUnit(unit);
		otherUnitUIs.Add(unitUI);
		UpdateBossDamageFactor(unit);
		unit.ChangeMaxOffset(0.06f);
		bossUnits.Add(unit);
		unit.EventDied += OnBossDeath;
	}

	public void BossFightIsOver()
	{
		for (int num = otherUnitUIs.Count - 1; num >= 0; num--)
		{
			UnitUI unitUI = otherUnitUIs[num];
			Unit unit = unitUI.Unit;
			if (unit == null || !unit.IsAlive)
			{
				unitUI.DestroyUI();
				otherUnitUIs.RemoveAt(num);
			}
		}
		bossUnits.Clear();
		WeaponInViewRestrictionEnabled = true;
	}

	private void OnBossDeath(Unit boss)
	{
		bossUnits.Remove(boss);
	}

	private void OnDifficultyChanged(DifficultyType difficultyType)
	{
		if (levelType != null)
		{
			MetricCollector.OnChangedDifficulty(levelType.Id, cameraBehaviour.transform.position, GetHeroHealthIfActive(0), GetHeroHealthIfActive(1), this.difficultyType, difficultyType);
		}
		this.difficultyType = difficultyType;
		int activePlayers = GetActivePlayers();
		for (int i = 0; i < heroes.Count; i++)
		{
			Hero hero = heroes[i];
			Unit unit = hero.Unit;
			if (unit != null)
			{
				ApplyDifficultyToHeroUnit(hero.Unit, difficultyType, activePlayers);
			}
		}
		aiDirector.OnDifficultyChanged(difficultyType);
	}

	private float DamageTakenFactor(int activePlayers)
	{
		if (IsVersus)
		{
			return 1f;
		}
		switch (activePlayers)
		{
		case 2:
			return 0.9f;
		case 3:
			return 0.8f;
		case 4:
			return 0.7f;
		default:
			return 1f;
		}
	}

	private void ApplyDifficultyToHeroUnit(Unit heroUnit, DifficultyType difficultyType, int activePlayers)
	{
		if (IsVersus)
		{
			heroUnit.DifficultyDamageReductionFactor = 0f;
			heroUnit.DifficultyExtaDamageGivenFactor = 0f;
		}
		else
		{
			heroUnit.DifficultyDamageReductionFactor = 1f - difficultyType.PlayerDamageReceivedFactor * DamageTakenFactor(activePlayers);
			heroUnit.DifficultyExtaDamageGivenFactor = difficultyType.PlayerDamageFactor - 1f;
		}
	}

	public float GetInfiniteSpawnSpeedFactor()
	{
		return Mathf.Max(1f, GetActivePlayers());
	}

	public float GetBossArmorFactor()
	{
		float num = Mathf.Max(0f, (float)GetActivePlayers() - 1f);
		return 1f / (1f + 0.8f * num);
	}

	private float GetBossDamageReductionFactor()
	{
		float num = 1f + 0.8f * (-1f + Mathf.Max(1f, GetActivePlayers()));
		return 1f - 1f / num;
	}

	private void UpdateBossDamageFactor()
	{
		if (bossUnits.Count > 0)
		{
			float bossDamageReductionFactor = GetBossDamageReductionFactor();
			for (int i = 0; i < bossUnits.Count; i++)
			{
				Unit unit = bossUnits[i];
				unit.DamageReductionFactor = bossDamageReductionFactor;
			}
		}
	}

	private void UpdateBossDamageFactor(Unit unit)
	{
		unit.DamageReductionFactor = GetBossDamageReductionFactor();
	}

	private Unit CreateNewUnit(UnitType unitType, UnitController unitController, Vector3 position, bool lockToFloor, bool updateAnimator)
	{
		GameObject gameObject = (GameObject)Object.Instantiate(unitType.PrefabObject);
		Unit component = gameObject.GetComponent<Unit>();
		component.Init(unitType, unitController, updateAnimator);
		component.SetBottomOnPosition(position, lockToFloor);
		component.PlaySpawnSound();
		return component;
	}

	private void UserGetsHeroControl()
	{
		for (int i = 0; i < heroes.Count; i++)
		{
			Hero hero = heroes[i];
			hero.UserGetsControl();
		}
	}

	public void HealUnitWithEffect(Unit unit, float amount, Vector3 pickupPosition)
	{
		Hero hero = heroes.Find((Hero h) => h.Unit == unit);
		if (hero != null)
		{
			if (IsVersus)
			{
				hero.HealWithPickupEffect(amount, pickupPosition);
				return;
			}
			for (int num = 0; num < heroes.Count; num++)
			{
				Hero hero2 = heroes[num];
				hero2.HealWithPickupEffect(amount, pickupPosition);
			}
		}
		else
		{
			unit.Heal(amount);
		}
	}

	public void GiveWeaponToUnit(Unit unit, int fromHeroIndex, WeaponType weaponType, int ammoCount, Vector3 pickupPosition)
	{
		Hero hero = heroes.Find((Hero h) => h.Unit == unit || h.LastUnit == unit);
		if (fromHeroIndex >= 0)
		{
			heroes[fromHeroIndex].AddWeapon(weaponType, ammoCount, true);
		}
		else if (hero != null)
		{
			if (IsVersus)
			{
				hero.AddWeapon(weaponType, ammoCount, true);
			}
			for (int num = 0; num < heroes.Count; num++)
			{
				Hero hero2 = heroes[num];
				hero2.AddWeapon(weaponType, ammoCount, hero2 == hero);
			}
		}
		else
		{
			unit.AddWeapon(weaponType, ammoCount, true);
		}
	}

	public void GiveAmmoToUnit(Unit unit, WeaponType weaponType, int ammoCount, Vector3 pickupPosition)
	{
		Hero hero = heroes.Find((Hero h) => h.Unit == unit || h.LastUnit == unit);
		if (hero != null)
		{
			if (IsVersus)
			{
				hero.AddAmmo(weaponType, ammoCount);
				return;
			}
			for (int num = 0; num < heroes.Count; num++)
			{
				Hero hero2 = heroes[num];
				hero2.AddAmmo(weaponType, ammoCount);
			}
		}
		else
		{
			unit.AddAmmo(weaponType, ammoCount);
		}
	}

	public void GiveWeaponToUnitWithEffect(Unit unit, int fromHeroIndex, GameObject weaponPickupObject, WeaponType weaponType, int ammoCount, Vector3 pickupPosition)
	{
		Hero hero = heroes.Find((Hero h) => h.Unit == unit || h.LastUnit == unit);
		if (fromHeroIndex >= 0 && IsCoop)
		{
			heroes[fromHeroIndex].AddWeaponWithPickupEffect(weaponPickupObject, weaponType, ammoCount, true, pickupPosition);
		}
		else if (hero != null)
		{
			if (IsVersus)
			{
				hero.AddWeaponWithPickupEffect(weaponPickupObject, weaponType, ammoCount, true, pickupPosition);
				return;
			}
			for (int num = 0; num < heroes.Count; num++)
			{
				Hero hero2 = heroes[num];
				hero2.AddWeaponWithPickupEffect(weaponPickupObject, weaponType, ammoCount, hero2 == hero, pickupPosition);
			}
		}
		else
		{
			unit.AddWeapon(weaponType, ammoCount, true);
		}
	}

	public void GiveAmmoToUnitWithEffects(Unit unit, GameObject ammoPickup, WeaponType weaponType, int ammoCount, Vector3 pickupPosition)
	{
		Hero hero = heroes.Find((Hero h) => h.Unit == unit || h.LastUnit == unit);
		if (hero != null)
		{
			if (IsVersus)
			{
				hero.AddAmmoWithPickupEffect(ammoPickup, weaponType, ammoCount, pickupPosition);
				return;
			}
			for (int num = 0; num < heroes.Count; num++)
			{
				Hero hero2 = heroes[num];
				hero2.AddAmmoWithPickupEffect(ammoPickup, weaponType, ammoCount, pickupPosition);
			}
		}
		else
		{
			unit.AddAmmo(weaponType, ammoCount);
		}
	}

	public bool AllHeroesInsideRect(Vector2 bottomLeft, Vector2 topRight)
	{
		bool result = false;
		for (int i = 0; i < heroUnits.Count; i++)
		{
			Unit unit = heroUnits[i];
			if (unit != null && unit.IsAlive)
			{
				Vector3 position = unit.transform.position;
				if (!(bottomLeft.x <= position.x) || !(position.x <= topRight.x) || !(bottomLeft.y <= position.y) || !(position.y <= topRight.y))
				{
					return false;
				}
				result = true;
			}
		}
		return result;
	}

	public override void Update()
	{
		if (goToIntroWindowWhenInitialised && state == State.INITED)
		{
			GoToIntroEngagementWindowWhenReady();
		}
		if (state == State.INITIAL)
		{
			return;
		}
		ShakeCameraBehaviour();
		aiDirector.Update();
		for (int i = 0; i < heroes.Count; i++)
		{
			Hero hero = heroes[i];
			if (hero.PressedStartButton() && Time.frameCount > CancelKeySimulateOnClick.lastFrameCount && !skippedCutsceneThisFrame && Time.frameCount != pressedStartFrameCount)
			{
				PressedStartButton(hero);
			}
			else if (hero.PressedJoinButton())
			{
				PressedJoinButton(hero);
			}
			if (activeCutscene != null)
			{
				if (hero.PressedBackButton())
				{
					PressedBackButton(hero);
				}
				else if (hero.PressedAnyButton())
				{
					PressedAnyButton(hero);
				}
			}
		}
		HeroOutOfCameraViewUpdate();
		HeroesUpdate();
		for (int j = 0; j < otherUnitUIs.Count; j++)
		{
			otherUnitUIs[j].Update();
		}
		hintShower.Update();
		if (pauseWindow != null)
		{
			pauseWindow.Update();
		}
		if (state == State.COUNT_DOWN)
		{
			float num = timeUntilStart - Time.deltaTime;
			int num2 = Mathf.CeilToInt(num);
			if (num2 != Mathf.CeilToInt(timeUntilStart))
			{
				Data.countdownSoundType.PlayStationary3DSoundClip(new Vector3(0f, 0f, 0f));
				messageLabel.text = string.Empty + num2;
				if (num <= 0f)
				{
					messageLabel.enabled = false;
					StartVersusMatch();
				}
			}
			timeUntilStart = num;
		}
		else if (remainingTime > 0f && !IsGameOver())
		{
			remainingTime -= Time.deltaTime / NormalTimeScale;
			int num3 = Mathf.CeilToInt(remainingTime);
			int num4 = num3 / 60;
			int num5 = num3 % 60;
			timeLabel.text = string.Format("{0:0}:{1:00}", num4, num5);
			timeLabel.enabled = true;
			if (remainingTime <= 0f)
			{
				remainingTime = 0f;
				EndVersusMatch();
			}
		}
		NoUserSignedInHandler();
	}

	private void PressedStartButton(Hero hero)
	{
		pressedStartFrameCount = Time.frameCount;
		if (!hero.JustDied())
		{
			TogglePause();
		}
	}

	private void PressedJoinButton(Hero hero)
	{
		if (hero.CanRespawn())
		{
			hero.IgnoreJoinButton();
			if (hero.CanRespawnNow())
			{
				HeroWantsToRespawn(hero);
			}
			else
			{
				hero.WillRespawnSoon();
			}
		}
	}

	private void PressedAnyButton(Hero hero)
	{
		if (!hero.JustDied() && activeCutscene != null)
		{
			activeCutscene.ShowSkipLabel(hero);
		}
	}

	private void PressedBackButton(Hero hero)
	{
		if (activeCutscene != null)
		{
			StopCutscene();
		}
	}

	private AsyncOperation ChangeLevel(LevelType levelType, int checkpointId, bool doPreInitLevel)
	{
		Time.timeScale = 0f;
		ChangeState(State.INITIAL);
		this.levelType = levelType;
		lastCheckpointId = checkpointId;
		PathManager.OnNewGameLevelWillLoad();
		if (hintShower != null)
		{
			hintShower.StopShowingHintInstantly();
		}
		if (doPreInitLevel)
		{
			PreInitLevel();
		}
		if (levelType == null)
		{
			return Application.LoadLevelAsync(Application.loadedLevel);
		}
		return Application.LoadLevelAsync(levelType.Id);
	}

	private void LinkCameraToUnits(List<Unit> units)
	{
		if (cameraBehaviour != null)
		{
			cameraBehaviour.FollowUnits(units, units != null);
		}
	}

	private void OnLevelExit()
	{
		DestroyUI();
		GameState.master.StopCoroutine("InitLevel");
		LinkCameraToUnits(null);
		if (cameraBehaviour != null)
		{
			cameraBehaviour.RemoveCameraLimits();
		}
		AudioZone[] array = Object.FindObjectsOfType<AudioZone>();
		AudioZone[] array2 = array;
		foreach (AudioZone audioZone in array2)
		{
			audioZone.StopAllAudio(true);
			Object.Destroy(audioZone.gameObject);
		}
	}

	public static void ShakeCamera(float intensityFactor)
	{
		if (intensityFactor > 0f)
		{
			if (cameraShakeIntensity <= 0f)
			{
				cameraOriginRotation = Camera.main.transform.eulerAngles;
			}
			cameraShakeIntensity = Mathf.Max(cameraShakeIntensity, 0.2f * intensityFactor);
			cameraShakeDecay = 0.5f;
		}
	}

	public static void StopShakeCameraImediate()
	{
		cameraShakeIntensity = 0f;
		cameraShakeDecay = 0f;
		if (cameraOriginRotation != default(Vector3))
		{
			Camera.main.transform.eulerAngles = cameraOriginRotation;
		}
	}

	private float GetHeroHealthIfActive(int heroIndex)
	{
		float result = -1f;
		if (heroes.Count > heroIndex && heroes[heroIndex].IsActive())
		{
			result = heroes[heroIndex].GetHealth();
		}
		return result;
	}

	private void HeroesUpdate()
	{
		for (int i = 0; i < heroes.Count; i++)
		{
			Hero hero = heroes[i];
			hero.Update();
		}
	}

	private bool IsInNoPullZone(Vector3 point)
	{
		for (int i = 0; i < noPullZones.Length; i++)
		{
			if (noPullZones[i].ContainsPoint(point))
			{
				return true;
			}
		}
		return false;
	}

	private void HeroOutOfCameraViewUpdate()
	{
		if (Time.timeSinceLevelLoad < 2.5f)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		for (int i = 0; i < heroFriends.Count; i++)
		{
			Hero hero = heroFriends[i];
			Unit unit = hero.Unit;
			if (!(unit != null) || !unit.IsAlive)
			{
				continue;
			}
			Vector2 vector = unit.BottomPosition;
			Vector2 vector2 = unit.TopPosition;
			float width = unit.Width;
			if (cameraBehaviour.IsPartiallyInView(new Vector2(vector2.x + width, vector2.y), new Vector2(vector.x - width, vector.y), true))
			{
				hero.IsInViewCache = true;
				if (unit.UnitController is AIFollowUnit)
				{
					AIFollowUnit aIFollowUnit = (AIFollowUnit)unit.UnitController;
					if (aIFollowUnit.IsFollowingForTime(0.75f) && (!unit.IsAirborn(true) || unit.IsAirbornForDuration(3f)) && cameraBehaviour.IsCompletelyInView(new Vector2(vector2.x + width, vector2.y), new Vector2(vector.x - width, vector.y)))
					{
						hero.UserGetsControl();
						if (hero.CanBePlayerControlled)
						{
							cameraBehaviour.StopOrStartFollowingUnitSmoothly(unit, true);
						}
						unit.UnitType = hero.HeroType.UnitType;
						unit.DamageReductionFactor = 0f;
					}
					else if (aIFollowUnit.FollowingUnitDied())
					{
						num4++;
					}
				}
				else if (hero.CanBePlayerControlled)
				{
					num++;
				}
				continue;
			}
			hero.IsInViewCache = false;
			if (unit.UnitController is AIFollowUnit)
			{
				AIFollowUnit aIFollowUnit2 = (AIFollowUnit)unit.UnitController;
				if (aIFollowUnit2.FollowingUnitDied())
				{
					num4++;
				}
				if (hero.CanBePlayerControlled)
				{
					num3++;
				}
			}
			else
			{
				num2++;
			}
		}
		bool flag = num == 0 && num2 == 0 && num3 > 0;
		bool flag2 = num2 > 0 && num + num2 > 1;
		if (!flag && !flag2 && num4 <= 0)
		{
			return;
		}
		float num5 = float.PositiveInfinity;
		float num6 = float.NegativeInfinity;
		Hero hero2 = null;
		bool flag3 = false;
		for (int j = 0; j < heroes.Count; j++)
		{
			Hero hero3 = heroes[j];
			if (!hero3.CanBePlayerControlled)
			{
				continue;
			}
			Unit unit2 = hero3.Unit;
			if (!(unit2 != null) || !unit2.IsAlive)
			{
				continue;
			}
			bool flag4 = false;
			bool flag5 = false;
			if (flag)
			{
				if (unit2.UnitController is AIFollowUnit)
				{
					AIFollowUnit aIFollowUnit3 = (AIFollowUnit)unit2.UnitController;
					flag4 = aIFollowUnit3.IsFollowingForTime(0.75f);
					flag5 = aIFollowUnit3.FollowingUnitDied();
				}
			}
			else
			{
				flag4 = !(unit2.UnitController is AIFollowUnit);
			}
			if (flag4)
			{
				float num7 = unit2.DistanceToGoal();
				float num8 = ((unit2.TimeSinceCreated < 2f) ? 0f : ((!IsInNoPullZone(unit2.BottomPosition)) ? 2f : 1f));
				if (hero2 == null || num8 > num6 || (num8 == num6 && num7 <= num5))
				{
					num5 = num7;
					hero2 = hero3;
					num6 = num8;
					flag3 = flag5;
				}
			}
		}
		if (hero2 == null)
		{
			return;
		}
		Unit unit3 = hero2.Unit;
		if (flag)
		{
			hero2.UserGetsControl();
			cameraBehaviour.StopOrStartFollowingUnitSmoothly(unit3, true);
			unit3.UnitType = hero2.HeroType.UnitType;
			unit3.DamageReductionFactor = 0f;
			num3--;
			if (flag3)
			{
				num4--;
			}
		}
		else if (flag2)
		{
			Hero hero4 = null;
			float num9 = float.NegativeInfinity;
			float num10 = float.PositiveInfinity;
			for (int k = 0; k < heroFriends.Count; k++)
			{
				Hero hero5 = heroFriends[k];
				Unit unit4 = hero5.Unit;
				if (unit4 != null && unit4.IsAlive && !(unit4.UnitController is AIFollowUnit))
				{
					float num11 = ((unit4 == unit3) ? 3f : ((unit4.TimeSinceCreated < 2f) ? 0f : (hero5.IsInViewCache ? 2f : 1f)));
					float num12 = unit4.DistanceToGoal();
					if (hero4 == null || num11 < num10 || (num11 == num10 && num12 > num9))
					{
						num9 = num12;
						hero4 = hero5;
						num10 = num11;
					}
				}
			}
			if (hero4 != null)
			{
				hero4.KeepUnhittable();
				Unit unit5 = hero4.Unit;
				unit5.UnitController = new AIFollowUnit(unit3, true);
				unit5.DamageReductionFactor = 0.5f;
				unit5.UnitType = hero4.HeroType.OutOfScreenUnitType;
				if (hero4.CanBePlayerControlled)
				{
					cameraBehaviour.StopOrStartFollowingUnitSmoothly(unit5, false);
				}
			}
		}
		int num13 = 0;
		while (num4 > 0 && num13 < heroes.Count)
		{
			Hero hero6 = heroes[num13];
			if (hero6 != hero2)
			{
				Unit unit6 = hero6.Unit;
				if (unit6 != null && unit6.IsAlive && unit6.UnitController is AIFollowUnit)
				{
					AIFollowUnit aIFollowUnit4 = (AIFollowUnit)unit6.UnitController;
					if (aIFollowUnit4.FollowingUnitDied())
					{
						aIFollowUnit4.ChangeFollowingUnit(unit3);
						num4--;
					}
				}
			}
			num13++;
		}
	}

	public List<LevelPath> CurrentLevelPaths()
	{
		List<LevelPath> list = new List<LevelPath>(heroUnits.Count);
		for (int i = 0; i < heroUnits.Count; i++)
		{
			Unit unit = heroUnits[i];
			if (unit != null && unit.IsAlive)
			{
				LevelPath currentPath = unit.GetCurrentPath();
				if (!list.Contains(currentPath))
				{
					list.Add(currentPath);
				}
			}
		}
		return list;
	}

	public float GetCurrentDistanceToGoal()
	{
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < heroUnits.Count; i++)
		{
			Unit unit = heroUnits[i];
			if (unit != null && unit.IsAlive && !(unit.UnitController is AIFollowUnit))
			{
				num2++;
				float num3 = unit.DistanceToGoal();
				if (num3 > num)
				{
					num = num3;
				}
			}
		}
		return num;
	}

	private void ShakeCameraBehaviour()
	{
		if (cameraShakeIntensity > 0f && pauseWindow == null)
		{
			Transform transform = Camera.main.transform;
			Vector3 position = transform.position + Random.insideUnitSphere * cameraShakeIntensity;
			position.z = transform.position.z;
			transform.position = position;
			transform.rotation = Quaternion.Euler(cameraOriginRotation + new Vector3(0f, 0f, Random.Range(0f - cameraShakeIntensity, cameraShakeIntensity) * 10f));
			cameraShakeIntensity -= cameraShakeDecay * Time.deltaTime;
			if (cameraShakeIntensity <= 0f)
			{
				cameraShakeIntensity = 0f;
				transform.rotation = Quaternion.Euler(cameraOriginRotation);
			}
		}
	}

	public void HeroWantsToRespawn(Hero hero)
	{
		if (IsGameOver())
		{
			return;
		}
		if (IsVersus)
		{
			RespawnHero(hero, 0f);
		}
		else if (hero.RespawnRequiresExtraHealth())
		{
			int num = 0;
			float num2 = 0f;
			for (int i = 0; i < heroes.Count; i++)
			{
				Hero hero2 = heroes[i];
				if (hero2 != hero && hero2.CanDonateHealth())
				{
					num++;
				}
			}
			for (int j = 0; j < heroes.Count; j++)
			{
				Hero hero3 = heroes[j];
				if (hero3 != hero)
				{
					num2 += hero3.RequestHealthToDonate(num);
				}
			}
			if (num2 > 0f)
			{
				RespawnHero(hero, num2);
			}
		}
		else
		{
			RespawnHero(hero, 0f);
		}
	}

	private float VersusRespawnScore(Vector2 position)
	{
		float num = 0.1f;
		for (int i = 0; i < heroUnits.Count; i++)
		{
			Unit unit = heroUnits[i];
			if (unit != null && unit.IsAlive)
			{
				Vector2 vector = position - (Vector2)unit.transform.position;
				float num2 = Mathf.Abs(vector.x);
				float num3 = Mathf.Abs(vector.y);
				float num4 = (num2 + 2f * num3) / 12f;
				num = ((!(num4 > 1f)) ? (num + (num4 * num4 * 5f - 5f)) : (num + (1f - 1f / num4)));
			}
		}
		return num;
	}

	private IEnumerator TakeControlAwayFromUnit(Unit unit, float duration)
	{
		HeroController nullController = (HeroController)(unit.UnitController = new NullHeroController());
		yield return new WaitForSeconds(duration);
		if (unit != null && unit.IsAlive && unit.UnitController == nullController)
		{
			unit.UnitController = null;
		}
	}

	private void RespawnHero(Hero hero, float extraHealth)
	{
		if (levelType != null)
		{
			MetricCollector.OnRespawn(levelType.Id, cameraBehaviour.transform.position, heroes.IndexOf(hero), GetHeroHealthIfActive(0), GetHeroHealthIfActive(1), extraHealth, difficultyType);
		}
		bool flag = hero.IsActive();
		int heroIndex = hero.HeroIndex;
		Unit unit = CreateNewUnit(position: (lastCheckpoint == null) ? GameObject.Find("HeroSpawn").transform.position : ((!IsVersus) ? lastCheckpoint.GetSpawnPosition(heroIndex) : lastCheckpoint.GetRandomSpawnPosition(VersusRespawnScore)), unitType: hero.UnitType, unitController: null, lockToFloor: true, updateAnimator: false);
		unit.EventDied += OnHeroDied;
		unit.ChangeMaxOffset((float)(-heroIndex) * 0.001f);
		unit.SetFriendsGroup(heroFriendUnits);
		cameraBehaviour.AlsoFollowUnit(unit);
		heroUnits.Add(unit);
		unit.EventUsedWeapon += OnHeroUsesWeapon;
		ApplyDifficultyToHeroUnit(unit, difficultyType, GetActivePlayers());
		heroFriendUnits.Add(unit);
		hero.RespawnUnit(unit, extraHealth);
		Data.spawnParticleEffectType.Show(unit.BottomPosition, 0f);
		Data.spawnSoundType.PlayStationary3DSoundClip(unit.BottomPosition);
		if (IsVersus)
		{
			unit.StartCoroutine(TakeControlAwayFromUnit(unit, 0.5f));
			unit.DefaultUnitController.DefaultTargetEnemies = heroUnits;
			unit.AddInfiniteAmmo(VersusSettings.Instance.weaponFamilyType.GetWeaponType(0));
		}
		if (lastCheckpoint != null)
		{
			lastCheckpoint.UnitSpawnedHere(unit);
		}
		if (!flag)
		{
			OnActivePlayersChanged();
		}
	}

	public void OnUnitKilledOtherUnit(Unit killer, Unit victim, WeaponType weaponType, DamageType damageType, bool wasHeadshot)
	{
		bool flag = false;
		for (int i = 0; i < heroes.Count; i++)
		{
			if (heroes[i].LastUnit == killer)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			if (victim.UnitType.UnitAllianceType.IsZombie)
			{
				Stats.UpdateZombiesKilled(1);
			}
			if (!damageType.IsExplosive)
			{
				if (wasHeadshot)
				{
					consecutiveHeadshots++;
					Stats.UpdateHeadshots(1);
					if (consecutiveHeadshots == 25)
					{
						AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.ConsecutivelyKillWithHeadshot);
					}
				}
				else
				{
					consecutiveHeadshots = 0;
				}
			}
			if (firstCheckpointWhereKilledUnitsWithWeapon < 0 && weaponType != null && weaponType != Data.vinnieKickWeaponType)
			{
				firstCheckpointWhereKilledUnitsWithWeapon = lastCheckpointId;
			}
		}
		if (!IsVersus)
		{
			return;
		}
		bool flag2 = false;
		for (int j = 0; j < heroUnits.Count; j++)
		{
			if (heroUnits[j] == victim)
			{
				flag2 = true;
				break;
			}
		}
		if (!flag2)
		{
			return;
		}
		Hero hero = heroes.Find((Hero h) => h.LastUnit == killer);
		if (hero != null && killer != victim)
		{
			hero.IncreaseKills();
			if (!IsGameOver() && VersusSettings.Instance.HasKillLimit && hero.Score >= VersusSettings.Instance.GetKillLimit)
			{
				EndVersusMatch();
			}
		}
	}

	public void OnUnitDied(Unit unit, Object sourceObject)
	{
		if (!IsVersus)
		{
			return;
		}
		Hero hero = heroes.Find((Hero h) => h.Unit == unit || h.LastUnit == unit);
		if (hero == null)
		{
			return;
		}
		if (unit == sourceObject)
		{
			hero.IncreaseDeaths(true);
			return;
		}
		if (sourceObject is Unit)
		{
			hero.IncreaseDeaths();
			return;
		}
		Unit pushSourceUnit = unit.LastPushSource as Unit;
		if (pushSourceUnit != null)
		{
			Hero hero2 = heroes.Find((Hero h) => h.Unit == pushSourceUnit || h.LastUnit == pushSourceUnit);
			hero2.IncreaseKills();
			hero.IncreaseDeaths();
			if (!IsGameOver() && VersusSettings.Instance.HasKillLimit && hero2.Score >= VersusSettings.Instance.GetKillLimit)
			{
				EndVersusMatch();
			}
		}
		else
		{
			hero.IncreaseDeaths(true);
		}
	}

	private void OnHeroUsesWeapon(Unit unit, InventoryWeapon inventoryWeapon)
	{
		if (firstCheckpointWhereNonLuparaWasUsed < 0 && inventoryWeapon.WeaponType != Data.luparaWeaponType && inventoryWeapon.WeaponType != Data.vinnieKickWeaponType)
		{
			firstCheckpointWhereNonLuparaWasUsed = lastCheckpointId;
		}
		if (firstCheckpointWhereNonMagnumWasUsed < 0 && inventoryWeapon.WeaponType != Data.magnumWeaponType && inventoryWeapon.WeaponType != Data.vinnieKickWeaponType)
		{
			firstCheckpointWhereNonMagnumWasUsed = lastCheckpointId;
		}
	}

	public void OnUnitDiedByFire(Unit unit)
	{
		UnitAllianceType unitAllianceType = unit.UnitAllianceType;
		if (unitAllianceType.IsArmy || unitAllianceType.IsGangster || unitAllianceType.IsZombie)
		{
			killedInFire++;
			if (levelType != null && levelType == Data.alleyStreetLevelType && killedInFire == 20)
			{
				AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.WickerMan);
			}
		}
		if (unitAllianceType.IsZombie)
		{
			Stats.UpdateZombiesKilled(1);
		}
	}

	public void ShowChangeControls(bool enabled)
	{
	}

	public void ShowHint(Unit unit, HintType hintType, bool show)
	{
		Hero hero = heroes.Find((Hero h) => h.LastUnit == unit);
		if (hero != null)
		{
			if (heroes.Count <= 1)
			{
				ShowGlobalHint(hero, hintType, show);
			}
			else
			{
				hero.ShowHint(hintType, show);
			}
		}
	}

	private void ShowGlobalHint(Hero hero, HintType hintType, bool show)
	{
		hintShower.ShowHint(hintType, hero.ControllerPrefix(), show);
	}

	private void StartVersusCountdown()
	{
		HeroController unitController = new NullHeroController();
		for (int i = 0; i < heroUnits.Count; i++)
		{
			Unit unit = heroUnits[i];
			if (unit != null && unit.IsAlive)
			{
				unit.UnitController = unitController;
			}
		}
		ChangeState(State.COUNT_DOWN);
	}

	private void StartVersusMatch()
	{
		for (int i = 0; i < heroUnits.Count; i++)
		{
			Unit unit = heroUnits[i];
			if (unit != null && unit.IsAlive)
			{
				unit.UnitController = null;
			}
		}
		ChangeState(State.INITED);
	}

	private void OnHeroDied(Unit unit)
	{
		diedInLevel = true;
		if (levelType != null)
		{
			MetricCollector.OnHeroDeath(levelType.Id, unit.transform.position, heroes.FindIndex((Hero h) => h.LastUnit == unit), GetHeroHealthIfActive(0), GetHeroHealthIfActive(1), difficultyType);
		}
		heroUnits.Remove(unit);
		if (!IsCoop || IsGameOver())
		{
			return;
		}
		for (int num = 0; num < heroes.Count; num++)
		{
			Unit unit2 = heroes[num].Unit;
			if (unit2 != null && unit2.IsAlive && unit2 != unit)
			{
				return;
			}
		}
		ChangeToGameOver(false);
		LevelCoroutineHelper.BeginCoroutine(DelayedRestartCheckpoint(2.5f));
	}

	private void OnActivePlayersChanged()
	{
		int activePlayers = GetActivePlayers();
		for (int i = 0; i < heroes.Count; i++)
		{
			Hero hero = heroes[i];
			Unit unit = hero.Unit;
			if (unit != null)
			{
				ApplyDifficultyToHeroUnit(hero.Unit, difficultyType, activePlayers);
			}
		}
		if (EventActivePlayerChanged != null)
		{
			EventActivePlayerChanged(activePlayers);
		}
	}

	public void OnHeroLeft(Hero hero)
	{
		OnActivePlayersChanged();
	}

	private IEnumerator DelayedRestartCheckpoint(float delay)
	{
		if (delay > 0f)
		{
			yield return new WaitForSeconds(delay);
		}
		RestartCheckpoint(lastCheckpointId);
	}

	private void TogglePause()
	{
		if (activeCutscene == null && pauseWindow == null && loginRequestWindow == null && controllerDisconnectedWindow == null && pauseWindowClosedFrame != Time.frameCount)
		{
			OpenPauseWindow();
		}
		else if (pauseWindow != null && pauseWindow.visible)
		{
			ClosePauseWindow();
		}
	}

	private void OpenPauseWindow()
	{
		if (pauseWindow == null && versusScoreWindow == null)
		{
			SoundManager.Instance.PauseNonMusic(true);
			ShowCursor(true);
			if (IsVersus)
			{
				pauseWindow = new PauseWindow(difficultyType.ID, PauseWindowUnPause, RestartCheckpoint, RestartLevel, ExitToVersusSettings);
			}
			else
			{
				pauseWindow = new PauseWindow(difficultyType.ID, PauseWindowUnPause, RestartCheckpoint, RestartLevel, ExitToMainMenu);
			}
			pauseWindow.Closed += OnPauseWindowClosed;
		}
	}

	private void OnPauseWindowClosed()
	{
		pauseWindowClosedFrame = Time.frameCount;
		OnDifficultyChanged(Data.DifficultyTypeId2Object(pauseWindow.GetDifficultyIndex()));
		pauseWindow = null;
	}

	private void PauseWindowUnPause()
	{
		ClosePauseWindow();
	}

	private void ClosePauseWindow(bool unPauseNonMusic = true)
	{
		if (pauseWindow != null)
		{
			ShowCursor(false);
			if (unPauseNonMusic)
			{
				SoundManager.Instance.PauseNonMusic(false);
			}
			pauseWindow.Close();
			pauseWindow = null;
		}
	}

	public void OnStartCutscene(PlayCutsceneAction playCutsceneAction)
	{
		UIManager.Instance.ActivateMenu("HUD", false);
		UIManager.Instance.ActivateMenu("Cutscenes", true);
		if (pauseWindow != null)
		{
			ClosePauseWindow();
		}
		activeCutscene = playCutsceneAction;
		SoundManager.Instance.MuteAllSoundEffects(true);
		for (int i = 0; i < heroes.Count; i++)
		{
			Unit unit = heroes[i].Unit;
			if (unit != null && unit.IsAlive)
			{
				unit.StopAttack();
			}
		}
		StopRumbleForAllConsoleControllers();
	}

	private void StopCutscene()
	{
		if (activeCutscene != null)
		{
			activeCutscene.StopPlaying();
		}
	}

	public void OnStopCutscene(PlayCutsceneAction playCutsceneAction)
	{
		UIManager.Instance.ActivateMenu("HUD", true);
		UIManager.Instance.ActivateMenu("Cutscenes", false);
		SoundManager.Instance.MuteAllSoundEffects(false);
		if (activeCutscene != null)
		{
			cutsceneSkippedFrameCount = Time.frameCount;
			activeCutscene = null;
			cameraBehaviour.InstantFocus();
		}
	}

	public void ReachCheckpoint(LevelCheckpoint checkpoint)
	{
		int id = checkpoint.id;
		if (id > lastCheckpointId && levelType != null && levelType.IsCoopLevel)
		{
			lastCheckpointId = id;
			lastCheckpoint = checkpoint;
			levelSave = new LevelSave();
			SaveToLevelSave(levelSave, levelType, lastCheckpointId, false);
			Stats.SaveToPlayerPrefs(true);
			SaveLoad.SaveLevelCheckpoint(levelSave);
			SaveLoad.SaveToFile(true);
		}
	}

	private void SaveToLevelSave(LevelSave levelSave, LevelType levelType, int checkpoint, bool alwaysAtFullHealth)
	{
		levelSave.levelType = levelType;
		levelSave.difficultyType = difficultyType;
		levelSave.checkpoint = checkpoint;
		levelSave.heroSaves = new UnitSave[heroes.Count];
		for (int i = 0; i < heroes.Count; i++)
		{
			Hero hero = heroes[i];
			levelSave.heroSaves[i] = hero.GetNewUnitSave(alwaysAtFullHealth);
		}
	}

	private void SaveChapterSelect(LevelType levelType)
	{
		LevelSave levelSave = SaveLoad.GetChapterSelectSave(levelType);
		if (levelSave == null)
		{
			levelSave = new LevelSave();
		}
		SaveToLevelSave(levelSave, levelType, 0, true);
		SaveLoad.SaveLevelChapter(levelSave);
	}

	private void RestartCheckpoint()
	{
		if (levelType != null)
		{
			MetricCollector.OnRestartCheckpoint(levelType.Id, lastCheckpointId, cameraBehaviour.transform.position, GetHeroHealthIfActive(0), GetHeroHealthIfActive(1), difficultyType);
		}
		RestartCheckpoint(lastCheckpointId);
	}

	private void RestartLevel()
	{
		ResetVersusScoreMenu();
		if (levelType != null)
		{
			MetricCollector.OnRestartLevel(levelType.Id, cameraBehaviour.transform.position, GetHeroHealthIfActive(0), GetHeroHealthIfActive(1), difficultyType);
		}
		ClosePauseWindow(false);
		if (levelType != null)
		{
			GameState.master.ChangeGameStateWithLoadingScreen(new LevelGameState(levelType, difficultyType));
		}
	}

	private void RestartCheckpoint(int checkpointId)
	{
		ClosePauseWindow(false);
		if (levelType == null)
		{
			return;
		}
		if (IsVersus)
		{
			RestartLevel();
			return;
		}
		if (levelSave != null && levelSave.checkpoint == checkpointId)
		{
			GameState.master.ChangeGameStateWithLoadingScreen(new LevelGameState(levelSave, difficultyType));
		}
		else
		{
			GameState.master.ChangeGameStateWithLoadingScreen(new LevelGameState(levelType, difficultyType));
		}
	}

	private void ExitToMainMenu()
	{
		GoToMainMenu();
		if (levelType != null)
		{
			MetricCollector.OnExitToMainMenu(levelType.Id, cameraBehaviour.transform.position, GetHeroHealthIfActive(0), GetHeroHealthIfActive(1), difficultyType);
		}
	}

	private void ExitToVersusSettings()
	{
		StopRumbleForAllConsoleControllers();
		VersusSettings.returnedFromVersusGame = true;
		GoToMainMenu();
	}

	private void GoToMainMenu()
	{
		StopRumbleForAllConsoleControllers();
		ResetVersusScoreMenu();
		ClosePauseWindow(false);
		GameState.master.ChangeGameStateWithLoadingScreen(new MainMenuGameState());
	}

	private void ResetVersusScoreMenu()
	{
		if (versusScoreWindow != null)
		{
			versusScoreWindow.Close();
		}
		versusScoreWindow = null;
	}

	private IEnumerator DelayedLevelComplete(float delay)
	{
		ChangeToGameOver(true);
		if (delay > 0f)
		{
			for (int heroIndex = 0; heroIndex < heroes.Count; heroIndex++)
			{
				Hero hero = heroes[heroIndex];
				hero.MakeInvulnerable();
			}
			yield return new WaitForSeconds(delay);
		}
		LevelComplete();
	}

	public void DebugLevelComplete()
	{
		LevelComplete();
	}

	private void LevelComplete()
	{
		if (this.levelType != null)
		{
			Stats.UpdateLevelCompleteDifficulty(this.levelType.Id, difficultyType.ID);
		}
		messageLabel.enabled = false;
		if (!diedInLevel && this.levelType == Data.stripclubLevelType && difficultyType.ID >= Data.normalDifficultyType.ID)
		{
			AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.CompleteStripclubWithoutDying);
		}
		if (firstCheckpointWhereNonLuparaWasUsed < 0 && this.levelType == Data.sewersLevelType)
		{
			AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.CompleteSewers);
		}
		if (firstCheckpointWhereNonMagnumWasUsed < 0 && this.levelType == Data.brokenBridgeLevelType)
		{
			AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.SurviveBrokenBridge);
		}
		if (firstCheckpointWhereKilledUnitsWithWeapon < 0)
		{
			if (this.levelType == Data.bridgeLevelType)
			{
				AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.SurviveArmyStronghold);
			}
			else if (this.levelType == Data.constructionSiteType)
			{
				AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.SurviveConstructionSite);
			}
		}
		if (this.levelType == null)
		{
			if (IsVersus)
			{
				versusScoreWindow = new VersusScoreWindow(ExitToVersusSettings, RestartLevel);
			}
			else
			{
				GameState.master.ChangeGameStateWithLoadingScreen(new MainMenuGameState());
			}
			return;
		}
		MetricCollector.OnLevelComplete(this.levelType.Id, GetHeroHealthIfActive(0), GetHeroHealthIfActive(1), difficultyType);
		Stats.SaveToPlayerPrefs(true);
		LevelType levelType = Data.GetLevelType(this.levelType.Id + 1);
		if (levelType != null && levelType.IsCoopLevel && !Data.CONVENTION_DEMO && !Data.PROMO_DEMO)
		{
			LevelSave save = new LevelSave();
			SaveToLevelSave(save, levelType, 0, true);
			SaveLoad.SaveLevelCheckpoint(save);
			SaveChapterSelect(levelType);
			SaveLoad.SaveToFile(true);
			GameState.master.ChangeGameStateWithLoadingScreen(new LevelGameState(save, difficultyType));
		}
		else if (this.levelType.IsVersusLevel)
		{
			versusScoreWindow = new VersusScoreWindow(ExitToVersusSettings, RestartLevel);
		}
		else
		{
			GameState.master.ChangeGameStateWithLoadingScreen(new MainMenuGameState());
		}
	}

	private void EndVersusMatch()
	{
		if (IsGameOver())
		{
			return;
		}
		ChangeToGameOver(true);
		for (int i = 0; i < heroes.Count; i++)
		{
			Hero hero = heroes[i];
			hero.MakeInvulnerable();
			hero.OnGameOver(true);
			hero.AllowRespawning(false);
			Unit unit = hero.Unit;
			if (unit != null && unit.IsAlive)
			{
				unit.MakeUnitHittable(false);
				unit.UnitController = new NullHeroController();
			}
		}
		messageLabel.text = Language.Get("GAME_OVER").Replace("/n", "\n");
		messageLabel.enabled = true;
		LevelCoroutineHelper.BeginCoroutine(DelayedLevelComplete(3f));
	}

	private void ChangeToGameOver(bool success)
	{
		gameOverSuccess = success;
		for (int i = 0; i < heroes.Count; i++)
		{
			heroes[i].OnGameOver(success);
		}
		ChangeState(State.GAME_OVER);
	}

	private void CreateLightning(float intensity)
	{
		if (lightning == null)
		{
			Vector3 position = cameraBehaviour.transform.position + new Vector3(0f, 0f, -10f);
			lightning = ((GameObject)Object.Instantiate(Resources.Load("Prefabs/Misc/Lightning"), position, Quaternion.identity)).GetComponent<Lightning>();
			lightning.GetComponent<Light>().intensity = intensity;
			lightning.ActivateThunder(cameraBehaviour.gameObject);
		}
	}

	private void StopLightning()
	{
		if (lightning != null)
		{
			Object.Destroy(lightning.gameObject);
			lightning = null;
		}
	}

	private void AssignCameraLimits()
	{
		List<CameraLimit> list = Resources.FindObjectsOfTypeAll<CameraLimit>().ToList();
		foreach (CameraLimit item in list)
		{
			item.Init(cameraBehaviour);
		}
		cameraBehaviour.SetCameraLevelLimits(list);
	}

	public bool IsGameOver()
	{
		return state == State.GAME_OVER;
	}

	public bool IsFailedGameOver()
	{
		return state == State.GAME_OVER && !gameOverSuccess;
	}

	public bool MarkLevelAsCompleted()
	{
		if (!IsGameOver())
		{
			ChangeToGameOver(true);
		}
		return gameOverSuccess;
	}

	public void LevelCompleted()
	{
		if (!IsFailedGameOver())
		{
			LevelComplete();
		}
	}

	private void ShowCursor(bool show)
	{
		Screen.lockCursor = true;
		Cursor.visible = false;
	}

	private void ChangeState(State newState)
	{
		if (newState == State.COUNT_DOWN)
		{
			timeUntilStart = 3f;
			messageLabel.text = string.Empty + Mathf.CeilToInt(timeUntilStart);
			messageLabel.enabled = true;
		}
		state = newState;
	}

	private void OnSpeechPause()
	{
		OpenPauseWindow();
	}

	private void OnSpeechPlay()
	{
		ClosePauseWindow();
	}

	private void OnSpeechMenu()
	{
		OpenPauseWindow();
	}

	private void NoUserSignedInHandler()
	{
		DisconnectedController_HandleActions();
	}

	private void OnContrainedModeChanged(bool constrained)
	{
		GameState.master.OnApplicationFocus(!constrained);
	}

	private void OnUserStateChanged(int userID, bool signedIn)
	{
	}

	private void OnMainUserChangedHandler()
	{
		GoToIntroEngagementWindow();
	}

	private void OnJoystickStateChanged(uint joystickID, bool connected)
	{
		if (!connected && controllerDisconnectedWindow == null && UserControllerManager.Instance.GetPairedUserIDForjoystickID(joystickID) != -1)
		{
			OpenControllerDisconnectedWindow(joystickID);
		}
		else if (controllerDisconnectedWindow != null && UserControllerManager.Instance.AllJoysticksConnected())
		{
			CloseControllerDisconnectedWindow();
		}
	}

	private void OpenControllerDisconnectedWindow(uint joystickID)
	{
		string empty = string.Empty;
		int num = UserControllerManager.Instance.GetHeroIndexForJoystickID((int)joystickID) + 1;
		empty = empty + Language.Get("CONTROLLER_DISC_MESSAGE1").Replace("<1>", num + " - " + PlayerContainerManager.Instance.FindUsernameForJoystickID(joystickID) + " ") + "\n";
		empty += "\n";
		empty = empty + Language.Get("CONTROLLER_DISC_MESSAGE2").Replace("<1>", num.ToString()) + "\n";
		empty = empty + "-" + Language.Get("CONTROLLER_RECONNECT1") + "\n";
		string text = "x";
		text = Data.FontButtons.WIIU.ABtn;
		if (UserControllerManager.Instance.pairedUserControllerList.Count > 1)
		{
			int num2 = ((num > 1) ? 1 : (num + 1));
			empty += "\n";
			empty = empty + Language.Get("CONTROLLER_DISC_MESSAGE2").Replace("<1>", num2.ToString()) + "\n";
			string text2 = "Y";
			text2 = Data.FontButtons.WIIU.YBtn;
			empty = empty + "-" + Language.Get("CONTROLLER_RECONNECT3").Replace("<1>", " " + text2) + "\n";
		}
		ClosePauseWindow();
		controllerDisconnectedWindow = new MessageMenuWindow(empty, 1.5f, 35);
		Time.timeScale = 0f;
	}

	private void CloseControllerDisconnectedWindow()
	{
		if (controllerDisconnectedWindow != null)
		{
			controllerDisconnectedWindow.Hide();
			controllerDisconnectedWindow.Close();
			controllerDisconnectedWindow = null;
			OpenPauseWindow();
		}
	}

	private void DisconnectedController_HandleActions()
	{
		if (controllerDisconnectedWindow == null)
		{
			return;
		}
		if (PS4ProfileManager.Input.IsKeyDown(9))
		{
			GoToIntroEngagementWindow();
		}
		PS4UserController controller;
		if (PS4ProfileManager.Input.IsKeyDown(2) && PS4ProfileManager.Input.GetFirstUsedPS4Controller(out controller))
		{
			int pairedUserIDForjoystickID = UserControllerManager.Instance.GetPairedUserIDForjoystickID(controller.JoyStickID);
			if (pairedUserIDForjoystickID == -1 && UserControllerManager.Instance.TakeOverFirstFoundDisconnectedController(controller.JoyStickID, controller.Info.userId))
			{
				CloseControllerDisconnectedWindow();
			}
		}
	}

	private void GoToIntroEngagementWindow()
	{
		goToIntroWindowWhenInitialised = true;
	}

	private void GoToIntroEngagementWindowWhenReady()
	{
		VersusSettings.Instance.Reset();
		PlayerContainerManager.Instance.ResetPlayerContainers();
		if (controllerDisconnectedWindow != null)
		{
			controllerDisconnectedWindow.Hide();
			controllerDisconnectedWindow.Close();
			controllerDisconnectedWindow = null;
		}
		GameState.uiManager.HideAllMenus();
		GameState.master.ChangeGameStateWithLoadingScreen(new MainMenuGameState(true));
	}

	public void RumbleForAllConsoleControllers(float force)
	{
		foreach (Hero hero in heroes)
		{
			if (hero != null && hero.Unit != null)
			{
				hero.Rumble(force);
			}
		}
	}

	public void StopRumbleForAllConsoleControllers()
	{
		foreach (Hero hero in heroes)
		{
			if (hero != null)
			{
				hero.StopRumble();
			}
		}
	}
}
