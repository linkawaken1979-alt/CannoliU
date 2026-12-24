using System.Collections.Generic;
using UnityEngine;

public abstract class ProjectileWeaponAIInformation : IWeaponAIInformation
{
	public float MinRange { get; private set; }

	public float MaxRange { get; private set; }

	public float StandingHeightFactor { get; private set; }

	public float TravelVelocity { get; private set; }

	public float CrouchedHeightFactor { get; private set; }

	public float BurstDamageTime { get; private set; }

	public bool RequiresPreciseAttack { get; private set; }

	public bool LongReload { get; private set; }

	public float Strength { get; private set; }

	public float FireDelay { get; private set; }

	public bool RequiresJump
	{
		get
		{
			return false;
		}
	}

	public UnitType ChangeUnitType { get; set; }

	public float CooldownTime { get; private set; }

	public bool IsCloseRangeWeapon
	{
		get
		{
			return MaxRange <= 5f;
		}
	}

	public ProjectileWeaponAIInformation(ProjectileWeaponType projectileWeaponType, float minRange, float maxRange, float standingHeightFactor, float crouchedHeightFactor, float burstDamageTime, float fireDelay, float strength, bool requiresPreciseAttack = false, bool longReload = false)
	{
		TravelVelocity = ((projectileWeaponType != null) ? projectileWeaponType.GetLaunchVelocity(0.5f).x : 10f);
		MinRange = minRange;
		MaxRange = maxRange;
		StandingHeightFactor = standingHeightFactor;
		CrouchedHeightFactor = crouchedHeightFactor;
		BurstDamageTime = burstDamageTime;
		RequiresPreciseAttack = requiresPreciseAttack;
		LongReload = longReload;
		Strength = strength;
		FireDelay = fireDelay;
	}

	protected float TravelledDistance(Vector2 lookDirection, Vector2 shootPosition)
	{
		int num = ((!RequiresPreciseAttack) ? 1 : 3);
		float num2 = MaxRange;
		for (int i = 0; i < num; i++)
		{
			Vector2 origin = shootPosition;
			if (RequiresPreciseAttack)
			{
				origin.y += (float)(i - 1) * 0.25f;
			}
			RaycastHit2D raycastHit2D = Physics2D.Raycast(origin, lookDirection, num2, 1 << Data.WORLD_LAYER);
			if ((bool)raycastHit2D)
			{
				num2 = Mathf.Min(num2, Mathf.Abs(raycastHit2D.point.x - origin.x));
			}
		}
		return num2;
	}

	protected virtual RaycastHit2D WillHitSomething(Vector2 lookDirection, Vector2 bottomShootPosition, float attackHeight, int layerMask)
	{
		Vector2 origin = bottomShootPosition;
		origin.y += attackHeight;
		float maxRange = MaxRange;
		return Physics2D.Raycast(origin, lookDirection, maxRange, layerMask);
	}

	private Unit OnTopOfUnit(Unit shootingUnit, List<Unit> targets, Vector2 bottomPosition, Vector2 bottomShootPosition, float attackHeight)
	{
		Vector2 vector = bottomPosition;
		vector.y += attackHeight;
		Vector2 vector2 = bottomShootPosition;
		vector2.y += attackHeight;
		for (int i = 0; i < targets.Count; i++)
		{
			Unit unit = targets[i];
			if (unit != shootingUnit && unit.IsAlive)
			{
				Vector2 vector3 = unit.BottomPosition;
				Vector2 vector4 = unit.TopPosition;
				float num = unit.Width / 2f;
				if (vector3.y < vector.y && vector.y < vector4.y && vector3.x - num < vector.x && vector.x < vector3.x + num)
				{
					return unit;
				}
			}
		}
		return null;
	}

	public bool AttackAndOrCrouchIfWorthIt(Unit shootingUnit, List<Unit> targets, ref bool crouch, ref bool jump)
	{
		bool result = false;
		int hittableLayerMask = shootingUnit.HittableLayerMask;
		Vector2 vector = shootingUnit.BottomPosition;
		Vector2 lookDirection = shootingUnit.LookDirection;
		Vector2 bottomShootPosition = vector;
		bottomShootPosition.x += lookDirection.x * (shootingUnit.Width * 0.5f + 0.1f);
		float attackHeight = shootingUnit.HeightWhileStanding * StandingHeightFactor;
		RaycastHit2D raycastHit2D = WillHitSomething(lookDirection, bottomShootPosition, attackHeight, hittableLayerMask);
		Unit unit = ((!raycastHit2D) ? null : raycastHit2D.collider.GetComponent<Unit>());
		if (unit == null)
		{
			unit = OnTopOfUnit(shootingUnit, targets, vector, bottomShootPosition, attackHeight);
		}
		RaycastHit2D raycastHit2D2 = default(RaycastHit2D);
		Unit unit2;
		if (crouch && shootingUnit.CanCrouchNow())
		{
			attackHeight = shootingUnit.HeightWhileCrouching * CrouchedHeightFactor;
			raycastHit2D2 = WillHitSomething(lookDirection, bottomShootPosition, attackHeight, hittableLayerMask);
			unit2 = ((!raycastHit2D2) ? null : raycastHit2D2.collider.GetComponent<Unit>());
			if (unit2 == null)
			{
				unit2 = OnTopOfUnit(shootingUnit, targets, vector, bottomShootPosition, attackHeight);
			}
		}
		else
		{
			unit2 = null;
		}
		if (unit != null)
		{
			result = true;
			crouch = unit2 != null && Mathf.Abs(vector.x - raycastHit2D.point.x) * 0.9f - 0.2f > Mathf.Abs(vector.x - raycastHit2D2.point.x);
		}
		else if (unit2 != null)
		{
			result = true;
			crouch = true;
		}
		else
		{
			crouch = false;
		}
		return result;
	}

	public bool WorthTryingToAttack(Unit attacker, Unit target)
	{
		Vector3 bottomPosition = attacker.BottomPosition;
		Vector3 bottomPosition2 = target.BottomPosition;
		float x = bottomPosition.x;
		float x2 = bottomPosition2.x;
		if (x < x2 != attacker.FacingRight)
		{
			return false;
		}
		float num = Mathf.Abs(x - x2);
		if (num < MinRange || MaxRange < num)
		{
			return false;
		}
		bool flag = attacker.IsCrouching();
		float y = attacker.BottomPosition.y;
		y = ((!flag) ? (y + attacker.HeightWhileStanding * StandingHeightFactor) : (y + attacker.HeightWhileCrouching * CrouchedHeightFactor));
		if (target.TopPosition.y - bottomPosition.y < y || bottomPosition2.y - bottomPosition.y > y)
		{
			return false;
		}
		return true;
	}

	public virtual float GetAttackScore(Unit attacker, List<Unit> targets, float predictFactor, ref bool crouch, ref bool jump, ref bool turn)
	{
		float result = 0f;
		Vector2 vector = attacker.BottomPosition;
		if (attacker.IsAirborn(true))
		{
			Vector2 velocity = attacker.Velocity;
			velocity.y += attacker.UnitType.FallSpeedFactor * Physics2D.gravity.y * FireDelay / 2f;
			velocity *= FireDelay;
			velocity += vector;
			int num = 1 << Data.WORLD_LAYER;
			if (velocity.y < vector.y)
			{
				num |= 1 << (Data.WORLD_ONE_WAY_LAYER & 0x1F);
			}
			RaycastHit2D raycastHit2D = Physics2D.Linecast(vector, velocity, num);
			vector = ((!raycastHit2D) ? velocity : raycastHit2D.point);
		}
		Vector2 lookDirection = attacker.LookDirection;
		Vector2 vector2 = vector;
		vector2.x += lookDirection.x * (attacker.Width * 0.5f + 0.1f);
		float num2 = attacker.HeightWhileStanding * StandingHeightFactor;
		if ((bool)OnTopOfUnit(attacker, targets, vector, vector2, num2))
		{
			crouch = false;
			jump = false;
			turn = false;
			return 1f;
		}
		Vector2 shootPosition = vector2;
		shootPosition.y += num2;
		float num3 = TravelledDistance(lookDirection, shootPosition);
		float num4 = -1f;
		bool flag = crouch && attacker.CanCrouchNow();
		float num5 = attacker.HeightWhileCrouching * CrouchedHeightFactor;
		Vector2 shootPosition2 = vector2;
		shootPosition2.y += num5;
		if (flag)
		{
			if ((bool)OnTopOfUnit(attacker, targets, vector, vector2, num5))
			{
				crouch = true;
				jump = false;
				turn = false;
				return 1f;
			}
			num4 = TravelledDistance(lookDirection, shootPosition2);
		}
		bool flag2 = turn && !attacker.IsAirborn(true);
		Vector2 bottomShootPosition = vector;
		Vector2 lookDirection2 = -lookDirection;
		bottomShootPosition.x += lookDirection2.x * (attacker.Width * 0.5f + 0.1f);
		float num6 = -1f;
		if (flag2)
		{
			if ((bool)OnTopOfUnit(attacker, targets, vector, bottomShootPosition, num2))
			{
				crouch = false;
				jump = false;
				turn = true;
				return 1f;
			}
			num6 = TravelledDistance(lookDirection2, shootPosition);
		}
		float num7 = 5f / TravelVelocity;
		float num8 = Mathf.Max(Mathf.Max(num3, num4), num6) / TravelVelocity;
		for (int i = 0; i < targets.Count; i++)
		{
			Unit unit = targets[i];
			if (!(unit != attacker) || !unit.IsAlive)
			{
				continue;
			}
			Vector2 vector3 = unit.BottomPosition;
			bool flag3 = vector.x < vector3.x != lookDirection.x > 0f;
			if (flag3 && !flag2)
			{
				continue;
			}
			float num9 = ((!unit.IsCrouching()) ? unit.HeightWhileStanding : unit.HeightWhileCrouching);
			for (float num10 = 0f; num10 < num8 + num7; num10 += num7)
			{
				float num11 = num10 * TravelVelocity;
				float certainty;
				vector3 = unit.GetRandomPositionPrediction(num10 * predictFactor, out certainty);
				if (vector3.y <= shootPosition.y && shootPosition.y <= vector3.y + num9)
				{
					if (flag3)
					{
						if (flag2 && vector3.x < vector.x + lookDirection2.x * num11 != vector3.x < vector.x + lookDirection2.x * num6 && Mathf.Abs(vector3.x - vector.x) <= num6)
						{
							crouch = false;
							jump = false;
							turn = true;
							return certainty;
						}
					}
					else if (vector3.x < vector.x + lookDirection.x * num11 != vector3.x < vector.x + lookDirection.x * num3 && Mathf.Abs(vector3.x - vector.x) <= num3)
					{
						crouch = false;
						jump = false;
						turn = false;
						return certainty;
					}
				}
				if (flag && !flag3 && vector3.y <= shootPosition2.y && shootPosition2.y <= vector3.y + num9 && vector3.x < vector.x + lookDirection.x * num11 != vector3.x < vector.x + lookDirection.x * num4 && Mathf.Abs(vector3.x - vector.x) <= num4)
				{
					crouch = true;
					jump = false;
					turn = false;
					return certainty;
				}
			}
		}
		return result;
	}

	public float GetSwapScore(Unit attacker, List<Unit> targets)
	{
		float num = 0f;
		Vector2 vector = attacker.transform.position;
		for (int i = 0; i < targets.Count; i++)
		{
			Unit unit = targets[i];
			if (unit != attacker)
			{
				float num2 = Mathf.Clamp01((0f - Mathf.Abs(((Vector2)unit.BottomPosition).x - vector.x) + MaxRange) * 0.1f + 1f);
				if (num2 > num)
				{
					num = num2;
				}
			}
		}
		return num * Strength;
	}
}
