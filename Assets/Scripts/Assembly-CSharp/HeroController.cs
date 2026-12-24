public abstract class HeroController : UnitController
{
	protected bool ignoreJoinButton;

	public KeybindingType KeybindingType { get; protected set; }

	public abstract bool PressedStart();

	public abstract bool PressedBack();

	public abstract bool PressedJoinBtn();

	public abstract void IgnoreJoinButton();

	public abstract void LinkKeyBindings(Data.KeybindingTypeId keybindingType);

	public bool PressedAnyButton()
	{
		if (WiiUControllerInput.AnyPressed)
		{
			return true;
		}
		bool flag = false;
		for (int i = 0; i < KeybindingType.ActionDefaultKeyLinks.Length; i++)
		{
			string action = KeybindingType.GetAction(i);
			if (cInput.IsKeyDefined(action))
			{
				flag = cInput.GetKeyDown(action);
				if (flag)
				{
					break;
				}
			}
		}
		return flag;
	}

	public override void Update()
	{
		base.Update();
	}
}
