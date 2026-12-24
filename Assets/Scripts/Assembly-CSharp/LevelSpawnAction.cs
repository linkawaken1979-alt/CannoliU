using System;
using UnityEngine;

public class LevelSpawnAction : LevelAction, ITrigger, IUnitTrigger
{
	[Serializable]
	public class UnitSpawn
	{
		public float delay;

		public Data.UnitTypeId spawnedUnitType = Data.UnitTypeId.ZOMBIE_PAULIE;
	}

	private enum State
	{
		INITIAL = 0,
		SPAWNING = 1,
		DONE = 2
	}

	public bool spawnUnitsRandomly;

	public Vector2 randomTimeDelay = default(Vector2);

	public bool unitsAreAlerted;

	public bool unitsSpawnBehindMiddleLayer;

	public string spawnTag;

	public bool infiniteLoop;

	public LevelAction onSpawn;

	public UnitSpawn[] unitSpawned;

	private State state;

	private float spawnTime;

	private int currentSpawnIndex;

	private Unit lastSpawnedUnit;

	private float nexSpawnTime;

	private float speedFactor = 1f;

	public Unit TriggeringUnit
	{
		get
		{
			return lastSpawnedUnit;
		}
	}

	private void Start()
	{
		SetNextSpawnTime();
		if (!spawnUnitsRandomly && state == State.INITIAL)
		{
			// No Update work before the trigger runs DoAction.
			base.enabled = false;
		}
	}

	private void Update()
	{
		if (onSpawn == null && string.IsNullOrEmpty(spawnTag) && WiiUOptions.IsZombieLimitReached())
		{
			return;
		}
		if (state == State.SPAWNING && !spawnUnitsRandomly)
		{
			spawnTime += Time.deltaTime * speedFactor;
			while (spawnTime >= unitSpawned[currentSpawnIndex].delay)
			{
				SpawnUnit(unitSpawned[currentSpawnIndex]);
				spawnTime -= unitSpawned[currentSpawnIndex].delay;
				currentSpawnIndex++;
				if (unitSpawned.Length <= currentSpawnIndex)
				{
					if (infiniteLoop)
					{
						currentSpawnIndex = 0;
					}
					else
					{
						ChangeState(State.DONE);
					}
					break;
				}
			}
		}
		else if (spawnUnitsRandomly && Time.time >= nexSpawnTime)
		{
			SpawnUnit(unitSpawned[UnityEngine.Random.Range(0, unitSpawned.Length)]);
			SetNextSpawnTime();
		}
	}

	private void SetNextSpawnTime()
	{
		nexSpawnTime = Time.time + UnityEngine.Random.Range(randomTimeDelay.x, randomTimeDelay.y);
	}

	public void Preload()
	{
		UnitSpawn[] array = unitSpawned;
		foreach (UnitSpawn unitSpawn in array)
		{
			Data.UnitTypeId2Object(unitSpawn.spawnedUnitType).Preload();
		}
	}

	public override void DoAction(ITrigger trigger)
	{
		if (state == State.INITIAL && unitSpawned != null && unitSpawned.Length != 0)
		{
			ChangeState(State.SPAWNING);
		}
	}

	private void SpawnUnit(UnitSpawn unitSpawn)
	{
		if (onSpawn != null || !string.IsNullOrEmpty(spawnTag))
		{
			UnitType unitType = Data.UnitTypeId2Object(unitSpawn.spawnedUnitType);
			lastSpawnedUnit = LevelGameState.Instance.SpawnNewAI(unitType, base.transform.position, unitsAreAlerted, spawnTag, infiniteLoop);
			if (onSpawn != null)
			{
				onSpawn.DoAction(this);
			}
			return;
		}
		UnitType unitType2 = Data.UnitTypeId2Object(unitSpawn.spawnedUnitType);
		Vector2 vector = base.transform.position;
		float num = unitType2.VisibleWidth / 2f;
		float visibleHeight = unitType2.VisibleHeight;
		if (!LevelGameState.Instance.AllowSpawnsInView() && !unitsSpawnBehindMiddleLayer && CameraBehaviour.Instance.IsPartiallyInView(new Vector2(vector.x + num, vector.y + visibleHeight), new Vector2(vector.x - num, vector.y), true))
		{
			LevelGameState.Instance.FailedAISpawn(unitType2, base.transform.position, unitsAreAlerted, spawnTag);
		}
		else
		{
			lastSpawnedUnit = LevelGameState.Instance.SpawnNewAI(unitType2, base.transform.position, unitsAreAlerted, spawnTag, infiniteLoop);
		}
	}

	private void ChangeState(State newState)
	{
		if (state == State.SPAWNING)
		{
			LevelGameState.Instance.EventActivePlayerChanged -= OnActivePlayerChanged;
		}
		switch (newState)
		{
		case State.DONE:
			UnityEngine.Object.Destroy(this);
			break;
		case State.SPAWNING:
			base.enabled = true;
			if (infiniteLoop)
			{
				speedFactor = LevelGameState.Instance.GetInfiniteSpawnSpeedFactor();
				LevelGameState.Instance.EventActivePlayerChanged += OnActivePlayerChanged;
			}
			spawnTime = 0f;
			currentSpawnIndex = 0;
			break;
		}
		state = newState;
	}

	private void OnActivePlayerChanged(int players)
	{
		speedFactor = LevelGameState.Instance.GetInfiniteSpawnSpeedFactor();
	}
}
