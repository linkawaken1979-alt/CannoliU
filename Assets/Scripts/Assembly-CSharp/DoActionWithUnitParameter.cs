public class DoActionWithUnitParameter : LevelAction
{
	public LevelAction levelAction;

	public UnitParameter unitParameter;

	public override void DoAction(ITrigger trigger)
	{
		if (levelAction != null && unitParameter != null)
		{
			levelAction.DoAction(unitParameter);
		}
	}
}
