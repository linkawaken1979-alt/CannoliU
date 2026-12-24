using UnityEngine;

public class CounterMovementPivot : MonoBehaviour, ICanUpdateNotifier
{
	private bool bCanUpdate;

	private Vector3 originalPos;

	public bool CanUpdate
	{
		set
		{
			bCanUpdate = value;
			if (value)
			{
				originalPos = base.transform.position;
			}
		}
	}

	public Vector3 AdjustmentV { get; private set; }

	private void Start()
	{
		originalPos = base.transform.position;
		Update();
	}

	private void Update()
	{
		if (bCanUpdate && base.transform.parent != null)
		{
			Vector3 vector = originalPos - base.transform.position;
			vector.x = 0f;
			vector.z = 0f;
			AdjustmentV = vector;
			vector = base.transform.TransformPoint(vector);
			base.transform.position = vector;
		}
	}
}
