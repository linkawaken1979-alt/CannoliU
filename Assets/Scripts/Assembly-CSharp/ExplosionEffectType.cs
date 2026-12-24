using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class ExplosionEffectType
{
	private class DamageableHit
	{
		public DamageableMonoBehaviour damageableMonoBehaviour;

		public float factor;

		public DamageableHit(DamageableMonoBehaviour damageableMonoBehaviour, float factor)
		{
			this.damageableMonoBehaviour = damageableMonoBehaviour;
			this.factor = factor;
		}
	}

	public ParticleEffectType ParticleEffectType { get; private set; }

	public DamageType DamageType { get; private set; }

	public Vector2 ObjectDestroyedVelocity { get; private set; }

	public SoundType SoundType { get; private set; }

	public float Range { get; private set; }

	public float MinDamageFactor { get; private set; }

	public bool HasNoDistanceFactor
	{
		get
		{
			return MinDamageFactor == 1f && MinForceFactor == 1f;
		}
	}

	public bool HalfCircleEffect { get; private set; }

	public float MinForceFactor { get; private set; }

	public float UpForce { get; private set; }

	public float Force { get; private set; }

	public float MaxDamagePerTick { get; private set; }

	public int DamageTicks { get; private set; }

	public float FirstTickTime { get; private set; }

	public float LastTickTime { get; private set; }

	public bool RotateBasedOnProjectile { get; private set; }

	public bool IgnoreRotation { get; private set; }

	public bool AllowMirroring { get; private set; }

	public float GroundDistance { get; private set; }

	public bool ShakeCamera { get; private set; }

	public bool OnlyHitEnemy { get; private set; }

	public bool FollowGameobject { get; private set; }

	public bool HitVinnie { get; private set; }

	public ParticleEffectType BloodSplashScreen { get; private set; }

	public ExplosionEffectType(ParticleEffectType particleEffectType, DamageType damageType, Vector2 objectDestroyedVelocity, float range, float minDamageFactor, bool halfCircleEffect, float minForceFactor, float force, float upForce, float maxDamagePerTick, int damageTicks, float firstTickTime, float lastTickTime, bool rotateBasedOnProjectile = false, bool ignoreRotation = false, bool allowMirroring = false, float groundDistance = -1f, bool shakeCamera = false, bool onlyHitEnemy = false, bool followGameobject = false, ParticleEffectType bloodSplashScreen = null)
	{
		ParticleEffectType = particleEffectType;
		DamageType = damageType;
		ObjectDestroyedVelocity = objectDestroyedVelocity;
		Range = range;
		MinDamageFactor = minDamageFactor;
		HalfCircleEffect = halfCircleEffect;
		MinForceFactor = minForceFactor;
		Force = force;
		UpForce = upForce;
		MaxDamagePerTick = maxDamagePerTick;
		DamageTicks = damageTicks;
		FirstTickTime = firstTickTime;
		LastTickTime = lastTickTime;
		RotateBasedOnProjectile = rotateBasedOnProjectile;
		IgnoreRotation = ignoreRotation;
		AllowMirroring = allowMirroring;
		GroundDistance = groundDistance;
		ShakeCamera = shakeCamera;
		OnlyHitEnemy = onlyHitEnemy;
		FollowGameobject = followGameobject;
		BloodSplashScreen = bloodSplashScreen;
	}

	public void Preload()
	{
		if (ParticleEffectType != null)
		{
			ParticleEffectType.Preload();
		}
	}

	public void Explode(GameObject explodingObject, WeaponType weaponType, Object damageSource)
	{
		Explode(explodingObject, weaponType, damageSource, 0f, explodingObject.transform.position, false);
	}

	public void Explode(GameObject explodingObject, WeaponType weaponType, Object damageSource, float explosionAngle, Vector3 impactPosition, bool mirroredEffect, int damageLayer = 0, Color multiplyColor = default(Color))
	{
		HitVinnie = false;
		if (LevelGameState.Instance != null)
		{
			LevelGameState.Instance.RumbleForAllConsoleControllers(1f);
		}
		if (IgnoreRotation)
		{
			explosionAngle = 0f;
		}
		if (ShakeCamera)
		{
			float magnitude = CameraBehaviour.Instance.DistanceToMainCameraView(impactPosition).magnitude;
			float intensityFactor = Mathf.Max(0f, 1f - magnitude / 10f);
			LevelGameState.ShakeCamera(intensityFactor);
		}
		if (ObjectDestroyedVelocity != Vector2.zero)
		{
			Vector2 velocity = explodingObject.GetComponent<Rigidbody2D>().velocity;
			velocity += ObjectDestroyedVelocity;
			explodingObject.GetComponent<Rigidbody2D>().velocity = velocity;
		}
		else if (explodingObject.GetComponent<Rigidbody2D>() != null)
		{
			explodingObject.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
		}
		if (GroundDistance > 0f)
		{
			RaycastHit2D raycastHit2D = Physics2D.Raycast(impactPosition, new Vector2(0f, -1f), GroundDistance, 1 << Data.WORLD_LAYER);
			if ((bool)raycastHit2D)
			{
				explosionAngle = Vector2.Angle(Vector2.up, raycastHit2D.normal);
				if (raycastHit2D.normal.x > 0f)
				{
					explosionAngle = 360f - explosionAngle;
				}
			}
		}
		if (ParticleEffectType != null)
		{
			GameObject gameObject = ParticleEffectType.Show(impactPosition, explosionAngle, mirroredEffect, 1f, -1, multiplyColor);
			if (FollowGameobject)
			{
				gameObject.transform.parent = explodingObject.transform;
			}
		}
		if (DamageTicks > 0)
		{
			if (damageLayer == 0)
			{
				damageLayer = Data.DAMAGEABLE_LAYERMASK;
			}
			StartDoingDamage(explodingObject, impactPosition, explosionAngle, damageLayer, weaponType, damageSource);
		}
	}

	private void DealDamage(GameObject explodingObject, Vector3 explosionPosition, float explosionAngle, int damageLayer, WeaponType weaponType, Object damageSource)
	{
		if (!(Range > 0f))
		{
			return;
		}
		List<DamageableHit> list = new List<DamageableHit>();
		Vector2 vector = ((!FollowGameobject) ? explosionPosition : explodingObject.transform.position);
		int num = Physics2D.OverlapCircleNonAlloc(vector, Range, Master.colliderHits, damageLayer);
		for (int i = 0; i < num; i++)
		{
			Collider2D collider2D = Master.colliderHits[i];
			if (HalfCircleEffect && !Misc.TouchesHalfPlane(vector, explosionAngle + 90f, collider2D) && Misc.DistancePointCollider(vector, collider2D) > Mathf.Min(0.25f * Range, 0.5f))
			{
				continue;
			}
			DamageableMonoBehaviour damageableMonoBehaviour = collider2D.GetComponent<DamageableMonoBehaviour>();
			if (!(damageableMonoBehaviour != null))
			{
				continue;
			}
			DamageableHit damageableHit = list.Find((DamageableHit d) => d.damageableMonoBehaviour.ActualDamageableMonoBehaviour() == damageableMonoBehaviour.ActualDamageableMonoBehaviour());
			if (damageableHit != null && !(damageableHit.factor < 1f))
			{
				continue;
			}
			float num2;
			if (HasNoDistanceFactor)
			{
				num2 = 1f;
			}
			else
			{
				float num3 = Range;
				for (int num4 = 0; num4 < damageableMonoBehaviour.GetComponents<Collider2D>().Length; num4++)
				{
					num3 = Mathf.Min(num3, Misc.DistancePointCollider(vector, collider2D.GetComponent<Collider2D>()));
				}
				num2 = Mathf.Max(0f, 1f - num3 / Range);
			}
			if (damageableHit != null)
			{
				if (damageableHit.factor < num2)
				{
					damageableHit.factor = num2;
				}
			}
			else
			{
				list.Add(new DamageableHit(damageableMonoBehaviour, num2));
			}
		}
		int num5 = 0;
		bool flag = false;
		if (explodingObject != null)
		{
			Projectile component = explodingObject.GetComponent<Projectile>();
			if (component != null)
			{
				flag = component.IsGrenadeExplosion && component.SourceAllianceType.IsHero;
			}
		}
		foreach (DamageableHit item in list)
		{
			DamageableMonoBehaviour damageableMonoBehaviour2 = item.damageableMonoBehaviour;
			float num6 = MinDamageFactor + (1f - MinDamageFactor) * item.factor;
			float num7 = MinForceFactor + (1f - MinForceFactor) * item.factor;
			Vector2 vector2 = (Vector2)damageableMonoBehaviour2.transform.position - vector;
			vector2.Normalize();
			Vector2 pushVelocity = ((!(num7 > 0f)) ? Vector2.zero : ((!(damageableMonoBehaviour2.GetComponent<Rigidbody2D>() != null)) ? ((num7 * Force * vector2 + new Vector2(0f, num7 * UpForce)) / 100f) : ((num7 * Force * vector2 + new Vector2(0f, num7 * UpForce)) / (100f * damageableMonoBehaviour2.GetComponent<Rigidbody2D>().mass))));
			if (damageableMonoBehaviour2.gameObject.layer == Data.PLAYER_LAYER)
			{
				HitVinnie = true;
			}
			damageableMonoBehaviour2.TakeDamage(num6 * MaxDamagePerTick, weaponType, DamageType, damageableMonoBehaviour2.transform.position, Vector2.zero, pushVelocity, false, false, damageSource ?? explodingObject);
			if (flag)
			{
				Unit unit = damageableMonoBehaviour2 as Unit;
				if (unit != null && !unit.UnitAllianceType.IsHero && !unit.IsAlive)
				{
					num5++;
				}
			}
		}
		if (num5 > 0)
		{
			if (num5 >= AchievementManager.Instance.GetAchievementTarget(AchievementManager.AchievementId.MultiEnemyGrenadeMilestone1))
			{
				AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.MultiEnemyGrenadeMilestone1);
			}
			if (num5 >= AchievementManager.Instance.GetAchievementTarget(AchievementManager.AchievementId.MultiEnemyGrenadeMilestone2))
			{
				AchievementManager.Instance.UnlockAchievement(AchievementManager.AchievementId.MultiEnemyGrenadeMilestone2);
			}
		}
	}

	private IEnumerator DamageEnumerator(GameObject explodingObject, Vector3 explosionPosition, float explosionAngle, int damageLayer, WeaponType weaponType, Object damageSource)
	{
		if (LastTickTime > 0f)
		{
			AIController.WarnForDanger(explosionPosition, Range, FirstTickTime, LastTickTime - FirstTickTime, true, damageSource);
		}
		float startTime = Time.timeSinceLevelLoad + Mathf.Max(0f, FirstTickTime);
		if (FirstTickTime > 0f)
		{
			yield return new WaitForSeconds(FirstTickTime);
		}
		int tick = 0;
		while (tick < DamageTicks)
		{
			DealDamage(explodingObject, explosionPosition, explosionAngle, damageLayer, weaponType, damageSource);
			tick++;
			if (tick < DamageTicks)
			{
				float waitTime = (LastTickTime - FirstTickTime) * (float)tick / ((float)DamageTicks - 1f) - (Time.timeSinceLevelLoad - startTime);
				if (waitTime > 0f)
				{
					yield return new WaitForSeconds(waitTime);
				}
			}
		}
	}

	private void StartDoingDamage(GameObject explodingObject, Vector3 explosionPosition, float explosionAngle, int damageLayer, WeaponType weaponType, Object damageSource)
	{
		LevelCoroutineHelper.BeginCoroutine(DamageEnumerator(explodingObject, explosionPosition, explosionAngle, damageLayer, weaponType, damageSource));
	}
}
