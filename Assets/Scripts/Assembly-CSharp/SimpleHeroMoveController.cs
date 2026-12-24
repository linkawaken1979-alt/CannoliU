public class SimpleHeroMoveController : HeroController
{
	private float movement;

	public SimpleHeroMoveController(float horizontalMovement)
	{
		movement = horizontalMovement;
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
		base.HorizontalMovement = movement;
	}

	public override void LinkKeyBindings(Data.KeybindingTypeId newKeybindingType)
	{
	}

	public override void IgnoreJoinButton()
	{
	}
}
