using UnityEngine;

public class Slomo : MonoBehaviour
{
	public float slomoSpeed = 0.3f;

	public KeyCode key = KeyCode.S;

	public void Update()
	{
		if (Input.GetKeyDown(key))
		{
			Time.timeScale = ((Time.timeScale == slomoSpeed) ? 1f : slomoSpeed);
		}
	}
}
