using UnityEngine;

public class InventoryWeapon
{
	private int finiteAmmoInsideWeapon;

	private float lastTimeUsed = -999f;

	public WeaponType WeaponType { get; private set; }

	public InventoryAmmo InventoryAmmo { get; private set; }

	public AmmoType AmmoType
	{
		get
		{
			return InventoryAmmo.AmmoType;
		}
	}

	public WeaponCategory WeaponCategory
	{
		get
		{
			return WeaponType.WeaponCategory;
		}
	}

	public bool IsUnlocked { get; private set; }

	public bool AffectedByCheats { get; private set; }

	public bool HasInfiniteAmmo
	{
		get
		{
			return InventoryAmmo.HasInfiniteAmmo || (AffectedByCheats && Cheats.InfiniteAmmo);
		}
	}

	public bool AmmoIsAlwaysInsideWeapon
	{
		get
		{
			return WeaponType.HasInfiniteClipAmmo || (AffectedByCheats && Cheats.NoReload);
		}
	}

	public bool HasInfiniteAmmoInsideWeapon
	{
		get
		{
			return HasInfiniteAmmo && AmmoIsAlwaysInsideWeapon;
		}
	}

	public bool HasInfiniteAmmoOutsideWeapon
	{
		get
		{
			return HasInfiniteAmmo && !AmmoIsAlwaysInsideWeapon;
		}
	}

	public int FiniteAmmoInsideWeapon
	{
		get
		{
			UpdateAmmoInsideWeapon();
			return finiteAmmoInsideWeapon;
		}
		private set
		{
			finiteAmmoInsideWeapon = value;
			UpdateAmmoInsideWeapon();
		}
	}

	public int FiniteAmmoOutsideWeapon
	{
		get
		{
			UpdateAmmoInsideWeapon();
			return InventoryAmmo.FiniteAmmo - finiteAmmoInsideWeapon;
		}
	}

	public int TotalFiniteAmmo
	{
		get
		{
			return InventoryAmmo.FiniteAmmo;
		}
	}

	public bool HasAmmoSomewhere
	{
		get
		{
			return HasInfiniteAmmo || TotalFiniteAmmo > 0;
		}
	}

	public bool HasRemainingAmmoOutsideClip
	{
		get
		{
			return !AmmoIsAlwaysInsideWeapon && (HasInfiniteAmmo || FiniteAmmoOutsideWeapon > 0);
		}
	}

	public bool HasAmmoInsideWeapon
	{
		get
		{
			return HasInfiniteAmmoInsideWeapon || FiniteAmmoInsideWeapon > 0;
		}
	}

	public float AvailableAmmoPercent
	{
		get
		{
			if (HasInfiniteAmmo)
			{
				return 1f;
			}
			return (float)TotalFiniteAmmo / (float)AmmoType.DefaultMaxAmmo;
		}
	}

	public float AvailableAmmoInsideWeaponPercent
	{
		get
		{
			if (HasInfiniteAmmoInsideWeapon)
			{
				return 1f;
			}
			if (AmmoIsAlwaysInsideWeapon)
			{
				if (HasInfiniteAmmo)
				{
					return 1f;
				}
				return (float)InventoryAmmo.FiniteAmmo / Mathf.Max(1f, InventoryAmmo.MaxFiniteAmmo);
			}
			return (float)FiniteAmmoInsideWeapon / (float)WeaponType.MaxClipAmmo;
		}
	}

	public bool CanReloadNow
	{
		get
		{
			return HasRemainingAmmoOutsideClip && FiniteAmmoInsideWeapon < WeaponType.MaxClipAmmo;
		}
	}

	public bool MustReloadNow
	{
		get
		{
			return !HasAmmoInsideWeapon;
		}
	}

	public bool CanAttackNow
	{
		get
		{
			return HasInfiniteAmmoInsideWeapon || FiniteAmmoInsideWeapon > 0;
		}
	}

	public bool CanStopAttackingInstantly
	{
		get
		{
			return WeaponType.CanStopAttackingInstantly;
		}
	}

	public bool HasDamagePoints
	{
		get
		{
			return WeaponType.HasDamagePoints;
		}
	}

	public string AnimationParameterName
	{
		get
		{
			return WeaponType.AnimationParameterName;
		}
	}

	public int AnimationParameterHash
	{
		get
		{
			return WeaponType.AnimationParameterHash;
		}
	}

	public string AnimationTakeStateName
	{
		get
		{
			return WeaponType.AnimationTakeStateName;
		}
	}

	public float LastTimeUsed
	{
		get
		{
			return lastTimeUsed;
		}
		set
		{
			lastTimeUsed = value;
		}
	}

	public InventoryWeapon(WeaponType weaponType, InventoryAmmo inventoryAmmo, bool affectedByCheats)
	{
		WeaponType = weaponType;
		InventoryAmmo = inventoryAmmo;
		AffectedByCheats = affectedByCheats;
		if (!HasInfiniteAmmo && AmmoIsAlwaysInsideWeapon)
		{
			FiniteAmmoInsideWeapon = inventoryAmmo.FiniteAmmo;
		}
		Reload();
	}

	private void UpdateAmmoInsideWeapon()
	{
		if (AmmoIsAlwaysInsideWeapon)
		{
			finiteAmmoInsideWeapon = InventoryAmmo.FiniteAmmo;
		}
		else if (!InventoryAmmo.HasInfiniteAmmo)
		{
			finiteAmmoInsideWeapon = Mathf.Min(finiteAmmoInsideWeapon, InventoryAmmo.FiniteAmmo);
		}
	}

	public void Reload()
	{
		if (!AmmoIsAlwaysInsideWeapon)
		{
			if (HasInfiniteAmmo)
			{
				FiniteAmmoInsideWeapon = WeaponType.MaxClipAmmo;
			}
			else
			{
				FiniteAmmoInsideWeapon = Mathf.Min(TotalFiniteAmmo, WeaponType.MaxClipAmmo);
			}
		}
	}

	public void Unlock()
	{
		IsUnlocked = true;
	}

	public int AddAmmo(int amount, bool alsoIntoWeapon)
	{
		int num = InventoryAmmo.AddAmmo(amount);
		if (AmmoIsAlwaysInsideWeapon)
		{
			FiniteAmmoInsideWeapon += num;
		}
		else if (alsoIntoWeapon)
		{
			FiniteAmmoInsideWeapon = Mathf.Min(WeaponType.MaxClipAmmo, Mathf.Max(FiniteAmmoInsideWeapon, amount));
		}
		return num;
	}

	public void EnableInfiniteAmmo(bool enabled)
	{
		if (InventoryAmmo != null)
		{
			InventoryAmmo.EnableInfiniteAmmo(enabled);
			if (!AmmoIsAlwaysInsideWeapon && !enabled)
			{
				FiniteAmmoInsideWeapon = Mathf.Min(FiniteAmmoInsideWeapon, TotalFiniteAmmo);
			}
		}
	}

	public void AddInfiniteAmmo()
	{
		InventoryAmmo.AddInfiniteAmmo();
		if (!AmmoIsAlwaysInsideWeapon)
		{
			FiniteAmmoInsideWeapon = WeaponType.MaxClipAmmo;
		}
	}

	public void OnWeaponUsed()
	{
		LastTimeUsed = Time.time;
		if (!HasInfiniteAmmoInsideWeapon && FiniteAmmoInsideWeapon > 0)
		{
			FiniteAmmoInsideWeapon--;
		}
		InventoryAmmo.OnWeaponUsed();
	}

	public int RemoveAmmo(float ammoPercent)
	{
		finiteAmmoInsideWeapon = 0;
		return InventoryAmmo.RemoveAmmo(ammoPercent);
	}

	public void LoadFromSave(string s, int depth, ref bool validSave)
	{
		InventoryWeaponSave inventoryWeaponSave = new InventoryWeaponSave();
		inventoryWeaponSave.LoadFromString(s, depth, ref validSave);
	}

	public void LoadFromInventoryWeaponSave(InventoryWeaponSave save)
	{
		if (InventoryAmmo != null)
		{
			InventoryAmmo.SetAmmo(save.ammoCount);
		}
		Reload();
		if (save.unlocked)
		{
			Unlock();
		}
	}

	public void SaveToInventoryWeaponSave(InventoryWeaponSave save)
	{
		save.unlocked = save.unlocked || IsUnlocked;
		save.ammoCount = Mathf.Max(save.ammoCount, TotalFiniteAmmo);
	}
}
