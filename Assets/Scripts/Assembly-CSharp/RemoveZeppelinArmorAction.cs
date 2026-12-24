public class RemoveZeppelinArmorAction : LevelAction
{
	public ZeppelinArmor zeppelinArmor;

	public override void DoAction(ITrigger trigger)
	{
		if (zeppelinArmor != null)
		{
			zeppelinArmor.RemoveAllPieces();
		}
	}
}
