public class LevelDisableSteam : LevelAction
{
	public SteamPipe[] steamPipes;

	public bool instant;

	public override void DoAction(ITrigger trigger)
	{
		if (!(trigger is IUnitTrigger))
		{
			return;
		}
		SteamPipe[] array = steamPipes;
		foreach (SteamPipe steamPipe in array)
		{
			if (steamPipe != null && !instant)
			{
				steamPipe.FadeOut();
			}
			else
			{
				steamPipe.Disable();
			}
		}
	}
}
