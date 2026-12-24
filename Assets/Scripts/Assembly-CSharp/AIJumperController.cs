using UnityEngine;

public class AIJumperController : AIController
{
	private enum State
	{
		NOT_ALERTED = 0,
		ROAMING = 1,
		GOING_FOR_TARGET = 2,
		DONE = 3
	}

	private const float JUMP_DELAYS = 0.2f;

	private State state;

	private float chargingForJump;

	public override void Update()
	{
		base.WantToJump = false;
		if (state == State.NOT_ALERTED)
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
		if (base.WantToAttack)
		{
			return;
		}
		if (!controlledUnit.IsAirborn(true))
		{
			chargingForJump += Time.deltaTime;
			if (chargingForJump > 0.2f)
			{
				chargingForJump = 0f;
				base.WantToJump = true;
			}
		}
		else
		{
			chargingForJump = 0f;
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
		case State.DONE:
			base.HorizontalMovement = 0f;
			base.WantToAttack = false;
			break;
		case State.GOING_FOR_TARGET:
			CalculatePath();
			break;
		}
		state = newState;
	}
}
