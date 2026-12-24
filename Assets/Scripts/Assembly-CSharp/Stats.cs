using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public static class Stats
{
	public class LevelCompleteDifficulty
	{
		public int LevelId;

		public int DifficultyID;

		public LevelCompleteDifficulty(int levelID, int difficultyID)
		{
			LevelId = levelID;
			DifficultyID = difficultyID;
		}
	}

	private const string fileName = "stats";

	private const float MIN_SAVE_TIME_INTERVAL = 10f;

	public static int zombiesKilled;

	public static int headshots;

	public static int cannoliEaten;

	public static int carsDestroyed;

	public static List<LevelCompleteDifficulty> levelcompleteDifficulties = new List<LevelCompleteDifficulty>();

	private static float lastSaveTime;

	public static void Load()
	{
		for (int i = 0; i <= Data.levelTypes.Length; i++)
		{
			LevelType levelType = Data.GetLevelType(i);
			if (levelType != null && levelType.IsCoopLevel)
			{
				levelcompleteDifficulties.Add(new LevelCompleteDifficulty(i, -1));
			}
		}
		if (AdvancedPlayerPrefs.HasKey("stats"))
		{
			string s = AdvancedPlayerPrefs.GetString("stats");
			bool validSave = true;
			LoadFromString(s, 0, ref validSave);
			if (!validSave)
			{
				Debug.LogWarning("Could not load stats save file");
				OnScreenLog.Add("could not load stats save file");
			}
		}
		else
		{
			OnScreenLog.Add("haskey failed stats");
		}
		if (HasCompletedGameOnAnyDifficulty())
		{
			Cheats.EnableCheatsMenu(true);
		}
	}

	public static void UpdateZombiesKilled(int value)
	{
		if (!Cheats.HasCheatsEnabled)
		{
			zombiesKilled += value;
			if (zombiesKilled >= 400)
			{
				AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.KillZombiesMilestone1);
			}
			if (zombiesKilled >= 1000)
			{
				AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.KillZombiesMilestone2);
			}
			if (zombiesKilled >= 2000)
			{
				AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.KillZombiesMilestone3);
			}
		}
	}

	public static void UpdateHeadshots(int value)
	{
		if (!Cheats.HasCheatsEnabled)
		{
			headshots += value;
			if (headshots >= 50)
			{
				AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.HeadshotsMilestone1);
			}
		}
	}

	public static void UpdateCannoliEaten(int value)
	{
		if (!Cheats.HasCheatsEnabled)
		{
			cannoliEaten += value;
			if (cannoliEaten >= 50)
			{
				AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.EatCannoliMilestone1);
			}
		}
	}

	public static void UpdateCarsDestroyed(int value)
	{
		if (!Cheats.HasCheatsEnabled)
		{
			carsDestroyed += value;
			if (carsDestroyed >= 10)
			{
				AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.DestroyCars);
			}
		}
	}

	public static void UpdateLevelCompleteDifficulty(int levelId, int difficultyId)
	{
		if (Cheats.HasCheatsEnabled)
		{
			return;
		}
		foreach (LevelCompleteDifficulty levelcompleteDifficulty in levelcompleteDifficulties)
		{
			if (levelcompleteDifficulty.LevelId == levelId)
			{
				if (levelcompleteDifficulty.DifficultyID < difficultyId)
				{
					levelcompleteDifficulty.DifficultyID = difficultyId;
				}
				break;
			}
		}
		if (levelId == Data.rooftopLevelType.Id)
		{
			CompletedTheGameOnDifficulty(difficultyId);
		}
	}

	private static void CheckLevelCompleteOnDifficulty()
	{
		bool flag = true;
		bool flag2 = true;
		bool flag3 = true;
		bool flag4 = true;
		foreach (LevelCompleteDifficulty levelcompleteDifficulty in levelcompleteDifficulties)
		{
			if (levelcompleteDifficulty.DifficultyID < Data.easyDifficultyType.ID)
			{
				flag = false;
			}
			if (levelcompleteDifficulty.DifficultyID < Data.normalDifficultyType.ID)
			{
				flag2 = false;
			}
			if (levelcompleteDifficulty.DifficultyID < Data.hardDifficultyType.ID)
			{
				flag3 = false;
			}
			if (levelcompleteDifficulty.DifficultyID < Data.impossibleDifficultyType.ID)
			{
				flag4 = false;
			}
		}
		if (flag)
		{
			AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.CompleteTheGameEasy);
		}
		if (flag2)
		{
			AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.CompleteTheGameNormal);
		}
		if (flag3)
		{
			AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.CompleteTheGameHard);
		}
		if (flag4)
		{
			AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.CompleteTheGameImpossible);
		}
	}

	public static bool HasCompletedGameOnAnyDifficulty()
	{
		if (Data.rooftopLevelType == null)
		{
			return false;
		}
		foreach (LevelCompleteDifficulty item in levelcompleteDifficulties)
		{
			if (item.LevelId == Data.rooftopLevelType.Id && item.DifficultyID >= 0)
			{
				return true;
			}
		}
		return false;
	}

	private static void CompletedTheGameOnDifficulty(int difficultyId)
	{
		Cheats.EnableCheatsMenu(true);
		if (difficultyId >= 0)
		{
			AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.CompleteTheGameEasy);
		}
		if (difficultyId >= 1)
		{
			AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.CompleteTheGameNormal);
		}
		if (difficultyId >= 2)
		{
			AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.CompleteTheGameHard);
		}
		if (difficultyId >= 3)
		{
			AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.CompleteTheGameImpossible);
		}
	}

	public static void SaveToPlayerPrefs(bool ignoreLastSaveTime)
	{
		if (ignoreLastSaveTime || !(Time.realtimeSinceStartup - lastSaveTime < 10f))
		{
			lastSaveTime = Time.realtimeSinceStartup;
			StringBuilder stringBuilder = new StringBuilder();
			SaveToStringBuilder(stringBuilder, 0);
			AdvancedPlayerPrefs.SetString("stats", stringBuilder.ToString());
		}
	}

	private static void SaveToStringBuilder(StringBuilder sb, int depth)
	{
		string value = SaveLoad.separators[depth];
		depth++;
		string value2 = SaveLoad.separators[depth];
		depth++;
		sb.Append(zombiesKilled);
		sb.Append(value);
		sb.Append(headshots);
		sb.Append(value);
		sb.Append(cannoliEaten);
		sb.Append(value);
		for (int i = 0; i < levelcompleteDifficulties.Count; i++)
		{
			sb.Append(levelcompleteDifficulties[i].DifficultyID);
			if (i < levelcompleteDifficulties.Count - 1)
			{
				sb.Append(value2);
			}
		}
		sb.Append(value);
		sb.Append(carsDestroyed);
	}

	private static void LoadFromString(string s, int depth, ref bool validSave)
	{
		if (string.IsNullOrEmpty(s))
		{
			validSave = false;
			Debug.LogWarning("Invalid settings save string");
			return;
		}
		string[] separator = new string[1] { SaveLoad.separators[depth] };
		depth++;
		string[] separator2 = new string[1] { SaveLoad.separators[depth] };
		depth++;
		string[] entries = s.Split(separator, StringSplitOptions.None);
		int index = 0;
		SaveLoad.LoadEntry(entries, ref index, ref validSave, out zombiesKilled);
		SaveLoad.LoadEntry(entries, ref index, ref validSave, out headshots);
		SaveLoad.LoadEntry(entries, ref index, ref validSave, out cannoliEaten);
		string result;
		SaveLoad.LoadEntry(entries, ref index, ref validSave, out result);
		string[] array = result.Split(separator2, StringSplitOptions.None);
		for (int i = 0; i < array.Length && i < levelcompleteDifficulties.Count; i++)
		{
			int result2;
			if (int.TryParse(array[i], out result2))
			{
				if (result2 > Data.impossibleDifficultyType.ID)
				{
					result2 = -1;
				}
				levelcompleteDifficulties[i].DifficultyID = result2;
			}
			else
			{
				validSave = false;
			}
		}
		SaveLoad.LoadEntry(entries, ref index, ref validSave, out carsDestroyed);
	}
}
