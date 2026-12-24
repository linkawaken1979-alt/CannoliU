using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class SpawnInfo : MonoBehaviour, ISpawnInfo
{
	public Data.SpawnType closerToGoal = Data.SpawnType.GANGSTERS;

	public Data.SpawnType furtherFromGoal = Data.SpawnType.GANGSTERS;

	private BoxCollider2D boxCollider2D;

	private void Awake()
	{
		boxCollider2D = GetComponent<BoxCollider2D>();
	}

	public bool ContainsPoint(Vector3 point)
	{
		if (boxCollider2D == null)
		{
			return false;
		}
		Vector2 center = boxCollider2D.offset;
		Vector2 vector = boxCollider2D.size / 2f;
		Vector3 vector2 = base.transform.InverseTransformPoint(point);
		vector2.x -= center.x;
		vector2.y -= center.y;
		return 0f - vector.x <= vector2.x && vector2.x <= vector.x && 0f - vector.y <= vector2.y && vector2.y <= vector.y;
	}

	public Data.SpawnType CloserToGoalSpawnType()
	{
		return closerToGoal;
	}

	public Data.SpawnType FurtherFromGoalSpawnType()
	{
		return furtherFromGoal;
	}
}
