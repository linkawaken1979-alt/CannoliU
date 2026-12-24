#if UNITY_PS4
using Sony.NP;
using UnityEngine.PS4;

public class SonyNpRequests : IScreen
{
	private MenuLayout menu;

	public SonyNpRequests()
	{
		Initialize();
	}

	public MenuLayout GetMenu()
	{
		return menu;
	}

	public void OnEnter()
	{
	}

	public void OnExit()
	{
	}

	private ErrorCode ErrorHandler(ErrorCode errorCode)
	{
		if (errorCode != ErrorCode.NP_OK)
		{
			OnScreenLog.Add("Error: " + errorCode);
		}
		return errorCode;
	}

	public void Process(MenuStack stack)
	{
		menu.Update();
		if (menu.AddItem("PlayStationPlus check", User.IsSignedInPSN))
		{
			Requests.PlusFeature features = Requests.PlusFeature.REALTIME_MULTIPLAY;
			ErrorHandler(Requests.CheckPlus(features));
		}
		if (menu.AddItem("PlayStationPlus check all", User.IsSignedInPSN))
		{
			Requests.PlusFeature features2 = Requests.PlusFeature.REALTIME_MULTIPLAY;
			for (int i = 0; i < 4; i++)
			{
				PS4Input.LoggedInUser loggedInUser = PS4Input.PadGetUsersDetails(i);
				if (loggedInUser.userId != -1)
				{
					ErrorHandler(Requests.CheckPlus(loggedInUser.userId, features2));
				}
			}
		}
		if (menu.AddItem("Notify Plus realtime", User.IsSignedInPSN))
		{
			Requests.PlusFeature features3 = Requests.PlusFeature.REALTIME_MULTIPLAY;
			ErrorHandler(Requests.NotifyPlusFeature(features3));
		}
		if (menu.AddItem("Notify Plus async", User.IsSignedInPSN))
		{
			Requests.PlusFeature features4 = Requests.PlusFeature.ASYNC_MULTIPLAY;
			ErrorHandler(Requests.NotifyPlusFeature(features4));
		}
		if (menu.AddItem("GetAccountLanguage", User.IsSignedInPSN))
		{
			ErrorHandler(Requests.GetAccountLanguage(User.GetCachedUserProfile().onlineID));
		}
		if (menu.AddItem("GetParentalControlInfo", User.IsSignedInPSN))
		{
			ErrorHandler(Requests.GetParentalControlInfo(User.GetCachedUserProfile().onlineID));
		}
		if (menu.AddItem("CheckNpAvailability", User.IsSignedInPSN))
		{
			ErrorCode errorCode = Requests.CheckNpAvailability(User.GetCachedUserProfile().onlineID);
			OnScreenLog.Add("CheckNpAvailability result : " + errorCode);
		}
		if (menu.AddItem("SetGamePresenceOnline", User.IsSignedInPSN))
		{
			ErrorCode errorCode2 = Requests.SetGamePresenceOnline(User.GetCachedUserProfile().onlineID);
			OnScreenLog.Add("SetGamePresenceOnline result : " + errorCode2);
		}
		if (menu.AddBackIndex("Back"))
		{
			stack.PopMenu();
		}
	}

	public void Initialize()
	{
		menu = new MenuLayout(this, 450, 34);
		Requests.OnCheckPlusResult += OnCheckPlusResult;
		Requests.OnAccountLanguageResult += OnAccountLanguageResult;
		Requests.OnParentalControlResult += OnParentalControlResult;
	}

	private void OnCheckPlusResult(Messages.PluginMessage msg)
	{
		bool CheckPlusResult;
		int userId;
		Requests.GetCheckPlusResult(msg, out CheckPlusResult, out userId);
		OnScreenLog.Add("OnPlusCheckResult  returned:" + CheckPlusResult + " userId :0x" + userId.ToString("X"));
	}

	private void OnAccountLanguageResult(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("OnAccountLanguageResult  AccountLanguage:" + Requests.GetAccountLanguageResult(msg) + " OnlineID: " + Requests.GetRequestOnlineId(msg));
	}

	private void OnParentalControlResult(Messages.PluginMessage msg)
	{
		int Age;
		bool chatRestriction;
		bool ugcRestriction;
		Requests.GetParentalControlInfoResult(msg, out Age, out chatRestriction, out ugcRestriction);
		OnScreenLog.Add("OnParentalControlResult  Age:" + Age + " chatRestriction:" + chatRestriction + " ugcRestriction:" + ugcRestriction + " OnlineID: " + Requests.GetRequestOnlineId(msg));
	}
}
#endif
