using UnityEngine;

public class ProjectileWeaponType : WeaponType
{
	public ProjectileLaunchType ProjectileLaunchType { get; set; }

	public ProjectileType ProjectileType
	{
		get
		{
			return ProjectileLaunchType.ProjectileType;
		}
	}

	public override float Damage
	{
		get
		{
			return ProjectileType.Damage;
		}
	}

	public override DamageType DamageType
	{
		get
		{
			return ProjectileType.DamageType;
		}
	}

	public bool IsThrowable
	{
		get
		{
			return ProjectileType is ThrowableProjectileType;
		}
	}

	public bool AimForTarget
	{
		get
		{
			return AimBasedOnAngle || AimBasedOnTravelTime;
		}
	}

	public bool AimBasedOnAngle { get; private set; }

	public bool AimBasedOnTravelTime { get; private set; }

	public bool CanFireFromOutsideCameraView { get; private set; }

	public bool IgnoreCloseby { get; private set; }

	public bool HasLever { get; private set; }

	public ProjectileWeaponType(string name, ProjectileLaunchType projectileLaunchType, WeaponCategory weaponCategory, string nameInUnitPrefab, string spriteNameInHudAtlas, string ammoSpriteNameInHudAtlas, string animationParameterName, Data.WeaponTypeId id = Data.WeaponTypeId.NONE, bool canStopAttackingInstantly = true, AmmoType usedAmmoType = null, int maxClipAmmo = -1, bool animatorPlaysAttackSound = false, SoundType attackSound = null, SoundType attackStartSound = null, SoundType attackStopSound = null, SoundType reloadSound = null, BulletCasingType bulletCasingType = null, IWeaponAIInformation aiInformation = null, MuzzleEffect muzzleEffect = null, IFlyingUIElementType flyingUIElementType = null, WeaponPickupType weaponPickupType = null, bool aimBasedOnAngle = false, bool aimBasedOnTravelTime = false, bool canFireFromOutsideCameraView = false, bool ignoreCloseBy = false, bool hasLever = false)
		: base(name, id, weaponCategory, nameInUnitPrefab, spriteNameInHudAtlas, ammoSpriteNameInHudAtlas, animationParameterName, null, false, true, canStopAttackingInstantly, usedAmmoType, maxClipAmmo, attackSound, attackStartSound, attackStopSound, animatorPlaysAttackSound, false, reloadSound, default(Vector2), bulletCasingType, aiInformation, muzzleEffect, null, flyingUIElementType, weaponPickupType)
	{
		ProjectileLaunchType = projectileLaunchType;
		AimBasedOnAngle = aimBasedOnAngle;
		AimBasedOnTravelTime = aimBasedOnTravelTime;
		CanFireFromOutsideCameraView = canFireFromOutsideCameraView;
		HasLever = hasLever;
		IgnoreCloseby = ignoreCloseBy;
	}

	public override void Preload()
	{
		base.Preload();
		ProjectileType.Preload();
	}

	public override Vector2 GetLaunchVelocity(float extraVelocityFactor)
	{
		return ProjectileLaunchType.GetLaunchVelocity(extraVelocityFactor);
	}

	public override float GetExplosionRange()
	{
		return ProjectileType.GetExplosionRange();
	}

	public ProjectileWeaponType Clone(string newName)
	{
		ProjectileWeaponType projectileWeaponType = (ProjectileWeaponType)MemberwiseClone();
		projectileWeaponType.Name = newName;
		return projectileWeaponType;
	}
}
