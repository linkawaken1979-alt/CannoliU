using UnityEngine;

public class LookForward : MonoBehaviour
{
	private Rigidbody2D cachedRigidbody2D;

	public void Awake()
	{
		cachedRigidbody2D = GetComponent<Rigidbody2D>();
	}

	private void FixedUpdate()
	{
		Vector2 velocity = cachedRigidbody2D.velocity;
		if (velocity.x != 0f || velocity.y != 0f)
		{
			if (base.transform.localScale.x < 0f)
			{
				float z = Mathf.Atan2(0f - velocity.y, 0f - velocity.x) * 57.29578f;
				base.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, z));
			}
			else
			{
				float z2 = Mathf.Atan2(velocity.y, velocity.x) * 57.29578f;
				base.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, z2));
			}
		}
	}
}
