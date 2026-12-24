using UnityEngine;

public class ActivateDestructableAction : LevelAction
{
	public Destructable destructableToActivate;

	public override void DoAction(ITrigger trigger)
	{
		destructableToActivate.ActivateDestructionOnUnitCollision();
		Object.Destroy(this);
	}
}
