using System.Collections.Generic;
using UnityEngine;

public class SteamBehaviour : MonoBehaviour
{
	private enum SteamState
	{
		INITIAL = 0,
		EMITTING_ONCE = 1,
		EMITTING_LOOP = 2,
		FADING = 3,
		FADE_OUT_AND_STOP = 4,
		WAITING_FOR_NEXT_EMIT = 5,
		DONE = 6
	}

	private const float NORMAL_FADE_TIME = 0.4f;

	private const float NORMAL_APPEAR_TIME = 0.45f;

	private const float POISON_FADE_TIME = 0.35f;

	private const float POISON_APPEAR_TIME = 0.4f;

	private const float FINAL_WIDTH = 3f;

	private const float VELOCITY = 10f;

	private const float GRAVITY_FACTOR = -0.5f;

	private SteamState steamState;

	public float waitTime;

	public float interval = 3f;

	public float emitTime = 0.3f;

	public bool poisonous;

	public float pushVelocity = 9f;

	public float reachVelocityTime = 0.3f;

	public float sizeModifier = 1f;

	private float velocity;

	private float finalWidth;

	private Vector2 gravity;

	private float fadeTime;

	private float appearTime;

	private float lastEmitStart = float.NegativeInfinity;

	private float lastFadeStart = float.NegativeInfinity;

	private new ParticleSystem particleSystem;

	private List<Unit> hitUnits = new List<Unit>();

	private OffsetSoundRangeType soundRangeType;

	private AudioSourceSession audioSession;

	private void Start()
	{
		velocity = 10f * sizeModifier;
		finalWidth = 3f * sizeModifier;
		gravity = -0.25f * Physics2D.gravity;
		appearTime = ((!poisonous) ? 0.45f : 0.4f);
		fadeTime = ((!poisonous) ? 0.4f : 0.35f);
		particleSystem = GetComponent<ParticleSystem>();
		if (particleSystem.startLifetime == 1.2f && poisonous)
		{
			appearTime = 0.8f;
			finalWidth *= 0.45f / appearTime;
		}
		if (interval > 0f)
		{
			float num = interval - waitTime;
			num %= interval;
			if (num < 0f)
			{
				num += interval;
			}
			lastEmitStart = Time.timeSinceLevelLoad - num;
			if (Time.timeSinceLevelLoad != 0f && num != 0f)
			{
				particleSystem.Stop();
				ChangeSteamState(SteamState.WAITING_FOR_NEXT_EMIT);
			}
			else if (num < emitTime)
			{
				particleSystem.Simulate(num, false, true);
				particleSystem.Play(false);
				ChangeSteamState(SteamState.EMITTING_ONCE);
			}
			else if (num < emitTime + fadeTime)
			{
				lastFadeStart = Time.timeSinceLevelLoad - (num - emitTime);
				particleSystem.Simulate(emitTime, false, true);
				particleSystem.enableEmission = false;
				particleSystem.Simulate(num - emitTime, false, false);
				particleSystem.Play(false);
				ChangeSteamState(SteamState.FADING);
			}
			else
			{
				particleSystem.Stop();
				ChangeSteamState(SteamState.WAITING_FOR_NEXT_EMIT);
			}
		}
		else
		{
			ChangeSteamState(SteamState.EMITTING_LOOP);
		}
	}

	private void CalculateSoundRange(SoundType type)
	{
		if (soundRangeType == null)
		{
			float fadeDistance = type.FadeDistance;
			emitTime = Mathf.Min(appearTime, emitTime);
			float num = finalWidth * emitTime;
			Vector2 vector = base.transform.up;
			float fixedDeltaTime = Time.fixedDeltaTime;
			float num2 = Mathf.Floor(emitTime / fixedDeltaTime);
			Vector2 vector2 = (Vector2)base.transform.position + (velocity * emitTime + num) / 2f * vector + fixedDeltaTime * fixedDeltaTime * (num2 + 1f) * num2 * 0.25f * gravity;
			Vector2 targetOffset = new Vector2(vector2.x - base.transform.position.x, vector2.y - base.transform.position.y);
			Vector2 fadingRange = new Vector2(fadeDistance, fadeDistance * 0.6666f);
			Vector2 maxVolumeRange = new Vector2(Mathf.Abs(targetOffset.x), Mathf.Abs(targetOffset.y));
			soundRangeType = new OffsetSoundRangeType(maxVolumeRange, fadingRange, targetOffset);
		}
	}

	private bool CheckToSpawnSound(SoundType type)
	{
		if (audioSession == null)
		{
			CalculateSoundRange(type);
			if (soundRangeType.IsInsideRange(base.transform.position, 4f))
			{
				audioSession = type.PlayStationary3DSoundClip(base.transform.position, soundRangeType);
				if (!type.Loops)
				{
					audioSession = null;
				}
				return false;
			}
		}
		return true;
	}

	private void CheckToStopSound()
	{
		if (audioSession != null && soundRangeType != null && !soundRangeType.IsInsideRange(base.transform.position, 5f))
		{
			audioSession.Stop();
			audioSession = null;
		}
	}

	private void Update()
	{
		switch (steamState)
		{
		case SteamState.EMITTING_ONCE:
			if (Time.timeSinceLevelLoad - lastEmitStart >= emitTime)
			{
				FadeOut();
			}
			break;
		case SteamState.EMITTING_LOOP:
			if (CheckToSpawnSound(Data.steamConstantSound))
			{
				CheckToStopSound();
			}
			break;
		case SteamState.FADING:
			if (Time.timeSinceLevelLoad - lastFadeStart >= fadeTime)
			{
				FadingDone();
			}
			break;
		case SteamState.FADE_OUT_AND_STOP:
			if (!(Time.timeSinceLevelLoad - lastFadeStart >= fadeTime))
			{
			}
			break;
		case SteamState.WAITING_FOR_NEXT_EMIT:
			if (Time.timeSinceLevelLoad - lastEmitStart >= interval)
			{
				EmitOnce();
			}
			break;
		}
	}

	private void EmitOnce()
	{
		particleSystem.enableEmission = true;
		particleSystem.Play(false);
		ChangeSteamState(SteamState.EMITTING_ONCE);
		lastEmitStart += interval;
		CheckToSpawnSound(Data.steamSound);
	}

	public void Stop()
	{
		particleSystem.Stop(false);
		ChangeSteamState(SteamState.DONE);
		if (audioSession != null)
		{
			audioSession.Stop();
			audioSession = null;
		}
	}

	private static Camera cachedCamera;

	private static float nextCameraFindTime;

	private static Camera GetCamera()
	{
		if (cachedCamera == null || !cachedCamera.gameObject.activeInHierarchy || Time.unscaledTime >= nextCameraFindTime)
		{
			nextCameraFindTime = Time.unscaledTime + 1f;
			cachedCamera = Camera.main;
		}
		return cachedCamera;
	}

	private void FixedUpdate()
	{
		if (steamState == SteamState.DONE || steamState == SteamState.WAITING_FOR_NEXT_EMIT || steamState == SteamState.INITIAL)
		{
			return;
		}
		Camera camera = GetCamera();
		if (camera != null)
		{
			Vector3 camPos = camera.transform.position;
			Vector3 pos = base.transform.position;
			if (camPos.x - pos.x > 32f || pos.x - camPos.x > 32f || camPos.y - pos.y > 24f || pos.y - camPos.y > 24f)
			{
				// Far from the screen: no unit can be hit here, skip the physics checks.
				return;
			}
		}
		switch (steamState)
		{
		case SteamState.EMITTING_ONCE:
			CheckCollisions(Time.timeSinceLevelLoad - lastEmitStart, 0f);
			break;
		case SteamState.EMITTING_LOOP:
			CheckCollisions(appearTime, 0f);
			break;
		case SteamState.FADING:
			CheckCollisions(Time.timeSinceLevelLoad - lastEmitStart, Time.timeSinceLevelLoad - lastFadeStart);
			break;
		}
	}

	public void FadeOutAndStop()
	{
		switch (steamState)
		{
		case SteamState.EMITTING_ONCE:
			lastFadeStart = Time.timeSinceLevelLoad;
			particleSystem.enableEmission = false;
			ChangeSteamState(SteamState.FADE_OUT_AND_STOP);
			break;
		case SteamState.EMITTING_LOOP:
			lastFadeStart = Time.timeSinceLevelLoad;
			particleSystem.enableEmission = false;
			if (audioSession != null)
			{
				audioSession.FadeOut(0.3f);
			}
			ChangeSteamState(SteamState.FADE_OUT_AND_STOP);
			break;
		case SteamState.FADING:
			ChangeSteamState(SteamState.FADE_OUT_AND_STOP);
			break;
		case SteamState.WAITING_FOR_NEXT_EMIT:
			ChangeSteamState(SteamState.DONE);
			break;
		case SteamState.FADE_OUT_AND_STOP:
			break;
		}
	}

	private void FadeOut()
	{
		lastFadeStart = Time.timeSinceLevelLoad;
		particleSystem.enableEmission = false;
		ChangeSteamState(SteamState.FADING);
	}

	private void FadingDone()
	{
		if (interval > 0f)
		{
			ChangeSteamState(SteamState.WAITING_FOR_NEXT_EMIT);
		}
		else
		{
			ChangeSteamState(SteamState.DONE);
		}
	}

	private void CheckCollisions(float emitTime, float fadingTime)
	{
		Vector2 vector = base.transform.position;
		emitTime = Mathf.Min(appearTime, emitTime);
		int layerMask = (1 << Data.PLAYER_LAYER) | (1 << Data.GANGSTER_LAYER) | (1 << Data.ZOMBIE_LAYER) | (1 << Data.ARMY_LAYER) | (1 << Data.DEAD_UNITS_LAYER);
		float num = finalWidth * emitTime;
		Vector2 vector2 = base.transform.up;
		float fixedDeltaTime = Time.fixedDeltaTime;
		float num2 = Mathf.Floor(emitTime / fixedDeltaTime);
		float num3 = Mathf.Floor(fadingTime * appearTime / fadeTime / fixedDeltaTime);
		Vector2 point = vector + (velocity * emitTime + num) / 2f * vector2 + fixedDeltaTime * fixedDeltaTime * (num2 + 1f) * num2 * 0.25f * gravity;
		float radius = (velocity * emitTime + num) / 2f + (fixedDeltaTime * fixedDeltaTime * (num2 + 1f) * num2 * 0.5f * gravity).magnitude / 2f;
		if (!Physics2D.OverlapCircle(point, radius, layerMask))
		{
			return;
		}
		hitUnits.Clear();
		Vector2 vector3 = base.transform.right;
		point = vector + velocity * emitTime * vector2 + fixedDeltaTime * fixedDeltaTime * (num2 + 1f) * num2 * 0.5f * gravity;
		radius = num;
		int num4 = Physics2D.OverlapCircleNonAlloc(point, radius, Master.colliderHits, layerMask);
		for (int i = 0; i < num4; i++)
		{
			OnColliderHit(Master.colliderHits[i], vector2);
		}
		for (int j = -1; j <= 1; j++)
		{
			Vector2 start = vector;
			if (fadingTime > 0f)
			{
				start += (float)j * num * fadingTime / fadeTime * vector3 + velocity * emitTime * fadingTime / fadeTime * vector2 + fixedDeltaTime * fixedDeltaTime * (num3 + 1f) * num3 * 0.5f * gravity;
				if (j == 0)
				{
					start -= num * fadingTime / fadeTime * vector2;
				}
			}
			Vector2 end = vector + (float)j * num * vector3 + velocity * emitTime * vector2 + fixedDeltaTime * fixedDeltaTime * (num2 + 1f) * num2 * 0.5f * gravity;
			if (j == 0)
			{
				end -= num * vector2;
			}
			num4 = Physics2D.LinecastNonAlloc(start, end, Master.raycastHits, layerMask);
			for (int k = 0; k < num4; k++)
			{
				OnColliderHit(Master.raycastHits[k].collider, vector2);
			}
		}
	}

	private void OnColliderHit(Collider2D collider, Vector2 up)
	{
		Unit component = collider.GetComponent<Unit>();
		if (component != null && component.IsAlive && (component.CanActivateTriggers() || !poisonous) && !hitUnits.Contains(component))
		{
			hitUnits.Add(component);
			if (pushVelocity > 0f)
			{
				Vector2 desiredVelocity = pushVelocity * up;
				component.GoToVelocity(desiredVelocity, 1f / reachVelocityTime);
			}
			if (poisonous)
			{
				component.TakeDamage(Data.POISONOUS_GAS_DAMAGE * Time.fixedDeltaTime, null, Data.gasDamageType, component.transform.position, Vector2.zero, Vector2.zero, true, false, null);
			}
		}
	}

	private void ChangeSteamState(SteamState newSteamState)
	{
		steamState = newSteamState;
	}
}
