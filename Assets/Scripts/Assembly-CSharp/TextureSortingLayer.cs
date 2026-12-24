using UnityEngine;

public class TextureSortingLayer : MonoBehaviour
{
	public int sortingLayerID = 2;

	public int sortingOrder;

	private void Awake()
	{
		GetComponent<MeshRenderer>().sortingLayerID = Data.ToSortingLayerID(sortingLayerID);
		GetComponent<MeshRenderer>().sortingOrder = sortingOrder;
	}
}
