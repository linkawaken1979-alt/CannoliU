using UnityEngine;

public class UnitSwapSpritesType
{
	public string RootGameObjectName { get; private set; }

	private string PrefabBasePath { get; set; }

	private int FirstIndex { get; set; }

	private int LastIndex { get; set; }

	public string RandomPrefabPath
	{
		get
		{
			return PrefabBasePath + Random.Range(FirstIndex, LastIndex + 1);
		}
	}

	public UnitSwapSpritesType(string rootGameObjectName, string prefabBasePath, int firstIndex = 1, int lastIndex = 1)
	{
		RootGameObjectName = rootGameObjectName;
		PrefabBasePath = prefabBasePath;
		FirstIndex = firstIndex;
		LastIndex = lastIndex;
	}

	public SpritesToSwap GetSpritesToSwap()
	{
		return Resources.Load<GameObject>(RandomPrefabPath).GetComponent<SpritesToSwap>();
	}
}
