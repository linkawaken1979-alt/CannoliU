using UnityEngine;

public class LightningBolt : MonoBehaviour
{
	private static float MINIMUM_LIFE_TIME = 0.25f;

	private bool autoDestructAfterMinimumLifeTime;

	private float lifeTime;

	private IWeaponHolder source;

	private GameObject target;

	private Vector3 lastTargetPosition;

	private bool visible;

	private ParticleSystemRenderer beamRenderer;

	private ActiveWeapon activeWeapon;

	public void Init(IWeaponHolder source, GameObject target, ActiveWeapon activeWeapon)
	{
		this.source = source;
		this.target = target;
		this.activeWeapon = activeWeapon;
		beamRenderer = Misc.FindChildRecursively(base.transform, "P_lightning_beam").GetComponent<ParticleSystemRenderer>();
		visible = true;
		lastTargetPosition = target.transform.position;
	}

	private void Update()
	{
		if (visible && (target == null || source == null))
		{
			Stop();
		}
		if (autoDestructAfterMinimumLifeTime && lifeTime > MINIMUM_LIFE_TIME)
		{
			Stop();
		}
		if (visible)
		{
			lifeTime += Time.deltaTime;
			RepositionBeam();
		}
	}

	public void Stop()
	{
		if (lifeTime < MINIMUM_LIFE_TIME)
		{
			autoDestructAfterMinimumLifeTime = true;
			return;
		}
		visible = false;
		ParticleSystem[] componentsInChildren = base.transform.GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			particleSystem.Stop();
		}
	}

	private void RepositionBeam()
	{
		if (target != null)
		{
			base.transform.position = target.transform.position;
			lastTargetPosition = target.transform.position;
		}
		else
		{
			base.transform.position = lastTargetPosition;
		}
		Vector2 vector = (Vector2)activeWeapon.BulletSpawnPosition - (Vector2)base.transform.position;
		float magnitude = vector.magnitude;
		if (magnitude > 0f)
		{
			float num = Mathf.Atan2(vector.x, vector.y) * 57.29578f;
			base.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, 0f - num));
		}
		beamRenderer.lengthScale = magnitude * 1.3f;
	}
}
