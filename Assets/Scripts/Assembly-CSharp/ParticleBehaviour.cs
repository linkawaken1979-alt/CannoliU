using UnityEngine;

public class ParticleBehaviour : MonoBehaviour
{
	public GameObject target;

	private Vector3 lastTargetPosition = default(Vector3);

	private Vector3 lastTargetRotation = default(Vector3);

	private bool followTargetRotation;

	private bool destroyWithTarget;

	private float stopEmitTimer;

	private float decreaseParticlesTimer;

	private float decreaseSpeedParticlesLifeTime;

	private void Update()
	{
		if (target != null)
		{
			if (lastTargetPosition == default(Vector3))
			{
				lastTargetPosition = target.transform.position;
			}
			base.transform.Translate(target.transform.position - lastTargetPosition);
			lastTargetPosition = target.transform.position;
			if (followTargetRotation)
			{
				if (lastTargetRotation == default(Vector3))
				{
					lastTargetRotation = target.transform.localEulerAngles;
				}
				base.transform.Rotate(target.transform.localEulerAngles - lastTargetRotation);
				lastTargetRotation = target.transform.localEulerAngles;
			}
		}
		if (target == null && destroyWithTarget)
		{
			Object.Destroy(base.gameObject);
		}
		if (stopEmitTimer > 0f)
		{
			stopEmitTimer = Mathf.Clamp(stopEmitTimer -= Time.deltaTime, 0f, float.PositiveInfinity);
			if (stopEmitTimer <= 0f)
			{
				StopEmittingNow();
			}
		}
		if (decreaseParticlesTimer > 0f)
		{
			decreaseParticlesTimer = Mathf.Clamp(decreaseParticlesTimer -= Time.deltaTime, 0f, float.PositiveInfinity);
		}
		if (decreaseParticlesTimer == 0f && decreaseSpeedParticlesLifeTime > 0f)
		{
			DecreaseParticlesLifeTime(decreaseSpeedParticlesLifeTime * Time.deltaTime);
		}
	}

	public void Follow(GameObject target, bool followTargetRotation, bool destroyWithTarget)
	{
		this.target = target;
		this.followTargetRotation = followTargetRotation;
		this.destroyWithTarget = destroyWithTarget;
		lastTargetPosition = target.transform.position;
		lastTargetRotation = target.transform.localEulerAngles;
	}

	public void StopEmittingAfter(float time)
	{
		stopEmitTimer = time;
	}

	public void DecreaseParticleLifeTime(float decreaseTime, float decreaseSpeed)
	{
		decreaseParticlesTimer = decreaseTime;
		decreaseSpeedParticlesLifeTime = decreaseSpeed;
	}

	private void StopEmittingNow()
	{
		ParticleSystem[] componentsInChildren = base.gameObject.GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			particleSystem.enableEmission = false;
		}
		ParticleEmitter[] componentsInChildren2 = base.gameObject.GetComponentsInChildren<ParticleEmitter>();
		foreach (ParticleEmitter particleEmitter in componentsInChildren2)
		{
			particleEmitter.emit = false;
		}
	}

	private void DecreaseParticlesLifeTime(float step)
	{
		ParticleSystem[] componentsInChildren = base.gameObject.GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			particleSystem.startLifetime = Mathf.Lerp(particleSystem.startLifetime, 0f, step);
		}
		ParticleEmitter[] componentsInChildren2 = base.gameObject.GetComponentsInChildren<ParticleEmitter>();
		foreach (ParticleEmitter particleEmitter in componentsInChildren2)
		{
			particleEmitter.minEnergy = Mathf.Lerp(particleEmitter.minEnergy, 0f, step);
			particleEmitter.maxEnergy = Mathf.Lerp(particleEmitter.maxEnergy, 0f, step);
		}
	}
}
