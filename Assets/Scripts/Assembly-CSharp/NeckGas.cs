using System;
using System.Collections.Generic;
using UnityEngine;

public class NeckGas : ProjectileAddOn
{
	private class TimedPosition
	{
		private float spawnedTime;

		public float TimePassed
		{
			get
			{
				return Time.timeSinceLevelLoad - spawnedTime;
			}
		}

		public Vector2 Position { get; private set; }

		public void Use(Vector2 position)
		{
			spawnedTime = Time.timeSinceLevelLoad;
			Position = position;
		}
	}

	private const float LIFE_TIME = 0.4f;

	private const float PARTICLE_X_EXPAND_VELOCITY = 1f;

	private const float PARTICLE_Y_VELOCITY = 3.3f;

	private Queue<TimedPosition> lastPositions = new Queue<TimedPosition>();

	private static List<TimedPosition> recycledPosition = new List<TimedPosition>();

	private int lastIndex;

	private bool disableDamage;

	public override void Init(Projectile projectile)
	{
		UpdateBeforeHit(projectile.WeaponHolder.HittableLayerMask);
	}

	public override void UpdateBeforeHit(int layerMask)
	{
		while (lastPositions.Count > 1 && lastPositions.Peek().TimePassed > 0.4f)
		{
			recycledPosition.Add(lastPositions.Dequeue());
		}
		TimedPosition timedPosition;
		if (recycledPosition.Count > 0)
		{
			timedPosition = recycledPosition[recycledPosition.Count - 1];
			recycledPosition.RemoveAt(recycledPosition.Count - 1);
		}
		else
		{
			timedPosition = new TimedPosition();
		}
		timedPosition.Use(base.transform.position);
		lastPositions.Enqueue(timedPosition);
	}

	public override void OnWeaponHolderDeath()
	{
		disableDamage = true;
		base.transform.parent.GetComponentInChildren<ParticleSystem>().enableEmission = false;
	}

	public override void ForEachHit(Action<Collider2D> action, int layerMask)
	{
		if (disableDamage || lastPositions.Count <= 0)
		{
			return;
		}
		Vector2 start = base.transform.position;
		TimedPosition timedPosition = lastPositions.Peek();
		float timePassed = timedPosition.TimePassed;
		for (int i = -1; i <= 1; i++)
		{
			Vector2 position = timedPosition.Position;
			position.x += (float)i * 1f * timePassed;
			position.y += 3.3f * timePassed;
			if (i == 0)
			{
				position.y += 1f * timePassed;
			}
			int num = Physics2D.LinecastNonAlloc(start, position, Master.raycastHits, layerMask);
			for (int j = 0; j < num; j++)
			{
				action(Master.raycastHits[j].collider);
			}
		}
	}
}
