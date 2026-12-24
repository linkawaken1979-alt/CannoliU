using UnityEngine;

public class WeaponPickup : Pickup
{
	public Data.WeaponTypeId weaponTypeId;

	public int ammo;

	[HideInInspector]
	public int heroIndex = -1;

	public WeaponSpawn WeaponSpawn { get; set; }

	public override void Start()
	{
		base.Start();
	}

	public override void Preload()
	{
		WeaponType weaponType = Data.WeaponTypeId2Object(weaponTypeId);
		if (weaponType != null)
		{
			weaponType.Preload();
		}
	}

	public void FromHero(Hero hero)
	{
		if (hero == null)
		{
			heroIndex = -1;
		}
		else
		{
			heroIndex = hero.HeroIndex;
		}
	}

	protected override bool OnPickup(Unit unit)
	{
		Collider2D collider2D = base.gameObject.GetComponent<Collider2D>();
		Collider2D collider2D2 = null;
		if (collider2D != null)
		{
			if (collider2D.enabled)
			{
				collider2D.enabled = false;
			}
			else
			{
				collider2D = null;
			}
		}
		if (mainObject != null)
		{
			collider2D2 = mainObject.GetComponent<Collider2D>();
			if (collider2D2 != null)
			{
				if (collider2D2.enabled)
				{
					collider2D2.enabled = false;
				}
				else
				{
					collider2D2 = null;
				}
			}
		}
		Reset();
		LevelGameState.Instance.GiveWeaponToUnitWithEffect(unit, heroIndex, (!(mainObject == null)) ? mainObject : base.gameObject, Data.WeaponTypeId2Object(weaponTypeId), ammo, base.transform.position);
		CreatePickupGlowEffect();
		if (disableInsteadWhenPickedUp)
		{
			if (collider2D != null)
			{
				collider2D.enabled = true;
			}
			if (collider2D2 != null)
			{
				collider2D2.enabled = true;
			}
		}
		return false;
	}
}
