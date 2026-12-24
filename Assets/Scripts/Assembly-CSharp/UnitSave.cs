using System;
using System.Text;
using UnityEngine;

public class UnitSave
{
	public float hitPoints = 1f;

	public InventoryWeaponSave[] standardInventoryWeaponSaves;

	public InventoryWeaponSave[] throwableInventoryWeaponSaves;

	public int activeWeaponIndex;

	public void SaveToStringBuilder(StringBuilder sb, int depth)
	{
		string value = SaveLoad.separators[depth];
		depth++;
		string value2 = SaveLoad.separators[depth];
		depth++;
		sb.Append(hitPoints);
		sb.Append(value);
		bool flag = true;
		InventoryWeaponSave[] array = standardInventoryWeaponSaves;
		foreach (InventoryWeaponSave inventoryWeaponSave in array)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				sb.Append(value2);
			}
			inventoryWeaponSave.SaveToStringBuilder(sb, depth);
		}
		sb.Append(value);
		bool flag2 = true;
		InventoryWeaponSave[] array2 = throwableInventoryWeaponSaves;
		foreach (InventoryWeaponSave inventoryWeaponSave2 in array2)
		{
			if (flag2)
			{
				flag2 = false;
			}
			else
			{
				sb.Append(value2);
			}
			inventoryWeaponSave2.SaveToStringBuilder(sb, depth);
		}
		sb.Append(value);
		sb.Append(activeWeaponIndex);
	}

	public void LoadFromString(string s, int depth, ref bool validSave)
	{
		string[] separator = new string[1] { SaveLoad.separators[depth] };
		depth++;
		string[] separator2 = new string[1] { SaveLoad.separators[depth] };
		depth++;
		string[] entries = s.Split(separator, StringSplitOptions.None);
		int index = 0;
		float result;
		SaveLoad.LoadEntry(entries, ref index, ref validSave, out result);
		hitPoints = Mathf.Max(1f, result);
		string result2;
		SaveLoad.LoadEntry(entries, ref index, ref validSave, out result2);
		string[] array = result2.Split(separator2, StringSplitOptions.None);
		standardInventoryWeaponSaves = new InventoryWeaponSave[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			standardInventoryWeaponSaves[i] = new InventoryWeaponSave();
			standardInventoryWeaponSaves[i].LoadFromString(array[i], depth, ref validSave);
		}
		string result3;
		SaveLoad.LoadEntry(entries, ref index, ref validSave, out result3);
		string[] array2 = result3.Split(separator2, StringSplitOptions.None);
		throwableInventoryWeaponSaves = new InventoryWeaponSave[array2.Length];
		for (int j = 0; j < array2.Length; j++)
		{
			throwableInventoryWeaponSaves[j] = new InventoryWeaponSave();
			throwableInventoryWeaponSaves[j].LoadFromString(array2[j], depth, ref validSave);
		}
		int result4;
		SaveLoad.LoadEntry(entries, ref index, ref validSave, out result4);
		if (0 <= result4 && result4 < standardInventoryWeaponSaves.Length)
		{
			activeWeaponIndex = result4;
		}
		else
		{
			validSave = false;
		}
	}

	public int AddWeapon(UnitType unitType, WeaponType weaponType, int ammo, bool makeDefaultWeapon = false)
	{
		AmmoType ammoType = weaponType.UsedAmmoType;
		if (ammoType != null)
		{
			if (standardInventoryWeaponSaves != null)
			{
				int num = Array.FindIndex(unitType.StandardWeapons, (WeaponType w) => ammoType == w.UsedAmmoType);
				if (num >= 0)
				{
					return ModifyWeapon(unitType, weaponType, true, true, ammo + standardInventoryWeaponSaves[num].ammoCount, makeDefaultWeapon);
				}
			}
			if (throwableInventoryWeaponSaves != null)
			{
				int num2 = Array.FindIndex(unitType.ThrowableWeapons, (ProjectileWeaponType w) => ammoType == w.UsedAmmoType);
				if (num2 >= 0)
				{
					return ModifyWeapon(unitType, weaponType, true, true, ammo + throwableInventoryWeaponSaves[num2].ammoCount, makeDefaultWeapon);
				}
			}
		}
		return ModifyWeapon(unitType, weaponType, true, true, ammo, makeDefaultWeapon);
	}

	public int AddAmmo(UnitType unitType, WeaponType weaponType, int ammo)
	{
		AmmoType ammoType = weaponType.UsedAmmoType;
		if (ammoType != null)
		{
			if (standardInventoryWeaponSaves != null)
			{
				int num = Array.FindIndex(unitType.StandardWeapons, (WeaponType w) => ammoType == w.UsedAmmoType);
				if (num >= 0)
				{
					return ModifyWeapon(unitType, weaponType, false, false, ammo + standardInventoryWeaponSaves[num].ammoCount);
				}
			}
			if (throwableInventoryWeaponSaves != null)
			{
				int num2 = Array.FindIndex(unitType.ThrowableWeapons, (ProjectileWeaponType w) => ammoType == w.UsedAmmoType);
				if (num2 >= 0)
				{
					return ModifyWeapon(unitType, weaponType, false, false, ammo + throwableInventoryWeaponSaves[num2].ammoCount);
				}
			}
		}
		return 0;
	}

	public void ChangeWeaponInstantly(UnitType unitType, WeaponType weaponType)
	{
		int num = Array.FindIndex(unitType.StandardWeapons, (WeaponType w) => w == weaponType);
		if (num >= 0)
		{
			activeWeaponIndex = num;
		}
	}

	public int ModifyWeapon(UnitType unitType, WeaponType weaponType, bool changeUnlocked, bool unlocked, int ammo, bool makeDefaultWeapon = false)
	{
		int num = Array.FindIndex(unitType.StandardWeapons, (WeaponType w) => w == weaponType);
		int result = 0;
		if (num >= 0)
		{
			if (standardInventoryWeaponSaves == null)
			{
				standardInventoryWeaponSaves = new InventoryWeaponSave[unitType.StandardWeapons.Length];
				for (int num2 = 0; num2 < standardInventoryWeaponSaves.Length; num2++)
				{
					standardInventoryWeaponSaves[num2] = new InventoryWeaponSave();
				}
			}
			AmmoType usedAmmoType = weaponType.UsedAmmoType;
			if (usedAmmoType != null)
			{
				for (int num3 = 0; num3 < unitType.StandardWeapons.Length; num3++)
				{
					WeaponType weaponType2 = unitType.StandardWeapons[num3];
					if (weaponType2.UsedAmmoType == usedAmmoType)
					{
						result = ammo - standardInventoryWeaponSaves[num3].ammoCount;
						standardInventoryWeaponSaves[num3].ammoCount = ammo;
					}
				}
			}
			if (changeUnlocked)
			{
				standardInventoryWeaponSaves[num].unlocked = unlocked;
			}
			if (makeDefaultWeapon)
			{
				activeWeaponIndex = num;
			}
		}
		else
		{
			num = Array.FindIndex(unitType.ThrowableWeapons, (ProjectileWeaponType w) => w == weaponType);
			if (num >= 0)
			{
				if (throwableInventoryWeaponSaves == null)
				{
					throwableInventoryWeaponSaves = new InventoryWeaponSave[unitType.ThrowableWeapons.Length];
					for (int num4 = 0; num4 < throwableInventoryWeaponSaves.Length; num4++)
					{
						throwableInventoryWeaponSaves[num4] = new InventoryWeaponSave();
					}
				}
				throwableInventoryWeaponSaves[num].unlocked = unlocked;
				result = ammo - throwableInventoryWeaponSaves[num].ammoCount;
				throwableInventoryWeaponSaves[num].ammoCount = ammo;
			}
		}
		return result;
	}

	public string ToString(UnitType unitType)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HitPoints " + hitPoints);
		if (standardInventoryWeaponSaves != null)
		{
			for (int i = 0; i < standardInventoryWeaponSaves.Length; i++)
			{
				stringBuilder.Append("\n");
				stringBuilder.Append(standardInventoryWeaponSaves[i].ToString(unitType.StandardWeapons[i]));
			}
		}
		if (throwableInventoryWeaponSaves != null)
		{
			for (int j = 0; j < throwableInventoryWeaponSaves.Length; j++)
			{
				stringBuilder.Append("\n");
				stringBuilder.Append(throwableInventoryWeaponSaves[j].ToString(unitType.ThrowableWeapons[j]));
			}
		}
		stringBuilder.Append("\nactiveWeaponIndex " + activeWeaponIndex);
		return stringBuilder.ToString();
	}
}
