using System.Collections;
using UnityEngine;

public class LevelSetAnimatorBool : LevelAction
{
	public Animator animator;

	public string parameterName;

	public bool value;

	public float duration;

	private int changeCount;

	private int parameterId;

	private void Awake()
	{
		parameterId = Animator.StringToHash(parameterName);
	}

	public override void DoAction(ITrigger trigger)
	{
		if (animator != null)
		{
			animator.SetBool(parameterId, value);
			if (duration > 0f)
			{
				StartCoroutine(RevertValue(!value));
			}
		}
	}

	private IEnumerator RevertValue(bool valueToRevertTo)
	{
		changeCount++;
		int startChangeCount = changeCount;
		yield return new WaitForSeconds(duration);
		if (startChangeCount == changeCount && animator != null)
		{
			animator.SetBool(parameterId, valueToRevertTo);
		}
	}
}
