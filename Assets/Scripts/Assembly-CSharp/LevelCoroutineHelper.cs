using System.Collections;
using UnityEngine;

public class LevelCoroutineHelper : MonoBehaviour
{
	private static LevelCoroutineHelper instance;

	private static LevelCoroutineHelper Instance
	{
		get
		{
			if (instance == null)
			{
				instance = ((GameObject)Object.Instantiate(Resources.Load("Prefabs/Misc/LevelCoroutineHelper"))).GetComponent<LevelCoroutineHelper>();
			}
			return instance;
		}
	}

	public static Coroutine BeginCoroutine(IEnumerator routine)
	{
		return Instance.StartCoroutine(routine);
	}
}
