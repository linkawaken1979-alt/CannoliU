public class SteamConnect
{
	private static SteamConnect instance;

	public static SteamConnect Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new SteamConnect();
			}
			return instance;
		}
	}

	public bool Allowed
	{
		get
		{
			return false;
		}
	}

	public void Update()
	{
	}

	public void ShowAchievementsWindow()
	{
	}

	public void SendToSteam(AchievementItem achievement)
	{
	}
}
