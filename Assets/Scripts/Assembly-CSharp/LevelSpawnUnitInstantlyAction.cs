public class LevelSpawnUnitInstantlyAction : LevelAction, ITrigger, IUnitTrigger
{
	public Data.UnitTypeId spawnedUnitType = Data.UnitTypeId.ZOMBIE_PAULIE;

	public LevelAction onSpawn;

	public bool unitsAreAlerted;

	public string spawnTag;

	private Unit lastSpawnedUnit;

	public Unit TriggeringUnit
	{
		get
		{
			return lastSpawnedUnit;
		}
	}

	public override void DoAction(ITrigger trigger)
	{
		UnitType unitType = Data.UnitTypeId2Object(spawnedUnitType);
		lastSpawnedUnit = LevelGameState.Instance.SpawnNewAI(unitType, base.transform.position, unitsAreAlerted, spawnTag, false);
		if (onSpawn != null)
		{
			onSpawn.DoAction(this);
		}
	}
}
