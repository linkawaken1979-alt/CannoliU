using UnityEngine;

public class DamageableMonoBehaviourProxy : DamageableMonoBehaviour
{
	public DamageableMonoBehaviour actualDamageable;

	public override DamageableMonoBehaviour ActualDamageableMonoBehaviour()
	{
		return actualDamageable;
	}

	public override bool CanBreakThrowable()
	{
		if (actualDamageable == null)
		{
			Object.Destroy(this);
			return false;
		}
		return actualDamageable.CanBreakThrowable();
	}

	public override void CollisionWithoutDamage(Vector2 impactVelocity)
	{
		if (actualDamageable == null)
		{
			Object.Destroy(this);
		}
		else
		{
			actualDamageable.CollisionWithoutDamage(impactVelocity);
		}
	}

	public override bool HasContactWithProjectiles()
	{
		if (actualDamageable == null)
		{
			Object.Destroy(this);
			return false;
		}
		return actualDamageable.HasContactWithProjectiles();
	}

	public override bool HasOneCollisionLimit()
	{
		if (actualDamageable == null)
		{
			Object.Destroy(this);
			return false;
		}
		return actualDamageable.HasOneCollisionLimit();
	}

	public override bool IsSoftPathBlocker()
	{
		if (actualDamageable == null)
		{
			Object.Destroy(this);
			return false;
		}
		return actualDamageable.IsSoftPathBlocker();
	}

	public override bool OverwritesImpactEffect()
	{
		if (actualDamageable == null)
		{
			Object.Destroy(this);
			return false;
		}
		return actualDamageable.OverwritesImpactEffect();
	}

	public override bool PenetratingProjectilesCanPass()
	{
		if (actualDamageable == null)
		{
			Object.Destroy(this);
			return false;
		}
		return actualDamageable.PenetratingProjectilesCanPass();
	}

	public override bool StopsFlameThrower(Vector2 direction)
	{
		if (actualDamageable == null)
		{
			Object.Destroy(this);
			return false;
		}
		return false;
	}

	public override void Push(Vector2 pushVelocity, Object sourceObject)
	{
		if (actualDamageable == null)
		{
			Object.Destroy(this);
		}
		else
		{
			actualDamageable.Push(pushVelocity, sourceObject);
		}
	}

	public override bool RemoveProjectiles()
	{
		if (actualDamageable == null)
		{
			Object.Destroy(this);
			return false;
		}
		Collider2D collider2D = base.GetComponent<Collider2D>();
		return collider2D != null && !collider2D.isTrigger;
	}

	public override void TakeDamage(float amount, WeaponType weaponType, DamageType damageType, Vector2 impactPosition, Vector2 impactVelocity, Vector2 pushVelocity, bool ignoreDamageReduction, bool headShotAllowed, Object sourceObject)
	{
		if (actualDamageable == null)
		{
			Object.Destroy(this);
		}
		else
		{
			actualDamageable.TakeDamage(amount, weaponType, damageType, impactPosition, impactVelocity, pushVelocity, ignoreDamageReduction, headShotAllowed, sourceObject);
		}
	}

	public override void TakeFatalDamage(Vector2 impactVelocity, Object sourceObject)
	{
		if (actualDamageable == null)
		{
			Object.Destroy(this);
		}
		else
		{
			actualDamageable.TakeFatalDamage(impactVelocity, sourceObject);
		}
	}
}
