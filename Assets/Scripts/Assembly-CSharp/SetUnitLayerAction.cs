public class SetUnitLayerAction : LevelAction
{
	public int layerId;

	public int startSortingOrder;

	public override void DoAction(ITrigger trigger)
	{
		if (trigger != null && trigger is IUnitTrigger)
		{
			Unit triggeringUnit = (trigger as IUnitTrigger).TriggeringUnit;
			if (triggeringUnit != null)
			{
				triggeringUnit.ChangeLayerOrder(layerId, startSortingOrder);
			}
		}
	}
}
