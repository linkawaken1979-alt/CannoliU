using System.Collections.Generic;
using UnityEngine;

public class WeaponAIInformation : IWeaponAIInformation
{
	public float Strength { get; private set; }

	public float MinRange { get; private set; }

	public float MaxRange { get; private set; }

	public float MinHeight { get; private set; }

	public float MaxHeight { get; private set; }

	public float BurstDamageTime { get; private set; }

	public bool RequiresJump { get; private set; }

	public UnitType ChangeUnitType { get; set; }

	public float CooldownTime { get; private set; }

	public bool IsCloseRangeWeapon
	{
		get
		{
			return MaxRange <= 5f;
		}
	}

	public bool RequiresPreciseAttack
	{
		get
		{
			return false;
		}
	}

	public WeaponAIInformation(float minRange, float maxRange, float minHeight, float maxHeight, float burstDamageTime, bool requiresJump = false, float cooldownTime = 0f, float strength = 0f)
	{
		Strength = strength;
		MinRange = minRange;
		MaxRange = maxRange;
		MinHeight = minHeight;
		MaxHeight = maxHeight;
		BurstDamageTime = burstDamageTime;
		RequiresJump = requiresJump;
		CooldownTime = cooldownTime;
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
		if (target.TopPosition.y - bottomPosition.y < MinHeight || bottomPosition2.y - bottomPosition.y > MaxHeight)
		{
			return false;
		}
		return true;
	}

	public float GetAttackScore(Unit attacker, List<Unit> targets, float predictFactor, ref bool crouch, ref bool jump, ref bool turn)
	{
		float num = 0f;
		Vector2 vector = attacker.BottomPosition;
		float num2 = (MinRange + MaxRange) / 2f;
		float num3 = (MinHeight + MaxHeight) / 2f;
		for (int i = 0; i < targets.Count; i++)
		{
			Unit unit = targets[i];
			if (unit != attacker)
			{
				Vector2 vector2 = unit.BottomPosition;
				float num4 = Mathf.Clamp01((0f - Mathf.Abs(Mathf.Abs(vector2.x - vector.x) - num2) + num2) * 0.7f + 0.5f);
				num4 *= Mathf.Clamp01((0f - Mathf.Abs(Mathf.Abs(vector2.y - (vector.y + num3)) - num3 + num3)) * 0.2f + 1f);
				if (num4 > num)
				{
					num = num4;
				}
			}
		}
		return num * Strength;
	}

	public float GetSwapScore(Unit attacker, List<Unit> targets)
	{
		return 0f;
	}
}
