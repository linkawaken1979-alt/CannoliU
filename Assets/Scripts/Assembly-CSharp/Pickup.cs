using UnityEngine;

public abstract class Pickup : MonoBehaviour, ITrigger
{
	private SpriteRenderer[] spriteRenderers;

	public GameObject mainObject;

	public bool disableInsteadWhenPickedUp;

	private Color color;

	public LevelAction onPickup;

	private LevelPath closestPath;

	public float TimeOfLastPickup { get; private set; }

	protected abstract bool OnPickup(Unit unit);

	private void Awake()
	{
		spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
	}

	public GameObject GetRootObject()
	{
		if (mainObject != null)
		{
			return mainObject;
		}
		return base.gameObject;
	}

	public virtual void Start()
	{
		color = new Color(1f, 1f, 1f);
		ParticleSystem componentInChildren = GetComponentInChildren<ParticleSystem>();
		if (componentInChildren != null)
		{
			componentInChildren.Simulate(Random.value);
			componentInChildren.Play();
		}
	}

	public LevelPath ClosestPath()
	{
		if (closestPath == null)
		{
			closestPath = PathManager.GetClosestPath(base.transform.position);
			if (closestPath != null && closestPath.Inverse != null && closestPath.Inverse.Id < closestPath.Id)
			{
				closestPath = closestPath.Inverse;
			}
		}
		return closestPath;
	}

	private void OnTriggerEnter2D(Collider2D collider)
	{
		OnCollision(collider);
	}

	private void OnCollision(Collider2D collider)
	{
		GameObject gameObject = collider.gameObject;
		Unit component = gameObject.GetComponent<Unit>();
		if (component != null && component.CanActivatePickups() && !OnPickup(component))
		{
			TimeOfLastPickup = Time.timeSinceLevelLoad;
			if (onPickup != null)
			{
				onPickup.DoAction(this);
			}
			if (disableInsteadWhenPickedUp)
			{
				DisableInstantly();
			}
			else
			{
				RemoveInstantly();
			}
		}
	}

	protected void DisableInstantly()
	{
		GetRootObject().SetActive(false);
	}

	protected void RemoveInstantly()
	{
		Object.Destroy(GetRootObject());
	}

	public virtual void Preload()
	{
	}

	protected void Reset()
	{
		for (int i = 0; i < spriteRenderers.Length; i++)
		{
			SpriteRenderer spriteRenderer = spriteRenderers[i];
			spriteRenderer.material.color = Color.white;
		}
	}

	private void Update()
	{
		float num = Time.timeSinceLevelLoad * 5f;
		float b = 0.5f + 0.5f * ((!(num % 4f < 2f)) ? Mathf.Abs(1f - num % 2f) : 1f);
		color.g = (color.b = b);
		for (int i = 0; i < spriteRenderers.Length; i++)
		{
			SpriteRenderer spriteRenderer = spriteRenderers[i];
			if (spriteRenderer.isVisible)
			{
				spriteRenderer.material.color = color;
			}
		}
	}

	protected void CreatePickupGlowEffect()
	{
		Object.Destroy(Object.Instantiate(Resources.Load("Prefabs/Particles/PickupGlowEffect"), base.transform.position, Quaternion.identity), 1f);
	}
}
