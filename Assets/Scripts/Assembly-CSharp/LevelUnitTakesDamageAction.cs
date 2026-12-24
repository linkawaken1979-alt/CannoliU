public class LevelUnitTakesDamageAction : LevelAction, ITrigger, IUnitTrigger
{
	public LevelAction levelAction;

	private Unit lastDamagedUnit;

	public Unit TriggeringUnit
	{
		get
		{
			return lastDamagedUnit;
		}
	}

	public override void DoAction(ITrigger trigger)
	{
		if (trigger is IUnitTrigger)
		{
			IUnitTrigger unitTrigger = trigger as IUnitTrigger;
			unitTrigger.TriggeringUnit.EventDamageTaken += OnUnitTakesDamage;
		}
	}

	private void OnUnitTakesDamage(Unit unit, float amount)
	{
		if (levelAction != null)
		{
			lastDamagedUnit = unit;
			levelAction.DoAction(this);
		}
	}
}
