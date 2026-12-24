using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class LevelAllEnemiesDeadTrigger : MonoBehaviour, ITrigger
{
	public LevelAction levelAction;

	private List<Unit> aliveEnemies = new List<Unit>();

	private BoxCollider2D unitCheck;

	private void Awake()
	{
		unitCheck = GetComponent<BoxCollider2D>();
	}

	private void Update()
	{
		if (aliveEnemies.Count > 0 && (aliveEnemies[0] == null || !aliveEnemies[0].IsAlive))
		{
			aliveEnemies.RemoveAll((Unit u) => u == null || !u.IsAlive);
		}
		if (aliveEnemies.Count <= 0)
		{
			AddAliveUnitsToList();
			if (aliveEnemies.Count <= 0)
			{
				levelAction.DoAction(this);
				Object.Destroy(this);
			}
		}
	}

	private void AddAliveUnitsToList()
	{
		Vector2 center = unitCheck.offset;
		Vector2 vector = unitCheck.size / 2f;
		Vector2 pointA = base.transform.TransformPoint(center - vector);
		Vector2 pointB = base.transform.TransformPoint(center + vector);
		int num = Physics2D.OverlapAreaNonAlloc(pointA, pointB, Master.colliderHits, Data.heroAllianceType.EnemyLayerMask);
		for (int i = 0; i < num; i++)
		{
			Collider2D collider2D = Master.colliderHits[i];
			Unit component = collider2D.GetComponent<Unit>();
			if (component != null && component.IsAlive && !aliveEnemies.Contains(component))
			{
				aliveEnemies.Add(component);
			}
		}
	}
}
