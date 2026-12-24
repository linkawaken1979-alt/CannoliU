using System.Collections;
using UnityEngine;

public class ChangeAnimationSpeedAction : LevelAction
{
	public Animator animator;

	public float newSpeed = 1f;

	public float transitionTime;

	public override void DoAction(ITrigger trigger)
	{
		if (animator != null)
		{
			if (transitionTime <= 0f)
			{
				animator.speed = newSpeed;
			}
			else
			{
				StartCoroutine(ChangeSpeed());
			}
		}
	}

	private IEnumerator ChangeSpeed()
	{
		float remainingTime = transitionTime;
		while (remainingTime > Time.deltaTime)
		{
			if (animator != null)
			{
				float t = Time.deltaTime / remainingTime;
				animator.speed = (1f - t) * animator.speed + t * newSpeed;
			}
			remainingTime -= Time.deltaTime;
			yield return null;
		}
		if (animator != null)
		{
			animator.speed = newSpeed;
		}
	}
}
