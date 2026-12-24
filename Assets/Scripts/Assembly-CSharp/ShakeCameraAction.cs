using System.Collections;
using UnityEngine;

public class ShakeCameraAction : LevelAction, ITrigger
{
	public float factor = 1f;

	public float duration;

	public override void DoAction(ITrigger trigger)
	{
		StartCoroutine(DoShake(factor, duration));
	}

	public void ShakeCamera()
	{
		DoAction(this);
	}

	private IEnumerator DoShake(float factor, float duration)
	{
		LevelGameState.ShakeCamera(factor);
		yield return null;
		for (float timePassed = Time.deltaTime; timePassed < duration; timePassed += Time.deltaTime)
		{
			float t = timePassed / duration;
			float val = Mathfx.Sinerp(1f, 0f, t);
			LevelGameState.ShakeCamera(val * factor);
			yield return null;
		}
	}
}
