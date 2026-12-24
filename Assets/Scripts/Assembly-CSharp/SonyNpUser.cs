#if UNITY_PS4
using System.Text;
using Sony.NP;
using UnityEngine.PS4;

public class SonyNpUser : IScreen
{
	private MenuLayout menuUser;

	private string remoteOnlineID = "Q-ZLqkCtBK-GB-EN";

	private byte[] remoteNpID;

	private string[] sUserColors = new string[4] { "BLUE", "RED", "GREEN", "PINK" };

	public SonyNpUser()
	{
		Initialize();
	}

	public MenuLayout GetMenu()
	{
		return menuUser;
	}

	public void OnEnter()
	{
	}

	public void OnExit()
	{
	}

	public void Process(MenuStack stack)
	{
		MenuUser(stack);
	}

	public void Initialize()
	{
		menuUser = new MenuLayout(this, 720, 34);
		User.OnGotUserProfile += OnUserGotProfile;
		User.OnGotRemoteUserNpID += OnGotRemoteUserNpID;
		User.OnGotRemoteUserProfile += OnGotRemoteUserProfile;
		User.OnUserProfileError += OnUserProfileError;
	}

	public void MenuUser(MenuStack menuStack)
	{
		bool isSignedInPSN = User.IsSignedInPSN;
		menuUser.Update();
		if (menuUser.AddItem("Get My Profile", !User.IsUserProfileBusy) && User.RequestUserProfile() != ErrorCode.NP_OK)
		{
			ResultCode result = default(ResultCode);
			User.GetLastUserProfileError(out result);
			OnScreenLog.Add(string.Concat(result.className, ": ", result.lastError, ", sce error 0x", result.lastErrorSCE.ToString("X8")));
		}
		if (menuUser.AddItem("Get Remote Profile (onlineID)", isSignedInPSN && !User.IsUserProfileBusy) && User.RequestRemoteUserProfileForOnlineID(remoteOnlineID) != ErrorCode.NP_OK)
		{
			ResultCode result2 = default(ResultCode);
			User.GetLastUserProfileError(out result2);
			OnScreenLog.Add(string.Concat(result2.className, ": ", result2.lastError, ", sce error 0x", result2.lastErrorSCE.ToString("X8")));
		}
		if (menuUser.AddItem("Get Remote NpID", isSignedInPSN && !User.IsUserProfileBusy) && User.RequestRemoteUserNpID(remoteOnlineID) != ErrorCode.NP_OK)
		{
			ResultCode result3 = default(ResultCode);
			User.GetLastUserProfileError(out result3);
			OnScreenLog.Add(string.Concat(result3.className, ": ", result3.lastError, ", sce error 0x", result3.lastErrorSCE.ToString("X8")));
		}
		if (menuUser.AddItem("Get Remote Profile (npID)", remoteNpID != null && isSignedInPSN && !User.IsUserProfileBusy) && User.RequestRemoteUserProfileForNpID(remoteNpID) != ErrorCode.NP_OK)
		{
			ResultCode result4 = default(ResultCode);
			User.GetLastUserProfileError(out result4);
			OnScreenLog.Add(string.Concat(result4.className, ": ", result4.lastError, ", sce error 0x", result4.lastErrorSCE.ToString("X8")));
		}
		if (menuUser.AddItem("Get local users status & NPIDs"))
		{
			for (int i = 0; i < 4; i++)
			{
				PS4Input.LoggedInUser loggedInUser = PS4Input.PadGetUsersDetails(i);
				byte[] npID;
				int userSigninStatus = User.GetUserSigninStatus(loggedInUser.userId, out npID);
				if (loggedInUser.userId != -1)
				{
					OnScreenLog.Add(string.Format(" slot:{0} userid:0x{1:x} status:{2} color:{3} username:{4}{5} npid:{6}", i, loggedInUser.userId, (userSigninStatus != 2) ? "NOT SIGNED INTO PSN" : "SIGNED into PSN", sUserColors[loggedInUser.color], loggedInUser.userName, (!loggedInUser.primaryUser) ? string.Empty : "(Primary User)", Encoding.Default.GetString(npID)));
				}
			}
		}
		if (menuUser.AddItem("Use slot 0 for all NPToolkit functions"))
		{
			int num = 0;
			PS4Input.LoggedInUser loggedInUser2 = PS4Input.PadGetUsersDetails(num);
			if (loggedInUser2.status != 0)
			{
				OnScreenLog.Add(string.Format("Using slot {0} (userId:0x{1:x}) for all default functions ", num, loggedInUser2.userId));
				User.SetCurrentUserId(loggedInUser2.userId);
			}
			else
			{
				OnScreenLog.Add("no player signed in in slot " + num);
			}
		}
		if (menuUser.AddItem("Use slot 1 for all NPToolkit functions"))
		{
			int num2 = 1;
			PS4Input.LoggedInUser loggedInUser3 = PS4Input.PadGetUsersDetails(num2);
			if (loggedInUser3.status != 0)
			{
				OnScreenLog.Add(string.Format("Using slot {0} (userId:0x{1:x}) for all default functions ", num2, loggedInUser3.userId));
				User.SetCurrentUserId(loggedInUser3.userId);
			}
			else
			{
				OnScreenLog.Add("no player signed in in slot " + num2);
			}
		}
		if (menuUser.AddItem("Use slot 2 for all NPToolkit functions"))
		{
			int num3 = 2;
			PS4Input.LoggedInUser loggedInUser4 = PS4Input.PadGetUsersDetails(num3);
			if (loggedInUser4.status != 0)
			{
				OnScreenLog.Add(string.Format("Using slot {0} (userId:0x{1:x}) for all default functions ", num3, loggedInUser4.userId));
				User.SetCurrentUserId(loggedInUser4.userId);
			}
			else
			{
				OnScreenLog.Add("no player signed in in slot " + num3);
			}
		}
		if (menuUser.AddItem("Use slot 3 for all NPToolkit functions"))
		{
			int num4 = 3;
			PS4Input.LoggedInUser loggedInUser5 = PS4Input.PadGetUsersDetails(num4);
			if (loggedInUser5.status != 0)
			{
				OnScreenLog.Add(string.Format("Using slot {0} (userId:0x{1:x}) for all default functions ", num4, loggedInUser5.userId));
				User.SetCurrentUserId(loggedInUser5.userId);
			}
			else
			{
				OnScreenLog.Add("no player signed in in slot " + num4);
			}
		}
		if (menuUser.AddBackIndex("Back"))
		{
			menuStack.PopMenu();
		}
	}

	private void OnSomeEvent(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Event: " + msg.type);
	}

	private void OnUserGotProfile(Messages.PluginMessage msg)
	{
		User.UserProfile cachedUserProfile = User.GetCachedUserProfile();
		OnScreenLog.Add("Got User Profile");
		OnScreenLog.Add(" OnlineID: " + cachedUserProfile.onlineID);
		string text = Encoding.Default.GetString(cachedUserProfile.npID);
		OnScreenLog.Add(" NpID: " + text);
		OnScreenLog.Add(" Avatar URL: " + cachedUserProfile.avatarURL);
		OnScreenLog.Add(" Country Code: " + cachedUserProfile.countryCode);
		OnScreenLog.Add(" Language: " + cachedUserProfile.language);
		OnScreenLog.Add(" Age: " + cachedUserProfile.age);
		OnScreenLog.Add(" Chat Restrict: " + cachedUserProfile.chatRestricted);
		OnScreenLog.Add(" Content Restrict: " + cachedUserProfile.contentRestricted);
		OnScreenLog.Add(" FirstName: " + cachedUserProfile.firstName);
		OnScreenLog.Add(" MiddleName: " + cachedUserProfile.middleName);
		OnScreenLog.Add(" LastName: " + cachedUserProfile.lastName);
		OnScreenLog.Add(" ProfilePictureUrl: " + cachedUserProfile.profilePictureUrl);
		OnScreenLog.Add(" AccountId: 0x" + cachedUserProfile.npAccountId.ToString("X"));
		SonyNpMain.SetAvatarURL(cachedUserProfile.avatarURL, 0);
	}

	private void OnGotRemoteUserNpID(Messages.PluginMessage msg)
	{
		remoteNpID = User.GetCachedRemoteUserNpID();
		string text = Encoding.Default.GetString(remoteNpID);
		OnScreenLog.Add("Got Remote User NpID: " + text);
	}

	private void OnGotRemoteUserProfile(Messages.PluginMessage msg)
	{
		User.RemoteUserProfile cachedRemoteUserProfile = User.GetCachedRemoteUserProfile();
		OnScreenLog.Add("Got Remote User Profile");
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
		SonyNpMain.SetAvatarURL(cachedRemoteUserProfile.avatarURL, 1);
	}

	private void OnUserProfileError(Messages.PluginMessage msg)
	{
		ResultCode result = default(ResultCode);
		User.GetLastUserProfileError(out result);
		OnScreenLog.Add(string.Concat(result.className, ": ", result.lastError, ", sce error 0x", result.lastErrorSCE.ToString("X8")));
	}
}
#endif
