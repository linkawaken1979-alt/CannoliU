using UnityEngine;

public class WeaponFireActionSortingType
{
	public EWeaponFireActionSortingType sortingType;

	public Transform muzzleTransform;

	public int customLayerID;

	public int customLayerOrder;

	public WeaponFireActionSortingType(Transform transf, EWeaponFireActionSortingType sortType, int customID, int customOrder)
	{
		sortingType = sortType;
		muzzleTransform = transf;
		customLayerID = customID;
		customLayerOrder = customOrder;
	}
}
