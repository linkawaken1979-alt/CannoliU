using System.Collections.Generic;
using UnityEngine;

public class EvilFrankieOnFloorBossInfo : MonoBehaviour
{
	public List<LevelPathHelper> high;

	public List<LevelPathHelper> low;

	public OneWayInfo doorCollider;

	public OneWayInfo zeppelinCollider;

	public LevelPathHelper doorBottomNode;

	public Transform zeppelinDoor;

	public Transform zeppelinWeapons;

	public LevelAction onFrankieRunsToZeppelin;

	public LevelAction onFrankieRunsInZeppelin;

	public LevelAction onFrankieIsAtWeapon;

	public Transform belowGasPoint;

	public Transform reEntry;
}
