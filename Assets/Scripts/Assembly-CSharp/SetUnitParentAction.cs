using UnityEngine;

public class SetUnitParentAction : LevelAction
{
	public Transform parent;

	public override void DoAction(ITrigger trigger)
	{
		if (trigger != null && trigger is IUnitTrigger)
		{
			Unit triggeringUnit = (trigger as IUnitTrigger).TriggeringUnit;
			if (triggeringUnit != null)
			{
				Transform transform = triggeringUnit.transform;
				transform.parent = parent;
				transform.localPosition = new Vector3(0f, 0f, 0f);
				transform.localRotation = Quaternion.identity;
			}
		}
	}
}
