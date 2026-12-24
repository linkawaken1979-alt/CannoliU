using System;
using UnityEngine;

public static class Data
{
	public enum PS4Region
	{
		SCEA = 0,
		SCEE = 1,
		SCEJ = 2,
		SCEK = 3
	}

	public enum SoundTypeId
	{
		NONE = 0,
		NINE_MM_CASING_DROP = 1,
		SHELL_CASING_DROP = 2,
		BASEBALL_BAT_DROP = 3,
		METAL_PIPE_DROP = 4,
		GRENADE_DROP = 5,
		GAS_GRENADE_DROP = 6,
		WATER_SPLASH_UNITS1 = 7,
		WATER_SPLASH_OBJECTS1 = 8,
		WATER_SPLASH_OBJECTS2 = 9,
		FAT_AND_BOUNCY_JAZZ = 10,
		RAIN_THUNDER = 11,
		RAIN_INSIDE = 12,
		ITALIAN_SERENADE = 13,
		FAT_AND_BOUNCY_JAZZ_UPSTAIRS = 14,
		HARBOUR_OUTSIDE_1 = 15,
		HARBOUR_OUTSIDE_2 = 16,
		HARBOUR_INSIDE_1 = 17,
		RIVER_SIDE_1 = 18,
		SEWER_INSIDE_1 = 19,
		PIPE_WRENCH_DROP = 20,
		STEAM = 21,
		STEAM_CONSTANT = 22,
		BILLBOARD = 23,
		LEVER = 24,
		T_Rex_SNORING = 25,
		T_REX_NEARING = 26,
		T_REX_BITE = 27,
		KITCHEN_FRYING_FOOD = 28,
		KITCHEN_FRYING_PAN = 29,
		KITCHEN_FRYING_PAN_IMPACT = 30,
		KITCHEN_METAL_CLANG = 31,
		RUSTY_ON_CRANE = 32,
		WATER_PRESSURE_PIPES = 33,
		HEADSHOT = 34,
		FIRE_LOOP = 35,
		RAT_BOSS_INTRO = 36,
		RAT_BOSS_ENTRANCE = 37,
		EVACUATION_ANNOUNCEMENT = 38,
		INSIDE_SHIP = 39,
		OUTSIDE_SHIP = 40,
		WIND = 41,
		SECRET_LAB_MUSIC = 42,
		WHEN_JOHNNY_COMES = 43,
		SPEAKEASY = 44,
		VINTAGETUNE = 45,
		RAT_BOSS_SNIFF = 46,
		BOSS_BATTLE_THEME = 47,
		SIREN_AIR_RAID = 48,
		ITALIAN_WEDDING = 49,
		VINTAGETUNE2 = 50,
		VINTAGETUNE3 = 51,
		FINALBOSSTHEME = 52,
		RAT_PACK_CASINO = 53,
		VEGAS = 54,
		ITALIANO = 55,
		SPAGHETTI = 56,
		METAL_FENCE_FALLS = 57,
		SECRET_LAB_GATE_OPENS = 58,
		WEAPON_DROP = 59,
		WEAPON_PICKUP_DROP = 60,
		SEWERS_MUSIC = 61,
		BLIMP = 62,
		AMMO_PICKUP = 63,
		RAT_GROWL = 64,
		KICKING_IN_DOOR = 65,
		ZOMBIE_ATTACK = 66,
		GOON_ATTACK = 67,
		PLATFORM_START = 68,
		PLATFORM_MIDDLE = 69,
		PLATFORM_END = 70,
		ELECTRICITY_POLE = 71
	}

	public enum ESoundPriorityType
	{
		CUTSCENE = 0,
		BG_MUSIC = 1,
		AUDIOZONE_ENVIRONMENT = 2,
		QUOTES = 3,
		EXPLOSIONS = 4,
		FLYING_ATTACKS = 5,
		MELEE_ATTACKS = 6,
		FLYING_IMPACTS = 7,
		MELEE_IMPACTS = 8,
		PICKUP = 9,
		RELOAD = 10,
		NORMAL_SPAWN = 11,
		NORMAL_DEATH = 12,
		SPECIAL_DEATH = 13,
		LEVEL_MORE_IMPORTANT = 14,
		LEVEL_LESS_IMPORTANT = 15,
		DROP_MORE_IMPORTANT = 16,
		DROP_LESS_IMPORTANT = 17,
		CASING_DROPS = 18,
		LANDING_FOOTSTEPS = 19,
		LANDING_FOOTSTEPS_MORE_IMPORTANT = 20,
		JUMP = 21,
		WUTISTHIS = 22
	}

	public enum DamageTypeId
	{
		NULL = 0,
		MELEE = 1,
		FIRE = 2,
		GAS = 3
	}

	public enum ParticleTypeId
	{
		NONE = 0,
		MOLOTOV = 1,
		BAZOOKA = 2
	}

	public enum ExplosionEffectTypeId
	{
		NONE = 0,
		BAZOOKA = 1,
		GRENADE = 2
	}

	public enum WeaponTypeId
	{
		NONE = 0,
		PISTOL = 1,
		MAGNUM = 2,
		SHOTGUN = 3,
		LUPARA = 4,
		TOMMYGUN = 5,
		MAXIMGUN = 6,
		TESLA = 7,
		FLAME_THROWER = 8,
		REVOLVER = 9,
		GRENADE = 10,
		MOLOTOV = 11,
		GAS_GRENADE = 12,
		BARREL_CONTAINER = 13,
		ZEPPELIN_MAXIMGUN = 14,
		ZEPPELIN_GRENADE = 15,
		BAZOOKA = 16,
		ZEPPELIN_FLAME_THROWER = 17
	}

	public enum UnitControllerTypeId
	{
		USER = 0,
		AI_ZOMBIE = 1,
		AI_GOON = 2,
		GANGSTER = 3,
		CHARGER = 4,
		FLOATER = 5,
		JUMPER = 6,
		GANGSTER_BOSS = 7,
		SCIENTIST = 8,
		FRIENDLY_GANGSTER = 9,
		FRANKIE_BOSS_IN_ZEPPELIN = 10,
		AI_NON_MOVING = 11,
		RAT_BOSS = 12,
		FRANKIE_BOSS_ON_FLOOR = 13,
		VERSUS_AI = 14
	}

	public enum UnitQuoteTypesId
	{
		NONE = 0,
		FRANKIE_RUNS_TO_ZEPPELIN = 1,
		FRANKIE_ENTERS_ZEPPELIN = 2,
		FRANKIE_ENTERS_PHASE3 = 3
	}

	public enum SpawnType
	{
		NONE = 0,
		ZOMBIES = 1,
		GANGSTERS = 2,
		ARMY = 3
	}

	public enum UnitTypeId
	{
		DEBUG = -1,
		VINNIE = 0,
		ZOMBIE_PAULIE = 1,
		ZOMBIE_COP1 = 3,
		ZOMBIE_COP_GUN = 14,
		FAT_COOK = 4,
		ZOMBIE_CRAWLER = 6,
		ZOMBIE_RUNNER_1 = 7,
		ZOMBIE_RUNNER_2 = 8,
		ZOMBIE_RUNNER_3 = 9,
		ZOMBIE_OFFICER = 10,
		ZOMBIE_REGULAR = 11,
		ZOMBIE_STRIPPER = 13,
		GANGSTER1 = 18,
		GANGSTER2 = 12,
		GANGSTER3 = 19,
		GANGSTER4 = 20,
		GANGSTER5 = 21,
		GANGSTER6 = 22,
		GOON1 = 15,
		GOON2 = 16,
		GOON_WITH_SHIELD = 17,
		JUMPING_RAT = 23,
		ZOMBIE_BURPING = 24,
		ZOMBIE_SAILOR = 25,
		ZOMBIE_SOLDIER = 26,
		DOCK_WORKER_BARREL = 27,
		ZOMBIE_CHARGER = 28,
		ZOMBIE_FLOATER = 29,
		ZOMBIE_JUMPER = 30,
		GANGSTER_BOSS = 31,
		SCIENTIST = 32,
		SPITTING_RAT = 33,
		FRIENDLY_FRANKIE = 34,
		SOLDIER_FLAMETHROWER = 35,
		SOLDIER_MAXIMGUN = 36,
		SOLDIER_PISTOL = 37,
		SOLDIER_TOMMYGUN = 38,
		EVIL_FRANKIE_IN_ZEPPELIN = 39,
		SOLDIER_BAZOOKA = 40,
		PAULIE = 41,
		SALVATORE = 42,
		VITO = 43,
		RAT = 44,
		RAT_BOSS = 45,
		ZOMBIE_WITH_SANDWICHBOARD = 46,
		EVIL_FRANKIE_ON_FLOOR = 47,
		MOB_TROOPER = 48,
		VINDICATOR = 49,
		RAMBOLI = 50,
		THE_INFORMANT = 51,
		MR_BELLUCCIO = 52,
		RUSTY = 53,
		DAISY_CANNOLI = 54,
		SONNY = 55,
		FRANKIE = 56,
		MOB_BOT = 57
	}

	public enum DestructableTypeId
	{
		OIL_BARREL = 0,
		CAR_1 = 1,
		DOOR = 2,
		CRATE = 3,
		COLORED_BOTTLE = 4,
		WHITE_BOTTLE = 5,
		BAR_WINDOW = 6,
		OUTSIDE_WINDOW = 7,
		LADDER = 8,
		CAR_2 = 9,
		HEAD_LIGHT_FRONT = 10,
		HEAD_LIGHT_BACK = 11,
		TAIL_LIGHT = 12,
		CAR_WINDOW_FRONT = 13,
		CAR_WINDOW_SIDE = 14,
		METAL_LADDER = 15,
		ROUND_FENCE_WOOD = 16,
		BALLOON = 17,
		ROLLING_BARREL = 18,
		WEAK_DOOR = 19,
		WHEELBARROW = 20,
		LAND_MINE = 21,
		ZEPPELIN_ARMOR = 22,
		WATCH_TOWER_ROOF = 23,
		ROOF_WINDOW = 24,
		WEAK_WOODEN_BARRICADE = 25,
		WATCH_TOWER_SIDE_PLANK = 26,
		ZEPPELIN_BOMB = 27
	}

	public enum CutsceneTypeId
	{
		HARBOUR_MEET_RUSTY = 0,
		STRIPCLUB_BAR = 1,
		STRIPCLUB_BOSS = 2,
		STRIPCLUB_HANGAR = 3,
		HARBOUR_PAWNSHOP = 4,
		BRIDGE_FRANKIE_VINNIE = 5,
		LAB_SCIENTIST = 6,
		FRANCKIE_WHACKS_BELLUCCIO = 7,
		END_BOSS_STARTS = 8,
		END_BOSS_DEFEATED = 9,
		INTRODUCTION = 10,
		STRIPCLUB_END_DEMO = 11
	}

	public enum KeybindingTypeId
	{
		KEYBOARD1 = 0,
		KEYBOARD2 = 1,
		CONTROLLER1 = 2,
		CONTROLLER2 = 3,
		XBOX_ONE_CONTROLLER1 = 4,
		XBOX_ONE_CONTROLLER2 = 5,
		XBOX_ONE_CONTROLLER3 = 6,
		XBOX_ONE_CONTROLLER4 = 7,
		PS4_CONTROLLER1 = 8,
		PS4_CONTROLLER2 = 9,
		PS4_CONTROLLER3 = 10,
		PS4_CONTROLLER4 = 11,
		WII_U_GAMEPAD1 = 12,
		WII_U_CLASSIC = 13,
		WII_U_PRO_CONTROLLER = 14,
		WII_U_MOTION_PLUS = 15,
		WII_U_REMOTE = 16
	}

	public static class FontButtons
	{
		public static class XBOX
		{
			public static string ABtn
			{
				get
				{
					return "<XBoxA>";
				}
			}

			public static string BBtn
			{
				get
				{
					return "<XBoxB>";
				}
			}

			public static string XBtn
			{
				get
				{
					return "<XBoxX>";
				}
			}

			public static string YBtn
			{
				get
				{
					return "<XBoxY>";
				}
			}

			public static string LB
			{
				get
				{
					return "<XBoxLB>";
				}
			}

			public static string LT
			{
				get
				{
					return "<XBoxLT>";
				}
			}

			public static string RB
			{
				get
				{
					return "<XBoxRB>";
				}
			}

			public static string RT
			{
				get
				{
					return "<XBoxRT>";
				}
			}

			public static string[] GetStringValues()
			{
				return new string[8] { ABtn, BBtn, XBtn, YBtn, RB, LB, RT, LT };
			}
		}

		public static class WIIU
		{
			public static string ABtn
			{
				get
				{
					return "<WiiuA>";
				}
			}

			public static string BBtn
			{
				get
				{
					return "<WiiuB>";
				}
			}

			public static string XBtn
			{
				get
				{
					return "<WiiuX>";
				}
			}

			public static string YBtn
			{
				get
				{
					return "<WiiuY>";
				}
			}

			public static string L
			{
				get
				{
					return "<WiiuL>";
				}
			}

			public static string R
			{
				get
				{
					return "<WiiuR>";
				}
			}

			public static string ZL
			{
				get
				{
					return "<WiiuZL>";
				}
			}

			public static string ZR
			{
				get
				{
					return "<WiiuZR>";
				}
			}

			public static string[] GetStringValues()
			{
				return new string[8] { ABtn, BBtn, XBtn, YBtn, R, L, ZR, ZL };
			}
		}

		public static class PS4
		{
			public static string CircleBtn
			{
				get
				{
					return "<PS4Circle>";
				}
			}

			public static string SquareBtn
			{
				get
				{
					return "<PS4Square>";
				}
			}

			public static string TriangleBtn
			{
				get
				{
					return "<PS4Triangle>";
				}
			}

			public static string XBtn
			{
				get
				{
					return "<PS4X>";
				}
			}

			public static string L1
			{
				get
				{
					return "<PS4L1>";
				}
			}

			public static string L2
			{
				get
				{
					return "<PS4L2>";
				}
			}

			public static string R1
			{
				get
				{
					return "<PS4R1>";
				}
			}

			public static string R2
			{
				get
				{
					return "<PS4R2>";
				}
			}

			public static string[] GetStringValues()
			{
				return new string[8] { XBtn, CircleBtn, SquareBtn, TriangleBtn, R1, L1, R2, L2 };
			}
		}

		public static class AnalogStick
		{
			public static string Left
			{
				get
				{
					return "<LeftAnalog>";
				}
			}

			public static string Right
			{
				get
				{
					return "<RightAnalog>";
				}
			}

			public static string[] GetStringValues()
			{
				return new string[2] { Left, Right };
			}
		}

		public static class Arrow
		{
			public static string Left
			{
				get
				{
					return "<LeftArrow>";
				}
			}

			public static string Right
			{
				get
				{
					return "<RightArrow>";
				}
			}

			public static string Up
			{
				get
				{
					return "<UpArrow>";
				}
			}

			public static string Down
			{
				get
				{
					return "<DownArrow>";
				}
			}

			public static string[] GetStringValues()
			{
				return new string[4] { Left, Right, Up, Down };
			}
		}

		public static string[] GetAllStringValues()
		{
			return new string[30]
			{
				AnalogStick.Left,
				AnalogStick.Right,
				Arrow.Left,
				Arrow.Right,
				Arrow.Up,
				Arrow.Down,
				XBOX.ABtn,
				XBOX.BBtn,
				XBOX.XBtn,
				XBOX.YBtn,
				XBOX.RB,
				XBOX.LB,
				XBOX.RT,
				XBOX.LT,
				PS4.XBtn,
				PS4.CircleBtn,
				PS4.SquareBtn,
				PS4.TriangleBtn,
				PS4.R1,
				PS4.L1,
				PS4.R2,
				PS4.L2,
				WIIU.ABtn,
				WIIU.BBtn,
				WIIU.XBtn,
				WIIU.YBtn,
				WIIU.R,
				WIIU.L,
				WIIU.ZR,
				WIIU.ZL
			};
		}
	}

	public enum FontTypeId
	{
		DCC = 0,
		ARIAL_NARROW = 1,
		OLD_TYPOGRAPHY = 2,
		HINT = 3,
		RUSSIAN = 4,
		KOREAN = 5,
		KOREAN_OUTLINED = 6,
		JAPANESE = 7,
		JAPANESE_OUTLINED = 8,
		CHINESE = 9,
		CHINESE_OUTLINED = 10,
		POLISH = 11,
		TURKISH_POLISH = 12
	}

	public enum AspectRatioID
	{
		ASPECT_5_4 = 0,
		ASPECT_4_3 = 1,
		ASPECT_3_2 = 2,
		ASPECT_16_10 = 3,
		ASPECT_16_9 = 4,
		ASPECT_OTHER = 5
	}

	public enum HintTypeId
	{
		NONE = 0,
		PRESS_FIRE = 1,
		THROW_GRENADE = 2,
		KICK = 3,
		JUMP = 4,
		MOVE = 5,
		RELOAD = 6,
		THROW_GRENADE_FAR = 7,
		SWITCH_WEAPONS = 8,
		STAIRS = 9,
		JUMP_HIGHER = 10,
		CROUCH = 11,
		THROW_MOLOTOV = 12,
		KICK_ENEMIES = 13
	}

	public const int MAX_PLAYERS = 4;

	public const float RESPAWN_TIME = 5f;

	public const float LEFT_GAME_TIME = 5f;

	public const float PLAYER_SELECTION_COUNTDOWN_TIME = 3f;

	public const string VERSION_NUMBER = "v1.2.3";

	public const int SORTING_LAYER_UI = 1;

	public const int SORTING_LAYER_BACKGROUND = 2;

	public const int SORTING_LAYER_PROJECTILES = 3;

	public const int SORTING_LAYER_SKY = 4;

	public const int SORTING_LAYER_FOREGROUND = 5;

	public const int SORTING_LAYER_MIDDLE_LAYER = 6;

	public const int SORTING_LAYER_UNITS = 7;

	public const int SORTING_LAYER_DESTRUCTABLES = 8;

	public const int SORTING_LAYER_PARTICLES = 9;

	public const int SORTING_LAYER_DESTRUCTABLES_BACKGROUND = 10;

	public const int LOWEST_UNIT_ELEMENT_DEPTH_IN_LAYER = -1;

	public const int SORTING_OFFSET_UNIT_BLOOD_BACK_EFFECT = 0;

	public const int SORTING_OFFSET_UNIT_ELEMENTS = 2;

	public const int SORTING_OFFSET_UNIT_HEADSHOT_EFFECT = 46;

	public const int SORTING_OFFSET_UNIT_BLOOD_FRONT_EFFECT = 47;

	public const int SORTING_OFFSET_UNIT_MUZZLE_EFFECT = 48;

	public const float DEFAULT_CAMERA_ORTHOGRAPHIC_SIZE = 4.5f;

	public const float PARALLAX_SCALE = 4.5f;

	public const float PARALLAX_SMOOTH = 0.5f;

	public const float CHARACTER_MAX_SLOPE_ANGLE = 52.1f;

	public const float CHARACTER_MAX_OBSTACLE_HEIGHT_RADIUS_FACTOR = 1.82f;

	public const float CHARACTER_MAX_OBSTACLE_EXTRA_DISTANCE_CHECK = 0.5f;

	public const int UNIT_ARMS_ANIMATOR_LAYER_INDEX = 6;

	public const float MAX_UNIT_Y_OFFSET = 0.125f;

	public const int MAX_UNIT_DEPTH_SIZE = 50;

	public const int RESERVED_UNIT_DEPTH_BOUNDARY = 10;

	public const float CHARACTER_TERMINAL_VELOCITY = -11.5f;

	public const float UNIT_PATH_HELPER_DISTANCE = 0.63245f;

	public const float UNIT_PATH_HELPER_SQR_DISTANCE = 0.39999297f;

	public const float UNIT_HORDE_START_DIST = 0.5f;

	public const float UNIT_HORDE_MIN_DIST = 0.2f;

	public const float UNIT_HORDE_REQUIRED_Y_DIST = 0.25f;

	public static PS4Region PS4_REGION;

	public static bool PS4_PATCHING;

	public static bool LANGUAGE_SELECTION_ENABLED;

	public static bool SCREEN_LOGGER_ENABLED;

	public static bool STEAM_BUILD_ENABLED;

	public static bool ACHIEVEMENTS_ENABLED;

	public static bool VERSUS_MODE_ENABLED;

	public static bool CHEAT_CODES_ACTIVE;

	public static bool PROMO_DEMO;

	public static bool CONVENTION_DEMO;

	public static bool FORCE_MOVIETEXTURE_CUTSCENES;

	public static bool ALL_LEVELS_UNLOCKED;

	public static float POISONOUS_GAS_DAMAGE;

	public static float FIRE_DAMAGE;

	public static LevelType gameLevelType;

	public static LevelType mainMenuLevelType;

	public static LevelType nguiLevelType;

	public static LevelType emptyLevel;

	public static LevelType boatLevelType;

	public static LevelType harbourLevelType;

	public static LevelType harbourLevelPart2Type;

	public static LevelType alleyStreetLevelType;

	public static LevelType stripclubLevelType;

	public static LevelType bridgeLevelType;

	public static LevelType brokenBridgeLevelType;

	public static LevelType sewersLevelType;

	public static LevelType sewersPart2LevelType;

	public static LevelType secretLabType;

	public static LevelType constructionSiteType;

	public static LevelType rooftopLevelType;

	public static LevelType stripclubDemoLevelType;

	public static LevelType versusRooftop0LevelType;

	public static LevelType versusRooftop1LevelType;

	public static LevelType versusRooftop2LevelType;

	public static LevelType versusRooftopCraneLevelType;

	public static LevelType versusRuinsLevelType;

	public static LevelType versusBridgeLevelType;

	public static LevelType versusSewersLevelType;

	public static LevelType[] levelTypes;

	public static SoundType baseballBatDropSound;

	public static SoundType metalPipeDropSound;

	public static SoundType nineMMCasingDropSound;

	public static SoundType shellCasingDropSound;

	public static SoundType grenadeDropSound;

	public static SoundType gasGrenadeDropSound;

	public static SoundType weaponDropSound;

	public static SoundType weaponPickupDropSound;

	public static SoundType waterSplash1Sound;

	public static SoundType waterSplash2Sound;

	public static SoundType waterSplash3Sound;

	public static SoundType fatAndBouncyJazzSound;

	public static SoundType rainThunderSound;

	public static SoundType rainInsideSound;

	public static SoundType italianSerenadeSound;

	public static SoundType fatAndBouncyJazzUpstairsSound;

	public static SoundType harbourOutside1Sound;

	public static SoundType harbourOutside2Sound;

	public static SoundType harbourInside1Sound;

	public static SoundType riverside1Sound;

	public static SoundType sewerinside1Sound;

	public static SoundType pipewrenchDropSound;

	public static SoundType steamSound;

	public static SoundType steamConstantSound;

	public static SoundType billboardSound;

	public static SoundType leverSound;

	public static SoundType tRexSnoringSound;

	public static SoundType tRexNearingSound;

	public static SoundType tRexBiteSound;

	public static SoundType fryingFoodSound;

	public static SoundType fryingPanHitSound;

	public static SoundType fryingPanImpactSound;

	public static SoundType metalClangSound;

	public static SoundType rustyOnCraneSound;

	public static SoundType vinnieStopRunningLandingSound;

	public static SoundType vinnieJumpSound;

	public static SoundType waterPressurePipes;

	public static SoundType headshotSoundType;

	public static SoundType checkpointSoundType;

	public static SoundType fireLoopSoundType;

	public static SoundType ratBossSoundType;

	public static SoundType ratBossEntranceSoundType;

	public static SoundType evacuationAnnouncementSoundType;

	public static SoundType insideShipSoundType;

	public static SoundType outsideShipSoundType;

	public static SoundType windSoundType;

	public static SoundType secretLabMusicSoundType;

	public static SoundType whenJohnnyComesSoundType;

	public static SoundType speakeasySoundType;

	public static SoundType vintageTuneSoundType;

	public static SoundType ratBossSniffSoundType;

	public static SoundType bossBattleThemeSoundType;

	public static SoundType sirenAirRaidSoundType;

	public static SoundType italianWeddingSoundType;

	public static SoundType vintageTune2SoundType;

	public static SoundType vintageTune3SoundType;

	public static SoundType finalBossThemeSoundType;

	public static SoundType ratPackCasinoSoundType;

	public static SoundType vegasSoundType;

	public static SoundType italianoSoundType;

	public static SoundType spaghettiSoundType;

	public static SoundType metalFenceFallsSoundType;

	public static SoundType secretLabGateOpensSoundType;

	public static SoundType sewersMusicSoundType;

	public static SoundType blimpContinuousSoundType;

	public static SoundType ammoPickupSoundType;

	public static SoundType ratGrowlSoundType;

	public static SoundType kickingInDoorSoundType;

	public static SoundType zombieMeleeAttackSoundType;

	public static SoundType goonMeleeAttackSoundType;

	public static SoundType platformStartSoundType;

	public static SoundType platformMiddleSoundType;

	public static SoundType platformEndSoundType;

	public static SoundType electricityPoleSoundType;

	public static SoundType electrocutionSoundType;

	public static SoundType countdownSoundType;

	public static SoundType spawnSoundType;

	public static DamageType nullDamageType;

	public static DamageType fireDamageType;

	public static DamageType electricityDamageType;

	public static DamageType explosiveDamageType;

	public static DamageType gasDamageType;

	public static DamageType spitDamageType;

	public static DamageType poisonWaterDamageType;

	public static DamageType bulletDamageType;

	public static DamageType burpGasDamageType;

	public static DamageType meleeDamageType;

	public static DamageType kickDamageType;

	public static DamageType chargeAndBatDamageType;

	public static int PLAYER_LAYER;

	public static int ZOMBIE_LAYER;

	public static int GANGSTER_LAYER;

	public static int ARMY_LAYER;

	public static int DEAD_UNITS_LAYER;

	public static int DESTRUCTABLE_WALKTHROUGH_LAYER;

	public static int DESTRUCTABLE_COLLISION_LAYER;

	public static int WORLD_LAYER;

	public static int PLAYER_BLOCK_LAYER;

	public static int WORLD_ONE_WAY_LAYER;

	public static int WORLD_ONE_WAY_TEMP_LAYER;

	public static int CAMERA_LAYER;

	public static int PLAYER_PROJECTILES_LAYER;

	public static int ZOMBIE_PROJECTILES_LAYER;

	public static int GANGSTER_PROJECTILES_LAYER;

	public static int ARMY_PROJECTILES_LAYER;

	public static int PROPS_LAYER;

	public static int PICKUP_LAYER;

	public static int THROWABLE_PROJECTILES_LAYER;

	public static int UNIT_TRIGGER_LAYER;

	public static int WORLD_ONLY_COLLISION_LAYER;

	public static int NGUI_LAYER;

	public static int WEAK_BARRICADE_LAYER;

	public static int UNIT_OBSTACLE_LAYERMASK;

	public static int DESTRUCTABLES_LAYERMASK;

	public static int DAMAGEABLE_LAYERMASK;

	public static int WATER_LAYER;

	public static int ANIMATOR_RUN_PARAMETER;

	public static int ANIMATOR_JUMP_PARAMETER;

	public static int ANIMATOR_LAND_PARAMETER;

	public static int ANIMATOR_FALL_PARAMETER;

	public static int ANIMATOR_KICK_PARAMETER;

	public static int ANIMATOR_CROUCH_PARAMETER;

	public static int ANIMATOR_THROW_PARAMETER;

	public static int ANIMATOR_DIE1_PARAMETER;

	public static int ANIMATOR_DIE2_PARAMETER;

	public static int ANIMATOR_ARMS_DIE_PARAMETER;

	public static int ANIMATOR_ATTACK_PARAMETER;

	public static int ANIMATOR_MOVE_PARAMETER;

	public static int ANIMATOR_JUMP_ATTACK_PARAMETER;

	public static int ANIMATOR_JUMP_ATTACK_START_PARAMETER;

	public static int ANIMATOR_STAGE_PARAMETER;

	public static int ANIMATOR_ALERT_PARAMETER;

	public static int ANIMATOR_INSTANT_ALERT_PARAMETER;

	public static int ANIMATOR_VARIATION_PARAMETER;

	public static int ANIMATOR_CROUCHING_PARAMETER;

	public static int ANIMATOR_KICKBACK_PARAMETER;

	public static int ANIMATOR_STOP_KICKBACK_PARAMETER;

	public static int ANIMATOR_IMMUNE_PARAMETER;

	public static int ANIMATOR_RELOAD_PARAMETER;

	public static int ANIMATOR_STANDING_PARAMETER;

	public static int ANIMATOR_HIT_PARAMETER;

	public static int ANIMATOR_P_HIT_PARAMETER;

	public static int ANIMATOR_S_HIT_PARAMETER;

	public static int ANIMATOR_SHIELD_HP_PARAMATER;

	public static int ANIMATOR_HP_PARAMATER;

	public static int ANIMATOR_ATTACKING_PARAMETER;

	public static int ANIMATOR_KICKING_PARAMETER;

	public static int ANIMATOR_RELOADING_PARAMETER;

	public static int ANIMATOR_TAKING_PARAMETER;

	public static int ANIMATOR_REMOVING_PARAMETER;

	public static int ANIMATOR_THROWING_PARAMETER;

	public static int ANIMATOR_KICKBACKED_PARAMETER;

	public static int ANIMATOR_CHARGE_PARAMETER;

	public static int ANIMATOR_CHARGING_PARAMETER;

	public static int ANIMATOR_ENABLE_PARAMETER;

	public static int ANIMATOR_WRONG_SIDE_ANIMATOR;

	public static int ANIMATOR_COLOR_PARAMETER;

	public static int ANIMATOR_ON_TAKE_DAMAGE_PARAMETER;

	public static BulletCasingType pistolBulletCasingType;

	public static BulletCasingType shotgunBulletCasingType;

	public static ParticleEffectType bulletImpactParticleEffectType;

	public static ParticleEffectType bazookaParticleEffectType;

	public static ParticleEffectType grenadeParticleEffectType;

	public static ParticleEffectType underWaterGrenadeParticleEffectType;

	public static ParticleEffectType molotovParticleEffectType;

	public static ParticleEffectType gasGrenadeParticleEffectType;

	public static ParticleEffectType floaterParticleEffectType;

	public static ParticleEffectType shieldParticleEffectType;

	public static ParticleEffectType deadLadyCloudParticleEffectType;

	public static ParticleEffectType spitCloudParticleEffectType;

	public static ParticleEffectType spawnParticleEffectType;

	public static ExplosionEffectType bazookaExplosionEffectType;

	public static ExplosionEffectType gangsterBazookaExplosionEffectType;

	public static ExplosionEffectType grenadeExplosionEffectType;

	public static ExplosionEffectType gangsterGrenadeExplosionEffectType;

	public static ExplosionEffectType zeppelinGrenadeExplosionEffectType;

	public static ExplosionEffectType underWaterGrenadeExplosionEffectType;

	public static ExplosionEffectType molotovExplosionEffectType;

	public static ExplosionEffectType gasGrenadeExplosionEffectType;

	public static ExplosionEffectType floaterExplosionEffectType;

	public static ExplosionEffectType deadLadyCloudEffectType;

	public static ExplosionEffectType barrelExplosionEffectType;

	public static ExplosionEffectType carExplosionEffectType;

	public static ExplosionEffectType landMineExplosionEffectType;

	public static ExplosionEffectType spitExplosionEffectType;

	public static MuzzleEffect magnumMuzzleEffect;

	public static MuzzleEffect pistolMuzzleEffect;

	public static MuzzleEffect rifleMuzzleEffect;

	public static MuzzleEffect shotgunMuzzleEffect;

	public static MuzzleEffect teslaMuzzleEffect;

	public static MuzzleEffect zeppelinGrenadeMuzzleEffect;

	public static ProjectileType butcherAxeProjectileType;

	public static ProjectileType spitProjectileType;

	public static ProjectileType spitBossProjectileType;

	public static ProjectileType spit2BossProjectileType;

	public static ProjectileType vomitBossProjectileType;

	public static ProjectileType hammerProjectileType;

	public static ProjectileType barrelProjectileType;

	public static ProjectileType grenadeProjectileType;

	public static ProjectileType versusGrenadeProjectileType;

	public static ProjectileType gangsterGrenadeProjectileType;

	public static ProjectileType zeppelingGrenadeProjectileType;

	public static ProjectileType molotovProjectileType;

	public static ProjectileType versusMolotovProjectileType;

	public static ProjectileType gasGrenadeProjectileType;

	public static ProjectileType gangsterGasGrenadeProjectileType;

	public static ProjectileType floaterProjectileType;

	public static ProjectileType scientistProjectileType;

	public static ProjectileType revolver38ProjectileType;

	public static ProjectileType friendlyFrankieRevolver38ProjectileType;

	public static ProjectileType pistolProjectileType;

	public static ProjectileType gangsterPistolProjectileType;

	public static ProjectileType magnumProjectileType;

	public static ProjectileType gangsterMagnumProjectileType;

	public static ProjectileType luparaProjectileType;

	public static ProjectileType gangsterLuparaProjectileType;

	public static ProjectileType shotgunProjectileType;

	public static ProjectileType gangsterShotgunProjectileType;

	public static ProjectileType thompsonProjectileType;

	public static ProjectileType tommyGunProjectileType;

	public static ProjectileType gangsterTommyGunProjectileType;

	public static ProjectileType gangsterBossTommyGunProjectileType;

	public static ProjectileType maximGunProjectileType;

	public static ProjectileType gangsterMaximGunProjectileType;

	public static ProjectileType zeppelinMaximGunProjectileType;

	public static ProjectileType flamethrowerProjectileType;

	public static ProjectileType gangsterFlamethrowerProjectileType;

	public static ProjectileType zeppelinFlamethrowerProjectileType;

	public static ProjectileType bazookaProjectileType;

	public static ProjectileType gangsterBazookaProjectileType;

	public static ProjectileType burpGasProjectileType;

	public static ProjectileType neckGasProjectileType;

	public static EnergyForceType teslaEnergyForceType;

	private static WeaponCategory bigGunsWeaponCategory;

	private static WeaponCategory smallGunsWeaponCategory;

	private static WeaponCategory luparaWeaponCategory;

	private static WeaponCategory shotgunsWeaponCategory;

	private static WeaponCategory bazookaWeaponCategory;

	private static ProjectileLaunchType.SingleLaunchPattern[] singleProjectileLaunch;

	private static ProjectileLaunchType.SingleLaunchPattern[] throwableProjectileLaunch;

	private static ProjectileLaunchType.SingleLaunchPattern[] versusThrowableProjectileLaunch;

	private static ProjectileLaunchType.SingleLaunchPattern[] gangsterThrowableProjectileLaunch;

	public static AmmoType magnumAmmo;

	public static AmmoType luparaAmmo;

	public static AmmoType shotgunAmmo;

	public static AmmoType tommygunAmmo;

	public static AmmoType maximGunAmmo;

	public static AmmoType teslaAmmo;

	public static AmmoType flamethrowerAmmo;

	public static AmmoType grenadeAmmo;

	public static AmmoType molotovAmmo;

	public static AmmoType gasGrenadeAmmo;

	public static AmmoType bazookaAmmo;

	private static WeaponAIInformation zombieAttackInformation;

	private static WeaponAIInformation ratAttackInformation;

	private static WeaponAIInformation smallRatAttackInformation;

	private static WeaponAIInformation zombieRunnerAttackInformation;

	private static WeaponAIInformation zombieChargerAttackInformation;

	private static WeaponAIInformation zombieBiteAttackInformation;

	private static WeaponAIInformation butcherAxeThrowInformation;

	private static WeaponAIInformation butcherAxeSmashInformation;

	public static WeaponPickupType luparaWeaponPickupType;

	public static WeaponPickupType tommyGunWeaponPickupType;

	public static WeaponPickupType magnumWeaponPickupType;

	public static WeaponPickupType shotgunWeaponPickupType;

	public static WeaponPickupType flameThrowerWeaponPickupType;

	public static WeaponPickupType bazookaWeaponPickupType;

	public static WeaponPickupType maximGunWeaponPickupType;

	public static WeaponPickupType teslaCoilWeaponPickupType;

	public static WeaponFamilyType lightestWeaponFamilyType;

	public static WeaponFamilyType lightWeaponFamilyType;

	public static WeaponFamilyType shortRangeWeaponFamilyType;

	public static WeaponFamilyType longRangeWeaponFamilyType;

	public static WeaponFamilyType mixWeaponFamilyType;

	public static WeaponFamilyType powerWeaponFamilytype;

	public static WeaponFamilyType heavyWeaponFamilyType;

	public static WeaponFamilyType heaviestWeaponFamilyType;

	public static WeaponFamilyType allWeaponFamilytype;

	public static WeaponFamilyType bazookasFamilyType;

	public static WeaponFamilyType shotgunFamilyType;

	public static WeaponFamilyType debugWeaponFamilyType;

	public static WeaponFamilyType[] weaponFamilyTypes;

	public static WeaponType nullOffsetAttack;

	public static WeaponType nullTorsoAttack;

	public static StabWeaponType zombieAttack;

	public static StabWeaponType ratAttack;

	public static StabWeaponType smallRatAttack;

	public static StabWeaponType ratJumpAttack;

	public static StabWeaponType ratBossAttack;

	public static StabWeaponType ratBossJumpAttack;

	public static ProjectileWeaponType ratSpitWeaponType;

	public static ProjectileWeaponType ratBossSpitWeaponType;

	public static ProjectileWeaponType ratBossSpit2WeaponType;

	public static ProjectileWeaponType ratBossVomitWeaponType;

	public static WeaponType zombieRunnerAttack;

	public static WeaponType zombieChargingAttack;

	public static WeaponType zombieCopGunAttack;

	public static WeaponType zombieSoldierGunAttack;

	public static WeaponType zombieBurpingAttack;

	public static WeaponType zombieGasNeckAttack;

	public static WeaponType zombieWhipAttack;

	public static WeaponType debugAttack;

	public static WeaponType zombieBite;

	public static WeaponType butcherAxeThrowWeaponType;

	public static StabWeaponType butcherAxeSmashWeaponType;

	public static WeaponType hammerThrowWeaponType;

	public static WeaponType barrelThrowWeaponType;

	public static WeaponType barrelContainerWeaponType;

	public static StabWeaponType hammerSmashWeaponType;

	public static WeaponType zombieFloaterThrowWeaponType;

	public static ProjectileWeaponType scientistThrowWeaponType;

	public static StabWeaponType goon1Attack;

	public static StabWeaponType goon2Attack;

	public static ProjectileWeaponType grenadeWeaponType;

	public static ProjectileWeaponType normalGrenadeWeaponType;

	public static ProjectileWeaponType versusGrenadeWeaponType;

	public static ProjectileWeaponType gangsterGrenadeWeaponType;

	public static ProjectileWeaponType zeppelinGrenadeWeaponType;

	public static ProjectileWeaponType molotovWeaponType;

	public static ProjectileWeaponType normalMolotovWeaponType;

	public static ProjectileWeaponType versusMolotovWeaponType;

	public static ProjectileWeaponType gasGrenadeWeaponType;

	public static ProjectileWeaponType gangsterGasGrenadeWeaponType;

	public static WeaponType revolver38WeaponType;

	public static WeaponType friendlyFrankieRevolver38WeaponType;

	public static ProjectileWeaponType pistolWeaponType;

	public static ProjectileWeaponType gangsterPistolWeaponType;

	public static ProjectileWeaponType magnumWeaponType;

	public static ProjectileWeaponType gangsterMagnumWeaponType;

	public static ProjectileWeaponType luparaWeaponType;

	public static ProjectileWeaponType gangsterLuparaWeaponType;

	public static ProjectileWeaponType shotgunWeaponType;

	public static ProjectileWeaponType gangsterShotgunWeaponType;

	public static ProjectileWeaponType tommyGunWeaponType;

	public static ProjectileWeaponType gangsterTommyGunWeaponType;

	public static ProjectileWeaponType gangsterBossTommyGunWeaponType;

	public static ProjectileWeaponType maximGunWeaponType;

	public static ProjectileWeaponType gangsterMaximGunWeaponType;

	public static ProjectileWeaponType zeppelinMaximGunWeaponType;

	public static ProjectileWeaponType flameThrowerWeaponType;

	public static ProjectileWeaponType gangsterFlameThrowerWeaponType;

	public static ProjectileWeaponType zeppelinFlameThrowerWeaponType;

	public static EnergyWeaponType teslaCoilWeaponType;

	public static EnergyWeaponType gangsterTeslaCoilWeaponType;

	public static ProjectileWeaponType bazookaWeaponType;

	public static ProjectileWeaponType gangsterBazookaWeaponType;

	public static StabWeaponType vinnieKickWeaponType;

	public static StabWeaponType daisyKickWeaponType;

	public static AIPersonalityType vinnieAIPersonalityType;

	public static AIPersonalityType paulieAIPersonalityType;

	public static AIPersonalityType salvatoreAIPersonalityType;

	public static AIPersonalityType vitoAIPersonalityType;

	public static AIPersonalityType mobTrooperAIPersonalityType;

	public static AIPersonalityType vindicatorAIPersonalityType;

	public static AIPersonalityType ramboliAIPersonalityType;

	public static AIPersonalityType theInformantAIPersonalityType;

	public static AIPersonalityType mrBelluccioAIPersonalityType;

	public static AIPersonalityType rustyAIPersonalityType;

	public static AIPersonalityType debugAIPersonalityType;

	public static AIPersonalityType daisyCannoliAIPersonalityType;

	public static AIPersonalityType sonnyAIPersonalityType;

	public static AIPersonalityType frankieAIPersonalityType;

	public static AIPersonalityType doughboyAIPersonalityType;

	public static AIPersonalityType mobCopAIPersonalityType;

	public static readonly float CHARACTER_MIN_NORMAL_Y;

	public static readonly float CHARACTER_MAX_SLOPE;

	public static readonly Vector2 CHARACTER_SLOPE_POINT;

	public static UnitAllianceType heroAllianceType;

	public static UnitAllianceType heroVersusAllianceType;

	public static UnitAllianceType zombieAllianceType;

	public static UnitAllianceType gangsterAllianceType;

	public static UnitAllianceType armyAllianceType;

	public static UnitAllianceType worldAllianceType;

	private static readonly UnitQuoteType[] vinnieDamageTakenQuotes;

	private static readonly UnitQuoteType[] vinnieDeathQuotes;

	private static readonly UnitQuoteType[] vinnieKillQuotes;

	private static readonly UnitQuoteType[] vinnieCannoliQuotes;

	private static readonly UnitQuoteType[] vinnieWeaponPickupQuotes;

	private static readonly UnitQuoteType[] gangsterDamageTakenQuotes;

	private static readonly UnitQuoteType[] gangsterDeathQuotes;

	private static readonly UnitQuoteType[] gangsterSpawnQuotes;

	private static readonly UnitQuoteType[] gangsterBossTakenDamageQuotes;

	private static readonly UnitQuoteType[] gangsterBossKillQuotes;

	private static readonly UnitQuoteType[] gangsterBossDeathQuotes;

	private static readonly UnitQuoteType[] frankieDamageTakenQuotes;

	private static readonly UnitQuoteType[] frankieDeathQuotes;

	private static readonly UnitQuoteType frankieQuoteIHateCannoli;

	private static readonly UnitQuoteType frankieQuoteVinnieIsAngry;

	private static readonly UnitQuoteType frankieQuoteTimeToGoBoom;

	private static readonly UnitQuoteType frankieQuoteDealingWithWarHero;

	private static readonly UnitQuoteType[] evilFrankieOnFloorRandomQuotes;

	private static readonly UnitQuoteType[] evilFrankieOnFloorRunToZeppelinQuotes;

	private static readonly UnitQuoteType[] evilFrankieKillQuotes;

	private static readonly UnitQuoteType[] evilFrankieInZeppelinRandomQuotes;

	private static readonly UnitQuoteType[] evilFrankieEntersZeppelin;

	private static readonly UnitQuoteType[] evilFrankieInZeppelinEntersStage3;

	private static readonly UnitQuoteType[] scientistQuotes;

	private static readonly UnitQuoteType[] soldierDamageTakenQuotes;

	private static readonly UnitQuoteType[] soldierDeathQuotes;

	public static UnitType gangsterModelUnitType;

	private static UnitType defaultEnemyUnitType;

	private static UnitType defaultZombieUnitType;

	public static UnitType vinnieUnitType;

	public static UnitType paulieUnitType;

	public static UnitType salvatoreUnitType;

	public static UnitType vitoUnitType;

	public static UnitType mobTrooperUnitType;

	public static UnitType vindicatorUnitType;

	public static UnitType ramboliUnitType;

	public static UnitType theInformantUnitType;

	public static UnitType mrBelluccioUnitType;

	public static UnitType rustyUnitType;

	public static UnitType zombiePaulieUnitType;

	public static UnitType zombieCrawlerUnitType;

	public static UnitType zombieCopUnitType;

	public static UnitType zombieGunUnitType;

	public static UnitType zombieOfficerUnitType;

	public static UnitType zombieRegularUnitType;

	public static UnitType zombieSailorUnitType;

	public static UnitType fatCookZombieUnitType;

	public static UnitType fatDockWorkerZombieUnitType;

	public static UnitType fatDockWorkerBarrelZombieUnitType;

	public static UnitType zombieRunner1UnitType;

	public static UnitType zombieRunner2UnitType;

	public static UnitType zombieRunner3UnitType;

	public static UnitType zombieChargerUnitType;

	public static UnitType zombieChargingUnitType;

	public static UnitType zombieStripperUnitType;

	public static UnitType zombieFloaterUnitType;

	public static UnitType zombieJumperUnitType;

	public static UnitType scientistUnitType;

	public static UnitType gangster1UnitType;

	public static UnitType gangster2UnitType;

	public static UnitType gangster3UnitType;

	public static UnitType gangster4UnitType;

	public static UnitType gangster5UnitType;

	public static UnitType gangster6UnitType;

	public static UnitType mobBotUnitType;

	public static UnitType gangsterBossUnitType;

	public static UnitType goon1UnitType;

	public static UnitType goon2UnitType;

	public static UnitType goonWithShieldUnitType;

	public static UnitType soldierFlameThrowerUnitType;

	public static UnitType soldierMaximGunUnitType;

	public static UnitType soldierPistolUnitType;

	public static UnitType soldierTommygunUnitType;

	public static UnitType soldierBazookaUnitType;

	public static UnitType debugUnitType;

	public static UnitType ratUnitType;

	public static UnitType ratJumperUnitType;

	public static UnitType ratJumperJumpingUnitType;

	public static UnitType ratSpitterUnitType;

	public static UnitType ratBossUnitType;

	public static UnitType ratBossIgnoreOneWayUnitType;

	public static UnitType zombieBurpingUnitType;

	public static UnitType zombieBurpingUnitWithoutHeadType;

	public static UnitType zombieSoldierUnitType;

	public static UnitType zombieSandwichBoardUnitType;

	public static UnitType friendlyFrankieUnitType;

	public static UnitType evilFrankieInZeppelinUnitType;

	public static UnitType evilFrankieOnFloorUnitType;

	public static UnitType daisyCannoliUnitType;

	public static UnitType sonnyUnitType;

	public static UnitType frankieUnitType;

	public static UnitType doughboyUnitType;

	public static UnitType mobCopUnitType;

	public static HeroType[] heroTypes;

	public static HeroType[] versusHeroTypes;

	public static HeroType[] versusAIHeroTypes;

	public static HeroType vinnieHeroType;

	public static HeroType paulieHeroType;

	public static HeroType salvatoreHeroType;

	public static HeroType vitoHeroType;

	public static HeroType mobTrooperHeroType;

	public static HeroType vindicatorHeroType;

	public static HeroType ramboliHeroType;

	public static HeroType theInformantHeroType;

	public static HeroType mrBelluccioHeroType;

	public static HeroType rustyHeroType;

	public static HeroType friendlyFrankieHeroType;

	public static HeroType daisyCannoliHeroType;

	public static HeroType sonnyHeroType;

	public static HeroType frankieHeroType;

	public static HeroType doughboyHeroType;

	public static HeroType mobCopHeroType;

	public static DestructableType destructableOilBarrelType;

	public static DestructableType destructableCar1Type;

	public static DestructableType destructableDoorType;

	public static DestructableType destructableWeakDoorType;

	public static DestructableType destructableCrateType;

	public static DestructableType rollingBarrelType;

	public static DestructableType destructableColoredBottleType;

	public static DestructableType destructableWhiteBottleType;

	public static DestructableType destructableBarWindowType;

	public static DestructableType destructableOutsideWindowType;

	public static DestructableType destructableLadderType;

	public static DestructableType destructableMetalLadderType;

	public static DestructableType destructableRoundFenceWoodType;

	public static DestructableType destructableHeadLightFront;

	public static DestructableType destructableHeadLightBack;

	public static DestructableType destructableTailLight;

	public static DestructableType destructableCarWindowFront;

	public static DestructableType destructableCarWindowSide;

	public static DestructableType destructableBalloon;

	public static DestructableType destructableWheelBarrowType;

	public static DestructableType destructableLandMineType;

	public static DestructableType destructableZeppelinArmor;

	public static DestructableType destructableWatchTowerRoof;

	public static DestructableType destructableWatchTowerSidePlank;

	public static DestructableType destructableRoofWindowType;

	public static DestructableType destructableWeakWoodenBarricade;

	public static DestructableType destructableZeppelinBomb;

	private static SubtitleType harbourRustyCaughtSubtitles;

	public static CutsceneType harbourRustyCaught;

	private static SubtitleType harbourPawnShopSubtitles;

	public static CutsceneType harbourPawnshop;

	private static SubtitleType stripclubBarSubtitles;

	public static CutsceneType stripclubBar;

	private static SubtitleType stripclubBossSubtitles;

	public static CutsceneType striclubBoss;

	private static SubtitleType stripclubHangarSubtitles;

	public static CutsceneType stripclubHangar;

	private static SubtitleType bridgeFrankieVinnieSubtitles;

	private static CutsceneType bridgeFrankieVinnie;

	private static SubtitleType lablScientistSubtitles;

	private static CutsceneType lablScientist;

	private static SubtitleType frankieWhacksBelluccioSubtitles;

	private static CutsceneType frankieWhacksBelluccio;

	private static SubtitleType endBossStartsSubtitles;

	private static CutsceneType endBossStarts;

	private static SubtitleType endBossDefeatedSubtitles;

	private static CutsceneType endBossDefeated;

	private static SubtitleType introductionSubtitles;

	private static CutsceneType introductionCutscene;

	private static SubtitleType stripclubDemoSubtitles;

	private static CutsceneType stripclubDemoCutscene;

	public static DifficultyType easyDifficultyType;

	public static DifficultyType normalDifficultyType;

	public static DifficultyType hardDifficultyType;

	public static DifficultyType impossibleDifficultyType;

	public static DifficultyType[] difficultyTypes;

	private static KeybindingType Keyboard1ControllerBindingType;

	private static KeybindingType Keyboard2ControllerBindingType;

	private static KeybindingType Controller1BindingType;

	private static KeybindingType Controller2BindingType;

	private static KeybindingType Controller3BindingType;

	private static KeybindingType Controller4BindingType;

	private static KeybindingType WiiUGamepad1BindingType;

	private static KeybindingType WiiUClassicBindingType;

	private static KeybindingType WiiUProControllerBindingType;

	private static KeybindingType WiiUMotionPlusBindingType;

	private static KeybindingType WiiURemoteBindingType;

	private static KeybindingType ps4Controller1BindingType;

	private static KeybindingType ps4Controller2BindingType;

	private static KeybindingType ps4Controller3BindingType;

	private static KeybindingType ps4Controller4BindingType;

	private static KeybindingType dualsenseController1BindingType;

	private static KeybindingType dualsenseController2BindingType;

	private static KeybindingType dualsenseController3BindingType;

	private static KeybindingType dualsenseController4BindingType;

	private static bool dualSenseBindingsReady;

	private static int dualSenseCheckFrame = -1;

	private static readonly bool[] dualSenseConnected = new bool[4];

	public static FontType DccFontType;

	public static FontType ArialNarrowFontType;

	public static FontType OldTypographyFontType;

	public static FontType HintFontType;

	public static FontType RussianFontType;

	public static FontType KoreanFontType;

	public static FontType JapaneseFontType;

	public static FontType ChineseFontType;

	public static FontType KoreanOutlinedFontType;

	public static FontType JapaneseOutlinedFontType;

	public static FontType ChineseOutlinedFontType;

	public static FontType PolishFontType;

	public static FontType TurkishPolishFontType;

	private static AspectRatioType ratioType_5_4;

	private static AspectRatioType ratioType_4_3;

	private static AspectRatioType ratioType_3_2;

	private static AspectRatioType ratioType_16_10;

	private static AspectRatioType ratioType_16_9;

	private static AspectRatioType ratioType_other;

	public static readonly ScreenResolutionType[] screenResolutionTypes;

	public static HintType pressFireHintType;

	public static HintType throwGrenadeHintType;

	public static HintType kickHintType;

	public static HintType jumpHintType;

	public static HintType moveHintType;

	public static HintType reloadHintType;

	public static HintType throwGrenadeFarHintType;

	public static HintType switchWeaponHintType;

	public static HintType stairsHintType;

	public static HintType jumpHigherHintType;

	public static HintType crouchHintType;

	public static HintType throwMolotovHintType;

	public static HintType kickEnemiesHintType;

	public static HintType headshotsHintType;

	public static VersusSettings.GameType[] versusGameTypes;

	public static float[] versusTimeLimits;

	public static int[] versusKillLimits;

	public static VersusDifficultyType easyVersusDifficultyType;

	public static VersusDifficultyType normalVersusDifficultyType;

	public static VersusDifficultyType hardVersusDifficultyType;

	public static VersusDifficultyType inhumanVersusDifficultyType;

	public static VersusDifficultyType[] versusDifficultyTypes;

	public static bool UsingWindows10orLater
	{
		get
		{
			bool result = true;
			if (SystemInfo.operatingSystem.ToLower().Contains("windows xp") || SystemInfo.operatingSystem.ToLower().Contains("windows vista") || SystemInfo.operatingSystem.ToLower().Contains("windows 7") || SystemInfo.operatingSystem.ToLower().Contains("windows 8"))
			{
				result = false;
			}
			return result;
		}
	}

	static Data()
	{
		PS4_REGION = PS4Region.SCEA;
		PS4_PATCHING = true;
		LANGUAGE_SELECTION_ENABLED = true;
		SCREEN_LOGGER_ENABLED = false;
		STEAM_BUILD_ENABLED = false;
		ACHIEVEMENTS_ENABLED = true;
		VERSUS_MODE_ENABLED = true;
		CHEAT_CODES_ACTIVE = false;
		PROMO_DEMO = false;
		CONVENTION_DEMO = false;
		FORCE_MOVIETEXTURE_CUTSCENES = false;
		ALL_LEVELS_UNLOCKED = false;
		POISONOUS_GAS_DAMAGE = 40f;
		FIRE_DAMAGE = 3f;
		singleProjectileLaunch = new ProjectileLaunchType.SingleLaunchPattern[1]
		{
			new ProjectileLaunchType.SingleLaunchPattern(Vector2.zero)
		};
		throwableProjectileLaunch = new ProjectileLaunchType.SingleLaunchPattern[1]
		{
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(35f, 35f))
		};
		versusThrowableProjectileLaunch = new ProjectileLaunchType.SingleLaunchPattern[1]
		{
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(15f, 15f))
		};
		gangsterThrowableProjectileLaunch = new ProjectileLaunchType.SingleLaunchPattern[1]
		{
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(50f, 50f))
		};
		CHARACTER_MIN_NORMAL_Y = Mathf.Cos(0.9093165f);
		CHARACTER_MAX_SLOPE = Mathf.Tan(0.9093165f);
		CHARACTER_SLOPE_POINT = new Vector2(Mathf.Cos(0.66147983f), 1f - Mathf.Sin(0.66147983f));
		heroAllianceType = new UnitAllianceType();
		heroVersusAllianceType = new UnitAllianceType();
		zombieAllianceType = new UnitAllianceType();
		gangsterAllianceType = new UnitAllianceType();
		armyAllianceType = new UnitAllianceType();
		worldAllianceType = new UnitAllianceType();
		vinnieDamageTakenQuotes = new UnitQuoteType[16]
		{
			new UnitQuoteType(damageCondition: IsNotGas, soundType: QuoteSound("Characters/Vinnie/Aaaah1"), weight: 10f, unitCondition: null, weaponCondition: null, minRepeatTime: 1f, canBePlayedSimultaneous: true),
			new UnitQuoteType(damageCondition: IsNotGas, soundType: QuoteSound("Characters/Vinnie/Aaaah2"), weight: 10f, unitCondition: null, weaponCondition: null, minRepeatTime: 1f, canBePlayedSimultaneous: true),
			new UnitQuoteType(damageCondition: IsNotGas, soundType: QuoteSound("Characters/Vinnie/aah1"), weight: 10f, unitCondition: null, weaponCondition: null, minRepeatTime: 1f, canBePlayedSimultaneous: true),
			new UnitQuoteType(damageCondition: IsNasty, soundType: QuoteSound("Characters/Vinnie/aahNasty"), weight: 2f),
			new UnitQuoteType(damageCondition: IsNotGas, soundType: QuoteSound("Characters/Vinnie/Aawh"), weight: 10f, unitCondition: null, weaponCondition: null, minRepeatTime: 1f, canBePlayedSimultaneous: true),
			new UnitQuoteType(damageCondition: IsNotGas, soundType: QuoteSound("Characters/Vinnie/ah1"), weight: 10f, unitCondition: null, weaponCondition: null, minRepeatTime: 1f, canBePlayedSimultaneous: true),
			new UnitQuoteType(damageCondition: IsNotGas, soundType: QuoteSound("Characters/Vinnie/ah2"), weight: 10f, unitCondition: null, weaponCondition: null, minRepeatTime: 1f, canBePlayedSimultaneous: true),
			new UnitQuoteType(damageCondition: IsNotGas, soundType: QuoteSound("Characters/Vinnie/ah3"), weight: 10f, unitCondition: null, weaponCondition: null, minRepeatTime: 1f, canBePlayedSimultaneous: true),
			new UnitQuoteType(damageCondition: IsNotGas, soundType: QuoteSound("Characters/Vinnie/ah4"), weight: 10f, unitCondition: null, weaponCondition: null, minRepeatTime: 1f, canBePlayedSimultaneous: true),
			new UnitQuoteType(damageCondition: IsNotGas, soundType: QuoteSound("Characters/Vinnie/ah5"), weight: 10f, unitCondition: null, weaponCondition: null, minRepeatTime: 1f, canBePlayedSimultaneous: true),
			new UnitQuoteType(damageCondition: IsGas, soundType: QuoteSound("Characters/Vinnie/Coughing1"), weight: 10f, unitCondition: null, weaponCondition: null, minRepeatTime: 1f, canBePlayedSimultaneous: true),
			new UnitQuoteType(damageCondition: IsGas, soundType: QuoteSound("Characters/Vinnie/Coughing2"), weight: 10f, unitCondition: null, weaponCondition: null, minRepeatTime: 1f, canBePlayedSimultaneous: true),
			new UnitQuoteType(damageCondition: IsGas, soundType: QuoteSound("Characters/Vinnie/Coughing3"), weight: 10f, unitCondition: null, weaponCondition: null, minRepeatTime: 1f, canBePlayedSimultaneous: true),
			new UnitQuoteType(damageCondition: IsMeleeDamage, soundType: QuoteSound("Characters/Vinnie/HittingLikeaBroad")),
			new UnitQuoteType(damageCondition: IsNotGas, soundType: QuoteSound("Characters/Vinnie/Nervous")),
			new UnitQuoteType(damageCondition: IsMeleeDamage, soundType: QuoteSound("Characters/Vinnie/StopBiting"), weight: 6f, unitCondition: IsZombie)
		};
		vinnieDeathQuotes = new UnitQuoteType[1]
		{
			new UnitQuoteType(QuoteSound("Characters/Vinnie/Aaaah", 1f, 1, 2), 1f, null, null, null, 0f, true)
		};
		vinnieKillQuotes = new UnitQuoteType[55]
		{
			new UnitQuoteType(QuoteSound("Characters/Vinnie/AgainstTheFamily")),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/BaseballbatToGunfight"), 6f, HasBaseBallBat),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/BeatItYaPunks")),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/BloodEverywhere"), 10f, IsGutsy),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/DoesntAnybodyStayDead"), 2f, IsZombie),
			new UnitQuoteType(damageCondition: IsFireDamage, soundType: QuoteSound("Characters/Vinnie/ChristmasTree"), weight: 3f),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/CleanThisMessUp"), 2f, null, null, null, 300f, false, true),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/DieFreakinBastards")),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/DontQuitYourDayjob"), 2f, IsHumanEnemy),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/DoThisAllDay")),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/EverybodyGottaDieSometime")),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/EatMe"), 2f, IsZombie),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/FailureToCommunicate")),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/FriendlyFace")),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/GetBusyDying")),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/GodIHateThoseGuys"), 5f, IsAnnoying),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/HereEndedTheLesson")),
			new UnitQuoteType(damageCondition: IsExplosive, soundType: QuoteSound("Characters/Vinnie/HideTheBodies"), weight: 3f),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/HurtInMorning")),
			new UnitQuoteType(damageCondition: IsBulletDamage, soundType: QuoteSound("Characters/Vinnie/InFrontOfMyGun"), weight: 3f),
			new UnitQuoteType(damageCondition: IsBulletDamage, soundType: QuoteSound("Characters/Vinnie/InGoesHotLead"), weight: 3f),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/ItAintPersonal")),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/JoinMafia")),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/KeepTheChange")),
			new UnitQuoteType(damageCondition: IsBulletDamage, soundType: QuoteSound("Characters/Vinnie/LeadByTheKilo"), weight: 3f),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/LoseYourHead"), 2f, null, null, null, 300f, false, true),
			new UnitQuoteType(damageCondition: IsFireDamage, soundType: QuoteSound("Characters/Vinnie/LoveTheSmell"), weight: 6f, unitCondition: IsZombie),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/LoveThisJob")),
			new UnitQuoteType(damageCondition: IsBulletDamage, soundType: QuoteSound("Characters/Vinnie/MadeHole"), weight: 3f),
			new UnitQuoteType(damageCondition: IsExplosive, soundType: QuoteSound("Characters/Vinnie/NapoleonBlownApart"), weight: 3f),
			new UnitQuoteType(damageCondition: IsBulletDamage, soundType: QuoteSound("Characters/Vinnie/NextCustomer"), weight: 3f),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/OfferYouCantRefuse")),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/OneDown"), 2f, IsZombie),
			new UnitQuoteType(damageCondition: IsFireDamage, soundType: QuoteSound("Characters/Vinnie/OnFireTonight"), weight: 3f),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/Organshop"), 10f, IsGutsy),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/PullYourselfTogether"), 10f, IsGutsy),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/PiecesEverywhere"), 10f, IsGutsy),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/RearangeYourGuts"), 10f, IsGutsy),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/SameGuys"), 3f, IsCommonEnemy),
			new UnitQuoteType(damageCondition: IsFireDamage, soundType: QuoteSound("Characters/Vinnie/SmellBarbeque"), weight: 3f),
			new UnitQuoteType(damageCondition: IsBulletDamage, soundType: QuoteSound("Characters/Vinnie/SorryThoughtSafetyWasOn"), weight: 3f),
			new UnitQuoteType(damageCondition: IsElectricDamage, soundType: QuoteSound("Characters/Vinnie/SparksAllOver"), weight: 3f),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/StayDead"), 2f, IsZombie),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/StayInKitchen"), 3f, BelongsInKitchen),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/TakeItLikeAMan")),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/ThatCostYaAnArm"), 2f, null, null, null, 300f, false, true),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/ThisJobWouldBeGreat"), 2f, IsZombie),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/TonyThoughtYouWasDead"), 2.1f, IsMaleHumanZombie),
			new UnitQuoteType(damageCondition: IsBulletDamage, soundType: QuoteSound("Characters/Vinnie/YouStillLookPrettyGood"), weight: 3f),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/WelcomeToParty")),
			new UnitQuoteType(damageCondition: IsExplosive, soundType: QuoteSound("Characters/Vinnie/WhenInDoubt"), weight: 3f),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/YouAgain"), 3f, IsCommonEnemy),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/YouGotGuts"), 10f, IsGutsy),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/YouGuysAreAJokePuchline")),
			new UnitQuoteType(QuoteSound("Characters/Vinnie/ZombiesCantKillEm"), 2f, IsZombie)
		};
		vinnieCannoliQuotes = new UnitQuoteType[1]
		{
			new UnitQuoteType(QuoteSound("Characters/Vinnie/Cannoli", 1f, 1, 2), 1f, null, null, null, 0f)
		};
		vinnieWeaponPickupQuotes = new UnitQuoteType[1]
		{
			new UnitQuoteType(weaponCondition: IsTommygun, soundType: QuoteSound("Characters/Vinnie/Tommygun"))
		};
		gangsterDamageTakenQuotes = new UnitQuoteType[2]
		{
			new UnitQuoteType(QuoteSound("Characters/Gangsters/aah", 1f, 1, 6), 60f, null, null, null, 0f, true),
			new UnitQuoteType(QuoteSound("Characters/Gangsters/ooh", 1f, 1, 5), 50f, null, null, null, 0f, true)
		};
		gangsterDeathQuotes = new UnitQuoteType[4]
		{
			new UnitQuoteType(QuoteSound("Characters/Gangsters/aah4"), 10f, null, null, null, 0f, true),
			new UnitQuoteType(QuoteSound("Characters/Gangsters/aah7"), 10f, null, null, null, 0f, true),
			new UnitQuoteType(QuoteSound("Characters/Gangsters/EndOfRico")),
			new UnitQuoteType(QuoteSound("Characters/Gangsters/death1"), 10f, null, null, null, 0f, true)
		};
		gangsterSpawnQuotes = new UnitQuoteType[6]
		{
			new UnitQuoteType(QuoteSound("Characters/Gangsters/BreakHisLegs", 1f, 1, 3)),
			new UnitQuoteType(QuoteSound("Characters/Gangsters/BustYourChops", 1f, 1, 4)),
			new UnitQuoteType(QuoteSound("Characters/Gangsters/GetHim", 1f, 1, 3)),
			new UnitQuoteType(QuoteSound("Characters/Gangsters/GetHimOuttaHere", 1f, 1, 5)),
			new UnitQuoteType(QuoteSound("Characters/Gangsters/GetThatGuy", 1f, 1, 3)),
			new UnitQuoteType(QuoteSound("Characters/Gangsters/whosThisGuy1"))
		};
		gangsterBossTakenDamageQuotes = new UnitQuoteType[7]
		{
			new UnitQuoteType(QuoteSound("Characters/Sonny/aah", 1f, 1, 2), 20f, null, null, null, 0f, true),
			new UnitQuoteType(QuoteSound("Characters/Sonny/ah2"), 10f, null, null, null, 0f, true),
			new UnitQuoteType(QuoteSound("Characters/Sonny/ComeHere")),
			new UnitQuoteType(QuoteSound("Characters/Sonny/Respect")),
			new UnitQuoteType(QuoteSound("Characters/Sonny/TeachYouManners")),
			new UnitQuoteType(QuoteSound("Characters/Sonny/TurdWontFlush")),
			new UnitQuoteType(QuoteSound("Characters/Sonny/YouGotBalls"))
		};
		gangsterBossKillQuotes = new UnitQuoteType[1]
		{
			new UnitQuoteType(QuoteSound("Characters/Sonny/TakeThis"))
		};
		gangsterBossDeathQuotes = new UnitQuoteType[1]
		{
			new UnitQuoteType(QuoteSound("Characters/Sonny/ah2"), 1f, null, null, null, 0f, true)
		};
		frankieDamageTakenQuotes = new UnitQuoteType[4]
		{
			new UnitQuoteType(QuoteSound("Characters/Frankie/ah", 1f, 1, 2), 10f, null, null, null, 0f, true),
			new UnitQuoteType(QuoteSound("Characters/Frankie/NoPleaseDontHurtMe")),
			new UnitQuoteType(unitCondition: IsZombie, soundType: QuoteSound("Characters/Frankie/HelpMe")),
			new UnitQuoteType(unitCondition: IsZombie, soundType: QuoteSound("Characters/Frankie/GetBack"))
		};
		frankieDeathQuotes = new UnitQuoteType[1]
		{
			new UnitQuoteType(QuoteSound("Characters/Frankie/aah", 1f, 1, 2), 10f, null, null, null, 0f, true)
		};
		frankieQuoteIHateCannoli = new UnitQuoteType(QuoteSound("Characters/Frankie/OneMoreThingIHateCannoli"));
		frankieQuoteVinnieIsAngry = new UnitQuoteType(QuoteSound("Characters/Frankie/OohVinnieIsAngry"));
		frankieQuoteTimeToGoBoom = new UnitQuoteType(QuoteSound("Characters/Frankie/TimeToGoBoom"));
		frankieQuoteDealingWithWarHero = new UnitQuoteType(QuoteSound("Characters/Frankie/YoureDealingWithAWarhero"));
		evilFrankieOnFloorRandomQuotes = new UnitQuoteType[5]
		{
			new UnitQuoteType(QuoteSound("Characters/Frankie/YouReDone")),
			frankieQuoteDealingWithWarHero,
			frankieQuoteIHateCannoli,
			frankieQuoteVinnieIsAngry,
			frankieQuoteTimeToGoBoom
		};
		evilFrankieOnFloorRunToZeppelinQuotes = new UnitQuoteType[3]
		{
			new UnitQuoteType(QuoteSound("Characters/Frankie/IWasOnlyKidding")),
			new UnitQuoteType(QuoteSound("Characters/Frankie/IwasJustJokingAround")),
			new UnitQuoteType(QuoteSound("Characters/Frankie/DontShootIGiveUp"))
		};
		evilFrankieKillQuotes = new UnitQuoteType[2]
		{
			new UnitQuoteType(unitCondition: IsPlayer, soundType: QuoteSound("Characters/Frankie/TakeThatToughGuy")),
			new UnitQuoteType(unitCondition: IsPlayer, soundType: QuoteSound("Characters/Frankie/YouReDone"))
		};
		evilFrankieInZeppelinRandomQuotes = new UnitQuoteType[12]
		{
			new UnitQuoteType(QuoteSound("Characters/Frankie/YouFoolNowYoureGonnaGetIt")),
			new UnitQuoteType(QuoteSound("Characters/Frankie/IveWastedEnoughTimeOnYou")),
			new UnitQuoteType(QuoteSound("Characters/Frankie/HoldThatPoseVinnie")),
			new UnitQuoteType(QuoteSound("Characters/Frankie/IGottaPresentForYa")),
			new UnitQuoteType(QuoteSound("Characters/Frankie/StandStillSoICanShootYa")),
			new UnitQuoteType(QuoteSound("Characters/Frankie/YouBetterRunLikeTheRatYouAre")),
			new UnitQuoteType(QuoteSound("Characters/Frankie/YourGunsAreNoMatch")),
			new UnitQuoteType(QuoteSound("Characters/Frankie/ImBlowingYouOfThisRoof")),
			frankieQuoteDealingWithWarHero,
			frankieQuoteIHateCannoli,
			frankieQuoteVinnieIsAngry,
			frankieQuoteTimeToGoBoom
		};
		evilFrankieEntersZeppelin = new UnitQuoteType[2]
		{
			new UnitQuoteType(QuoteSound("Characters/Frankie/YouFoolNowYoureGonneGetIt")),
			new UnitQuoteType(QuoteSound("Characters/Frankie/PrepareToGetPerforated"))
		};
		evilFrankieInZeppelinEntersStage3 = new UnitQuoteType[2]
		{
			new UnitQuoteType(QuoteSound("Characters/Frankie/IfIDieImTakingYouWithMe")),
			new UnitQuoteType(QuoteSound("Characters/Frankie/ImGonnaKillYouIfItsTheLastThingIDo"))
		};
		scientistQuotes = new UnitQuoteType[8]
		{
			new UnitQuoteType(QuoteSound("Characters/Scientist/aah"), 1f, null, null, null, 120f),
			new UnitQuoteType(QuoteSound("Characters/Scientist/GoAway"), 1f, null, null, null, 120f),
			new UnitQuoteType(QuoteSound("Characters/Scientist/LeaveMeAlone"), 1f, null, null, null, 120f),
			new UnitQuoteType(QuoteSound("Characters/Scientist/NothingToSay"), 1f, null, null, null, 120f),
			new UnitQuoteType(QuoteSound("Characters/Scientist/StopChasingMe"), 1f, null, null, null, 120f),
			new UnitQuoteType(QuoteSound("Characters/Scientist/ToOldForThis"), 1f, null, null, null, 120f),
			new UnitQuoteType(QuoteSound("Characters/Scientist/WhatDoYouWant"), 1f, null, null, null, 120f),
			new UnitQuoteType(QuoteSound("Characters/Scientist/WhyAreYouDoingThis"), 1f, null, null, null, 120f)
		};
		soldierDamageTakenQuotes = new UnitQuoteType[7]
		{
			new UnitQuoteType(QuoteSound("Characters/Soldiers/aah1"), 10f, null, null, null, 1f, true),
			new UnitQuoteType(QuoteSound("Characters/Soldiers/aah2"), 10f, null, null, null, 1f, true),
			new UnitQuoteType(QuoteSound("Characters/Soldiers/aah3"), 10f, null, null, null, 1f, true),
			new UnitQuoteType(QuoteSound("Characters/Soldiers/aah4"), 10f, null, null, null, 1f, true),
			new UnitQuoteType(QuoteSound("Characters/Soldiers/aah5"), 10f, null, null, null, 1f, true),
			new UnitQuoteType(QuoteSound("Characters/Soldiers/aah6"), 10f, null, null, null, 1f, true),
			new UnitQuoteType(QuoteSound("Characters/Soldiers/IDidntSignUpForThis"))
		};
		soldierDeathQuotes = new UnitQuoteType[6]
		{
			new UnitQuoteType(QuoteSound("Characters/Soldiers/aah1"), 10f, null, null, null, 1f, true),
			new UnitQuoteType(QuoteSound("Characters/Soldiers/aah2"), 10f, null, null, null, 1f, true),
			new UnitQuoteType(QuoteSound("Characters/Soldiers/aah3"), 10f, null, null, null, 1f, true),
			new UnitQuoteType(QuoteSound("Characters/Soldiers/aah4"), 10f, null, null, null, 1f, true),
			new UnitQuoteType(QuoteSound("Characters/Soldiers/aah5"), 10f, null, null, null, 1f, true),
			new UnitQuoteType(QuoteSound("Characters/Soldiers/aah6"), 10f, null, null, null, 1f, true)
		};
		ratioType_5_4 = new AspectRatioType(5, 4);
		ratioType_4_3 = new AspectRatioType(4, 3);
		ratioType_3_2 = new AspectRatioType(3, 2);
		ratioType_16_10 = new AspectRatioType(16, 10);
		ratioType_16_9 = new AspectRatioType(16, 9);
		ratioType_other = new AspectRatioType(0, 0);
		screenResolutionTypes = new ScreenResolutionType[29]
		{
			new ScreenResolutionType(800, 500, ratioType_16_10),
			new ScreenResolutionType(800, 600, ratioType_4_3),
			new ScreenResolutionType(960, 600, ratioType_16_10),
			new ScreenResolutionType(1093, 614, ratioType_other),
			new ScreenResolutionType(1024, 600, ratioType_other),
			new ScreenResolutionType(1024, 768, ratioType_4_3),
			new ScreenResolutionType(1152, 864, ratioType_4_3),
			new ScreenResolutionType(1280, 720, ratioType_16_9),
			new ScreenResolutionType(1280, 768, ratioType_other),
			new ScreenResolutionType(1280, 800, ratioType_16_10),
			new ScreenResolutionType(1280, 854, ratioType_3_2),
			new ScreenResolutionType(1280, 960, ratioType_4_3),
			new ScreenResolutionType(1280, 1024, ratioType_5_4),
			new ScreenResolutionType(1344, 840, ratioType_16_10),
			new ScreenResolutionType(1344, 1008, ratioType_4_3),
			new ScreenResolutionType(1360, 768, ratioType_16_9),
			new ScreenResolutionType(1366, 768, ratioType_16_9),
			new ScreenResolutionType(1440, 900, ratioType_16_10),
			new ScreenResolutionType(1440, 960, ratioType_3_2),
			new ScreenResolutionType(1536, 864, ratioType_16_9),
			new ScreenResolutionType(1600, 900, ratioType_16_9),
			new ScreenResolutionType(1600, 1000, ratioType_16_10),
			new ScreenResolutionType(1600, 1200, ratioType_4_3),
			new ScreenResolutionType(1680, 1050, ratioType_16_10),
			new ScreenResolutionType(1920, 1080, ratioType_16_9),
			new ScreenResolutionType(1920, 1200, ratioType_16_10),
			new ScreenResolutionType(2048, 1536, ratioType_4_3),
			new ScreenResolutionType(2560, 1440, ratioType_16_9),
			new ScreenResolutionType(2560, 1600, ratioType_16_10)
		};
		versusGameTypes = new VersusSettings.GameType[1];
		versusTimeLimits = new float[6] { 0f, 120f, 300f, 600f, 900f, 1800f };
		versusKillLimits = new int[8] { 0, 3, 5, 10, 15, 20, 30, 50 };
		InitDamageTypes();
		InitSoundTypes();
		InitLayers();
		InitAnimatorParameters();
		InitBulletCasingTypes();
		InitParticleEffectTypes();
		InitExplosionEffectTypes();
		InitMuzzleEffectTypes();
		InitProjectileTypes();
		InitWeaponCategories();
		InitAmmoTypes();
		InitWeaponPickupTypes();
		InitWeaponTypes();
		InitWeaponTypes2();
		InitWeaponTypes3();
		InitVersusWeapons();
		InitAIPersonalityTypes();
		InitAlliances();
		InitUnitTypes();
		InitUnitTypes2();
		InitUnitTypes3();
		InitHeroTypes();
		InitDestructableTypes();
		InitCutsceneTypes();
		InitLevelTypes();
		InitDifficulties();
		InitVersusDifficultyTypes();
		InitKeybindingTypes();
		InitFonts();
		InitHints();
	}

	public static LevelType GetLevelType(int levelId)
	{
		LevelType[] array = levelTypes;
		foreach (LevelType levelType in array)
		{
			if (levelType.Id == levelId)
			{
				return levelType;
			}
		}
		return null;
	}

	private static void InitLevelTypes()
	{
		gameLevelType = new LevelType("Game", string.Empty, "Game", 1, false, false, 4.5f, string.Empty);
		mainMenuLevelType = new LevelType("MainMenu", string.Empty, "MainMenu", 2, false, false, 4.5f, string.Empty);
		nguiLevelType = new LevelType("NGUI", string.Empty, "NGUI", 3, false, false, 4.5f, string.Empty);
		emptyLevel = new LevelType("EmptyLevel", string.Empty, "EmptyLevel", 4, false, false, 4.5f, string.Empty);
		boatLevelType = new LevelType("BOAT_NAME", "BOAT_NAME_SUB", "boat", 5, true, false, 4.5f, "Boat", null, 1);
		harbourLevelType = new LevelType("HARBOUR_1_NAME", "HARBOUR_1_NAME_SUB", "harbour", 6, true, false, 4.5f, "HarbourPart1");
		harbourLevelPart2Type = new LevelType("HARBOUR_2_NAME", "HARBOUR_2_NAME_SUB", "harbourPart2", 7, true, false, 4.5f, "HarbourPart2");
		alleyStreetLevelType = new LevelType("ALLEYS_NAME", "ALLEYS_NAME_SUB", "alleyStreets", 8, true, false, 4.5f, "Alleys");
		stripclubLevelType = new LevelType("STRIPCLUB_NAME", "STRIPCLUB_NAME_SUB", "stripclub", 9, true, false, 4.5f, "Stripclub");
		bridgeLevelType = new LevelType("BRIDGE_NAME", "BRIDGE_NAME_SUB", "bridge", 10, true, false, 4.5f, "Bridge", friendlyFrankieHeroType);
		brokenBridgeLevelType = new LevelType("BROKEN_BRIDGE_NAME", "BROKEN_BRIDGE_NAME_SUB", "brokenBridge", 11, true, false, 4.5f, "BrokenBridge");
		sewersLevelType = new LevelType("SEWERS_PART_1_NAME", "SEWERS_PART_1_NAME_SUB", "sewers", 12, true, false, 4.5f, "SewersPart1");
		sewersPart2LevelType = new LevelType("SEWERS_PART_2_NAME", "SEWERS_PART_2_NAME_SUB", "sewersPart2", 13, true, false, 4.5f, "SewersPart2");
		secretLabType = new LevelType("SECRET_LAB_NAME", "SECRET_LAB_NAME_SUB", "secretLab", 14, true, false, 5.5f, "SecretLab");
		constructionSiteType = new LevelType("CONSTRUCTIONSITE_NAME", "CONSTRUCTIONSITE_NAME_SUB", "constructionSite", 15, true, false, 4.5f, "ConstructionSite");
		rooftopLevelType = new LevelType("ROOFTOPS_NAME", "ROOFTOPS_NAME_SUB", "rooftops", 16, true, false, 6.5f, "Rooftops");
		stripclubDemoLevelType = new LevelType("STRIPCLUB_NAME", "STRIPCLUB_NAME_SUB", "stripclub", 5, true, false, 4.5f, "Stripclub");
		versusRooftop0LevelType = new LevelType("VERSUS_ROOFTOPS_NAME", "VERSUS_ROOFTOPS_NAME_SUB", "VersusBelluccioTower", 17, false, true, 4.5f, "versusRooftops");
		versusRooftop1LevelType = new LevelType("VERSUS_ISLAND_NAME", "VERSUS_ISLAND_NAME_SUB", "VersusIsland", 18, false, true, 4.5f, "versusisland");
		versusRooftop2LevelType = new LevelType("VERSUS_INCINERATOR_NAME", "VERSUS_INCINERATOR_NAME_SUB", "VersusIncinerator", 19, false, true, 4.5f, "versusIncinerator");
		versusRooftopCraneLevelType = new LevelType("VERSUS_ROOFTOPS_CRANE_NAME", "VERSUS_ROOFTOPS_CRANE_NAME_SUB", "VersusAppartments", 20, false, true, 4.5f, "versusApartments");
		versusRuinsLevelType = new LevelType("VERSUS_RUINS_NAME", "VERSUS_RUINS_NAME_SUB", "VersusRuins", 21, false, true, 4.5f, "versusRuins");
		versusBridgeLevelType = new LevelType("VERSUS_BRIDGE_NAME", "VERSUS_BRIDGE_NAME_SUB", "VersusBrokenBridge", 22, false, true, 4.5f, "versusBrokenbridge");
		versusSewersLevelType = new LevelType("VERSUS_SEWERS_NAME", "VERSUS_SEWERS_NAME_SUB", "VersusSewers", 23, false, true, 4.5f, "versusSewers");
		levelTypes = new LevelType[22]
		{
			gameLevelType, mainMenuLevelType, nguiLevelType, boatLevelType, harbourLevelType, harbourLevelPart2Type, alleyStreetLevelType, stripclubLevelType, bridgeLevelType, brokenBridgeLevelType,
			sewersLevelType, sewersPart2LevelType, secretLabType, constructionSiteType, rooftopLevelType, versusRooftop1LevelType, versusRooftop2LevelType, versusRooftop0LevelType, versusRooftopCraneLevelType, versusRuinsLevelType,
			versusBridgeLevelType, versusSewersLevelType
		};
	}

	public static SoundType GetSoundTypeObject(SoundTypeId id)
	{
		switch (id)
		{
		case SoundTypeId.BASEBALL_BAT_DROP:
			return baseballBatDropSound;
		case SoundTypeId.METAL_PIPE_DROP:
			return metalPipeDropSound;
		case SoundTypeId.NINE_MM_CASING_DROP:
			return nineMMCasingDropSound;
		case SoundTypeId.SHELL_CASING_DROP:
			return shellCasingDropSound;
		case SoundTypeId.GRENADE_DROP:
			return grenadeDropSound;
		case SoundTypeId.GAS_GRENADE_DROP:
			return gasGrenadeDropSound;
		case SoundTypeId.WATER_SPLASH_UNITS1:
			return waterSplash1Sound;
		case SoundTypeId.WATER_SPLASH_OBJECTS1:
			return waterSplash2Sound;
		case SoundTypeId.WATER_SPLASH_OBJECTS2:
			return waterSplash3Sound;
		case SoundTypeId.FAT_AND_BOUNCY_JAZZ:
			return fatAndBouncyJazzSound;
		case SoundTypeId.RAIN_THUNDER:
			return rainThunderSound;
		case SoundTypeId.RAIN_INSIDE:
			return rainInsideSound;
		case SoundTypeId.ITALIAN_SERENADE:
			return italianSerenadeSound;
		case SoundTypeId.FAT_AND_BOUNCY_JAZZ_UPSTAIRS:
			return fatAndBouncyJazzUpstairsSound;
		case SoundTypeId.HARBOUR_OUTSIDE_1:
			return harbourOutside1Sound;
		case SoundTypeId.HARBOUR_OUTSIDE_2:
			return harbourOutside2Sound;
		case SoundTypeId.HARBOUR_INSIDE_1:
			return harbourInside1Sound;
		case SoundTypeId.RIVER_SIDE_1:
			return riverside1Sound;
		case SoundTypeId.SEWER_INSIDE_1:
			return sewerinside1Sound;
		case SoundTypeId.PIPE_WRENCH_DROP:
			return pipewrenchDropSound;
		case SoundTypeId.STEAM:
			return steamSound;
		case SoundTypeId.STEAM_CONSTANT:
			return steamConstantSound;
		case SoundTypeId.BILLBOARD:
			return billboardSound;
		case SoundTypeId.LEVER:
			return leverSound;
		case SoundTypeId.T_Rex_SNORING:
			return tRexSnoringSound;
		case SoundTypeId.T_REX_NEARING:
			return tRexNearingSound;
		case SoundTypeId.T_REX_BITE:
			return tRexBiteSound;
		case SoundTypeId.KITCHEN_FRYING_FOOD:
			return fryingFoodSound;
		case SoundTypeId.KITCHEN_FRYING_PAN:
			return fryingPanHitSound;
		case SoundTypeId.KITCHEN_FRYING_PAN_IMPACT:
			return fryingPanImpactSound;
		case SoundTypeId.KITCHEN_METAL_CLANG:
			return metalClangSound;
		case SoundTypeId.RUSTY_ON_CRANE:
			return rustyOnCraneSound;
		case SoundTypeId.WATER_PRESSURE_PIPES:
			return waterPressurePipes;
		case SoundTypeId.HEADSHOT:
			return headshotSoundType;
		case SoundTypeId.FIRE_LOOP:
			return fireLoopSoundType;
		case SoundTypeId.RAT_BOSS_INTRO:
			return ratBossSoundType;
		case SoundTypeId.RAT_BOSS_ENTRANCE:
			return ratBossEntranceSoundType;
		case SoundTypeId.EVACUATION_ANNOUNCEMENT:
			return evacuationAnnouncementSoundType;
		case SoundTypeId.INSIDE_SHIP:
			return insideShipSoundType;
		case SoundTypeId.OUTSIDE_SHIP:
			return outsideShipSoundType;
		case SoundTypeId.WIND:
			return windSoundType;
		case SoundTypeId.SECRET_LAB_MUSIC:
			return secretLabMusicSoundType;
		case SoundTypeId.WHEN_JOHNNY_COMES:
			return whenJohnnyComesSoundType;
		case SoundTypeId.SPEAKEASY:
			return speakeasySoundType;
		case SoundTypeId.VINTAGETUNE:
			return vintageTuneSoundType;
		case SoundTypeId.RAT_BOSS_SNIFF:
			return ratBossSniffSoundType;
		case SoundTypeId.BOSS_BATTLE_THEME:
			return bossBattleThemeSoundType;
		case SoundTypeId.SIREN_AIR_RAID:
			return sirenAirRaidSoundType;
		case SoundTypeId.ITALIAN_WEDDING:
			return italianWeddingSoundType;
		case SoundTypeId.VINTAGETUNE2:
			return vintageTune2SoundType;
		case SoundTypeId.VINTAGETUNE3:
			return vintageTune3SoundType;
		case SoundTypeId.FINALBOSSTHEME:
			return finalBossThemeSoundType;
		case SoundTypeId.RAT_PACK_CASINO:
			return ratPackCasinoSoundType;
		case SoundTypeId.VEGAS:
			return vegasSoundType;
		case SoundTypeId.ITALIANO:
			return italianoSoundType;
		case SoundTypeId.SPAGHETTI:
			return spaghettiSoundType;
		case SoundTypeId.METAL_FENCE_FALLS:
			return metalFenceFallsSoundType;
		case SoundTypeId.SECRET_LAB_GATE_OPENS:
			return secretLabGateOpensSoundType;
		case SoundTypeId.WEAPON_DROP:
			return weaponDropSound;
		case SoundTypeId.WEAPON_PICKUP_DROP:
			return weaponPickupDropSound;
		case SoundTypeId.SEWERS_MUSIC:
			return sewersMusicSoundType;
		case SoundTypeId.BLIMP:
			return blimpContinuousSoundType;
		case SoundTypeId.AMMO_PICKUP:
			return ammoPickupSoundType;
		case SoundTypeId.RAT_GROWL:
			return ratGrowlSoundType;
		case SoundTypeId.KICKING_IN_DOOR:
			return kickingInDoorSoundType;
		case SoundTypeId.ZOMBIE_ATTACK:
			return zombieMeleeAttackSoundType;
		case SoundTypeId.GOON_ATTACK:
			return goonMeleeAttackSoundType;
		case SoundTypeId.PLATFORM_START:
			return platformStartSoundType;
		case SoundTypeId.PLATFORM_MIDDLE:
			return platformMiddleSoundType;
		case SoundTypeId.PLATFORM_END:
			return platformEndSoundType;
		case SoundTypeId.ELECTRICITY_POLE:
			return electricityPoleSoundType;
		default:
			return null;
		}
	}

	public static int GetPriority(ESoundPriorityType soundPrioType)
	{
		switch (soundPrioType)
		{
		case ESoundPriorityType.CUTSCENE:
			return 25;
		case ESoundPriorityType.BG_MUSIC:
			return 50;
		case ESoundPriorityType.AUDIOZONE_ENVIRONMENT:
			return 75;
		case ESoundPriorityType.QUOTES:
			return 90;
		case ESoundPriorityType.EXPLOSIONS:
			return 100;
		case ESoundPriorityType.FLYING_ATTACKS:
			return 105;
		case ESoundPriorityType.MELEE_ATTACKS:
			return 110;
		case ESoundPriorityType.SPECIAL_DEATH:
			return 115;
		case ESoundPriorityType.FLYING_IMPACTS:
			return 120;
		case ESoundPriorityType.MELEE_IMPACTS:
			return 125;
		case ESoundPriorityType.LEVEL_MORE_IMPORTANT:
			return 135;
		case ESoundPriorityType.PICKUP:
			return 140;
		case ESoundPriorityType.NORMAL_SPAWN:
			return 145;
		case ESoundPriorityType.NORMAL_DEATH:
			return 150;
		case ESoundPriorityType.RELOAD:
			return 155;
		case ESoundPriorityType.DROP_MORE_IMPORTANT:
			return 165;
		case ESoundPriorityType.LANDING_FOOTSTEPS_MORE_IMPORTANT:
			return 170;
		case ESoundPriorityType.JUMP:
			return 175;
		case ESoundPriorityType.LEVEL_LESS_IMPORTANT:
			return 185;
		case ESoundPriorityType.DROP_LESS_IMPORTANT:
			return 200;
		case ESoundPriorityType.LANDING_FOOTSTEPS:
			return 215;
		case ESoundPriorityType.CASING_DROPS:
			return 230;
		case ESoundPriorityType.WUTISTHIS:
			return 255;
		default:
			return 255;
		}
	}

	public static void InitSoundTypes()
	{
		int priority = GetPriority(ESoundPriorityType.DROP_LESS_IMPORTANT);
		baseballBatDropSound = new SoundType("guns/baseballBatDrop", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.DROP_LESS_IMPORTANT);
		metalPipeDropSound = new SoundType("guns/metalPipeDrop", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		Vector2 pitchLimits = new Vector2(0.9f, 1.1f);
		priority = GetPriority(ESoundPriorityType.CASING_DROPS);
		nineMMCasingDropSound = new SoundType("guns/9mm_casing", 1, 1, true, false, 0.5f, pitchLimits, 2.25f, false, priority);
		pitchLimits = new Vector2(0.9f, 1.1f);
		priority = GetPriority(ESoundPriorityType.CASING_DROPS);
		shellCasingDropSound = new SoundType("guns/ShotgunShell1", 1, 1, true, false, 0.5f, pitchLimits, 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.DROP_MORE_IMPORTANT);
		grenadeDropSound = new SoundType("explosions/grenadeDrop", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.DROP_MORE_IMPORTANT);
		gasGrenadeDropSound = new SoundType("explosions/gasgrenadeDrop", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.DROP_LESS_IMPORTANT);
		weaponDropSound = new SoundType("props/PistolOnFloor", 1, 1, true, false, 0.8f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.DROP_MORE_IMPORTANT);
		weaponPickupDropSound = new SoundType("props/WeaponPickupOnFloor", 1, 1, true, false, 0.8f, default(Vector2), 2.25f, false, priority);
		Vector2 pitchLimits2 = new Vector2(0.9f, 1.1f);
		priority = GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT);
		waterSplash1Sound = new SoundType("effects/water-splash", 1, 1, true, false, 0.5f, pitchLimits2, 2.25f, false, priority);
		pitchLimits2 = new Vector2(0.9f, 1.1f);
		priority = GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT);
		waterSplash2Sound = new SoundType("effects/water-splash_object1", 1, 1, true, false, 0.3f, pitchLimits2, 2.25f, false, priority);
		pitchLimits2 = new Vector2(0.9f, 1.1f);
		priority = GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT);
		waterSplash3Sound = new SoundType("effects/water-splash_object2", 1, 1, true, false, 0.3f, pitchLimits2, 2.25f, false, priority);
		fatAndBouncyJazzSound = new SoundType("music/FatAndBouncyJazz", 1, 1, false, false, 0.5f, default(Vector2), 2.25f, true, GetPriority(ESoundPriorityType.BG_MUSIC));
		rainThunderSound = new SoundType("environment/rainThunderLoop2", 1, 1, false, false, 0.7f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT));
		rainInsideSound = new SoundType("environment/rainInside", 1, 1, false, false, 0.9f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT));
		priority = GetPriority(ESoundPriorityType.BG_MUSIC);
		italianSerenadeSound = new SoundType("music/ItalianSerenade", 1, 1, false, false, 0.35f, default(Vector2), 2.25f, true, priority);
		fatAndBouncyJazzUpstairsSound = new SoundType("music/FBJazzUpstairs", 1, 1, false, false, 0.5f, default(Vector2), 2.25f, true, GetPriority(ESoundPriorityType.BG_MUSIC));
		priority = GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT);
		harbourOutside1Sound = new SoundType("environment/harbourOutside01", 1, 1, false, false, 0.5f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT);
		harbourOutside2Sound = new SoundType("environment/harbourOutside02", 1, 1, false, false, 0.5f, default(Vector2), 2.25f, false, priority);
		harbourInside1Sound = new SoundType("environment/HangarInside", 1, 1, false, false, 0.9f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT));
		riverside1Sound = new SoundType("environment/Riverside", 1, 1, false, false, 0.75f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT));
		sewerinside1Sound = new SoundType("sewers/SewerInside", 1, 1, false, false, 0.85f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT));
		priority = GetPriority(ESoundPriorityType.DROP_LESS_IMPORTANT);
		pipewrenchDropSound = new SoundType("guns/pipewrenchDrop", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		Vector2 pitchLimits3 = new Vector2(0.9f, 1.1f);
		priority = GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT);
		steamSound = new SoundType("effects/Steam", 1, 1, true, false, 0.15f, pitchLimits3, 4f, false, priority);
		steamConstantSound = new SoundType("effects/SteamConstant", 1, 1, false, false, 0.15f, new Vector2(0.9f, 1.1f), 4f, false, GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT));
		pitchLimits3 = new Vector2(0.9f, 1.1f);
		priority = GetPriority(ESoundPriorityType.LEVEL_LESS_IMPORTANT);
		billboardSound = new SoundType("effects/ElectricityZapp", 1, 1, true, false, 0.5f, pitchLimits3, 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT);
		leverSound = new SoundType("props/lever", 1, 1, true, false, 0.75f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.LEVEL_LESS_IMPORTANT);
		tRexSnoringSound = new SoundType("characters/monster/TrexSnoring", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.LEVEL_LESS_IMPORTANT);
		tRexNearingSound = new SoundType("characters/monster/TrexNearing", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.LEVEL_LESS_IMPORTANT);
		tRexBiteSound = new SoundType("characters/monster/TrexBite", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		fryingFoodSound = new SoundType("effects/Frying_Food", 1, 1, false, false, 0.25f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.WUTISTHIS));
		priority = GetPriority(ESoundPriorityType.WUTISTHIS);
		fryingPanHitSound = new SoundType("effects/FryingPanHit", 1, 1, true, false, 0.25f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.WUTISTHIS);
		fryingPanImpactSound = new SoundType("effects/FryingPanHit", 1, 1, true, false, 0.25f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.WUTISTHIS);
		metalClangSound = new SoundType("effects/MetalClang", 1, 1, true, false, 0.25f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT);
		rustyOnCraneSound = new SoundType("characters/rusty/RustyOnCrane", 1, 1, true, false, 0.85f, default(Vector2), 23f, false, priority);
		priority = GetPriority(ESoundPriorityType.LANDING_FOOTSTEPS);
		vinnieStopRunningLandingSound = new SoundType("characters/footstepsvinnie/stopRunning-Landing", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.JUMP);
		vinnieJumpSound = new SoundType("characters/footstepsvinnie/jump", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		Vector2 pitchLimits4 = new Vector2(0.9f, 1.1f);
		priority = GetPriority(ESoundPriorityType.LEVEL_LESS_IMPORTANT);
		waterPressurePipes = new SoundType("effects/WaterPressurePipes", 1, 1, true, false, 0.5f, pitchLimits4, 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.FLYING_IMPACTS);
		headshotSoundType = new SoundType("explosions/headShot", 1, 1, true, false, 1f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT);
		checkpointSoundType = new SoundType("props/CheckPoint", 1, 1, true, false, 0.625f, default(Vector2), 2.25f, false, priority);
		fireLoopSoundType = new SoundType("effects/FireLoop", 1, 1, false, false, 0.4f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT));
		priority = GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT);
		ratBossSoundType = new SoundType("characters/zombies/RatBossGrowl", 1, 1, true, false, 1f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.QUOTES);
		ratBossSniffSoundType = new SoundType("characters/zombies/RatBossSniff", 1, 1, true, false, 1f, default(Vector2), 2.25f, false, priority);
		MaxVolumeSoundRangeType soundRangeType = new MaxVolumeSoundRangeType();
		priority = GetPriority(ESoundPriorityType.QUOTES);
		ratBossEntranceSoundType = new SoundType("characters/zombies/RatBossEntrance", 1, 1, true, false, 1f, default(Vector2), 2.25f, false, priority, soundRangeType);
		evacuationAnnouncementSoundType = new SoundType("environment/EvactuationAnnouncement", 1, 1, false, false, 0.7f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT));
		insideShipSoundType = new SoundType("environment/InsideShip", 1, 1, false, false, 0.9f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT));
		outsideShipSoundType = new SoundType("environment/OutsideShip", 1, 1, false, false, 0.5f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT));
		windSoundType = new SoundType("environment/Wind", 1, 1, false, false, 0.5f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT));
		priority = GetPriority(ESoundPriorityType.BG_MUSIC);
		secretLabMusicSoundType = new SoundType("music/SecretLabMusic", 1, 1, false, false, 0.4f, default(Vector2), 2.25f, true, priority);
		priority = GetPriority(ESoundPriorityType.BG_MUSIC);
		whenJohnnyComesSoundType = new SoundType("music/WhenJohnnyComesMarchingHome", 1, 1, false, false, 0.5f, default(Vector2), 2.25f, true, priority);
		priority = GetPriority(ESoundPriorityType.BG_MUSIC);
		speakeasySoundType = new SoundType("music/Speakeasy", 1, 1, false, false, 0.5f, default(Vector2), 2.25f, true, priority);
		priority = GetPriority(ESoundPriorityType.BG_MUSIC);
		vintageTuneSoundType = new SoundType("music/VintageTune", 1, 1, false, false, 0.5f, default(Vector2), 2.25f, true, priority);
		priority = GetPriority(ESoundPriorityType.BG_MUSIC);
		bossBattleThemeSoundType = new SoundType("music/BossBattleTheme", 1, 1, false, false, 0.3f, default(Vector2), 2.25f, true, priority);
		sirenAirRaidSoundType = new SoundType("environment/SirenAirRaid", 1, 1, false, false, 0.5f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT));
		priority = GetPriority(ESoundPriorityType.BG_MUSIC);
		italianWeddingSoundType = new SoundType("music/italianWedding", 1, 1, false, false, 0.4f, default(Vector2), 2.25f, true, priority);
		priority = GetPriority(ESoundPriorityType.BG_MUSIC);
		vintageTune2SoundType = new SoundType("music/VintageTune2", 1, 1, false, false, 0.2f, default(Vector2), 2.25f, true, priority);
		priority = GetPriority(ESoundPriorityType.BG_MUSIC);
		vintageTune3SoundType = new SoundType("music/VintageTune3", 1, 1, false, false, 0.3f, default(Vector2), 2.25f, true, priority);
		priority = GetPriority(ESoundPriorityType.BG_MUSIC);
		finalBossThemeSoundType = new SoundType("music/FinalBossTheme", 1, 1, false, false, 0.5f, default(Vector2), 2.25f, true, priority);
		priority = GetPriority(ESoundPriorityType.BG_MUSIC);
		ratPackCasinoSoundType = new SoundType("music/RatPackCasino", 1, 1, false, false, 0.25f, default(Vector2), 2.25f, true, priority);
		priority = GetPriority(ESoundPriorityType.BG_MUSIC);
		vegasSoundType = new SoundType("music/Vegas", 1, 1, false, false, 0.25f, default(Vector2), 2.25f, true, priority);
		priority = GetPriority(ESoundPriorityType.BG_MUSIC);
		italianoSoundType = new SoundType("music/Italiano", 1, 1, false, false, 0.3f, default(Vector2), 2.25f, true, priority);
		priority = GetPriority(ESoundPriorityType.BG_MUSIC);
		spaghettiSoundType = new SoundType("music/Spaghetti", 1, 1, false, false, 0.3f, default(Vector2), 2.25f, true, priority);
		priority = GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT);
		metalFenceFallsSoundType = new SoundType("props/MetalFenceFalls", 1, 1, true, false, 0.9f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT);
		secretLabGateOpensSoundType = new SoundType("props/EndGateOpens", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.BG_MUSIC);
		sewersMusicSoundType = new SoundType("music/sewersmusic", 1, 1, false, false, 0.37f, default(Vector2), 2.25f, true, priority);
		blimpContinuousSoundType = new SoundType("props/blimpContinuous", 1, 1, false, false, 0.8f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT));
		priority = GetPriority(ESoundPriorityType.PICKUP);
		ammoPickupSoundType = new SoundType("props/GunAmmoPickup", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.MELEE_ATTACKS);
		ratGrowlSoundType = new SoundType("characters/zombies/RatGrowl", 1, 2, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.MELEE_IMPACTS);
		kickingInDoorSoundType = new SoundType("props/KickingDoorIn", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		zombieMeleeAttackSoundType = new SoundType("characters/zombies/ZombieAttack", 1, 4, true, false, 0.5f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.MELEE_ATTACKS));
		goonMeleeAttackSoundType = new SoundType("guns/Woosh0", 1, 2, true, false, 0.5f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.MELEE_ATTACKS));
		priority = GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT);
		platformStartSoundType = new SoundType("props/MovingPlatformStart", 1, 1, true, false, 0.85f, default(Vector2), 3.5f, false, priority);
		priority = GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT);
		platformMiddleSoundType = new SoundType("props/MovingPlatformMiddle", 1, 1, false, false, 0.85f, default(Vector2), 3.5f, false, priority);
		priority = GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT);
		platformEndSoundType = new SoundType("props/MovingPlatformEnd", 1, 1, true, false, 0.85f, default(Vector2), 3.5f, false, priority);
		priority = GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT);
		electricityPoleSoundType = new SoundType("props/ElectricityPole", 1, 1, false, false, 0.5f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.FLYING_IMPACTS);
		electrocutionSoundType = new SoundType("guns/TeslaStart", 1, 1, true, true, 0.5f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT);
		soundRangeType = new MaxVolumeSoundRangeType();
		countdownSoundType = new SoundType("effects/CountDown", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority, soundRangeType);
		priority = GetPriority(ESoundPriorityType.AUDIOZONE_ENVIRONMENT);
		spawnSoundType = new SoundType("effects/SpawnEffect", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
	}

	public static DamageType DamageTypeId2Object(DamageTypeId id)
	{
		switch (id)
		{
		case DamageTypeId.NULL:
			return nullDamageType;
		case DamageTypeId.MELEE:
			return meleeDamageType;
		case DamageTypeId.FIRE:
			return fireDamageType;
		case DamageTypeId.GAS:
			return gasDamageType;
		default:
			Debug.LogWarning("Could not find DamageTypeId with id " + id);
			return null;
		}
	}

	public static void InitDamageTypes()
	{
		nullDamageType = new DamageType(false, false, false, 1f, false, false, false, false, false, false, false, false, false, string.Empty, string.Empty, string.Empty, string.Empty);
		int priority = GetPriority(ESoundPriorityType.SPECIAL_DEATH);
		SoundType unitDeathSoundType = new SoundType("explosions/zombieFireball", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		fireDamageType = new DamageType(true, true, false, 1f, false, false, false, false, false, true, false, false, false, "Prefabs/Particles/BurnStandingZombie", "Prefabs/Particles/BurnCrawlingZombie", "Prefabs/Particles/BurnFloatingZombie", "Prefabs/Particles/BurnRat", null, unitDeathSoundType);
		priority = GetPriority(ESoundPriorityType.SPECIAL_DEATH);
		unitDeathSoundType = new SoundType("explosions/fireballTesla", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		electricityDamageType = new DamageType(true, true, false, 0f, false, false, false, false, true, false, false, false, false, "Prefabs/Particles/ElectrocuteStandingZombieToDead", "Prefabs/Particles/ElectrocuteCrawlingZombieToDead", "Prefabs/Particles/ElectrocuteFloatingZombieToDead", "Prefabs/Particles/ElectrocuteRatToDead", null, unitDeathSoundType);
		explosiveDamageType = new DamageType(false, false, false, 1f, true, false, false, false, false, false, false, true, false, string.Empty, string.Empty, string.Empty, string.Empty);
		priority = GetPriority(ESoundPriorityType.SPECIAL_DEATH);
		unitDeathSoundType = new SoundType("effects/zombieMelting", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		gasDamageType = new DamageType(true, true, false, 0f, false, false, false, false, false, false, true, false, false, "Prefabs/Particles/MeltStandingZombie", "Prefabs/Particles/MeltCrawlingZombie", string.Empty, string.Empty, null, unitDeathSoundType);
		priority = GetPriority(ESoundPriorityType.SPECIAL_DEATH);
		unitDeathSoundType = new SoundType("effects/zombieMelting", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		spitDamageType = new DamageType(true, true, false, 1f, false, false, false, false, false, false, false, false, true, "Prefabs/Particles/MeltStandingZombie", "Prefabs/Particles/MeltCrawlingZombie", string.Empty, string.Empty, null, unitDeathSoundType);
		string empty = string.Empty;
		string empty2 = string.Empty;
		priority = GetPriority(ESoundPriorityType.SPECIAL_DEATH);
		poisonWaterDamageType = new DamageType(true, true, false, 0f, false, false, false, false, false, false, false, false, true, "Prefabs/Particles/MeltStandingZombie", "Prefabs/Particles/MeltCrawlingZombie", empty, empty2, null, new SoundType("effects/zombieMelting", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority));
		string empty3 = string.Empty;
		string empty4 = string.Empty;
		string empty5 = string.Empty;
		string empty6 = string.Empty;
		Vector2 pitchLimits = new Vector2(0.9f, 1.1f);
		priority = GetPriority(ESoundPriorityType.FLYING_IMPACTS);
		bulletDamageType = new DamageType(true, true, false, 1f, true, true, false, true, false, false, false, false, false, empty3, empty4, empty5, empty6, new SoundType("bulletimpacts/BulletImpactBody", 1, 1, true, false, 0.5f, pitchLimits, 2.25f, false, priority));
		priority = GetPriority(ESoundPriorityType.SPECIAL_DEATH);
		unitDeathSoundType = new SoundType("effects/zombieMelting", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		burpGasDamageType = new DamageType(true, true, false, 0f, false, false, false, false, false, false, true, false, false, "Prefabs/Particles/MeltStandingZombie", "Prefabs/Particles/MeltCrawlingZombie", string.Empty, string.Empty, null, unitDeathSoundType);
		meleeDamageType = new DamageType(true, true, true, 1f, true, false, true, false, false, false, false, false, false, string.Empty, string.Empty, string.Empty, string.Empty);
		priority = GetPriority(ESoundPriorityType.MELEE_IMPACTS);
		unitDeathSoundType = new SoundType("props/kickHit", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		kickDamageType = new DamageType(true, true, true, 3f, false, false, true, false, false, false, false, false, false, string.Empty, string.Empty, string.Empty, string.Empty, unitDeathSoundType);
		priority = GetPriority(ESoundPriorityType.MELEE_ATTACKS);
		unitDeathSoundType = new SoundType("characters/zombies/ZombieChargerHit", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		chargeAndBatDamageType = new DamageType(true, true, true, 2f, true, false, true, false, false, false, false, false, false, string.Empty, string.Empty, string.Empty, string.Empty, unitDeathSoundType);
	}

	private static void InitLayers()
	{
		PLAYER_LAYER = LayerMask.NameToLayer("Vinnie");
		ZOMBIE_LAYER = LayerMask.NameToLayer("Zombie");
		GANGSTER_LAYER = LayerMask.NameToLayer("Gangster");
		ARMY_LAYER = LayerMask.NameToLayer("Army");
		DEAD_UNITS_LAYER = LayerMask.NameToLayer("DeadUnits");
		DESTRUCTABLE_WALKTHROUGH_LAYER = LayerMask.NameToLayer("DestructablesWalkthrough");
		DESTRUCTABLE_COLLISION_LAYER = LayerMask.NameToLayer("DestructablesCollision");
		WORLD_LAYER = LayerMask.NameToLayer("World");
		PLAYER_BLOCK_LAYER = LayerMask.NameToLayer("VinnieBlocker");
		WORLD_ONE_WAY_LAYER = LayerMask.NameToLayer("WorldOneWay");
		WORLD_ONE_WAY_TEMP_LAYER = LayerMask.NameToLayer("WorldOneWayTemp");
		CAMERA_LAYER = LayerMask.NameToLayer("Camera");
		PLAYER_PROJECTILES_LAYER = LayerMask.NameToLayer("PlayerProjectiles");
		ZOMBIE_PROJECTILES_LAYER = LayerMask.NameToLayer("ZombieProjectiles");
		GANGSTER_PROJECTILES_LAYER = LayerMask.NameToLayer("GangsterProjectiles");
		ARMY_PROJECTILES_LAYER = LayerMask.NameToLayer("ArmyProjectiles");
		PROPS_LAYER = LayerMask.NameToLayer("Props");
		PICKUP_LAYER = LayerMask.NameToLayer("Pickups");
		THROWABLE_PROJECTILES_LAYER = LayerMask.NameToLayer("ThrowableProjectiles");
		UNIT_TRIGGER_LAYER = LayerMask.NameToLayer("UnitTrigger");
		WORLD_ONLY_COLLISION_LAYER = LayerMask.NameToLayer("WorldOnlyCollision");
		NGUI_LAYER = LayerMask.NameToLayer("NGUI");
		WEAK_BARRICADE_LAYER = LayerMask.NameToLayer("TransparentFX");
		UNIT_OBSTACLE_LAYERMASK = (1 << WORLD_LAYER) | (1 << DESTRUCTABLE_COLLISION_LAYER);
		DESTRUCTABLES_LAYERMASK = (1 << DESTRUCTABLE_COLLISION_LAYER) | (1 << DESTRUCTABLE_WALKTHROUGH_LAYER) | (1 << WEAK_BARRICADE_LAYER);
		DAMAGEABLE_LAYERMASK = (1 << PLAYER_LAYER) | (1 << ZOMBIE_LAYER) | (1 << GANGSTER_LAYER) | (1 << ARMY_LAYER) | DESTRUCTABLES_LAYERMASK;
		WATER_LAYER = LayerMask.NameToLayer("Water");
	}

	private static void InitAnimatorParameters()
	{
		ANIMATOR_RUN_PARAMETER = Animator.StringToHash("run");
		ANIMATOR_JUMP_PARAMETER = Animator.StringToHash("jump");
		ANIMATOR_LAND_PARAMETER = Animator.StringToHash("land");
		ANIMATOR_FALL_PARAMETER = Animator.StringToHash("fall");
		ANIMATOR_KICK_PARAMETER = Animator.StringToHash("kick");
		ANIMATOR_CROUCH_PARAMETER = Animator.StringToHash("crouch");
		ANIMATOR_THROW_PARAMETER = Animator.StringToHash("throw");
		ANIMATOR_DIE1_PARAMETER = Animator.StringToHash("die1");
		ANIMATOR_DIE2_PARAMETER = Animator.StringToHash("die2");
		ANIMATOR_ARMS_DIE_PARAMETER = Animator.StringToHash("armsDie");
		ANIMATOR_ATTACK_PARAMETER = Animator.StringToHash("attack");
		ANIMATOR_MOVE_PARAMETER = Animator.StringToHash("move");
		ANIMATOR_STAGE_PARAMETER = Animator.StringToHash("stage");
		ANIMATOR_JUMP_ATTACK_PARAMETER = Animator.StringToHash("jumpAttack");
		ANIMATOR_JUMP_ATTACK_START_PARAMETER = Animator.StringToHash("jumpAttackStart");
		ANIMATOR_ALERT_PARAMETER = Animator.StringToHash("alert");
		ANIMATOR_INSTANT_ALERT_PARAMETER = Animator.StringToHash("instantAlert");
		ANIMATOR_VARIATION_PARAMETER = Animator.StringToHash("variation");
		ANIMATOR_CROUCHING_PARAMETER = Animator.StringToHash("crouching");
		ANIMATOR_KICKBACK_PARAMETER = Animator.StringToHash("kickback");
		ANIMATOR_STOP_KICKBACK_PARAMETER = Animator.StringToHash("stopKickback");
		ANIMATOR_IMMUNE_PARAMETER = Animator.StringToHash("immune");
		ANIMATOR_RELOAD_PARAMETER = Animator.StringToHash("reload");
		ANIMATOR_STANDING_PARAMETER = Animator.StringToHash("standing");
		ANIMATOR_HIT_PARAMETER = Animator.StringToHash("hit");
		ANIMATOR_P_HIT_PARAMETER = Animator.StringToHash("p hit");
		ANIMATOR_S_HIT_PARAMETER = Animator.StringToHash("s hit");
		ANIMATOR_SHIELD_HP_PARAMATER = Animator.StringToHash("shieldHP");
		ANIMATOR_HP_PARAMATER = Animator.StringToHash("HP");
		ANIMATOR_ATTACKING_PARAMETER = Animator.StringToHash("attacking");
		ANIMATOR_KICKING_PARAMETER = Animator.StringToHash("kicking");
		ANIMATOR_RELOADING_PARAMETER = Animator.StringToHash("reloading");
		ANIMATOR_THROWING_PARAMETER = Animator.StringToHash("throwing");
		ANIMATOR_TAKING_PARAMETER = Animator.StringToHash("taking");
		ANIMATOR_REMOVING_PARAMETER = Animator.StringToHash("removing");
		ANIMATOR_KICKBACKED_PARAMETER = Animator.StringToHash("kickbacked");
		ANIMATOR_CHARGE_PARAMETER = Animator.StringToHash("charge");
		ANIMATOR_CHARGING_PARAMETER = Animator.StringToHash("charging");
		ANIMATOR_ENABLE_PARAMETER = Animator.StringToHash("enable");
		ANIMATOR_WRONG_SIDE_ANIMATOR = Animator.StringToHash("wrongSide");
		ANIMATOR_COLOR_PARAMETER = Animator.StringToHash("color");
		ANIMATOR_ON_TAKE_DAMAGE_PARAMETER = Animator.StringToHash("onTakeDamage");
	}

	private static void InitBulletCasingTypes()
	{
		pistolBulletCasingType = new BulletCasingType("Prefabs/Projectiles/BulletCasing", 3.5f, 5.5f, -1200f, -200f, false);
		shotgunBulletCasingType = new BulletCasingType("Prefabs/Projectiles/ShotgunShell", 2.5f, 3.5f, -500f, -200f, true);
	}

	public static ParticleEffectType ParticleEffectTypeId2Object(ParticleTypeId id)
	{
		switch (id)
		{
		case ParticleTypeId.MOLOTOV:
			return molotovParticleEffectType;
		case ParticleTypeId.BAZOOKA:
			return bazookaParticleEffectType;
		default:
			Debug.LogWarning("Could not find ParticleEffectType with id " + id);
			return null;
		}
	}

	private static void InitParticleEffectTypes()
	{
		int priority = GetPriority(ESoundPriorityType.FLYING_IMPACTS);
		bulletImpactParticleEffectType = new ParticleEffectType("Prefabs/Particles/CFX2_GroundWoodHit", 1f, new SoundType("bulletimpacts/bulletimpact0", 0, 5, true, false, 0.5f, default(Vector2), 2.25f, false, priority));
		priority = GetPriority(ESoundPriorityType.EXPLOSIONS);
		bazookaParticleEffectType = new ParticleEffectType("Prefabs/Particles/BazookaExplosion", 3f, new SoundType("explosions/grenade(2sec)", 1, 1, true, false, 0.8f, default(Vector2), 6.5f, false, priority));
		priority = GetPriority(ESoundPriorityType.EXPLOSIONS);
		grenadeParticleEffectType = new ParticleEffectType("Prefabs/Particles/GrenadeExplosion", 3f, new SoundType("explosions/grenade(2sec)", 1, 1, true, false, 0.8f, default(Vector2), 6.5f, false, priority));
		string[] objectsToColorize = new string[1] { "WaterSplash" };
		priority = GetPriority(ESoundPriorityType.EXPLOSIONS);
		underWaterGrenadeParticleEffectType = new ParticleEffectType("Prefabs/Particles/Water/WaterGrenadeExplosion", 3f, new SoundType("explosions/grenade(2sec)", 1, 1, true, false, 0.8f, default(Vector2), 2.25f, false, priority), 0f, 0f, 0f, 0f, objectsToColorize);
		priority = GetPriority(ESoundPriorityType.EXPLOSIONS);
		molotovParticleEffectType = new ParticleEffectType("Prefabs/Particles/MolotovExplosion", 1.65f, new SoundType("guns/MolotovImpact", 1, 1, true, false, 0.8f, default(Vector2), 6.5f, false, priority));
		priority = GetPriority(ESoundPriorityType.EXPLOSIONS);
		gasGrenadeParticleEffectType = new ParticleEffectType("Prefabs/Particles/GasGrenadeExplosion", 2.3f, new SoundType("explosions/gasgrenade", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority));
		priority = GetPriority(ESoundPriorityType.EXPLOSIONS);
		floaterParticleEffectType = new ParticleEffectType("Prefabs/Particles/FloaterExplosion", 1.6f, new SoundType("explosions/gasgrenade", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority));
		priority = GetPriority(ESoundPriorityType.FLYING_IMPACTS);
		shieldParticleEffectType = new ParticleEffectType("Prefabs/Particles/BulletRicochet", 0.334f, new SoundType("bulletimpacts/bulletimpact0", 0, 5, true, false, 0.5f, default(Vector2), 2.25f, false, priority));
		priority = GetPriority(ESoundPriorityType.FLYING_IMPACTS);
		deadLadyCloudParticleEffectType = new ParticleEffectType("Prefabs/Particles/DeadLadyCloud", 7.5f, new SoundType("explosions/gasgrenade", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), 0f, 2.8f, 0.5f);
		spitCloudParticleEffectType = new ParticleEffectType("Prefabs/Particles/spitCloud", 0.5f);
		spawnParticleEffectType = new ParticleEffectType("Prefabs/Particles/SpawnEffect", 4.4f);
	}

	public static ExplosionEffectType ExplosionEffectTypeId2Object(ExplosionEffectTypeId id)
	{
		switch (id)
		{
		case ExplosionEffectTypeId.BAZOOKA:
			return bazookaExplosionEffectType;
		case ExplosionEffectTypeId.GRENADE:
			return grenadeExplosionEffectType;
		default:
			Debug.LogWarning("Could not find ExplosionEffectType with id " + id);
			return null;
		}
	}

	private static void InitExplosionEffectTypes()
	{
		bazookaExplosionEffectType = new ExplosionEffectType(bazookaParticleEffectType, explosiveDamageType, new Vector2(0f, 0f), 1.4f, 1f, false, 0.75f, 800f, 300f, 75f, 1, 0f, 0f, false, true, true, -1f, true);
		gangsterBazookaExplosionEffectType = new ExplosionEffectType(bazookaParticleEffectType, explosiveDamageType, new Vector2(0f, 0f), 2.7f, 0.4f, false, 0.6f, 800f, 300f, 40f, 1, 0f, 0f, false, false, false, -1f, true);
		grenadeExplosionEffectType = new ExplosionEffectType(grenadeParticleEffectType, explosiveDamageType, new Vector2(0f, 0f), 2.7f, 0.4f, true, 0.6f, 800f, 300f, 70f, 1, 0f, 0f, false, false, false, 0.4f, true);
		gangsterGrenadeExplosionEffectType = new ExplosionEffectType(grenadeParticleEffectType, explosiveDamageType, new Vector2(0f, 0f), 2.7f, 0.5f, true, 0.6f, 800f, 300f, 30f, 1, 0f, 0f, false, false, false, 0.4f, true);
		zeppelinGrenadeExplosionEffectType = new ExplosionEffectType(grenadeParticleEffectType, explosiveDamageType, new Vector2(0f, 0f), 2.7f, 0.5f, true, 0.6f, 800f, 300f, 30f, 1, 0f, 0f, false, false, false, 0.4f, true, true);
		underWaterGrenadeExplosionEffectType = new ExplosionEffectType(underWaterGrenadeParticleEffectType, explosiveDamageType, new Vector2(0f, 0f), 2.7f, 0.4f, true, 0.6f, 800f, 300f, 70f, 1, 0f, 0f, false, false, false, -1f, true);
		molotovExplosionEffectType = new ExplosionEffectType(molotovParticleEffectType, fireDamageType, new Vector2(0f, 0f), 2f, 1f, true, 1f, 0f, 0f, 12f, 5, 0.05f, 0.85f, false, false, false, -1f);
		gasGrenadeExplosionEffectType = new ExplosionEffectType(gasGrenadeParticleEffectType, gasDamageType, new Vector2(0f, 0f), 2f, 1f, true, 1f, 0f, 0f, 10f, 5, 0.25f, 0.95f, false, false, false, 0.4f);
		floaterExplosionEffectType = new ExplosionEffectType(floaterParticleEffectType, gasDamageType, new Vector2(0f, 0f), 0.6f, 1f, true, 1f, 0f, 0f, 5f, 5, 0f, 0.8f, false, false, false, 0.4f, false, true);
		deadLadyCloudEffectType = new ExplosionEffectType(deadLadyCloudParticleEffectType, null, new Vector2(0f, 0f), 0f, 0f, true, 0f, 0f, 0f, 0f, 0, 0f, 0f, false, false, false, 0f, false, true, true);
		barrelExplosionEffectType = new ExplosionEffectType(grenadeParticleEffectType, explosiveDamageType, new Vector2(0f, 0f), 3f, 0.4f, true, 0.6f, 700f, 400f, 40f, 1, 0f, 0f, false, false, false, -1f, true);
		carExplosionEffectType = new ExplosionEffectType(grenadeParticleEffectType, explosiveDamageType, new Vector2(0f, 9f), 4f, 0.4f, true, 0.6f, 400f, 600f, 60f, 1, 0f, 0f, false, false, false, -1f, true);
		landMineExplosionEffectType = new ExplosionEffectType(grenadeParticleEffectType, explosiveDamageType, new Vector2(0f, 0f), 2.7f, 0.4f, true, 0.6f, 400f, 400f, 40f, 1, 0f, 0f, false, false, false, -1f, true);
		spitExplosionEffectType = new ExplosionEffectType(spitCloudParticleEffectType, spitDamageType, new Vector2(0f, 0f), 0.3f, 1f, false, 1f, 0f, 0f, 5f, 2, 0f, 0.3f, false, true, true, -1f, false, true);
	}

	private static void InitMuzzleEffectTypes()
	{
		zeppelinGrenadeMuzzleEffect = new MuzzleEffect("Prefabs/Particles/MuzzleFlashes/ZeppelinGrenadeMuzzle", 0.5f, 1);
		magnumMuzzleEffect = new MuzzleEffect("Prefabs/Particles/MuzzleFlashes/MagnumMuzzle", 0.5f, 1);
		pistolMuzzleEffect = new MuzzleEffect("Prefabs/Particles/MuzzleFlashes/Pistol/PistolMuzzle", 0.05f, 4);
		rifleMuzzleEffect = new MuzzleEffect("Prefabs/Particles/MuzzleFlashes/Rifle/RifleMuzzle", 0.03f, 5);
		shotgunMuzzleEffect = new MuzzleEffect("Prefabs/Particles/MuzzleFlashes/ShotgunMuzzle", 0.5f, 1);
		teslaMuzzleEffect = new MuzzleEffect("Prefabs/Particles/MuzzleFlashes/TeslaElectricBall", 1f, 1, true, true, false);
	}

	private static void InitProjectileTypes()
	{
		teslaEnergyForceType = new EnergyForceType("Prefabs/Particles/TeslaElectricBeam");
		Vector2 travelVelocityLimits = new Vector2(5f, 5f);
		int priority = GetPriority(ESoundPriorityType.FLYING_IMPACTS);
		SoundType impactSoundType = new SoundType("guns/hitBaseballbat", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		butcherAxeProjectileType = new ProjectileType("Prefabs/Projectiles/ButcherAxe", 10f, bulletDamageType, default(Vector2), travelVelocityLimits, 0f, 0f, -1f, true, false, 600f, null, null, -1f, null, null, false, impactSoundType, true, 0, 0f, false, false, 10f);
		travelVelocityLimits = new Vector2(8f, 8f);
		priority = GetPriority(ESoundPriorityType.FLYING_IMPACTS);
		impactSoundType = new SoundType("effects/SpitRat", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		spitProjectileType = new ProjectileType("Prefabs/Projectiles/Spit", 8f, spitDamageType, default(Vector2), travelVelocityLimits, 0f, 0f, -1f, true, false, 0f, spitExplosionEffectType, null, -1f, null, null, false, impactSoundType, true, 0, 0f, false, false, 10f);
		travelVelocityLimits = new Vector2(11f, 12f);
		priority = GetPriority(ESoundPriorityType.FLYING_IMPACTS);
		impactSoundType = new SoundType("effects/SpitRat", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		spitBossProjectileType = new ProjectileType("Prefabs/Projectiles/BossSpit", 10f, spitDamageType, default(Vector2), travelVelocityLimits, 0f, 0f, -1f, true, false, 0f, spitExplosionEffectType, null, -1f, null, null, false, impactSoundType, true, 0, 0f, false, false, 20f);
		travelVelocityLimits = new Vector2(9f, 10f);
		priority = GetPriority(ESoundPriorityType.FLYING_IMPACTS);
		impactSoundType = new SoundType("effects/SpitRat", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		spit2BossProjectileType = new ProjectileType("Prefabs/Projectiles/BossSpit", 10f, spitDamageType, default(Vector2), travelVelocityLimits, 0f, 0f, -1f, true, false, 0f, spitExplosionEffectType, null, -1f, null, null, false, impactSoundType, true, 0, 0f, false, false, 20f);
		travelVelocityLimits = new Vector2(15f, 16f);
		priority = GetPriority(ESoundPriorityType.FLYING_IMPACTS);
		impactSoundType = new SoundType("effects/SpitRat", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		vomitBossProjectileType = new ProjectileType("Prefabs/Projectiles/BossSpit", 10f, spitDamageType, default(Vector2), travelVelocityLimits, 0f, 0f, -1f, true, false, 0f, spitExplosionEffectType, null, -1f, null, null, false, impactSoundType, true, 0, 0f, false, false, 20f);
		travelVelocityLimits = new Vector2(5f, 5f);
		priority = GetPriority(ESoundPriorityType.MELEE_IMPACTS);
		impactSoundType = new SoundType("guns/hitBaseballbat", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		hammerProjectileType = new ProjectileType("Prefabs/Projectiles/Hammer", 10f, bulletDamageType, default(Vector2), travelVelocityLimits, 0f, 0f, -1f, true, false, 600f, null, null, -1f, null, null, false, impactSoundType, true, 0, 0f, false, false, 10f);
		impactSoundType = kickingInDoorSoundType;
		ExplodingPartsType explodingPartsType = new ExplodingPartsType("Prefabs/Props/CratePieces/CratePiece", false, 15, new Vector2(0f, 4f), new Vector2(-5f, 5f), new Vector2(-2f, 5f), new Vector2(-10f, 10f), new Vector2(-20f, 20f), ExplodingPartsType.PartsSpawnPattern.CIRCLE);
		barrelProjectileType = new ProjectileType("Prefabs/Projectiles/RollingBarrel", 10f, bulletDamageType, new Vector2(0f, 0f), new Vector2(4f, 4f), 0f, 0f, -1f, true, false, 800f, null, null, -1f, null, null, false, impactSoundType, true, 0, 0f, false, false, 30f, true, explodingPartsType, true, 1f);
		grenadeProjectileType = new ThrowableProjectileType("Prefabs/Projectiles/Grenade", new Vector2(7f, 7f), 4f, 0.6f, 600f, grenadeExplosionEffectType, underWaterGrenadeExplosionEffectType, 1.1f);
		versusGrenadeProjectileType = new ThrowableProjectileType("Prefabs/Projectiles/Grenade", new Vector2(4f, 4f), 13f, 0.8f, 600f, grenadeExplosionEffectType, underWaterGrenadeExplosionEffectType, 0.9f);
		gangsterGrenadeProjectileType = new ThrowableProjectileType("Prefabs/Projectiles/Grenade", new Vector2(8f, 8f), 6f, 0.5f, 600f, gangsterGrenadeExplosionEffectType, underWaterGrenadeExplosionEffectType, 1.5f);
		zeppelingGrenadeProjectileType = new ThrowableProjectileType("Prefabs/Projectiles/Grenade", new Vector2(10f, 11f), 0f, 0f, 300f, zeppelinGrenadeExplosionEffectType, underWaterGrenadeExplosionEffectType, 2.5f);
		molotovProjectileType = new ThrowableProjectileType("Prefabs/Projectiles/MolotovBottle", new Vector2(7f, 7f), 3f, 0f, 600f, molotovExplosionEffectType, null, -1f);
		versusMolotovProjectileType = new ThrowableProjectileType("Prefabs/Projectiles/MolotovBottle", new Vector2(4f, 4f), 13f, 0f, 600f, molotovExplosionEffectType, null, -1f);
		gasGrenadeProjectileType = new ThrowableProjectileType("Prefabs/Projectiles/GasGrenade", new Vector2(7f, 7f), 4f, 0.6f, 600f, gasGrenadeExplosionEffectType, null, 1.5f);
		gangsterGasGrenadeProjectileType = new ThrowableProjectileType("Prefabs/Projectiles/GasGrenade", new Vector2(8f, 8f), 6f, 0.5f, 600f, gasGrenadeExplosionEffectType, null, 2f);
		floaterProjectileType = new ThrowableProjectileType("Prefabs/Projectiles/FloaterProjectile", new Vector2(7f, 7f), 0f, 0f, 600f, floaterExplosionEffectType, null, 3f);
		scientistProjectileType = new ThrowableProjectileType("Prefabs/Projectiles/FloaterProjectile", new Vector2(7f, 7f), 0f, 0f, 600f, floaterExplosionEffectType, null, 3f);
		travelVelocityLimits = new Vector2(5f, 5f);
		revolver38ProjectileType = new ProjectileType("Prefabs/Projectiles/TommyGunBullet", 8f, bulletDamageType, default(Vector2), travelVelocityLimits, 0f, 0f, -1f, true, false, 0f, null, null, -1f, bulletImpactParticleEffectType, null, false, null, true, 0, 0f, false, true);
		travelVelocityLimits = new Vector2(11f, 11f);
		friendlyFrankieRevolver38ProjectileType = new ProjectileType("Prefabs/Projectiles/TommyGunBullet", 4f, bulletDamageType, default(Vector2), travelVelocityLimits, 0f, 0f, -1f, true, false, 0f, null, null, -1f, bulletImpactParticleEffectType, null, false, null, true, 0, 0f, false, true);
		travelVelocityLimits = new Vector2(12f, 12f);
		pistolProjectileType = new ProjectileType("Prefabs/Projectiles/TommyGunBullet", 5f, bulletDamageType, default(Vector2), travelVelocityLimits, 0f, 0f, -1f, true, false, 0f, null, null, -1f, bulletImpactParticleEffectType, null, false, null, true, 0, 0f, false, true);
		travelVelocityLimits = new Vector2(5f, 5f);
		gangsterPistolProjectileType = new ProjectileType("Prefabs/Projectiles/TommyGunBullet", 10f, bulletDamageType, default(Vector2), travelVelocityLimits, 0f, 0f, -1f, true, false, 0f, null, null, -1f, bulletImpactParticleEffectType, null, false, null, true, 0, 0f, false, true);
		travelVelocityLimits = new Vector2(20f, 20f);
		magnumProjectileType = new ProjectileType("Prefabs/Projectiles/MagnumBullet", 20f, bulletDamageType, default(Vector2), travelVelocityLimits, 0f, 0f, -1f, true, false, 0f, null, null, -1f, bulletImpactParticleEffectType, null, false, null, true, 1, 20f, false, true);
		travelVelocityLimits = new Vector2(6f, 6f);
		gangsterMagnumProjectileType = new ProjectileType("Prefabs/Projectiles/MagnumBullet", 20f, bulletDamageType, default(Vector2), travelVelocityLimits, 0f, 0f, -1f, true, false, 0f, null, null, -1f, bulletImpactParticleEffectType, null, false, null, true, 1, 20f, false, true);
		ParticleEffectType defaultImpactParticleEffectType = bulletImpactParticleEffectType;
		luparaProjectileType = new ProjectileType("Prefabs/Projectiles/ShotGunBullet", 5f, bulletDamageType, new Vector2(7f, 0f), new Vector2(19f, 21f), 0f, 0f, -1f, true, false, 0f, null, null, -1f, defaultImpactParticleEffectType, null, false, null, true, 2, 0.5f, false, true, 0.15f);
		defaultImpactParticleEffectType = bulletImpactParticleEffectType;
		gangsterLuparaProjectileType = new ProjectileType("Prefabs/Projectiles/ShotGunBullet", 4f, bulletDamageType, new Vector2(7f, 0f), new Vector2(19f, 21f), 0f, 0f, -1f, true, false, 0f, null, null, -1f, defaultImpactParticleEffectType, null, false, null, true, 3, 3f, false, true, 0.15f);
		defaultImpactParticleEffectType = bulletImpactParticleEffectType;
		shotgunProjectileType = new ProjectileType("Prefabs/Projectiles/ShotGunBullet", 3f, bulletDamageType, new Vector2(7f, 0f), new Vector2(19f, 21f), 0f, 0f, -1f, true, false, 0f, null, null, -1f, defaultImpactParticleEffectType, null, false, null, true, 3, 1.5f, false, true, 0.2f);
		defaultImpactParticleEffectType = bulletImpactParticleEffectType;
		gangsterShotgunProjectileType = new ProjectileType("Prefabs/Projectiles/ShotGunBullet", 9f, bulletDamageType, new Vector2(7f, 0f), new Vector2(19f, 21f), 0f, 0f, -1f, true, false, 0f, null, null, -1f, defaultImpactParticleEffectType, null, false, null, true, 2, 0.5f, false, true, 0.18f);
		defaultImpactParticleEffectType = bulletImpactParticleEffectType;
		thompsonProjectileType = new ProjectileType("Prefabs/Projectiles/TommyGunBullet", 4f, bulletDamageType, Vector2.zero, new Vector2(8f, 8f), 0f, 0f, -1f, true, false, 0f, null, null, -1f, defaultImpactParticleEffectType, null, false, null, true, 0, 0f, false, true);
		defaultImpactParticleEffectType = bulletImpactParticleEffectType;
		tommyGunProjectileType = new ProjectileType("Prefabs/Projectiles/TommyGunBullet", 3f, bulletDamageType, Vector2.zero, new Vector2(13f, 13f), 0f, 0f, -1f, true, false, 0f, null, null, -1f, defaultImpactParticleEffectType, null, false, null, true, 0, 0f, false, true);
		defaultImpactParticleEffectType = bulletImpactParticleEffectType;
		gangsterTommyGunProjectileType = new ProjectileType("Prefabs/Projectiles/TommyGunBullet", 7f, bulletDamageType, Vector2.zero, new Vector2(8f, 8f), 0f, 0f, -1f, true, false, 0f, null, null, -1f, defaultImpactParticleEffectType, null, false, null, true, 0, 0f, false, true);
		defaultImpactParticleEffectType = bulletImpactParticleEffectType;
		gangsterBossTommyGunProjectileType = new ProjectileType("Prefabs/Projectiles/TommyGunBullet", 7f, bulletDamageType, Vector2.zero, new Vector2(10f, 10f), 0f, 0f, -1f, true, false, 0f, null, null, -1f, defaultImpactParticleEffectType, null, false, null, true, 0, 0f, false, true);
		defaultImpactParticleEffectType = bulletImpactParticleEffectType;
		maximGunProjectileType = new ProjectileType("Prefabs/Projectiles/MaximGunBullet", 5f, bulletDamageType, Vector2.zero, new Vector2(13f, 13f), 0f, 0f, -1f, true, false, 0f, null, null, -1f, defaultImpactParticleEffectType, null, false, null, true, 0, 0f, false, true);
		defaultImpactParticleEffectType = bulletImpactParticleEffectType;
		gangsterMaximGunProjectileType = new ProjectileType("Prefabs/Projectiles/MaximGunBullet", 8f, bulletDamageType, Vector2.zero, new Vector2(10f, 10f), 0f, 0f, -1f, true, false, 0f, null, null, -1f, defaultImpactParticleEffectType, null, false, null, true, 0, 0f, false, true);
		defaultImpactParticleEffectType = bulletImpactParticleEffectType;
		zeppelinMaximGunProjectileType = new ProjectileType("Prefabs/Projectiles/MaximGunBullet", 10f, bulletDamageType, Vector2.zero, new Vector2(13f, 13f), 0f, 0f, -1f, true, false, 0f, null, null, -1f, defaultImpactParticleEffectType);
		TextureAnimationType textureAnimationType = new TextureAnimationType("Textures/MuzzleFlash/Flamethrower/Comp 1_000", 0, 16, 30f, false);
		flamethrowerProjectileType = new ControlledProjectileType("Prefabs/Particles/flamethrowerFireCutable", 7f, fireDamageType, default(Vector2), default(Vector2), 0.2f, 0f, null, false, false, 0.5f, textureAnimationType);
		textureAnimationType = new TextureAnimationType("Textures/MuzzleFlash/Flamethrower/Comp 1_000", 0, 16, 30f, false);
		gangsterFlamethrowerProjectileType = new ControlledProjectileType("Prefabs/Particles/flamethrowerFireCutable", 10f, fireDamageType, default(Vector2), default(Vector2), 0.2f, 0f, null, false, false, 0.5f, textureAnimationType);
		textureAnimationType = new TextureAnimationType("Textures/MuzzleFlash/Flamethrower/Comp 1_000", 0, 16, 30f, false);
		zeppelinFlamethrowerProjectileType = new ControlledProjectileType("Prefabs/Particles/zeppelinFlamethrowerFireCutable", 10f, fireDamageType, default(Vector2), default(Vector2), 0.2f, 0f, null, false, false, 0.5f, textureAnimationType);
		ExplosionEffectType explosionEffectType = bazookaExplosionEffectType;
		string[] particleSystemChildren = new string[1] { "SmokeTrail" };
		bazookaProjectileType = new ProjectileType("Prefabs/Projectiles/BazookaMissile", 0f, explosiveDamageType, new Vector2(15f, 2f), new Vector2(18f, 18f), 0f, 0f, -1f, true, false, 0f, explosionEffectType, null, 0.17f, null, particleSystemChildren, false, null, true, 0, 0f, true, false, -1f, true, null, false, 0.5f);
		explosionEffectType = gangsterBazookaExplosionEffectType;
		particleSystemChildren = new string[1] { "SmokeTrail" };
		gangsterBazookaProjectileType = new ProjectileType("Prefabs/Projectiles/BazookaMissile", 0f, explosiveDamageType, new Vector2(7.5f, 2f), new Vector2(8f, 8f), 0f, 0f, -1f, true, false, 0f, explosionEffectType, null, 0.311f, null, particleSystemChildren, false, null, true, 0, 0f, true, false, -1f, true, null, false, 0.5f);
		burpGasProjectileType = new ControlledProjectileType("Prefabs/Particles/GasBurp", 6f, burpGasDamageType, Vector2.zero, new Vector2(0f, 0f), 999f, 0f, null, false, false, 4.5f, null, default(Vector2), default(Vector2), 0f, false, true, true, 0.5f);
		neckGasProjectileType = new ControlledProjectileType("Prefabs/Particles/NeckGas", 6f, burpGasDamageType, Vector2.zero, Vector2.zero, 999f, 0f, null, false, false, 10f, null, default(Vector2), default(Vector2), 0f, false, false, false, 0.5f);
	}

	private static void InitWeaponCategories()
	{
		bigGunsWeaponCategory = new WeaponCategory("Big Guns", 1);
		smallGunsWeaponCategory = new WeaponCategory("Small Guns", 2);
		luparaWeaponCategory = new WeaponCategory("Lupara", 3);
		shotgunsWeaponCategory = new WeaponCategory("Shotgun", 4);
		bazookaWeaponCategory = new WeaponCategory("Bazooka", 5);
	}

	private static void InitAmmoTypes()
	{
		magnumAmmo = new AmmoType("Magnum ammo", 30, ammoPickupSoundType, new SpawnedFlyingUIElementType("Prefabs/Particles/Pickups/AmmoTommygunPickupEffect", 3));
		luparaAmmo = new AmmoType("Lupara ammo", 26, ammoPickupSoundType, new SpawnedFlyingUIElementType("Prefabs/Particles/Pickups/AmmoLuparaPickupEffect", 2));
		shotgunAmmo = new AmmoType("Shotgun ammo", 40, ammoPickupSoundType, new SpawnedFlyingUIElementType("Prefabs/Particles/Pickups/AmmoShotgunPickupEffect", 2));
		tommygunAmmo = new AmmoType("Tommygun ammo", 250, ammoPickupSoundType, new SpawnedFlyingUIElementType("Prefabs/Particles/Pickups/AmmoTommygunPickupEffect", 10));
		maximGunAmmo = new AmmoType("Maximgun ammo", 240, ammoPickupSoundType, new SpawnedFlyingUIElementType("Prefabs/Particles/Pickups/AmmoMaximgunPickupEffect", 10));
		teslaAmmo = new AmmoType("Tesla coil gun ammo", 80, ammoPickupSoundType, new OriginalObjectFlyingUIElementType(15f, 0.4f));
		flamethrowerAmmo = new AmmoType("Flamethrower ammo", 100, ammoPickupSoundType, new OriginalObjectFlyingUIElementType(20f, 0.6f));
		grenadeAmmo = new AmmoType("Grenade", 9, ammoPickupSoundType, new SpawnedFlyingUIElementType("Prefabs/Particles/Pickups/GrenadePickupEffect", 1));
		int priority = GetPriority(ESoundPriorityType.PICKUP);
		molotovAmmo = new AmmoType("Molotov", 9, new SoundType("props/MolotovPickup", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), new SpawnedFlyingUIElementType("Prefabs/Particles/Pickups/MolotovPickupEffect", 2));
		gasGrenadeAmmo = new AmmoType("Gas Grenade", 9, ammoPickupSoundType, new SpawnedFlyingUIElementType("Prefabs/Particles/Pickups/MolotovPickupEffect", 1));
		bazookaAmmo = new AmmoType("Bazooka ammo", 9, ammoPickupSoundType, new SpawnedFlyingUIElementType("Prefabs/Particles/Pickups/AmmoBazookaPickupEffect", 1));
	}

	public static WeaponType WeaponTypeId2Object(WeaponTypeId id)
	{
		switch (id)
		{
		case WeaponTypeId.NONE:
			return null;
		case WeaponTypeId.PISTOL:
			return pistolWeaponType;
		case WeaponTypeId.MAGNUM:
			return magnumWeaponType;
		case WeaponTypeId.SHOTGUN:
			return shotgunWeaponType;
		case WeaponTypeId.LUPARA:
			return luparaWeaponType;
		case WeaponTypeId.TOMMYGUN:
			return tommyGunWeaponType;
		case WeaponTypeId.MAXIMGUN:
			return maximGunWeaponType;
		case WeaponTypeId.TESLA:
			return teslaCoilWeaponType;
		case WeaponTypeId.FLAME_THROWER:
			return flameThrowerWeaponType;
		case WeaponTypeId.REVOLVER:
			return revolver38WeaponType;
		case WeaponTypeId.GRENADE:
			return grenadeWeaponType;
		case WeaponTypeId.MOLOTOV:
			return molotovWeaponType;
		case WeaponTypeId.GAS_GRENADE:
			return gasGrenadeWeaponType;
		case WeaponTypeId.BARREL_CONTAINER:
			return barrelContainerWeaponType;
		case WeaponTypeId.ZEPPELIN_MAXIMGUN:
			return zeppelinMaximGunWeaponType;
		case WeaponTypeId.ZEPPELIN_GRENADE:
			return zeppelinGrenadeWeaponType;
		case WeaponTypeId.BAZOOKA:
			return bazookaWeaponType;
		case WeaponTypeId.ZEPPELIN_FLAME_THROWER:
			return zeppelinFlameThrowerWeaponType;
		default:
			Debug.LogError("Could not find WeaponType with ID " + id);
			return null;
		}
	}

	private static void InitWeaponPickupTypes()
	{
		luparaWeaponPickupType = new WeaponPickupType("Prefabs/Pickups/Weapons/LayingLuparaWeaponPickup", "Prefabs/Pickups/Weapons/StandingLuparaWeaponPickup");
		tommyGunWeaponPickupType = new WeaponPickupType("Prefabs/Pickups/Weapons/LayingTommygunWeaponPickup", "Prefabs/Pickups/Weapons/StandingTommygunWeaponPickup");
		magnumWeaponPickupType = new WeaponPickupType("Prefabs/Pickups/Weapons/LayingMagnumWeaponPickup", "Prefabs/Pickups/Weapons/StandingMagnumWeaponPickup");
		shotgunWeaponPickupType = new WeaponPickupType("Prefabs/Pickups/Weapons/LayingShotgunWeaponPickup", "Prefabs/Pickups/Weapons/StandingShotgunWeaponPickup");
		flameThrowerWeaponPickupType = new WeaponPickupType("Prefabs/Pickups/Weapons/LayingFlamethrowerWeaponPickup", "Prefabs/Pickups/Weapons/StandingFlamethrowerWeaponPickup");
		bazookaWeaponPickupType = new WeaponPickupType("Prefabs/Pickups/Weapons/LayingBazookaWeaponPickup", "Prefabs/Pickups/Weapons/StandingBazookaWeaponPickup");
		maximGunWeaponPickupType = new WeaponPickupType("Prefabs/Pickups/Weapons/LayingMaximgunWeaponPickup", "Prefabs/Pickups/Weapons/StandingMaximgunWeaponPickup");
		teslaCoilWeaponPickupType = new WeaponPickupType("Prefabs/Pickups/Weapons/LayingTeslacoilgunWeaponPickup", "Prefabs/Pickups/Weapons/StandingTeslacoilgunWeaponPickup");
	}

	private static void InitWeaponTypes()
	{
		WeaponAIInformation aiInformation = new WeaponAIInformation(0f, -1f, 0f, -1f, -1f);
		nullTorsoAttack = new StabWeaponType("No attack", null, "TorsoChest", "hands", 0f, nullDamageType, 0f, 0f, true, null, null, true, true, false, false, Vector2.zero, aiInformation);
		aiInformation = new WeaponAIInformation(0f, -1f, 0f, -1f, -1f);
		nullOffsetAttack = new StabWeaponType("No attack", null, "Offset", "hands", 0f, nullDamageType, 0f, 0f, true, null, null, true, true, false, false, Vector2.zero, aiInformation);
		zombieAttackInformation = new WeaponAIInformation(0f, 1.2f, 0.5f, 2f, 0.2f);
		SoundType attackSound = new SoundType("characters/zombies/ZombieAttack", 1, 5, true, false, 0.5f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.MELEE_ATTACKS));
		aiInformation = zombieAttackInformation;
		zombieAttack = new StabWeaponType("Hands", null, "TorsoChest", "hands", 5f, meleeDamageType, 0.2f, 0.2f, true, null, attackSound, true, true, false, false, Vector2.zero, aiInformation);
		ratAttackInformation = new WeaponAIInformation(0f, 1.6f, 0f, 2f, 0.2f);
		attackSound = ratGrowlSoundType;
		aiInformation = ratAttackInformation;
		ratAttack = new StabWeaponType("Hands", null, "TorsoChest", "hands", 5f, meleeDamageType, 0.2f, 0.2f, true, null, attackSound, true, true, false, false, Vector2.zero, aiInformation);
		smallRatAttackInformation = new WeaponAIInformation(0f, 1.2f, 0f, 1.5f, 0.2f);
		attackSound = ratGrowlSoundType;
		aiInformation = smallRatAttackInformation;
		smallRatAttack = new StabWeaponType("Hands", null, "TorsoChest", "hands", 5f, meleeDamageType, 0.2f, 0.2f, true, null, attackSound, true, true, false, false, Vector2.zero, aiInformation);
		int priority = GetPriority(ESoundPriorityType.MELEE_ATTACKS);
		attackSound = new SoundType("characters/zombies/RatBossAttack", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		aiInformation = new WeaponAIInformation(0f, 4f, 1f, 3f, 0.2f);
		ratBossAttack = new StabWeaponType("Hands", null, "TorsoChest", "hands", 10f, meleeDamageType, 0.4f, 0.4f, true, null, attackSound, true, true, false, false, new Vector2(-11f, 0f), aiInformation);
		UnitJumpType jumpType = new UnitJumpType(7f, null, null);
		Vector2 kickBackVelocity = new Vector2(4f, 0f);
		ratJumpAttack = new StabWeaponType("Hands", null, "TorsoChest", "hands", 5f, meleeDamageType, 0.2f, 0.2f, true, jumpType, ratGrowlSoundType, true, true, true, false, kickBackVelocity, new WeaponAIInformation(1.5f, 4f, -1f, 2.5f, 0.3f, true, 4f));
		jumpType = new UnitJumpType(15.5f, null, null);
		kickBackVelocity = new Vector2(6f, 0f);
		DamageType damageType = meleeDamageType;
		UnitJumpType jumpType2 = jumpType;
		priority = GetPriority(ESoundPriorityType.MELEE_ATTACKS);
		ratBossJumpAttack = new StabWeaponType("Hands", null, "ZombieRatFull", "hands", 8f, damageType, 0.4f, 0.4f, true, jumpType2, new SoundType("characters/zombies/RatBossLeapAttack", 1, 1, true, false, 1f, default(Vector2), 2.25f, false, priority), true, true, true, false, kickBackVelocity, new WeaponAIInformation(1.5f, 4f, -1f, 2.5f, 0.3f, true, 4f));
		aiInformation = new WeaponAIInformation(3.25f, 7f, 0f, 2.3f, 0.2f);
		ratSpitWeaponType = new ProjectileWeaponType("Rat Spit", new ProjectileLaunchType(spitProjectileType, singleProjectileLaunch, true), null, "Head", null, null, null, WeaponTypeId.NONE, false, null, -1, false, new SoundType("guns/Woosh0", 1, 2, true, false, 0.5f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.FLYING_ATTACKS)), null, null, null, null, aiInformation);
		aiInformation = new WeaponAIInformation(3.25f, 7f, 0f, 2.3f, 0.2f);
		ProjectileLaunchType projectileLaunchType = new ProjectileLaunchType(spitBossProjectileType, new ProjectileLaunchType.SingleLaunchPattern[3]
		{
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(-25f, -22f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(-2f, 2f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(22f, 25f))
		}, true);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		ratBossSpitWeaponType = new ProjectileWeaponType("Rat Spit", projectileLaunchType, null, "ZombieRatFull", null, null, null, WeaponTypeId.NONE, false, null, -1, true, new SoundType("characters/zombies/RatBossSpitAttack", 1, 1, true, false, 0.7f, default(Vector2), 11f, false, priority), null, null, null, null, aiInformation, null, null, null, false, false, true);
		aiInformation = new WeaponAIInformation(3.25f, 7f, 0f, 2.3f, 0.2f);
		ProjectileLaunchType projectileLaunchType2 = new ProjectileLaunchType(spit2BossProjectileType, new ProjectileLaunchType.SingleLaunchPattern[3]
		{
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(-31f, -28f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(-2f, 2f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(28f, 31f))
		}, true);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		ratBossSpit2WeaponType = new ProjectileWeaponType("Rat Spit", projectileLaunchType2, null, "ZombieRatFull", null, null, null, WeaponTypeId.NONE, false, null, -1, true, new SoundType("characters/zombies/RatBossSpitAttack", 1, 1, true, false, 0.7f, default(Vector2), 11f, false, priority), null, null, null, null, aiInformation, null, null, null, false, false, true);
		aiInformation = new WeaponAIInformation(3.25f, 7f, 0f, 2.3f, 0.2f);
		ProjectileLaunchType projectileLaunchType3 = new ProjectileLaunchType(vomitBossProjectileType, singleProjectileLaunch, true);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		ratBossVomitWeaponType = new ProjectileWeaponType("Rat Spit", projectileLaunchType3, null, "ZombieRatFull", null, null, null, WeaponTypeId.NONE, false, null, -1, true, new SoundType("characters/zombies/RatBossVomitLong", 1, 1, true, false, 1f, default(Vector2), 11f, false, priority), null, null, null, null, aiInformation, null, null, null, false, false, true);
		zombieRunnerAttackInformation = new WeaponAIInformation(0f, 1.2f, 0.3f, 1.5f, 0.2f);
		attackSound = zombieMeleeAttackSoundType;
		aiInformation = zombieRunnerAttackInformation;
		zombieRunnerAttack = new StabWeaponType("Hands", null, "TorsoChest", "hands", 5f, meleeDamageType, 0.25f, 0.25f, true, null, attackSound, true, true, false, false, Vector2.zero, aiInformation);
		zombieChargerAttackInformation = new WeaponAIInformation(0f, 8f, 0f, 2f, 1f);
		priority = GetPriority(ESoundPriorityType.MELEE_ATTACKS);
		attackSound = new SoundType("characters/zombies/ZombieChargerGrowl", 1, 1, true, true, 0.5f, default(Vector2), 2.25f, false, priority);
		aiInformation = zombieChargerAttackInformation;
		zombieChargingAttack = new StabWeaponType("Hands", null, "Goon1Full", "hands", 15f, chargeAndBatDamageType, 0.25f, 0.25f, true, null, attackSound, false, true, true, false, new Vector2(5f, 9f), aiInformation);
		aiInformation = new WeaponAIInformation(0f, 7f, 0.5f, 1.5f, 0.2f);
		MuzzleEffect muzzleEffect = pistolMuzzleEffect;
		ProjectileLaunchType projectileLaunchType4 = new ProjectileLaunchType(revolver38ProjectileType, singleProjectileLaunch, true);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		zombieCopGunAttack = new ProjectileWeaponType("Zombie Cop Gun", projectileLaunchType4, null, "HandGun", null, null, null, WeaponTypeId.NONE, false, null, -1, false, new SoundType("guns/38special", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, null, null, null, aiInformation, muzzleEffect);
		aiInformation = new WeaponAIInformation(0f, 7f, -1f, 1.5f, 0.2f);
		muzzleEffect = rifleMuzzleEffect;
		ProjectileLaunchType projectileLaunchType5 = new ProjectileLaunchType(thompsonProjectileType, singleProjectileLaunch, true);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		zombieSoldierGunAttack = new ProjectileWeaponType("Zombie Soldier Gun", projectileLaunchType5, null, "Thompson", null, null, null, WeaponTypeId.NONE, false, null, -1, false, new SoundType("guns/tommygun", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, null, null, null, aiInformation, muzzleEffect);
		aiInformation = new WeaponAIInformation(0f, 6f, -2f, 4f, 0.2f);
		zombieBurpingAttack = new ProjectileWeaponType("Burp Gas", new ProjectileLaunchType(burpGasProjectileType, singleProjectileLaunch, false), null, "Head", null, null, null, WeaponTypeId.NONE, true, null, -1, false, new SoundType(priority: GetPriority(ESoundPriorityType.FLYING_ATTACKS), baseSoundPath: "Characters/Zombies/ZombieBurp", firstVariationNumber: 1, lastVariationNumber: 2, oneShotSound: true, interruptable: false, volumeFactor: 0.35f, pitchLimits: new Vector2(0.95f, 1.05f)), null, null, null, null, aiInformation);
		aiInformation = new WeaponAIInformation(float.PositiveInfinity, float.NegativeInfinity, float.PositiveInfinity, float.NegativeInfinity, 0.2f);
		zombieGasNeckAttack = new ProjectileWeaponType("Neck Gas", new ProjectileLaunchType(neckGasProjectileType, singleProjectileLaunch, false), null, "BulletSpawn", null, null, null, WeaponTypeId.NONE, true, null, -1, false, null, null, null, null, null, aiInformation, null, null, null, false, false, true);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		attackSound = new SoundType("guns/Whip", 1, 1, true, true, 0.5f, default(Vector2), 2.25f, false, priority);
		aiInformation = new WeaponAIInformation(0f, 3f, -0.1f, 2.1f, 0.2f);
		zombieWhipAttack = new StabWeaponType("Hand", null, "TorsoChest", null, 10f, meleeDamageType, -1f, 0.25f, true, null, attackSound, true, false, false, false, Vector2.zero, aiInformation);
		aiInformation = zombieAttackInformation;
		debugAttack = new StabWeaponType("Debug", null, "Offset", "hands", 10f, meleeDamageType, 0.1f, 0.1f, true, null, null, false, false, false, false, Vector2.zero, aiInformation);
		zombieBiteAttackInformation = new WeaponAIInformation(0f, 0.75f, 0.2f, 1.3f, 0.2f);
		attackSound = zombieMeleeAttackSoundType;
		aiInformation = zombieBiteAttackInformation;
		zombieBite = new StabWeaponType("Bite", null, "Head_0", "bite", 15f, meleeDamageType, 0.75f, 0.1f, true, null, attackSound, true, true, false, false, Vector2.zero, aiInformation);
		butcherAxeThrowInformation = new WeaponAIInformation(0f, 5f, -2f, 2f, 0.2f);
		butcherAxeSmashInformation = new WeaponAIInformation(0f, 1.25f, 0.3f, 2f, 0.2f);
		aiInformation = butcherAxeThrowInformation;
		butcherAxeThrowWeaponType = new ProjectileWeaponType("Butcher Axe Throw", new ProjectileLaunchType(butcherAxeProjectileType, singleProjectileLaunch, true), null, "BackHandWithAxe", null, null, "knife", WeaponTypeId.NONE, false, null, -1, false, new SoundType("guns/Woosh0", 1, 2, true, false, 0.5f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.FLYING_ATTACKS)), null, null, null, null, aiInformation, null, null, null, true);
		attackSound = new SoundType("guns/Woosh0", 1, 2, true, false, 0.5f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.MELEE_ATTACKS));
		aiInformation = butcherAxeSmashInformation;
		priority = GetPriority(ESoundPriorityType.MELEE_IMPACTS);
		SoundType impactAttackSound = new SoundType("guns/hitBaseballbat", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		butcherAxeSmashWeaponType = new StabWeaponType("Butcher Axe Smash", null, "BackHandWithAxe", "hands", 9f, meleeDamageType, 0.4f, 0.4f, false, null, attackSound, true, false, false, false, Vector2.zero, aiInformation, impactAttackSound);
		aiInformation = butcherAxeThrowInformation;
		hammerThrowWeaponType = new ProjectileWeaponType("Hammer Throw", new ProjectileLaunchType(hammerProjectileType, singleProjectileLaunch, true), null, "BackHandWithAxe", null, null, "knife", WeaponTypeId.NONE, false, null, -1, false, new SoundType("guns/Woosh0", 1, 2, true, false, 0.5f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.FLYING_ATTACKS)), null, null, null, null, aiInformation, null, null, null, true);
		aiInformation = butcherAxeThrowInformation;
		barrelThrowWeaponType = new ProjectileWeaponType("Barrel Throw", new ProjectileLaunchType(barrelProjectileType, singleProjectileLaunch, false), null, "BackHandWithAxe", null, null, "knife", WeaponTypeId.NONE, false, null, -1, false, new SoundType("guns/Woosh0", 1, 2, true, false, 0.5f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.FLYING_ATTACKS)), null, null, null, null, aiInformation, null, null, null, false, false, true);
		aiInformation = butcherAxeThrowInformation;
		barrelContainerWeaponType = new ProjectileWeaponType("Barrel Container", new ProjectileLaunchType(barrelProjectileType, singleProjectileLaunch, true), null, "BarrelContainer", null, null, null, WeaponTypeId.NONE, false, null, -1, false, new SoundType("guns/Woosh0", 1, 2, true, false, 0.5f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.FLYING_ATTACKS)), null, null, null, null, aiInformation, null, null, null, false, false, true, true);
		impactAttackSound = new SoundType("guns/Woosh0", 1, 2, true, false, 0.5f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.MELEE_ATTACKS));
		aiInformation = butcherAxeSmashInformation;
		priority = GetPriority(ESoundPriorityType.MELEE_IMPACTS);
		attackSound = new SoundType("guns/hitBaseballbat", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		hammerSmashWeaponType = new StabWeaponType("Hammer Smash", null, "BackHandWithAxe", "hands", 10f, meleeDamageType, 0.2f, 0.2f, false, null, impactAttackSound, true, false, false, false, Vector2.zero, aiInformation, attackSound);
		aiInformation = butcherAxeThrowInformation;
		zombieFloaterThrowWeaponType = new ProjectileWeaponType("Floater Throw", new ProjectileLaunchType(floaterProjectileType, singleProjectileLaunch, true), null, "HandBack", null, null, "knife", WeaponTypeId.NONE, false, null, -1, false, new SoundType("guns/Woosh0", 1, 2, true, false, 0.5f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.FLYING_ATTACKS)), null, null, null, null, aiInformation, null, null, null, false, true);
		aiInformation = butcherAxeThrowInformation;
		scientistThrowWeaponType = new ProjectileWeaponType("GasGrenade", new ProjectileLaunchType(scientistProjectileType, singleProjectileLaunch, true), null, "GasGrenade", "GasGrenade", null, "knife", WeaponTypeId.NONE, false, null, -1, false, new SoundType("guns/Woosh0", 1, 2, true, false, 0.5f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.FLYING_ATTACKS)), null, null, null, null, aiInformation, null, null, null, false, true, true);
		attackSound = goonMeleeAttackSoundType;
		aiInformation = new WeaponAIInformation(0f, 1.4f, 0.5f, 2.2f, 0.2f);
		goon1Attack = new StabWeaponType("Hands", null, "HandFront", null, 7f, chargeAndBatDamageType, 0.2f, 0.2f, true, null, attackSound, true, false, false, false, Vector2.zero, aiInformation);
		attackSound = goonMeleeAttackSoundType;
		aiInformation = new WeaponAIInformation(0f, 1.4f, 0.5f, 2.2f, 0.2f);
		goon2Attack = new StabWeaponType("Hands", null, "HandFront", null, 7f, chargeAndBatDamageType, 0.2f, 0.2f, true, null, attackSound, true, false, false, false, Vector2.zero, aiInformation);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		attackSound = new SoundType("explosions/grenadeThrow", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		normalGrenadeWeaponType = new ProjectileWeaponType("Grenade", new ProjectileLaunchType(grenadeProjectileType, throwableProjectileLaunch, false), null, null, "HandGrenade", null, "grenade", WeaponTypeId.GRENADE, false, grenadeAmmo, -1, false, attackSound, null, null, null, null, null, null, new SpawnedFlyingUIElementType("Prefabs/Particles/Pickups/GrenadePickupEffect", 1), null, false, false, false, false, true);
		grenadeWeaponType = normalGrenadeWeaponType;
		versusGrenadeWeaponType = normalGrenadeWeaponType.Clone("Grenade");
		versusGrenadeWeaponType.ProjectileLaunchType = new ProjectileLaunchType(versusGrenadeProjectileType, versusThrowableProjectileLaunch, false);
		versusGrenadeWeaponType.AIInformation = new ThrowableWeaponAIInformation(versusGrenadeWeaponType, 0.5f);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		attackSound = new SoundType("explosions/grenadeThrow", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		aiInformation = new WeaponAIInformation(3f, 12f, -2f, 2.5f, 0.2f);
		gangsterGrenadeWeaponType = new ProjectileWeaponType("Grenade", new ProjectileLaunchType(gangsterGrenadeProjectileType, gangsterThrowableProjectileLaunch, false), null, null, "HandGrenade", null, "grenade", WeaponTypeId.GRENADE, false, grenadeAmmo, -1, false, attackSound, null, null, null, null, aiInformation, null, null, null, false, false, false, false, true);
	}

	private static void InitWeaponTypes2()
	{
		int priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		SoundType attackSound = new SoundType("explosions/grenadeThrow", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		zeppelinGrenadeWeaponType = new ProjectileWeaponType("Grenade", new ProjectileLaunchType(zeppelingGrenadeProjectileType, singleProjectileLaunch, true), null, null, "HandGrenade", null, "grenade", WeaponTypeId.GRENADE, false, grenadeAmmo, -1, false, attackSound, null, null, null, null, null, zeppelinGrenadeMuzzleEffect, null, null, false, false, true, false, true);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		attackSound = new SoundType("guns/MolotovThrow", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		normalMolotovWeaponType = new ProjectileWeaponType("Molotov", new ProjectileLaunchType(molotovProjectileType, throwableProjectileLaunch, false), null, null, "Molotov", null, "molotov", WeaponTypeId.MOLOTOV, false, molotovAmmo, -1, false, attackSound, null, null, null, null, null, null, new SpawnedFlyingUIElementType("Prefabs/Particles/Pickups/MolotovPickupEffect", 1));
		molotovWeaponType = normalMolotovWeaponType;
		versusMolotovWeaponType = normalMolotovWeaponType.Clone("Molotov");
		versusMolotovWeaponType.ProjectileLaunchType = new ProjectileLaunchType(versusMolotovProjectileType, versusThrowableProjectileLaunch, false);
		versusMolotovWeaponType.AIInformation = new ThrowableWeaponAIInformation(versusMolotovWeaponType, 0.5f);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		attackSound = new SoundType("explosions/grenadeThrow", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		gasGrenadeWeaponType = new ProjectileWeaponType("GasGrenade", new ProjectileLaunchType(gasGrenadeProjectileType, throwableProjectileLaunch, false), null, null, "GasGrenade", null, "gasGrenade", WeaponTypeId.GAS_GRENADE, false, gasGrenadeAmmo, -1, false, attackSound, null, null, null, null, null, null, null, null, false, false, false, false, true);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		attackSound = new SoundType("explosions/grenadeThrow", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		WeaponAIInformation aiInformation = new WeaponAIInformation(3f, 12f, -2f, 2.5f, 0.2f);
		gangsterGasGrenadeWeaponType = new ProjectileWeaponType("GasGrenade", new ProjectileLaunchType(gangsterGasGrenadeProjectileType, gangsterThrowableProjectileLaunch, false), null, null, "GasGrenade", null, "gasGrenade", WeaponTypeId.GAS_GRENADE, false, gasGrenadeAmmo, -1, false, attackSound, null, null, null, null, aiInformation, null, null, null, false, false, false, false, true);
		priority = GetPriority(ESoundPriorityType.RELOAD);
		attackSound = new SoundType("guns/revolver_reloading", 1, 1, true, true, 0.5f, default(Vector2), 2.25f, false, priority);
		aiInformation = new WeaponAIInformation(0f, 10f, 0f, 3f, 0.2f);
		MuzzleEffect muzzleEffect = pistolMuzzleEffect;
		ProjectileLaunchType projectileLaunchType = new ProjectileLaunchType(revolver38ProjectileType, singleProjectileLaunch, true);
		WeaponCategory weaponCategory = smallGunsWeaponCategory;
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		revolver38WeaponType = new ProjectileWeaponType("Revolver", projectileLaunchType, weaponCategory, "Revolver", "Revolver", "AmmoBullet", "revolver", WeaponTypeId.NONE, false, null, 6, false, new SoundType("guns/38special", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, null, attackSound, null, aiInformation, muzzleEffect);
		priority = GetPriority(ESoundPriorityType.RELOAD);
		attackSound = new SoundType("guns/revolver_reloading", 1, 1, true, true, 0.5f, default(Vector2), 2.25f, false, priority);
		aiInformation = new WeaponAIInformation(0f, 10f, 0f, 3f, 0.2f);
		muzzleEffect = pistolMuzzleEffect;
		ProjectileLaunchType projectileLaunchType2 = new ProjectileLaunchType(friendlyFrankieRevolver38ProjectileType, singleProjectileLaunch, true);
		WeaponCategory weaponCategory2 = smallGunsWeaponCategory;
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		friendlyFrankieRevolver38WeaponType = new ProjectileWeaponType("Revolver", projectileLaunchType2, weaponCategory2, "Revolver", "Revolver", "AmmoBullet", "revolver", WeaponTypeId.NONE, false, null, 6, false, new SoundType("guns/38special", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, null, attackSound, null, aiInformation, muzzleEffect);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		attackSound = new SoundType("guns/9mm_shot", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		BulletCasingType bulletCasingType = pistolBulletCasingType;
		ProjectileLaunchType projectileLaunchType3 = new ProjectileLaunchType(pistolProjectileType, singleProjectileLaunch, true);
		WeaponCategory weaponCategory3 = smallGunsWeaponCategory;
		SoundType attackSound2 = attackSound;
		priority = GetPriority(ESoundPriorityType.RELOAD);
		pistolWeaponType = new ProjectileWeaponType("Pistol", projectileLaunchType3, weaponCategory3, "Pistol", "Pistol", "AmmoBullet", "pistol", WeaponTypeId.PISTOL, false, null, 12, false, attackSound2, null, null, new SoundType("guns/9mm_reloading", 1, 1, true, true, 0.5f, default(Vector2), 2.25f, false, priority), bulletCasingType, null, pistolMuzzleEffect);
		pistolWeaponType.AIInformation = new SingleProjectileWeaponAIInformation(pistolWeaponType, 0f, 30f, 0.982f, 0.897f, 0.2f, 0.1f, 10f);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		attackSound = new SoundType("guns/9mm_shot", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		bulletCasingType = pistolBulletCasingType;
		aiInformation = new WeaponAIInformation(0f, 10f, 0f, 3f, 0.2f);
		ProjectileLaunchType projectileLaunchType4 = new ProjectileLaunchType(gangsterPistolProjectileType, singleProjectileLaunch, true);
		WeaponCategory weaponCategory4 = smallGunsWeaponCategory;
		SoundType attackSound3 = attackSound;
		priority = GetPriority(ESoundPriorityType.RELOAD);
		gangsterPistolWeaponType = new ProjectileWeaponType("Pistol", projectileLaunchType4, weaponCategory4, "Pistol", "Pistol", "AmmoBullet", "pistol", WeaponTypeId.PISTOL, false, null, 12, false, attackSound3, null, null, new SoundType("guns/9mm_reloading", 1, 1, true, true, 0.5f, default(Vector2), 2.25f, false, priority), bulletCasingType, aiInformation, pistolMuzzleEffect);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		attackSound = new SoundType("guns/magnum_357", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		ProjectileLaunchType projectileLaunchType5 = new ProjectileLaunchType(magnumProjectileType, singleProjectileLaunch, true);
		WeaponCategory weaponCategory5 = smallGunsWeaponCategory;
		AmmoType usedAmmoType = magnumAmmo;
		SoundType attackSound4 = attackSound;
		priority = GetPriority(ESoundPriorityType.RELOAD);
		magnumWeaponType = new ProjectileWeaponType("Magnum", projectileLaunchType5, weaponCategory5, "Magnum357", "Magnum", "AmmoBullet", "magnum", WeaponTypeId.MAGNUM, false, usedAmmoType, 6, false, attackSound4, null, null, new SoundType("guns/revolver_reloading", 1, 1, true, true, 0.5f, default(Vector2), 2.25f, false, priority), null, null, magnumMuzzleEffect, new OriginalObjectFlyingUIElementType(30f, 0.45f), magnumWeaponPickupType);
		magnumWeaponType.AIInformation = new SingleProjectileWeaponAIInformation(magnumWeaponType, 0f, 30f, 1.019f, 0.85f, 0.2f, 0.16f, 15.5f);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		attackSound = new SoundType("guns/magnum_357", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		aiInformation = new WeaponAIInformation(0f, 10f, 0f, 3f, 0.2f);
		ProjectileLaunchType projectileLaunchType6 = new ProjectileLaunchType(gangsterMagnumProjectileType, singleProjectileLaunch, true);
		WeaponCategory weaponCategory6 = smallGunsWeaponCategory;
		AmmoType usedAmmoType2 = magnumAmmo;
		SoundType attackSound5 = attackSound;
		priority = GetPriority(ESoundPriorityType.RELOAD);
		gangsterMagnumWeaponType = new ProjectileWeaponType("Magnum", projectileLaunchType6, weaponCategory6, "Magnum357", "Magnum", "AmmoBullet", "magnum", WeaponTypeId.MAGNUM, false, usedAmmoType2, 6, false, attackSound5, null, null, new SoundType("guns/revolver_reloading", 1, 1, true, true, 0.5f, default(Vector2), 2.25f, false, priority), null, aiInformation, magnumMuzzleEffect);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		attackSound = new SoundType("guns/lupara_shot", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		ProjectileLaunchType projectileLaunchType7 = new ProjectileLaunchType(luparaProjectileType, new ProjectileLaunchType.SingleLaunchPattern[6]
		{
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(-4f, -2f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(2f, 4f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(-11f, -9f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(9f, 11f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(-17f, -15f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(15f, 17f))
		}, true);
		WeaponCategory weaponCategory7 = luparaWeaponCategory;
		AmmoType usedAmmoType3 = luparaAmmo;
		SoundType attackSound6 = attackSound;
		priority = GetPriority(ESoundPriorityType.RELOAD);
		luparaWeaponType = new ProjectileWeaponType("Lupara", projectileLaunchType7, weaponCategory7, "Lupara", "Lupara", "AmmoShellLupara", "lupara", WeaponTypeId.LUPARA, false, usedAmmoType3, 2, false, attackSound6, null, null, new SoundType("guns/lupara_reloading", 1, 1, true, true, 0.85f, default(Vector2), 2.25f, false, priority), null, null, shotgunMuzzleEffect, new OriginalObjectFlyingUIElementType(23f, 0.37f), luparaWeaponPickupType);
		luparaWeaponType.AIInformation = new ConeProjectileWeaponAIInformation(luparaWeaponType, 0f, 3.5f, 0.7371f, 0.6043f, 0.2f, 0.1f, 18f);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		attackSound = new SoundType("guns/lupara_shot", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		aiInformation = new WeaponAIInformation(0f, 3.5f, 0f, 2f, 0.2f);
		ProjectileLaunchType projectileLaunchType8 = new ProjectileLaunchType(gangsterLuparaProjectileType, new ProjectileLaunchType.SingleLaunchPattern[6]
		{
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(-4f, -2f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(2f, 4f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(-11f, -9f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(9f, 11f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(-17f, -15f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(15f, 17f))
		}, true);
		WeaponCategory weaponCategory8 = luparaWeaponCategory;
		AmmoType usedAmmoType4 = luparaAmmo;
		SoundType attackSound7 = attackSound;
		priority = GetPriority(ESoundPriorityType.RELOAD);
		gangsterLuparaWeaponType = new ProjectileWeaponType("Lupara", projectileLaunchType8, weaponCategory8, "Lupara", "Lupara", "AmmoShellLupara", "lupara", WeaponTypeId.LUPARA, false, usedAmmoType4, 2, false, attackSound7, null, null, new SoundType("guns/lupara_reloading", 1, 1, true, true, 0.85f, default(Vector2), 2.25f, false, priority), null, aiInformation, shotgunMuzzleEffect);
	}

	private static void InitWeaponTypes3()
	{
		int priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		SoundType soundType = new SoundType("guns/shotgun_pumpaction", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		BulletCasingType bulletCasingType = shotgunBulletCasingType;
		ProjectileLaunchType projectileLaunchType = new ProjectileLaunchType(shotgunProjectileType, new ProjectileLaunchType.SingleLaunchPattern[6]
		{
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(-4f, -2f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(2f, 4f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(-10f, -8f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(8f, 10f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(-16f, -14f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(14f, 16f))
		}, true);
		WeaponCategory weaponCategory = shotgunsWeaponCategory;
		AmmoType usedAmmoType = shotgunAmmo;
		SoundType attackSound = soundType;
		priority = GetPriority(ESoundPriorityType.RELOAD);
		shotgunWeaponType = new ProjectileWeaponType("Shotgun", projectileLaunchType, weaponCategory, "Shotgun", "Shotgun", "AmmoShell", "shotgun", WeaponTypeId.SHOTGUN, false, usedAmmoType, 8, false, attackSound, null, null, new SoundType("guns/shotgun_reloading", 1, 1, true, true, 0.5f, default(Vector2), 2.25f, false, priority), bulletCasingType, null, shotgunMuzzleEffect, new OriginalObjectFlyingUIElementType(28f, 0.32f), shotgunWeaponPickupType);
		shotgunWeaponType.AIInformation = new ConeProjectileWeaponAIInformation(shotgunWeaponType, 0f, 4.5f, 0.682f, 0.62f, 0.2f, 0.1f, 20f);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		soundType = new SoundType("guns/shotgun_pumpaction", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		bulletCasingType = shotgunBulletCasingType;
		WeaponAIInformation aiInformation = new WeaponAIInformation(0f, 4.5f, 0f, 2f, 0.2f);
		ProjectileLaunchType projectileLaunchType2 = new ProjectileLaunchType(gangsterShotgunProjectileType, new ProjectileLaunchType.SingleLaunchPattern[6]
		{
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(-4f, -2f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(2f, 4f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(-10f, -8f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(8f, 10f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(-16f, -14f)),
			new ProjectileLaunchType.SingleLaunchPattern(new Vector2(14f, 16f))
		}, true);
		WeaponCategory weaponCategory2 = shotgunsWeaponCategory;
		AmmoType usedAmmoType2 = shotgunAmmo;
		SoundType attackSound2 = soundType;
		priority = GetPriority(ESoundPriorityType.RELOAD);
		gangsterShotgunWeaponType = new ProjectileWeaponType("Shotgun", projectileLaunchType2, weaponCategory2, "Shotgun", "Shotgun", "AmmoShell", "shotgun", WeaponTypeId.SHOTGUN, false, usedAmmoType2, 8, false, attackSound2, null, null, new SoundType("guns/shotgun_reloading", 1, 1, true, true, 0.5f, default(Vector2), 2.25f, false, priority), bulletCasingType, aiInformation, shotgunMuzzleEffect);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		soundType = new SoundType("guns/tommygun", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		bulletCasingType = pistolBulletCasingType;
		ProjectileLaunchType projectileLaunchType3 = new ProjectileLaunchType(tommyGunProjectileType, singleProjectileLaunch, true);
		WeaponCategory weaponCategory3 = bigGunsWeaponCategory;
		AmmoType usedAmmoType3 = tommygunAmmo;
		SoundType attackSound3 = soundType;
		priority = GetPriority(ESoundPriorityType.RELOAD);
		tommyGunWeaponType = new ProjectileWeaponType("Tommygun", projectileLaunchType3, weaponCategory3, "Gun", "Tommygun", "AmmoBullet", "tommygun", WeaponTypeId.TOMMYGUN, true, usedAmmoType3, 50, false, attackSound3, null, null, new SoundType("guns/tommygun_reloading", 1, 1, true, true, 0.5f, default(Vector2), 2.25f, false, priority), bulletCasingType, null, rifleMuzzleEffect, new OriginalObjectFlyingUIElementType(32f, 0.35f), tommyGunWeaponPickupType);
		tommyGunWeaponType.AIInformation = new SingleProjectileWeaponAIInformation(tommyGunWeaponType, 0f, 30f, 0.7179f, 0.7392f, 0.2f, 0.13f, 14f);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		soundType = new SoundType("guns/tommygun", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		bulletCasingType = pistolBulletCasingType;
		aiInformation = new WeaponAIInformation(0f, 10f, 0f, 2f, 0.5f);
		ProjectileLaunchType projectileLaunchType4 = new ProjectileLaunchType(gangsterTommyGunProjectileType, singleProjectileLaunch, true);
		WeaponCategory weaponCategory4 = bigGunsWeaponCategory;
		AmmoType usedAmmoType4 = tommygunAmmo;
		SoundType attackSound4 = soundType;
		priority = GetPriority(ESoundPriorityType.RELOAD);
		gangsterTommyGunWeaponType = new ProjectileWeaponType("Tommygun", projectileLaunchType4, weaponCategory4, "Gun", "Tommygun", "AmmoBullet", "tommygun", WeaponTypeId.TOMMYGUN, true, usedAmmoType4, 50, false, attackSound4, null, null, new SoundType("guns/tommygun_reloading", 1, 1, true, true, 0.5f, default(Vector2), 2.25f, false, priority), bulletCasingType, aiInformation, rifleMuzzleEffect);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		soundType = new SoundType("guns/tommygun", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		bulletCasingType = pistolBulletCasingType;
		aiInformation = new WeaponAIInformation(0f, 10f, 0f, 2f, 0.5f);
		ProjectileLaunchType projectileLaunchType5 = new ProjectileLaunchType(gangsterBossTommyGunProjectileType, singleProjectileLaunch, true);
		WeaponCategory weaponCategory5 = bigGunsWeaponCategory;
		AmmoType usedAmmoType5 = tommygunAmmo;
		SoundType attackSound5 = soundType;
		priority = GetPriority(ESoundPriorityType.RELOAD);
		gangsterBossTommyGunWeaponType = new ProjectileWeaponType("Tommygun", projectileLaunchType5, weaponCategory5, "Gun", "Tommygun", "AmmoBullet", "tommygun", WeaponTypeId.TOMMYGUN, true, usedAmmoType5, 50, false, attackSound5, null, null, new SoundType("guns/tommygun_reloading", 1, 1, true, true, 0.5f, default(Vector2), 2.25f, false, priority), bulletCasingType, aiInformation, rifleMuzzleEffect);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		soundType = new SoundType("guns/maximgun_shot", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		bulletCasingType = pistolBulletCasingType;
		ProjectileLaunchType projectileLaunchType6 = new ProjectileLaunchType(maximGunProjectileType, singleProjectileLaunch, true);
		WeaponCategory weaponCategory6 = bigGunsWeaponCategory;
		AmmoType usedAmmoType6 = maximGunAmmo;
		SoundType attackSound6 = soundType;
		priority = GetPriority(ESoundPriorityType.RELOAD);
		maximGunWeaponType = new ProjectileWeaponType("Maxim gun", projectileLaunchType6, weaponCategory6, "Maximgun", "Maximgun", "AmmoBullet2", "maximgun", WeaponTypeId.MAXIMGUN, true, usedAmmoType6, 80, false, attackSound6, null, null, new SoundType("guns/maximgun_reloading", 1, 1, true, true, 0.5f, default(Vector2), 2.25f, false, priority), bulletCasingType, null, rifleMuzzleEffect, new OriginalObjectFlyingUIElementType(23f, 0.32f), maximGunWeaponPickupType);
		maximGunWeaponType.AIInformation = new SingleProjectileWeaponAIInformation(maximGunWeaponType, 0f, 30f, 0.65f, 0.6f, 0.7f, 0.16f, 16.5f);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		soundType = new SoundType("guns/maximgun_shot", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		bulletCasingType = pistolBulletCasingType;
		aiInformation = new WeaponAIInformation(0f, 10f, 0f, 2f, 0.7f);
		ProjectileLaunchType projectileLaunchType7 = new ProjectileLaunchType(gangsterMaximGunProjectileType, singleProjectileLaunch, true);
		WeaponCategory weaponCategory7 = bigGunsWeaponCategory;
		AmmoType usedAmmoType7 = maximGunAmmo;
		SoundType attackSound7 = soundType;
		priority = GetPriority(ESoundPriorityType.RELOAD);
		gangsterMaximGunWeaponType = new ProjectileWeaponType("Maxim gun", projectileLaunchType7, weaponCategory7, "Maximgun", "Maximgun", "AmmoBullet2", "maximgun", WeaponTypeId.MAXIMGUN, true, usedAmmoType7, 80, false, attackSound7, null, null, new SoundType("guns/maximgun_reloading", 1, 1, true, true, 0.5f, default(Vector2), 2.25f, false, priority), bulletCasingType, aiInformation, rifleMuzzleEffect);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		soundType = new SoundType("guns/maximgun_shot", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		bulletCasingType = pistolBulletCasingType;
		ProjectileLaunchType projectileLaunchType8 = new ProjectileLaunchType(zeppelinMaximGunProjectileType, singleProjectileLaunch, true);
		WeaponCategory weaponCategory8 = bigGunsWeaponCategory;
		AmmoType usedAmmoType8 = maximGunAmmo;
		SoundType attackSound8 = soundType;
		priority = GetPriority(ESoundPriorityType.RELOAD);
		zeppelinMaximGunWeaponType = new ProjectileWeaponType("Maxim gun", projectileLaunchType8, weaponCategory8, "Maximgun", "Maximgun", "AmmoBullet2", "maximgun", WeaponTypeId.MAXIMGUN, true, usedAmmoType8, 80, false, attackSound8, null, null, new SoundType("guns/maximgun_reloading", 1, 1, true, true, 0.5f, default(Vector2), 2.25f, false, priority), bulletCasingType, null, rifleMuzzleEffect, null, null, false, false, true, true);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		soundType = new SoundType("guns/FlameThrower", 1, 1, false, false, 0.5f, default(Vector2), 2.25f, false, priority);
		ProjectileLaunchType projectileLaunchType9 = new ProjectileLaunchType(flamethrowerProjectileType, singleProjectileLaunch, true);
		WeaponCategory weaponCategory9 = bigGunsWeaponCategory;
		AmmoType usedAmmoType9 = flamethrowerAmmo;
		SoundType attackSound9 = soundType;
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		SoundType attackStartSound = new SoundType("guns/FlameThrowerStart", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		flameThrowerWeaponType = new ProjectileWeaponType("Flamethrower", projectileLaunchType9, weaponCategory9, "Flamethrower", "Flamethrower", "AmmoFlame", "flamethrower", WeaponTypeId.FLAME_THROWER, true, usedAmmoType9, -1, false, attackSound9, attackStartSound, new SoundType("guns/FlameThrowerEnd", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, null, null, null, new OriginalObjectFlyingUIElementType(21f, 0.3f), flameThrowerWeaponPickupType);
		flameThrowerWeaponType.AIInformation = new ConeProjectileWeaponAIInformation(flameThrowerWeaponType, 0f, 4.1f, 0.71f, 0.74f, 1.2f, 0.1f, 17.5f);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		soundType = new SoundType("guns/FlameThrower", 1, 1, false, false, 0.5f, default(Vector2), 2.25f, false, priority);
		ProjectileLaunchType projectileLaunchType10 = new ProjectileLaunchType(gangsterFlamethrowerProjectileType, singleProjectileLaunch, true);
		WeaponCategory weaponCategory10 = bigGunsWeaponCategory;
		AmmoType usedAmmoType10 = flamethrowerAmmo;
		SoundType attackSound10 = soundType;
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		SoundType attackStartSound2 = new SoundType("guns/FlameThrowerStart", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		gangsterFlameThrowerWeaponType = new ProjectileWeaponType("Flamethrower", projectileLaunchType10, weaponCategory10, "Flamethrower", "Flamethrower", "AmmoFlame", "flamethrower", WeaponTypeId.FLAME_THROWER, true, usedAmmoType10, -1, false, attackSound10, attackStartSound2, new SoundType("guns/FlameThrowerEnd", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, null, new WeaponAIInformation(0f, 4.2f, 0f, 2f, 1.2f));
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		soundType = new SoundType("guns/FlameThrowerStart", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		zeppelinFlameThrowerWeaponType = new ProjectileWeaponType("Flamethrower", new ProjectileLaunchType(zeppelinFlamethrowerProjectileType, singleProjectileLaunch, true), bigGunsWeaponCategory, "Flamethrower", "Flamethrower", "AmmoFlame", "flamethrower", WeaponTypeId.FLAME_THROWER, true, flamethrowerAmmo, -1, false, soundType);
		WeaponCategory weaponCategory11 = bigGunsWeaponCategory;
		DamageType damageType = electricityDamageType;
		AmmoType usedAmmoType11 = teslaAmmo;
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		SoundType attackSound11 = new SoundType("guns/TeslaMiddle", 1, 1, false, false, 0.5f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		SoundType attackStartSound3 = new SoundType("guns/TeslaStart", 1, 1, true, true, 0.5f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		teslaCoilWeaponType = new EnergyWeaponType("Tesla coil", WeaponTypeId.TESLA, weaponCategory11, "Teslacoilgun", "Teslacoilgun", "AmmoLightning", "tesla", 3f, damageType, 5f, true, usedAmmoType11, attackSound11, attackStartSound3, new SoundType("guns/TeslaEnd", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), new EnergyWeaponAIInformation(4f, 0.48f, 0.35f, 0.7f, 0.2f, 20f), teslaMuzzleEffect, teslaEnergyForceType, new OriginalObjectFlyingUIElementType(30f, 0.36f), teslaCoilWeaponPickupType);
		WeaponCategory weaponCategory12 = bigGunsWeaponCategory;
		DamageType damageType2 = electricityDamageType;
		AmmoType usedAmmoType12 = teslaAmmo;
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		SoundType attackSound12 = new SoundType("guns/TeslaMiddle", 1, 1, false, false, 0.5f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		SoundType attackStartSound4 = new SoundType("guns/TeslaStart", 1, 1, true, true, 0.5f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		gangsterTeslaCoilWeaponType = new EnergyWeaponType("Tesla coil", WeaponTypeId.TESLA, weaponCategory12, "Teslacoilgun", "Teslacoilgun", "AmmoLightning", "tesla", 6f, damageType2, 5f, true, usedAmmoType12, attackSound12, attackStartSound4, new SoundType("guns/TeslaEnd", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), new WeaponAIInformation(0f, 4f, -0.5f, 2.5f, 0.7f), teslaMuzzleEffect, teslaEnergyForceType);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		soundType = new SoundType("guns/rocketDeploy", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		ProjectileLaunchType projectileLaunchType11 = new ProjectileLaunchType(bazookaProjectileType, singleProjectileLaunch, true);
		WeaponCategory weaponCategory13 = bazookaWeaponCategory;
		AmmoType usedAmmoType13 = bazookaAmmo;
		SoundType attackSound13 = soundType;
		priority = GetPriority(ESoundPriorityType.RELOAD);
		bazookaWeaponType = new ProjectileWeaponType("Bazooka", projectileLaunchType11, weaponCategory13, "Bazooka", "Bazooka", "Missile", "bazooka", WeaponTypeId.BAZOOKA, false, usedAmmoType13, 1, false, attackSound13, null, null, new SoundType("guns/bazooka_reloading", 1, 1, true, true, 0.5f, default(Vector2), 2.25f, false, priority), null, null, shotgunMuzzleEffect, new OriginalObjectFlyingUIElementType(28f, 0.3f), bazookaWeaponPickupType);
		bazookaWeaponType.AIInformation = new SingleProjectileWeaponAIInformation(bazookaWeaponType, 0f, 30f, 0.96f, 1.073f, 0.2f, 0.24f, 15f, true, true);
		priority = GetPriority(ESoundPriorityType.FLYING_ATTACKS);
		soundType = new SoundType("guns/rocketDeploy", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		aiInformation = new WeaponAIInformation(0f, 9f, 0f, 2f, 0.2f);
		ProjectileLaunchType projectileLaunchType12 = new ProjectileLaunchType(gangsterBazookaProjectileType, singleProjectileLaunch, true);
		WeaponCategory weaponCategory14 = bazookaWeaponCategory;
		AmmoType usedAmmoType14 = bazookaAmmo;
		SoundType attackSound14 = soundType;
		priority = GetPriority(ESoundPriorityType.RELOAD);
		gangsterBazookaWeaponType = new ProjectileWeaponType("Bazooka", projectileLaunchType12, weaponCategory14, "Bazooka", "Bazooka", "Missile", "bazooka", WeaponTypeId.BAZOOKA, false, usedAmmoType14, 1, false, attackSound14, null, null, new SoundType("guns/bazooka_reloading", 1, 1, true, true, 0.5f, default(Vector2), 2.25f, false, priority), null, aiInformation, shotgunMuzzleEffect);
		priority = GetPriority(ESoundPriorityType.MELEE_ATTACKS);
		soundType = new SoundType("characters/footstepsvinnie/kick", 1, 1, true, false, 0.75f, default(Vector2), 2.25f, false, priority);
		Vector2 kickBackVelocity = new Vector2(5f, 0f);
		aiInformation = new WeaponAIInformation(0f, 1.5f, -0.1f, 1f, 0.5f);
		vinnieKickWeaponType = new StabWeaponType("Kick", null, "LegLowFront", "kick", 2f, kickDamageType, -1f, -1f, true, null, soundType, true, false, false, false, kickBackVelocity, aiInformation);
		priority = GetPriority(ESoundPriorityType.QUOTES);
		soundType = new SoundType("characters/daisycannoli/kick", 1, 1, true, false, 0.75f, default(Vector2), 2.25f, false, priority);
		Vector2 kickBackVelocity2 = new Vector2(5f, 0f);
		aiInformation = new WeaponAIInformation(0f, 1.5f, -0.1f, 1f, 0.5f);
		daisyKickWeaponType = new StabWeaponType("Kick", null, "LegLowFront", "kick", 2f, kickDamageType, -1f, -1f, true, null, soundType, true, false, false, false, kickBackVelocity2, aiInformation);
	}

	private static void InitVersusWeapons()
	{
		lightestWeaponFamilyType = new WeaponFamilyType("LIGHTEST_WEAPONS", false, new WeaponType[6] { pistolWeaponType, luparaWeaponType, luparaWeaponType, tommyGunWeaponType, magnumWeaponType, flameThrowerWeaponType });
		lightWeaponFamilyType = new WeaponFamilyType("LIGHT_WEAPONS", false, new WeaponType[6] { pistolWeaponType, luparaWeaponType, magnumWeaponType, magnumWeaponType, tommyGunWeaponType, flameThrowerWeaponType });
		shortRangeWeaponFamilyType = new WeaponFamilyType("SHORT_RANGE_WEAPONS", false, new WeaponType[6] { pistolWeaponType, luparaWeaponType, flameThrowerWeaponType, teslaCoilWeaponType, shotgunWeaponType, luparaWeaponType });
		longRangeWeaponFamilyType = new WeaponFamilyType("LONG_RANGE_WEAPONS", false, new WeaponType[6] { pistolWeaponType, tommyGunWeaponType, magnumWeaponType, maximGunWeaponType, bazookaWeaponType, tommyGunWeaponType });
		mixWeaponFamilyType = new WeaponFamilyType("MIXED_WEAPONS", false, new WeaponType[6] { pistolWeaponType, luparaWeaponType, magnumWeaponType, flameThrowerWeaponType, bazookaWeaponType, maximGunWeaponType });
		heavyWeaponFamilyType = new WeaponFamilyType("HEAVY_WEAPONS", false, new WeaponType[6] { pistolWeaponType, tommyGunWeaponType, flameThrowerWeaponType, shotgunWeaponType, maximGunWeaponType, bazookaWeaponType });
		heaviestWeaponFamilyType = new WeaponFamilyType("HEAVIEST_WEAPONS", false, new WeaponType[6] { tommyGunWeaponType, flameThrowerWeaponType, shotgunWeaponType, maximGunWeaponType, teslaCoilWeaponType, bazookaWeaponType });
		powerWeaponFamilytype = new WeaponFamilyType("POWER_WEAPONS", true, new WeaponType[6] { pistolWeaponType, luparaWeaponType, luparaWeaponType, magnumWeaponType, shotgunWeaponType, bazookaWeaponType });
		allWeaponFamilytype = new WeaponFamilyType("ALL_WEAPONS", true, new WeaponType[9] { pistolWeaponType, luparaWeaponType, tommyGunWeaponType, magnumWeaponType, shotgunWeaponType, flameThrowerWeaponType, bazookaWeaponType, maximGunWeaponType, teslaCoilWeaponType });
		bazookasFamilyType = new WeaponFamilyType("BAZOOKA_ONLY", true, new WeaponType[1] { bazookaWeaponType });
		shotgunFamilyType = new WeaponFamilyType("SHOTGUN_ONLY", true, new WeaponType[1] { shotgunWeaponType });
		weaponFamilyTypes = new WeaponFamilyType[10] { lightWeaponFamilyType, shortRangeWeaponFamilyType, longRangeWeaponFamilyType, mixWeaponFamilyType, powerWeaponFamilytype, heavyWeaponFamilyType, heaviestWeaponFamilyType, allWeaponFamilytype, bazookasFamilyType, shotgunFamilyType };
		WeaponType weaponType = bazookaWeaponType;
		debugWeaponFamilyType = new WeaponFamilyType("DEBUG", false, new WeaponType[6] { weaponType, weaponType, weaponType, weaponType, weaponType, weaponType });
	}

	private static void InitAIPersonalityTypes()
	{
		vinnieAIPersonalityType = new AIPersonalityType(0.7f, tommyGunWeaponType);
		paulieAIPersonalityType = new AIPersonalityType(0.9f, luparaWeaponType);
		salvatoreAIPersonalityType = new AIPersonalityType(0.9f, flameThrowerWeaponType);
		vitoAIPersonalityType = new AIPersonalityType(0.3f, bazookaWeaponType);
		mobTrooperAIPersonalityType = new AIPersonalityType(0.25f, pistolWeaponType);
		vindicatorAIPersonalityType = new AIPersonalityType(1f, shotgunWeaponType);
		ramboliAIPersonalityType = new AIPersonalityType(0.7f, maximGunWeaponType);
		theInformantAIPersonalityType = new AIPersonalityType(0.3f, magnumWeaponType);
		mrBelluccioAIPersonalityType = new AIPersonalityType(0.7f, teslaCoilWeaponType);
		rustyAIPersonalityType = new AIPersonalityType(0.4f, grenadeWeaponType);
		daisyCannoliAIPersonalityType = new AIPersonalityType(0.5f, tommyGunWeaponType);
		sonnyAIPersonalityType = new AIPersonalityType(0.5f, luparaWeaponType);
		frankieAIPersonalityType = new AIPersonalityType(0.3f, pistolWeaponType);
		doughboyAIPersonalityType = new AIPersonalityType(0.75f, flameThrowerWeaponType);
		mobCopAIPersonalityType = new AIPersonalityType(0.9f, shotgunWeaponType);
	}

	public static UnitController UnitControllerTypeId2Object(UnitControllerTypeId id)
	{
		switch (id)
		{
		case UnitControllerTypeId.USER:
			return new ConsoleController(0, 0u);
		case UnitControllerTypeId.AI_ZOMBIE:
			return new AIMovingEnemyController(false);
		case UnitControllerTypeId.AI_GOON:
			return new AIMovingEnemyController(true);
		case UnitControllerTypeId.GANGSTER:
			return new AIGangsterController();
		case UnitControllerTypeId.CHARGER:
			return new AIChargerController();
		case UnitControllerTypeId.FLOATER:
			return new AIFloatingController();
		case UnitControllerTypeId.JUMPER:
			return new AIJumperController();
		case UnitControllerTypeId.GANGSTER_BOSS:
			return new AIGangsterBossController();
		case UnitControllerTypeId.SCIENTIST:
			return new AIScientistController();
		case UnitControllerTypeId.FRIENDLY_GANGSTER:
			return new AIFriendlyGangster();
		case UnitControllerTypeId.FRANKIE_BOSS_IN_ZEPPELIN:
			return new AIFrankieBossController();
		case UnitControllerTypeId.AI_NON_MOVING:
			return new AINonMovingEnemy();
		case UnitControllerTypeId.RAT_BOSS:
			return new AIRatBossController();
		case UnitControllerTypeId.FRANKIE_BOSS_ON_FLOOR:
			return new AIEvilFrankieOnFloorController();
		case UnitControllerTypeId.VERSUS_AI:
			return new AIVersusController();
		default:
			Debug.LogError("Could not find Unit Controller with ID " + id);
			return null;
		}
	}

	private static void InitAlliances()
	{
		heroAllianceType.WorldLayerMask = (1 << WORLD_LAYER) | (1 << PLAYER_BLOCK_LAYER);
		heroAllianceType.DestructableLayerMask = (1 << DESTRUCTABLE_COLLISION_LAYER) | (1 << DESTRUCTABLE_WALKTHROUGH_LAYER) | (1 << WEAK_BARRICADE_LAYER);
		heroAllianceType.DefaultUnitLayer = PLAYER_LAYER;
		heroAllianceType.AllyLayerMask = 1 << PLAYER_LAYER;
		heroAllianceType.EnemyLayerMask = (1 << ZOMBIE_LAYER) | (1 << GANGSTER_LAYER) | (1 << ARMY_LAYER);
		heroAllianceType.ProjectileLayer = PLAYER_PROJECTILES_LAYER;
		heroAllianceType.IsHero = true;
		heroVersusAllianceType = heroAllianceType.Clone();
		heroVersusAllianceType.EnemyLayerMask |= 1 << PLAYER_LAYER;
		heroVersusAllianceType.AllyLayerMask ^= 1 << PLAYER_LAYER;
		zombieAllianceType.WorldLayerMask = 1 << WORLD_LAYER;
		zombieAllianceType.DestructableLayerMask = (1 << DESTRUCTABLE_COLLISION_LAYER) | (1 << DESTRUCTABLE_WALKTHROUGH_LAYER) | (1 << WEAK_BARRICADE_LAYER);
		zombieAllianceType.DefaultUnitLayer = ZOMBIE_LAYER;
		zombieAllianceType.AllyLayerMask = 1 << ZOMBIE_LAYER;
		zombieAllianceType.EnemyLayerMask = (1 << PLAYER_LAYER) | (1 << GANGSTER_LAYER) | (1 << ARMY_LAYER);
		zombieAllianceType.ProjectileLayer = ZOMBIE_PROJECTILES_LAYER;
		zombieAllianceType.IsZombie = true;
		gangsterAllianceType.WorldLayerMask = 1 << WORLD_LAYER;
		gangsterAllianceType.DestructableLayerMask = (1 << DESTRUCTABLE_COLLISION_LAYER) | (1 << DESTRUCTABLE_WALKTHROUGH_LAYER) | (1 << WEAK_BARRICADE_LAYER);
		gangsterAllianceType.DefaultUnitLayer = GANGSTER_LAYER;
		gangsterAllianceType.AllyLayerMask = 1 << GANGSTER_LAYER;
		gangsterAllianceType.EnemyLayerMask = (1 << PLAYER_LAYER) | (1 << ZOMBIE_LAYER) | (1 << ARMY_LAYER);
		gangsterAllianceType.ProjectileLayer = GANGSTER_PROJECTILES_LAYER;
		gangsterAllianceType.IsGangster = true;
		armyAllianceType.WorldLayerMask = 1 << WORLD_LAYER;
		armyAllianceType.DestructableLayerMask = (1 << DESTRUCTABLE_COLLISION_LAYER) | (1 << DESTRUCTABLE_WALKTHROUGH_LAYER) | (1 << WEAK_BARRICADE_LAYER);
		armyAllianceType.DefaultUnitLayer = ARMY_LAYER;
		armyAllianceType.AllyLayerMask = 1 << ARMY_LAYER;
		armyAllianceType.EnemyLayerMask = (1 << PLAYER_LAYER) | (1 << ZOMBIE_LAYER) | (1 << GANGSTER_LAYER);
		armyAllianceType.ProjectileLayer = ARMY_PROJECTILES_LAYER;
		armyAllianceType.IsArmy = true;
		worldAllianceType.WorldLayerMask = 1 << WORLD_LAYER;
		worldAllianceType.DestructableLayerMask = (1 << DESTRUCTABLE_COLLISION_LAYER) | (1 << DESTRUCTABLE_WALKTHROUGH_LAYER) | (1 << WEAK_BARRICADE_LAYER);
		worldAllianceType.DefaultUnitLayer = ARMY_LAYER;
		worldAllianceType.AllyLayerMask = 1 << ARMY_LAYER;
		worldAllianceType.EnemyLayerMask = (1 << PLAYER_LAYER) | (1 << ZOMBIE_LAYER) | (1 << GANGSTER_LAYER);
		worldAllianceType.ProjectileLayer = ARMY_PROJECTILES_LAYER;
	}

	public static UnitQuoteType[] UnitQuoteTypesId2Object(UnitQuoteTypesId id)
	{
		switch (id)
		{
		case UnitQuoteTypesId.NONE:
			return null;
		case UnitQuoteTypesId.FRANKIE_RUNS_TO_ZEPPELIN:
			return evilFrankieOnFloorRunToZeppelinQuotes;
		case UnitQuoteTypesId.FRANKIE_ENTERS_ZEPPELIN:
			return evilFrankieEntersZeppelin;
		case UnitQuoteTypesId.FRANKIE_ENTERS_PHASE3:
			return evilFrankieInZeppelinEntersStage3;
		default:
			Debug.LogWarning("Could not find UnitQuoteTypes with id " + id);
			return null;
		}
	}

	private static bool IsFireDamage(DamageType damageType)
	{
		return damageType.IsFire;
	}

	private static bool IsZombie(UnitType unitType)
	{
		return unitType.IsZombie;
	}

	private static bool IsGangster(UnitType unitType)
	{
		return unitType.IsGangster;
	}

	private static bool IsArmy(UnitType unitType)
	{
		return unitType.IsArmy;
	}

	private static bool IsPlayer(UnitType unitType)
	{
		return !unitType.IsZombie && !unitType.IsGangster && !unitType.IsArmy;
	}

	private static bool IsHumanEnemy(UnitType unitType)
	{
		return unitType.IsArmy || unitType.IsGangster;
	}

	private static bool IsNasty(DamageType damageType)
	{
		return damageType.IsNasty;
	}

	private static bool IsGas(DamageType damageType)
	{
		return damageType.IsGas;
	}

	private static bool IsNotGas(DamageType damageType)
	{
		return !damageType.IsGas;
	}

	private static bool IsGutsy(UnitType unitType)
	{
		return unitType.IsGutsy;
	}

	private static bool IsAnnoying(UnitType unitType)
	{
		return unitType.IsAnnoying;
	}

	private static bool HasBaseBallBat(UnitType unitType)
	{
		return unitType.HasBaseBallBat;
	}

	private static bool IsMaleHumanZombie(UnitType unitType)
	{
		return unitType.IsZombie && unitType.IsMale && !unitType.IsRat;
	}

	private static bool BelongsInKitchen(UnitType unitType)
	{
		return unitType.BelongsInKitchen;
	}

	private static bool IsMeleeDamage(DamageType damageType)
	{
		return damageType.IsMelee;
	}

	private static bool IsBulletDamage(DamageType damageType)
	{
		return damageType.IsBullet;
	}

	private static bool IsExplosive(DamageType damageType)
	{
		return damageType.IsExplosive;
	}

	private static bool IsCommonEnemy(UnitType unitType)
	{
		return unitType.IsCommon;
	}

	private static bool IsElectricDamage(DamageType damageType)
	{
		return damageType.IsElectric;
	}

	public static bool IsTommygun(WeaponType weaponType)
	{
		return weaponType.ID == WeaponTypeId.TOMMYGUN;
	}

	private static SoundType QuoteSound(string baseSoundPath, float volumeFactor = 1f, int firstVariationNumber = 1, int lastVariationNumber = 1)
	{
		int priority = GetPriority(ESoundPriorityType.QUOTES);
		return new SoundType(baseSoundPath, firstVariationNumber, lastVariationNumber, true, true, volumeFactor, default(Vector2), 13f, false, priority);
	}

	public static bool MathchesSpawnType(UnitType unitType, SpawnType spawnType)
	{
		switch (spawnType)
		{
		case SpawnType.NONE:
			return false;
		case SpawnType.GANGSTERS:
			return unitType.IsGangster;
		case SpawnType.ZOMBIES:
			return unitType.IsZombie;
		case SpawnType.ARMY:
			return unitType.IsArmy;
		default:
			return false;
		}
	}

	private static void InitUnitTypes()
	{
		int priority = GetPriority(ESoundPriorityType.MELEE_ATTACKS);
		SoundType attackSound = new SoundType("characters/footstepsvinnie/kick", 1, 1, true, false, 0.75f, default(Vector2), 2.25f, false, priority);
		WeaponAIInformation aiInformation = new WeaponAIInformation(0f, 1.5f, -0.1f, 1f, 0.5f);
		StabWeaponType kickWeaponType = new StabWeaponType("Kick", null, "LegLowFront", "kick", 7f, kickDamageType, -1f, 0.2f, true, null, attackSound, true, false, false, false, new Vector2(5f, 0f), aiInformation);
		SoundType footstepSoundType = new SoundType("characters/footstepsvinnie/footstep0", 1, 2, true, false, 0.5f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.LANDING_FOOTSTEPS));
		SoundType stopRunningSoundType = vinnieStopRunningLandingSound;
		UnitJumpType unitJumpType = new UnitJumpType(7f, vinnieStopRunningLandingSound, vinnieJumpSound);
		priority = GetPriority(ESoundPriorityType.LANDING_FOOTSTEPS);
		gangsterModelUnitType = new UnitType(null, null, null, null, UnitControllerTypeId.GANGSTER, true, false, false, false, true, false, null, 1.5f, 2f, null, true, "Head", "Hat", true, false, true, true, 1, false, -1f, 4.1f, 0.5f, 1f, false, 48f, footstepSoundType, stopRunningSoundType, 1f, 7f, true, 0.2f, 1.2f, 0.5f, true, true, false, false, true, false, 0.2f, 1f, unitJumpType, new UnitCrouchType(1f, new SoundType("characters/footstepsvinnie/duck", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority)), 100f, -1f, 0f, 1f, null, null, null, null, null, null, null, null, false, kickWeaponType, null, normalGrenadeWeaponType, false, new WeaponType[9] { pistolWeaponType, luparaWeaponType, tommyGunWeaponType, magnumWeaponType, shotgunWeaponType, flameThrowerWeaponType, bazookaWeaponType, maximGunWeaponType, teslaCoilWeaponType }, new ProjectileWeaponType[2] { normalGrenadeWeaponType, normalMolotovWeaponType }, false, null, false, null, null, "HandFront", false, null, null, false);
		defaultEnemyUnitType = new UnitType(null, null, null, null, UnitControllerTypeId.AI_ZOMBIE, false, false, false, false, true, false, null, 1.2f, 2f, null, true, "Head", "Hat", false, false, false, false, 1, false, -1f, 0f, 0f, 0f, false, 0f, null, null, 1f, 7f, true, 0f, 0f, 0f, false, false, false, false, false, false, 0.15f, 1f, null, null, 0f, -1f, 0f, 1f, null, null, null, null, null, null, null, null, true, null, null, null, false, null, null, false, null, false, null, null, null, false, null, null, true);
		defaultZombieUnitType = defaultEnemyUnitType.Clone("Default Zombie");
		UnitType unitType = defaultZombieUnitType;
		priority = GetPriority(ESoundPriorityType.NORMAL_DEATH);
		unitType.DeathSoundType = new SoundType("characters/zombies/ZombieDeath1", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		UnitType unitType2 = defaultZombieUnitType;
		priority = GetPriority(ESoundPriorityType.NORMAL_SPAWN);
		unitType2.SpawnSoundType = new SoundType("characters/zombies/zombiesSpawn", 1, 3, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		defaultZombieUnitType.UnitAllianceType = zombieAllianceType;
		vinnieUnitType = gangsterModelUnitType.Clone("Vinnie");
		vinnieUnitType.UnitAllianceType = heroAllianceType;
		vinnieUnitType.DefaultUnitControllerTypeId = UnitControllerTypeId.USER;
		vinnieUnitType.PrefabPath = "Prefabs/Characters/Vinnie/Vinnie";
		vinnieUnitType.CanBeHeadshot = false;
		vinnieUnitType.HitDuration = 0.75f;
		vinnieUnitType.MoveVelocity = 60f;
		vinnieUnitType.AllowInstantAirFlip = true;
		vinnieUnitType.AirControl = 0.5f;
		vinnieUnitType.FallSpeedFactor = 1.3f;
		vinnieUnitType.KickWeaponType = vinnieKickWeaponType;
		vinnieUnitType.UnitJumpType = new UnitJumpType(11f, vinnieStopRunningLandingSound, vinnieJumpSound);
		vinnieUnitType.StartHitPoints = 100f;
		vinnieUnitType.DamageReductionTime = 1f;
		vinnieUnitType.ExplosiveDamageFactor = 0.5f;
		vinnieUnitType.DefaultWeaponType = tommyGunWeaponType;
		vinnieUnitType.UnitUIType = new UnitUIType("Prefabs/UI/HeroUI", "VinnieHealthbarPic", "VinnieHealthbarPicDead", new HealthBarType(228, 20));
		vinnieUnitType.WeaponsStartLocked = true;
		vinnieUnitType.UnitKillQuoteTypes = vinnieKillQuotes;
		vinnieUnitType.UnitDamageTakenQuoteTypes = vinnieDamageTakenQuotes;
		vinnieUnitType.UnitDeathQuoteTypes = vinnieDeathQuotes;
		vinnieUnitType.UnitCannoliQuoteTypes = vinnieCannoliQuotes;
		vinnieUnitType.UnitWeaponPickupQuoteTypes = vinnieWeaponPickupQuotes;
		vinnieUnitType.AIPersonalityType = vinnieAIPersonalityType;
		vinnieUnitType.AffectedByCheats = true;
		zombieRegularUnitType = defaultZombieUnitType.Clone("Zombie Regular");
		zombieRegularUnitType.UnitAISpawnType = new UnitAISpawnType(1f, 1f, 0.1f);
		zombieRegularUnitType.PrefabPath = "Prefabs/Characters/ZombieRegular/ZombieRegular";
		zombieRegularUnitType.AnimationVariations = 2;
		zombieRegularUnitType.HasFallAnimationParameter = true;
		zombieRegularUnitType.HasLandAnimationParameter = true;
		zombieRegularUnitType.MaxSpeed = 1.1f;
		zombieRegularUnitType.HitDuration = 0.3f;
		zombieRegularUnitType.MoveVelocity = 3f;
		zombieRegularUnitType.AirControl = 0.3f;
		zombieRegularUnitType.StartHitPoints = 20f;
		zombieRegularUnitType.StandardWeapons = new WeaponType[1] { zombieAttack };
		zombieRegularUnitType.WeaponParentNameInPrefab = "TorsoChest";
		zombieSandwichBoardUnitType = zombieRegularUnitType.Clone("Zombie Sandwich Board");
		zombieSandwichBoardUnitType.UnitAISpawnType = new UnitAISpawnType(1.5f, 1.1f, 0.1f);
		zombieSandwichBoardUnitType.PrefabPath = "Prefabs/Characters/ZombieSandwichBoard/ZombieSandwichBoard";
		zombieSandwichBoardUnitType.UnitSwapSpritesType = new UnitSwapSpritesType("SandwichboardFrontRight", "Prefabs/Characters/ZombieSandwichBoard/Sign");
		zombieSandwichBoardUnitType.UnitBodyArmorType = new UnitBodyArmorType("SandwichboardFrontRight", "SandwichboardBack", null, bulletImpactParticleEffectType, true, false);
		zombieCrawlerUnitType = defaultZombieUnitType.Clone("Zombie Crawler");
		zombieCrawlerUnitType.UnitAISpawnType = new UnitAISpawnType(1f, 1f, 0.1f, false);
		zombieCrawlerUnitType.IsCrawler = true;
		zombieCrawlerUnitType.HeadNameInPrefab = "Head_0";
		zombieCrawlerUnitType.HatNameInPrefab = null;
		zombieCrawlerUnitType.PrefabPath = "Prefabs/Characters/ZombieCrawler/ZombieCrawler";
		zombieCrawlerUnitType.VisibleWidth = 1.4f;
		zombieCrawlerUnitType.VisibleHeight = 1.2f;
		zombieCrawlerUnitType.MaxSpeed = 1.11f;
		zombieCrawlerUnitType.HitDuration = 0.5f;
		zombieCrawlerUnitType.MoveVelocity = 30f;
		zombieCrawlerUnitType.StartHitPoints = 20f;
		zombieCrawlerUnitType.StandardWeapons = new WeaponType[1] { zombieBite };
		zombieCrawlerUnitType.WeaponParentNameInPrefab = "Head_0";
		zombieCopUnitType = zombieRegularUnitType.Clone("Zombie Cop");
		zombieCopUnitType.PrefabPath = "Prefabs/Characters/ZombieCop/ZombieCop";
		paulieUnitType = vinnieUnitType.Clone("Paulie");
		paulieUnitType.PrefabPath = "Prefabs/Characters/Paulie/Paulie";
		paulieUnitType.UnitUIType = new UnitUIType("Prefabs/UI/HeroUI", "PaulieHealthbarPic", "PaulieHealthbarPicDead", new HealthBarType(228, 20));
		paulieUnitType.AIPersonalityType = paulieAIPersonalityType;
		salvatoreUnitType = paulieUnitType.Clone("Salvatore");
		salvatoreUnitType.PrefabPath = "Prefabs/Characters/Salvatore/Salvatore";
		salvatoreUnitType.UnitUIType = new UnitUIType("Prefabs/UI/HeroUI", "SalHealthbarPic", "SalHealthbarPicDead", new HealthBarType(228, 20));
		salvatoreUnitType.AIPersonalityType = salvatoreAIPersonalityType;
		vitoUnitType = paulieUnitType.Clone("Vito");
		vitoUnitType.PrefabPath = "Prefabs/Characters/Vito/Vito";
		vitoUnitType.UnitUIType = new UnitUIType("Prefabs/UI/HeroUI", "VitoHealthbarPic", "VitoHealthbarPicDead", new HealthBarType(228, 20));
		vitoUnitType.AIPersonalityType = vitoAIPersonalityType;
		mobTrooperUnitType = paulieUnitType.Clone("Mob Trooper");
		mobTrooperUnitType.PrefabPath = "Prefabs/Characters/MobTrooper/MobTrooper";
		mobTrooperUnitType.UnitUIType = new UnitUIType("Prefabs/UI/HeroUI", "MobtrooperHealthbarPic", "MobtrooperHealthbarPicDead", new HealthBarType(228, 20));
		mobTrooperUnitType.AIPersonalityType = mobTrooperAIPersonalityType;
		vindicatorUnitType = paulieUnitType.Clone("Vindicator");
		vindicatorUnitType.PrefabPath = "Prefabs/Characters/Vindicator/Vindicator";
		vindicatorUnitType.UnitUIType = new UnitUIType("Prefabs/UI/HeroUI", "VindicatorHealthbarPic", "VindicatorHealthbarPicDead", new HealthBarType(228, 20));
		vindicatorUnitType.AIPersonalityType = vindicatorAIPersonalityType;
		ramboliUnitType = paulieUnitType.Clone("Ramboli");
		ramboliUnitType.PrefabPath = "Prefabs/Characters/Ramboli/Ramboli";
		ramboliUnitType.UnitUIType = new UnitUIType("Prefabs/UI/HeroUI", "RamboloHealthbarPic", "RamboloHealthbarPicDead", new HealthBarType(228, 20));
		ramboliUnitType.AIPersonalityType = ramboliAIPersonalityType;
		theInformantUnitType = paulieUnitType.Clone("The Informant");
		theInformantUnitType.PrefabPath = "Prefabs/Characters/theInformant/theInformant";
		theInformantUnitType.UnitUIType = new UnitUIType("Prefabs/UI/HeroUI", "InformantHealthbarPic", "InformantHealthbarPicDead", new HealthBarType(228, 20));
		theInformantUnitType.AIPersonalityType = theInformantAIPersonalityType;
		daisyCannoliUnitType = paulieUnitType.Clone("DaisyCannoli");
		daisyCannoliUnitType.PrefabPath = "Prefabs/Characters/DaisyCannoli/DaisyCannoli";
		daisyCannoliUnitType.UnitUIType = new UnitUIType("Prefabs/UI/HeroUI", "DaisyCannoliHealthbarPic", "DaisyCannoliHealthbarPicDead", new HealthBarType(228, 20));
		daisyCannoliUnitType.AIPersonalityType = daisyCannoliAIPersonalityType;
		daisyCannoliUnitType.KickWeaponType = daisyKickWeaponType;
		daisyCannoliUnitType.UnitDamageTakenQuoteTypes = new UnitQuoteType[4]
		{
			new UnitQuoteType(QuoteSound("Characters/DaisyCannoli/aaah"), 1f, null, null, null, 1f, true),
			new UnitQuoteType(QuoteSound("Characters/DaisyCannoli/aah"), 1f, null, null, null, 1f, true),
			new UnitQuoteType(QuoteSound("Characters/DaisyCannoli/ugh"), 1f, null, null, null, 1f, true),
			new UnitQuoteType(QuoteSound("Characters/DaisyCannoli/ooh"), 1f, null, null, null, 1f, true)
		};
		daisyCannoliUnitType.UnitDeathQuoteTypes = new UnitQuoteType[1]
		{
			new UnitQuoteType(QuoteSound("Characters/DaisyCannoli/death"), 1f, null, null, null, 1f, true)
		};
		daisyCannoliUnitType.UnitKillQuoteTypes = null;
		daisyCannoliUnitType.UnitWeaponPickupQuoteTypes = null;
		daisyCannoliUnitType.UnitCannoliQuoteTypes = null;
		mrBelluccioUnitType = paulieUnitType.Clone("Mr Belluccio");
		mrBelluccioUnitType.PrefabPath = "Prefabs/Characters/MrBelluccio/MrBelluccio";
		mrBelluccioUnitType.UnitUIType = new UnitUIType("Prefabs/UI/HeroUI", "MrBelluccioHealthbarPic", "MrBelluccioHealthbarPicDead", new HealthBarType(228, 20));
		mrBelluccioUnitType.AIPersonalityType = mrBelluccioAIPersonalityType;
		mrBelluccioUnitType.UnitWeaponPickupQuoteTypes = null;
		mrBelluccioUnitType.UnitCannoliQuoteTypes = null;
		mrBelluccioUnitType.UnitKillQuoteTypes = null;
		rustyUnitType = paulieUnitType.Clone("Rusty");
		rustyUnitType.PrefabPath = "Prefabs/Characters/Rusty/Rusty";
		rustyUnitType.UnitUIType = new UnitUIType("Prefabs/UI/HeroUI", "RustyHealthbarPic", "RustyHealthbarPicDead", new HealthBarType(228, 20));
		rustyUnitType.AIPersonalityType = rustyAIPersonalityType;
		rustyUnitType.UnitWeaponPickupQuoteTypes = null;
		rustyUnitType.UnitCannoliQuoteTypes = null;
		rustyUnitType.UnitKillQuoteTypes = null;
		sonnyUnitType = paulieUnitType.Clone("Sonny");
		sonnyUnitType.PrefabPath = "Prefabs/Characters/SonnyBonnino/SonnyBonnino";
		sonnyUnitType.UnitUIType = new UnitUIType("Prefabs/UI/HeroUI", "SonnyHealthbarPic", "SonnyHealthbarPicDead", new HealthBarType(228, 20));
		sonnyUnitType.AIPersonalityType = sonnyAIPersonalityType;
		sonnyUnitType.UnitDamageTakenQuoteTypes = gangsterBossTakenDamageQuotes;
		sonnyUnitType.UnitKillQuoteTypes = gangsterBossKillQuotes;
		sonnyUnitType.UnitDeathQuoteTypes = gangsterBossDeathQuotes;
		sonnyUnitType.UnitWeaponPickupQuoteTypes = null;
		sonnyUnitType.UnitCannoliQuoteTypes = null;
		frankieUnitType = paulieUnitType.Clone("Frankie");
		frankieUnitType.PrefabPath = "Prefabs/Characters/Frankie/Frankie";
		frankieUnitType.UnitUIType = new UnitUIType("Prefabs/UI/HeroUI", "FrankieHealthbarPic", "FrankieHealthbarPicDead", new HealthBarType(228, 20));
		frankieUnitType.AIPersonalityType = frankieAIPersonalityType;
		frankieUnitType.UnitDamageTakenQuoteTypes = frankieDamageTakenQuotes;
		frankieUnitType.UnitKillQuoteTypes = evilFrankieKillQuotes;
		frankieUnitType.UnitDeathQuoteTypes = frankieDeathQuotes;
		frankieUnitType.UnitWeaponPickupQuoteTypes = null;
		frankieUnitType.UnitCannoliQuoteTypes = null;
		doughboyUnitType = paulieUnitType.Clone("Doughboy");
		doughboyUnitType.PrefabPath = "Prefabs/Characters/DoughBoy/DoughBoy";
		doughboyUnitType.UnitUIType = new UnitUIType("Prefabs/UI/HeroUI", "SoldierHealthbarPic", "SoldierHealthbarPicDeath", new HealthBarType(228, 20));
		doughboyUnitType.AIPersonalityType = doughboyAIPersonalityType;
		doughboyUnitType.UnitDamageTakenQuoteTypes = soldierDamageTakenQuotes;
		doughboyUnitType.UnitDeathQuoteTypes = soldierDeathQuotes;
		doughboyUnitType.UnitCannoliQuoteTypes = null;
		doughboyUnitType.UnitKillQuoteTypes = null;
		doughboyUnitType.UnitWeaponPickupQuoteTypes = null;
		mobCopUnitType = paulieUnitType.Clone("Mob Cop");
		mobCopUnitType.PrefabPath = "Prefabs/Characters/MafiaCop/MafiaCop";
		mobCopUnitType.UnitUIType = new UnitUIType("Prefabs/UI/HeroUI", "CopHealthbarPic", "CopHealthbarPicDead", new HealthBarType(228, 20));
		mobCopUnitType.AIPersonalityType = mobCopAIPersonalityType;
		friendlyFrankieUnitType = vinnieUnitType.Clone("Frankie");
		friendlyFrankieUnitType.PrefabPath = "Prefabs/Characters/Frankie/Frankie";
		friendlyFrankieUnitType.CanActivatePickups = false;
		friendlyFrankieUnitType.DefaultUnitControllerTypeId = UnitControllerTypeId.FRIENDLY_GANGSTER;
		friendlyFrankieUnitType.HitSpeedFactor = 1f;
		friendlyFrankieUnitType.DamageReductionTime = 4f;
		friendlyFrankieUnitType.HasInfiniteAmmo = true;
		friendlyFrankieUnitType.StartHitPoints = 10000f;
		friendlyFrankieUnitType.UnitUIType = null;
		friendlyFrankieUnitType.AllowInstantAirFlip = false;
		friendlyFrankieUnitType.WeaponsStartLocked = false;
		friendlyFrankieUnitType.HasInfiniteAmmo = true;
		friendlyFrankieUnitType.StandardWeapons = new WeaponType[1] { friendlyFrankieRevolver38WeaponType };
		friendlyFrankieUnitType.UnitCannoliQuoteTypes = null;
		friendlyFrankieUnitType.UnitDamageTakenQuoteTypes = frankieDamageTakenQuotes;
		friendlyFrankieUnitType.UnitDeathQuoteTypes = frankieDeathQuotes;
		friendlyFrankieUnitType.UnitKillQuoteTypes = null;
		friendlyFrankieUnitType.DefaultWeaponType = friendlyFrankieRevolver38WeaponType;
		friendlyFrankieUnitType.AffectedByCheats = false;
		evilFrankieOnFloorUnitType = friendlyFrankieUnitType.Clone("Frankie");
		evilFrankieOnFloorUnitType.UnitAllianceType = armyAllianceType;
		evilFrankieOnFloorUnitType.PrefabPath = "Prefabs/Characters/Frankie/EvilFrankieOnFloor";
		evilFrankieOnFloorUnitType.DefaultUnitControllerTypeId = UnitControllerTypeId.FRANKIE_BOSS_ON_FLOOR;
		evilFrankieOnFloorUnitType.DamageReductionTime = -1f;
		evilFrankieOnFloorUnitType.StartHitPoints = 500f;
		evilFrankieOnFloorUnitType.DefaultWeaponType = gangsterBossTommyGunWeaponType;
		evilFrankieOnFloorUnitType.HitSpeedFactor = 1f;
		evilFrankieOnFloorUnitType.StandardWeapons = new WeaponType[5] { gangsterLuparaWeaponType, gangsterBossTommyGunWeaponType, gangsterFlameThrowerWeaponType, gangsterBazookaWeaponType, gangsterTeslaCoilWeaponType };
		evilFrankieOnFloorUnitType.UnitUIType = new UnitUIType("Prefabs/UI/BossUI", "FrankieHealthbarPic", "FrankieHealthbarPicDead", new HealthBarType(600, 20, true, 0, true));
		evilFrankieOnFloorUnitType.UnitKillQuoteTypes = evilFrankieKillQuotes;
		evilFrankieOnFloorUnitType.RandomUnitQuoteTypes = evilFrankieOnFloorRandomQuotes;
		evilFrankieOnFloorUnitType.RandomQuotesIntervalLimits = new Vector2(30f, 50f);
		evilFrankieOnFloorUnitType.RandomQuotesStartDelayLimits = new Vector2(20f, 40f);
		evilFrankieInZeppelinUnitType = evilFrankieOnFloorUnitType.Clone("Frankie");
		evilFrankieInZeppelinUnitType.PrefabPath = "Prefabs/Characters/Frankie/EvilFrankie";
		evilFrankieInZeppelinUnitType.HasFallAnimationParameter = false;
		evilFrankieInZeppelinUnitType.HasLandAnimationParameter = false;
		evilFrankieInZeppelinUnitType.DefaultUnitControllerTypeId = UnitControllerTypeId.FRANKIE_BOSS_IN_ZEPPELIN;
		evilFrankieInZeppelinUnitType.HasArmsAnimationLayer = false;
		evilFrankieInZeppelinUnitType.WeaponParentNameInPrefab = "Offset";
		evilFrankieInZeppelinUnitType.MaxSpeed = 0f;
		evilFrankieInZeppelinUnitType.MoveVelocity = 0f;
		evilFrankieInZeppelinUnitType.PushedFactor = 0f;
		evilFrankieInZeppelinUnitType.ExplosiveDamageFactor = 1.5f;
		evilFrankieInZeppelinUnitType.StandardWeapons = new WeaponType[1] { nullOffsetAttack };
		evilFrankieInZeppelinUnitType.DefaultWeaponType = nullOffsetAttack;
		evilFrankieInZeppelinUnitType.ThrowableWeapons = null;
		evilFrankieInZeppelinUnitType.DefaultThrowableWeaponType = null;
		evilFrankieInZeppelinUnitType.StartHitPoints = 500f;
		evilFrankieInZeppelinUnitType.UnitUIType = new UnitUIType("Prefabs/UI/ArmoredBossUI", "FrankieHealthbarPic", "FrankieHealthbarPicDead", new HealthBarType(600, 20, true, 25, true));
		evilFrankieInZeppelinUnitType.RandomUnitQuoteTypes = evilFrankieInZeppelinRandomQuotes;
		evilFrankieInZeppelinUnitType.RandomQuotesIntervalLimits = new Vector2(30f, 50f);
		evilFrankieInZeppelinUnitType.RandomQuotesStartDelayLimits = new Vector2(20f, 40f);
		evilFrankieInZeppelinUnitType.InvulnerableToElectric = true;
		zombieSoldierUnitType = zombieCopUnitType.Clone("Zombie Soldier");
		zombieSoldierUnitType.UnitAISpawnType = new UnitAISpawnType(2f, 1.25f, 0.1f);
		zombieSoldierUnitType.PrefabPath = "Prefabs/Characters/ZombieSoldier/ZombieSoldier";
		zombieSoldierUnitType.VisibleWidth = 1.6f;
		zombieSoldierUnitType.CanMoveWhileAttacking = true;
		zombieSoldierUnitType.AlwaysAttacksWhileMoving = true;
		zombieSoldierUnitType.AnimationVariations = 1;
		zombieSoldierUnitType.HasLandAnimationParameter = true;
		zombieSoldierUnitType.HasFallAnimationParameter = true;
		zombieSoldierUnitType.HasRunAnimationParameter = false;
		zombieSoldierUnitType.StandardWeapons = new WeaponType[1] { zombieSoldierGunAttack };
		zombieSoldierUnitType.WeaponParentNameInPrefab = "HandGun";
		zombieSoldierUnitType.UnitBodyArmorType = new UnitBodyArmorType("Hat", null, "ricochet", shieldParticleEffectType, false, true);
		zombieStripperUnitType = defaultZombieUnitType.Clone("Zombie Stripper");
		zombieStripperUnitType.UnitAISpawnType = new UnitAISpawnType(2.2f, 1.4f, 0.2f);
		zombieStripperUnitType.PrefabPath = "Prefabs/Characters/ZombieStripper/ZombieStripper";
		zombieStripperUnitType.IsMale = false;
		zombieStripperUnitType.VisibleWidth = 1.4f;
		zombieStripperUnitType.VisibleHeight = 1.9f;
		zombieStripperUnitType.MaxSpeed = 1.316f;
		zombieStripperUnitType.AnimatorDictatesMovement = true;
		zombieStripperUnitType.HasFallAnimationParameter = true;
		zombieStripperUnitType.HasLandAnimationParameter = true;
		zombieStripperUnitType.HitDuration = 0.3f;
		zombieStripperUnitType.MoveVelocity = 36f;
		zombieStripperUnitType.UnitJumpType = new UnitJumpType(10f, vinnieStopRunningLandingSound, vinnieJumpSound);
		zombieStripperUnitType.StartHitPoints = 35f;
		zombieStripperUnitType.StandardWeapons = new WeaponType[1] { zombieWhipAttack };
		zombieStripperUnitType.WeaponParentNameInPrefab = "TorsoChest";
		zombieFloaterUnitType = defaultZombieUnitType.Clone("Zombie Floater");
		zombieFloaterUnitType.UnitAISpawnType = new UnitAISpawnType(1.3f, 0.5f, 1f, false);
		zombieFloaterUnitType.PrefabPath = "Prefabs/Characters/ZombieFloater/ZombieFloater";
		zombieFloaterUnitType.VisibleHeight = 2.4f;
		zombieFloaterUnitType.DefaultUnitControllerTypeId = UnitControllerTypeId.FLOATER;
		zombieFloaterUnitType.MaxSpeed = 1.316f;
		zombieFloaterUnitType.MoveVelocity = 36f;
		zombieFloaterUnitType.PushRecoveryRate = 3f;
		zombieFloaterUnitType.StartHitPoints = 10f;
		zombieFloaterUnitType.FallSpeedFactor = 0f;
		zombieFloaterUnitType.HitDuration = 0.3f;
		zombieFloaterUnitType.DefaultWeaponType = zombieFloaterThrowWeaponType;
		zombieFloaterUnitType.StandardWeapons = new WeaponType[1] { zombieFloaterThrowWeaponType };
		zombieFloaterUnitType.IsFloater = true;
		zombieFloaterUnitType.WeaponParentNameInPrefab = "HandBack";
		zombieFloaterUnitType.RandomUnitQuoteTypes = new UnitQuoteType[1]
		{
			new UnitQuoteType(QuoteSound("Characters/Zombies/ZombieFloater1"), 1f, null, null, null, 1f, true)
		};
		zombieFloaterUnitType.RandomQuotesStartDelayLimits = new Vector2(1f, 4f);
		zombieFloaterUnitType.RandomQuotesIntervalLimits = new Vector2(8f, 15f);
		zombieFloaterUnitType.IsAnnoying = true;
		zombieJumperUnitType = zombieCrawlerUnitType.Clone("Zombie Jumper");
		zombieJumperUnitType.PrefabPath = "Prefabs/Characters/ZombieJumper/ZombieJumper";
		zombieJumperUnitType.DefaultUnitControllerTypeId = UnitControllerTypeId.JUMPER;
		zombieJumperUnitType.MaxSpeed = 3f;
		zombieJumperUnitType.HitDuration = 0.2f;
		zombieJumperUnitType.MoveVelocity = 54f;
		zombieJumperUnitType.AirControl = 0.2f;
		zombieJumperUnitType.StartHitPoints = 12f;
		zombieJumperUnitType.FallSpeedFactor = 0.4f;
		zombieJumperUnitType.UnitJumpType = new UnitJumpType(5f, null, null);
		zombieJumperUnitType.StartHitPoints = 35f;
		gangster1UnitType = gangsterModelUnitType.Clone("Gangster 1");
		gangster1UnitType.UnitAISpawnType = new UnitAISpawnType(3f, 1.4f, 0.5f);
		gangster1UnitType.UnitAllianceType = gangsterAllianceType;
		gangster1UnitType.DefaultUnitControllerTypeId = UnitControllerTypeId.GANGSTER;
		gangster1UnitType.PrefabPath = "Prefabs/Characters/Gangster1/Gangster1";
		gangster1UnitType.HitDuration = 0.4f;
		gangster1UnitType.MoveVelocity = 30f;
		gangster1UnitType.MaxSpeed = 3.5f;
		gangster1UnitType.UnitJumpType = new UnitJumpType(10f, vinnieStopRunningLandingSound, vinnieJumpSound);
		gangster1UnitType.StartHitPoints = 30f;
		gangster1UnitType.DefaultWeaponType = revolver38WeaponType;
		gangster1UnitType.StandardWeapons = new WeaponType[10] { revolver38WeaponType, gangsterPistolWeaponType, gangsterMagnumWeaponType, gangsterLuparaWeaponType, gangsterShotgunWeaponType, gangsterTommyGunWeaponType, gangsterMaximGunWeaponType, gangsterFlameThrowerWeaponType, gangsterTeslaCoilWeaponType, gangsterBazookaWeaponType };
		gangster1UnitType.ThrowableWeapons = new ProjectileWeaponType[3] { gangsterGrenadeWeaponType, molotovWeaponType, gangsterGasGrenadeWeaponType };
		gangster1UnitType.DefaultThrowableWeaponType = gangsterGrenadeWeaponType;
		gangster1UnitType.HasInfiniteAmmo = true;
		gangster1UnitType.UnitDamageTakenQuoteTypes = gangsterDamageTakenQuotes;
		gangster1UnitType.UnitDeathQuoteTypes = gangsterDeathQuotes;
		gangster1UnitType.UnitAlertQuoteTypes = gangsterSpawnQuotes;
		gangster2UnitType = gangster1UnitType.Clone("Gangster 2");
		gangster2UnitType.UnitAISpawnType = new UnitAISpawnType(3.4f, 1.5f, 0.5f);
		gangster2UnitType.PrefabPath = "Prefabs/Characters/Gangster2/Gangster2";
		gangster2UnitType.DefaultWeaponType = gangsterPistolWeaponType;
	}

	private static void InitUnitTypes2()
	{
		zombiePaulieUnitType = zombieRegularUnitType.Clone("Zombie Paulie");
		zombiePaulieUnitType.PrefabPath = "Prefabs/Characters/ZombiePaulie/ZombiePaulie";
		zombieOfficerUnitType = zombieRegularUnitType.Clone("Zombie Officer");
		zombieOfficerUnitType.PrefabPath = "Prefabs/Characters/ZombieOfficer/ZombieOfficer";
		zombieSailorUnitType = zombieRegularUnitType.Clone("Zombie Sailor");
		zombieSailorUnitType.PrefabPath = "Prefabs/Characters/ZombieSailor/ZombieSailor";
		zombieGunUnitType = zombieCopUnitType.Clone("Zombie Gun");
		zombieGunUnitType.UnitAISpawnType = new UnitAISpawnType(3f, 1.5f, 0.2f);
		zombieGunUnitType.PrefabPath = "Prefabs/Characters/ZombieGun/ZombieGun";
		zombieGunUnitType.VisibleWidth = 1.5f;
		zombieGunUnitType.CanMoveWhileAttacking = true;
		zombieGunUnitType.AlwaysAttacksWhileMoving = true;
		zombieGunUnitType.AnimationVariations = 1;
		zombieGunUnitType.HasFallAnimationParameter = true;
		zombieGunUnitType.HasLandAnimationParameter = true;
		zombieGunUnitType.KickWeaponType = zombieAttack;
		zombieGunUnitType.StandardWeapons = new WeaponType[1] { zombieCopGunAttack };
		zombieGunUnitType.WeaponParentNameInPrefab = "RightArmLow";
		zombieBurpingUnitType = zombieRegularUnitType.Clone("Zombie Burping Lady");
		zombieBurpingUnitType.UnitAISpawnType = new UnitAISpawnType(2.5f, 1.5f, 0.1f);
		zombieBurpingUnitType.StartHitPoints = 100f;
		zombieBurpingUnitType.PrefabPath = "Prefabs/Characters/ZombieBurping/ZombieBurping";
		zombieBurpingUnitType.IsMale = false;
		zombieBurpingUnitType.CanMoveWhileAttacking = true;
		zombieBurpingUnitType.BelongsInKitchen = true;
		zombieBurpingUnitType.AlwaysAttacksWhileMoving = false;
		zombieBurpingUnitType.AlwaysAttackWhenAnimatorSaysSo = true;
		zombieBurpingUnitType.AnimationVariations = 1;
		zombieBurpingUnitType.HasFallAnimationParameter = true;
		zombieBurpingUnitType.HasLandAnimationParameter = true;
		zombieBurpingUnitType.KickWeaponType = null;
		zombieBurpingUnitType.StandardWeapons = new WeaponType[1] { zombieBurpingAttack };
		zombieBurpingUnitType.WeaponParentNameInPrefab = "TorsoChest";
		zombieBurpingUnitWithoutHeadType = zombieBurpingUnitType.Clone("Zombie Burping Lady without head");
		zombieBurpingUnitWithoutHeadType.MaxSpeed = 3f;
		zombieBurpingUnitWithoutHeadType.MoveVelocity = 36f;
		zombieBurpingUnitWithoutHeadType.HitDuration = 0f;
		zombieBurpingUnitWithoutHeadType.HitSpeedFactor = 1f;
		zombieBurpingUnitWithoutHeadType.SelfDamagePerSecond = 10f;
		zombieBurpingUnitWithoutHeadType.PushedFactor = 1.45f;
		zombieBurpingUnitWithoutHeadType.AlwaysAttacksWhileMoving = true;
		zombieBurpingUnitWithoutHeadType.StandardWeapons = new WeaponType[1] { zombieGasNeckAttack };
		zombieBurpingUnitWithoutHeadType.DefaultWeaponType = zombieGasNeckAttack;
		zombieBurpingUnitWithoutHeadType.CanBeHeadshot = false;
		zombieBurpingUnitWithoutHeadType.IgnoreDamageTypeDeaths = true;
		zombieBurpingUnitWithoutHeadType.DeadZone = 1.8f;
		zombieBurpingUnitWithoutHeadType.UnitJumpType = new UnitJumpType(10f, vinnieStopRunningLandingSound, vinnieJumpSound);
		zombieBurpingUnitType.UnitSecondBehaviour = new UnitSecondBehaviour(0.63f, true, zombieBurpingUnitWithoutHeadType, true);
		fatCookZombieUnitType = defaultZombieUnitType.Clone("Fat Cook");
		fatCookZombieUnitType.UnitAISpawnType = new UnitAISpawnType(2.8f, 1.5f, 0.1f);
		fatCookZombieUnitType.PrefabPath = "Prefabs/Characters/FatCook/FatCook";
		fatCookZombieUnitType.VisibleWidth = 2.4f;
		fatCookZombieUnitType.VisibleHeight = 2.4f;
		fatCookZombieUnitType.IsGutsy = true;
		fatCookZombieUnitType.BelongsInKitchen = true;
		fatCookZombieUnitType.MaxSpeed = 0.85f;
		fatCookZombieUnitType.HitDuration = 0.3f;
		fatCookZombieUnitType.HitSpeedFactor = 1f;
		fatCookZombieUnitType.HitIsFloatParamater = true;
		fatCookZombieUnitType.MoveVelocity = 6f;
		fatCookZombieUnitType.PushedFactor = 0.6f;
		fatCookZombieUnitType.CanMoveWhileAttacking = true;
		fatCookZombieUnitType.HasFallAnimationParameter = true;
		fatCookZombieUnitType.HasLandAnimationParameter = true;
		fatCookZombieUnitType.AlwaysAttacksWhileMoving = true;
		fatCookZombieUnitType.StartHitPoints = 45f;
		UnitType unitType = fatCookZombieUnitType;
		int priority = GetPriority(ESoundPriorityType.SPECIAL_DEATH);
		unitType.DeathSoundType = new SoundType("explosions/ExplosionZombieCook", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		fatCookZombieUnitType.KickWeaponType = butcherAxeSmashWeaponType;
		fatCookZombieUnitType.StandardWeapons = new WeaponType[1] { butcherAxeThrowWeaponType };
		fatCookZombieUnitType.WeaponParentNameInPrefab = "BackArmLow";
		fatCookZombieUnitType.IgnoreDamageTypeDeaths = true;
		fatCookZombieUnitType.DeathBodyPartNames = new string[8] { "Arm", "Foot", "Arm", "Foot", "Meatchunk1", "Meatchunk2", "Meatchunk3", "HeadFatCook" };
		fatCookZombieUnitType.DeathExplosionEffectType = new ExplosionEffectType(null, explosiveDamageType, Vector2.zero, 2.5f, 0.25f, false, 0.8f, 400f, 0f, 25f, 1, 0f, 0f, false, false, false, -1f, true, false, false, new ParticleEffectType("Prefabs/Particles/BloodScreenSpash1", 2f, null, 0f, 0f, 0f, 0.5f));
		fatDockWorkerZombieUnitType = fatCookZombieUnitType.Clone("Fat Dock Worker");
		fatDockWorkerZombieUnitType.StartHitPoints = 50f;
		fatDockWorkerZombieUnitType.PrefabPath = "Prefabs/Characters/FatDockWorker/FatDockWorker";
		fatDockWorkerZombieUnitType.BelongsInKitchen = false;
		fatDockWorkerZombieUnitType.HasFallAnimationParameter = false;
		fatDockWorkerZombieUnitType.HasLandAnimationParameter = false;
		fatDockWorkerZombieUnitType.KickWeaponType = hammerSmashWeaponType;
		fatDockWorkerZombieUnitType.StandardWeapons = new WeaponType[1] { hammerThrowWeaponType };
		fatDockWorkerBarrelZombieUnitType = fatDockWorkerZombieUnitType.Clone("Dock Worker Barrel");
		fatDockWorkerBarrelZombieUnitType.UnitAISpawnType = new UnitAISpawnType(4f, 2f, 0f);
		fatDockWorkerBarrelZombieUnitType.StartHitPoints = 40f;
		fatDockWorkerBarrelZombieUnitType.MaxSpeed = 0f;
		fatDockWorkerBarrelZombieUnitType.KickWeaponType = hammerSmashWeaponType;
		fatDockWorkerBarrelZombieUnitType.StandardWeapons = new WeaponType[1] { barrelThrowWeaponType };
		fatDockWorkerBarrelZombieUnitType.DefaultUnitControllerTypeId = UnitControllerTypeId.AI_NON_MOVING;
		zombieRunner1UnitType = defaultZombieUnitType.Clone("Zombie Runner 1");
		zombieRunner1UnitType.UnitAISpawnType = new UnitAISpawnType(1.8f, 1.8f, 1f);
		zombieRunner1UnitType.PrefabPath = "Prefabs/Characters/ZombieRunner1/ZombieRunner1";
		zombieRunner1UnitType.VisibleWidth = 1.4f;
		zombieRunner1UnitType.VisibleHeight = 2f;
		zombieRunner1UnitType.AnimatorDictatesMovement = true;
		zombieRunner1UnitType.HasFallAnimationParameter = false;
		zombieRunner1UnitType.HasLandAnimationParameter = true;
		zombieRunner1UnitType.AlertRange = 7f;
		zombieRunner1UnitType.MaxSpeed = 4.5f;
		zombieRunner1UnitType.HitDuration = 0.4f;
		zombieRunner1UnitType.MoveVelocity = 54f;
		zombieRunner1UnitType.DeadZone = 1.3f;
		zombieRunner1UnitType.UnitJumpType = new UnitJumpType(10f, vinnieStopRunningLandingSound, vinnieJumpSound);
		zombieRunner1UnitType.StartHitPoints = 35f;
		zombieRunner1UnitType.StandardWeapons = new WeaponType[1] { zombieRunnerAttack };
		zombieRunner1UnitType.WeaponParentNameInPrefab = "TorsoChest";
		zombieRunner2UnitType = zombieRunner1UnitType.Clone("Zombie Runner 2");
		zombieRunner2UnitType.PrefabPath = "Prefabs/Characters/ZombieRunner2/ZombieRunner2";
		zombieRunner3UnitType = zombieRunner1UnitType.Clone("Zombie Runner 3");
		zombieRunner3UnitType.PrefabPath = "Prefabs/Characters/ZombieRunner3/ZombieRunner3";
		zombieRunner3UnitType.IsMale = false;
		zombieChargerUnitType = defaultZombieUnitType.Clone("Zombie Charger");
		zombieChargerUnitType.UnitAISpawnType = new UnitAISpawnType(6f, 2.5f, 0.5f, true, 1);
		zombieChargerUnitType.PrefabPath = "Prefabs/Characters/ZombieCharger/ZombieCharger";
		zombieChargerUnitType.VisibleWidth = 1.4f;
		zombieChargerUnitType.VisibleHeight = 2.4f;
		zombieChargerUnitType.DefaultUnitControllerTypeId = UnitControllerTypeId.CHARGER;
		zombieChargerUnitType.MaxSpeed = 3f;
		zombieChargerUnitType.AnimatorDictatesMovement = true;
		zombieChargerUnitType.HasFallAnimationParameter = false;
		zombieChargerUnitType.HasLandAnimationParameter = true;
		zombieChargerUnitType.HitDuration = 0.1f;
		zombieChargerUnitType.HitSpeedFactor = 0f;
		zombieChargerUnitType.MoveVelocity = 54f;
		zombieChargerUnitType.UnitJumpType = new UnitJumpType(10f, vinnieStopRunningLandingSound, vinnieJumpSound);
		zombieChargerUnitType.StartHitPoints = 75f;
		zombieChargerUnitType.DefaultWeaponType = zombieChargingAttack;
		zombieChargerUnitType.AlwaysAttacksWhileMoving = true;
		zombieChargerUnitType.StandardWeapons = new WeaponType[1] { zombieChargingAttack };
		zombieChargerUnitType.WeaponParentNameInPrefab = "Goon1Full";
		zombieChargerUnitType.HasHordeBehaviour = false;
		zombieChargerUnitType.IsAnnoying = true;
		zombieChargingUnitType = zombieChargerUnitType.Clone("Zombie Charger");
		zombieChargingUnitType.MaxSpeed = 7f;
		zombieChargingUnitType.MoveVelocity = 60f;
		zombieChargingUnitType.HitDuration = 0f;
		zombieChargingUnitType.PushRecoveryRate = 11f;
		UnitType unitType2 = zombieChargingUnitType;
		priority = GetPriority(ESoundPriorityType.LANDING_FOOTSTEPS_MORE_IMPORTANT);
		unitType2.FootstepSoundType = new SoundType("characters/zombies/ZombieChargerFootstep", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		zombieChargingUnitType.DefaultWeaponType = zombieChargingAttack;
		zombieChargingUnitType.AlwaysAttacksWhileMoving = true;
		zombieChargingUnitType.StandardWeapons = new WeaponType[1] { zombieChargingAttack };
	}

	private static void InitUnitTypes3()
	{
		gangster3UnitType = gangster1UnitType.Clone("Gangster 3");
		gangster3UnitType.UnitAISpawnType = new UnitAISpawnType(4.4f, 1.7f, 0.5f);
		gangster3UnitType.PrefabPath = "Prefabs/Characters/Gangster3/Gangster3";
		gangster3UnitType.DefaultWeaponType = gangsterLuparaWeaponType;
		gangster4UnitType = gangster1UnitType.Clone("Gangster 4");
		gangster4UnitType.UnitAISpawnType = new UnitAISpawnType(4.4f, 2f, 0.5f);
		gangster4UnitType.PrefabPath = "Prefabs/Characters/Gangster4/Gangster4";
		gangster4UnitType.DefaultWeaponType = gangsterShotgunWeaponType;
		gangster5UnitType = gangster1UnitType.Clone("Gangster 5");
		gangster5UnitType.UnitAISpawnType = new UnitAISpawnType(5f, 2f, 0.5f);
		gangster5UnitType.PrefabPath = "Prefabs/Characters/Gangster5/Gangster5";
		gangster5UnitType.DefaultWeaponType = gangsterTommyGunWeaponType;
		gangster6UnitType = gangster1UnitType.Clone("Gangster 6");
		gangster6UnitType.UnitAISpawnType = new UnitAISpawnType(4f, 1.7f, 0.5f);
		gangster6UnitType.PrefabPath = "Prefabs/Characters/Gangster6/Gangster6";
		gangster6UnitType.DefaultWeaponType = gangsterMagnumWeaponType;
		mobBotUnitType = gangster1UnitType.Clone("Mob Bot");
		mobBotUnitType.UnitAISpawnType = new UnitAISpawnType(8f, 0f, 0.5f, false);
		mobBotUnitType.StartHitPoints = 45f;
		mobBotUnitType.CanBeHeadshot = false;
		mobBotUnitType.PrefabPath = "Prefabs/Characters/theMobBot/theMobBot";
		mobBotUnitType.DefaultWeaponType = gangsterMaximGunWeaponType;
		mobBotUnitType.UnitKillQuoteTypes = null;
		mobBotUnitType.UnitDamageTakenQuoteTypes = null;
		mobBotUnitType.UnitDeathQuoteTypes = null;
		gangsterBossUnitType = gangster6UnitType.Clone("Gangster Boss");
		gangsterBossUnitType.UnitAISpawnType = null;
		gangsterBossUnitType.PrefabPath = "Prefabs/Characters/BonninoBoss/BonninoBoss";
		gangsterBossUnitType.DefaultWeaponType = gangsterBossTommyGunWeaponType;
		gangsterBossUnitType.StartHitPoints = 500f;
		gangsterBossUnitType.MoveVelocity = 60f;
		gangsterBossUnitType.MaxSpeed = 4.1f;
		gangsterBossUnitType.PushRecoveryRate = 10f;
		gangsterBossUnitType.PushedFactor = 0.8f;
		gangsterBossUnitType.DefaultUnitControllerTypeId = UnitControllerTypeId.GANGSTER_BOSS;
		gangsterBossUnitType.UnitJumpType = new UnitJumpType(11f, vinnieStopRunningLandingSound, vinnieJumpSound);
		gangsterBossUnitType.StandardWeapons = new WeaponType[10] { revolver38WeaponType, gangsterPistolWeaponType, gangsterMagnumWeaponType, gangsterLuparaWeaponType, gangsterShotgunWeaponType, gangsterBossTommyGunWeaponType, gangsterMaximGunWeaponType, gangsterFlameThrowerWeaponType, gangsterTeslaCoilWeaponType, gangsterBazookaWeaponType };
		gangsterBossUnitType.UnitUIType = new UnitUIType("Prefabs/UI/BossUI", "SonnyHealthbarPic", "SonnyHealthbarPicDead", new HealthBarType(600, 20, true, 0, true));
		gangsterBossUnitType.UnitDeathQuoteTypes = gangsterBossDeathQuotes;
		gangsterBossUnitType.UnitKillQuoteTypes = gangsterBossKillQuotes;
		gangsterBossUnitType.UnitDamageTakenQuoteTypes = gangsterBossTakenDamageQuotes;
		scientistUnitType = gangster6UnitType.Clone("Scientist");
		scientistUnitType.UnitAISpawnType = null;
		scientistUnitType.PrefabPath = "Prefabs/Characters/Scientist/Scientist";
		scientistUnitType.UnitAllianceType = zombieAllianceType;
		scientistUnitType.DefaultWeaponType = gangsterTommyGunWeaponType;
		scientistUnitType.HasArmsAnimationLayer = false;
		scientistUnitType.StartHitPoints = 1000f;
		scientistUnitType.MoveVelocity = 60f;
		scientistUnitType.MaxSpeed = 5f;
		scientistUnitType.DefaultUnitControllerTypeId = UnitControllerTypeId.SCIENTIST;
		scientistUnitType.DefaultWeaponType = revolver38WeaponType;
		scientistUnitType.DefaultThrowableWeaponType = scientistThrowWeaponType;
		scientistUnitType.StandardWeapons = new WeaponType[1] { revolver38WeaponType };
		scientistUnitType.ThrowableWeapons = new ProjectileWeaponType[1] { scientistThrowWeaponType };
		scientistUnitType.RandomUnitQuoteTypes = scientistQuotes;
		scientistUnitType.RandomQuotesIntervalLimits = new Vector2(9999999f, 9999999f);
		scientistUnitType.RandomQuotesStartDelayLimits = new Vector2(9999999f, 9999999f);
		goon1UnitType = defaultEnemyUnitType.Clone("Goon 1");
		goon1UnitType.UnitAISpawnType = new UnitAISpawnType(1.5f, 1.5f, 1f);
		goon1UnitType.UnitAllianceType = gangsterAllianceType;
		goon1UnitType.PrefabPath = "Prefabs/Characters/Goon1/Goon1";
		goon1UnitType.VisibleWidth = 1.5f;
		goon1UnitType.VisibleHeight = 2.3f;
		goon1UnitType.DefaultUnitControllerTypeId = UnitControllerTypeId.AI_GOON;
		goon1UnitType.AnimatorDictatesMovement = true;
		goon1UnitType.HasFallAnimationParameter = true;
		goon1UnitType.HasLandAnimationParameter = true;
		goon1UnitType.AlertRange = 7f;
		goon1UnitType.MaxSpeed = 4.5f;
		goon1UnitType.HitDuration = 0.4f;
		goon1UnitType.PushedFactor = 0.9f;
		goon1UnitType.MoveVelocity = 24f;
		goon1UnitType.PushRecoveryRate = 5f;
		goon1UnitType.HasRunAnimationParameter = true;
		goon1UnitType.FootstepSoundType = new SoundType("characters/footstepsvinnie/footstep0", 1, 2, true, false, 0.5f, default(Vector2), 2.25f, false, GetPriority(ESoundPriorityType.LANDING_FOOTSTEPS));
		goon1UnitType.UnitJumpType = new UnitJumpType(10f, vinnieStopRunningLandingSound, vinnieJumpSound);
		goon1UnitType.StartHitPoints = 25f;
		goon1UnitType.StandardWeapons = new WeaponType[1] { goon1Attack };
		goon1UnitType.WeaponParentNameInPrefab = "HandFront";
		goon1UnitType.UnitDamageTakenQuoteTypes = gangsterDamageTakenQuotes;
		goon1UnitType.UnitDeathQuoteTypes = gangsterDeathQuotes;
		goon1UnitType.UnitAlertQuoteTypes = gangsterSpawnQuotes;
		goon1UnitType.DeadZone = 0.8f;
		goon1UnitType.HasBaseBallBat = true;
		goon2UnitType = goon1UnitType.Clone("Goon 2");
		goon2UnitType.PrefabPath = "Prefabs/Characters/Goon2/Goon2";
		goon2UnitType.StandardWeapons = new WeaponType[1] { goon2Attack };
		goon2UnitType.HasBaseBallBat = false;
		goonWithShieldUnitType = goon1UnitType.Clone("Goon with shield");
		goonWithShieldUnitType.UnitAISpawnType = new UnitAISpawnType(2f, 1.5f, 0.9f);
		goonWithShieldUnitType.PrefabPath = "Prefabs/Characters/Goon3/Goon3";
		goonWithShieldUnitType.MaxSpeed = 2f;
		goonWithShieldUnitType.StartHitPoints = 20f;
		goonWithShieldUnitType.ShieldType = new ShieldType("Prefabs/Characters/Goon3/Goon3Shield", "HandShield", 0.6f, shieldParticleEffectType);
		goonWithShieldUnitType.HasBaseBallBat = false;
		goonWithShieldUnitType.DeadZone = 0.8f;
		soldierFlameThrowerUnitType = gangster5UnitType.Clone("Soldier with flamethrower");
		soldierFlameThrowerUnitType.UnitAllianceType = armyAllianceType;
		soldierFlameThrowerUnitType.PrefabPath = "Prefabs/Characters/Soldier/Soldier";
		soldierFlameThrowerUnitType.DefaultWeaponType = gangsterFlameThrowerWeaponType;
		soldierFlameThrowerUnitType.MaxSpeed = 4f;
		soldierFlameThrowerUnitType.DefaultThrowableWeaponType = gangsterGasGrenadeWeaponType;
		soldierFlameThrowerUnitType.InvulnerableToGas = true;
		soldierFlameThrowerUnitType.UnitBodyArmorType = new UnitBodyArmorType("Hat", null, "ricochet", shieldParticleEffectType, false, true);
		soldierFlameThrowerUnitType.UnitAlertQuoteTypes = null;
		soldierFlameThrowerUnitType.UnitDeathQuoteTypes = null;
		soldierFlameThrowerUnitType.UnitDamageTakenQuoteTypes = soldierDamageTakenQuotes;
		soldierFlameThrowerUnitType.RandomUnitQuoteTypes = new UnitQuoteType[5]
		{
			new UnitQuoteType(QuoteSound("Characters/Soldiers/DropEmBoys")),
			new UnitQuoteType(QuoteSound("Characters/Soldiers/GiveEmHellBoys")),
			new UnitQuoteType(QuoteSound("Characters/Soldiers/ICantSeeAnythingWithThisMask")),
			new UnitQuoteType(QuoteSound("Characters/Soldiers/MyEyeholesAreFoggingUp")),
			new UnitQuoteType(QuoteSound("Characters/Soldiers/Breathing", 0.6f), 10f, null, null, null, 0.8f, true)
		};
		soldierFlameThrowerUnitType.RandomQuotesStartDelayLimits = new Vector2(2f, 12f);
		soldierFlameThrowerUnitType.RandomQuotesIntervalLimits = new Vector2(16f, 24f);
		soldierMaximGunUnitType = soldierFlameThrowerUnitType.Clone("Soldier with maximgun");
		soldierMaximGunUnitType.DefaultWeaponType = gangsterMaximGunWeaponType;
		soldierMaximGunUnitType.DefaultThrowableWeaponType = null;
		soldierPistolUnitType = soldierFlameThrowerUnitType.Clone("Soldier with Pistol");
		soldierPistolUnitType.DefaultWeaponType = gangsterPistolWeaponType;
		soldierTommygunUnitType = soldierFlameThrowerUnitType.Clone("Soldier with tommygun");
		soldierTommygunUnitType.DefaultWeaponType = gangsterTommyGunWeaponType;
		soldierTommygunUnitType.DefaultThrowableWeaponType = null;
		soldierBazookaUnitType = soldierFlameThrowerUnitType.Clone("Soldier with bazooka");
		soldierBazookaUnitType.DefaultWeaponType = gangsterBazookaWeaponType;
		soldierBazookaUnitType.DefaultThrowableWeaponType = null;
		soldierBazookaUnitType.UnitAISpawnType = new UnitAISpawnType(5.5f, 2.5f, 0.5f, false);
		ratUnitType = defaultZombieUnitType.Clone("Zombie Rat");
		ratUnitType.UnitAISpawnType = new UnitAISpawnType(1f, 1f, 1f);
		UnitType unitType = ratUnitType;
		int priority = GetPriority(ESoundPriorityType.NORMAL_SPAWN);
		unitType.SpawnSoundType = new SoundType("characters/zombies/RatSpawnSqueak", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		ratUnitType.PrefabPath = "Prefabs/Characters/ZombieRat/ZombieRat";
		ratUnitType.VisibleWidth = 2.7f;
		ratUnitType.VisibleHeight = 2f;
		ratUnitType.IsRat = true;
		ratUnitType.MaxSpeed = 5f;
		ratUnitType.HitDuration = 0.3f;
		ratUnitType.MoveVelocity = 20f;
		ratUnitType.StartHitPoints = 40f;
		UnitType unitType2 = ratUnitType;
		priority = GetPriority(ESoundPriorityType.NORMAL_DEATH);
		unitType2.DeathSoundType = new SoundType("characters/zombies/RatMoan1", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		ratUnitType.WeaponParentNameInPrefab = "TorsoChest";
		ratUnitType.CanMoveWhileAttacking = true;
		ratUnitType.StandardWeapons = new WeaponType[1] { nullTorsoAttack };
		ratUnitType.AnimatorDictatesMovement = true;
		ratUnitType.HasFallAnimationParameter = true;
		ratUnitType.HasLandAnimationParameter = true;
		ratUnitType.AlwaysAttackWhenAnimatorSaysSo = true;
		ratUnitType.KickWeaponType = ratAttack;
		ratUnitType.InvulnerableToFire = false;
		ratUnitType.HasImmuneAnimationParameter = true;
		ratUnitType.InvulnerableToGas = true;
		ratUnitType.FallSpeedFactor = 1.4f;
		ratUnitType.CanRecoverDuringKickback = false;
		ratUnitType.PushRecoveryRate = 20f;
		ratUnitType.DeathBodyPartNames = new string[8] { "Meatchunk1", "Meatchunk2", "Meatchunk3", "RatBone01", "RatBone02", "RatBone03", "RatHead", "RatBone01" };
		ratUnitType.UnitJumpType = new UnitJumpType(12f, null, null);
		ratJumperUnitType = ratUnitType.Clone("Zombie Jumper Rat");
		ratJumperUnitType.UnitAISpawnType = new UnitAISpawnType(2.5f, 1.5f, 1f);
		ratJumperUnitType.PrefabPath = "Prefabs/Characters/ZombieRatJumper/ZombieRatJumper";
		ratJumperUnitType.VisibleWidth = 2.16f;
		ratJumperUnitType.VisibleHeight = 1.4f;
		ratJumperUnitType.MaxSpeed = 4f;
		ratJumperUnitType.HitDuration = 0.3f;
		ratJumperUnitType.MoveVelocity = 24f;
		ratJumperUnitType.StartHitPoints = 15f;
		ratJumperUnitType.CanMoveWhileAttacking = true;
		ratJumperUnitType.AlwaysAttackWhenAnimatorSaysSo = true;
		ratJumperUnitType.StandardWeapons = new WeaponType[1] { ratJumpAttack };
		ratJumperUnitType.KickWeaponType = smallRatAttack;
		ratJumperUnitType.FallSpeedFactor = 1.4f;
		ratJumperUnitType.DeathBodyPartScale = 0.5f;
		ratJumperJumpingUnitType = ratJumperUnitType.Clone("Zombie Jumper Rat");
		ratJumperJumpingUnitType.MaxSpeed = 8f;
		ratJumpAttack.AIInformation.ChangeUnitType = ratJumperJumpingUnitType;
		ratSpitterUnitType = ratUnitType.Clone("Zombie Spitter Rat");
		ratSpitterUnitType.UnitAISpawnType = new UnitAISpawnType(3.75f, 1.5f, 1f);
		ratSpitterUnitType.PrefabPath = "Prefabs/Characters/ZombieRatSpitter/ZombieRatSpitter";
		ratSpitterUnitType.VisibleWidth = 3.3f;
		ratSpitterUnitType.VisibleHeight = 2.35f;
		ratSpitterUnitType.MaxSpeed = 2.5f;
		ratSpitterUnitType.MoveVelocity = 20f;
		ratSpitterUnitType.StartHitPoints = 50f;
		ratSpitterUnitType.AlwaysAttackWhenAnimatorSaysSo = true;
		ratSpitterUnitType.StandardWeapons = new WeaponType[1] { ratSpitWeaponType };
		ratBossUnitType = ratJumperUnitType.Clone("Zombie Rat Boss");
		ratBossUnitType.UnitAISpawnType = new UnitAISpawnType(0f, 0f, 0f, false);
		ratBossUnitType.DefaultUnitControllerTypeId = UnitControllerTypeId.RAT_BOSS;
		ratBossUnitType.IgnoresOneWayColliders = false;
		ratBossUnitType.PrefabPath = "Prefabs/Characters/ZombieRatBoss/ZombieRatBoss";
		ratBossUnitType.WeaponParentNameInPrefab = "ZombieRatFull";
		UnitType unitType3 = ratBossUnitType;
		priority = GetPriority(ESoundPriorityType.LANDING_FOOTSTEPS_MORE_IMPORTANT);
		unitType3.FootstepSoundType = new SoundType("characters/zombies/RatBossFootstep", 1, 1, true, false, 1f, default(Vector2), 11f, false, priority);
		ratBossUnitType.HasRunAnimationParameter = true;
		ratBossUnitType.MaxSpeed = 5f;
		ratBossUnitType.MoveVelocity = 50f;
		ratBossUnitType.AirControl = 1f;
		ratBossUnitType.CanBeHeadshot = false;
		ratBossUnitType.StartHitPoints = 700f;
		ratBossUnitType.HitSpeedFactor = 1f;
		ratBossUnitType.HitDuration = 0f;
		ratBossUnitType.PushedFactor = 0f;
		ratBossUnitType.AlwaysAttackWhenAnimatorSaysSo = true;
		ratBossUnitType.KickWeaponType = ratBossAttack;
		ratBossUnitType.StandardWeapons = new WeaponType[4] { ratBossJumpAttack, ratBossSpitWeaponType, ratBossSpit2WeaponType, ratBossVomitWeaponType };
		ratBossUnitType.InstantWeaponSwitch = true;
		UnitType unitType4 = ratBossUnitType;
		priority = GetPriority(ESoundPriorityType.LANDING_FOOTSTEPS_MORE_IMPORTANT);
		unitType4.UnitJumpType = new UnitJumpType(14f, new SoundType("characters/zombies/RatBossLands", 1, 1, true, false, 1f, default(Vector2), 11f, false, priority), null);
		ratBossUnitType.UnitUIType = new UnitUIType("Prefabs/UI/BossUI", "RatBossHealthbarPic", "RatBossHealthbarPicDead", new HealthBarType(600, 20, false, 0, true));
		ratBossUnitType.LandingCausesShake = true;
		ratBossUnitType.KeepUnitAfterDeath = true;
		ratBossUnitType.HasHordeBehaviour = false;
		ratBossUnitType.HasExternalColliders = true;
		ratBossIgnoreOneWayUnitType = ratBossUnitType.Clone("Zombie Rat Boss");
		ratBossIgnoreOneWayUnitType.IgnoresOneWayColliders = true;
		debugUnitType = vinnieUnitType.Clone("Debug");
		debugUnitType.UnitAllianceType = heroAllianceType;
		debugUnitType.HasArmsAnimationLayer = false;
		debugUnitType.HitSpeedFactor = 0f;
		debugUnitType.HitDuration = 0.3f;
		debugUnitType.UnitCrouchType = null;
		debugUnitType.StartHitPoints = 11f;
		debugUnitType.DamageReductionTime = -1f;
		debugUnitType.ExplosiveDamageFactor = 1f;
		debugUnitType.DefaultThrowableWeaponType = null;
		debugUnitType.DefaultWeaponType = debugAttack;
		debugUnitType.WeaponsStartLocked = false;
		debugUnitType.StandardWeapons = new WeaponType[1] { debugAttack };
		debugUnitType.UnitUIType = null;
		debugUnitType.WeaponParentNameInPrefab = "Offset";
		debugUnitType.HasHordeBehaviour = true;
		debugUnitType.DeathSoundType = null;
		debugUnitType.UnitKillQuoteTypes = null;
		debugUnitType.UnitAlertQuoteTypes = null;
		debugUnitType.UnitCannoliQuoteTypes = null;
		debugUnitType.UnitDeathQuoteTypes = null;
		debugUnitType.AffectedByCheats = false;
	}

	public static UnitType UnitTypeId2Object(UnitTypeId unitTypeid)
	{
		switch (unitTypeid)
		{
		case UnitTypeId.DEBUG:
			return debugUnitType;
		case UnitTypeId.VINNIE:
			return vinnieUnitType;
		case UnitTypeId.ZOMBIE_PAULIE:
			return zombiePaulieUnitType;
		case UnitTypeId.ZOMBIE_COP1:
			return zombieCopUnitType;
		case UnitTypeId.FAT_COOK:
			return fatCookZombieUnitType;
		case UnitTypeId.ZOMBIE_CRAWLER:
			return zombieCrawlerUnitType;
		case UnitTypeId.ZOMBIE_RUNNER_1:
			return zombieRunner1UnitType;
		case UnitTypeId.ZOMBIE_RUNNER_2:
			return zombieRunner2UnitType;
		case UnitTypeId.ZOMBIE_RUNNER_3:
			return zombieRunner3UnitType;
		case UnitTypeId.ZOMBIE_OFFICER:
			return zombieOfficerUnitType;
		case UnitTypeId.ZOMBIE_REGULAR:
			return zombieRegularUnitType;
		case UnitTypeId.GANGSTER1:
			return gangster1UnitType;
		case UnitTypeId.GANGSTER2:
			return gangster2UnitType;
		case UnitTypeId.GANGSTER3:
			return gangster3UnitType;
		case UnitTypeId.GANGSTER4:
			return gangster4UnitType;
		case UnitTypeId.GANGSTER5:
			return gangster5UnitType;
		case UnitTypeId.GANGSTER6:
			return gangster6UnitType;
		case UnitTypeId.GANGSTER_BOSS:
			return gangsterBossUnitType;
		case UnitTypeId.ZOMBIE_STRIPPER:
			return zombieStripperUnitType;
		case UnitTypeId.ZOMBIE_COP_GUN:
			return zombieGunUnitType;
		case UnitTypeId.GOON1:
			return goon1UnitType;
		case UnitTypeId.GOON2:
			return goon2UnitType;
		case UnitTypeId.GOON_WITH_SHIELD:
			return goonWithShieldUnitType;
		case UnitTypeId.JUMPING_RAT:
			return ratJumperUnitType;
		case UnitTypeId.ZOMBIE_BURPING:
			return zombieBurpingUnitType;
		case UnitTypeId.ZOMBIE_SAILOR:
			return zombieSailorUnitType;
		case UnitTypeId.ZOMBIE_SOLDIER:
			return zombieSoldierUnitType;
		case UnitTypeId.DOCK_WORKER_BARREL:
			return fatDockWorkerBarrelZombieUnitType;
		case UnitTypeId.ZOMBIE_CHARGER:
			return zombieChargerUnitType;
		case UnitTypeId.ZOMBIE_FLOATER:
			return zombieFloaterUnitType;
		case UnitTypeId.ZOMBIE_JUMPER:
			return zombieJumperUnitType;
		case UnitTypeId.SCIENTIST:
			return scientistUnitType;
		case UnitTypeId.SPITTING_RAT:
			return ratSpitterUnitType;
		case UnitTypeId.FRIENDLY_FRANKIE:
			return friendlyFrankieUnitType;
		case UnitTypeId.SOLDIER_FLAMETHROWER:
			return soldierFlameThrowerUnitType;
		case UnitTypeId.SOLDIER_MAXIMGUN:
			return soldierMaximGunUnitType;
		case UnitTypeId.SOLDIER_PISTOL:
			return soldierPistolUnitType;
		case UnitTypeId.SOLDIER_TOMMYGUN:
			return soldierTommygunUnitType;
		case UnitTypeId.EVIL_FRANKIE_IN_ZEPPELIN:
			return evilFrankieInZeppelinUnitType;
		case UnitTypeId.SOLDIER_BAZOOKA:
			return soldierBazookaUnitType;
		case UnitTypeId.PAULIE:
			return paulieUnitType;
		case UnitTypeId.SALVATORE:
			return salvatoreUnitType;
		case UnitTypeId.VITO:
			return vitoUnitType;
		case UnitTypeId.RAT:
			return ratUnitType;
		case UnitTypeId.RAT_BOSS:
			return ratBossUnitType;
		case UnitTypeId.ZOMBIE_WITH_SANDWICHBOARD:
			return zombieSandwichBoardUnitType;
		case UnitTypeId.EVIL_FRANKIE_ON_FLOOR:
			return evilFrankieOnFloorUnitType;
		case UnitTypeId.MOB_TROOPER:
			return mobTrooperUnitType;
		case UnitTypeId.VINDICATOR:
			return vindicatorUnitType;
		case UnitTypeId.RAMBOLI:
			return ramboliUnitType;
		case UnitTypeId.THE_INFORMANT:
			return theInformantUnitType;
		case UnitTypeId.MR_BELLUCCIO:
			return mrBelluccioUnitType;
		case UnitTypeId.RUSTY:
			return rustyUnitType;
		case UnitTypeId.DAISY_CANNOLI:
			return daisyCannoliUnitType;
		case UnitTypeId.SONNY:
			return sonnyUnitType;
		case UnitTypeId.FRANKIE:
			return frankieUnitType;
		case UnitTypeId.MOB_BOT:
			return mobBotUnitType;
		default:
			Debug.LogError("Could not find Unit Type with ID " + unitTypeid);
			return null;
		}
	}

	public static UnitType GetNewOutOfScreenUnitType(UnitType baseUnitType)
	{
		UnitType unitType = baseUnitType.Clone(baseUnitType.Name);
		unitType.HitSpeedFactor = 1f;
		unitType.AllowInstantAirFlip = false;
		unitType.MaxSpeed = 6f;
		unitType.MoveVelocity = 100f;
		unitType.AirControl = 0.7f;
		unitType.PushedFactor = Mathf.Min(0.7f, unitType.PushedFactor);
		unitType.PushRecoveryRate = Mathf.Max(10f, unitType.PushRecoveryRate);
		unitType.DamageReductionTime = Mathf.Max(2f, unitType.DamageReductionTime);
		return unitType;
	}

	public static UnitType GetNewVersusUnitType(UnitType baseUnitType)
	{
		UnitType unitType = baseUnitType.Clone(baseUnitType.Name);
		unitType.ExplosiveDamageFactor = 0.75f;
		unitType.DamageReductionTime = -1f;
		unitType.UnitAllianceType = heroVersusAllianceType;
		unitType.StartHitPoints = 75f;
		unitType.CanBeHeadshot = true;
		UnitJumpType unitJumpType = baseUnitType.UnitJumpType;
		unitType.UnitJumpType = new UnitJumpType(14f, unitJumpType.LandSoundType, unitJumpType.JumpSoundType);
		unitType.IsStunnedByElectricity = false;
		unitType.StandardWeapons = new WeaponType[9] { pistolWeaponType, luparaWeaponType, tommyGunWeaponType, magnumWeaponType, shotgunWeaponType, flameThrowerWeaponType, bazookaWeaponType, maximGunWeaponType, teslaCoilWeaponType };
		unitType.ThrowableWeapons = new ProjectileWeaponType[2] { versusGrenadeWeaponType, versusMolotovWeaponType };
		return unitType;
	}

	public static UnitType GetNewVersusAIUnitType(UnitType baseUnitType)
	{
		UnitType unitType = baseUnitType.Clone(baseUnitType.Name);
		unitType.DefaultUnitControllerTypeId = UnitControllerTypeId.VERSUS_AI;
		unitType.AllowInstantAirFlip = false;
		unitType.AffectedByCheats = false;
		return unitType;
	}

	private static void InitHeroTypes()
	{
		vinnieHeroType = new HeroType(vinnieUnitType, 0, true);
		paulieHeroType = new HeroType(paulieUnitType, 1, true);
		salvatoreHeroType = new HeroType(salvatoreUnitType, 2, true);
		vitoHeroType = new HeroType(vitoUnitType, 3, true);
		mobTrooperHeroType = new HeroType(mobTrooperUnitType, 4, true);
		vindicatorHeroType = new HeroType(vindicatorUnitType, 5, true);
		ramboliHeroType = new HeroType(ramboliUnitType, 6, true);
		theInformantHeroType = new HeroType(theInformantUnitType, 7, true);
		mrBelluccioHeroType = new HeroType(mrBelluccioUnitType, 8, true, false);
		rustyHeroType = new HeroType(rustyUnitType, 9, true, false);
		daisyCannoliHeroType = new HeroType(daisyCannoliUnitType, 10, true);
		sonnyHeroType = new HeroType(sonnyUnitType, 11, true, false);
		frankieHeroType = new HeroType(frankieUnitType, 12, true, false);
		doughboyHeroType = new HeroType(doughboyUnitType, 13, true, false);
		mobCopHeroType = new HeroType(mobCopUnitType, 14, true);
		friendlyFrankieHeroType = new HeroType(friendlyFrankieUnitType, 15, false);
		heroTypes = new HeroType[15]
		{
			vinnieHeroType, paulieHeroType, salvatoreHeroType, vitoHeroType, mobTrooperHeroType, vindicatorHeroType, ramboliHeroType, theInformantHeroType, mrBelluccioHeroType, rustyHeroType,
			daisyCannoliHeroType, sonnyHeroType, frankieHeroType, doughboyHeroType, mobCopHeroType
		};
		versusHeroTypes = new HeroType[heroTypes.Length];
		for (int i = 0; i < versusHeroTypes.Length; i++)
		{
			HeroType heroType = heroTypes[i];
			versusHeroTypes[i] = new HeroType(GetNewVersusUnitType(heroType.UnitType), heroType.HeroIndex, heroType.CanBePlayerControlled, heroType.CanBeSelectedInCampaign);
		}
		versusAIHeroTypes = new HeroType[versusHeroTypes.Length];
		for (int j = 0; j < versusAIHeroTypes.Length; j++)
		{
			HeroType heroType2 = versusHeroTypes[j];
			versusAIHeroTypes[j] = new HeroType(GetNewVersusAIUnitType(heroType2.UnitType), heroType2.HeroIndex, false, false);
		}
	}

	public static DestructableType DestructableTypeId2Object(DestructableTypeId destructableTypeId)
	{
		switch (destructableTypeId)
		{
		case DestructableTypeId.OIL_BARREL:
			return destructableOilBarrelType;
		case DestructableTypeId.CAR_1:
			return destructableCar1Type;
		case DestructableTypeId.DOOR:
			return destructableDoorType;
		case DestructableTypeId.CRATE:
			return destructableCrateType;
		case DestructableTypeId.COLORED_BOTTLE:
			return destructableColoredBottleType;
		case DestructableTypeId.WHITE_BOTTLE:
			return destructableWhiteBottleType;
		case DestructableTypeId.BAR_WINDOW:
			return destructableBarWindowType;
		case DestructableTypeId.OUTSIDE_WINDOW:
			return destructableOutsideWindowType;
		case DestructableTypeId.LADDER:
			return destructableLadderType;
		case DestructableTypeId.HEAD_LIGHT_FRONT:
			return destructableHeadLightFront;
		case DestructableTypeId.HEAD_LIGHT_BACK:
			return destructableHeadLightBack;
		case DestructableTypeId.TAIL_LIGHT:
			return destructableTailLight;
		case DestructableTypeId.CAR_WINDOW_FRONT:
			return destructableCarWindowFront;
		case DestructableTypeId.CAR_WINDOW_SIDE:
			return destructableCarWindowSide;
		case DestructableTypeId.METAL_LADDER:
			return destructableMetalLadderType;
		case DestructableTypeId.ROUND_FENCE_WOOD:
			return destructableRoundFenceWoodType;
		case DestructableTypeId.BALLOON:
			return destructableBalloon;
		case DestructableTypeId.ROLLING_BARREL:
			return rollingBarrelType;
		case DestructableTypeId.WEAK_DOOR:
			return destructableWeakDoorType;
		case DestructableTypeId.WHEELBARROW:
			return destructableWheelBarrowType;
		case DestructableTypeId.LAND_MINE:
			return destructableLandMineType;
		case DestructableTypeId.ZEPPELIN_ARMOR:
			return destructableZeppelinArmor;
		case DestructableTypeId.WATCH_TOWER_ROOF:
			return destructableWatchTowerRoof;
		case DestructableTypeId.ROOF_WINDOW:
			return destructableRoofWindowType;
		case DestructableTypeId.WEAK_WOODEN_BARRICADE:
			return destructableWeakWoodenBarricade;
		case DestructableTypeId.WATCH_TOWER_SIDE_PLANK:
			return destructableWatchTowerSidePlank;
		case DestructableTypeId.ZEPPELIN_BOMB:
			return destructableZeppelinBomb;
		default:
			Debug.LogError("Could not find Destructable Type with ID " + destructableTypeId);
			return null;
		}
	}

	public static void InitDestructableTypes()
	{
		destructableOilBarrelType = new DestructableType(14f, barrelExplosionEffectType, Vector2.zero, true, false, null, null, null, true, false, false, false, false, 0f, null, null, null, 1f, null, "FireEffect");
		ParticleEffectType aboutToBeDestroyedEffect = molotovParticleEffectType;
		destructableCar1Type = new DestructableType(30f, carExplosionEffectType, Vector2.zero, true, false, null, null, shieldParticleEffectType, true, false, false, false, false, 180f, null, null, null, 1.2f, aboutToBeDestroyedEffect, null, 10, 0.7f, false, true);
		Vector2 impactShakeDirection = new Vector2(0.025f, 0f);
		SoundType destructionSoundType = kickingInDoorSoundType;
		int priority = GetPriority(ESoundPriorityType.MELEE_IMPACTS);
		destructableDoorType = new DestructableType(15f, null, impactShakeDirection, true, false, destructionSoundType, new SoundType("props/TrapDoor", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, false, false, false, false, false, 0f, null, new ExplodingPartsType("Prefabs/Props/DoorPieces/DoorPiece", false, 20, new Vector2(0f, 10f), new Vector2(-4f, 4f), new Vector2(-10f, 10f), new Vector2(-10f, 10f), new Vector2(-20f, 20f), ExplodingPartsType.PartsSpawnPattern.VERTICAL_LINE));
		destructableWeakDoorType = destructableDoorType.Clone();
		destructableWeakDoorType.StartHitPoints = 5f;
		Vector2 impactShakeDirection2 = new Vector2(0.025f, 0f);
		SoundType destructionSoundType2 = kickingInDoorSoundType;
		priority = GetPriority(ESoundPriorityType.MELEE_IMPACTS);
		destructableCrateType = new DestructableType(8f, null, impactShakeDirection2, true, false, destructionSoundType2, new SoundType("props/TrapDoor", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, true, false, false, false, false, 0f, null, new ExplodingPartsType("Prefabs/Props/CratePieces/CratePiece", false, 15, new Vector2(0f, 4f), new Vector2(-5f, 5f), new Vector2(-2f, 5f), new Vector2(-10f, 10f), new Vector2(-20f, 20f), ExplodingPartsType.PartsSpawnPattern.CIRCLE));
		ExplodingPartsType explodingPartsType = new ExplodingPartsType("Prefabs/Props/CratePieces/CratePiece", false, 15, new Vector2(0f, 4f), new Vector2(-5f, 5f), new Vector2(-2f, 5f), new Vector2(-10f, 10f), new Vector2(-20f, 20f), ExplodingPartsType.PartsSpawnPattern.CIRCLE);
		Vector2 impactShakeDirection3 = new Vector2(0.025f, 0f);
		SoundType destructionSoundType3 = kickingInDoorSoundType;
		priority = GetPriority(ESoundPriorityType.MELEE_IMPACTS);
		rollingBarrelType = new DestructableType(5f, null, impactShakeDirection3, true, false, destructionSoundType3, new SoundType("props/TrapDoor", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, true, false, false, false, false, 0f, null, explodingPartsType, null, 0f, null, null, -1, 1f, true);
		Vector2 zero = Vector2.zero;
		priority = GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT);
		destructableColoredBottleType = new DestructableType(1f, null, zero, false, false, new SoundType("glass/BreakingGlass", 0, 5, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, null, false, true, false, false, false, 0f, null, new ExplodingPartsType("Prefabs/Props/Glass/Colored/ColoredGlassShard", false, 8, new Vector2(0f, 10f), new Vector2(-5f, 5f), new Vector2(-2f, 5f), new Vector2(-10f, 10f), new Vector2(-20f, 20f), ExplodingPartsType.PartsSpawnPattern.CIRCLE));
		Vector2 zero2 = Vector2.zero;
		priority = GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT);
		destructableWhiteBottleType = new DestructableType(1f, null, zero2, false, false, new SoundType("glass/BreakingGlass", 0, 5, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, null, false, true, false, false, false, 0f, null, new ExplodingPartsType("Prefabs/Props/Glass/White/GlassShard", false, 8, new Vector2(0f, 10f), new Vector2(-5f, 5f), new Vector2(-2f, 5f), new Vector2(-10f, 10f), new Vector2(-20f, 20f), ExplodingPartsType.PartsSpawnPattern.CIRCLE));
		Vector2 zero3 = Vector2.zero;
		priority = GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT);
		destructableBarWindowType = new DestructableType(1f, null, zero3, false, false, new SoundType("props/GlassWindowSchatter", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, null, false, true, false, false, false, 0f, null, new ExplodingPartsType("Prefabs/Props/Glass/ShatteredWindowHD", true, 1, new Vector2(0f, 0f), new Vector2(-1.5f, 1.5f), new Vector2(-2f, 1f), new Vector2(-1f, 2f), new Vector2(0f, 0f), ExplodingPartsType.PartsSpawnPattern.PUZZLED, true, 0.2f));
		explodingPartsType = new ExplodingPartsType("Prefabs/Props/WindowPieces/WindowPiece", false, 20, new Vector2(1f, 16f), new Vector2(-6f, 6f), new Vector2(-2f, 5f), new Vector2(-2f, 2f), new Vector2(-20f, 20f), ExplodingPartsType.PartsSpawnPattern.VERTICAL_LINE, true);
		Vector2 impactShakeDirection4 = new Vector2(0.025f, 0f);
		priority = GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT);
		SoundType destructionSoundType4 = new SoundType("props/GlassWindowSchatter", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT);
		destructableOutsideWindowType = new DestructableType(10f, null, impactShakeDirection4, false, false, destructionSoundType4, new SoundType("glass/BreakingGlass4", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, false, false, true, true, false, 0f, null, explodingPartsType);
		destructableLadderType = new DestructableType(9999f, null, new Vector2(0f, 0f), false, true, kickingInDoorSoundType, null, null, true, false, false, false, false, 0f, null, new ExplodingPartsType("Prefabs/Props/CratePieces/CratePiece", false, 15, new Vector2(0f, 4f), new Vector2(-5f, 5f), new Vector2(-1f, 1f), new Vector2(-10f, 10f), new Vector2(-20f, 20f), ExplodingPartsType.PartsSpawnPattern.HORIZONTAL_LINE));
		destructableMetalLadderType = destructableLadderType.Clone();
		destructableMetalLadderType.ExplodingPartsType = null;
		DestructableType destructableType = destructableMetalLadderType;
		priority = GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT);
		destructableType.DestructionSoundType = new SoundType("props/metalBridgCollapse", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		destructableRoundFenceWoodType = destructableDoorType.Clone();
		destructableRoundFenceWoodType.ExplodingPartsType = new ExplodingPartsType("Prefabs/Props/DoorPieces/DoorPiece", false, 20, new Vector2(7f, 10f), new Vector2(-4f, 4f), new Vector2(-10f, 10f), new Vector2(-10f, 10f), new Vector2(-20f, 20f), ExplodingPartsType.PartsSpawnPattern.VERTICAL_LINE);
		explodingPartsType = new ExplodingPartsType("Prefabs/Props/Glass/White/GlassShard", false, 4, new Vector2(0f, 10f), new Vector2(-5f, 5f), new Vector2(-2f, 5f), new Vector2(-10f, 10f), new Vector2(-20f, 20f), ExplodingPartsType.PartsSpawnPattern.CIRCLE);
		Vector2 zero4 = Vector2.zero;
		priority = GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT);
		destructableHeadLightFront = new DestructableType(1f, null, zero4, false, false, new SoundType("props/GlassWindowSchatter", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, null, true, true, false, false, false, -1f, "Textures/Destructables/Vehicles/Cars/BustedHeadlightFront", explodingPartsType);
		explodingPartsType = new ExplodingPartsType("Prefabs/Props/Glass/White/GlassShard", false, 4, new Vector2(0f, 10f), new Vector2(-5f, 5f), new Vector2(-2f, 5f), new Vector2(-10f, 10f), new Vector2(-20f, 20f), ExplodingPartsType.PartsSpawnPattern.CIRCLE);
		Vector2 zero5 = Vector2.zero;
		priority = GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT);
		destructableHeadLightBack = new DestructableType(1f, null, zero5, false, false, new SoundType("props/GlassWindowSchatter", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, null, true, true, false, false, false, -1f, "Textures/Destructables/Vehicles/Cars/BustedHeadlightBack", explodingPartsType);
		explodingPartsType = new ExplodingPartsType("Prefabs/Props/Glass/White/GlassShard", false, 4, new Vector2(0f, 10f), new Vector2(-5f, 5f), new Vector2(-2f, 5f), new Vector2(-10f, 10f), new Vector2(-20f, 20f), ExplodingPartsType.PartsSpawnPattern.CIRCLE);
		Vector2 zero6 = Vector2.zero;
		priority = GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT);
		destructableTailLight = new DestructableType(1f, null, zero6, false, false, new SoundType("props/GlassWindowSchatter", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, null, true, true, false, false, false, -1f, "Textures/Destructables/Vehicles/Cars/BustedTailLight", explodingPartsType);
		Vector2 zero7 = Vector2.zero;
		priority = GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT);
		destructableCarWindowFront = new DestructableType(1f, null, zero7, false, false, new SoundType("props/GlassWindowSchatter", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, null, true, true, false, false, false, 0f, null, new ExplodingPartsType("Prefabs/Props/Glass/White/GlassShard", false, 10, new Vector2(0f, 10f), new Vector2(-2f, 2f), new Vector2(-1f, 4f), new Vector2(-10f, 10f), new Vector2(-20f, 20f), ExplodingPartsType.PartsSpawnPattern.CIRCLE));
		Vector2 zero8 = Vector2.zero;
		priority = GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT);
		destructableCarWindowSide = new DestructableType(1f, null, zero8, false, false, new SoundType("props/GlassWindowSchatter", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, null, true, true, false, false, false, 0f, null, new ExplodingPartsType("Prefabs/Props/Glass/White/GlassShard", false, 10, new Vector2(0f, 10f), new Vector2(-2f, 2f), new Vector2(-1f, 4f), new Vector2(-10f, 10f), new Vector2(-20f, 20f), ExplodingPartsType.PartsSpawnPattern.CIRCLE));
		destructableCarWindowSide.ExplodingPartsType.OverwritingPhysicsLayerId = WORLD_ONLY_COLLISION_LAYER;
		Vector2 zero9 = Vector2.zero;
		priority = GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT);
		destructableBalloon = new DestructableType(1f, null, zero9, false, false, new SoundType("props/BalloonPops", 1, 1, true, false, 1f, default(Vector2), 2.25f, false, priority), null, null, false, true, true);
		explodingPartsType = new ExplodingPartsType("Prefabs/Props/Wheel", false, 1, new Vector2(0f, 0f), new Vector2(-3f, 3f), new Vector2(2f, 5f), new Vector2(-8f, 8f), new Vector2(0f, 0f), ExplodingPartsType.PartsSpawnPattern.PUZZLED);
		Vector2 impactShakeDirection5 = new Vector2(0.025f, 0f);
		SoundType destructionSoundType5 = kickingInDoorSoundType;
		priority = GetPriority(ESoundPriorityType.MELEE_IMPACTS);
		destructableWheelBarrowType = new DestructableType(8f, null, impactShakeDirection5, true, false, destructionSoundType5, new SoundType("props/TrapDoor", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, true, false, false, false, false, 0f, null, new ExplodingPartsType("Prefabs/Props/CratePieces/CratePiece", false, 15, new Vector2(0f, 4f), new Vector2(-8f, 8f), new Vector2(-2f, 5f), new Vector2(-10f, 10f), new Vector2(-20f, 20f), ExplodingPartsType.PartsSpawnPattern.CIRCLE), explodingPartsType);
		destructableLandMineType = new DestructableType(1f, landMineExplosionEffectType, Vector2.zero, true, false, null, null, null, true, false, false, false, true);
		explodingPartsType = new ExplodingPartsType("Prefabs/Props/ShrapnelPieces/ShrapnelPiece", false, 5, new Vector2(1f, 10f), new Vector2(-6f, 6f), new Vector2(-1f, 13f), new Vector2(-10f, 10f), new Vector2(-20f, 20f), ExplodingPartsType.PartsSpawnPattern.HORIZONTAL_LINE);
		destructableZeppelinArmor = new DestructableType(1800f, null, Vector2.zero, true, false, null, null, null, false, false, false, false, true, 0f, null, explodingPartsType);
		destructableZeppelinBomb = new DestructableType(14f, bazookaExplosionEffectType, Vector2.zero);
		Vector2 impactShakeDirection6 = new Vector2(0.025f, 0f);
		SoundType destructionSoundType6 = kickingInDoorSoundType;
		priority = GetPriority(ESoundPriorityType.MELEE_IMPACTS);
		destructableWatchTowerRoof = new DestructableType(15f, null, impactShakeDirection6, true, false, destructionSoundType6, new SoundType("props/TrapDoor", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, true, false, false, true, false, 0f, null, new ExplodingPartsType("Prefabs/Props/DoorPieces/DoorPiece", false, 20, new Vector2(5f, 10f), new Vector2(-6f, 6f), new Vector2(-1f, 13f), new Vector2(-10f, 10f), new Vector2(-20f, 20f), ExplodingPartsType.PartsSpawnPattern.HORIZONTAL_LINE, false, 0f));
		Vector2 impactShakeDirection7 = new Vector2(0.025f, 0f);
		SoundType destructionSoundType7 = kickingInDoorSoundType;
		priority = GetPriority(ESoundPriorityType.MELEE_IMPACTS);
		destructableWatchTowerSidePlank = new DestructableType(15f, null, impactShakeDirection7, true, false, destructionSoundType7, new SoundType("props/TrapDoor", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, true, false, false, false, false, 0f, null, new ExplodingPartsType("Prefabs/Props/DoorPieces/DoorPiece", false, 14, new Vector2(8f, 10f), new Vector2(-6f, 6f), new Vector2(-1f, 13f), new Vector2(-10f, 10f), new Vector2(-20f, 20f), ExplodingPartsType.PartsSpawnPattern.HORIZONTAL_LINE));
		explodingPartsType = new ExplodingPartsType("Prefabs/Props/Glass/ShatteredRoofWindowHD", true, 1, new Vector2(0f, 0f), new Vector2(-2f, 2f), new Vector2(-2f, 5f), new Vector2(-2f, 5f), new Vector2(0f, 0f), ExplodingPartsType.PartsSpawnPattern.PUZZLED, true, 0f);
		Vector2 impactShakeDirection8 = new Vector2(0.025f, 0f);
		priority = GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT);
		SoundType destructionSoundType8 = new SoundType("props/GlassWindowSchatter", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority);
		priority = GetPriority(ESoundPriorityType.LEVEL_MORE_IMPORTANT);
		destructableRoofWindowType = new DestructableType(10f, null, impactShakeDirection8, false, false, destructionSoundType8, new SoundType("glass/BreakingGlass4", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, true, false, true, true, false, 0f, null, explodingPartsType);
		Vector2 impactShakeDirection9 = new Vector2(0.025f, 0f);
		SoundType destructionSoundType9 = kickingInDoorSoundType;
		priority = GetPriority(ESoundPriorityType.MELEE_IMPACTS);
		destructableWeakWoodenBarricade = new DestructableType(15f, null, impactShakeDirection9, true, false, destructionSoundType9, new SoundType("props/TrapDoor", 1, 1, true, false, 0.5f, default(Vector2), 2.25f, false, priority), null, false, false, false, true, false, 0f, null, new ExplodingPartsType("Prefabs/Props/DoorPieces/DoorPiece", false, 20, new Vector2(0f, 10f), new Vector2(-2f, 2f), new Vector2(-10f, 10f), new Vector2(-10f, 10f), new Vector2(80f, 100f), ExplodingPartsType.PartsSpawnPattern.VERTICAL_LINE));
	}

	public static CutsceneType CutsceneTypeId2Object(CutsceneTypeId cutsceneTypeId)
	{
		switch (cutsceneTypeId)
		{
		case CutsceneTypeId.HARBOUR_MEET_RUSTY:
			return harbourRustyCaught;
		case CutsceneTypeId.HARBOUR_PAWNSHOP:
			return harbourPawnshop;
		case CutsceneTypeId.STRIPCLUB_BAR:
			return stripclubBar;
		case CutsceneTypeId.STRIPCLUB_BOSS:
			return striclubBoss;
		case CutsceneTypeId.STRIPCLUB_HANGAR:
			return stripclubHangar;
		case CutsceneTypeId.BRIDGE_FRANKIE_VINNIE:
			return bridgeFrankieVinnie;
		case CutsceneTypeId.LAB_SCIENTIST:
			return lablScientist;
		case CutsceneTypeId.FRANCKIE_WHACKS_BELLUCCIO:
			return frankieWhacksBelluccio;
		case CutsceneTypeId.END_BOSS_STARTS:
			return endBossStarts;
		case CutsceneTypeId.END_BOSS_DEFEATED:
			return endBossDefeated;
		case CutsceneTypeId.INTRODUCTION:
			return introductionCutscene;
		case CutsceneTypeId.STRIPCLUB_END_DEMO:
			return stripclubDemoCutscene;
		default:
			Debug.LogError("Could not find Cutscene Type with ID " + cutsceneTypeId);
			return null;
		}
	}

	private static void InitCutsceneTypes()
	{
		harbourRustyCaughtSubtitles = new SubtitleType(new SubtitleType.SubtitleTiming[23]
		{
			new SubtitleType.SubtitleTiming("C_2_1_1", 2.3f),
			new SubtitleType.SubtitleTiming("C_2_1_2", 5.3f),
			new SubtitleType.SubtitleTiming("C_2_1_3", 9.3f),
			new SubtitleType.SubtitleTiming("C_2_1_4", 12.5f),
			new SubtitleType.SubtitleTiming("C_2_1_5", 16f),
			new SubtitleType.SubtitleTiming("C_2_1_6", 21.5f),
			new SubtitleType.SubtitleTiming("C_2_1_7", 24f),
			new SubtitleType.SubtitleTiming("C_2_1_8", 27.1f),
			new SubtitleType.SubtitleTiming("C_2_1_9", 31.4f),
			new SubtitleType.SubtitleTiming("C_2_1_10", 35.5f),
			new SubtitleType.SubtitleTiming("C_2_1_11", 39.1f),
			new SubtitleType.SubtitleTiming("C_2_1_12", 44f),
			new SubtitleType.SubtitleTiming("C_2_1_13", 47.6f),
			new SubtitleType.SubtitleTiming("C_2_1_14", 49.1f),
			new SubtitleType.SubtitleTiming("C_2_1_15", 53.3f),
			new SubtitleType.SubtitleTiming("C_2_1_16", 57.2f),
			new SubtitleType.SubtitleTiming("C_2_1_17", 61f),
			new SubtitleType.SubtitleTiming("C_2_1_18", 66.1f),
			new SubtitleType.SubtitleTiming("C_2_1_19", 71.4f),
			new SubtitleType.SubtitleTiming("C_2_1_20", 74.2f),
			new SubtitleType.SubtitleTiming("C_2_1_21", 78.8f),
			new SubtitleType.SubtitleTiming("C_2_1_22", 83.7f),
			new SubtitleType.SubtitleTiming("C_2_1_23", 87.8f, 2f)
		});
		MaxVolumeSoundRangeType soundRangeType = new MaxVolumeSoundRangeType();
		int priority = GetPriority(ESoundPriorityType.CUTSCENE);
		harbourRustyCaught = new CutsceneType("Cutscenes/MP4/Level2_Harbour_Vinnie_Rusty(720p).mp4", "Cutscenes/MP4/Level2_Harbour_Vinnie_Rusty(1080p).mp4", "Cutscenes/OGV/Level2_Harbour_Vinnie_Rusty(720p).ogv", "Cutscenes/OGV/Level2_Harbour_Vinnie_Rusty(1080p).ogv", "Cutscenes/AVI/Level2_Harbour_Vinnie_Rusty(720p).avi", "Cutscenes/AVI/Level2_Harbour_Vinnie_Rusty(1080p).avi", new SoundType("cutscenes/Level2_Harbour_Vinnie_Rusty", 1, 1, true, false, 1f, default(Vector2), 2.25f, false, priority, soundRangeType), harbourRustyCaughtSubtitles);
		harbourPawnShopSubtitles = new SubtitleType(new SubtitleType.SubtitleTiming[17]
		{
			new SubtitleType.SubtitleTiming("C_2_2_1", 1.5f),
			new SubtitleType.SubtitleTiming("C_2_2_2", 3.4f),
			new SubtitleType.SubtitleTiming("C_2_2_3", 6f),
			new SubtitleType.SubtitleTiming("C_2_2_4", 10f),
			new SubtitleType.SubtitleTiming("C_2_2_5", 14f),
			new SubtitleType.SubtitleTiming("C_2_2_6", 19.3f),
			new SubtitleType.SubtitleTiming("C_2_2_7", 23.3f),
			new SubtitleType.SubtitleTiming("C_2_2_8", 26.3f),
			new SubtitleType.SubtitleTiming("C_2_2_9", 27.9f),
			new SubtitleType.SubtitleTiming("C_2_2_10", 32f),
			new SubtitleType.SubtitleTiming("C_2_2_11", 38.1f),
			new SubtitleType.SubtitleTiming("C_2_2_12", 41.8f),
			new SubtitleType.SubtitleTiming("C_2_2_13", 48.2f),
			new SubtitleType.SubtitleTiming("C_2_2_14", 54f),
			new SubtitleType.SubtitleTiming("C_2_2_15", 59.2f),
			new SubtitleType.SubtitleTiming("C_2_2_16", 63.7f),
			new SubtitleType.SubtitleTiming("C_2_2_17", 67f, 3.5f)
		});
		soundRangeType = new MaxVolumeSoundRangeType();
		priority = GetPriority(ESoundPriorityType.CUTSCENE);
		harbourPawnshop = new CutsceneType("Cutscenes/MP4/Level2_Harbour2_Pawnshop(720p).mp4", "Cutscenes/MP4/Level2_Harbour2_Pawnshop(1080p).mp4", "Cutscenes/OGV/Level2_Harbour2_Pawnshop(720p).ogv", "Cutscenes/OGV/Level2_Harbour2_Pawnshop(1080p).ogv", "Cutscenes/AVI/Level2_Harbour2_Pawnshop(720p).avi", "Cutscenes/AVI/Level2_Harbour2_Pawnshop(1080p).avi", new SoundType("cutscenes/Level2_Harbour2_Pawnshop", 1, 1, true, false, 1f, default(Vector2), 2.25f, false, priority, soundRangeType), harbourPawnShopSubtitles);
		stripclubBarSubtitles = new SubtitleType(new SubtitleType.SubtitleTiming[6]
		{
			new SubtitleType.SubtitleTiming("C_4_1_1", 3f),
			new SubtitleType.SubtitleTiming("C_4_1_2", 4.9f),
			new SubtitleType.SubtitleTiming("C_4_1_3", 8f),
			new SubtitleType.SubtitleTiming("C_4_1_4", 9.4f),
			new SubtitleType.SubtitleTiming("C_4_1_5", 12.1f),
			new SubtitleType.SubtitleTiming("C_4_1_6", 15f)
		});
		soundRangeType = new MaxVolumeSoundRangeType();
		priority = GetPriority(ESoundPriorityType.CUTSCENE);
		stripclubBar = new CutsceneType("Cutscenes/MP4/Level4_Stripclub_theBar(720p).mp4", "Cutscenes/MP4/Level4_Stripclub_theBar(1080p).mp4", "Cutscenes/OGV/Level4_Stripclub_theBar(720p).ogv", "Cutscenes/OGV/Level4_Stripclub_theBar(1080p).ogv", "Cutscenes/AVI/Level4_Stripclub_theBar(720p).avi", "Cutscenes/AVI/Level4_Stripclub_theBar(1080p).avi", new SoundType("cutscenes/Level4_Stripclub_theBar", 1, 1, true, false, 1f, default(Vector2), 2.25f, false, priority, soundRangeType), stripclubBarSubtitles);
		stripclubBossSubtitles = new SubtitleType(new SubtitleType.SubtitleTiming[8]
		{
			new SubtitleType.SubtitleTiming("C_4_2_1", 0.7f),
			new SubtitleType.SubtitleTiming("C_4_2_2", 4.8f),
			new SubtitleType.SubtitleTiming("C_4_2_3", 11.3f),
			new SubtitleType.SubtitleTiming("C_4_2_4", 16.1f),
			new SubtitleType.SubtitleTiming("C_4_2_5", 20.4f, 4.8f),
			new SubtitleType.SubtitleTiming("C_4_2_6", 27.2f),
			new SubtitleType.SubtitleTiming("C_4_2_7", 30f),
			new SubtitleType.SubtitleTiming("C_4_2_8", 34f)
		});
		soundRangeType = new MaxVolumeSoundRangeType();
		priority = GetPriority(ESoundPriorityType.CUTSCENE);
		striclubBoss = new CutsceneType("Cutscenes/MP4/Level4_Stripclub_theBossBattle(720p).mp4", "Cutscenes/MP4/Level4_Stripclub_theBossBattle(1080p).mp4", "Cutscenes/OGV/Level4_Stripclub_theBossBattle(720p).ogv", "Cutscenes/OGV/Level4_Stripclub_theBossBattle(1080p).ogv", "Cutscenes/AVI/Level4_Stripclub_theBossBattle(720p).avi", "Cutscenes/AVI/Level4_Stripclub_theBossBattle(1080p).avi", new SoundType("cutscenes/Level4_Stripclub_theBossBattle", 1, 1, true, false, 1f, default(Vector2), 2.25f, false, priority, soundRangeType), stripclubBossSubtitles);
		stripclubHangarSubtitles = new SubtitleType(new SubtitleType.SubtitleTiming[27]
		{
			new SubtitleType.SubtitleTiming("C_4_3_1", 4.1f, 3.9f),
			new SubtitleType.SubtitleTiming("C_4_3_2", 10.5f),
			new SubtitleType.SubtitleTiming("C_4_3_3", 13.2f),
			new SubtitleType.SubtitleTiming("C_4_3_4", 17.2f),
			new SubtitleType.SubtitleTiming("C_4_3_5", 20f),
			new SubtitleType.SubtitleTiming("C_4_3_6", 20.9f),
			new SubtitleType.SubtitleTiming("C_4_3_7", 24.5f),
			new SubtitleType.SubtitleTiming("C_4_3_8", 27.5f),
			new SubtitleType.SubtitleTiming("C_4_3_9", 30.5f),
			new SubtitleType.SubtitleTiming("C_4_3_10", 34.3f),
			new SubtitleType.SubtitleTiming("C_4_3_11", 36.2f),
			new SubtitleType.SubtitleTiming("C_4_3_12", 41.3f),
			new SubtitleType.SubtitleTiming("C_4_3_13", 43.4f),
			new SubtitleType.SubtitleTiming("C_4_3_14", 45.4f),
			new SubtitleType.SubtitleTiming("C_4_3_15", 46.3f),
			new SubtitleType.SubtitleTiming("C_4_3_16", 50.5f),
			new SubtitleType.SubtitleTiming("C_4_3_17", 53.3f),
			new SubtitleType.SubtitleTiming("C_4_3_18", 55f),
			new SubtitleType.SubtitleTiming("C_4_3_19", 56.2f),
			new SubtitleType.SubtitleTiming("C_4_3_20", 60.1f),
			new SubtitleType.SubtitleTiming("C_4_3_21", 62.2f),
			new SubtitleType.SubtitleTiming("C_4_3_22", 67.9f),
			new SubtitleType.SubtitleTiming("C_4_3_23", 72.5f),
			new SubtitleType.SubtitleTiming("C_4_3_24", 77f),
			new SubtitleType.SubtitleTiming("C_4_3_25", 79.5f),
			new SubtitleType.SubtitleTiming("C_4_3_26", 81.7f),
			new SubtitleType.SubtitleTiming("C_4_3_27", 87.7f, 4f)
		});
		soundRangeType = new MaxVolumeSoundRangeType();
		priority = GetPriority(ESoundPriorityType.CUTSCENE);
		stripclubHangar = new CutsceneType("Cutscenes/MP4/Level4_hangar_FrankieSaved(720p).mp4", "Cutscenes/MP4/Level4_hangar_FrankieSaved(1080p).mp4", "Cutscenes/OGV/Level4_hangar_FrankieSaved(720p).ogv", "Cutscenes/OGV/Level4_hangar_FrankieSaved(1080p).ogv", "Cutscenes/AVI/Level4_hangar_FrankieSaved(720p).avi", "Cutscenes/AVI/Level4_hangar_FrankieSaved(1080p).avi", new SoundType("cutscenes/Level4_hangar_FrankieSaved", 1, 1, true, false, 1f, default(Vector2), 2.25f, false, priority, soundRangeType), stripclubHangarSubtitles);
		bridgeFrankieVinnieSubtitles = new SubtitleType(new SubtitleType.SubtitleTiming[8]
		{
			new SubtitleType.SubtitleTiming("C_6_1_1", 10f),
			new SubtitleType.SubtitleTiming("C_6_1_2", 12f),
			new SubtitleType.SubtitleTiming("C_6_1_3", 16f),
			new SubtitleType.SubtitleTiming("C_6_1_4", 18.6f),
			new SubtitleType.SubtitleTiming("C_6_1_5", 21.6f),
			new SubtitleType.SubtitleTiming("C_6_1_6", 25.7f),
			new SubtitleType.SubtitleTiming("C_6_1_7", 32.6f),
			new SubtitleType.SubtitleTiming("C_6_1_8", 35.5f, 3f)
		});
		soundRangeType = new MaxVolumeSoundRangeType();
		priority = GetPriority(ESoundPriorityType.CUTSCENE);
		bridgeFrankieVinnie = new CutsceneType("Cutscenes/MP4/Level6_bridge_Frankie_Vinnie(720p).mp4", "Cutscenes/MP4/Level6_bridge_Frankie_Vinnie(1080p).mp4", "Cutscenes/OGV/Level6_bridge_Frankie_Vinnie(720p).ogv", "Cutscenes/OGV/Level6_bridge_Frankie_Vinnie(1080p).ogv", "Cutscenes/AVI/Level6_bridge_Frankie_Vinnie(720p).avi", "Cutscenes/AVI/Level6_bridge_Frankie_Vinnie(1080p).avi", new SoundType("cutscenes/Level6_bridge_Frankie_Vinnie", 1, 1, true, false, 1f, default(Vector2), 2.25f, false, priority, soundRangeType), bridgeFrankieVinnieSubtitles);
		lablScientistSubtitles = new SubtitleType(new SubtitleType.SubtitleTiming[38]
		{
			new SubtitleType.SubtitleTiming("C_9_1_1", 1.1f),
			new SubtitleType.SubtitleTiming("C_9_1_2", 6.2f),
			new SubtitleType.SubtitleTiming("C_9_1_3", 9f),
			new SubtitleType.SubtitleTiming("C_9_1_4", 13.9f),
			new SubtitleType.SubtitleTiming("C_9_1_5", 17f),
			new SubtitleType.SubtitleTiming("C_9_1_6", 20f),
			new SubtitleType.SubtitleTiming("C_9_1_7", 24.8f),
			new SubtitleType.SubtitleTiming("C_9_1_8", 26.2f),
			new SubtitleType.SubtitleTiming("C_9_1_9", 30f),
			new SubtitleType.SubtitleTiming("C_9_1_10", 33f),
			new SubtitleType.SubtitleTiming("C_9_1_11", 36.3f),
			new SubtitleType.SubtitleTiming("C_9_1_12", 40.8f),
			new SubtitleType.SubtitleTiming("C_9_1_13", 44f),
			new SubtitleType.SubtitleTiming("C_9_1_14", 47.7f),
			new SubtitleType.SubtitleTiming("C_9_1_15", 55.1f),
			new SubtitleType.SubtitleTiming("C_9_1_16", 57.4f),
			new SubtitleType.SubtitleTiming("C_9_1_17", 60.9f),
			new SubtitleType.SubtitleTiming("C_9_1_18", 65.8f),
			new SubtitleType.SubtitleTiming("C_9_1_19", 70.9f),
			new SubtitleType.SubtitleTiming("C_9_1_20", 77.1f),
			new SubtitleType.SubtitleTiming("C_9_1_21", 78.7f),
			new SubtitleType.SubtitleTiming("C_9_1_22", 79.5f),
			new SubtitleType.SubtitleTiming("C_9_1_23", 84.1f),
			new SubtitleType.SubtitleTiming("C_9_1_24", 85.4f),
			new SubtitleType.SubtitleTiming("C_9_1_25", 91.2f),
			new SubtitleType.SubtitleTiming("C_9_1_26", 96.8f),
			new SubtitleType.SubtitleTiming("C_9_1_27", 98.1f),
			new SubtitleType.SubtitleTiming("C_9_1_28", 104.4f),
			new SubtitleType.SubtitleTiming("C_9_1_29", 110.4f),
			new SubtitleType.SubtitleTiming("C_9_1_30", 111.7f),
			new SubtitleType.SubtitleTiming("C_9_1_31", 119.8f),
			new SubtitleType.SubtitleTiming("C_9_1_32", 124.2f),
			new SubtitleType.SubtitleTiming("C_9_1_33", 126.1f),
			new SubtitleType.SubtitleTiming("C_9_1_34", 130.5f),
			new SubtitleType.SubtitleTiming("C_9_1_35", 133.2f),
			new SubtitleType.SubtitleTiming("C_9_1_36", 139.6f),
			new SubtitleType.SubtitleTiming("C_9_1_37", 141f),
			new SubtitleType.SubtitleTiming("C_9_1_38", 145.5f, 3f)
		});
		soundRangeType = new MaxVolumeSoundRangeType();
		priority = GetPriority(ESoundPriorityType.CUTSCENE);
		lablScientist = new CutsceneType("Cutscenes/MP4/Level9_theScientist(720p).mp4", "Cutscenes/MP4/Level9_theScientist(1080p).mp4", "Cutscenes/OGV/Level9_theScientist(720p).ogv", "Cutscenes/OGV/Level9_theScientist(1080p).ogv", "Cutscenes/AVI/Level9_theScientist(720p).avi", "Cutscenes/AVI/Level9_theScientist(1080p).avi", new SoundType("cutscenes/Level9_theScientist", 1, 1, true, false, 1f, default(Vector2), 2.25f, false, priority, soundRangeType), lablScientistSubtitles);
		frankieWhacksBelluccioSubtitles = new SubtitleType(new SubtitleType.SubtitleTiming[10]
		{
			new SubtitleType.SubtitleTiming("C_10_1_1", 4.6f),
			new SubtitleType.SubtitleTiming("C_10_1_2", 6.1f),
			new SubtitleType.SubtitleTiming("C_10_1_3", 7.2f),
			new SubtitleType.SubtitleTiming("C_10_1_4", 11.4f),
			new SubtitleType.SubtitleTiming("C_10_1_5", 16f),
			new SubtitleType.SubtitleTiming("C_10_1_6", 17.3f),
			new SubtitleType.SubtitleTiming("C_10_1_7", 18f),
			new SubtitleType.SubtitleTiming("C_10_1_8", 20.5f),
			new SubtitleType.SubtitleTiming("C_10_1_9", 26.6f),
			new SubtitleType.SubtitleTiming("C_10_1_10", 35.5f, 6f)
		});
		soundRangeType = new MaxVolumeSoundRangeType();
		priority = GetPriority(ESoundPriorityType.CUTSCENE);
		frankieWhacksBelluccio = new CutsceneType("Cutscenes/MP4/Level10_ConstructionSite_FrankieWhacksBelluccio(720p).mp4", "Cutscenes/MP4/Level10_ConstructionSite_FrankieWhacksBelluccio(1080p).mp4", "Cutscenes/OGV/Level10_ConstructionSite_FrankieWhacksBelluccio(720p).ogv", "Cutscenes/OGV/Level10_ConstructionSite_FrankieWhacksBelluccio(1080p).ogv", "Cutscenes/AVI/Level10_ConstructionSite_FrankieWhacksBelluccio(720p).avi", "Cutscenes/AVI/Level10_ConstructionSite_FrankieWhacksBelluccio(1080p).avi", new SoundType("cutscenes/Level10_ConstructionSite_FrankieWhacksBelluccio", 1, 1, true, false, 1f, default(Vector2), 2.25f, false, priority, soundRangeType), frankieWhacksBelluccioSubtitles);
		endBossStartsSubtitles = new SubtitleType(new SubtitleType.SubtitleTiming[21]
		{
			new SubtitleType.SubtitleTiming("C_11_1_1", 13.6f),
			new SubtitleType.SubtitleTiming("C_11_1_2", 14.7f),
			new SubtitleType.SubtitleTiming("C_11_1_3", 18f),
			new SubtitleType.SubtitleTiming("C_11_1_4", 24.3f),
			new SubtitleType.SubtitleTiming("C_11_1_5", 29.4f),
			new SubtitleType.SubtitleTiming("C_11_1_6", 32.8f),
			new SubtitleType.SubtitleTiming("C_11_1_7", 38f),
			new SubtitleType.SubtitleTiming("C_11_1_8", 42.3f),
			new SubtitleType.SubtitleTiming("C_11_1_9", 47.1f),
			new SubtitleType.SubtitleTiming("C_11_1_10", 50.6f),
			new SubtitleType.SubtitleTiming("C_11_1_11", 53f),
			new SubtitleType.SubtitleTiming("C_11_1_12", 54.6f),
			new SubtitleType.SubtitleTiming("C_11_1_13", 58.4f),
			new SubtitleType.SubtitleTiming("C_11_1_14", 61f),
			new SubtitleType.SubtitleTiming("C_11_1_15", 64.1f),
			new SubtitleType.SubtitleTiming("C_11_1_16", 68f),
			new SubtitleType.SubtitleTiming("C_11_1_17", 70.3f),
			new SubtitleType.SubtitleTiming("C_11_1_18", 75.4f),
			new SubtitleType.SubtitleTiming("C_11_1_19", 83.6f),
			new SubtitleType.SubtitleTiming("C_11_1_20", 85.4f),
			new SubtitleType.SubtitleTiming("C_11_1_21", 90f, 3f)
		});
		soundRangeType = new MaxVolumeSoundRangeType();
		priority = GetPriority(ESoundPriorityType.CUTSCENE);
		endBossStarts = new CutsceneType("Cutscenes/MP4/Level11_EndBossStart(720p).mp4", "Cutscenes/MP4/Level11_EndBossStart(1080p).mp4", "Cutscenes/OGV/Level11_EndBossStart(720p).ogv", "Cutscenes/OGV/Level11_EndBossStart(1080p).ogv", "Cutscenes/AVI/Level11_EndBossStart(720p).avi", "Cutscenes/AVI/Level11_EndBossStart(1080p).avi", new SoundType("cutscenes/Level11_EndBossStart", 1, 1, true, false, 1f, default(Vector2), 2.25f, false, priority, soundRangeType), endBossStartsSubtitles);
		endBossDefeatedSubtitles = new SubtitleType(new SubtitleType.SubtitleTiming[17]
		{
			new SubtitleType.SubtitleTiming("C_11_2_1", 4.8f),
			new SubtitleType.SubtitleTiming("C_11_2_2", 7f),
			new SubtitleType.SubtitleTiming("C_11_2_3", 9.8f),
			new SubtitleType.SubtitleTiming("C_11_2_4", 13.4f, 3f),
			new SubtitleType.SubtitleTiming("C_11_2_5", 20.4f),
			new SubtitleType.SubtitleTiming("C_11_2_6", 23.5f),
			new SubtitleType.SubtitleTiming("C_11_2_7", 27f),
			new SubtitleType.SubtitleTiming("C_11_2_8", 29.6f),
			new SubtitleType.SubtitleTiming("C_11_2_9", 34.2f, 3f),
			new SubtitleType.SubtitleTiming("C_11_2_10", 41f),
			new SubtitleType.SubtitleTiming("C_11_2_11", 44.8f),
			new SubtitleType.SubtitleTiming("C_11_2_12", 47.3f),
			new SubtitleType.SubtitleTiming("C_11_2_13", 51f),
			new SubtitleType.SubtitleTiming("C_11_2_14", 55.5f),
			new SubtitleType.SubtitleTiming("C_11_2_15", 62.4f),
			new SubtitleType.SubtitleTiming("C_11_2_16", 65.5f),
			new SubtitleType.SubtitleTiming("C_11_2_17", 70.6f, 4f)
		});
		soundRangeType = new MaxVolumeSoundRangeType();
		priority = GetPriority(ESoundPriorityType.CUTSCENE);
		endBossDefeated = new CutsceneType("Cutscenes/MP4/Level11_Roof_TheEnd(720p).mp4", "Cutscenes/MP4/Level11_Roof_TheEnd(1080p).mp4", "Cutscenes/OGV/Level11_Roof_TheEnd(720p).ogv", "Cutscenes/OGV/Level11_Roof_TheEnd(1080p).ogv", "Cutscenes/AVI/Level11_Roof_TheEnd(720p).avi", "Cutscenes/AVI/Level11_Roof_TheEnd(1080p).avi", new SoundType("cutscenes/Level11_Roof_TheEnd", 1, 1, true, false, 1f, default(Vector2), 2.25f, false, priority, soundRangeType), endBossDefeatedSubtitles);
		introductionSubtitles = new SubtitleType(new SubtitleType.SubtitleTiming[30]
		{
			new SubtitleType.SubtitleTiming("C_1_1_1", 0.2f),
			new SubtitleType.SubtitleTiming("C_1_1_2", 2.7f),
			new SubtitleType.SubtitleTiming("C_1_1_3", 4.8f),
			new SubtitleType.SubtitleTiming("C_1_1_4", 10.4f),
			new SubtitleType.SubtitleTiming("C_1_1_5", 13.4f),
			new SubtitleType.SubtitleTiming("C_1_1_6", 15.1f),
			new SubtitleType.SubtitleTiming("C_1_1_7", 20.4f),
			new SubtitleType.SubtitleTiming("C_1_1_8", 22.3f),
			new SubtitleType.SubtitleTiming("C_1_1_9", 24.8f),
			new SubtitleType.SubtitleTiming("C_1_1_10", 29.2f),
			new SubtitleType.SubtitleTiming("C_1_1_11", 34.8f),
			new SubtitleType.SubtitleTiming("C_1_1_12", 36.3f),
			new SubtitleType.SubtitleTiming("C_1_1_13", 38.9f),
			new SubtitleType.SubtitleTiming("C_1_1_14", 45.8f),
			new SubtitleType.SubtitleTiming("C_1_1_15", 50.5f),
			new SubtitleType.SubtitleTiming("C_1_1_16", 54.2f),
			new SubtitleType.SubtitleTiming("C_1_1_17", 57.7f),
			new SubtitleType.SubtitleTiming("C_1_1_18", 61.2f, 5f),
			new SubtitleType.SubtitleTiming("C_1_1_19", 102.2f),
			new SubtitleType.SubtitleTiming("C_1_1_20", 105.1f),
			new SubtitleType.SubtitleTiming("C_1_1_21", 107.8f),
			new SubtitleType.SubtitleTiming("C_1_1_22", 112.9f),
			new SubtitleType.SubtitleTiming("C_1_1_23", 115.7f),
			new SubtitleType.SubtitleTiming("C_1_1_24", 118.3f),
			new SubtitleType.SubtitleTiming("C_1_1_25", 119.9f),
			new SubtitleType.SubtitleTiming("C_1_1_26", 121.6f),
			new SubtitleType.SubtitleTiming("C_1_1_27", 122.6f, 2f),
			new SubtitleType.SubtitleTiming("C_1_1_28", 125.4f),
			new SubtitleType.SubtitleTiming("C_1_1_29", 129.9f),
			new SubtitleType.SubtitleTiming("C_1_1_30", 131.8f, 4f)
		});
		soundRangeType = new MaxVolumeSoundRangeType();
		priority = GetPriority(ESoundPriorityType.CUTSCENE);
		introductionCutscene = new CutsceneType("Cutscenes/MP4/001_Introduction(720p).mp4", "Cutscenes/MP4/001_Introduction(1080p).mp4", "Cutscenes/OGV/001_Introduction(720p).ogv", "Cutscenes/OGV/001_Introduction(1080p).ogv", "Cutscenes/AVI/001_Introduction(720p).avi", "Cutscenes/AVI/001_Introduction(1080p).avi", new SoundType("cutscenes/001_Introduction", 1, 1, true, false, 1f, default(Vector2), 2.25f, false, priority, soundRangeType), introductionSubtitles);
		stripclubDemoSubtitles = new SubtitleType(new SubtitleType.SubtitleTiming[4]
		{
			new SubtitleType.SubtitleTiming("C_4_3_1", 4.1f, 3.9f),
			new SubtitleType.SubtitleTiming("C_4_3_2", 10.5f),
			new SubtitleType.SubtitleTiming("C_4_3_3", 13.2f),
			new SubtitleType.SubtitleTiming("C_4_3_4", 17.2f, 3f)
		});
		soundRangeType = new MaxVolumeSoundRangeType();
		priority = GetPriority(ESoundPriorityType.CUTSCENE);
		stripclubDemoCutscene = new CutsceneType("Cutscenes/MP4/Level4_DemoCutscene(720p).mp4", "Cutscenes/MP4/Level4_DemoCutscene(1080p).mp4", "Cutscenes/OGV/Level4_DemoCutscene(720p).ogv", "Cutscenes/OGV/Level4_DemoCutscene(1080p).ogv", "Cutscenes/AVI/Level4_DemoCutscene(720p).avi", "Cutscenes/AVI/Level4_DemoCutscene(1080p).avi", new SoundType("cutscenes/Level4_DemoCutscene", 1, 1, true, false, 1f, default(Vector2), 2.25f, false, priority, soundRangeType), stripclubDemoSubtitles);
	}

	public static void InitDifficulties()
	{
		easyDifficultyType = new DifficultyType(0, 1f, 0.75f, 0f, false, "DIFFICULTY_2");
		normalDifficultyType = new DifficultyType(1, 1f, 1f, 0f, false, "DIFFICULTY_3");
		hardDifficultyType = new DifficultyType(2, 1f, 1.75f, 0.3f, true, "DIFFICULTY_4");
		impossibleDifficultyType = new DifficultyType(3, 1f, 3f, 0.7f, true, "DIFFICULTY_5");
		difficultyTypes = new DifficultyType[4] { easyDifficultyType, normalDifficultyType, hardDifficultyType, impossibleDifficultyType };
	}

	public static DifficultyType DifficultyTypeId2Object(int id)
	{
		if (id < 0 || id >= difficultyTypes.Length)
		{
			return null;
		}
		return difficultyTypes[id];
	}

	private static readonly string[] legacySortingLayerNames = new string[11]
	{
		"Default", "UI", "Background", "Projectiles", "Sky", "Foreground",
		"MiddleLayer", "Units", "Destructables", "Particles", "DestructablesBackground"
	};

	public static int ToSortingLayerID(int legacyId)
	{
		SortingLayer[] layers = SortingLayer.layers;
		for (int i = 0; i < layers.Length; i++)
		{
			if (layers[i].id == legacyId)
			{
				return legacyId;
			}
		}
		if (legacyId > 0 && legacyId < legacySortingLayerNames.Length)
		{
			int id = SortingLayer.NameToID(legacySortingLayerNames[legacyId]);
			if (id != 0)
			{
				return id;
			}
		}
		return 0;
	}

	public static KeybindingType KeybindingTypeId2Object(KeybindingTypeId keybindingTypeId)
	{
		switch (keybindingTypeId)
		{
		case KeybindingTypeId.KEYBOARD1:
			return ps4Controller1BindingType;
		case KeybindingTypeId.KEYBOARD2:
			return ps4Controller2BindingType;
		case KeybindingTypeId.CONTROLLER1:
			return Controller1BindingType;
		case KeybindingTypeId.CONTROLLER2:
			return Controller2BindingType;
		case KeybindingTypeId.XBOX_ONE_CONTROLLER1:
			return Controller1BindingType;
		case KeybindingTypeId.XBOX_ONE_CONTROLLER2:
			return Controller2BindingType;
		case KeybindingTypeId.XBOX_ONE_CONTROLLER3:
			return Controller3BindingType;
		case KeybindingTypeId.XBOX_ONE_CONTROLLER4:
			return Controller4BindingType;
		case KeybindingTypeId.WII_U_GAMEPAD1:
			return WiiUGamepad1BindingType;
		case KeybindingTypeId.WII_U_CLASSIC:
			return WiiUClassicBindingType;
		case KeybindingTypeId.WII_U_PRO_CONTROLLER:
			return WiiUProControllerBindingType;
		case KeybindingTypeId.WII_U_MOTION_PLUS:
			return WiiUMotionPlusBindingType;
		case KeybindingTypeId.WII_U_REMOTE:
			return WiiURemoteBindingType;
		case KeybindingTypeId.PS4_CONTROLLER1:
			return (dualSenseBindingsReady && IsDualSenseConnected(0)) ? dualsenseController1BindingType : ps4Controller1BindingType;
		case KeybindingTypeId.PS4_CONTROLLER2:
			return (dualSenseBindingsReady && IsDualSenseConnected(1)) ? dualsenseController2BindingType : ps4Controller2BindingType;
		case KeybindingTypeId.PS4_CONTROLLER3:
			return (dualSenseBindingsReady && IsDualSenseConnected(2)) ? dualsenseController3BindingType : ps4Controller3BindingType;
		case KeybindingTypeId.PS4_CONTROLLER4:
			return (dualSenseBindingsReady && IsDualSenseConnected(3)) ? dualsenseController4BindingType : ps4Controller4BindingType;
		default:
			Debug.LogError("Could not find Keybinding Type with ID " + keybindingTypeId);
			return null;
		}
	}

	public static KeybindingTypeId GetKeybindingTypeID(string name)
	{
		foreach (int value in Enum.GetValues(typeof(KeybindingTypeId)))
		{
			if (KeybindingTypeId2Object((KeybindingTypeId)value).Name == name)
			{
				return (KeybindingTypeId)value;
			}
		}
		return KeybindingTypeId.PS4_CONTROLLER1;
	}

	public static bool IsDualSenseConnected(int joystickIndex)
	{
		if (joystickIndex < 0 || joystickIndex >= 4)
		{
			return false;
		}
		if (dualSenseCheckFrame != Time.frameCount)
		{
			dualSenseCheckFrame = Time.frameCount;
			string[] joystickNames = Input.GetJoystickNames();
			for (int i = 0; i < 4; i++)
			{
				bool flag = i < joystickNames.Length && !string.IsNullOrEmpty(joystickNames[i]);
				if (flag && Application.platform != RuntimePlatform.PS4)
				{
					string text = joystickNames[i].ToLowerInvariant();
					flag = text.Contains("dualsense") || text.Contains("dualshock") || text.Contains("wireless controller") || text.Contains("ps4") || text.Contains("ps5");
				}
				else if (flag)
				{
					flag = joystickNames[i].IndexOf("DualSense", StringComparison.OrdinalIgnoreCase) >= 0;
				}
				dualSenseConnected[i] = flag;
			}
		}
		return dualSenseConnected[joystickIndex];
	}

	public static void RegisterDualSenseBindings()
	{
		bool reset = PlayerPrefs.GetInt("dualsenseBindingVersion", 0) != 1;
		RegisterDualSenseBinding(dualsenseController1BindingType, reset);
		RegisterDualSenseBinding(dualsenseController2BindingType, reset);
		RegisterDualSenseBinding(dualsenseController3BindingType, reset);
		RegisterDualSenseBinding(dualsenseController4BindingType, reset);
		if (reset)
		{
			PlayerPrefs.SetInt("dualsenseBindingVersion", 1);
		}
		dualSenseBindingsReady = true;
	}

	private static void RegisterDualSenseBinding(KeybindingType bindingType, bool reset)
	{
		if (reset)
		{
			bindingType.ResetToDefault();
		}
		else
		{
			bindingType.RegisterDefaultsIfMissing();
		}
	}

	private static void InitKeybindingTypes()
	{
		ActionDefaultKeyLink[] actionDefaultKeyLinks = new ActionDefaultKeyLink[18]
		{
			new ActionDefaultKeyLink("C1_MoveLeft", "MOVE_LEFT", "Joy1 Axis 1-"),
			new ActionDefaultKeyLink("C1_MoveRight", "MOVE_RIGHT", "Joy1 Axis 1+"),
			new ActionDefaultKeyLink("C1_Jump", "JUMP", "Joystick1Button0"),
			new ActionDefaultKeyLink("C1_Crouch", "CROUCH", "Joy1 Axis 2+"),
			new ActionDefaultKeyLink("C1_Shoot", "FIRE", "Joy1 Axis 3-"),
			new ActionDefaultKeyLink("C1_Kick", "KICK", "Joystick1Button1"),
			new ActionDefaultKeyLink("C1_Reload", "RELOAD", "Joystick1Button5"),
			new ActionDefaultKeyLink("C1_Grenade", "THROW_GRENADE", "Joy1 Axis 3+"),
			new ActionDefaultKeyLink("C1_PreviousWeapon", "PREVIOUS_WEAPON", "Joystick1Button2"),
			new ActionDefaultKeyLink("C1_NextWeapon", "NEXT_WEAPON", "Joystick1Button3"),
			new ActionDefaultKeyLink("C1_Molotov", "THROW_MOLOTOV", "Joystick1Button4"),
			new ActionDefaultKeyLink("C1_Pause", "PAUSE_START", "Joystick1Button7"),
			new ActionDefaultKeyLink("C1_Back", "BACK", "Joystick1Button1", false),
			new ActionDefaultKeyLink("C1_Crouch_Inverse", "CROUCH", "Joy1 Axis 2-", false),
			new ActionDefaultKeyLink("C1_DpadLeft", "DPAD_LEFT", "Joy1 Axis 6-"),
			new ActionDefaultKeyLink("C1_DpadRight", "DPAD_RIGHT", "Joy1 Axis 6+"),
			new ActionDefaultKeyLink("C1_DpadUp", "DPAD_UP", "Joy1 Axis 7+"),
			new ActionDefaultKeyLink("C1_DpadDown", "DPAD_DOWN", "Joy1 Axis 7-")
		};
		Controller1BindingType = new KeybindingType("Controller 1", "C1", actionDefaultKeyLinks, "CONTR_NAME");
		ActionDefaultKeyLink[] actionDefaultKeyLinks2 = new ActionDefaultKeyLink[18]
		{
			new ActionDefaultKeyLink("C2_MoveLeft", "MOVE_LEFT", "Joy2 Axis 1-"),
			new ActionDefaultKeyLink("C2_MoveRight", "MOVE_RIGHT", "Joy2 Axis 1+"),
			new ActionDefaultKeyLink("C2_Jump", "JUMP", "Joystick2Button0"),
			new ActionDefaultKeyLink("C2_Crouch", "CROUCH", "Joy2 Axis 2+"),
			new ActionDefaultKeyLink("C2_Shoot", "FIRE", "Joy2 Axis 3-"),
			new ActionDefaultKeyLink("C2_Kick", "KICK", "Joystick2Button1"),
			new ActionDefaultKeyLink("C2_Reload", "RELOAD", "Joystick2Button5"),
			new ActionDefaultKeyLink("C2_Grenade", "THROW_GRENADE", "Joy2 Axis 3+"),
			new ActionDefaultKeyLink("C2_PreviousWeapon", "PREVIOUS_WEAPON", "Joystick2Button2"),
			new ActionDefaultKeyLink("C2_NextWeapon", "NEXT_WEAPON", "Joystick2Button3"),
			new ActionDefaultKeyLink("C2_Molotov", "THROW_MOLOTOV", "Joystick2Button4"),
			new ActionDefaultKeyLink("C2_Pause", "PAUSE_START", "Joystick2Button7"),
			new ActionDefaultKeyLink("C2_Back", "BACK", "Joystick2Button1", false),
			new ActionDefaultKeyLink("C2_Crouch_Inverse", "CROUCH", "Joy2 Axis 2-", false),
			new ActionDefaultKeyLink("C2_DpadLeft", "DPAD_LEFT", "Joy2 Axis 6-"),
			new ActionDefaultKeyLink("C2_DpadRight", "DPAD_RIGHT", "Joy2 Axis 6+"),
			new ActionDefaultKeyLink("C2_DpadUp", "DPAD_UP", "Joy2 Axis 7+"),
			new ActionDefaultKeyLink("C2_DpadDown", "DPAD_DOWN", "Joy2 Axis 7-")
		};
		Controller2BindingType = new KeybindingType("Controller 2", "C2", actionDefaultKeyLinks2, "CONTR_NAME", 2);
		ActionDefaultKeyLink[] actionDefaultKeyLinks3 = new ActionDefaultKeyLink[18]
		{
			new ActionDefaultKeyLink("C3_MoveLeft", "MOVE_LEFT", "Joy3 Axis 1-"),
			new ActionDefaultKeyLink("C3_MoveRight", "MOVE_RIGHT", "Joy3 Axis 1+"),
			new ActionDefaultKeyLink("C3_Jump", "JUMP", "Joystick3Button0"),
			new ActionDefaultKeyLink("C3_Crouch", "CROUCH", "Joy3 Axis 2+"),
			new ActionDefaultKeyLink("C3_Shoot", "FIRE", "Joy3 Axis 3-"),
			new ActionDefaultKeyLink("C3_Kick", "KICK", "Joystick3Button1"),
			new ActionDefaultKeyLink("C3_Reload", "RELOAD", "Joystick3Button5"),
			new ActionDefaultKeyLink("C3_Grenade", "THROW_GRENADE", "Joy3 Axis 3+"),
			new ActionDefaultKeyLink("C3_PreviousWeapon", "PREVIOUS_WEAPON", "Joystick3Button2"),
			new ActionDefaultKeyLink("C3_NextWeapon", "NEXT_WEAPON", "Joystick3Button3"),
			new ActionDefaultKeyLink("C3_Molotov", "THROW_MOLOTOV", "Joystick3Button4"),
			new ActionDefaultKeyLink("C3_Pause", "PAUSE_START", "Joystick3Button7"),
			new ActionDefaultKeyLink("C3_Back", "BACK", "Joystick3Button1", false),
			new ActionDefaultKeyLink("C3_Crouch_Inverse", "CROUCH", "Joy3 Axis 2-", false),
			new ActionDefaultKeyLink("C3_DpadLeft", "DPAD_LEFT", "Joy3 Axis 6-"),
			new ActionDefaultKeyLink("C3_DpadRight", "DPAD_RIGHT", "Joy3 Axis 6+"),
			new ActionDefaultKeyLink("C3_DpadUp", "DPAD_UP", "Joy3 Axis 7+"),
			new ActionDefaultKeyLink("C3_DpadDown", "DPAD_DOWN", "Joy3 Axis 7-")
		};
		Controller3BindingType = new KeybindingType("Controller 3", "C3", actionDefaultKeyLinks3, "CONTR_NAME", 3);
		ActionDefaultKeyLink[] actionDefaultKeyLinks4 = new ActionDefaultKeyLink[18]
		{
			new ActionDefaultKeyLink("C4_MoveLeft", "MOVE_LEFT", "Joy4 Axis 1-"),
			new ActionDefaultKeyLink("C4_MoveRight", "MOVE_RIGHT", "Joy4 Axis 1+"),
			new ActionDefaultKeyLink("C4_Jump", "JUMP", "Joystick4Button0"),
			new ActionDefaultKeyLink("C4_Crouch", "CROUCH", "Joy4 Axis 2+"),
			new ActionDefaultKeyLink("C4_Shoot", "FIRE", "Joy4 Axis 3-"),
			new ActionDefaultKeyLink("C4_Kick", "KICK", "Joystick4Button1"),
			new ActionDefaultKeyLink("C4_Reload", "RELOAD", "Joystick4Button5"),
			new ActionDefaultKeyLink("C4_Grenade", "THROW_GRENADE", "Joy4 Axis 3+"),
			new ActionDefaultKeyLink("C4_PreviousWeapon", "PREVIOUS_WEAPON", "Joystick4Button2"),
			new ActionDefaultKeyLink("C4_NextWeapon", "NEXT_WEAPON", "Joystick4Button3"),
			new ActionDefaultKeyLink("C4_Molotov", "THROW_MOLOTOV", "Joystick4Button4"),
			new ActionDefaultKeyLink("C4_Pause", "PAUSE_START", "Joystick4Button7"),
			new ActionDefaultKeyLink("C4_Back", "BACK", "Joystick4Button1", false),
			new ActionDefaultKeyLink("C4_Crouch_Inverse", "CROUCH", "Joy4 Axis 2-", false),
			new ActionDefaultKeyLink("C4_DpadLeft", "DPAD_LEFT", "Joy4 Axis 6-"),
			new ActionDefaultKeyLink("C4_DpadRight", "DPAD_RIGHT", "Joy4 Axis 6+"),
			new ActionDefaultKeyLink("C4_DpadUp", "DPAD_UP", "Joy4 Axis 7+"),
			new ActionDefaultKeyLink("C4_DpadDown", "DPAD_DOWN", "Joy4 Axis 7-")
		};
		Controller4BindingType = new KeybindingType("Controller 4", "C4", actionDefaultKeyLinks4, "CONTR_NAME", 4);
		WiiUGamepad1BindingType = new KeybindingType("Wii U Gamepad", string.Empty, new ActionDefaultKeyLink[0], "CONTR_NAME");
		WiiUClassicBindingType = new KeybindingType("Wii U Classic", string.Empty, new ActionDefaultKeyLink[0], "CONTR_NAME");
		WiiUProControllerBindingType = new KeybindingType("Wii U Pro Controller", string.Empty, new ActionDefaultKeyLink[0], "CONTR_NAME");
		WiiUMotionPlusBindingType = new KeybindingType("Wii U MotionPlus", string.Empty, new ActionDefaultKeyLink[0], "CONTR_NAME");
		WiiURemoteBindingType = new KeybindingType("Wii U Remote", string.Empty, new ActionDefaultKeyLink[0], "CONTR_NAME");
		ps4Controller1BindingType = CreateSonyBindingType("Controller 1", "C1", 1);
		ps4Controller2BindingType = CreateSonyBindingType("Controller 2", "C2", 2);
		ps4Controller3BindingType = CreateSonyBindingType("Controller 3", "C3", 3);
		ps4Controller4BindingType = CreateSonyBindingType("Controller 4", "C4", 4);
		dualsenseController1BindingType = CreateSonyBindingType("Controller 1", "D1", 1);
		dualsenseController2BindingType = CreateSonyBindingType("Controller 2", "D2", 2);
		dualsenseController3BindingType = CreateSonyBindingType("Controller 3", "D3", 3);
		dualsenseController4BindingType = CreateSonyBindingType("Controller 4", "D4", 4);
	}

	public static void ResetControllerKeybindings()
	{
		if (ps4Controller1BindingType != null)
		{
			ps4Controller1BindingType.ResetToDefault();
		}
		if (ps4Controller2BindingType != null)
		{
			ps4Controller2BindingType.ResetToDefault();
		}
		if (ps4Controller3BindingType != null)
		{
			ps4Controller3BindingType.ResetToDefault();
		}
		if (ps4Controller4BindingType != null)
		{
			ps4Controller4BindingType.ResetToDefault();
		}
		if (dualsenseController1BindingType != null)
		{
			dualsenseController1BindingType.ResetToDefault();
		}
		if (dualsenseController2BindingType != null)
		{
			dualsenseController2BindingType.ResetToDefault();
		}
		if (dualsenseController3BindingType != null)
		{
			dualsenseController3BindingType.ResetToDefault();
		}
		if (dualsenseController4BindingType != null)
		{
			dualsenseController4BindingType.ResetToDefault();
		}
	}

	private static KeybindingType CreateSonyBindingType(string name, string prefix, int slot)
	{
		string joy = "Joy" + slot + " Axis ";
		string button = "Joystick" + slot + "Button";
		return new KeybindingType(name, prefix, new ActionDefaultKeyLink[18]
		{
			new ActionDefaultKeyLink(prefix + "_MoveLeft", "Move Left", joy + "1-"),
			new ActionDefaultKeyLink(prefix + "_MoveRight", "Move Right", joy + "1+"),
			new ActionDefaultKeyLink(prefix + "_Jump", "Jump", button + "1"),
			new ActionDefaultKeyLink(prefix + "_Crouch", "Crouch", joy + "2+"),
			new ActionDefaultKeyLink(prefix + "_Shoot", "FIRE", joy + "5+"),
			new ActionDefaultKeyLink(prefix + "_Kick", "Kick", button + "2"),
			new ActionDefaultKeyLink(prefix + "_Reload", "Reload", button + "5"),
			new ActionDefaultKeyLink(prefix + "_Grenade", "Throw Grenade", joy + "4+"),
			new ActionDefaultKeyLink(prefix + "_PreviousWeapon", "Previous Weapon", button + "3"),
			new ActionDefaultKeyLink(prefix + "_NextWeapon", "Next Weapon", button + "0"),
			new ActionDefaultKeyLink(prefix + "_Molotov", "THROW_MOLOTOV", button + "4"),
			new ActionDefaultKeyLink(prefix + "_Pause", "Pause / Start", button + "9"),
			new ActionDefaultKeyLink(prefix + "_Back", "Back", button + "2", false),
			new ActionDefaultKeyLink(prefix + "_Crouch_Inverse", "Crouch Inverse", joy + "2-", false),
			new ActionDefaultKeyLink(prefix + "_DpadLeft", "Dpad Left", joy + "7-"),
			new ActionDefaultKeyLink(prefix + "_DpadRight", "Dpad Right", joy + "7+"),
			new ActionDefaultKeyLink(prefix + "_DpadUp", "Dpad Up", joy + "8+"),
			new ActionDefaultKeyLink(prefix + "_DpadDown", "Dpad Down", joy + "8-")
		}, "CONTR_NAME");
	}

	public static string ConvertPS4GlyphsToWiiU(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		return text.Replace("<PS4Square>", FontButtons.WIIU.YBtn).Replace("<PS4X>", FontButtons.WIIU.ABtn).Replace("<PS4Circle>", FontButtons.WIIU.BBtn).Replace("<PS4Triangle>", FontButtons.WIIU.XBtn)
			.Replace("<PS4L1>", FontButtons.WIIU.L)
			.Replace("<PS4R1>", FontButtons.WIIU.R)
			.Replace("<PS4L2>", FontButtons.WIIU.ZL)
			.Replace("<PS4R2>", FontButtons.WIIU.ZR);
	}

	public static string RawKeyFormatToText(string rawInput, string action)
	{
		string text = null;
		if (!string.IsNullOrEmpty(action))
		{
			text = WiiUActionFormatToText(action);
		}
		if (text == null)
		{
			if (!string.IsNullOrEmpty(action) && action.Length > 1 && action[0] == 'D' && action[1] >= '0' && action[1] <= '9')
			{
				text = DualSenseRawKeyFormatToText(rawInput);
			}
			else
			{
				text = RawKeyFormatToText(rawInput);
			}
		}
		return ConvertPS4GlyphsToWiiU(text);
	}

	private static string WiiUActionFormatToText(string action)
	{
		string text = action.ToLowerInvariant().Replace(" ", string.Empty).Replace("_", string.Empty);
		if (text.Contains("dpadleft"))
		{
			return "Dpad " + FontButtons.Arrow.Left;
		}
		if (text.Contains("dpadright"))
		{
			return "Dpad " + FontButtons.Arrow.Right;
		}
		if (text.Contains("dpadup"))
		{
			return "Dpad " + FontButtons.Arrow.Up;
		}
		if (text.Contains("dpaddown"))
		{
			return "Dpad " + FontButtons.Arrow.Down;
		}
		if (text.Contains("moveleft"))
		{
			return FontButtons.AnalogStick.Left + " " + FontButtons.Arrow.Left;
		}
		if (text.Contains("moveright"))
		{
			return FontButtons.AnalogStick.Left + " " + FontButtons.Arrow.Right;
		}
		if (text.Contains("jump"))
		{
			return FontButtons.WIIU.ABtn;
		}
		if (text.Contains("crouch"))
		{
			return FontButtons.AnalogStick.Left + " " + FontButtons.Arrow.Down;
		}
		if (text.Contains("shoot"))
		{
			return FontButtons.WIIU.ZR;
		}
		if (text.Contains("kick"))
		{
			return FontButtons.WIIU.BBtn;
		}
		if (text.Contains("reload"))
		{
			return FontButtons.WIIU.R;
		}
		if (text.Contains("grenade"))
		{
			return FontButtons.WIIU.ZL;
		}
		if (text.Contains("molotov"))
		{
			return FontButtons.WIIU.L;
		}
		if (text.Contains("previousweapon"))
		{
			return FontButtons.WIIU.XBtn;
		}
		if (text.Contains("nextweapon"))
		{
			return FontButtons.WIIU.YBtn;
		}
		if (text.Contains("pause"))
		{
			return "Plus";
		}
		if (text.Contains("back"))
		{
			return FontButtons.WIIU.BBtn;
		}
		return null;
	}

	private static string DualSenseRawKeyFormatToText(string rawInput)
	{
		string result = rawInput;
		if (rawInput.Contains("Axis 1-"))
		{
			result = FontButtons.AnalogStick.Left + " " + FontButtons.Arrow.Left;
		}
		else if (rawInput.Contains("Axis 1+"))
		{
			result = FontButtons.AnalogStick.Left + " " + FontButtons.Arrow.Right;
		}
		else if (rawInput.Contains("Axis 2+"))
		{
			result = FontButtons.AnalogStick.Left + " " + FontButtons.Arrow.Down;
		}
		else if (rawInput.Contains("Axis 2-"))
		{
			result = FontButtons.AnalogStick.Left + " " + FontButtons.Arrow.Up;
		}
		else if (rawInput.EndsWith("Button0"))
		{
			result = FontButtons.PS4.SquareBtn;
		}
		else if (rawInput.EndsWith("Button1"))
		{
			result = FontButtons.PS4.XBtn;
		}
		else if (rawInput.EndsWith("Button2"))
		{
			result = FontButtons.PS4.CircleBtn;
		}
		else if (rawInput.EndsWith("Button3"))
		{
			result = FontButtons.PS4.TriangleBtn;
		}
		else if (rawInput.EndsWith("Button4"))
		{
			result = FontButtons.PS4.L1;
		}
		else if (rawInput.EndsWith("Button5"))
		{
			result = FontButtons.PS4.R1;
		}
		else if (rawInput.EndsWith("Button6"))
		{
			result = FontButtons.PS4.L2;
		}
		else if (rawInput.EndsWith("Button7"))
		{
			result = FontButtons.PS4.R2;
		}
		else if (rawInput.EndsWith("Button8"))
		{
			result = "Share";
		}
		else if (rawInput.EndsWith("Button9"))
		{
			result = "Start";
		}
		else if (rawInput.EndsWith("Button10"))
		{
			result = "L3";
		}
		else if (rawInput.EndsWith("Button11"))
		{
			result = "R3";
		}
		else if (rawInput.EndsWith("Button12"))
		{
			result = "PS";
		}
		else if (rawInput.EndsWith("Button13"))
		{
			result = "Touchpad";
		}
		else if (rawInput.Contains("Axis 4+") || rawInput.Contains("Axis 4-"))
		{
			result = FontButtons.PS4.L2;
		}
		else if (rawInput.Contains("Axis 5+") || rawInput.Contains("Axis 5-"))
		{
			result = FontButtons.PS4.R2;
		}
		else if (rawInput.Contains("Axis 7-"))
		{
			result = "Dpad " + FontButtons.Arrow.Left;
		}
		else if (rawInput.Contains("Axis 7+"))
		{
			result = "Dpad " + FontButtons.Arrow.Right;
		}
		else if (rawInput.Contains("Axis 8+"))
		{
			result = "Dpad " + FontButtons.Arrow.Up;
		}
		else if (rawInput.Contains("Axis 8-"))
		{
			result = "Dpad " + FontButtons.Arrow.Down;
		}
		return result;
	}

	public static string RawKeyFormatToText(string rawInput)
	{
		string result = rawInput;
		if (rawInput.Contains("Axis 1-"))
		{
			result = FontButtons.AnalogStick.Left + " " + FontButtons.Arrow.Left;
		}
		if (rawInput.Contains("Axis 1+"))
		{
			result = FontButtons.AnalogStick.Left + " " + FontButtons.Arrow.Right;
		}
		if (rawInput.Contains("Axis 2+"))
		{
			result = FontButtons.AnalogStick.Left + " " + FontButtons.Arrow.Down;
		}
		if (rawInput.Contains("Axis 2-"))
		{
			result = FontButtons.AnalogStick.Left + " " + FontButtons.Arrow.Up;
		}
		if (rawInput.Contains("Button0"))
		{
			result = FontButtons.PS4.XBtn;
		}
		if (rawInput.Contains("Button1"))
		{
			result = FontButtons.PS4.CircleBtn;
		}
		if (rawInput.Contains("Button2"))
		{
			result = FontButtons.PS4.TriangleBtn;
		}
		if (rawInput.Contains("Button3"))
		{
			result = FontButtons.PS4.SquareBtn;
		}
		if (rawInput.Contains("Axis 3-"))
		{
			result = FontButtons.PS4.R2;
		}
		if (rawInput.Contains("Button5"))
		{
			result = FontButtons.PS4.R1;
		}
		if (rawInput.Contains("Axis 8+"))
		{
			result = FontButtons.PS4.L2;
		}
		if (rawInput.Contains("Button4"))
		{
			result = FontButtons.PS4.L1;
		}
		if (rawInput.Contains("Button7"))
		{
			result = "Start";
		}
		if (rawInput.Contains("Axis 6-"))
		{
			result = "Dpad " + FontButtons.Arrow.Left;
		}
		if (rawInput.Contains("Axis 6+"))
		{
			result = "Dpad " + FontButtons.Arrow.Right;
		}
		if (rawInput.Contains("Axis 7+"))
		{
			result = "Dpad " + FontButtons.Arrow.Up;
		}
		if (rawInput.Contains("Axis 7-"))
		{
			result = "Dpad " + FontButtons.Arrow.Down;
		}
		if (rawInput.Contains("Axis 4-"))
		{
			result = FontButtons.AnalogStick.Right + " " + FontButtons.Arrow.Left;
		}
		if (rawInput.Contains("Axis 4+"))
		{
			result = FontButtons.AnalogStick.Right + " " + FontButtons.Arrow.Right;
		}
		if (rawInput.Contains("Axis 5+"))
		{
			result = FontButtons.AnalogStick.Right + " " + FontButtons.Arrow.Down;
		}
		if (rawInput.Contains("Axis 5-"))
		{
			result = FontButtons.AnalogStick.Right + " " + FontButtons.Arrow.Up;
		}
		return result;
	}

	public static FontType GetFontType(FontTypeId id)
	{
		switch (id)
		{
		case FontTypeId.DCC:
			return DccFontType;
		case FontTypeId.ARIAL_NARROW:
			return ArialNarrowFontType;
		case FontTypeId.OLD_TYPOGRAPHY:
			return OldTypographyFontType;
		case FontTypeId.HINT:
			return HintFontType;
		case FontTypeId.RUSSIAN:
			return RussianFontType;
		case FontTypeId.KOREAN:
			return KoreanFontType;
		case FontTypeId.KOREAN_OUTLINED:
			return KoreanOutlinedFontType;
		case FontTypeId.JAPANESE:
			return JapaneseFontType;
		case FontTypeId.JAPANESE_OUTLINED:
			return JapaneseOutlinedFontType;
		case FontTypeId.CHINESE:
			return ChineseFontType;
		case FontTypeId.CHINESE_OUTLINED:
			return ChineseOutlinedFontType;
		case FontTypeId.POLISH:
			return PolishFontType;
		case FontTypeId.TURKISH_POLISH:
			return TurkishPolishFontType;
		default:
			return ArialNarrowFontType;
		}
	}

	public static void InitFonts()
	{
		DccFontType = new FontType("Fonts/DCC_ASHNew", "Fonts/DCC_ASHPC", "Fonts/DCC_ASHXbox", "Fonts/DCC_ASHPS4");
		ArialNarrowFontType = new FontType("Fonts/NewArialNarrowFont", "Fonts/ArialNarrowPC", "Fonts/ArialNarrowXbox", "Fonts/ArialNarrowPS4");
		OldTypographyFontType = new FontType("Fonts/OldTypographyNew", "Fonts/OldTypographyPC", "Fonts/OldTypographyXbox", "Fonts/OldTypographyPS4", 1.1f);
		RussianFontType = new FontType("Fonts/MIROSLNNew", "Fonts/MIROSLNPC", "Fonts/MIROSLNXbox", "Fonts/MIROSLNPS4");
		HintFontType = new FontType("Fonts/HintFont", "Fonts/MIROSLNPC", "Fonts/MIROSLNXbox", "Fonts/MIROSLNPS4");
		KoreanFontType = new FontType("Fonts/KoreanFont2", "Fonts/MIROSLNPC", "Fonts/MIROSLNXbox", "Fonts/MIROSLNPS4");
		JapaneseFontType = new FontType("Fonts/JapaneseFont2", "Fonts/MIROSLNPC", "Fonts/MIROSLNXbox", "Fonts/MIROSLNPS4");
		ChineseFontType = new FontType("Fonts/ChineseFont2", "Fonts/MIROSLNPC", "Fonts/MIROSLNXbox", "Fonts/MIROSLNPS4");
		KoreanOutlinedFontType = new FontType("Fonts/KoreanFontOutlined2", "Fonts/MIROSLNPC", "Fonts/MIROSLNXbox", "Fonts/MIROSLNPS4");
		JapaneseOutlinedFontType = new FontType("Fonts/JapaneseFontOutlined2", "Fonts/MIROSLNPC", "Fonts/MIROSLNXbox", "Fonts/MIROSLNPS4");
		ChineseOutlinedFontType = new FontType("Fonts/ChineseFontOutlined2", "Fonts/MIROSLNPC", "Fonts/MIROSLNXbox", "Fonts/MIROSLNPS4");
		PolishFontType = new FontType("Fonts/PolishFont", "Fonts/MIROSLNPC", "Fonts/MIROSLNXbox", "Fonts/MIROSLNPS4");
		TurkishPolishFontType = new FontType("Fonts/TurkishPolishFont", "Fonts/MIROSLNPC", "Fonts/MIROSLNXbox", "Fonts/MIROSLNPS4");
	}

	public static AspectRatioType AspectRatioIdToObject(AspectRatioID id)
	{
		switch (id)
		{
		case AspectRatioID.ASPECT_5_4:
			return ratioType_5_4;
		case AspectRatioID.ASPECT_4_3:
			return ratioType_4_3;
		case AspectRatioID.ASPECT_3_2:
			return ratioType_3_2;
		case AspectRatioID.ASPECT_16_10:
			return ratioType_16_10;
		case AspectRatioID.ASPECT_16_9:
			return ratioType_16_9;
		case AspectRatioID.ASPECT_OTHER:
			return ratioType_other;
		default:
			return ratioType_other;
		}
	}

	public static HintType HintTypeId2Object(HintTypeId id)
	{
		switch (id)
		{
		case HintTypeId.PRESS_FIRE:
			return pressFireHintType;
		case HintTypeId.THROW_GRENADE:
			return throwGrenadeHintType;
		case HintTypeId.KICK:
			return kickHintType;
		case HintTypeId.JUMP:
			return jumpHintType;
		case HintTypeId.MOVE:
			return moveHintType;
		case HintTypeId.RELOAD:
			return reloadHintType;
		case HintTypeId.THROW_GRENADE_FAR:
			return throwGrenadeFarHintType;
		case HintTypeId.SWITCH_WEAPONS:
			return switchWeaponHintType;
		case HintTypeId.STAIRS:
			return stairsHintType;
		case HintTypeId.JUMP_HIGHER:
			return jumpHigherHintType;
		case HintTypeId.CROUCH:
			return crouchHintType;
		case HintTypeId.THROW_MOLOTOV:
			return throwMolotovHintType;
		case HintTypeId.KICK_ENEMIES:
			return kickEnemiesHintType;
		default:
			return null;
		}
	}

	public static void InitHints()
	{
		pressFireHintType = new HintType("TUTORIAL_FIRE", "Shoot");
		throwGrenadeHintType = new HintType("TUTORIAL_GRENADE", "Grenade");
		kickHintType = new HintType("TUTORIAL_KICK", "Kick");
		jumpHintType = new HintType("TUTORIAL_JUMP", "Jump");
		moveHintType = new HintType("TUTORIAL_MOVE", "MoveLeft", "MoveRight");
		reloadHintType = new HintType("TUTORIAL_RELOAD", "Reload");
		throwGrenadeFarHintType = new HintType("TUTORIAL_GRENADE_FURTHER", "Grenade");
		switchWeaponHintType = new HintType("TUTORIAL_WEAPONS", "PreviousWeapon", "NextWeapon");
		stairsHintType = new HintType("TUTORIAL_JUMP_STAIRS");
		jumpHigherHintType = new HintType("TUTORIAL_JUMP_HIGHER", "Jump");
		crouchHintType = new HintType("TUTORIAL_CROUCH", "Crouch");
		throwMolotovHintType = new HintType("TUTORIAL_MOLOTOV", "Molotov");
		kickEnemiesHintType = new HintType("TUTORIAL_2KICK_ENEMIES", "Kick");
		headshotsHintType = new HintType("TUTORIAL_HEADSHOTS");
	}

	private static void InitVersusDifficultyTypes()
	{
		easyVersusDifficultyType = new VersusDifficultyType(0.3f, 0.5f, 1.4f, 1.4f, 0f, 0.85f, false, "DIFFICULTY_2");
		normalVersusDifficultyType = new VersusDifficultyType(0.2f, 0.35f, 0.6f, 0.7f, 0.5f, 1f, true, "DIFFICULTY_3");
		hardVersusDifficultyType = new VersusDifficultyType(0.12f, 0.15f, 0.2f, 0.3f, 1f, 1f, true, "DIFFICULTY_4");
		inhumanVersusDifficultyType = new VersusDifficultyType(0.001f, 0.001f, 0.1f, 0f, 1f, 1f, true, "DIFFICULTY_INHUMAN");
		versusDifficultyTypes = new VersusDifficultyType[4] { easyVersusDifficultyType, normalVersusDifficultyType, hardVersusDifficultyType, inhumanVersusDifficultyType };
	}
}
