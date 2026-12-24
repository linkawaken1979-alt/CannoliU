using UnityEngine;

public class LevelMessageAction : LevelAction
{
	public string message;

	public override void DoAction(ITrigger trigger)
	{
		LevelGameState.Instance.TriggerMessage(message);
	}

	private void Start()
	{
		if (message == "DisableUserControls")
		{
			Debug.Log("DisableUserControls found at " + Misc.GameObjectFullName(base.gameObject));
		}
	}
}
