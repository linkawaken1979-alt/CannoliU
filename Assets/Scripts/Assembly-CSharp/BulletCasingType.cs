using UnityEngine;

public class BulletCasingType
{
	private string prefabPath;

	private Object prefab;

	public Object Prefab
	{
		get
		{
			if (prefab == null)
			{
				prefab = Resources.Load(prefabPath);
			}
			return prefab;
		}
	}

	public float MinLaunchVelocity { get; private set; }

	public float MaxLaunchVelocity { get; private set; }

	public float LaunchVelocity
	{
		get
		{
			return Random.Range(MinLaunchVelocity, MaxLaunchVelocity);
		}
	}

	public float MinLaunchAngularVelocity { get; private set; }

	public float MaxLaunchAngularVelocity { get; private set; }

	public float LaunchAngularVelocity
	{
		get
		{
			return Random.Range(MinLaunchAngularVelocity, MaxLaunchAngularVelocity);
		}
	}

	public bool SpawnByAnimationEvent { get; private set; }

	public BulletCasingType(string prefabPath, float minLaunchVelocity, float maxLaunchVelocity, float minLaunchAngularVelocity, float maxLaunchAngularVelocity, bool spawnByAnimationEvent)
	{
		this.prefabPath = prefabPath;
		MinLaunchVelocity = minLaunchVelocity;
		MaxLaunchVelocity = maxLaunchVelocity;
		MinLaunchAngularVelocity = minLaunchAngularVelocity;
		MaxLaunchAngularVelocity = maxLaunchAngularVelocity;
		SpawnByAnimationEvent = spawnByAnimationEvent;
	}

	public void Preload()
	{
		prefab = Resources.Load(prefabPath);
	}
}
