using UnityEngine;

public class LeverCollider : DamageableMonoBehaviour
{
	private Transform originalLever;

	private LeverActivator leverActivator;

	public void Init(Transform originalLever, LeverActivator leverActivator)
	{
		this.originalLever = originalLever;
		this.leverActivator = leverActivator;
	}

	public override bool CanBreakThrowable()
	{
		return false;
	}

	public override bool HasContactWithProjectiles()
	{
		return false;
	}

	public override bool HasOneCollisionLimit()
	{
		return false;
	}

	public override DamageableMonoBehaviour ActualDamageableMonoBehaviour()
	{
		return this;
	}

	public override bool PenetratingProjectilesCanPass()
	{
		return true;
	}

	public override bool RemoveProjectiles()
	{
		return false;
	}

	public override bool OverwritesImpactEffect()
	{
		return true;
	}

	public override bool IsSoftPathBlocker()
	{
		return false;
	}

	public override bool StopsFlameThrower(Vector2 direction)
	{
		return false;
	}

	public override void TakeDamage(float amount, WeaponType weaponType, DamageType damageType, Vector2 impactPosition, Vector2 impactVelocity, Vector2 pushVelocity, bool ignoreDamageReduction, bool headShotAllowed, Object sourceObject)
	{
		if (damageType == Data.kickDamageType)
		{
			bool right = pushVelocity.x > 0f;
			leverActivator.OnKicked(right, sourceObject);
		}
	}

	public override void TakeFatalDamage(Vector2 impactVelocity, Object sourceObject)
	{
	}

	public override void CollisionWithoutDamage(Vector2 impactVelocity)
	{
	}

	public override void Push(Vector2 pushVelocity, Object sourceObject)
	{
	}

	public void LateUpdate()
	{
		if (originalLever == null)
		{
			Object.Destroy(base.gameObject);
		}
		else
		{
			Misc.CopyTransformValues(originalLever, base.transform);
		}
	}
}
