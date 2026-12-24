using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class HintActivator : MonoBehaviour
{
	public Data.HintTypeId hint;

	private float CHECK_INTERVAL = 0.5f;

	private Vector2 topRight;

	private Vector2 bottomLeft;

	private HintType hintType;

	private float nextCheck;

	private List<Unit> lastCollisionUnits = new List<Unit>(4);

	private List<Unit> currentCollisionUnits = new List<Unit>(4);

	private void Start()
	{
		BoxCollider2D component = GetComponent<BoxCollider2D>();
		Vector2 center = component.offset;
		Vector2 vector = component.size / 2f;
		bottomLeft = base.transform.TransformPoint(center - vector);
		topRight = base.transform.TransformPoint(center + vector);
		hintType = Data.HintTypeId2Object(hint);
		nextCheck = Random.Range(0f, CHECK_INTERVAL);
	}

	private void Update()
	{
		nextCheck -= Time.deltaTime;
		if (!(nextCheck <= 0f))
		{
			return;
		}
		int num = Physics2D.OverlapAreaNonAlloc(topRight, bottomLeft, Master.colliderHits, 1 << Data.PLAYER_LAYER);
		for (int i = 0; i < num; i++)
		{
			Collider2D collider2D = Master.colliderHits[i];
			if (collider2D != null)
			{
				Unit component = collider2D.GetComponent<Unit>();
				if (component != null && !currentCollisionUnits.Contains(component))
				{
					currentCollisionUnits.Add(component);
					LevelGameState.Instance.ShowHint(component, hintType, true);
				}
			}
		}
		for (int j = 0; j < lastCollisionUnits.Count; j++)
		{
			Unit unit = lastCollisionUnits[j];
			if (!currentCollisionUnits.Contains(unit))
			{
				LevelGameState.Instance.ShowHint(unit, hintType, false);
			}
		}
		lastCollisionUnits.Clear();
		List<Unit> list = lastCollisionUnits;
		lastCollisionUnits = currentCollisionUnits;
		currentCollisionUnits = list;
	}
}
