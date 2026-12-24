#if UNITY_WIIU
using System.Collections.Generic;
using UnityEngine;

public class WiiUParticleOptimizer : MonoBehaviour
{
	private const float CULL_INTERVAL = 0.25f;

	private struct ParticleOriginal
	{
		public int maxParticles;

		public float rateOverTime;

		public float rateOverDistance;

		public float startSize;
	}

	private static WiiUParticleOptimizer instance;

	private static Camera cachedCamera;

	private static float nextCameraFindTime;

	private readonly HashSet<int> processed = new HashSet<int>();

	private readonly Dictionary<int, ParticleSystem> modifiedSystems = new Dictionary<int, ParticleSystem>();

	private readonly Dictionary<int, ParticleOriginal> originals = new Dictionary<int, ParticleOriginal>();

	private readonly HashSet<int> pausedIds = new HashSet<int>();

	private readonly List<ParticleSystem> loopingSystems = new List<ParticleSystem>();

	private int lastQuality = -1;

	private int lastDensity = -1;

	private int pendingScans;

	private float nextScanTime;

	private float nextCullTime;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Boot()
	{
		if (!(instance != null))
		{
			GameObject gameObject = new GameObject("WiiUParticleOptimizer");
			Object.DontDestroyOnLoad(gameObject);
			instance = gameObject.AddComponent<WiiUParticleOptimizer>();
		}
	}

	private static Camera GetCamera()
	{
		if (cachedCamera == null || !cachedCamera.gameObject.activeInHierarchy || Time.unscaledTime >= nextCameraFindTime)
		{
			nextCameraFindTime = Time.unscaledTime + 1f;
			cachedCamera = Camera.main;
		}
		return cachedCamera;
	}

	private void OnLevelWasLoaded(int level)
	{
		// Old scene objects are gone. Scan twice per level load: once early, once after the first seconds.
		loopingSystems.Clear();
		pausedIds.Clear();
		processed.Clear();
		modifiedSystems.Clear();
		originals.Clear();
		lastQuality = -1;
		lastDensity = -1;
		pendingScans = 2;
		nextScanTime = Time.unscaledTime + 0.5f;
		nextCullTime = Time.unscaledTime + 0.25f;
	}

	private void Update()
	{
		int qualityLevel = WiiUOptions.EffectsQuality;
		int density = WiiUOptions.ParticleDensity;
		if (qualityLevel != lastQuality || density != lastDensity)
		{
			bool hadSettings = lastQuality != -1;
			ResumeAll();
			RestoreAllParticles();
			lastQuality = qualityLevel;
			lastDensity = density;
			processed.Clear();
			loopingSystems.Clear();
			if (hadSettings || pendingScans <= 0)
			{
				pendingScans = 1;
				nextScanTime = 0f;
			}
			nextCullTime = 0f;
		}
		if (pendingScans > 0 && Time.unscaledTime >= nextScanTime)
		{
			pendingScans--;
			nextScanTime += 4.5f;
			ApplyParticleLimits();
		}
		if (Time.unscaledTime >= nextCullTime)
		{
			nextCullTime = Time.unscaledTime + CULL_INTERVAL;
			if (qualityLevel == WiiUOptions.EffectsHigh)
			{
				if (pausedIds.Count > 0)
				{
					ResumeAll();
				}
			}
			else
			{
				CullFarSystems();
			}
		}
	}

	private void ApplyParticleLimits()
	{
		int density = WiiUOptions.ParticleDensity;
		bool limitParticles = density != WiiUOptions.ParticleDensityHigh;
		bool low = density == WiiUOptions.ParticleDensityLow;
		ParticleSystem[] array = Object.FindObjectsOfType<ParticleSystem>();
		for (int i = 0; i < array.Length; i++)
		{
			ParticleSystem particleSystem = array[i];
			if (particleSystem == null)
			{
				continue;
			}
			int instanceID = particleSystem.GetInstanceID();
			if (processed.Contains(instanceID))
			{
				continue;
			}
			processed.Add(instanceID);
			ParticleSystem.MainModule main = particleSystem.main;
			if (limitParticles)
			{
				string text = particleSystem.gameObject.name.ToLowerInvariant();
				ParticleSystem.EmissionModule emission = particleSystem.emission;
				ParticleOriginal particleOriginal = default(ParticleOriginal);
				particleOriginal.maxParticles = main.maxParticles;
				particleOriginal.rateOverTime = emission.rateOverTimeMultiplier;
				particleOriginal.rateOverDistance = emission.rateOverDistanceMultiplier;
				particleOriginal.startSize = main.startSizeMultiplier;
				modifiedSystems[instanceID] = particleSystem;
				originals[instanceID] = particleOriginal;
				if (text.Contains("poisonousgas"))
				{
					// Big prewarmed gas clouds: cap count, cut emission and make the quads smaller.
					int gasCap = (low ? 24 : 40);
					float gasRate = (low ? 0.2f : 0.35f);
					float gasSize = (low ? 0.55f : 0.7f);
					if (particleOriginal.maxParticles > gasCap)
					{
						main.maxParticles = gasCap;
					}
					if (emission.enabled)
					{
						emission.rateOverTimeMultiplier = particleOriginal.rateOverTime * gasRate;
						emission.rateOverDistanceMultiplier = particleOriginal.rateOverDistance * gasRate;
					}
					main.startSizeMultiplier = particleOriginal.startSize * gasSize;
					particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
					particleSystem.Play(true);
				}
				else
				{
					bool flag = text.Contains("rain") || text.Contains("drops");
					float num = ((low) ? (flag ? 0.05f : 0.2f) : (flag ? 0.08f : 0.35f));
					if (particleOriginal.maxParticles > 16)
					{
						main.maxParticles = Mathf.Max(8, Mathf.RoundToInt((float)particleOriginal.maxParticles * num));
					}
					if (emission.enabled)
					{
						emission.rateOverTimeMultiplier = particleOriginal.rateOverTime * num;
						emission.rateOverDistanceMultiplier = particleOriginal.rateOverDistance * num;
					}
				}
			}
			if (main.loop && particleSystem.GetComponentInParent<RainManager>() == null)
			{
				loopingSystems.Add(particleSystem);
			}
		}
	}

	private void RestoreAllParticles()
	{
		foreach (KeyValuePair<int, ParticleSystem> modifiedSystem in modifiedSystems)
		{
			ParticleSystem value = modifiedSystem.Value;
			if (value == null)
			{
				continue;
			}
			ParticleOriginal particleOriginal;
			if (!originals.TryGetValue(modifiedSystem.Key, out particleOriginal))
			{
				continue;
			}
			ParticleSystem.MainModule main = value.main;
			ParticleSystem.EmissionModule emission = value.emission;
			main.maxParticles = particleOriginal.maxParticles;
			main.startSizeMultiplier = particleOriginal.startSize;
			emission.rateOverTimeMultiplier = particleOriginal.rateOverTime;
			emission.rateOverDistanceMultiplier = particleOriginal.rateOverDistance;
		}
		modifiedSystems.Clear();
		originals.Clear();
	}

	private void CullFarSystems()
	{
		Camera camera = GetCamera();
		if (camera == null)
		{
			return;
		}
		Vector3 camPos = camera.transform.position;
		float halfHeight = camera.orthographicSize;
		if (halfHeight <= 0.01f)
		{
			halfHeight = 6f;
		}
		float cullMargin = WiiUOptions.EffectCullMargin;
		float viewHalfWidth = halfHeight * camera.aspect;
		float marginX = viewHalfWidth + cullMargin;
		float marginY = halfHeight + cullMargin;
		for (int i = loopingSystems.Count - 1; i >= 0; i--)
		{
			ParticleSystem particleSystem = loopingSystems[i];
			if (particleSystem == null)
			{
				loopingSystems.RemoveAt(i);
				continue;
			}
			bool far = false;
			ParticleSystemRenderer particleRenderer = particleSystem.GetComponent<ParticleSystemRenderer>();
			if (particleRenderer != null)
			{
				Bounds bounds = particleRenderer.bounds;
				if (bounds.size.x > 0.01f || bounds.size.y > 0.01f)
				{
					far = bounds.min.x > camPos.x + marginX || bounds.max.x < camPos.x - marginX || bounds.min.y > camPos.y + marginY || bounds.max.y < camPos.y - marginY;
				}
			}
			else
			{
				Vector3 pos = particleSystem.transform.position;
				far = Mathf.Abs(pos.x - camPos.x) > marginX || Mathf.Abs(pos.y - camPos.y) > marginY;
			}
			int id = particleSystem.GetInstanceID();
			bool isPaused = pausedIds.Contains(id);
			if (far && !isPaused)
			{
				particleSystem.Pause(true);
				pausedIds.Add(id);
			}
			else if (!far && isPaused)
			{
				pausedIds.Remove(id);
				particleSystem.Play(true);
			}
		}
	}

	private void ResumeAll()
	{
		for (int i = 0; i < loopingSystems.Count; i++)
		{
			ParticleSystem particleSystem = loopingSystems[i];
			if (particleSystem != null && pausedIds.Contains(particleSystem.GetInstanceID()))
			{
				particleSystem.Play(true);
			}
		}
		pausedIds.Clear();
	}
}
#endif
