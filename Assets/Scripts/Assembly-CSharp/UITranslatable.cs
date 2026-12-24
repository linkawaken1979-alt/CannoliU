using System;
using System.Collections.Generic;
using UnityEngine;

public class UITranslatable : MonoBehaviour
{
	public static string[] Platforms;

	public string ID;

	public Func<string, string> modifyText;

	private UILabel label;

	[SerializeField]
	[HideInInspector]
	private List<UITranslatableImageExtension> platformImageExtensions = new List<UITranslatableImageExtension>();

	private static string currentPlatform { get; set; }

	[HideInInspector]
	public List<UITranslatableImageExtension> ImageExtensions
	{
		get
		{
			return platformImageExtensions;
		}
	}

	static UITranslatable()
	{
		Platforms = new string[4]
		{
			"PS4",
			"XboxOne",
			RuntimePlatform.WindowsPlayer.ToString(),
			RuntimePlatform.OSXPlayer.ToString()
		};
		currentPlatform = Application.platform.ToString();
	}

	public bool GetPlatformImage(string platform, out string imageString, out bool imageInFront)
	{
		imageString = string.Empty;
		imageInFront = false;
		for (int i = 0; i < platformImageExtensions.Count; i++)
		{
			UITranslatableImageExtension uITranslatableImageExtension = platformImageExtensions[i];
			if (platform == uITranslatableImageExtension.Platform)
			{
				imageString = uITranslatableImageExtension.ImageString;
				imageInFront = uITranslatableImageExtension.ImageInFront;
				return true;
			}
		}
		return false;
	}

	public void UpdateText()
	{
		string text = Language.Get(ID);
		string imageString;
		bool imageInFront;
		if (GetPlatformImage("WiiU", out imageString, out imageInFront))
		{
			text = ((!imageInFront) ? (text + " " + imageString) : (imageString + " " + text));
		}
		else if (GetPlatformImage("PS4", out imageString, out imageInFront) || GetPlatformImage(currentPlatform, out imageString, out imageInFront))
		{
			imageString = Data.ConvertPS4GlyphsToWiiU(imageString);
			text = ((!imageInFront) ? (text + " " + imageString) : (imageString + " " + text));
		}
		if (modifyText != null)
		{
			text = modifyText(text);
		}
		if (label == null)
		{
			label = GetComponent<UILabel>();
		}
		if (Language.CurrentLanguage() == LanguageCode.KO || Language.CurrentLanguage() == LanguageCode.JA || Language.CurrentLanguage() == LanguageCode.ZH || Language.CurrentLanguage() == LanguageCode.ZH_CN || Language.CurrentLanguage() == LanguageCode.ZH_HK || Language.CurrentLanguage() == LanguageCode.ZH_SG || Language.CurrentLanguage() == LanguageCode.ZH_TW)
		{
			label.fontSize = Mathf.Clamp(label.fontSize, 0, 60);
		}
		if (label != null)
		{
			label.text = text.Replace("/n", "\n");
		}
	}
}
