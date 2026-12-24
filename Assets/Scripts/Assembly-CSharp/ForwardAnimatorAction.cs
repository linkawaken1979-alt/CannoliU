using UnityEngine;

public class ForwardAnimatorAction : LevelAction
{
	public Animator animator;

	public float forwardTime = 1f;

	public override void DoAction(ITrigger trigger)
	{
		if (animator != null && forwardTime > 0f)
		{
			animator.Update(forwardTime);
		}
	}
}
