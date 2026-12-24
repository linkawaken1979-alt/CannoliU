using UnityEngine;

public class InventoryAmmo
{
	private bool hasInfiniteAmmo;

	private bool infiniteAmmoEnabled;

	public AmmoType AmmoType { get; private set; }

	public bool HasInfiniteAmmo
	{
		get
		{
			return hasInfiniteAmmo || infiniteAmmoEnabled;
		}
	}

	public int FiniteAmmo { get; private set; }

	public int MaxFiniteAmmo { get; private set; }

	public InventoryAmmo(AmmoType ammoType, bool hasInfiniteAmmo, int finiteAmmo, int maxFiniteAmmo)
	{
		AmmoType = ammoType;
		this.hasInfiniteAmmo = hasInfiniteAmmo;
		FiniteAmmo = finiteAmmo;
		MaxFiniteAmmo = maxFiniteAmmo;
	}

	public int AddAmmo(int amount)
	{
		int num = Mathf.Max(0, Mathf.Min(MaxFiniteAmmo - FiniteAmmo, amount));
		FiniteAmmo += num;
		return num;
	}

	public void SetAmmo(int amount)
	{
		FiniteAmmo = amount;
	}

	public int RemoveAmmo(float percent)
	{
		int num = Mathf.FloorToInt((float)FiniteAmmo * percent + 0.1f);
		FiniteAmmo -= num;
		return num;
	}

	public void OnWeaponUsed()
	{
		if (!HasInfiniteAmmo && FiniteAmmo > 0)
		{
			FiniteAmmo--;
		}
	}

	public void EnableInfiniteAmmo(bool enabled)
	{
		infiniteAmmoEnabled = enabled;
	}

	public void AddInfiniteAmmo()
	{
		hasInfiniteAmmo = true;
	}
}
