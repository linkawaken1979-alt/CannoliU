using System.Collections.Generic;
using UnityEngine;

public class Fire : MonoBehaviour
{
	private static float DAMAGE_PER_SECONDS = 25f;

	private static List<Unit> damagedUnits = new List<Unit>();

	private void OnTriggerStay2D(Collider2D col2D)
	{
		Unit component = col2D.GetComponent<Unit>();
		if (component != null && component.IsAlive && !damagedUnits.Contains(component))
		{
			damagedUnits.Add(component);
			component.TakeDamage(DAMAGE_PER_SECONDS * Time.fixedDeltaTime, null, Data.fireDamageType, Vector2.zero, Vector2.zero, Vector2.zero, true, false, this);
		}
	}

	public static void OnFixedUpdate()
	{
		damagedUnits.Clear();
	}
}
