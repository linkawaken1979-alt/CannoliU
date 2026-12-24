using UnityEngine;

public class SortingLayerMatchesParent : MonoBehaviour
{
	public bool inFrontOfParent = true;

	private void Start()
	{
		Transform parent = base.transform.parent;
		if (parent == null)
		{
			return;
		}
		Renderer renderer = parent.GetComponent<Renderer>();
		if (renderer == null)
		{
			return;
		}
		int sortingLayerID = renderer.sortingLayerID;
		int num = renderer.sortingOrder + (inFrontOfParent ? 1 : (-1)) * 2;
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer2 in componentsInChildren)
		{
			if (renderer2.sortingLayerID != sortingLayerID)
			{
				renderer2.sortingLayerID = sortingLayerID;
			}
			if (renderer2.sortingOrder != num)
			{
				renderer2.sortingOrder = num;
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		Start();
	}
}
