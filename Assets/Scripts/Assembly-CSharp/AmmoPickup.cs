using UnityEngine;

public class AmmoPickup : Pickup
{
	public Data.WeaponTypeId weaponTypeId;

	public int amount;

	private WeaponType weaponType;

	public override void Start()
	{
		base.Start();
		weaponType = Data.WeaponTypeId2Object(weaponTypeId);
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
		LevelGameState.Instance.GiveAmmoToUnitWithEffects(unit, base.gameObject, weaponType, amount, base.transform.position);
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
