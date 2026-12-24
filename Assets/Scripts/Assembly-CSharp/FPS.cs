using UnityEngine;

public class FPS
{
	private const int NUM_STORED_FRAME_RATE_VALUES = 100;

	private float[] lastFrameTimes = new float[100];

	private int nextStoredFrameRateValueIndex;

	public int Framerate { get; private set; }

	public void Update()
	{
		CalculateFrameRate();
	}

	private void CalculateFrameRate()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		lastFrameTimes[nextStoredFrameRateValueIndex] = realtimeSinceStartup;
		nextStoredFrameRateValueIndex = (nextStoredFrameRateValueIndex + 1) % 100;
		Framerate = 0;
		for (int i = 0; i < 100; i++)
		{
			if (lastFrameTimes[i] > realtimeSinceStartup - 1f)
			{
				Framerate++;
			}
		}
	}
}
