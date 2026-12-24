public class RestChainsActions : LevelAction
{
	public ChainManager chainManager;

	public override void DoAction(ITrigger trigger)
	{
		if (chainManager != null)
		{
			chainManager.PutChainToRest();
		}
	}
}
