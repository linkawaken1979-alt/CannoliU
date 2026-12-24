using System.Collections;
using UnityEngine;

public class FadeCameraAction : LevelAction
{
	public enum Mode
	{
		FADE_IN = 0,
		FADE_OUT = 1
	}

	public Mode mode = Mode.FADE_OUT;

	public float duration = 1f;

	public LevelAction afterFade;

	public override void DoAction(ITrigger trigger)
	{
		if (mode == Mode.FADE_IN)
		{
			CameraBehaviour.Instance.FadeIn(duration);
		}
		else
		{
			CameraBehaviour.Instance.FadeOut(duration);
		}
		LevelCoroutineHelper.BeginCoroutine(AfterFade(trigger));
	}

	private IEnumerator AfterFade(ITrigger trigger)
	{
		if (duration > 0f)
		{
			yield return new WaitForSeconds(duration);
		}
		if (afterFade != null)
		{
			afterFade.DoAction(trigger);
		}
	}
}
