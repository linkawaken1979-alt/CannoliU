public class UnitBodyArmorType
{
	public string NameInPrefab { get; private set; }

	public bool HasSeparateBackArmor
	{
		get
		{
			return BackNameInPrefab != null;
		}
	}

	public string BackNameInPrefab { get; private set; }

	public string AnimatorParameterWhenHit { get; private set; }

	public ParticleEffectType ParticleEffectType { get; private set; }

	public bool IsCircular { get; private set; }

	public bool HasTopAndBottomPoints { get; private set; }

	public UnitBodyArmorType(string nameInPrefab, string backNameInPrefab, string animatorParameterWhenHit, ParticleEffectType particleEffectType, bool hasTopAndBottomPoints, bool isCircular)
	{
		NameInPrefab = nameInPrefab;
		BackNameInPrefab = backNameInPrefab;
		AnimatorParameterWhenHit = animatorParameterWhenHit;
		ParticleEffectType = particleEffectType;
		HasTopAndBottomPoints = hasTopAndBottomPoints;
		IsCircular = isCircular;
	}
}
