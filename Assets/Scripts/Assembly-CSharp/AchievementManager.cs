using System;
using System.Text;
using UnityEngine;

public class AchievementManager
{
	public enum AchievementId
	{
		KillZombiesMilestone1 = 0,
		KillZombiesMilestone2 = 1,
		KillZombiesMilestone3 = 2,
		HeadshotsMilestone1 = 3,
		MultiEnemyGrenadeMilestone1 = 4,
		MultiEnemyGrenadeMilestone2 = 5,
		EatCannoliMilestone1 = 6,
		CompleteStripclubWithoutDying = 7,
		SonnyDefeated = 8,
		GiantRatDefeated = 9,
		CompleteTheGameEasy = 10,
		CompleteTheGameNormal = 11,
		CompleteTheGameHard = 12,
		CompleteTheGameImpossible = 13,
		DestroyCars = 14,
		WickerMan = 15,
		ConsecutivelyKillWithHeadshot = 16,
		SurviveArmyStronghold = 17,
		SurviveConstructionSite = 18,
		CompleteSewers = 19,
		SurviveBrokenBridge = 20
	}

	private const string PREFS_KEY = "achievements";

	public AchievementItem[] achievements = new AchievementItem[21]
	{
		new AchievementItem(AchievementId.KillZombiesMilestone1, false),
		new AchievementItem(AchievementId.KillZombiesMilestone2, false),
		new AchievementItem(AchievementId.KillZombiesMilestone3, false),
		new AchievementItem(AchievementId.HeadshotsMilestone1, false),
		new AchievementItem(AchievementId.MultiEnemyGrenadeMilestone1, false, 5),
		new AchievementItem(AchievementId.MultiEnemyGrenadeMilestone2, false, 10),
		new AchievementItem(AchievementId.EatCannoliMilestone1, false),
		new AchievementItem(AchievementId.CompleteStripclubWithoutDying, false),
		new AchievementItem(AchievementId.SonnyDefeated, false),
		new AchievementItem(AchievementId.GiantRatDefeated, false),
		new AchievementItem(AchievementId.CompleteTheGameEasy, false),
		new AchievementItem(AchievementId.CompleteTheGameNormal, false),
		new AchievementItem(AchievementId.CompleteTheGameHard, false),
		new AchievementItem(AchievementId.CompleteTheGameImpossible, false),
		new AchievementItem(AchievementId.DestroyCars, false),
		new AchievementItem(AchievementId.WickerMan, false),
		new AchievementItem(AchievementId.ConsecutivelyKillWithHeadshot, false),
		new AchievementItem(AchievementId.SurviveArmyStronghold, false),
		new AchievementItem(AchievementId.SurviveConstructionSite, false),
		new AchievementItem(AchievementId.CompleteSewers, false),
		new AchievementItem(AchievementId.SurviveBrokenBridge, false)
	};

	private static AchievementManager achievementManager;

	public static AchievementManager Instance
	{
		get
		{
			if (achievementManager == null)
			{
				achievementManager = new AchievementManager();
			}
			return achievementManager;
		}
	}

	private AchievementManager()
	{
		for (int i = 0; i < achievements.Length; i++)
		{
			achievements[i].Name = GetName(achievements[i].ID);
			achievements[i].Description = GetDescription(achievements[i].ID);
		}
	}

	public void Load()
	{
		if (!AdvancedPlayerPrefs.HasKey(PREFS_KEY))
		{
			return;
		}
		string text = AdvancedPlayerPrefs.GetString(PREFS_KEY);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			int result;
			if (!int.TryParse(array[i], out result))
			{
				continue;
			}
			for (int j = 0; j < achievements.Length; j++)
			{
				if ((int)achievements[j].ID == result)
				{
					achievements[j].Achieved = true;
					break;
				}
			}
		}
	}

	public void Save()
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < achievements.Length; i++)
		{
			if (achievements[i].Achieved)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(',');
				}
				stringBuilder.Append((int)achievements[i].ID);
			}
		}
		AdvancedPlayerPrefs.SetString(PREFS_KEY, stringBuilder.ToString());
		SaveLoad.SaveToFile(false);
	}

	public int GetAchievedCount()
	{
		int num = 0;
		for (int i = 0; i < achievements.Length; i++)
		{
			if (achievements[i].Achieved)
			{
				num++;
			}
		}
		return num;
	}

	public void UnlockAchievement(AchievementId id)
	{
		if (Cheats.HasCheatsEnabled)
		{
			return;
		}
		for (int i = 0; i < achievements.Length; i++)
		{
			AchievementItem achievementItem = achievements[i];
			if (achievementItem.ID == id && !achievementItem.Achieved)
			{
				UnlockAchievement(achievementItem);
			}
		}
	}

	public int GetAchievementTarget(AchievementId id)
	{
		for (int i = 0; i < achievements.Length; i++)
		{
			AchievementItem achievementItem = achievements[i];
			if (achievementItem.ID == id)
			{
				return achievementItem.Target;
			}
		}
		return 0;
	}

	public void ShowAllAchievements()
	{
		if (SteamConnect.Instance.Allowed)
		{
			SteamConnect.Instance.ShowAchievementsWindow();
		}
	}

	private void UnlockAchievement(AchievementItem achievement)
	{
		achievement.Achieved = true;
		Save();
		AchievementUI.ShowToast(achievement.Name, achievement.Description);
		if (Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor)
		{
			try
			{
				if (Data.STEAM_BUILD_ENABLED && SteamManager.Initialized)
				{
					SteamConnect.Instance.SendToSteam(achievement);
				}
			}
			catch (Exception ex)
			{
				Debug.Log("failed Send achievement To Steam: " + ex);
			}
		}
		if (Application.platform != RuntimePlatform.PS4)
		{
			return;
		}
		try
		{
			if (!PS4AchievementManager.Instance.IsAchievementUnlocked((int)achievement.ID))
			{
				PS4AchievementManager.Instance.UnlockAchievement((int)achievement.ID);
			}
		}
		catch (Exception ex2)
		{
			Debug.Log("failed unlocking achievement: " + ex2);
		}
	}

	public static bool GetCounterProgress(AchievementItem item, out int current, out int target)
	{
		current = 0;
		target = 0;
		switch (item.ID)
		{
		case AchievementId.KillZombiesMilestone1:
			current = Stats.zombiesKilled;
			target = 400;
			return true;
		case AchievementId.KillZombiesMilestone2:
			current = Stats.zombiesKilled;
			target = 1000;
			return true;
		case AchievementId.KillZombiesMilestone3:
			current = Stats.zombiesKilled;
			target = 2000;
			return true;
		case AchievementId.HeadshotsMilestone1:
			current = Stats.headshots;
			target = 50;
			return true;
		case AchievementId.EatCannoliMilestone1:
			current = Stats.cannoliEaten;
			target = 50;
			return true;
		case AchievementId.DestroyCars:
			current = Stats.carsDestroyed;
			target = 10;
			return true;
		default:
			return false;
		}
	}

	private static string GetName(AchievementId id)
	{
		switch (id)
		{
		case AchievementId.KillZombiesMilestone1:
			return "Zombie Hunter";
		case AchievementId.KillZombiesMilestone2:
			return "Zombie Exterminator";
		case AchievementId.KillZombiesMilestone3:
			return "Zombie Apocalypse";
		case AchievementId.HeadshotsMilestone1:
			return "Headshot Master";
		case AchievementId.MultiEnemyGrenadeMilestone1:
			return "Boom!";
		case AchievementId.MultiEnemyGrenadeMilestone2:
			return "Big Boom!";
		case AchievementId.EatCannoliMilestone1:
			return "Sweet Tooth";
		case AchievementId.CompleteStripclubWithoutDying:
			return "No Regrets";
		case AchievementId.SonnyDefeated:
			return "Sonny's Gone";
		case AchievementId.GiantRatDefeated:
			return "Rat Catcher";
		case AchievementId.CompleteTheGameEasy:
			return "Easy Money";
		case AchievementId.CompleteTheGameNormal:
			return "Made Man";
		case AchievementId.CompleteTheGameHard:
			return "Hard Boiled";
		case AchievementId.CompleteTheGameImpossible:
			return "Impossible Job";
		case AchievementId.DestroyCars:
			return "Car Wrecker";
		case AchievementId.WickerMan:
			return "Wicker Man";
		case AchievementId.ConsecutivelyKillWithHeadshot:
			return "Dead Eye";
		case AchievementId.SurviveArmyStronghold:
			return "Army Stronghold";
		case AchievementId.SurviveConstructionSite:
			return "Construction Site";
		case AchievementId.CompleteSewers:
			return "Sewer Rat";
		case AchievementId.SurviveBrokenBridge:
			return "Broken Bridge";
		default:
			return id.ToString();
		}
	}

	private static string GetDescription(AchievementId id)
	{
		switch (id)
		{
		case AchievementId.KillZombiesMilestone1:
			return "Kill 400 zombies.";
		case AchievementId.KillZombiesMilestone2:
			return "Kill 1000 zombies.";
		case AchievementId.KillZombiesMilestone3:
			return "Kill 2000 zombies.";
		case AchievementId.HeadshotsMilestone1:
			return "Get 50 headshots.";
		case AchievementId.MultiEnemyGrenadeMilestone1:
			return "Kill 5 enemies with one grenade.";
		case AchievementId.MultiEnemyGrenadeMilestone2:
			return "Kill 10 enemies with one grenade.";
		case AchievementId.EatCannoliMilestone1:
			return "Eat 50 cannoli.";
		case AchievementId.CompleteStripclubWithoutDying:
			return "Complete the Strip Club on Normal or harder without dying.";
		case AchievementId.SonnyDefeated:
			return "Defeat Sonny.";
		case AchievementId.GiantRatDefeated:
			return "Defeat the Giant Rat.";
		case AchievementId.CompleteTheGameEasy:
			return "Complete the game on Easy.";
		case AchievementId.CompleteTheGameNormal:
			return "Complete the game on Normal.";
		case AchievementId.CompleteTheGameHard:
			return "Complete the game on Hard.";
		case AchievementId.CompleteTheGameImpossible:
			return "Complete the game on Impossible.";
		case AchievementId.DestroyCars:
			return "Destroy 10 cars.";
		case AchievementId.WickerMan:
			return "Kill 20 enemies with fire in the Alley Streets.";
		case AchievementId.ConsecutivelyKillWithHeadshot:
			return "Kill 25 enemies in a row with headshots.";
		case AchievementId.SurviveArmyStronghold:
			return "Complete Army Stronghold without killing anyone.";
		case AchievementId.SurviveConstructionSite:
			return "Complete Construction Site without killing anyone.";
		case AchievementId.CompleteSewers:
			return "Complete the Sewers using only the Lupara.";
		case AchievementId.SurviveBrokenBridge:
			return "Complete Broken Bridge using only the Magnum.";
		default:
			return string.Empty;
		}
	}
}
