using UnityEngine;

public class WeaponSpawn : MonoBehaviour
{
	public int ID;

	public bool useForegroundLayer;

	public bool standingUp;

	public bool mirrored;

	public GameObject Spawn(WeaponPickupType weaponPickupType)
	{
		float z = base.transform.eulerAngles.z;
		return weaponPickupType.SpawnNewPickup(base.transform.position, z, standingUp, mirrored);
	}
}
