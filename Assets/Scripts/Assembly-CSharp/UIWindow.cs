using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UIWindow
{
	public delegate void EventClosed();

	private const float WINDOW_OUT_PERCENTAGE = -0.5f;

	private const float WINDOW_IN_PERCENTAGE = 0f;

	private const float WINDOW_LEFT_MOVESPEED = 3f;

	public bool visible;

	public bool movedInReady;

	protected Transform menu;

	protected UIAnchor windowAnchor;

	protected GameObject lastSelectedObject;

	protected bool backSpeechControlEnabled = true;

	private bool canMoveIn;

	private float transitionTimer;

	private bool hasOpened;

	protected bool resizeMenuItemsAfterOpened = true;

	public event EventClosed Closed;

	public virtual void Open()
	{
		visible = true;
		GameState.master.StartCoroutine(HighlightLastSelectedBtn());
		hasOpened = true;
	}

	public virtual void Hide()
	{
		visible = false;
		GameObject selectedObject = UICamera.selectedObject;
		if (!(selectedObject != null))
		{
			return;
		}
		Transform parent = selectedObject.transform.parent;
		if (parent == null)
		{
			lastSelectedObject = selectedObject;
			return;
		}
		bool flag = parent.name == "ConfirmationMenu";
		bool flag2 = parent.name == "PauseMenu" && selectedObject.name == "MainMenuBtn";
		bool flag3 = parent.parent != null && parent.parent.name == "VersusScoreMenu" && (selectedObject.name == "BackBtn" || selectedObject.name == "RestartBtn");
		bool flag4 = selectedObject.name == "Window";
		if (!flag && !flag2 && !flag3 && !flag4)
		{
			lastSelectedObject = selectedObject;
		}
	}

	public virtual void Close()
	{
		if (visible)
		{
			Hide();
		}
		if (Closed != null)
		{
			Closed();
		}
	}

	public virtual void Update()
	{
		if (hasOpened)
		{
			if (resizeMenuItemsAfterOpened)
			{
				UIFontResize[] array = Object.FindObjectsOfType<UIFontResize>();
				for (int i = 0; i < array.Length; i++)
				{
					array[i].UpdateLabels();
				}
			}
			hasOpened = false;
		}
		if (!movedInReady && canMoveIn)
		{
			MoveWindowInView(true);
		}
	}

	public void MoveIn(UIAnchor windowAnchor)
	{
		this.windowAnchor = windowAnchor;
		canMoveIn = true;
		movedInReady = false;
		transitionTimer = 0f;
		MoveWindowInView(false);
	}

	public virtual void WindowMoveFinished()
	{
	}

	public void AlignBtns(List<UIButton> btns, float offsetBetween)
	{
		btns = btns.OrderByDescending((UIButton b) => b.GetComponent<UIAnchor>().relativeOffset.y).ToList();
		int count = btns.Count;
		if (Language.CurrentLanguage() == LanguageCode.KO || Language.CurrentLanguage() == LanguageCode.JA || Language.CurrentLanguage() == LanguageCode.ZH)
		{
			offsetBetween *= 1.2f;
		}
		float num = offsetBetween * ((float)count / 1.5f) - offsetBetween / 2f;
		foreach (UIButton btn in btns)
		{
			UIAnchor component = btn.GetComponent<UIAnchor>();
			component.runOnlyOnce = false;
			component.enabled = true;
			component.relativeOffset.y = num - offsetBetween * (float)btns.IndexOf(btn);
		}
	}

	protected void AlignSortedBtns(UIButton[] btns, float offsetBetween, float startOffset)
	{
		if (Language.CurrentLanguage() == LanguageCode.KO || Language.CurrentLanguage() == LanguageCode.JA || Language.CurrentLanguage() == LanguageCode.ZH)
		{
			offsetBetween *= 1.2f;
		}
		int num = btns.Count((UIButton btn) => btn.gameObject.activeSelf);
		float num2 = startOffset + offsetBetween * ((float)num / 1.5f) - offsetBetween / 2f;
		int num3 = 0;
		foreach (UIButton uIButton in btns)
		{
			if (uIButton.gameObject.activeSelf)
			{
				UIAnchor component = uIButton.GetComponent<UIAnchor>();
				component.runOnlyOnce = false;
				component.enabled = true;
				component.relativeOffset.y = num2 - offsetBetween * (float)num3;
				num3++;
			}
		}
	}

	public void AlignBtnsFromFirstItem(List<UIButton> btns, float offsetBetween)
	{
		if (Language.CurrentLanguage() == LanguageCode.KO || Language.CurrentLanguage() == LanguageCode.JA || Language.CurrentLanguage() == LanguageCode.ZH)
		{
			offsetBetween *= 1.2f;
		}
		btns = btns.OrderBy((UIButton b) => b.GetComponent<UIAnchor>().relativeOffset.y).ToList();
		float y = btns[0].GetComponent<UIAnchor>().relativeOffset.y;
		foreach (UIButton btn in btns)
		{
			UIAnchor component = btn.GetComponent<UIAnchor>();
			component.runOnlyOnce = false;
			component.enabled = true;
			component.relativeOffset.y = y + offsetBetween * (float)btns.IndexOf(btn);
		}
	}

	public void AlignBtnsBetweenFirstAndLast(List<UIButton> btns)
	{
		btns = btns.OrderBy((UIButton b) => b.GetComponent<UIAnchor>().relativeOffset.y).ToList();
		float y = btns[0].GetComponent<UIAnchor>().relativeOffset.y;
		float y2 = btns[btns.Count - 1].GetComponent<UIAnchor>().relativeOffset.y;
		float num = btns.Count - 1;
		float num2 = (y - y2) / num;
		foreach (UIButton btn in btns)
		{
			UIAnchor component = btn.GetComponent<UIAnchor>();
			component.runOnlyOnce = false;
			component.enabled = true;
			component.relativeOffset.y = y - num2 * (float)btns.IndexOf(btn);
		}
	}

	protected void AlignSpritesBetweenFirstAndLastX(List<UISprite> items)
	{
		items = items.OrderBy((UISprite b) => b.GetComponent<UIAnchor>().relativeOffset.x).ToList();
		float x = items[0].GetComponent<UIAnchor>().relativeOffset.x;
		float num = items.Count - 1;
		float x2 = items[items.Count - 1].GetComponent<UIAnchor>().relativeOffset.x;
		float num2 = (x - x2) / num;
		foreach (UISprite item in items)
		{
			UIAnchor component = item.GetComponent<UIAnchor>();
			component.runOnlyOnce = false;
			component.enabled = true;
			component.relativeOffset.x = x - num2 * (float)items.IndexOf(item);
		}
	}

	private void MoveWindowInView(bool updateTimer)
	{
		if (updateTimer)
		{
			transitionTimer = Mathf.Min(1f, transitionTimer + Time.deltaTime * 3f);
		}
		windowAnchor.relativeOffset.x = Mathf.Lerp(-0.5f, 0f, transitionTimer);
		if (windowAnchor.relativeOffset.x == 0f)
		{
			movedInReady = true;
			WindowMoveFinished();
		}
		if (!updateTimer)
		{
			windowAnchor.SendMessageUpwards("Update");
		}
	}

	private IEnumerator HighlightLastSelectedBtn()
	{
		yield return new WaitForEndOfFrame();
		if (lastSelectedObject != null)
		{
			UICamera.selectedObject = lastSelectedObject;
		}
	}

	private void OnSpeechBack()
	{
		if (menu != null && (bool)menu.GetComponent<CancelKeySimulateOnClick>() && menu.GetComponent<CancelKeySimulateOnClick>().enabled)
		{
			menu.GetComponent<CancelKeySimulateOnClick>().TryBack(true);
		}
		else
		{
			Debug.Log("Missing menu ref or CancelKeySimulateOnClick or cancelkeyclick is disabled because confirmationwindow is open");
		}
	}
}
