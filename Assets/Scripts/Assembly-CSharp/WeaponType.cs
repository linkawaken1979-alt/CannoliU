using System.Runtime.InteropServices;
using UnityEngine;

public abstract class WeaponType
{
	public const int INFINITE_CLIP_AMMO = -1;

	public string Name { get; protected set; }

	public Data.WeaponTypeId ID { get; private set; }

	public WeaponCategory WeaponCategory { get; private set; }

	public string NameInUnitPrefab { get; private set; }

	public string SpriteNameInHudAtlas { get; private set; }

	public string AmmoSpriteNameInHudAtlas { get; private set; }

	public bool CanStopAttackingInstantly { get; private set; }

	public bool CanMoveWhileAttacking { get; private set; }

	public string AnimationParameterName { get; private set; }

	public string AnimationTakeStateName { get; private set; }

	public int AnimationParameterHash { get; private set; }

	public float EffectPoint { get; private set; }

	public int MaxClipAmmo { get; private set; }

	public AmmoType UsedAmmoType { get; private set; }

	public bool HasInfiniteClipAmmo
	{
		get
		{
			return MaxClipAmmo == -1;
		}
	}

	public abstract float Damage { get; }

	public abstract DamageType DamageType { get; }

	public UnitJumpType JumpType { get; private set; }

	public bool HasDamagePoints { get; private set; }

	public SoundType AttackSound { get; private set; }

	public SoundType AttackStartSound { get; private set; }

	public SoundType AttackStopSound { get; private set; }

	public SoundType ImpactAttackSound { get; private set; }

	public bool AnimatorPlaysAttackSound { get; private set; }

	public bool OnlyNewSoundWhenPreviousIsDone { get; private set; }

	public SoundType ReloadSound { get; private set; }

	public Vector2 KickBackVelocity { get; private set; }

	public BulletCasingType BulletCasingType { get; private set; }

	public MuzzleEffect MuzzleEffect { get; private set; }

	public IWeaponAIInformation AIInformation { get; set; }

	public IFlyingUIElementType FlyingUIElementType { get; private set; }

	public WeaponPickupType WeaponPickupType { get; private set; }

	public WeaponType(string name, Data.WeaponTypeId id = (Data.WeaponTypeId)0, WeaponCategory weaponCategory = null, string nameInUnitPrefab = null, string spriteNameInHudAtlas = null, string ammoSpriteNameInHudAtlas = null, string animationParameterName = null, UnitJumpType jumpType = null, bool hasDamagePoints = false, bool canMoveWhileAttacking = true, bool canStopAttackingInstantly = true, AmmoType usedAmmoType = null, int maxClipAmmo = -1, SoundType attackSound = null, SoundType attackStartSound = null, SoundType attackStopSound = null, bool animatorPlaysAttackSound = false, bool onlyNewSoundWhenPreviousIsDone = false, SoundType reloadSound = null, Vector2 kickBackVelocity = default(Vector2), BulletCasingType bulletCasingType = null, IWeaponAIInformation aiInformation = null, MuzzleEffect muzzleEffect = null, SoundType impactAttackSound = null, IFlyingUIElementType flyingUIElementType = null, WeaponPickupType weaponPickupType = null)
	{
		Name = name;
		ID = id;
		WeaponCategory = weaponCategory;
		NameInUnitPrefab = nameInUnitPrefab;
		SpriteNameInHudAtlas = spriteNameInHudAtlas;
		AmmoSpriteNameInHudAtlas = ammoSpriteNameInHudAtlas;
		AnimationParameterName = animationParameterName;
		if (animationParameterName != null)
		{
			AnimationParameterHash = Animator.StringToHash(animationParameterName);
			AnimationTakeStateName = animationParameterName.Substring(0, 1).ToUpper() + animationParameterName.Substring(1) + "ArmsTake";
		}
		JumpType = jumpType;
		HasDamagePoints = hasDamagePoints;
		CanMoveWhileAttacking = canMoveWhileAttacking;
		CanStopAttackingInstantly = canStopAttackingInstantly;
		UsedAmmoType = usedAmmoType;
		MaxClipAmmo = maxClipAmmo;
		AttackSound = attackSound;
		AttackStartSound = attackStartSound;
		AttackStopSound = attackStopSound;
		AnimatorPlaysAttackSound = animatorPlaysAttackSound;
		OnlyNewSoundWhenPreviousIsDone = onlyNewSoundWhenPreviousIsDone;
		ReloadSound = reloadSound;
		KickBackVelocity = kickBackVelocity;
		BulletCasingType = bulletCasingType;
		AIInformation = aiInformation;
		MuzzleEffect = muzzleEffect;
		ImpactAttackSound = impactAttackSound;
		FlyingUIElementType = flyingUIElementType;
		WeaponPickupType = weaponPickupType;
	}

	public virtual void Preload()
	{
		if (MuzzleEffect != null)
		{
			MuzzleEffect.Preload();
		}
		if (DamageType != null)
		{
			DamageType.Preload();
		}
		if (BulletCasingType != null)
		{
			BulletCasingType.Preload();
		}
	}

	public virtual Vector2 GetLaunchVelocity(float extraVelocityFactor)
	{
		return new Vector2(0f, 0f);
	}

	public virtual float GetExplosionRange()
	{
		return 0f;
	}
}
