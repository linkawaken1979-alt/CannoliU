using UnityEngine;

public class DistanceScale : MonoBehaviour, ICanUpdateNotifier
{
	private bool bCanUpdate;

	public GameObject endGO;

	public GameObject scalingGO;

	private Vector3 distanceBetween = default(Vector3);

	private Vector3 scaler = default(Vector3);

	private Vector3 cordOrigScale = default(Vector3);

	public bool CanUpdate
	{
		set
		{
			bCanUpdate = value;
		}
	}

	private void Start()
	{
		if (endGO != null)
		{
			distanceBetween = base.transform.position - endGO.transform.position;
		}
		if (scalingGO != null)
		{
			cordOrigScale = scalingGO.transform.localScale;
		}
	}

	private void Update()
	{
		if (bCanUpdate)
		{
			if (endGO != null)
			{
				scaler = (base.transform.position - endGO.transform.position).Divide(distanceBetween);
			}
			if (scalingGO != null)
			{
				scalingGO.transform.localScale = cordOrigScale.Multiply(scaler);
			}
		}
	}
}
