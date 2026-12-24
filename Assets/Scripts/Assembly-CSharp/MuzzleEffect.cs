using UnityEngine;

public class MuzzleEffect
{
	private string basePrefabPath;

	private Object[] prefabs;

	public Object Prefab
	{
		get
		{
			if (prefabs == null)
			{
				Preload();
			}
			return prefabs[Random.Range(0, Variations)];
		}
	}

	public float LifeTime { get; private set; }

	public int Variations { get; private set; }

	public bool StayUntilTheEnd { get; private set; }

	public bool AttachedToWeaponGO { get; private set; }

	public bool FlipLikeTheWeapon { get; private set; }

	public MuzzleEffect(string prefabPath, float lifeTime, int variations, bool stayUntilTheEnd = false, bool attachedToWeaponGO = false, bool flipLikeTheWeapon = true)
	{
		basePrefabPath = prefabPath;
		LifeTime = lifeTime;
		Variations = variations;
		StayUntilTheEnd = stayUntilTheEnd;
		AttachedToWeaponGO = attachedToWeaponGO;
		FlipLikeTheWeapon = flipLikeTheWeapon;
	}

	public void Preload()
	{
		if (prefabs == null)
		{
			prefabs = new Object[Variations];
			for (int i = 0; i < Variations; i++)
			{
				prefabs[i] = Resources.Load(basePrefabPath + i);
			}
		}
	}
}
