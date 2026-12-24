#if UNITY_WIIU
using UnityEngine;

[DefaultExecutionOrder(-32000)]
public class WiiUFrameTimerBegin : MonoBehaviour
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Boot()
	{
		GameObject gameObject = new GameObject("WiiUFrameTimer");
		Object.DontDestroyOnLoad(gameObject);
		gameObject.AddComponent<WiiUFrameTimerBegin>();
		gameObject.AddComponent<WiiUFrameTimerEnd>();
	}

	private void Update()
	{
		WiiUFrameTimer.Begin();
	}
}
#endif
