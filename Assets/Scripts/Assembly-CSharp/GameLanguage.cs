using System.Collections.Generic;
using UnityEngine;

public class GameLanguage
{
	private Dictionary<string, string> dictionary = new Dictionary<string, string>();

	public SystemLanguage systemLanguage { get; private set; }

	public GameLanguage(SystemLanguage systemLanguage)
	{
		this.systemLanguage = systemLanguage;
	}

	public void AddText(string id, string text)
	{
		if (dictionary.ContainsKey(id))
		{
			Debug.LogWarning("Duplicate key");
		}
		dictionary.Add(id, text);
	}

	public string GetText(string id)
	{
		if (dictionary.ContainsKey(id))
		{
			return dictionary[id];
		}
		Debug.LogWarning("Could not find text id " + id + " in language " + systemLanguage);
		return "missing: " + id;
	}
}
