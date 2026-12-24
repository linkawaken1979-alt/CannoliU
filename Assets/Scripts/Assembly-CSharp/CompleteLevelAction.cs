using System.Collections;
using UnityEngine;

public class CompleteLevelAction : LevelAction
{
	public float delay = 1f;

	public bool doCameraFade = true;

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
			if (delay > 0f)
			{
				LevelCoroutineHelper.BeginCoroutine(DelayedFinishLevel());
			}
			else
			{
				LevelGameState.Instance.LevelCompleted();
			}
		}
	}

	private IEnumerator DelayedFinishLevel()
	{
		LevelGameState levelGameState = LevelGameState.Instance;
		yield return new WaitForSeconds(delay);
		levelGameState.LevelCompleted();
	}
}
