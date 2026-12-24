using UnityEngine;

public class LevelDisableGameObjectAction : LevelAction
{
	public GameObject objectToDisable;

	public override void DoAction(ITrigger trigger)
	{
		if (objectToDisable != null)
		{
			objectToDisable.SetActive(false);
		}
		else
		{
			Debug.LogWarning("Missing objectToDisable at " + Misc.GameObjectFullName(base.gameObject));
		}
	}
}
