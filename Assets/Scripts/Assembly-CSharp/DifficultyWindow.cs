public class DifficultyWindow : UIWindow
{
	public static int DifficultyIndex;

	private int defaultDifficultyIndex;

	private ManagePlayersWindow managePlayersWindow;

	private ManagePlayersConsoleWindow managePlayersConsoleWindow;

	private bool ingame;

	public DifficultyWindow(bool ingame, int defaultDifficultyIndex = 1)
	{
		this.ingame = ingame;
		this.defaultDifficultyIndex = defaultDifficultyIndex;
		Open();
	}

	public override void Open()
	{
		base.Open();
		menu = UIManager.Instance.ActivateMenu("DifficultyMenu", true).transform;
		UIManager.Instance.AddClickEvent(UIManager.Instance.FindButton(menu, "BackBtn"), Close);
		UIButton uIButton = UIManager.Instance.FindButton(menu, "NextBtn");
		uIButton.gameObject.SetActive(true);
		DifficultyType[] difficultyTypes = Data.difficultyTypes;
		foreach (DifficultyType difficultyType in difficultyTypes)
		{
			UIButton uIButton2 = UIManager.Instance.FindButton(menu, "Btn" + difficultyType.ID);
			uIButton2.gameObject.GetComponent<UILabel>().text = Language.Get(difficultyType.LanguageID);
			int index = difficultyType.ID;
			if (index == defaultDifficultyIndex)
			{
				UICamera.selectedObject = uIButton2.gameObject;
			}
			UIManager.Instance.AddClickEvent(uIButton2, () =>
			{
				DifficultyIndex = index;
				SettingsSave.WriteSaveSettingsFileToPlayerPrefs();
				if (ingame)
				{
					OnBack();
				}
				else
				{
					ContinueToManagePlayers();
				}
			});
		}
		UIManager.Instance.FindButton(menu, "Btn4").gameObject.SetActive(false);
	}

	public override void Hide()
	{
		base.Hide();
		UIManager.Instance.ActivateMenu("DifficultyMenu", false);
	}

	public override void Close()
	{
		base.Close();
	}

	public override void Update()
	{
		base.Update();
		if (managePlayersWindow != null)
		{
			managePlayersWindow.Update();
		}
		if (managePlayersConsoleWindow != null)
		{
			managePlayersConsoleWindow.Update();
		}
	}

	private void OnBack()
	{
		Close();
	}

	private void ContinueToManagePlayers()
	{
		Hide();
		managePlayersConsoleWindow = new ManagePlayersConsoleWindow();
		managePlayersConsoleWindow.Closed += OnClosedManagePlayersWindow;
	}

	private void OnClosedManagePlayersWindow()
	{
		managePlayersWindow = null;
		managePlayersConsoleWindow = null;
		Open();
	}
}
