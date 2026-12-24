using UnityEngine;

public class PlayerLoginWindow : UIWindow
{
	private UILabel profileNameLbl;

	private UI2DSprite changeProfileSprite;

	public PlayerLoginWindow()
	{
		backSpeechControlEnabled = false;
		Open();
	}

	public override void Open()
	{
		base.Open();
		menu = UIManager.Instance.ActivateMenu("PlayerLoginWindow", true).transform;
		profileNameLbl = UIManager.Instance.FindLabel(menu, "ProfileName");
		changeProfileSprite = UIManager.Instance.Find2DSprite(menu, "BtnIcon");
		changeProfileSprite.sprite2D = Resources.Load<Sprite>("textures/ui/controllers/asianfonticons/AButtonWiiU");
	}

	public override void Hide()
	{
		base.Hide();
		UIManager.Instance.ActivateMenu("PlayerLoginWindow", false);
	}

	public override void Close()
	{
		base.Close();
	}

	public override void Update()
	{
		base.Update();
	}

	private void ChangeProfileName(string newName)
	{
		profileNameLbl.text = newName;
	}
}
