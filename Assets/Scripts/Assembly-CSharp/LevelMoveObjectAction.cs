using UnityEngine;

public class LevelMoveObjectAction : LevelAction
{
	public enum MoveState
	{
		IDLE = 0,
		MOVING = 1,
		READY = 2
	}

	public GameObject objectToMove;

	public Vector3 direction = Vector3.zero;

	public float moveTime = 1f;

	public float speed = 2f;

	public bool destroyAtEnd;

	private float startTime;

	private MoveState moveState;

	public override void DoAction(ITrigger trigger)
	{
		if (moveState == MoveState.IDLE)
		{
			if (objectToMove != null)
			{
				StartMoving();
			}
			else
			{
				Debug.LogWarning("Missing objectToMove at " + Misc.GameObjectFullName(base.gameObject));
			}
		}
	}

	public void Update()
	{
		if (moveState != MoveState.MOVING)
		{
			return;
		}
		if (Time.time <= startTime + moveTime)
		{
			objectToMove.transform.Translate(direction * speed * Time.deltaTime);
			return;
		}
		moveState = MoveState.READY;
		if (destroyAtEnd)
		{
			Object.Destroy(objectToMove);
		}
	}

	private void StartMoving()
	{
		startTime = Time.time;
		moveState = MoveState.MOVING;
	}
}
