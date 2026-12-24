using System.Collections.Generic;
using UnityEngine;

public class VersusWindow : UIWindow
{
	private string menuName = "VersusMenu";

	private UIPopupList mapsList;

	private UIPopupList weaponFamilyList;

	private UIPopupList timeLimitList;

	private UIPopupList killLimitlist;

	private UIPopupList aiDifficultyList;

	private UIPopupList gameTypeList;

	private UILabel gameTypeLabel;

	private bool showLabelInsteadOfPopupListGameType;

	private ManagePlayersConsoleWindow managePlayersConsoleWindow;

	public VersusWindow()
	{
		if (Data.versusGameTypes.Length == 1)
		{
			showLabelInsteadOfPopupListGameType = true;
		}
		Open();
	}

	public override void Hide()
	{
		if (VersusSettings.returnedFromVersusGame)
		{
			VersusSettings.returnedFromVersusGame = false;
			VersusSettings.returnedToMainMenuFromSettingsAfterVersusGame = true;
		}
		base.Hide();
		UIManager.Instance.ActivateMenu("VersusMenu", false);
	}

	public override void Close()
	{
		if (!showLabelInsteadOfPopupListGameType)
		{
			EventDelegate.Remove(gameTypeList.onChange, OnGameTypeChanged);
		}
		EventDelegate.Remove(mapsList.onChange, OnMapSelectionChanged);
		EventDelegate.Remove(weaponFamilyList.onChange, OnWeaponTypeChanged);
		EventDelegate.Remove(timeLimitList.onChange, OnTimeLimitChanged);
		EventDelegate.Remove(killLimitlist.onChange, OnKillLimitChanged);
		EventDelegate.Remove(aiDifficultyList.onChange, OnAIDifficultyChanged);
		base.Close();
	}

	public override void Open()
	{
		base.Open();
		FillPopupLists();
		UpdatePopupLists();
		menu = UIManager.Instance.ActivateMenu("VersusMenu", true).transform;
		UIManager.Instance.AddClickEvent(UIManager.Instance.FindButton(menu, "BackBtn"), Close);
		UIManager.Instance.AddClickEvent(UIManager.Instance.FindButton(menu, "NextBtn"), OnPressedNext);
		if (!showLabelInsteadOfPopupListGameType)
		{
			EventDelegate.Add(gameTypeList.onChange, OnGameTypeChanged);
		}
		EventDelegate.Add(mapsList.onChange, OnMapSelectionChanged);
		EventDelegate.Add(weaponFamilyList.onChange, OnWeaponTypeChanged);
		EventDelegate.Add(timeLimitList.onChange, OnTimeLimitChanged);
		EventDelegate.Add(killLimitlist.onChange, OnKillLimitChanged);
		EventDelegate.Add(aiDifficultyList.onChange, OnAIDifficultyChanged);
		if (VersusSettings.returnedFromVersusGame)
		{
			UICamera.selectedObject = (lastSelectedObject = mapsList.gameObject);
		}
	}

	public override void Update()
	{
		base.Update();
		if (managePlayersConsoleWindow != null)
		{
			managePlayersConsoleWindow.Update();
		}
	}

	private void OnMapSelectionChanged()
	{
		Transform root = UIManager.Instance.FindWindowRoot(menuName);
		string value = mapsList.value;
		LevelType[] versusLevels = VersusSettings.Instance.versusLevels;
		for (int i = 0; i < versusLevels.Length; i++)
		{
			if (value == Language.Get(versusLevels[i].Name))
			{
				VersusSettings.Instance.levelType = versusLevels[i];
				UIManager.Instance.Find2DSprite(root, "MapPicture").sprite2D = Resources.Load("Textures/UI/ChapterImages/" + versusLevels[i].MenuPictureName, typeof(Sprite)) as Sprite;
				break;
			}
		}
	}

	private void OnGameTypeChanged()
	{
		string value = gameTypeList.value;
		VersusSettings.GameType[] versusGameTypes = Data.versusGameTypes;
		for (int i = 0; i < versusGameTypes.Length; i++)
		{
			if (value == Language.Get(versusGameTypes[i].ToString()))
			{
				VersusSettings.Instance.gameType = versusGameTypes[i];
				break;
			}
		}
	}

	private void OnWeaponTypeChanged()
	{
		string value = weaponFamilyList.value;
		WeaponFamilyType[] weaponFamilyTypes = Data.weaponFamilyTypes;
		for (int i = 0; i < weaponFamilyTypes.Length; i++)
		{
			if (value == Language.Get(weaponFamilyTypes[i].TextId))
			{
				VersusSettings.Instance.weaponFamilyType = weaponFamilyTypes[i];
				UpdateWeaponPictures(weaponFamilyTypes[i]);
				break;
			}
		}
	}

	private void UpdateWeaponPictures(WeaponFamilyType type)
	{
		Transform root = UIManager.Instance.FindWindowRoot(menuName);
		List<UISprite> list = new List<UISprite>();
		List<WeaponType> list2 = new List<WeaponType>();
		for (int i = 0; i < type.WeaponTypes.Length; i++)
		{
			if (!list2.Contains(type.WeaponTypes[i]))
			{
				list2.Add(type.WeaponTypes[i]);
			}
		}
		int count = list2.Count;
		if (count > 5)
		{
			for (int j = 0; j < 5; j++)
			{
				UISprite uISprite = UIManager.Instance.FindSprite(root, "WeaponPicture" + (j + 1));
				uISprite.spriteName = list2[j].SpriteNameInHudAtlas;
				uISprite.gameObject.SetActive(true);
				list.Add(uISprite);
			}
			AlignSpritesBetweenFirstAndLastX(list);
			list.Clear();
			for (int k = 5; k < 10; k++)
			{
				UISprite uISprite2 = UIManager.Instance.FindSprite(root, "WeaponPicture" + (k + 1));
				if (k < count)
				{
					uISprite2.spriteName = list2[k].SpriteNameInHudAtlas;
					uISprite2.gameObject.SetActive(true);
				}
				else
				{
					uISprite2.gameObject.SetActive(false);
				}
				list.Add(uISprite2);
			}
			AlignSpritesBetweenFirstAndLastX(list);
			return;
		}
		for (int l = 0; l < 5; l++)
		{
			UISprite uISprite3 = UIManager.Instance.FindSprite(root, "WeaponPicture" + (l + 1));
			if (l < count)
			{
				uISprite3.spriteName = list2[l].SpriteNameInHudAtlas;
				uISprite3.gameObject.SetActive(true);
			}
			else
			{
				uISprite3.gameObject.SetActive(false);
			}
			list.Add(uISprite3);
		}
		AlignSpritesBetweenFirstAndLastX(list);
		for (int m = 5; m < 10; m++)
		{
			UISprite uISprite4 = UIManager.Instance.FindSprite(root, "WeaponPicture" + (m + 1));
			uISprite4.gameObject.SetActive(false);
		}
	}

	private void OnTimeLimitChanged()
	{
		VersusSettings.Instance.timeLimit = (float)timeLimitList.data;
	}

	private void OnKillLimitChanged()
	{
		string value = killLimitlist.value;
		if (value == Language.Get("NONE"))
		{
			VersusSettings.Instance.killLimit = 0;
		}
		else
		{
			VersusSettings.Instance.killLimit = int.Parse(value);
		}
	}

	private void OnAIDifficultyChanged()
	{
		string value = aiDifficultyList.value;
		VersusDifficultyType[] versusDifficultyTypes = Data.versusDifficultyTypes;
		for (int i = 0; i < versusDifficultyTypes.Length; i++)
		{
			if (value == Language.Get(versusDifficultyTypes[i].LanguageID))
			{
				VersusSettings.Instance.aiDifficultyType = versusDifficultyTypes[i];
				break;
			}
		}
	}

	private void OnPressedNext()
	{
		Hide();
		managePlayersConsoleWindow = new ManagePlayersConsoleWindow(true);
		managePlayersConsoleWindow.Closed += OnClosedManagePlayersWindow;
		MainMenuGameState.selectedLevelIndex = VersusSettings.Instance.levelType.Id;
	}

	private void OnClosedManagePlayersWindow()
	{
		managePlayersConsoleWindow = null;
		Open();
	}

	private void UpdatePopupLists()
	{
		VersusSettings instance = VersusSettings.Instance;
		if (!showLabelInsteadOfPopupListGameType)
		{
			gameTypeList.value = Language.Get(instance.gameType.ToString());
		}
		else
		{
			gameTypeLabel.text = Language.Get(instance.gameType.ToString());
		}
		gameTypeLabel.gameObject.SetActive(showLabelInsteadOfPopupListGameType);
		gameTypeList.gameObject.SetActive(!showLabelInsteadOfPopupListGameType);
		mapsList.value = Language.Get(instance.levelType.Name);
		weaponFamilyList.value = Language.Get(instance.weaponFamilyType.TextId);
		aiDifficultyList.value = Language.Get(instance.aiDifficultyType.LanguageID);
		timeLimitList.value = GetReadableTime(instance.timeLimit);
		if (instance.killLimit == 0)
		{
			killLimitlist.value = Language.Get("NONE");
		}
		else
		{
			killLimitlist.value = string.Empty + instance.killLimit;
		}
	}

	private string GetReadableTime(float seconds)
	{
		if (seconds <= 0f)
		{
			return Language.Get("NONE");
		}
		int num = Mathf.RoundToInt(seconds / 60f);
		return num + " " + Language.Get("MINUTES");
	}

	private void FillPopupLists()
	{
		menu = UIManager.Instance.ActivateMenu(menuName, true).transform;
		VersusSettings.GameType[] versusGameTypes = Data.versusGameTypes;
		gameTypeList = UIManager.Instance.FindPopupList(menu, "GameTypePopupList");
		gameTypeLabel = UIManager.Instance.FindLabel(menu, "GameTypeLabel");
		if (!showLabelInsteadOfPopupListGameType)
		{
			gameTypeList.items.Clear();
			for (int i = 0; i < versusGameTypes.Length; i++)
			{
				gameTypeList.items.Add(Language.Get(versusGameTypes[i].ToString()));
			}
		}
		else
		{
			gameTypeLabel.text = Language.Get(versusGameTypes[0].ToString());
		}
		mapsList = UIManager.Instance.FindPopupList(menu, "MapSelectionPopupList");
		mapsList.items.Clear();
		LevelType[] versusLevels = VersusSettings.Instance.versusLevels;
		for (int j = 0; j < versusLevels.Length; j++)
		{
			mapsList.items.Add(Language.Get(versusLevels[j].Name));
		}
		weaponFamilyList = UIManager.Instance.FindPopupList(menu, "WeaponTypePopupList");
		weaponFamilyList.items.Clear();
		WeaponFamilyType[] weaponFamilyTypes = Data.weaponFamilyTypes;
		for (int k = 0; k < weaponFamilyTypes.Length; k++)
		{
			weaponFamilyList.items.Add(Language.Get(weaponFamilyTypes[k].TextId));
		}
		timeLimitList = UIManager.Instance.FindPopupList(menu, "TimeLimitPopupList");
		timeLimitList.Clear();
		float[] versusTimeLimits = Data.versusTimeLimits;
		for (int l = 0; l < versusTimeLimits.Length; l++)
		{
			timeLimitList.AddItem(GetReadableTime(versusTimeLimits[l]), versusTimeLimits[l]);
		}
		killLimitlist = UIManager.Instance.FindPopupList(menu, "KillLimitPopupList");
		killLimitlist.items.Clear();
		int[] versusKillLimits = Data.versusKillLimits;
		for (int m = 0; m < versusKillLimits.Length; m++)
		{
			string item = ((versusKillLimits[m] != 0) ? (string.Empty + versusKillLimits[m]) : Language.Get("NONE"));
			killLimitlist.items.Add(item);
		}
		aiDifficultyList = UIManager.Instance.FindPopupList(menu, "AIDifficultyPopupList");
		aiDifficultyList.items.Clear();
		VersusDifficultyType[] versusDifficultyTypes = Data.versusDifficultyTypes;
		for (int n = 0; n < versusDifficultyTypes.Length; n++)
		{
			aiDifficultyList.items.Add(Language.Get(versusDifficultyTypes[n].LanguageID));
		}
	}
}
