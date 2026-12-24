using UnityEngine;

public class LevelRunAllActions : LevelAction
{
	public enum Mode
	{
		ONLY_OBJECT = 0,
		OBJECT_AND_ITS_CHILDREN = 1,
		ONLY_CHILDREN_OF_OBJECT = 2
	}

	public GameObject targetGameObject;

	public Mode mode;

	private LevelAction[] actions;

	private void Awake()
	{
		GameObject gameObject = ((!(targetGameObject == null)) ? targetGameObject : base.gameObject);
		if (mode == Mode.ONLY_OBJECT)
		{
			actions = gameObject.GetComponents<LevelAction>();
		}
		else if (mode == Mode.OBJECT_AND_ITS_CHILDREN)
		{
			actions = gameObject.GetComponentsInChildren<LevelAction>();
		}
		else
		{
			if (mode != Mode.ONLY_CHILDREN_OF_OBJECT)
			{
				return;
			}
			LevelAction[] componentsInChildren = gameObject.GetComponentsInChildren<LevelAction>();
			int num = 0;
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].gameObject != gameObject)
				{
					num++;
				}
			}
			actions = new LevelAction[num];
			num = 0;
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				if (componentsInChildren[j].gameObject != gameObject)
				{
					actions[num] = componentsInChildren[j];
					num++;
				}
			}
		}
	}

	public override void DoAction(ITrigger trigger)
	{
		if (actions == null)
		{
			return;
		}
		for (int i = 0; i < actions.Length; i++)
		{
			LevelAction levelAction = actions[i];
			if (levelAction != null && levelAction != this)
			{
				levelAction.DoAction(trigger);
			}
		}
	}
}
