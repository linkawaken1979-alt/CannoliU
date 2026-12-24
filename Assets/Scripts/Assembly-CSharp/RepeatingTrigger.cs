using UnityEngine;

public class RepeatingTrigger : MonoBehaviour, ITrigger
{
	public float delay = 1f;

	public LevelAction levelAction;

	private float timePassed;

	private void Update()
	{
		timePassed += Time.deltaTime;
		if (timePassed >= delay)
		{
			timePassed -= delay;
			if (levelAction != null)
			{
				levelAction.DoAction(this);
			}
			else
			{
				Object.Destroy(base.gameObject);
			}
		}
	}
}
