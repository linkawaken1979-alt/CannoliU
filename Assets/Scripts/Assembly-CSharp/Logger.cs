using System.Collections.Generic;
using UnityEngine;

public class Logger : MonoBehaviour
{
	private const int AMOUNT_LINES = 35;

	private static Queue<string> queue = new Queue<string>(35);

	private void OnEnable()
	{
		Object.DontDestroyOnLoad(base.gameObject);
		Application.RegisterLogCallback(HandleLog);
	}

	private void OnDisable()
	{
		Application.RegisterLogCallback(null);
	}

	private void OnGUI()
	{
		GUILayout.BeginArea(new Rect((float)Screen.width / 2f, 0f, (float)Screen.width / 2f, Screen.height));
		foreach (string item in queue)
		{
			GUILayout.Box(item);
		}
		GUILayout.EndArea();
	}

	private void HandleLog(string message, string stackTrace, LogType type)
	{
		queue.Enqueue(Time.realtimeSinceStartup + " " + Time.frameCount + " - " + message);
		if (queue.Count > 35)
		{
			queue.Dequeue();
		}
	}
}
