public class CheatsWindow : UIWindow
{
	private UIToggle invulnerableToggle;

	private UIToggle extraDamageToggle;

	private UIToggle noReloadToggle;

	private UIToggle unstoppableToggle;

	private UIToggle infiniteAmmoToggle;

	private UILabel warningLbl;

	public CheatsWindow()
	{
		Open();
	}

	public override void Open()
	{
		base.Open();
		menu = UIManager.Instance.ActivateMenu("CheatsMenu", true).transform;
		invulnerableToggle = UIManager.Instance.FindToggle(menu, "InvulnerableToggle");
		invulnerableToggle.value = Cheats.Invulnerable;
		UIManager.Instance.AddClickEvent(invulnerableToggle, OnInvulnerableToggle);
		extraDamageToggle = UIManager.Instance.FindToggle(menu, "ExtraDamageToggle");
		extraDamageToggle.value = Cheats.IncreasedDamage;
		UIManager.Instance.AddClickEvent(extraDamageToggle, OnExtraDamageToggle);
		noReloadToggle = UIManager.Instance.FindToggle(menu, "NoReloadToggle");
		noReloadToggle.value = Cheats.NoReload;
		UIManager.Instance.AddClickEvent(noReloadToggle, OnNoReloadToggle);
		unstoppableToggle = UIManager.Instance.FindToggle(menu, "UnstoppableToggle");
		unstoppableToggle.value = Cheats.Unstoppable;
		UIManager.Instance.AddClickEvent(unstoppableToggle, OnUnstoppableToggle);
		infiniteAmmoToggle = UIManager.Instance.FindToggle(menu, "InfiniteAmmoToggle");
		infiniteAmmoToggle.value = Cheats.InfiniteAmmo;
		UIManager.Instance.AddClickEvent(infiniteAmmoToggle, OnInfiniteAmmoToggle);
		UIButton button = UIManager.Instance.FindButton(menu, "BackBtn");
		UIManager.Instance.AddClickEvent(button, OnBack);
		warningLbl = UIManager.Instance.FindLabel(menu, "WarningLbl");
		warningLbl.GetComponent<UITranslatable>().ID = "CHEAT_WARNING_PS";
		UpdateCheatWarning();
	}

	public override void Hide()
	{
		base.Hide();
		UIManager.Instance.ActivateMenu("CheatsMenu", false);
	}

	public override void Close()
	{
		base.Close();
	}

	private void OnInvulnerableToggle()
	{
		bool flag = !Cheats.Invulnerable;
		invulnerableToggle.value = flag;
		Cheats.EnableInvulnerableMode(flag);
		UpdateCheatWarning();
	}

	private void OnExtraDamageToggle()
	{
		bool flag = !Cheats.IncreasedDamage;
		extraDamageToggle.value = flag;
		Cheats.EnableIncreasedDamage(flag);
		UpdateCheatWarning();
	}

	private void OnNoReloadToggle()
	{
		bool flag = !Cheats.NoReload;
		noReloadToggle.value = flag;
		Cheats.EnableNoReload(flag);
		UpdateCheatWarning();
	}

	private void OnUnstoppableToggle()
	{
		bool flag = !Cheats.Unstoppable;
		unstoppableToggle.value = flag;
		Cheats.EnableUnstoppableMode(flag);
		UpdateCheatWarning();
	}

	private void OnInfiniteAmmoToggle()
	{
		bool flag = !Cheats.InfiniteAmmo;
		infiniteAmmoToggle.value = flag;
		Cheats.EnableInfiniteAmmo(flag);
		UpdateCheatWarning();
	}

	private void UpdateCheatWarning()
	{
		warningLbl.gameObject.SetActive(Cheats.HasCheatsEnabled);
	}

	private void OnBack()
	{
		Close();
	}
}
