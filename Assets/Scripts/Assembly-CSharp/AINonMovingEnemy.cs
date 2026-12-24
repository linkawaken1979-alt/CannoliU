using UnityEngine;

public class AINonMovingEnemy : AIController
{
	public override void Update()
	{
		if (CanDoEnemySearch())
		{
			SearchTargetEnemy();
		}
		if (!(base.TargetEnemy != null))
		{
			return;
		}
		IWeaponAIInformation kickWeaponAIInformation = controlledUnit.KickWeaponAIInformation;
		if (kickWeaponAIInformation != null && kickWeaponAIInformation.WorthTryingToAttack(controlledUnit, base.TargetEnemy))
		{
			base.WantToKick = true;
			return;
		}
		Vector2 preciseGoal = base.TargetEnemy.BottomPosition;
		CalculatePath(base.TargetEnemy.GetCurrentPath(), preciseGoal);
		if (HasPath() && pathIndex < pathsToFollow.Count - 1)
		{
			LevelPath levelPath = pathsToFollow[pathIndex];
			if (levelPath.GoRight != controlledUnit.FacingRight && CanDoGoingForTargetMovementSwitch())
			{
				Flip();
			}
		}
		else if (controlledUnit.transform.position.x < base.TargetEnemy.transform.position.x != controlledUnit.FacingRight && CanDoGoingForTargetMovementSwitch())
		{
			Flip();
		}
	}
}
