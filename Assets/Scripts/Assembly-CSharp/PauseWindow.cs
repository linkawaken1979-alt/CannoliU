using System.Collections.Generic;
using UnityEngine;

public class PauseWindow : UIWindow
{
	private UIWindow controlsWindow;

	private UIWindow settingsWindow;

	private UIWindow hintsWindow;

	private DifficultyWindow difficultyWindow;

	private float pauseMenuOpenedTime = -1f;

	private int difficultyID;

	private UIButton continueBtn;

	private UIButton restartBtn;

	private UIButton restartLvlBtn;

	private UIButton controlsBtn;

	private UIButton settingsBtn;

	private UIButton hintsBtn;

	private UIButton changeDifficultyBtn;

	private UIButton mainMenuBtn;

	private bool menuItemsAlignedThisFrame;

	public PauseWindow(int difficultyID, UIManager.ClickEvent UnPause, UIManager.ClickEvent RestartCheckpoint, UIManager.ClickEvent RestartLevel, UIManager.ClickEvent ExitToMainMenu)
	{
		this.difficultyID = difficultyID;
		resizeMenuItemsAfterOpened = !LevelGameState.Instance.IsVersus;
		Open();
		continueBtn = UIManager.Instance.FindButton(menu, "ContinueBtn");
		restartBtn = UIManager.Instance.FindButton(menu, "RestartBtn");
		restartLvlBtn = UIManager.Instance.FindButton(menu, "RestartLevelBtn");
		controlsBtn = UIManager.Instance.FindButton(menu, "ControlsBtn");
		settingsBtn = UIManager.Instance.FindButton(menu, "SettingsBtn");
		hintsBtn = UIManager.Instance.FindButton(menu, "HintsBtn");
		changeDifficultyBtn = UIManager.Instance.FindButton(menu, "ChangeDifficultyBtn");
		mainMenuBtn = UIManager.Instance.FindButton(menu, "MainMenuBtn");
		UIManager.Instance.AddClickEvent(continueBtn, UnPause);
		UIManager.Instance.AddClickEvent(restartBtn, RestartCheckpoint);
		UIManager.Instance.AddClickEvent(restartLvlBtn, RestartLevel);
		UIManager.Instance.AddClickEvent(controlsBtn, OpenControls);
		UIManager.Instance.AddClickEvent(settingsBtn, OpenSettings);
		UIManager.Instance.AddClickEvent(hintsBtn, OnOpenHints);
		UIManager.Instance.AddClickEvent(changeDifficultyBtn, OpenDifficultyWindow);
		UIManager.Instance.AddClickEvent(mainMenuBtn, ExitToMainMenu);
		UICamera.selectedObject = mainMenuBtn.gameObject;
		continueBtn.isEnabled = false;
		restartBtn.isEnabled = false;
		restartBtn.gameObject.SetActive(!LevelGameState.Instance.IsVersus);
		restartLvlBtn.isEnabled = false;
		controlsBtn.isEnabled = false;
		settingsBtn.isEnabled = false;
		hintsBtn.isEnabled = false;
		changeDifficultyBtn.isEnabled = false;
		changeDifficultyBtn.gameObject.SetActive(!LevelGameState.Instance.IsVersus);
		mainMenuBtn.isEnabled = false;
		UIButton[] btns = new UIButton[8] { continueBtn, restartBtn, restartLvlBtn, controlsBtn, settingsBtn, hintsBtn, changeDifficultyBtn, mainMenuBtn };
		AlignSortedBtns(btns, 0.075f, -0.1f);
		menuItemsAlignedThisFrame = true;
	}

	public override void Open()
	{
		base.Open();
		pauseMenuOpenedTime = Time.realtimeSinceStartup;
		menu = UIManager.Instance.ActivateMenu("PauseMenu", true).transform;
		LevelGameState.Instance.StopRumbleForAllConsoleControllers();
		Time.timeScale = 0f;
	}

	public override void Hide()
	{
		base.Hide();
		UIManager.Instance.ActivateMenu("PauseMenu", false);
	}

	public override void Close()
	{
		base.Close();
		if (controlsWindow != null)
		{
			controlsWindow.Close();
		}
		if (settingsWindow != null)
		{
			settingsWindow.Close();
		}
		if (difficultyWindow != null)
		{
			difficultyWindow.Close();
		}
		if (hintsWindow != null)
		{
			hintsWindow.Close();
		}
		Time.timeScale = LevelGameState.Instance.NormalTimeScale;
	}

	public override void Update()
	{
		base.Update();
		if (pauseMenuOpenedTime != -1f && Time.realtimeSinceStartup - pauseMenuOpenedTime > 0.1f)
		{
			if (!menuItemsAlignedThisFrame)
			{
				pauseMenuOpenedTime = -1f;
				EnablePauseMenuButtons();
			}
			else
			{
				menuItemsAlignedThisFrame = false;
			}
		}
		if (controlsWindow != null)
		{
			controlsWindow.Update();
		}
		if (settingsWindow != null)
		{
			settingsWindow.Update();
		}
		if (difficultyWindow != null)
		{
			difficultyWindow.Update();
		}
	}

	public int GetDifficultyIndex()
	{
		return difficultyID;
	}

	private void OpenControls()
	{
		Hide();
		List<int> list = new List<int>();
		foreach (Unit heroUnit in LevelGameState.Instance.GetHeroUnits())
		{
			if (heroUnit.DefaultUnitController is HeroController)
			{
				list.Add((int)Data.GetKeybindingTypeID(((HeroController)heroUnit.DefaultUnitController).KeybindingType.Name));
			}
		}
		controlsWindow = new ControlsWindow(list);
		controlsWindow.Closed += OnClosedControlsWindow;
	}

	private void OnClosedControlsWindow()
	{
		controlsWindow = null;
		Open();
	}

	private void OpenSettings()
	{
		Hide();
		settingsWindow = new SettingsWindow();
		settingsWindow.Closed += OnClosedSettingsWindow;
	}

	private void OnClosedSettingsWindow()
	{
		settingsWindow = null;
		Open();
	}

	private void OpenDifficultyWindow()
	{
		Hide();
		difficultyWindow = new DifficultyWindow(true, difficultyID);
		difficultyWindow.Closed += OnClosedDifficultyWindow;
	}

	private void OnClosedDifficultyWindow()
	{
		difficultyID = DifficultyWindow.DifficultyIndex;
		difficultyWindow = null;
		Open();
	}

	private void OnOpenHints()
	{
		Hide();
		hintsWindow = new HintsWindow();
		hintsWindow.Closed += OnCloseHints;
	}

	private void OnCloseHints()
	{
		hintsWindow = null;
		Open();
	}

	private void EnablePauseMenuButtons()
	{
		continueBtn.isEnabled = true;
		restartBtn.isEnabled = true;
		restartLvlBtn.isEnabled = true;
		controlsBtn.isEnabled = !Data.CONVENTION_DEMO;
		settingsBtn.isEnabled = !Data.CONVENTION_DEMO;
		changeDifficultyBtn.isEnabled = true;
		mainMenuBtn.isEnabled = true;
		hintsBtn.isEnabled = true;
		if (lastSelectedObject == null)
		{
			UICamera.selectedObject = continueBtn.gameObject;
		}
	}
}
