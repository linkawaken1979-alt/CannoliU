public class ShieldType
{
	public string PrefabPath { get; private set; }

	public string NameInUnitPrefab { get; private set; }

	public float ShieldHitDuration { get; private set; }

	public ParticleEffectType ParticleEffectType { get; private set; }

	public ShieldType(string prefabPath, string nameInUnitPrefab, float shieldHitDuration, ParticleEffectType particleEffectType)
	{
		PrefabPath = prefabPath;
		NameInUnitPrefab = nameInUnitPrefab;
		ShieldHitDuration = shieldHitDuration;
		ParticleEffectType = particleEffectType;
	}
}
