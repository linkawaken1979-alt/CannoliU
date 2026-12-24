public class RemovePieceFromChainAction : LevelAction
{
	public ChainManager chainManager;

	public bool restChainAfter = true;

	public override void DoAction(ITrigger trigger)
	{
		if (chainManager != null)
		{
			chainManager.RemovePieceFromChain(restChainAfter);
		}
	}
}
