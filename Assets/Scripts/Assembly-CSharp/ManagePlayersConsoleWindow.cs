using System;
using System.Collections.Generic;
using UnityEngine;

public class ManagePlayersConsoleWindow : ManagePlayersWindowBase
{

	private UIWindow confirmationWindow;

	private UILabel consoleChangePictureLbl;

	private UIButton consoleBackBtn;

	private UILabel consoleStartGameLbl;

	private UILabel consoleAddAILbl;

	private UILabel consoleStartCountDownLbl;

	private UILabel consoleCancelCountDownLbl;

	private bool requestedSignin;

	private uint requestedSigninJoystickID;

	private bool preventInputOneUpdate;

	private bool nameEntryActive;

	private readonly List<int> queuedJoinPads = new List<int>();

	private int pendingJoinPad = -1;

	private int nameEntryClosedFrame = -1;

	private GameObject selectionBeforeNameEntry;

	public bool PreventInputOneUpdate
	{
		get
		{
			return preventInputOneUpdate;
		}
		set
		{
			preventInputOneUpdate = value;
		}
	}

	public ManagePlayersConsoleWindow(bool versusPlayerSelection = false)
	{
		isVersusPlayerSelection = versusPlayerSelection;
		CheckToResetVersusPlayerSelection();
		Open();
	}

	public override void Open()
	{
		base.Open();
		if (nameEntryActive)
		{
			nameEntryActive = false;
			PlayerNameEntry.CloseIfOpen();
		}
		pendingJoinPad = -1;
		queuedJoinPads.Clear();
		PlayerContainerManager.Instance.onResetPlayerContainer += OnResetPlayerContainer;
		PlayerContainerManager.Instance.onUpdatePicture += OnUpdatePicture;
		PlayerContainerManager.Instance.onUpdatePlayerContainer += OnUpdatePlayerContainer;
		menu = UIManager.Instance.ActivateMenu("PlayerSelectionConsoleMenu", true).transform;
		if (VersusSettings.activeVersusPlayers)
		{
			PlayerContainerManager.Instance.UpdatePlayerContainers();
			PreventInputOneUpdate = true;
		}
		else
		{
			PlayerContainerManager.Instance.CreatePlayerContainers();
		}
		string text = Language.Get("CHANGE_CHARACTER");
		string text2 = Language.Get("PLAY");
		string text3 = Language.Get("BACK");
		string text4 = Language.Get("ADD_AI");
		string empty = string.Empty;
		string text6 = Data.FontButtons.WIIU.XBtn;
		string text7 = Data.FontButtons.WIIU.YBtn;
		string text8 = Data.FontButtons.WIIU.BBtn;
		string text9 = Data.FontButtons.WIIU.ZR;
		text = text + " " + text6;
		text2 = text2 + " " + text7;
		string text5 = empty;
		empty = text5 + " " + text8 + " " + Language.Get("CANCEL");
		text3 = string.Empty + text8 + " " + text3;
		text4 = text4 + " " + text9;
		consoleChangePictureLbl = UIManager.Instance.FindLabel(menu, "changeCharacterLbl");
		consoleChangePictureLbl.text = text;
		consoleStartGameLbl = UIManager.Instance.FindLabel(menu, "startGameLbl");
		consoleStartGameLbl.text = text2;
		consoleAddAILbl = UIManager.Instance.FindLabel(menu, "AddAILbl");
		consoleAddAILbl.text = text4;
		consoleAddAILbl.gameObject.SetActive(isVersusPlayerSelection);
		consoleStartCountDownLbl = UIManager.Instance.FindLabel(menu, "startGameTimerLbl");
		consoleStartCountDownLbl.gameObject.SetActive(false);
		consoleCancelCountDownLbl = UIManager.Instance.FindLabel(menu, "cancelGameTimerLbl");
		consoleCancelCountDownLbl.gameObject.SetActive(false);
		consoleCancelCountDownLbl.GetComponent<UILabel>().text = empty;
		consoleBackBtn = UIManager.Instance.FindButton(menu, "BackBtn");
		consoleBackBtn.GetComponent<UILabel>().enabled = true;
		consoleBackBtn.GetComponent<UILabel>().text = text3;
		UIManager.Instance.AddClickEvent(consoleBackBtn, OnBackClickPlayerSelect);
		UserControllerManager.Instance.OnUserStateChanged += OnUserStateChanged;
		UserControllerManager.Instance.OnJoystickStateChanged += OnJoystickStateChanged;
		PlayerContainerManager.Instance.RemoveStateChangeEventsFromUserControllerManager();
		CheckToggleUserFeedback();
	}

	public override void Hide()
	{
		if (nameEntryActive)
		{
			nameEntryActive = false;
			PlayerNameEntry.CloseIfOpen();
			RestoreSelectionAfterNameEntry();
		}
		queuedJoinPads.Clear();
		pendingJoinPad = -1;
		base.Hide();
		consoleChangePictureLbl.gameObject.SetActive(true);
		consoleBackBtn.gameObject.SetActive(true);
		consoleStartGameLbl.gameObject.SetActive(true);
		consoleAddAILbl.gameObject.SetActive(true);
		consoleStartCountDownLbl.gameObject.SetActive(true);
		consoleCancelCountDownLbl.gameObject.SetActive(true);
		UIManager.Instance.ActivateMenu("PlayerSelectionConsoleMenu", false);
		UserControllerManager.Instance.OnUserStateChanged -= OnUserStateChanged;
		UserControllerManager.Instance.OnJoystickStateChanged -= OnJoystickStateChanged;
		PlayerContainerManager.Instance.AddStateChangeEventsToUserControllerManager();
		requestedSignin = false;
		requestedSigninJoystickID = 0u;
		PlayerContainerManager.Instance.onResetPlayerContainer -= OnResetPlayerContainer;
		PlayerContainerManager.Instance.onUpdatePicture -= OnUpdatePicture;
		PlayerContainerManager.Instance.onUpdatePlayerContainer -= OnUpdatePlayerContainer;
	}

	public override void Close()
	{
		base.Close();
	}

	private void PlayButtonSound()
	{
		NGUITools.PlaySound((AudioClip)Resources.Load("sound/ui/ButtonSound"), SettingsSave.MAX_SFX_VOLUME, 1f);
	}

	public override void Update()
	{
		base.Update();
		if (Application.platform == RuntimePlatform.PS4 && confirmationWindow == null && ManagePlayersWindowBase.countingWindow == null && !PreventInputOneUpdate)
		{
			int num = PlayerContainerManager.Instance.AmountOccupiedContainers();
			for (int i = 0; i < 4; i++)
			{
				PS4UserController controller;
				if (!PS4ProfileManager.Instance.HasUserController(i, out controller))
				{
					continue;
				}
				KeybindingType keyBindings = controller.GetKeyBindings();
				string action = keyBindings.GetAction(2);
				if (cInput.IsKeyDefined(action) && cInput.GetKeyDown(action))
				{
					if (num < 4 && PlayerContainerManager.Instance.GetContainerIndexForUserID(controller.Info.userId) == -1)
					{
						PlayButtonSound();
						PlayerContainerManager.Instance.AddPlayerToContainer(controller.Info.userName, controller.Info.userId, controller.JoyStickID, isVersusPlayerSelection);
						num++;
						CheckToggleUserFeedback();
					}
					else if (PlayerContainerManager.Instance.UnlistUserFromContainer(controller.JoyStickID))
					{
						PlayButtonSound();
						num--;
						CheckToggleUserFeedback();
					}
				}
				if (isVersusPlayerSelection)
				{
					string action2 = keyBindings.GetAction(6);
					if (cInput.IsKeyDefined(action2) && cInput.GetKeyDown(action2) && num < 4)
					{
						PlayButtonSound();
						PlayerContainerManager.Instance.AddAIToContainer(isVersusPlayerSelection);
						num++;
						CheckToggleUserFeedback();
					}
					string action3 = keyBindings.GetAction(10);
					if (cInput.IsKeyDefined(action3) && cInput.GetKeyDown(action3) && PlayerContainerManager.Instance.RemoveLatestAIFromContainer())
					{
						PlayButtonSound();
						num--;
						CheckToggleUserFeedback();
					}
				}
				if (PlayerContainerManager.Instance.GetContainerIndexForUserID(controller.Info.userId) != -1)
				{
					string action4 = keyBindings.GetAction(8);
					if (cInput.IsKeyDefined(action4) && cInput.GetKeyDown(action4) && ((!isVersusPlayerSelection) ? (num > 0) : (num > 1)))
					{
						PlayButtonSound();
						OnPlayClickPlayerSelect();
					}
					string action5 = keyBindings.GetAction(9);
					if (cInput.IsKeyDefined(action5) && cInput.GetKeyDown(action5))
					{
						PlayButtonSound();
						PlayerContainerManager.Instance.ChangeUsersPicture(controller.JoyStickID, isVersusPlayerSelection);
					}
				}
			}
		}
		else if (Application.platform != RuntimePlatform.PS4 && nameEntryActive && confirmationWindow == null && ManagePlayersWindowBase.countingWindow == null && !PreventInputOneUpdate)
		{
			QueueJoinPressesDuringNameEntry();
		}
		else if (Application.platform != RuntimePlatform.PS4 && !nameEntryActive && confirmationWindow == null && ManagePlayersWindowBase.countingWindow == null && !PreventInputOneUpdate && Time.frameCount > nameEntryClosedFrame)
		{
			UpdateNonPS4Input();
		}
		UpdateCountDownTimer();
		if (preventInputOneUpdate)
		{
			preventInputOneUpdate = false;
		}
	}

	private static bool IsActionDown(KeybindingType bindingType, int actionIndex)
	{
		if (bindingType == null)
		{
			return false;
		}
		string action = bindingType.GetAction(actionIndex);
		if (!string.IsNullOrEmpty(action) && cInput.IsKeyDefined(action) && cInput.GetKeyDown(action))
		{
			return true;
		}
		if (ConsoleKeySimulationOnClick.IsDefaultKeyDown(bindingType, actionIndex))
		{
			return true;
		}
		return actionIndex == 9 && ConsoleKeySimulationOnClick.IsJoystickButtonDown(0);
	}

	private int FindContainerIndexForBindingType(int bindingTypeId)
	{
		for (int i = 0; i < 4; i++)
		{
			PlayerContainer container = PlayerContainerManager.Instance.GetContainerByID(i);
			if (container != null && container.Occupied && !container.IsAI && container.JoystickID < 4u && SettingsSave.playerKeybindingTypes[(int)container.JoystickID] == bindingTypeId)
			{
				return i;
			}
		}
		return -1;
	}

	private int FindFreeContainerSlot()
	{
		for (int i = 0; i < 4; i++)
		{
			PlayerContainer container = PlayerContainerManager.Instance.GetContainerByID(i);
			if (container == null || !container.Occupied)
			{
				return i;
			}
		}
		return -1;
	}

	private bool IsNameTaken(string name)
	{
		for (int i = 0; i < 4; i++)
		{
			PlayerContainer container = PlayerContainerManager.Instance.GetContainerByID(i);
			if (container != null && container.Occupied && !container.IsAI && !string.IsNullOrEmpty(container.UserName) && string.Equals(container.UserName, name, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private string MakeUniqueDefaultName(string baseName)
	{
		string text = baseName;
		int num = 2;
		while (IsNameTaken(text))
		{
			text = baseName + " " + num;
			num++;
		}
		return text;
	}

	private void UnlistContainerAt(int containerIndex)
	{
		PlayerContainer container = PlayerContainerManager.Instance.GetContainerByID(containerIndex);
		if (container == null || !container.Occupied || container.IsAI)
		{
			return;
		}
		uint joystickID = container.JoystickID;
		if (PlayerContainerManager.Instance.UnlistUserFromContainer(joystickID))
		{
			if (joystickID < 4u)
			{
				SettingsSave.playerKeybindingTypes[(int)joystickID] = SettingsSave.DEFAULT_KEYBINDING_TYPE[(int)joystickID];
			}
			PlayButtonSound();
			CheckToggleUserFeedback();
		}
	}

	private void UpdateNonPS4Input()
	{
		int num = PlayerContainerManager.Instance.AmountOccupiedContainers();
		bool joinHandled = false;
		bool addAiHandled = false;
		bool removeAiHandled = false;
		bool startHandled = false;
		bool pictureHandled = false;
		for (int i = 0; i < 4; i++)
		{
			int bindingTypeId = (int)Data.KeybindingTypeId.PS4_CONTROLLER1 + i;
			KeybindingType bindingType = Data.KeybindingTypeId2Object((Data.KeybindingTypeId)bindingTypeId);
			bool joinDown;
			bool addAiDown;
			bool removeAiDown;
			bool startDown;
			bool pictureDown;
			if (WiiUControllerInput.IsWiiU)
			{
				WiiUControllerInput.PadState pad = WiiUControllerInput.GetPad(i);
				joinDown = pad.Triggered(WiiUControllerInput.PadButton.A);
				addAiDown = pad.Triggered(WiiUControllerInput.PadButton.ZR);
				removeAiDown = pad.Triggered(WiiUControllerInput.PadButton.ZL);
				startDown = pad.Triggered(WiiUControllerInput.PadButton.Y);
				pictureDown = pad.Triggered(WiiUControllerInput.PadButton.X);
			}
			else
			{
				if (bindingType == null)
				{
					continue;
				}
				joinDown = IsActionDown(bindingType, 2);
				addAiDown = IsActionDown(bindingType, 6);
				removeAiDown = IsActionDown(bindingType, 10);
				startDown = IsActionDown(bindingType, 9);
				pictureDown = IsActionDown(bindingType, 8);
			}
			if (joinDown && !joinHandled)
			{
				joinHandled = true;
				int containerIndexForBindingType = FindContainerIndexForBindingType(bindingTypeId);
				if (containerIndexForBindingType != -1)
				{
					UnlistContainerAt(containerIndexForBindingType);
					num = PlayerContainerManager.Instance.AmountOccupiedContainers();
				}
				else if (num < 4)
				{
					PlayButtonSound();
					OpenNameEntry(i);
					return;
				}
			}
			if (isVersusPlayerSelection)
			{
				if (addAiDown && !addAiHandled && num < 4)
				{
					addAiHandled = true;
					PlayButtonSound();
					PlayerContainerManager.Instance.AddAIToContainer(true);
					num++;
					CheckToggleUserFeedback();
				}
				if (removeAiDown && !removeAiHandled && PlayerContainerManager.Instance.RemoveLatestAIFromContainer())
				{
					removeAiHandled = true;
					PlayButtonSound();
					num--;
					CheckToggleUserFeedback();
				}
			}
			int containerIndexForBindingType2 = FindContainerIndexForBindingType(bindingTypeId);
			if (containerIndexForBindingType2 != -1)
			{
				if (startDown && !startHandled && ((!isVersusPlayerSelection) ? (num > 0) : (num > 1)))
				{
					startHandled = true;
					PlayButtonSound();
					OnPlayClickPlayerSelect();
					return;
				}
				if (pictureDown && !pictureHandled)
				{
					pictureHandled = true;
					PlayButtonSound();
					PlayerContainerManager.Instance.ChangeUsersPicture(containerIndexForBindingType2, isVersusPlayerSelection);
				}
			}
		}
	}

	private void QueueJoinPressesDuringNameEntry()
	{
		int occupied = PlayerContainerManager.Instance.AmountOccupiedContainers();
		if (occupied + 1 + queuedJoinPads.Count >= 4)
		{
			return;
		}
		if (!WiiUControllerInput.IsWiiU && pendingJoinPad >= 0)
		{
			KeybindingType activeBindingType = Data.KeybindingTypeId2Object((Data.KeybindingTypeId)((int)Data.KeybindingTypeId.PS4_CONTROLLER1 + pendingJoinPad));
			if (activeBindingType != null && IsActionDown(activeBindingType, 2))
			{
				return;
			}
		}
		for (int i = 0; i < 4; i++)
		{
			if (i == pendingJoinPad || queuedJoinPads.Contains(i))
			{
				continue;
			}
			int bindingTypeId = (int)Data.KeybindingTypeId.PS4_CONTROLLER1 + i;
			if (FindContainerIndexForBindingType(bindingTypeId) != -1)
			{
				continue;
			}
			bool joinDown;
			if (WiiUControllerInput.IsWiiU)
			{
				joinDown = WiiUControllerInput.GetPad(i).Triggered(WiiUControllerInput.PadButton.A);
			}
			else
			{
				KeybindingType bindingType = Data.KeybindingTypeId2Object((Data.KeybindingTypeId)bindingTypeId);
				joinDown = bindingType != null && IsActionDown(bindingType, 2);
			}
			if (joinDown)
			{
				queuedJoinPads.Add(i);
				break;
			}
		}
	}

	private void OpenNextQueuedNameEntry()
	{
		while (queuedJoinPads.Count > 0)
		{
			int pad = queuedJoinPads[0];
			queuedJoinPads.RemoveAt(0);
			int bindingTypeId = (int)Data.KeybindingTypeId.PS4_CONTROLLER1 + pad;
			if (pad != pendingJoinPad && FindContainerIndexForBindingType(bindingTypeId) == -1 && PlayerContainerManager.Instance.AmountOccupiedContainers() < 4)
			{
				OpenNameEntry(pad);
				return;
			}
		}
	}

	private void OpenNameEntry(int pad)
	{
		int num = PlayerContainerManager.Instance.AmountOccupiedContainers();
		if (num >= 4)
		{
			return;
		}
		pendingJoinPad = pad;
		string text = "PlayerName_C" + pad;
		string text2 = PlayerPrefs.GetString(text, string.Empty);
		if (string.IsNullOrEmpty(text2) || IsNameTaken(text2))
		{
			text2 = MakeUniqueDefaultName("Player " + (num + 1));
			if (text2.Length > PlayerNameEntry.MaxNameLength)
			{
				text2 = text2.Substring(0, PlayerNameEntry.MaxNameLength);
			}
		}
		KeybindingType keybindingType = Data.KeybindingTypeId2Object((Data.KeybindingTypeId)((int)Data.KeybindingTypeId.PS4_CONTROLLER1 + pad));
		selectionBeforeNameEntry = UICamera.selectedObject;
		UICamera.selectedObject = null;
		nameEntryActive = true;
		PlayerNameEntry.Open("ENTER PLAYER NAME", text2, keybindingType, ValidateEnteredName, OnNameEntrySubmitted, OnNameEntryCancelled, pad);
	}
	private string ValidateEnteredName(string name)
	{
		if (string.IsNullOrEmpty(name) || name.Trim().Length == 0)
		{
			return "Enter a name first.";
		}
		if (IsNameTaken(name))
		{
			return "That name is already in use.";
		}
		return null;
	}

	private void OnNameEntrySubmitted(string name)
	{
		nameEntryActive = false;
		nameEntryClosedFrame = Time.frameCount + 1;
		RestoreSelectionAfterNameEntry();
		if (PlayerContainerManager.Instance.AmountOccupiedContainers() >= 4)
		{
			return;
		}
		if (ValidateEnteredName(name) != null)
		{
			return;
		}
		int num = FindFreeContainerSlot();
		if (num == -1)
		{
			return;
		}
		int num2 = Mathf.Clamp(pendingJoinPad, 0, 3);
		SettingsSave.playerKeybindingTypes[num] = (int)Data.KeybindingTypeId.PS4_CONTROLLER1 + num2;
		PlayerPrefs.SetString("PlayerName_C" + num2, name);
		PlayerContainerManager.Instance.AddPlayerToContainer(name, num, (uint)num, isVersusPlayerSelection);
		PlayButtonSound();
		CheckToggleUserFeedback();
		OpenNextQueuedNameEntry();
	}

	private void OnNameEntryCancelled()
	{
		nameEntryActive = false;
		nameEntryClosedFrame = Time.frameCount + 1;
		RestoreSelectionAfterNameEntry();
		OpenNextQueuedNameEntry();
	}

	private void RestoreSelectionAfterNameEntry()
	{
		if (selectionBeforeNameEntry != null)
		{
			UICamera.selectedObject = selectionBeforeNameEntry;
		}
		selectionBeforeNameEntry = null;
	}

	protected override void ToggleCountDown(bool state)
	{
		base.ToggleCountDown(state);
		if (state)
		{
			PlayerContainerManager.Instance.ToggleAddRemoveLabels(state);
		}
		else
		{
			PlayerContainerManager.Instance.ToggleAddRemoveLabels(state);
			PlayerContainerManager.Instance.ResetAllQuestionMarks();
			PlayButtonSound();
		}
		int num = PlayerContainerManager.Instance.AmountSpecificOccupiedContainers();
		int num2 = PlayerContainerManager.Instance.AmountOccupiedContainers();
		consoleAddAILbl.gameObject.SetActive(!state && isVersusPlayerSelection && num2 < 4);
		bool flag = ((!isVersusPlayerSelection) ? (num > 0) : (num > 0 && num2 > 1));
		TogglePlayGame(!state && flag);
		ToggleCharacterChange(!state && num > 0);
		consoleBackBtn.gameObject.SetActive(!state);
		consoleStartCountDownLbl.gameObject.SetActive(state);
		consoleCancelCountDownLbl.gameObject.SetActive(state);
	}

	protected override void CountDownTimerEnded()
	{
		PlayerContainerManager.Instance.SynchroniseContainerDataWithControllerManager();
		RememberVersusPlayerSelection();
		GoToLevelState();
	}

	protected override void UpdateCountDownText(int timeRemaining)
	{
		consoleStartCountDownLbl.text = Language.Get("START") + " - " + timeRemaining;
	}

	private void AddNewUser(uint joystickID)
	{
		string userName = "test";
		int num = -1;
		PS4UserController controller;
		if (PS4ProfileManager.Instance.HasUserController((int)joystickID, out controller))
		{
			num = controller.Info.userId;
			userName = controller.Info.userName;
		}
		if (num != -1 && PlayerContainerManager.Instance.GetContainerIndexForUserID(num) == -1)
		{
			PlayerContainerManager.Instance.AddPlayerToContainer(userName, num, joystickID, isVersusPlayerSelection);
			CheckToggleUserFeedback();
		}
		else
		{
			requestedSigninJoystickID = joystickID;
			requestedSignin = true;
		}
	}

	private void CheckToggleUserFeedback()
	{
		int num = PlayerContainerManager.Instance.AmountSpecificOccupiedContainers();
		int num2 = PlayerContainerManager.Instance.AmountOccupiedContainers();
		TogglePlayGame((!isVersusPlayerSelection) ? (num > 0) : (num > 0 && num2 > 1));
		ToggleCharacterChange(num > 0);
		consoleAddAILbl.gameObject.SetActive(isVersusPlayerSelection && num2 < 4);
		consoleStartCountDownLbl.gameObject.SetActive(false);
		consoleCancelCountDownLbl.gameObject.SetActive(false);
	}

	private void HandleBackButton()
	{
		RememberVersusPlayerSelection();
		consoleBackBtn.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
	}

	private void OnBackClickPlayerSelect()
	{
		RememberVersusPlayerSelection();
		Close();
	}

	private void OnSpeechPlay()
	{
		int num = PlayerContainerManager.Instance.AmountSpecificOccupiedContainers();
		if ((!isVersusPlayerSelection) ? (num > 0) : (num > 1))
		{
			OnPlayClickPlayerSelect();
		}
	}

	private void OnPlayClickPlayerSelect()
	{
		PlayerContainerManager.Instance.ToggleQMarksIntoCharacters(isVersusPlayerSelection);
		ToggleCountDown(true);
	}

	private void ToggleCharacterChange(bool state)
	{
		consoleChangePictureLbl.enabled = state;
	}

	private void TogglePlayGame(bool state)
	{
		consoleStartGameLbl.enabled = state;
	}

	private void OnUserStateChanged(int userID, bool signedin)
	{
		uint joystickID;
		if (signedin)
		{
			if (requestedSignin)
			{
				requestedSignin = false;
				if (PlayerContainerManager.Instance.GetContainerIndexForUserID(userID) == -1)
				{
					AddNewUser(requestedSigninJoystickID);
				}
				else
				{
					ShowPopupMessage(Language.Get("SELECT_OTHER_PROFILE"));
				}
			}
		}
		else if (PlayerContainerManager.Instance.GetJoystickIDForUserID(userID, out joystickID) && PlayerContainerManager.Instance.UnlistUserFromContainer(joystickID))
		{
			CheckToggleUserFeedback();
		}
	}

	private void ShowPopupMessage(string message)
	{
		confirmationWindow = new ConfirmationWindow(string.Empty, message, Language.Get("OK"), string.Empty, null, null);
		confirmationWindow.Closed += () =>
		{
			confirmationWindow = null;
		};
	}

	private void OnJoystickStateChanged(uint joystickID, bool connected)
	{
		if (!connected && PlayerContainerManager.Instance.GetContainerIndexForJoystickID(joystickID) != -1)
		{
			string newValue = PlayerContainerManager.Instance.FindUsernameForJoystickID(joystickID);
			string text = joystickID.ToString();
			text = (joystickID + 1).ToString();
			string message = Language.Get("CONTROLLER_DISCONNECTED1").Replace("<1>", newValue).Replace("<2>", text + " ");
			ShowPopupMessage(message);
			if (PlayerContainerManager.Instance.UnlistUserFromContainer(joystickID))
			{
				CheckToggleUserFeedback();
			}
		}
	}

	public void OnResetPlayerContainer(PlayerContainer container)
	{
		string text = Language.Get("PRESS_X_TO_JOIN");
		text = text.Replace("{x}", Data.FontButtons.WIIU.ABtn);
		container.GO.transform.Find("pressToStartLbl").GetComponent<UILabel>().text = text;
		container.GO.transform.Find("pressToStartLbl").GetComponent<UILabel>().enabled = true;
		container.GO.transform.Find("usernameLbl").GetComponent<UILabel>().enabled = false;
		container.GO.transform.Find("removeUserLbl").GetComponent<UILabel>().enabled = false;
		container.GO.transform.Find("pic").GetComponent<UISprite>().enabled = false;
	}

	public void OnUpdatePicture(GameObject containerGO, string pictureName)
	{
		containerGO.transform.Find("pic").GetComponent<UISprite>().spriteName = pictureName;
	}

	public void OnUpdatePlayerContainer(PlayerContainer container)
	{
		string empty = string.Empty;
		if (container.IsAI)
		{
			empty = Language.Get("REMOVE_AI");
			empty = empty + " " + Data.FontButtons.WIIU.ZL;
		}
		else
		{
			empty = Language.Get("REMOVE_PLAYER");
			empty = empty + " " + Data.FontButtons.WIIU.ABtn;
		}
		container.GO.transform.Find("removeUserLbl").GetComponent<UILabel>().text = empty;
		container.GO.transform.Find("removeUserLbl").GetComponent<UILabel>().enabled = true;
		container.GO.transform.Find("usernameLbl").GetComponent<UILabel>().text = container.UserName;
		container.GO.transform.Find("usernameLbl").GetComponent<UILabel>().enabled = true;
		container.GO.transform.Find("pressToStartLbl").GetComponent<UILabel>().enabled = false;
		container.GO.transform.Find("pic").GetComponent<UISprite>().enabled = true;
	}
}
