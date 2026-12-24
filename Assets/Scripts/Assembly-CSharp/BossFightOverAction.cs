using UnityEngine;

public class BossFightOverAction : LevelAction
{
	public override void DoAction(ITrigger trigger)
	{
		LevelGameState.Instance.BossFightIsOver();
		Object.Destroy(this);
	}
}
