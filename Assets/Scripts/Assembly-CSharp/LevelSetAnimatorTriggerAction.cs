using UnityEngine;

public class LevelSetAnimatorTriggerAction : LevelAction
{
	public string triggerName;

	public Animator animator;

	private int triggerHash;

	private void Awake()
	{
		if (string.IsNullOrEmpty(triggerName))
		{
			Object.Destroy(this);
		}
		else
		{
			triggerHash = Animator.StringToHash(triggerName);
		}
	}

	public override void DoAction(ITrigger trigger)
	{
		if (animator != null)
		{
			animator.SetTrigger(triggerHash);
		}
	}
}
