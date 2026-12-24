using UnityEngine;

public class MessageMenuWindow : UIWindow
{
	private UILabel messageLbl;

	public MessageMenuWindow(string message, float scale = 1f, int fontSize = 40)
	{
		menu = UIManager.Instance.ActivateMenu("MessageMenu", true).transform;
		menu.transform.localScale = Vector3.one * scale;
		messageLbl = UIManager.Instance.FindLabel(menu, "MessageLabel");
		messageLbl.fontSize = fontSize;
		messageLbl.text = message.Replace("/n", "\n");
	}

	public override void Open()
	{
		base.Open();
	}

	public override void Hide()
	{
		base.Hide();
		UIManager.Instance.ActivateMenu("MessageMenu", false);
	}

	public override void Close()
	{
		base.Close();
	}
}
