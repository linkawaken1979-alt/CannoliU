using System.Collections.Generic;

public class VersusSettings
{
	public enum GameType
	{
		DEATHMATCH = 0,
		LAST_MAN_STANDING = 1
	}

	public static bool activeVersusPlayers;

	public static bool returnedFromVersusGame;

	public static bool returnedToMainMenuFromSettingsAfterVersusGame;

	private static VersusSettings instance;

	public LevelType[] versusLevels;

	public GameType gameType;

	public WeaponFamilyType weaponFamilyType;

	public LevelType levelType;

	public VersusDifficultyType aiDifficultyType;

	public int killLimit;

	public float timeLimit;

	public static VersusSettings Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new VersusSettings();
				instance.Init();
			}
			return instance;
		}
	}

	public bool HasKillLimit
	{
		get
		{
			return killLimit > 0;
		}
	}

	public int GetKillLimit
	{
		get
		{
			return killLimit;
		}
	}

	public bool HasTimeLimit
	{
		get
		{
			return timeLimit > 0f;
		}
	}

	public float GetTimeLimit
	{
		get
		{
			return timeLimit;
		}
	}

	protected VersusSettings()
	{
	}

	public void Reset()
	{
		gameType = GameType.DEATHMATCH;
		levelType = versusLevels[0];
		weaponFamilyType = Data.weaponFamilyTypes[0];
		timeLimit = Data.versusTimeLimits[0];
		killLimit = 10;
		aiDifficultyType = Data.normalVersusDifficultyType;
	}

	private void Init()
	{
		List<LevelType> list = new List<LevelType>();
		LevelType[] levelTypes = Data.levelTypes;
		for (int i = 0; i < levelTypes.Length; i++)
		{
			if (levelTypes[i].IsVersusLevel)
			{
				list.Add(levelTypes[i]);
			}
		}
		versusLevels = list.ToArray();
		Reset();
	}
}
