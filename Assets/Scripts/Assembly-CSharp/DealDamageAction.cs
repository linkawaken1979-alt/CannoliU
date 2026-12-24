using System.Collections.Generic;
using UnityEngine;

public class DealDamageAction : LevelAction
{
	public float damageAmount;

	public Data.DamageTypeId damageType = Data.DamageTypeId.MELEE;

	public Vector2 pushVelocity;

	public bool continuous;

	private List<Unit> ignoredUnits = new List<Unit>();

	public override void DoAction(ITrigger trigger)
	{
		if (!(trigger is IUnitTrigger))
		{
			return;
		}
		Unit triggeringUnit = ((IUnitTrigger)trigger).TriggeringUnit;
		if (triggeringUnit != null && !ignoredUnits.Contains(triggeringUnit))
		{
			float amount = ((!continuous) ? damageAmount : (damageAmount * Time.deltaTime));
			triggeringUnit.TakeDamage(amount, null, Data.DamageTypeId2Object(damageType), Vector2.zero, Vector2.zero, pushVelocity, continuous, false, this);
			if (!continuous)
			{
				ignoredUnits.Add(triggeringUnit);
			}
		}
	}
}
