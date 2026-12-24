#if UNITY_PS4
using Sony.NP;
using UnityEngine;

public class PS4AchievementManager
{
	private static PS4AchievementManager instance;

	private Trophies.GameInfo gameInfo;

	private Trophies.TrophyData[] trophyData;

	public static PS4AchievementManager Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new PS4AchievementManager();
			}
			return instance;
		}
	}

	private PS4AchievementManager()
	{
	}

	public void Init()
	{
		if (Application.platform == RuntimePlatform.PS4)
		{
			Trophies.OnGotGameInfo += OnTrophyGotGameInfo;
			Trophies.OnGotGroupInfo += OnTrophyGotGroupInfo;
			Trophies.OnGotTrophyInfo += OnTrophyGotTrophyInfo;
			Trophies.OnGotProgress += OnTrophyGotProgress;
			Trophies.OnAwardedTrophy += OnSomeEvent;
			Trophies.OnAwardTrophyFailed += OnSomeEvent;
			Trophies.OnAlreadyAwardedTrophy += OnSomeEvent;
			Trophies.OnUnlockedPlatinum += OnSomeEvent;
			OnScreenLog.Add("trophiesAvailable: " + Trophies.TrophiesAreAvailable + " User IsSignedInPSN: " + User.IsSignedInPSN);
			RequestTrophyInfo();
		}
	}

	private ErrorCode ErrorHandler(ErrorCode errorCode = ErrorCode.NP_ERR_FAILED)
	{
		if (errorCode != ErrorCode.NP_OK)
		{
			ResultCode result = default(ResultCode);
			Trophies.GetLastError(out result);
			if (result.lastError != ErrorCode.NP_OK)
			{
				OnScreenLog.Add(string.Concat("Error: ", result.className, ": ", result.lastError, ", sce error 0x", result.lastErrorSCE.ToString("X8")));
				return result.lastError;
			}
		}
		return errorCode;
	}

	public void RequestTrophyInfo()
	{
		OnScreenLog.Add("RequestTrophyInfo TrophiesAreAvailable: " + Trophies.TrophiesAreAvailable);
		ErrorHandler(Trophies.RequestTrophyInfo());
	}

	public void UnlockAchievement(int id)
	{
		OnScreenLog.Add("UnlockAchievement id " + id);
		Trophies.AwardTrophy(id);
		ErrorHandler(Trophies.RequestTrophyInfo());
	}

	public bool IsAchievementUnlocked(int id)
	{
		if (trophyData == null)
		{
			OnScreenLog.Add("WARNING !!!! IsAchievementUnlocked data = null");
		}
		else
		{
			for (int i = 0; i < trophyData.Length; i++)
			{
				if (trophyData[i].trophyId == id && trophyData[i].unlocked)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void ShowAllAchievements()
	{
		OnScreenLog.Add("ShowAllAchievements called");
		ErrorHandler(Trophies.RequestGroupInfo());
		ErrorHandler(Trophies.RequestTrophyInfo());
		ErrorHandler(Trophies.RequestTrophyProgress());
	}

	private void Trophies_OnAlreadyAwardedTrophy(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Trophies_OnAlreadyAwardedTrophy " + msg);
	}

	private void OnSomeEvent(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Event: " + msg.type);
	}

	private void DumpGameInfo()
	{
		OnScreenLog.Add("title: " + gameInfo.title);
		OnScreenLog.Add("desc: " + gameInfo.description);
		OnScreenLog.Add("numTrophies: " + gameInfo.numTrophies);
		OnScreenLog.Add("numGroups: " + gameInfo.numGroups);
		OnScreenLog.Add("numBronze: " + gameInfo.numBronze);
		OnScreenLog.Add("numSilver: " + gameInfo.numSilver);
		OnScreenLog.Add("numGold: " + gameInfo.numGold);
		OnScreenLog.Add("numPlatinum: " + gameInfo.numPlatinum);
	}

	private void OnTrophyGotGameInfo(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("OnTrophyGotGameInfo");
		gameInfo = Trophies.GetCachedGameInfo();
		DumpGameInfo();
	}

	private void OnTrophyGotGroupInfo(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("OnTrophyGotGroupInfo");
		Trophies.GroupDetails[] cachedGroupDetails = Trophies.GetCachedGroupDetails();
		Trophies.GroupData[] cachedGroupData = Trophies.GetCachedGroupData();
		OnScreenLog.Add("Groups: " + cachedGroupDetails.Length);
		for (int i = 0; i < cachedGroupDetails.Length; i++)
		{
			OnScreenLog.Add(" " + i + ": " + cachedGroupDetails[i].groupId + ", " + cachedGroupDetails[i].title + ", " + cachedGroupDetails[i].description + ", " + cachedGroupDetails[i].numTrophies + ", " + cachedGroupDetails[i].numPlatinum + ", " + cachedGroupDetails[i].numGold + ", " + cachedGroupDetails[i].numSilver + ", " + cachedGroupDetails[i].numBronze);
			OnScreenLog.Add(" " + i + ": " + cachedGroupData[i].groupId + ", " + cachedGroupData[i].unlockedTrophies + ", " + cachedGroupData[i].unlockedPlatinum + ", " + cachedGroupData[i].unlockedGold + ", " + cachedGroupData[i].unlockedSilver + ", " + cachedGroupData[i].unlockedBronze + ", " + cachedGroupData[i].progressPercentage);
		}
	}

	private void OnTrophyGotTrophyInfo(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("OnTrophyGotTrophyInfo");
		trophyData = Trophies.GetCachedTrophyData();
	}

	private void OnTrophyGotProgress(Messages.PluginMessage msg)
	{
		Trophies.TrophyProgress cachedTrophyProgress = Trophies.GetCachedTrophyProgress();
		OnScreenLog.Add("progressPercentage: " + cachedTrophyProgress.progressPercentage);
		OnScreenLog.Add("unlockedTrophies: " + cachedTrophyProgress.unlockedTrophies);
		OnScreenLog.Add("unlockedPlatinum: " + cachedTrophyProgress.unlockedPlatinum);
		OnScreenLog.Add("unlockedGold: " + cachedTrophyProgress.unlockedGold);
		OnScreenLog.Add("unlockedSilver: " + cachedTrophyProgress.unlockedSilver);
		OnScreenLog.Add("unlockedBronze: " + cachedTrophyProgress.unlockedBronze);
	}
}

#else
public class PS4AchievementManager
{
	private static PS4AchievementManager instance;

	public static PS4AchievementManager Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new PS4AchievementManager();
			}
			return instance;
		}
	}

	private PS4AchievementManager()
	{
	}

	public void Init()
	{
	}

	public void RequestTrophyInfo()
	{
	}

	public void UnlockAchievement(int id)
	{
	}

	public bool IsAchievementUnlocked(int id)
	{
		return false;
	}

	public void ShowAllAchievements()
	{
	}
}
#endif
