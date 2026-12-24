using System;

public class KeybindingType
{
	public enum KeyboardKeyTypes
	{
		MoveLeft = 0,
		MoveRight = 1,
		Jump = 2,
		Crouch = 3,
		Shoot = 4,
		Kick = 5,
		Reload = 6,
		Grenade = 7,
		Molotov = 8,
		PreviousWeapon = 9,
		NextWeapon = 10,
		Pause = 11,
		Back = 12,
		Weapon1 = 13,
		Weapon2 = 14,
		Weapon3 = 15,
		Weapon4 = 16,
		Weapon5 = 17,
		Weapon6 = 18,
		Weapon7 = 19,
		Weapon8 = 20,
		Weapon9 = 21
	}

	public enum ControllerKeyTypes
	{
		MoveLeft = 0,
		MoveRight = 1,
		Jump = 2,
		Crouch = 3,
		Shoot = 4,
		Kick = 5,
		Reload = 6,
		Grenade = 7,
		PreviousWeapon = 8,
		NextWeapon = 9,
		Molotov = 10,
		Pause = 11,
		Back = 12,
		Crouch_Inverse = 13,
		DpadLeft = 14,
		DpadRight = 15,
		DpadUp = 16,
		DpadDown = 17
	}

	public enum ControllerObjectType
	{
		ConsoleController = 0,
		Keyboard = 1
	}

	public string Name { get; private set; }

	public string Prefix { get; private set; }

	public ActionDefaultKeyLink[] ActionDefaultKeyLinks { get; private set; }

	public ControllerObjectType controllerObjectType { get; private set; }

	public string NameCode { get; private set; }

	public int Number { get; private set; }

	public int PauseBtnIndex
	{
		get
		{
			if (ActionDefaultKeyLinks.Length == Enum.GetNames(typeof(ControllerKeyTypes)).Length)
			{
				return 11;
			}
			if (ActionDefaultKeyLinks.Length == Enum.GetNames(typeof(KeyboardKeyTypes)).Length)
			{
				return 11;
			}
			return -1;
		}
	}

	public int BackBtnIndex
	{
		get
		{
			if (ActionDefaultKeyLinks.Length == Enum.GetNames(typeof(ControllerKeyTypes)).Length)
			{
				return 12;
			}
			if (ActionDefaultKeyLinks.Length == Enum.GetNames(typeof(KeyboardKeyTypes)).Length)
			{
				return 12;
			}
			return -1;
		}
	}

	public KeybindingType(string name, string prefix, ActionDefaultKeyLink[] actionDefaultKeyLinks, string nameCode, int number = 1, ControllerObjectType controllerObjectType = ControllerObjectType.ConsoleController)
	{
		Name = name;
		Prefix = prefix;
		ActionDefaultKeyLinks = actionDefaultKeyLinks;
		NameCode = nameCode;
		Number = number;
		this.controllerObjectType = controllerObjectType;
	}

	public void ResetToDefault()
	{
		for (int i = 0; i < ActionDefaultKeyLinks.Length; i++)
		{
			if (!cInput.IsKeyDefined(ActionDefaultKeyLinks[i].Action))
			{
				cInput.SetKey(ActionDefaultKeyLinks[i].Action, ActionDefaultKeyLinks[i].DefaultKey);
			}
			else
			{
				cInput.ChangeKey(ActionDefaultKeyLinks[i].Action, ActionDefaultKeyLinks[i].DefaultKey);
			}
		}
	}

	public void RegisterDefaultsIfMissing()
	{
		for (int i = 0; i < ActionDefaultKeyLinks.Length; i++)
		{
			if (!cInput.IsKeyDefined(ActionDefaultKeyLinks[i].Action))
			{
				cInput.SetKey(ActionDefaultKeyLinks[i].Action, ActionDefaultKeyLinks[i].DefaultKey);
			}
		}
	}

	public string GetAction(int index)
	{
		if (index == -1 || index > ActionDefaultKeyLinks.Length - 1)
		{
			return string.Empty;
		}
		return ActionDefaultKeyLinks[index].Action;
	}

	public string GetPauseBtnAction()
	{
		return GetAction(PauseBtnIndex);
	}

	public string GetBackBtnAction()
	{
		return GetAction(BackBtnIndex);
	}

	public string GetDefaultKey(int index)
	{
		return ActionDefaultKeyLinks[index].DefaultKey;
	}
}
