using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ControlsWindow : UIWindow
{
	private Data.KeybindingTypeId keybindingTypeId;

	private List<ConfigurableButton> configurableButtons;

	private int activeActionBtnIndex;

	private int lastKeyChangedFrameCount;

	private string activeActionBtnKeyText;

	private int activePlayerIndex;

	private bool waitingForInput;

	private List<ModifiedKey> modifiedKeys = new List<ModifiedKey>();

	private int keyIndex;

	private string menuName = "ControlsMenu";

	private UIPopupList controllerPopupList;

	private UIButton toggleRawInputBtn;

	private bool rawInputEnable;

	private UIWindow confirmationWindow;

	private List<int> availableBindingIDs;

	private bool initedSelection;

	public ControlsWindow(List<int> availableBindingIDs)
	{
		this.availableBindingIDs = availableBindingIDs;
		Open();
	}

	public override void Open()
	{
		base.Open();
		menuName = "ControlsMenuPS4";
		InitControlsMenuConsole();
		Master.UpdateTextLanguage();
		menu = UIManager.Instance.FindWindowRoot(menuName).transform;
	}

	public override void Hide()
	{
		base.Hide();
		if (controllerPopupList != null)
		{
			EventDelegate.Remove(controllerPopupList.onChange, OnChangeController);
			controllerPopupList.value = null;
			initedSelection = false;
		}
		UIManager.Instance.ActivateMenu(menuName, false);
	}

	public override void Close()
	{
		base.Close();
	}

	public override void Update()
	{
		base.Update();
		UpdateControlsActionButton();
		if (confirmationWindow == null)
		{
			menu.GetComponent<CancelKeySimulateOnClick>().enabled = ((!waitingForInput && (!(controllerPopupList != null) || !controllerPopupList.isOpen)) ? true : false);
		}
		if (confirmationWindow != null)
		{
			confirmationWindow.Update();
		}
	}

	private void InitControlsMenuPC()
	{
		menu = UIManager.Instance.ActivateMenu(menuName, true).transform;
		controllerPopupList = UIManager.Instance.FindPopupList(UIManager.Instance.FindWindowRoot(menuName), "ControllersPopupList");
		controllerPopupList.items.Clear();
		List<string> list = new List<string>();
		if (availableBindingIDs == null)
		{
			int num = 2 + Input.GetJoystickNames().Length;
			foreach (int value in Enum.GetValues(typeof(Data.KeybindingTypeId)))
			{
				if (list.Count < num)
				{
					list.Add(Data.KeybindingTypeId2Object((Data.KeybindingTypeId)value).Name);
				}
			}
		}
		else
		{
			foreach (int availableBindingID in availableBindingIDs)
			{
				list.Add(Data.KeybindingTypeId2Object((Data.KeybindingTypeId)availableBindingID).Name);
			}
		}
		controllerPopupList.items.AddRange(list);
		if (!initedSelection)
		{
			if (controllerPopupList.items.Count > 0)
			{
				controllerPopupList.value = controllerPopupList.items[0];
			}
			initedSelection = true;
		}
		keybindingTypeId = Data.GetKeybindingTypeID(controllerPopupList.value);
		EventDelegate.Add(controllerPopupList.onChange, OnChangeController);
		controllerPopupList.transform.Find("Label").GetComponent<UILabel>().text = Data.KeybindingTypeId2Object(keybindingTypeId).Name;
		if (configurableButtons == null)
		{
			configurableButtons = UnityEngine.Object.FindObjectsOfType<ConfigurableButton>().ToList();
		}
		configurableButtons = configurableButtons.OrderBy((ConfigurableButton c) => c.order).ToList();
		keyIndex = 0;
		foreach (ConfigurableButton configurableButton in configurableButtons)
		{
			UIButton btn = configurableButton.gameObject.GetComponent<UIButton>();
			if (btn != null)
			{
				InitActionButton(btn);
				UIManager.Instance.AddClickEvent(btn, () =>
				{
					OnInputBtnChange(btn);
				});
			}
		}
		UIManager.Instance.AddClickEvent(UIManager.Instance.FindButton(UIManager.Instance.FindWindowRoot(menuName), "ResetToDefaultsBtn"), OnResetToDefaults);
		UIManager.Instance.AddClickEvent(UIManager.Instance.FindButton(UIManager.Instance.FindWindowRoot(menuName), "UndoChangesBtn"), OnUndoChanges);
		UIManager.Instance.AddClickEvent(UIManager.Instance.FindButton(UIManager.Instance.FindWindowRoot(menuName), "SaveBtn"), OnSaveControls);
		UIManager.Instance.AddClickEvent(UIManager.Instance.FindButton(UIManager.Instance.FindWindowRoot(menuName), "BackBtn"), OnBack);
		toggleRawInputBtn.gameObject.SetActive(Data.KeybindingTypeId2Object(keybindingTypeId).controllerObjectType == KeybindingType.ControllerObjectType.ConsoleController);
		toggleRawInputBtn.GetComponent<UILabel>().text = ((!rawInputEnable) ? Language.Get("CHANGE_TO_RAW") : Language.Get("CHANGE_TO_READABLE"));
	}

	private void ToggleRawInput()
	{
		rawInputEnable = !rawInputEnable;
		InitControlsMenuPC();
	}

	private void InitControlsMenuConsole()
	{
		menu = UIManager.Instance.ActivateMenu(menuName, true).transform;
		UIManager.Instance.AddClickEvent(UIManager.Instance.FindButton(UIManager.Instance.FindWindowRoot(menuName), "BackBtn"), OnBack);
	}

	private void OnResetToDefaultControls()
	{
		Data.KeybindingTypeId2Object(keybindingTypeId).ResetToDefault();
		SettingsSave.WriteSaveSettingsFileToPlayerPrefs();
		InitControlsMenuPC();
	}

	private void OnUndoControlsChanges()
	{
		foreach (ModifiedKey modifiedKey in modifiedKeys)
		{
			cInput.ChangeKey(modifiedKey.action, modifiedKey.previousKey);
		}
		modifiedKeys.Clear();
		InitControlsMenuPC();
	}

	private void OnSaveControls()
	{
		modifiedKeys.Clear();
		confirmationWindow = new ConfirmationWindow(string.Empty, Language.Get("CHANGES_SAVED"), Language.Get("OK"), string.Empty, null, null);
		confirmationWindow.Closed += () =>
		{
			confirmationWindow = null;
		};
	}

	private void OnBack()
	{
		if (modifiedKeys.Count == 0)
		{
			Close();
			return;
		}
		confirmationWindow = new ConfirmationWindow(string.Empty, Language.Get("KEYS_LEAVE_NO_SAVING"), Language.Get("YES"), Language.Get("NO"), () =>
		{
			OnUndoControlsChanges();
			OnBack();
		}, null);
		confirmationWindow.Closed += () =>
		{
			confirmationWindow = null;
		};
	}

	private void InitActionButton(UIButton btn)
	{
		ConfigurableButton component = btn.transform.GetComponent<ConfigurableButton>();
		if (component != null)
		{
			while (keyIndex < Data.KeybindingTypeId2Object(keybindingTypeId).ActionDefaultKeyLinks.Length && !Data.KeybindingTypeId2Object(keybindingTypeId).ActionDefaultKeyLinks[keyIndex].VisibleInMenu)
			{
				keyIndex++;
			}
			if (keyIndex < Data.KeybindingTypeId2Object(keybindingTypeId).ActionDefaultKeyLinks.Length)
			{
				component.gameObject.SetActive(true);
				component.UpdateSettings(Data.KeybindingTypeId2Object(keybindingTypeId).ActionDefaultKeyLinks[keyIndex], rawInputEnable);
				keyIndex++;
			}
			else
			{
				component.gameObject.SetActive(false);
			}
		}
		else
		{
			Debug.LogWarning("missing ConfigurableButton script on " + btn.transform.name);
		}
	}

	private void OnInputBtnChange(UIButton btn)
	{
		if (!waitingForInput && !cInput.scanning && Time.frameCount > lastKeyChangedFrameCount + 10)
		{
			activeActionBtnIndex = btn.GetComponent<ConfigurableButton>().order;
			activeActionBtnKeyText = cInput.GetText(configurableButtons[activeActionBtnIndex].KeyAction, 1);
			configurableButtons[activeActionBtnIndex].SetWaitingForInput();
			cInput.ChangeKey(configurableButtons[activeActionBtnIndex].KeyAction);
			waitingForInput = true;
			EnableKeyNavigation(false);
		}
	}

	private void UpdateControlsActionButton()
	{
		if (cInput.scanning || !waitingForInput)
		{
			return;
		}
		lastKeyChangedFrameCount = Time.frameCount;
		waitingForInput = false;
		modifiedKeys.Add(new ModifiedKey(configurableButtons[activeActionBtnIndex].KeyAction, activeActionBtnKeyText, cInput.GetText(configurableButtons[activeActionBtnIndex].KeyAction, 1)));
		int num = -1;
		for (int i = 0; i < Data.KeybindingTypeId2Object(keybindingTypeId).ActionDefaultKeyLinks.Length; i++)
		{
			if (Data.KeybindingTypeId2Object(keybindingTypeId).ActionDefaultKeyLinks[i].Action == configurableButtons[activeActionBtnIndex].KeyAction)
			{
				num = i;
			}
		}
		if (num >= 0)
		{
			configurableButtons[activeActionBtnIndex].UpdateSettings(Data.KeybindingTypeId2Object(keybindingTypeId).ActionDefaultKeyLinks[num], rawInputEnable);
		}
		EnableKeyNavigation(true);
	}

	private void EnableKeyNavigation(bool state)
	{
		UIKeyNavigation[] array = UnityEngine.Object.FindObjectsOfType<UIKeyNavigation>();
		foreach (UIKeyNavigation uIKeyNavigation in array)
		{
			uIKeyNavigation.enabled = state;
		}
	}

	private void OnChangeController()
	{
		string value = controllerPopupList.value;
		if (value != Data.KeybindingTypeId2Object(keybindingTypeId).Name)
		{
			keybindingTypeId = Data.GetKeybindingTypeID(value);
			InitControlsMenuPC();
		}
	}

	private void OnResetToDefaults()
	{
		confirmationWindow = new ConfirmationWindow(string.Empty, Language.Get("REVERT_TO_DEFAULTS"), Language.Get("YES"), Language.Get("NO"), OnResetToDefaultControls, null);
	}

	private void OnUndoChanges()
	{
		confirmationWindow = new ConfirmationWindow(string.Empty, Language.Get("UNDO_CHANGES"), Language.Get("YES"), Language.Get("NO"), OnUndoControlsChanges, null);
	}
}
