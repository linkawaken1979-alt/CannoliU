using System.Runtime.InteropServices;
using UnityEngine;

public class ProjectileType
{
	private string prefabPath;

	private Object prefab;

	public Object Prefab
	{
		get
		{
			if (prefab == null)
			{
				prefab = Resources.Load(prefabPath);
			}
			return prefab;
		}
	}

	public float Damage { get; private set; }

	public DamageType DamageType { get; private set; }

	public bool MaintainSpeedAfterCollision { get; private set; }

	public Vector2 TravelVelocityLimits { get; private set; }

	public float ExtraLaunchVelocity { get; private set; }

	public float ExtraLaunchLifeTime { get; private set; }

	public float RandomTravelVelocity
	{
		get
		{
			return Random.Range(TravelVelocityLimits.x, TravelVelocityLimits.y);
		}
	}

	public float AttachToWeaponTime { get; private set; }

	public float RotationForce { get; private set; }

	public ExplosionEffectType ExplosionEffectType { get; private set; }

	public ExplosionEffectType UnderWaterExplosionEffectType { get; private set; }

	public float ExplosionActivationTime { get; private set; }

	public float ExplosionRange
	{
		get
		{
			return (ExplosionEffectType != null) ? ExplosionEffectType.Range : 0f;
		}
	}

	public float UnderWaterExplosionRange
	{
		get
		{
			return (UnderWaterExplosionEffectType != null) ? UnderWaterExplosionEffectType.Range : 0f;
		}
	}

	public ParticleEffectType DefaultImpactParticleEffectType { get; private set; }

	public string[] ParticleSystemChildren { get; private set; }

	public ExplodingPartsType ExplodingPartsType { get; private set; }

	public bool IgnoreTriggerHits { get; private set; }

	public SoundType ImpactSoundType { get; private set; }

	public Vector2 KickbackVelocity { get; private set; }

	public bool DestroyOnImpact { get; private set; }

	public bool ExplodeOnImpact
	{
		get
		{
			return DestroyOnImpact && ExplosionEffectType != null;
		}
	}

	public int Penetration { get; private set; }

	public float DamageAfterPenetration { get; private set; }

	public bool DestroySoftPathBlockers { get; private set; }

	public bool HeadShotAllowed { get; private set; }

	public bool HasLifeTime
	{
		get
		{
			return LifeTime > 0f;
		}
	}

	public float LifeTime { get; private set; }

	public bool CanExplodeUnderWater { get; private set; }

	public bool DestroyWhenSleeping { get; private set; }

	public float SleepVelocity { get; private set; }

	public float ReDamageTime { get; private set; }

	public bool FlippingStopsAttaching { get; private set; }

	public bool FlippingSpawnsNewProjectile { get; private set; }

	public float RemoveWhenOutsideCameraViewTime { get; private set; }

	public ProjectileType(string prefabPath, float damage, DamageType damageType, Vector2 kickbackVelocity = default(Vector2), Vector2 travelVelocityLimits = default(Vector2), float extraLaunchVelocity = 0f, float extraLaunchLifeTime = 0f, float attachToWeaponTime = -1f, bool flippingStopsAttaching = true, bool flippingSpawnsNewProjectile = false, float rotationForce = 0f, ExplosionEffectType explosionEffectType = null, ExplosionEffectType underWaterExplosionEffectType = null, float explosionActivationTime = -1f, ParticleEffectType defaultImpactParticleEffectType = null, string[] particleSystemChildren = null, bool ignoreTriggerHits = false, SoundType impactSoundType = null, bool destroyOnImpact = true, int penetration = 0, float damageAfterPenetration = 0f, bool destroySoftPathBlockers = false, bool headShotAllowed = false, float lifeTime = -1f, bool canExplodeUnderWater = true, ExplodingPartsType explodingPartsType = null, bool destroyWhenSleeping = false, float removeWhenOutsideCameraViewTime = 0f, float sleepVelocity = 0f, float reDamageTime = -1f)
	{
		this.prefabPath = prefabPath;
		Damage = damage;
		DamageType = damageType;
		KickbackVelocity = kickbackVelocity;
		TravelVelocityLimits = travelVelocityLimits;
		ExtraLaunchVelocity = extraLaunchVelocity;
		ExtraLaunchLifeTime = extraLaunchLifeTime;
		AttachToWeaponTime = attachToWeaponTime;
		FlippingStopsAttaching = flippingStopsAttaching;
		FlippingSpawnsNewProjectile = flippingSpawnsNewProjectile;
		RotationForce = rotationForce;
		ExplosionEffectType = explosionEffectType;
		UnderWaterExplosionEffectType = underWaterExplosionEffectType;
		ExplosionActivationTime = explosionActivationTime;
		DefaultImpactParticleEffectType = defaultImpactParticleEffectType;
		ParticleSystemChildren = particleSystemChildren;
		IgnoreTriggerHits = ignoreTriggerHits;
		ImpactSoundType = impactSoundType;
		DestroyOnImpact = destroyOnImpact;
		Penetration = penetration;
		DamageAfterPenetration = damageAfterPenetration;
		DestroySoftPathBlockers = destroySoftPathBlockers;
		HeadShotAllowed = headShotAllowed;
		LifeTime = lifeTime;
		CanExplodeUnderWater = canExplodeUnderWater;
		ExplodingPartsType = explodingPartsType;
		DestroyWhenSleeping = destroyWhenSleeping;
		RemoveWhenOutsideCameraViewTime = removeWhenOutsideCameraViewTime;
		SleepVelocity = sleepVelocity;
		ReDamageTime = reDamageTime;
	}

	public float GetExplosionRange()
	{
		if (ExplosionEffectType != null)
		{
			return ExplosionEffectType.Range;
		}
		return 0f;
	}

	public void Preload()
	{
		if (prefab == null)
		{
			prefab = Resources.Load(prefabPath);
		}
		if (ExplosionEffectType != null)
		{
			ExplosionEffectType.Preload();
		}
		if (UnderWaterExplosionEffectType != null)
		{
			UnderWaterExplosionEffectType.Preload();
		}
		if (DefaultImpactParticleEffectType != null)
		{
			DefaultImpactParticleEffectType.Preload();
		}
	}
}
