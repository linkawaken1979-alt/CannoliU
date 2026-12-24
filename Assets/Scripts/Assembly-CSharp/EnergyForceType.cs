using UnityEngine;

public class EnergyForceType
{
	private string prefabPath;

	private Object prefabObject;

	public Object PrefabObject
	{
		get
		{
			if (prefabObject == null)
			{
				Preload();
			}
			return prefabObject;
		}
	}

	public EnergyForceType(string prefabPath)
	{
		this.prefabPath = prefabPath;
	}

	public void Preload()
	{
		prefabObject = Resources.Load(prefabPath);
	}
}
