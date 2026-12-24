using System.Text;

public class InventoryWeaponSave
{
	public bool unlocked;

	public int ammoCount;

	public void SaveToStringBuilder(StringBuilder sb, int depth)
	{
		sb.Append(SaveLoad.ToCompactString(unlocked));
		sb.Append(ammoCount);
	}

	public void LoadFromString(string s, int depth, ref bool validSave)
	{
		if (s.Length > 0)
		{
			SaveLoad.BoolParse(s.Substring(0, 1), ref validSave, out unlocked);
		}
		else
		{
			validSave = false;
		}
		if (s.Length > 1)
		{
			SaveLoad.IntParse(s.Substring(1), ref validSave, out ammoCount);
		}
		else
		{
			validSave = false;
		}
	}

	public string ToString(WeaponType weaponType)
	{
		return weaponType.Name + " " + ((!unlocked) ? "LOCKED" : "Unlocked") + " with " + ammoCount + " ammo";
	}
}
