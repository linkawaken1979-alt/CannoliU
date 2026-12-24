using UnityEngine;

public class LevelRemoveEnemyUnitsAction : LevelAction
{
	public GameObject[] unitsToRemove;

	public override void DoAction(ITrigger trigger)
	{
		if (unitsToRemove == null)
		{
			return;
		}
		GameObject[] array = unitsToRemove;
		foreach (GameObject gameObject in array)
		{
			if (!(gameObject != null))
			{
				continue;
			}
			Collider2D collider2D = gameObject.GetComponent<Collider2D>();
			if (!(collider2D != null) || !(collider2D is BoxCollider2D))
			{
				continue;
			}
			BoxCollider2D boxCollider2D = (BoxCollider2D)collider2D;
			Vector2 pointA = boxCollider2D.transform.TransformPoint(boxCollider2D.offset - boxCollider2D.size / 2f);
			Vector2 pointB = boxCollider2D.transform.TransformPoint(boxCollider2D.offset + boxCollider2D.size / 2f);
			int num = Physics2D.OverlapAreaNonAlloc(pointA, pointB, Master.colliderHits, Data.heroAllianceType.EnemyLayerMask);
			for (int j = 0; j < num; j++)
			{
				collider2D = Master.colliderHits[j];
				if (collider2D != null)
				{
					Object.Destroy(collider2D.gameObject);
				}
			}
		}
	}
}
