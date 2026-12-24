using UnityEngine;

public class XboxInput
{
	public const KeyCode ANY_CONTROLLER_START = KeyCode.JoystickButton7;

	public const KeyCode ANY_CONTROLLER_A = KeyCode.JoystickButton0;

	public KeyCode A { get; private set; }

	public KeyCode B { get; private set; }

	public KeyCode X { get; private set; }

	public KeyCode Y { get; private set; }

	public KeyCode Start { get; private set; }

	public KeyCode Back { get; private set; }

	public KeyCode LeftBumper { get; private set; }

	public KeyCode RightBumper { get; private set; }

	public string LeftAnalogHorizontal { get; private set; }

	public string LeftAnalogVertical { get; private set; }

	public string RightAnalogHorizontal { get; private set; }

	public string RightAnalogVertical { get; private set; }

	private string Triggers { get; set; }

	private string DPadLeftRight { get; set; }

	private string DPadUpDown { get; set; }

	public XboxInput(int index)
	{
		switch (index)
		{
		case 0:
			A = KeyCode.Joystick1Button0;
			B = KeyCode.Joystick1Button1;
			X = KeyCode.Joystick1Button2;
			Y = KeyCode.Joystick1Button3;
			Start = KeyCode.Joystick1Button7;
			Back = KeyCode.Joystick1Button6;
			LeftBumper = KeyCode.Joystick1Button4;
			RightBumper = KeyCode.Joystick1Button5;
			break;
		case 1:
			A = KeyCode.Joystick2Button0;
			B = KeyCode.Joystick2Button1;
			X = KeyCode.Joystick2Button2;
			Y = KeyCode.Joystick2Button3;
			Start = KeyCode.Joystick2Button7;
			Back = KeyCode.Joystick2Button6;
			LeftBumper = KeyCode.Joystick2Button4;
			RightBumper = KeyCode.Joystick2Button5;
			break;
		case 2:
			A = KeyCode.Joystick3Button0;
			B = KeyCode.Joystick3Button1;
			X = KeyCode.Joystick3Button2;
			Y = KeyCode.Joystick3Button3;
			Start = KeyCode.Joystick3Button7;
			Back = KeyCode.Joystick3Button6;
			LeftBumper = KeyCode.Joystick3Button4;
			RightBumper = KeyCode.Joystick3Button5;
			break;
		case 3:
			A = KeyCode.Joystick4Button0;
			B = KeyCode.Joystick4Button1;
			X = KeyCode.Joystick4Button2;
			Y = KeyCode.Joystick4Button3;
			Start = KeyCode.Joystick4Button7;
			Back = KeyCode.Joystick4Button6;
			LeftBumper = KeyCode.Joystick4Button4;
			RightBumper = KeyCode.Joystick4Button5;
			break;
		}
		string text = string.Empty + (index + 1);
		LeftAnalogHorizontal = text + "A1";
		LeftAnalogVertical = text + "A2";
		RightAnalogHorizontal = text + "A4";
		RightAnalogVertical = text + "A5";
		DPadLeftRight = text + "A6";
		DPadUpDown = text + "A7";
		Triggers = text + "A3";
	}

	public static bool IsDown(bool isPressed, ref int lastPress)
	{
		if (isPressed)
		{
			if (lastPress == -1)
			{
				lastPress = Time.frameCount;
			}
			return lastPress == Time.frameCount;
		}
		lastPress = -1;
		return false;
	}

	public float DPadLeftRightInput()
	{
		return Input.GetAxis(DPadLeftRight);
	}

	public float DPadUpDownInput()
	{
		return Input.GetAxis(DPadUpDown);
	}

	public float LeftTriggerInput()
	{
		return Mathf.Max(0f, Input.GetAxis(Triggers));
	}

	public float RightTriggerInput()
	{
		return Mathf.Max(0f, 0f - Input.GetAxis(Triggers));
	}
}
