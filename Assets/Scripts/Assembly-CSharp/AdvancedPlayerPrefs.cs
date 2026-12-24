using System;
using System.Collections;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
#if UNITY_WIIU
using WiiU = UnityEngine.WiiU;
#endif

public static class AdvancedPlayerPrefs
{
	private const string PARAMETERS_SEPERATOR = ";";

	private const string KEY_VALUE_SEPERATOR = ":";

	private static Hashtable playerPrefsHashtable = new Hashtable();

	private static bool hashTableChanged = false;

	private static string serializedOutput = string.Empty;

	private static string serializedInput = string.Empty;

	private static readonly string mainFileName = Application.persistentDataPath + "/AdvancedPlayerPrefs.txt";

	private static readonly string backupFileName = Application.persistentDataPath + "/Backup.txt";

	private static byte[] bytes = Encoding.ASCII.GetBytes("zeroRDxF");

	public static bool LoadMainSave()
	{
		playerPrefsHashtable.Clear();
		return LoadSaveFile(mainFileName);
	}

	public static void PS4StoreSaveData(string text)
	{
		OnScreenLog.Add("PS4StoreSaveData " + text);
		playerPrefsHashtable.Clear();
		serializedInput = text;
		Deserialize();
		SettingsSave.Load();
		Stats.Load();
	}

	public static void LoadMainSaveXbox(int userID)
	{
	}

	public static bool LoadBackupSave()
	{
		playerPrefsHashtable.Clear();
		return LoadSaveFile(backupFileName);
	}

	private static bool LoadSaveFile(string fileName)
	{
		if (File.Exists(fileName))
		{
			try
			{
				using (StreamReader streamReader = new StreamReader(fileName))
				{
					serializedInput = streamReader.ReadToEnd();
					Deserialize();
				}
				return true;
			}
			catch
			{
			}
		}
		else
		{
			try
			{
				string text = "Guns Gore and Cannoli";
				string newValue = "Guns_ Gore and Cannoli";
				if (fileName.Contains(text))
				{
					fileName = fileName.Replace(text, newValue);
					if (File.Exists(fileName))
					{
						using (StreamReader streamReader2 = new StreamReader(fileName))
						{
							serializedInput = streamReader2.ReadToEnd();
							Deserialize();
						}
						return true;
					}
				}
			}
			catch
			{
			}
		}
		return false;
	}

	public static bool HasKey(string key)
	{
		return playerPrefsHashtable.ContainsKey(key);
	}

	public static void SetString(string key, string value)
	{
		if (!playerPrefsHashtable.ContainsKey(key))
		{
			playerPrefsHashtable.Add(key, value);
		}
		else
		{
			playerPrefsHashtable[key] = value;
		}
		hashTableChanged = true;
	}

	public static void SetInt(string key, int value)
	{
		if (!playerPrefsHashtable.ContainsKey(key))
		{
			playerPrefsHashtable.Add(key, value);
		}
		else
		{
			playerPrefsHashtable[key] = value;
		}
		hashTableChanged = true;
	}

	public static void SetFloat(string key, float value)
	{
		if (!playerPrefsHashtable.ContainsKey(key))
		{
			playerPrefsHashtable.Add(key, value);
		}
		else
		{
			playerPrefsHashtable[key] = value;
		}
		hashTableChanged = true;
	}

	public static void SetBool(string key, bool value)
	{
		if (!playerPrefsHashtable.ContainsKey(key))
		{
			playerPrefsHashtable.Add(key, value);
		}
		else
		{
			playerPrefsHashtable[key] = value;
		}
		hashTableChanged = true;
	}

	public static string GetString(string key)
	{
		if (playerPrefsHashtable.ContainsKey(key))
		{
			return playerPrefsHashtable[key].ToString();
		}
		return null;
	}

	public static string GetString(string key, string defaultValue)
	{
		if (playerPrefsHashtable.ContainsKey(key))
		{
			return playerPrefsHashtable[key].ToString();
		}
		playerPrefsHashtable.Add(key, defaultValue);
		hashTableChanged = true;
		return defaultValue;
	}

	public static int GetInt(string key)
	{
		if (playerPrefsHashtable.ContainsKey(key))
		{
			return (int)playerPrefsHashtable[key];
		}
		return 0;
	}

	public static int GetInt(string key, int defaultValue)
	{
		if (playerPrefsHashtable.ContainsKey(key))
		{
			return (int)playerPrefsHashtable[key];
		}
		playerPrefsHashtable.Add(key, defaultValue);
		hashTableChanged = true;
		return defaultValue;
	}

	public static float GetFloat(string key)
	{
		if (playerPrefsHashtable.ContainsKey(key))
		{
			return (float)playerPrefsHashtable[key];
		}
		return 0f;
	}

	public static float GetFloat(string key, float defaultValue)
	{
		if (playerPrefsHashtable.ContainsKey(key))
		{
			return (float)playerPrefsHashtable[key];
		}
		playerPrefsHashtable.Add(key, defaultValue);
		hashTableChanged = true;
		return defaultValue;
	}

	public static bool GetBool(string key)
	{
		if (playerPrefsHashtable.ContainsKey(key))
		{
			return (bool)playerPrefsHashtable[key];
		}
		return false;
	}

	public static bool GetBool(string key, bool defaultValue)
	{
		if (playerPrefsHashtable.ContainsKey(key))
		{
			return (bool)playerPrefsHashtable[key];
		}
		playerPrefsHashtable.Add(key, defaultValue);
		hashTableChanged = true;
		return defaultValue;
	}

	public static void DeleteKey(string key)
	{
		hashTableChanged = true;
		playerPrefsHashtable.Remove(key);
	}

	public static void DeleteAll()
	{
		hashTableChanged = true;
		playerPrefsHashtable.Clear();
	}

	public static void Flush(bool alsoFlushToBackup)
	{
		if (hashTableChanged)
		{
			Serialize();
			string content = serializedOutput;
			serializedOutput = string.Empty;
			hashTableChanged = false;
#if UNITY_PS4
			PS4SaveDataManager.Instance.Save(content);
#else
			SaveFilesToDisk(alsoFlushToBackup, content);
#endif
		}
	}

	private static void SaveFilesToDisk(bool alsoFlushToBackup, string content)
	{
		try
		{
			using (StreamWriter streamWriter = new StreamWriter(mainFileName))
			{
				streamWriter.Write(content);
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("Error writing to main file: " + ex.Message);
		}
		if (alsoFlushToBackup)
		{
			try
			{
				using (StreamWriter streamWriter2 = new StreamWriter(backupFileName))
				{
					streamWriter2.Write(content);
				}
			}
			catch (Exception ex2)
			{
				Debug.LogWarning("Error writing to backup file: " + ex2.Message);
			}
		}
		PlayerPrefs.Save();
#if UNITY_WIIU
		try
		{
			if (WiiU.Save.saveSystemInitialized)
			{
				WiiU.SaveCommand saveCommand = WiiU.Save.SaveCommand(WiiU.Save.accountNo);
				saveCommand.FlushQuota(WiiU.Save.FSRetFlag.None);
			}
		}
		catch (Exception ex3)
		{
			Debug.LogWarning("Error flushing Wii U save data: " + ex3.Message);
		}
#endif
	}

	private static void Serialize()
	{
		IDictionaryEnumerator enumerator = playerPrefsHashtable.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (serializedOutput != string.Empty)
			{
				serializedOutput += " ; ";
			}
			string text = serializedOutput;
			serializedOutput = text + EscapeNonSeperators(enumerator.Key.ToString()) + " : " + EscapeNonSeperators(enumerator.Value.ToString()) + " : " + TypeValueToString(enumerator.Value.GetType());
		}
		serializedOutput = Encrypt(serializedOutput);
	}

	private static void Deserialize()
	{
		serializedInput = Decrypt(serializedInput);
		string[] array = serializedInput.Split(new string[1] { " ; " }, StringSplitOptions.None);
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split(new string[1] { " : " }, StringSplitOptions.None);
			if (array3.Length >= 3)
			{
				playerPrefsHashtable.Add(DeEscapeNonSeperators(array3[0]), GetTypeValue(array3[2], DeEscapeNonSeperators(array3[1])));
			}
		}
	}

	private static string EscapeNonSeperators(string inputToEscape)
	{
		inputToEscape = inputToEscape.Replace(":", "\\:");
		inputToEscape = inputToEscape.Replace(";", "\\;");
		return inputToEscape;
	}

	private static string DeEscapeNonSeperators(string inputToDeEscape)
	{
		inputToDeEscape = inputToDeEscape.Replace("\\:", ":");
		inputToDeEscape = inputToDeEscape.Replace("\\;", ";");
		return inputToDeEscape;
	}

	public static string TypeValueToString(Type type)
	{
		if (typeof(string) == type)
		{
			return "s";
		}
		if (typeof(int) == type)
		{
			return "i";
		}
		if (typeof(bool) == type)
		{
			return "b";
		}
		if (typeof(float) == type)
		{
			return "e";
		}
		Debug.LogWarning("Uknown type " + type.ToString());
		return string.Empty;
	}

	public static object GetTypeValue(string typeName, string value)
	{
		switch (typeName)
		{
		case "s":
			return value.ToString();
		case "i":
			return Convert.ToInt32(value);
		case "b":
			return Convert.ToBoolean(value);
		case "e":
			return Convert.ToSingle(value);
		default:
			Debug.LogError("Unsupported type: " + typeName);
			return null;
		}
	}

	public static string Encrypt(string originalString)
	{
		if (string.IsNullOrEmpty(originalString))
		{
			return string.Empty;
		}
		try
		{
			DESCryptoServiceProvider dESCryptoServiceProvider = new DESCryptoServiceProvider();
			MemoryStream memoryStream = new MemoryStream();
			CryptoStream cryptoStream = new CryptoStream(memoryStream, dESCryptoServiceProvider.CreateEncryptor(bytes, bytes), CryptoStreamMode.Write);
			StreamWriter streamWriter = new StreamWriter(cryptoStream);
			streamWriter.Write(originalString);
			streamWriter.Flush();
			cryptoStream.FlushFinalBlock();
			streamWriter.Flush();
			return Convert.ToBase64String(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
		}
		catch
		{
			return string.Empty;
		}
	}

	public static string Decrypt(string cryptedString)
	{
		if (string.IsNullOrEmpty(cryptedString))
		{
			return string.Empty;
		}
		try
		{
			DESCryptoServiceProvider dESCryptoServiceProvider = new DESCryptoServiceProvider();
			MemoryStream stream = new MemoryStream(Convert.FromBase64String(cryptedString));
			CryptoStream stream2 = new CryptoStream(stream, dESCryptoServiceProvider.CreateDecryptor(bytes, bytes), CryptoStreamMode.Read);
			StreamReader streamReader = new StreamReader(stream2);
			return streamReader.ReadToEnd();
		}
		catch
		{
			return string.Empty;
		}
	}
}
