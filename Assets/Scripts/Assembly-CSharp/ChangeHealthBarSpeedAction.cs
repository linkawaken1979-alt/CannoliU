public class ChangeHealthBarSpeedAction : LevelAction
{
	public float speed = 2.5f;

	public override void DoAction(ITrigger trigger)
	{
		if (trigger != null && trigger is IUnitTrigger)
		{
			IUnitTrigger unitTrigger = trigger as IUnitTrigger;
			Unit triggeringUnit = unitTrigger.TriggeringUnit;
			if (triggeringUnit != null)
			{
				LevelGameState.Instance.SetHealthBarSpeed(triggeringUnit, speed);
			}
		}
	}
}
