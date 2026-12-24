public class UnitAISpawnType
{
	public float RequiredWeight { get; private set; }

	public float GeneratedWeight { get; private set; }

	public bool CanSpawn { get; private set; }

	public float SpawnBehindWeightFactor { get; private set; }

	public bool CanSpawnBehind
	{
		get
		{
			return SpawnBehindWeightFactor > 0f;
		}
	}

	public int MaxSimultaneousSpawns { get; set; }

	public UnitAISpawnType(float requiredWeight, float generatedWeight, float spawnBehindWeightFactor, bool canSpawn = true, int maxSimultaneousSpawns = -1)
	{
		RequiredWeight = requiredWeight;
		GeneratedWeight = generatedWeight;
		SpawnBehindWeightFactor = spawnBehindWeightFactor;
		CanSpawn = canSpawn;
		MaxSimultaneousSpawns = maxSimultaneousSpawns;
	}
}
