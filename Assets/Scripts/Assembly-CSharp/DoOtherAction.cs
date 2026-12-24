public class DoOtherAction : LevelAction, ITrigger
{
	public LevelAction levelAction;

	public void Do()
	{
		DoAction(this);
	}

	public override void DoAction(ITrigger trigger)
	{
		if (levelAction != null)
		{
			levelAction.DoAction(trigger);
		}
	}
}
