using UnityEngine;

public class DestroyDestructableWithVelocityAction : LevelAction
{
	public Destructable destructableToDestroy;

	public Vector2 velocity;

	public override void DoAction(ITrigger trigger)
	{
		if (destructableToDestroy != null)
		{
			destructableToDestroy.TakeFatalDamage(velocity, this);
		}
		Object.Destroy(this);
	}
}
