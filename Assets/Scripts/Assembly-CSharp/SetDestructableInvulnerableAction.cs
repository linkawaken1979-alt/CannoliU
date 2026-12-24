public class SetDestructableInvulnerableAction : LevelAction
{
	public Destructable destructable;

	public bool invulnerable = true;

	public override void DoAction(ITrigger trigger)
	{
		if (destructable != null)
		{
			destructable.IsInvulnerable = invulnerable;
		}
	}
}
