public class RemoveUnitAction : LevelAction
{
	public override void DoAction(ITrigger trigger)
	{
		if (trigger != null && trigger is IUnitTrigger)
		{
			IUnitTrigger unitTrigger = trigger as IUnitTrigger;
			Unit triggeringUnit = unitTrigger.TriggeringUnit;
			if (triggeringUnit != null)
			{
				triggeringUnit.DestroyGameObject();
			}
		}
	}
}
