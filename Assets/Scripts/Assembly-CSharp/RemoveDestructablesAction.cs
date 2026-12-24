using UnityEngine;

public class RemoveDestructablesAction : LevelAction
{
	public override void DoAction(ITrigger trigger)
	{
		BoxCollider2D component = GetComponent<BoxCollider2D>();
		if (!(component != null))
		{
			return;
		}
		Vector2 pointA = component.transform.TransformPoint(component.offset - component.size / 2f);
		Vector2 pointB = component.transform.TransformPoint(component.offset + component.size / 2f);
		int num = Physics2D.OverlapAreaNonAlloc(pointA, pointB, Master.colliderHits, Data.DESTRUCTABLES_LAYERMASK);
		for (int i = 0; i < num; i++)
		{
			Collider2D collider2D = Master.colliderHits[i];
			if (collider2D != null && collider2D.GetComponent<Destructable>() != null)
			{
				Object.Destroy(collider2D.gameObject);
			}
		}
	}
}
