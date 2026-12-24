using UnityEngine;
#if UNITY_PS4
using UnityEngine.PS4;
#endif

public class ConsoleController : HeroController
{
	private const float WEAPON_INITIAL_SWITCH_TIME = 0.7f;

	private const float WEAPON_NEXT_SWITCH_TIME = 0.3f;

	private string horizontalAxisName = string.Empty;

	private string verticalAxisName = string.Empty;

	private float weaponUpDuration;

	private float weaponDownDuration;

	private float grenadeUpDuration;

	private float grenadeDownDuration;

	private bool shootAxisInit;

	private bool grenadeAxisInit;

	private string key1 = string.Empty;

	private string key2 = string.Empty;

	private float horizontalDeadzone = 0.3f;

	private float verticalDeadzone = 0.35f;

	private int HeroIndex;

	private uint joystickID;

	private int nativeSlot = -1;

	private float touchpixelDensity;

	private int touchResolutionX;

	private int touchResolutionY;

	private int analogDeadZoneLeft;

	private int analogDeadZoneright;

#if UNITY_PS4
	private PS4Input.ConnectionType connectionType;
#endif

	private bool HasNativePad
	{
		get
		{
			return nativeSlot >= 0 && WiiUControllerInput.IsWiiU;
		}
	}

	private WiiUControllerInput.PadState NativePad
	{
		get
		{
			if (nativeSlot < 0)
			{
				return default(WiiUControllerInput.PadState);
			}
			return WiiUControllerInput.GetPad(nativeSlot);
		}
	}

	protected float RumbleTimer { get; set; }

	private float rumbleDuration = 1f;

	private float rumbleStrength;

	public bool RemoteVita
	{
		get
		{
#if UNITY_PS4
			return connectionType == PS4Input.ConnectionType.RemoteVita;
#else
			return false;
#endif
		}
	}

	public ConsoleController(int heroIndex, uint joystickID)
	{
		HeroIndex = heroIndex;
		this.joystickID = joystickID;
	}

	public override void LinkKeyBindings(Data.KeybindingTypeId keybindingType)
	{
		base.KeybindingType = Data.KeybindingTypeId2Object(keybindingType);
		nativeSlot = -1;
		if (WiiUControllerInput.IsWiiU && keybindingType >= Data.KeybindingTypeId.PS4_CONTROLLER1 && keybindingType <= Data.KeybindingTypeId.PS4_CONTROLLER4)
		{
			nativeSlot = (int)(keybindingType - Data.KeybindingTypeId.PS4_CONTROLLER1);
		}
		shootAxisInit = false;
		grenadeAxisInit = false;
	}

	public override bool PressedStart()
	{
		if (HasNativePad)
		{
			return NativePad.Triggered(WiiUControllerInput.PadButton.Plus);
		}
		key1 = base.KeybindingType.GetAction(11);
		if (cInput.IsKeyDefined(key1))
		{
			bool keyDown = cInput.GetKeyDown(key1);
			if (keyDown && RumbleTimer > 0f)
			{
				StopRumble();
			}
			return keyDown;
		}
		return false;
	}

	public override bool PressedBack()
	{
		if (HasNativePad)
		{
			return NativePad.Triggered(WiiUControllerInput.PadButton.B);
		}
		key1 = base.KeybindingType.GetAction(12);
		if (cInput.IsKeyDefined(key1))
		{
			return cInput.GetKeyDown(key1);
		}
		return false;
	}

	public override bool PressedJoinBtn()
	{
		if (HasNativePad)
		{
			return NativePad.Triggered(WiiUControllerInput.PadButton.A);
		}
		key1 = base.KeybindingType.GetAction(2);
		if (cInput.IsKeyDefined(key1))
		{
			return cInput.GetKeyDown(key1);
		}
		return false;
	}

	private void InitAxisesOnce()
	{
		key1 = base.KeybindingType.GetAction(0);
		key2 = base.KeybindingType.GetAction(1);
		if (cInput.IsKeyDefined(key1) && cInput.IsKeyDefined(key2))
		{
			horizontalAxisName = "Horizontal_" + base.KeybindingType.Name;
			cInput.SetAxis(horizontalAxisName, key1, key2);
			verticalAxisName = "Vertical_" + base.KeybindingType.Name;
			cInput.SetAxis(verticalAxisName, base.KeybindingType.GetAction(3), base.KeybindingType.GetAction(13));
		}
	}

	private void UpdateWeaponCycle(bool pressedNext, bool pressedPrevious)
	{
		NextWeaponIndexStep = 0;
		if (pressedNext)
		{
			if (weaponUpDuration == 0f)
			{
				NextWeaponIndexStep = 1;
			}
			else if (weaponUpDuration + Time.deltaTime >= 0.7f)
			{
				NextWeaponIndexStep = (int)((weaponUpDuration + Time.deltaTime - 0.7f) / 0.3f) - (int)((weaponUpDuration - 0.7f) / 0.3f);
			}
			weaponUpDuration += Time.deltaTime;
		}
		else
		{
			weaponUpDuration = 0f;
		}
		if (pressedPrevious)
		{
			if (weaponDownDuration == 0f)
			{
				NextWeaponIndexStep = -1;
			}
			else if (weaponDownDuration + Time.deltaTime >= 0.7f)
			{
				NextWeaponIndexStep = -(int)((weaponDownDuration + Time.deltaTime - 0.7f) / 0.3f) + (int)((weaponDownDuration - 0.7f) / 0.3f);
			}
			weaponDownDuration += Time.deltaTime;
		}
		else
		{
			weaponDownDuration = 0f;
		}
	}

	private void UpdateGrenadeCycle(bool pressedNext, bool pressedPrevious)
	{
		NextThrowableWeaponIndexStep = 0;
		if (pressedNext)
		{
			if (grenadeUpDuration == 0f)
			{
				NextThrowableWeaponIndexStep = 1;
			}
			else if (grenadeUpDuration + Time.deltaTime >= 0.7f)
			{
				NextThrowableWeaponIndexStep = (int)((grenadeUpDuration + Time.deltaTime - 0.7f) / 0.3f) - (int)((grenadeUpDuration - 0.7f) / 0.3f);
			}
			grenadeUpDuration += Time.deltaTime;
		}
		else
		{
			grenadeUpDuration = 0f;
		}
		if (pressedPrevious)
		{
			if (grenadeDownDuration == 0f)
			{
				NextThrowableWeaponIndexStep = -1;
			}
			else if (grenadeDownDuration + Time.deltaTime >= 0.7f)
			{
				NextThrowableWeaponIndexStep = -(int)((grenadeDownDuration + Time.deltaTime - 0.7f) / 0.3f) + (int)((grenadeDownDuration - 0.7f) / 0.3f);
			}
			grenadeDownDuration += Time.deltaTime;
		}
		else
		{
			grenadeDownDuration = 0f;
		}
	}

	public override void Update()
	{
		base.Update();
#if UNITY_PS4
		PS4Input.GetPadControllerInformation((int)joystickID, out touchpixelDensity, out touchResolutionX, out touchResolutionY, out analogDeadZoneLeft, out analogDeadZoneright, out connectionType);
#endif
		if (WiiUControllerInput.IsWiiU && nativeSlot >= 0)
		{
			UpdateNative();
			return;
		}
		if (horizontalAxisName.Length == 0)
		{
			InitAxisesOnce();
		}
		if (cInput.IsAxisDefined(horizontalAxisName))
		{
			base.HorizontalMovement = Mathf.Clamp(GetAxisWithDeadZone(cInput.GetAxisRaw(horizontalAxisName), horizontalDeadzone) + DPadLeftRightInput(), -1f, 1f);
		}
		key1 = base.KeybindingType.GetAction(2);
		if (cInput.IsKeyDefined(key1))
		{
			if (ignoreJoinButton)
			{
				base.WantToJump = false;
				bool flag = (base.WantToJump = ((!base.WantToJump) ? cInput.GetKeyDown(key1) : cInput.GetKey(key1)));
				ignoreJoinButton = flag;
			}
			else
			{
				base.WantToJump = ((!base.WantToJump) ? cInput.GetKeyDown(key1) : cInput.GetKey(key1));
			}
			base.WantToAscend = cInput.GetKey(key1);
		}
		if (cInput.IsAxisDefined(verticalAxisName))
		{
			base.WantToCrouch = Mathf.Clamp(GetAxisWithDeadZone(cInput.GetAxisRaw(verticalAxisName), verticalDeadzone), -1f, 1f) < -0.5f || DPadUpDownInput() < -0.5f;
		}
		int index = 4;
		key1 = base.KeybindingType.GetAction(index);
		base.WantToAttack = false;
		if (cInput.IsKeyDefined(key1))
		{
			if (!shootAxisInit && cInput.GetKeyDown(key1))
			{
				shootAxisInit = true;
			}
			if (shootAxisInit)
			{
				base.WantToAttack = cInput.GetKey(key1);
			}
		}
		key1 = base.KeybindingType.GetAction(5);
		if (cInput.IsKeyDefined(key1))
		{
			base.WantToKick = cInput.GetKeyDown(key1);
		}
		int index2 = 6;
		key1 = base.KeybindingType.GetAction(index2);
		if (cInput.IsKeyDefined(key1))
		{
			base.WantToReload = cInput.GetKeyDown(key1);
		}
		int index3 = 7;
		string action = base.KeybindingType.GetAction(index3);
		if (cInput.IsKeyDefined(action))
		{
			if (!grenadeAxisInit && cInput.GetKeyDown(action))
			{
				grenadeAxisInit = true;
			}
			if (grenadeAxisInit)
			{
				base.WantToGrenade = cInput.GetKeyDown(action);
			}
		}
		key1 = base.KeybindingType.GetAction(8);
		key2 = base.KeybindingType.GetAction(9);
		if (cInput.IsKeyDefined(key1) && cInput.IsKeyDefined(key2))
		{
			NextWeaponIndexStep = 0;
			if (cInput.GetKeyDown(key2))
			{
				NextWeaponIndexStep = 1;
			}
			else if (cInput.GetKeyDown(key1))
			{
				NextWeaponIndexStep = -1;
			}
		}
		int index4 = 10;
		string action2 = base.KeybindingType.GetAction(index4);
		if (cInput.IsKeyDefined(action2))
		{
			base.WantToMolotov = cInput.GetKeyDown(action2);
		}
		base.WantToIncreaseThrowRange = cInput.GetKey(action) || cInput.GetKey(action2);
		if (RumbleTimer > 0f)
		{
			if (SettingsSave.vibrationEnabled)
			{
				RumbleBehaviour();
			}
			else
			{
				StopRumble();
			}
		}
	}

	private void UpdateNative()
	{
		WiiUControllerInput.PadState pad = NativePad;
		if (!pad.connected)
		{
			if (RumbleTimer > 0f)
			{
				StopRumble();
			}
			base.HorizontalMovement = 0f;
			base.WantToJump = false;
			base.WantToAscend = false;
			base.WantToCrouch = false;
			base.WantToAttack = false;
			base.WantToKick = false;
			base.WantToReload = false;
			base.WantToGrenade = false;
			base.WantToMolotov = false;
			base.WantToIncreaseThrowRange = false;
			NextWeaponIndexStep = 0;
			return;
		}
		base.HorizontalMovement = GetAxisWithDeadZone(pad.leftStick.x, horizontalDeadzone);
		bool jumpHeld = pad.Held(WiiUControllerInput.PadButton.A);
		bool jumpDown = pad.Triggered(WiiUControllerInput.PadButton.A);
		if (ignoreJoinButton)
		{
			base.WantToJump = false;
			bool flag = base.WantToJump = jumpDown;
			ignoreJoinButton = flag;
		}
		else
		{
			base.WantToJump = ((!base.WantToJump) ? jumpDown : jumpHeld);
		}
		base.WantToAscend = jumpHeld;
		base.WantToCrouch = pad.leftStick.y < -verticalDeadzone;
		base.WantToAttack = pad.Held(WiiUControllerInput.PadButton.ZR);
		base.WantToKick = pad.Triggered(WiiUControllerInput.PadButton.B);
		base.WantToReload = pad.Triggered(WiiUControllerInput.PadButton.R);
		base.WantToGrenade = pad.Triggered(WiiUControllerInput.PadButton.ZL);
		NextWeaponIndexStep = 0;
		if (pad.Triggered(WiiUControllerInput.PadButton.Y))
		{
			NextWeaponIndexStep = 1;
		}
		else if (pad.Triggered(WiiUControllerInput.PadButton.X))
		{
			NextWeaponIndexStep = -1;
		}
		base.WantToMolotov = pad.Triggered(WiiUControllerInput.PadButton.L);
		base.WantToIncreaseThrowRange = pad.Held(WiiUControllerInput.PadButton.ZL) || pad.Held(WiiUControllerInput.PadButton.L);
		if (RumbleTimer > 0f)
		{
			if (SettingsSave.vibrationEnabled)
			{
				RumbleBehaviour();
			}
			else
			{
				StopRumble();
			}
		}
	}

	public float GetAxisWithDeadZone(float input, float deadZone)
	{
		if (Mathf.Abs(input) < deadZone)
		{
			input = 0f;
		}
		return input;
	}

	public float DPadLeftRightInput()
	{
		if (HasNativePad)
		{
			return 0f;
		}
		return ((!cInput.GetKey(base.KeybindingType.GetAction(14))) ? 0f : (-1f)) + ((!cInput.GetKey(base.KeybindingType.GetAction(15))) ? 0f : 1f);
	}

	public float DPadUpDownInput()
	{
		if (HasNativePad)
		{
			return 0f;
		}
		return ((!cInput.GetKey(base.KeybindingType.GetAction(16))) ? 0f : 1f) + (float)(cInput.GetKey(base.KeybindingType.GetAction(17)) ? (-1) : 0);
	}

	protected override void UpdateCheats()
	{
		base.UpdateCheats();
		if (HasNativePad)
		{
			WiiUControllerInput.PadState pad = NativePad;
			base.WantAllWeapons = pad.Held(WiiUControllerInput.PadButton.ZR) && pad.Held(WiiUControllerInput.PadButton.ZL) && pad.Held(WiiUControllerInput.PadButton.X) && pad.Held(WiiUControllerInput.PadButton.Y);
			return;
		}
		if (cInput.GetKey(base.KeybindingType.GetAction(7)) && cInput.GetKey(base.KeybindingType.GetAction(10)) && cInput.GetKey(base.KeybindingType.GetAction(6)) && cInput.GetKeyDown(base.KeybindingType.GetAction(4)))
		{
			base.WantAllWeapons = true;
		}
		else
		{
			base.WantAllWeapons = false;
		}
	}

	private float CurrentRumbleLevel()
	{
		if (RumbleTimer <= 0f || rumbleDuration <= 0f)
		{
			return 0f;
		}
		float fade = Mathf.Clamp01(RumbleTimer / rumbleDuration);
		return rumbleStrength * fade;
	}

	public void SetRumble(float force)
	{
		if (!SettingsSave.vibrationEnabled)
		{
			return;
		}
		float strength = Mathf.Clamp01(force);
		if (strength <= 0.01f)
		{
			return;
		}
		if (strength < CurrentRumbleLevel())
		{
			return;
		}
		rumbleStrength = strength;
		rumbleDuration = 0.08f + 0.4f * strength;
		RumbleTimer = rumbleDuration;
		OutputRumble(strength);
	}

	private void RumbleBehaviour()
	{
		RumbleTimer = Mathf.Clamp(RumbleTimer - Time.unscaledDeltaTime, 0f, float.PositiveInfinity);
		if (RumbleTimer <= 0f)
		{
			StopRumble();
			return;
		}
		OutputRumble(CurrentRumbleLevel());
	}

	private void OutputRumble(float level)
	{
		int largeMotor = Mathf.RoundToInt(Mathf.Clamp01(level * 0.6f) * 255f);
		int smallMotor = Mathf.RoundToInt(Mathf.Clamp01(level) * 255f);
#if UNITY_PS4
		PS4Input.PadSetVibration((int)joystickID, largeMotor, smallMotor);
#endif
		if (WiiUControllerInput.IsWiiU && nativeSlot >= 0)
		{
			WiiUControllerInput.SetRumble(nativeSlot, level);
		}
	}

	public void StopRumble()
	{
		RumbleTimer = 0f;
		rumbleStrength = 0f;
#if UNITY_PS4
		PS4Input.PadSetVibration((int)joystickID, 0, 0);
#endif
		if (WiiUControllerInput.IsWiiU && nativeSlot >= 0)
		{
			WiiUControllerInput.StopRumble(nativeSlot);
		}
	}

	public override void IgnoreJoinButton()
	{
		ignoreJoinButton = true;
	}
}
