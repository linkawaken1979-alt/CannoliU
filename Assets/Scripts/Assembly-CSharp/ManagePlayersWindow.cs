using System.Collections.Generic;
using UnityEngine;
#if UNITY_PS4
using UnityEngine.PS4;
#endif

public class ManagePlayersWindow : ManagePlayersWindowBase
{
	private UIWindow confirmationWindow;

	private UIButton backBtn;

	private UIButton playBtn;

	private UIButton addPlayerBtn;

	private UIButton removePlayerBtn;

	private UIButton versusAddPlayerBtn;

	private UIButton versusRemovePlayerBtn;

	private UIButton versusAddAIBtn;

	private UIButton versusRemoveAIBtn;

	private UILabel countDownTimerLbl;

	private UIButton cancelCountDownBtn;

	private List<int> keyBindingCheckList = new List<int>();

	private bool hasDuplicateKeybindings;

	public ManagePlayersWindow(bool isVersusPlayerSelection = false)
	{
		base.isVersusPlayerSelection = isVersusPlayerSelection;
		CheckToResetVersusPlayerSelection();
		Open();
	}

	public override void Open()
	{
		PlayerContainerManager.Instance.onResetPlayerContainer += OnResetPlayerContainer;
		PlayerContainerManager.Instance.onUpdatePicture += OnUpdatePicture;
		PlayerContainerManager.Instance.onUpdatePlayerContainer += OnUpdatePlayerContainer;
		PlayerContainerManager.Instance.onUpdateUnOccupiedContainer += OnUpdateUnOccupiedContainer;
		menu = UIManager.Instance.ActivateMenu("PlayerSelectionMenu", true).transform;
		InitAllUIItems();
		UIManager.Instance.AddClickEvent(backBtn, OnBackClickPlayerSelect);
		UIManager.Instance.AddClickEvent(playBtn, OnPlayClickPlayerSelect);
		UIManager.Instance.AddClickEvent(addPlayerBtn, OnAddLocalPlayerClick);
		UIManager.Instance.AddClickEvent(removePlayerBtn, OnRemoveLocalPlayerClick);
		UIManager.Instance.AddClickEvent(versusAddPlayerBtn, OnAddLocalPlayerClick);
		UIManager.Instance.AddClickEvent(versusRemovePlayerBtn, OnRemoveLocalPlayerClick);
		UIManager.Instance.AddClickEvent(versusAddAIBtn, OnAddAIClick);
		UIManager.Instance.AddClickEvent(versusRemoveAIBtn, OnRemoveAIClick);
		countDownTimerLbl.gameObject.SetActive(false);
		cancelCountDownBtn.gameObject.SetActive(false);
		UIManager.Instance.AddClickEvent(cancelCountDownBtn, () =>
		{
			ManagePlayersWindowBase.ResetCounting();
		});
		if (!VersusSettings.activeVersusPlayers)
		{
			SettingsSave.AMOUNT_PLAYERS = 0;
			PlayerContainerManager.Instance.CreatePlayerContainers();
			RememberVersusPlayerSelection();
			OnAddLocalPlayerClick();
			playBtn.gameObject.SetActive(!isVersusPlayerSelection);
		}
		else
		{
			PlayerContainerManager.Instance.UpdatePlayerContainers();
		}
		ToggleAddRemoveButtons();
		base.Open();
	}

	public override void Hide()
	{
		base.Hide();
		UIManager.Instance.ActivateMenu("PlayerSelectionMenu", false);
		PlayerContainerManager.Instance.TriggerContainerCallbacks(ForceContainersVisible);
		ChangeVisibilityAllAddRemoveItems(true);
		UIManager.Instance.RemoveClickEvent(addPlayerBtn, OnAddLocalPlayerClick);
		UIManager.Instance.RemoveClickEvent(removePlayerBtn, OnRemoveLocalPlayerClick);
		UIManager.Instance.RemoveClickEvent(versusAddPlayerBtn, OnAddLocalPlayerClick);
		UIManager.Instance.RemoveClickEvent(versusRemovePlayerBtn, OnRemoveLocalPlayerClick);
		UIManager.Instance.RemoveClickEvent(versusAddAIBtn, OnAddAIClick);
		UIManager.Instance.RemoveClickEvent(versusRemoveAIBtn, OnRemoveAIClick);
		PlayerContainerManager.Instance.onResetPlayerContainer -= OnResetPlayerContainer;
		PlayerContainerManager.Instance.onUpdatePicture -= OnUpdatePicture;
		PlayerContainerManager.Instance.onUpdatePlayerContainer -= OnUpdatePlayerContainer;
		PlayerContainerManager.Instance.onUpdateUnOccupiedContainer -= OnUpdateUnOccupiedContainer;
	}

	public override void Close()
	{
		base.Close();
	}

	public override void Update()
	{
		base.Update();
		if (confirmationWindow != null)
		{
			confirmationWindow.Update();
		}
		UpdateCountDownTimer();
	}

	protected override void ToggleCountDown(bool state)
	{
		base.ToggleCountDown(state);
		if (state)
		{
			backBtn.gameObject.SetActive(false);
			playBtn.gameObject.SetActive(false);
			ChangeVisibilityAllAddRemoveItems();
			ImproveCyclingWhenCountingDown();
			countDownTimerLbl.gameObject.SetActive(true);
			cancelCountDownBtn.gameObject.SetActive(true);
			PlayerContainerManager.Instance.ToggleQMarksIntoCharacters(isVersusPlayerSelection);
			UICamera.selectedObject = cancelCountDownBtn.gameObject;
		}
		else
		{
			ToggleStartButton();
			backBtn.gameObject.SetActive(true);
			ToggleAddRemoveButtons();
			countDownTimerLbl.gameObject.SetActive(false);
			cancelCountDownBtn.gameObject.SetActive(false);
			PlayerContainerManager.Instance.ResetAllQuestionMarks();
			UICamera.selectedObject = playBtn.gameObject;
		}
	}

	protected override void CountDownTimerEnded()
	{
		PlayerContainerManager.Instance.SynchroniseContainerDataWithControllerManager();
		if (isVersusPlayerSelection)
		{
			VersusSettings.activeVersusPlayers = true;
		}
		GoToLevelState();
	}

	protected override void UpdateCountDownText(int timeRemaining)
	{
		countDownTimerLbl.text = Language.Get("START") + " - " + timeRemaining;
	}

	private void InitAllUIItems()
	{
		backBtn = UIManager.Instance.FindButton(menu, "BackBtn");
		playBtn = UIManager.Instance.FindButton(menu, "PlayBtn");
		addPlayerBtn = UIManager.Instance.FindButton(menu, "AddPlayerBtn");
		removePlayerBtn = UIManager.Instance.FindButton(menu, "RemovePlayerBtn");
		versusAddPlayerBtn = UIManager.Instance.FindButton(menu, "VersusAddPlayerBtn");
		versusRemovePlayerBtn = UIManager.Instance.FindButton(menu, "VersusRemovePlayerBtn");
		versusAddAIBtn = UIManager.Instance.FindButton(menu, "VersusAddAIBtn");
		versusRemoveAIBtn = UIManager.Instance.FindButton(menu, "VersusRemoveAIBtn");
		countDownTimerLbl = UIManager.Instance.FindLabel(menu, "startGameTimerLbl");
		cancelCountDownBtn = UIManager.Instance.FindButton(menu, "cancelGameTimerBtn");
	}

	public void ChangeVisibilityAllAddRemoveItems(bool isVisible = false)
	{
		addPlayerBtn.gameObject.SetActive(isVisible);
		removePlayerBtn.gameObject.SetActive(isVisible);
		versusAddPlayerBtn.gameObject.SetActive(isVisible);
		versusRemovePlayerBtn.gameObject.SetActive(isVisible);
		versusAddAIBtn.gameObject.SetActive(isVisible);
		versusRemoveAIBtn.gameObject.SetActive(isVisible);
	}

	public void ImproveCyclingWhenCountingDown()
	{
		PlayerContainer containerByID = PlayerContainerManager.Instance.GetContainerByID(0);
		if (containerByID != null)
		{
			UIKeyNavigation component = containerByID.GO.GetComponent<UIKeyNavigation>();
			if (component != null)
			{
				component.onUp = cancelCountDownBtn.gameObject;
			}
		}
		containerByID = PlayerContainerManager.Instance.GetContainerByID(3);
		if (containerByID != null)
		{
			UIKeyNavigation component2 = containerByID.GO.GetComponent<UIKeyNavigation>();
			if (component2 != null)
			{
				component2.onDown = cancelCountDownBtn.gameObject;
			}
		}
	}

	public void ToggleAddRemoveButtons()
	{
		PlayerContainer containerByID = PlayerContainerManager.Instance.GetContainerByID(0);
		if (containerByID != null)
		{
			UIKeyNavigation component = containerByID.GO.GetComponent<UIKeyNavigation>();
			if (component != null)
			{
				if (isVersusPlayerSelection)
				{
					component.onUp = versusRemovePlayerBtn.gameObject;
				}
				else
				{
					component.onUp = removePlayerBtn.gameObject;
				}
			}
		}
		containerByID = PlayerContainerManager.Instance.GetContainerByID(3);
		if (containerByID != null)
		{
			UIKeyNavigation component2 = containerByID.GO.GetComponent<UIKeyNavigation>();
			if (component2 != null)
			{
				if (isVersusPlayerSelection)
				{
					component2.onDown = versusAddPlayerBtn.gameObject;
				}
				else
				{
					component2.onDown = addPlayerBtn.gameObject;
				}
			}
		}
		addPlayerBtn.gameObject.SetActive(!isVersusPlayerSelection);
		removePlayerBtn.gameObject.SetActive(!isVersusPlayerSelection);
		versusAddPlayerBtn.gameObject.SetActive(isVersusPlayerSelection);
		versusRemovePlayerBtn.gameObject.SetActive(isVersusPlayerSelection);
		versusAddAIBtn.gameObject.SetActive(isVersusPlayerSelection);
		versusRemoveAIBtn.gameObject.SetActive(isVersusPlayerSelection);
	}

	private void OnBackClickPlayerSelect()
	{
		Close();
	}

	private void OnPlayClickPlayerSelect()
	{
		if (CheckIfSameKeybindingIsSet())
		{
			confirmationWindow = new ConfirmationWindow(Language.Get("CONTROLS_CONFLICT_TITLE"), Language.Get("CONTROLS_CONFLICT"), Language.Get("OK"), string.Empty, null, null);
			confirmationWindow.Closed += () =>
			{
				confirmationWindow = null;
			};
		}
		else
		{
			ToggleCountDown(true);
		}
	}

	private bool CheckIfSameKeybindingIsSet()
	{
		keyBindingCheckList.Clear();
		hasDuplicateKeybindings = false;
		PlayerContainerManager.Instance.TriggerContainerCallbacks(KeybindingCheck);
		return hasDuplicateKeybindings;
	}

	private void KeybindingCheck(PlayerContainer container)
	{
		if (container.Occupied && !container.IsAI)
		{
			int item = SettingsSave.playerKeybindingTypes[container.JoystickID];
			if (!keyBindingCheckList.Contains(item))
			{
				keyBindingCheckList.Add(item);
			}
			else
			{
				hasDuplicateKeybindings = true;
			}
		}
	}

	private void OnAddLocalPlayerClick()
	{
		int num = PlayerContainerManager.Instance.AmountSpecificOccupiedContainers();
		int num2 = PlayerContainerManager.Instance.AmountOccupiedContainers();
		uint num3 = 0u;
		num3 = (uint)(2 + Input.GetJoystickNames().Length);
		bool flag = num2 >= 4;
		bool flag2 = num >= num3 || (Data.CONVENTION_DEMO && num >= 2);
		if (!flag && !flag2)
		{
			PlayerContainerManager.Instance.AddPlayerToContainer("Player" + (num + 1), num, (uint)num, isVersusPlayerSelection);
		}
		if (flag)
		{
			confirmationWindow = new ConfirmationWindow(string.Empty, Language.Get("MAX_PLAYERS_REACHED"), Language.Get("OK"), string.Empty, null, null);
			confirmationWindow.Closed += () =>
			{
				confirmationWindow = null;
			};
		}
		else if (flag2)
		{
			confirmationWindow = new ConfirmationWindow(string.Empty, Language.Get("CONTROLLER_REQUIRED"), Language.Get("OK"), string.Empty, null, null);
			confirmationWindow.Closed += () =>
			{
				confirmationWindow = null;
			};
		}
	}

	private void OnRemoveLocalPlayerClick()
	{
		int num = PlayerContainerManager.Instance.AmountSpecificOccupiedContainers();
		if (num > 1)
		{
			PlayerContainerManager.Instance.RemoveLatestPlayerFromContainer();
		}
	}

	private void OnAddAIClick()
	{
		if (PlayerContainerManager.Instance.AmountOccupiedContainers() < 4)
		{
			PlayerContainerManager.Instance.AddAIToContainer(isVersusPlayerSelection);
		}
	}

	private void OnRemoveAIClick()
	{
		if (PlayerContainerManager.Instance.AmountSpecificOccupiedContainers(false) > 0)
		{
			PlayerContainerManager.Instance.RemoveLatestAIFromContainer();
		}
	}

	private void UpdatePlayerBtnText(PlayerContainer container, int playerIndex, int joystickID)
	{
		string empty = string.Empty;
		if (container.IsAI)
		{
			empty = container.UserName;
		}
		else
		{
			string text = empty;
			empty = text + Language.Get("PLAYER") + " " + (container.JoystickID + 1);
			joystickID = SettingsSave.playerKeybindingTypes[container.JoystickID];
			text = empty;
			empty = text + "  -  " + Language.Get(Data.KeybindingTypeId2Object((Data.KeybindingTypeId)joystickID).NameCode) + " " + Data.KeybindingTypeId2Object((Data.KeybindingTypeId)joystickID).Number;
		}
		container.GO.GetComponent<UILabel>().text = empty;
	}

	private void OnChangePlayerController(PlayerContainer container)
	{
		if (IsCounting())
		{
			return;
		}
		List<Data.KeybindingTypeId> list = new List<Data.KeybindingTypeId>();
		uint num = 0u;
#if UNITY_PS4
		for (int i = 0; i < 4; i++)
		{
			if (PS4Input.PadIsConnected(i))
			{
				num++;
			}
		}
#endif
		if (list.Count == 0)
		{
			return;
		}
		if (num >= 1)
		{
			list.Add(Data.KeybindingTypeId.PS4_CONTROLLER1);
		}
		if (num >= 2)
		{
			list.Add(Data.KeybindingTypeId.PS4_CONTROLLER2);
		}
		if (num >= 3)
		{
			list.Add(Data.KeybindingTypeId.PS4_CONTROLLER3);
		}
		if (num >= 4)
		{
			list.Add(Data.KeybindingTypeId.PS4_CONTROLLER4);
		}
		int index = (list.IndexOf((Data.KeybindingTypeId)SettingsSave.playerKeybindingTypes[container.JoystickID]) + 1) % list.Count;
		SettingsSave.playerKeybindingTypes[container.JoystickID] = (int)list[index];
		UpdatePlayerBtnText(container, container.PlayerContainerID, (int)container.JoystickID);
	}

	private void ToggleStartButton()
	{
		int num = PlayerContainerManager.Instance.AmountOccupiedContainers();
		playBtn.gameObject.SetActive((!isVersusPlayerSelection) ? (num > 0) : (num > 1));
	}

	public void OnResetPlayerContainer(PlayerContainer container)
	{
		OnResetContainersVisibility(container.GO, container.Occupied);
		ToggleStartButton();
	}

	public void ForceContainersVisible(PlayerContainer container)
	{
		OnResetContainersVisibility(container.GO, true);
	}

	public void OnResetContainersVisibility(GameObject go, bool isVisible)
	{
		if (go != null && go.transform.parent != null)
		{
			go.transform.parent.gameObject.SetActive(isVisible);
		}
	}

	public void OnUpdatePicture(GameObject containerGO, string pictureName)
	{
		containerGO.transform.parent.Find("pic").GetComponent<UISprite>().spriteName = pictureName;
	}

	public void OnUpdateUnOccupiedContainer(PlayerContainer container)
	{
		container.GO.transform.parent.gameObject.SetActive(false);
	}

	public void OnUpdatePlayerContainer(PlayerContainer container)
	{
		int containerID = container.PlayerContainerID;
		if (container.IsPlayer)
		{
			UIManager.Instance.AddClickEvent(container.GO.GetComponent<UIButton>(), () =>
			{
				OnChangePlayerController(container);
			});
		}
		else
		{
			UIManager.Instance.RemoveAllClickEvents(container.GO.GetComponent<UIButton>());
		}
		Transform transform = container.GO.transform.parent.Find("pic");
		Transform transform2 = transform.Find("LeftArrow");
		Transform transform3 = transform.Find("RightArrow");
		UIManager.Instance.AddClickEvent(transform2.GetComponent<UIButton>(), () =>
		{
			PlayerContainerManager.Instance.ChangeUsersPicture(containerID, -1, isVersusPlayerSelection);
		});
		UIManager.Instance.AddClickEvent(transform3.GetComponent<UIButton>(), () =>
		{
			PlayerContainerManager.Instance.ChangeUsersPicture(containerID, 1, isVersusPlayerSelection);
		});
		UpdatePlayerBtnText(container, container.PlayerContainerID, (int)container.JoystickID);
		container.GO.transform.parent.gameObject.SetActive(true);
		ToggleStartButton();
	}
}
