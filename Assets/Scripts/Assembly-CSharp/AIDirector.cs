using System.Collections.Generic;
using UnityEngine;

public class AIDirector
{
	private class UnitSpawn
	{
		public UnitType UnitType { get; private set; }

		public UnitAISpawnType UnitAISpawnType
		{
			get
			{
				return UnitType.UnitAISpawnType;
			}
		}

		public float SelfSpawnWeight { get; private set; }

		public int LevelSpawnCount { get; private set; }

		public float LevelSpawnWeight
		{
			get
			{
				return LevelSpawnCount;
			}
		}

		public int QueuedLevelSpawns { get; private set; }

		public UnitSpawn(UnitType unitType)
		{
			UnitType = unitType;
			SelfSpawnWeight = 0f;
			LevelSpawnCount = 0;
		}

		public void OnLevelSpawn()
		{
			LevelSpawnCount++;
		}

		public void OnFailedLevelSpawn()
		{
			QueuedLevelSpawns++;
		}

		public void OnSelfSpawn(float playerWeight)
		{
			if (QueuedLevelSpawns > 0)
			{
				QueuedLevelSpawns--;
			}
			else
			{
				SelfSpawnWeight += playerWeight;
			}
		}
	}

	private const float BASE_FORCE_SPAWNS_TRESHOLD = 2f;

	private const float FORCE_SPAWNS_TRESHOLD_PER_PLAYER = 0.5f;

	private const float SPAWN_CHECK_INTERVAL = 1f;

	private ISpawnInfo[] spawnInfos;

	private int activePlayers;

	private List<UnitSpawn> unitSpawns = new List<UnitSpawn>();

	private float toSpawnWeight;

	private int lastSpawnWeight;

	private float nextSpawnCheck;

	private CameraBehaviour cameraBehaviour;

	private bool levelSpawnedUnits;

	private DefaultSpawnInfo defaultSpawnInfo;

	private DifficultyType difficultyType;

	private bool randomizeSpawns;

	public AIDirector(int players, DefaultSpawnInfo defaultSpawnInfo, DifficultyType difficultyType)
	{
		spawnInfos = new ISpawnInfo[0];
		activePlayers = players;
		this.defaultSpawnInfo = defaultSpawnInfo;
		this.difficultyType = difficultyType;
		LevelGameState.Instance.EventActivePlayerChanged += OnActivePlayerChanged;
		Reset();
	}

	public void OnLevelWasLoaded(int level)
	{
		spawnInfos = Object.FindObjectsOfType<SpawnInfo>();
	}

	public void OnActivePlayerChanged(int activePlayers)
	{
		this.activePlayers = activePlayers;
	}

	private float ExtraWeightFactor()
	{
		switch (activePlayers)
		{
		case 0:
			return difficultyType.ExtraSpawnsFactor;
		case 1:
			return difficultyType.ExtraSpawnsFactor;
		case 2:
			return 0.5f + difficultyType.ExtraSpawnsFactor;
		case 3:
			return 1f + difficultyType.ExtraSpawnsFactor;
		case 4:
			return 1.5f + difficultyType.ExtraSpawnsFactor;
		default:
			return difficultyType.ExtraSpawnsFactor;
		}
	}

	public bool AllowSpawn(UnitType unitType)
	{
		if (randomizeSpawns)
		{
			UnitAISpawnType unitAISpawnType = unitType.UnitAISpawnType;
			if (unitAISpawnType != null)
			{
				levelSpawnedUnits = true;
				UnitSpawn unitSpawn = FindOrCreateUnitSpawn(unitType);
				unitSpawn.OnLevelSpawn();
				toSpawnWeight += unitAISpawnType.RequiredWeight + ExtraWeightFactor() * unitAISpawnType.GeneratedWeight;
				return false;
			}
		}
		return true;
	}

	public void OnLevelSpawn(Unit unit)
	{
		UnitType unitType = unit.UnitType;
		UnitAISpawnType unitAISpawnType = unitType.UnitAISpawnType;
		if (unitAISpawnType != null)
		{
			levelSpawnedUnits = true;
			UnitSpawn unitSpawn = FindOrCreateUnitSpawn(unitType);
			unitSpawn.OnLevelSpawn();
			toSpawnWeight += ExtraWeightFactor() * unitAISpawnType.GeneratedWeight;
		}
	}

	public void OnFailedLevelSpawn(UnitType unitType)
	{
		UnitAISpawnType unitAISpawnType = unitType.UnitAISpawnType;
		if (unitAISpawnType != null)
		{
			levelSpawnedUnits = true;
			UnitSpawn unitSpawn = FindOrCreateUnitSpawn(unitType);
			unitSpawn.OnFailedLevelSpawn();
			toSpawnWeight += unitAISpawnType.RequiredWeight + ExtraWeightFactor() * unitAISpawnType.GeneratedWeight;
			if (!WiiUOptions.IsZombieLimitReached())
			{
				SpawnUnit();
			}
		}
	}

	public void OnDifficultyChanged(DifficultyType difficultyType)
	{
		this.difficultyType = difficultyType;
	}

	public void Update()
	{
		if (levelSpawnedUnits)
		{
			nextSpawnCheck -= Time.deltaTime;
			if (nextSpawnCheck <= 0f)
			{
				CheckForSpawns();
			}
		}
	}

	private void CheckForSpawns()
	{
		nextSpawnCheck = Mathf.Min(0f, nextSpawnCheck) + 1f;
		if (WiiUOptions.IsZombieLimitReached())
		{
			return;
		}
		if (!(toSpawnWeight > 0f) || lastSpawnWeight == (int)toSpawnWeight)
		{
			return;
		}
		float num;
		do
		{
			num = toSpawnWeight / (2f + (float)activePlayers * 0.5f);
			if (num > 0f)
			{
				num *= num;
			}
		}
		while (Random.value <= num && SpawnUnit());
		lastSpawnWeight = (int)toSpawnWeight;
	}

	private ISpawnInfo GetSpawnInfo(Vector3 point)
	{
		for (int i = 0; i < spawnInfos.Length; i++)
		{
			ISpawnInfo spawnInfo = spawnInfos[i];
			if (spawnInfo.ContainsPoint(point))
			{
				return spawnInfo;
			}
		}
		return defaultSpawnInfo;
	}

	private UnitSpawn FindOrCreateUnitSpawn(UnitType unitType)
	{
		for (int i = 0; i < unitSpawns.Count; i++)
		{
			UnitSpawn unitSpawn = unitSpawns[i];
			if (unitSpawn.UnitType == unitType)
			{
				return unitSpawn;
			}
		}
		UnitSpawn unitSpawn2 = new UnitSpawn(unitType);
		unitSpawns.Add(unitSpawn2);
		return unitSpawn2;
	}

	private UnitSpawn GetUnitToSpawn(ISpawnInfo spawnInfo, bool isCloserToGoal)
	{
		UnitSpawn result = null;
		float num = 0f;
		Data.SpawnType spawnType = ((!isCloserToGoal) ? spawnInfo.FurtherFromGoalSpawnType() : spawnInfo.CloserToGoalSpawnType());
		for (int i = 0; i < unitSpawns.Count; i++)
		{
			UnitSpawn unitSpawn = unitSpawns[i];
			UnitAISpawnType unitAISpawnType = unitSpawn.UnitAISpawnType;
			if (!Data.MathchesSpawnType(unitSpawn.UnitType, spawnType) || (!isCloserToGoal && !unitAISpawnType.CanSpawnBehind) || !unitSpawn.UnitType.CanSpawnNow())
			{
				continue;
			}
			float num2 = GetSpawnWeight(unitSpawn) * ((!isCloserToGoal) ? unitAISpawnType.SpawnBehindWeightFactor : 1f);
			if (num2 > 0f)
			{
				num += num2;
				if (Random.Range(0f, num) <= num2)
				{
					result = unitSpawn;
				}
			}
		}
		return result;
	}

	private bool SpawnUnit()
	{
		List<LevelPath> list = LevelGameState.Instance.CurrentLevelPaths();
		List<LevelPathHelper> list2 = new List<LevelPathHelper>();
		List<LevelPathHelper> list3 = new List<LevelPathHelper>();
		float currentDistanceToGoal = LevelGameState.Instance.GetCurrentDistanceToGoal();
		Vector2 position = new Vector2(0f, 0f);
		ISpawnInfo spawnInfo = null;
		bool isCloserToGoal = true;
		float num = 0f;
		Vector2 vector = new Vector2(Random.Range(1.5f, 3f), Random.Range(1.5f, 2f));
		float num2 = float.NegativeInfinity;
		for (int i = 0; i < list.Count; i++)
		{
			LevelPath levelPath = list[i];
			bool flag = false;
			for (int j = 0; j < 2; j++)
			{
				LevelPathHelper levelPathHelper = ((j != 0) ? levelPath.destination : levelPath.source);
				if (list3.Contains(levelPathHelper))
				{
					flag = true;
					continue;
				}
				Vector2 centerFloor = levelPathHelper.CenterFloor;
				centerFloor.y += vector.y;
				if (cameraBehaviour.IsPartiallyInView(centerFloor + vector, centerFloor - vector, true))
				{
					list2.Add(levelPathHelper);
					list3.Add(levelPathHelper);
					flag = true;
				}
			}
			if (flag)
			{
				continue;
			}
			LevelPathHelper levelPathHelper2;
			LevelPathHelper levelPathHelper3;
			if (Random.value < 0.5f)
			{
				levelPathHelper2 = levelPath.source;
				levelPathHelper3 = levelPath.destination;
			}
			else
			{
				levelPathHelper2 = levelPath.destination;
				levelPathHelper3 = levelPath.source;
			}
			Vector2 centerFloor2 = levelPathHelper2.CenterFloor;
			Vector2 centerFloor3 = levelPathHelper3.CenterFloor;
			centerFloor2.y += vector.y;
			centerFloor3.y += vector.y;
			Vector2 position2;
			if (cameraBehaviour.IntersectsWithLine(centerFloor2, centerFloor3, vector.x, vector.y, out position2))
			{
				float num3 = 1f;
				if (!(num3 >= num2))
				{
					continue;
				}
				if (levelPath.noFloor)
				{
					position2 = centerFloor3;
				}
				ISpawnInfo spawnInfo2 = GetSpawnInfo(position2);
				if (spawnInfo2.CanSpawnUnits())
				{
					if (num3 > num2)
					{
						num = 0f;
						num2 = num3;
					}
					bool flag2 = levelPathHelper3.DistanceToGoalNode >= levelPathHelper2.DistanceToGoalNode;
					float num4 = 2f * ((!levelPath.noFloor) ? 1f : 0.2f) * ((!flag2) ? 0.3f : 1f);
					num += num4;
					if (Random.Range(0f, num) <= num4)
					{
						position = position2;
						spawnInfo = spawnInfo2;
						isCloserToGoal = flag2;
					}
				}
				continue;
			}
			float num5 = 0f;
			if (!(num5 >= num2))
			{
				continue;
			}
			float num6 = Random.value;
			if (levelPath.noFloor)
			{
				num6 = Mathf.Round(num6);
			}
			position2 = num6 * centerFloor2 + (1f - num6) * centerFloor3;
			ISpawnInfo spawnInfo3 = GetSpawnInfo(position2);
			if (spawnInfo3.CanSpawnUnits())
			{
				if (num5 > num2)
				{
					num = 0f;
					num2 = num5;
				}
				bool flag3 = levelPathHelper3.DistanceToGoalNode <= levelPathHelper2.DistanceToGoalNode == num6 < 0.5f;
				float num7 = ((!levelPath.noFloor) ? 1f : 0.2f) * ((!flag3) ? 0.3f : 1f);
				num += num7;
				if (Random.Range(0f, num) <= num7)
				{
					position = position2;
					spawnInfo = spawnInfo3;
					isCloserToGoal = flag3;
				}
			}
		}
		while (list2.Count > 0)
		{
			int index = list2.Count - 1;
			LevelPathHelper levelPathHelper4 = list2[index];
			list2.RemoveAt(index);
			List<LevelPath> pathsThatEndHere = levelPathHelper4.pathsThatEndHere;
			int count = pathsThatEndHere.Count;
			for (int k = 0; k < count; k++)
			{
				LevelPath levelPath2 = pathsThatEndHere[k];
				LevelPathHelper source = levelPath2.source;
				if (list3.Contains(source))
				{
					continue;
				}
				Vector2 centerFloor4 = source.CenterFloor;
				centerFloor4.y += vector.y;
				if (cameraBehaviour.IsPartiallyInView(centerFloor4 + vector, centerFloor4 - vector, true))
				{
					list2.Add(source);
					list3.Add(source);
					continue;
				}
				float num8 = 1f;
				if (!(num8 >= num2))
				{
					continue;
				}
				LevelPathHelper destination = levelPath2.destination;
				Vector2 centerFloor5 = destination.CenterFloor;
				centerFloor5.y += vector.y;
				float num9;
				Vector2 position3;
				if (levelPath2.noFloor)
				{
					num9 = 0.2f;
					position3 = centerFloor4;
				}
				else if (cameraBehaviour.IntersectsWithLine(centerFloor4, centerFloor5, vector.x, vector.y, out position3))
				{
					num9 = 1f;
				}
				else
				{
					num9 = 0.2f;
					position3 = centerFloor4;
				}
				ISpawnInfo spawnInfo4 = GetSpawnInfo(position3);
				if (spawnInfo4.CanSpawnUnits())
				{
					if (num8 > num2)
					{
						num2 = num8;
						num = 0f;
					}
					bool flag4 = currentDistanceToGoal >= Mathf.Min(source.DistanceToGoalNode + (centerFloor4 - position3).magnitude, destination.DistanceToGoalNode + (centerFloor5 - position3).magnitude);
					if (!flag4)
					{
						num9 *= 0.3f;
					}
					num += num9;
					if (Random.Range(0f, num) <= num9)
					{
						position = position3;
						spawnInfo = spawnInfo4;
						isCloserToGoal = flag4;
					}
				}
			}
		}
		if (num > 0f)
		{
			position.y -= vector.y;
			return SpawnUnit(spawnInfo, position, isCloserToGoal);
		}
		return false;
	}

	private bool SpawnUnit(ISpawnInfo spawnInfo, Vector2 position, bool isCloserToGoal)
	{
		UnitSpawn unitToSpawn = GetUnitToSpawn(spawnInfo, isCloserToGoal);
		if (unitToSpawn != null)
		{
			LevelGameState.Instance.SpawnNewAI(unitToSpawn.UnitType, position, true, null, false, true);
			unitToSpawn.OnSelfSpawn(ExtraWeightFactor());
			float requiredWeight = unitToSpawn.UnitAISpawnType.RequiredWeight;
			toSpawnWeight -= Mathf.Max(0.1f, requiredWeight);
			return true;
		}
		return false;
	}

	private float GetSpawnWeight(UnitSpawn unitSpawn)
	{
		return (float)unitSpawn.QueuedLevelSpawns + (1f + unitSpawn.LevelSpawnWeight) / Mathf.Max(1f, 3f + unitSpawn.LevelSpawnWeight + unitSpawn.SelfSpawnWeight);
	}

	public void Reset()
	{
		toSpawnWeight = -1f;
		nextSpawnCheck = 1f;
		unitSpawns.Clear();
		cameraBehaviour = CameraBehaviour.Instance;
		levelSpawnedUnits = false;
	}
}
