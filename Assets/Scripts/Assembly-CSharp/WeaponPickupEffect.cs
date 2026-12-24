using UnityEngine;

public class WeaponPickupEffect : PickupEffect
{
	public WeaponType WeaponType { get; private set; }

	public int Amount { get; private set; }

	public WeaponPickupEffect(GameObject weaponPickupObject, IFlyingUIElementType flyingUIElementType, WeaponType weaponType, int amount, Vector3 startPosition, float waitBeforeEffectType, Vector3 mainCameraOffset)
		: base(startPosition, waitBeforeEffectType, mainCameraOffset)
	{
		WeaponType = weaponType;
		Init(new FlyingUIElement(weaponPickupObject, flyingUIElementType, mainCameraOffset));
	}
}
