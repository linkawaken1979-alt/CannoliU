#if UNITY_PS4
using System.IO;
using Sony.PS4.SavedGame;
using UnityEngine;

public class PS4SaveDataManager
{
	public enum LoadState
	{
		INITIAL = 0,
		LOADING = 1,
		READY = 2,
		FAILED = 3
	}

	private class GameData
	{
		public string text;

		public byte[] WriteToBuffer()
		{
			MemoryStream memoryStream = new MemoryStream(65536);
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter.Write(text);
			binaryWriter.Close();
			return memoryStream.GetBuffer();
		}

		public void ReadFromBuffer(byte[] buffer)
		{
			MemoryStream input = new MemoryStream(buffer);
			BinaryReader binaryReader = new BinaryReader(input);
			text = binaryReader.ReadString();
			binaryReader.Close();
		}
	}

	private const int kSaveDataMaxSize = 65536;

	private static PS4SaveDataManager instance;

	public bool deletedCorruptSaveFile;

	public static PS4SaveDataManager Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new PS4SaveDataManager();
			}
			return instance;
		}
	}

	public LoadState loadState { get; private set; }

	private PS4SaveDataManager()
	{
		if (Application.platform == RuntimePlatform.PS4)
		{
			Main.OnLog += OnLog;
			Main.OnLogWarning += OnLogWarning;
			Main.OnLogError += OnLogError;
			Sony.PS4.SavedGame.SaveLoad.OnGameSaved += OnSavedGameSaved;
			Sony.PS4.SavedGame.SaveLoad.OnGameLoaded += OnSavedGameLoaded;
			Sony.PS4.SavedGame.SaveLoad.OnGameDeleted += OnSavedGameDeleted;
			Sony.PS4.SavedGame.SaveLoad.OnCanceled += OnSavedGameCanceled;
			Sony.PS4.SavedGame.SaveLoad.OnSaveError += OnSaveError;
			Sony.PS4.SavedGame.SaveLoad.OnLoadError += OnLoadError;
			Sony.PS4.SavedGame.SaveLoad.OnLoadNoData += OnLoadNoData;
			Main.Initialise();
		}
	}

	public void Update()
	{
		if (Application.platform == RuntimePlatform.PS4)
		{
			Main.Update();
		}
	}

	public bool AutoSaveExists()
	{
		bool result = false;
		Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams saveParams = default(Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams);
		SetupGameParams(ref saveParams);
		saveParams.dirName = "autoSaveData";
		uint num = Sony.PS4.SavedGame.SaveLoad.Exists(saveParams);
		switch (num)
		{
		case 0u:
			OnScreenLog.Add(string.Format("autoSaveData DOES exist"));
			result = true;
			break;
		case 2157903880u:
			OnScreenLog.Add(string.Format("autoSaveData DOES NOT exist"));
			break;
		default:
			OnScreenLog.Add(string.Format("autoSaveData Exists returned 0x{0:X} ", num));
			DeleteSaveFile();
			break;
		}
		return result;
	}

	public void Save(string text)
	{
		if (Application.platform == RuntimePlatform.PS4 && !Sony.PS4.SavedGame.SaveLoad.IsBusy)
		{
			bool flag = false;
			GameData gameData = new GameData();
			gameData.text = text;
			byte[] data = gameData.WriteToBuffer();
			Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams saveParams = default(Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams);
			SetupGameParams(ref saveParams);
			if (!flag)
			{
				saveParams.dirName = "autoSaveData";
			}
			saveParams.title = "Guns, Gore and Cannoli - Save Data";
			saveParams.iconPath = Application.streamingAssetsPath + "/SaveIcon.png";
			Sony.PS4.SavedGame.SaveLoad.SaveGame(data, saveParams, flag);
		}
		else
		{
			OnScreenLog.Add("SaveLoad is already busy");
		}
	}

	public void Load()
	{
		if (Application.platform != RuntimePlatform.PS4)
		{
			return;
		}
		if (loadState == LoadState.LOADING)
		{
			OnScreenLog.Add("already loading!!");
			return;
		}
		if (!AutoSaveExists())
		{
			OnScreenLog.Add("loading autosave failed");
			return;
		}
		OnScreenLog.Add("Load save data " + Time.realtimeSinceStartup);
		loadState = LoadState.LOADING;
		bool flag = false;
		Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams saveParams = default(Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams);
		SetupGameParams(ref saveParams);
		if (!flag)
		{
			saveParams.dirName = "autoSaveData";
		}
		Sony.PS4.SavedGame.SaveLoad.LoadGame(saveParams, flag);
	}

	private void SetupGameParams(ref Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams saveParams)
	{
		saveParams.userId = 0;
		saveParams.titleId = null;
		saveParams.dirName = "Guns Gore and Cannoli";
		saveParams.fileName = "unitySaveData_GGC";
		saveParams.sizeKiB = 64L;
	}

	private void DeleteSaveFile()
	{
		Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams saveParams = default(Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams);
		SetupGameParams(ref saveParams);
		saveParams.dirName = "autoSaveData";
		Sony.PS4.SavedGame.SaveLoad.Delete(saveParams, false);
		OnScreenLog.Add("Deleted Save File");
		deletedCorruptSaveFile = true;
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
		OnScreenLog.Add("ERROR: " + msg.Text);
	}

	private void OnSavedGameSaved(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Game Saved!");
	}

	private void OnSavedGameDeleted(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Game deleted!");
	}

	private void OnSavedGameLoaded(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("OnSavedGameLoaded " + msg.Text);
		byte[] loadedGame = Sony.PS4.SavedGame.SaveLoad.GetLoadedGame();
		if (loadedGame != null)
		{
			GameData gameData = new GameData();
			gameData.ReadFromBuffer(loadedGame);
			loadState = LoadState.READY;
			AdvancedPlayerPrefs.PS4StoreSaveData(gameData.text);
		}
		else
		{
			OnScreenLog.Add(" ERROR: No data");
		}
	}

	private void OnSavedGameCanceled(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Canceled");
	}

	private void OnSaveError(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Failed to save");
	}

	private void OnLoadError(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Failed to load");
	}

	private void OnLoadNoData(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Nothing to load");
	}
}

#else
public class PS4SaveDataManager
{
	public enum LoadState
	{
		INITIAL = 0,
		LOADING = 1,
		READY = 2,
		FAILED = 3
	}

	private static PS4SaveDataManager instance;

	public bool deletedCorruptSaveFile;

	public static PS4SaveDataManager Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new PS4SaveDataManager();
			}
			return instance;
		}
	}

	public LoadState loadState { get; private set; }

	private PS4SaveDataManager()
	{
	}

	public void Update()
	{
	}

	public bool AutoSaveExists()
	{
		return false;
	}

	public void Save(string text)
	{
	}

	public void Load()
	{
	}
}
#endif
