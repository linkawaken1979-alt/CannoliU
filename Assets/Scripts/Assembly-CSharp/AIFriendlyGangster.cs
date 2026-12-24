using System.Collections.Generic;
using UnityEngine;

public class AIFriendlyGangster : AIController
{
	private enum MovementState
	{
		INITIAL = 0,
		GOING_TO_POSITION = 1,
		FOLLOWING = 2,
		COWARD = 3,
		FIGHTING = 4,
		DONE = 5
	}

	private const float TIME_BETWEEN_FOLLOWING_OR_NOT_CHECKS = 0.3f;

	private const float FORCE_FOLLOWING_DISTANCE = 4.4f;

	private const float START_FOLLOWING_DISTANCE = 3.1f;

	private const float STOP_FOLLOWING_DISTANCE = 2.4f;

	private const float TIME_BETWEEN_FOLLOW_CANDIDATES_CHECK = 0.5f;

	private const float TIME_BETWEEN_COWARD_CHECK = 0.3f;

	private MovementState movementState;

	private Unit followingUnit;

	private List<Unit> friendUnits;

	private float lastFollowingOrNotCheck = float.NegativeInfinity;

	private int lastFollowingOrNotFrameCheck = int.MinValue;

	private float lastFollowCandidateCheck = float.NegativeInfinity;

	private float lastCowardCheck = float.NegativeInfinity;

	private int lastFollowCandidateFrameCheck = int.MinValue;

	public override bool CanActivateTriggers
	{
		get
		{
			return false;
		}
	}

	protected override float ReflexTimeAfterActivation
	{
		get
		{
			return 0.2f;
		}
	}

	protected override float ReflexTimeBeforeDetonation
	{
		get
		{
			return 1.3f;
		}
	}

	protected override float ReflexTimeFromAllyBeforeDetonation
	{
		get
		{
			return 1.3f;
		}
	}

	public AIFriendlyGangster()
	{
		friendUnits = LevelGameState.Instance.GetHeroUnits();
		ChangeMovementState(MovementState.FOLLOWING);
	}

	public override void Update()
	{
		if (CanDoFollowCandidateCheck())
		{
			followingUnit = FindUnitToFollow();
		}
		else if (CanDoProjectileSearch())
		{
			if (CheckForProjectilesToDodge())
			{
				ChangeMovementState(MovementState.GOING_TO_POSITION);
				GoToPositionUpdate();
			}
		}
		else if (CanDoEnemySearch())
		{
			SearchTargetEnemy();
		}
		if (movementState == MovementState.FOLLOWING)
		{
			FollowingUpdate();
		}
		else if (movementState == MovementState.COWARD)
		{
			CowardUpdate();
		}
		else if (movementState == MovementState.FIGHTING)
		{
			FightingUpdate();
		}
		else if (movementState == MovementState.GOING_TO_POSITION)
		{
			GoToPositionUpdate();
		}
	}

	private void FollowingUpdate()
	{
		if (controlledUnit == null || !controlledUnit.IsAlive)
		{
			ChangeMovementState(MovementState.DONE);
			return;
		}
		if (CanDoCowardCheck() && WantToCoward())
		{
			ChangeMovementState(MovementState.COWARD);
			return;
		}
		AttackIfWorthIt();
		if (!CanFollowUnit(followingUnit))
		{
			followingUnit = FindUnitToFollow();
			if (followingUnit == null && !controlledUnit.IsAirborn(true))
			{
				ChangeMovementState(MovementState.FIGHTING);
			}
			return;
		}
		Vector2 vector = followingUnit.BottomPosition;
		CalculatePath(followingUnit.GetCurrentPath(), vector);
		if (CanDoFollowingOrNotCheck())
		{
			lastFollowingOrNotCheck = Time.timeSinceLevelLoad;
			lastFollowingOrNotFrameCheck = Time.frameCount;
			float num = PathDistance(vector);
			if (num <= 2.4f)
			{
				ChangeMovementState(MovementState.FIGHTING);
				return;
			}
		}
		if (!FollowPath(vector) && HasPath())
		{
			WalkBlindlyTowardsTargetBehaviour(vector);
		}
	}

	private bool CanDoCowardCheck()
	{
		return Time.timeSinceLevelLoad - lastCowardCheck >= 0.3f && !controlledUnit.IsAirborn(true);
	}

	private bool WantToCoward()
	{
		lastCowardCheck = Time.timeSinceLevelLoad;
		int enemyLayerMask = controlledUnit.EnemyLayerMask;
		Vector2 vector = controlledUnit.transform.position;
		Vector2 pointA = vector + new Vector2(2f, 1.5f);
		Vector2 pointB = vector - new Vector2(2f, 1.5f);
		if ((bool)Physics2D.OverlapArea(pointA, pointB, enemyLayerMask))
		{
			return true;
		}
		enemyLayerMask = (1 << Data.ZOMBIE_PROJECTILES_LAYER) | (1 << Data.GANGSTER_PROJECTILES_LAYER);
		if ((bool)Physics2D.OverlapCircle(vector, 3f, enemyLayerMask))
		{
			return true;
		}
		return false;
	}

	private void CowardUpdate()
	{
		if (controlledUnit == null || !controlledUnit.IsAlive)
		{
			ChangeMovementState(MovementState.DONE);
			return;
		}
		base.WantToCrouch = true;
		if (!CanDoCowardCheck() || WantToCoward())
		{
			return;
		}
		if (CanDoFollowingOrNotCheck())
		{
			lastFollowingOrNotCheck = Time.timeSinceLevelLoad;
			lastFollowingOrNotFrameCheck = Time.frameCount;
			float num = PathDistance(controlledUnit.BottomPosition);
			if (num >= 4.4f)
			{
				ChangeMovementState(MovementState.FOLLOWING);
				return;
			}
		}
		ChangeMovementState(MovementState.FIGHTING);
	}

	private void FightingUpdate()
	{
		if (controlledUnit == null || !controlledUnit.IsAlive)
		{
			ChangeMovementState(MovementState.DONE);
			return;
		}
		if (CanDoCowardCheck() && WantToCoward())
		{
			ChangeMovementState(MovementState.COWARD);
			return;
		}
		if (base.TargetEnemy != null && base.TargetEnemy.IsAlive)
		{
			base.WantToKick = false;
			base.WantToAttack = false;
			base.HorizontalMovement = 0f;
			if (!KickIfWorthIt() && !AttackAndOrCrouchIfWorthIt() && controlledUnit.FacingRight != controlledUnit.transform.position.x < base.TargetEnemy.transform.position.x)
			{
				base.WantToFlip = true;
			}
		}
		else
		{
			base.WantToKick = false;
			base.WantToAttack = false;
			base.HorizontalMovement = 0f;
		}
		if (CanDoFollowingOrNotCheck() && followingUnit != null)
		{
			lastFollowingOrNotCheck = Time.timeSinceLevelLoad;
			lastFollowingOrNotFrameCheck = Time.frameCount;
			Vector2 preciseTarget = followingUnit.BottomPosition;
			float num = PathDistance(preciseTarget);
			if (num >= 4.4f)
			{
				ChangeMovementState(MovementState.FOLLOWING);
				Update();
				return;
			}
			if (num >= 3.1f && (base.TargetEnemy == null || (!base.WantToKick && !base.WantToAttack)))
			{
				ChangeMovementState(MovementState.FOLLOWING);
				Update();
				return;
			}
		}
		if (followingUnit != null)
		{
			CalculatePath(followingUnit.GetCurrentPath(), followingUnit.BottomPosition);
		}
	}

	private void GoToPositionUpdate()
	{
		if (controlledUnit == null || !controlledUnit.IsAlive)
		{
			ChangeMovementState(MovementState.DONE);
			return;
		}
		base.WantToAttack = false;
		if (!MoveInTargetPointDirection())
		{
			base.HorizontalMovement = 0f;
			ChangeMovementState(MovementState.FIGHTING);
			Update();
		}
	}

	private bool CanDoFollowingOrNotCheck()
	{
		return Time.timeSinceLevelLoad - lastFollowingOrNotCheck >= 0.3f && !controlledUnit.IsAirborn(true) && Time.frameCount >= lastFollowingOrNotFrameCheck + 3;
	}

	private bool CanDoFollowCandidateCheck()
	{
		return Time.timeSinceLevelLoad - lastFollowCandidateCheck >= 0.5f && Time.frameCount >= lastFollowCandidateFrameCheck + 3;
	}

	private bool CanFollowUnit(Unit unit)
	{
		return unit != null && unit.IsAlive && (bool)unit;
	}

	private Unit FindUnitToFollow()
	{
		lastFollowCandidateCheck = Time.timeSinceLevelLoad;
		lastFollowCandidateFrameCheck = Time.frameCount;
		Unit result = null;
		float num = float.PositiveInfinity;
		for (int i = 0; i < friendUnits.Count; i++)
		{
			Unit unit = friendUnits[i];
			if (CanFollowUnit(unit))
			{
				float num2 = unit.DistanceToGoal();
				if (num2 < num)
				{
					num = num2;
					result = unit;
				}
			}
		}
		return result;
	}

	private bool KickIfWorthIt()
	{
		base.WantToKick = false;
		if (base.TargetEnemy != null && controlledUnit.KickWeaponAIInformation.WorthTryingToAttack(controlledUnit, base.TargetEnemy))
		{
			base.WantToKick = true;
		}
		return base.WantToKick;
	}

	private RaycastHit2D WillHitSomething(Vector2 bottomPosition, bool crouched, int layerMask, float cameraDifference)
	{
		float num = ((!crouched) ? controlledUnit.HeightWhileStanding : controlledUnit.HeightWhileCrouching);
		float num2 = ((!crouched) ? (num * 1.019f) : (num * 0.85f));
		Vector2 origin = controlledUnit.BottomPosition;
		origin.y += num2;
		Vector2 lookDirection = controlledUnit.LookDirection;
		float distance = Mathf.Max(0.5f, Mathf.Abs(controlledUnit.transform.position.x - CameraBehaviour.Instance.GetViewBoundaryLeftOrRight(lookDirection.x > 0f)) - cameraDifference);
		return Physics2D.Raycast(origin, controlledUnit.LookDirection, distance, layerMask);
	}

	private bool AttackAndOrCrouchIfWorthIt()
	{
		base.WantToAttack = false;
		base.WantToCrouch = false;
		int layerMask = controlledUnit.EnemyLayerMask | (1 << Data.DESTRUCTABLE_COLLISION_LAYER);
		Vector2 bottomPosition = controlledUnit.BottomPosition;
		RaycastHit2D raycastHit2D = WillHitSomething(bottomPosition, false, layerMask, 1f);
		Unit unit = ((!raycastHit2D) ? null : raycastHit2D.collider.GetComponent<Unit>());
		RaycastHit2D raycastHit2D2 = WillHitSomething(bottomPosition, true, layerMask, 1f);
		Unit unit2 = ((!raycastHit2D2) ? null : raycastHit2D2.collider.GetComponent<Unit>());
		if (unit != null)
		{
			base.WantToAttack = true;
			if (unit2 != null && Mathf.Abs(bottomPosition.x - raycastHit2D.point.x) * 0.9f - 0.2f > Mathf.Abs(bottomPosition.x - raycastHit2D2.point.x))
			{
				base.WantToCrouch = true;
			}
		}
		else if (unit2 != null)
		{
			base.WantToAttack = true;
			base.WantToCrouch = true;
		}
		return base.WantToAttack;
	}

	private bool AttackIfWorthIt()
	{
		base.WantToAttack = false;
		int layerMask = controlledUnit.EnemyLayerMask | (1 << Data.DESTRUCTABLE_COLLISION_LAYER);
		Vector2 bottomPosition = controlledUnit.BottomPosition;
		RaycastHit2D raycastHit2D = WillHitSomething(bottomPosition, false, layerMask, 3.5f);
		if ((bool)raycastHit2D)
		{
			Unit component = raycastHit2D.collider.GetComponent<Unit>();
			if (component != null)
			{
				base.WantToAttack = true;
			}
		}
		return base.WantToAttack;
	}

	private void ChangeMovementState(MovementState newMovementState)
	{
		if (movementState == MovementState.FIGHTING)
		{
			base.WantToKick = false;
			base.WantToAttack = false;
			base.WantToCrouch = false;
		}
		else if (movementState == MovementState.FOLLOWING)
		{
			base.WantToAttack = false;
		}
		else if (movementState == MovementState.COWARD)
		{
			base.WantToCrouch = false;
		}
		movementState = newMovementState;
	}
}
