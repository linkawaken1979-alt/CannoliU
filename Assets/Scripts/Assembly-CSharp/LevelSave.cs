using System;
using System.Text;
using UnityEngine;

public class LevelSave
{
	public LevelType levelType;

	public int checkpoint;

	public DifficultyType difficultyType;

	public UnitSave[] heroSaves;

	public void SaveToStringBuilder(StringBuilder sb, int depth)
	{
		string value = SaveLoad.separators[depth];
		depth++;
		sb.Append(levelType.Id);
		sb.Append(value);
		sb.Append(checkpoint);
		sb.Append(value);
		sb.Append(difficultyType.ID);
		for (int i = 0; i < heroSaves.Length; i++)
		{
			UnitSave unitSave = heroSaves[i];
			sb.Append(value);
			unitSave.SaveToStringBuilder(sb, depth);
		}
	}

	public void LoadFromString(string s, int depth, ref bool validSave)
	{
		if (string.IsNullOrEmpty(s))
		{
			validSave = false;
			Debug.LogWarning("Invalid level save string");
			return;
		}
		string[] separator = new string[1] { SaveLoad.separators[depth] };
		depth++;
		string[] array = s.Split(separator, StringSplitOptions.None);
		int index = 0;
		int result;
		SaveLoad.LoadEntry(array, ref index, ref validSave, out result);
		levelType = Data.GetLevelType(result);
		if (levelType == null)
		{
			validSave = false;
		}
		SaveLoad.LoadEntry(array, ref index, ref validSave, out checkpoint);
		int result2;
		SaveLoad.LoadEntry(array, ref index, ref validSave, out result2);
		difficultyType = Data.DifficultyTypeId2Object(result2);
		validSave = validSave && difficultyType != null;
		heroSaves = new UnitSave[array.Length - index];
		if (heroSaves.Length > 0)
		{
			for (int i = 0; i < heroSaves.Length; i++)
			{
				UnitSave unitSave = new UnitSave();
				unitSave.LoadFromString(array[index], depth, ref validSave);
				heroSaves[i] = unitSave;
				index++;
			}
		}
		else
		{
			validSave = false;
		}
	}
}
