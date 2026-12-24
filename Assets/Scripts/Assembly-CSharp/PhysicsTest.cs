using UnityEngine;

public class PhysicsTest : MonoBehaviour
{
	public Vector2 startVelocity;

	private Vector2 lastVelocity;

	private void Awake()
	{
		base.GetComponent<Rigidbody2D>().velocity = startVelocity;
		lastVelocity = startVelocity;
	}

	private void FixedUpdate()
	{
		Vector2 vector = (lastVelocity + Time.fixedDeltaTime * Physics2D.gravity * base.GetComponent<Rigidbody2D>().gravityScale) * (1f - Time.fixedDeltaTime * base.GetComponent<Rigidbody2D>().drag);
		Vector2 vector2 = vector - base.GetComponent<Rigidbody2D>().velocity;
		Debug.Log(Time.frameCount + " diff " + vector2.y + " vel " + base.GetComponent<Rigidbody2D>().velocity.y + " prediction " + vector.y + " pos " + base.transform.position.y);
		lastVelocity = base.GetComponent<Rigidbody2D>().velocity;
	}
}
