using System.Collections.Generic;
using UnityEngine;

public class EnergyWeaponAIInformation : ProjectileWeaponAIInformation
{
	public EnergyWeaponAIInformation(float range, float standingHeightFactor, float crouchedHeightFactor, float burstDamageTime, float fireDelay, float strength, bool longReload = false)
		: base(null, 0f, range, standingHeightFactor, crouchedHeightFactor, burstDamageTime, fireDelay, strength, false, longReload)
	{
	}

	private bool WorldBetweenGunAndTarget(Vector2 startPosition, Vector2 targetPosition)
	{
		Vector2 direction = targetPosition - startPosition;
		return Physics2D.Raycast(startPosition, direction, direction.magnitude, 1 << Data.WORLD_LAYER);
	}

	private bool TeslaHitAllowedForUnit(Vector2 startPosition, Vector2 finalPosition, Vector2 objectSize, Vector2 lookDirection)
	{
		Vector2 rhs = finalPosition - startPosition;
		float num = Vector2.Dot(lookDirection, rhs);
		if (num < 0f)
		{
			return false;
		}
		return !WorldBetweenGunAndTarget(startPosition, finalPosition + new Vector2(0f, objectSize.y / 2f)) || !WorldBetweenGunAndTarget(startPosition, finalPosition - new Vector2(0f, objectSize.y / 2f));
	}

	public override float GetAttackScore(Unit attacker, List<Unit> targets, float predictFactor, ref bool crouch, ref bool jump, ref bool turn)
	{
		Vector2 vector = attacker.transform.position;
		int num = Physics2D.OverlapCircleNonAlloc(vector, base.MaxRange, Master.colliderHits, attacker.EnemyLayerMask);
		crouch = false;
		jump = false;
		turn = false;
		for (int i = 0; i < num; i++)
		{
			Collider2D collider2D = Master.colliderHits[i];
			Unit component = collider2D.gameObject.GetComponent<Unit>();
			if (component != null && component != attacker && component.IsAlive && TeslaHitAllowedForUnit(vector, collider2D.transform.position, Misc.GetObjectSizeByCollider(collider2D.gameObject), attacker.LookDirection))
			{
				return 1f;
			}
		}
		return 0f;
	}
}
