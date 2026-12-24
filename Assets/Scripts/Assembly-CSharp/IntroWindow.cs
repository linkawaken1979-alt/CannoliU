using UnityEngine;

public class IntroWindow : UIWindow
{
	public enum State
	{
		INITIAL = 0,
		LOGO_GGC = 1,
		SKIP_LOGOS = 2,
		WAIT_FOR_PROFILE_SYNC = 3
	}

	private State state;

	private GameObject logoSprite;

	private UILabel pressToPlayLabel;

	private UIWindow mainMenuWindow;

	private UIWindow languageWindow;

	private static bool hasPlayedIntro;

	public static bool PlayedIntro
	{
		get
		{
			return hasPlayedIntro;
		}
	}

	public IntroWindow(State startState)
	{
		visible = true;
		ChangeMenu(startState);
	}

	public override void Open()
	{
		base.Open();
	}

	public override void Hide()
	{
		base.Hide();
	}

	public override void Close()
	{
		base.Close();
	}

	public override void Update()
	{
		base.Update();
		if (state == State.LOGO_GGC)
		{
			Color color = pressToPlayLabel.color;
			color.a = Mathf.PingPong(Time.time, 0.5f) + 0.5f;
			pressToPlayLabel.color = color;
			if (ControllerInput.AnyPressed())
			{
				ChangeMenu(State.INITIAL);
				ContinueToMainMenu();
			}
		}
		else if (state != State.WAIT_FOR_PROFILE_SYNC)
		{
		}
		if (mainMenuWindow != null)
		{
			mainMenuWindow.Update();
		}
	}

	private void ContinueToMainMenu()
	{
		hasPlayedIntro = true;
		OpenMainMenu();
	}

	private void OpenMainMenu()
	{
		Hide();
		mainMenuWindow = new MainMenuWindow();
		mainMenuWindow.Closed += OnCloseLanguageWindow;
	}

	private void OnCloseLanguageWindow()
	{
		Open();
		mainMenuWindow = null;
	}

	private void OpenLanguageWindow()
	{
		Hide();
		SettingsSave.askedForLanguageAtStart = true;
		SettingsSave.WriteSaveSettingsFileToPlayerPrefs();
		languageWindow = new LanguageWindow(true);
		languageWindow.Closed += OnClosedLanguageWindow;
	}

	private void OnClosedLanguageWindow()
	{
		languageWindow = null;
		OpenMainMenu();
	}

	private void ChangeMenu(State nextMenuState)
	{
		if (state == State.LOGO_GGC)
		{
			if (pressToPlayLabel != null)
			{
				pressToPlayLabel.enabled = false;
			}
		}
		else
		{
			switch (nextMenuState)
			{
			case State.LOGO_GGC:
				ShowPressToPlayMessage();
				break;
			case State.SKIP_LOGOS:
				InitCameraEffects();
				SoundManager.Instance.MuteAllSoundEffects(false);
				ContinueToMainMenu();
				break;
			}
		}
		state = nextMenuState;
	}

	private void InitCameraEffects()
	{
		MainMenuGameState.cameraParallaxEnabled = true;
		CameraBehaviour.Instance.ChangeVignettingState(CameraBehaviour.VignettingState.FADING_OUT_EDGES, true);
	}

	private void XboxOne_OnSignInComplete()
	{
		ChangeMenu(State.INITIAL);
		ContinueToMainMenu();
	}

	private void ShowPressToPlayMessage()
	{
		SoundManager.Instance.MuteAllSoundEffects(false);
		InitCameraEffects();
		pressToPlayLabel = UIManager.Instance.FindLabel(UIManager.Instance.ActivateMenu("WelcomeMenu", true).transform, "PressToPlay");
		pressToPlayLabel.enabled = true;
		pressToPlayLabel.text = Language.Get("PRESS_KEY_TO_START");
	}
}
