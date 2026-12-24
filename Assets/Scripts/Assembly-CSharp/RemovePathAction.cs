using UnityEngine;

public class RemovePathAction : LevelAction
{
	public LevelPathHelper source;

	public LevelPathHelper destination;

	public bool removeInverseToo = true;

	public override void DoAction(ITrigger trigger)
	{
		if (source != null && destination != null)
		{
			source.RemovePath(destination, removeInverseToo);
		}
		Object.Destroy(this);
	}
}
