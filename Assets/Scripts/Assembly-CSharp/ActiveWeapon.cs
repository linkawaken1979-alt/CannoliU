using System;
using System.Collections.Generic;
using UnityEngine;

public class ActiveWeapon
{
	private GameObject lastMuzzleFlash;

	private AudioSourceSession lastAttackSound;

	private AudioSourceSession lastAttackStartSound;

	private AudioSourceSession lastReloadSound;

	private int lastEffectFrame = -1;

	private int lastBulletCasingEffectFrame = -1;

	private int lastReloadSoundFrame = -1;

	private int lastWeaponSoundFrame = -1;

	private Transform weaponRoot;

	private Transform bulletSpawnTransform;

	private Transform bulletCasingSpawnTransform;

	private Vector3 lastBulletSpawnPosition;

	private Transform[] meleeWeaponPoints;

	private List<DamageableMonoBehaviour> hitDamageables = new List<DamageableMonoBehaviour>();

	public InventoryWeapon InventoryWeapon { get; private set; }

	public WeaponType WeaponType
	{
		get
		{
			return InventoryWeapon.WeaponType;
		}
	}

	public WeaponCategory WeaponCategory
	{
		get
		{
			return InventoryWeapon.WeaponCategory;
		}
	}

	public float LastAttack { get; private set; }

	public bool CanStopAttackingInstantly
	{
		get
		{
			return InventoryWeapon.CanStopAttackingInstantly;
		}
	}

	public bool DoneEffect { get; private set; }

	public IWeaponHolder WeaponHolder { get; private set; }

	public string AnimationParameterName
	{
		get
		{
			return InventoryWeapon.AnimationParameterName;
		}
	}

	public int AnimationParameterHash
	{
		get
		{
			return InventoryWeapon.AnimationParameterHash;
		}
	}

	public bool CanAttackNow
	{
		get
		{
			return InventoryWeapon.CanAttackNow;
		}
	}

	public bool MustReloadNow
	{
		get
		{
			return InventoryWeapon.MustReloadNow;
		}
	}

	public bool CanReloadNow
	{
		get
		{
			return InventoryWeapon.CanReloadNow;
		}
	}

	public bool CanDoEffectThisFrame
	{
		get
		{
			return !DoneEffect && Time.time - LastAttack <= WeaponType.EffectPoint;
		}
	}

	public float ExtraLaunchVelocityFactor { get; set; }

	public Transform WeaponRoot
	{
		get
		{
			return weaponRoot;
		}
	}

	public Vector3 BulletSpawnPosition
	{
		get
		{
			if (bulletSpawnTransform != null)
			{
				lastBulletSpawnPosition = bulletSpawnTransform.position;
			}
			return lastBulletSpawnPosition;
		}
	}

	public ActiveWeapon(InventoryWeapon inventoryWeapon, IWeaponHolder weaponHolder, Transform weaponsRoot)
	{
		InventoryWeapon = inventoryWeapon;
		WeaponHolder = weaponHolder;
		if (weaponsRoot.name == WeaponType.NameInUnitPrefab)
		{
			weaponRoot = weaponsRoot;
		}
		else
		{
			weaponRoot = weaponsRoot.Find(WeaponType.NameInUnitPrefab);
		}
		bulletSpawnTransform = Misc.FindChildRecursively(weaponRoot, "BulletSpawn");
		if (bulletSpawnTransform == null)
		{
			bulletSpawnTransform = weaponRoot;
		}
		bulletCasingSpawnTransform = Misc.FindChildRecursively(weaponRoot, "BulletCasingSpawn");
		if (inventoryWeapon.HasDamagePoints)
		{
			meleeWeaponPoints = Misc.FindChildrenRecursively(weaponRoot, (Transform t) => t.name.Contains("Damage")).ToArray();
		}
		else
		{
			meleeWeaponPoints = new Transform[0];
		}
	}

	public Vector2 GetLaunchVelocity(float extraVelocityFactor)
	{
		Vector2 launchVelocity = WeaponType.GetLaunchVelocity(extraVelocityFactor);
		if (!WeaponHolder.FacingRight)
		{
			launchVelocity.x *= -1f;
		}
		return launchVelocity;
	}

	public float GetExplosionRange()
	{
		return WeaponType.GetExplosionRange();
	}

	public void Reload()
	{
		lastReloadSound = null;
		InventoryWeapon.Reload();
	}

	public void PlayReloadSound(Vector3 position)
	{
		if (WeaponType.ReloadSound != null && SettingsSave.MAX_SFX_VOLUME > 0f && lastReloadSoundFrame != Time.frameCount)
		{
			lastReloadSoundFrame = Time.frameCount;
			lastReloadSound = WeaponType.ReloadSound.PlayStationary3DSoundClip(weaponRoot.position);
		}
	}

	public void StopReloadSound()
	{
		if (lastReloadSound != null && WeaponType.ReloadSound.Interruptable)
		{
			lastReloadSound.FadeOut(0.2f);
			lastReloadSound = null;
		}
	}

	public void PlayWeaponSound(bool isAttacking)
	{
		SoundType attackSound = WeaponType.AttackSound;
		if (attackSound == null || lastWeaponSoundFrame == Time.frameCount || !(SettingsSave.MAX_SFX_VOLUME > 0f))
		{
			return;
		}
		lastWeaponSoundFrame = Time.frameCount;
		SoundType attackStartSound = WeaponType.AttackStartSound;
		if ((!attackSound.Loops || lastAttackSound == null) && (!WeaponType.OnlyNewSoundWhenPreviousIsDone || lastAttackSound == null || lastAttackSound.IsDonePlaying()))
		{
			if (!attackSound.Loops || isAttacking)
			{
				lastAttackSound = attackSound.PlayStationary3DSoundClip(weaponRoot.position);
			}
			if (attackStartSound != null)
			{
				lastAttackStartSound = attackStartSound.PlayStationary3DSoundClip(weaponRoot.position);
			}
		}
	}

	public void StopWeaponSound()
	{
		if (lastAttackSound != null)
		{
			if (WeaponType.AttackSound.Interruptable)
			{
				if (WeaponType.AttackStopSound != null)
				{
					lastAttackSound.Stop();
					if (weaponRoot != null)
					{
						WeaponType.AttackStopSound.PlayStationary3DSoundClip(weaponRoot.position);
					}
				}
				else
				{
					lastAttackSound.FadeOut(0.2f);
				}
			}
			lastAttackSound = null;
		}
		if (lastAttackStartSound != null)
		{
			if (WeaponType.AttackStartSound.Interruptable)
			{
				lastAttackStartSound.FadeOut(0.2f);
			}
			lastAttackStartSound = null;
		}
	}

	private void StopWeaponSoundInstantly()
	{
		if (lastAttackSound != null)
		{
			lastAttackSound.Stop();
			lastAttackSound = null;
		}
		if (lastAttackStartSound != null)
		{
			lastAttackStartSound.Stop();
			lastAttackStartSound = null;
		}
	}

	public WeaponPickup GetWeaponPickup()
	{
		return Misc.GetComponentInChildrenIncludingInactive<WeaponPickup>(weaponRoot);
	}

	public void PlayWeaponImpactSound()
	{
		if (WeaponType.ImpactAttackSound != null)
		{
			WeaponType.ImpactAttackSound.PlayStationary3DSoundClip(weaponRoot.position);
		}
	}

	public void DoEffect(bool isInCameraView, bool isAttacking, WeaponFireActionSortingType sortType = null)
	{
		if (lastEffectFrame == Time.frameCount)
		{
			return;
		}
		bool flag = false;
		DoneEffect = true;
		lastEffectFrame = Time.frameCount;
		LastAttack = Time.time;
		WeaponType weaponType = WeaponType;
		if (weaponType is EnergyWeaponType)
		{
			DoEnergyEffect(weaponType as EnergyWeaponType, sortType);
			flag = true;
		}
		else if (weaponType is ProjectileWeaponType)
		{
			ProjectileWeaponType projectileWeaponType = weaponType as ProjectileWeaponType;
			DoProjectileEffect(projectileWeaponType, !isInCameraView && !projectileWeaponType.CanFireFromOutsideCameraView, sortType);
			flag = isInCameraView;
		}
		else if (weaponType is StabWeaponType)
		{
			DoStabEffect((StabWeaponType)weaponType);
			flag = true;
		}
		if (DoneEffect)
		{
			if (flag && WeaponType.AttackSound != null && !WeaponType.AnimatorPlaysAttackSound)
			{
				PlayWeaponSound(isAttacking);
			}
			InventoryWeapon.OnWeaponUsed();
		}
	}

	public void FakeEffect()
	{
		if (lastEffectFrame != Time.frameCount)
		{
			DoneEffect = true;
			lastEffectFrame = Time.frameCount;
			InventoryWeapon.OnWeaponUsed();
		}
	}

	public void OnStartNewAttackCycle()
	{
		hitDamageables.Clear();
	}

	private bool WorldBetweenGunAndTarget(Collider2D hit, Vector3 startPosition, Vector3 targetPosition)
	{
		Vector2 direction = targetPosition - WeaponHolder.transform.position;
		return Physics2D.Raycast(startPosition, direction, direction.magnitude, 1 << Data.WORLD_LAYER);
	}

	public int EnemiesInRangeForTeslaGun()
	{
		int num = 0;
		int num2 = Physics2D.OverlapCircleNonAlloc(bulletSpawnTransform.position, ((EnergyWeaponType)WeaponType).Range, Master.colliderHits, WeaponHolder.EnemyLayerMask);
		for (int i = 0; i < num2; i++)
		{
			Collider2D hit = Master.colliderHits[i];
			if (TeslaHitAllowedForUnit(hit))
			{
				num++;
			}
		}
		return num;
	}

	private bool TeslaHitAllowedForUnit(Collider2D hit)
	{
		Vector2 rhs = (hit.transform.position - WeaponHolder.transform.position).normalized;
		float num = Vector2.Dot(WeaponHolder.LookDirection, rhs);
		if (num < 0f)
		{
			return false;
		}
		Vector2 objectSizeByCollider = Misc.GetObjectSizeByCollider(hit.transform.gameObject);
		bool flag = WorldBetweenGunAndTarget(hit, WeaponHolder.transform.position, hit.transform.position + new Vector3(0f, objectSizeByCollider.y / 2f, 0f));
		bool flag2 = WorldBetweenGunAndTarget(hit, WeaponHolder.transform.position, hit.transform.position - new Vector3(0f, objectSizeByCollider.y / 2f, 0f));
		if (flag && flag2)
		{
			return false;
		}
		return true;
	}

	private void DoEnergyEffect(EnergyWeaponType energyWeaponType, WeaponFireActionSortingType sortType = null)
	{
		if (energyWeaponType.MuzzleEffect != null && lastMuzzleFlash == null)
		{
			if (sortType != null && sortType.muzzleTransform != null)
			{
				AddMuzzleFlash(sortType.muzzleTransform.rotation, sortType.muzzleTransform.position, sortType);
				lastMuzzleFlash.transform.parent = sortType.muzzleTransform;
			}
			else
			{
				AddMuzzleFlash(Quaternion.identity, bulletSpawnTransform.position);
			}
		}
		int num = Physics2D.OverlapCircleNonAlloc(WeaponHolder.transform.position, energyWeaponType.Range, Master.colliderHits, WeaponHolder.EnemyLayerMask);
		for (int i = 0; i < num; i++)
		{
			Collider2D collider2D = Master.colliderHits[i];
			Unit component = collider2D.gameObject.GetComponent<Unit>();
			if (WeaponHolder == component || !(component != null) || !component.CanTakeDamageNow() || component.UnitType.IsInvulnerableToDamageType(energyWeaponType.DamageType) || !TeslaHitAllowedForUnit(collider2D))
			{
				continue;
			}
			if (!component.IsElectrocuted())
			{
				GameObject gameObject = CreateLightningBeam(bulletSpawnTransform.position, collider2D.transform.position, energyWeaponType);
				gameObject.GetComponent<LightningBolt>().Init(WeaponHolder, collider2D.gameObject, this);
				UnityEngine.Object.Destroy(gameObject, 1.1f);
			}
			RaycastHit2D[] array = Physics2D.RaycastAll(bulletSpawnTransform.position, (Vector2)collider2D.transform.position - (Vector2)bulletSpawnTransform.position, Vector2.Distance(collider2D.transform.position, bulletSpawnTransform.position), WeaponHolder.DestructableLayerMask);
			RaycastHit2D[] array2 = array;
			foreach (RaycastHit2D raycastHit2D in array2)
			{
				Destructable component2 = raycastHit2D.collider.gameObject.GetComponent<Destructable>();
				if (component2 != null)
				{
					component2.TakeFatalDamage(Vector2.zero, WeaponHolder.DamageSource);
				}
			}
			float num2 = 1f;
			if (WeaponHolder != null)
			{
				num2 = WeaponHolder.DamageGivenFactor;
			}
			component.TakeDamage(energyWeaponType.Damage * num2, WeaponType, energyWeaponType.DamageType, component.transform.position, Vector2.zero, Vector2.zero, false, false, WeaponHolder.DamageSource);
			if (component.IsAlive && !component.IsElectrocuted())
			{
				component.Electrocute(1f);
			}
		}
	}

	private GameObject CreateLightningBeam(Vector2 startPos, Vector2 endPos, EnergyWeaponType energyWeaponType)
	{
		Vector2 vector = startPos - endPos;
		float num = Mathf.Atan2(vector.x, vector.y) * 57.29578f;
		return (GameObject)UnityEngine.Object.Instantiate(energyWeaponType.EnergyForceType.PrefabObject, endPos, Quaternion.Euler(new Vector3(0f, 0f, 0f - num)));
	}

	private void DoProjectileEffect(ProjectileWeaponType projectileWeaponType, bool onlyCheckMeleeDamage, WeaponFireActionSortingType sortType = null)
	{
		ProjectileType projectileType = projectileWeaponType.ProjectileType;
		bool flag = projectileType is ThrowableProjectileType;
		Quaternion rotation = Quaternion.identity;
		ProjectileLaunchType.SingleLaunchPattern[] launchPatterns = projectileWeaponType.ProjectileLaunchType.LaunchPatterns;
		foreach (ProjectileLaunchType.SingleLaunchPattern singleLaunchPattern in launchPatterns)
		{
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(projectileType.Prefab);
			Projectile component = gameObject.GetComponent<Projectile>();
			Vector2 vector = bulletSpawnTransform.position;
			Vector2 vector2 = ((WeaponHolder != null) ? WeaponHolder.LookDirection : new Vector2(1f, 0f));
			Transform transform = component.transform;
			transform.position = vector;
			Transform parent = bulletSpawnTransform;
			Vector3 localScale = Vector3.one;
			Quaternion quaternion = Quaternion.identity;
			while (parent != null)
			{
				Vector3 localScale2 = parent.localScale;
				localScale = new Vector3(localScale.x * localScale2.x, localScale.y * localScale2.y, localScale.z * localScale2.z);
				if (localScale2.x < 0f)
				{
					quaternion = Quaternion.Inverse(quaternion);
				}
				if (projectileWeaponType.ProjectileLaunchType.FollowWeaponAngle)
				{
					quaternion = parent.localRotation * quaternion;
				}
				parent = parent.parent;
			}
			if (flag)
			{
				transform.localScale = localScale;
			}
			else if (vector2.x < 0f)
			{
				Vector3 localScale3 = transform.localScale;
				localScale3.x *= -1f;
				transform.localScale = localScale3;
			}
			rotation = quaternion;
			transform.rotation = quaternion;
			float num = ((!(vector2.x > 0f)) ? 1f : (-1f)) * singleLaunchPattern.LaunchAngle;
			if (projectileWeaponType.ProjectileLaunchType.FollowWeaponAngle)
			{
				num -= quaternion.eulerAngles.z;
			}
			if (num != 0f)
			{
				vector2 = Misc.AngleToV2(Misc.V2ToAngle(vector2) + num);
				transform.eulerAngles = new Vector3(0f, 0f, 0f - num);
			}
			component.Init(WeaponHolder, projectileType, this);
			float num2 = projectileType.RandomTravelVelocity + ExtraLaunchVelocityFactor * projectileType.ExtraLaunchVelocity;
			if (projectileType.HasLifeTime)
			{
				component.IncreaseTotalLifeTime(ExtraLaunchVelocityFactor * projectileType.ExtraLaunchLifeTime);
			}
			if (WeaponHolder != null && !projectileWeaponType.IgnoreCloseby)
			{
				float x = WeaponHolder.transform.position.x;
				if (component.OnTravel(new Vector2(x, vector.y), WeaponHolder.LookDirection, Mathf.Abs(vector.x - x), new Vector2(((!WeaponHolder.FacingRight) ? (-1f) : 1f) * num2, 0f), WeaponHolder.HittableLayerMask))
				{
					continue;
				}
			}
			if (onlyCheckMeleeDamage)
			{
				UnityEngine.Object.Destroy(gameObject);
				continue;
			}
			if (WeaponHolder != null)
			{
				int layer = ((!flag) ? WeaponHolder.ProjectileLayer : Data.THROWABLE_PROJECTILES_LAYER);
				gameObject.layer = layer;
			}
			if (num2 > 0f)
			{
				Vector3 vector3 = vector2 * num2;
				if (projectileWeaponType.AimForTarget && WeaponHolder != null)
				{
					Unit targetEnemy = WeaponHolder.TargetEnemy;
					if (targetEnemy != null)
					{
						Vector2 vector4 = bulletSpawnTransform.position;
						if (projectileWeaponType.AimBasedOnAngle)
						{
							Vector2 target = ((!(targetEnemy.head != null)) ? targetEnemy.transform.position : targetEnemy.head.transform.position);
							vector3 = RoughAimedBallisticVelocity(vector4, target, 45f);
							if (WeaponHolder.FacingRight != vector3.x > 0f)
							{
								vector3.x *= -1f;
							}
						}
						else if (projectileWeaponType.AimBasedOnTravelTime)
						{
							Vector2 vector5 = targetEnemy.BottomPosition;
							float num3 = Mathf.Sqrt((vector4 - vector5).magnitude) / 2f;
							vector3 = AimedBallisticVelocity(vector4, vector5, num3, transform.GetComponent<Rigidbody2D>().gravityScale);
							if (WeaponHolder.FacingRight != vector3.x > 0f)
							{
								vector3.x *= -1f;
							}
							float randomTravelVelocity = projectileWeaponType.ProjectileLaunchType.ProjectileType.RandomTravelVelocity;
							float magnitude = vector3.magnitude;
							if (magnitude > randomTravelVelocity)
							{
								vector3 *= randomTravelVelocity / magnitude;
								num3 *= randomTravelVelocity / magnitude;
							}
							component.SetTotalLifeTime(num3);
						}
					}
				}
				transform.GetComponent<Rigidbody2D>().velocity = vector3;
			}
			float angularVelocity = ((!(WeaponHolder.LookDirection.x < 0f)) ? (0f - projectileType.RotationForce) : projectileType.RotationForce);
			if (projectileType.RotationForce != 0f)
			{
				transform.GetComponent<Rigidbody2D>().angularVelocity = angularVelocity;
			}
			if (projectileWeaponType.HasLever)
			{
				RemoveGrenadeLever(gameObject);
			}
			component.RegisterVelocity();
		}
		if (onlyCheckMeleeDamage)
		{
			return;
		}
		if (projectileWeaponType.MuzzleEffect != null)
		{
			if (sortType != null && sortType.muzzleTransform != null)
			{
				AddMuzzleFlash(sortType.muzzleTransform.rotation, sortType.muzzleTransform.position, sortType);
				lastMuzzleFlash.transform.parent = sortType.muzzleTransform;
			}
			else
			{
				AddMuzzleFlash(rotation, bulletSpawnTransform.position);
			}
		}
		if (projectileWeaponType.BulletCasingType != null && !projectileWeaponType.BulletCasingType.SpawnByAnimationEvent)
		{
			AddBulletCasing();
		}
	}

	private Vector3 RoughAimedBallisticVelocity(Vector2 source, Vector2 target, float angle)
	{
		Vector2 vector = target - source;
		vector.y = 0f;
		float magnitude = vector.magnitude;
		float num = angle * ((float)Math.PI / 180f);
		vector.y = magnitude * Mathf.Tan(num);
		float num2 = Mathf.Sqrt(magnitude * Physics.gravity.magnitude / Mathf.Sin(2f * num));
		return num2 * vector.normalized;
	}

	private Vector3 AimedBallisticVelocity(Vector2 source, Vector2 target, float timeToTarget, float gravityFactor)
	{
		Vector2 vector = target - source;
		float y = vector.y / timeToTarget - 0.5f * Physics2D.gravity.y * gravityFactor * timeToTarget;
		return new Vector2(vector.x / timeToTarget, y);
	}

	private void DoStabEffect(StabWeaponType stabWeaponType)
	{
		float hitBoxHeight = stabWeaponType.HitBoxHeight;
		float hitBoxWidth = stabWeaponType.HitBoxWidth;
		int num = WeaponHolder.DamageableLayerMask;
		if (stabWeaponType.CanHitAllies)
		{
			num |= WeaponHolder.AllyLayerMask;
		}
		Transform[] array = meleeWeaponPoints;
		foreach (Transform transform in array)
		{
			Vector2 pointA = transform.position;
			Vector2 pointB;
			if (stabWeaponType.HitBoxUntilUnitBottom)
			{
				float num2 = WeaponHolder.BottomPosition.y + 0.1f;
				if (pointA.y <= num2)
				{
					pointA.y = num2 + 0.01f;
				}
				if (stabWeaponType.HitBoxUntilUnitCenter)
				{
					pointB = new Vector2(WeaponHolder.transform.position.x, num2);
				}
				else
				{
					pointA.x -= hitBoxWidth / 2f;
					pointB = new Vector2(pointA.x + hitBoxWidth, num2);
				}
			}
			else
			{
				pointA.y -= hitBoxHeight / 2f;
				if (stabWeaponType.HitBoxUntilUnitCenter)
				{
					pointB = new Vector2(WeaponHolder.transform.position.x, pointA.y + hitBoxHeight);
				}
				else
				{
					pointA.x -= hitBoxWidth / 2f;
					pointB = new Vector2(pointA.x + hitBoxWidth, pointA.y + hitBoxHeight);
				}
			}
			int num3 = Physics2D.OverlapAreaNonAlloc(pointA, pointB, Master.colliderHits, num);
			for (int j = 0; j < num3; j++)
			{
				DamageableMonoBehaviour component = Master.colliderHits[j].GetComponent<DamageableMonoBehaviour>();
				if (component != null && !hitDamageables.Contains(component.ActualDamageableMonoBehaviour()) && (!(component is IWeaponHolder) || (IWeaponHolder)component != WeaponHolder))
				{
					Vector2 kickBackVelocity = stabWeaponType.KickBackVelocity;
					if (!WeaponHolder.FacingRight)
					{
						kickBackVelocity.x *= -1f;
					}
					float num4 = 1f;
					if (WeaponHolder != null)
					{
						num4 = WeaponHolder.DamageGivenFactor;
					}
					component.TakeDamage(stabWeaponType.Damage * num4, WeaponType, stabWeaponType.DamageType, transform.position, Vector2.zero, kickBackVelocity, false, false, WeaponHolder.DamageSource);
					hitDamageables.Add(component.ActualDamageableMonoBehaviour());
				}
			}
		}
		if (!stabWeaponType.OneHitPerAttack)
		{
			hitDamageables.Clear();
		}
	}

	public void Stop()
	{
		DoneEffect = false;
		if (WeaponType is EnergyWeaponType)
		{
			LightningBolt[] array = UnityEngine.Object.FindObjectsOfType<LightningBolt>();
			foreach (LightningBolt lightningBolt in array)
			{
				lightningBolt.Stop();
			}
			if (lastMuzzleFlash != null)
			{
				lastMuzzleFlash.GetComponent<ParticleSystem>().GetComponent<ParticleSystem>().Stop();
				UnityEngine.Object.Destroy(lastMuzzleFlash, 1f);
				lastMuzzleFlash = null;
			}
		}
		StopWeaponSound();
	}

	public void OnDestroy()
	{
		StopWeaponSoundInstantly();
	}

	public void Update()
	{
		UpdateSound();
	}

	private void UpdateSound()
	{
		if (lastAttackStartSound != null && lastAttackStartSound.IsDone())
		{
			lastAttackStartSound = null;
		}
		if (lastAttackSound != null && lastAttackSound.IsDone())
		{
			lastAttackSound = null;
		}
		if (lastReloadSound != null && lastReloadSound.IsDone())
		{
			lastReloadSound = null;
		}
		if (WeaponHolder != null)
		{
			if (lastAttackStartSound != null)
			{
				lastAttackStartSound.Move(WeaponHolder.transform.position);
			}
			if (lastAttackSound != null)
			{
				lastAttackSound.Move(WeaponHolder.transform.position);
			}
			if (lastReloadSound != null)
			{
				lastReloadSound.Move(WeaponHolder.transform.position);
			}
		}
	}

	private void RemoveGrenadeLever(GameObject projectileGameObject)
	{
		Transform child = projectileGameObject.transform.GetChild(0);
		child.gameObject.AddComponent<Rigidbody2D>();
		UnityEngine.Object.Destroy(child.gameObject, 4f);
		child.GetComponent<Rigidbody2D>().velocity = WeaponHolder.Velocity / 2f + new Vector2(1.5f, 3f);
		child.GetComponent<Rigidbody2D>().angularVelocity = WeaponHolder.LookDirection.x * -400f;
		child.parent = null;
	}

	private void AddSmokeTrail(GameObject projectileGameObject)
	{
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("Prefabs/Particles/smokeTrail"), projectileGameObject.transform.position, Quaternion.identity);
		gameObject.transform.parent = projectileGameObject.transform;
		gameObject.transform.localPosition = new Vector3(-0.5f, 0f, 0f);
		gameObject.GetComponent<ParticleSystem>().Play();
	}

	public void AddBulletCasing()
	{
		if (lastBulletCasingEffectFrame != Time.frameCount && Quality.SpawnBulletCasings && bulletCasingSpawnTransform != null)
		{
			lastBulletCasingEffectFrame = Time.frameCount;
			BulletCasingType bulletCasingType = WeaponType.BulletCasingType;
			Vector3 scale;
			Quaternion rotation;
			Misc.GetScaleAndRotation(bulletCasingSpawnTransform, out scale, out rotation);
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(bulletCasingType.Prefab, bulletCasingSpawnTransform.position, rotation);
			gameObject.transform.localScale = scale;
			Rigidbody2D rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
			float num = WeaponHolder.LookDirection.x * bulletCasingType.LaunchAngularVelocity;
			rigidbody2D.velocity = WeaponHolder.Velocity / 2f + new Vector2((0f - num) / 1000f, bulletCasingType.LaunchVelocity);
			rigidbody2D.angularVelocity = num;
			UnityEngine.Object.Destroy(gameObject, Quality.RandomBulletCasingsCleanTime);
		}
	}

	private void ChangeMuzzleSortingIDAndOrder(GameObject muzzle, int sortingLayerID, int sortingOrder)
	{
		sortingLayerID = Data.ToSortingLayerID(sortingLayerID);
		ParticleSystem[] componentsInChildren = muzzle.GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			particleSystem.GetComponent<Renderer>().sortingLayerID = sortingLayerID;
			particleSystem.GetComponent<Renderer>().sortingOrder = sortingOrder;
		}
		SpriteRenderer[] componentsInChildren2 = muzzle.GetComponentsInChildren<SpriteRenderer>();
		foreach (SpriteRenderer spriteRenderer in componentsInChildren2)
		{
			spriteRenderer.sortingLayerID = sortingLayerID;
			spriteRenderer.sortingOrder = sortingOrder;
		}
	}

	private void AddMuzzleFlash(Quaternion rotation, Vector3 pos, WeaponFireActionSortingType sortType = null)
	{
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(WeaponType.MuzzleEffect.Prefab);
		gameObject.transform.position = pos;
		gameObject.transform.rotation = rotation;
		if (sortType == null || (sortType != null && sortType.sortingType == EWeaponFireActionSortingType.UNIT))
		{
			ChangeMuzzleSortingIDAndOrder(gameObject, 7, WeaponHolder.StartDepth + 48);
		}
		else if (sortType != null && sortType.sortingType == EWeaponFireActionSortingType.CUSTOM)
		{
			ChangeMuzzleSortingIDAndOrder(gameObject, sortType.customLayerID, sortType.customLayerOrder);
		}
		if (WeaponType.MuzzleEffect.AttachedToWeaponGO)
		{
			if ((bool)gameObject.GetComponent<ParticleBehaviour>())
			{
				gameObject.GetComponent<ParticleBehaviour>().Follow(bulletSpawnTransform.gameObject, false, false);
			}
			else
			{
				Debug.LogWarning("Missing particle behaviour to Follow target");
			}
		}
		if (!WeaponHolder.FacingRight && WeaponType.MuzzleEffect.FlipLikeTheWeapon)
		{
			Vector3 localScale = gameObject.transform.localScale;
			localScale.x = 0f - localScale.x;
			gameObject.transform.localScale = localScale;
		}
		if (!WeaponType.MuzzleEffect.StayUntilTheEnd)
		{
			UnityEngine.Object.Destroy(gameObject, WeaponType.MuzzleEffect.LifeTime);
		}
		lastMuzzleFlash = gameObject;
	}
}
