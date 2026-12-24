using UnityEngine;

public class AIMovingEnemyController : AIController
{
	private enum State
	{
		NOT_ALERTED = 0,
		ROAMING = 1,
		GOING_FOR_TARGET = 2,
		DONE = 3
	}

	private State state;

	private bool tryToAvoidDangers;

	public AIMovingEnemyController(bool tryToAvoidDangers)
	{
		this.tryToAvoidDangers = tryToAvoidDangers;
	}

	public override void Update()
	{
		if (base.MoveToTargetPointRemainingTime > 0f)
		{
			MoveInTargetPointDirection();
		}
		else if (state == State.NOT_ALERTED)
		{
			NotAlertedUpdate();
		}
		else if (state == State.ROAMING)
		{
			RoamingUpdate();
		}
		else if (state == State.GOING_FOR_TARGET)
		{
			GoingForTargetUpdate();
		}
		if (CanDoEnemySearch())
		{
			SearchTargetEnemy();
		}
		else if (tryToAvoidDangers && CanDoProjectileSearch())
		{
			CheckForProjectilesToDodge();
		}
	}

	private void OnHPChange(Unit controlledUnit)
	{
		if (state == State.NOT_ALERTED)
		{
			ChangeState(State.GOING_FOR_TARGET);
		}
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
				ChangeState(State.ROAMING);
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

	private void RoamingUpdate()
	{
		if (controlledUnit == null || !controlledUnit.IsAlive)
		{
			ChangeState(State.DONE);
		}
		else if (base.TargetEnemy != null && base.TargetEnemy.IsAlive)
		{
			ChangeState(State.GOING_FOR_TARGET);
			GoingForTargetUpdate();
		}
		else
		{
			RoamingBehaviour();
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
			ChangeState(State.ROAMING);
		}
		else
		{
			GoingForTargetBehaviour();
		}
	}

	private void ChangeState(State newState)
	{
		switch (newState)
		{
		case State.ROAMING:
		{
			LevelPath currentPath = controlledUnit.GetCurrentPath();
			if (currentPath != null && currentPath.GoRight != controlledUnit.FacingRight && currentPath.Inverse != null)
			{
				controlledUnit.SetCurrentPath(currentPath.Inverse);
			}
			DelayNextMovementSwitch();
			break;
		}
		case State.GOING_FOR_TARGET:
			CalculatePath();
			break;
		case State.DONE:
			base.HorizontalMovement = 0f;
			base.WantToAttack = false;
			break;
		}
		state = newState;
	}
}
