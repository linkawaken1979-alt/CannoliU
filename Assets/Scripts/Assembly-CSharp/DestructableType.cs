using System.Runtime.InteropServices;
using UnityEngine;

public class DestructableType
{
	public float StartHitPoints { get; set; }

	public ExplosionEffectType ExplosionEffectType { get; private set; }

	public Vector2 ImpactShakeDirection { get; private set; }

	public bool RemoveProjectileOnInpact { get; private set; }

	public bool DecoupleChildren { get; private set; }

	public SoundType DestructionSoundType { get; set; }

	public SoundType HitSoundType { get; private set; }

	public bool OverwritesImpactEffect
	{
		get
		{
			return OverwritingImpactEffect != null;
		}
	}

	public ParticleEffectType OverwritingImpactEffect { get; private set; }

	public bool CanBreakThrowable { get; private set; }

	public bool HasOneCollisionLimit { get; private set; }

	public bool SoftPathBlocker { get; private set; }

	public bool DestroyOnUnitCollision { get; private set; }

	public bool DestroyOnAnyCollision { get; private set; }

	public bool DestroyOnNonDamageCollision { get; private set; }

	public float LifeTimeWhenDestroyed { get; private set; }

	public string DestroyedSpritePath { get; private set; }

	public ExplodingPartsType ExplodingPartsType { get; set; }

	public ExplodingPartsType AdditionalExplodingPartsType { get; private set; }

	public float DestroyDelayTime { get; private set; }

	public ParticleEffectType AboutToBeDestroyedEffect { get; private set; }

	public int AboutToBeDestroyedEffectLayer { get; private set; }

	public float AboutToBeDestroyedEffectScale { get; private set; }

	public string AboutToBeDestroyedEffectOnObject { get; private set; }

	public bool DestroyRoot { get; private set; }

	public bool IncrementCarsStat { get; private set; }

	public DestructableType(float startHitPoints, ExplosionEffectType explosionEffectType = null, Vector2 impactShakeDirection = default(Vector2), bool removeProjectileOnInpact = true, bool decoupleChildren = false, SoundType destructionSoundType = null, SoundType hitSoundType = null, ParticleEffectType overwritingImpactEffect = null, bool canBreakThrowable = true, bool hasOneCollisionLimit = false, bool softPathBlocker = false, bool destroyOnUnitCollision = false, bool destroyOnAnyCollision = false, float lifeTimeWhenDestroyed = 0f, string destroyedSpritePath = null, ExplodingPartsType explodingPartsType = null, ExplodingPartsType additionalExplodingPartsType = null, float destroyDelayTime = 0f, ParticleEffectType aboutToBeDestroyedEffect = null, string aboutToBeDestroyedEffectOnObject = null, int aboutToBeDestroyedEffectLayer = -1, float aboutToBeDestroyedEffectScale = 1f, bool destroyRoot = false, bool incrementCarsStat = false)
	{
		StartHitPoints = startHitPoints;
		ExplosionEffectType = explosionEffectType;
		ImpactShakeDirection = impactShakeDirection;
		RemoveProjectileOnInpact = removeProjectileOnInpact;
		DecoupleChildren = decoupleChildren;
		DestructionSoundType = destructionSoundType;
		HitSoundType = hitSoundType;
		OverwritingImpactEffect = overwritingImpactEffect;
		CanBreakThrowable = canBreakThrowable;
		HasOneCollisionLimit = hasOneCollisionLimit;
		SoftPathBlocker = softPathBlocker;
		DestroyOnUnitCollision = destroyOnUnitCollision;
		DestroyOnAnyCollision = destroyOnAnyCollision;
		LifeTimeWhenDestroyed = lifeTimeWhenDestroyed;
		DestroyedSpritePath = destroyedSpritePath;
		ExplodingPartsType = explodingPartsType;
		AdditionalExplodingPartsType = additionalExplodingPartsType;
		DestroyDelayTime = destroyDelayTime;
		AboutToBeDestroyedEffect = aboutToBeDestroyedEffect;
		AboutToBeDestroyedEffectOnObject = aboutToBeDestroyedEffectOnObject;
		AboutToBeDestroyedEffectLayer = aboutToBeDestroyedEffectLayer;
		AboutToBeDestroyedEffectScale = aboutToBeDestroyedEffectScale;
		DestroyRoot = destroyRoot;
		IncrementCarsStat = incrementCarsStat;
	}

	public DestructableType Clone()
	{
		return (DestructableType)MemberwiseClone();
	}

	public void Preload()
	{
		if (ExplosionEffectType != null)
		{
			ExplosionEffectType.Preload();
		}
		if (ExplodingPartsType != null)
		{
			ExplodingPartsType.Preload();
		}
		if (AdditionalExplodingPartsType != null)
		{
			AdditionalExplodingPartsType.Preload();
		}
		if (AboutToBeDestroyedEffect != null)
		{
			AboutToBeDestroyedEffect.Preload();
		}
	}
}
