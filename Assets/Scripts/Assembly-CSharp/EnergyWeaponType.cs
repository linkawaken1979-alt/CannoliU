using UnityEngine;

public class EnergyWeaponType : WeaponType
{
	private float damage;

	private DamageType damageType;

	public override float Damage
	{
		get
		{
			return damage;
		}
	}

	public override DamageType DamageType
	{
		get
		{
			return damageType;
		}
	}

	public EnergyForceType EnergyForceType { get; private set; }

	public float Range { get; private set; }

	public EnergyWeaponType(string name, Data.WeaponTypeId id, WeaponCategory weaponCategory, string nameInUnitPrefab, string spriteNameInHudAtlas, string ammoSpriteNameInHudAtlas, string animationParameterName, float damage, DamageType damageType, float range, bool canStopAttackingInstantly, AmmoType usedAmmoType, SoundType attackSound, SoundType attackStartSound, SoundType attackStopSound, IWeaponAIInformation aiInformation, MuzzleEffect muzzleEffect, EnergyForceType energyForceType, IFlyingUIElementType flyingUIElementType = null, WeaponPickupType weaponPickupType = null)
		: base(name, id, weaponCategory, nameInUnitPrefab, spriteNameInHudAtlas, ammoSpriteNameInHudAtlas, animationParameterName, null, false, true, canStopAttackingInstantly, usedAmmoType, -1, attackSound, attackStartSound, attackStopSound, false, false, null, default(Vector2), null, aiInformation, muzzleEffect, null, flyingUIElementType, weaponPickupType)
	{
		this.damage = damage;
		this.damageType = damageType;
		Range = range;
		EnergyForceType = energyForceType;
	}

	public override void Preload()
	{
		base.Preload();
		if (EnergyForceType != null)
		{
			EnergyForceType.Preload();
		}
	}
}
