using System.Collections.Generic;
using UnityEngine;

public class LanguageWindow : UIWindow
{
	private bool HideBackBtn { get; set; }

	public LanguageWindow(bool hideBackBtn = false)
	{
		HideBackBtn = hideBackBtn;
		backSpeechControlEnabled = !hideBackBtn;
		Open();
	}

	public override void Open()
	{
		base.Open();
		menu = UIManager.Instance.ActivateMenu("LanguageMenu", true).transform;
		LanguageBtnInfo[] array = Object.FindObjectsOfType<LanguageBtnInfo>();
		LanguageBtnInfo[] array2 = array;
		foreach (LanguageBtnInfo languageBtnInfo in array2)
		{
			if (Language.CurrentLanguage() == languageBtnInfo.languageCode)
			{
				UICamera.selectedObject = languageBtnInfo.gameObject;
			}
			if (languageBtnInfo.IsEnabled())
			{
				LanguageCode lc = languageBtnInfo.languageCode;
				UIManager.Instance.AddClickEvent(languageBtnInfo.GetComponent<UIButton>(), () =>
				{
					OnChangeLanguage(lc);
				});
			}
		}
		UIManager.Instance.AddClickEvent(UIManager.Instance.FindButton(menu, "BackBtn"), Close);
		UIManager.Instance.FindButton(menu, "BackBtn").gameObject.SetActive(!HideBackBtn);
	}

	public override void Hide()
	{
		base.Hide();
		UIManager.Instance.ActivateMenu("LanguageMenu", false);
	}

	public override void Close()
	{
		base.Close();
	}

	private void OnChangeLanguage(LanguageCode nextLanguageCode)
	{
		if (Language.CurrentLanguage() != nextLanguageCode)
		{
			Language.SwitchLanguage(nextLanguageCode);
			UITranslatable[] array = Object.FindObjectsOfType<UITranslatable>();
			foreach (UITranslatable uITranslatable in array)
			{
				uITranslatable.UpdateText();
			}
			List<Hero> heroes = LevelGameState.Instance.Heroes;
			for (int j = 0; j < heroes.Count; j++)
			{
				heroes[j].unitUI.UpdateCurrentText();
			}
			UIManager.Instance.UpdateFontAtlas();
		}
		Close();
	}
}
