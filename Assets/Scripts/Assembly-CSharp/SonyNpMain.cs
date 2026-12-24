#if UNITY_PS4
using System;
using System.Collections;
using System.IO;
using Sony.NP;
using UnityEngine;
using UnityEngine.PS4;

public class SonyNpMain : MonoBehaviour, IScreen
{
	private struct Avatar
	{
		public string url;

		public bool pendingDownload;

		public Texture2D texture;

		public GameObject gameObject;

		public Avatar(GameObject gameObject)
		{
			this.gameObject = gameObject;
			url = string.Empty;
			pendingDownload = false;
			texture = null;
		}
	}

	public struct SharedSessionData
	{
		public int id;

		public string text;

		public int item1;

		public int item2;

		public byte[] WriteToBuffer()
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter.Write(id);
			binaryWriter.Write(text);
			binaryWriter.Write(item1);
			binaryWriter.Write(item2);
			binaryWriter.Close();
			return memoryStream.ToArray();
		}

		public void ReadFromBuffer(byte[] buffer)
		{
			MemoryStream input = new MemoryStream(buffer);
			BinaryReader binaryReader = new BinaryReader(input);
			id = binaryReader.ReadInt32();
			text = binaryReader.ReadString();
			item1 = binaryReader.ReadInt32();
			item2 = binaryReader.ReadInt32();
			binaryReader.Close();
		}
	}

	private MenuStack menuStack;

	private MenuLayout menuMain;

	private bool npReady;

	private SonyNpUser user;

	private SonyNpFriends friends;

	private SonyNpTrophy trophies;

	private SonyNpRanking ranking;

	private SonyNpSession sessions;

	private int sendCount;

	private float sendingInterval = 1f;

	private SonyNpMessaging messaging;

	private SonyNpTusTss tusTss;

	private SonyNpUtilities utilities;

	private SonyNpCommerce commerce;

	private SonyNpRequests requests;

	private static Avatar[] avatars = new Avatar[2];

	public static Texture2D avatarTexture = null;

	private void Start()
	{
		avatars[0] = new Avatar(GameObject.Find("UserAvatar"));
		avatars[1] = new Avatar(GameObject.Find("RemoteUserAvatar"));
		menuMain = new MenuLayout(this, 600, 34);
		menuStack = new MenuStack();
		menuStack.SetMenu(menuMain);
		Main.OnNPInitialized += OnNPInitialized;
		OnScreenLog.Add("Initializing NP");
		string sessionImage = Application.streamingAssetsPath + "/PS4SessionImage.jpg";
		Main.SetSessionImage(sessionImage);
		PS4Input.OnUserServiceEvent = (uint eventtype, uint userid) =>
		{
			int num = 1;
			if (eventtype == num)
			{
				User.LogOutUser((int)userid);
			}
		};
		Main.enableInternalLogging = true;
		Main.OnLog += OnLog;
		Main.OnLogWarning += OnLogWarning;
		Main.OnLogError += OnLogError;
		int kNpToolkitCreate_CacheTrophyIcons = Main.kNpToolkitCreate_CacheTrophyIcons;
		Main.Initialize(kNpToolkitCreate_CacheTrophyIcons);
		Sony.NP.System.OnConnectionUp += OnSomeEvent;
		Sony.NP.System.OnConnectionDown += OnConnectionDown;
		Sony.NP.System.OnSysResume += OnSomeEvent;
		Sony.NP.System.OnSysNpMessageArrived += OnSomeEvent;
		Sony.NP.System.OnSysStorePurchase += OnSomeEvent;
		Sony.NP.System.OnSysStoreRedemption += OnSomeEvent;
		Sony.NP.System.OnSysEvent += OnSomeEvent;
		Messaging.OnSessionInviteMessageRetrieved += OnMessagingSessionInviteRetrieved;
		Messaging.OnMessageSessionInviteReceived += OnMessagingSessionInviteReceived;
		Messaging.OnMessageSessionInviteAccepted += OnMessagingSessionInviteAccepted;
		User.OnSignedIn += OnSignedIn;
		User.OnSignedOut += OnSomeEvent;
		User.OnSignInError += OnSignInError;
		user = new SonyNpUser();
		friends = new SonyNpFriends();
		trophies = new SonyNpTrophy();
		ranking = new SonyNpRanking();
		sessions = new SonyNpSession();
		messaging = new SonyNpMessaging();
		commerce = new SonyNpCommerce();
		tusTss = new SonyNpTusTss();
		utilities = new SonyNpUtilities();
		requests = new SonyNpRequests();
	}

	public static void SetAvatarURL(string url, int index)
	{
		avatars[index].url = url;
		avatars[index].pendingDownload = true;
	}

	private IEnumerator DownloadAvatar(int index)
	{
		OnScreenLog.Add(" Downloading avatar image");
		avatars[index].gameObject.GetComponent<GUITexture>().texture = null;
		avatars[index].texture = new Texture2D(4, 4, TextureFormat.DXT1, false);
		WWW www = new WWW(avatars[index].url);
		yield return www;
		www.LoadImageIntoTexture(avatars[index].texture);
		if (www.bytesDownloaded == 0)
		{
			OnScreenLog.Add(" Error: " + www.error);
		}
		else
		{
			avatars[index].texture.Apply(true, true);
			Console.WriteLine("w " + avatars[index].texture.width + ", h " + avatars[index].texture.height + ", f " + avatars[index].texture.format);
			if (avatars[index].texture != null)
			{
				avatars[index].gameObject.GetComponent<GUITexture>().texture = avatars[index].texture;
			}
		}
		OnScreenLog.Add(" Done");
	}

	private void Update()
	{
		Main.Update();
		if (sessions.sendingData)
		{
			sendingInterval -= Time.deltaTime;
			if (sendingInterval <= 0f)
			{
				SendSessionData();
				sendingInterval = 1f;
			}
		}
		for (int i = 0; i < avatars.Length; i++)
		{
			if (avatars[i].pendingDownload)
			{
				avatars[i].pendingDownload = false;
				StartCoroutine(DownloadAvatar(i));
			}
		}
	}

	private void OnNPInitialized(Messages.PluginMessage msg)
	{
		npReady = true;
		OnScreenLog.Add("Begin sign in");
		User.SignIn();
	}

	private void MenuMain()
	{
		menuMain.Update();
		bool isSignedInPSN = User.IsSignedInPSN;
		if (!npReady)
		{
			return;
		}
		if (!isSignedInPSN)
		{
			menuMain.AddItem("Not Signed In To PSN", false);
		}
		if (menuMain.AddItem("Trophies"))
		{
			menuStack.PushMenu(trophies.GetMenu());
		}
		if (menuMain.AddItem("Utilities & Dialogs"))
		{
			menuStack.PushMenu(utilities.GetMenu());
		}
		if (isSignedInPSN)
		{
			if (menuMain.AddItem("User"))
			{
				menuStack.PushMenu(user.GetMenu());
			}
			if (menuMain.AddItem("Friends & SNS", isSignedInPSN))
			{
				menuStack.PushMenu(friends.GetMenu());
			}
			if (menuMain.AddItem("Ranking", isSignedInPSN))
			{
				menuStack.PushMenu(ranking.GetMenu());
			}
			if (menuMain.AddItem("Matching", isSignedInPSN))
			{
				menuStack.PushMenu(sessions.GetMenu());
			}
			if (menuMain.AddItem("Messaging", isSignedInPSN))
			{
				menuStack.PushMenu(messaging.GetMenu());
			}
			if (menuMain.AddItem("Title User/Small Storage", isSignedInPSN))
			{
				menuStack.PushMenu(tusTss.GetMenu());
			}
			if (menuMain.AddItem("Commerce", isSignedInPSN))
			{
				menuStack.PushMenu(commerce.GetMenu());
			}
			if (menuMain.AddItem("Requests", isSignedInPSN))
			{
				menuStack.PushMenu(requests.GetMenu());
			}
		}
		else if (menuMain.AddItem("User"))
		{
			menuStack.PushMenu(user.GetMenu());
		}
	}

	public void OnEnter()
	{
	}

	public void OnExit()
	{
	}

	public void Process(MenuStack stack)
	{
		MenuMain();
	}

	private void OnGUI()
	{
		MenuLayout menu = menuStack.GetMenu();
		menu.GetOwner().Process(menuStack);
	}

	private void OnLog(Messages.PluginMessage msg)
	{
		OnScreenLog.Add(msg.Text);
	}

	private void OnLogWarning(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("WARNING: " + msg.Text);
	}

	private void OnLogError(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("ERROR?: " + msg.Text);
	}

	private void OnSignedIn(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Signed In");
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
	}

	private void OnSomeEvent(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Event: " + msg.type);
	}

	private void OnConnectionDown(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Connection Down");
		ResultCode result = default(ResultCode);
		Sony.NP.System.GetLastConnectionError(out result);
		OnScreenLog.Add(string.Concat("Reason: ", result.lastError, ", sce error 0x", result.lastErrorSCE.ToString("X8")));
	}

	private void OnSignInError(Messages.PluginMessage msg)
	{
		ResultCode result = default(ResultCode);
		User.GetLastSignInError(out result);
		OnScreenLog.Add(string.Concat(result.className, ": ", result.lastError, ", sce error 0x", result.lastErrorSCE.ToString("X8")));
	}

	private IEnumerator DoJoinSessionFromInvite()
	{
		if (Matching.InSession)
		{
			OnScreenLog.Add("Leaving current session...");
			Matching.LeaveSession();
			while (Matching.SessionIsBusy)
			{
				yield return null;
			}
		}
		OnScreenLog.Add("Setting invited member attributes...");
		Matching.ClearSessionAttributes();
		Matching.AddSessionAttribute(new Matching.SessionAttribute
		{
			name = "CAR_TYPE",
			binValue = "CATMOB"
		});
		OnScreenLog.Add("Joining invited session...");
		Matching.JoinInvitedSession();
		menuStack.SetMenu(menuMain);
		menuStack.PushMenu(sessions.GetMenu());
	}

	private void OnMessagingSessionInviteRetrieved(Messages.PluginMessage msg)
	{
		StartCoroutine("DoJoinSessionFromInvite");
	}

	private void OnMessagingSessionInviteReceived(Messages.PluginMessage msg)
	{
		OnScreenLog.Add(" OnMessagingSessionInviteReceived ");
	}

	private void OnMessagingSessionInviteAccepted(Messages.PluginMessage msg)
	{
		OnScreenLog.Add(" OnMessagingSessionInviteAccepted ");
	}

	private void OnServerInitialized(NetworkPlayer player)
	{
		OnScreenLog.Add("Server Initialized: " + player.ipAddress + ":" + player.port);
		OnScreenLog.Add(" Network.isServer: " + Network.isServer);
		OnScreenLog.Add(" Network.isClient: " + Network.isClient);
		OnScreenLog.Add(" Network.peerType: " + Network.peerType);
	}

	private void OnPlayerConnected(NetworkPlayer player)
	{
		OnScreenLog.Add("Player connected from " + player.ipAddress + ":" + player.port);
	}

	private void OnPlayerDisconnected(NetworkPlayer player)
	{
		OnScreenLog.Add("Player disconnected " + player);
		Network.RemoveRPCs(player);
		Network.DestroyPlayerObjects(player);
	}

	private void SendSessionData()
	{
		SharedSessionData sharedSessionData = new SharedSessionData
		{
			id = sendCount++,
			text = "Here's some RPC data",
			item1 = 2,
			item2 = 987654321
		};
		byte[] array = sharedSessionData.WriteToBuffer();
		GetComponent<NetworkView>().RPC("RecieveSharedSessionData", RPCMode.Others, array);
	}

	[RPC]
	private void RecieveSharedSessionData(byte[] buffer)
	{
		SharedSessionData sharedSessionData = default(SharedSessionData);
		sharedSessionData.ReadFromBuffer(buffer);
		OnScreenLog.Add("RPC Rec: id " + sharedSessionData.id + " - " + sharedSessionData.text + " item1: " + sharedSessionData.item1 + " item2: " + sharedSessionData.item2);
	}

	private void OnConnectedToServer()
	{
		OnScreenLog.Add("Connected to server...");
		OnScreenLog.Add(" Network.isServer: " + Network.isServer);
		OnScreenLog.Add(" Network.isClient: " + Network.isClient);
		OnScreenLog.Add(" Network.peerType: " + Network.peerType);
	}

	private void OnDisconnectedFromServer(NetworkDisconnection info)
	{
		OnScreenLog.Add("Disconnected from server " + info);
		sessions.sendingData = false;
		sendCount = 0;
	}

	private void OnFailedToConnect(NetworkConnectionError error)
	{
		OnScreenLog.Add("Could not connect to server: " + error);
	}
}
#endif
