using System.Collections.Generic;
using UnityEngine;

public class AIChargerController : AIController
{
	private enum State
	{
		NOT_ALERTED = 0,
		GOING_FOR_TARGET = 1,
		START_CHARGE = 2,
		CHARGING = 3,
		START_RECOVER = 4,
		RECOVERING = 5,
		DONE = 6
	}

	private const float CHARGE_TIME = 2.1f;

	private const float RECOVERY_TIME = 1.5f;

	private State state;

	private bool chargeRight;

	private float chargeRemainingTime;

	private float recoverTime;

	private bool WorthCharging()
	{
		return Data.zombieChargingAttack.AIInformation.WorthTryingToAttack(controlledUnit, base.TargetEnemy) || (bool)Physics2D.Raycast(controlledUnit.transform.position, controlledUnit.LookDirection, 1f, 1 << Data.DESTRUCTABLE_COLLISION_LAYER);
	}

	private void ChargeUpdate()
	{
		if (controlledUnit == null || !controlledUnit.IsAlive)
		{
			ChangeState(State.DONE);
			return;
		}
		if (base.TargetEnemy != null && !FollowPath(base.TargetEnemy.BottomPosition) && HasPath())
		{
			WalkBlindlyTowardsTargetBehaviour(base.TargetEnemy.transform.position);
		}
		base.HorizontalMovement = ((!chargeRight) ? (-1f) : 1f);
		base.WantToFlip = false;
		if (base.TargetEnemy != null && !base.WantToJump)
		{
			JumpUpdate(base.HorizontalMovement, base.TargetEnemy.BottomPosition);
		}
		chargeRemainingTime -= Time.deltaTime;
		if (chargeRemainingTime < 0f)
		{
			ChangeState(State.START_RECOVER);
		}
	}

	private void CalculateChargePath()
	{
		float num = 0f;
		float num2 = 2.1f + 2f * controlledUnit.UnitType.MaxSpeed;
		LevelPath levelPath = controlledUnit.GetCurrentPath();
		Vector2 vector = base.TargetEnemy.BottomPosition;
		LevelPath levelPath2 = base.TargetEnemy.GetCurrentPath();
		if (levelPath2.GoRight != chargeRight && levelPath2.Inverse != null)
		{
			levelPath2 = levelPath2.Inverse;
		}
		List<LevelPath> list = new List<LevelPath>();
		LevelPathHelper levelPathHelper = null;
		if (levelPath.GoRight != chargeRight)
		{
			levelPath = levelPath.Inverse;
		}
		if (levelPath != null)
		{
			levelPathHelper = levelPath.destination;
			list.Add(levelPath);
			num += ((Vector2)controlledUnit.BottomPosition - levelPathHelper.CenterFloor).magnitude;
		}
		for (; num < num2; num += levelPath.Distance)
		{
			if (!(levelPathHelper != null))
			{
				break;
			}
			LevelPath levelPath3 = null;
			float num3 = float.PositiveInfinity;
			int num4 = -1;
			for (int i = 0; i < levelPathHelper.paths.Count; i++)
			{
				LevelPath levelPath4 = levelPathHelper.paths[i];
				if (levelPath4.GoRight == chargeRight)
				{
					LevelPathHelper destination = levelPath4.destination;
					int num5;
					if (levelPath4 == levelPath2)
					{
						num5 = 3;
					}
					else if (levelPath4.jumpAtEnd || levelPath4.noFloor)
					{
						Vector2 vector2 = destination.CenterFloor - levelPath4.source.CenterFloor;
						num5 = ((vector2.y < 1.2f || Mathf.Abs(vector2.x) > 3f) ? 1 : 0);
					}
					else
					{
						num5 = 1;
					}
					float num6 = Mathf.Abs(destination.CenterFloor.y - vector.y);
					if (num5 > num4 || (num5 == num4 && num6 < num3))
					{
						num4 = num5;
						num3 = num6;
						levelPath3 = levelPath4;
					}
				}
			}
			if (levelPath3 == null)
			{
				break;
			}
			levelPath = levelPath3;
			levelPathHelper = levelPath.destination;
			list.Add(levelPath);
		}
		pathsToFollow = list;
		pathIndex = 0;
	}

	private void NotAlertedUpdate()
	{
		if (controlledUnit == null || !controlledUnit.IsAlive)
		{
			ChangeState(State.DONE);
		}
		else if (controlledUnit.IsAlerted)
		{
			if (base.TargetEnemy == null)
			{
				ChangeState(State.RECOVERING);
			}
			else
			{
				ChangeState(State.GOING_FOR_TARGET);
			}
		}
		else if (base.TargetEnemy != null && base.TargetEnemy.IsAlive)
		{
			if (Mathf.Abs(base.TargetEnemy.transform.position.x - controlledUnit.transform.position.x) <= base.ControlledUnit.UnitType.AlertRange)
			{
				controlledUnit.Alert();
				ChangeState(State.GOING_FOR_TARGET);
			}
			else if (base.TargetEnemy.transform.position.x < controlledUnit.transform.position.x == controlledUnit.FacingRight)
			{
				Flip();
			}
		}
	}

	private void StartRecoverUpdate()
	{
		if (controlledUnit == null || !controlledUnit.IsAlive)
		{
			ChangeState(State.DONE);
			return;
		}
		base.HorizontalMovement = 0f;
		recoverTime -= Time.deltaTime;
		if (!controlledUnit.IsCharging())
		{
			ChangeState(State.RECOVERING);
		}
	}

	private void RecoverUpdate()
	{
		if (controlledUnit == null || !controlledUnit.IsAlive)
		{
			ChangeState(State.DONE);
			return;
		}
		base.HorizontalMovement = 0f;
		recoverTime -= Time.deltaTime;
		if (recoverTime < 0f && base.TargetEnemy != null && base.TargetEnemy.IsAlive)
		{
			base.WantToFlip = controlledUnit.transform.position.x < base.TargetEnemy.transform.position.x != controlledUnit.FacingRight;
			ChangeState(State.GOING_FOR_TARGET);
		}
	}

	private void GoingForTargetUpdate()
	{
		base.WantToAttack = false;
		if (controlledUnit == null || !controlledUnit.IsAlive)
		{
			ChangeState(State.DONE);
		}
		else if (base.TargetEnemy == null)
		{
			ChangeState(State.RECOVERING);
		}
		else if (!controlledUnit.IsAirborn(true) && WorthCharging())
		{
			ChangeState(State.START_CHARGE);
		}
		else
		{
			GoingForTargetBehaviour();
		}
	}

	public void StartChargeUpdate()
	{
		if (controlledUnit == null || !controlledUnit.IsAlive)
		{
			ChangeState(State.DONE);
		}
		else if (controlledUnit.IsCharging())
		{
			ChangeState(State.CHARGING);
		}
	}

	public override void Update()
	{
		if (state == State.NOT_ALERTED)
		{
			NotAlertedUpdate();
		}
		else if (state == State.START_RECOVER)
		{
			StartRecoverUpdate();
		}
		else if (state == State.RECOVERING)
		{
			RecoverUpdate();
		}
		else if (state == State.GOING_FOR_TARGET)
		{
			GoingForTargetUpdate();
		}
		else if (state == State.START_CHARGE)
		{
			StartChargeUpdate();
		}
		else if (state == State.CHARGING)
		{
			ChargeUpdate();
		}
		if (CanDoEnemySearch())
		{
			SearchTargetEnemy();
		}
	}

	private void ChangeState(State newState)
	{
		if (state == State.START_CHARGE)
		{
			controlledUnit.Charge(false);
		}
		else if (state == State.CHARGING)
		{
			controlledUnit.Charge(false);
		}
		else if (state == State.START_RECOVER)
		{
			controlledUnit.ChangeUnitType(Data.zombieChargerUnitType);
		}
		else if (state == State.RECOVERING)
		{
			controlledUnit.Alert(true);
		}
		switch (newState)
		{
		case State.DONE:
			base.HorizontalMovement = 0f;
			base.WantToAttack = false;
			break;
		case State.GOING_FOR_TARGET:
			CalculatePath();
			break;
		case State.START_CHARGE:
			chargeRight = base.TargetEnemy.transform.position.x > controlledUnit.transform.position.x;
			controlledUnit.Charge(true);
			break;
		case State.CHARGING:
			controlledUnit.Charge(true);
			chargeRemainingTime = 2.1f;
			controlledUnit.ChangeUnitType(Data.zombieChargingUnitType);
			CalculateChargePath();
			break;
		case State.START_RECOVER:
			recoverTime = 1.5f;
			controlledUnit.ResetAnimatorAlert();
			break;
		}
		state = newState;
	}
}
