public class DifficultyType
{
	public int ID { get; set; }

	public float PlayerDamageFactor { get; set; }

	public float PlayerDamageReceivedFactor { get; set; }

	public float ExtraSpawnsFactor { get; set; }

	public bool ToughAI { get; set; }

	public string LanguageID { get; set; }

	public DifficultyType(int id, float playerDamageFactor, float playerDamageReceivedFactor, float extraSpawnsFactor, bool toughAI, string languageID)
	{
		ID = id;
		PlayerDamageFactor = playerDamageFactor;
		PlayerDamageReceivedFactor = playerDamageReceivedFactor;
		ExtraSpawnsFactor = extraSpawnsFactor;
		ToughAI = toughAI;
		LanguageID = languageID;
	}

	public DifficultyType(DifficultyType difficultyType)
	{
		ID = difficultyType.ID;
		PlayerDamageFactor = difficultyType.PlayerDamageFactor;
		PlayerDamageReceivedFactor = difficultyType.PlayerDamageReceivedFactor;
		ExtraSpawnsFactor = difficultyType.ExtraSpawnsFactor;
		ToughAI = difficultyType.ToughAI;
		LanguageID = difficultyType.LanguageID;
	}
}
