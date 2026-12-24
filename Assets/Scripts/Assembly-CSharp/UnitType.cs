using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class UnitType
{
	private Queue<float> recentTimesOfDeath = new Queue<float>(8);

	private List<Unit> aliveUnits = new List<Unit>(8);

	public string PrefabPath;

	private Object prefabObject;

	private float pushedFactor;

	private float hitSpeedFactor;

	private bool hasInfiniteAmmo;

	private WeaponType defaultWeaponType;

	private bool invulnerable;

	private int lastPreload = -1;

	public string Name { get; set; }

	public UnitAllianceType UnitAllianceType { get; set; }

	public int WorldLayerMask
	{
		get
		{
			return UnitAllianceType.WorldLayerMask;
		}
	}

	public int DestructableLayerMask
	{
		get
		{
			return UnitAllianceType.DestructableLayerMask;
		}
	}

	public int AllyLayerMask
	{
		get
		{
			return UnitAllianceType.AllyLayerMask;
		}
	}

	public int EnemyLayerMask
	{
		get
		{
			return UnitAllianceType.EnemyLayerMask;
		}
	}

	public int HittableLayerMask
	{
		get
		{
			return UnitAllianceType.HittableLayerMask;
		}
	}

	public int DamageableLayerMask
	{
		get
		{
			return UnitAllianceType.DamageableLayerMask;
		}
	}

	public int ProjectileLayer
	{
		get
		{
			return UnitAllianceType.ProjectileLayer;
		}
	}

	public bool IsZombie
	{
		get
		{
			return UnitAllianceType.IsZombie;
		}
	}

	public bool IsGangster
	{
		get
		{
			return UnitAllianceType.IsGangster;
		}
	}

	public bool IsArmy
	{
		get
		{
			return UnitAllianceType.IsArmy;
		}
	}

	public UnitAISpawnType UnitAISpawnType { get; set; }

	public AIPersonalityType AIPersonalityType { get; set; }

	public Data.UnitControllerTypeId DefaultUnitControllerTypeId { get; set; }

	public UnitController DefaultUnitController
	{
		get
		{
			return Data.UnitControllerTypeId2Object(DefaultUnitControllerTypeId);
		}
	}

	public bool CanActivatePickups { get; set; }

	public int AnimationVariations { get; set; }

	public bool RequiresAlert
	{
		get
		{
			return AlertRange >= 0f;
		}
	}

	public float AlertRange { get; set; }

	public bool IsCrawler { get; set; }

	public bool IsRat { get; set; }

	public bool IsFloater { get; set; }

	public bool IsGutsy { get; set; }

	public bool IsMale { get; set; }

	public bool IsAnnoying { get; set; }

	public bool BelongsInKitchen { get; set; }

	public bool HasBaseBallBat { get; set; }

	public Object PrefabObject
	{
		get
		{
			if (prefabObject == null)
			{
				prefabObject = Resources.Load(PrefabPath);
			}
			return prefabObject;
		}
	}

	public float VisibleWidth { get; set; }

	public float VisibleHeight { get; set; }

	public UnitSwapSpritesType UnitSwapSpritesType { get; set; }

	public bool CanBeHeadshot { get; set; }

	public string HeadNameInPrefab { get; set; }

	public string HatNameInPrefab { get; set; }

	public float MoveVelocity { get; set; }

	public float PushedFactor
	{
		get
		{
			return (!AffectedByCheats || !Cheats.Unstoppable) ? pushedFactor : 0f;
		}
		set
		{
			pushedFactor = value;
		}
	}

	public float PushRecoveryRate { get; set; }

	public bool CanRecoverDuringKickback { get; set; }

	public bool CanHaveReducedPushback
	{
		get
		{
			return MaxPushbackTime > 0f;
		}
	}

	public float MinPushbackTime { get; set; }

	public float MaxPushbackTime { get; set; }

	public float PushbackLengthReplenishRate { get; set; }

	public bool CanMoveWhileAttacking { get; set; }

	public bool HasAttackAnimationParameter
	{
		get
		{
			return !AlwaysAttacksWhileMoving;
		}
	}

	public bool HasAttackingAnimationParameter { get; set; }

	public bool AlwaysAttackWhenAnimatorSaysSo { get; set; }

	public bool AlwaysAttacksWhileMoving { get; set; }

	public bool HasRunAnimationParameter { get; set; }

	public float HitSpeedFactor
	{
		get
		{
			return (!AffectedByCheats || !Cheats.Unstoppable) ? hitSpeedFactor : 1f;
		}
		set
		{
			hitSpeedFactor = value;
		}
	}

	public float HitDuration { get; set; }

	public bool HitIsFloatParamater { get; set; }

	public bool HasBalloon
	{
		get
		{
			return IsFloater;
		}
	}

	public float AirControl { get; set; }

	public bool AllowInstantAirFlip { get; set; }

	public float FallSpeedFactor { get; set; }

	public float MaxSpeed { get; set; }

	public UnitJumpType UnitJumpType { get; set; }

	public bool CanJump
	{
		get
		{
			return UnitJumpType != null;
		}
	}

	public float JumpVelocity
	{
		get
		{
			if (UnitJumpType == null)
			{
				return 0f;
			}
			return UnitJumpType.JumpVelocity;
		}
	}

	public float JumpHeight
	{
		get
		{
			if (UnitJumpType == null)
			{
				return 0f;
			}
			return UnitJumpType.JumpHeight;
		}
	}

	public float JumpTime
	{
		get
		{
			if (UnitJumpType == null)
			{
				return 0f;
			}
			return UnitJumpType.JumpTime;
		}
	}

	public SoundType JumpSoundType
	{
		get
		{
			return UnitJumpType.JumpSoundType;
		}
	}

	public SoundType LandSoundType
	{
		get
		{
			if (UnitJumpType != null)
			{
				return UnitJumpType.LandSoundType;
			}
			return null;
		}
	}

	public SoundType FootstepSoundType { get; set; }

	public SoundType StopRunningSoundType { get; set; }

	public bool HasImmuneAnimationParameter { get; set; }

	public bool HasFallAnimationParameter { get; set; }

	public bool HasLandAnimationParameter { get; set; }

	public bool HasArmsAnimationLayer { get; set; }

	public bool AnimatorDictatesMovement { get; set; }

	public UnitCrouchType UnitCrouchType { get; set; }

	public bool CanCrouch
	{
		get
		{
			return UnitCrouchType != null;
		}
	}

	public float HeightWhileCrouched
	{
		get
		{
			return UnitCrouchType.HeightWhileCrouched;
		}
	}

	public SoundType CrouchSoundType
	{
		get
		{
			return UnitCrouchType.SoundType;
		}
	}

	public float StartHitPoints { get; set; }

	public float DamageReductionTime { get; set; }

	public float SelfDamagePerSecond { get; set; }

	public float ExplosiveDamageFactor { get; set; }

	public UnitQuoteType[] UnitAlertQuoteTypes { get; set; }

	public UnitQuoteType[] UnitKillQuoteTypes { get; set; }

	public UnitQuoteType[] UnitDamageTakenQuoteTypes { get; set; }

	public UnitQuoteType[] UnitDeathQuoteTypes { get; set; }

	public UnitQuoteType[] UnitCannoliQuoteTypes { get; set; }

	public UnitQuoteType[] UnitWeaponPickupQuoteTypes { get; set; }

	public SoundType DeathSoundType { get; set; }

	public bool KeepUnitAfterDeath { get; set; }

	public SoundType SpawnSoundType { get; set; }

	public StabWeaponType KickWeaponType { get; set; }

	public bool CanKick
	{
		get
		{
			return KickWeaponType != null;
		}
	}

	public bool HasInfiniteAmmo
	{
		get
		{
			return (AffectedByCheats && Cheats.InfiniteAmmo) || hasInfiniteAmmo;
		}
		set
		{
			hasInfiniteAmmo = value;
		}
	}

	public WeaponType DefaultWeaponType
	{
		get
		{
			if (defaultWeaponType == null && StandardWeapons != null && StandardWeapons.Length > 0)
			{
				return StandardWeapons[0];
			}
			return defaultWeaponType;
		}
		set
		{
			defaultWeaponType = value;
		}
	}

	public WeaponType DefaultThrowableWeaponType { get; set; }

	public bool WeaponsStartLocked { get; set; }

	public WeaponType[] StandardWeapons { get; set; }

	public ProjectileWeaponType[] ThrowableWeapons { get; set; }

	public bool InstantWeaponSwitch { get; set; }

	public UnitBodyArmorType UnitBodyArmorType { get; set; }

	public ShieldType ShieldType { get; set; }

	public bool HasExternalColliders { get; set; }

	public bool HasShield
	{
		get
		{
			return ShieldType != null;
		}
	}

	public UnitUIType UnitUIType { get; set; }

	public string WeaponParentNameInPrefab { get; set; }

	public bool IgnoreDamageTypeDeaths { get; set; }

	public string[] DeathBodyPartNames { get; set; }

	public float DeathBodyPartScale { get; set; }

	public ExplosionEffectType DeathExplosionEffectType { get; set; }

	public bool HasHordeBehaviour { get; set; }

	public bool Invulnerable
	{
		get
		{
			return (AffectedByCheats && Cheats.Invulnerable) || invulnerable;
		}
		set
		{
			invulnerable = value;
		}
	}

	public bool InvulnerableToGas { get; set; }

	public bool InvulnerableToFire { get; set; }

	public bool InvulnerableToElectric { get; set; }

	public bool IsStunnedByElectricity { get; set; }

	public bool IgnoresOneWayColliders { get; set; }

	public UnitSecondBehaviour UnitSecondBehaviour { get; set; }

	public UnitQuoteType[] RandomUnitQuoteTypes { get; set; }

	public Vector2 RandomQuotesStartDelayLimits { private get; set; }

	public float RandomQuotesStartDelay
	{
		get
		{
			return Random.Range(RandomQuotesStartDelayLimits.x, RandomQuotesStartDelayLimits.y);
		}
	}

	public Vector2 RandomQuotesIntervalLimits { private get; set; }

	public float RandomQuotesInterval
	{
		get
		{
			return Random.Range(RandomQuotesIntervalLimits.x, RandomQuotesIntervalLimits.y);
		}
	}

	public bool LandingCausesShake { get; set; }

	public float DeadZone { get; set; }

	public bool AffectedByCheats { get; set; }

	public bool IsCommon
	{
		get
		{
			while ((float)recentTimesOfDeath.Count > 0f && recentTimesOfDeath.Peek() + 65f < Time.realtimeSinceStartup)
			{
				recentTimesOfDeath.Dequeue();
			}
			return recentTimesOfDeath.Count >= 4;
		}
	}

	public UnitType(string name, UnitAllianceType allianceType, UnitAISpawnType unitAISpawnType, AIPersonalityType aiPersonalityType, Data.UnitControllerTypeId defaultUnitControllerTypeId, bool canActivatePickups, bool isCrawler, bool isRat, bool isGutsy, bool isMale, bool belongsInKitchen, string prefabPath, float visibleWidth, float visibleHeight, UnitSwapSpritesType unitSwapSpritesType, bool canBeHeadshot, string headNameInPrefab, string hatNameInPrefab, bool hasArmsAnimationLayer, bool hasImmuneAnimationParameter, bool hasFallAnimationParameter, bool hasLandAnimationParameter, int animationVariations, bool animatorDictatesMovement, float alertRange, float maxSpeed, float hitSpeedFactor, float hitDuration, bool hitIsFloatParamater, float moveVelocity, SoundType footstepSoundType, SoundType stopRunningSoundType, float pushedFactor, float pushRecoveryRate, bool canRecoverDuringKickback, float minPushbackTime, float maxPushbackTime, float pushbackLengthReplenishRate, bool canMoveWhileAttacking, bool hasAttackingAnimationParameter, bool alwaysAttackWhenAnimatorSaysSo, bool alwaysAttacksWhileMoving, bool hasRunAnimationParameter, bool allowInstantAirFlip, float airControl, float fallspeedFactor, UnitJumpType unitJumpType, UnitCrouchType unitCrouchType, float startHitPoints, float damageReductionTime, float selfDamagePerSecond, float explosiveDamageFactor, UnitQuoteType[] unitAlertQuoteTypes, UnitQuoteType[] unitKillQuoteTypes, UnitQuoteType[] unitDamageTakenQuoteTypes, UnitQuoteType[] unitDeathQuoteTypes, UnitQuoteType[] unitCannoliQuoteTypes, UnitQuoteType[] unitWeaponPickupQuoteTypes, SoundType deathSoundType, SoundType spawnSoundType, bool hasInfiniteAmmo, StabWeaponType kickWeaponType, WeaponType defaultWeaponType, WeaponType defaultThrowableWeaponType, bool weaponsStartLocked, WeaponType[] standardWeapons, ProjectileWeaponType[] throwableWeapons, bool instantWeaponSwitch, UnitBodyArmorType unitBodyArmorType, bool hasExternalColliders, ShieldType shieldType, UnitUIType unitUIType, string weaponParentNameInPrefab, bool ignoreDamageTypeDeaths, string[] deathBodyPartNames, ExplosionEffectType deathExplosionEffectType, bool hasHordeBehaviour, bool invulnerable = false, bool invulnerableToFire = false, bool invulnerableToGas = false, bool invulnerableToElectric = false, bool isStunnedByElectricity = true, bool ignoresOneWayColliders = false, UnitQuoteType[] randomUnitQuotes = null, Vector2 randomQuotesStartDelayLimits = default(Vector2), Vector2 randomQuotesIntervalLimits = default(Vector2), float deathBodyPartScale = 1f, bool landingCausesShake = false, float deadZone = 0.8f, bool affectedByCheats = false)
	{
		Name = name;
		UnitAllianceType = allianceType;
		UnitAISpawnType = unitAISpawnType;
		AIPersonalityType = aiPersonalityType;
		DefaultUnitControllerTypeId = defaultUnitControllerTypeId;
		CanActivatePickups = canActivatePickups;
		IsCrawler = isCrawler;
		IsRat = isRat;
		IsGutsy = isGutsy;
		IsMale = isMale;
		BelongsInKitchen = belongsInKitchen;
		PrefabPath = prefabPath;
		VisibleWidth = visibleWidth;
		VisibleHeight = visibleHeight;
		UnitSwapSpritesType = unitSwapSpritesType;
		CanBeHeadshot = canBeHeadshot;
		HeadNameInPrefab = headNameInPrefab;
		HatNameInPrefab = hatNameInPrefab;
		HasArmsAnimationLayer = hasArmsAnimationLayer;
		HasImmuneAnimationParameter = hasImmuneAnimationParameter;
		HasFallAnimationParameter = hasFallAnimationParameter;
		HasLandAnimationParameter = hasLandAnimationParameter;
		AnimationVariations = animationVariations;
		AnimatorDictatesMovement = animatorDictatesMovement;
		AlertRange = alertRange;
		MaxSpeed = maxSpeed;
		HitSpeedFactor = hitSpeedFactor;
		HitDuration = hitDuration;
		HitIsFloatParamater = hitIsFloatParamater;
		MoveVelocity = moveVelocity;
		FootstepSoundType = footstepSoundType;
		StopRunningSoundType = stopRunningSoundType;
		PushedFactor = pushedFactor;
		PushRecoveryRate = pushRecoveryRate;
		CanRecoverDuringKickback = canRecoverDuringKickback;
		MinPushbackTime = minPushbackTime;
		MaxPushbackTime = maxPushbackTime;
		PushbackLengthReplenishRate = pushbackLengthReplenishRate;
		CanMoveWhileAttacking = canMoveWhileAttacking;
		HasAttackingAnimationParameter = hasAttackingAnimationParameter;
		AlwaysAttackWhenAnimatorSaysSo = alwaysAttackWhenAnimatorSaysSo;
		AlwaysAttacksWhileMoving = alwaysAttacksWhileMoving;
		HasRunAnimationParameter = hasRunAnimationParameter;
		AirControl = airControl;
		AllowInstantAirFlip = allowInstantAirFlip;
		FallSpeedFactor = fallspeedFactor;
		KickWeaponType = kickWeaponType;
		UnitJumpType = unitJumpType;
		UnitCrouchType = unitCrouchType;
		StartHitPoints = startHitPoints;
		DamageReductionTime = damageReductionTime;
		SelfDamagePerSecond = selfDamagePerSecond;
		ExplosiveDamageFactor = explosiveDamageFactor;
		UnitAlertQuoteTypes = unitAlertQuoteTypes;
		UnitKillQuoteTypes = unitKillQuoteTypes;
		UnitDamageTakenQuoteTypes = unitDamageTakenQuoteTypes;
		UnitDeathQuoteTypes = unitDeathQuoteTypes;
		UnitCannoliQuoteTypes = unitCannoliQuoteTypes;
		UnitWeaponPickupQuoteTypes = unitWeaponPickupQuoteTypes;
		DeathSoundType = deathSoundType;
		SpawnSoundType = spawnSoundType;
		HasInfiniteAmmo = hasInfiniteAmmo;
		DefaultWeaponType = defaultWeaponType;
		DefaultThrowableWeaponType = defaultThrowableWeaponType;
		WeaponsStartLocked = weaponsStartLocked;
		StandardWeapons = standardWeapons;
		ThrowableWeapons = throwableWeapons;
		InstantWeaponSwitch = instantWeaponSwitch;
		UnitBodyArmorType = unitBodyArmorType;
		ShieldType = shieldType;
		UnitUIType = unitUIType;
		WeaponParentNameInPrefab = weaponParentNameInPrefab;
		IgnoreDamageTypeDeaths = ignoreDamageTypeDeaths;
		DeathBodyPartNames = deathBodyPartNames;
		DeathExplosionEffectType = deathExplosionEffectType;
		HasHordeBehaviour = hasHordeBehaviour;
		Invulnerable = invulnerable;
		InvulnerableToFire = invulnerableToFire;
		InvulnerableToGas = invulnerableToGas;
		InvulnerableToElectric = invulnerableToElectric;
		IsStunnedByElectricity = isStunnedByElectricity;
		IgnoresOneWayColliders = ignoresOneWayColliders;
		RandomUnitQuoteTypes = randomUnitQuotes;
		RandomQuotesStartDelayLimits = randomQuotesStartDelayLimits;
		RandomQuotesIntervalLimits = randomQuotesIntervalLimits;
		DeathBodyPartScale = deathBodyPartScale;
		LandingCausesShake = landingCausesShake;
		DeadZone = deadZone;
		AffectedByCheats = affectedByCheats;
	}

	public bool IsInvulnerableToDamageType(DamageType damageType)
	{
		if (Invulnerable)
		{
			return true;
		}
		if (damageType.IsGas)
		{
			return InvulnerableToGas;
		}
		if (damageType.IsFire)
		{
			return InvulnerableToFire;
		}
		if (damageType.IsElectric)
		{
			return InvulnerableToElectric;
		}
		return false;
	}

	public UnitType Clone(string name)
	{
		UnitType unitType = (UnitType)MemberwiseClone();
		recentTimesOfDeath = new Queue<float>(8);
		unitType.Name = name;
		return unitType;
	}

	public void Preload()
	{
		if (lastPreload == Time.frameCount)
		{
			return;
		}
		lastPreload = Time.frameCount;
		if (prefabObject == null)
		{
			prefabObject = Resources.Load(PrefabPath);
		}
		if (DeathBodyPartNames != null)
		{
			string[] deathBodyPartNames = DeathBodyPartNames;
			foreach (string text in deathBodyPartNames)
			{
				Resources.Load("Prefabs/Characters/BodyParts/" + text);
			}
		}
		if (DeathExplosionEffectType != null)
		{
			DeathExplosionEffectType.Preload();
		}
		if (StandardWeapons != null)
		{
			WeaponType[] standardWeapons = StandardWeapons;
			foreach (WeaponType weaponType in standardWeapons)
			{
				weaponType.Preload();
			}
		}
		if (ThrowableWeapons != null)
		{
			ProjectileWeaponType[] throwableWeapons = ThrowableWeapons;
			foreach (WeaponType weaponType2 in throwableWeapons)
			{
				weaponType2.Preload();
			}
		}
	}

	public void OnSpawn(Unit unit)
	{
		if (UnitAISpawnType != null && UnitAISpawnType.MaxSimultaneousSpawns > 0)
		{
			aliveUnits.RemoveAll((Unit u) => u == null || !u.IsAlive);
			aliveUnits.Add(unit);
		}
	}

	public bool CanSpawnNow()
	{
		if (UnitAISpawnType == null)
		{
			return false;
		}
		if (UnitAISpawnType.MaxSimultaneousSpawns > 0)
		{
			aliveUnits.RemoveAll((Unit u) => u == null || !u.IsAlive);
			return aliveUnits.Count < UnitAISpawnType.MaxSimultaneousSpawns;
		}
		return true;
	}

	public void OnDied()
	{
		while (recentTimesOfDeath.Count > 0 && recentTimesOfDeath.Peek() + 65f < Time.realtimeSinceStartup)
		{
			recentTimesOfDeath.Dequeue();
		}
		recentTimesOfDeath.Enqueue(Time.realtimeSinceStartup);
	}

	public bool CanMakeJump(Vector2 start, Vector2 endLeft, Vector2 endRight, Vector2 overShootLeft, Vector2 overShootRight, float startSpeed)
	{
		if (start.x > endRight.x)
		{
			Vector2 vector = endLeft - start;
			Vector2 vector2 = endRight - start;
			Vector2 vector3 = overShootLeft - start;
			Vector2 vector4 = overShootRight - start;
			start = new Vector2(0f, 0f);
			endRight = new Vector2(0f - vector.x, vector.y);
			endLeft = new Vector2(0f - vector2.x, vector2.y);
			overShootRight = new Vector2(0f - vector3.x, vector3.y);
			vector3 = new Vector2(0f - vector4.x, vector4.y);
			startSpeed *= -1f;
		}
		float fixedDeltaTime = Time.fixedDeltaTime;
		float accelerationPerSecond = MoveVelocity * AirControl;
		float jumpHeight = JumpHeight;
		float jumpTime = JumpTime;
		float num = endLeft.y - start.y;
		if (jumpHeight < num)
		{
			return false;
		}
		float num2 = Misc.FallTime(jumpHeight - num, Physics2D.gravity.y, fixedDeltaTime);
		float num3 = jumpTime + num2;
		float num4 = Misc.TimeToReachDistance(endLeft.x - start.x, startSpeed, MaxSpeed, accelerationPerSecond, fixedDeltaTime);
		if (num4 > num3)
		{
			return false;
		}
		float num5 = overShootRight.y - start.y;
		float num6 = Misc.FallTime(Mathf.Max(0f, jumpHeight - num5), FallSpeedFactor * Physics2D.gravity.y, fixedDeltaTime);
		float num7 = jumpTime + num6;
		float num8 = Misc.TimeToReachTargetSpeed(startSpeed, 0f - MaxSpeed, accelerationPerSecond);
		if (num8 >= num7)
		{
			float num9 = num7 / num8;
			float num10 = (0f - MaxSpeed) * num9 + (1f - num9) * startSpeed;
			float num11 = (startSpeed + num10) * 0.5f;
			float num12 = num11 * num7;
			return num12 <= overShootRight.x - start.x;
		}
		float num13 = num8 * (0f - MaxSpeed + startSpeed) / 2f;
		float num14 = (num7 - num8) * (0f - MaxSpeed);
		return num13 + num14 <= overShootRight.x - start.x;
	}

	public bool CanMakePreciseJump(Vector2 start, Vector2 end, float startSpeed, out float preciseStartVelocity)
	{
		if (start.x > end.x)
		{
			float x = end.x;
			end.x = start.x;
			start.x = x;
			startSpeed *= -1f;
		}
		float accelerationPerSecond = MoveVelocity * AirControl;
		float fixedDeltaTime = Time.fixedDeltaTime;
		float num = Misc.TimeToReachDistance(end.x - start.x, startSpeed, MaxSpeed, accelerationPerSecond, fixedDeltaTime);
		float num2 = FallSpeedFactor * Physics2D.gravity.y;
		float num3 = end.y - start.y;
		preciseStartVelocity = num3 / num - 0.5f * num2 * (num + fixedDeltaTime) + 0.1f;
		float num4 = preciseStartVelocity / (0f - num2);
		if (num4 > num)
		{
			preciseStartVelocity = Misc.VelocityRequiredToJump(num3, num2, fixedDeltaTime);
			if (preciseStartVelocity > JumpVelocity)
			{
				return false;
			}
			preciseStartVelocity = Mathf.Min(preciseStartVelocity + 0.2f, JumpVelocity);
			return true;
		}
		return preciseStartVelocity <= JumpVelocity;
	}
}
