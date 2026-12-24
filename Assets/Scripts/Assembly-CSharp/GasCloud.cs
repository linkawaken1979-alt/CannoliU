using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GasCloud : ProjectileAddOn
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

	private const float LIFE_TIME = 0.54f;

	private const float PARTICLE_X_VELOCITY = 5f;

	private const float PARTICLE_EXPAND_VELOCITY = 1f;

	private const float GRAVITY_FACTOR = -0.5f;

	private Vector2 gravity;

	private Queue<TimedPosition> lastPositions = new Queue<TimedPosition>();

	private static List<TimedPosition> recycledPosition = new List<TimedPosition>();

	private int lastIndex;

	private bool disableDamage;

	private Projectile projectile;

	private new ParticleSystem particleSystem;

	private SpriteRenderer weaponRootSpriteRenderer;

	public override void Init(Projectile projectile)
	{
		this.projectile = projectile;
		weaponRootSpriteRenderer = projectile.ActiveWeapon.WeaponRoot.GetComponent<SpriteRenderer>();
		particleSystem = base.transform.parent.GetComponentInChildren<ParticleSystem>();
		gravity = -0.25f * Physics2D.gravity;
		UpdateBeforeHit(projectile.WeaponHolder.HittableLayerMask);
		StartCoroutine(CheckForEndOfAttack());
	}

	public override void UpdateBeforeHit(int layerMask)
	{
		while (lastPositions.Count > 1 && lastPositions.Peek().TimePassed > 0.54f)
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

	public override void OnDecoupled()
	{
		disableDamage = true;
		particleSystem.enableEmission = false;
		projectile.ActiveWeapon.StopWeaponSound();
	}

	public override void OnWeaponHolderDeath()
	{
		disableDamage = true;
		particleSystem.enableEmission = false;
		projectile.ActiveWeapon.StopWeaponSound();
	}

	private IEnumerator CheckForEndOfAttack()
	{
		yield return null;
		while (weaponRootSpriteRenderer != null && weaponRootSpriteRenderer.sprite != null)
		{
			string spriteName = weaponRootSpriteRenderer.sprite.name;
			if (!spriteName.StartsWith("BurpingHeadLady") || spriteName.EndsWith("1") || !weaponRootSpriteRenderer.enabled)
			{
				break;
			}
			yield return null;
		}
		disableDamage = true;
		if (particleSystem != null)
		{
			particleSystem.enableEmission = false;
		}
		if (projectile != null && projectile.ActiveWeapon != null)
		{
			projectile.ActiveWeapon.StopWeaponSound();
		}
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
		float fixedDeltaTime = Time.fixedDeltaTime;
		float steps = timePassed / fixedDeltaTime;
		for (int i = -1; i <= 1; i++)
		{
			Vector2 end = timedPosition.Position + Misc.GravityEffect(gravity, steps, fixedDeltaTime);
			end.x += ((!projectile.FacingRight) ? (-1f) : 1f) * 5f * timePassed;
			end.y += (float)i * 1f * timePassed;
			if (i == 0)
			{
				end.x += 1f * timePassed;
			}
			int num = Physics2D.LinecastNonAlloc(start, end, Master.raycastHits, layerMask);
			for (int j = 0; j < num; j++)
			{
				action(Master.raycastHits[j].collider);
			}
		}
	}
}
