using System;
using UnityEngine;

public class WeaponFamilyType
{
	public string TextId { get; private set; }

	public bool RandomWeaponFromPool { get; private set; }

	public WeaponType[] WeaponTypes { get; private set; }

	public WeaponFamilyType(string textId, bool randomWeaponFromPool, WeaponType[] weaponTypes)
	{
		TextId = textId;
		RandomWeaponFromPool = randomWeaponFromPool;
		WeaponTypes = weaponTypes;
	}

	public WeaponType GetWeaponType(int index)
	{
		if (index < 0)
		{
			return WeaponTypes[0];
		}
		if (index >= WeaponTypes.Length)
		{
			return WeaponTypes[WeaponTypes.Length - 1];
		}
		return WeaponTypes[index];
	}

	public WeaponType GetRandomWeapon(Func<WeaponType, float> scoreFunc)
	{
		float num = float.NegativeInfinity;
		int num2 = 0;
		WeaponType weaponType = null;
		for (int i = 1; i < WeaponTypes.Length; i++)
		{
			WeaponType weaponType2 = WeaponTypes[i];
			float num3 = scoreFunc(weaponType2);
			if (num3 >= num)
			{
				if (num3 == num)
				{
					num2++;
				}
				else
				{
					num = num3;
					num2 = 1;
				}
				if (UnityEngine.Random.Range(0, num2) == 0)
				{
					weaponType = weaponType2;
				}
			}
		}
		if (weaponType == null)
		{
			return WeaponTypes[UnityEngine.Random.Range(0, WeaponTypes.Length)];
		}
		return weaponType;
	}
}
