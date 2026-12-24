#if UNITY_PS4
using System;
using System.IO;
using Sony.PS4.SavedGame;
using UnityEngine;

public class SonyPS4SavedGames : MonoBehaviour, IScreen
{
	private class GameData
	{
		public int level;

		public int score;

		public byte[] WriteToBuffer()
		{
			MemoryStream memoryStream = new MemoryStream(65536);
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter.Write(level);
			binaryWriter.Write(score);
			binaryWriter.Close();
			return memoryStream.GetBuffer();
		}

		public void ReadFromBuffer(byte[] buffer)
		{
			MemoryStream input = new MemoryStream(buffer);
			BinaryReader binaryReader = new BinaryReader(input);
			level = binaryReader.ReadInt32();
			score = binaryReader.ReadInt32();
			binaryReader.Close();
		}
	}

	private const int kSaveDataMaxSize = 65536;

	private int levelNum;

	private int score;

	private MenuStack menuStack;

	private MenuLayout menuMain;

	private System.Random rand;

	private Texture2D savedataIcon;

	private void Start()
	{
		menuMain = new MenuLayout(this, 450, 34);
		menuStack = new MenuStack();
		menuStack.SetMenu(menuMain);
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
		rand = new System.Random(0);
	}

	public void Process(MenuStack stack)
	{
		if (stack.GetMenu() == menuMain)
		{
			MainMenu();
		}
	}

	private void Update()
	{
		Main.Update();
	}

	private void MainMenu()
	{
		menuMain.Update();
		if (menuMain.AddItem("Save Data", !Sony.PS4.SavedGame.SaveLoad.IsBusy))
		{
			MenuSave(true);
		}
		if (menuMain.AddItem("Load Data", !Sony.PS4.SavedGame.SaveLoad.IsBusy))
		{
			MenuLoad(true);
		}
		if (menuMain.AddItem("Delete Data", !Sony.PS4.SavedGame.SaveLoad.IsBusy))
		{
			MenuDelete(true);
		}
		if (menuMain.AddItem("AutoSave Data Exists", !Sony.PS4.SavedGame.SaveLoad.IsBusy))
		{
			MenuExists();
		}
		if (menuMain.AddItem("AutoSave Data", !Sony.PS4.SavedGame.SaveLoad.IsBusy))
		{
			MenuSave(false);
		}
		if (menuMain.AddItem("AutoLoad Data", !Sony.PS4.SavedGame.SaveLoad.IsBusy))
		{
			MenuLoad(false);
		}
		if (menuMain.AddItem("Delete Auto Data", !Sony.PS4.SavedGame.SaveLoad.IsBusy))
		{
			MenuDelete(false);
		}
		if (menuMain.AddItem("SaveData Details", !Sony.PS4.SavedGame.SaveLoad.IsBusy))
		{
			MenuDetails();
		}
		if (menuMain.AddItem("initialise save game system", !Sony.PS4.SavedGame.SaveLoad.IsBusy))
		{
			Main.Initialise();
		}
		if (menuMain.AddItem("terminate save game system", !Sony.PS4.SavedGame.SaveLoad.IsBusy))
		{
			Main.Terminate();
		}
	}

	private void SetupGameParams(ref Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams saveParams)
	{
		saveParams.userId = 0;
		saveParams.titleId = null;
		saveParams.dirName = string.Empty;
		saveParams.fileName = "unitySaveData";
		saveParams.sizeKiB = 64L;
	}

	private void MenuSave(bool useDialogs)
	{
		GameData gameData = new GameData();
		gameData.level = 1;
		gameData.score = 123456789;
		byte[] data = gameData.WriteToBuffer();
		Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams saveParams = default(Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams);
		SetupGameParams(ref saveParams);
		if (!useDialogs)
		{
			saveParams.dirName = "autoSaveData";
		}
		int num = rand.Next(1, 100);
		saveParams.title = "Unity PS4 Example SaveGame" + num;
		saveParams.newTitle = "A new SaveGame " + num;
		saveParams.subTitle = "This can contain summary of the save game " + num;
		saveParams.detail = "This can contain much more detail about the save game " + num;
		saveParams.iconPath = Application.streamingAssetsPath + "/SaveIcon.png";
		OnScreenLog.Add("Saving Game... " + saveParams.title);
		OnScreenLog.Add(" level: " + gameData.level);
		OnScreenLog.Add(" score: " + gameData.score);
		OnScreenLog.Add(" icon: " + saveParams.iconPath);
		Sony.PS4.SavedGame.SaveLoad.SaveGame(data, saveParams, useDialogs);
	}

	private void MenuExists()
	{
		Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams saveParams = default(Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams);
		SetupGameParams(ref saveParams);
		saveParams.dirName = "autoSaveData";
		uint num = Sony.PS4.SavedGame.SaveLoad.Exists(saveParams);
		switch (num)
		{
		case 0u:
			OnScreenLog.Add(string.Format("autoSaveData DOES exist"));
			break;
		case 2157903880u:
			OnScreenLog.Add(string.Format("autoSaveData DOES NOT exist"));
			break;
		default:
			OnScreenLog.Add(string.Format("autoSaveData Exists returned 0x{0:X} ", num));
			break;
		}
	}

	private void MenuDetails()
	{
		Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams saveParams = default(Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams);
		SetupGameParams(ref saveParams);
		saveParams.dirName = "autoSaveData";
		Sony.PS4.SavedGame.SaveLoad.SaveGameSlotDetails slotDetails;
		uint details = Sony.PS4.SavedGame.SaveLoad.GetDetails(saveParams, out slotDetails);
		switch (details)
		{
		case 0u:
		{
			OnScreenLog.Add(string.Format("title:{0}", slotDetails.title));
			OnScreenLog.Add(string.Format("subtitle:{0}", slotDetails.subTitle));
			OnScreenLog.Add(string.Format("detail:{0}", slotDetails.detail));
			OnScreenLog.Add(string.Format("userParam 0x{0:X} ", slotDetails.userParam));
			long num = 10L;
			OnScreenLog.Add(string.Format("time of savedata {0} ", new DateTime((long)slotDetails.time * num).ToString()));
			savedataIcon = slotDetails.icon;
			break;
		}
		case 2157903880u:
			OnScreenLog.Add(string.Format("SaveData DOES NOT exist"));
			break;
		default:
			OnScreenLog.Add(string.Format("SaveData Exists returned 0x{0:X} ", details));
			break;
		}
	}

	private void MenuLoad(bool useDialogs)
	{
		Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams saveParams = default(Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams);
		SetupGameParams(ref saveParams);
		if (!useDialogs)
		{
			saveParams.dirName = "autoSaveData";
		}
		Sony.PS4.SavedGame.SaveLoad.LoadGame(saveParams, useDialogs);
	}

	private void MenuDelete(bool useDialogs)
	{
		Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams saveParams = default(Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams);
		SetupGameParams(ref saveParams);
		if (!useDialogs)
		{
			saveParams.dirName = "autoSaveData";
		}
		Sony.PS4.SavedGame.SaveLoad.Delete(saveParams, useDialogs);
	}

	private void OnGUI()
	{
		MenuLayout menu = menuStack.GetMenu();
		menu.GetOwner().Process(menuStack);
		ShowDialogState();
		if (savedataIcon != null)
		{
			GUI.DrawTexture(new Rect(64f, 64f, savedataIcon.width, savedataIcon.height), savedataIcon);
		}
	}

	private void ShowDialogState()
	{
		GUIStyle style = GUI.skin.GetStyle("Label");
		style.fontSize = 16;
		style.alignment = TextAnchor.UpperLeft;
		style.wordWrap = false;
		string text = ((!Sony.PS4.SavedGame.SaveLoad.IsDialogOpen) ? "Dlg Closed" : "Dlg Open");
		GUI.Label(new Rect(Screen.width - 100, 0f, Screen.width - 1, style.lineHeight * 2f), text, style);
		text = ((!Sony.PS4.SavedGame.SaveLoad.IsBusy) ? "Not Busy" : "Busy");
		GUI.Label(new Rect(Screen.width - 100, style.lineHeight * 2f, Screen.width - 1, style.lineHeight * 2f), text, style);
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
		OnScreenLog.Add("Game Loaded...");
		byte[] loadedGame = Sony.PS4.SavedGame.SaveLoad.GetLoadedGame();
		if (loadedGame != null)
		{
			GameData gameData = new GameData();
			gameData.ReadFromBuffer(loadedGame);
			OnScreenLog.Add(" level: " + gameData.level);
			OnScreenLog.Add(" score: " + gameData.score);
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
#endif
