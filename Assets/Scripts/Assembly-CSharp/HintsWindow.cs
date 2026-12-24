public class HintsWindow : UIWindow
{
	public HintsWindow()
	{
		Open();
	}

	public override void Open()
	{
		base.Open();
		menu = UIManager.Instance.ActivateMenu("HintsMenu", true).transform;
		UIManager.Instance.AddClickEvent(UIManager.Instance.FindButton(UIManager.Instance.FindWindowRoot("HintsMenu"), "BackBtn"), OnBack);
	}

	public override void Update()
	{
		base.Update();
	}

	public override void Hide()
	{
		base.Hide();
		UIManager.Instance.ActivateMenu("HintsMenu", false);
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
