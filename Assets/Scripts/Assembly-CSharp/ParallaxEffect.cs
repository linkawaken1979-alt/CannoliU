using System;
using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
	public float speed = -0.2f;

	public float verticalSpeeed;

	private Transform cam;

	private Vector3 previousCamPos;

	private float globalScaleX;

	private float globalScaleY;

	private bool initialised;

	private void LateUpdate()
	{
		if (!initialised)
		{
			Initialise();
			return;
		}
		Vector3 position = cam.position;
		Vector3 translation = new Vector3((position.x - previousCamPos.x) * speed, (position.y - previousCamPos.y) * verticalSpeeed, 0f);
		if (translation.x != 0f || translation.y != 0f)
		{
			base.transform.Translate(translation);
		}
		previousCamPos = position;
	}

	private void PlaceElements(Transform transform, float scaleX, float scaleY)
	{
		SpriteRenderer component = transform.gameObject.GetComponent<SpriteRenderer>();
		if (component != null || string.Equals(transform.name, "pivot", StringComparison.InvariantCultureIgnoreCase))
		{
			Vector3 position = transform.position;
			position.x += (cam.position.x - position.x) * speed;
			position.y += (cam.position.y - position.y) * verticalSpeeed;
			transform.position = position;
			return;
		}
		scaleX *= transform.localScale.x;
		scaleY *= transform.localScale.y;
		foreach (Transform item in transform)
		{
			PlaceElements(item, scaleX, scaleY);
		}
	}

	private void Initialise()
	{
		initialised = true;
		cam = Camera.main.transform;
		Transform parent = base.transform.parent;
		globalScaleX = 1f;
		globalScaleY = 1f;
		while (parent != null)
		{
			globalScaleX *= parent.localScale.x;
			globalScaleY *= parent.localScale.y;
			parent = parent.parent;
		}
		PlaceElements(base.transform, globalScaleX, globalScaleY);
		previousCamPos = cam.position;
	}
}
