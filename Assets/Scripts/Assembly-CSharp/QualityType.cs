using UnityEngine;

public class QualityType
{
	public Vector2 BulletCasingsCleanTimeLimits { get; set; }

	public Vector2 DestructablePartsCleanTimeLimits { get; set; }

	public Vector2 UnitDeadCleanTimeLimits { get; set; }

	public Vector2 UnitPartsCleanTimeLimits { get; set; }

	public Vector2 ElectrocutionEffectCleanTimeLimits { get; set; }

	public float SplinterFactor { get; set; }

	public bool UsesHDPictures { get; set; }

	public QualityType(Vector2 bulletCasingsCleanTimeLimits, Vector2 destructablePartsCleanTimeLimits, Vector2 unitDeadCleanTimeLimits, Vector2 unitPartsCleanTimeLimits, Vector2 electrocutionEffectCleanTimeLimits, float splinterFactor, bool usesHDPictures)
	{
		BulletCasingsCleanTimeLimits = bulletCasingsCleanTimeLimits;
		DestructablePartsCleanTimeLimits = destructablePartsCleanTimeLimits;
		UnitDeadCleanTimeLimits = unitDeadCleanTimeLimits;
		UnitPartsCleanTimeLimits = unitPartsCleanTimeLimits;
		ElectrocutionEffectCleanTimeLimits = electrocutionEffectCleanTimeLimits;
		SplinterFactor = splinterFactor;
		UsesHDPictures = usesHDPictures;
	}
}
