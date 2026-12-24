using UnityEngine;

public class DestroyDestructableAction : LevelAction
{
	public Destructable destructableToDestroy;

	public override void DoAction(ITrigger trigger)
	{
		if (!(destructableToDestroy != null))
		{
			return;
		}
		Vector2 impactVelocity = Vector2.zero;
		if (trigger != null && trigger is IUnitTrigger)
		{
			Unit triggeringUnit = ((IUnitTrigger)trigger).TriggeringUnit;
			if (triggeringUnit != null)
			{
				impactVelocity = triggeringUnit.Velocity;
			}
		}
		destructableToDestroy.TakeFatalDamage(impactVelocity, this);
		Object.Destroy(this);
	}
}
