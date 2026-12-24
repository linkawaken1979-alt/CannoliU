using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupRespawner : LevelAction
{
	public delegate void PickupEvent(Pickup pickup);

	private WeaponFamilyType weaponFamilyType;

	private List<WeaponPickup> randomWeaponPickups = new List<WeaponPickup>();

	public event PickupEvent EventNewPickup;

	public event PickupEvent EventRemovedPickup;

	public void Init(WeaponFamilyType weaponFamilyType)
	{
		this.weaponFamilyType = weaponFamilyType;
		Pickup[] array = UnityEngine.Object.FindObjectsOfType<Pickup>();
		foreach (Pickup pickup in array)
		{
			pickup.disableInsteadWhenPickedUp = true;
			pickup.onPickup = this;
		}
		WeaponSpawn[] array2 = UnityEngine.Object.FindObjectsOfType<WeaponSpawn>();
		if (weaponFamilyType.RandomWeaponFromPool)
		{
			Misc.ShuffleArray(array2);
		}
		foreach (WeaponSpawn weaponSpawn in array2)
		{
			if (weaponFamilyType.RandomWeaponFromPool)
			{
				SpawnNewRandomWeaponPickup(weaponSpawn);
				continue;
			}
			GameObject gameObject = weaponSpawn.Spawn(weaponFamilyType.GetWeaponType(weaponSpawn.ID).WeaponPickupType);
			Pickup component = gameObject.GetComponent<Pickup>();
			component.disableInsteadWhenPickedUp = true;
			component.onPickup = this;
		}
	}

	public void Preload()
	{
		WeaponType[] weaponTypes = weaponFamilyType.WeaponTypes;
		for (int i = 0; i < weaponTypes.Length; i++)
		{
			weaponTypes[i].Preload();
		}
	}

	public override void DoAction(ITrigger trigger)
	{
		Pickup pickup = trigger as Pickup;
		if (!(pickup != null))
		{
			return;
		}
		if (pickup is WeaponPickup)
		{
			WeaponPickup weaponPickup = (WeaponPickup)pickup;
			if (weaponFamilyType.RandomWeaponFromPool && Array.Find(weaponFamilyType.WeaponTypes, (WeaponType wt) => wt.ID == weaponPickup.weaponTypeId) != null)
			{
				StartCoroutine(ReactivateNewWeaponPickup(weaponPickup));
				randomWeaponPickups.Remove(weaponPickup);
			}
			else
			{
				StartCoroutine(ReactivateSamePickup(pickup));
			}
		}
		else
		{
			StartCoroutine(ReactivateSamePickup(pickup));
		}
	}

	private float GetSpawnScore(WeaponType weaponType)
	{
		float num = 0f;
		for (int i = 0; i < randomWeaponPickups.Count; i++)
		{
			WeaponPickup weaponPickup = randomWeaponPickups[i];
			if (weaponPickup.weaponTypeId == weaponType.ID)
			{
				num--;
			}
		}
		return num;
	}

	private void SpawnNewRandomWeaponPickup(WeaponSpawn weaponSpawn)
	{
		GameObject gameObject = weaponSpawn.Spawn(weaponFamilyType.GetRandomWeapon(GetSpawnScore).WeaponPickupType);
		WeaponPickup component = gameObject.GetComponent<WeaponPickup>();
		randomWeaponPickups.Add(component);
		component.WeaponSpawn = weaponSpawn;
		component.onPickup = this;
		if (EventNewPickup != null)
		{
			EventNewPickup(component);
		}
	}

	private float GetRespawnTime(Pickup pickup)
	{
		if (pickup is HealthPickup)
		{
			return 20f;
		}
		return 7f;
	}

	private IEnumerator ReactivateSamePickup(Pickup pickup)
	{
		yield return new WaitForSeconds(GetRespawnTime(pickup));
		if (pickup != null)
		{
			pickup.gameObject.SetActive(true);
		}
	}

	private IEnumerator ReactivateNewWeaponPickup(WeaponPickup weaponPickup)
	{
		WeaponSpawn weaponSpawn = weaponPickup.WeaponSpawn;
		if (EventRemovedPickup != null)
		{
			EventRemovedPickup(weaponPickup);
		}
		yield return new WaitForSeconds(GetRespawnTime(weaponPickup));
		SpawnNewRandomWeaponPickup(weaponSpawn);
	}
}
