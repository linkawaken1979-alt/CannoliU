using UnityEngine;

public class AnimatorDoAction : MonoBehaviour, ITrigger
{
	public LevelAction levelAction1;

	public LevelAction levelAction2;

	public LevelAction levelAction3;

	public LevelAction levelAction4;

	public LevelAction levelAction5;

	public void Do1()
	{
		DoAction(levelAction1);
	}

	public void Do2()
	{
		DoAction(levelAction2);
	}

	public void Do3()
	{
		DoAction(levelAction3);
	}

	public void Do4()
	{
		DoAction(levelAction4);
	}

	public void Do5()
	{
		DoAction(levelAction5);
	}

	private void DoAction(LevelAction levelAction)
	{
		if (levelAction != null)
		{
			levelAction.DoAction(this);
		}
	}
}
