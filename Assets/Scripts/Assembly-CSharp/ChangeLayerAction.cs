using UnityEngine;

public class ChangeLayerAction : LevelAction
{
	public new Renderer renderer;

	public int sortingLayerID;

	public int sortingOrder;

	public override void DoAction(ITrigger trigger)
	{
		if (renderer != null)
		{
			renderer.sortingLayerID = Data.ToSortingLayerID(sortingLayerID);
			renderer.sortingOrder = sortingOrder;
		}
	}
}
