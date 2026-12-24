using System.Collections.Generic;
using UnityEngine;

public class OptionsWindow : UIWindow
{
	private UIWindow creditsWindow;

	private UIWindow controlsWindow;

	private UIWindow settingsWindow;

	private UIWindow hintsWindow;

	public OptionsWindow()
	{
		Open();
	}

	public override void Open()
	{
		base.Open();
		menu = UIManager.Instance.ActivateMenu("OptionsMenu", true).transform;
		windowAnchor = UIManager.Instance.ActivateMenu("OptionsMenu", true).transform.Find("Window").GetComponent<UIAnchor>();
		UIButton uIButton = UIManager.Instance.FindButton(menu, "HelpAndSupportBtn");
		UIButton button = UIManager.Instance.FindButton(menu, "HintsBtn");
		uIButton.gameObject.SetActive(false);
		UIManager.Instance.AddClickEvent(button, OnOpenHints);
		UIManager.Instance.AddClickEvent(UIManager.Instance.FindButton(menu, "ControlsBtn"), OnOpenControls);
		UIManager.Instance.AddClickEvent(UIManager.Instance.FindButton(menu, "SettingsBtn"), OnOpenSettings);
		UIManager.Instance.AddClickEvent(UIManager.Instance.FindButton(menu, "CreditsBtn"), OnOpenCredits);
		UIManager.Instance.AddClickEvent(UIManager.Instance.FindButton(menu, "BackBtn"), OnBack);
		AlignBtns(new List<UIButton>(Object.FindObjectsOfType<UIButton>()), 0.07f);
		MoveIn(windowAnchor);
	}

	public override void Hide()
	{
		base.Hide();
		UIManager.Instance.ActivateMenu("OptionsMenu", false);
	}

	public override void Close()
	{
		base.Close();
	}

	public override void Update()
	{
		base.Update();
		if (creditsWindow != null)
		{
			creditsWindow.Update();
		}
		if (controlsWindow != null)
		{
			controlsWindow.Update();
		}
		if (settingsWindow != null)
		{
			settingsWindow.Update();
		}
		if (creditsWindow != null)
		{
			creditsWindow.Update();
		}
	}

	private void OnOpenHelp()
	{
	}

	private void OnOpenControls()
	{
		Hide();
		controlsWindow = new ControlsWindow(null);
		controlsWindow.Closed += OnClosedControlsWindow;
	}

	private void OnClosedControlsWindow()
	{
		controlsWindow = null;
		Open();
	}

	private void OnOpenSettings()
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

	private void OnOpenCredits()
	{
		Hide();
		creditsWindow = new CreditsWindow();
		creditsWindow.Closed += OnClosedCreditsWindow;
	}

	private void OnOpenHints()
	{
		Hide();
		hintsWindow = new HintsWindow();
		hintsWindow.Closed += OnClosedHintsWindow;
	}

	private void OnClosedHintsWindow()
	{
		hintsWindow = null;
		Open();
	}

	private void OnClosedCreditsWindow()
	{
		creditsWindow = null;
		Open();
	}

	private void OnBack()
	{
		Close();
	}
}
