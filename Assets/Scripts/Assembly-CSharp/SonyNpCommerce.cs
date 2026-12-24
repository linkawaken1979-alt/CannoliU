#if UNITY_PS4
using Sony.NP;

public class SonyNpCommerce : IScreen
{
	private MenuLayout menu;

	private SonyNpCommerceEntitlements entitlements;

	private SonyNpCommerceStore store;

	private SonyNpCommerceInGameStore inGameStore;

	public SonyNpCommerce()
	{
		Initialize();
	}

	public MenuLayout GetMenu()
	{
		return menu;
	}

	public void Initialize()
	{
		menu = new MenuLayout(this, 450, 34);
		store = new SonyNpCommerceStore();
		inGameStore = new SonyNpCommerceInGameStore();
		entitlements = new SonyNpCommerceEntitlements();
		Commerce.OnError += OnCommerceError;
	}

	public void OnEnter()
	{
	}

	public void OnExit()
	{
	}

	public static ErrorCode ErrorHandler(ErrorCode errorCode = ErrorCode.NP_ERR_FAILED)
	{
		if (errorCode != ErrorCode.NP_OK)
		{
			ResultCode result = default(ResultCode);
			Commerce.GetLastError(out result);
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
		bool enabled = User.IsSignedInPSN && !Commerce.IsBusy();
		menu.Update();
		if (menu.AddItem("Store", enabled))
		{
			stack.PushMenu(store.GetMenu());
		}
		if (menu.AddItem("In Game Store"))
		{
			stack.PushMenu(inGameStore.GetMenu());
		}
		if (menu.AddItem("Downloads"))
		{
			Commerce.DisplayDownloadList();
		}
		if (menu.AddItem("Entitlements"))
		{
			stack.PushMenu(entitlements.GetMenu());
		}
		if (menu.AddBackIndex("Back"))
		{
			stack.PopMenu();
		}
	}

	private void OnCommerceError(Messages.PluginMessage msg)
	{
		ErrorHandler();
	}

	private void OnSomeEvent(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Event: " + msg.type);
	}
}
#endif
