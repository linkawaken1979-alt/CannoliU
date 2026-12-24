using UnityEngine;

public class Hero
{
	private enum State
	{
		INITIAL = 0,
		ALIVE = 1,
		DEAD = 2,
		WAITING_RESPAWN = 3,
		IS_INACTIVE = 4
	}

	private const float PRE_RESPAWN_TIME = 3f;

	private const float UNHITTABLE_TIME = 1.2f;

	private const float backButtonPressTime = 2f;

	private State state;

	public UnitUI unitUI;

	private Unit unit;

	private float timeUntilRespawnAllowed;

	private float timeUntilHeroLeft;

	private HeroController defaultUnitController;

	private bool instantRespawn;

	private bool forceRespawn;

	private bool allowRespawns = true;

	private bool gameOver;

	private float nextUnHittableStop;

	private bool saveOnDeath;

	private bool weaponSwitchOnPickup;

	private UnitSave unitSave;

	private float lastBackButtonTime = -3f;

	private float secondLastBackButtonTime = -3f;

	private int lastBackButtonFrame = -1;

	public int HeroIndex { get; set; }

	public int JoystickID { get; private set; }

	public HeroType HeroType { get; private set; }

	public UnitType UnitType
	{
		get
		{
			return HeroType.UnitType;
		}
	}

	public bool CanBePlayerControlled
	{
		get
		{
			return HeroType.CanBePlayerControlled;
		}
	}

	public UnitType OutOfScreenUnitType
	{
		get
		{
			return HeroType.OutOfScreenUnitType;
		}
	}

	public int Score
	{
		get
		{
			return Kills - SuicideDeaths;
		}
	}

	public int Kills { get; private set; }

	public int Deaths { get; private set; }

	public int SuicideDeaths { get; private set; }

	public bool IsInViewCache { get; set; }

	public Unit Unit
	{
		get
		{
			return unit;
		}
		set
		{
			if (unit != value)
			{
				if (unit != null)
				{
					unit.EventDamageTaken -= OnUnitTakenDamage;
					unit.EventDied -= OnHeroDied;
				}
				if (value != null)
				{
					value.EventDamageTaken += OnUnitTakenDamage;
					value.EventDied += OnHeroDied;
				}
				nextUnHittableStop = Time.timeSinceLevelLoad + 1.2f;
				unit = value;
				if (unitUI != null)
				{
					unitUI.ChangeUnit(unit);
				}
				if (unit != null)
				{
					SetDefaultController(unit);
					LastUnit = value;
					unit.Hero = this;
				}
			}
		}
	}

	public Unit LastUnit { get; private set; }

	public Hero(Unit unit, HeroType heroType, bool showScore, bool weaponSwitchOnPickup, bool forceRespawn, bool saveOnDeath, int joystickID = 0, int heroIndex = -1)
	{
		HeroType = heroType;
		HeroIndex = heroIndex;
		HeroIndex = UserControllerManager.Instance.GetHeroIndexForJoystickID(joystickID);
		this.forceRespawn = forceRespawn;
		this.saveOnDeath = saveOnDeath;
		JoystickID = joystickID;
		InitDefaultController();
		Unit = unit;
		if (UnitType.UnitUIType != null)
		{
			int heroIndex2 = HeroIndex;
			if (unit != null)
			{
				unitUI = new UnitUI(UnitType.UnitUIType, unit.GetInventoryWeapons(), heroIndex2);
				unitUI.ChangeUnit(unit);
			}
			else
			{
				unitUI = new UnitUI(UnitType.UnitUIType, null, heroIndex2);
			}
			if (showScore)
			{
				unitUI.ShowScore(Score);
			}
		}
		if (unit == null)
		{
			ChangeState(State.IS_INACTIVE);
			this.unitSave = new UnitSave();
			return;
		}
		UnitSave unitSave = new UnitSave();
		Unit.SaveToUnitSave(unitSave);
		this.unitSave = unitSave;
		ChangeState(State.ALIVE);
	}

	public void IncreaseKills()
	{
		Kills++;
		if (LastUnit != null)
		{
			FloatingImage.CreateNewPlus().Init(LastUnit.transform, null);
		}
		unitUI.ShowScore(Score);
	}

	public void IncreaseDeaths(bool suicide = false)
	{
		Deaths++;
		if (suicide)
		{
			if (LastUnit != null)
			{
				FloatingImage.CreateNewMinus().Init(LastUnit.transform, null);
			}
			SuicideDeaths++;
		}
		unitUI.ShowScore(Score);
	}

	public bool IsActive()
	{
		return state != State.IS_INACTIVE;
	}

	public string ControllerPrefix()
	{
		if (defaultUnitController != null)
		{
			return defaultUnitController.KeybindingType.Prefix;
		}
		return null;
	}

	public UnitSave GetNewUnitSave(bool fullHealth)
	{
		if (Unit != null && Unit.IsAlive)
		{
			UnitSave unitSave = new UnitSave();
			Unit.SaveToUnitSave(unitSave);
			if (fullHealth)
			{
				unitSave.hitPoints = UnitType.StartHitPoints;
			}
			return unitSave;
		}
		if (fullHealth)
		{
			this.unitSave.hitPoints = UnitType.StartHitPoints;
		}
		return this.unitSave;
	}

	public void SetUnitSave(UnitSave unitSave)
	{
		this.unitSave = unitSave;
	}

	private void UpdateScore()
	{
	}

	public void KeepUnhittable()
	{
		if (nextUnHittableStop > 0f)
		{
			nextUnHittableStop = float.PositiveInfinity;
		}
	}

	public void MakeUnitHittableInstantly(bool hittable)
	{
		if (unit != null)
		{
			if (hittable)
			{
				nextUnHittableStop = -1f;
			}
			else
			{
				nextUnHittableStop = Time.timeSinceLevelLoad + 1.2f;
			}
			unit.MakeUnitHittable(hittable);
		}
	}

	public void OnHeroDied(Unit diedUnit)
	{
		StopRumble();
		if (saveOnDeath)
		{
			UnitSave unitSave = new UnitSave();
			Unit.SaveToUnitSave(unitSave);
			unitSave.hitPoints = 0f;
			this.unitSave = unitSave;
		}
		Unit = null;
		ChangeState(State.DEAD);
		timeUntilRespawnAllowed = 5f;
	}

	public void Rumble(float force)
	{
		if (defaultUnitController is ConsoleController)
		{
			((ConsoleController)defaultUnitController).SetRumble(force);
		}
	}

	public void StopRumble()
	{
		if (defaultUnitController is ConsoleController)
		{
			((ConsoleController)defaultUnitController).StopRumble();
		}
	}

	private void OnUnitTakenDamage(Unit unit, float amount)
	{
		Rumble(Mathf.Clamp(0.4f + amount * 0.025f, 0.4f, 1f));
	}

	public void OnGameOver(bool success)
	{
		gameOver = true;
		if (unitUI != null)
		{
			unitUI.OnGameOver(success);
		}
	}

	public bool CanDonateHealth()
	{
		return state == State.ALIVE && unit != null && unit.CanDonateHealth();
	}

	public float RequestHealthToDonate(int players)
	{
		if (state == State.ALIVE && unit != null)
		{
			return unit.RequestHealthForRevive(players);
		}
		return 0f;
	}

	public bool JustDied()
	{
		return state == State.DEAD && timeUntilRespawnAllowed > 3f;
	}

	public bool CanRespawn()
	{
		return CanRespawnNow() || (state == State.DEAD && timeUntilRespawnAllowed <= 3f);
	}

	public bool CanRespawnNow()
	{
		return (state == State.WAITING_RESPAWN || state == State.IS_INACTIVE) && allowRespawns;
	}

	public void AllowRespawning(bool allow)
	{
		allowRespawns = allow;
	}

	public bool RespawnRequiresExtraHealth()
	{
		return unitSave.hitPoints <= 0f;
	}

	public void WillRespawnSoon()
	{
		instantRespawn = true;
		if (unitUI != null)
		{
			unitUI.WillDoInstantRespawn(Mathf.CeilToInt(timeUntilRespawnAllowed));
		}
	}

	public void RespawnUnit(Unit unit, float extraHealth)
	{
		unitSave.hitPoints += extraHealth;
		unit.LoadFromUnitSave(unitSave);
		instantRespawn = false;
		if (LastUnit != null)
		{
			LastUnit.Hide();
			LastUnit.StartCoroutine(LastUnit.DelayedDestroyGameObject(5f));
		}
		Unit = unit;
		ChangeState(State.ALIVE);
		if (unitUI != null)
		{
			unitUI.ChangeUnit(unit);
		}
	}

	public int AddWeapon(WeaponType weaponType, int ammo, bool suggestWeaponSwitch, bool silent = false)
	{
		if (Unit != null)
		{
			return Unit.AddWeapon(weaponType, ammo, weaponSwitchOnPickup && suggestWeaponSwitch, silent);
		}
		return unitSave.AddWeapon(UnitType, weaponType, ammo, weaponSwitchOnPickup && suggestWeaponSwitch);
	}

	public void AddWeaponWithPickupEffect(GameObject weaponPickupObject, WeaponType weaponType, int ammo, bool suggestWeaponSwitch, Vector3 startPosition)
	{
		int ammo2 = AddWeapon(weaponType, ammo, weaponSwitchOnPickup && suggestWeaponSwitch);
		unitUI.AddWeaponPickupEffect(weaponPickupObject, weaponType, ammo2, startPosition);
	}

	public void AddAmmoWithPickupEffect(GameObject ammoPickup, WeaponType weaponType, int ammo, Vector3 startPosition)
	{
		int ammo2 = AddAmmo(weaponType, ammo);
		unitUI.AddAmmoPickupEffect(ammoPickup, weaponType, ammo2, startPosition);
	}

	public int AddAmmo(WeaponType weaponType, int ammo)
	{
		if (Unit != null)
		{
			return Unit.AddAmmo(weaponType, ammo);
		}
		return unitSave.AddAmmo(UnitType, weaponType, ammo);
	}

	public void ChangeWeaponInstantly(WeaponType weaponType, bool updateAnimator)
	{
		if (Unit != null)
		{
			Unit.ChangeWeaponInstantly(weaponType, updateAnimator);
		}
		else
		{
			unitSave.ChangeWeaponInstantly(UnitType, weaponType);
		}
	}

	public void Update()
	{
		if (!gameOver)
		{
			if (state == State.DEAD)
			{
				float num = timeUntilRespawnAllowed;
				timeUntilRespawnAllowed -= Time.deltaTime;
				if (timeUntilRespawnAllowed <= 0f)
				{
					timeUntilRespawnAllowed = 0f;
					if (instantRespawn || forceRespawn)
					{
						LevelGameState.Instance.HeroWantsToRespawn(this);
					}
					else
					{
						ChangeState(State.WAITING_RESPAWN);
					}
				}
				else if (timeUntilRespawnAllowed <= 3f && (int)timeUntilRespawnAllowed != (int)num && unitUI != null)
				{
					unitUI.UpdateTimeUntilSpawn(instantRespawn || forceRespawn, Mathf.CeilToInt(timeUntilRespawnAllowed));
				}
			}
			else if (state == State.WAITING_RESPAWN)
			{
				if (timeUntilHeroLeft > 0f)
				{
					timeUntilHeroLeft -= Time.deltaTime;
					if (timeUntilHeroLeft <= 0f)
					{
						ChangeState(State.IS_INACTIVE);
						timeUntilHeroLeft = 0f;
						LevelGameState.Instance.OnHeroLeft(this);
					}
				}
			}
			else if (state == State.ALIVE && nextUnHittableStop >= 0f && Time.timeSinceLevelLoad >= nextUnHittableStop)
			{
				if (unit != null)
				{
					unit.MakeUnitHittable(true);
				}
				nextUnHittableStop = -1f;
			}
		}
		if (unitUI != null)
		{
			unitUI.Update();
		}
		if (Data.CHEAT_CODES_ACTIVE)
		{
			UpdateCheats();
		}
	}

	public void SetHealth(float amount)
	{
		if (Unit != null)
		{
			Unit.SetHealth(amount);
		}
		else
		{
			unitSave.hitPoints = amount;
		}
	}

	public void ShowHint(HintType hint, bool show)
	{
		if (unitUI != null)
		{
			unitUI.ShowHint(hint, defaultUnitController.KeybindingType.Prefix, show);
		}
	}

	public float HealWithPickupEffect(float amount, Vector3 healthPosition)
	{
		if (Unit != null)
		{
			float num = Mathf.Min(Unit.UnitType.StartHitPoints - Unit.HitPoints, amount);
			if (unitUI != null)
			{
				unitUI.AddHealthPickupEffect(num, healthPosition);
			}
			Stats.UpdateCannoliEaten(1);
			Unit.Heal(num);
			return num;
		}
		return Heal(amount);
	}

	public float Heal(float amount)
	{
		if (Unit != null)
		{
			return Unit.Heal(amount);
		}
		float result = Mathf.Min(UnitType.StartHitPoints, unitSave.hitPoints + amount) - unitSave.hitPoints;
		unitSave.hitPoints = Mathf.Min(UnitType.StartHitPoints, unitSave.hitPoints + amount);
		return result;
	}

	public float GetHealth()
	{
		if (Unit != null)
		{
			return Unit.HitPoints;
		}
		return unitSave.hitPoints;
	}

	public void SetHealthBarSpeed(float speed)
	{
		if (unitUI != null)
		{
			unitUI.SetHealthBarSpeed(speed);
		}
	}

	public void DestroyUI()
	{
		if (unitUI != null)
		{
			unitUI.DestroyUI();
		}
	}

	public bool PressedStartButton()
	{
		if (defaultUnitController != null)
		{
			return defaultUnitController.PressedStart();
		}
		return false;
	}

	public bool PressedBackButtonSecondTime()
	{
		if (defaultUnitController != null && defaultUnitController.PressedBack())
		{
			if (lastBackButtonFrame != Time.frameCount)
			{
				secondLastBackButtonTime = lastBackButtonTime;
				lastBackButtonTime = Time.realtimeSinceStartup;
				lastBackButtonFrame = Time.frameCount;
			}
			return lastBackButtonTime - secondLastBackButtonTime <= 2f;
		}
		return false;
	}

	public bool PressedBackButton()
	{
		if (defaultUnitController != null)
		{
			return defaultUnitController.PressedBack();
		}
		return false;
	}

	public bool PressedAnyButton()
	{
		if (defaultUnitController != null)
		{
			return defaultUnitController.PressedAnyButton();
		}
		return false;
	}

	public bool PressedJoinButton()
	{
		if (defaultUnitController != null)
		{
			return defaultUnitController.PressedJoinBtn();
		}
		return false;
	}

	public void IgnoreJoinButton()
	{
		defaultUnitController.IgnoreJoinButton();
	}

	private void InitDefaultController()
	{
		if (HeroType.CanBePlayerControlled)
		{
			int heroIndex = HeroIndex;
			heroIndex = JoystickID;
			AssignControllerToHero(heroIndex);
		}
	}

	public void TakeOverHeroWithKeyBindingIndex(int keybindingIndex)
	{
		JoystickID = keybindingIndex;
		AssignControllerToHero(JoystickID);
		if (Unit != null)
		{
			SetDefaultController(Unit);
		}
	}

	public void AssignControllerToHero(int keybindingIndex)
	{
		Data.KeybindingTypeId keybindingTypeId = (Data.KeybindingTypeId)SettingsSave.playerKeybindingTypes[keybindingIndex];
		if (Data.KeybindingTypeId2Object(keybindingTypeId) == null)
		{
			keybindingTypeId = Data.KeybindingTypeId.PS4_CONTROLLER1;
		}
		defaultUnitController = new ConsoleController(HeroIndex, (uint)JoystickID);
		defaultUnitController.LinkKeyBindings(keybindingTypeId);
	}

	public void SetDefaultController(Unit unit)
	{
		bool flag = unit.DefaultUnitController == unit.UnitController;
		unit.DefaultUnitController = ((defaultUnitController == null) ? UnitType.DefaultUnitController : defaultUnitController);
		if (flag)
		{
			unit.UnitController = unit.DefaultUnitController;
		}
	}

	public void UserGetsControl()
	{
		if (unit != null && unit.IsAlive)
		{
			if (nextUnHittableStop >= 0f)
			{
				nextUnHittableStop = Time.timeSinceLevelLoad + 1.2f;
			}
			unit.UnitController = null;
		}
	}

	private void MoveIntoDirection(float direction)
	{
		if (unit != null && unit.IsAlive)
		{
			HeroController unitController = new SimpleHeroMoveController(direction);
			unit.UnitController = unitController;
		}
	}

	public void MakeInvulnerable()
	{
		if (Unit != null && Unit.IsAlive)
		{
			Unit.Invulnerable = true;
		}
	}

	private void ChangeState(State newState)
	{
		switch (newState)
		{
		case State.ALIVE:
			if (unitUI != null)
			{
				unitUI.UnitRespawned();
			}
			break;
		case State.DEAD:
			if (unitUI != null)
			{
				unitUI.UnitDied();
			}
			break;
		case State.WAITING_RESPAWN:
			timeUntilHeroLeft = 5f;
			if (unitUI != null)
			{
				unitUI.UnitCanRespawn(false);
			}
			break;
		case State.IS_INACTIVE:
			if (unitUI != null)
			{
				unitUI.UnitIsInactive();
			}
			break;
		}
		state = newState;
	}

	private void UpdateCheats()
	{
		if (!(unit != null) || unit.UnitController == null || !unit.UnitController.WantAllWeapons)
		{
			return;
		}
		WeaponType[] standardWeapons = UnitType.StandardWeapons;
		foreach (WeaponType weaponType in standardWeapons)
		{
			int ammo = 1;
			if (weaponType.UsedAmmoType != null)
			{
				ammo = Mathf.Max(1, weaponType.UsedAmmoType.DefaultMaxAmmo);
			}
			AddWeapon(weaponType, ammo, false, true);
		}
		ProjectileWeaponType[] throwableWeapons = UnitType.ThrowableWeapons;
		foreach (WeaponType weaponType2 in throwableWeapons)
		{
			int ammo2 = 1;
			if (weaponType2.UsedAmmoType != null)
			{
				ammo2 = Mathf.Max(1, weaponType2.UsedAmmoType.DefaultMaxAmmo);
			}
			AddWeapon(weaponType2, ammo2, false, true);
		}
		unit.Invulnerable = true;
	}
}
