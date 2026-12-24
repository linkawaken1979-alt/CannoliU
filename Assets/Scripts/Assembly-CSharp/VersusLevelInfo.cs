using System;
using System.Collections.Generic;
using UnityEngine;

public class VersusLevelInfo : MonoBehaviour
{
	private bool inited;

	private Pickup[] pickups;

	private List<Pickup> pickupList;

	private bool synced;

	private static VersusLevelInfo instance;

	public static VersusLevelInfo Instance
	{
		get
		{
			if (instance == null)
			{
				instance = UnityEngine.Object.FindObjectOfType<VersusLevelInfo>();
				if (instance == null)
				{
					GameObject gameObject = new GameObject("VersusInfo");
					instance = gameObject.AddComponent<VersusLevelInfo>();
				}
			}
			return instance;
		}
	}

	private void Init()
	{
		if (!inited)
		{
			instance = this;
			inited = true;
			pickups = UnityEngine.Object.FindObjectsOfType<Pickup>();
			Array.Sort(pickups, PickupComparer);
			pickupList = new List<Pickup>();
			for (int i = 0; i < pickups.Length; i++)
			{
				pickupList.Add(pickups[i]);
			}
			synced = true;
			PickupRespawner[] array = UnityEngine.Object.FindObjectsOfType<PickupRespawner>();
			foreach (PickupRespawner pickupRespawner in array)
			{
				pickupRespawner.EventNewPickup += instance.OnNewPickupSpawned;
				pickupRespawner.EventRemovedPickup += instance.OnPickupRemoved;
			}
		}
	}

	private int PickupComparer(Pickup p1, Pickup p2)
	{
		return p1.ClosestPath().Id.CompareTo(p2.ClosestPath().Id);
	}

	public Pickup[] GetPickups()
	{
		Init();
		if (!synced)
		{
			pickups = pickupList.ToArray();
			synced = true;
		}
		return pickups;
	}

	public void OnNewPickupSpawned(Pickup pickup)
	{
		pickupList.Add(pickup);
		synced = false;
	}

	public void OnPickupRemoved(Pickup pickup)
	{
		pickupList.Remove(pickup);
		synced = false;
	}
}
