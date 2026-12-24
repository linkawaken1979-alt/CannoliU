public class CreditsWindow : UIWindow
{
	public CreditsWindow()
	{
		Open();
	}

	public override void Open()
	{
		base.Open();
		menu = UIManager.Instance.ActivateMenu("CreditsMenu", true).transform;
		UIManager.Instance.AddClickEvent(UIManager.Instance.FindButton(UIManager.Instance.FindWindowRoot("CreditsMenu"), "BackBtn"), OnBack);
	}

	public override void Hide()
	{
		base.Hide();
		UIManager.Instance.ActivateMenu("CreditsMenu", false);
	}

	public override void Close()
	{
		base.Close();
	}

	private void OnBack()
	{
		Close();
	}
}
