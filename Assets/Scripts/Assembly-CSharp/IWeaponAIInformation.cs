using System.Collections.Generic;

public interface IWeaponAIInformation
{
	float BurstDamageTime { get; }

	bool RequiresJump { get; }

	UnitType ChangeUnitType { get; set; }

	float CooldownTime { get; }

	bool IsCloseRangeWeapon { get; }

	bool RequiresPreciseAttack { get; }

	float GetSwapScore(Unit attacker, List<Unit> targets);

	float GetAttackScore(Unit attacker, List<Unit> targets, float predictFactor, ref bool crouch, ref bool jump, ref bool turn);

	bool WorthTryingToAttack(Unit attacker, Unit target);
}
