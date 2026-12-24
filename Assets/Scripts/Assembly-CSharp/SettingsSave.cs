using System;
using System.Text;
using UnityEngine;

public class SettingsSave
{
	public static readonly float DEFAULT_MAX_MUSIC_VOLUME = 0.9f;

	public static readonly float DEFAULT_MAX_SFX_VOLUME = 0.9f;

	public static float MAX_MUSIC_VOLUME = 0.9f;

	public static float MAX_SFX_VOLUME = 0.9f;

	public static int DEFAULT_RESOLUTION = 16;

	public static int currentResolution = -1;

	public static readonly bool DEFAULT_FULLSCREEN_ENABLED = true;

	public static bool fullscreenEnabled = DEFAULT_FULLSCREEN_ENABLED;

	public static readonly bool DEFAULT_VIBRATION_ENABLED = true;

	public static bool vibrationEnabled = DEFAULT_VIBRATION_ENABLED;

	public static readonly bool DEFAULT_SUBTITLES_ENABLED = true;

	public static bool subtitlesEnabled = DEFAULT_SUBTITLES_ENABLED;

	public static readonly bool DEFAULT_TIPS_ENABLED = false;

	public static readonly bool DEFAULT_FLIP_Y_CUTSCENES_ENABLED = false;

	public static bool flipYCutscenesEnabled = DEFAULT_FLIP_Y_CUTSCENES_ENABLED;

	public static readonly bool DEFAULT_ACHIEVEMENT_HELP_ENABLED = false;

	public static bool achievementHelpEnabled = DEFAULT_ACHIEVEMENT_HELP_ENABLED;

	public static readonly bool DEFAULT_ALTERNATIVE_CUTSCENES_PLAYER = false;

	public static bool alternativeCutscenesPlayerEnabled = DEFAULT_ALTERNATIVE_CUTSCENES_PLAYER;

	public static readonly int[] DEFAULT_KEYBINDING_TYPE = new int[4] { 8, 9, 10, 11 };

	public static int[] playerKeybindingTypes = new int[4]
	{
		DEFAULT_KEYBINDING_TYPE[0],
		DEFAULT_KEYBINDING_TYPE[1],
		DEFAULT_KEYBINDING_TYPE[2],
		DEFAULT_KEYBINDING_TYPE[3]
	};

	public static int AMOUNT_PLAYERS = 1;

	public static bool askedForLanguageAtStart = false;

	public static void UpdateScreenResolution()
	{
		Screen.SetResolution(Data.screenResolutionTypes[currentResolution].Width, Data.screenResolutionTypes[currentResolution].Height, fullscreenEnabled);
	}

	public static void Load()
	{
		SettingsSave settingsSave = SaveLoad.GetSettingsSave();
		if (settingsSave != null)
		{
		}
		playerKeybindingTypes[0] = DEFAULT_KEYBINDING_TYPE[0];
		playerKeybindingTypes[1] = DEFAULT_KEYBINDING_TYPE[1];
		playerKeybindingTypes[2] = DEFAULT_KEYBINDING_TYPE[2];
		playerKeybindingTypes[3] = DEFAULT_KEYBINDING_TYPE[3];
	}

	public static void WriteSaveSettingsFileToPlayerPrefs()
	{
		StringBuilder stringBuilder = new StringBuilder();
		SaveToStringBuilder(stringBuilder, 0);
		AdvancedPlayerPrefs.SetString("settings", stringBuilder.ToString());
		SaveLoad.SaveToFile(true);
	}

	public static void SaveToStringBuilder(StringBuilder sb, int depth)
	{
		string value = SaveLoad.separators[depth];
		depth++;
		sb.Append(MAX_MUSIC_VOLUME);
		sb.Append(value);
		sb.Append(MAX_SFX_VOLUME);
		sb.Append(value);
		sb.Append(currentResolution);
		sb.Append(value);
		sb.Append(fullscreenEnabled);
		sb.Append(value);
		sb.Append(subtitlesEnabled);
		sb.Append(value);
		for (int i = 0; i < 4; i++)
		{
			sb.Append(playerKeybindingTypes[i]);
			sb.Append(value);
		}
		sb.Append(askedForLanguageAtStart);
		sb.Append(value);
		sb.Append(vibrationEnabled);
		sb.Append(value);
		sb.Append(flipYCutscenesEnabled);
		sb.Append(value);
		sb.Append(achievementHelpEnabled);
		sb.Append(value);
		sb.Append(alternativeCutscenesPlayerEnabled);
	}

	public void LoadFromString(string s, int depth, ref bool validSave)
	{
		if (string.IsNullOrEmpty(s))
		{
			validSave = false;
			Debug.LogWarning("Invalid settings save string");
			return;
		}
		string[] separator = new string[1] { SaveLoad.separators[depth] };
		depth++;
		string[] array = s.Split(separator, StringSplitOptions.None);
		int index = 0;
		SaveLoad.LoadEntry(array, ref index, ref validSave, out MAX_MUSIC_VOLUME);
		MAX_MUSIC_VOLUME = Mathf.Clamp(MAX_MUSIC_VOLUME, 0f, DEFAULT_MAX_MUSIC_VOLUME);
		SaveLoad.LoadEntry(array, ref index, ref validSave, out MAX_SFX_VOLUME);
		MAX_SFX_VOLUME = Mathf.Clamp(MAX_SFX_VOLUME, 0f, DEFAULT_MAX_SFX_VOLUME);
		SaveLoad.LoadEntry(array, ref index, ref validSave, out currentResolution);
		SaveLoad.LoadEntry(array, ref index, ref validSave, out fullscreenEnabled);
		SaveLoad.LoadEntry(array, ref index, ref validSave, out subtitlesEnabled);
		for (int i = 0; i < 4; i++)
		{
			int result;
			SaveLoad.LoadEntry(array, ref index, ref validSave, out result);
			playerKeybindingTypes[i] = result;
		}
		SaveLoad.LoadEntry(array, ref index, ref validSave, out askedForLanguageAtStart);
		SaveLoad.LoadEntry(array, ref index, ref validSave, out vibrationEnabled);
		if (index < array.Length)
		{
			SaveLoad.LoadEntry(array, ref index, ref validSave, out flipYCutscenesEnabled);
			SaveLoad.LoadEntry(array, ref index, ref validSave, out achievementHelpEnabled);
		}
		if (index < array.Length)
		{
			SaveLoad.LoadEntry(array, ref index, ref validSave, out alternativeCutscenesPlayerEnabled);
		}
	}

	public static ScreenResolutionType GetCurrentScreenResolutionType()
	{
		if (currentResolution == -1)
		{
			currentResolution = 6;
		}
		return Data.screenResolutionTypes[currentResolution];
	}

	public static AspectRatioType GetCurrentAspectRatioType()
	{
		return GetCurrentScreenResolutionType().AspectRatioType;
	}
}
