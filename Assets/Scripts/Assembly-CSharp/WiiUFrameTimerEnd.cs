#if UNITY_WIIU
using UnityEngine;

[DefaultExecutionOrder(32000)]
public class WiiUFrameTimerEnd : MonoBehaviour
{
	private void LateUpdate()
	{
		WiiUFrameTimer.End();
	}
}
#endif
