using UnityEngine;

public class FlyingUIElement : IFlyingUIElement
{
	private IFlyingUIElementType flyingUIElementType;

	private Transform flyingTransform;

	private float startRotation;

	private float finalRotation;

	private Vector3 startScale;

	private Vector3 finalScale;

	private Vector3 startPosition;

	private Vector3 mainCameraOffset;

	public FlyingUIElement(GameObject sourceObject, IFlyingUIElementType flyingUIElementType, Vector3 mainCameraOffset)
	{
		this.flyingUIElementType = flyingUIElementType;
		this.mainCameraOffset = mainCameraOffset;
		if (!flyingUIElementType.UsesOriginalObject)
		{
			return;
		}
		GameObject gameObject = (GameObject)Object.Instantiate(sourceObject, sourceObject.transform.position, sourceObject.transform.rotation);
		flyingTransform = gameObject.transform;
		Transform[] componentsInChildren = flyingTransform.GetComponentsInChildren<Transform>();
		foreach (Transform transform in componentsInChildren)
		{
			GameObject gameObject2 = transform.gameObject;
			if (gameObject2.name == "Glitter")
			{
				Object.Destroy(transform.gameObject);
				continue;
			}
			Object.Destroy(transform.GetComponent<WeaponPickup>());
			Object.Destroy(transform.GetComponent<Rigidbody2D>());
			Object.Destroy(transform.GetComponent<Collider2D>());
			Renderer renderer = transform.GetComponent<Renderer>();
			if (renderer != null)
			{
				renderer.sortingLayerID = Data.ToSortingLayerID(1);
			}
		}
	}

	public void StartFlying(Vector3 startPosition)
	{
		if (!flyingUIElementType.UsesOriginalObject)
		{
			flyingTransform = ((GameObject)Object.Instantiate(Resources.Load<GameObject>(flyingUIElementType.PrefabPath), startPosition, Quaternion.Euler(new Vector3(0f, 0f, flyingUIElementType.RandomStartRotation)))).transform;
		}
		this.startPosition = flyingTransform.position;
		startRotation = flyingTransform.eulerAngles.z;
		finalRotation = flyingUIElementType.RandomEndRotation(startRotation);
		startScale = flyingTransform.localScale;
		finalScale = flyingUIElementType.EndScale(startScale);
	}

	public void UpdateFlying(float percent)
	{
		if (flyingTransform != null)
		{
			flyingTransform.position = Vector3.Slerp(startPosition, Camera.main.transform.position + mainCameraOffset, percent);
			flyingTransform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, Mathf.Lerp(startRotation, finalRotation, percent)));
			flyingTransform.localScale = Vector3.Lerp(startScale, finalScale, percent);
		}
	}

	public void StopFlying()
	{
		if (flyingTransform != null)
		{
			Object.Destroy(flyingTransform.gameObject);
			flyingTransform = null;
		}
	}
}
