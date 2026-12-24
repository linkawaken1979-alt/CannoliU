using UnityEngine;

public class DestroyUnitInside : MonoBehaviour
{
	private void OnTriggerEnter2D(Collider2D collider2D)
	{
		if ((bool)collider2D.GetComponent<Unit>())
		{
			Unit component = collider2D.GetComponent<Unit>();
			component.TakeFatalDamage(Vector2.zero, this);
		}
	}
}
