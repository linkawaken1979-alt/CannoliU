using System.Collections.Generic;
using UnityEngine;

public class UnitSpike : MonoBehaviour
{
	private const float RE_DAMAGE_TIME = 1f;

	public Transform[] damagePoints;

	private List<RecentEvent<DamageableMonoBehaviour>> recentHits = new List<RecentEvent<DamageableMonoBehaviour>>(8);

	private Unit unit;

	private void Awake()
	{
		unit = GetComponent<Unit>();
	}

	private void Update()
	{
		if (!(unit != null) || !unit.IsAlive)
		{
			return;
		}
		while (recentHits.Count > 0 && recentHits[0].TimeAgo >= 1f)
		{
			recentHits.RemoveAt(0);
		}
		int enemyLayerMask = unit.EnemyLayerMask;
		for (int i = 0; i < damagePoints.Length; i++)
		{
			Transform transform = damagePoints[i];
			if (!(transform != null))
			{
				continue;
			}
			Vector2 vector = transform.position;
			int num = Physics2D.OverlapPointNonAlloc(vector, Master.colliderHits, enemyLayerMask);
			for (int j = 0; j < num; j++)
			{
				DamageableMonoBehaviour damageable = Master.colliderHits[j].GetComponent<DamageableMonoBehaviour>();
				if (damageable != null && recentHits.Find((RecentEvent<DamageableMonoBehaviour> recentHit) => recentHit.Data == damageable) == null)
				{
					recentHits.Add(new RecentEvent<DamageableMonoBehaviour>(damageable));
					damageable.TakeDamage(10f, null, Data.meleeDamageType, vector, Vector2.zero, unit.Velocity, false, false, unit);
				}
			}
		}
	}
}
