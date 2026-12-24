using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZeppelinArmor : DamageableMonoBehaviour, ITrigger
{
	public delegate void ZeppelinEvent(ZeppelinArmor armor);

	public List<GameObject> startPieces;

	public List<GameObject> finalPieces;

	public LevelAction onDeath;

	private float remainingHitpoints;

	private float hitPointsPerPiece;

	private float nextPieceLost;

	private float playerDamageFactor;

	public event ZeppelinEvent EventLostArmor;

	public event ZeppelinEvent EventLostAllArmor;

	private void Awake()
	{
		remainingHitpoints = Data.destructableZeppelinArmor.StartHitPoints;
		hitPointsPerPiece = remainingHitpoints / ((float)startPieces.Count + 1f);
		nextPieceLost = remainingHitpoints - hitPointsPerPiece;
		StartCoroutine(DelayedInit());
	}

	private IEnumerator DelayedInit()
	{
		yield return null;
		playerDamageFactor = LevelGameState.Instance.GetBossArmorFactor();
		LevelGameState.Instance.EventActivePlayerChanged += OnActivePlayersChanged;
	}

	public override DamageableMonoBehaviour ActualDamageableMonoBehaviour()
	{
		return this;
	}

	public override bool CanBreakThrowable()
	{
		return false;
	}

	public override void CollisionWithoutDamage(Vector2 impactVelocity)
	{
	}

	public override bool HasContactWithProjectiles()
	{
		return true;
	}

	public override bool HasOneCollisionLimit()
	{
		return false;
	}

	public override bool IsSoftPathBlocker()
	{
		return false;
	}

	public override bool OverwritesImpactEffect()
	{
		return false;
	}

	public override bool PenetratingProjectilesCanPass()
	{
		return false;
	}

	public override void Push(Vector2 pushVelocity, Object sourceObject)
	{
	}

	public override bool RemoveProjectiles()
	{
		return true;
	}

	public override bool StopsFlameThrower(Vector2 direction)
	{
		return false;
	}

	public override void TakeDamage(float amount, WeaponType weaponType, DamageType damageType, Vector2 impactPosition, Vector2 impactVelocity, Vector2 pushVelocity, bool ignoreDamageReduction, bool headShotAllowed, Object sourceObject)
	{
		if (amount > 0f && remainingHitpoints > 0f)
		{
			amount *= playerDamageFactor;
			if (damageType.IsExplosive)
			{
				amount *= 3f;
			}
			remainingHitpoints = Mathf.Max(0f, remainingHitpoints - amount);
			while (remainingHitpoints <= nextPieceLost)
			{
				nextPieceLost -= hitPointsPerPiece;
				RemovePiece(impactPosition);
			}
			if (remainingHitpoints <= 0f)
			{
				OnDeath();
			}
		}
	}

	public override void TakeFatalDamage(Vector2 impactVelocity, Object sourceObject)
	{
		TakeDamage(remainingHitpoints, null, Data.nullDamageType, base.transform.position, Vector2.zero, Vector2.zero, true, false, null);
	}

	public void EnableColliders(bool enabled)
	{
		for (int i = 0; i < startPieces.Count; i++)
		{
			GameObject gameObject = startPieces[i];
			if (gameObject != null)
			{
				Collider2D collider2D = gameObject.GetComponent<Collider2D>();
				if (collider2D != null)
				{
					collider2D.enabled = enabled;
				}
			}
		}
		for (int j = 0; j < finalPieces.Count; j++)
		{
			GameObject gameObject2 = finalPieces[j];
			if (gameObject2 != null)
			{
				Collider2D collider2D2 = gameObject2.GetComponent<Collider2D>();
				if (collider2D2 != null)
				{
					collider2D2.enabled = enabled;
				}
			}
		}
	}

	public void RemoveAllPieces()
	{
		for (int i = 0; i < startPieces.Count; i++)
		{
			GameObject gameObject = startPieces[i];
			if (gameObject != null)
			{
				Object.Destroy(gameObject);
			}
		}
		for (int j = 0; j < finalPieces.Count; j++)
		{
			GameObject gameObject2 = finalPieces[j];
			if (gameObject2 != null)
			{
				Object.Destroy(gameObject2);
			}
		}
		startPieces.Clear();
		finalPieces.Clear();
		if (EventLostAllArmor != null)
		{
			EventLostAllArmor(this);
		}
	}

	private void OnDeath()
	{
		for (int i = 0; i < startPieces.Count; i++)
		{
			GameObject gameObject = startPieces[i];
			if (gameObject != null)
			{
				RemovePiece(gameObject);
			}
		}
		for (int j = 0; j < finalPieces.Count; j++)
		{
			GameObject gameObject2 = finalPieces[j];
			if (gameObject2 != null)
			{
				RemovePiece(gameObject2);
			}
		}
		if (onDeath != null)
		{
			onDeath.DoAction(this);
		}
		Collider2D collider2D = base.GetComponent<Collider2D>();
		if (collider2D != null)
		{
			Object.Destroy(collider2D);
		}
		Object.Destroy(this);
	}

	private void RemovePiece(Vector2 lastImpactPosition)
	{
		GameObject gameObject = null;
		float num = float.PositiveInfinity;
		for (int i = 0; i < startPieces.Count; i++)
		{
			GameObject gameObject2 = startPieces[i];
			if (gameObject2 != null)
			{
				float sqrMagnitude = (lastImpactPosition - (Vector2)gameObject2.transform.position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					gameObject = gameObject2;
				}
			}
		}
		if (gameObject != null)
		{
			RemovePiece(gameObject);
		}
	}

	private void RemovePiece(GameObject piece)
	{
		Vector3 position = piece.transform.position;
		foreach (Transform item in piece.transform)
		{
			Collider2D collider2D = item.GetComponent<Collider2D>();
			if (collider2D != null && !collider2D.enabled)
			{
				item.parent = null;
				Rigidbody2D rigidbody2D = item.gameObject.AddMissingComponent<Rigidbody2D>();
				rigidbody2D.velocity = new Vector2(Random.Range(-4f, 4f), Random.Range(-1f, 2f));
				rigidbody2D.angularVelocity = Random.Range(-700f, 700f);
				collider2D.enabled = true;
			}
		}
		Data.destructableZeppelinArmor.ExplodingPartsType.SpawnParts(position, Misc.GetObjectSizeByRenderer(piece), null, Vector2.zero);
		startPieces.Remove(piece);
		Object.Destroy(piece);
		if (EventLostArmor != null)
		{
			EventLostArmor(this);
		}
	}

	private void OnActivePlayersChanged(int activePlayers)
	{
		playerDamageFactor = LevelGameState.Instance.GetBossArmorFactor();
	}
}
