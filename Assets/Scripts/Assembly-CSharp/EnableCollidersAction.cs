using UnityEngine;

public class EnableCollidersAction : LevelAction
{
	public Collider2D[] colliders;

	public bool makeEnabled = true;

	public override void DoAction(ITrigger trigger)
	{
		if (colliders == null)
		{
			return;
		}
		for (int i = 0; i < colliders.Length; i++)
		{
			Collider2D collider2D = colliders[i];
			if (collider2D != null)
			{
				collider2D.enabled = makeEnabled;
			}
		}
	}
}
