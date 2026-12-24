using System;
using System.Collections;
using UnityEngine;

public class LevelCheckpoint : LevelAction, IComponentTrigger, ITrigger, IUnitTrigger
{
	public int id;

	public LevelPathHelper goalNode;

	public Transform[] respawns;

	public GameObject[] unitsToRemove;

	public GameObject[] spawnHereObjectsToRemove;

	public GameObject[] objectsToEnable;

	public GameObject[] spawnHereObjectsToEnable;

	public GameObject[] objectsToDisable;

	public GameObject[] spawnHereObjectsToDisable;

	public LevelAction[] levelActions;

	public LevelAction[] spawnHereLevelActions;

	public LevelAction[] unitSpawnHereLevelActions;

	private bool wasTriggered;

	private Animator animator;

	private Unit lastSpawnedUnit;

	public Unit TriggeringUnit
	{
		get
		{
			return lastSpawnedUnit;
		}
	}

	public Component TriggeringComponent
	{
		get
		{
			return this;
		}
	}

	private void Awake()
	{
		animator = GetComponent<Animator>();
	}

	public int GetSpawnPositionCount()
	{
		if (respawns == null)
		{
			return 0;
		}
		return respawns.Length;
	}

	public Vector3 GetSpawnPosition(int index)
	{
		if (respawns == null || respawns.Length <= index)
		{
			if (respawns != null && respawns.Length > 0)
			{
				return respawns[0].position;
			}
			return Vector3.zero;
		}
		return respawns[index].position;
	}

	public Vector3 GetRandomSpawnPosition()
	{
		if (respawns == null || respawns.Length <= 0)
		{
			return Vector3.zero;
		}
		return respawns[UnityEngine.Random.Range(0, respawns.Length)].position;
	}

	public Vector3 GetRandomSpawnPosition(Func<Vector2, float> GetScore)
	{
		if (respawns == null || respawns.Length <= 0)
		{
			return Vector3.zero;
		}
		float num = float.NegativeInfinity;
		float num2 = 0f;
		int num3 = 0;
		for (int i = 0; i < respawns.Length; i++)
		{
			float num4 = GetScore(respawns[i].position);
			if (num4 > 0f)
			{
				num2 += num4;
				if (UnityEngine.Random.Range(0f, num2) <= num4)
				{
					num3 = i;
					if (num < num4)
					{
						num = num4;
					}
				}
			}
			else if (num < num4)
			{
				num = num4;
				num3 = i;
			}
		}
		return respawns[num3].position;
	}

	public override void DoAction(ITrigger trigger)
	{
		if (!wasTriggered)
		{
			wasTriggered = true;
			HasReached();
			LevelGameState.Instance.ReachCheckpoint(this);
			HasSaved();
			EnableCorrectGameObjects();
			StartCoroutine(DelayedRemoveUnits(2f));
			RunLevelActions();
		}
	}

	public void SpawnPastHere()
	{
		wasTriggered = true;
		ReachAndSaveInstantly();
	}

	public void SpawnHere()
	{
		SpawnPastHere();
		if (spawnHereObjectsToRemove != null)
		{
			GameObject[] array = spawnHereObjectsToRemove;
			foreach (GameObject gameObject in array)
			{
				if (gameObject != null)
				{
					UnityEngine.Object.DestroyImmediate(gameObject);
				}
			}
		}
		if (spawnHereObjectsToEnable != null)
		{
			GameObject[] array2 = spawnHereObjectsToEnable;
			foreach (GameObject gameObject2 in array2)
			{
				if (gameObject2 != null)
				{
					gameObject2.SetActive(true);
				}
			}
		}
		if (spawnHereObjectsToDisable != null)
		{
			GameObject[] array3 = spawnHereObjectsToDisable;
			foreach (GameObject gameObject3 in array3)
			{
				if (gameObject3 != null)
				{
					gameObject3.SetActive(false);
				}
			}
		}
		EnableCorrectGameObjects();
		RunSpawnHereLevelActions();
		RunLevelActions();
	}

	public void UnitSpawnedHere(Unit unit)
	{
		lastSpawnedUnit = unit;
		if (unitSpawnHereLevelActions == null)
		{
			return;
		}
		for (int i = 0; i < unitSpawnHereLevelActions.Length; i++)
		{
			LevelAction levelAction = unitSpawnHereLevelActions[i];
			if (levelAction != null)
			{
				levelAction.DoAction(this);
			}
		}
	}

	private void ReachAndSaveInstantly()
	{
		if (animator != null)
		{
			animator.Play("Reached", 0);
			animator.Play("Saved", 1);
			animator.Update(1f);
		}
	}

	private void HasReached()
	{
		if (animator != null)
		{
			animator.SetTrigger("reached");
		}
	}

	private void HasSaved()
	{
		if (animator != null)
		{
			Data.checkpointSoundType.PlayStationary3DSoundClip(base.transform.position);
			animator.SetTrigger("saved");
		}
	}

	private void EnableCorrectGameObjects()
	{
		if (objectsToEnable != null)
		{
			GameObject[] array = objectsToEnable;
			foreach (GameObject gameObject in array)
			{
				if (gameObject != null)
				{
					gameObject.SetActive(true);
				}
			}
		}
		if (objectsToDisable == null)
		{
			return;
		}
		GameObject[] array2 = objectsToDisable;
		foreach (GameObject gameObject2 in array2)
		{
			if (gameObject2 != null)
			{
				gameObject2.SetActive(false);
			}
		}
	}

	private IEnumerator DelayedRemoveUnits(float delay)
	{
		yield return new WaitForSeconds(delay);
		RemoveUnits();
	}

	private void RemoveUnits()
	{
		if (unitsToRemove == null)
		{
			return;
		}
		GameObject[] array = unitsToRemove;
		foreach (GameObject gameObject in array)
		{
			if (!(gameObject != null))
			{
				continue;
			}
			Collider2D collider2D = gameObject.GetComponent<Collider2D>();
			if (!(collider2D != null) || !(collider2D is BoxCollider2D))
			{
				continue;
			}
			BoxCollider2D boxCollider2D = (BoxCollider2D)collider2D;
			Vector2 pointA = boxCollider2D.transform.TransformPoint(boxCollider2D.offset - boxCollider2D.size / 2f);
			Vector2 pointB = boxCollider2D.transform.TransformPoint(boxCollider2D.offset + boxCollider2D.size / 2f);
			int num = Physics2D.OverlapAreaNonAlloc(pointA, pointB, Master.colliderHits, Data.heroAllianceType.EnemyLayerMask);
			for (int j = 0; j < num; j++)
			{
				collider2D = Master.colliderHits[j];
				if (collider2D != null)
				{
					Unit component = collider2D.GetComponent<Unit>();
					if (component != null)
					{
						component.DestroyGameObject();
					}
				}
			}
		}
	}

	private void RunLevelActions()
	{
		if (levelActions == null)
		{
			return;
		}
		for (int i = 0; i < levelActions.Length; i++)
		{
			LevelAction levelAction = levelActions[i];
			if (levelAction != null)
			{
				levelAction.DoAction(this);
			}
		}
	}

	private void RunSpawnHereLevelActions()
	{
		if (levelActions == null)
		{
			return;
		}
		for (int i = 0; i < spawnHereLevelActions.Length; i++)
		{
			LevelAction levelAction = spawnHereLevelActions[i];
			if (levelAction != null)
			{
				levelAction.DoAction(this);
			}
		}
	}
}
