using System.Collections.Generic;
using UnityEngine;

public class AnchorBehaviour : MonoBehaviour
{
	private class RecentHit
	{
		public Unit Unit { get; private set; }

		public float TimeOfHit { get; private set; }

		public float TimeAgo
		{
			get
			{
				return Time.timeSinceLevelLoad - TimeOfHit;
			}
		}

		public RecentHit(Unit unit)
		{
			Unit = unit;
			TimeOfHit = Time.timeSinceLevelLoad;
		}

		public void NewHit()
		{
			TimeOfHit = Time.timeSinceLevelLoad;
		}
	}

	public float damage = 10f;

	public float timeBetweenHits = 2f;

	public float maxPushVelocity = 8f;

	private List<RecentHit> recentHits = new List<RecentHit>();

	private void OnTriggerEnter2D(Collider2D collider)
	{
		if (collider == null)
		{
			return;
		}
		Unit unit = collider.GetComponent<Unit>();
		if (!(unit != null))
		{
			return;
		}
		RecentHit recentHit = recentHits.Find((RecentHit rh) => rh.Unit == unit);
		if (recentHit == null)
		{
			recentHit = new RecentHit(unit);
			recentHits.Add(recentHit);
		}
		else
		{
			if (recentHit.TimeAgo < timeBetweenHits)
			{
				return;
			}
			recentHit.NewHit();
		}
		Vector2 velocity = base.GetComponent<Rigidbody2D>().velocity;
		float sqrMagnitude = velocity.sqrMagnitude;
		if (sqrMagnitude > maxPushVelocity * maxPushVelocity)
		{
			velocity *= maxPushVelocity / Mathf.Sqrt(sqrMagnitude);
		}
		unit.TakeDamage(damage, null, Data.meleeDamageType, base.transform.position, velocity, velocity, false, false, this);
	}
}
