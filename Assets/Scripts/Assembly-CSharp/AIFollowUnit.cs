using UnityEngine;

public class AIFollowUnit : AIController
{
	private enum State
	{
		FOLLOWING_UNIT = 0,
		GOING_TO_POSITION = 1,
		DONE = 2
	}

	private State state;

	private Unit unitToFollow;

	private bool allowTeleport;

	private float startedFollowing;

	public override bool CanActivateTriggers
	{
		get
		{
			return false;
		}
	}

	public AIFollowUnit(Unit unitToFollow, bool allowTeleport)
	{
		this.unitToFollow = unitToFollow;
		this.allowTeleport = allowTeleport;
		startedFollowing = Time.timeSinceLevelLoad;
		SetGoToPosition(unitToFollow.transform.position, float.PositiveInfinity);
	}

	public bool IsFollowingForTime(float seconds)
	{
		return Time.timeSinceLevelLoad - startedFollowing >= seconds;
	}

	public bool FollowingUnitDied()
	{
		return state == State.GOING_TO_POSITION;
	}

	public void ChangeFollowingUnit(Unit unit)
	{
		if (state != State.DONE && unit != null && unit.IsAlive)
		{
			unitToFollow = unit;
		}
	}

	public override void Update()
	{
		if (state == State.FOLLOWING_UNIT)
		{
			FollowUnitUpdate();
		}
		else if (state == State.GOING_TO_POSITION)
		{
			GoingToPositionUpdate();
		}
	}

	private void FollowUnitUpdate()
	{
		if (controlledUnit == null || !controlledUnit.IsAlive)
		{
			ChangeState(State.DONE);
		}
		else if (unitToFollow == null || !unitToFollow.IsAlive)
		{
			ChangeState(State.GOING_TO_POSITION);
			Update();
		}
		else
		{
			SetGoToPosition(unitToFollow.transform.position, float.PositiveInfinity, unitToFollow.GetCurrentPath());
			MoveToTargetPointBehaviour(allowTeleport);
		}
	}

	private void GoingToPositionUpdate()
	{
		if (controlledUnit == null || !controlledUnit.IsAlive)
		{
			ChangeState(State.DONE);
		}
		else
		{
			MoveToTargetPointBehaviour(allowTeleport);
		}
	}

	private void ChangeState(State newState)
	{
		switch (newState)
		{
		case State.FOLLOWING_UNIT:
			CalculatePath();
			break;
		case State.GOING_TO_POSITION:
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
