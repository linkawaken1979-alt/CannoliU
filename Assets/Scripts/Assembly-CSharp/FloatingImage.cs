using UnityEngine;

public class FloatingImage : MonoBehaviour
{
	private SpriteRenderer spriteRenderer;

	private Transform parentTransform;

	private Vector3 lastParentPosition;

	private float startTime;

	private float APPEAR_TIME = 0.2f;

	private float SHOW_TIME = 1f;

	private float DISAPPEAR_TIME = 0.8f;

	public void Init(Transform parentTransform, Sprite sprite)
	{
		startTime = Time.timeSinceLevelLoad;
		this.parentTransform = parentTransform;
		lastParentPosition = parentTransform.position;
		base.transform.position = lastParentPosition;
		spriteRenderer = GetComponent<SpriteRenderer>();
		spriteRenderer.color = new Color(1f, 1f, 1f, 0f);
		if (sprite != null)
		{
			spriteRenderer.sprite = sprite;
		}
	}

	private void LateUpdate()
	{
		if (!(spriteRenderer != null) || Time.deltaTime == 0f)
		{
			return;
		}
		Vector3 translation = new Vector3(0f, 0.8f * Time.deltaTime, 0f);
		if (parentTransform != null)
		{
			Vector3 position = parentTransform.position;
			translation.x += position.x - lastParentPosition.x;
			translation.y += position.y - lastParentPosition.y;
			lastParentPosition = position;
		}
		base.transform.Translate(translation);
		float num = Time.timeSinceLevelLoad - startTime;
		if (num <= APPEAR_TIME)
		{
			spriteRenderer.color = new Color(1f, 1f, 1f, num / APPEAR_TIME);
			return;
		}
		num -= APPEAR_TIME;
		if (num <= SHOW_TIME)
		{
			spriteRenderer.color = new Color(1f, 1f, 1f, 1f);
			return;
		}
		num -= SHOW_TIME;
		if (num <= DISAPPEAR_TIME)
		{
			spriteRenderer.color = new Color(1f, 1f, 1f, 1f - num / DISAPPEAR_TIME);
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}

	private static GameObject plusPrefab;

	private static GameObject minusPrefab;

	public static FloatingImage CreateNewPlus()
	{
		if (plusPrefab == null)
		{
			plusPrefab = (GameObject)Resources.Load("Prefabs/UI/FloatingImagePlus");
		}
		GameObject gameObject = (GameObject)Object.Instantiate(plusPrefab);
		return gameObject.GetComponent<FloatingImage>();
	}

	public static FloatingImage CreateNewMinus()
	{
		if (minusPrefab == null)
		{
			minusPrefab = (GameObject)Resources.Load("Prefabs/UI/FloatingImageMinus");
		}
		GameObject gameObject = (GameObject)Object.Instantiate(minusPrefab);
		return gameObject.GetComponent<FloatingImage>();
	}
}
