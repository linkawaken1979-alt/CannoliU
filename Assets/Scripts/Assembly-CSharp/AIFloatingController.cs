using UnityEngine;

public class AIFloatingController : AIController
{
	private enum State
	{
		FLOAT_AWAY = 0,
		ROAMING = 1,
		GOING_FOR_TARGET = 2,
		DONE = 3
	}

	private const float MIN_TARGET_RANGE = 1f;

	private const float MAX_TARGET_RANGE = 3f;

	private State state = State.GOING_FOR_TARGET;

	private float nextRangeChanged;

	private float targetRange;

	public override void Update()
	{
		base.WantToCrouch = false;
		base.WantToJump = false;
		if (state == State.ROAMING)
		{
			RoamingUpdate();
		}
		else if (state == State.GOING_FOR_TARGET)
		{
			GoingForTargetUpdate();
		}
		else if (state == State.FLOAT_AWAY)
		{
			FloatAwayUpdate();
		}
		if (CanDoEnemySearch())
		{
			SearchTargetEnemy();
		}
	}

	private void PossiblyUpdateRange()
	{
		if (Time.timeSinceLevelLoad >= nextRangeChanged)
		{
			UpdateRange();
		}
	}

	private void UpdateRange()
	{
		nextRangeChanged = Time.timeSinceLevelLoad + Random.Range(1.6f, 3.4f);
		targetRange = Random.Range(1f, 3f);
		if (Random.value < 0.5f)
		{
			targetRange *= -1f;
		}
	}

	private void RoamingUpdate()
	{
		if (controlledUnit == null)
		{
			ChangeState(State.DONE);
		}
		else if (!controlledUnit.IsAlive)
		{
			ChangeState(State.FLOAT_AWAY);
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
		if (controlledUnit == null)
		{
			ChangeState(State.DONE);
			return;
		}
		if (!controlledUnit.IsAlive)
		{
			ChangeState(State.FLOAT_AWAY);
			return;
		}
		if (base.TargetEnemy == null)
		{
			ChangeState(State.ROAMING);
			return;
		}
		PossiblyUpdateRange();
		Vector3 position = base.TargetEnemy.transform.position;
		Vector3 position2 = controlledUnit.transform.position;
		float x = position.x;
		float y = position.y;
		float x2 = position2.x;
		float y2 = position2.y;
		float num = 1.5f;
		float num2 = 1.2f;
		if (x + targetRange < x2)
		{
			base.HorizontalMovement = -1f;
		}
		else
		{
			base.HorizontalMovement = 1f;
		}
		if (x2 < x != controlledUnit.FacingRight)
		{
			Flip();
		}
		if (Mathf.Abs(y2 - y - num) > num2)
		{
			if (y2 - y > num)
			{
				base.WantToCrouch = true;
			}
			else
			{
				base.WantToJump = true;
			}
		}
	}

	private void FloatAwayUpdate()
	{
		if (controlledUnit == null)
		{
			ChangeState(State.DONE);
			return;
		}
		if (base.HorizontalMovement == 0f)
		{
			base.HorizontalMovement = -1f;
		}
		base.WantToJump = true;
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
		case State.FLOAT_AWAY:
			if (base.TargetEnemy != null)
			{
				base.HorizontalMovement = Mathf.Sign(controlledUnit.transform.position.x - base.TargetEnemy.transform.position.x);
			}
			break;
		}
		state = newState;
	}
}
