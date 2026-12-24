public class VersusDifficultyType
{
	public float KickDelay { get; private set; }

	public float AttackDelay { get; private set; }

	public float GrenadeCheckDelay { get; private set; }

	public float ReloadReactionTime { get; private set; }

	public float PredictFactor { get; private set; }

	public float SlowdownFactor { get; private set; }

	public bool AllowTurnToShoot { get; private set; }

	public string LanguageID { get; private set; }

	public VersusDifficultyType(float kickDelay, float attackDelay, float grenadeCheckDelay, float reloadReactionTime, float predictFactor, float slowdownFactor, bool allowTurnToShoot, string languageID)
	{
		KickDelay = kickDelay;
		AttackDelay = attackDelay;
		GrenadeCheckDelay = grenadeCheckDelay;
		ReloadReactionTime = reloadReactionTime;
		PredictFactor = predictFactor;
		SlowdownFactor = slowdownFactor;
		AllowTurnToShoot = allowTurnToShoot;
		LanguageID = languageID;
	}
}
