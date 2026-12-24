using UnityEngine;

public class FollowCamera : MonoBehaviour
{
	public bool startAtCameraPosition;

	private Transform cam;

	private Vector3 previousCamPos = default(Vector3);

	private void Start()
	{
		cam = Camera.main.transform;
		previousCamPos = cam.position;
		if (startAtCameraPosition)
		{
			base.transform.position = cam.position;
		}
	}

	private void LateUpdate()
	{
		if (!(previousCamPos == default(Vector3)))
		{
			base.transform.position = cam.position;
			previousCamPos = cam.position;
		}
	}
}
