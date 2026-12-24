using System.Collections.Generic;
using UnityEngine;

public class UnitPush : MonoBehaviour
{
	private class PushedUnit
	{
		public Unit unit;

		public int collidersInside;

		public PushedUnit(Unit unit)
		{
			this.unit = unit;
			collidersInside = 1;
		}
	}

	public float pushVelocity;

	public float intensity_donttouch;

	public float reachVelocityTime = 1f;

	public Vector2 pushDirectionBeforeRotation = new Vector2(0f, 1f);

	private List<PushedUnit> pushedUnits = new List<PushedUnit>();

	private float lastCheck;

	private SteamPipe connectedSteamPipe;

	private void Start()
	{
		connectedSteamPipe = base.transform.GetComponent<SteamPipe>();
	}

	public void StartPushing(Unit unit)
	{
		PushedUnit pushedUnit = pushedUnits.Find((PushedUnit pu) => pu.unit = unit);
		if (pushedUnit == null)
		{
			pushedUnits.Add(new PushedUnit(unit));
		}
		else
		{
			pushedUnit.collidersInside++;
		}
	}

	public void StopPushing(Unit unit)
	{
		PushedUnit pushedUnit = pushedUnits.Find((PushedUnit pu) => pu.unit = unit);
		if (pushedUnit != null)
		{
			if (pushedUnit.collidersInside > 1)
			{
				pushedUnit.collidersInside--;
			}
			else
			{
				pushedUnits.Remove(pushedUnit);
			}
		}
	}

	private void FixedUpdate()
	{
		bool flag = false;
		for (int i = 0; i < pushedUnits.Count; i++)
		{
			Unit unit = pushedUnits[i].unit;
			if (unit == null)
			{
				flag = true;
				continue;
			}
			Vector2 desiredVelocity = pushVelocity * intensity_donttouch * (base.transform.localRotation * pushDirectionBeforeRotation);
			unit.GoToVelocity(desiredVelocity, 1f / reachVelocityTime);
			if (connectedSteamPipe.EffectiveDamage > 0f)
			{
				unit.TakeDamage(connectedSteamPipe.EffectiveDamage, null, Data.gasDamageType, Vector2.zero, Vector2.zero, Vector2.zero, false, false, null);
			}
		}
		if (flag)
		{
			pushedUnits.RemoveAll((PushedUnit pu) => pu.unit == null);
		}
		if (pushedUnits.Count > 0)
		{
			if (Time.timeSinceLevelLoad > lastCheck + 0.281f)
			{
				pushedUnits.Clear();
				base.GetComponent<Collider2D>().enabled = false;
				base.GetComponent<Collider2D>().enabled = true;
				lastCheck = Time.timeSinceLevelLoad;
			}
		}
		else
		{
			lastCheck = Time.timeSinceLevelLoad;
		}
	}
}
