using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unit : DamageableMonoBehaviour, IWeaponHolder
{
	private enum AttackingState
	{
		IDLE = 0,
		CHANGING_WEAPON = 1,
		RELOADING = 2,
		PRE_ATTACK = 3,
		ATTACKING = 4,
		THROWING_PROJECTILE = 5
	}

	private enum KickingState
	{
		IDLE = 0,
		KICKING = 1
	}

	private enum PushbackState
	{
		IDLE = 0,
		PUSHED_BACK = 1
	}

	private enum GroundedState
	{
		IS_GROUNDED = 0,
		AIRBORN = 1,
		FLOATING = 2
	}

	private class DamageHistory
	{
		public float lastHitTime;

		public UnityEngine.Object source;

		public float amount;

		public DamageHistory(float lastHitTime, float amount, UnityEngine.Object source)
		{
			this.lastHitTime = lastHitTime;
			this.source = source;
			this.amount = amount;
		}
	}

	public delegate void UnitEvent(Unit unit);

	public delegate void UnitEventDagameTaken(Unit unit, float amount);

	public delegate void UnitEventHPBarChanged(Unit unit, bool instant);

	public delegate void WeaponEvent(Unit unit, InventoryWeapon inventoryWeapon);

	public delegate void UnitPathChangedEvent(Unit unit, LevelPath newPath, LevelPath oldPath);

	public Data.UnitTypeId unitId;

	private bool inited;

	private bool isDestroyed;

	private AudioSourceSession spawnSound;

	private GameObject waterBodySplashes;

	private bool waterBodySplashesShrinking;

	[HideInInspector]
	public new Transform transform;

	[HideInInspector]
	public new Rigidbody2D rigidbody2D;

	private AttackingState attackingState;

	private KickingState kickingState;

	private PushbackState pushbackState;

	private float lastPushbackStart;

	private float lastPushbackLength;

	private float stopImmuneParameter = float.PositiveInfinity;

	private List<InventoryAmmo> inventoryAmmos = new List<InventoryAmmo>();

	private List<InventoryWeapon> inventoryWeapons = new List<InventoryWeapon>();

	private List<InventoryWeapon> inventoryThrowableWeapons = new List<InventoryWeapon>();

	protected ActiveWeapon activeWeapon;

	protected InventoryWeapon changingToWeapon;

	private float lastWeaponChange;

	private int lastWeaponChangeFrame;

	private bool hasAnimatorStartedWeaponSwitch;

	private float reloadStartTime;

	private bool reloadStateSeen;

	private ActiveWeapon activeThrowableWeapon;

	private ActiveWeapon activeKickWeapon;

	private float increasingThrowRange;

	private float notIncreasingThrowRange;

	private Transform weaponsParent;

	private bool hasAttacked;

	private bool secondBehaviourActivated;

	private List<SpriteRenderer> spritesALreadyHiddenBeforeHiding = new List<SpriteRenderer>();

	private float remainingPreAttackTime;

	private GameObject screenBloodSplash;

	private SpriteRenderer screenBloodSplashRenderer;

	private float screenBloodSpawnTime;

	private float screenBloodFadeOutAfterTime;

	private float screenBloodSplashFadeTimer;

	private float screenBloodSplashFadeSpeed;

	private CircleCollider2D bottomCollider;

	private BoxCollider2D mainCollider;

	private Vector2 originalMainColliderSize;

	private Vector2 originalMainColliderCenter;

	protected Transform throwingHandTransform;

	private Transform throwingProjectileInHandTransform;

	private Transform kickTransform;

	private Transform throwPredictionTransform;

	private static List<Unit> allUnits = new List<Unit>();

	private static readonly Collider2D[] physicsCheckHits = new Collider2D[4];

	private SpriteRenderer[] allSpriteRenderers;

	private Transform offsetTransform;

	private float maxOffset;

	private int sortingLayerID;

	private float offsetFactor = 1f;

	private float desiredOffsetFactor = 1f;

	private Vector3 originalOffset;

	private Destructable balloon;

	private float floatT;

	private float lastFloatDeltaHeight;

	public static float OutOfBoundsY = -250f;

	private LevelPath currentPath;

	private Vector2 lastPathGroundPosition = default(Vector2);

	private float lastPathSafetyDistance;

	private GroundedState groundedState = GroundedState.AIRBORN;

	private bool hadBottomCollision;

	private int lastGroundedStateSwitch = -1;

	private float lastGroundedStateSwitchTime;

	private List<OneWayInfo> lastOneWayInfos = new List<OneWayInfo>(4);

	private Vector3 lastPosition = Vector3.zero;

	private Vector2 lastFixedPosition = Vector2.zero;

	private float lastHit;

	private float lastShieldHit;

	private float lastSpeedChangeHit;

	private bool hitAnimation;

	private float hitParameter;

	private bool shieldHitAnimation;

	private bool isRunning;

	private bool isCrouching;

	private int lastFootstepSound = -1;

	private int footstepVariationCycle;

	private float lastJump = -1f;

	private bool isJumpAscending;

	private Vector2 lastVelocity = Vector2.zero;

	private Vector2 extraVelocity = Vector2.zero;

	private Vector2 airBornPosition = Vector2.zero;

	private float airBornPositionTime = -1f;

	private int sameAirPosition;

	private bool antiStuckCanJump;

	private List<OneWayInfo> ignoredOneWayInfos = new List<OneWayInfo>(4);

	private bool notReachedPeak;

	private Vector2[] lastPredictions;

	private float[] lastPredictionCertainties;

	private float lastPredictionTime = float.NegativeInfinity;

	private List<Unit> nearbyAllies;

	private static readonly Vector2 nearbyHordeCheck = new Vector2(12f, 4f);

	private Vector2 lastHordeCheckPosition;

	private List<Unit> friends;

	private Animator bodyAnimator;

	private float crouching;

	private Transform fireEffect;

	private float fireEffectStopTime;

	private ParticleSystem fireEffectParticleSystem;

	private GameObject ragdoll;

	private float ragdollStartTime;

	private bool isElectrocuted;

	private float remainingElectrocutionTime;

	private GameObject electrocutionEffect;

	private GameObject electrocutionEffectToDead;

	private float lastKillQuoteSaid = float.NegativeInfinity;

	private static AudioSourceSession lastGlobalQuote = null;

	private static float lastGlobalAlertQuoteSaid = float.NegativeInfinity;

	private AudioSourceSession lastQuoteSound;

	private List<DamageHistory> damageHistories = new List<DamageHistory>();

	private List<IUnitAddOn> unitAddons = new List<IUnitAddOn>(4);

	private float hitPointsValue;

	private bool invulnerable;

	private float timeCreated;

	private UnitType landUnitType;

	private UnitController unitController;

	private float lastTimeRandomSoundTimer;

	private bool sayRandomQuotes;

	private AudioSourceSession lastUsedRandomSound;

	public Hero Hero { get; set; }

	public UnitAllianceType UnitAllianceType
	{
		get
		{
			return UnitType.UnitAllianceType;
		}
	}

	public float HeightWhileStanding
	{
		get
		{
			return originalMainColliderSize.y * transform.localScale.y;
		}
	}

	public float HeightWhileCrouching
	{
		get
		{
			if (UnitType.CanCrouch)
			{
				return UnitType.HeightWhileCrouched;
			}
			return HeightWhileStanding;
		}
	}

	public int StartDepth { get; private set; }

	private LevelPath CurrentPath
	{
		get
		{
			return currentPath;
		}
		set
		{
			if (currentPath != value && value != null)
			{
				LevelPath oldPath = currentPath;
				currentPath = value;
				if (EventPathChanged != null)
				{
					EventPathChanged(this, value, oldPath);
				}
			}
		}
	}

	public LevelPathHelper NearbyPathHelper
	{
		get
		{
			return currentPath.NearbyPathHelper(BottomPosition);
		}
	}

	public UnityEngine.Object LastPushSource { get; protected set; }

	public bool IsAlerted { get; private set; }

	public float HitPoints
	{
		get
		{
			return hitPointsValue;
		}
		private set
		{
			ChangeHitpoints(value, false);
		}
	}

	private bool IsPlummitingToDeath { get; set; }

	public Transform head { get; private set; }

	public UnitBodyArmor BodyArmor { get; private set; }

	public UnitSwapSprite UnitSwapSprite { get; private set; }

	public bool CanNotDie { get; set; }

	public bool Invulnerable
	{
		get
		{
			return invulnerable || UnitType.Invulnerable;
		}
		set
		{
			invulnerable = value;
		}
	}

	public float DamageReductionFactor { get; set; }

	public float DifficultyExtaDamageGivenFactor { get; set; }

	public float DamageGivenFactor
	{
		get
		{
			float num = 1f + DifficultyExtaDamageGivenFactor;
			if (UnitType.AffectedByCheats && Cheats.IncreasedDamage)
			{
				num *= 2f;
			}
			return num;
		}
	}

	public float DifficultyDamageReductionFactor { get; set; }

	public bool IsAlive
	{
		get
		{
			return HitPoints > 0f;
		}
	}

	public bool IsKicking
	{
		get
		{
			return kickingState == KickingState.KICKING;
		}
	}

	public float TimeSinceCreated
	{
		get
		{
			return Time.timeSinceLevelLoad - timeCreated;
		}
	}

	public float TimeOfDead { get; set; }

	public float Width
	{
		get
		{
			return transform.localScale.y * 2f * bottomCollider.radius;
		}
	}

	public float Height
	{
		get
		{
			return transform.localScale.y * (mainCollider.size.y + bottomCollider.radius);
		}
	}

	public Vector3 BottomPosition
	{
		get
		{
			return new Vector3(transform.position.x, transform.position.y - Mathf.Abs(transform.localScale.y * (bottomCollider.offset.y - bottomCollider.radius)), 0f);
		}
	}

	public float VisibleBottom
	{
		get
		{
			return transform.position.y - Mathf.Abs(transform.localScale.y * (bottomCollider.offset.y - bottomCollider.radius)) + maxOffset * offsetFactor;
		}
	}

	public Vector3 TopPosition
	{
		get
		{
			return new Vector3(transform.position.x, transform.position.y + Mathf.Abs(transform.localScale.y * (mainCollider.offset.y + mainCollider.size.y / 2f)), 0f);
		}
	}

	public float ElectricityEffectHeight { get; set; }

	public Vector2 Velocity
	{
		get
		{
			return (!IsUsingRigidbody) ? (lastVelocity + extraVelocity) : rigidbody2D.velocity;
		}
	}

	private bool IsUsingRigidbody
	{
		get
		{
			return groundedState == GroundedState.AIRBORN;
		}
	}

	public UnitType UnitType { get; set; }

	public UnitController DefaultUnitController { get; set; }

	public UnitController UnitController
	{
		get
		{
			return unitController;
		}
		set
		{
			if (unitController != value)
			{
				if (value != null)
				{
					unitController = value;
				}
				else
				{
					unitController = DefaultUnitController;
				}
				if (unitController != null)
				{
					unitController.ControlledUnit = this;
				}
			}
		}
	}

	public bool FacingRight { get; private set; }

	public IWeaponAIInformation KickWeaponAIInformation
	{
		get
		{
			if (UnitType.KickWeaponType != null)
			{
				return UnitType.KickWeaponType.AIInformation;
			}
			return null;
		}
	}

	public IWeaponAIInformation WeaponAIInformation
	{
		get
		{
			return activeWeapon.WeaponType.AIInformation;
		}
	}

	public IWeaponAIInformation ThrowWeaponAIInformation
	{
		get
		{
			if (activeThrowableWeapon != null)
			{
				return activeThrowableWeapon.WeaponType.AIInformation;
			}
			return null;
		}
	}

	public int AllyLayerMask
	{
		get
		{
			return UnitType.AllyLayerMask;
		}
	}

	public int EnemyLayerMask
	{
		get
		{
			return UnitType.EnemyLayerMask;
		}
	}

	public int DestructableLayerMask
	{
		get
		{
			return UnitType.DestructableLayerMask;
		}
	}

	public int HittableLayerMask
	{
		get
		{
			return UnitType.HittableLayerMask;
		}
	}

	public int DamageableLayerMask
	{
		get
		{
			return UnitType.DamageableLayerMask;
		}
	}

	public int ProjectileLayer
	{
		get
		{
			return UnitType.ProjectileLayer;
		}
	}

	public Vector2 LookDirection
	{
		get
		{
			return (!FacingRight) ? new Vector2(-1f, 0f) : Vector2.right;
		}
	}

	public UnityEngine.Object DamageSource
	{
		get
		{
			return this;
		}
	}

	public Unit TargetEnemy
	{
		get
		{
			return UnitController.TargetEnemy;
		}
	}

	public bool IsAnimatorAttacking
	{
		get
		{
			return UnitType.HasAttackingAnimationParameter && bodyAnimator.GetFloat(Data.ANIMATOR_ATTACKING_PARAMETER) > 0.5f;
		}
	}

	public bool IsAttacking
	{
		get
		{
			return attackingState == AttackingState.ATTACKING;
		}
	}

	public bool IsPreAttacking
	{
		get
		{
			return attackingState == AttackingState.PRE_ATTACK;
		}
	}

	public bool IsThrowing
	{
		get
		{
			return attackingState == AttackingState.THROWING_PROJECTILE;
		}
	}

	private bool CanKick
	{
		get
		{
			return UnitType.CanKick;
		}
	}

	private bool DoHitsParalyse
	{
		get
		{
			return UnitType.HitSpeedFactor == 0f;
		}
	}

	public bool CanJump
	{
		get
		{
			return UnitType.CanJump;
		}
	}

	public bool CanCrouch
	{
		get
		{
			return UnitType.CanCrouch;
		}
	}

	Transform IWeaponHolder.transform
	{
		get
		{
			return base.transform;
		}
	}

	GameObject IWeaponHolder.gameObject
	{
		get
		{
			return base.gameObject;
		}
	}

	public event UnitEvent EventDied;

	public event UnitEventDagameTaken EventDamageTaken;

	public event UnitEventHPBarChanged EventHealthChanged;

	public event UnitEvent EventStartReload;

	public event WeaponEvent EventChangingWeapon;

	public event WeaponEvent EventChangedWeapon;

	public event WeaponEvent EventChangedThrowableWeapon;

	public event WeaponEvent EventAmmoChanged;

	public event WeaponEvent EventUsedWeapon;

	public event UnitPathChangedEvent EventPathChanged;

	public List<InventoryWeapon> GetInventoryWeapons()
	{
		return inventoryWeapons;
	}

	public List<InventoryWeapon> GetThrowableInventoryWeapons()
	{
		return inventoryThrowableWeapons;
	}

	public InventoryWeapon GetInventoryWeapon()
	{
		if (changingToWeapon != null)
		{
			return changingToWeapon;
		}
		return activeWeapon.InventoryWeapon;
	}

	public bool HasActiveThrowableWeapon()
	{
		return activeThrowableWeapon != null;
	}

	public InventoryWeapon GetThrowableWeapon()
	{
		return activeThrowableWeapon.InventoryWeapon;
	}

	public Vector2 GetThrowPosition()
	{
		return throwPredictionTransform.position;
	}

	public Vector2 GetCrouchThrowPosition()
	{
		return (Vector2)throwPredictionTransform.position - new Vector2(((!FacingRight) ? (-1f) : 1f) * 0.1745f, -0.699f);
	}

	public Vector2 GetThrowVelocity(float extraVelocityFactor)
	{
		return activeThrowableWeapon.GetLaunchVelocity(extraVelocityFactor);
	}

	public float GetThrowExplosionRange()
	{
		return activeThrowableWeapon.GetExplosionRange();
	}

	private void ChangeHitpoints(float newValue, bool instant)
	{
		if (newValue == hitPointsValue || (Invulnerable && newValue < hitPointsValue))
		{
			return;
		}
		if (CanNotDie && newValue < 0.01f)
		{
			newValue = 0.01f;
			if (newValue == hitPointsValue)
			{
				return;
			}
		}
		hitPointsValue = newValue;
		if (EventHealthChanged != null)
		{
			EventHealthChanged(this, instant);
		}
	}

	public override DamageableMonoBehaviour ActualDamageableMonoBehaviour()
	{
		return this;
	}

	public override bool HasContactWithProjectiles()
	{
		return IsAlive;
	}

	public bool WasAlive(float timeAgo)
	{
		return HitPoints > 0f || Time.time - TimeOfDead <= timeAgo;
	}

	public bool CanActivateTriggers()
	{
		return unitController == null || unitController.CanActivateTriggers;
	}

	public bool CanActivatePickups()
	{
		return IsAlive && UnitType.CanActivatePickups && CanActivateTriggers();
	}

	public override bool OverwritesImpactEffect()
	{
		return true;
	}

	public override bool HasOneCollisionLimit()
	{
		return false;
	}

	public override bool CanBreakThrowable()
	{
		return false;
	}

	public override bool RemoveProjectiles()
	{
		return true;
	}

	public override bool PenetratingProjectilesCanPass()
	{
		return true;
	}

	public override bool IsSoftPathBlocker()
	{
		return false;
	}

	public override bool StopsFlameThrower(Vector2 direction)
	{
		return false;
	}

	private void Awake()
	{
		transform = base.transform;
		rigidbody2D = base.GetComponent<Rigidbody2D>();
		bodyAnimator = transform.GetComponentInChildren<Animator>();
		offsetTransform = transform.Find("Offset");
		bottomCollider = GetComponent<CircleCollider2D>();
		mainCollider = GetComponent<BoxCollider2D>();
		if (offsetTransform != null)
		{
			originalOffset = offsetTransform.localPosition;
		}
	}

	public void Init()
	{
		UnitType unitType = Data.UnitTypeId2Object(unitId);
		Init(unitType, unitType.DefaultUnitController, true);
	}

	public void Init(UnitType unitType)
	{
		Init(unitType, unitType.DefaultUnitController, true);
	}

	public void Init(UnitType unitType, UnitController unitController, bool updateAnimator)
	{
		timeCreated = Time.timeSinceLevelLoad;
		UnitType = unitType;
		sortingLayerID = Data.ToSortingLayerID(7);
		allSpriteRenderers = GetComponentsInChildren<SpriteRenderer>(true);
		weaponsParent = Misc.FindChildRecursively(transform, unitType.WeaponParentNameInPrefab);
		if (UnitType.HeadNameInPrefab != null)
		{
			head = Misc.FindChildRecursively(transform, UnitType.HeadNameInPrefab);
		}
		if (UnitType.UnitBodyArmorType != null)
		{
			BodyArmor = new UnitBodyArmor(UnitType.UnitBodyArmorType, transform);
		}
		if (UnitType.UnitSwapSpritesType != null)
		{
			UnitSwapSprite = new UnitSwapSprite(UnitType.UnitSwapSpritesType, transform);
		}
		lastPushbackStart = (0f - UnitType.MaxPushbackTime) / Mathf.Max(0.0001f, UnitType.PushbackLengthReplenishRate);
		lastPushbackLength = UnitType.MaxPushbackTime;
		if (unitType.KickWeaponType != null)
		{
			kickTransform = Misc.FindChildRecursively(transform, unitType.KickWeaponType.NameInUnitPrefab);
		}
		if (unitType.ThrowableWeapons != null)
		{
			throwingHandTransform = Misc.FindChildRecursively(transform, "HandBackRest");
			throwPredictionTransform = Misc.FindChildRecursively(transform, "ThrowPrediction");
		}
		lastHit = 0f - UnitType.HitDuration;
		lastSpeedChangeHit = 0f - UnitType.HitDuration;
		UnitController = unitController;
		IsAlerted = !UnitType.RequiresAlert;
		originalMainColliderSize = mainCollider.size;
		originalMainColliderCenter = mainCollider.offset;
		hitPointsValue = UnitType.StartHitPoints;
		FacingRight = true;
		if (UnitType.AnimationVariations > 1)
		{
			int value = UnityEngine.Random.Range(0, UnitType.AnimationVariations);
			bodyAnimator.SetInteger(Data.ANIMATOR_VARIATION_PARAMETER, value);
		}
		sayRandomQuotes = UnitType.RandomUnitQuoteTypes != null;
		rigidbody2D.gravityScale = UnitType.FallSpeedFactor;
		InitDepth();
		InitWeapons(updateAnimator);
		InitExternalColliders();
		InitShield();
		InitHordeBehaviour();
		InitBalloon();
		inited = true;
		ElectricityEffectHeight = Mathf.Abs(TopPosition.y - BottomPosition.y) * 0.52f;
	}

	private void InitWeapons(bool updateAnimator)
	{
		inventoryWeapons.Clear();
		inventoryThrowableWeapons.Clear();
		if (UnitType.StandardWeapons != null)
		{
			WeaponType[] standardWeapons = UnitType.StandardWeapons;
			foreach (WeaponType weaponType in standardWeapons)
			{
				InventoryAmmo inventoryAmmo = GetInventoryAmmo(weaponType.UsedAmmoType);
				InventoryWeapon inventoryWeapon = new InventoryWeapon(weaponType, inventoryAmmo, UnitType.AffectedByCheats);
				inventoryWeapons.Add(inventoryWeapon);
				if (!UnitType.WeaponsStartLocked)
				{
					inventoryWeapon.Unlock();
				}
			}
		}
		if (UnitType.ThrowableWeapons != null)
		{
			ProjectileWeaponType[] throwableWeapons = UnitType.ThrowableWeapons;
			foreach (WeaponType weaponType2 in throwableWeapons)
			{
				InventoryAmmo inventoryAmmo2 = GetInventoryAmmo(weaponType2.UsedAmmoType);
				InventoryWeapon inventoryWeapon2 = new InventoryWeapon(weaponType2, inventoryAmmo2, UnitType.AffectedByCheats);
				inventoryThrowableWeapons.Add(inventoryWeapon2);
				if (!UnitType.WeaponsStartLocked)
				{
					inventoryWeapon2.Unlock();
				}
			}
		}
		if (UnitType.DefaultWeaponType != null)
		{
			ChangeWeaponInstantly(UnitType.DefaultWeaponType, updateAnimator);
		}
		if (UnitType.DefaultThrowableWeaponType != null)
		{
			ChangeThrowableWeaponInstantly(UnitType.DefaultThrowableWeaponType);
		}
	}

	public void ChangeUnitType(UnitType newUnitType)
	{
		StopAttack();
		UnitType = newUnitType;
		InitWeapons(false);
	}

	private void LevelMessage(string message)
	{
		if (message == "EnterNoOffset")
		{
			OnEnterNoOffset();
		}
		else if (message == "ExitNoOffset")
		{
			OnExitNoOffset();
		}
	}

	public void Start()
	{
		if (!inited)
		{
			Init();
		}
	}

	public void Update()
	{
		if (!(Time.timeScale > 0f) || !(Time.deltaTime > 0f))
		{
			return;
		}
		PossiblyUpdateCurrentPath();
		if (!IsParalysedByElectrocution())
		{
			UpdateAnimations();
		}
		InputDetection();
		if (UnitType.HasBalloon)
		{
			FloatMovementUpdate();
		}
		else
		{
			MovementUpdate();
		}
		for (int i = 0; i < unitAddons.Count; i++)
		{
			IUnitAddOn unitAddOn = unitAddons[i];
			if (unitAddOn != null)
			{
				unitAddOn.AfterUnitUpdate();
			}
		}
		UpdateAttack();
		OffsetUpdate(false);
		activeWeapon.Update();
		if (electrocutionEffect != null)
		{
			electrocutionEffect.transform.position = BottomPosition;
		}
		if (electrocutionEffectToDead != null)
		{
			electrocutionEffectToDead.transform.position = BottomPosition;
		}
		lastPosition = transform.position;
		if (fireEffect != null)
		{
			fireEffect.position = transform.position;
			if (Time.timeSinceLevelLoad >= fireEffectStopTime + 0.5f)
			{
				UnityEngine.Object.Destroy(fireEffect.gameObject);
				fireEffect = null;
			}
			else if (Time.timeSinceLevelLoad >= fireEffectStopTime)
			{
				fireEffectParticleSystem.enableEmission = false;
			}
		}
		if (remainingElectrocutionTime > 0f)
		{
			remainingElectrocutionTime -= Time.deltaTime;
			if (remainingElectrocutionTime <= 0f)
			{
				StopElectrucute();
			}
		}
		if (stopImmuneParameter <= Time.timeSinceLevelLoad)
		{
			bodyAnimator.SetBool(Data.ANIMATOR_IMMUNE_PARAMETER, false);
			stopImmuneParameter = float.PositiveInfinity;
		}
		UpdateSound();
		if (waterBodySplashes != null && !waterBodySplashesShrinking)
		{
			UpdateBodyWaterSplashes();
		}
		UnitSecondsBehaviourUpdate();
		if (UnitType.SelfDamagePerSecond > 0f)
		{
			TakeDamage(UnitType.SelfDamagePerSecond * Time.deltaTime, null, Data.nullDamageType, transform.position, Vector2.zero, Vector2.zero, true, false, this);
		}
		if (screenBloodSplash != null && screenBloodSplashRenderer != null && Time.time > screenBloodSpawnTime + screenBloodFadeOutAfterTime)
		{
			screenBloodSplashFadeTimer += Time.deltaTime * screenBloodSplashFadeSpeed;
			screenBloodSplashRenderer.color = Color.Lerp(screenBloodSplashRenderer.color, Color.clear, screenBloodSplashFadeTimer);
		}
		OutOfBoundsCheck();
	}

	private void LateUpdate()
	{
		UpdateMovingPlatforms();
	}

	private void FixedUpdate()
	{
		MovementFixedUpdate();
	}

	public void ChangeVariation(int variation)
	{
		bodyAnimator.SetInteger(Data.ANIMATOR_VARIATION_PARAMETER, variation);
	}

	public void EnableWaterBodySplashes(float height, Color waterColor)
	{
		bool frameDelay = false;
		if (waterBodySplashesShrinking)
		{
			UnityEngine.Object.Destroy(waterBodySplashes);
			waterBodySplashes = null;
			frameDelay = true;
		}
		StartCoroutine(CreateWaterBodySplashes(height, frameDelay, waterColor));
	}

	private IEnumerator CreateWaterBodySplashes(float height, bool frameDelay, Color waterColor)
	{
		if (frameDelay)
		{
			yield return null;
		}
		if (waterBodySplashes == null)
		{
			waterBodySplashes = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("Prefabs/Particles/Water/WaterBodySplashes"), new Vector3(transform.position.x, height, transform.position.z), Quaternion.identity);
		}
		SpriteRenderer[] spriteRenderers = waterBodySplashes.GetComponentsInChildren<SpriteRenderer>();
		for (int i = 0; i < spriteRenderers.Length; i++)
		{
			spriteRenderers[i].color = waterColor;
		}
		yield return null;
	}

	public IEnumerator StopWaterBodySplashes()
	{
		if (waterBodySplashes != null)
		{
			waterBodySplashesShrinking = true;
			Vector3 startScale = waterBodySplashes.transform.localScale;
			Vector3 targetScale = new Vector3(0f, 0f, 1f);
			float timer = 0f;
			do
			{
				timer += Time.deltaTime * 5f;
				if (waterBodySplashes != null)
				{
					waterBodySplashes.transform.localScale = Vector3.Lerp(startScale, targetScale, timer);
					yield return null;
					continue;
				}
				break;
			}
			while (timer < 1f);
			waterBodySplashesShrinking = false;
			if (waterBodySplashes != null)
			{
				UnityEngine.Object.Destroy(waterBodySplashes);
			}
		}
		yield return null;
	}

	private void UpdateBodyWaterSplashes()
	{
		waterBodySplashes.transform.position = new Vector3(transform.position.x, waterBodySplashes.transform.position.y, waterBodySplashes.transform.position.z);
	}

	public void EnableRandomQuotes(bool enabled)
	{
		sayRandomQuotes = enabled;
	}

	private void PlayQuote(UnitQuoteType selected)
	{
		if (SettingsSave.MAX_SFX_VOLUME != 0f)
		{
			lastQuoteSound = selected.SoundType.PlayStationary3DSoundClip(transform.position);
			if (!selected.CanBePlayedSimultaneous)
			{
				lastGlobalQuote = lastQuoteSound;
			}
			selected.OnUsedQuote();
		}
	}

	private bool CanPlayQuoteNow(UnitQuoteType unitQuoteType)
	{
		return (unitQuoteType.CanBePlayedSimultaneous || lastGlobalQuote == null || lastGlobalQuote.IsDonePlaying()) && unitQuoteType.WasNotPlayedTooRecent;
	}

	private void PlayCannoliQuote()
	{
		if (UnitType.UnitCannoliQuoteTypes == null || (lastQuoteSound != null && !lastQuoteSound.IsDonePlaying()))
		{
			return;
		}
		UnitQuoteType unitQuoteType = null;
		float num = 0f;
		for (int i = 0; i < UnitType.UnitCannoliQuoteTypes.Length; i++)
		{
			UnitQuoteType unitQuoteType2 = UnitType.UnitCannoliQuoteTypes[i];
			if (CanPlayQuoteNow(unitQuoteType2))
			{
				num += unitQuoteType2.Weight;
				if (UnityEngine.Random.Range(0f, num) <= unitQuoteType2.Weight)
				{
					unitQuoteType = unitQuoteType2;
				}
			}
		}
		if (unitQuoteType != null)
		{
			PlayQuote(unitQuoteType);
		}
	}

	private void PlayDamageTakenQuote(UnityEngine.Object sourceObject, DamageType damageType)
	{
		if (UnitType.UnitDamageTakenQuoteTypes == null || (lastQuoteSound != null && !lastQuoteSound.IsDonePlaying()))
		{
			return;
		}
		UnitQuoteType unitQuoteType = null;
		float num = 0f;
		UnitType unitType = null;
		if (sourceObject != null && sourceObject is Unit)
		{
			unitType = ((Unit)sourceObject).UnitType;
		}
		for (int i = 0; i < UnitType.UnitDamageTakenQuoteTypes.Length; i++)
		{
			UnitQuoteType unitQuoteType2 = UnitType.UnitDamageTakenQuoteTypes[i];
			if (CanPlayQuoteNow(unitQuoteType2) && (unitQuoteType2.DamageCondition == null || unitQuoteType2.DamageCondition(damageType)) && (unitQuoteType2.UnitCondition == null || (unitType != null && unitQuoteType2.UnitCondition(unitType))))
			{
				num += unitQuoteType2.Weight;
				if (UnityEngine.Random.Range(0f, num) <= unitQuoteType2.Weight)
				{
					unitQuoteType = unitQuoteType2;
				}
			}
		}
		if (unitQuoteType != null)
		{
			PlayQuote(unitQuoteType);
		}
	}

	private void PlayKillQuote(DamageType damageType, Unit victim, bool isHeadshot)
	{
		if (UnitType.UnitKillQuoteTypes == null || (lastQuoteSound != null && !lastQuoteSound.IsDonePlaying()) || !(UnityEngine.Random.value < 0.2f) || !(Time.realtimeSinceStartup - lastKillQuoteSaid > 30f))
		{
			return;
		}
		UnitQuoteType unitQuoteType = null;
		float num = 0f;
		for (int i = 0; i < UnitType.UnitKillQuoteTypes.Length; i++)
		{
			UnitQuoteType unitQuoteType2 = UnitType.UnitKillQuoteTypes[i];
			if (CanPlayQuoteNow(unitQuoteType2) && (unitQuoteType2.DamageCondition == null || unitQuoteType2.DamageCondition(damageType)) && (unitQuoteType2.UnitCondition == null || unitQuoteType2.UnitCondition(victim.UnitType)) && (!unitQuoteType2.HeadshotOnly || isHeadshot))
			{
				num += unitQuoteType2.Weight;
				if (UnityEngine.Random.Range(0f, num) <= unitQuoteType2.Weight)
				{
					unitQuoteType = unitQuoteType2;
				}
			}
		}
		if (unitQuoteType != null)
		{
			lastKillQuoteSaid = Time.realtimeSinceStartup;
			PlayQuote(unitQuoteType);
		}
	}

	private void PlayDeathQuote(DamageType damageType)
	{
		if (UnitType.UnitDeathQuoteTypes == null)
		{
			return;
		}
		UnitQuoteType unitQuoteType = null;
		float num = 0f;
		for (int i = 0; i < UnitType.UnitDeathQuoteTypes.Length; i++)
		{
			UnitQuoteType unitQuoteType2 = UnitType.UnitDeathQuoteTypes[i];
			if (CanPlayQuoteNow(unitQuoteType2) && (unitQuoteType2.DamageCondition == null || unitQuoteType2.DamageCondition(damageType)))
			{
				num += unitQuoteType2.Weight;
				if (UnityEngine.Random.Range(0f, num) <= unitQuoteType2.Weight)
				{
					unitQuoteType = unitQuoteType2;
				}
			}
		}
		if (unitQuoteType != null)
		{
			PlayQuote(unitQuoteType);
		}
	}

	private void PlayAlertQuote()
	{
		if (UnitType.UnitAlertQuoteTypes == null || !((Camera.main.transform.position - transform.position).sqrMagnitude < 256f) || !(UnityEngine.Random.value < 0.5f) || !(Time.realtimeSinceStartup - lastGlobalAlertQuoteSaid > 9f) || (lastQuoteSound != null && !lastQuoteSound.IsDonePlaying()))
		{
			return;
		}
		UnitQuoteType unitQuoteType = null;
		float num = 0f;
		for (int i = 0; i < UnitType.UnitAlertQuoteTypes.Length; i++)
		{
			UnitQuoteType unitQuoteType2 = UnitType.UnitAlertQuoteTypes[i];
			if (unitQuoteType2.WasNotPlayedTooRecent)
			{
				num += unitQuoteType2.Weight;
				if (UnityEngine.Random.Range(0f, num) <= unitQuoteType2.Weight)
				{
					unitQuoteType = unitQuoteType2;
				}
			}
		}
		if (unitQuoteType != null)
		{
			lastGlobalAlertQuoteSaid = Time.realtimeSinceStartup;
			PlayQuote(unitQuoteType);
		}
	}

	private void PlayWeaponPickupQuote(WeaponType weaponType)
	{
		UnitQuoteType[] unitWeaponPickupQuoteTypes = UnitType.UnitWeaponPickupQuoteTypes;
		if (unitWeaponPickupQuoteTypes == null || (lastQuoteSound != null && !lastQuoteSound.IsDonePlaying()) || !(UnityEngine.Random.value <= 0.3f))
		{
			return;
		}
		UnitQuoteType unitQuoteType = null;
		float num = 0f;
		foreach (UnitQuoteType unitQuoteType2 in unitWeaponPickupQuoteTypes)
		{
			if (CanPlayQuoteNow(unitQuoteType2) && (unitQuoteType2.WeaponCondition == null || unitQuoteType2.WeaponCondition(weaponType)))
			{
				num += unitQuoteType2.Weight;
				if (UnityEngine.Random.Range(0f, num) <= unitQuoteType2.Weight)
				{
					unitQuoteType = unitQuoteType2;
				}
			}
		}
		if (unitQuoteType != null)
		{
			PlayQuote(unitQuoteType);
		}
	}

	private void UpdateSound()
	{
		if (spawnSound != null)
		{
			spawnSound = null;
		}
		if (lastQuoteSound != null)
		{
			lastQuoteSound.Move(transform.position);
		}
		if (lastUsedRandomSound != null)
		{
			lastUsedRandomSound.Move(transform.position);
		}
		PlayRandomSoundIfApplicable();
	}

	private void PlayRandomSoundIfApplicable()
	{
		if (!sayRandomQuotes || UnitType.RandomUnitQuoteTypes == null || !IsAlive || UnitType.RandomUnitQuoteTypes.Length <= 0)
		{
			return;
		}
		if (lastTimeRandomSoundTimer <= 0f)
		{
			lastTimeRandomSoundTimer = UnitType.RandomQuotesStartDelay;
			return;
		}
		lastTimeRandomSoundTimer -= Time.deltaTime;
		if (lastTimeRandomSoundTimer <= 0f)
		{
			lastTimeRandomSoundTimer = UnitType.RandomQuotesInterval;
			SayRandomQuote();
		}
	}

	public void SayRandomQuote()
	{
		if (lastQuoteSound != null && !lastQuoteSound.IsDonePlaying())
		{
			return;
		}
		UnitQuoteType unitQuoteType = null;
		float num = 0f;
		for (int i = 0; i < UnitType.RandomUnitQuoteTypes.Length; i++)
		{
			UnitQuoteType unitQuoteType2 = UnitType.RandomUnitQuoteTypes[i];
			if (CanPlayQuoteNow(unitQuoteType2))
			{
				num += unitQuoteType2.Weight;
				if (UnityEngine.Random.Range(0f, num) <= unitQuoteType2.Weight)
				{
					unitQuoteType = unitQuoteType2;
				}
			}
		}
		if (unitQuoteType != null)
		{
			PlayQuote(unitQuoteType);
		}
	}

	public void SayRandomQuoteFromList(UnitQuoteType[] unitQuotes)
	{
		if ((lastQuoteSound != null && !lastQuoteSound.IsDonePlaying()) || unitQuotes == null)
		{
			return;
		}
		UnitQuoteType unitQuoteType = null;
		float num = 0f;
		foreach (UnitQuoteType unitQuoteType2 in unitQuotes)
		{
			if (CanPlayQuoteNow(unitQuoteType2))
			{
				num += unitQuoteType2.Weight;
				if (UnityEngine.Random.Range(0f, num) <= unitQuoteType2.Weight)
				{
					unitQuoteType = unitQuoteType2;
				}
			}
		}
		if (unitQuoteType != null)
		{
			PlayQuote(unitQuoteType);
		}
	}

	public void SetHealth(float amount)
	{
		float hitPoints = Mathf.Clamp(amount, 1f, UnitType.StartHitPoints);
		HitPoints = hitPoints;
	}

	public float Heal(float amount)
	{
		float num = Mathf.Min(amount, UnitType.StartHitPoints - HitPoints);
		if (num > 0f)
		{
			HitPoints += num;
			PlayCannoliQuote();
			return num;
		}
		return 0f;
	}

	public bool CanDonateHealth()
	{
		return HitPoints > 0f;
	}

	public float RequestHealthForRevive(int players)
	{
		float hitPoints = HitPoints;
		if (hitPoints > 0f)
		{
			if (hitPoints <= 0.001f)
			{
				return 0.001f;
			}
			float num = hitPoints / Mathf.Max(2f, 1f + (float)players);
			HitPoints -= num;
			return num;
		}
		return 0f;
	}

	public bool IsUnitHittable()
	{
		return base.gameObject.layer == UnitAllianceType.DefaultUnitLayer;
	}

	public void MakeUnitHittable(bool hittable)
	{
		if (!IsAlive)
		{
			return;
		}
		if (hittable)
		{
			if (base.gameObject.layer != UnitAllianceType.DefaultUnitLayer)
			{
				base.gameObject.layer = UnitAllianceType.DefaultUnitLayer;
			}
		}
		else if (base.gameObject.layer != Data.DEAD_UNITS_LAYER)
		{
			base.gameObject.layer = Data.DEAD_UNITS_LAYER;
		}
	}

	private bool HitBodyArmor(Vector2 impactPosition, Vector2 impactVelocity)
	{
		if (BodyArmor != null)
		{
			return BodyArmor.IsHit(impactPosition, impactVelocity, FacingRight);
		}
		return false;
	}

	private bool IsHeadshot(float impactYPosition)
	{
		if (UnitType.CanBeHeadshot && head != null)
		{
			SpriteRenderer component = head.GetComponent<SpriteRenderer>();
			if (component != null)
			{
				Bounds bounds = component.bounds;
				return bounds.min.y <= impactYPosition && impactYPosition <= bounds.max.y;
			}
		}
		return false;
	}

	public override void CollisionWithoutDamage(Vector2 impactVelocity)
	{
	}

	public override void TakeFatalDamage(Vector2 impactVelocity, UnityEngine.Object sourceObject)
	{
		TakeDamage((HitPoints + 1f) / (1f - DamageReductionFactor) / (1f - DifficultyDamageReductionFactor), null, Data.nullDamageType, transform.position, impactVelocity, new Vector2(0f, 0f), true, false, sourceObject);
	}

	public override void Push(Vector2 pushVelocity, UnityEngine.Object sourceObject)
	{
		if (pushVelocity.x != 0f || pushVelocity.y != 0f)
		{
			LastPushSource = sourceObject;
			AddVelocity(pushVelocity, pushVelocity.x != 0f, pushVelocity.x != 0f);
		}
		Alert();
	}

	public override void TakeDamage(float amount, WeaponType weaponType, DamageType damageType, Vector2 impactPosition, Vector2 impactVelocity, Vector2 pushVelocity, bool ignoreDamageReduction, bool headShotAllowed, UnityEngine.Object sourceObject)
	{
		if (!(amount > 0f) || !CanGetHitNow())
		{
			return;
		}
		if (damageType.CanBeBlockedByBodyArmor && HitBodyArmor(impactPosition, impactVelocity))
		{
			OnBodyArmorHit(impactPosition, impactVelocity);
			return;
		}
		if (UnitType.PushedFactor > 0f)
		{
			Push(pushVelocity, sourceObject);
		}
		else
		{
			pushVelocity.x = 0f;
			pushVelocity.y = 0f;
		}
		Alert();
		bool flag = headShotAllowed && IsHeadshot(impactPosition.y);
		if (CanTakeDamageNow() && !UnitType.IsInvulnerableToDamageType(damageType))
		{
			amount *= (1f - DamageReductionFactor) * (1f - DifficultyDamageReductionFactor);
			if (damageType.IsExplosive)
			{
				amount *= UnitType.ExplosiveDamageFactor;
			}
			if (flag)
			{
				amount *= 2f;
			}
			if (UnitType.DamageReductionTime > 0f && !ignoreDamageReduction)
			{
				float num = amount;
				damageHistories.RemoveAll((DamageHistory dh) => Time.timeSinceLevelLoad - dh.lastHitTime >= UnitType.HitDuration);
				DamageHistory damageHistory = null;
				float num2 = 0f;
				float num3 = 0f;
				for (int num4 = 0; num4 < damageHistories.Count; num4++)
				{
					DamageHistory damageHistory2 = damageHistories[num4];
					float num5 = Mathf.Min(damageHistory2.amount, amount) * (1f - (Time.timeSinceLevelLoad - damageHistory2.lastHitTime) / UnitType.DamageReductionTime);
					if (damageHistory2.source == sourceObject)
					{
						damageHistory = damageHistory2;
						num3 = Mathf.Min(num5, amount);
						amount -= num3;
					}
					else if (num5 > num2)
					{
						num2 = num5;
					}
				}
				amount = 0.2f * amount + Mathf.Max(0f, 0.8f * (amount - num2));
				if (damageHistory == null)
				{
					damageHistories.Add(new DamageHistory(Time.timeSinceLevelLoad, num, sourceObject));
				}
				else if (num > damageHistory.amount - num3)
				{
					damageHistory.lastHitTime = Time.timeSinceLevelLoad;
					damageHistory.amount = num;
				}
			}
			HitPoints = Mathf.Max(0f, HitPoints - amount);
			if (EventDamageTaken != null)
			{
				EventDamageTaken(this, amount);
			}
		}
		if (HitPoints <= 0f)
		{
			OnDeath(weaponType, damageType, pushVelocity, sourceObject, flag);
		}
		else
		{
			OnHit(damageType, pushVelocity, impactPosition, sourceObject);
		}
		bool flag2 = flag && HitPoints <= 0f;
		if (impactPosition != Vector2.zero && !flag2 && damageType.ShowBlood)
		{
			DefaultBloodSplash(impactVelocity, impactPosition);
		}
		if (damageType.UnitHitSoundType != null)
		{
			damageType.UnitHitSoundType.PlayStationary3DSoundClip(impactPosition);
		}
	}

	private void OnBodyArmorHit(Vector2 impactPosition, Vector2 impactVelocity)
	{
		Alert();
		if (UnitType.UnitBodyArmorType.AnimatorParameterWhenHit != null)
		{
			bodyAnimator.SetTrigger(UnitType.UnitBodyArmorType.AnimatorParameterWhenHit);
		}
		BodyArmor.OnHit(impactPosition, impactVelocity, FacingRight);
	}

	public void OnShieldHit()
	{
		Alert();
		lastShieldHit = Time.timeSinceLevelLoad;
		if (!shieldHitAnimation && bodyAnimator != null)
		{
			bodyAnimator.SetBool(Data.ANIMATOR_S_HIT_PARAMETER, true);
			shieldHitAnimation = true;
		}
	}

	public void Hide()
	{
		bodyAnimator.enabled = false;
		SpriteRenderer[] componentsInChildren = GetComponentsInChildren<SpriteRenderer>();
		foreach (SpriteRenderer spriteRenderer in componentsInChildren)
		{
			if (spriteRenderer.enabled)
			{
				spriteRenderer.enabled = false;
			}
			else
			{
				spritesALreadyHiddenBeforeHiding.Add(spriteRenderer);
			}
		}
	}

	private void UnHide()
	{
		bodyAnimator.enabled = true;
		SpriteRenderer[] componentsInChildren = GetComponentsInChildren<SpriteRenderer>();
		foreach (SpriteRenderer spriteRenderer in componentsInChildren)
		{
			if (!spriteRenderer.enabled && !spritesALreadyHiddenBeforeHiding.Contains(spriteRenderer))
			{
				spriteRenderer.enabled = true;
			}
		}
		spritesALreadyHiddenBeforeHiding.Clear();
	}

	private void DefaultBloodSplash(Vector2 impactVelocity, Vector3 impactPosition)
	{
		float num = Mathf.Atan2(impactVelocity.x, impactVelocity.y) * 57.29578f;
		if (impactVelocity.x > 0f)
		{
			if (impactPosition.x > transform.position.x)
			{
				impactPosition.x = transform.position.x;
			}
		}
		else if (impactPosition.x < transform.position.x)
		{
			impactPosition.x = transform.position.x;
		}
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Particles/CFX2_Blood"), impactPosition, Quaternion.Euler(new Vector3(0f, 0f - num, 0f)));
		ParticleSystem[] componentsInChildren = gameObject.GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			particleSystem.GetComponent<Renderer>().sortingLayerID = sortingLayerID;
			particleSystem.GetComponent<Renderer>().sortingOrder = StartDepth * 50 + 47;
		}
		UnityEngine.Object.Destroy(gameObject, 1f);
		Vector3 position = new Vector3(2f * transform.position.x - impactPosition.x, impactPosition.y, 0f);
		GameObject gameObject2 = (GameObject)UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Particles/CFX2_Blood"), position, Quaternion.Euler(new Vector3(0f, num, 0f)));
		ParticleSystem[] componentsInChildren2 = gameObject2.GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem particleSystem2 in componentsInChildren2)
		{
			particleSystem2.GetComponent<Renderer>().sortingLayerID = sortingLayerID;
			particleSystem2.GetComponent<Renderer>().sortingOrder = StartDepth * 50;
		}
		UnityEngine.Object.Destroy(gameObject2, 1f);
	}

	private void RagdollBeginMonitor()
	{
		ragdoll = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("Prefabs/Characters/Vinnie/VinnieRagdoll"), transform.position, transform.rotation);
		ragdollStartTime = Time.timeSinceLevelLoad;
		MirrorRagdoll(transform, ragdoll.transform);
		ragdoll.SetActive(false);
	}

	private void MirrorRagdoll(Transform baseTransform, Transform ragdollTransform)
	{
		int num = Mathf.Min(baseTransform.childCount, ragdollTransform.childCount);
		for (int i = 0; i < num; i++)
		{
			Transform child = baseTransform.GetChild(i);
			Transform child2 = ragdollTransform.GetChild(i);
			HingeJoint2D component = child2.GetComponent<HingeJoint2D>();
			if (component != null && component.enabled)
			{
				component.enabled = false;
				component.enabled = true;
			}
			child2.localPosition = child.localPosition;
			child2.localRotation = child.localRotation;
			MirrorRagdoll(child, child2);
		}
	}

	private void RagdollRelease()
	{
		ragdoll.SetActive(true);
		RagdollReleaseElement(transform, ragdoll.transform);
	}

	private void RagdollReleaseElement(Transform baseTransform, Transform ragdollTransform)
	{
		int num = Mathf.Min(baseTransform.childCount, ragdollTransform.childCount);
		float num2 = Time.timeSinceLevelLoad - ragdollStartTime;
		for (int i = 0; i < num; i++)
		{
			Transform child = baseTransform.GetChild(i);
			Transform child2 = ragdollTransform.GetChild(i);
			bool activeSelf = child.gameObject.activeSelf;
			child2.gameObject.SetActive(activeSelf);
			if (activeSelf)
			{
				Rigidbody2D rigidbody2D = child2.GetComponent<Rigidbody2D>();
				if (rigidbody2D != null)
				{
					rigidbody2D.velocity = (child.position - child2.position) / num2;
					float z = ragdollTransform.eulerAngles.z;
					float z2 = child.eulerAngles.z;
					float num3 = z2 - z;
					if (num3 > 180f)
					{
						num3 -= 360f;
					}
					else if (num3 < -180f)
					{
						num3 += 360f;
					}
					rigidbody2D.angularVelocity = 0.1f * num3 / num2;
				}
			}
			RagdollReleaseElement(child, child2);
		}
		ragdollTransform.localPosition = baseTransform.localPosition;
		ragdollTransform.localRotation = baseTransform.localRotation;
		HingeJoint2D component = ragdollTransform.GetComponent<HingeJoint2D>();
		if (component != null && component.enabled)
		{
			component.enabled = false;
			component.enabled = true;
		}
	}

	public void SetAnimationTrigger(int id)
	{
		bodyAnimator.SetTrigger(id);
	}

	public void AnimationEventMessage(string message)
	{
		switch (message)
		{
		case "shoot":
			DoWeaponEffect();
			return;
		case "kick":
			DoKickEffect();
			return;
		case "throw":
			LaunchProjectile();
			return;
		case "kickDone":
			StopKicking();
			return;
		case "kickbackDone":
			StopPushback();
			return;
		case "throwDone":
			StopThrowingProjectile();
			return;
		case "casing":
			DoWeaponBulletCasing();
			return;
		case "attackSound":
			PlayWeaponSound();
			return;
		case "kickSound":
			PlayKickSound();
			return;
		case "attackDone":
			AttackDone();
			return;
		case "reloadSound":
			PlayReloadSound();
			return;
		case "footstepSound":
			PlayFootstepSound();
			return;
		case "jumpAttack":
			DoJumpAttackEffect();
			return;
		case "reloadDone":
			StopReload(true);
			return;
		case "deathEffect":
			DeathEffect();
			return;
		}
		if ((changingToWeapon == null && message == activeWeapon.AnimationParameterName) || (changingToWeapon != null && message == changingToWeapon.AnimationParameterName))
		{
			WeaponSwitchDone();
		}
	}

	public void UseExternalAnimator(Animator animator)
	{
		bodyAnimator = animator;
	}

	private void UpdateAnimations()
	{
		if (hitAnimation && !IsHit())
		{
			if (!UnitType.HitIsFloatParamater)
			{
				bodyAnimator.SetBool((!DoHitsParalyse) ? Data.ANIMATOR_HIT_PARAMETER : Data.ANIMATOR_P_HIT_PARAMETER, false);
			}
			hitAnimation = false;
		}
		if (UnitType.HitIsFloatParamater)
		{
			if (hitAnimation)
			{
				if (hitParameter < 1f)
				{
					hitParameter += Time.deltaTime;
					hitParameter = Mathf.Min(1f, hitParameter + Time.deltaTime * 5f);
					bodyAnimator.SetFloat(Data.ANIMATOR_HIT_PARAMETER, hitParameter);
				}
			}
			else if (hitParameter > 0f)
			{
				hitParameter -= Time.deltaTime;
				hitParameter = Mathf.Max(0f, hitParameter - Time.deltaTime * 5f);
				bodyAnimator.SetFloat(Data.ANIMATOR_HIT_PARAMETER, hitParameter);
			}
		}
		if (shieldHitAnimation && !IsShieldHit())
		{
			bodyAnimator.SetBool(Data.ANIMATOR_S_HIT_PARAMETER, false);
			shieldHitAnimation = false;
		}
	}

	private void InitDepth()
	{
		maxOffset = UnityEngine.Random.Range(-0.125f, 0.125f);
		OffsetUpdate(true);
		float visibleBottom = VisibleBottom;
		int num;
		for (num = allUnits.Count; num > 0; num--)
		{
			Unit unit = allUnits[num - 1];
			if (unit != null)
			{
				if (!(unit.VisibleBottom > visibleBottom))
				{
					break;
				}
				if (num >= allUnits.Count)
				{
					allUnits.Add(unit);
				}
				else
				{
					allUnits[num] = unit;
				}
				unit.ChangeRendererDepth(num, false);
			}
		}
		if (num >= allUnits.Count)
		{
			allUnits.Add(this);
		}
		else
		{
			allUnits[num] = this;
		}
		ChangeRendererDepth(num, true);
	}

	private void ReleaseDepth()
	{
		for (int num = allUnits.Count - 1; num >= 0; num--)
		{
			Unit unit = allUnits[num];
			if (unit == this)
			{
				allUnits.RemoveAt(num);
				break;
			}
			unit.ChangeRendererDepth(num - 1, false);
		}
	}

	public static int CountAliveEnemyAI()
	{
		int num = 0;
		for (int i = 0; i < allUnits.Count; i++)
		{
			Unit unit = allUnits[i];
			if (unit == null || !unit.IsAlive)
			{
				continue;
			}
			UnitAllianceType unitAllianceType = unit.UnitAllianceType;
			if (unitAllianceType != null && (unitAllianceType.IsZombie || unitAllianceType.IsGangster || unitAllianceType.IsArmy))
			{
				num++;
			}
		}
		return num;
	}

	public static void FixDepths()
	{
		float num = float.NegativeInfinity;
		for (int i = 0; i < allUnits.Count; i++)
		{
			Unit unit = allUnits[i];
			if (!(unit != null))
			{
				continue;
			}
			float num2 = unit.VisibleBottom - 0.01f;
			if (num2 > num)
			{
				int num3 = i - 1;
				while (num3 >= 0)
				{
					Unit unit2 = allUnits[num3];
					if (unit2 != null && num2 > unit2.VisibleBottom)
					{
						allUnits[num3 + 1] = unit2;
						unit2.ChangeRendererDepth(num3 + 1, false);
						num3--;
						continue;
					}
					break;
				}
				allUnits[num3 + 1] = unit;
				unit.ChangeRendererDepth(num3 + 1, false);
			}
			num = num2;
		}
	}

	private void ChangeRendererDepth(int newDepth, bool applyElementOffset)
	{
		if (newDepth == StartDepth && !applyElementOffset)
		{
			return;
		}
		int startDepth = StartDepth;
		StartDepth = newDepth;
		int num = (StartDepth - startDepth) * 50 + (applyElementOffset ? 3 : 0);
		for (int i = 0; i < allSpriteRenderers.Length; i++)
		{
			SpriteRenderer spriteRenderer = allSpriteRenderers[i];
			if (spriteRenderer != null)
			{
				spriteRenderer.sortingOrder += num;
			}
		}
	}

	public void ChangeMaxOffset(float offset)
	{
		maxOffset = offset;
		OffsetUpdate(true);
	}

	public void ChangeLayerOrder(int sortingLayerID, int startSortingOrder)
	{
		int startDepth = StartDepth;
		sortingLayerID = Data.ToSortingLayerID(sortingLayerID);
		this.sortingLayerID = sortingLayerID;
		StartDepth = startSortingOrder;
		maxOffset = 0f;
		int num = StartDepth - startDepth + 2 - -1;
		SpriteRenderer[] array = allSpriteRenderers;
		foreach (SpriteRenderer spriteRenderer in array)
		{
			if (spriteRenderer != null)
			{
				spriteRenderer.sortingLayerID = sortingLayerID;
				spriteRenderer.sortingOrder += num;
			}
		}
		desiredOffsetFactor = 0f;
		OffsetUpdate(true);
	}

	private void OffsetUpdate(bool forceUpdate)
	{
		if (!(offsetTransform != null))
		{
			return;
		}
		if (offsetFactor != desiredOffsetFactor)
		{
			float num = Time.deltaTime * 3f;
			if (desiredOffsetFactor < offsetFactor)
			{
				offsetFactor -= num;
				if (desiredOffsetFactor > offsetFactor)
				{
					offsetFactor = desiredOffsetFactor;
				}
			}
			else
			{
				offsetFactor += num;
				if (desiredOffsetFactor < offsetFactor)
				{
					offsetFactor = desiredOffsetFactor;
				}
			}
			offsetTransform.localPosition = originalOffset + new Vector3(0f, offsetFactor * maxOffset, 0f);
		}
		else if (forceUpdate)
		{
			offsetTransform.localPosition = originalOffset + new Vector3(0f, offsetFactor * maxOffset, 0f);
		}
	}

	private void OnEnterNoOffset()
	{
		desiredOffsetFactor = 0f;
	}

	private void OnExitNoOffset()
	{
		desiredOffsetFactor = 1f;
	}

	public void Alert(bool forceAnimatorEvent = false, bool instantAlert = false)
	{
		if (!IsAlerted || forceAnimatorEvent)
		{
			if (!IsAlerted)
			{
				PlayAlertQuote();
			}
			IsAlerted = true;
			if (instantAlert)
			{
				bodyAnimator.SetTrigger(Data.ANIMATOR_INSTANT_ALERT_PARAMETER);
			}
			else
			{
				bodyAnimator.SetTrigger(Data.ANIMATOR_ALERT_PARAMETER);
			}
		}
	}

	public void ResetAnimatorAlert()
	{
		bodyAnimator.ResetTrigger(Data.ANIMATOR_ALERT_PARAMETER);
	}

	public bool CanPreAttackNow()
	{
		return CanAttackNow() && attackingState != AttackingState.PRE_ATTACK;
	}

	public bool CanAttackNow()
	{
		return IsAlive && activeWeapon.CanAttackNow && !IsParalysed() && (groundedState == GroundedState.IS_GROUNDED || UnitType.CanMoveWhileAttacking) && attackingState != AttackingState.THROWING_PROJECTILE && kickingState != KickingState.KICKING && pushbackState != PushbackState.PUSHED_BACK;
	}

	private bool CanReloadNow()
	{
		return IsAlive && activeWeapon.CanReloadNow && attackingState != AttackingState.RELOADING && attackingState != AttackingState.THROWING_PROJECTILE;
	}

	public void JumpAttackStart()
	{
		bodyAnimator.SetTrigger(Data.ANIMATOR_JUMP_ATTACK_START_PARAMETER);
	}

	public bool IsReloading()
	{
		return IsAlive && attackingState == AttackingState.RELOADING;
	}

	public int AddWeapon(WeaponType weaponType, int ammo, bool suggestWeaponSwitch, bool silent = false)
	{
		bool flag = false;
		InventoryWeapon inventoryWeapon = inventoryWeapons.Find((InventoryWeapon iw) => iw.WeaponType == weaponType);
		if (inventoryWeapon == null)
		{
			inventoryWeapon = inventoryThrowableWeapons.Find((InventoryWeapon iw) => iw.WeaponType == weaponType);
			flag = true;
		}
		if (inventoryWeapon != null)
		{
			bool flag2 = !inventoryWeapon.IsUnlocked;
			if (flag2)
			{
				inventoryWeapon.Unlock();
			}
			bool alsoIntoWeapon = activeWeapon == null || activeWeapon.InventoryWeapon != inventoryWeapon;
			int result = inventoryWeapon.AddAmmo(ammo, alsoIntoWeapon);
			AmmoType ammoType = inventoryWeapon.InventoryAmmo.AmmoType;
			if (ammoType != null && EventAmmoChanged != null)
			{
				EventAmmoChanged(this, inventoryWeapon);
			}
			if (!silent)
			{
				if (ammoType != null)
				{
					ammoType.PickupSound.PlayStationary3DSoundClip(transform.position);
				}
				if (flag2)
				{
					PlayWeaponPickupQuote(weaponType);
				}
			}
			if (suggestWeaponSwitch && flag2)
			{
				if (flag)
				{
					ChangeThrowableWeaponInstantly(inventoryWeapon);
				}
				else
				{
					ChangeWeapon(inventoryWeapon);
				}
			}
			return result;
		}
		return 0;
	}

	private InventoryAmmo GetInventoryAmmo(AmmoType ammoType)
	{
		InventoryAmmo inventoryAmmo = inventoryAmmos.Find((InventoryAmmo ia) => ia.AmmoType == ammoType);
		if (inventoryAmmo == null)
		{
			inventoryAmmo = ((ammoType != null) ? new InventoryAmmo(ammoType, UnitType.HasInfiniteAmmo, 0, ammoType.DefaultMaxAmmo) : new InventoryAmmo(null, true, 0, 0));
			inventoryAmmos.Add(inventoryAmmo);
		}
		return inventoryAmmo;
	}

	public int AddAmmo(WeaponType weaponType, int amount)
	{
		InventoryWeapon inventoryWeapon = inventoryWeapons.Find((InventoryWeapon iw) => iw.WeaponType == weaponType);
		if (inventoryWeapon == null)
		{
			inventoryWeapon = inventoryThrowableWeapons.Find((InventoryWeapon iw) => iw.WeaponType == weaponType);
		}
		if (inventoryWeapon != null)
		{
			inventoryWeapon.AmmoType.PickupSound.PlayStationary3DSoundClip(transform.position);
			int result = inventoryWeapon.AddAmmo(amount, false);
			if (EventAmmoChanged != null)
			{
				EventAmmoChanged(this, inventoryWeapon);
			}
			return result;
		}
		return 0;
	}

	public void EnableInfiniteAmmoForAllWeapons(bool enabled)
	{
		for (int i = 0; i < inventoryWeapons.Count + inventoryThrowableWeapons.Count; i++)
		{
			InventoryWeapon inventoryWeapon = ((i >= inventoryWeapons.Count) ? inventoryThrowableWeapons[i - inventoryWeapons.Count] : inventoryWeapons[i]);
			inventoryWeapon.EnableInfiniteAmmo(enabled);
			AmmoType ammoType = inventoryWeapon.InventoryAmmo.AmmoType;
			if (ammoType != null && EventAmmoChanged != null)
			{
				EventAmmoChanged(this, inventoryWeapon);
			}
		}
	}

	public void AddInfiniteAmmo(WeaponType weaponType)
	{
		InventoryWeapon inventoryWeapon = inventoryWeapons.Find((InventoryWeapon iw) => iw.WeaponType == weaponType);
		if (inventoryWeapon == null)
		{
			inventoryWeapon = inventoryThrowableWeapons.Find((InventoryWeapon iw) => iw.WeaponType == weaponType);
		}
		if (inventoryWeapon != null)
		{
			inventoryWeapon.AddInfiniteAmmo();
			AmmoType ammoType = inventoryWeapon.InventoryAmmo.AmmoType;
			if (ammoType != null && EventAmmoChanged != null)
			{
				EventAmmoChanged(this, inventoryWeapon);
			}
		}
	}

	public bool CanKickNow()
	{
		return CanKick && IsAlive && !IsParalysed() && groundedState == GroundedState.IS_GROUNDED && attackingState != AttackingState.THROWING_PROJECTILE && kickingState == KickingState.IDLE && pushbackState != PushbackState.PUSHED_BACK && float.IsPositiveInfinity(stopImmuneParameter);
	}

	private bool CanSwitchActiveThrowableWeaponNow()
	{
		return IsAlive && attackingState != AttackingState.THROWING_PROJECTILE;
	}

	private bool CanThrowProjectileNow()
	{
		return IsAlive && attackingState != AttackingState.THROWING_PROJECTILE && attackingState != AttackingState.CHANGING_WEAPON && kickingState != KickingState.KICKING;
	}

	public bool CanGetHitNow()
	{
		return IsAlive;
	}

	public bool CanTakeDamageNow()
	{
		return CanGetHitNow();
	}

	private bool CanDoWeaponEffect()
	{
		return (attackingState == AttackingState.ATTACKING || (attackingState != AttackingState.CHANGING_WEAPON && !hasAttacked) || !activeWeapon.CanStopAttackingInstantly || UnitType.AlwaysAttacksWhileMoving || UnitType.AlwaysAttackWhenAnimatorSaysSo) && !IsParalysed() && IsAlive;
	}

	private void DoWeaponEffect()
	{
		if (!CanDoWeaponEffect())
		{
			return;
		}
		bool isInCameraView = CameraBehaviour.Instance.IsInView(transform.position) || CameraBehaviour.Instance.IsInView(activeWeapon.BulletSpawnPosition);
		activeWeapon.DoEffect(isInCameraView, attackingState == AttackingState.ATTACKING);
		if (activeWeapon != null)
		{
			if (EventAmmoChanged != null)
			{
				EventAmmoChanged(this, activeWeapon.InventoryWeapon);
			}
			if (EventUsedWeapon != null)
			{
				EventUsedWeapon(this, activeWeapon.InventoryWeapon);
			}
		}
		ActiveNextWeaponWhenOutOfAmmo();
		hasAttacked = true;
		if (Hero != null)
		{
			float weaponDamage = 0f;
			if (activeWeapon != null && activeWeapon.WeaponType != null)
			{
				weaponDamage = activeWeapon.WeaponType.Damage;
			}
			Hero.Rumble(Mathf.Clamp(0.25f + weaponDamage * 0.015f, 0.25f, 0.55f));
		}
	}

	private void DoJumpAttackEffect()
	{
		if (IsAirborn(false))
		{
			DoWeaponEffect();
		}
	}

	private void ActiveNextWeaponWhenOutOfAmmo()
	{
		if (!activeWeapon.InventoryWeapon.HasAmmoSomewhere)
		{
			InventoryWeapon inventoryWeapon = NextWeapon();
			if (inventoryWeapon != null)
			{
				ChangeWeapon(inventoryWeapon);
			}
		}
	}

	private InventoryWeapon NextWeapon()
	{
		int num = inventoryWeapons.IndexOf(activeWeapon.InventoryWeapon);
		for (int i = num + 1; i < inventoryWeapons.Count; i++)
		{
			InventoryWeapon inventoryWeapon = inventoryWeapons[i];
			if (inventoryWeapon.HasAmmoSomewhere && inventoryWeapon.IsUnlocked)
			{
				return inventoryWeapon;
			}
		}
		for (int num2 = num - 1; num2 >= 0; num2--)
		{
			InventoryWeapon inventoryWeapon2 = inventoryWeapons[num2];
			if (inventoryWeapon2.HasAmmoSomewhere && inventoryWeapon2.IsUnlocked)
			{
				return inventoryWeapon2;
			}
		}
		return null;
	}

	private void ActiveNextThrowableWeaponWhenOutOfAmmo()
	{
		if (activeThrowableWeapon.InventoryWeapon.HasAmmoSomewhere)
		{
			return;
		}
		int num = inventoryThrowableWeapons.IndexOf(activeThrowableWeapon.InventoryWeapon);
		for (int num2 = (num + 1) % inventoryThrowableWeapons.Count; num2 != num; num2 = (num2 + 1) % inventoryThrowableWeapons.Count)
		{
			InventoryWeapon inventoryWeapon = inventoryThrowableWeapons[num2];
			if (inventoryWeapon.HasAmmoSomewhere)
			{
				ChangeThrowableWeaponInstantly(inventoryWeapon);
				break;
			}
		}
	}

	private void DoWeaponBulletCasing()
	{
		activeWeapon.AddBulletCasing();
	}

	private void UpdateAttack()
	{
		if (attackingState == AttackingState.CHANGING_WEAPON)
		{
			float num = bodyAnimator.GetFloat(Data.ANIMATOR_TAKING_PARAMETER);
			float num2 = bodyAnimator.GetFloat(Data.ANIMATOR_REMOVING_PARAMETER);
			if (changingToWeapon != null && num > 0f && bodyAnimator.GetCurrentAnimatorStateInfo(6).IsName(changingToWeapon.AnimationTakeStateName))
			{
				WeaponSwitchIsHoldingNewWeapon(changingToWeapon);
				changingToWeapon = null;
			}
			bool flag = num > 0f || num2 > 0f;
			if (hasAnimatorStartedWeaponSwitch)
			{
				if (!flag && IsAlive && Time.timeSinceLevelLoad - lastWeaponChange >= 0.5f && Time.frameCount - lastWeaponChangeFrame > 2)
				{
					WeaponSwitchDone();
				}
			}
			else
			{
				hasAnimatorStartedWeaponSwitch = flag;
			}
		}
		else if (attackingState == AttackingState.PRE_ATTACK)
		{
			if (CanAttackNow())
			{
				remainingPreAttackTime -= Time.deltaTime;
			}
			else
			{
				ChangeAttackingState(AttackingState.IDLE);
			}
		}
		if (UnitController.NextWeaponIndexStep != 0)
		{
			int num3 = ((changingToWeapon != null) ? inventoryWeapons.IndexOf(changingToWeapon) : inventoryWeapons.IndexOf(activeWeapon.InventoryWeapon));
			int num4 = (num3 + UnitController.NextWeaponIndexStep) % inventoryWeapons.Count;
			if (num4 == -1)
			{
				num4 = inventoryWeapons.Count - 1;
			}
			while ((!inventoryWeapons[num4].HasAmmoSomewhere || !inventoryWeapons[num4].IsUnlocked) && num4 != num3)
			{
				num4 = (num4 + UnitController.NextWeaponIndexStep) % inventoryWeapons.Count;
				if (num4 < 0)
				{
					num4 += inventoryWeapons.Count;
				}
			}
			ChangeWeapon(inventoryWeapons[num4]);
		}
		if (UnitController.NextThrowableWeaponIndexStep != 0 && CanSwitchActiveThrowableWeaponNow())
		{
			int num5 = (inventoryThrowableWeapons.IndexOf(activeThrowableWeapon.InventoryWeapon) + UnitController.NextThrowableWeaponIndexStep) % inventoryThrowableWeapons.Count;
			if ((float)num5 < 0f)
			{
				num5 += inventoryThrowableWeapons.Count;
			}
			ChangeThrowableWeaponInstantly(inventoryThrowableWeapons[num5].WeaponType);
		}
		if (UnitController.NextWeaponType != null)
		{
			InventoryWeapon inventoryWeapon = inventoryWeapons.Find((InventoryWeapon w) => w.WeaponType == UnitController.NextWeaponType);
			if (inventoryWeapon != null && inventoryWeapon.IsUnlocked)
			{
				ChangeWeapon(inventoryWeapon);
			}
		}
		if (UnitController.WantToKick && CanKickNow())
		{
			activeKickWeapon = new ActiveWeapon(new InventoryWeapon(UnitType.KickWeaponType, GetInventoryAmmo(UnitType.KickWeaponType.UsedAmmoType), UnitType.AffectedByCheats), this, kickTransform);
			ChangeKickingState(KickingState.KICKING);
			UnitController.WantToKick = false;
		}
		else if (kickingState == KickingState.KICKING && !bodyAnimator.GetBool(Data.ANIMATOR_KICK_PARAMETER) && bodyAnimator.GetFloat(Data.ANIMATOR_KICKING_PARAMETER) <= 0f)
		{
			StopKicking();
		}
		if (UnitController.WantToGrenade)
		{
			StartThrowingProjectile(Data.grenadeWeaponType);
			UnitController.WantToGrenade = false;
		}
		if (UnitController.WantToMolotov)
		{
			StartThrowingProjectile(Data.molotovWeaponType);
			UnitController.WantToMolotov = false;
		}
		if (UnitController.WantToGasGrenade)
		{
			StartThrowingProjectile(Data.gasGrenadeWeaponType);
			UnitController.WantToGasGrenade = false;
		}
		if (UnitController.WantToThrowActiveThrowableWeapon)
		{
			ThrowPrimaryGrenadeType();
			UnitController.WantToThrowActiveThrowableWeapon = false;
		}
		if (unitController.WantToIncreaseThrowRange)
		{
			increasingThrowRange += Time.deltaTime;
		}
		else
		{
			notIncreasingThrowRange += Time.deltaTime;
		}
		if (attackingState == AttackingState.THROWING_PROJECTILE && !bodyAnimator.GetBool(Data.ANIMATOR_THROW_PARAMETER) && bodyAnimator.GetFloat(Data.ANIMATOR_THROWING_PARAMETER) <= 0f)
		{
			StopThrowingProjectile();
		}
		if (UnitController.WantToPreAttack && CanAttackNow())
		{
			UnitController.WantToPreAttack = false;
			StartPreAttack();
		}
		else if (UnitController.WantToAttack && CanAttackNow())
		{
			StartAttack();
		}
		else if (UnitController.WantToAttack && attackingState == AttackingState.IDLE && !activeWeapon.InventoryWeapon.HasAmmoSomewhere)
		{
			InventoryWeapon inventoryWeapon2 = NextWeapon();
			if (inventoryWeapon2 != null)
			{
				ChangeWeapon(inventoryWeapon2);
			}
		}
		else if ((!UnitController.WantToAttack && UnitType.CanMoveWhileAttacking && hasAttacked) || !CanAttackNow())
		{
			StopAttack();
		}
		if (UnitController.WantToReload && CanReloadNow())
		{
			UnitController.WantToReload = false;
			StartReload();
		}
		else if (activeWeapon.MustReloadNow && CanReloadNow())
		{
			StartReload();
		}
		else if (attackingState == AttackingState.RELOADING)
		{
			UpdateReload();
		}
	}

	private void UpdateReload()
	{
		if (activeWeapon == null)
		{
			StopReload(true);
			return;
		}
		string animationParameterName = activeWeapon.AnimationParameterName;
		if (string.IsNullOrEmpty(animationParameterName))
		{
			StopReload(true);
			return;
		}
		string stateName = char.ToUpperInvariant(animationParameterName[0]) + animationParameterName.Substring(1) + "Reload";
		if (bodyAnimator.GetCurrentAnimatorStateInfo(6).IsName(stateName))
		{
			reloadStateSeen = true;
			return;
		}
		if (reloadStateSeen)
		{
			StopReload(true);
			return;
		}
		// The reload animation can only start from the weapon NullState.
		// If the reload trigger is still pending, wait for it. Give up only after a long timeout.
		if (Time.timeSinceLevelLoad - reloadStartTime >= 3f)
		{
			StopReload(true);
		}
	}

	private void DoKickEffect()
	{
		bool isInCameraView = CameraBehaviour.Instance.IsInView(transform.position) || CameraBehaviour.Instance.IsInView(activeKickWeapon.BulletSpawnPosition);
		activeKickWeapon.DoEffect(isInCameraView, kickingState == KickingState.KICKING);
	}

	private void StopKicking()
	{
		if (kickingState == KickingState.KICKING)
		{
			if (!UnitController.WantToAttack)
			{
				activeKickWeapon.PlayWeaponImpactSound();
			}
			ChangeKickingState(KickingState.IDLE);
		}
	}

	private void StartThrowingProjectile(WeaponType weaponType)
	{
		if (!CanThrowProjectileNow())
		{
			return;
		}
		InventoryWeapon inventoryWeapon = inventoryThrowableWeapons.Find((InventoryWeapon w) => w.WeaponType == weaponType);
		if (inventoryWeapon != null && inventoryWeapon.CanAttackNow)
		{
			activeThrowableWeapon = new ActiveWeapon(inventoryWeapon, this, throwingHandTransform);
			if (EventChangedThrowableWeapon != null)
			{
				EventChangedThrowableWeapon(this, inventoryWeapon);
			}
			throwingProjectileInHandTransform = throwingHandTransform.Find(inventoryWeapon.WeaponType.Name);
			throwingProjectileInHandTransform.gameObject.SetActive(true);
			increasingThrowRange = 0f;
			notIncreasingThrowRange = 0f;
			ChangeAttackingState(AttackingState.THROWING_PROJECTILE);
		}
	}

	private void ThrowPrimaryGrenadeType()
	{
		if (activeThrowableWeapon == null)
		{
			Debug.LogWarning("no active throwable weapon set");
		}
		else
		{
			StartThrowingProjectile(activeThrowableWeapon.WeaponType);
		}
	}

	private void LaunchProjectile()
	{
		bool isInCameraView = CameraBehaviour.Instance.IsInView(transform.position) || CameraBehaviour.Instance.IsInView(activeThrowableWeapon.BulletSpawnPosition);
		if (increasingThrowRange == 0f && notIncreasingThrowRange == 0f)
		{
			activeThrowableWeapon.ExtraLaunchVelocityFactor = 0f;
		}
		else
		{
			activeThrowableWeapon.ExtraLaunchVelocityFactor = increasingThrowRange / (increasingThrowRange + notIncreasingThrowRange);
		}
		activeThrowableWeapon.ExtraLaunchVelocityFactor += unitController.ExtraThrowVelocityFactor;
		activeThrowableWeapon.DoEffect(isInCameraView, attackingState == AttackingState.THROWING_PROJECTILE);
		throwingProjectileInHandTransform.gameObject.SetActive(false);
		if (EventAmmoChanged != null)
		{
			EventAmmoChanged(this, activeThrowableWeapon.InventoryWeapon);
		}
		if (EventUsedWeapon != null)
		{
			EventUsedWeapon(this, activeThrowableWeapon.InventoryWeapon);
		}
		ActiveNextThrowableWeaponWhenOutOfAmmo();
	}

	private void StopThrowingProjectile()
	{
		if (attackingState == AttackingState.THROWING_PROJECTILE)
		{
			ChangeAttackingState(AttackingState.IDLE);
		}
	}

	public virtual void StartAttack()
	{
		if (attackingState == AttackingState.IDLE || attackingState == AttackingState.PRE_ATTACK)
		{
			ChangeAttackingState(AttackingState.ATTACKING);
		}
	}

	public virtual void StartPreAttack()
	{
		if (attackingState == AttackingState.IDLE)
		{
			ChangeAttackingState(AttackingState.PRE_ATTACK);
		}
	}

	public virtual void StopPreAttack()
	{
		if (attackingState == AttackingState.PRE_ATTACK)
		{
			ChangeAttackingState(AttackingState.IDLE);
		}
	}

	public virtual void StopAttack()
	{
		if (attackingState == AttackingState.ATTACKING)
		{
			ChangeAttackingState(AttackingState.IDLE);
		}
	}

	private void PlayWeaponSound()
	{
		if (CanDoWeaponEffect())
		{
			activeWeapon.PlayWeaponSound(attackingState == AttackingState.ATTACKING);
		}
	}

	private void PlayKickSound()
	{
		if (kickingState == KickingState.KICKING)
		{
			activeKickWeapon.PlayWeaponSound(kickingState == KickingState.KICKING);
		}
	}

	private void AttackDone()
	{
		if (!UnitController.WantToAttack)
		{
			StopAttack();
			return;
		}
		activeWeapon.OnStartNewAttackCycle();
		activeWeapon.PlayWeaponImpactSound();
	}

	private void StartReload()
	{
		ChangeAttackingState(AttackingState.RELOADING);
	}

	private void PlayReloadSound()
	{
		if (attackingState == AttackingState.RELOADING)
		{
			activeWeapon.PlayReloadSound(transform.position);
		}
	}

	private void StopReload(bool successfull)
	{
		if (successfull)
		{
			activeWeapon.Reload();
			if (EventAmmoChanged != null)
			{
				EventAmmoChanged(this, activeWeapon.InventoryWeapon);
			}
		}
		ChangeAttackingState(AttackingState.IDLE);
	}

	private void ChangeAttackingState(AttackingState newAttackingState)
	{
		if (attackingState == AttackingState.ATTACKING)
		{
			if (UnitType.HasAttackAnimationParameter)
			{
				bodyAnimator.SetBool(Data.ANIMATOR_ATTACK_PARAMETER, false);
			}
			activeWeapon.Stop();
		}
		else if (attackingState == AttackingState.PRE_ATTACK)
		{
			bodyAnimator.ResetTrigger(Data.ANIMATOR_JUMP_ATTACK_START_PARAMETER);
		}
		else if (attackingState == AttackingState.CHANGING_WEAPON)
		{
			if (changingToWeapon != null)
			{
				WeaponIsReadyToUse(changingToWeapon, false);
			}
			else
			{
				WeaponIsReadyToUse(activeWeapon.InventoryWeapon, true);
			}
		}
		else if (attackingState == AttackingState.RELOADING)
		{
			bodyAnimator.ResetTrigger(Data.ANIMATOR_RELOAD_PARAMETER);
			activeWeapon.StopReloadSound();
		}
		else if (attackingState == AttackingState.THROWING_PROJECTILE)
		{
			throwingProjectileInHandTransform.gameObject.SetActive(false);
		}
		switch (newAttackingState)
		{
		case AttackingState.ATTACKING:
			hasAttacked = UnitType.HasAttackingAnimationParameter && bodyAnimator.GetFloat(Data.ANIMATOR_ATTACKING_PARAMETER) > 0.5f;
			if (UnitType.HasAttackAnimationParameter)
			{
				bodyAnimator.SetBool(Data.ANIMATOR_ATTACK_PARAMETER, true);
			}
			if (activeWeapon != null)
			{
				activeWeapon.OnStartNewAttackCycle();
			}
			break;
		case AttackingState.PRE_ATTACK:
			remainingPreAttackTime = 0.6f;
			bodyAnimator.SetTrigger(Data.ANIMATOR_JUMP_ATTACK_START_PARAMETER);
			break;
		case AttackingState.THROWING_PROJECTILE:
			bodyAnimator.SetTrigger(Data.ANIMATOR_THROW_PARAMETER);
			break;
		case AttackingState.RELOADING:
			if (EventStartReload != null)
			{
				EventStartReload(this);
			}
			reloadStartTime = Time.timeSinceLevelLoad;
			reloadStateSeen = false;
			if (activeWeapon != null)
			{
				string animationParameterName = activeWeapon.AnimationParameterName;
				if (!string.IsNullOrEmpty(animationParameterName))
				{
					string weaponStatePrefix = char.ToUpperInvariant(animationParameterName[0]) + animationParameterName.Substring(1);
					if (bodyAnimator.GetCurrentAnimatorStateInfo(6).IsName(weaponStatePrefix + "Attack"))
					{
						bodyAnimator.Play(weaponStatePrefix + "NullState", 6);
					}
				}
			}
			bodyAnimator.SetTrigger(Data.ANIMATOR_RELOAD_PARAMETER);
			break;
		case AttackingState.CHANGING_WEAPON:
			lastWeaponChange = Time.timeSinceLevelLoad;
			lastWeaponChangeFrame = Time.frameCount;
			hasAnimatorStartedWeaponSwitch = false;
			if (changingToWeapon != null && EventChangingWeapon != null)
			{
				EventChangingWeapon(this, changingToWeapon);
			}
			break;
		}
		attackingState = newAttackingState;
	}

	private void ChangeKickingState(KickingState newKickingState)
	{
		if (kickingState == KickingState.KICKING)
		{
			bodyAnimator.ResetTrigger(Data.ANIMATOR_KICK_PARAMETER);
			activeKickWeapon.Stop();
		}
		if (newKickingState == KickingState.KICKING)
		{
			bodyAnimator.SetTrigger(Data.ANIMATOR_KICK_PARAMETER);
			activeKickWeapon.OnStartNewAttackCycle();
		}
		kickingState = newKickingState;
	}

	public void ChangeWeaponInstantly(WeaponType weaponType, bool updateAnimator)
	{
		InventoryWeapon inventoryWeapon = inventoryWeapons.Find((InventoryWeapon iw) => iw.WeaponType == weaponType);
		if (inventoryWeapon == null)
		{
			inventoryWeapon = inventoryThrowableWeapons.Find((InventoryWeapon iw) => iw.WeaponType == weaponType);
			if (inventoryWeapon == null)
			{
				return;
			}
		}
		ChangeWeaponInstantly(inventoryWeapon, updateAnimator);
	}

	private void ChangeWeaponInstantly(InventoryWeapon inventoryWeapon, bool updateAnimator)
	{
		if (UnitType.HasArmsAnimationLayer)
		{
			if (changingToWeapon != null)
			{
				bodyAnimator.SetBool(changingToWeapon.AnimationParameterHash, false);
			}
			else if (activeWeapon != null)
			{
				bodyAnimator.SetBool(activeWeapon.AnimationParameterHash, false);
			}
			string animationParameterName = inventoryWeapon.WeaponType.AnimationParameterName;
			bodyAnimator.SetBool(inventoryWeapon.WeaponType.AnimationParameterHash, true);
			animationParameterName = animationParameterName.Substring(0, 1).ToUpper() + animationParameterName.Substring(1);
			bodyAnimator.Play(animationParameterName + "NullState", 6);
		}
		else
		{
			updateAnimator = false;
		}
		WeaponIsReadyToUse(inventoryWeapon, false);
		if (updateAnimator)
		{
			bodyAnimator.Update(0f);
			bodyAnimator.Update(0f);
		}
	}

	public void ChangeThrowableWeaponInstantly(WeaponType throwableWeaponType)
	{
		ChangeThrowableWeaponInstantly(inventoryThrowableWeapons.Find((InventoryWeapon iw) => iw.WeaponType == throwableWeaponType));
	}

	public void ChangeThrowableWeaponInstantly(InventoryWeapon throwableInventoryWeapon)
	{
		if (throwableInventoryWeapon != null && (activeThrowableWeapon == null || throwableInventoryWeapon != activeThrowableWeapon.InventoryWeapon))
		{
			activeThrowableWeapon = new ActiveWeapon(throwableInventoryWeapon, this, throwingHandTransform);
			if (EventChangedThrowableWeapon != null)
			{
				EventChangedThrowableWeapon(this, throwableInventoryWeapon);
			}
		}
	}

	private void WeaponSwitchIsHoldingNewWeapon(InventoryWeapon inventoryWeapon)
	{
		ActiveWeapon activeWeapon = this.activeWeapon;
		if (activeWeapon != null && inventoryWeapon == activeWeapon.InventoryWeapon)
		{
			return;
		}
		this.activeWeapon = new ActiveWeapon(inventoryWeapon, this, weaponsParent);
		if (!(weaponsParent != null))
		{
			return;
		}
		// Vinnie's body animation state machine is on layer 1 (Bigguns).
		// Layers 2-5 are synced copies and do not play the body animation.
		bodyAnimator.SetLayerWeight(1, 1f);
		for (int i = 2; i <= 5; i++)
		{
			bodyAnimator.SetLayerWeight(i, 0f);
		}
	}

	private void WeaponIsReadyToUse(InventoryWeapon inventoryWeapon, bool wasHoldingThisWeapon)
	{
		if (!wasHoldingThisWeapon)
		{
			WeaponSwitchIsHoldingNewWeapon(inventoryWeapon);
		}
		if (EventChangedWeapon != null)
		{
			EventChangedWeapon(this, inventoryWeapon);
		}
	}

	public void WeaponSwitchDone()
	{
		ChangeAttackingState(AttackingState.IDLE);
	}

	public virtual void ChangeWeapon(InventoryWeapon nextInventoryWeapon)
	{
		if (UnitType.InstantWeaponSwitch)
		{
			ChangeWeaponInstantly(nextInventoryWeapon, false);
		}
		else if (changingToWeapon != nextInventoryWeapon && (changingToWeapon != null || activeWeapon == null || activeWeapon.InventoryWeapon != nextInventoryWeapon) && nextInventoryWeapon.IsUnlocked)
		{
			if (changingToWeapon != null)
			{
				bodyAnimator.SetBool(changingToWeapon.AnimationParameterHash, false);
			}
			else if (activeWeapon != null)
			{
				bodyAnimator.SetBool(activeWeapon.AnimationParameterHash, false);
			}
			changingToWeapon = nextInventoryWeapon;
			bodyAnimator.SetBool(changingToWeapon.AnimationParameterHash, true);
			if (EventChangingWeapon != null)
			{
				EventChangingWeapon(this, nextInventoryWeapon);
			}
			ChangeAttackingState(AttackingState.CHANGING_WEAPON);
		}
	}

	private void HeadShotEffect()
	{
		Transform transform = Misc.FindChildRecursively(head.parent, "NeckPiece");
		if (transform != null)
		{
			transform.GetComponent<SpriteRenderer>().enabled = true;
			transform.GetComponent<SpriteRenderer>().sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder;
		}
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("Prefabs/Particles/CFX2_BloodHeavy"));
		gameObject.transform.position = head.position + new Vector3(0f, 0.15f, 0f);
		ParticleSystem[] componentsInChildren = gameObject.GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			particleSystem.GetComponent<Renderer>().sortingLayerID = sortingLayerID;
			particleSystem.GetComponent<Renderer>().sortingOrder = StartDepth * 50 + 46;
		}
		SpawnBodyParts(new string[8] { "Meatchunk1", "Meatchunk2", "Meatchunk3", "Meatchunk1", "Meatchunk2", "Meatchunk3", "Meatchunk1", "Meatchunk2" }, head.position, 8f);
		Data.headshotSoundType.PlayStationary3DSoundClip(this.transform.position);
		if (!(head != null))
		{
			return;
		}
		UnityEngine.Object.Destroy(head.GetComponent<Renderer>());
		Component[] componentsInChildren2 = head.GetComponentsInChildren(typeof(Transform), true);
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			Transform transform2 = (Transform)componentsInChildren2[j];
			if (transform2.name == UnitType.HatNameInPrefab)
			{
				Transform transform3 = transform2;
				Vector3 position = transform3.position;
				GameObject gameObject2 = (GameObject)UnityEngine.Object.Instantiate(transform3.gameObject, position, transform3.rotation);
				Transform transform4 = gameObject2.transform;
				Transform transform5 = transform3;
				Vector3 localScale = Vector3.one;
				bool flag = false;
				Quaternion quaternion = Quaternion.identity;
				while (transform5 != null)
				{
					Vector3 localScale2 = transform5.localScale;
					localScale = new Vector3(localScale.x * localScale2.x, localScale.y * localScale2.y, localScale.z * localScale2.z);
					if (localScale2.x < 0f)
					{
						quaternion = Quaternion.Inverse(quaternion);
						flag = !flag;
					}
					quaternion = transform5.localRotation * quaternion;
					transform5 = transform5.parent;
				}
				transform4.position = transform3.position;
				transform4.localScale = localScale;
				transform4.rotation = quaternion;
				Rigidbody2D rigidbody2D = gameObject2.AddMissingComponent<Rigidbody2D>();
				gameObject2.layer = Data.PROPS_LAYER;
				rigidbody2D.isKinematic = false;
				rigidbody2D.velocity = new Vector2(UnityEngine.Random.Range(-3f, 3f), UnityEngine.Random.Range(4f, 6.2f));
				float num = UnityEngine.Random.Range(-300f, 300f);
				num += ((!(num > 0f)) ? (-250f) : 250f);
				rigidbody2D.angularVelocity = num;
				gameObject2.GetComponent<Collider2D>().enabled = true;
			}
			if ((bool)transform2.GetComponent<SpriteRenderer>())
			{
				transform2.GetComponent<SpriteRenderer>().sprite = null;
				transform2.gameObject.GetComponent<Renderer>().enabled = false;
				transform2.gameObject.GetComponent<Renderer>().material = null;
			}
		}
	}

	public void Electrocute(float time)
	{
		remainingElectrocutionTime = time;
		isElectrocuted = true;
		if (!GetsParalysedByElectrocution())
		{
			return;
		}
		if (electrocutionEffect != null)
		{
			Debug.LogWarning("Already an electrocutionEffect");
			return;
		}
		string path = (UnitType.IsCrawler ? "Prefabs/Particles/ElectrocuteCrawlingZombie" : (UnitType.IsRat ? "Prefabs/Particles/ElectrocuteRat" : ((!UnitType.IsFloater) ? "Prefabs/Particles/ElectrocuteStandingZombie" : "Prefabs/Particles/ElectrocuteFloatingZombie")));
		electrocutionEffect = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(path), BottomPosition, Quaternion.identity);
		Vector3 localScale = electrocutionEffect.transform.localScale;
		if (!UnitType.IsCrawler && !UnitType.IsFloater)
		{
			localScale.x = ElectricityEffectHeight;
			localScale.y = ElectricityEffectHeight;
		}
		localScale.x = ((!FacingRight) ? (0f - localScale.x) : localScale.x);
		electrocutionEffect.transform.localScale = localScale;
		Hide();
	}

	private void StopElectrucute()
	{
		remainingElectrocutionTime = 0f;
		isElectrocuted = false;
		if (GetsParalysedByElectrocution())
		{
			UnHide();
			UnityEngine.Object.Destroy(electrocutionEffect);
		}
	}

	public IEnumerator DelayedDestroyGameObject(float delay)
	{
		if (delay > 0f)
		{
			yield return new WaitForSeconds(delay);
		}
		DestroyGameObject();
	}

	private IEnumerator DestroyGameObjectWhenOutOfSight(float initialDelay)
	{
		yield return new WaitForSeconds(initialDelay);
		Vector2 pos = transform.position;
		float size = 10f - (float)allUnits.Count;
		Vector2 halfSize = new Vector2(size, size);
		Vector2 topRight = pos + halfSize;
		Vector2 bottomLeft = pos - halfSize;
		while (CameraBehaviour.Instance.IsPartiallyInView(topRight, bottomLeft, false))
		{
			yield return new WaitForSeconds(2f);
			pos = transform.position;
			size = 9f - (float)allUnits.Count / 1.5f;
			halfSize = new Vector2(size, size);
			topRight = pos + halfSize;
			bottomLeft = pos - halfSize;
		}
		DestroyGameObject();
	}

	public void DestroyGameObject()
	{
		if (isDestroyed)
		{
			return;
		}
		isDestroyed = true;
		if (electrocutionEffect != null)
		{
			UnityEngine.Object.Destroy(electrocutionEffect);
		}
		if (activeWeapon != null)
		{
			activeWeapon.OnDestroy();
		}
		for (int i = 0; i < unitAddons.Count; i++)
		{
			IUnitAddOn unitAddOn = unitAddons[i];
			if (unitAddOn != null)
			{
				unitAddOn.OnUnitDestroyed();
			}
		}
		ReleaseDepth();
		if (UnitController is ConsoleController)
		{
			((ConsoleController)UnitController).StopRumble();
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void OnHit(DamageType damageType, Vector2 pushVelocity, Vector3 impactPosition, UnityEngine.Object sourceObject)
	{
		if (!(UnitType.HitDuration > 0f))
		{
			return;
		}
		if (UnitType.IsInvulnerableToDamageType(damageType))
		{
			if (UnitType.HasImmuneAnimationParameter)
			{
				StopPreAttack();
				bodyAnimator.SetBool(Data.ANIMATOR_IMMUNE_PARAMETER, true);
				stopImmuneParameter = Time.timeSinceLevelLoad + UnitType.HitDuration;
			}
		}
		else if ((pushVelocity.x != 0f || pushVelocity.y != 0f) && !IsElectrocuted())
		{
			if (UnitType.CanHaveReducedPushback)
			{
				float num = lastPushbackStart + lastPushbackLength;
				float num2 = num - Time.timeSinceLevelLoad;
				float delay = (lastPushbackLength = ((!(num2 >= 0f)) ? Mathf.Min(UnitType.MaxPushbackTime, UnitType.MinPushbackTime - num2 * UnitType.PushbackLengthReplenishRate) : Mathf.Max(UnitType.MinPushbackTime, num2)));
				lastPushbackStart = Time.timeSinceLevelLoad;
				StartCoroutine(DelayInterruptPushback(delay));
			}
			ChangePushbackState(PushbackState.PUSHED_BACK);
			PlayDamageTakenQuote(sourceObject, damageType);
		}
		else if (damageType.CausesHit)
		{
			if (damageType.IsFire)
			{
				if (fireEffect == null)
				{
					fireEffect = ((GameObject)UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Particles/FireEffectOnUnit"))).transform;
					fireEffectParticleSystem = fireEffect.GetComponent<ParticleSystem>();
					fireEffectStopTime = Time.timeSinceLevelLoad + 0.25f;
				}
				else
				{
					fireEffectStopTime = Mathf.Max(fireEffectStopTime, Time.timeSinceLevelLoad + 0.5f);
					fireEffectParticleSystem.enableEmission = true;
				}
			}
			if (!hitAnimation)
			{
				if (DoHitsParalyse)
				{
					ChangeAttackingState(AttackingState.IDLE);
					StopKicking();
				}
				if (!UnitType.HitIsFloatParamater)
				{
					bodyAnimator.SetBool((!DoHitsParalyse) ? Data.ANIMATOR_HIT_PARAMETER : Data.ANIMATOR_P_HIT_PARAMETER, true);
				}
				hitAnimation = true;
			}
			lastHit = Time.timeSinceLevelLoad;
			if (DoHitsParalyse)
			{
				if (damageType.CanParalyse)
				{
					lastSpeedChangeHit = Time.timeSinceLevelLoad;
				}
			}
			else if (damageType.CanSlowDown)
			{
				lastSpeedChangeHit = Time.timeSinceLevelLoad;
			}
			PlayDamageTakenQuote(sourceObject, damageType);
		}
		else
		{
			PlayDamageTakenQuote(sourceObject, damageType);
		}
	}

	private void OnKilledOtherUnit(WeaponType weaponType, DamageType damageType, Vector2 pushVelocity, Unit victim, bool isHeadshot)
	{
		LevelGameState.Instance.OnUnitKilledOtherUnit(this, victim, weaponType, damageType, isHeadshot);
		PlayKillQuote(damageType, victim, isHeadshot);
	}

	private void DisableIfHand(Transform t)
	{
		string text = t.gameObject.name;
		if (text.StartsWith("Hand") || text.StartsWith("BulletCasing") || text.StartsWith("ShotgunShell"))
		{
			t.gameObject.SetActive(false);
		}
	}

	private void OnDecoupleWeapon(Transform decoupled)
	{
		Transform transform = decoupled.Find("Glitter");
		if (transform != null)
		{
			transform.gameObject.SetActive(true);
		}
		Misc.ForEachChildRecursively(decoupled, (Transform t) =>
		{
			DisableIfHand(t);
		}, false);
		if (decoupled.name.StartsWith("Bazooka"))
		{
			Renderer renderer = decoupled.GetComponent<Renderer>();
			if (renderer != null)
			{
				renderer.enabled = true;
			}
			Transform transform2 = decoupled.Find("BazookaFront");
			if (transform2 != null)
			{
				transform2.gameObject.SetActive(false);
			}
		}
	}

	private void ChangePhysicsLayerToDeadUnit()
	{
		PhysicsMaterial2D sharedMaterial = Resources.Load<PhysicsMaterial2D>("Physics Materials/DeadUnit");
		mainCollider.sharedMaterial = sharedMaterial;
		bottomCollider.sharedMaterial = sharedMaterial;
	}

	private void OnDeath(WeaponType weaponType, DamageType damageType, Vector2 pushVelocity, UnityEngine.Object killer, bool wasHeadshot, bool playDeathAnimation = true)
	{
		LevelCoroutineHelper.BeginCoroutine(StopWaterBodySplashes());
		TimeOfDead = Time.time;
		Unit unit = killer as Unit;
		if (unit != null)
		{
			unit.OnKilledOtherUnit(weaponType, damageType, pushVelocity, this, wasHeadshot);
		}
		else if (killer is Fire)
		{
			LevelGameState.Instance.OnUnitDiedByFire(this);
		}
		LevelGameState.Instance.OnUnitDied(this, killer);
		if (wasHeadshot)
		{
			HeadShotEffect();
		}
		if (lastUsedRandomSound != null)
		{
			lastUsedRandomSound.FadeOut(0.01f);
			lastUsedRandomSound = null;
		}
		if (spawnSound != null)
		{
			spawnSound.Stop();
			spawnSound = null;
		}
		if (lastQuoteSound != null)
		{
			lastQuoteSound.Stop();
			lastQuoteSound = null;
		}
		for (int i = 0; i < unitAddons.Count; i++)
		{
			IUnitAddOn unitAddOn = unitAddons[i];
			if (unitAddOn != null)
			{
				unitAddOn.OnUnitDied();
			}
		}
		if (balloon == null)
		{
			UnitController = new NullHeroController();
		}
		else
		{
			balloon.IsInvulnerable = true;
		}
		base.gameObject.layer = Data.DEAD_UNITS_LAYER;
		if (!IsPlummitingToDeath)
		{
			ChangePhysicsLayerToDeadUnit();
		}
		if (IsUsingRigidbody)
		{
			extraVelocity.x += this.rigidbody2D.velocity.x;
			lastVelocity.x = 0f;
		}
		else
		{
			float x = lastVelocity.x + extraVelocity.x;
			lastVelocity.x = 0f;
			extraVelocity.x = x;
		}
		StopPushback();
		if (playDeathAnimation)
		{
			if (UnitType.HasArmsAnimationLayer)
			{
				if (attackingState == AttackingState.CHANGING_WEAPON)
				{
					AnimatorStateInfo currentAnimatorStateInfo = bodyAnimator.GetCurrentAnimatorStateInfo(6);
					if (!currentAnimatorStateInfo.IsName(activeWeapon.InventoryWeapon.AnimationTakeStateName))
					{
						for (int j = 0; j < inventoryWeapons.Count; j++)
						{
							InventoryWeapon inventoryWeapon = inventoryWeapons[j];
							if (currentAnimatorStateInfo.IsName(inventoryWeapon.AnimationTakeStateName))
							{
								WeaponSwitchIsHoldingNewWeapon(inventoryWeapon);
								changingToWeapon = null;
								break;
							}
						}
					}
				}
				if (!activeWeapon.InventoryWeapon.HasInfiniteAmmo)
				{
					WeaponPickup weaponPickup = activeWeapon.GetWeaponPickup();
					if (weaponPickup != null)
					{
						AmmoType ammoType = activeWeapon.InventoryWeapon.AmmoType;
						int num = 0;
						for (int k = 0; k < inventoryWeapons.Count; k++)
						{
							InventoryWeapon inventoryWeapon2 = inventoryWeapons[k];
							if (inventoryWeapon2.IsUnlocked)
							{
								AmmoType ammoType2 = inventoryWeapon2.AmmoType;
								if (ammoType2 == ammoType)
								{
									num++;
								}
							}
						}
						if (num <= 0)
						{
							num = 1;
						}
						weaponPickup.FromHero(Hero);
						weaponPickup.ammo = activeWeapon.InventoryWeapon.RemoveAmmo(0.5f / (float)num);
						if ((changingToWeapon == null || changingToWeapon == activeWeapon.InventoryWeapon) && !activeWeapon.InventoryWeapon.HasAmmoSomewhere)
						{
							changingToWeapon = NextWeapon();
						}
					}
				}
			}
			if (!damageType.HasSpecialDeathAnimations(UnitType) || UnitType.IgnoreDamageTypeDeaths)
			{
				if (Mathf.Abs(pushVelocity.x) > 0.2f)
				{
					if (pushVelocity.x < 0f && !FacingRight)
					{
						Flip();
					}
					else if (pushVelocity.x > 0f && FacingRight)
					{
						Flip();
					}
					bodyAnimator.SetTrigger(Data.ANIMATOR_DIE2_PARAMETER);
				}
				else
				{
					bodyAnimator.SetTrigger((!(UnityEngine.Random.value < 0.55f)) ? Data.ANIMATOR_DIE2_PARAMETER : Data.ANIMATOR_DIE1_PARAMETER);
				}
				if (UnitType.HasArmsAnimationLayer)
				{
					bodyAnimator.SetTrigger(Data.ANIMATOR_ARMS_DIE_PARAMETER);
					DecoupleScript componentInChildren = GetComponentInChildren<DecoupleScript>();
					if (componentInChildren != null)
					{
						componentInChildren.EventDecoupled += OnDecoupleWeapon;
					}
				}
				if (UnitType.DeathSoundType != null)
				{
					UnitType.DeathSoundType.PlayStationary3DSoundClip(this.transform.position);
				}
				else if (!wasHeadshot)
				{
					PlayDeathQuote(damageType);
				}
				if (!UnitType.KeepUnitAfterDeath)
				{
					StartCoroutine(DelayedDestroyGameObject(5f));
				}
			}
			else
			{
				if (IsElectrocuted())
				{
					StopElectrucute();
				}
				if (activeWeapon != null)
				{
					Transform weaponRoot = activeWeapon.WeaponRoot;
					if (weaponRoot != null)
					{
						WeaponPickup componentInChildrenIncludingInactive = Misc.GetComponentInChildrenIncludingInactive<WeaponPickup>(weaponRoot);
						if (componentInChildrenIncludingInactive != null)
						{
							GameObject rootObject = componentInChildrenIncludingInactive.GetRootObject();
							Vector3 scale;
							Quaternion rotation;
							Misc.GetScaleAndRotation(rootObject.transform, out scale, out rotation);
							GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(rootObject, rootObject.transform.position, rotation);
							Transform transform = gameObject.transform;
							transform.localScale = scale;
							Rigidbody2D rigidbody2D = gameObject.AddMissingComponent<Rigidbody2D>();
							gameObject.layer = Data.PROPS_LAYER;
							Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>();
							foreach (Renderer renderer in componentsInChildren)
							{
								renderer.sortingLayerID = Data.ToSortingLayerID(9);
							}
							rigidbody2D.isKinematic = false;
							rigidbody2D.velocity = new Vector2(UnityEngine.Random.Range(-2f, 2f), UnityEngine.Random.Range(0f, 2f));
							rigidbody2D.angularVelocity = UnityEngine.Random.Range(-90f, 90f);
							if (gameObject.GetComponent<Collider2D>() != null)
							{
								gameObject.GetComponent<Collider2D>().enabled = true;
							}
							componentInChildrenIncludingInactive.gameObject.SetActive(true);
							WeaponPickup componentInChildrenIncludingInactive2 = Misc.GetComponentInChildrenIncludingInactive<WeaponPickup>(transform);
							componentInChildrenIncludingInactive2.gameObject.SetActive(true);
							OnDecoupleWeapon(transform);
						}
					}
				}
				UnityEngine.Object original;
				if (UnitType.IsCrawler)
				{
					original = damageType.CrawlingDeathAnimationObject;
				}
				else if (UnitType.IsFloater)
				{
					original = damageType.FloaterDeathAnimationObject;
				}
				else if (UnitType.IsRat)
				{
					original = damageType.RatDeathAnimationObject;
					if (UnitType.DeathBodyPartNames != null)
					{
						SpawnBodyParts(UnitType.DeathBodyPartNames, this.transform.position, 10f, 0.5f);
					}
				}
				else
				{
					original = damageType.StandingDeathAnimationObject;
				}
				if (damageType.UnitDeathSoundType != null)
				{
					damageType.UnitDeathSoundType.PlayStationary3DSoundClip(this.transform.position);
				}
				electrocutionEffectToDead = (GameObject)UnityEngine.Object.Instantiate(original, BottomPosition, Quaternion.identity);
				Animator componentInChildren2 = electrocutionEffectToDead.GetComponentInChildren<Animator>();
				if (componentInChildren2 != null)
				{
					componentInChildren2.speed *= UnityEngine.Random.Range(0.85f, 1.15f);
					componentInChildren2.Update(UnityEngine.Random.Range(0f, 0.1f));
				}
				Vector3 localScale = electrocutionEffectToDead.transform.localScale;
				if (!UnitType.IsCrawler && !UnitType.IsFloater)
				{
					localScale.x = ElectricityEffectHeight;
					localScale.y = ElectricityEffectHeight;
				}
				localScale.x = ((!FacingRight) ? (0f - localScale.x) : localScale.x);
				electrocutionEffectToDead.transform.localScale = localScale;
				UnityEngine.Object.Destroy(electrocutionEffectToDead, 5f);
				Hide();
				StartCoroutine(DelayedDestroyGameObject(5f));
			}
		}
		if (EventDied != null)
		{
			EventDied(this);
		}
		if (UnitType == Data.gangsterBossUnitType)
		{
			AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.SonnyDefeated);
		}
		if (UnitType == Data.ratBossUnitType || UnitType == Data.ratBossIgnoreOneWayUnitType)
		{
			AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.GiantRatDefeated);
		}
		UnitType.OnDied();
	}

	private IEnumerator StartRagdoll()
	{
		RagdollBeginMonitor();
		yield return new WaitForSeconds(0.2f);
		RagdollRelease();
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void DeathEffect()
	{
		if (UnitType.DeathBodyPartNames != null)
		{
			SpawnBodyParts(UnitType.DeathBodyPartNames, transform.position, 8f);
		}
		if (UnitType.DeathExplosionEffectType != null)
		{
			if (UnitType.DeathExplosionEffectType.OnlyHitEnemy)
			{
				UnitType.DeathExplosionEffectType.Explode(base.gameObject, null, this, 0f, base.gameObject.transform.position, false, EnemyLayerMask);
			}
			else
			{
				UnitType.DeathExplosionEffectType.Explode(base.gameObject, null, this);
			}
			if (UnitType.DeathExplosionEffectType.BloodSplashScreen != null && UnitType.DeathExplosionEffectType.HitVinnie)
			{
				screenBloodSplash = UnitType.DeathExplosionEffectType.BloodSplashScreen.Show(Camera.main.transform.position, 0f, !FacingRight, 5f);
				screenBloodSplash.transform.parent = Camera.main.transform;
				screenBloodSplashRenderer = screenBloodSplash.GetComponent<SpriteRenderer>();
				screenBloodSpawnTime = Time.time;
				screenBloodFadeOutAfterTime = UnitType.DeathExplosionEffectType.BloodSplashScreen.FadeOutAfterPercentage * UnitType.DeathExplosionEffectType.BloodSplashScreen.LifeTime;
				screenBloodSplashFadeSpeed = 1f / (UnitType.DeathExplosionEffectType.BloodSplashScreen.LifeTime - screenBloodFadeOutAfterTime);
				screenBloodSplashFadeTimer = 0f;
			}
		}
	}

	private void SpawnBodyParts(string[] partNames, Vector3 spawnLocation, float force)
	{
		if (WiiUOptions.DebrisTime == WiiUOptions.DebrisOff)
		{
			return;
		}
		for (int i = 0; i < partNames.Length; i++)
		{
			Vector2 normalized = new Vector2(UnityEngine.Random.Range(-6f, 6f), UnityEngine.Random.Range(5f, 10f)).normalized;
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("Prefabs/Characters/BodyParts/" + partNames[i]), spawnLocation + (Vector3)normalized * 0.1f, Quaternion.Euler(new Vector3(0f, 0f, UnityEngine.Random.Range(0f, 360f))));
			gameObject.transform.localScale = new Vector3(UnitType.DeathBodyPartScale, UnitType.DeathBodyPartScale, UnitType.DeathBodyPartScale);
			Vector2 velocity = normalized * force;
			velocity.x *= UnityEngine.Random.Range(0.6f, 0.8f);
			velocity.y *= UnityEngine.Random.Range(0.75f, 1.1f);
			gameObject.GetComponent<Rigidbody2D>().velocity = velocity;
			gameObject.GetComponent<Rigidbody2D>().angularVelocity = UnityEngine.Random.Range(-900f, 900f);
			UnityEngine.Object.Destroy(gameObject, Quality.RandomUnitPartsCleanTime);
		}
	}

	private void SpawnBodyParts(string[] partNames, Vector3 spawnLocation, float force, float delayTime)
	{
		StartCoroutine(SpawnBodyPartsDelayed(partNames, spawnLocation, force, delayTime));
	}

	private IEnumerator SpawnBodyPartsDelayed(string[] partNames, Vector3 spawnLocation, float force, float delayTime)
	{
		yield return new WaitForSeconds(delayTime);
		SpawnBodyParts(partNames, spawnLocation, force);
	}

	private void InitExternalColliders()
	{
		if (UnitType.HasExternalColliders)
		{
			ExternalCollider[] collection = UnityEngine.Object.FindObjectsOfType<ExternalCollider>();
			unitAddons.AddRange(collection);
		}
	}

	private void InitShield()
	{
		if (UnitType.HasShield)
		{
			ShieldCollider component = ((GameObject)UnityEngine.Object.Instantiate(Resources.Load<GameObject>(UnitType.ShieldType.PrefabPath))).GetComponent<ShieldCollider>();
			component.Init(Misc.FindChildRecursively(transform, UnitType.ShieldType.NameInUnitPrefab), this, UnitType.ShieldType);
			unitAddons.Add(component);
		}
	}

	private void InitBalloon()
	{
		Transform transform = Misc.FindChildRecursively(this.transform, "BalloonDestructable");
		if (transform != null)
		{
			balloon = transform.GetComponent<Destructable>();
			balloon.EventDeath += OnBalloonDeath;
		}
	}

	private void OnBalloonDeath(Destructable balloon)
	{
		this.balloon = null;
		HitPoints = 0f;
		IsPlummitingToDeath = true;
		OnDeath(null, Data.nullDamageType, Vector2.zero, null, false, false);
		bodyAnimator.SetTrigger(Data.ANIMATOR_FALL_PARAMETER);
		if (Physics2D.OverlapCircleNonAlloc(GetCirclePosition(), GetCircleRadius(), physicsCheckHits, UnitType.WorldLayerMask) > 0)
		{
			OnPlummitedToDeath();
			return;
		}
		ChangeGroundedState(GroundedState.AIRBORN);
		rigidbody2D.gravityScale = 1f;
		rigidbody2D.velocity = lastVelocity + extraVelocity;
		bottomCollider.isTrigger = false;
	}

	private void OnPlummitedToDeath()
	{
		HeadShotEffect();
		bodyAnimator.SetTrigger(Data.ANIMATOR_LAND_PARAMETER);
		IsPlummitingToDeath = false;
		rigidbody2D.gravityScale = 0f;
		rigidbody2D.velocity = Vector2.zero;
		StartCoroutine(DelayedDestroyGameObject(5f));
		ChangePhysicsLayerToDeadUnit();
	}

	public float FallAcceleration()
	{
		return Physics2D.gravity.y * UnitType.FallSpeedFactor;
	}

	public void SetHorizontalVelocity(float newVelocity)
	{
		if (IsUsingRigidbody)
		{
			Vector2 velocity = rigidbody2D.velocity;
			velocity.x = newVelocity;
			rigidbody2D.velocity = velocity;
		}
		else
		{
			lastVelocity.x = newVelocity;
		}
	}

	public void SetBottomOnPosition(Vector3 position, bool lockOnFloor)
	{
		position.y -= transform.localScale.y * (bottomCollider.offset.y - bottomCollider.radius);
		transform.position = position;
		lastPosition = position;
		lastFixedPosition = transform.position;
		lastVelocity = Vector2.zero;
		extraVelocity = Vector2.zero;
		rigidbody2D.velocity = Vector2.zero;
		if (!lockOnFloor)
		{
			return;
		}
		int layerMask = UnitType.WorldLayerMask | (1 << Data.DESTRUCTABLE_COLLISION_LAYER) | (1 << Data.WORLD_ONE_WAY_LAYER) | (1 << Data.WORLD_ONE_WAY_TEMP_LAYER);
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		Vector2 circlePosition = GetCirclePosition();
		float circleRadius = GetCircleRadius();
		if (Physics2D.OverlapCircleNonAlloc(circlePosition, circleRadius, physicsCheckHits, layerMask) > 0)
		{
			for (num3 += 0.2f; num3 <= 2f && Physics2D.OverlapCircleNonAlloc(new Vector2(circlePosition.x, circlePosition.y + num3), circleRadius, physicsCheckHits, layerMask) > 0; num3 += 0.2f)
			{
			}
			num2 = num3;
			num = num2 - 0.2f;
		}
		else
		{
			num3 -= 0.2f;
			while (Physics2D.OverlapCircleNonAlloc(new Vector2(circlePosition.x, circlePosition.y + num3), circleRadius, physicsCheckHits, layerMask) == 0)
			{
				if (0f - num3 > 2f)
				{
					if (UnitType.HasFallAnimationParameter)
					{
						bodyAnimator.SetTrigger(Data.ANIMATOR_FALL_PARAMETER);
					}
					return;
				}
				num3 -= 0.2f;
			}
			num = num3;
			num2 = num + 0.2f;
		}
		float num4 = num;
		float num5 = num2;
		float num6 = (num5 + num4) / 2f;
		for (float num7 = num5 - num4; num7 > 0.0001f; num7 /= 2f)
		{
			if (Physics2D.OverlapCircleNonAlloc(new Vector2(circlePosition.x, circlePosition.y + num6), circleRadius, physicsCheckHits, layerMask) > 0)
			{
				num4 = num6;
			}
			else
			{
				num5 = num6;
			}
			num6 = (num5 + num4) / 2f;
		}
		int num8 = Physics2D.OverlapCircleNonAlloc(new Vector2(circlePosition.x, circlePosition.y + num5 - 0.01f), circleRadius, Master.colliderHits, 1 << Data.WORLD_ONE_WAY_LAYER);
		for (int i = 0; i < num8; i++)
		{
			Collider2D collider2D = Master.colliderHits[i];
			OneWayInfo component = collider2D.GetComponent<OneWayInfo>();
			if (component != null)
			{
				lastOneWayInfos.Add(component);
			}
		}
		transform.Translate(0f, num5, 0f);
		ChangeGroundedState(GroundedState.IS_GROUNDED);
		if (UnitType.HasLandAnimationParameter)
		{
			bodyAnimator.SetBool(Data.ANIMATOR_LAND_PARAMETER, true);
		}
		if (UnitType.HasFallAnimationParameter)
		{
			bodyAnimator.ResetTrigger(Data.ANIMATOR_FALL_PARAMETER);
		}
	}

	private Vector2 GetGroundPosition()
	{
		if (groundedState == GroundedState.IS_GROUNDED)
		{
			return BottomPosition;
		}
		RaycastHit2D raycastHit2D = Physics2D.Raycast(BottomPosition, new Vector2(0f, -1f), 2f, UnitType.WorldLayerMask | (1 << Data.WORLD_ONE_WAY_LAYER) | (1 << Data.WORLD_ONE_WAY_TEMP_LAYER));
		if ((bool)raycastHit2D)
		{
			return raycastHit2D.point;
		}
		return BottomPosition;
	}

	public LevelPath GetCurrentPath()
	{
		if (currentPath == null)
		{
			UpdateCurrentPath();
		}
		return currentPath;
	}

	public float DistanceToGoal()
	{
		if (currentPath == null)
		{
			UpdateCurrentPath();
		}
		Vector2 vector = BottomPosition;
		return Mathf.Min(currentPath.source.DistanceToGoalNode + (currentPath.source.CenterFloor - vector).magnitude, currentPath.destination.DistanceToGoalNode + (currentPath.destination.CenterFloor - vector).magnitude);
	}

	public void SuggestToSetCurrentPathToSource(LevelPath path)
	{
		if ((path.SourcePosition - (Vector2)BottomPosition).sqrMagnitude <= 0.39999297f)
		{
			CurrentPath = path;
		}
		else
		{
			PossiblyUpdateCurrentPath();
		}
	}

	public void SetCurrentPath(LevelPath path)
	{
		CurrentPath = path;
	}

	public void UseOneWayCollider(OneWayInfo oneWayInfo)
	{
		if (!lastOneWayInfos.Contains(oneWayInfo))
		{
			lastOneWayInfos.Add(oneWayInfo);
		}
	}

	private void OutOfBoundsCheck()
	{
		if (transform.position.y < OutOfBoundsY && IsAlive)
		{
			TakeFatalDamage(Vector2.zero, null);
		}
	}

	private void PossiblyUpdateCurrentPath()
	{
		if (currentPath == null)
		{
			UpdateCurrentPath();
			return;
		}
		Vector2 vector = BottomPosition;
		if ((groundedState == GroundedState.IS_GROUNDED || vector.x < currentPath.DestinationPosition.x == vector.x < currentPath.SourcePosition.x || (vector.y + 0.5f < currentPath.source.CenterFloor.y && vector.y + 0.5f < currentPath.destination.CenterFloor.y)) && (currentPath.DestinationPosition - vector).sqrMagnitude > 0.39999297f && (currentPath.SourcePosition - vector).sqrMagnitude > 0.39999297f)
		{
			UpdateCurrentPath();
		}
	}

	private void UpdateCurrentPath()
	{
		Vector2 groundPosition = GetGroundPosition();
		if ((groundPosition - lastPathGroundPosition).sqrMagnitude >= lastPathSafetyDistance * lastPathSafetyDistance)
		{
			lastPathGroundPosition = groundPosition;
			CurrentPath = PathManager.GetClosestPath(groundPosition, out lastPathSafetyDistance);
		}
	}

	public void PlaySpawnSound()
	{
		if (UnitType.SpawnSoundType != null && SettingsSave.MAX_SFX_VOLUME > 0f)
		{
			spawnSound = UnitType.SpawnSoundType.PlayStationary3DSoundClip(transform.position);
		}
	}

	private void InputDetection()
	{
		if (UnitController == null)
		{
			UnitController = DefaultUnitController;
		}
		UnitController.Update();
	}

	public bool IsStuck()
	{
		return antiStuckCanJump;
	}

	public bool IsAirborn(bool duringEntireFrame)
	{
		return groundedState == GroundedState.AIRBORN && (!duringEntireFrame || (lastGroundedStateSwitch != Time.frameCount && !hadBottomCollision));
	}

	public bool IsAirbornForDuration(float duration)
	{
		return groundedState == GroundedState.AIRBORN && Time.timeSinceLevelLoad - lastGroundedStateSwitchTime >= duration;
	}

	public bool IsCrouching()
	{
		return isCrouching;
	}

	public bool IsHit()
	{
		return Time.timeSinceLevelLoad - lastHit < UnitType.HitDuration;
	}

	private bool IsParalysed()
	{
		return (IsHit() && DoHitsParalyse) || IsParalysedByElectrocution();
	}

	public bool IsShieldHit()
	{
		return UnitType.HasShield && Time.timeSinceLevelLoad - lastShieldHit < UnitType.ShieldType.ShieldHitDuration;
	}

	private IEnumerator DelayInterruptPushback(float delay)
	{
		float pustbackStart = lastPushbackStart;
		if (delay > 0f)
		{
			yield return new WaitForSeconds(delay);
		}
		if (pushbackState == PushbackState.PUSHED_BACK && pustbackStart == lastPushbackStart)
		{
			bodyAnimator.SetTrigger(Data.ANIMATOR_STOP_KICKBACK_PARAMETER);
			ChangePushbackState(PushbackState.IDLE);
		}
	}

	private void StopPushback()
	{
		if (pushbackState == PushbackState.PUSHED_BACK)
		{
			ChangePushbackState(PushbackState.IDLE);
		}
	}

	private void ChangePushbackState(PushbackState newPushbackState)
	{
		if (pushbackState == PushbackState.PUSHED_BACK)
		{
			bodyAnimator.ResetTrigger(Data.ANIMATOR_KICKBACK_PARAMETER);
		}
		if (newPushbackState == PushbackState.PUSHED_BACK)
		{
			if (groundedState == GroundedState.AIRBORN && !hadBottomCollision && UnitType.HasFallAnimationParameter)
			{
				bodyAnimator.SetTrigger(Data.ANIMATOR_FALL_PARAMETER);
				if (UnitType.HasLandAnimationParameter)
				{
					bodyAnimator.ResetTrigger(Data.ANIMATOR_LAND_PARAMETER);
				}
			}
			bodyAnimator.SetTrigger(Data.ANIMATOR_KICKBACK_PARAMETER);
			if (UnitType.CanHaveReducedPushback)
			{
				bodyAnimator.ResetTrigger(Data.ANIMATOR_STOP_KICKBACK_PARAMETER);
			}
			StopPreAttack();
			StopAttack();
			StopKicking();
		}
		pushbackState = newPushbackState;
	}

	private bool IsChangedInSpeedByHit()
	{
		return Time.timeSinceLevelLoad - lastSpeedChangeHit < UnitType.HitDuration && (!UnitType.AffectedByCheats || !Cheats.Unstoppable);
	}

	public bool IsElectrocuted()
	{
		return isElectrocuted;
	}

	public bool IsParalysedByElectrocution()
	{
		return isElectrocuted && UnitType.IsStunnedByElectricity;
	}

	public bool GetsParalysedByElectrocution()
	{
		return UnitType.IsStunnedByElectricity;
	}

	public bool CanJumpNow()
	{
		return CanJump && IsAlive && !IsParalysed() && float.IsPositiveInfinity(stopImmuneParameter) && (antiStuckCanJump || (groundedState != GroundedState.AIRBORN && (attackingState != AttackingState.ATTACKING || UnitType.CanMoveWhileAttacking) && kickingState != KickingState.KICKING && pushbackState != PushbackState.PUSHED_BACK && (!UnitType.AnimatorDictatesMovement || bodyAnimator.GetFloat(Data.ANIMATOR_MOVE_PARAMETER) > 0.5f)));
	}

	public bool CanMakeJumpNow(Vector2 targetLeft, Vector2 targetRight, Vector2 overShootLeft, Vector2 overShootRight)
	{
		return UnitType.CanMakeJump(BottomPosition, targetLeft, targetRight, overShootLeft, overShootRight, lastVelocity.x);
	}

	public bool CanMakePreciseJumpNow(Vector2 target, out float preciseStartVelocity)
	{
		return UnitType.CanMakePreciseJump(BottomPosition, target, lastVelocity.x, out preciseStartVelocity);
	}

	public bool CanMakePreciseJumpAttackNow(Vector2 target, bool startWithMaxSpeed, out float preciseStartVelocity)
	{
		UnitType unitType = activeWeapon.WeaponType.AIInformation.ChangeUnitType;
		if (unitType == null)
		{
			unitType = UnitType;
		}
		float startSpeed = ((!startWithMaxSpeed) ? lastVelocity.x : (Mathf.Sign(lastVelocity.x) * unitType.MaxSpeed));
		return activeWeapon.WeaponType.JumpType.CanMakePreciseJump(BottomPosition, target, startSpeed, unitType.MoveVelocity, unitType.AirControl, unitType.MaxSpeed, unitType.FallSpeedFactor, out preciseStartVelocity);
	}

	private bool CanMoveHorizontallyNow()
	{
		return IsAlive && (!IsChangedInSpeedByHit() || UnitType.HitSpeedFactor != 0f) && !IsParalysedByElectrocution() && kickingState != KickingState.KICKING && (attackingState != AttackingState.ATTACKING || (UnitType.CanMoveWhileAttacking && activeWeapon.WeaponType.CanMoveWhileAttacking)) && attackingState != AttackingState.PRE_ATTACK && pushbackState != PushbackState.PUSHED_BACK;
	}

	public bool CanFlipNow()
	{
		return IsAlive && kickingState != KickingState.KICKING && attackingState != AttackingState.THROWING_PROJECTILE && (attackingState != AttackingState.ATTACKING || UnitType.CanMoveWhileAttacking) && attackingState != AttackingState.PRE_ATTACK;
	}

	public bool CanCrouchNow()
	{
		return CanCrouch && IsAlive && groundedState == GroundedState.IS_GROUNDED && kickingState != KickingState.KICKING;
	}

	private Vector2 GetCirclePosition()
	{
		Vector2 center = bottomCollider.offset;
		Vector2 vector = transform.localScale;
		Vector2 vector2 = transform.position;
		return new Vector2(center.x * vector.x + vector2.x, center.y * vector.y + vector2.y);
	}

	private float GetCircleRadius()
	{
		return Mathf.Abs(bottomCollider.radius * transform.localScale.x);
	}

	public void GoToVelocity(Vector2 desiredVelocity, float durationFactor)
	{
		Vector2 vector = Time.fixedDeltaTime * durationFactor * desiredVelocity;
		if (IsUsingRigidbody)
		{
			Vector2 velocity = rigidbody2D.velocity;
			Vector2 velocity2 = velocity + vector;
			float num = Mathf.Max(velocity.sqrMagnitude, desiredVelocity.sqrMagnitude);
			if (velocity2.sqrMagnitude > num)
			{
				velocity2 = velocity2.normalized * Mathf.Sqrt(num);
			}
			rigidbody2D.velocity = velocity2;
			float num2 = velocity2.x - velocity.x;
			if (num2 > 0f && extraVelocity.x < desiredVelocity.x)
			{
				extraVelocity.x = Mathf.Min(extraVelocity.x + num2, desiredVelocity.x);
				lastVelocity.x = velocity2.x - extraVelocity.x;
			}
			else if (num2 < 0f && extraVelocity.x > desiredVelocity.x)
			{
				extraVelocity.x = Mathf.Max(extraVelocity.x + num2, desiredVelocity.x);
				lastVelocity.x = velocity2.x - extraVelocity.x;
			}
		}
		else
		{
			Vector2 vector2 = extraVelocity + vector;
			if (Mathf.Abs(vector2.x) > Mathf.Abs(desiredVelocity.x) && vector2.x * desiredVelocity.x > 0f)
			{
				extraVelocity.x = desiredVelocity.x;
			}
			else
			{
				extraVelocity.x += vector.x;
			}
			if (groundedState == GroundedState.IS_GROUNDED && vector2.y > 0.01f)
			{
				if (UnitType.HasLandAnimationParameter)
				{
					bodyAnimator.SetBool(Data.ANIMATOR_LAND_PARAMETER, false);
				}
				if (UnitType.HasFallAnimationParameter)
				{
					bodyAnimator.SetTrigger(Data.ANIMATOR_FALL_PARAMETER);
				}
				rigidbody2D.velocity = vector2 + lastVelocity;
				ChangeGroundedState(GroundedState.AIRBORN);
			}
		}
		sameAirPosition = 0;
	}

	public void AddVelocity(Vector2 velocity, bool limitXEffect, bool overrideXVelocity)
	{
		velocity *= UnitType.PushedFactor;
		if (overrideXVelocity)
		{
			extraVelocity.x = velocity.x;
			if (IsUsingRigidbody)
			{
				Vector2 velocity2 = rigidbody2D.velocity;
				velocity2.x = extraVelocity.x;
				rigidbody2D.velocity = velocity2;
			}
			else
			{
				lastVelocity.x = 0f;
			}
		}
		else if (!limitXEffect)
		{
			extraVelocity.x += velocity.x;
		}
		else if (velocity.x > 0f)
		{
			if (extraVelocity.x < 0f)
			{
				extraVelocity.x += velocity.x;
			}
			else
			{
				extraVelocity.x = Mathf.Max(velocity.x, extraVelocity.x);
			}
		}
		else if (velocity.x < 0f)
		{
			if (extraVelocity.x > 0f)
			{
				extraVelocity.x += velocity.x;
			}
			else
			{
				extraVelocity.x = Mathf.Min(velocity.x, extraVelocity.x);
			}
		}
		if (velocity.y > 0f)
		{
			if (groundedState == GroundedState.IS_GROUNDED)
			{
				rigidbody2D.velocity = lastVelocity + extraVelocity + new Vector2(0f, velocity.y);
				ChangeGroundedState(GroundedState.AIRBORN);
				return;
			}
			Vector2 velocity3 = rigidbody2D.velocity;
			if (velocity3.y * velocity.y > 0f)
			{
				velocity3.y = Mathf.Sign(velocity3.y) * Mathf.Sqrt(velocity3.y * velocity3.y + velocity.y * velocity.y);
			}
			else
			{
				velocity3.y += velocity.y;
			}
			rigidbody2D.velocity = velocity3;
		}
		else if (IsUsingRigidbody)
		{
			rigidbody2D.velocity += new Vector2(0f, velocity.y);
		}
	}

	private void MovementFixedUpdate()
	{
		if (IsUsingRigidbody && rigidbody2D.velocity.y <= 0f && notReachedPeak)
		{
			notReachedPeak = false;
			Vector2 circlePosition = GetCirclePosition();
			float circleRadius = GetCircleRadius();
			int num = Physics2D.OverlapCircleNonAlloc(circlePosition, circleRadius, Master.colliderHits, 1 << Data.WORLD_ONE_WAY_LAYER);
			for (int i = 0; i < num; i++)
			{
				OneWayInfo component = Master.colliderHits[i].GetComponent<OneWayInfo>();
				if (component != null)
				{
					ignoredOneWayInfos.Add(component);
				}
			}
		}
		if (groundedState == GroundedState.AIRBORN)
		{
			Vector2 circlePosition2 = GetCirclePosition();
			float circleRadius2 = GetCircleRadius();
			int num2 = Physics2D.OverlapCircleNonAlloc(circlePosition2, circleRadius2, Master.colliderHits, 1 << Data.WORLD_ONE_WAY_LAYER);
			if (num2 > 0)
			{
				for (int j = 0; j < num2; j++)
				{
					OneWayInfo component2 = Master.colliderHits[j].GetComponent<OneWayInfo>();
					if (!(component2 != null) || ignoredOneWayInfos.Contains(component2) || !(Vector2.Dot(rigidbody2D.velocity, component2.UpDirection) < 0f))
					{
						continue;
					}
					Vector2 vector = Misc.ClosestPointOnLinePieceToPoint(component2.LeftPoint, component2.RightPoint, circlePosition2);
					if (Vector2.Angle(new Vector2(0f, -1f), vector - circlePosition2) <= 52.1f && !UnitType.IgnoresOneWayColliders)
					{
						if (IsPlummitingToDeath)
						{
							OnPlummitedToDeath();
							break;
						}
						hadBottomCollision = true;
						if (!lastOneWayInfos.Contains(component2))
						{
							lastOneWayInfos.Add(component2);
						}
						if (UnitType != null)
						{
							lastVelocity.x = Mathf.Clamp(rigidbody2D.velocity.x - extraVelocity.x, 0f - UnitType.MaxSpeed, UnitType.MaxSpeed);
							lastVelocity.y = rigidbody2D.velocity.y;
						}
						transform.position = lastFixedPosition;
						Vector2 velocity = rigidbody2D.velocity;
						velocity.y = 0f;
						rigidbody2D.velocity = velocity;
						break;
					}
					ignoredOneWayInfos.Add(component2);
				}
			}
		}
		if (IsUsingRigidbody)
		{
			Vector2 velocity2 = rigidbody2D.velocity;
			if (velocity2.y > 0f)
			{
				if (isJumpAscending && !unitController.WantToAscend)
				{
					velocity2.y += Physics2D.gravity.y * Time.fixedDeltaTime;
					rigidbody2D.velocity = velocity2;
				}
			}
			else
			{
				isJumpAscending = false;
				if (velocity2.y < -11.5f)
				{
					velocity2.y = -11.5f;
					rigidbody2D.velocity = velocity2;
				}
			}
		}
		else
		{
			isJumpAscending = false;
			rigidbody2D.velocity = Vector2.zero;
		}
		lastFixedPosition = transform.position;
	}

	private void FloatMovementUpdate()
	{
		if (electrocutionEffect != null || electrocutionEffectToDead != null)
		{
			rigidbody2D.velocity = new Vector2(0f, 0f);
		}
		else if (!(balloon == null))
		{
			floatT += Time.deltaTime;
			Vector3 position = transform.position;
			float num = 1.2f * Mathf.Sin(floatT);
			lastVelocity.x = Mathf.Clamp(lastVelocity.x + unitController.HorizontalMovement * Time.deltaTime, 0f - UnitType.MaxSpeed, UnitType.MaxSpeed);
			position.x += Time.deltaTime * lastVelocity.x;
			if (unitController.WantToCrouch)
			{
				position.y -= Time.deltaTime * 0.5f;
			}
			if (unitController.WantToJump)
			{
				position.y += Time.deltaTime * 0.5f;
			}
			position.y += num - lastFloatDeltaHeight;
			if (unitController.WantToFlip)
			{
				Flip();
				unitController.WantToFlip = false;
			}
			transform.position = position;
			lastFloatDeltaHeight = num;
			Vector2 velocity = rigidbody2D.velocity;
			if (velocity.x != 0f)
			{
				velocity.x = Mathf.Sign(velocity.x) * Mathf.Max(0f, Mathf.Abs(velocity.x) - Time.deltaTime * UnitType.PushRecoveryRate);
				extraVelocity.x = velocity.x;
			}
			if (velocity.y != 0f)
			{
				velocity.y = Mathf.Sign(velocity.y) * Mathf.Max(0f, Mathf.Abs(velocity.y) - Time.deltaTime * UnitType.PushRecoveryRate);
			}
			rigidbody2D.velocity = velocity;
		}
	}

	private void MovementUpdate()
	{
		int layerMask = UnitType.WorldLayerMask | (1 << Data.DESTRUCTABLE_COLLISION_LAYER) | (1 << Data.WORLD_ONE_WAY_TEMP_LAYER);
		float deltaTime = Time.deltaTime;
		if (pushbackState == PushbackState.PUSHED_BACK && !bodyAnimator.GetBool(Data.ANIMATOR_KICKBACK_PARAMETER) && bodyAnimator.GetFloat(Data.ANIMATOR_KICKBACKED_PARAMETER) <= 0f)
		{
			StopPushback();
		}
		for (int i = 0; i < lastOneWayInfos.Count; i++)
		{
			lastOneWayInfos[i].gameObject.layer = Data.WORLD_ONE_WAY_TEMP_LAYER;
		}
		if (hadBottomCollision && groundedState != GroundedState.IS_GROUNDED)
		{
			ChangeGroundedState(GroundedState.IS_GROUNDED);
			if (UnitType.LandingCausesShake)
			{
				LevelGameState.ShakeCamera(0.85f);
			}
			if (UnitType.HasLandAnimationParameter)
			{
				bodyAnimator.SetBool(Data.ANIMATOR_LAND_PARAMETER, true);
			}
			if (UnitType.HasFallAnimationParameter)
			{
				bodyAnimator.ResetTrigger(Data.ANIMATOR_FALL_PARAMETER);
			}
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			Vector2 circlePosition = GetCirclePosition();
			float circleRadius = GetCircleRadius();
			float num4 = circleRadius * 1.82f;
			if (Physics2D.OverlapCircleNonAlloc(circlePosition, circleRadius, physicsCheckHits, layerMask) > 0)
			{
				for (num3 += 0.1f; num3 < num4 && Physics2D.OverlapCircleNonAlloc(new Vector2(circlePosition.x, circlePosition.y + num3), circleRadius, physicsCheckHits, layerMask) > 0; num3 += 0.1f)
				{
				}
				num2 = num3;
			}
			else
			{
				num3 -= 0.1f;
				while (0f - num3 < num4 && Physics2D.OverlapCircleNonAlloc(new Vector2(circlePosition.x, circlePosition.y + num3), circleRadius, physicsCheckHits, layerMask) == 0)
				{
					num3 -= 0.1f;
				}
				num = num3;
			}
			float num5 = num;
			float num6 = num2;
			float num7 = (num6 + num5) / 2f;
			for (float num8 = num6 - num5; num8 > 0.0001f; num8 /= 2f)
			{
				if (Physics2D.OverlapCircleNonAlloc(new Vector2(circlePosition.x, circlePosition.y + num7), circleRadius, physicsCheckHits, layerMask) > 0)
				{
					num5 = num7;
				}
				else
				{
					num6 = num7;
				}
				num7 = (num6 + num5) / 2f;
			}
			transform.Translate(0f, num6, 0f);
			if (UnitType.LandSoundType != null)
			{
				UnitType.LandSoundType.PlayStationary3DSoundClip(BottomPosition);
			}
		}
		if (CanCrouch)
		{
			if (isCrouching != (UnitController.WantToCrouch && CanCrouchNow() && !UnitController.WantToJump))
			{
				isCrouching = !isCrouching;
				bodyAnimator.SetBool(Data.ANIMATOR_CROUCH_PARAMETER, isCrouching);
				if (isCrouching && UnitType.CrouchSoundType != null)
				{
					UnitType.CrouchSoundType.PlayStationary3DSoundClip(transform.position);
				}
			}
			if (isCrouching)
			{
				if (crouching < 1f)
				{
					crouching = Mathf.Min(1f, bodyAnimator.GetFloat(Data.ANIMATOR_CROUCHING_PARAMETER));
					UpdateMainCollider();
				}
			}
			else if (!isCrouching && crouching > 0f)
			{
				crouching = Mathf.Max(0f, bodyAnimator.GetFloat(Data.ANIMATOR_CROUCHING_PARAMETER));
				UpdateMainCollider();
			}
		}
		bool flag = IsUsingRigidbody;
		if (!flag)
		{
			rigidbody2D.velocity = Vector2.zero;
		}
		else
		{
			float x = rigidbody2D.velocity.x;
			if (Math.Abs(x - (lastVelocity.x + extraVelocity.x)) > 0.001f)
			{
				float num9 = x - lastVelocity.x;
				if (extraVelocity.x < 0f)
				{
					if (num9 > extraVelocity.x)
					{
						extraVelocity.x = Mathf.Min(0f, num9);
					}
				}
				else if (extraVelocity.x > 0f && num9 < extraVelocity.x)
				{
					extraVelocity.x = Mathf.Max(0f, num9);
				}
			}
		}
		float num10 = UnitController.HorizontalMovement;
		if ((UnitController.WantToCrouch && CanCrouchNow()) || !CanMoveHorizontallyNow())
		{
			if (UnitController.WantToCrouch && ((num10 > 0f && !FacingRight) || (num10 < 0f && FacingRight)))
			{
				UnitController.WantToFlip = true;
			}
			num10 = 0f;
		}
		if (flag)
		{
			lastVelocity = rigidbody2D.velocity - extraVelocity;
		}
		if (groundedState == GroundedState.AIRBORN)
		{
			num10 *= UnitType.AirControl;
		}
		if (Mathf.Abs(num10) > 0.001f != isRunning)
		{
			isRunning = !isRunning;
			if (!isRunning && UnitType.StopRunningSoundType != null && groundedState == GroundedState.IS_GROUNDED)
			{
				UnitType.StopRunningSoundType.PlayStationary3DSoundClip(BottomPosition);
			}
			if (UnitType.HasRunAnimationParameter)
			{
				bodyAnimator.SetBool(Data.ANIMATOR_RUN_PARAMETER, isRunning);
			}
		}
		if (UnitType.AnimatorDictatesMovement)
		{
			num10 *= Mathf.Min(1f, bodyAnimator.GetFloat(Data.ANIMATOR_MOVE_PARAMETER));
		}
		if (num10 != 0f)
		{
			float num11 = num10 * UnitType.MoveVelocity * deltaTime;
			if (lastVelocity.x * num10 < 0f && groundedState != GroundedState.AIRBORN)
			{
				lastVelocity.x = 0f;
				lastVelocity.y = 0f;
			}
			lastVelocity.x += num11;
			float num12 = ((!IsChangedInSpeedByHit()) ? 1f : UnitType.HitSpeedFactor) * UnitType.MaxSpeed;
			if (Mathf.Abs(lastVelocity.x) > num12)
			{
				lastVelocity.x = Mathf.Sign(lastVelocity.x) * num12;
			}
		}
		else if (groundedState != GroundedState.AIRBORN)
		{
			float num13 = UnitType.MoveVelocity * deltaTime;
			if (Mathf.Abs(lastVelocity.x) > num13)
			{
				lastVelocity.x -= Mathf.Sign(lastVelocity.x) * num13;
			}
			else
			{
				lastVelocity.x = 0f;
			}
		}
		if (groundedState == GroundedState.IS_GROUNDED)
		{
			float x2 = lastVelocity.x;
			float num14 = ((!UnitType.HasHordeBehaviour) ? 1f : HordeRestrictionsFactor(x2)) * deltaTime * ((!hadBottomCollision) ? x2 : (lastVelocity.x + extraVelocity.x - (transform.position.x - lastPosition.x) / deltaTime));
			float num15 = num14 + deltaTime * extraVelocity.x;
			Vector2 circlePosition2 = GetCirclePosition();
			float circleRadius2 = GetCircleRadius();
			if (Mathf.Abs(num15) > 0.0001f || Physics2D.OverlapCircleNonAlloc(new Vector2(circlePosition2.x, circlePosition2.y - 0.0005f), circleRadius2, physicsCheckHits, layerMask) == 0)
			{
				float num16 = Mathf.Max(0.0001f, Mathf.Abs(num15 * Data.CHARACTER_MAX_SLOPE));
				num14 = Mathf.Max(0.0001f, Mathf.Abs(num14 * Data.CHARACTER_MAX_SLOPE));
				float num17 = Mathf.Max(0f - num16, Mathf.Min(num16, lastVelocity.y * deltaTime) - 2f * Mathf.Max(num14, 0.1f * Time.deltaTime));
				float num18 = lastVelocity.y * deltaTime;
				bool flag2 = false;
				Vector2 vector = new Vector2(circlePosition2.x + num15, circlePosition2.y + num17);
				int num19 = Physics2D.OverlapCircleNonAlloc(vector, circleRadius2, Master.colliderHits, (1 << Data.WORLD_ONE_WAY_TEMP_LAYER) | (1 << Data.WORLD_ONE_WAY_LAYER));
				int num20 = 0;
				if ((circlePosition2 - vector).sqrMagnitude > 4f * circleRadius2 * circleRadius2)
				{
					num20 = Physics2D.LinecastNonAlloc(circlePosition2, vector, Master.raycastHits, (1 << Data.WORLD_ONE_WAY_TEMP_LAYER) | (1 << Data.WORLD_ONE_WAY_LAYER));
				}
				for (int num21 = lastOneWayInfos.Count - 1; num21 >= 0; num21--)
				{
					OneWayInfo oneWayInfo = lastOneWayInfos[num21];
					EdgeCollider2D edgeCollider = oneWayInfo.EdgeCollider;
					bool flag3 = false;
					for (int j = 0; j < num19 + num20; j++)
					{
						Collider2D collider2D = ((j >= num19) ? Master.raycastHits[j - num19].collider : Master.colliderHits[j]);
						if (edgeCollider == collider2D)
						{
							flag3 = true;
							break;
						}
					}
					if (!flag3)
					{
						edgeCollider.gameObject.layer = oneWayInfo.StartLayer;
						lastOneWayInfos.RemoveAt(num21);
					}
				}
				Vector2 vector2 = BottomPosition;
				for (int k = 0; k < num19 + num20; k++)
				{
					EdgeCollider2D edgeCollider2D = ((k >= num19) ? Master.raycastHits[k - num19].collider : Master.colliderHits[k]) as EdgeCollider2D;
					OneWayInfo component = edgeCollider2D.GetComponent<OneWayInfo>();
					if (!lastOneWayInfos.Contains(component) && component.UseThisOneWayCollider(vector2))
					{
						lastOneWayInfos.Add(component);
					}
				}
				if (Physics2D.OverlapCircleNonAlloc(new Vector2(circlePosition2.x + num15, circlePosition2.y + num16), circleRadius2, physicsCheckHits, layerMask) > 0)
				{
					float num22 = circleRadius2 * 1.82f;
					RaycastHit2D raycastHit2D = Physics2D.Raycast(new Vector2(vector2.x, vector2.y + num22), new Vector2(Mathf.Sign(num15), 0f), 0.5f + circleRadius2, layerMask);
					if (!raycastHit2D || Vector2.Angle(Vector2.up, raycastHit2D.normal) <= 52.1f)
					{
						num16 = num22;
					}
					else
					{
						flag2 = true;
					}
				}
				if (!flag2)
				{
					int num23 = Mathf.CeilToInt((num16 - num17) / circleRadius2);
					bool flag4 = false;
					for (int l = 0; l < num23; l++)
					{
						float num24 = (float)l / (float)num23;
						float num25 = (1f - num24) * num17 + num24 * num16;
						flag4 = Physics2D.OverlapCircleNonAlloc(new Vector2(circlePosition2.x + num15, circlePosition2.y + num25), circleRadius2, physicsCheckHits, layerMask) > 0;
						if (flag4)
						{
							num17 = num25;
							break;
						}
					}
					if (flag4)
					{
						float num26 = num17;
						float num27 = num16;
						num18 = (num27 + num26) / 2f;
						for (float num28 = num27 - num26; num28 > 0.0001f; num28 /= 2f)
						{
							Vector2 vector3 = new Vector2(num15, num18).normalized * Mathf.Abs(num15);
							if (Physics2D.OverlapCircleNonAlloc(circlePosition2 + vector3, circleRadius2, physicsCheckHits, layerMask) > 0)
							{
								num26 = num18;
							}
							else
							{
								num27 = num18;
							}
							num18 = (num27 + num26) / 2f;
						}
						num18 = num27;
					}
					else
					{
						num18 = num17;
						ChangeGroundedState(GroundedState.AIRBORN);
						flag = true;
						if (UnitType.HasLandAnimationParameter)
						{
							bodyAnimator.SetBool(Data.ANIMATOR_LAND_PARAMETER, false);
						}
						if (UnitType.HasFallAnimationParameter)
						{
							Vector2 origin = vector2;
							origin.y += 0.1f;
							RaycastHit2D raycastHit2D2 = Physics2D.Raycast(origin, new Vector2(0f, -1f), 0.6f, layerMask);
							if (!raycastHit2D2 || raycastHit2D2.normal.y < Data.CHARACTER_MIN_NORMAL_Y)
							{
								bodyAnimator.SetTrigger(Data.ANIMATOR_FALL_PARAMETER);
							}
						}
					}
					Vector2 vector4 = new Vector2(num15, num18).normalized * Mathf.Abs(num15);
					Vector2 vector5 = new Vector2(originalMainColliderSize.x * transform.localScale.x / 2.15f, originalMainColliderSize.y * transform.localScale.y / 2f);
					Vector2 vector6 = new Vector2(transform.position.x + originalMainColliderCenter.x * transform.localScale.x + vector4.x, transform.position.y + originalMainColliderCenter.y * transform.localScale.y + vector4.y);
					if (Physics2D.OverlapAreaNonAlloc(vector6 - vector5, vector6 + vector5, physicsCheckHits, UnitType.WorldLayerMask | (1 << Data.DESTRUCTABLE_COLLISION_LAYER)) == 0)
					{
						transform.Translate(vector4.x, vector4.y, 0f);
						lastVelocity = new Vector2(x2, vector4.y / deltaTime);
					}
					else
					{
						lastVelocity = Vector2.zero;
					}
				}
				else
				{
					lastVelocity = Vector2.zero;
				}
			}
			else if (lastVelocity.x == 0f)
			{
				lastVelocity.y = 0f;
			}
		}
		if (flag)
		{
			rigidbody2D.velocity = lastVelocity + extraVelocity;
		}
		if (extraVelocity.x != 0f && (!flag || IsAlive) && (UnitType.CanRecoverDuringKickback || pushbackState != PushbackState.PUSHED_BACK))
		{
			float num29 = deltaTime * UnitType.PushRecoveryRate;
			if (!IsAlive && !UnitType.CanRecoverDuringKickback)
			{
				num29 *= 1.7f;
			}
			bool flag5 = flag && IsAlive;
			if (extraVelocity.x > num29)
			{
				if (flag5)
				{
					lastVelocity.x += num29;
				}
				extraVelocity.x -= num29;
			}
			else if (extraVelocity.x < 0f - num29)
			{
				if (flag5)
				{
					lastVelocity.x -= num29;
				}
				extraVelocity.x += num29;
			}
			else
			{
				if (flag5)
				{
					lastVelocity.x += extraVelocity.x;
				}
				extraVelocity.x = 0f;
			}
		}
		if (((((num10 > 0f && !FacingRight) || (num10 < 0f && FacingRight)) && (UnitType.AllowInstantAirFlip || (groundedState == GroundedState.IS_GROUNDED && !hadBottomCollision) || (FacingRight && lastVelocity.x < (0f - UnitType.MoveVelocity) * Time.deltaTime) || (!FacingRight && lastVelocity.x > UnitType.MoveVelocity * Time.deltaTime))) || (num10 == 0f && UnitController.WantToFlip)) && CanFlipNow())
		{
			Flip();
			UnitController.WantToFlip = false;
		}
		hadBottomCollision = false;
		if (CanJump)
		{
			if ((UnitController.WantToJump || UnitController.WantToJumpAttack) && CanJumpNow())
			{
				float jumpVelocity;
				if (UnitController.WantToJumpAttack)
				{
					bodyAnimator.SetTrigger(Data.ANIMATOR_JUMP_ATTACK_PARAMETER);
					jumpVelocity = activeWeapon.WeaponType.JumpType.JumpVelocity;
					UnitType changeUnitType = activeWeapon.WeaponType.AIInformation.ChangeUnitType;
					if (changeUnitType != null)
					{
						if (landUnitType == null)
						{
							landUnitType = UnitType;
						}
						ChangeUnitType(changeUnitType);
					}
					UnitController.WantToJumpAttack = false;
					UnitController.WantToJump = false;
					activeWeapon.OnStartNewAttackCycle();
					ChangeAttackingState(AttackingState.ATTACKING);
				}
				else
				{
					bodyAnimator.SetTrigger(Data.ANIMATOR_JUMP_PARAMETER);
					jumpVelocity = UnitType.JumpVelocity;
					UnitController.WantToJump = false;
				}
				antiStuckCanJump = false;
				lastJump = Time.timeSinceLevelLoad;
				isJumpAscending = true;
				if (UnitType.HasLandAnimationParameter)
				{
					bodyAnimator.SetBool(Data.ANIMATOR_LAND_PARAMETER, false);
				}
				float y = ((!IsChangedInSpeedByHit()) ? 1f : 0.6f) * unitController.JumpLaunchVelocityFactor * jumpVelocity;
				if (!IsUsingRigidbody)
				{
					lastVelocity.y = y;
					rigidbody2D.velocity = lastVelocity + extraVelocity;
				}
				else
				{
					Vector2 velocity = rigidbody2D.velocity;
					velocity.y = y;
					rigidbody2D.velocity = velocity;
				}
				if (UnitType.JumpSoundType != null)
				{
					UnitType.JumpSoundType.PlayStationary3DSoundClip(BottomPosition);
				}
				ChangeGroundedState(GroundedState.AIRBORN);
			}
			if (groundedState == GroundedState.AIRBORN && Time.timeSinceLevelLoad - airBornPositionTime >= 0.1f)
			{
				if (Mathf.Abs(airBornPosition.y - transform.position.y) < 0.1f)
				{
					if (++sameAirPosition == 30)
					{
						antiStuckCanJump = true;
					}
				}
				else
				{
					airBornPosition = transform.position;
					sameAirPosition = 0;
				}
				airBornPositionTime = Time.timeSinceLevelLoad;
			}
		}
		if (groundedState != GroundedState.AIRBORN && extraVelocity.x == 0f && extraVelocity.y == 0f && LastPushSource != null)
		{
			LastPushSource = null;
		}
		for (int m = 0; m < lastOneWayInfos.Count; m++)
		{
			OneWayInfo oneWayInfo2 = lastOneWayInfos[m];
			oneWayInfo2.gameObject.layer = oneWayInfo2.StartLayer;
		}
	}

	private void UpdateMovingPlatforms()
	{
		for (int i = 0; i < lastOneWayInfos.Count; i++)
		{
			MovingPlatform component = lastOneWayInfos[i].GetComponent<MovingPlatform>();
			if (component != null)
			{
				Vector3 lastMovement = component.GetLastMovement();
				if (lastMovement.y != 0f || lastMovement.x != 0f)
				{
					transform.Translate(lastMovement);
				}
			}
		}
	}

	private void ChangeGroundedState(GroundedState newGroundedState)
	{
		switch (newGroundedState)
		{
		case GroundedState.AIRBORN:
		{
			airBornPosition = transform.position;
			airBornPositionTime = Time.timeSinceLevelLoad;
			sameAirPosition = 0;
			for (int i = 0; i < lastOneWayInfos.Count; i++)
			{
				OneWayInfo oneWayInfo = lastOneWayInfos[i];
				oneWayInfo.gameObject.layer = oneWayInfo.StartLayer;
			}
			lastOneWayInfos.Clear();
			rigidbody2D.gravityScale = UnitType.FallSpeedFactor;
			notReachedPeak = true;
			ignoredOneWayInfos.Clear();
			break;
		}
		case GroundedState.IS_GROUNDED:
			if (landUnitType != null)
			{
				UnitType = landUnitType;
				lastVelocity.x = 0f;
				landUnitType = null;
			}
			rigidbody2D.gravityScale = 0f;
			notReachedPeak = false;
			break;
		}
		lastGroundedStateSwitch = Time.frameCount;
		lastGroundedStateSwitchTime = Time.timeSinceLevelLoad;
		groundedState = newGroundedState;
	}

	private void OnCollisionStay2D(Collision2D collision)
	{
		if (collision.gameObject.layer == Data.WORLD_LAYER)
		{
			collision.collider.enabled = false;
			collision.collider.enabled = true;
		}
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		int layer = collision.gameObject.layer;
		if (layer == Data.WORLD_LAYER || layer == Data.PLAYER_BLOCK_LAYER || layer == Data.DESTRUCTABLE_COLLISION_LAYER)
		{
			int num = collision.contacts.Length;
			if (layer == Data.DESTRUCTABLE_COLLISION_LAYER)
			{
				Destructable component = collision.gameObject.GetComponent<Destructable>();
				if (component != null)
				{
					bool destroyOnUnitCollision = component.DestroyOnUnitCollision;
					component.OnUnitCollision(this);
					if (destroyOnUnitCollision)
					{
						return;
					}
				}
			}
			if (IsUsingRigidbody && num == 2 && collision.contacts[0].otherCollider == mainCollider && collision.contacts[0].otherCollider == mainCollider)
			{
				Vector2 vector = transform.InverseTransformPoint(collision.contacts[0].point);
				Vector2 vector2 = transform.InverseTransformPoint(collision.contacts[1].point);
				Vector2 center = mainCollider.offset;
				Vector2 vector3 = mainCollider.size / 2f;
				float num2 = center.y - vector3.y;
				if (vector.y <= num2 && vector2.y <= num2 && rigidbody2D.velocity.sqrMagnitude < 0.01f)
				{
					if (collision.relativeVelocity.y < 0f)
					{
						Vector2 velocity = rigidbody2D.velocity;
						velocity.y = collision.relativeVelocity.y;
						rigidbody2D.velocity = velocity;
					}
					Vector2 vector4 = new Vector2(center.x + ((!(vector.x < center.x)) ? (-1.001f) : 1.001f) * Mathf.Abs(vector.x - vector2.x), center.y);
					transform.Translate(transform.TransformPoint(vector4) - transform.TransformPoint(center));
				}
			}
			if (!IsUsingRigidbody)
			{
				if (!hadBottomCollision)
				{
					rigidbody2D.velocity = Vector2.zero;
				}
			}
			else
			{
				if (IsUsingRigidbody && !(Time.timeSinceLevelLoad - lastJump > 0.1f))
				{
					return;
				}
				for (int i = 0; i < num; i++)
				{
					ContactPoint2D contactPoint2D = collision.contacts[i];
					if (!(contactPoint2D.otherCollider is CircleCollider2D) || !(contactPoint2D.normal.y >= Data.CHARACTER_MIN_NORMAL_Y))
					{
						continue;
					}
					if (IsPlummitingToDeath)
					{
						OnPlummitedToDeath();
						break;
					}
					hadBottomCollision = true;
					if (IsUsingRigidbody && UnitType != null)
					{
						lastVelocity.x = Mathf.Clamp(collision.relativeVelocity.x - extraVelocity.x, 0f - UnitType.MaxSpeed, UnitType.MaxSpeed);
						lastVelocity.y = 0f - Mathf.Abs(collision.relativeVelocity.y);
					}
					break;
				}
			}
		}
		else if (!IsUsingRigidbody)
		{
			rigidbody2D.velocity = Vector2.zero;
		}
	}

	private void OnTriggerEnter2D(Collider2D collider)
	{
		if (collider == null)
		{
			return;
		}
		int layer = collider.gameObject.layer;
		if (layer == Data.UNIT_TRIGGER_LAYER)
		{
			UnitMessage component = collider.GetComponent<UnitMessage>();
			if (component != null)
			{
				LevelMessage("Enter" + component.message);
			}
		}
		else if ((layer & Data.DESTRUCTABLES_LAYERMASK) != 0)
		{
			Destructable component2 = collider.GetComponent<Destructable>();
			if (component2 != null)
			{
				component2.OnUnitTrigger(this);
			}
		}
	}

	private void OnTriggerExit2D(Collider2D collider)
	{
		if (collider.gameObject.layer == Data.UNIT_TRIGGER_LAYER)
		{
			UnitMessage component = collider.GetComponent<UnitMessage>();
			if (component != null)
			{
				LevelMessage("Exit" + component.message);
			}
		}
	}

	public void EnableColliders(bool enabled)
	{
		bottomCollider.enabled = enabled;
		mainCollider.enabled = enabled;
		if (enabled)
		{
			if (groundedState == GroundedState.AIRBORN)
			{
				rigidbody2D.gravityScale = 0f;
			}
			else
			{
				rigidbody2D.gravityScale = UnitType.FallSpeedFactor;
			}
		}
		else
		{
			rigidbody2D.gravityScale = 0f;
		}
	}

	private void UpdateMainCollider()
	{
		if (CanCrouch)
		{
			float num = UnitType.HeightWhileCrouched / transform.localScale.y - bottomCollider.radius;
			float y = originalMainColliderSize.y;
			float num2 = crouching * num + (1f - crouching) * y;
			mainCollider.offset = new Vector2(originalMainColliderCenter.x, originalMainColliderCenter.y - (originalMainColliderSize.y - num2) / 2f);
			mainCollider.size = new Vector2(originalMainColliderSize.x, num2);
		}
	}

	private void PlayFootstepSound()
	{
		if (lastFootstepSound != Time.frameCount)
		{
			lastFootstepSound = Time.frameCount;
			if (UnitType.FootstepSoundType != null)
			{
				UnitType.FootstepSoundType.PlayStationary3DSoundClip(BottomPosition, footstepVariationCycle);
				footstepVariationCycle++;
			}
		}
	}

	public void Flip()
	{
		FacingRight = !FacingRight;
		if (UnitSwapSprite != null)
		{
			UnitSwapSprite.DoSwap(FacingRight);
		}
		Vector3 localScale = transform.localScale;
		localScale.x *= -1f;
		transform.localScale = localScale;
		if (groundedState == GroundedState.IS_GROUNDED)
		{
			lastVelocity.y *= -1f;
		}
	}

	public bool IsCharging()
	{
		return bodyAnimator.GetFloat(Data.ANIMATOR_CHARGING_PARAMETER) > 0f;
	}

	public void Charge(bool enabled)
	{
		bodyAnimator.SetBool(Data.ANIMATOR_CHARGE_PARAMETER, enabled);
		if (pushbackState != PushbackState.IDLE)
		{
			ChangePushbackState(PushbackState.IDLE);
		}
	}

	private void UnitSecondsBehaviourUpdate()
	{
		UnitSecondBehaviour unitSecondBehaviour = UnitType.UnitSecondBehaviour;
		if (unitSecondBehaviour == null || secondBehaviourActivated || !IsAlive || !unitSecondBehaviour.CanStart(HitPoints / UnitType.StartHitPoints))
		{
			return;
		}
		secondBehaviourActivated = true;
		bodyAnimator.SetInteger(Data.ANIMATOR_STAGE_PARAMETER, 2);
		if (unitSecondBehaviour.LoseTheHead)
		{
			float num = mainCollider.size.y - 0.35f;
			mainCollider.offset = new Vector2(originalMainColliderCenter.x, originalMainColliderCenter.y - (originalMainColliderSize.y - num) / 2f);
			mainCollider.size = new Vector2(originalMainColliderSize.x, num);
			HeadShotEffect();
		}
		UnitType nextUnitType = unitSecondBehaviour.NextUnitType;
		if (nextUnitType != null)
		{
			StopAttack();
			UnitType = nextUnitType;
			if (UnitType.StandardWeapons != null)
			{
				InitWeapons(false);
			}
			if (unitSecondBehaviour.LoseTheHead)
			{
				DoWeaponEffect();
			}
		}
		if (UnitController != null && unitSecondBehaviour.ResetPathing)
		{
			UnitController.ResetPathing();
		}
	}

	public Vector2 GetRandomPositionPrediction(float timeAhead, out float certainty)
	{
		if (timeAhead <= 0f)
		{
			certainty = 1f;
			return BottomPosition;
		}
		UpdatePredictions();
		float num = Mathf.Clamp((timeAhead + (Time.timeSinceLevelLoad - lastPredictionTime)) / 0.333f, 0f, lastPredictions.Length - 1);
		int num2 = Mathf.FloorToInt(num);
		if (num == (float)num2)
		{
			certainty = lastPredictionCertainties[num2];
			return lastPredictions[lastPredictions.Length - 1];
		}
		float num3 = num - (float)num2;
		certainty = num3 * lastPredictionCertainties[num2] + (1f - num3) * lastPredictionCertainties[num2 + 1];
		return num3 * lastPredictions[num2] + (1f - num3) * lastPredictions[num2 + 1];
	}

	private void UpdatePredictions()
	{
		if (lastPredictions == null)
		{
			lastPredictions = new Vector2[10];
			lastPredictionCertainties = new float[10];
		}
		if (Time.timeSinceLevelLoad - lastPredictionTime >= 0.25f)
		{
			PathManager.PredictRandomUnitPosition(this, lastPredictions, lastPredictionCertainties, 0.333f);
			lastPredictionTime = Time.timeSinceLevelLoad;
		}
	}

	private void InitHordeBehaviour()
	{
		if (UnitType.HasHordeBehaviour)
		{
			nearbyAllies = new List<Unit>();
			FindNearbyAllies();
		}
		else
		{
			nearbyAllies = new List<Unit>(0);
		}
	}

	private void AddNearbyAlly(Unit unit)
	{
		if (unit.inited && unit.UnitType.HasHordeBehaviour && UnitType.HasHordeBehaviour && unit.UnitType.MaxSpeed >= UnitType.MaxSpeed && !nearbyAllies.Contains(unit))
		{
			nearbyAllies.Add(unit);
		}
	}

	private void RemoveNearbyAlly(Unit unit, bool notifyAlly)
	{
		nearbyAllies.Remove(unit);
		if (notifyAlly)
		{
			unit.RemoveNearbyAlly(this, false);
		}
	}

	public void SetFriendsGroup(List<Unit> friendsGroup)
	{
		friends = friendsGroup;
	}

	public List<Unit> GetFriendsGroup()
	{
		return friends;
	}

	private void FindNearbyAllies()
	{
		nearbyAllies.Clear();
		Vector2 vector = (lastHordeCheckPosition = transform.position);
		int num = Physics2D.OverlapAreaNonAlloc(vector - nearbyHordeCheck / 2f, vector + nearbyHordeCheck / 2f, Master.colliderHits);
		for (int i = 0; i < num; i++)
		{
			Collider2D collider2D = Master.colliderHits[i];
			if (collider2D.gameObject.layer == base.gameObject.layer)
			{
				Unit component = collider2D.GetComponent<Unit>();
				if (component != null && component != this)
				{
					AddNearbyAlly(component);
					component.AddNearbyAlly(this);
				}
			}
		}
	}

	private float HordeRestrictionsFactor(float xMove)
	{
		float x = transform.position.x;
		float y = transform.position.y;
		float num = Mathf.Abs(x - lastHordeCheckPosition.x);
		Vector2 vector = nearbyHordeCheck;
		if (!(num > vector.x - 0.1f))
		{
			float num2 = Mathf.Abs(y - lastHordeCheckPosition.y);
			Vector2 vector2 = nearbyHordeCheck;
			if (!(num2 > (vector2.y - 0.25f) / 2f))
			{
				goto IL_008c;
			}
		}
		FindNearbyAllies();
		goto IL_008c;
		IL_008c:
		float num3 = 1f;
		for (int i = 0; i < nearbyAllies.Count; i++)
		{
			Unit unit = nearbyAllies[i];
			if (unit != null && unit.IsAlive && !unit.IsParalysed() && pushbackState != PushbackState.PUSHED_BACK && unit.IsAlerted)
			{
				float num4 = unit.transform.position.x - x;
				float num5 = Mathf.Abs(num4);
				if (num5 < 0.5f && unit.Velocity.x * xMove >= 0f && num4 * xMove > 0f && Mathf.Abs(unit.transform.position.y - y) <= 0.25f)
				{
					num3 = Mathf.Min(Mathf.Max(0f, num5 - 0.2f) / 0.5f, num3);
				}
			}
		}
		return num3;
	}

	public void SaveToUnitSave(UnitSave unitSave)
	{
		unitSave.hitPoints = Mathf.Max(hitPointsValue, unitSave.hitPoints);
		if (unitSave.standardInventoryWeaponSaves == null)
		{
			int count = inventoryWeapons.Count;
			unitSave.standardInventoryWeaponSaves = new InventoryWeaponSave[count];
			for (int i = 0; i < count; i++)
			{
				unitSave.standardInventoryWeaponSaves[i] = new InventoryWeaponSave();
			}
		}
		if (unitSave.throwableInventoryWeaponSaves == null)
		{
			int count2 = inventoryThrowableWeapons.Count;
			unitSave.throwableInventoryWeaponSaves = new InventoryWeaponSave[count2];
			for (int j = 0; j < count2; j++)
			{
				unitSave.throwableInventoryWeaponSaves[j] = new InventoryWeaponSave();
			}
		}
		for (int k = 0; k < inventoryWeapons.Count; k++)
		{
			inventoryWeapons[k].SaveToInventoryWeaponSave(unitSave.standardInventoryWeaponSaves[k]);
		}
		for (int l = 0; l < inventoryThrowableWeapons.Count; l++)
		{
			inventoryThrowableWeapons[l].SaveToInventoryWeaponSave(unitSave.throwableInventoryWeaponSaves[l]);
		}
		InventoryWeapon inventoryWeapon = ((changingToWeapon == null) ? activeWeapon.InventoryWeapon : changingToWeapon);
		int b = inventoryWeapons.FindIndex((InventoryWeapon iw) => iw == inventoryWeapon);
		unitSave.activeWeaponIndex = Mathf.Max(0, b);
	}

	public void LoadFromUnitSave(UnitSave unitSave)
	{
		ChangeHitpoints(Mathf.Max(1f, unitSave.hitPoints), true);
		for (int i = 0; i < inventoryWeapons.Count; i++)
		{
			InventoryWeapon inventoryWeapon = inventoryWeapons[i];
			inventoryWeapon.LoadFromInventoryWeaponSave(unitSave.standardInventoryWeaponSaves[i]);
		}
		for (int j = 0; j < inventoryThrowableWeapons.Count; j++)
		{
			InventoryWeapon inventoryWeapon2 = inventoryThrowableWeapons[j];
			inventoryWeapon2.LoadFromInventoryWeaponSave(unitSave.throwableInventoryWeaponSaves[j]);
		}
		if (0 <= unitSave.activeWeaponIndex && unitSave.activeWeaponIndex < inventoryWeapons.Count)
		{
			ChangeWeaponInstantly(inventoryWeapons[unitSave.activeWeaponIndex], true);
		}
		if (activeThrowableWeapon != null && EventChangedThrowableWeapon != null)
		{
			EventChangedThrowableWeapon(this, activeThrowableWeapon.InventoryWeapon);
		}
	}
}
