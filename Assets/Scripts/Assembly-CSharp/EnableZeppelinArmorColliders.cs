public class EnableZeppelinArmorColliders : LevelAction
{
	public ZeppelinArmor zeppelinArmor;

	public bool makeEnabled = true;

	public override void DoAction(ITrigger trigger)
	{
		if (zeppelinArmor != null)
		{
			zeppelinArmor.EnableColliders(makeEnabled);
		}
	}
}
