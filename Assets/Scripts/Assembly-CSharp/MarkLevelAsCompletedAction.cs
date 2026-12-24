using System.Collections;
using UnityEngine;

public class MarkLevelAsCompletedAction : LevelAction
{
	public LevelAction onSuccess;

	public LevelAction afterFadeTime;

	public bool doCameraFade;

	public float cameraFadeTime;

	public bool endLevelAfterFade;

	private bool executed;

	public override void DoAction(ITrigger trigger)
	{
		if (executed)
		{
			return;
		}
		executed = true;
		if (LevelGameState.Instance.MarkLevelAsCompleted())
		{
			if (onSuccess != null)
			{
				onSuccess.DoAction(trigger);
			}
			LevelCoroutineHelper.BeginCoroutine(DoFade(trigger));
		}
	}

	private IEnumerator DoFade(ITrigger trigger)
	{
		if (doCameraFade)
		{
			CameraBehaviour.Instance.FadeOut(cameraFadeTime);
		}
		if (cameraFadeTime > 0f)
		{
			yield return new WaitForSeconds(cameraFadeTime);
		}
		if (afterFadeTime != null)
		{
			afterFadeTime.DoAction(trigger);
		}
		if (endLevelAfterFade)
		{
			LevelGameState.Instance.LevelCompleted();
		}
	}
}
