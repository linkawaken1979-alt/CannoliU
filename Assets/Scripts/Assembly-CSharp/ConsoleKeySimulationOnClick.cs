using UnityEngine;

public class ConsoleKeySimulationOnClick : MonoBehaviour
{
	public GameObject target;

	public new UICamera camera;

	public GameObject[] selectionExceptions;

	public static int lastFrameCount;

	private bool keyClicked;

	public KeybindingType.ControllerKeyTypes controllerKeyType;

	private void Update()
	{
		if (PlayerNameEntry.IsOpenOrJustClosed)
		{
			return;
		}
		keyClicked = false;
		if (WiiUControllerInput.IsWiiU)
		{
			for (int i = 0; i < 4; i++)
			{
				WiiUControllerInput.PadState pad = WiiUControllerInput.GetPad(i);
				switch ((int)controllerKeyType)
				{
				case 2:
					keyClicked |= pad.Triggered(WiiUControllerInput.PadButton.A);
					break;
				case 5:
					break;
				case 12:
					keyClicked |= pad.Triggered(WiiUControllerInput.PadButton.B);
					break;
				case 8:
					keyClicked |= pad.Triggered(WiiUControllerInput.PadButton.X) || pad.Triggered(WiiUControllerInput.PadButton.L) || pad.Triggered(WiiUControllerInput.PadButton.Left);
					break;
				case 9:
					keyClicked |= pad.Triggered(WiiUControllerInput.PadButton.Y) || pad.Triggered(WiiUControllerInput.PadButton.R) || pad.Triggered(WiiUControllerInput.PadButton.Right);
					break;
				case 11:
					keyClicked |= pad.Triggered(WiiUControllerInput.PadButton.Plus);
					break;
				}
			}
		}
		else
		{
			for (int i = 0; i < SettingsSave.playerKeybindingTypes.Length; i++)
			{
				KeybindingType bindingType = Data.KeybindingTypeId2Object((Data.KeybindingTypeId)SettingsSave.playerKeybindingTypes[i]);
				if (bindingType == null)
				{
					continue;
				}
				string action = bindingType.GetAction((int)controllerKeyType);
				if (UsesSameInput(action, bindingType.GetBackBtnAction()))
				{
					continue;
				}
				if (cInput.IsKeyDefined(action) && cInput.GetKeyDown(action))
				{
					keyClicked = true;
				}
				if (!keyClicked && controllerKeyType == KeybindingType.ControllerKeyTypes.NextWeapon && IsDefaultKeyDown(bindingType, (int)controllerKeyType))
				{
					keyClicked = true;
				}
			}
			if (!keyClicked && controllerKeyType == KeybindingType.ControllerKeyTypes.NextWeapon && IsJoystickButtonDown(0))
			{
				keyClicked = true;
			}
		}
		SimulateKeyClick(keyClicked);
	}

	public static bool IsJoystickButtonDown(int buttonIndex)
	{
		if (buttonIndex < 0 || buttonIndex > 19)
		{
			return false;
		}
		if (Input.GetKeyDown((KeyCode)((int)KeyCode.JoystickButton0 + buttonIndex)))
		{
			return true;
		}
		for (int i = 0; i < 4; i++)
		{
			KeyCode key = (KeyCode)((int)KeyCode.Joystick1Button0 + i * 20 + buttonIndex);
			if (Input.GetKeyDown(key))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsDefaultKeyDown(KeybindingType bindingType, int actionIndex)
	{
		if (bindingType == null)
		{
			return false;
		}
		string raw = bindingType.GetDefaultKey(actionIndex);
		if (string.IsNullOrEmpty(raw) || !raw.StartsWith("Joystick"))
		{
			return false;
		}
		int buttonIndex = raw.IndexOf("Button");
		if (buttonIndex < 0)
		{
			return false;
		}
		int joystickNumber;
		if (!int.TryParse(raw.Substring(8, buttonIndex - 8), out joystickNumber))
		{
			return false;
		}
		string[] joystickNames = Input.GetJoystickNames();
		if (joystickNumber < 1 || joystickNumber > joystickNames.Length || string.IsNullOrEmpty(joystickNames[joystickNumber - 1]))
		{
			return false;
		}
		try
		{
			KeyCode key = (KeyCode)System.Enum.Parse(typeof(KeyCode), raw);
			return Input.GetKeyDown(key);
		}
		catch
		{
			return false;
		}
	}

	private static bool UsesSameInput(string action, string otherAction)
	{
		if (string.IsNullOrEmpty(action) || string.IsNullOrEmpty(otherAction))
		{
			return false;
		}
		if (action == otherAction)
		{
			return true;
		}
		string text = cInput.GetText(action, 1);
		string text2 = cInput.GetText(action, 2);
		string text3 = cInput.GetText(otherAction, 1);
		string text4 = cInput.GetText(otherAction, 2);
		return (!string.IsNullOrEmpty(text) && (text == text3 || text == text4)) || (!string.IsNullOrEmpty(text2) && (text2 == text3 || text2 == text4));
	}

	public void SimulateKeyClick(bool keyClicked = false)
	{
		if (!(target != null) || Time.frameCount <= lastFrameCount || !keyClicked)
		{
			return;
		}
		if (selectionExceptions.Length > 0)
		{
			GameObject[] array = selectionExceptions;
			foreach (GameObject gameObject in array)
			{
				if (gameObject == UICamera.selectedObject)
				{
					return;
				}
			}
		}
		lastFrameCount = Time.frameCount;
		UIPlaySound.forceOnClickSound = true;
		target.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
		UIPlaySound.forceOnClickSound = false;
	}
}
