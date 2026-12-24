using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ChapterSelectionWindow : UIWindow
{
	private class ButtonLevelLink
	{
		public UIButton button;

		public int levelID;

		public ButtonLevelLink(UIButton button, int levelID)
		{
			this.button = button;
			this.levelID = levelID;
		}
	}

	private const string chapterSelectionMenu = "ChapterSelectionMenu";

	private List<ButtonLevelLink> chapterBtns = new List<ButtonLevelLink>();

	private int activeBtnIndex;

	private float arrowMoveTimer;

	private float startArrowYOffset;

	private float targetArrowYOffset;

	private UIAnchor arrowAnchor;

	private UIButton backBtn;

	private UILabel levelSubNameLabel;

	private GameObject arrow;

	private int hoveredBtnIndex = -1;

	private UIWindow difficultyWindow;

	private UIWindow confirmationWindow;

	public ChapterSelectionWindow()
	{
		Open();
	}

	public override void Open()
	{
		base.Open();
		Transform root = UIManager.Instance.FindWindowRoot("ChapterSelectionMenu");
		menu = UIManager.Instance.ActivateMenu("ChapterSelectionMenu", true).transform;
		levelSubNameLabel = UIManager.Instance.FindLabel(root, "Subtitle");
		backBtn = UIManager.Instance.FindButton(root, "BackBtn");
		UIManager.Instance.AddClickEvent(backBtn, OnBack);
		UIButton uIButton = UIManager.Instance.FindButton(root, "NextBtn");
		uIButton.gameObject.SetActive(true);
		UIManager.Instance.AddClickEvent(uIButton, OnSelectLevel);
		arrowAnchor = UIManager.Instance.FindSprite(root, "Arrow").GetComponent<UIAnchor>();
		arrow = GameObject.Find("Arrow");
		arrow.GetComponent<UISprite>().enabled = true;
		List<UIButton> list = (from b in (from b in Object.FindObjectsOfType<UIButton>()
				where b.transform.name.Any((char c) => char.IsDigit(c))
				select b).ToList()
			orderby b.transform.name
			select b).ToList();
		chapterBtns.Clear();
		foreach (UIButton item in list)
		{
			item.enabled = true;
			item.transform.GetComponent<UILabel>().enabled = true;
			item.transform.GetComponent<UILabel>().color = Color.black;
			item.transform.GetComponent<BoxCollider>().enabled = true;
			item.transform.GetComponent<UIKeyNavigation>().enabled = true;
			UIButton button = item;
			ButtonLevelLink buttonLevelLink = new ButtonLevelLink(button, Data.levelTypes[list.IndexOf(item) + 3].Id);
			chapterBtns.Add(buttonLevelLink);
			UIManager.Instance.AddClickEvent(buttonLevelLink.button, () =>
			{
				ActivateLevel(buttonLevelLink, false, false);
			});
			item.gameObject.GetComponent<UILabel>().text = Language.Get(Data.levelTypes[list.IndexOf(item) + 3].Name);
		}
		LevelSave highestLevelSave = SaveLoad.GetHighestLevelSave();
		int levelId = ((highestLevelSave != null) ? highestLevelSave.levelType.Id : Data.boatLevelType.Id);
		ButtonLevelLink buttonLevelLink2 = chapterBtns.Where((ButtonLevelLink c) => c.levelID == levelId).First();
		if (lastSelectedObject == null)
		{
			ActivateLevel(buttonLevelLink2, true, true);
		}
#if UNITY_WIIU
		if (!Data.ALL_LEVELS_UNLOCKED)
		{
			for (int num = chapterBtns.IndexOf(buttonLevelLink2) + 1; num < chapterBtns.Count; num++)
			{
				chapterBtns[num].button.enabled = false;
				chapterBtns[num].button.transform.GetComponent<UILabel>().enabled = false;
				chapterBtns[num].button.transform.GetComponent<BoxCollider>().enabled = false;
				chapterBtns[num].button.transform.GetComponent<UIKeyNavigation>().enabled = false;
			}
		}
#endif
	}

	public override void Update()
	{
		base.Update();
		if (arrowMoveTimer > 0f)
		{
			arrowMoveTimer -= Time.deltaTime * 7f;
			arrowMoveTimer = Mathf.Clamp01(arrowMoveTimer);
			arrowAnchor.relativeOffset.y = Mathf.Lerp(targetArrowYOffset, startArrowYOffset, arrowMoveTimer);
		}
		foreach (ButtonLevelLink chapterBtn in chapterBtns)
		{
			if (chapterBtn.button.state == UIButtonColor.State.Hover)
			{
				if (chapterBtns.IndexOf(chapterBtn) != hoveredBtnIndex && arrowMoveTimer == 0f)
				{
					ActivateLevel(chapterBtn, false, true);
				}
				if (arrow != null && !arrow.activeSelf)
				{
					arrow.GetComponent<UISprite>().enabled = true;
					MoveArrowInstant();
				}
			}
		}
		if (arrow != null && arrow.activeSelf && backBtn.state == UIButtonColor.State.Hover)
		{
			arrow.GetComponent<UISprite>().enabled = false;
		}
		if (difficultyWindow != null)
		{
			difficultyWindow.Update();
		}
		if (confirmationWindow != null)
		{
			confirmationWindow.Update();
		}
	}

	public override void Hide()
	{
		base.Hide();
		UIManager.Instance.ActivateMenu("ChapterSelectionMenu", false);
	}

	public override void Close()
	{
		base.Close();
	}

	private void ActivateLevel(ButtonLevelLink buttonLevel, bool instant, bool highlightOnly)
	{
		if (!highlightOnly && MainMenuGameState.selectedLevelIndex == buttonLevel.levelID)
		{
			OnSelectLevel();
		}
		if (hoveredBtnIndex != -1)
		{
			chapterBtns[hoveredBtnIndex].button.defaultColor = new Color(0f, 0f, 0f, 1f);
			chapterBtns[hoveredBtnIndex].button.UpdateColor(true);
		}
		hoveredBtnIndex = chapterBtns.IndexOf(buttonLevel);
		if (instant)
		{
			UICamera.selectedObject = buttonLevel.button.gameObject;
		}
		activeBtnIndex = chapterBtns.IndexOf(buttonLevel);
		UIManager.Instance.FindLabel(UIManager.Instance.FindWindowRoot("ChapterSelectionMenu"), "Title").text = Language.Get(Data.GetLevelType(buttonLevel.levelID).Name);
		UIManager.Instance.Find2DSprite(UIManager.Instance.FindWindowRoot("ChapterSelectionMenu"), "Picture").sprite2D = Resources.Load("Textures/UI/ChapterImages/" + Data.GetLevelType(buttonLevel.levelID).MenuPictureName, typeof(Sprite)) as Sprite;
		levelSubNameLabel.text = Language.Get(Data.GetLevelType(buttonLevel.levelID).SubName);
		MainMenuGameState.selectedLevelIndex = buttonLevel.levelID;
		arrowMoveTimer = 1f;
		startArrowYOffset = arrowAnchor.relativeOffset.y;
		targetArrowYOffset = chapterBtns[activeBtnIndex].button.gameObject.GetComponent<UIAnchor>().relativeOffset.y;
		if (instant)
		{
			MoveArrowInstant();
		}
	}

	private void OnSelectLevel()
	{
		Hide();
		difficultyWindow = new DifficultyWindow(false);
		difficultyWindow.Closed += OnDifficultyWindowClosed;
	}

	private void OnDifficultyWindowClosed()
	{
		difficultyWindow = null;
		Open();
	}

	private void OnBack()
	{
		Close();
	}

	private void OpenLevelStartConfirmationWindow()
	{
		confirmationWindow = new ConfirmationWindow(Language.Get("LOAD_LEVEL_TITLE"), Language.Get(Data.GetLevelType(MainMenuGameState.selectedLevelIndex).Name), Language.Get("YES"), Language.Get("CANCEL"), OnSelectLevel, null);
		confirmationWindow.Closed += () =>
		{
			confirmationWindow = null;
		};
	}

	private void MoveArrowInstant()
	{
		arrowMoveTimer = 0f;
		arrowAnchor.relativeOffset.y = targetArrowYOffset;
		arrowAnchor.Update();
	}
}
