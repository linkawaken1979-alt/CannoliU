using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public static class MetricCollector
{
	private enum MetricType
	{
		NONE = 0,
		NEW_GAME = 1,
		EXIT_TO_MAIN_MENU = 2,
		RESTART_CHECKPOINT = 3,
		RESTART_LEVEL = 4,
		HERO_DEATH = 5,
		LEVEL_COMPLETE = 6,
		RESPAWN = 7,
		CHANGED_DIFFICULTY = 8
	}

	private abstract class Metric
	{
		public float RealTime { get; protected set; }

		public string ReadableRealTime
		{
			get
			{
				TimeSpan timeSpan = TimeSpan.FromSeconds(RealTime);
				return string.Format("{0:D2}:{1:D2}:{2:D2}", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
			}
		}

		public Metric()
		{
			RealTime = Time.realtimeSinceStartup;
		}

		public Metric(float realTime)
		{
			RealTime = realTime;
		}

		public void SaveToStringBuilder(StringBuilder s, int depth)
		{
			string text = SaveLoad.separators[depth];
			s.Append((int)MetricType());
			s.Append(text);
			s.Append(RealTime);
			s.Append(text);
			SaveToStringBuilder(s, text, depth + 1);
		}

		public static Metric LoadFromString(string s, int depth, ref bool validSave)
		{
			string text = SaveLoad.separators[depth];
			depth++;
			string[] separator = new string[1] { text };
			string[] array = s.Split(separator, StringSplitOptions.None);
			int index = 0;
			int result;
			SaveLoad.LoadEntry(array, ref index, ref validSave, out result);
			Metric metric = null;
			switch (result)
			{
			case 1:
				metric = new MetricNewGame();
				break;
			case 5:
				metric = new MetricHeroDeath();
				break;
			case 2:
				metric = new MetricExitToMainMenu();
				break;
			case 6:
				metric = new MetricLevelComplete();
				break;
			case 3:
				metric = new MetricRestartCheckpoint();
				break;
			case 4:
				metric = new MetricRestartLevel();
				break;
			case 7:
				metric = new MetricRespawn();
				break;
			case 8:
				metric = new MetricChangedDifficulty();
				break;
			default:
				validSave = false;
				break;
			}
			if (metric != null)
			{
				float result2;
				SaveLoad.LoadEntry(array, ref index, ref validSave, out result2);
				metric.RealTime = result2;
				metric.LoadFromString(array, index, depth, ref validSave);
			}
			return metric;
		}

		protected abstract void SaveToStringBuilder(StringBuilder s, string separator, int nextDepth);

		protected abstract MetricType MetricType();

		protected abstract void LoadFromString(string[] splitString, int startIndex, int nextDepth, ref bool validSave);
	}

	private class MetricNewGame : Metric
	{
		public DifficultyType DifficultyType { get; private set; }

		public MetricNewGame()
		{
		}

		public MetricNewGame(DifficultyType difficultyType)
		{
			DifficultyType = difficultyType;
		}

		protected override void SaveToStringBuilder(StringBuilder s, string separator, int nextDepth)
		{
			s.Append(DifficultyType.ID);
		}

		protected override MetricType MetricType()
		{
			return MetricCollector.MetricType.NEW_GAME;
		}

		protected override void LoadFromString(string[] splitString, int startIndex, int nextDepth, ref bool validSave)
		{
			int result;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result);
			DifficultyType = Data.DifficultyTypeId2Object(result);
			validSave = validSave && DifficultyType != null;
		}

		public override string ToString()
		{
			return base.ReadableRealTime + " New Game Difficulty " + DifficultyType.ID;
		}
	}

	private class MetricExitToMainMenu : Metric
	{
		public float Health1 { get; private set; }

		public float Health2 { get; private set; }

		public DifficultyType DifficultyType { get; private set; }

		public MetricExitToMainMenu()
		{
		}

		public MetricExitToMainMenu(float health1, float health2, DifficultyType difficultyType)
		{
			Health1 = health1;
			Health2 = health2;
			DifficultyType = difficultyType;
		}

		protected override void SaveToStringBuilder(StringBuilder s, string separator, int nextDepth)
		{
			s.Append(Health1);
			s.Append(separator);
			s.Append(Health2);
			s.Append(separator);
			s.Append(DifficultyType.ID);
		}

		protected override MetricType MetricType()
		{
			return MetricCollector.MetricType.EXIT_TO_MAIN_MENU;
		}

		protected override void LoadFromString(string[] splitString, int startIndex, int nextDepth, ref bool validSave)
		{
			float result;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result);
			Health1 = result;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result);
			Health2 = result;
			int result2;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result2);
			DifficultyType = Data.DifficultyTypeId2Object(result2);
			validSave = validSave && DifficultyType != null;
		}

		public override string ToString()
		{
			return base.ReadableRealTime + " Exit to Main Menu: HP1 " + Health1 + " HP2 " + Health2 + " Difficulty " + DifficultyType.ID;
		}
	}

	private class MetricHeroDeath : Metric
	{
		public int LevelId { get; private set; }

		public Vector2 DeathPosition { get; private set; }

		public int PlayerId { get; private set; }

		public float Health1 { get; private set; }

		public float Health2 { get; private set; }

		public DifficultyType DifficultyType { get; private set; }

		public MetricHeroDeath(int levelId, Vector2 deathPosition, int playerId, float health1, float health2, DifficultyType difficultyType)
		{
			LevelId = levelId;
			DeathPosition = deathPosition;
			PlayerId = playerId;
			Health1 = health1;
			Health2 = health2;
			DifficultyType = difficultyType;
		}

		public MetricHeroDeath()
		{
		}

		protected override void SaveToStringBuilder(StringBuilder s, string separator, int nextDepth)
		{
			s.Append(LevelId);
			s.Append(separator);
			s.Append(SaveLoad.ToCompactString(DeathPosition));
			s.Append(separator);
			s.Append(PlayerId);
			s.Append(separator);
			s.Append(Health1);
			s.Append(separator);
			s.Append(Health2);
			s.Append(separator);
			s.Append(DifficultyType.ID);
		}

		protected override void LoadFromString(string[] splitString, int saveIndex, int nextDepth, ref bool validSave)
		{
			int result;
			SaveLoad.LoadEntry(splitString, ref saveIndex, ref validSave, out result);
			LevelId = result;
			Vector2 result2;
			SaveLoad.LoadEntry(splitString, ref saveIndex, ref validSave, out result2);
			DeathPosition = result2;
			SaveLoad.LoadEntry(splitString, ref saveIndex, ref validSave, out result);
			PlayerId = result;
			float result3;
			SaveLoad.LoadEntry(splitString, ref saveIndex, ref validSave, out result3);
			Health1 = result3;
			SaveLoad.LoadEntry(splitString, ref saveIndex, ref validSave, out result3);
			Health2 = result3;
			SaveLoad.LoadEntry(splitString, ref saveIndex, ref validSave, out result);
			DifficultyType = Data.DifficultyTypeId2Object(result);
			validSave = validSave && DifficultyType != null;
		}

		protected override MetricType MetricType()
		{
			return MetricCollector.MetricType.HERO_DEATH;
		}

		public override string ToString()
		{
			return base.ReadableRealTime + " Hero Death: level " + LevelId + " DeathPosition " + DeathPosition.ToString("F2") + " PlayerId " + PlayerId + " HP1 " + Health1 + " HP2 " + Health2 + " Difficulty " + DifficultyType.ID;
		}
	}

	private class MetricLevelComplete : Metric
	{
		public int LevelId { get; private set; }

		public float Health1 { get; private set; }

		public float Health2 { get; private set; }

		public DifficultyType DifficultyType { get; private set; }

		public MetricLevelComplete()
		{
		}

		public MetricLevelComplete(int levelId, float health1, float health2, DifficultyType difficultyType)
		{
			LevelId = levelId;
			Health1 = health1;
			Health2 = health2;
			DifficultyType = difficultyType;
		}

		protected override void SaveToStringBuilder(StringBuilder s, string separator, int nextDepth)
		{
			s.Append(LevelId);
			s.Append(separator);
			s.Append(Health1);
			s.Append(separator);
			s.Append(Health2);
			s.Append(separator);
			s.Append(DifficultyType.ID);
		}

		protected override MetricType MetricType()
		{
			return MetricCollector.MetricType.LEVEL_COMPLETE;
		}

		protected override void LoadFromString(string[] splitString, int startIndex, int nextDepth, ref bool validSave)
		{
			int result;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result);
			LevelId = result;
			float result2;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result2);
			Health1 = result2;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result2);
			Health2 = result2;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result);
			DifficultyType = Data.DifficultyTypeId2Object(result);
			validSave = validSave && DifficultyType != null;
		}

		public override string ToString()
		{
			return base.ReadableRealTime + " Level Complete: level " + LevelId + " HP1 " + Health1 + " HP2 " + Health2 + " Difficulty " + DifficultyType.ID;
		}
	}

	private class MetricRestartCheckpoint : Metric
	{
		public int LevelId { get; private set; }

		public int CheckpointId { get; private set; }

		public Vector2 CameraPosition { get; private set; }

		public float Health1 { get; private set; }

		public float Health2 { get; private set; }

		public DifficultyType DifficultyType { get; private set; }

		public MetricRestartCheckpoint()
		{
		}

		public MetricRestartCheckpoint(int levelId, int checkpointId, Vector2 cameraPosition, float health1, float health2, DifficultyType difficultyType)
		{
			LevelId = levelId;
			CheckpointId = checkpointId;
			CameraPosition = cameraPosition;
			Health1 = health1;
			Health2 = health2;
			DifficultyType = difficultyType;
		}

		protected override void SaveToStringBuilder(StringBuilder s, string separator, int nextDepth)
		{
			s.Append(LevelId);
			s.Append(separator);
			s.Append(CheckpointId);
			s.Append(separator);
			s.Append(SaveLoad.ToCompactString(CameraPosition));
			s.Append(separator);
			s.Append(Health1);
			s.Append(separator);
			s.Append(Health2);
			s.Append(separator);
			s.Append(DifficultyType.ID);
		}

		protected override MetricType MetricType()
		{
			return MetricCollector.MetricType.RESTART_CHECKPOINT;
		}

		protected override void LoadFromString(string[] splitString, int startIndex, int nextDepth, ref bool validSave)
		{
			int result;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result);
			LevelId = result;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result);
			CheckpointId = result;
			Vector2 result2;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result2);
			CameraPosition = result2;
			float result3;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result3);
			Health1 = result3;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result3);
			Health2 = result3;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result);
			DifficultyType = Data.DifficultyTypeId2Object(result);
			validSave = validSave && DifficultyType != null;
		}

		public override string ToString()
		{
			return base.ReadableRealTime + " Restart Checkpoint: level " + LevelId + " checkpoint " + CheckpointId + " HP1 " + Health1 + " HP2 " + Health2 + " Difficulty " + DifficultyType.ID;
		}
	}

	private class MetricRestartLevel : Metric
	{
		public int LevelId { get; private set; }

		public Vector2 CameraPosition { get; private set; }

		public float Health1 { get; private set; }

		public float Health2 { get; private set; }

		public DifficultyType DifficultyType { get; private set; }

		public MetricRestartLevel()
		{
		}

		public MetricRestartLevel(int levelId, Vector2 cameraPosition, float health1, float health2, DifficultyType difficultyType)
		{
			LevelId = levelId;
			CameraPosition = cameraPosition;
			Health1 = health1;
			Health2 = health2;
			DifficultyType = difficultyType;
		}

		protected override void SaveToStringBuilder(StringBuilder s, string separator, int nextDepth)
		{
			s.Append(LevelId);
			s.Append(separator);
			s.Append(SaveLoad.ToCompactString(CameraPosition));
			s.Append(separator);
			s.Append(Health1);
			s.Append(separator);
			s.Append(Health2);
			s.Append(separator);
			s.Append(DifficultyType.ID);
		}

		protected override MetricType MetricType()
		{
			return MetricCollector.MetricType.RESTART_LEVEL;
		}

		protected override void LoadFromString(string[] splitString, int startIndex, int nextDepth, ref bool validSave)
		{
			int result;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result);
			LevelId = result;
			Vector2 result2;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result2);
			CameraPosition = result2;
			float result3;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result3);
			Health1 = result3;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result3);
			Health2 = result3;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result);
			DifficultyType = Data.DifficultyTypeId2Object(result);
			validSave = validSave && DifficultyType != null;
		}

		public override string ToString()
		{
			return base.ReadableRealTime + " Restart Level: Level " + LevelId + " Camera position " + CameraPosition.ToString("F3") + " HP1 " + Health1 + " HP2 " + Health2 + " Difficulty " + DifficultyType.ID;
		}
	}

	private class MetricRespawn : Metric
	{
		public int LevelId { get; private set; }

		public Vector2 CameraPosition { get; private set; }

		public float PlayerId { get; private set; }

		public float Health1 { get; private set; }

		public float Health2 { get; private set; }

		public float HealthPassed { get; private set; }

		public DifficultyType DifficultyType { get; private set; }

		public MetricRespawn()
		{
		}

		public MetricRespawn(int levelId, Vector2 cameraPosition, float playerId, float health1, float health2, float healthPassed, DifficultyType difficultyType)
		{
			LevelId = levelId;
			CameraPosition = cameraPosition;
			PlayerId = playerId;
			Health1 = health1;
			Health2 = health2;
			HealthPassed = healthPassed;
			DifficultyType = difficultyType;
		}

		protected override void SaveToStringBuilder(StringBuilder s, string separator, int nextDepth)
		{
			s.Append(LevelId);
			s.Append(separator);
			s.Append(SaveLoad.ToCompactString(CameraPosition));
			s.Append(separator);
			s.Append(PlayerId);
			s.Append(separator);
			s.Append(Health1);
			s.Append(separator);
			s.Append(Health2);
			s.Append(separator);
			s.Append(HealthPassed);
			s.Append(separator);
			s.Append(DifficultyType.ID);
		}

		protected override MetricType MetricType()
		{
			return MetricCollector.MetricType.RESPAWN;
		}

		protected override void LoadFromString(string[] splitString, int startIndex, int nextDepth, ref bool validSave)
		{
			int result;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result);
			LevelId = result;
			Vector2 result2;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result2);
			CameraPosition = result2;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result);
			PlayerId = result;
			float result3;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result3);
			Health1 = result3;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result3);
			Health2 = result3;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result3);
			HealthPassed = result3;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result);
			DifficultyType = Data.DifficultyTypeId2Object(result);
			validSave = validSave && DifficultyType != null;
		}

		public override string ToString()
		{
			return base.ReadableRealTime + " Respawn: Level " + LevelId + " Camera position " + CameraPosition.ToString("F3") + " Player Id " + PlayerId + " HP1 " + Health1 + " HP2 " + Health2 + " Health Passed " + HealthPassed + " Difficulty " + DifficultyType.ID;
		}
	}

	private class MetricChangedDifficulty : Metric
	{
		public int LevelId { get; private set; }

		public Vector2 CameraPosition { get; private set; }

		public float Health1 { get; private set; }

		public float Health2 { get; private set; }

		public DifficultyType OldDifficultyType { get; private set; }

		public DifficultyType NewDifficultyType { get; private set; }

		public MetricChangedDifficulty()
		{
		}

		public MetricChangedDifficulty(int levelId, Vector2 cameraPosition, float health1, float health2, DifficultyType oldDifficultyType, DifficultyType newDifficultyType)
		{
			LevelId = levelId;
			CameraPosition = cameraPosition;
			Health1 = health1;
			Health2 = health2;
			OldDifficultyType = oldDifficultyType;
			NewDifficultyType = newDifficultyType;
		}

		protected override void SaveToStringBuilder(StringBuilder s, string separator, int nextDepth)
		{
			s.Append(LevelId);
			s.Append(separator);
			s.Append(SaveLoad.ToCompactString(CameraPosition));
			s.Append(separator);
			s.Append(Health1);
			s.Append(separator);
			s.Append(Health2);
			s.Append(separator);
			s.Append(OldDifficultyType.ID);
			s.Append(separator);
			s.Append(NewDifficultyType.ID);
		}

		protected override MetricType MetricType()
		{
			return MetricCollector.MetricType.CHANGED_DIFFICULTY;
		}

		protected override void LoadFromString(string[] splitString, int startIndex, int nextDepth, ref bool validSave)
		{
			int result;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result);
			LevelId = result;
			Vector2 result2;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result2);
			CameraPosition = result2;
			float result3;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result3);
			Health1 = result3;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result3);
			Health2 = result3;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result);
			OldDifficultyType = Data.DifficultyTypeId2Object(result);
			validSave = validSave && OldDifficultyType != null;
			SaveLoad.LoadEntry(splitString, ref startIndex, ref validSave, out result);
			NewDifficultyType = Data.DifficultyTypeId2Object(result);
			validSave = validSave && NewDifficultyType != null;
		}

		public override string ToString()
		{
			return base.ReadableRealTime + " Changed Difficulty: Level " + LevelId + " Camera position " + CameraPosition.ToString("F3") + " HP1 " + Health1 + " HP2 " + Health2 + " Old Difficulty " + OldDifficultyType.ID + " New Difficulty " + NewDifficultyType.ID;
		}
	}

	private static readonly string baseFileName = Application.persistentDataPath + "/Metrics";

	private static string sessionFileName;

	private static List<Metric> metrics = new List<Metric>(128);

	private static bool IsEnabled()
	{
		return false;
	}

	public static void OnNewGame(DifficultyType difficultyType)
	{
		if (IsEnabled())
		{
			metrics.Add(new MetricNewGame(difficultyType));
		}
	}

	public static void OnHeroDeath(int levelId, Vector3 deathPosition, int playerId, float health1, float health2, DifficultyType difficultyType)
	{
		if (IsEnabled())
		{
			metrics.Add(new MetricHeroDeath(levelId, deathPosition, playerId, health1, health2, difficultyType));
		}
	}

	public static void OnRestartCheckpoint(int levelId, int checkpointId, Vector3 cameraPosition, float health1, float health2, DifficultyType difficultyType)
	{
		if (IsEnabled())
		{
			metrics.Add(new MetricRestartCheckpoint(levelId, checkpointId, cameraPosition, health1, health2, difficultyType));
		}
	}

	public static void OnRespawn(int levelId, Vector3 cameraPosition, float playerId, float health1, float health2, float healthPassed, DifficultyType difficultyType)
	{
		if (IsEnabled())
		{
			metrics.Add(new MetricRespawn(levelId, cameraPosition, playerId, health1, health2, healthPassed, difficultyType));
		}
	}

	public static void OnRestartLevel(int levelId, Vector3 cameraPosition, float health1, float health2, DifficultyType difficultyType)
	{
		if (IsEnabled())
		{
			metrics.Add(new MetricRestartLevel(levelId, cameraPosition, health1, health2, difficultyType));
		}
	}

	public static void OnLevelComplete(int levelId, float health1, float health2, DifficultyType difficultyType)
	{
		if (IsEnabled())
		{
			metrics.Add(new MetricLevelComplete(levelId, health1, health2, difficultyType));
			SaveToFile();
		}
	}

	public static void OnExitToMainMenu(int levelId, Vector3 cameraPosition, float health1, float health2, DifficultyType difficultyType)
	{
		if (IsEnabled())
		{
			metrics.Add(new MetricExitToMainMenu(health1, health2, difficultyType));
			SaveToFile();
		}
	}

	public static void OnChangedDifficulty(int levelId, Vector3 cameraPosition, float health1, float health2, DifficultyType oldDifficultyType, DifficultyType newDifficultyType)
	{
		if (IsEnabled())
		{
			metrics.Add(new MetricChangedDifficulty(levelId, cameraPosition, health1, health2, oldDifficultyType, newDifficultyType));
		}
	}

	public static void SaveToStringBuilder(StringBuilder s, int depth)
	{
		string value = SaveLoad.separators[depth];
		depth++;
		for (int i = 0; i < metrics.Count; i++)
		{
			if (i != 0)
			{
				s.Append(value);
			}
			metrics[i].SaveToStringBuilder(s, depth);
		}
	}

	private static void SaveToFile()
	{
		StringBuilder stringBuilder = new StringBuilder();
		SaveToStringBuilder(stringBuilder, 0);
		string value = stringBuilder.ToString();
		try
		{
			using (StreamWriter streamWriter = new StreamWriter(sessionFileName))
			{
				streamWriter.Write(value);
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("Error writing metrics: " + ex.Message);
		}
	}

	public static void Init()
	{
		int num = 0;
		sessionFileName = baseFileName + num + ".txt";
		while (File.Exists(sessionFileName))
		{
			num++;
			sessionFileName = baseFileName + num + ".txt";
		}
	}
}
