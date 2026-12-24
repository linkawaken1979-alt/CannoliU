using UnityEngine;

public abstract class PickupEffect
{
	private enum State
	{
		INITIAL = 0,
		WAITING = 1,
		FLYING = 2,
		DONE = 3
	}

	private const float MOVE_SPEED = 1.3f;

	private State state;

	private float remainingWaitingTime;

	protected Vector3 startPosition;

	protected Vector3 mainCameraOffset;

	private float timer;

	private IFlyingUIElement flyingUIElement;

	public PickupEffect(Vector3 startPosition, float waitBeforeEffectTime, Vector3 mainCameraOffset)
	{
		remainingWaitingTime = waitBeforeEffectTime;
		this.startPosition = startPosition;
		this.mainCameraOffset = mainCameraOffset;
		timer = 0f;
	}

	protected void Init(IFlyingUIElement flyingUIElement)
	{
		this.flyingUIElement = flyingUIElement;
		if (remainingWaitingTime > 0f)
		{
			ChangeState(State.WAITING);
		}
		else
		{
			ChangeState(State.FLYING);
		}
	}

	public void Update()
	{
		if (state == State.WAITING)
		{
			remainingWaitingTime -= Time.deltaTime;
			if (remainingWaitingTime <= 0f)
			{
				remainingWaitingTime = 0f;
				ChangeState(State.FLYING);
			}
		}
		else if (state == State.FLYING)
		{
			timer = Mathf.Min(1f, timer + Time.deltaTime * 1.3f);
			flyingUIElement.UpdateFlying(timer);
			if (timer >= 1f)
			{
				ChangeState(State.DONE);
			}
		}
	}

	public bool IsDone()
	{
		return state == State.DONE;
	}

	public void Destroy()
	{
		if (state != State.DONE)
		{
			ChangeState(State.DONE);
		}
	}

	private void ChangeState(State newState)
	{
		if (state == State.FLYING)
		{
			flyingUIElement.StopFlying();
		}
		if (newState == State.FLYING)
		{
			flyingUIElement.StartFlying(startPosition);
		}
		state = newState;
	}
}
