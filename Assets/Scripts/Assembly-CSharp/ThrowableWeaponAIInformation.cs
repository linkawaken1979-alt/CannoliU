using System.Collections.Generic;
using UnityEngine;

public class ThrowableWeaponAIInformation : IWeaponAIInformation
{
	public class ThrowInfo
	{
		public float score;

		public float throwFactor;

		public WeaponType weaponType;

		public bool requiresCrouch;

		public bool requiresJump;

		public float moveForwardFactor;

		public float moveBackwardFactor;

		public float jumpFactor;
	}

	private ProjectileWeaponType projectileWeaponType;

	public float StandingHeightFactor { get; private set; }

	public float CrouchedHeightFactor { get; private set; }

	public float BurstDamageTime
	{
		get
		{
			return 0.2f;
		}
	}

	public float LinearDrag { get; private set; }

	public float Strength { get; private set; }

	public bool RequiresJump
	{
		get
		{
			return false;
		}
	}

	public UnitType ChangeUnitType { get; set; }

	public float CooldownTime
	{
		get
		{
			return 0.3f;
		}
	}

	public bool IsCloseRangeWeapon
	{
		get
		{
			return false;
		}
	}

	private ProjectileLaunchType ProjectileLaunchType
	{
		get
		{
			return projectileWeaponType.ProjectileLaunchType;
		}
	}

	public bool RequiresPreciseAttack
	{
		get
		{
			return true;
		}
	}

	public ThrowableWeaponAIInformation(ProjectileWeaponType projectileWeaponType, float linearDrag)
	{
		this.projectileWeaponType = projectileWeaponType;
		LinearDrag = linearDrag;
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
		return true;
	}

	public float GetSwapScore(Unit attacker, List<Unit> targets)
	{
		return 0f;
	}

	public float GetAttackScore(Unit attacker, List<Unit> targets, float predictFactor, ref bool crouch, ref bool jump, ref bool turn)
	{
		Debug.LogWarning("Use GetAttackScore(Unit attacker, List<Unit> targets, ThrowInfo throwInfo) instead of this function.");
		return 0f;
	}

	public float GetAttackScore(Unit attacker, List<Unit> targets, float predictFactor, ThrowInfo throwInfo)
	{
		bool facingRight = attacker.FacingRight;
		UnitType unitType = attacker.UnitType;
		ProjectileType projectileType = ProjectileLaunchType.ProjectileType;
		Vector2 launchVelocity = ProjectileLaunchType.GetLaunchVelocity(0f);
		Vector2 launchVelocity2 = ProjectileLaunchType.GetLaunchVelocity(1f);
		Vector2 throwPosition = attacker.GetThrowPosition();
		Vector2 crouchThrowPosition = attacker.GetCrouchThrowPosition();
		Vector2 vector = throwPosition;
		vector.y += (0.4333f * unitType.FallSpeedFactor * Physics2D.gravity.y / 2f + unitType.JumpVelocity) * 0.4333f;
		if (attacker.IsAirborn(true))
		{
			float num = (0.4333f * unitType.FallSpeedFactor * Physics2D.gravity.y / 2f + attacker.Velocity.y) * 0.4333f;
			throwPosition.y += num;
		}
		float explosionRange = projectileType.ExplosionRange;
		float num2 = 5f;
		float num3 = explosionRange + 0.5f;
		for (float num4 = 0f; num4 < num2; num4++)
		{
			float num5 = Random.Range(num4, num2 + 1f) / num2;
			Vector2 startVelocity = (launchVelocity2 - launchVelocity) * num5 + launchVelocity;
			if (!facingRight)
			{
				startVelocity.x *= -1f;
			}
			float value = Random.value;
			bool flag = value < 0.125f;
			bool flag2 = !flag && value < 0.2f;
			flag = flag && attacker.CanJumpNow() && !Physics.Linecast(throwPosition, vector, (1 << Data.WORLD_LAYER) | (1 << Data.DESTRUCTABLE_COLLISION_LAYER));
			flag2 = flag2 && attacker.CanCrouchNow();
			float timeUntilExplosion = projectileType.LifeTime;
			Vector2 vector2 = (flag ? vector : ((!flag2) ? throwPosition : crouchThrowPosition));
			bool flag3 = true;
			Vector2 explosionPosition;
			if (projectileType.HasLifeTime)
			{
				explosionPosition = PredictGrenadeExplosion(vector2, startVelocity, projectileType.LifeTime + num5 * projectileType.ExtraLaunchLifeTime);
			}
			else
			{
				flag3 = PredictMolotovExplosion(vector2, startVelocity, out explosionPosition, out timeUntilExplosion);
			}
			if (!flag3 || !((explosionPosition - vector2).sqrMagnitude > num3 * num3))
			{
				continue;
			}
			for (int i = 0; i < targets.Count; i++)
			{
				Unit unit = targets[i];
				if (!(unit != attacker))
				{
					continue;
				}
				float certainty;
				Vector2 randomPositionPrediction = unit.GetRandomPositionPrediction(Mathf.Max(0f, timeUntilExplosion - 0.25f) * predictFactor, out certainty);
				float num6 = 1f;
				randomPositionPrediction = randomPositionPrediction * num6 + (1f - num6) * (Vector2)unit.transform.position;
				float magnitude = (explosionPosition - randomPositionPrediction).magnitude;
				if (magnitude < explosionRange && explosionPosition.y < randomPositionPrediction.y + unit.Height / 2f && magnitude * magnitude < (randomPositionPrediction - vector2).sqrMagnitude)
				{
					float num7 = (1f - magnitude / explosionRange) * (flag2 ? 0.75f : ((!flag) ? 1f : 0.3f)) / timeUntilExplosion;
					if (throwInfo.score < num7)
					{
						throwInfo.score = num7;
						throwInfo.requiresCrouch = flag2;
						throwInfo.requiresJump = flag;
						throwInfo.throwFactor = num5;
						throwInfo.weaponType = projectileWeaponType;
					}
				}
			}
		}
		return throwInfo.score;
	}

	private Vector2 PredictGrenadeExplosion(Vector2 startPosition, Vector2 startVelocity, float lifeTime)
	{
		Vector2 vector = startPosition;
		int num = Mathf.CeilToInt(lifeTime / 0.3f);
		float num2 = lifeTime / (float)num;
		Vector2 vector2 = startVelocity;
		Vector2 vector3 = vector;
		float num3 = 0f;
		for (int i = 0; i < num; i++)
		{
			Vector2 finalVelocity;
			vector3 = Misc.FuturePosition(vector, vector2, Physics2D.gravity, 0.5f, num2, Time.fixedDeltaTime, out finalVelocity);
			RaycastHit2D raycastHit2D = Physics2D.Linecast(vector, vector3, (1 << Data.WORLD_LAYER) | (1 << Data.DESTRUCTABLE_COLLISION_LAYER));
			if ((bool)raycastHit2D)
			{
				Vector2 point = raycastHit2D.point;
				float num4 = Mathf.Clamp01(num3 / num2);
				Vector2 vector4 = (1f - num4) * vector2 + num4 * finalVelocity;
				num3 += ((!(Mathf.Abs(vector2.x) > 0.01f)) ? Misc.FallTime(vector2.y, vector.y - point.y, Physics2D.gravity.y, Time.fixedDeltaTime) : ((vector.x - point.x) / vector2.x));
				vector = point * 0.995f + vector * 0.005f;
				vector2 = (vector4 - 2f * Vector2.Dot(vector4, raycastHit2D.normal) * raycastHit2D.normal) * 0.4f;
			}
			else
			{
				vector = vector3;
				vector2 = finalVelocity;
				num3 += num2;
			}
		}
		return vector3;
	}

	private bool PredictMolotovExplosion(Vector2 startPosition, Vector2 startVelocity, out Vector2 explosionPosition, out float timeUntilExplosion)
	{
		Vector2 vector = startPosition;
		Vector2 vector2 = startVelocity;
		Vector2 vector3 = vector;
		timeUntilExplosion = 0f;
		for (int i = 0; i < 8; i++)
		{
			Vector2 finalVelocity;
			vector3 = Misc.FuturePosition(vector, vector2, Physics2D.gravity, 0.5f, 0.4f, Time.fixedDeltaTime, out finalVelocity);
			RaycastHit2D raycastHit2D = Physics2D.Linecast(vector, vector3, (1 << Data.WORLD_LAYER) | (1 << Data.DESTRUCTABLE_COLLISION_LAYER) | (1 << Data.WATER_LAYER));
			if ((bool)raycastHit2D)
			{
				if (raycastHit2D.collider.gameObject.layer == Data.WATER_LAYER)
				{
					explosionPosition = raycastHit2D.point;
					return false;
				}
				Vector2 point = raycastHit2D.point;
				float num = ((!(Mathf.Abs(vector2.x) > 0.01f)) ? Misc.FallTime(vector2.y, vector.y - point.y, Physics2D.gravity.y, Time.fixedDeltaTime) : ((vector.x - point.x) / vector2.x));
				timeUntilExplosion += num;
				Vector2 normal = raycastHit2D.normal;
				if (raycastHit2D.normal.y >= Data.CHARACTER_MIN_NORMAL_Y)
				{
					explosionPosition = raycastHit2D.point;
					return true;
				}
				float num2 = Mathf.Clamp01(num / 0.4f);
				Vector2 vector4 = (1f - num2) * vector2 + num2 * finalVelocity;
				vector = point * 0.995f + vector * 0.005f;
				vector2 = (vector4 - 2f * Vector2.Dot(vector4, normal) * normal) * 0.01f;
			}
			else
			{
				vector = vector3;
				vector2 = finalVelocity;
				timeUntilExplosion += 0.4f;
			}
		}
		explosionPosition = vector;
		return false;
	}
}
