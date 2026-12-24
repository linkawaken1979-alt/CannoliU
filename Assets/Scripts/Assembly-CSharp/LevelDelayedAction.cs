using System.Collections;
using UnityEngine;

public class LevelDelayedAction : LevelAction
{
	public LevelAction action;

	public float delay;

	private bool triggered;

	public override void DoAction(ITrigger trigger)
	{
		if (!triggered)
		{
			triggered = true;
			StartCoroutine(DelayAction(trigger));
		}
	}

	private IEnumerator DelayAction(ITrigger trigger)
	{
		if (delay > 0f)
		{
			yield return new WaitForSeconds(delay);
		}
		if (action != null)
		{
			action.DoAction(trigger);
		}
	}
}
