using System.Runtime.InteropServices;
using UnityEngine;

public class ParticleEffectType
{
	private string prefabPath;

	private Object prefabObject;

	private int lastPreload = -1;

	public Object PrefabObject
	{
		get
		{
			if (prefabPath.Length > 0 && prefabObject == null)
			{
				prefabObject = Resources.Load(prefabPath);
			}
			return prefabObject;
		}
	}

	public float LifeTime { get; private set; }

	public float EmittingTime { get; private set; }

	public SoundType SoundType { get; private set; }

	public float StartTimeParticlesDecrease { get; private set; }

	public float DecreaseSpeedParticlesLifeTime { get; private set; }

	public float FadeOutAfterPercentage { get; private set; }

	public string[] ObjectsToColorize { get; private set; }

	public ParticleEffectType(string prefabPath, float lifeTime, SoundType soundType = null, float emittingTime = 0f, float startTimeParticlesDecrease = 0f, float decreaseSpeedParticlesLifeTime = 0f, float fadeOutAfterPercentage = 0f, string[] objectsToColorize = null)
	{
		this.prefabPath = prefabPath;
		LifeTime = lifeTime;
		SoundType = soundType;
		EmittingTime = emittingTime;
		StartTimeParticlesDecrease = startTimeParticlesDecrease;
		DecreaseSpeedParticlesLifeTime = decreaseSpeedParticlesLifeTime;
		FadeOutAfterPercentage = fadeOutAfterPercentage;
		ObjectsToColorize = objectsToColorize ?? new string[0];
	}

	public void Preload()
	{
		if (lastPreload != Time.frameCount)
		{
			lastPreload = Time.frameCount;
			if (prefabPath.Length > 0 && PrefabObject == null)
			{
				prefabObject = Resources.Load(prefabPath);
			}
		}
	}

	public GameObject Show(Vector3 position, float angle, bool isMirrored = false, float scale = 1f, int sortingLayerId = -1, Color multiplyColor = default(Color))
	{
		Quaternion rotation = Quaternion.Euler(0f, 0f, angle);
		GameObject gameObject = (GameObject)Object.Instantiate(PrefabObject, position, rotation);
		for (int i = 0; i < ObjectsToColorize.Length; i++)
		{
			Transform transform = Misc.FindChildRecursively(gameObject.transform, ObjectsToColorize[i]);
			if (transform != null)
			{
				SpriteRenderer component = transform.GetComponent<SpriteRenderer>();
				if (component != null)
				{
					component.color = multiplyColor;
				}
			}
		}
		Object.Destroy(gameObject, LifeTime);
		Vector3 localScale = gameObject.transform.localScale;
		if (isMirrored)
		{
			localScale.x *= -1f;
		}
		localScale *= scale;
		gameObject.transform.localScale = localScale;
		if (sortingLayerId >= 0)
		{
			int layerId = Data.ToSortingLayerID(sortingLayerId);
			Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer in componentsInChildren)
			{
				renderer.sortingLayerID = layerId;
			}
		}
		if (SoundType != null)
		{
			SoundType.PlayStationary3DSoundClip(position);
		}
		ParticleBehaviour component2 = gameObject.GetComponent<ParticleBehaviour>();
		if ((bool)component2)
		{
			if (EmittingTime > 0f)
			{
				component2.StopEmittingAfter(EmittingTime);
			}
			if (StartTimeParticlesDecrease > 0f)
			{
				component2.DecreaseParticleLifeTime(StartTimeParticlesDecrease, DecreaseSpeedParticlesLifeTime);
			}
		}
		return gameObject;
	}
}
