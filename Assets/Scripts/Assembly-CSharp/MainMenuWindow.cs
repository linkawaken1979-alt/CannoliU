using UnityEngine;

public class MainMenuWindow : UIWindow
{
	public static bool newGameClicked = false;

	public static bool continueGameClicked = false;

	public static bool showDemoCompletedMessage = false;

	private int selectedDifficultyID;

	private UIWindow optionsWindow;

	private UIWindow chapterSelectionWindow;

	private UIWindow difficultyWindow;

	private UIWindow managePlayersWindow;

	private ManagePlayersConsoleWindow managePlayersConsoleWindow;

	private UIWindow confirmationWindow;

	private UIWindow versusWindow;

	private UIWindow cheatsWindow;

	private UIButton[] buttons;

	private UIButton continueBtn;

	private UIButton newGameBtn;

	private UIButton chapterSelectBtn;

	private UIButton achievementsBtn;

	private UIButton optionsBtn;

	private UIButton exitBtn;

	private UIButton versusBtn;

	private UIButton cheatsBtn;

	private static readonly int[] cheatActivationCode = new int[7] { 6, 10, 10, 6, 6, 10, 8 };

	private int cheatActivationIndex;

	private float lastCheatCharacterEntered = float.PositiveInfinity;

	private PlayerLoginWindow playerLoginWindow;

	private AchievementsWindow achievementsWindow;

	public MainMenuWindow()
	{
		backSpeechControlEnabled = false;
		Open();
		if (VersusSettings.returnedFromVersusGame)
		{
			OnVersusSelect();
		}
	}

	public override void Open()
	{
		base.Open();
		newGameClicked = false;
		continueGameClicked = false;
		menu = UIManager.Instance.ActivateMenu("MainMenu", !VersusSettings.returnedFromVersusGame).transform;
		windowAnchor = menu.Find("Window").GetComponent<UIAnchor>();
		newGameBtn = UIManager.Instance.FindButton(menu, "NewGameBtn");
		newGameBtn.gameObject.SetActive(!Data.CONVENTION_DEMO);
		continueBtn = UIManager.Instance.FindButton(menu, "ContinueBtn");
		if (SaveLoad.GetLastCheckpointSave() == null)
		{
			continueBtn.gameObject.SetActive(false);
		}
		else
		{
			continueBtn.gameObject.SetActive(!Data.CONVENTION_DEMO);
		}
		chapterSelectBtn = UIManager.Instance.FindButton(menu, "ChapterSelectBtn");
		achievementsBtn = UIManager.Instance.FindButton(menu, "AchievementsBtn");
		optionsBtn = UIManager.Instance.FindButton(menu, "OptionsBtn");
		exitBtn = UIManager.Instance.FindButton(menu, "ExitBtn");
		EnsureCreditLabel(menu.Find("Window"), exitBtn.GetComponent<UILabel>());
		versusBtn = UIManager.Instance.FindButton(menu, "VersusModeSelectBtn");
		cheatsBtn = UIManager.Instance.FindButton(menu, "CheatsBtn");
		if (SaveLoad.GetLastCheckpointSave() == null && UICamera.selectedObject == continueBtn.gameObject && !Data.CONVENTION_DEMO)
		{
			UICamera.selectedObject = newGameBtn.gameObject;
		}
		else
		{
			UICamera.selectedObject = versusBtn.gameObject;
		}
		buttons = new UIButton[8] { continueBtn, newGameBtn, chapterSelectBtn, versusBtn, achievementsBtn, optionsBtn, cheatsBtn, exitBtn };
		if (VersusSettings.returnedFromVersusGame || VersusSettings.returnedToMainMenuFromSettingsAfterVersusGame)
		{
			UICamera.selectedObject = (lastSelectedObject = versusBtn.gameObject);
			VersusSettings.returnedToMainMenuFromSettingsAfterVersusGame = false;
		}
		cheatsBtn.gameObject.SetActive(Cheats.CheatMenuEnabled);
		chapterSelectBtn.gameObject.SetActive(!Data.CONVENTION_DEMO && !Data.PROMO_DEMO);
		achievementsBtn.gameObject.SetActive(Data.ACHIEVEMENTS_ENABLED && !Data.PROMO_DEMO);
		optionsBtn.gameObject.SetActive(!Data.CONVENTION_DEMO);
		exitBtn.gameObject.SetActive(!Data.CONVENTION_DEMO);
		versusBtn.gameObject.SetActive(Data.VERSUS_MODE_ENABLED);
		exitBtn.gameObject.SetActive(false);
		AlignSortedBtns(buttons, 0.07f, (!cheatsBtn.gameObject.activeSelf) ? 0f : (-0.035f));
		MoveIn(windowAnchor);
		Cheats.EventCheatsMenuEnabledChanged += OnEnableCheatsMenu;
	}

	public override void WindowMoveFinished()
	{
		base.WindowMoveFinished();
		if (SaveLoad.GetLastCheckpointSave() != null)
		{
			UIManager.Instance.AddClickEvent(continueBtn, OnContinueClick);
		}
		UIManager.Instance.AddClickEvent(newGameBtn, OnNewGameClick);
		UIManager.Instance.AddClickEvent(chapterSelectBtn, OnChapterSelect);
		UIManager.Instance.AddClickEvent(achievementsBtn, OnOpenAchievements);
		UIManager.Instance.AddClickEvent(optionsBtn, OnOptionsClick);
		UIManager.Instance.AddClickEvent(exitBtn, OnExitClick);
		UIManager.Instance.AddClickEvent(versusBtn, OnVersusSelect);
		UIManager.Instance.AddClickEvent(cheatsBtn, OnCheatsClick);
	}

	private static void EnsureCreditLabel(Transform window, UILabel template)
	{
		if (window == null || template == null)
		{
			return;
		}
		if (window.Find("CreditLabel") != null)
		{
			return;
		}
		GameObject go = new GameObject("CreditLabel");
		go.layer = template.gameObject.layer;
		go.transform.SetParent(window, false);
		UILabel label = go.AddComponent<UILabel>();
		label.bitmapFont = template.bitmapFont;
		label.fontSize = 32;
		label.color = Color.black;
		label.alignment = NGUIText.Alignment.Left;
		label.pivot = UIWidget.Pivot.Left;
		label.depth = template.depth;
		label.applyGradient = template.applyGradient;
		label.effectStyle = template.effectStyle;
		label.effectColor = template.effectColor;
		label.overflowMethod = UILabel.Overflow.ShrinkContent;
		label.width = 700;
		label.height = 44;
		label.text = "Wii U Port by Viet guy but yeah";
		go.transform.localPosition = new Vector3(100f, -262f, 0f);
		go.transform.localRotation = Quaternion.identity;
		go.transform.localScale = Vector3.one;
	}

	public override void Hide()
	{
		base.Hide();
		UIManager.Instance.RemoveClickEvent(continueBtn, OnContinueClick);
		UIManager.Instance.RemoveClickEvent(newGameBtn, OnNewGameClick);
		UIManager.Instance.RemoveClickEvent(chapterSelectBtn, OnChapterSelect);
		UIManager.Instance.RemoveClickEvent(achievementsBtn, OnOpenAchievements);
		UIManager.Instance.RemoveClickEvent(optionsBtn, OnOptionsClick);
		UIManager.Instance.RemoveClickEvent(exitBtn, OnExitClick);
		UIManager.Instance.RemoveClickEvent(versusBtn, OnVersusSelect);
		UIManager.Instance.RemoveClickEvent(cheatsBtn, OnCheatsClick);
		UIManager.Instance.ActivateMenu("MainMenu", false);
		Cheats.EventCheatsMenuEnabledChanged -= OnEnableCheatsMenu;
	}

	public override void Close()
	{
		base.Close();
		Cheats.EventCheatsMenuEnabledChanged -= OnEnableCheatsMenu;
	}

	public override void Update()
	{
		base.Update();
		if (playerLoginWindow != null)
		{
			playerLoginWindow.Update();
		}
		if (optionsWindow != null)
		{
			optionsWindow.Update();
		}
		if (chapterSelectionWindow != null)
		{
			chapterSelectionWindow.Update();
		}
		if (difficultyWindow != null)
		{
			difficultyWindow.Update();
		}
		if (managePlayersWindow != null)
		{
			managePlayersWindow.Update();
		}
		if (managePlayersConsoleWindow != null)
		{
			managePlayersConsoleWindow.Update();
		}
		if (confirmationWindow != null)
		{
			confirmationWindow.Update();
		}
		if (versusWindow != null)
		{
			versusWindow.Update();
		}
		if (cheatsWindow != null)
		{
			cheatsWindow.Update();
		}
		if (achievementsWindow != null)
		{
			achievementsWindow.Update();
		}
		if (Data.CONVENTION_DEMO && confirmationWindow == null && showDemoCompletedMessage && movedInReady)
		{
			ShowDemoCompletedWindow();
		}
		if (!Cheats.CheatMenuEnabled)
		{
			if (lastCheatCharacterEntered > Time.realtimeSinceStartup + 30f)
			{
				cheatActivationIndex = 0;
				lastCheatCharacterEntered = float.PositiveInfinity;
			}
			if (PS4ProfileManager.Input.IsKeyDown(cheatActivationCode[cheatActivationIndex]))
			{
				cheatActivationIndex++;
				lastCheatCharacterEntered = Time.realtimeSinceStartup;
				if (cheatActivationIndex >= cheatActivationCode.Length)
				{
					Data.countdownSoundType.PlayStationary3DSoundClip(new Vector3(0f, 0f, 0f));
					Cheats.EnableCheatsMenu(true);
				}
			}
		}
		if (confirmationWindow == null && movedInReady && PS4SaveDataManager.Instance.deletedCorruptSaveFile)
		{
			ShowMessageSaveFileCorrupt();
			PS4SaveDataManager.Instance.deletedCorruptSaveFile = false;
		}
	}

	private void ShowMessageConventionUseController1()
	{
		confirmationWindow = new ConfirmationWindow(string.Empty, "USE CONTROLLER 1 TO START A NEW GAME", "OK", string.Empty, null, null);
		confirmationWindow.Closed += () =>
		{
			confirmationWindow = null;
		};
	}

	private void ShowMessageSaveFileCorrupt()
	{
		OnScreenLog.Add("ShowMessageSaveFileCorrupt");
		confirmationWindow = new ConfirmationWindow(string.Empty, Language.Get("CORRUPT_SAVE"), Language.Get("OK"), string.Empty, null, null);
		confirmationWindow.Closed += () =>
		{
			confirmationWindow = null;
		};
	}

	private void OnContinueClick()
	{
		Hide();
		continueGameClicked = true;
		managePlayersConsoleWindow = new ManagePlayersConsoleWindow();
		managePlayersConsoleWindow.Closed += OnClosedManagePlayersWindow;
	}

	private void OnClosedManagePlayersWindow()
	{
		managePlayersWindow = null;
		managePlayersConsoleWindow = null;
		Open();
	}

	private void OnNewGameClick()
	{
		if (Data.CONVENTION_DEMO)
		{
			if (confirmationWindow == null)
			{
				StartNewGameDemoConvention();
			}
		}
		else if (SaveLoad.GetLastCheckpointSave() != null)
		{
			confirmationWindow = new ConfirmationWindow(Language.Get("ERASE_SAVE_TITLE"), Language.Get("ERASE_SAVE_MESSAGE"), Language.Get("YES"), Language.Get("NO"), StartNewGame, null);
			confirmationWindow.Closed += () =>
			{
				confirmationWindow = null;
			};
		}
		else
		{
			StartNewGame();
		}
	}

	private void OnChapterSelect()
	{
		Hide();
		chapterSelectionWindow = new ChapterSelectionWindow();
		chapterSelectionWindow.Closed += OnClosedChapterSelectWindow;
	}

	private void OnClosedChapterSelectWindow()
	{
		chapterSelectionWindow = null;
		Open();
	}

	private void StartNewGame()
	{
		Hide();
		newGameClicked = true;
		difficultyWindow = new DifficultyWindow(false);
		difficultyWindow.Closed += OnClosedDifficultyWindow;
	}

	private void StartNewGameDemoConvention()
	{
		Hide();
		newGameClicked = true;
		DifficultyWindow.DifficultyIndex = 1;
		SettingsSave.AMOUNT_PLAYERS = 4;
		MainMenuGameState.Instance.OnNewGame(Data.boatLevelType);
	}

	private void OnClosedDifficultyWindow()
	{
		difficultyWindow = null;
		Open();
	}

	private void OnOpenAchievements()
	{
		Hide();
		achievementsWindow = new AchievementsWindow();
		achievementsWindow.Closed += OnClosedAchievementsWindow;
	}

	private void OnClosedAchievementsWindow()
	{
		achievementsWindow = null;
		Open();
	}

	private void OnOptionsClick()
	{
		Hide();
		optionsWindow = new OptionsWindow();
		optionsWindow.Closed += OnClosedOptionsWindow;
	}

	private void OnClosedOptionsWindow()
	{
		optionsWindow = null;
		Open();
	}

	private void OnExitClick()
	{
		confirmationWindow = new ConfirmationWindow(Language.Get("QUIT_TITLE"), Language.Get("QUIT_MESSAGE"), Language.Get("YES"), Language.Get("NO"), OnExit, null);
		confirmationWindow.Closed += () =>
		{
			confirmationWindow = null;
		};
	}

	private void OnVersusSelect()
	{
		Hide();
		versusWindow = new VersusWindow();
		versusWindow.Closed += OnClosedVersusSelectWindow;
	}

	private void OnClosedVersusSelectWindow()
	{
		versusWindow = null;
		Open();
	}

	private void OnCheatsClick()
	{
		Hide();
		cheatsWindow = new CheatsWindow();
		cheatsWindow.Closed += OnClosedCheatsWindow;
	}

	private void OnClosedCheatsWindow()
	{
		cheatsWindow = null;
		Open();
	}

	private void OnExit()
	{
		Application.Quit();
	}

	private void OnEnableCheatsMenu(bool enabled)
	{
		if (visible)
		{
			cheatsBtn.gameObject.SetActive(enabled);
			AlignSortedBtns(buttons, 0.07f, -0.035f);
		}
	}

	public void ShowDemoCompletedWindow()
	{
		showDemoCompletedMessage = false;
		confirmationWindow = new ConfirmationWindow(string.Empty, Language.Get("DEMO_COMPLETED"), Language.Get("OK"), string.Empty, null, null);
		confirmationWindow.Closed += () =>
		{
			confirmationWindow = null;
		};
	}

	private void ShowProfileNameUI()
	{
		playerLoginWindow = new PlayerLoginWindow();
	}

	private void CloseProfileNameUI()
	{
		if (playerLoginWindow != null)
		{
			playerLoginWindow.Close();
		}
		playerLoginWindow = null;
	}
}
