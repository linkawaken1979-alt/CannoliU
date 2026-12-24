#if UNITY_PS4
using System.Text;
using Sony.NP;
using UnityEngine;
using UnityEngine.PS4;

public class PS4ProfileManager
{
	public static class Input
	{
		public static bool GetFirstUsedJoystickID(out uint joystickID)
		{
			joystickID = 99999u;
			PS4UserController controller;
			if (GetFirstUsedPS4Controller(out controller))
			{
				joystickID = controller.JoyStickID;
				return true;
			}
			return false;
		}

		public static bool GetFirstUsedPS4Controller(out PS4UserController controller)
		{
			controller = null;
			if (firstUsedController != null)
			{
				OnScreenLog.Add("| PS4ProfileManager - Input - GetFirstUsedPS4Controller() | joystickID - " + firstUsedController.JoyStickID + " | userID - " + firstUsedController.Info.userId);
				controller = firstUsedController;
				return true;
			}
			return false;
		}

		public static bool IsKeyDown(int actionID)
		{
			firstUsedController = null;
			for (int i = 0; i < 4; i++)
			{
				PS4UserController controller;
				if (Instance.HasUserController(i, out controller))
				{
					string action = controller.GetKeyBindings().GetAction(actionID);
					if (cInput.IsKeyDefined(action) && cInput.GetKeyDown(action))
					{
						firstUsedController = controller;
						return true;
					}
				}
			}
			return false;
		}
	}

	public delegate void OnUserStateChanged(int userID, bool signedin);

	public delegate void OnJoystickStateChanged(uint joystickID, bool connected);

	public delegate void OnConstrainedModeChanged(bool active);

	private static PS4ProfileManager instance;

	private bool constrained;

	private PS4UserController[] controllers = new PS4UserController[4];

	private bool npInitialised;

	private static PS4UserController firstUsedController;

	public static PS4ProfileManager Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new PS4ProfileManager();
			}
			return instance;
		}
	}

	public event OnUserStateChanged onUserStateChanged;

	public event OnJoystickStateChanged onJoystickStateChanged;

	public event OnConstrainedModeChanged onConstrainedModeChanged;

	private PS4ProfileManager()
	{
	}

	public void Init()
	{
		if (Application.platform != RuntimePlatform.PS4)
		{
			return;
		}
		for (int i = 0; i < 4; i++)
		{
			if (PS4Input.PadIsConnected(i))
			{
				OnScreenLog.Add("PS4ProfileManager : Init() - Controller " + i + " connected");
				controllers[i] = new PS4UserController((uint)i, PS4Input.PadGetUsersDetails(i));
			}
			else
			{
				controllers[i] = null;
			}
		}
		Main.OnNPInitialized += OnNPInitialized;
		Main.enableInternalLogging = true;
		Main.OnLog += OnLog;
		Main.OnLogWarning += OnLogWarning;
		Main.OnLogError += OnLogError;
		PS4Input.OnUserServiceEvent = (uint eventtype, uint userid) =>
		{
			int num = 1;
			if (eventtype == num)
			{
				User.LogOutUser((int)userid);
			}
		};
		Sony.NP.System.OnConnectionUp += OnConnectionUp;
		Sony.NP.System.OnConnectionDown += OnConnectionDown;
		Sony.NP.System.OnSysResume += OnSysResume;
		Sony.NP.System.OnSysNpMessageArrived += OnSomeEvent;
		Sony.NP.System.OnSysStorePurchase += OnSomeEvent;
		Sony.NP.System.OnSysStoreRedemption += OnSomeEvent;
		Sony.NP.System.OnSysEvent += OnSomeEvent;
		User.OnSignedIn += OnSignedIn;
		User.OnSignedOut += OnSignedOut;
		User.OnSignInError += OnSignInError;
		User.OnGotUserProfile += OnUserGotProfile;
		User.OnUserProfileError += OnUserProfileError;
		int kNpToolkitCreate_CacheTrophyIcons = Main.kNpToolkitCreate_CacheTrophyIcons;
		Main.Initialize(kNpToolkitCreate_CacheTrophyIcons);
	}

	public bool HasUserController(int padIndex, out PS4UserController controller)
	{
		controller = null;
		if (controllers[padIndex] != null)
		{
			controller = controllers[padIndex];
			return true;
		}
		return false;
	}

	public void Update()
	{
		if (Application.platform != RuntimePlatform.PS4)
		{
			return;
		}
		bool isInBackgroundExecution = Utility.isInBackgroundExecution;
		if (isInBackgroundExecution != constrained)
		{
			constrained = isInBackgroundExecution;
			if (onConstrainedModeChanged != null)
			{
				onConstrainedModeChanged(isInBackgroundExecution);
			}
			OnScreenLog.Add("PS4ProfileManager : Update() - Application focus changed : " + ((!isInBackgroundExecution) ? "Game focused" : "PS4 Interface"));
		}
		if (isInBackgroundExecution)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < 4; i++)
		{
			if (!PS4Input.PadIsConnected(i) && controllers[i] != null)
			{
				OnScreenLog.Add("PS4ProfileManager : Update() - Pad " + i + " removed");
				if (onJoystickStateChanged != null)
				{
					onJoystickStateChanged((uint)i, false);
				}
				if (firstUsedController == controllers[i])
				{
					firstUsedController = null;
				}
				controllers[i] = null;
				flag = true;
			}
		}
		if (!flag)
		{
			for (int j = 0; j < 4; j++)
			{
				if (PS4Input.PadIsConnected(j) && controllers[j] == null)
				{
					OnScreenLog.Add("PS4ProfileManager : Update() - Pad " + j + " created and cached");
					PS4Input.LoggedInUser userDetail = PS4Input.PadGetUsersDetails(j);
					controllers[j] = new PS4UserController((uint)j, userDetail);
					if (onJoystickStateChanged != null)
					{
						onJoystickStateChanged((uint)j, true);
					}
				}
			}
		}
		else
		{
			OnScreenLog.Add("PS4ProfileManager : Update() - Skipped adding because controller disconnect");
		}
		Main.Update();
	}

	private void OnNPInitialized(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("PS4ProfileManager - OnNPInitialized : " + msg.Text);
		npInitialised = true;
		PS4AchievementManager.Instance.Init();
		User.SignIn();
	}

	private void OnLog(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("PS4ProfileManager - Log : " + msg.Text);
	}

	private void OnLogWarning(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("PS4ProfileManager - Log Warning : " + msg.Text);
	}

	private void OnLogError(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("PS4ProfileManager - Log Error : " + msg.Text);
	}

	private void OnSomeEvent(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("PS4ProfileManager - Event: " + msg.type);
	}

	private void OnSysResume(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("PS4ProfileManager - System resumed : " + msg.type);
	}

	private void OnConnectionUp(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("PS4ProfileManager - Connection Up");
	}

	private void OnConnectionDown(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("PS4ProfileManager - Connection Down");
		ResultCode result = default(ResultCode);
		Sony.NP.System.GetLastConnectionError(out result);
		OnScreenLog.Add(string.Concat("Reason: ", result.lastError, ", sce error 0x", result.lastErrorSCE.ToString("X8")));
	}

	private void OnSignedIn(Messages.PluginMessage msg)
	{
		int currentUserId = User.GetCurrentUserId();
		OnScreenLog.Add("PS4ProfileManager - User Signed In - ID " + currentUserId);
		ResultCode result = default(ResultCode);
		User.GetLastSignInError(out result);
		if (result.lastError == ErrorCode.NP_SIGNED_IN_FLIGHT_MODE)
		{
			OnScreenLog.Add("INFO: Signed in but flight mode is on");
		}
		else if (result.lastError != ErrorCode.NP_OK)
		{
			OnScreenLog.Add(string.Concat("Error: ", result.className, ": ", result.lastError, ", sce error 0x", result.lastErrorSCE.ToString("X8")));
		}
		PS4SaveDataManager.Instance.Load();
	}

	private void OnSignedOut(Messages.PluginMessage msg)
	{
		int currentUserId = User.GetCurrentUserId();
		OnScreenLog.Add("PS4ProfileManager - User Signed Out - ID " + currentUserId);
	}

	private void OnSignInError(Messages.PluginMessage msg)
	{
		ResultCode result = default(ResultCode);
		User.GetLastSignInError(out result);
		OnScreenLog.Add(string.Concat("OnSignInError ", result.className, ": ", result.lastError, ", sce error 0x", result.lastErrorSCE.ToString("X8")));
	}

	private void OnUserGotProfile(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("PS4ProfileManager - Got User Profile: " + User.GetCachedUserProfile().onlineID);
	}

	private void OnGotRemoteUserNpID(Messages.PluginMessage msg)
	{
		byte[] cachedRemoteUserNpID = User.GetCachedRemoteUserNpID();
		string text = Encoding.Default.GetString(cachedRemoteUserNpID);
		OnScreenLog.Add("PS4ProfileManager - Got Remote User NpID: " + text);
	}

	private void OnGotRemoteUserProfile(Messages.PluginMessage msg)
	{
		User.RemoteUserProfile cachedRemoteUserProfile = User.GetCachedRemoteUserProfile();
		OnScreenLog.Add("PS4ProfileManager - Got Remote User Profile");
		OnScreenLog.Add(" OnlineID: " + cachedRemoteUserProfile.onlineID);
		string text = Encoding.Default.GetString(cachedRemoteUserProfile.npID);
		OnScreenLog.Add(" NpID: " + text);
		OnScreenLog.Add(" Avatar URL: " + cachedRemoteUserProfile.avatarURL);
		OnScreenLog.Add(" Country Code: " + cachedRemoteUserProfile.countryCode);
		OnScreenLog.Add(" Language: " + cachedRemoteUserProfile.language);
		OnScreenLog.Add(" FirstName: " + cachedRemoteUserProfile.firstName);
		OnScreenLog.Add(" MiddleName: " + cachedRemoteUserProfile.middleName);
		OnScreenLog.Add(" LastName: " + cachedRemoteUserProfile.lastName);
		OnScreenLog.Add(" ProfilePictureUrl: " + cachedRemoteUserProfile.profilePictureUrl);
	}

	private void OnUserProfileError(Messages.PluginMessage msg)
	{
		ResultCode result = default(ResultCode);
		User.GetLastUserProfileError(out result);
		OnScreenLog.Add(string.Concat(result.className, ": ", result.lastError, ", sce error 0x", result.lastErrorSCE.ToString("X8")));
	}
}

#else
public class PS4ProfileManager
{
	public static class Input
	{
		public static bool GetFirstUsedJoystickID(out uint joystickID)
		{
			joystickID = 99999u;
			return false;
		}

		public static bool GetFirstUsedPS4Controller(out PS4UserController controller)
		{
			controller = null;
			return false;
		}

		public static bool IsKeyDown(int actionID)
		{
			return false;
		}
	}

	public delegate void OnUserStateChanged(int userID, bool signedin);

	public delegate void OnJoystickStateChanged(uint joystickID, bool connected);

	public delegate void OnConstrainedModeChanged(bool active);

	private static PS4ProfileManager instance;

	public static PS4ProfileManager Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new PS4ProfileManager();
			}
			return instance;
		}
	}

	public event OnUserStateChanged onUserStateChanged;

	public event OnJoystickStateChanged onJoystickStateChanged;

	public event OnConstrainedModeChanged onConstrainedModeChanged;

	private PS4ProfileManager()
	{
	}

	public void Init()
	{
	}

	public bool HasUserController(int padIndex, out PS4UserController controller)
	{
		controller = null;
		return false;
	}

	public void Update()
	{
	}
}
#endif
