#if UNITY_WIIU
using System.Diagnostics;
using UnityEngine;

// Rough CPU time of the game scripts in one frame (Update and LateUpdate).
public static class WiiUFrameTimer
{
	private static readonly Stopwatch stopwatch = new Stopwatch();

	private static long startTicks;

	private static bool hasStart;

	public static float LastMs { get; private set; }

	public static void Begin()
	{
		if (!stopwatch.IsRunning)
		{
			stopwatch.Start();
		}
		startTicks = stopwatch.ElapsedTicks;
		hasStart = true;
	}

	public static void End()
	{
		if (!hasStart)
		{
			return;
		}
		hasStart = false;
		long elapsedTicks = stopwatch.ElapsedTicks;
		if (elapsedTicks > startTicks)
		{
			LastMs = (float)((elapsedTicks - startTicks) * 1000.0 / Stopwatch.Frequency);
		}
	}
}
#endif
