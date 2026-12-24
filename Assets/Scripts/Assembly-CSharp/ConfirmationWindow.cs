using System;
using UnityEngine;

public class ConfirmationWindow : UIWindow
{
	private UILabel timerLabel;

	private float remainingConfirmationTime;

	private UIManager.ClickEvent timerEndEvent;

	private GameObject previousSelectedObject;

	public ConfirmationWindow(string title, string message, string leftBtnText, string rightBtnText, UIManager.ClickEvent leftClickEvent, UIManager.ClickEvent rightClickEvent, bool leftSelected = true, float timer = -1f)
	{
		backSpeechControlEnabled = false;
		menu = UIManager.Instance.ActivateMenu("ConfirmationMenu", true).transform;
		UIManager.Instance.FindLabel(menu, "TitleLabel").text = title;
		UIManager.Instance.FindLabel(menu, "MessageLabel").text = message.Replace("/n", "\n");
		timerLabel = UIManager.Instance.FindLabel(menu, "TimerLabel");
		timerLabel.text = string.Empty;
		remainingConfirmationTime = timer;
		UIButton uIButton = UIManager.Instance.FindButton(menu, "LeftBtn");
		if (leftBtnText.Length != 0)
		{
			uIButton.gameObject.SetActive(true);
			uIButton.gameObject.GetComponent<UILabel>().text = leftBtnText;
			leftClickEvent = (UIManager.ClickEvent)Delegate.Combine(new UIManager.ClickEvent(Close), leftClickEvent);
			UIManager.Instance.AddClickEvent(UIManager.Instance.FindButton(menu, "LeftBtn"), leftClickEvent);
		}
		else
		{
			uIButton.gameObject.SetActive(false);
		}
		UIButton uIButton2 = UIManager.Instance.FindButton(menu, "RightBtn");
		if (rightBtnText.Length != 0)
		{
			uIButton2.gameObject.SetActive(true);
			uIButton2.gameObject.GetComponent<UILabel>().text = rightBtnText;
			rightClickEvent = (UIManager.ClickEvent)Delegate.Combine(new UIManager.ClickEvent(Close), rightClickEvent);
			UIManager.Instance.AddClickEvent(uIButton2, rightClickEvent);
		}
		else
		{
			uIButton2.gameObject.SetActive(false);
		}
		previousSelectedObject = UICamera.selectedObject;
		UICamera.selectedObject = ((!(uIButton != null) || !leftSelected) ? uIButton2.gameObject : uIButton.gameObject);
		timerEndEvent = TimerEndAction;
		timerEndEvent = (UIManager.ClickEvent)Delegate.Combine(timerEndEvent, rightClickEvent);
		Open();
	}

	private static void TimerEndAction()
	{
	}

	public override void Open()
	{
		base.Open();
		CancelKeySimulateOnClick[] array = UnityEngine.Object.FindObjectsOfType<CancelKeySimulateOnClick>();
		foreach (CancelKeySimulateOnClick cancelKeySimulateOnClick in array)
		{
			cancelKeySimulateOnClick.enabled = false;
		}
	}

	public override void Hide()
	{
		base.Hide();
		UIManager.Instance.ActivateMenu("ConfirmationMenu", false);
	}

	public override void Close()
	{
		base.Close();
		CancelKeySimulateOnClick[] array = UnityEngine.Object.FindObjectsOfType<CancelKeySimulateOnClick>();
		foreach (CancelKeySimulateOnClick cancelKeySimulateOnClick in array)
		{
			cancelKeySimulateOnClick.enabled = true;
		}
		if (previousSelectedObject != null && previousSelectedObject.activeInHierarchy)
		{
			UICamera.selectedObject = previousSelectedObject;
		}
	}

	public override void Update()
	{
		base.Update();
		if (remainingConfirmationTime > 0f)
		{
			if (menu != null && !menu.gameObject.activeSelf)
			{
				timerEndEvent = null;
				remainingConfirmationTime = 0f;
			}
			else
			{
				remainingConfirmationTime -= Time.deltaTime;
				remainingConfirmationTime = Mathf.Clamp(remainingConfirmationTime, 0f, float.PositiveInfinity);
				UpdateTimerLabelText(remainingConfirmationTime);
			}
		}
	}

	private void UpdateTimerLabelText(float time)
	{
		string text = Language.Get("REVERT_DISPLAYSETTINGS");
		text = text.Replace("{x}", Mathf.CeilToInt(time).ToString());
		timerLabel.text = text;
		if (time == 0f)
		{
			timerEndEvent();
		}
	}
}
