using UnityEngine;

public class StartAnimationAction : LevelAction
{
	public Animator animator;

	public string animationName;

	public override void DoAction(ITrigger trigger)
	{
		if (animator != null)
		{
			animator.Play(animationName);
			Object.Destroy(this);
		}
	}
}
