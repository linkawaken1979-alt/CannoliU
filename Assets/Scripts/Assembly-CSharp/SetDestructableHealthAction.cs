public class SetDestructableHealthAction : LevelAction
{
	public Destructable destructable;

	public float newHealth = 1f;

	public override void DoAction(ITrigger trigger)
	{
		if (destructable != null)
		{
			destructable.SetHealth(newHealth);
		}
	}
}
