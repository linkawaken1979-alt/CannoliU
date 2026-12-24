public class LevelFadeOutSteam : LevelAction
{
	public SteamBehaviour steamBehaviour;

	public override void DoAction(ITrigger trigger)
	{
		if (steamBehaviour != null)
		{
			steamBehaviour.FadeOutAndStop();
		}
	}
}
