using UnityEngine;

public class ThrowableProjectileType : ProjectileType
{
	public ThrowableProjectileType(string prefabPath, Vector2 travelVelocityLimits, float extraLaunchVelocity = 0f, float extraLaunchLifeTime = 0f, float rotationForce = 0f, ExplosionEffectType explosionEffectType = null, ExplosionEffectType underWaterExplosionEffectType = null, float lifeTime = -1f, bool canExplodeUnderWater = false)
		: base(prefabPath, 0f, explosionEffectType.DamageType, default(Vector2), travelVelocityLimits, extraLaunchVelocity, extraLaunchLifeTime, -1f, true, false, rotationForce, explosionEffectType, underWaterExplosionEffectType, -1f, null, null, true, null, lifeTime < 0f, 0, 0f, true, false, lifeTime, canExplodeUnderWater)
	{
	}
}
