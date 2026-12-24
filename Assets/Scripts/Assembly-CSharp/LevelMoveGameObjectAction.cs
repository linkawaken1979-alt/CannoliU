using System.Collections;
using UnityEngine;

public class LevelMoveGameObjectAction : LevelAction
{
	public Transform objectToMove;

	public Transform endPosition;

	public float moveTime = 1f;

	public override void DoAction(ITrigger trigger)
	{
		if (objectToMove != null && endPosition != null)
		{
			if (moveTime <= 0f)
			{
				objectToMove.position = endPosition.position;
			}
			else
			{
				StartCoroutine(MoveObject());
			}
		}
	}

	private IEnumerator MoveObject()
	{
		float remainingTime = moveTime;
		while (remainingTime > Time.deltaTime)
		{
			if (objectToMove != null && endPosition != null)
			{
				float t = Time.deltaTime / remainingTime;
				objectToMove.position = (1f - t) * objectToMove.position + t * endPosition.position;
			}
			remainingTime -= Time.deltaTime;
			yield return null;
		}
		if (objectToMove != null && endPosition != null)
		{
			objectToMove.position = endPosition.position;
		}
	}
}
