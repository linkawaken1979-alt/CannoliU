using System;
using UnityEngine;

public class AnimatorActionChoices : MonoBehaviour, ITrigger
{
	[Serializable]
	public class Choice
	{
		public string id;

		public LevelAction levelAction;
	}

	public Choice[] choices;

	private float ignoreActionsUntil = -1f;

	public void DoActionChoice(string id)
	{
		if (!(Time.timeSinceLevelLoad > ignoreActionsUntil))
		{
			return;
		}
		Choice choice = Array.Find(choices, (Choice c) => c.id == id);
		if (choice != null)
		{
			LevelAction levelAction = choice.levelAction;
			if (levelAction != null)
			{
				levelAction.DoAction(this);
			}
		}
	}

	public void IgnoreActions(float duration)
	{
		ignoreActionsUntil = Time.timeSinceLevelLoad + duration;
	}
}
