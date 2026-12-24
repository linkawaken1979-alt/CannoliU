using System;
using System.Collections;
using UnityEngine;

public class Destructable : DamageableMonoBehaviour, IDestructableTrigger, ITrigger
{
	public Data.DestructableTypeId destructableTypeId;

	public LevelAction onDestroyed;

	public LevelAction onHPChange;

	private bool deathIsBeingDelayed;

	private DestructableType destructableType;

	private bool shakeAway;

	private bool shakeBack;

	private float shakeTimer;

	private float shakeSpeed;

	private Vector3 startPositionBeforeShake;

	private Vector3 targetShakePosition;

	private Vector2 objectSize;

	private bool destroyOnUnitCollision;

	private Animator animator;

	public float HitPoints { get; private set; }

	public bool IsInvulnerable { get; set; }

	public Destructable TriggeringDestructable
	{
		get
		{
			return this;
		}
	}

	public bool IsAlive
	{
		get
		{
			return HitPoints > 0f;
		}
	}

	public bool DestroyOnUnitCollision
	{
		get
		{
			return destructableType.DestroyOnUnitCollision || destroyOnUnitCollision;
		}
	}

	public bool DestroyOnAnyCollision
	{
		get
		{
			return destructableType.DestroyOnAnyCollision;
		}
	}

	public event Action<Destructable> EventDeath;

	public override bool HasContactWithProjectiles()
	{
		return IsAlive || deathIsBeingDelayed;
	}

	public override DamageableMonoBehaviour ActualDamageableMonoBehaviour()
	{
		return this;
	}

	public override bool CanBreakThrowable()
	{
		return destructableType.CanBreakThrowable;
	}

	public override bool HasOneCollisionLimit()
	{
		return destructableType.HasOneCollisionLimit;
	}

	public override bool RemoveProjectiles()
	{
		return !base.GetComponent<Collider2D>().isTrigger;
	}

	public override bool PenetratingProjectilesCanPass()
	{
		return false;
	}

	public override bool IsSoftPathBlocker()
	{
		return destructableType.SoftPathBlocker;
	}

	public override bool StopsFlameThrower(Vector2 direction)
	{
		return base.GetComponent<Collider2D>() != null && !base.GetComponent<Collider2D>().isTrigger;
	}

	public override bool OverwritesImpactEffect()
	{
		return destructableType.OverwritesImpactEffect;
	}

	public override void Push(Vector2 pushVelocity, UnityEngine.Object sourceObject)
	{
		Rigidbody2D rigidbody2D = base.GetComponent<Rigidbody2D>();
		if (rigidbody2D != null)
		{
			Vector2 velocity = rigidbody2D.velocity;
			velocity += pushVelocity;
			rigidbody2D.velocity = velocity;
		}
	}

	public void SetHealth(float newHealth)
	{
		if (HitPoints > 0f)
		{
			HitPoints = Mathf.Min(newHealth, destructableType.StartHitPoints);
		}
	}

	public override void TakeDamage(float amount, WeaponType weaponType, DamageType damageType, Vector2 impactPosition, Vector2 impactVelocity, Vector2 pushVelocity, bool ignoreDamageReduction, bool headShotAllowed, UnityEngine.Object sourceObject)
	{
		if (!(amount > 0f) || !damageType.CanDestroyDestructables || IsInvulnerable)
		{
			return;
		}
		if (HitPoints > 0f)
		{
			amount *= damageType.DestructableDamageFactor;
			HitPoints = Mathf.Max(0f, HitPoints - amount);
			if (onHPChange != null)
			{
				onHPChange.DoAction(this);
			}
			if (HitPoints <= 0f)
			{
				if (destructableType.DestroyDelayTime > 0f)
				{
					StartCoroutine(DelayDeath(sourceObject, damageType));
				}
				else
				{
					OnDeath(impactVelocity, pushVelocity, sourceObject, damageType);
				}
			}
			else
			{
				OnNonLethalHit();
			}
		}
		if (base.GetComponent<Rigidbody2D>() != null && (pushVelocity.x != 0f || pushVelocity.y != 0f))
		{
			Vector2 velocity = base.GetComponent<Rigidbody2D>().velocity;
			float num = Mathf.Max(velocity.sqrMagnitude, pushVelocity.sqrMagnitude);
			velocity += pushVelocity / base.GetComponent<Rigidbody2D>().mass * 15f;
			float sqrMagnitude = velocity.sqrMagnitude;
			if (sqrMagnitude > num)
			{
				velocity *= Mathf.Sqrt(num / sqrMagnitude);
			}
			base.GetComponent<Rigidbody2D>().velocity = velocity;
		}
		if (destructableType.HitSoundType != null)
		{
			destructableType.HitSoundType.PlayStationary3DSoundClip(base.transform.position);
		}
		if (destructableType.OverwritesImpactEffect && (impactVelocity.x != 0f || impactVelocity.y != 0f))
		{
			float angle = Mathf.Atan2(impactVelocity.y, 0f - impactVelocity.x) * 57.29578f;
			destructableType.OverwritingImpactEffect.Show(impactPosition, angle);
		}
	}

	public override void CollisionWithoutDamage(Vector2 impactVelocity)
	{
		if (destructableType.SoftPathBlocker)
		{
			TakeFatalDamage(impactVelocity, null);
		}
	}

	public override void TakeFatalDamage(Vector2 impactVelocity, UnityEngine.Object sourceObject)
	{
		TakeDamage(HitPoints, null, Data.nullDamageType, base.transform.position, impactVelocity, Vector2.zero, true, false, sourceObject);
	}

	public void OnUnitTrigger(Unit unit)
	{
		if (DestroyOnUnitCollision)
		{
			TakeFatalDamage(unit.Velocity * 5f, unit);
		}
	}

	public void OnUnitCollision(Unit unit)
	{
		if (DestroyOnUnitCollision)
		{
			TakeFatalDamage(unit.Velocity * 5f, unit);
		}
	}

	public void ActivateDestructionOnUnitCollision()
	{
		destroyOnUnitCollision = true;
	}

	private void OnNonLethalHit()
	{
		if (animator != null)
		{
			animator.SetFloat(Data.ANIMATOR_HP_PARAMATER, HitPoints / destructableType.StartHitPoints);
		}
		Shake();
	}

	private IEnumerator ShakeRoutine()
	{
		while (shakeAway || shakeBack)
		{
			shakeTimer += Time.deltaTime * shakeSpeed;
			base.transform.position = Vector3.Lerp(startPositionBeforeShake, targetShakePosition, shakeTimer);
			if (base.gameObject.transform.position == targetShakePosition)
			{
				if (shakeAway)
				{
					shakeTimer = 0f;
					shakeAway = false;
					shakeBack = true;
					targetShakePosition = startPositionBeforeShake;
					startPositionBeforeShake = base.gameObject.transform.position;
				}
				else if (shakeBack)
				{
					shakeBack = false;
				}
			}
			yield return null;
		}
	}

	public void Preload()
	{
		destructableType.Preload();
	}

	private void Awake()
	{
		destructableType = Data.DestructableTypeId2Object(destructableTypeId);
		HitPoints = destructableType.StartHitPoints;
		animator = GetComponent<Animator>();
		objectSize = Misc.GetObjectSizeByRenderer(base.gameObject);
	}

	private void Shake()
	{
		if (destructableType.ImpactShakeDirection != Vector2.zero && !shakeAway && !shakeBack)
		{
			shakeTimer = 0f;
			shakeAway = true;
			shakeSpeed = 25f;
			startPositionBeforeShake = base.gameObject.transform.position;
			targetShakePosition = startPositionBeforeShake + new Vector3(destructableType.ImpactShakeDirection.x, destructableType.ImpactShakeDirection.y, 0f);
			StartCoroutine(ShakeRoutine());
		}
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		if (DestroyOnAnyCollision)
		{
			TakeFatalDamage(collision.relativeVelocity, collision.collider.gameObject);
		}
	}

	private IEnumerator DelayDeath(UnityEngine.Object perpetrator, DamageType damageType)
	{
		deathIsBeingDelayed = true;
		if (destructableType.AboutToBeDestroyedEffect != null)
		{
			Vector3 groundPosition = base.transform.position;
			RaycastHit2D hit = Physics2D.Raycast(groundPosition, new Vector2(0f, -1f), 50f, 1 << Data.WORLD_LAYER);
			if ((bool)hit)
			{
				groundPosition = new Vector3(hit.point.x, hit.point.y, 0f);
			}
			destructableType.AboutToBeDestroyedEffect.Show(groundPosition, 0f, false, destructableType.AboutToBeDestroyedEffectScale, destructableType.AboutToBeDestroyedEffectLayer);
		}
		else if (destructableType.AboutToBeDestroyedEffectOnObject != null)
		{
			Transform effectTransform = Misc.FindChildRecursively(base.transform, destructableType.AboutToBeDestroyedEffectOnObject);
			if (effectTransform != null)
			{
				effectTransform.gameObject.SetActive(true);
			}
		}
		ExplosionEffectType explosionEffectType = destructableType.ExplosionEffectType;
		if (explosionEffectType != null)
		{
			float range = explosionEffectType.Range;
			if (range > 0f)
			{
				AIController.WarnForDanger(base.transform.position, range, destructableType.DestroyDelayTime, explosionEffectType.LastTickTime, false, perpetrator);
			}
		}
		yield return new WaitForSeconds(destructableType.DestroyDelayTime);
		deathIsBeingDelayed = false;
		OnDeath(new Vector2(0f, 0f), new Vector2(0f, 0f), perpetrator, damageType);
	}

	private void OnDeath(Vector2 impactVelocity, Vector2 pushVelocity, UnityEngine.Object perpetrator, DamageType damageType)
	{
		if (destructableType.IncrementCarsStat)
		{
			UpdateCarsDestroyedStat(perpetrator, damageType);
		}
		if (EventDeath != null)
		{
			EventDeath(this);
		}
		Vector2 extraVelocity = ((pushVelocity.x != 0f || pushVelocity.y != 0f) ? pushVelocity : (impactVelocity / 5f));
		if (onDestroyed != null)
		{
			onDestroyed.DoAction(this);
		}
		if (animator != null)
		{
			animator.SetFloat(Data.ANIMATOR_HP_PARAMATER, -1f);
		}
		if (destructableType.ExplosionEffectType != null)
		{
			destructableType.ExplosionEffectType.Explode(base.gameObject, null, perpetrator, 0f, base.transform.position, false);
		}
		PlayDestructionSound();
		if (destructableType.ExplodingPartsType != null)
		{
			destructableType.ExplodingPartsType.SpawnParts(base.transform.position, objectSize, base.gameObject, extraVelocity);
			if (destructableType.AdditionalExplodingPartsType != null)
			{
				destructableType.AdditionalExplodingPartsType.SpawnParts(base.transform.position, new Vector2(0f, 0f), base.gameObject, extraVelocity);
			}
		}
		if (destructableType.DecoupleChildren)
		{
			if (pushVelocity.x == 0f && pushVelocity.y == 0f)
			{
				DecoupleChildren(impactVelocity);
			}
			else
			{
				DecoupleChildren(pushVelocity);
			}
		}
		if (destructableType.LifeTimeWhenDestroyed != 0f)
		{
			if (destructableType.DestroyedSpritePath != null)
			{
				SpriteRenderer component = GetComponent<SpriteRenderer>();
				if (component != null)
				{
					component.sprite = Resources.Load<Sprite>(destructableType.DestroyedSpritePath);
				}
			}
			if (base.GetComponent<Collider2D>() != null && base.GetComponent<Collider2D>().isTrigger)
			{
				base.GetComponent<Collider2D>().enabled = false;
			}
			if (destructableType.LifeTimeWhenDestroyed > 0f)
			{
				UnityEngine.Object.Destroy(base.gameObject, destructableType.LifeTimeWhenDestroyed);
			}
		}
		else if (destructableType.DestroyRoot)
		{
			UnityEngine.Object.Destroy(base.gameObject.transform.root.gameObject);
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private void PlayDestructionSound()
	{
		if (destructableType.DestructionSoundType != null)
		{
			destructableType.DestructionSoundType.PlayStationary3DSoundClip(base.transform.position);
		}
	}

	private void DecoupleChildren(Vector2 extraVelocity)
	{
		Transform[] array = new Transform[base.gameObject.transform.childCount];
		int num = 0;
		foreach (Transform item in base.gameObject.transform)
		{
			array[num++] = item;
		}
		float magnitude = extraVelocity.magnitude;
		Transform[] array2 = array;
		foreach (Transform transform2 in array2)
		{
			transform2.parent = null;
			transform2.gameObject.SetActive(true);
			if ((bool)transform2.GetComponent<SpriteRenderer>())
			{
				transform2.GetComponent<SpriteRenderer>().enabled = true;
			}
			if (transform2.GetComponent<BoxCollider2D>() != null)
			{
				transform2.GetComponent<BoxCollider2D>().enabled = true;
			}
			if (transform2.GetComponent<PolygonCollider2D>() != null)
			{
				transform2.GetComponent<PolygonCollider2D>().enabled = true;
			}
			if (transform2.GetComponent<CircleCollider2D>() != null)
			{
				transform2.GetComponent<CircleCollider2D>().enabled = true;
			}
			if (transform2.GetComponent<Rigidbody2D>() != null)
			{
				transform2.GetComponent<Rigidbody2D>().isKinematic = false;
				Vector2 vector = new Vector2(UnityEngine.Random.Range(0f - magnitude, magnitude) / 2f, UnityEngine.Random.Range(magnitude / 4f, magnitude / 2f));
				transform2.GetComponent<Rigidbody2D>().velocity = new Vector2(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(0f, -1f)) * 0.25f + vector;
				transform2.GetComponent<Rigidbody2D>().AddTorque(UnityEngine.Random.Range(-10f, 10f));
				transform2.GetComponent<Rigidbody2D>().AddTorque(UnityEngine.Random.Range(-10f, 10f) * magnitude);
			}
		}
	}

	private void UpdateCarsDestroyedStat(UnityEngine.Object perpetrator, DamageType damageType)
	{
		if (perpetrator != null && perpetrator is Unit && ((Unit)perpetrator).UnitAllianceType.IsHero)
		{
			Stats.UpdateCarsDestroyed(1);
		}
		if (perpetrator != null && perpetrator is GameObject)
		{
			Projectile component = ((GameObject)perpetrator).GetComponent<Projectile>();
			if (component != null && component.SourceAllianceType != null && component.SourceAllianceType.IsHero)
			{
				Stats.UpdateCarsDestroyed(1);
			}
		}
		if (perpetrator == null && damageType.IsFire)
		{
			Stats.UpdateCarsDestroyed(1);
		}
	}
}
