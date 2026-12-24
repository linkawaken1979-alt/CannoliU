#if UNITY_PS4
using System;
using System.Text;
using Sony.NP;

public class SonyNpCloudTUS : IScreen
{
	private enum TUSDataRequestType
	{
		None = 0,
		SaveRawData = 1,
		LoadRawData = 2,
		SavePlayerPrefs = 3,
		LoadPlayerPrefs = 4
	}

	private MenuLayout m_MenuTus;

	private string m_VirtualUserOnlineID = "_ERGVirtualUser1";

	private TUSDataRequestType m_TUSDataRequestType;

	private const int kTUS_DataSlot_RawData = 1;

	private const int kTUS_DataSlot_PlayerPrefs = 3;

	public SonyNpCloudTUS()
	{
		Initialize();
	}

	public MenuLayout GetMenu()
	{
		return m_MenuTus;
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
		MenuTus(stack);
	}

	public void Initialize()
	{
		m_MenuTus = new MenuLayout(this, 550, 34);
		TusTss.OnTusDataSet += OnSetTusData;
		TusTss.OnTusDataRecieved += OnGotTusData;
		TusTss.OnTusVariablesSet += OnSetTusVariables;
		TusTss.OnTusVariablesModified += OnModifiedTusVariables;
		TusTss.OnTusVariablesRecieved += OnGotTusVariables;
		TusTss.OnTusTssError += OnTusTssError;
	}

	public void MenuTus(MenuStack menuStack)
	{
		m_MenuTus.Update();
		bool enabled = User.IsSignedInPSN && !TusTss.IsTusBusy();
		if (m_MenuTus.AddItem("TUS Set Data", enabled))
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
			m_TUSDataRequestType = TUSDataRequestType.SaveRawData;
			ErrorHandler(TusTss.SetTusData(1, array));
		}
		if (m_MenuTus.AddItem("TUS Request Data", enabled))
		{
			m_TUSDataRequestType = TUSDataRequestType.LoadRawData;
			ErrorHandler(TusTss.RequestTusData(1));
		}
		if (m_MenuTus.AddItem("TUS Set Variables", enabled))
		{
			ErrorHandler(TusTss.SetTusVariables(new TusTss.TusVariable[4]
			{
				new TusTss.TusVariable(1, 110L),
				new TusTss.TusVariable(2, 220L),
				new TusTss.TusVariable(3, 330L),
				new TusTss.TusVariable(4, 440L)
			}));
		}
		if (m_MenuTus.AddItem("TUS Request Variables", enabled))
		{
			int[] slotIDs = new int[4] { 1, 2, 3, 4 };
			ErrorHandler(TusTss.RequestTusVariables(slotIDs));
		}
		if (m_MenuTus.AddItem("TUS Set Variables VU", enabled))
		{
			ErrorHandler(TusTss.SetTusVariablesForVirtualUser(variables: new TusTss.TusVariable[1]
			{
				new TusTss.TusVariable(5, 12345L)
			}, onlineID: m_VirtualUserOnlineID));
		}
		if (m_MenuTus.AddItem("TUS Request Variables VU", enabled))
		{
			int[] slotIDs2 = new int[1] { 5 };
			ErrorHandler(TusTss.RequestTusVariablesForVirtualUser(m_VirtualUserOnlineID, slotIDs2));
		}
		if (m_MenuTus.AddItem("TUS Modify Variables VU", enabled))
		{
			ErrorHandler(TusTss.ModifyTusVariablesForVirtualUser(variables: new TusTss.TusVariable[1]
			{
				new TusTss.TusVariable(5, 1L)
			}, onlineID: m_VirtualUserOnlineID));
		}
		if (m_MenuTus.AddBackIndex("Back"))
		{
			menuStack.PopMenu();
		}
	}

	private void OnTusTssError(Messages.PluginMessage msg)
	{
		ErrorHandler();
	}

	private void OnSetTusData(Messages.PluginMessage msg)
	{
		switch (m_TUSDataRequestType)
		{
		case TUSDataRequestType.SavePlayerPrefs:
			OnScreenLog.Add("Sent PlayerPrefs to TUS");
			break;
		case TUSDataRequestType.SaveRawData:
			OnScreenLog.Add("Sent data to TUS");
			break;
		}
	}

	private void OnGotTusData(Messages.PluginMessage msg)
	{
		TUSDataRequestType tUSDataRequestType = m_TUSDataRequestType;
		if (tUSDataRequestType == TUSDataRequestType.LoadRawData)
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
	}

	private void OnSetTusVariables(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Sent TUS variables");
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
}
#endif
