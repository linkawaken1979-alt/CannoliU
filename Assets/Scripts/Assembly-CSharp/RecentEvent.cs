using UnityEngine;

public class RecentEvent<T>
{
	private float timeOfEvent;

	public T Data { get; private set; }

	public float TimeAgo
	{
		get
		{
			return Time.timeSinceLevelLoad - timeOfEvent;
		}
	}

	public RecentEvent(T data)
	{
		Data = data;
		timeOfEvent = Time.timeSinceLevelLoad;
	}

	public void NewEvent()
	{
		timeOfEvent = Time.timeSinceLevelLoad;
	}
}
