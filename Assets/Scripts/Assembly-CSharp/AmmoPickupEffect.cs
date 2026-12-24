using UnityEngine;

public class AmmoPickupEffect : PickupEffect
{
	public WeaponType WeaponType { get; private set; }

	public int Amount { get; private set; }

	public AmmoPickupEffect(GameObject ammoPickup, WeaponType weaponType, IFlyingUIElementType flyingUIElementType, int amount, Vector3 startPosition, float waitBeforeEffectTime, Vector3 mainCameraOffset)
		: base(startPosition, waitBeforeEffectTime, mainCameraOffset)
	{
		WeaponType = weaponType;
		Amount = amount;
		Init(new FlyingUIElement(ammoPickup, flyingUIElementType, mainCameraOffset));
	}
}
