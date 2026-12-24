using System.Runtime.InteropServices;
using UnityEngine;

public class ControlledProjectileType : ProjectileType
{
	public float MaxLifeTime { get; private set; }

	public Vector2 ColliderTargetSize { get; private set; }

	public Vector2 ColliderTargetCenter { get; private set; }

	public float ColliderUpdateTime { get; private set; }

	public TextureAnimationType TextureAnimationType { get; private set; }

	public bool AttachToUnit { get; private set; }

	public ControlledProjectileType(string prefabPath, float damage, DamageType damageType, Vector2 kickbackVelocity = default(Vector2), Vector2 travelVelocityLimits = default(Vector2), float attachToWeaponTime = -1f, float rotationForce = 0f, ExplosionEffectType explosionEffectType = null, bool destroyOnImpact = true, bool headShotAllowed = false, float maxLifeTime = 0f, TextureAnimationType textureAnimationType = null, Vector2 colliderTargetSize = default(Vector2), Vector2 colliderTargetCenter = default(Vector2), float colliderUpdateTime = 0f, bool attachToUnit = false, bool flippingStopsAttaching = true, bool flippingSpawnsNewProjectile = false, float reDamageTime = -1f)
		: base(prefabPath, damage, damageType, kickbackVelocity, travelVelocityLimits, 0f, 0f, attachToWeaponTime, flippingStopsAttaching, flippingSpawnsNewProjectile, rotationForce, explosionEffectType, null, -1f, null, null, false, null, destroyOnImpact, 0, 0f, false, headShotAllowed, -1f, true, null, false, 0f, 0f, reDamageTime)
	{
		MaxLifeTime = maxLifeTime;
		ColliderTargetSize = colliderTargetSize;
		ColliderTargetCenter = colliderTargetCenter;
		ColliderUpdateTime = colliderUpdateTime;
		TextureAnimationType = textureAnimationType;
		AttachToUnit = attachToUnit;
	}
}
