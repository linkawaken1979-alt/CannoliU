#if UNITY_PS4
using Sony.PS4.Dialog;
using UnityEngine;

public class SonyPS4CommonDialog : MonoBehaviour, IScreen
{
	private MenuStack menuStack;

	private float waitTime;

	private float progressDelay;

	private float progressTime;

	private string imeText = "こんにちは";

	private MenuLayout menuMain;

	private MenuLayout menuUserMessage;

	private MenuLayout menuSystemMessage1;

	private MenuLayout menuErrorMessage;

	private MenuLayout menuProgress;

	private void Start()
	{
		menuMain = new MenuLayout(this, 450, 34);
		menuUserMessage = new MenuLayout(this, 450, 34);
		menuSystemMessage1 = new MenuLayout(this, 450, 34);
		menuErrorMessage = new MenuLayout(this, 450, 34);
		menuProgress = new MenuLayout(this, 450, 34);
		menuStack = new MenuStack();
		menuStack.SetMenu(menuMain);
		Main.OnLog += OnLog;
		Main.OnLogWarning += OnLogWarning;
		Main.OnLogError += OnLogError;
		Common.OnGotDialogResult += OnGotDialogResult;
		Ime.OnGotIMEDialogResult += OnGotIMEDialogResult;
		Main.Initialise();
	}

	public void OnEnter()
	{
	}

	public void OnExit()
	{
	}

	public void Process(MenuStack stack)
	{
		if (stack.GetMenu() == menuMain)
		{
			MenuMain();
		}
		else if (stack.GetMenu() == menuUserMessage)
		{
			MenuUserMessage();
		}
		else if (stack.GetMenu() == menuSystemMessage1)
		{
			MenuSystemMessage1();
		}
		else if (stack.GetMenu() == menuErrorMessage)
		{
			MenuErrorMessage();
		}
		else if (stack.GetMenu() == menuProgress)
		{
			MenuProgress();
		}
	}

	public void MenuMain()
	{
		menuMain.Update();
		if (menuMain.AddItem("IME Dialog"))
		{
			Ime.SceImeDialogParam sceImeDialogParam = new Ime.SceImeDialogParam();
			Ime.SceImeParamExtended extended = new Ime.SceImeParamExtended();
			sceImeDialogParam.supportedLanguages = Ime.FlagsSupportedLanguages.LANGUAGE_DANISH | Ime.FlagsSupportedLanguages.LANGUAGE_JAPANESE | Ime.FlagsSupportedLanguages.LANGUAGE_ENGLISH_GB;
			sceImeDialogParam.option = Ime.Option.MULTILINE;
			sceImeDialogParam.title = "日本語";
			sceImeDialogParam.maxTextLength = 128u;
			sceImeDialogParam.inputTextBuffer = "Player 1";
			Ime.Open(sceImeDialogParam, extended);
		}
		if (menuMain.AddItem("User"))
		{
			menuStack.PushMenu(menuUserMessage);
		}
		if (menuMain.AddItem("System 1"))
		{
			menuStack.PushMenu(menuSystemMessage1);
		}
		if (menuMain.AddItem("Progress"))
		{
			menuStack.PushMenu(menuProgress);
		}
		if (menuMain.AddItem("Error"))
		{
			menuStack.PushMenu(menuErrorMessage);
		}
	}

	private void MenuUserMessage()
	{
		menuUserMessage.Update();
		if (menuUserMessage.AddItem("Yes No"))
		{
			Common.ShowUserMessage(Common.UserMessageType.YESNO, true, "Do Something ?");
		}
		if (menuUserMessage.AddItem("Ok"))
		{
			Common.ShowUserMessage(Common.UserMessageType.OK, true, "Do Something ?");
		}
		if (menuUserMessage.AddItem("Ok Cancel"))
		{
			Common.ShowUserMessage(Common.UserMessageType.OK_CANCEL, true, "Do Something ?");
		}
		if (menuUserMessage.AddItem("Cancel"))
		{
			Common.ShowUserMessage(Common.UserMessageType.CANCEL, true, "Do Something ?");
		}
		if (menuUserMessage.AddItem("No Button"))
		{
			Common.ShowUserMessage(Common.UserMessageType.NONE, true, "Do Something ?");
			waitTime = 5f;
		}
		if (menuUserMessage.AddItem("Back"))
		{
			menuStack.PopMenu();
		}
	}

	private void MenuSystemMessage1()
	{
		menuSystemMessage1.Update();
		if (menuSystemMessage1.AddItem("EMPTY STORE"))
		{
			Common.ShowSystemMessage(Common.SystemMessageType.TRC_EMPTY_STORE, 0);
		}
		if (menuSystemMessage1.AddItem("PSN UGC RESTRICTION"))
		{
			Common.ShowSystemMessage(Common.SystemMessageType.TRC_PSN_CHAT_RESTRICTION, 0);
		}
		if (menuSystemMessage1.AddItem("PSN CHAT RESTRICTION"))
		{
			Common.ShowSystemMessage(Common.SystemMessageType.TRC_PSN_UGC_RESTRICTION, 0);
		}
		if (menuSystemMessage1.AddItem("WARNING SWITCH TO SIMULVIEW"))
		{
			Common.ShowSystemMessage(Common.SystemMessageType.WARNING_SWITCH_TO_SIMULVIEW, 0);
			waitTime = 5f;
		}
		if (menuSystemMessage1.AddItem("Camera not connected"))
		{
			Common.ShowSystemMessage(Common.SystemMessageType.CAMERA_NOT_CONNECTED, 0);
			waitTime = 5f;
		}
		if (menuSystemMessage1.AddItem("privacy settings"))
		{
			Common.ShowSystemMessage(Common.SystemMessageType.WARNING_PROFILE_PICTURE_AND_NAME_NOT_SHARED, 0);
			waitTime = 5f;
		}
		if (menuSystemMessage1.AddItem("Back"))
		{
			menuStack.PopMenu();
		}
	}

	private void MenuErrorMessage()
	{
		menuErrorMessage.Update();
		if (menuErrorMessage.AddItem("Error Message"))
		{
			Common.ShowErrorMessage(2147549196u);
		}
		if (menuErrorMessage.AddItem("Back"))
		{
			menuStack.PopMenu();
		}
	}

	private void MenuProgress()
	{
		menuProgress.Update();
		if (menuProgress.AddItem("Progress Bar"))
		{
			Common.ShowProgressBar("Working");
			progressDelay = 3f;
			progressTime = 5f;
		}
		if (menuProgress.AddItem("Back"))
		{
			menuStack.PopMenu();
		}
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
		OnScreenLog.Add("ERROR: " + msg.Text);
	}

	private void OnGotDialogResult(Messages.PluginMessage msg)
	{
		Common.CommonDialogResult result = Common.GetResult();
		OnScreenLog.Add("Dialog result: " + result);
	}

	private void OnGotIMEDialogResult(Messages.PluginMessage msg)
	{
		Ime.ImeDialogResult result = Ime.GetResult();
		OnScreenLog.Add("IME result: " + result.result);
		OnScreenLog.Add("IME button: " + result.button);
		OnScreenLog.Add("IME text: " + result.text);
		if (result.result == Ime.EnumImeDialogResult.RESULT_OK)
		{
			imeText = result.text;
		}
	}

	private void Update()
	{
		Main.Update();
		if (waitTime > 0f)
		{
			waitTime -= Time.deltaTime;
			if (waitTime <= 0f)
			{
				waitTime = 0f;
				Common.Close();
			}
		}
		if (progressDelay > 0f)
		{
			progressDelay -= Time.deltaTime;
			if (progressDelay <= 0f)
			{
				progressDelay = 0f;
			}
		}
		else if (progressTime > 0f)
		{
			progressTime -= Time.deltaTime;
			if (progressTime <= 0f)
			{
				progressTime = 0f;
				Common.Close();
			}
			float num = (5f - progressTime) / 5f;
			int num2 = (int)(num * 100f);
			Common.SetProgressBarPercent(num2);
			Common.SetProgressBarMessage("Coming Soon - " + num2);
		}
	}
}
#endif
