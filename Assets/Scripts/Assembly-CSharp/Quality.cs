using UnityEngine;

public static class Quality
{
	private static bool preload;

	public static QualityType ActiveQualityType { get; set; }

	public static float RandomUnitDeadCleanTime
	{
		get
		{
			return RandomValue(ActiveQualityType.UnitDeadCleanTimeLimits);
		}
	}

	public static bool SpawnBulletCasings
	{
		get
		{
			return ActiveQualityType.BulletCasingsCleanTimeLimits.y > 0f;
		}
	}

	public static float RandomUnitPartsCleanTime
	{
		get
		{
			return RandomValue(ActiveQualityType.UnitPartsCleanTimeLimits);
		}
	}

	public static float RandomBulletCasingsCleanTime
	{
		get
		{
			return RandomValue(ActiveQualityType.BulletCasingsCleanTimeLimits);
		}
	}

	public static float RandomDestructablePartsCleanTime
	{
		get
		{
			return RandomValue(ActiveQualityType.DestructablePartsCleanTimeLimits);
		}
	}

	public static float SplinterFactor
	{
		get
		{
			return ActiveQualityType.SplinterFactor;
		}
	}

	public static bool UsesHDPictures
	{
		get
		{
			return ActiveQualityType.UsesHDPictures;
		}
	}

	public static string Prefix
	{
		get
		{
			return (!ActiveQualityType.UsesHDPictures) ? "SD" : "HD";
		}
	}

	public static float ElectrocutionEffectCleanTime
	{
		get
		{
			return RandomValue(ActiveQualityType.ElectrocutionEffectCleanTimeLimits);
		}
	}

	public static bool PreloadObjects
	{
		get
		{
			return preload;
		}
	}

	static Quality()
	{
		ChangeToPCQuality();
#if UNITY_WIIU
		preload = false;
#else
		preload = SystemInfo.systemMemorySize > 550;
#endif
	}

	private static float RandomValue(Vector2 limits)
	{
		return Random.Range(limits.x, limits.y);
	}

	public static void ChangeToPCQuality()
	{
		ActiveQualityType = new QualityType(new Vector2(3f, 4f), new Vector2(8f, 9f), new Vector2(10f, 11f), new Vector2(10f, 11f), new Vector2(10f, 11f), 1f, true);
	}

	public static void ChangeToLowQuality()
	{
		ActiveQualityType = new QualityType(new Vector2(0f, 0f), new Vector2(2f, 2.5f), new Vector2(2f, 2.3f), new Vector2(2f, 2.3f), new Vector2(3f, 3.2f), 0.1f, false);
	}

	public static void ChangeToEffectsQuality(int effectsLevel)
	{
		if (effectsLevel <= 0)
		{
			ChangeToLowQuality();
		}
		else if (effectsLevel == 1)
		{
			ActiveQualityType = new QualityType(new Vector2(1.5f, 2.5f), new Vector2(4f, 5f), new Vector2(4f, 5f), new Vector2(4f, 5f), new Vector2(5f, 6f), 0.4f, false);
		}
		else
		{
			ChangeToPCQuality();
		}
		ApplyDebrisTime(WiiUOptions.DebrisTime);
	}

	public static void ApplyDebrisTime(int debrisTime)
	{
		if (ActiveQualityType == null)
		{
			return;
		}
		QualityType qualityType = ActiveQualityType;
		if (debrisTime == WiiUOptions.DebrisOff)
		{
			qualityType.BulletCasingsCleanTimeLimits = Vector2.zero;
			qualityType.DestructablePartsCleanTimeLimits = Vector2.zero;
			qualityType.UnitDeadCleanTimeLimits = Vector2.zero;
			qualityType.UnitPartsCleanTimeLimits = Vector2.zero;
			qualityType.ElectrocutionEffectCleanTimeLimits = Vector2.zero;
			qualityType.SplinterFactor = 0f;
			return;
		}
		float timeScale = 1f;
		float splinterScale = 1f;
		if (debrisTime == WiiUOptions.DebrisShort)
		{
			timeScale = 0.4f;
			splinterScale = 0.5f;
		}
		else if (debrisTime == WiiUOptions.DebrisLong)
		{
			timeScale = 1.6f;
			splinterScale = 1.25f;
		}
		if (timeScale != 1f)
		{
			qualityType.BulletCasingsCleanTimeLimits *= timeScale;
			qualityType.DestructablePartsCleanTimeLimits *= timeScale;
			qualityType.UnitDeadCleanTimeLimits *= timeScale;
			qualityType.UnitPartsCleanTimeLimits *= timeScale;
			qualityType.ElectrocutionEffectCleanTimeLimits *= timeScale;
		}
		if (splinterScale != 1f)
		{
			qualityType.SplinterFactor = Mathf.Min(1f, qualityType.SplinterFactor * splinterScale);
		}
	}
}
