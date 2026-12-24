using UnityEngine;

public class ShieldCollider : DamageableMonoBehaviour, IUnitAddOn
{
	private bool inited;

	private Transform shieldInUnit;

	private Unit unit;

	private ShieldType shieldType;

	public bool IsAlive
	{
		get
		{
			return unit != null && unit.IsAlive;
		}
	}

	public override bool HasContactWithProjectiles()
	{
		return IsAlive;
	}

	public override DamageableMonoBehaviour ActualDamageableMonoBehaviour()
	{
		return this;
	}

	public void Init(Transform shieldInUnit, Unit unit, ShieldType shieldType)
	{
		inited = true;
		this.shieldInUnit = shieldInUnit;
		this.unit = unit;
		this.shieldType = shieldType;
	}

	public void AfterUnitUpdate()
	{
		if (inited)
		{
			if (shieldInUnit == null)
			{
				Object.Destroy(base.gameObject);
			}
			else if (this != null)
			{
				Misc.CopyTransformValues(shieldInUnit, base.transform);
			}
		}
	}

	public override bool OverwritesImpactEffect()
	{
		return true;
	}

	public override bool HasOneCollisionLimit()
	{
		return false;
	}

	public override bool CanBreakThrowable()
	{
		return true;
	}

	public override bool RemoveProjectiles()
	{
		return true;
	}

	public override bool PenetratingProjectilesCanPass()
	{
		return false;
	}

	public override bool IsSoftPathBlocker()
	{
		return false;
	}

	public override bool StopsFlameThrower(Vector2 direction)
	{
		if (unit == null)
		{
			return false;
		}
		return unit.FacingRight == direction.x < 0f;
	}

	public override void Push(Vector2 pushVelocity, Object sourceObject)
	{
	}

	public override void TakeFatalDamage(Vector2 impactVelocity, Object sourceObject)
	{
		unit.OnShieldHit();
	}

	public override void TakeDamage(float amount, WeaponType weaponType, DamageType damageType, Vector2 impactPosition, Vector2 impactVelocity, Vector2 pushVelocity, bool ignoreDamageReduction, bool headShotAllowed, Object sourceObject)
	{
		unit.OnShieldHit();
		if (shieldType.ParticleEffectType != null && impactVelocity != Vector2.zero)
		{
			float angle = Mathf.Atan2(impactVelocity.y, 0f - impactVelocity.x) * 57.29578f;
			shieldType.ParticleEffectType.Show(impactPosition, angle);
		}
	}

	public override void CollisionWithoutDamage(Vector2 impactVelocity)
	{
	}

	public void OnUnitDied()
	{
		if (base.gameObject != null)
		{
			Object.Destroy(base.gameObject);
		}
	}

	public void OnUnitDestroyed()
	{
		if (this != null && base.gameObject != null)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
