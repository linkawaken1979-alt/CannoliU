public class RemoveChainAction : LevelAction
{
	public ChainManager chainManager;

	public bool instantly;

	public override void DoAction(ITrigger trigger)
	{
		if (chainManager != null)
		{
			chainManager.RemoveChain(instantly);
		}
	}
}
