using UnityEngine;

public class HealthPickupEffect : PickupEffect
{
	private static IFlyingUIElementType flyingUIElementType = new SpawnedFlyingUIElementType("Prefabs/Particles/HealthPickupEffect", 15);

	public float Health { get; private set; }

	public HealthPickupEffect(float health, Vector3 startPosition, float waitBeforeEffectTime, Vector3 mainCameraOffset)
		: base(startPosition, waitBeforeEffectTime, mainCameraOffset)
	{
		Health = health;
		Init(new FlyingUIElement(null, flyingUIElementType, mainCameraOffset));
	}
}
