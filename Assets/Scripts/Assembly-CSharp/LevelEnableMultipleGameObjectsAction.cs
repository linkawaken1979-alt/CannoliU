using System.Collections;
using UnityEngine;

public class LevelEnableMultipleGameObjectsAction : LevelAction
{
	public GameObject[] objectsToActivate;

	public float delay;

	private bool triggered;

	public override void DoAction(ITrigger trigger)
	{
		if (!triggered)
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
		if (objectsToActivate != null)
		{
			GameObject[] array = objectsToActivate;
			foreach (GameObject gameObject in array)
			{
				if (gameObject != null)
				{
					gameObject.SetActive(true);
				}
			}
		}
		Object.Destroy(this);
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
