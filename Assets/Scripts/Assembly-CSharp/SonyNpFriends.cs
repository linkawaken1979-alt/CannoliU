#if UNITY_PS4
using NPFriends = Sony.NP.Friends;
using System.Text;
using Sony.NP;

public class SonyNpFriends : IScreen
{
	private MenuLayout menuFriends;

	public SonyNpFriends()
	{
		Initialize();
	}

	public MenuLayout GetMenu()
	{
		return menuFriends;
	}

	public void OnEnter()
	{
	}

	public void OnExit()
	{
	}

	private ErrorCode ErrorHandlerFriends(ErrorCode errorCode = ErrorCode.NP_ERR_FAILED)
	{
		if (errorCode != ErrorCode.NP_OK)
		{
			ResultCode result = default(ResultCode);
			NPFriends.GetLastError(out result);
			if (result.lastError != ErrorCode.NP_OK)
			{
				OnScreenLog.Add(string.Concat("Error: ", result.className, ": ", result.lastError, ", sce error 0x", result.lastErrorSCE.ToString("X8")));
				return result.lastError;
			}
		}
		return errorCode;
	}

	private ErrorCode ErrorHandlerPresence(ErrorCode errorCode = ErrorCode.NP_ERR_FAILED)
	{
		if (errorCode != ErrorCode.NP_OK)
		{
			ResultCode result = default(ResultCode);
			User.GetLastPresenceError(out result);
			if (result.lastError != ErrorCode.NP_OK)
			{
				OnScreenLog.Add(string.Concat("Error: ", result.className, ": ", result.lastError, ", sce error 0x", result.lastErrorSCE.ToString("X8")));
				return result.lastError;
			}
		}
		return errorCode;
	}

	private ErrorCode ErrorHandlerFacebook(ErrorCode errorCode = ErrorCode.NP_ERR_FAILED)
	{
		if (errorCode != ErrorCode.NP_OK)
		{
			ResultCode result = default(ResultCode);
			Facebook.GetLastError(out result);
			if (result.lastError != ErrorCode.NP_OK)
			{
				OnScreenLog.Add(string.Concat("Error: ", result.className, ": ", result.lastError, ", sce error 0x", result.lastErrorSCE.ToString("X8")));
				return result.lastError;
			}
		}
		return errorCode;
	}

	public void Process(MenuStack stack)
	{
		MenuFriends(stack);
	}

	public void Initialize()
	{
		menuFriends = new MenuLayout(this, 450, 34);
		NPFriends.OnFriendsListUpdated += OnFriendsListUpdated;
		NPFriends.OnFriendsPresenceUpdated += OnFriendsListUpdated;
		NPFriends.OnGotFriendsList += OnFriendsGotList;
		NPFriends.OnFriendsListError += OnFriendsListError;
		User.OnPresenceSet += OnSomeEvent;
		User.OnPresenceError += OnPresenceError;
		Facebook.OnFacebookDialogStarted += OnSomeEvent;
		Facebook.OnFacebookDialogFinished += OnSomeEvent;
		Facebook.OnFacebookMessagePosted += OnSomeEvent;
		Facebook.OnFacebookMessagePostFailed += OnFacebookMessagePostFailed;
		Twitter.OnTwitterDialogStarted += OnSomeEvent;
		Twitter.OnTwitterDialogCanceled += OnSomeEvent;
		Twitter.OnTwitterDialogFinished += OnSomeEvent;
		Twitter.OnTwitterMessagePosted += OnSomeEvent;
	}

	public void MenuFriends(MenuStack menuStack)
	{
		menuFriends.Update();
		if (menuFriends.AddItem("Friends", User.IsSignedInPSN && !NPFriends.FriendsListIsBusy()))
		{
			ErrorHandlerFriends(NPFriends.RequestFriendsList());
		}
		if (menuFriends.AddItem("Set Presence", User.IsSignedInPSN && !User.OnlinePresenceIsBusy()))
		{
			ErrorHandlerPresence(User.SetOnlinePresence("Testing UnityNpToolkit"));
		}
		if (menuFriends.AddItem("Clear Presence", User.IsSignedInPSN && !User.OnlinePresenceIsBusy()))
		{
			ErrorHandlerPresence(User.SetOnlinePresence(string.Empty));
		}
		if (menuFriends.AddItem("Post On Facebook", User.IsSignedInPSN && !Facebook.IsBusy()))
		{
			ErrorHandlerFacebook(Facebook.PostMessage(new Facebook.PostFacebook
			{
				appID = 701792156521339L,
				userText = "I'm testing Unity's facebook integration !",
				photoURL = "http://uk.playstation.com/media/RZXT_744/159/PlayStationNetworkFeaturedImage.jpg",
				photoTitle = "Title",
				photoCaption = "This is the caption",
				photoDescription = "This is the description",
				actionLinkName = "Go To Unity3d.com",
				actionLinkURL = "http://unity3d.com/"
			}));
		}
		if (menuFriends.AddBackIndex("Back"))
		{
			menuStack.PopMenu();
		}
	}

	private void OnFacebookMessagePostFailed(Messages.PluginMessage msg)
	{
		ErrorHandlerFacebook();
	}

	private void OnSomeEvent(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Event: " + msg.type);
	}

	private void OnFriendsListUpdated(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Requesting Friends List for Event: " + msg.type);
		ErrorHandlerFriends(NPFriends.RequestFriendsList());
	}

	private string OnlinePresenceType(Sony.NP.Friends.EnumNpPresenceType type)
	{
		switch (type)
		{
		case Sony.NP.Friends.EnumNpPresenceType.IN_GAME_PRESENCE_TYPE_UNKNOWN:
			return "unknown";
		case Sony.NP.Friends.EnumNpPresenceType.IN_GAME_PRESENCE_TYPE_NONE:
			return "none";
		case Sony.NP.Friends.EnumNpPresenceType.IN_GAME_PRESENCE_TYPE_DEFAULT:
			return "default";
		case Sony.NP.Friends.EnumNpPresenceType.IN_GAME_PRESENCE_TYPE_GAME_JOINING:
			return "joining";
		case Sony.NP.Friends.EnumNpPresenceType.IN_GAME_PRESENCE_TYPE_GAME_JOINING_ONLY_FOR_PARTY:
			return "joining party";
		case Sony.NP.Friends.EnumNpPresenceType.IN_GAME_PRESENCE_TYPE_JOIN_GAME_ACK:
			return "join ack";
		default:
			return "unknown";
		}
	}

	private string OnlineStatus(Sony.NP.Friends.EnumNpOnlineStatus status)
	{
		switch (status)
		{
		case Sony.NP.Friends.EnumNpOnlineStatus.ONLINE_STATUS_OFFLINE:
			return "offline";
		case Sony.NP.Friends.EnumNpOnlineStatus.ONLINE_STATUS_AFK:
			return "afk";
		case Sony.NP.Friends.EnumNpOnlineStatus.ONLINE_STATUS_ONLINE:
			return "online";
		default:
			return "unknown";
		}
	}

	private void OnFriendsGotList(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Got Friends List!");
		NPFriends.Friend[] cachedFriendsList = NPFriends.GetCachedFriendsList();
		NPFriends.Friend[] array = cachedFriendsList;
		for (int i = 0; i < array.Length; i++)
		{
			NPFriends.Friend friend = array[i];
			string text = Encoding.Default.GetString(friend.npID);
			OnScreenLog.Add(friend.npOnlineID + ", np(" + text + "), os(" + OnlineStatus(friend.npOnlineStatus) + "), pt(" + OnlinePresenceType(friend.npPresenceType) + "), prsc(" + friend.npPresenceTitle + ", " + friend.npPresenceStatus + ")," + friend.npComment);
		}
	}

	private void OnFriendsListError(Messages.PluginMessage msg)
	{
		ErrorHandlerFriends();
	}

	private void OnPresenceError(Messages.PluginMessage msg)
	{
		ErrorHandlerPresence();
	}
}
#endif
