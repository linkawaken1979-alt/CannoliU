using UnityEngine;

public class ColliderAnimator : MonoBehaviour
{
	public float colliderExtraHeightFactor = 1f;

	public BoxCollider2D boxCollider2D;

	private Vector2 startSize;

	private Vector2 startCenter;

	private void Awake()
	{
		if (boxCollider2D == null)
		{
			Object.Destroy(this);
			return;
		}
		startCenter = boxCollider2D.offset;
		startSize = boxCollider2D.size;
	}

	private void Update()
	{
		Vector2 center = startCenter;
		Vector2 size = startSize;
		float num = size.y * colliderExtraHeightFactor;
		center.y += (num - size.y) / 2f;
		size.y = num;
		boxCollider2D.offset = center;
		boxCollider2D.size = size;
	}
}
