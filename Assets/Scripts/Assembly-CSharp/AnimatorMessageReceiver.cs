using UnityEngine;

public class AnimatorMessageReceiver : MonoBehaviour
{
	private Unit unit;

	private void Start()
	{
		unit = base.transform.root.GetComponentInChildren<Unit>();
	}

	public void AnimationTrigger(string animationName)
	{
		unit.AnimationEventMessage(animationName);
	}
}
