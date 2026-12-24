using System.Collections;
using UnityEngine;

public class LevelEnableGameObjectAction : LevelAction
{
	public GameObject objectToActivate;

	public float delay;

	public bool repeatable;

	private bool triggered;

	public override void DoAction(ITrigger trigger)
	{
		if (!triggered || repeatable)
		{
			triggered = true;
			if (delay <= 0f)
			{
				Activate();
			}
			else
			{
				LevelCoroutineHelper.BeginCoroutine(DelayedActivation());
			}
		}
	}

	private void Activate()
	{
		if (objectToActivate != null)
		{
			objectToActivate.SetActive(true);
		}
		if (!repeatable)
		{
			Object.Destroy(this);
		}
	}

	private IEnumerator DelayedActivation()
	{
		do
		{
			delay -= Time.deltaTime;
			yield return null;
		}
		while (delay > 0f);
		Activate();
	}
}
