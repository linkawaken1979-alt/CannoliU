using UnityEngine;

public class ParticleSystemSortingLayer : MonoBehaviour
{
	public int sortingLayerID = 3;

	public int sortingLayerOrder;

	private void Start()
	{
		SetLayer();
	}

	private void SetLayer()
	{
		int layerId = Data.ToSortingLayerID(sortingLayerID);
		if (base.GetComponent<ParticleSystem>() != null)
		{
			base.GetComponent<ParticleSystem>().GetComponent<Renderer>().sortingLayerID = layerId;
		}
		ParticleSystem[] componentsInChildren = base.transform.GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			particleSystem.GetComponent<Renderer>().sortingLayerID = layerId;
			particleSystem.GetComponent<Renderer>().sortingOrder = sortingLayerOrder;
		}
		if ((bool)GetComponent<ParticleRenderer>())
		{
			GetComponent<ParticleRenderer>().sortingLayerID = layerId;
			GetComponent<ParticleRenderer>().sortingOrder = sortingLayerOrder;
		}
		ParticleRenderer[] componentsInChildren2 = base.transform.GetComponentsInChildren<ParticleRenderer>();
		foreach (ParticleRenderer particleRenderer in componentsInChildren2)
		{
			particleRenderer.sortingLayerID = layerId;
			particleRenderer.sortingOrder = sortingLayerOrder;
		}
	}
}
