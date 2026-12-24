using UnityEngine;

public class WeaponPickupType
{
	private string LayingPrefabPath { get; set; }

	private string StandingPrefabPath { get; set; }

	public WeaponPickupType(string layingPrefabPath, string standingPrefabPath)
	{
		LayingPrefabPath = layingPrefabPath;
		StandingPrefabPath = standingPrefabPath;
	}

	public GameObject SpawnNewPickup(Vector3 position, float extraZRotation, bool isStanding, bool mirrored)
	{
		string path = ((!isStanding) ? LayingPrefabPath : StandingPrefabPath);
		GameObject gameObject = (GameObject)Object.Instantiate(Resources.Load<GameObject>(path));
		Transform transform = gameObject.transform;
		transform.position = position;
		if (mirrored)
		{
			Vector3 localScale = transform.localScale;
			localScale.x *= -1f;
			transform.localScale = localScale;
			Vector3 eulerAngles = transform.eulerAngles;
			eulerAngles.z = 0f - eulerAngles.z + extraZRotation;
			transform.eulerAngles = eulerAngles;
		}
		else if (extraZRotation != 0f)
		{
			Vector3 eulerAngles2 = transform.eulerAngles;
			eulerAngles2.z += extraZRotation;
			transform.eulerAngles = eulerAngles2;
		}
		Collider2D component = gameObject.GetComponent<Collider2D>();
		if (component != null)
		{
			component.enabled = true;
		}
		return gameObject;
	}
}
