public class AchievementsWindow : UIWindow
{
	public AchievementsWindow()
	{
		backSpeechControlEnabled = false;
		Open();
	}

	public override void Open()
	{
		base.Open();
		AchievementUI.OpenWindow(Close);
	}

	public override void Hide()
	{
		base.Hide();
	}

	public override void Close()
	{
		AchievementUI.CloseWindow();
		base.Close();
	}
}
