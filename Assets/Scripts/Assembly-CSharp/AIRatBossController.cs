using System.Collections;
using UnityEngine;

public class AIRatBossController : AIController
{
	private enum State
	{
		INITIAL = 0,
		SPITTING = 1,
		WALKING_ON_FLOOR = 2,
		JUMP_TO_PLATFORM = 3,
		PREPARE_ATTACK_JUMP_TO_PLATFORM = 4,
		MOVE_UPPER_PATH = 5,
		JUMP_TO_FLOOR = 6,
		PREPARE_ATTACK_JUMP_TO_FLOOR = 7,
		ATTACK_JUMP_TO_PLATFORM = 8,
		ATTACK_JUMP_TO_FLOOR = 9
	}

	private enum PositionState
	{
		ON_PLATFORM = 0,
		ON_BOXES = 1,
		BOTTOM = 2
	}

	private enum AggressionState
	{
		AGGRESSIVE = 0,
		AVOIDING = 1
	}

	private State state;

	private AggressionState aggressionState = AggressionState.AVOIDING;

	private int platformIndex = -1;

	private bool goRight;

	private Vector2 left;

	private Vector2 right;

	private Vector2[] platformCenters;

	private Vector2[] boxCenters;

	private Vector2[] belowBoxes;

	private float remainingTimeUntilJump;

	private Vector2 jumpTarget;

	private float jumpVelocity;

	private float timeUntilAvoiding;

	private float remainingRecoverTime;

	private int spitVariation;

	private float lastLowSpit;

	private float lastHighSpit;

	private bool endHigh;

	public AIRatBossController()
	{
		RatBossLevelInfo ratBossLevelInfo = Object.FindObjectOfType<RatBossLevelInfo>();
		left = ratBossLevelInfo.left.position;
		right = ratBossLevelInfo.right.position;
		boxCenters = new Vector2[ratBossLevelInfo.boxesCentersLeftToRight.Length];
		for (int i = 0; i < boxCenters.Length; i++)
		{
			boxCenters[i] = ratBossLevelInfo.boxesCentersLeftToRight[i].position;
		}
		belowBoxes = ratBossLevelInfo.boxesFloorsBeneath;
		platformCenters = new Vector2[ratBossLevelInfo.platformCentersLeftToRight.Length];
		for (int j = 0; j < platformCenters.Length; j++)
		{
			platformCenters[j] = ratBossLevelInfo.platformCentersLeftToRight[j].position;
		}
		endHigh = false;
		lastLowSpit = -2000f;
		lastHighSpit = -1000f;
	}

	public override void Update()
	{
		switch (aggressionState)
		{
		case AggressionState.AGGRESSIVE:
			UpdateAggressive();
			break;
		case AggressionState.AVOIDING:
			UpdateAvoiding();
			break;
		}
		switch (state)
		{
		case State.INITIAL:
			ChangeState(State.WALKING_ON_FLOOR);
			break;
		case State.WALKING_ON_FLOOR:
			UpdateWalkingOnFloor();
			break;
		case State.ATTACK_JUMP_TO_PLATFORM:
			UpdateAttackJumpToPlatform();
			break;
		case State.JUMP_TO_PLATFORM:
			UpdateJumpToPlatform();
			break;
		case State.PREPARE_ATTACK_JUMP_TO_PLATFORM:
			UpdatePrepareAttackJumpToPlatform();
			break;
		case State.MOVE_UPPER_PATH:
			UpdateMoveUpperPath();
			break;
		case State.JUMP_TO_FLOOR:
			UpdateJumpToFloor();
			break;
		case State.PREPARE_ATTACK_JUMP_TO_FLOOR:
			UpdatePrepareJumpToFloor();
			break;
		case State.ATTACK_JUMP_TO_FLOOR:
			UpdateJumpToFloor();
			break;
		case State.SPITTING:
			UpdateSpitting();
			break;
		}
		if (!controlledUnit.IsAirborn(false))
		{
			controlledUnit.SetAnimationTrigger(Data.ANIMATOR_LAND_PARAMETER);
		}
	}

	private void UpdateAggressive()
	{
		timeUntilAvoiding -= Time.deltaTime;
		if (timeUntilAvoiding <= 0f)
		{
			ChangeAggressionState(AggressionState.AVOIDING);
		}
	}

	private void UpdateAvoiding()
	{
	}

	private void UpdateWalkingOnFloor()
	{
		if (WorthTryingToKick())
		{
			base.WantToKick = true;
			base.HorizontalMovement = 0f;
			return;
		}
		base.WantToKick = false;
		base.HorizontalMovement = ((!goRight) ? (-1f) : 1f);
		float x = controlledUnit.transform.position.x;
		if (aggressionState == AggressionState.AGGRESSIVE && base.TargetEnemy != null && base.TargetEnemy.IsAlive)
		{
			int num;
			int boxesIndex;
			if (GetPositionState(base.TargetEnemy.BottomPosition, out num, out boxesIndex) == PositionState.ON_PLATFORM)
			{
				Vector2 target = platformCenters[num];
				float preciseStartVelocity;
				if (((!goRight) ? (target.x - x < 1.2f) : (target.x - x > 1.2f)) && controlledUnit.CanMakePreciseJumpAttackNow(target, false, out preciseStartVelocity) && ((num != 0 && num != platformCenters.Length - 1) || preciseStartVelocity < 13f))
				{
					platformIndex = num;
					jumpTarget = target;
					jumpVelocity = Mathf.Max(14f, preciseStartVelocity);
					ChangeState(State.PREPARE_ATTACK_JUMP_TO_PLATFORM);
					return;
				}
				if (goRight)
				{
					if (x - controlledUnit.UnitType.DeadZone > base.TargetEnemy.transform.position.x)
					{
						goRight = false;
					}
				}
				else if (x + controlledUnit.UnitType.DeadZone < base.TargetEnemy.transform.position.x)
				{
					goRight = true;
				}
			}
			else if (x < left.x)
			{
				goRight = true;
			}
			else if (x > right.x)
			{
				goRight = false;
			}
		}
		if (aggressionState != AggressionState.AVOIDING)
		{
			return;
		}
		if (endHigh)
		{
			if (controlledUnit.CanJumpNow())
			{
				int num2 = (goRight ? (platformCenters.Length - 1) : 0);
				Vector2 target2 = platformCenters[num2];
				float preciseStartVelocity2;
				if (controlledUnit.CanMakePreciseJumpNow(target2, out preciseStartVelocity2) && preciseStartVelocity2 < 12.1f)
				{
					jumpTarget = target2;
					jumpVelocity = preciseStartVelocity2;
					platformIndex = num2;
					NewJumpTarget(target2, preciseStartVelocity2 / controlledUnit.UnitType.JumpVelocity);
					ChangeState(State.JUMP_TO_PLATFORM);
				}
			}
		}
		else
		{
			if (controlledUnit.IsAirborn(false))
			{
				return;
			}
			if (goRight)
			{
				if (x >= right.x)
				{
					ChangeToSpitState();
				}
			}
			else if (x <= left.x)
			{
				ChangeToSpitState();
			}
		}
	}

	private void UpdateJumpToPlatform()
	{
		if (!FollowPlan())
		{
			if (base.TargetEnemy == null && !RandomDefaultTargetEnemy())
			{
				ChangeState(State.WALKING_ON_FLOOR);
			}
			else if (platformIndex == 0 || platformIndex == platformCenters.Length - 1)
			{
				ChangeToSpitState();
			}
			else
			{
				ChangeState(State.MOVE_UPPER_PATH);
			}
		}
	}

	private void UpdatePrepareAttackJumpToPlatform()
	{
		if (!controlledUnit.IsKicking)
		{
			remainingTimeUntilJump -= Time.deltaTime;
			if (remainingTimeUntilJump <= 0f && controlledUnit.CanJumpNow())
			{
				NewJumpAttackTarget(jumpTarget, jumpVelocity);
				ChangeState(State.ATTACK_JUMP_TO_PLATFORM);
			}
		}
	}

	private void UpdateAttackJumpToPlatform()
	{
		if (!FollowPlan())
		{
			base.HorizontalMovement = 0f;
			if (base.TargetEnemy == null && !RandomDefaultTargetEnemy())
			{
				ChangeState(State.WALKING_ON_FLOOR);
			}
			else
			{
				ChangeState(State.MOVE_UPPER_PATH);
			}
		}
	}

	private void UpdatePrepareJumpToFloor()
	{
		remainingTimeUntilJump -= Time.deltaTime;
		if (remainingTimeUntilJump <= 0f && controlledUnit.CanJumpNow())
		{
			NewJumpAttackTarget(jumpTarget, jumpVelocity);
			ChangeState(State.ATTACK_JUMP_TO_FLOOR);
		}
	}

	private void UpdateMoveUpperPath()
	{
		base.HorizontalMovement = 0f;
		if (remainingRecoverTime <= 0.5f && WorthTryingToKick() && (controlledUnit.CanKickNow() || controlledUnit.IsKicking))
		{
			base.WantToKick = true;
			return;
		}
		if (!controlledUnit.IsKicking)
		{
			remainingRecoverTime -= Time.deltaTime;
		}
		base.WantToKick = false;
		if (!(remainingRecoverTime <= 0f) || controlledUnit.IsKicking)
		{
			return;
		}
		if (!HasEnemies(goRight))
		{
			if (aggressionState == AggressionState.AVOIDING)
			{
				if (GetPositionState(controlledUnit.BottomPosition, out platformIndex) != PositionState.ON_PLATFORM)
				{
					ChangeState(State.WALKING_ON_FLOOR);
					return;
				}
				if (!endHigh)
				{
					if ((!goRight) ? (platformIndex < platformCenters.Length - 2) : (platformIndex > 1))
					{
						if (controlledUnit.CanJumpNow())
						{
							Vector2 target = ((!goRight) ? left : right);
							float preciseStartVelocity;
							if (controlledUnit.CanMakePreciseJumpNow(target, out preciseStartVelocity))
							{
								NewJumpTarget(target, Mathf.Max(7f, preciseStartVelocity) / controlledUnit.UnitType.JumpVelocity);
								ChangeState(State.JUMP_TO_FLOOR);
							}
							else
							{
								NewJumpTarget(target, 1f);
								ChangeState(State.JUMP_TO_FLOOR);
							}
						}
					}
					else
					{
						ChangeState(State.WALKING_ON_FLOOR);
					}
					return;
				}
				if (platformIndex == 0 || platformIndex == platformCenters.Length - 1)
				{
					ChangeToSpitState();
					return;
				}
			}
			else
			{
				goRight = !goRight;
			}
		}
		if (base.TargetEnemy != null && base.TargetEnemy.IsAlive)
		{
			int num;
			int boxesIndex;
			PositionState positionState = GetPositionState(base.TargetEnemy.BottomPosition, out num, out boxesIndex);
			float preciseStartVelocity2;
			if (positionState == PositionState.ON_BOXES && GetPositionState(controlledUnit.BottomPosition, out platformIndex) == PositionState.ON_PLATFORM && (boxesIndex == 1 || (platformIndex != 1 && platformIndex != 2) || LevelGameState.Instance.DifficultyType.ToughAI) && (platformIndex == boxesIndex || platformIndex - 1 == boxesIndex) && controlledUnit.CanMakePreciseJumpAttackNow(belowBoxes[boxesIndex], false, out preciseStartVelocity2))
			{
				jumpTarget = belowBoxes[boxesIndex];
				jumpVelocity = Mathf.Max(8f, preciseStartVelocity2);
				ChangeAggressionState(AggressionState.AVOIDING);
				ChangeState(State.PREPARE_ATTACK_JUMP_TO_FLOOR);
				return;
			}
		}
		UseUpperPath();
	}

	private bool IsOnOuterPlatform()
	{
		int num;
		return GetPositionState(controlledUnit.BottomPosition, out num) == PositionState.ON_PLATFORM && (num == 0 || num == platformCenters.Length - 1);
	}

	private void UpdateJumpToFloor()
	{
		if (!FollowPlan())
		{
			base.HorizontalMovement = 0f;
			ChangeState(State.WALKING_ON_FLOOR);
		}
	}

	private void UpdateSpitting()
	{
	}

	private void UseUpperPath()
	{
		int num = -1;
		Vector2 vector = controlledUnit.BottomPosition;
		if (goRight)
		{
			int num2 = platformCenters.Length - 1;
			while (num2 >= 0)
			{
				Vector2 vector2 = platformCenters[num2];
				if (vector.x < vector2.x - 2f)
				{
					num = num2;
					num2--;
					continue;
				}
				break;
			}
		}
		else
		{
			for (int i = 0; i < platformCenters.Length; i++)
			{
				Vector2 vector3 = platformCenters[i];
				if (vector.x > vector3.x + 2f)
				{
					num = i;
					continue;
				}
				break;
			}
		}
		if (num >= 0)
		{
			Vector2 target = platformCenters[num];
			float preciseStartVelocity;
			if (controlledUnit.CanMakePreciseJumpAttackNow(target, false, out preciseStartVelocity))
			{
				if (!controlledUnit.CanJumpNow())
				{
					base.HorizontalMovement = 0f;
					return;
				}
				NewJumpAttackTarget(target, preciseStartVelocity);
				ChangeState(State.ATTACK_JUMP_TO_PLATFORM);
			}
			else
			{
				base.HorizontalMovement = ((!goRight) ? (-1f) : 1f);
			}
		}
		else
		{
			goRight = !goRight;
			ChangeAggressionState(AggressionState.AVOIDING);
			ChangeState(State.WALKING_ON_FLOOR);
		}
	}

	private IEnumerator DoSpitAttack()
	{
		base.HorizontalMovement = 0f;
		controlledUnit.ChangeVariation(spitVariation);
		switch (spitVariation)
		{
		case 0:
			controlledUnit.ChangeWeaponInstantly(Data.ratBossSpitWeaponType, false);
			break;
		case 1:
			controlledUnit.ChangeWeaponInstantly(Data.ratBossSpitWeaponType, false);
			break;
		case 2:
			controlledUnit.ChangeWeaponInstantly(Data.ratBossVomitWeaponType, false);
			break;
		case 3:
			controlledUnit.ChangeWeaponInstantly(Data.ratBossVomitWeaponType, false);
			break;
		}
		base.WantToAttack = true;
		while (!controlledUnit.IsAttacking)
		{
			yield return null;
		}
		yield return new WaitForSeconds(1f);
		base.WantToAttack = false;
		yield return new WaitForSeconds(4f);
		controlledUnit.ChangeWeaponInstantly(Data.ratBossJumpAttack, false);
		ChangeAggressionState(AggressionState.AGGRESSIVE);
		if (GetPositionState(controlledUnit.BottomPosition, out platformIndex) == PositionState.ON_PLATFORM)
		{
			ChangeState(State.MOVE_UPPER_PATH);
		}
		else
		{
			ChangeState(State.WALKING_ON_FLOOR);
		}
	}

	private bool HasEnemies(bool right)
	{
		float x = controlledUnit.transform.position.x;
		for (int i = 0; i < base.DefaultTargetEnemies.Count; i++)
		{
			Unit unit = base.DefaultTargetEnemies[i];
			if (unit != null && unit.IsAlive && unit.transform.position.x > x == right)
			{
				return true;
			}
		}
		return false;
	}

	private void TrackEnemies(out bool left, out bool right, out bool leftPlatform, out bool rightPlatform, out bool onBoxes)
	{
		left = false;
		right = false;
		leftPlatform = false;
		rightPlatform = false;
		onBoxes = false;
		float x = controlledUnit.transform.position.x;
		for (int i = 0; i < base.DefaultTargetEnemies.Count; i++)
		{
			Unit unit = base.DefaultTargetEnemies[i];
			if (!(unit != null) || !unit.IsAlive)
			{
				continue;
			}
			Vector2 position = unit.transform.position;
			int num;
			int boxesIndex;
			PositionState positionState = GetPositionState(position, out num, out boxesIndex);
			if (positionState == PositionState.ON_BOXES)
			{
				onBoxes = true;
			}
			if (position.x > x)
			{
				if (positionState == PositionState.ON_PLATFORM)
				{
					rightPlatform = true;
				}
				right = true;
			}
			else
			{
				left = true;
				if (positionState == PositionState.ON_PLATFORM)
				{
					leftPlatform = true;
				}
			}
		}
	}

	private bool WorthTryingToKick()
	{
		for (int i = 0; i < base.DefaultTargetEnemies.Count; i++)
		{
			Unit unit = base.DefaultTargetEnemies[i];
			if (unit != null && unit.IsAlive && controlledUnit.KickWeaponAIInformation.WorthTryingToAttack(controlledUnit, unit))
			{
				return true;
			}
		}
		return false;
	}

	private PositionState GetPositionState(Vector2 position, out int platformIndex)
	{
		platformIndex = -1;
		float num = Misc.ClosestSqrDistanceLinePieceToPoint(left, right, position);
		PositionState result = PositionState.BOTTOM;
		float num2 = num;
		for (int i = 0; i < platformCenters.Length; i++)
		{
			num = (platformCenters[i] - position).sqrMagnitude;
			if (num < num2)
			{
				result = PositionState.ON_PLATFORM;
				num2 = num;
				platformIndex = i;
			}
		}
		return result;
	}

	private PositionState GetPositionState(Vector2 position, out int platformIndex, out int boxesIndex)
	{
		platformIndex = -1;
		boxesIndex = -1;
		float num = Misc.ClosestSqrDistanceLinePieceToPoint(left, right, position);
		PositionState result = PositionState.BOTTOM;
		float num2 = num;
		for (int i = 0; i < boxCenters.Length; i++)
		{
			num = (position - boxCenters[i]).sqrMagnitude;
			if (num < num2)
			{
				result = PositionState.ON_BOXES;
				num2 = num;
				boxesIndex = i;
			}
		}
		for (int j = 0; j < platformCenters.Length; j++)
		{
			num = (platformCenters[j] - position).sqrMagnitude;
			if (num < num2)
			{
				result = PositionState.ON_PLATFORM;
				num2 = num;
				platformIndex = j;
			}
		}
		return result;
	}

	private void ChangeAggressionState(AggressionState newAggressionState)
	{
		if (newAggressionState == AggressionState.AGGRESSIVE)
		{
			timeUntilAvoiding = Random.Range(8f, 12f);
		}
		aggressionState = newAggressionState;
	}

	private void ChangeToSpitState()
	{
		goRight = !goRight;
		base.WantToFlip = controlledUnit.FacingRight != goRight;
		base.HorizontalMovement = 0f;
		spitVariation = 2 * Random.Range(0, 2);
		if (endHigh)
		{
			spitVariation++;
			lastHighSpit = Time.timeSinceLevelLoad;
		}
		else
		{
			lastLowSpit = Time.timeSinceLevelLoad;
		}
		endHigh = lastLowSpit - lastHighSpit > Random.Range(-50f, 50f);
		ChangeState(State.SPITTING);
	}

	private void ChangeState(State newState)
	{
		switch (state)
		{
		case State.JUMP_TO_FLOOR:
			controlledUnit.ChangeUnitType(Data.ratBossUnitType);
			break;
		case State.ATTACK_JUMP_TO_FLOOR:
			controlledUnit.ChangeUnitType(Data.ratBossUnitType);
			break;
		}
		switch (newState)
		{
		case State.WALKING_ON_FLOOR:
			RandomDefaultTargetEnemy();
			break;
		case State.PREPARE_ATTACK_JUMP_TO_PLATFORM:
			base.HorizontalMovement = 0f;
			base.WantToFlip = jumpTarget.x > controlledUnit.transform.position.x != controlledUnit.FacingRight;
			remainingTimeUntilJump = 0.9f;
			controlledUnit.ChangeVariation(1);
			controlledUnit.JumpAttackStart();
			break;
		case State.MOVE_UPPER_PATH:
			remainingRecoverTime = 1f;
			break;
		case State.SPITTING:
			controlledUnit.StartCoroutine(DoSpitAttack());
			break;
		case State.PREPARE_ATTACK_JUMP_TO_FLOOR:
			base.HorizontalMovement = 0f;
			base.WantToFlip = jumpTarget.x > controlledUnit.transform.position.x != controlledUnit.FacingRight;
			remainingTimeUntilJump = 0.9f;
			controlledUnit.ChangeVariation(0);
			controlledUnit.JumpAttackStart();
			break;
		case State.JUMP_TO_FLOOR:
			controlledUnit.ChangeUnitType(Data.ratBossIgnoreOneWayUnitType);
			break;
		case State.ATTACK_JUMP_TO_FLOOR:
			controlledUnit.ChangeUnitType(Data.ratBossIgnoreOneWayUnitType);
			break;
		}
		state = newState;
	}
}
