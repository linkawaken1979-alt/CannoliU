using UnityEngine;

public abstract class DamageableMonoBehaviour : MonoBehaviour
{
	public abstract void Push(Vector2 pushVelocity, Object sourceObject);

	public abstract void TakeFatalDamage(Vector2 impactVelocity, Object sourceObject);

	public abstract void TakeDamage(float amount, WeaponType weaponType, DamageType damageType, Vector2 impactPosition, Vector2 impactVelocity, Vector2 pushVelocity, bool ignoreDamageReduction, bool headShotAllowed, Object sourceObject);

	public abstract void CollisionWithoutDamage(Vector2 impactVelocity);

	public abstract DamageableMonoBehaviour ActualDamageableMonoBehaviour();

	public abstract bool OverwritesImpactEffect();

	public abstract bool HasOneCollisionLimit();

	public abstract bool CanBreakThrowable();

	public abstract bool RemoveProjectiles();

	public abstract bool IsSoftPathBlocker();

	public abstract bool HasContactWithProjectiles();

	public abstract bool PenetratingProjectilesCanPass();

	public abstract bool StopsFlameThrower(Vector2 direction);
}
