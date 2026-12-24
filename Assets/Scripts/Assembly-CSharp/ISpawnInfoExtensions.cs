public static class ISpawnInfoExtensions
{
	public static bool CanSpawnUnitsCloserToGoal(this ISpawnInfo iSpawnInfo)
	{
		return iSpawnInfo.CloserToGoalSpawnType() != Data.SpawnType.NONE;
	}

	public static bool CanSpawnUnitsFurtherFromGoal(this ISpawnInfo iSpawnInfo)
	{
		return iSpawnInfo.FurtherFromGoalSpawnType() != Data.SpawnType.NONE;
	}

	public static bool CanSpawnUnits(this ISpawnInfo iSpawnInfo)
	{
		return iSpawnInfo.CanSpawnUnitsCloserToGoal() || iSpawnInfo.CanSpawnUnitsFurtherFromGoal();
	}
}
