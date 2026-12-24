using UnityEngine;

public abstract class LevelAction : MonoBehaviour, IAction
{
	public abstract void DoAction(ITrigger trigger);

	public virtual void RegisterTrigger(IComponentTrigger trigger, string icon)
	{
	}

	public virtual void RegisterTrigger(IComponentTrigger trigger, string[] icons)
	{
		for (int i = 0; i < icons.Length; i++)
		{
			RegisterTrigger(trigger, icons[i]);
		}
	}
}
