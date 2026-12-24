public class NullHeroController : HeroController
{
	public NullHeroController()
	{
		base.HorizontalMovement = 0f;
		base.WantToAttack = false;
	}

	public override bool PressedStart()
	{
		return false;
	}

	public override bool PressedBack()
	{
		return false;
	}

	public override bool PressedJoinBtn()
	{
		return false;
	}

	public override void Update()
	{
	}

	public override void LinkKeyBindings(Data.KeybindingTypeId newKeybindingType)
	{
	}

	public override void IgnoreJoinButton()
	{
	}
}
