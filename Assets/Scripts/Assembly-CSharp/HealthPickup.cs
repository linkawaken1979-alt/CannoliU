public class HealthPickup : Pickup
{
	public float amount;

	protected override bool OnPickup(Unit unit)
	{
		LevelGameState.Instance.HealUnitWithEffect(unit, amount, base.transform.position);
		return false;
	}
}
