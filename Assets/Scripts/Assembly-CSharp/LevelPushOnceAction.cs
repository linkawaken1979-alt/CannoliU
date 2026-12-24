using UnityEngine;

public class LevelPushOnceAction : LevelAction
{
	public GameObject gameObjectToPush;

	public Vector2 velocity;

	public float angularVelocity;

	public override void DoAction(ITrigger trigger)
	{
		if (gameObjectToPush != null)
		{
			Unit component = gameObjectToPush.GetComponent<Unit>();
			if (component != null)
			{
				component.AddVelocity(velocity, false, false);
			}
			else
			{
				Rigidbody2D rigidbody2D = gameObjectToPush.GetComponent<Rigidbody2D>();
				if (rigidbody2D != null)
				{
					Vector2 vector = rigidbody2D.velocity;
					vector += velocity;
					rigidbody2D.velocity = vector;
					rigidbody2D.angularVelocity += angularVelocity;
				}
			}
		}
		Object.Destroy(this);
	}
}
