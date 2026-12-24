using System;
using System.Collections.Generic;
using UnityEngine;

public class UserControllerManager
{
	public delegate void UserStateChangedEvent(int userID, bool signedin);

	public delegate void JoystickStateChangedEvent(uint joystickID, bool connected);

	public delegate bool JoystickTakeOver(uint oldJoystickID, uint newJoystickID, int newUser);

	public delegate void SimpleEvent();

	private static UserControllerManager instance;

	public static UserControllerManager Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new UserControllerManager();
			}
			return instance;
		}
	}

	public List<UserControllerSettings> pairedUserControllerList { get; private set; }

	public event UserStateChangedEvent OnUserStateChanged = delegate
	{
	};

	public event JoystickStateChangedEvent OnJoystickStateChanged = delegate
	{
	};

	public event JoystickTakeOver OnJoystickTakeOver;

	public event SimpleEvent OnMainUserChanged;

	protected UserControllerManager()
	{
		pairedUserControllerList = new List<UserControllerSettings>();
		PS4ProfileManager.Instance.onJoystickStateChanged += JoystickStateChanged;
		PS4ProfileManager.Instance.onUserStateChanged += UserStateChanged;
	}

	public void AddUser(int userID, uint joystickID, int heroTypeIndex, int heroIndex)
	{
		pairedUserControllerList.Add(new UserControllerSettings(userID, joystickID, heroTypeIndex, heroIndex));
	}

	public int GetListItemForJoystickID(uint joystickID)
	{
		for (int i = 0; i < pairedUserControllerList.Count; i++)
		{
			if (pairedUserControllerList[i].joystickID == joystickID)
			{
				return i;
			}
		}
		return -1;
	}

	public void RemoveUserWithID(int userID)
	{
		UserControllerSettings item = pairedUserControllerList.Find((UserControllerSettings u) => u.userID == userID);
		if (pairedUserControllerList.Remove(item))
		{
			Debug.Log("Removed User With ID " + userID);
		}
		else
		{
			Debug.Log("RemoveUserWithID failed userID:" + userID);
		}
	}

	public void UpdateJoystickForUserWithID(int userID, uint joystickID)
	{
		try
		{
			pairedUserControllerList.Find((UserControllerSettings u) => u.userID == userID).joystickID = joystickID;
		}
		catch (Exception message)
		{
			Debug.Log(message);
		}
	}

	public bool TakeOverFirstFoundDisconnectedController(uint newJoystick, int newUser)
	{
		UserControllerSettings userControllerSettings = null;
		for (int i = 0; i < pairedUserControllerList.Count; i++)
		{
			if (pairedUserControllerList[i].ControllerDisconnected)
			{
				userControllerSettings = pairedUserControllerList[i];
				break;
			}
		}
		if (userControllerSettings != null)
		{
			foreach (Hero hero in LevelGameState.Instance.Heroes)
			{
				if (hero.HeroIndex == userControllerSettings.heroIndex)
				{
					Debug.Log("UserControllerManager - Updated setting with new joystickID and userID and linked hero console controller to new joystick ");
					uint joystickID = userControllerSettings.joystickID;
					userControllerSettings.joystickID = newJoystick;
					userControllerSettings.userID = newUser;
					userControllerSettings.ControllerDisconnected = false;
					userControllerSettings.KeybindingsUpdateRequired = true;
					hero.TakeOverHeroWithKeyBindingIndex((int)userControllerSettings.joystickID);
					if (OnJoystickTakeOver != null)
					{
						OnJoystickTakeOver(joystickID, newJoystick, newUser);
					}
					return true;
				}
			}
		}
		else
		{
			Debug.Log("UserControllerManager - Tried to update old setting, but no hero index found");
		}
		return false;
	}

	public int GetPairedUserIDForjoystickID(uint joystickID)
	{
		for (int i = 0; i < pairedUserControllerList.Count; i++)
		{
			if (pairedUserControllerList[i].joystickID == joystickID)
			{
				return pairedUserControllerList[i].userID;
			}
		}
		return -1;
	}

	public uint GetPairedJoystickIDForUserID(int userID)
	{
		for (int i = 0; i < pairedUserControllerList.Count; i++)
		{
			if (pairedUserControllerList[i].userID == userID)
			{
				return pairedUserControllerList[i].joystickID;
			}
		}
		return 99999u;
	}

	public bool GetDisconnectedJoystickID(out uint joystickID)
	{
		joystickID = 0u;
		for (int i = 0; i < pairedUserControllerList.Count; i++)
		{
			if (pairedUserControllerList[i].ControllerDisconnected)
			{
				joystickID = pairedUserControllerList[i].joystickID;
				return true;
			}
		}
		return false;
	}

	public int GetNewUserControllerSettingsIndex()
	{
		for (int i = 0; i < pairedUserControllerList.Count; i++)
		{
			if (pairedUserControllerList[i].KeybindingsUpdateRequired)
			{
				return i;
			}
		}
		return -1;
	}

	public bool AllJoysticksConnected()
	{
		foreach (UserControllerSettings pairedUserController in pairedUserControllerList)
		{
			if (pairedUserController.ControllerDisconnected)
			{
				return false;
			}
		}
		return true;
	}

	public int GetHeroTypeIndexForJoystickID(int joystickID)
	{
		for (int i = 0; i < pairedUserControllerList.Count; i++)
		{
			if (pairedUserControllerList[i].joystickID == joystickID)
			{
				return pairedUserControllerList[i].heroTypeIndex;
			}
		}
		return -1;
	}

	public int GetHeroIndexForJoystickID(int joystickID)
	{
		for (int i = 0; i < pairedUserControllerList.Count; i++)
		{
			if (pairedUserControllerList[i].joystickID == joystickID)
			{
				return pairedUserControllerList[i].heroIndex;
			}
		}
		return -1;
	}

	public string GetUsernameForJoystickID(int joystickID)
	{
		for (int i = 0; i < pairedUserControllerList.Count; i++)
		{
			PS4UserController controller;
			if (pairedUserControllerList[i].joystickID == joystickID && PS4ProfileManager.Instance.HasUserController((int)pairedUserControllerList[i].joystickID, out controller))
			{
				return controller.Info.userName;
			}
		}
		for (int j = 0; j < 4; j++)
		{
			PlayerContainer container = PlayerContainerManager.Instance.GetContainerByID(j);
			if (container != null && container.Occupied && !container.IsAI && container.JoystickID == (uint)joystickID && !string.IsNullOrEmpty(container.UserName))
			{
				return container.UserName;
			}
		}
		return "NO USERNAME FOR INDEX " + joystickID;
	}

	public string GetUsernameForHeroIndex(int heroIndex)
	{
		for (int i = 0; i < pairedUserControllerList.Count; i++)
		{
			PS4UserController controller;
			if (pairedUserControllerList[i].heroIndex == heroIndex && PS4ProfileManager.Instance.HasUserController((int)pairedUserControllerList[i].joystickID, out controller))
			{
				return controller.Info.userName;
			}
		}
		for (int j = 0; j < 4; j++)
		{
			PlayerContainer container = PlayerContainerManager.Instance.GetContainerByID(j);
			if (container != null && container.Occupied && !container.IsAI && container.HeroIndex == heroIndex && !string.IsNullOrEmpty(container.UserName))
			{
				return container.UserName;
			}
		}
		return "NO USERNAME FOR INDEX " + heroIndex;
	}

	public int GetUserIDForHeroIndex(int heroIndex)
	{
		for (int i = 0; i < pairedUserControllerList.Count; i++)
		{
			if (pairedUserControllerList[i].heroIndex == heroIndex)
			{
				return pairedUserControllerList[i].userID;
			}
		}
		return -1;
	}

	public void ClearPairedUsersList()
	{
		pairedUserControllerList.Clear();
	}

	public UserControllerSettings GetUserControllerSetting(int listIndex)
	{
		if (listIndex < pairedUserControllerList.Count)
		{
			return pairedUserControllerList[listIndex];
		}
		return null;
	}

	private void UserStateChanged(int userID, bool signedIn)
	{
		OnUserStateChanged(userID, signedIn);
	}

	private void JoystickStateChanged(uint joystickID, bool connected)
	{
		for (int i = 0; i < pairedUserControllerList.Count; i++)
		{
			if (pairedUserControllerList[i].joystickID == joystickID)
			{
				pairedUserControllerList[i].ControllerDisconnected = !connected;
			}
		}
		OnJoystickStateChanged(joystickID, connected);
	}

	private void MainUserChanged()
	{
		if (OnMainUserChanged != null)
		{
			OnMainUserChanged();
		}
	}
}
