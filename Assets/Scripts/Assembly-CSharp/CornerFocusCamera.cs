using System.Collections.Generic;
using UnityEngine;

public class CornerFocusCamera : MonoBehaviour
{
	private const float BORDER_SIZE = 10f;

	private List<GameObject> borders;

	private void Start()
	{
		borders = new List<GameObject>();
		float num = base.GetComponent<Camera>().orthographicSize * (float)Screen.width / (float)Screen.height;
		float orthographicSize = base.GetComponent<Camera>().orthographicSize;
		borders.Add(CreateSprite(new Vector3(0f - num, 0f, 1f), new Vector3(20f, 900f, 1f)));
		borders.Add(CreateSprite(new Vector3(num, 0f, 1f), new Vector3(20f, 900f, 1f)));
		borders.Add(CreateSprite(new Vector3(0f, orthographicSize, 1f), new Vector3(1500f, 20f, 1f)));
		borders.Add(CreateSprite(new Vector3(0f, 0f - orthographicSize, 1f), new Vector3(1500f, 20f, 1f)));
	}

	private GameObject CreateSprite(Vector3 position, Vector3 scale)
	{
		GameObject gameObject = new GameObject("sprite", typeof(SpriteRenderer));
		gameObject.transform.parent = base.transform;
		gameObject.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("Textures/UI/emptyPixel");
		gameObject.GetComponent<SpriteRenderer>().color = Color.white;
		gameObject.GetComponent<SpriteRenderer>().sortingLayerID = Data.ToSortingLayerID(1);
		gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1000;
		gameObject.transform.localPosition = position;
		gameObject.transform.localScale = scale;
		return gameObject;
	}

	public void OnDrawGizmosSelected()
	{
		Vector3 center = base.GetComponent<Camera>().ScreenToWorldPoint(new Vector3(100f, 100f, base.GetComponent<Camera>().nearClipPlane));
		Gizmos.color = Color.yellow;
		Gizmos.DrawSphere(center, 0.1f);
	}
}
