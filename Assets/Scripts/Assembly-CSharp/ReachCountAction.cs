using UnityEngine;

public class ReachCountAction : LevelAction
{
	public int countToReach;

	public LevelAction levelAction;

	private int currentCount;

	public override void DoAction(ITrigger trigger)
	{
		currentCount++;
		if (currentCount == countToReach)
		{
			if (levelAction != null)
			{
				levelAction.DoAction(trigger);
			}
			Object.Destroy(this);
		}
	}
}
