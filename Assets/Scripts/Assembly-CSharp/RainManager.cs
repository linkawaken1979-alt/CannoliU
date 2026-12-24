using UnityEngine;

public class RainManager : MonoBehaviour
{
	public Rect box;

	public GameObject rainParticle;

	private Vector2 rainSize = new Vector2(20f, 13f);

	private void Awake()
	{
	}

	private void Update()
	{
		Vector3 position = Camera.main.transform.position + new Vector3(0f, rainSize.y / 2f, 0f);
		position.x = Mathf.Clamp(position.x, box.x + rainSize.x / 2f, box.x + box.width - rainSize.x / 2f);
		position.y = Mathf.Clamp(position.y, box.y + rainSize.y, box.y + box.height);
		rainParticle.transform.position = position;
	}
}
