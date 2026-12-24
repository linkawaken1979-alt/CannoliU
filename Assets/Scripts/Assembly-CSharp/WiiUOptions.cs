using UnityEngine;

public static class WiiUOptions
{
	public const int DisplayTVAndGamePad = 0;

	public const int DisplayTVOnly = 1;

	public const int DisplayGamePadOnly = 2;

	public const int PerformanceFast = 0;

	public const int PerformanceBalanced = 1;

	public const int PerformanceQuality = 2;

	public const int PerformanceCustom = 3;

	public const int EffectsLow = 0;

	public const int EffectsNormal = 1;

	public const int EffectsHigh = 2;

	public const int TextureFull = 0;

	public const int TextureHalf = 1;

	public const int TextureQuarter = 2;

	public const int TextureEighth = 3;

	public const int EffectDistanceShort = 0;

	public const int EffectDistanceNormal = 1;

	public const int EffectDistanceFar = 2;

	public const int ParticleDensityLow = 0;

	public const int ParticleDensityMedium = 1;

	public const int ParticleDensityHigh = 2;

	public const int DebrisShort = 0;

	public const int DebrisNormal = 1;

	public const int DebrisLong = 2;

	public const int DebrisOff = 3;

	public const int DynamicLightsOff = 0;

	public const int DynamicLightsLow = 1;

	public const int DynamicLightsHigh = 2;

	public const int OverlayOff = 0;

	public const int OverlayFps = 1;

	public const int OverlayFull = 2;

	public const int FrameLimit30 = 30;

	public const int FrameLimit60 = 60;

	public const int PhysicsLow = 0;

	public const int PhysicsNormal = 1;

	public const int PhysicsHigh = 2;

	public const string KeyDisplayMode = "WiiUDisplayMode";

	public const string KeyShowFps = "WiiUShowFps";

	public const string KeyPhysicsLimit = "WiiUPhysicsLimit";

	public const string KeyZombieLimit = "WiiUZombieLimit";

	public const string KeyZombieLimitVersion = "WiiUZombieLimitVersion";

	public const string KeyHalfResTextures = "WiiUHalfResTextures";

	private const string KeyQualityLevel = "WiiUQualityLevel";

	private const string KeyOptionsVersion = "WiiUOptionsVersion";

	private const string KeyPerformancePreset = "WiiUPerformancePreset";

	private const string KeyEffectsQuality = "WiiUEffectsQuality";

	private const string KeyTextureQuality = "WiiUTextureQuality";

	private const string KeyFrameLimit = "WiiUFrameLimit";

	private const string KeyEffectDistance = "WiiUEffectDistance";

	private const string KeyParticleDensity = "WiiUParticleDensity";

	private const string KeyDebrisTime = "WiiUDebrisTime";

	private const string KeyDynamicLights = "WiiUDynamicLights";

	private const string KeyOverlayMode = "WiiUOverlayMode";

	private const int OptionsVersion = 2;

	private const int DefaultZombieLimitIndex = 5;

	public static readonly int[] ZombieLimitValues = new int[]
	{
		0,
		10,
		15,
		20,
		30,
		40,
		60,
		80
	};

	private static readonly int[] OldZombieLimitValues = new int[]
	{
		0,
		20,
		30,
		40,
		60,
		80
	};

	private static int zombieCountFrame = -1;

	private static int zombieCountCache;

	public static bool IsLowQuality
	{
		get
		{
			return EffectsQuality != EffectsHigh;
		}
	}

	public static bool IsVeryLowQuality
	{
		get
		{
			return EffectsQuality == EffectsLow;
		}
	}

	public static int PerformancePreset
	{
		get
		{
			return Mathf.Clamp(AdvancedPlayerPrefs.GetInt(KeyPerformancePreset, PerformanceBalanced), PerformanceFast, PerformanceCustom);
		}
		set
		{
			int value2 = Mathf.Clamp(value, PerformanceFast, PerformanceCustom);
			AdvancedPlayerPrefs.SetInt(KeyPerformancePreset, value2);
			AdvancedPlayerPrefs.Flush(true);
			if (value2 != PerformanceCustom)
			{
				ApplyPresetValues(value2);
			}
		}
	}

	public static int EffectsQuality
	{
		get
		{
			return Mathf.Clamp(AdvancedPlayerPrefs.GetInt(KeyEffectsQuality, EffectsNormal), EffectsLow, EffectsHigh);
		}
		set
		{
			int value2 = Mathf.Clamp(value, EffectsLow, EffectsHigh);
			if (value2 == EffectsQuality)
			{
				return;
			}
			AdvancedPlayerPrefs.SetInt(KeyEffectsQuality, value2);
			AdvancedPlayerPrefs.Flush(true);
			MarkPresetCustom();
			ApplyQuality();
		}
	}

	public static int TextureQuality
	{
		get
		{
			return Mathf.Clamp(AdvancedPlayerPrefs.GetInt(KeyTextureQuality, TextureHalf), TextureFull, TextureEighth);
		}
		set
		{
			int value2 = Mathf.Clamp(value, TextureFull, TextureEighth);
			if (value2 == TextureQuality)
			{
				return;
			}
			AdvancedPlayerPrefs.SetInt(KeyTextureQuality, value2);
			AdvancedPlayerPrefs.Flush(true);
			MarkPresetCustom();
			ApplyQuality();
		}
	}

	public static int FrameLimit
	{
		get
		{
			return (AdvancedPlayerPrefs.GetInt(KeyFrameLimit, FrameLimit60) == FrameLimit30) ? FrameLimit30 : FrameLimit60;
		}
		set
		{
			int value2 = ((value <= FrameLimit30) ? FrameLimit30 : FrameLimit60);
			if (value2 == FrameLimit)
			{
				return;
			}
			AdvancedPlayerPrefs.SetInt(KeyFrameLimit, value2);
			AdvancedPlayerPrefs.Flush(true);
			ApplyFrameLimit();
		}
	}

	public static bool HalfResTextures
	{
		get
		{
			return TextureQuality != TextureFull;
		}
		set
		{
			TextureQuality = (value ? TextureHalf : TextureFull);
		}
	}

	public static int DisplayMode
	{
		get
		{
			return Mathf.Clamp(AdvancedPlayerPrefs.GetInt(KeyDisplayMode, DisplayTVAndGamePad), DisplayTVAndGamePad, DisplayGamePadOnly);
		}
		set
		{
			int value2 = Mathf.Clamp(value, DisplayTVAndGamePad, DisplayGamePadOnly);
			if (value2 == DisplayMode)
			{
				return;
			}
			AdvancedPlayerPrefs.SetInt(KeyDisplayMode, value2);
			AdvancedPlayerPrefs.Flush(true);
			MarkPresetCustom();
			DisplayModeApply.NotifyChanged();
		}
	}

	public static int OverlayMode
	{
		get
		{
			int mode = AdvancedPlayerPrefs.GetInt(KeyOverlayMode, -1);
			if (mode >= OverlayOff && mode <= OverlayFull)
			{
				return mode;
			}
			return AdvancedPlayerPrefs.GetBool(KeyShowFps, false) ? OverlayFull : OverlayOff;
		}
		set
		{
			int value2 = Mathf.Clamp(value, OverlayOff, OverlayFull);
			if (value2 == OverlayMode)
			{
				return;
			}
			AdvancedPlayerPrefs.SetInt(KeyOverlayMode, value2);
			AdvancedPlayerPrefs.Flush(true);
		}
	}

	public static bool ShowFps
	{
		get
		{
			return OverlayMode != OverlayOff;
		}
		set
		{
			OverlayMode = value ? OverlayFull : OverlayOff;
		}
	}

	public static int EffectDistance
	{
		get
		{
			return Mathf.Clamp(AdvancedPlayerPrefs.GetInt(KeyEffectDistance, EffectDistanceNormal), EffectDistanceShort, EffectDistanceFar);
		}
		set
		{
			int value2 = Mathf.Clamp(value, EffectDistanceShort, EffectDistanceFar);
			if (value2 == EffectDistance)
			{
				return;
			}
			AdvancedPlayerPrefs.SetInt(KeyEffectDistance, value2);
			AdvancedPlayerPrefs.Flush(true);
			MarkPresetCustom();
		}
	}

	public static float EffectCullMargin
	{
		get
		{
			int distance = EffectDistance;
			if (distance == EffectDistanceShort)
			{
				return 1.5f;
			}
			if (distance == EffectDistanceFar)
			{
				return 12f;
			}
			return 6f;
		}
	}

	public static int ParticleDensity
	{
		get
		{
			return Mathf.Clamp(AdvancedPlayerPrefs.GetInt(KeyParticleDensity, ParticleDensityMedium), ParticleDensityLow, ParticleDensityHigh);
		}
		set
		{
			int value2 = Mathf.Clamp(value, ParticleDensityLow, ParticleDensityHigh);
			if (value2 == ParticleDensity)
			{
				return;
			}
			AdvancedPlayerPrefs.SetInt(KeyParticleDensity, value2);
			AdvancedPlayerPrefs.Flush(true);
			MarkPresetCustom();
		}
	}

	public static int DebrisTime
	{
		get
		{
			return Mathf.Clamp(AdvancedPlayerPrefs.GetInt(KeyDebrisTime, DebrisNormal), DebrisShort, DebrisOff);
		}
		set
		{
			int value2 = Mathf.Clamp(value, DebrisShort, DebrisOff);
			if (value2 == DebrisTime)
			{
				return;
			}
			AdvancedPlayerPrefs.SetInt(KeyDebrisTime, value2);
			AdvancedPlayerPrefs.Flush(true);
			MarkPresetCustom();
			ApplyQuality();
		}
	}

	public static int DynamicLights
	{
		get
		{
			return Mathf.Clamp(AdvancedPlayerPrefs.GetInt(KeyDynamicLights, DynamicLightsOff), DynamicLightsOff, DynamicLightsHigh);
		}
		set
		{
			int value2 = Mathf.Clamp(value, DynamicLightsOff, DynamicLightsHigh);
			if (value2 == DynamicLights)
			{
				return;
			}
			AdvancedPlayerPrefs.SetInt(KeyDynamicLights, value2);
			AdvancedPlayerPrefs.Flush(true);
			MarkPresetCustom();
			ApplyQuality();
		}
	}

	public static int PhysicsLimit
	{
		get
		{
			return Mathf.Clamp(AdvancedPlayerPrefs.GetInt(KeyPhysicsLimit, PhysicsNormal), PhysicsLow, PhysicsHigh);
		}
		set
		{
			int value2 = Mathf.Clamp(value, PhysicsLow, PhysicsHigh);
			if (value2 == PhysicsLimit)
			{
				return;
			}
			AdvancedPlayerPrefs.SetInt(KeyPhysicsLimit, value2);
			AdvancedPlayerPrefs.Flush(true);
			MarkPresetCustom();
			ApplyPhysics();
		}
	}

	public static int PhysicsVelocityIterations
	{
		get
		{
			int limit = PhysicsLimit;
			if (limit == PhysicsLow)
			{
				return 4;
			}
			if (limit == PhysicsHigh)
			{
				return 8;
			}
			return 6;
		}
	}

	public static int PhysicsPositionIterations
	{
		get
		{
			int limit = PhysicsLimit;
			if (limit == PhysicsLow)
			{
				return 1;
			}
			if (limit == PhysicsHigh)
			{
				return 3;
			}
			return 2;
		}
	}

	public static int ZombieLimitIndex
	{
		get
		{
			return Mathf.Clamp(AdvancedPlayerPrefs.GetInt(KeyZombieLimit, DefaultZombieLimitIndex), 0, ZombieLimitValues.Length - 1);
		}
		set
		{
			int value2 = Mathf.Clamp(value, 0, ZombieLimitValues.Length - 1);
			if (value2 == ZombieLimitIndex)
			{
				return;
			}
			AdvancedPlayerPrefs.SetInt(KeyZombieLimit, value2);
			AdvancedPlayerPrefs.SetInt(KeyZombieLimitVersion, 1);
			AdvancedPlayerPrefs.Flush(true);
			MarkPresetCustom();
		}
	}

	public static int ZombieLimitCount
	{
		get
		{
			return ZombieLimitValues[ZombieLimitIndex];
		}
	}

	public static bool IsZombieLimitReached()
	{
		int limit = ZombieLimitCount;
		if (limit <= 0)
		{
			return false;
		}
		int frame = Time.frameCount;
		if (frame != zombieCountFrame)
		{
			zombieCountFrame = frame;
			zombieCountCache = Unit.CountAliveEnemyAI();
		}
		return zombieCountCache >= limit;
	}

	public static void ApplyQuality()
	{
		EnsureMigrated();
		int effectsLevel = EffectsQuality;
		Quality.ChangeToEffectsQuality(effectsLevel);
		if (effectsLevel == EffectsHigh)
		{
			if (QualitySettings.names.Length > 4)
			{
				QualitySettings.SetQualityLevel(4, true);
			}
		}
		else if (QualitySettings.names.Length > 1)
		{
			QualitySettings.SetQualityLevel(1, true);
		}
		QualitySettings.masterTextureLimit = TextureQuality;
		int dynamicLights = DynamicLights;
		QualitySettings.pixelLightCount = ((dynamicLights == DynamicLightsHigh) ? 3 : ((dynamicLights == DynamicLightsLow) ? 1 : 0));
		ApplyFrameLimit();
	}

	public static void ApplyFrameLimit()
	{
		if (FrameLimit == FrameLimit30)
		{
			QualitySettings.vSyncCount = 0;
			Application.targetFrameRate = FrameLimit30;
		}
		else
		{
			QualitySettings.vSyncCount = 1;
			Application.targetFrameRate = FrameLimit60;
		}
	}

	public static void ApplyPhysics()
	{
#if UNITY_WIIU
		WiiUPhysicsTuning.Apply();
#endif
	}

	public static void ApplyAll()
	{
		ApplyQuality();
		ApplyPhysics();
		DisplayModeApply.NotifyChanged();
	}

	public static void ResetToDefaults()
	{
		AdvancedPlayerPrefs.SetInt(KeyOptionsVersion, OptionsVersion);
		AdvancedPlayerPrefs.SetInt(KeyPerformancePreset, PerformanceBalanced);
		AdvancedPlayerPrefs.SetInt(KeyEffectsQuality, EffectsNormal);
		AdvancedPlayerPrefs.SetInt(KeyTextureQuality, TextureHalf);
		AdvancedPlayerPrefs.SetInt(KeyFrameLimit, FrameLimit60);
		AdvancedPlayerPrefs.SetInt(KeyDisplayMode, DisplayTVAndGamePad);
		AdvancedPlayerPrefs.SetBool(KeyShowFps, false);
		AdvancedPlayerPrefs.SetInt(KeyOverlayMode, OverlayOff);
		AdvancedPlayerPrefs.SetInt(KeyEffectDistance, EffectDistanceNormal);
		AdvancedPlayerPrefs.SetInt(KeyParticleDensity, ParticleDensityMedium);
		AdvancedPlayerPrefs.SetInt(KeyDebrisTime, DebrisNormal);
		AdvancedPlayerPrefs.SetInt(KeyDynamicLights, DynamicLightsOff);
		AdvancedPlayerPrefs.SetInt(KeyPhysicsLimit, PhysicsNormal);
		AdvancedPlayerPrefs.SetInt(KeyZombieLimit, DefaultZombieLimitIndex);
		AdvancedPlayerPrefs.SetInt(KeyZombieLimitVersion, 1);
		AdvancedPlayerPrefs.SetBool(KeyHalfResTextures, true);
		AdvancedPlayerPrefs.Flush(true);
		ApplyAll();
	}

	private static void ApplyPresetValues(int preset)
	{
		int displayMode;
		int textureQuality;
		int effectsQuality;
		int physicsLimit;
		int zombieLimitIndex;
		int effectDistance;
		int particleDensity;
		int debrisTime;
		int dynamicLights;
		if (preset == PerformanceFast)
		{
			displayMode = DisplayTVOnly;
			textureQuality = TextureHalf;
			effectsQuality = EffectsLow;
			physicsLimit = PhysicsLow;
			zombieLimitIndex = 3;
			effectDistance = EffectDistanceShort;
			particleDensity = ParticleDensityLow;
			debrisTime = DebrisShort;
			dynamicLights = DynamicLightsOff;
		}
		else if (preset == PerformanceBalanced)
		{
			displayMode = DisplayTVAndGamePad;
			textureQuality = TextureHalf;
			effectsQuality = EffectsNormal;
			physicsLimit = PhysicsNormal;
			zombieLimitIndex = 5;
			effectDistance = EffectDistanceNormal;
			particleDensity = ParticleDensityMedium;
			debrisTime = DebrisNormal;
			dynamicLights = DynamicLightsOff;
		}
		else
		{
			displayMode = DisplayTVAndGamePad;
			textureQuality = TextureFull;
			effectsQuality = EffectsHigh;
			physicsLimit = PhysicsHigh;
			zombieLimitIndex = 0;
			effectDistance = EffectDistanceFar;
			particleDensity = ParticleDensityHigh;
			debrisTime = DebrisLong;
			dynamicLights = DynamicLightsHigh;
		}
		AdvancedPlayerPrefs.SetInt(KeyOptionsVersion, OptionsVersion);
		AdvancedPlayerPrefs.SetInt(KeyDisplayMode, displayMode);
		AdvancedPlayerPrefs.SetInt(KeyTextureQuality, textureQuality);
		AdvancedPlayerPrefs.SetInt(KeyEffectsQuality, effectsQuality);
		AdvancedPlayerPrefs.SetInt(KeyPhysicsLimit, physicsLimit);
		AdvancedPlayerPrefs.SetInt(KeyZombieLimit, zombieLimitIndex);
		AdvancedPlayerPrefs.SetInt(KeyEffectDistance, effectDistance);
		AdvancedPlayerPrefs.SetInt(KeyParticleDensity, particleDensity);
		AdvancedPlayerPrefs.SetInt(KeyDebrisTime, debrisTime);
		AdvancedPlayerPrefs.SetInt(KeyDynamicLights, dynamicLights);
		AdvancedPlayerPrefs.SetInt(KeyZombieLimitVersion, 1);
		AdvancedPlayerPrefs.SetBool(KeyHalfResTextures, textureQuality != TextureFull);
		AdvancedPlayerPrefs.Flush(true);
		ApplyAll();
	}

	private static void MarkPresetCustom()
	{
		AdvancedPlayerPrefs.SetInt(KeyPerformancePreset, PerformanceCustom);
		AdvancedPlayerPrefs.Flush(true);
	}

	private static void EnsureMigrated()
	{
		int version = AdvancedPlayerPrefs.GetInt(KeyOptionsVersion, 0);
		if (version >= OptionsVersion)
		{
			return;
		}
		if (version < 1)
		{
		bool hadOldOptions = AdvancedPlayerPrefs.HasKey(KeyDisplayMode)
			|| AdvancedPlayerPrefs.HasKey(KeyQualityLevel)
			|| AdvancedPlayerPrefs.HasKey(KeyShowFps)
			|| AdvancedPlayerPrefs.HasKey(KeyPhysicsLimit)
			|| AdvancedPlayerPrefs.HasKey(KeyZombieLimit)
			|| AdvancedPlayerPrefs.HasKey(KeyHalfResTextures)
			|| AdvancedPlayerPrefs.HasKey(KeyZombieLimitVersion);
		if (!AdvancedPlayerPrefs.HasKey(KeyPerformancePreset))
		{
			AdvancedPlayerPrefs.SetInt(KeyPerformancePreset, hadOldOptions ? PerformanceCustom : PerformanceBalanced);
		}
		if (!AdvancedPlayerPrefs.HasKey(KeyEffectsQuality))
		{
			int effects = EffectsNormal;
			if (AdvancedPlayerPrefs.HasKey(KeyQualityLevel))
			{
				int oldQuality = AdvancedPlayerPrefs.GetInt(KeyQualityLevel, 0);
				effects = ((oldQuality == 1) ? EffectsHigh : EffectsLow);
			}
			AdvancedPlayerPrefs.SetInt(KeyEffectsQuality, effects);
		}
		if (!AdvancedPlayerPrefs.HasKey(KeyTextureQuality))
		{
			int texture = (hadOldOptions ? TextureFull : TextureHalf);
			if (AdvancedPlayerPrefs.HasKey(KeyHalfResTextures))
			{
				texture = (AdvancedPlayerPrefs.GetBool(KeyHalfResTextures) ? TextureHalf : TextureFull);
			}
			AdvancedPlayerPrefs.SetInt(KeyTextureQuality, texture);
		}
		if (!AdvancedPlayerPrefs.HasKey(KeyFrameLimit))
		{
			AdvancedPlayerPrefs.SetInt(KeyFrameLimit, FrameLimit60);
		}
		if (AdvancedPlayerPrefs.GetInt(KeyZombieLimitVersion, 0) < 1)
		{
			if (AdvancedPlayerPrefs.HasKey(KeyZombieLimit))
			{
				int oldIndex = Mathf.Clamp(AdvancedPlayerPrefs.GetInt(KeyZombieLimit, 0), 0, OldZombieLimitValues.Length - 1);
				int oldValue = OldZombieLimitValues[oldIndex];
				int newIndex = 0;
				for (int i = 0; i < ZombieLimitValues.Length; i++)
				{
					if (ZombieLimitValues[i] == oldValue)
					{
						newIndex = i;
						break;
					}
				}
				AdvancedPlayerPrefs.SetInt(KeyZombieLimit, newIndex);
			}
			else
			{
				AdvancedPlayerPrefs.SetInt(KeyZombieLimit, (hadOldOptions ? 0 : DefaultZombieLimitIndex));
			}
			AdvancedPlayerPrefs.SetInt(KeyZombieLimitVersion, 1);
		}
		}
		if (version < 2)
		{
			int preset = AdvancedPlayerPrefs.GetInt(KeyPerformancePreset, PerformanceBalanced);
			if (!AdvancedPlayerPrefs.HasKey(KeyEffectDistance))
			{
				AdvancedPlayerPrefs.SetInt(KeyEffectDistance, (preset == PerformanceFast) ? EffectDistanceShort : ((preset == PerformanceQuality) ? EffectDistanceFar : EffectDistanceNormal));
			}
			if (!AdvancedPlayerPrefs.HasKey(KeyParticleDensity))
			{
				AdvancedPlayerPrefs.SetInt(KeyParticleDensity, (preset == PerformanceFast) ? ParticleDensityLow : ((preset == PerformanceQuality) ? ParticleDensityHigh : ParticleDensityMedium));
			}
			if (!AdvancedPlayerPrefs.HasKey(KeyDebrisTime))
			{
				AdvancedPlayerPrefs.SetInt(KeyDebrisTime, (preset == PerformanceFast) ? DebrisShort : ((preset == PerformanceQuality) ? DebrisLong : DebrisNormal));
			}
			if (!AdvancedPlayerPrefs.HasKey(KeyDynamicLights))
			{
				AdvancedPlayerPrefs.SetInt(KeyDynamicLights, (preset == PerformanceQuality) ? DynamicLightsHigh : DynamicLightsOff);
			}
			if (!AdvancedPlayerPrefs.HasKey(KeyOverlayMode))
			{
				AdvancedPlayerPrefs.SetInt(KeyOverlayMode, AdvancedPlayerPrefs.GetBool(KeyShowFps, false) ? OverlayFull : OverlayOff);
			}
		}
		AdvancedPlayerPrefs.SetInt(KeyOptionsVersion, OptionsVersion);
		AdvancedPlayerPrefs.Flush(true);
	}
}
