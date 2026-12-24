public class DoOther2Action : LevelAction, ITrigger
{
	public LevelAction levelAction;

	public void Do2()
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
