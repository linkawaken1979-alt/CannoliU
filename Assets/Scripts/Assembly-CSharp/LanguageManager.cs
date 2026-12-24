using System.Collections.Generic;
using UnityEngine;

public class LanguageManager
{
	private static GameLanguage activeLanguage = null;

	private static List<GameLanguage> languages = new List<GameLanguage>();

	public static void Init()
	{
		AddLanguage(English.CreateObject());
		AddLanguage(Dutch.CreateObject());
		AddLanguage(German.CreateObject());
		ChangeLanguage(Language.CurrentSystemLanguage());
	}

	public static void AddLanguage(GameLanguage language)
	{
		languages.Add(language);
	}

	public static void ChangeLanguage(SystemLanguage newSystemLanguage)
	{
		GameLanguage gameLanguage = languages.Find((GameLanguage l) => l.systemLanguage == newSystemLanguage);
		if (gameLanguage == null)
		{
			Debug.LogWarning("Could not find a language named " + newSystemLanguage);
		}
		else
		{
			activeLanguage = gameLanguage;
		}
	}

	public static string GetText(string textId)
	{
		return activeLanguage.GetText(textId);
	}

	public static string[] GetLanguageNames()
	{
		string[] array = new string[languages.Count];
		for (int i = 0; i < languages.Count; i++)
		{
			array[i] = languages[i].systemLanguage.ToString();
		}
		return array;
	}
}
