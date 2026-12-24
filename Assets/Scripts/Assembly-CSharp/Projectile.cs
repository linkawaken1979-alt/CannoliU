using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
	public class ExplosionPrediction
	{
		public bool WillExplode { get; private set; }

		public float ExplosionTime { get; private set; }

		public float TimeUnilExplosion
		{
			get
			{
				return Mathf.Max(0f, ExplosionTime - Time.timeSinceLevelLoad);
			}
		}

		public Vector2 Position { get; private set; }

		public ExplosionPrediction(bool willExplode, float timeUntilExplosion, Vector2 position)
		{
			WillExplode = willExplode;
			ExplosionTime = Time.timeSinceLevelLoad + timeUntilExplosion;
			Position = position;
		}
	}

	private List<DamageableMonoBehaviour> hitDamageables = new List<DamageableMonoBehaviour>();

	private ProjectileType projectileType;

	private float creationTime;

	private bool throwable;

	private bool weaponHolderDeath;

	private bool isControlledProjectile;

	private ActiveWeapon activeWeapon;

	private Vector2 velocity;

	private bool zeroVelocity;

	private float angularVelocity;

	private bool adjustColliderSize;

	private ParticleEmitter[] attachedParticleEmitters;

	private BoxCollider2D boxCollider2D;

	private Rigidbody2D cachedRigidbody2D;

	private Collider2D cachedCollider2D;

	private ProjectileAddOn projectileAddOn;

	private Vector3 enterWaterPosition = Vector3.zero;

	private float lifeTime;

	private ExplosionPrediction lastExplosionPrediction;

	private int remainingPenetration;

	private float nextHitDamageabledClear = float.PositiveInfinity;

	private bool canBeCloned;

	private int lastCameraEnter = -1;

	private Color multiplyColor = Color.white;

	public IWeaponHolder WeaponHolder { get; private set; }

	public ExplosionEffectType ExplosionEffectType
	{
		get
		{
			if (IsUnderWater)
			{
				return projectileType.UnderWaterExplosionEffectType;
			}
			return projectileType.ExplosionEffectType;
		}
	}

	public bool CanExplodeUnderWater
	{
		get
		{
			return projectileType.CanExplodeUnderWater;
		}
	}

	public bool IsUnderWater { get; private set; }

	public float Damage { get; private set; }

	public DamageType DamageType
	{
		get
		{
			return projectileType.DamageType;
		}
	}

	public bool DestroyOnImpact
	{
		get
		{
			return projectileType.DestroyOnImpact;
		}
	}

	public bool FacingRight { get; private set; }

	public bool HasHitAOneCollisionLimitObject { get; private set; }

	public UnitAllianceType SourceAllianceType
	{
		get
		{
			if (WeaponHolder == null)
			{
				return null;
			}
			return WeaponHolder.UnitAllianceType;
		}
	}

	public bool IsGrenadeExplosion
	{
		get
		{
			return projectileType.ExplosionEffectType != null && projectileType.ExplosionEffectType == Data.grenadeExplosionEffectType;
		}
	}

	public float ExplosionRange
	{
		get
		{
			if (IsUnderWater)
			{
				if (CanExplodeUnderWater)
				{
					return projectileType.UnderWaterExplosionRange;
				}
				return 0f;
			}
			return projectileType.ExplosionRange;
		}
	}

	private bool ExplodeOnImpact
	{
		get
		{
			return projectileType.DestroyOnImpact && projectileType.ExplosionEffectType != null;
		}
	}

	private bool WeaponHolderFacingRight
	{
		get
		{
			return WeaponHolder.FacingRight;
		}
	}

	public ActiveWeapon ActiveWeapon
	{
		get
		{
			return activeWeapon;
		}
	}

	private void Awake()
	{
		cachedRigidbody2D = GetComponent<Rigidbody2D>();
		cachedCollider2D = GetComponent<Collider2D>();
	}

	public void Init(IWeaponHolder weaponHolder, ProjectileType projectileType, ActiveWeapon activeWeapon)
	{
		WeaponHolder = weaponHolder;
		this.projectileType = projectileType;
		FacingRight = weaponHolder.FacingRight;
		this.activeWeapon = activeWeapon;
		Damage = projectileType.Damage;
		throwable = projectileType is ThrowableProjectileType;
		isControlledProjectile = projectileType is ControlledProjectileType;
		creationTime = Time.time;
		remainingPenetration = projectileType.Penetration;
		string[] particleSystemChildren = projectileType.ParticleSystemChildren;
		if (particleSystemChildren != null)
		{
			Vector3 localScale = base.transform.localScale;
			Vector3 localScale2 = new Vector3(1f / localScale.x, 1f / localScale.y, 1f);
			for (int i = 0; i < particleSystemChildren.Length; i++)
			{
				base.transform.Find(particleSystemChildren[i]).localScale = localScale2;
			}
		}
		attachedParticleEmitters = base.transform.GetComponentsInChildren<ParticleEmitter>();
		if (attachedParticleEmitters != null && !FacingRight)
		{
			ParticleEmitter[] array = attachedParticleEmitters;
			foreach (ParticleEmitter particleEmitter in array)
			{
				particleEmitter.worldVelocity = -particleEmitter.worldVelocity;
				particleEmitter.localVelocity = -particleEmitter.localVelocity;
			}
		}
		if (isControlledProjectile)
		{
			ControlledProjectileType controlledProjectileType = projectileType as ControlledProjectileType;
			if (controlledProjectileType.AttachToUnit)
			{
				base.transform.parent = weaponHolder.transform;
			}
			Object.Destroy(base.gameObject, controlledProjectileType.MaxLifeTime);
			adjustColliderSize = controlledProjectileType.ColliderTargetCenter != Vector2.zero || controlledProjectileType.ColliderTargetSize != Vector2.zero;
			boxCollider2D = base.transform.GetComponent<BoxCollider2D>();
			if (controlledProjectileType.TextureAnimationType != null)
			{
				GetComponentInChildren<TextureAnimation>().Init(controlledProjectileType.TextureAnimationType);
			}
			if (attachedParticleEmitters.Length > 0)
			{
				StartCoroutine(FadeOutParticles(controlledProjectileType.MaxLifeTime - attachedParticleEmitters[0].minEnergy));
			}
		}
		if (activeWeapon != null && projectileType.AttachToWeaponTime >= 0f)
		{
			base.transform.position = activeWeapon.BulletSpawnPosition;
		}
		canBeCloned = projectileType.FlippingSpawnsNewProjectile;
		projectileAddOn = GetComponentInChildren<ProjectileAddOn>();
		if (projectileAddOn != null)
		{
			projectileAddOn.Init(this);
		}
		if (projectileType.HasLifeTime)
		{
			lifeTime = projectileType.LifeTime;
		}
	}

	public void Update()
	{
		if (lifeTime > 0f && Time.time - creationTime >= lifeTime)
		{
			ExplosionEffectType explosionEffectType = null;
			Vector3 impactPosition = Vector3.zero;
			if (!IsUnderWater && projectileType.ExplosionEffectType != null)
			{
				explosionEffectType = projectileType.ExplosionEffectType;
				impactPosition = base.transform.position;
			}
			else if (IsUnderWater && projectileType.UnderWaterExplosionEffectType != null)
			{
				explosionEffectType = projectileType.UnderWaterExplosionEffectType;
				impactPosition = enterWaterPosition;
			}
			if (explosionEffectType != null)
			{
				int damageLayer = ((explosionEffectType.OnlyHitEnemy && WeaponHolder != null) ? WeaponHolder.EnemyLayerMask : 0);
				explosionEffectType.Explode(base.gameObject, activeWeapon.WeaponType, (WeaponHolder == null) ? null : WeaponHolder.DamageSource, 0f, impactPosition, !FacingRight, damageLayer, multiplyColor);
			}
			Object.Destroy(base.gameObject);
		}
		if (Time.time - creationTime <= projectileType.AttachToWeaponTime && WeaponHolder != null)
		{
			if (!projectileType.FlippingStopsAttaching || FacingRight == WeaponHolderFacingRight)
			{
				base.transform.position = activeWeapon.BulletSpawnPosition;
			}
			else if (canBeCloned && FacingRight != WeaponHolderFacingRight)
			{
				canBeCloned = false;
				GameObject gameObject = (GameObject)Object.Instantiate(base.gameObject);
				Vector3 localScale = gameObject.transform.localScale;
				localScale.x *= -1f;
				gameObject.transform.localScale = localScale;
				Projectile component = gameObject.GetComponent<Projectile>();
				component.Init(WeaponHolder, projectileType, activeWeapon);
				component.creationTime = creationTime;
				component.nextHitDamageabledClear = nextHitDamageabledClear;
				component.hitDamageables.AddRange(hitDamageables);
				if (projectileAddOn != null)
				{
					projectileAddOn.OnDecoupled();
				}
			}
		}
		if (isControlledProjectile && adjustColliderSize && boxCollider2D != null)
		{
			ControlledProjectileType controlledProjectileType = projectileType as ControlledProjectileType;
			boxCollider2D.offset = Vector2.Lerp(boxCollider2D.offset, controlledProjectileType.ColliderTargetCenter, 1f / controlledProjectileType.ColliderUpdateTime * Time.deltaTime);
			boxCollider2D.size = Vector2.Lerp(boxCollider2D.size, controlledProjectileType.ColliderTargetSize, 1f / controlledProjectileType.ColliderUpdateTime * Time.deltaTime);
		}
		if (WeaponHolder != null)
		{
			if (!weaponHolderDeath && !WeaponHolder.IsAlive)
			{
				OnWeaponHolderDeath();
			}
		}
		else if (!weaponHolderDeath)
		{
			OnWeaponHolderDeath();
		}
		if (projectileAddOn != null && WeaponHolder != null)
		{
			projectileAddOn.UpdateBeforeHit(WeaponHolder.HittableLayerMask);
			projectileAddOn.ForEachHit(OnTriggerEnter2D, WeaponHolder.DamageableLayerMask);
		}
		if (projectileType.DestroyWhenSleeping && cachedRigidbody2D.velocity.sqrMagnitude < 0.0001f)
		{
			OnHit(cachedCollider2D, base.transform.position, base.transform.position, Vector2.zero);
		}
		nextHitDamageabledClear -= Time.deltaTime;
		if (nextHitDamageabledClear <= 0f)
		{
			nextHitDamageabledClear = float.PositiveInfinity;
			hitDamageables.Clear();
		}
	}

	public void IncreaseTotalLifeTime(float time)
	{
		lifeTime += time;
	}

	public void SetTotalLifeTime(float time)
	{
		lifeTime = time;
	}

	public ExplosionPrediction EstimatedExplosionPosition()
	{
		if (IsUnderWater && !projectileType.CanExplodeUnderWater)
		{
			return null;
		}
		if (lastExplosionPrediction != null)
		{
			return lastExplosionPrediction;
		}
		if (projectileType.ExplodeOnImpact)
		{
			return EstimatedCollisionExplosionPosition();
		}
		if (GetRemainingLifeTime() > 0f)
		{
			return EstimatedLifeTimeExplosionPosition();
		}
		return null;
	}

	private ExplosionPrediction EstimatedCollisionExplosionPosition()
	{
		Vector2 vector = base.transform.position;
		Vector2 vector2 = cachedRigidbody2D.velocity;
		Vector2 vector3 = vector;
		float num = 0f;
		for (int i = 0; i < 6; i++)
		{
			Vector2 finalVelocity;
			vector3 = Misc.FuturePosition(vector, vector2, Physics2D.gravity, 0.5f, 0.5f, Time.fixedDeltaTime, out finalVelocity);
			RaycastHit2D raycastHit2D = Physics2D.Linecast(vector, vector3, (1 << Data.WORLD_LAYER) | (1 << Data.DESTRUCTABLE_COLLISION_LAYER) | (1 << Data.WATER_LAYER));
			if ((bool)raycastHit2D)
			{
				if (raycastHit2D.collider.gameObject.layer == Data.WATER_LAYER)
				{
					return null;
				}
				Vector2 point = raycastHit2D.point;
				float num2 = ((!(Mathf.Abs(vector2.x) > 0.01f)) ? Misc.FallTime(vector2.y, vector.y - point.y, Physics2D.gravity.y, Time.fixedDeltaTime) : ((vector.x - point.x) / vector2.x));
				num += num2;
				Vector2 normal = raycastHit2D.normal;
				if (normal.y >= Data.CHARACTER_MIN_NORMAL_Y)
				{
					lastExplosionPrediction = new ExplosionPrediction(true, num, point);
					return lastExplosionPrediction;
				}
				float num3 = Mathf.Clamp01(num2 / 0.5f);
				Vector2 vector4 = (1f - num3) * vector2 + num3 * finalVelocity;
				vector = point * 0.995f + vector * 0.005f;
				vector2 = (vector4 - 2f * Vector2.Dot(vector4, normal) * normal) * 0.01f;
			}
			else
			{
				vector = vector3;
				vector2 = finalVelocity;
				num += 0.5f;
			}
		}
		return null;
	}

	private ExplosionPrediction EstimatedLifeTimeExplosionPosition()
	{
		Vector2 vector = base.transform.position;
		float remainingLifeTime = GetRemainingLifeTime();
		if (remainingLifeTime <= 0.01f)
		{
			return null;
		}
		int num = Mathf.CeilToInt(remainingLifeTime / 0.36f);
		float num2 = remainingLifeTime / (float)num;
		Vector2 vector2 = cachedRigidbody2D.velocity;
		Vector2 vector3 = vector;
		float num3 = 0f;
		for (int i = 0; i < num; i++)
		{
			vector3.x += num2 * vector2.x;
			float num4 = vector2.y + num2 * Physics2D.gravity.y;
			vector3.y += (vector2.y + num4) * 0.5f * num2;
			RaycastHit2D raycastHit2D = Physics2D.Linecast(vector, vector3, (1 << Data.WORLD_LAYER) | (1 << Data.DESTRUCTABLE_COLLISION_LAYER));
			if ((bool)raycastHit2D)
			{
				Vector2 point = raycastHit2D.point;
				num3 += ((!(Mathf.Abs(vector2.x) > 0.01f)) ? remainingLifeTime : ((vector.x - point.x) / vector2.x));
				float f = vector2.y + num3 * Physics2D.gravity.y;
				vector3.x = raycastHit2D.point.x + (remainingLifeTime - num3) * vector2.x / (Mathf.Abs(vector2.x) + Mathf.Abs(f));
				vector3.y = point.y;
				lastExplosionPrediction = new ExplosionPrediction(true, remainingLifeTime, vector3);
				return lastExplosionPrediction;
			}
			vector = vector3;
			vector2.y = num4;
			num3 += num2;
		}
		lastExplosionPrediction = new ExplosionPrediction(true, remainingLifeTime, vector3);
		return lastExplosionPrediction;
	}

	public float TimePassedSinceLaunched()
	{
		return Time.time - creationTime;
	}

	public float GetRemainingLifeTime()
	{
		return lifeTime - (Time.time - creationTime);
	}

	public void RegisterVelocity()
	{
		velocity = cachedRigidbody2D.velocity;
		angularVelocity = cachedRigidbody2D.angularVelocity;
	}

	public void FixedUpdate()
	{
		Vector2 vector = cachedRigidbody2D.velocity;
		if (cachedRigidbody2D.gravityScale == 0f)
		{
			if (velocity != vector || angularVelocity != cachedRigidbody2D.angularVelocity)
			{
				cachedCollider2D.enabled = false;
				cachedCollider2D.enabled = true;
				cachedRigidbody2D.velocity = velocity;
				cachedRigidbody2D.angularVelocity = angularVelocity;
			}
		}
		else
		{
			if (!throwable || !projectileType.ExplodeOnImpact)
			{
				return;
			}
			if (vector.x == 0f && vector.y == 0f)
			{
				if (zeroVelocity)
				{
					ExplosionEffectType explosionEffectType = null;
					Vector3 impactPosition = Vector3.zero;
					if (!IsUnderWater && projectileType.ExplosionEffectType != null)
					{
						explosionEffectType = projectileType.ExplosionEffectType;
						impactPosition = base.transform.position;
					}
					else if (IsUnderWater && projectileType.UnderWaterExplosionEffectType != null)
					{
						explosionEffectType = projectileType.UnderWaterExplosionEffectType;
						impactPosition = enterWaterPosition;
					}
					if (explosionEffectType != null)
					{
						int damageLayer = ((explosionEffectType.OnlyHitEnemy && WeaponHolder != null) ? WeaponHolder.EnemyLayerMask : 0);
						explosionEffectType.Explode(base.gameObject, activeWeapon.WeaponType, (WeaponHolder == null) ? null : WeaponHolder.DamageSource, 0f, impactPosition, !FacingRight, damageLayer, multiplyColor);
					}
					Object.Destroy(base.gameObject);
				}
				else
				{
					zeroVelocity = true;
				}
			}
			else
			{
				zeroVelocity = false;
			}
		}
	}

	public bool OnTravel(Vector2 from, Vector2 direction, float distance, Vector2 travelVelocity, int hittableLayerMask)
	{
		int num = Physics2D.RaycastNonAlloc(from, direction, Master.raycastHits, distance, hittableLayerMask);
		for (int i = 0; i < num; i++)
		{
			RaycastHit2D raycastHit2D = Master.raycastHits[i];
			if (OnHit(raycastHit2D.collider, raycastHit2D.point, travelVelocity, raycastHit2D.normal))
			{
				return true;
			}
		}
		return false;
	}

	private void OnWeaponHolderDeath()
	{
		weaponHolderDeath = true;
		if (projectileAddOn != null)
		{
			projectileAddOn.OnWeaponHolderDeath();
		}
	}

	public void EnterWater(Color multiplyColor)
	{
		IsUnderWater = true;
		enterWaterPosition = base.transform.position;
		this.multiplyColor = multiplyColor;
		if (!CanExplodeUnderWater)
		{
			lastExplosionPrediction = null;
		}
	}

	private bool OnHit(Collider2D collider, Vector2 impactPosition, Vector2 impactVelocity, Vector2 normal)
	{
		DamageableMonoBehaviour component = collider.GetComponent<DamageableMonoBehaviour>();
		bool flag = false;
		if (component != null)
		{
			if (WeaponHolder == component)
			{
				return false;
			}
			if (hitDamageables.Contains(component.ActualDamageableMonoBehaviour()))
			{
				return false;
			}
			hitDamageables.Add(component.ActualDamageableMonoBehaviour());
			if (projectileType.ReDamageTime > 0f && nextHitDamageabledClear > projectileType.ReDamageTime)
			{
				nextHitDamageabledClear = projectileType.ReDamageTime;
			}
			if (!component.HasContactWithProjectiles())
			{
				return false;
			}
			if (throwable && (!component.CanBreakThrowable() || normal.y < Data.CHARACTER_MIN_NORMAL_Y))
			{
				component.CollisionWithoutDamage(impactVelocity);
				return false;
			}
			if (component.IsSoftPathBlocker() && projectileType.DestroySoftPathBlockers)
			{
				component.TakeFatalDamage(impactVelocity, this);
				flag = true;
			}
			else
			{
				if (component.HasOneCollisionLimit())
				{
					if (HasHitAOneCollisionLimitObject)
					{
						return false;
					}
					HasHitAOneCollisionLimitObject = true;
					flag = true;
				}
				Vector2 kickbackVelocity = projectileType.KickbackVelocity;
				if (!FacingRight)
				{
					kickbackVelocity.x *= -1f;
				}
				if (Damage > 0f)
				{
					float num = 1f;
					if (WeaponHolder != null)
					{
						num = WeaponHolder.DamageGivenFactor;
					}
					component.TakeDamage(Damage * num, activeWeapon.WeaponType, DamageType, impactPosition, impactVelocity, kickbackVelocity, false, projectileType.HeadShotAllowed, WeaponHolder.DamageSource);
				}
				else
				{
					component.Push(kickbackVelocity, WeaponHolder.DamageSource);
				}
				if (projectileType.ExplosionActivationTime > 0f && TimePassedSinceLaunched() < projectileType.ExplosionActivationTime && component != null && component.PenetratingProjectilesCanPass())
				{
					lifeTime = projectileType.ExplosionActivationTime;
					flag = true;
				}
			}
		}
		else
		{
			if (throwable)
			{
				if (normal.y < Data.CHARACTER_MIN_NORMAL_Y)
				{
					return false;
				}
				if (collider.isTrigger && projectileType.IgnoreTriggerHits)
				{
					return false;
				}
			}
			flag = projectileType.DestroyWhenSleeping;
		}
		if (projectileType.DestroyOnImpact && !flag)
		{
			float num2 = (0f - Mathf.Atan2(normal.x, normal.y)) * 57.29578f;
			if ((component == null || !component.OverwritesImpactEffect()) && projectileType.DefaultImpactParticleEffectType != null)
			{
				projectileType.DefaultImpactParticleEffectType.Show(impactPosition, num2, !FacingRight);
			}
			if (projectileType.ImpactSoundType != null)
			{
				projectileType.ImpactSoundType.PlayStationary3DSoundClip(impactPosition);
			}
			if (projectileType.ExplodingPartsType != null)
			{
				projectileType.ExplodingPartsType.SpawnParts(base.transform.position, Misc.GetObjectSizeByRenderer(base.gameObject), base.gameObject, new Vector2(0f, 0f));
			}
			if (component != null && !component.RemoveProjectiles())
			{
				return false;
			}
			if (remainingPenetration > 0 && component != null && component.PenetratingProjectilesCanPass())
			{
				remainingPenetration--;
				Damage = projectileType.DamageAfterPenetration;
				return false;
			}
			ExplosionEffectType explosionEffectType = null;
			if (!IsUnderWater && projectileType.ExplosionEffectType != null)
			{
				explosionEffectType = projectileType.ExplosionEffectType;
			}
			else if (IsUnderWater && projectileType.UnderWaterExplosionEffectType != null)
			{
				explosionEffectType = projectileType.UnderWaterExplosionEffectType;
			}
			if (explosionEffectType != null)
			{
				int damageLayer = ((explosionEffectType.OnlyHitEnemy && WeaponHolder != null) ? WeaponHolder.EnemyLayerMask : 0);
				explosionEffectType.Explode(base.gameObject, activeWeapon.WeaponType, (WeaponHolder == null) ? null : WeaponHolder.DamageSource, num2, impactPosition, !FacingRight, damageLayer);
			}
			UnChainParticleTrail();
			Object.Destroy(base.gameObject);
			return true;
		}
		return false;
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		Vector2 point = collision.contacts[0].point;
		point += Time.fixedDeltaTime * collision.relativeVelocity;
		OnHit(collision.collider, point, collision.relativeVelocity, collision.contacts[0].normal);
		lastExplosionPrediction = null;
	}

	private void OnCollisionStay2D(Collision2D collision)
	{
		lastExplosionPrediction = null;
	}

	public void OnTriggerExit2D(Collider2D collider)
	{
		int layer = collider.gameObject.layer;
		if (layer == Data.CAMERA_LAYER && CameraBehaviour.Instance.LimitsEnabled)
		{
			if (projectileType.RemoveWhenOutsideCameraViewTime > 0f)
			{
				StartCoroutine(DestroyOutsideViewDelayed(projectileType.RemoveWhenOutsideCameraViewTime));
				return;
			}
			UnChainParticleTrail();
			Object.Destroy(base.gameObject);
		}
	}

	public void OnTriggerEnter2D(Collider2D collider)
	{
		if (collider == null)
		{
			return;
		}
		if (collider.gameObject.layer == Data.CAMERA_LAYER)
		{
			lastCameraEnter = Time.frameCount;
		}
		else if (collider.gameObject.layer != Data.WATER_LAYER)
		{
			Transform transform = base.transform.Find("Impact");
			if (transform == null)
			{
				transform = base.transform;
			}
			OnHit(collider, transform.position, cachedRigidbody2D.velocity, -cachedRigidbody2D.velocity);
		}
	}

	private void UnChainParticleTrail()
	{
		ParticleSystem[] componentsInChildren = GetComponentsInChildren<ParticleSystem>();
		ParticleSystem[] array = componentsInChildren;
		foreach (ParticleSystem particleSystem in array)
		{
			particleSystem.Stop();
			Object.Destroy(particleSystem.gameObject, 2f);
			particleSystem.transform.parent = null;
		}
	}

	private IEnumerator FadeOutParticles(float waitTime)
	{
		yield return new WaitForSeconds(waitTime);
		ParticleEmitter[] array = attachedParticleEmitters;
		foreach (ParticleEmitter pe in array)
		{
			pe.emit = false;
		}
	}

	private IEnumerator DestroyOutsideViewDelayed(float time)
	{
		int lastCameraEnterAtStart = lastCameraEnter;
		yield return new WaitForSeconds(time);
		if (lastCameraEnterAtStart == lastCameraEnter)
		{
			UnChainParticleTrail();
			Object.Destroy(base.gameObject);
		}
	}
}
