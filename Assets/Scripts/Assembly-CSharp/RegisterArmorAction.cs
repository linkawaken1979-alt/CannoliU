public class RegisterArmorAction : LevelAction
{
	public ZeppelinArmor zeppelinArmor;

	public override void DoAction(ITrigger trigger)
	{
		if (zeppelinArmor != null && trigger != null && trigger is IUnitTrigger)
		{
			Unit triggeringUnit = ((IUnitTrigger)trigger).TriggeringUnit;
			if (triggeringUnit != null)
			{
				LevelGameState.Instance.RegisterArmorToUnit(triggeringUnit, zeppelinArmor);
			}
		}
	}
}
