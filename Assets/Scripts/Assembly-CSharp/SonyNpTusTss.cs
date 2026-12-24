#if UNITY_PS4
using System;
using System.Text;
using Sony.NP;

public class SonyNpTusTss : IScreen
{
	private MenuLayout menuTusTss;

	private string virtualUserOnlineID = "_ERGVirtualUser1";

	public SonyNpTusTss()
	{
		Initialize();
	}

	public MenuLayout GetMenu()
	{
		return menuTusTss;
	}

	public void OnEnter()
	{
	}

	public void OnExit()
	{
	}

	private ErrorCode ErrorHandler(ErrorCode errorCode = ErrorCode.NP_ERR_FAILED)
	{
		if (errorCode != ErrorCode.NP_OK)
		{
			ResultCode result = default(ResultCode);
			TusTss.GetLastError(out result);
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
		MenuTusTss(stack);
	}

	public void Initialize()
	{
		menuTusTss = new MenuLayout(this, 550, 34);
		TusTss.OnTusDataSet += OnSomeEvent;
		TusTss.OnTusDataRecieved += OnGotTusData;
		TusTss.OnTusVariablesSet += OnSomeEvent;
		TusTss.OnTusVariablesModified += OnModifiedTusVariables;
		TusTss.OnTusVariablesRecieved += OnGotTusVariables;
		TusTss.OnTssDataRecieved += OnGotTssData;
		TusTss.OnTssNoData += OnSomeEvent;
		TusTss.OnTusTssError += OnTusTssError;
	}

	public void MenuTusTss(MenuStack menuStack)
	{
		menuTusTss.Update();
		bool enabled = User.IsSignedInPSN && !TusTss.IsTusBusy();
		bool enabled2 = User.IsSignedInPSN && !TusTss.IsTssBusy();
		if (menuTusTss.AddItem("TUS Set Data", enabled))
		{
			byte[] array = new byte[4];
			for (int i = 0; i < 4; i++)
			{
				array[i] = (byte)(3 - i);
			}
			OnScreenLog.Add(" Data size: " + array.Length);
			string text = string.Empty;
			for (int j = 0; j < 16 && j < array.Length; j++)
			{
				text = text + array[j] + ", ";
			}
			OnScreenLog.Add(" Data: " + text);
			ErrorHandler(TusTss.SetTusData(1, array));
		}
		if (menuTusTss.AddItem("TUS Request Data", enabled))
		{
			ErrorHandler(TusTss.RequestTusData(1));
		}
		if (menuTusTss.AddItem("TUS Set Variables", enabled))
		{
			ErrorHandler(TusTss.SetTusVariables(new TusTss.TusVariable[4]
			{
				new TusTss.TusVariable(1, 110L),
				new TusTss.TusVariable(2, 220L),
				new TusTss.TusVariable(3, 330L),
				new TusTss.TusVariable(4, 440L)
			}));
		}
		if (menuTusTss.AddItem("TUS Request Variables", enabled))
		{
			int[] slotIDs = new int[4] { 1, 2, 3, 4 };
			ErrorHandler(TusTss.RequestTusVariables(slotIDs));
		}
		if (menuTusTss.AddItem("TUS Set Variables VU", enabled))
		{
			ErrorHandler(TusTss.SetTusVariablesForVirtualUser(variables: new TusTss.TusVariable[1]
			{
				new TusTss.TusVariable(5, 12345L)
			}, onlineID: virtualUserOnlineID));
		}
		if (menuTusTss.AddItem("TUS Request Variables VU", enabled))
		{
			int[] slotIDs2 = new int[1] { 5 };
			ErrorHandler(TusTss.RequestTusVariablesForVirtualUser(virtualUserOnlineID, slotIDs2));
		}
		if (menuTusTss.AddItem("TUS Modify Variables VU", enabled))
		{
			ErrorHandler(TusTss.ModifyTusVariablesForVirtualUser(variables: new TusTss.TusVariable[1]
			{
				new TusTss.TusVariable(5, 1L)
			}, onlineID: virtualUserOnlineID));
		}
		if (menuTusTss.AddItem("TSS Request Data", enabled2))
		{
			ErrorHandler(TusTss.RequestTssData());
		}
		if (menuTusTss.AddBackIndex("Back"))
		{
			menuStack.PopMenu();
		}
	}

	private void OnSomeEvent(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Event: " + msg.type);
	}

	private void OnTusTssError(Messages.PluginMessage msg)
	{
		ErrorHandler();
	}

	private void OnGotTusData(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Got TUS Data");
		byte[] tusData = TusTss.GetTusData();
		OnScreenLog.Add(" Data size: " + tusData.Length);
		string text = string.Empty;
		for (int i = 0; i < 16 && i < tusData.Length; i++)
		{
			text = text + tusData[i] + ", ";
		}
		OnScreenLog.Add(" Data: " + text);
	}

	private void OnGotTusVariables(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Got TUS Variables");
		TusTss.TusRetrievedVariable[] tusVariables = TusTss.GetTusVariables();
		for (int i = 0; i < tusVariables.Length; i++)
		{
			string text = Encoding.Default.GetString(tusVariables[i].ownerNpID);
			string text2 = Encoding.Default.GetString(tusVariables[i].lastChangeAuthorNpID);
			DateTime dateTime = new DateTime(tusVariables[i].lastChangedDate, DateTimeKind.Utc);
			OnScreenLog.Add(" HasData: " + tusVariables[i].hasData);
			OnScreenLog.Add(" Value: " + tusVariables[i].variable);
			OnScreenLog.Add(" OwnerNpID: " + text);
			OnScreenLog.Add(" lastChangeNpID: " + text2);
			OnScreenLog.Add(" lastChangeTime: " + dateTime.ToLongDateString() + " - " + dateTime.ToLongTimeString());
		}
	}

	private void OnModifiedTusVariables(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Modified TUS Variables");
		TusTss.TusRetrievedVariable[] tusVariables = TusTss.GetTusVariables();
		for (int i = 0; i < tusVariables.Length; i++)
		{
			string text = Encoding.Default.GetString(tusVariables[i].ownerNpID);
			string text2 = Encoding.Default.GetString(tusVariables[i].lastChangeAuthorNpID);
			DateTime dateTime = new DateTime(tusVariables[i].lastChangedDate, DateTimeKind.Utc);
			OnScreenLog.Add(" HasData: " + tusVariables[i].hasData);
			OnScreenLog.Add(" Value: " + tusVariables[i].variable);
			OnScreenLog.Add(" OwnerNpID: " + text);
			OnScreenLog.Add(" lastChangeNpID: " + text2);
			OnScreenLog.Add(" lastChangeTime: " + dateTime.ToLongDateString() + " - " + dateTime.ToLongTimeString());
		}
	}

	private void OnGotTssData(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Got TSS Data");
		byte[] tssData = TusTss.GetTssData();
		OnScreenLog.Add(" Data size: " + tssData.Length);
		string text = string.Empty;
		for (int i = 0; i < 16 && i < tssData.Length; i++)
		{
			text = text + tssData[i] + ", ";
		}
		OnScreenLog.Add(" Data: " + text);
	}
}
#endif
