using System.Collections.Generic;
using UnityEngine;

public class LevelTeleportUnitAction : LevelAction
{
	public enum Looking
	{
		DONT_CHANGE = 0,
		LOOK_LEFT = 1,
		LOOK_RIGHT = 2
	}

	public Transform[] targetPoints;

	public bool lockToFloor = true;

	public Looking looking;

	public bool alsoTeleportFriends = true;

	public bool onlyTeleportInvulnerableUnits;

	public override void DoAction(ITrigger trigger)
	{
		if (targetPoints == null || targetPoints.Length <= 0 || !(trigger is IUnitTrigger))
		{
			return;
		}
		IUnitTrigger unitTrigger = trigger as IUnitTrigger;
		Unit triggeringUnit = unitTrigger.TriggeringUnit;
		if (!(triggeringUnit != null) || !triggeringUnit.IsAlive || (onlyTeleportInvulnerableUnits && !triggeringUnit.Invulnerable))
		{
			return;
		}
		List<Unit> friendsGroup = triggeringUnit.GetFriendsGroup();
		if (alsoTeleportFriends && friendsGroup != null)
		{
			int num = 0;
			int num2 = 0;
			while (num < targetPoints.Length && num2 < friendsGroup.Count)
			{
				Unit unit = friendsGroup[num2];
				if (unit != null && unit.IsAlive && (!onlyTeleportInvulnerableUnits || unit.Invulnerable))
				{
					Transform transform = targetPoints[num];
					num++;
					if (transform != null)
					{
						TeleportUnit(unit, transform.position);
					}
				}
				num2++;
			}
		}
		else if (targetPoints[0] != null)
		{
			TeleportUnit(triggeringUnit, targetPoints[0].position);
		}
	}

	private void TeleportUnit(Unit unit, Vector3 position)
	{
		unit.SetBottomOnPosition(position, lockToFloor);
		if (looking == Looking.LOOK_LEFT)
		{
			if (unit.FacingRight)
			{
				unit.Flip();
			}
		}
		else if (looking == Looking.LOOK_RIGHT && !unit.FacingRight)
		{
			unit.Flip();
		}
	}
}
