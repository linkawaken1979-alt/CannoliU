using UnityEngine;

public class UnitSpawner : MonoBehaviour
{
	public enum SpawnReason
	{
		WHEN_IN_RANGE = 0,
		ON_PLAYER_COLLISION = 1,
		FROM_CODE = 2
	}

	private enum State
	{
		INITIAL = 0,
		WAITING = 1,
		SPAWNING = 2,
		DONE = 3
	}

	public SpawnReason spawnReason;

	public GameObject remoteSpawnLocation;

	public Data.UnitTypeId spawnedUnitType = Data.UnitTypeId.ZOMBIE_PAULIE;

	public float firstSpawnDelay;

	public float delayBetweenSpawns = 2f;

	public int totalSpawns = 1;

	public string spawnTag;

	private State state;

	private float nextSpawn;

	public void Start()
	{
		ChangeState(State.WAITING);
	}

	public void StartSpawning()
	{
		if (state == State.WAITING)
		{
			nextSpawn = firstSpawnDelay;
			ChangeState(State.SPAWNING);
		}
	}

	public void StopSpawning(bool destroy)
	{
		if (destroy)
		{
			ChangeState(State.DONE);
		}
		else
		{
			ChangeState(State.WAITING);
		}
	}

	public void ContinueSpawning()
	{
		ChangeState(State.SPAWNING);
	}

	public void Update()
	{
		if (state != State.SPAWNING)
		{
			return;
		}
		if (string.IsNullOrEmpty(spawnTag) && WiiUOptions.IsZombieLimitReached())
		{
			return;
		}
		nextSpawn -= Time.deltaTime;
		while (nextSpawn <= 0f)
		{
			if (totalSpawns > 0)
			{
				SpawnUnit();
				totalSpawns--;
			}
			if (totalSpawns > 0)
			{
				nextSpawn += delayBetweenSpawns;
				continue;
			}
			ChangeState(State.DONE);
			break;
		}
	}

	public void OnTriggerEnter2D(Collider2D collider)
	{
		if (spawnReason == SpawnReason.WHEN_IN_RANGE)
		{
			if (collider.gameObject.layer == Data.CAMERA_LAYER)
			{
				StartSpawning();
			}
		}
		else if (spawnReason == SpawnReason.ON_PLAYER_COLLISION && collider.gameObject.layer == Data.PLAYER_LAYER)
		{
			StartSpawning();
		}
	}

	private Vector3 GetSpawnPosition()
	{
		if (remoteSpawnLocation != null)
		{
			return remoteSpawnLocation.transform.position;
		}
		return base.transform.position;
	}

	private void SpawnUnit()
	{
		LevelGameState.Instance.SpawnNewAI(Data.UnitTypeId2Object(spawnedUnitType), GetSpawnPosition(), false, spawnTag, false);
	}

	private void ChangeState(State newState)
	{
		if (state == State.WAITING)
		{
			base.GetComponent<Rigidbody2D>().isKinematic = true;
		}
		switch (newState)
		{
		case State.WAITING:
			base.GetComponent<Rigidbody2D>().isKinematic = false;
			break;
		case State.DONE:
			Object.Destroy(this);
			break;
		}
		state = newState;
	}
}
