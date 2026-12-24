using System.Text;
using UnityEngine;

public static class SaveLoad
{
	public static readonly string[] separators = new string[4] { "$", "@", "%", "#" };

	private static readonly char[] vectorSeparators = new char[1] { ' ' };

	public static void LoadEntry(string[] entries, ref int index, ref bool validSave, out string result)
	{
		if (index < entries.Length)
		{
			result = entries[index];
		}
		else
		{
			validSave = false;
			result = string.Empty;
		}
		index++;
	}

	public static void LoadEntry(string[] entries, ref int index, ref bool validSave, out bool result)
	{
		if (index < entries.Length)
		{
			BoolParse(entries[index], ref validSave, out result);
		}
		else
		{
			validSave = false;
			result = false;
		}
		index++;
	}

	public static void LoadEntry(string[] entries, ref int index, ref bool validSave, out float result)
	{
		if (index < entries.Length)
		{
			if (!float.TryParse(entries[index], out result))
			{
				validSave = false;
			}
		}
		else
		{
			validSave = false;
			result = 0f;
		}
		index++;
	}

	public static void LoadEntry(string[] entries, ref int index, ref bool validSave, out Vector2 result)
	{
		if (index < entries.Length)
		{
			Vector2Parse(entries[index], ref validSave, out result);
		}
		else
		{
			validSave = false;
			result = default(Vector2);
		}
		index++;
	}

	public static void LoadEntry(string[] entries, ref int index, ref bool validSave, out int result)
	{
		if (index < entries.Length)
		{
			if (!int.TryParse(entries[index], out result))
			{
				validSave = false;
			}
		}
		else
		{
			validSave = false;
			result = 0;
		}
		index++;
	}

	public static void LoadEntry(string entry, ref int index, int length, ref bool validSave, out int result)
	{
		if (length < 0)
		{
			IntParse(entry.Substring(index), ref validSave, out result);
		}
		else if (index + length <= entry.Length)
		{
			IntParse(entry.Substring(index, length), ref validSave, out result);
		}
		else
		{
			validSave = false;
			result = 0;
		}
		index += length;
	}

	public static string[] SplitInFixedLengths(string s, int length)
	{
		int length2 = s.Length;
		string[] array = new string[Mathf.CeilToInt((float)length2 / (float)length)];
		for (int i = 0; i * length < length2; i++)
		{
			int num = i * length;
			array[i] = s.Substring(num, Mathf.Min(length2 - num, length));
		}
		return array;
	}

	public static string[] SplitByLengths(string s, int[] lengths)
	{
		string[] array = new string[lengths.Length];
		int num = 0;
		for (int i = 0; i < lengths.Length; i++)
		{
			int num2 = lengths[i];
			array[i] = s.Substring(num, num2);
			num += num2;
		}
		return array;
	}

	public static string IntToFixedLengthString(int i, int fixedDigits)
	{
		if (i.ToString().Length > fixedDigits)
		{
			int j = 0;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			for (; j < fixedDigits; j++)
			{
				num -= 9 * num3;
				num3 = ((num3 == 0) ? 1 : (num3 * 10));
				num2 += 9 * num3;
			}
			i = Mathf.Clamp(i, num, num2);
		}
		bool flag = i < 0;
		string text;
		if (flag)
		{
			text = (-i).ToString();
			fixedDigits--;
		}
		else
		{
			text = i.ToString();
		}
		while (text.Length < fixedDigits)
		{
			text = "0" + text;
		}
		return ((!flag) ? string.Empty : "-") + text;
	}

	public static string ToCompactString(bool b)
	{
		return (!b) ? "0" : "1";
	}

	public static string ToCompactString(Vector2 v2)
	{
		return v2.x + " " + v2.y;
	}

	public static string ToCompactString(Vector3 v3)
	{
		return v3.x + " " + v3.y + " " + v3.z;
	}

	public static void BoolParse(string s, ref bool validSave, out bool result)
	{
		if (s == "0")
		{
			result = false;
		}
		else if (s == "1")
		{
			result = true;
		}
		else if (!bool.TryParse(s, out result))
		{
			validSave = false;
		}
	}

	public static void FloatParse(string s, ref bool validSave, out float result)
	{
		if (!float.TryParse(s, out result))
		{
			validSave = false;
		}
	}

	public static void IntParse(string s, ref bool validSave, out int result)
	{
		if (!int.TryParse(s, out result))
		{
			validSave = false;
		}
	}

	public static void Vector2Parse(string s, ref bool validSave, out Vector2 result)
	{
		string[] array = s.Split(vectorSeparators);
		result = new Vector2(0f, 0f);
		if (array.Length >= 2)
		{
			FloatParse(array[0], ref validSave, out result.x);
			FloatParse(array[1], ref validSave, out result.y);
		}
		else
		{
			validSave = false;
		}
	}

	public static void SaveToFile(bool alsoSaveBackup)
	{
		AdvancedPlayerPrefs.Flush(alsoSaveBackup);
	}

	public static void SaveLevelCheckpoint(LevelSave levelSave)
	{
		StringBuilder stringBuilder = new StringBuilder();
		levelSave.SaveToStringBuilder(stringBuilder, 0);
		AdvancedPlayerPrefs.SetString("lastGameSave", stringBuilder.ToString());
	}

	public static LevelSave GetLastCheckpointSave()
	{
		return GetLevelSave("lastGameSave");
	}

	public static SettingsSave GetSettingsSave()
	{
		if (AdvancedPlayerPrefs.HasKey("settings"))
		{
			string s = AdvancedPlayerPrefs.GetString("settings");
			SettingsSave settingsSave = new SettingsSave();
			bool validSave = true;
			settingsSave.LoadFromString(s, 0, ref validSave);
			if (validSave)
			{
				return settingsSave;
			}
		}
		else
		{
			Debug.Log("GetSettingsSave could not find settings");
		}
		return null;
	}

	public static LevelSave GetVersusSave(LevelType levelType)
	{
		LevelSave levelSave = new LevelSave();
		levelSave.levelType = levelType;
		levelSave.checkpoint = 0;
		UnitSave[] array = new UnitSave[4];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = GetVersusHeroSave(levelType, i);
		}
		levelSave.heroSaves = array;
		levelSave.difficultyType = Data.normalDifficultyType;
		return levelSave;
	}

	public static UnitSave GetVersusHeroSave(LevelType levelType, int heroIndex)
	{
		HeroType heroType = Data.versusHeroTypes[heroIndex];
		UnitType unitType = heroType.UnitType;
		UnitSave unitSave = new UnitSave();
		unitSave.hitPoints = unitType.StartHitPoints;
		unitSave.standardInventoryWeaponSaves = new InventoryWeaponSave[unitType.StandardWeapons.Length];
		for (int i = 0; i < unitSave.standardInventoryWeaponSaves.Length; i++)
		{
			unitSave.standardInventoryWeaponSaves[i] = new InventoryWeaponSave();
		}
		unitSave.throwableInventoryWeaponSaves = new InventoryWeaponSave[unitType.ThrowableWeapons.Length];
		for (int j = 0; j < unitSave.throwableInventoryWeaponSaves.Length; j++)
		{
			unitSave.throwableInventoryWeaponSaves[j] = new InventoryWeaponSave();
		}
		unitSave.ModifyWeapon(unitType, VersusSettings.Instance.weaponFamilyType.GetWeaponType(0), true, true, 0, true);
		return unitSave;
	}

	public static LevelSave GetBaseChapterSelectSave(LevelType levelType, DifficultyType difficultyType)
	{
		LevelSave levelSave = new LevelSave();
		levelSave.levelType = levelType;
		levelSave.checkpoint = 0;
		UnitSave[] array = new UnitSave[4];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = GetChapterSelectHeroSave(levelType, i);
		}
		levelSave.heroSaves = array;
		levelSave.difficultyType = difficultyType;
		return levelSave;
	}

	public static UnitSave GetChapterSelectHeroSave(LevelType levelType, int heroIndex)
	{
		HeroType heroType = Data.heroTypes[heroIndex];
		UnitType unitType = heroType.UnitType;
		UnitSave unitSave = new UnitSave();
		unitSave.hitPoints = unitType.StartHitPoints;
		unitSave.standardInventoryWeaponSaves = new InventoryWeaponSave[unitType.StandardWeapons.Length];
		for (int i = 0; i < unitSave.standardInventoryWeaponSaves.Length; i++)
		{
			unitSave.standardInventoryWeaponSaves[i] = new InventoryWeaponSave();
		}
		unitSave.throwableInventoryWeaponSaves = new InventoryWeaponSave[unitType.ThrowableWeapons.Length];
		for (int j = 0; j < unitSave.throwableInventoryWeaponSaves.Length; j++)
		{
			unitSave.throwableInventoryWeaponSaves[j] = new InventoryWeaponSave();
		}
		unitSave.ModifyWeapon(unitType, Data.pistolWeaponType, true, true, 0, true);
		if (levelType == null)
		{
			unitSave.ModifyWeapon(unitType, Data.luparaWeaponType, true, true, 20);
			unitSave.ModifyWeapon(unitType, Data.tommyGunWeaponType, true, true, 100, true);
			unitSave.ModifyWeapon(unitType, Data.magnumWeaponType, true, true, 16);
			unitSave.ModifyWeapon(unitType, Data.shotgunWeaponType, true, true, 18);
			unitSave.ModifyWeapon(unitType, Data.flameThrowerWeaponType, true, true, 20);
			unitSave.ModifyWeapon(unitType, Data.bazookaWeaponType, true, true, 3);
			unitSave.ModifyWeapon(unitType, Data.maximGunWeaponType, true, true, 70);
			unitSave.ModifyWeapon(unitType, Data.teslaCoilWeaponType, true, true, 15);
			unitSave.ModifyWeapon(unitType, Data.grenadeWeaponType, true, true, 6);
			unitSave.ModifyWeapon(unitType, Data.molotovWeaponType, true, true, 6);
		}
		else
		{
			int id = levelType.Id;
			if (id != Data.boatLevelType.Id)
			{
				if (id == Data.harbourLevelType.Id)
				{
					unitSave.ModifyWeapon(unitType, Data.luparaWeaponType, true, true, 10);
					unitSave.ModifyWeapon(unitType, Data.tommyGunWeaponType, true, true, 50, true);
					unitSave.ModifyWeapon(unitType, Data.grenadeWeaponType, true, true, 3);
				}
				else if (id == Data.harbourLevelPart2Type.Id)
				{
					unitSave.ModifyWeapon(unitType, Data.luparaWeaponType, true, true, 12);
					unitSave.ModifyWeapon(unitType, Data.tommyGunWeaponType, true, true, 50, true);
					unitSave.ModifyWeapon(unitType, Data.magnumWeaponType, true, true, 8);
					unitSave.ModifyWeapon(unitType, Data.grenadeWeaponType, true, true, 3);
					unitSave.ModifyWeapon(unitType, Data.molotovWeaponType, true, true, 3);
				}
				else if (id == Data.alleyStreetLevelType.Id)
				{
					unitSave.ModifyWeapon(unitType, Data.luparaWeaponType, true, true, 14);
					unitSave.ModifyWeapon(unitType, Data.tommyGunWeaponType, true, true, 70, true);
					unitSave.ModifyWeapon(unitType, Data.magnumWeaponType, true, true, 12);
					unitSave.ModifyWeapon(unitType, Data.shotgunWeaponType, true, true, 8);
					unitSave.ModifyWeapon(unitType, Data.grenadeWeaponType, true, true, 3);
					unitSave.ModifyWeapon(unitType, Data.molotovWeaponType, true, true, 3);
				}
				else if (id == Data.stripclubLevelType.Id)
				{
					unitSave.ModifyWeapon(unitType, Data.luparaWeaponType, true, true, 16);
					unitSave.ModifyWeapon(unitType, Data.tommyGunWeaponType, true, true, 70, true);
					unitSave.ModifyWeapon(unitType, Data.magnumWeaponType, true, true, 12);
					unitSave.ModifyWeapon(unitType, Data.shotgunWeaponType, true, true, 14);
					unitSave.ModifyWeapon(unitType, Data.grenadeWeaponType, true, true, 3);
					unitSave.ModifyWeapon(unitType, Data.molotovWeaponType, true, true, 3);
				}
				else if (id == Data.bridgeLevelType.Id)
				{
					unitSave.ModifyWeapon(unitType, Data.luparaWeaponType, true, true, 18);
					unitSave.ModifyWeapon(unitType, Data.tommyGunWeaponType, true, true, 70, true);
					unitSave.ModifyWeapon(unitType, Data.magnumWeaponType, true, true, 12);
					unitSave.ModifyWeapon(unitType, Data.shotgunWeaponType, true, true, 14);
					unitSave.ModifyWeapon(unitType, Data.flameThrowerWeaponType, true, true, 15);
					unitSave.ModifyWeapon(unitType, Data.grenadeWeaponType, true, true, 3);
					unitSave.ModifyWeapon(unitType, Data.molotovWeaponType, true, true, 3);
				}
				else if (id == Data.brokenBridgeLevelType.Id)
				{
					unitSave.ModifyWeapon(unitType, Data.luparaWeaponType, true, true, 20);
					unitSave.ModifyWeapon(unitType, Data.tommyGunWeaponType, true, true, 80, true);
					unitSave.ModifyWeapon(unitType, Data.magnumWeaponType, true, true, 12);
					unitSave.ModifyWeapon(unitType, Data.shotgunWeaponType, true, true, 16);
					unitSave.ModifyWeapon(unitType, Data.flameThrowerWeaponType, true, true, 15);
					unitSave.ModifyWeapon(unitType, Data.bazookaWeaponType, true, true, 3);
					unitSave.ModifyWeapon(unitType, Data.grenadeWeaponType, true, true, 3);
					unitSave.ModifyWeapon(unitType, Data.molotovWeaponType, true, true, 3);
				}
				else if (id == Data.sewersLevelType.Id)
				{
					unitSave.ModifyWeapon(unitType, Data.luparaWeaponType, true, true, 20);
					unitSave.ModifyWeapon(unitType, Data.tommyGunWeaponType, true, true, 80, true);
					unitSave.ModifyWeapon(unitType, Data.magnumWeaponType, true, true, 14);
					unitSave.ModifyWeapon(unitType, Data.shotgunWeaponType, true, true, 16);
					unitSave.ModifyWeapon(unitType, Data.flameThrowerWeaponType, true, true, 15);
					unitSave.ModifyWeapon(unitType, Data.bazookaWeaponType, true, true, 3);
					unitSave.ModifyWeapon(unitType, Data.grenadeWeaponType, true, true, 3);
					unitSave.ModifyWeapon(unitType, Data.molotovWeaponType, true, true, 3);
				}
				else if (id == Data.sewersPart2LevelType.Id)
				{
					unitSave.ModifyWeapon(unitType, Data.luparaWeaponType, true, true, 20);
					unitSave.ModifyWeapon(unitType, Data.tommyGunWeaponType, true, true, 80, true);
					unitSave.ModifyWeapon(unitType, Data.magnumWeaponType, true, true, 14);
					unitSave.ModifyWeapon(unitType, Data.shotgunWeaponType, true, true, 16);
					unitSave.ModifyWeapon(unitType, Data.flameThrowerWeaponType, true, true, 15);
					unitSave.ModifyWeapon(unitType, Data.bazookaWeaponType, true, true, 3);
					unitSave.ModifyWeapon(unitType, Data.maximGunWeaponType, true, true, 40);
					unitSave.ModifyWeapon(unitType, Data.grenadeWeaponType, true, true, 3);
					unitSave.ModifyWeapon(unitType, Data.molotovWeaponType, true, true, 3);
				}
				else if (id == Data.secretLabType.Id)
				{
					unitSave.ModifyWeapon(unitType, Data.luparaWeaponType, true, true, 20);
					unitSave.ModifyWeapon(unitType, Data.tommyGunWeaponType, true, true, 100, true);
					unitSave.ModifyWeapon(unitType, Data.magnumWeaponType, true, true, 14);
					unitSave.ModifyWeapon(unitType, Data.shotgunWeaponType, true, true, 16);
					unitSave.ModifyWeapon(unitType, Data.flameThrowerWeaponType, true, true, 20);
					unitSave.ModifyWeapon(unitType, Data.bazookaWeaponType, true, true, 3);
					unitSave.ModifyWeapon(unitType, Data.maximGunWeaponType, true, true, 50);
					unitSave.ModifyWeapon(unitType, Data.teslaCoilWeaponType, true, true, 15);
					unitSave.ModifyWeapon(unitType, Data.grenadeWeaponType, true, true, 3);
					unitSave.ModifyWeapon(unitType, Data.molotovWeaponType, true, true, 3);
				}
				else if (id == Data.constructionSiteType.Id)
				{
					unitSave.ModifyWeapon(unitType, Data.luparaWeaponType, true, true, 20);
					unitSave.ModifyWeapon(unitType, Data.tommyGunWeaponType, true, true, 100, true);
					unitSave.ModifyWeapon(unitType, Data.magnumWeaponType, true, true, 16);
					unitSave.ModifyWeapon(unitType, Data.shotgunWeaponType, true, true, 18);
					unitSave.ModifyWeapon(unitType, Data.flameThrowerWeaponType, true, true, 20);
					unitSave.ModifyWeapon(unitType, Data.bazookaWeaponType, true, true, 3);
					unitSave.ModifyWeapon(unitType, Data.maximGunWeaponType, true, true, 60);
					unitSave.ModifyWeapon(unitType, Data.teslaCoilWeaponType, true, true, 15);
					unitSave.ModifyWeapon(unitType, Data.grenadeWeaponType, true, true, 3);
					unitSave.ModifyWeapon(unitType, Data.molotovWeaponType, true, true, 3);
				}
				else if (id == Data.rooftopLevelType.Id)
				{
					unitSave.ModifyWeapon(unitType, Data.luparaWeaponType, true, true, 20);
					unitSave.ModifyWeapon(unitType, Data.tommyGunWeaponType, true, true, 100, true);
					unitSave.ModifyWeapon(unitType, Data.magnumWeaponType, true, true, 16);
					unitSave.ModifyWeapon(unitType, Data.shotgunWeaponType, true, true, 18);
					unitSave.ModifyWeapon(unitType, Data.flameThrowerWeaponType, true, true, 20);
					unitSave.ModifyWeapon(unitType, Data.bazookaWeaponType, true, true, 3);
					unitSave.ModifyWeapon(unitType, Data.maximGunWeaponType, true, true, 70);
					unitSave.ModifyWeapon(unitType, Data.teslaCoilWeaponType, true, true, 15);
					unitSave.ModifyWeapon(unitType, Data.grenadeWeaponType, true, true, 3);
					unitSave.ModifyWeapon(unitType, Data.molotovWeaponType, true, true, 3);
				}
			}
		}
		return unitSave;
	}

	public static LevelSave GetChapterSelectSave(LevelType levelType)
	{
		return GetChapterSelectSave(levelType.Id);
	}

	public static LevelSave GetChapterSelectSave(int levelTypeId)
	{
		return GetLevelSave("level" + levelTypeId);
	}

	private static LevelSave GetLevelSave(string key)
	{
		if (AdvancedPlayerPrefs.HasKey(key))
		{
			string s = AdvancedPlayerPrefs.GetString(key);
			LevelSave levelSave = new LevelSave();
			bool validSave = true;
			levelSave.LoadFromString(s, 0, ref validSave);
			if (validSave)
			{
				return levelSave;
			}
		}
		return null;
	}

	public static void SaveLevelChapter(LevelSave levelSave)
	{
		StringBuilder stringBuilder = new StringBuilder();
		levelSave.SaveToStringBuilder(stringBuilder, 0);
		AdvancedPlayerPrefs.SetString("level" + levelSave.levelType.Id, stringBuilder.ToString());
	}

	public static bool HasLevelSave(LevelType levelType)
	{
		return AdvancedPlayerPrefs.HasKey("LevelSave" + levelType.Id);
	}

	public static LevelSave GetHighestLevelSave()
	{
		LevelSave result = null;
		LevelType[] levelTypes = Data.levelTypes;
		foreach (LevelType levelType in levelTypes)
		{
			if (levelType.IsCoopLevel && GetChapterSelectSave(levelType) != null)
			{
				result = GetChapterSelectSave(levelType);
			}
		}
		return result;
	}

	public static int GetProgress()
	{
		if (AdvancedPlayerPrefs.HasKey("progress"))
		{
			return AdvancedPlayerPrefs.GetInt("progress");
		}
		return 0;
	}

	public static void SetProgress(int progress)
	{
		AdvancedPlayerPrefs.SetInt("progress", progress);
		AdvancedPlayerPrefs.Flush(false);
	}
}
