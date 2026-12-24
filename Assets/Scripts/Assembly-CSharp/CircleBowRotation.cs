using System;
using UnityEngine;

public class CircleBowRotation : MonoBehaviour, ICanUpdateNotifier
{
	private bool bCanUpdate;

	public CounterMovementPivot pivot;

	private GameObject bowAnchor;

	private float radius;

	public bool CanUpdate
	{
		set
		{
			bCanUpdate = value;
		}
	}

	private void Start()
	{
		Transform transform = base.transform.Find("bowRotationAnchor");
		if (!(transform == null))
		{
			bowAnchor = transform.gameObject;
			radius = (base.transform.position - bowAnchor.transform.position).sqrMagnitude;
		}
	}

	private void Update()
	{
		if (bCanUpdate && pivot != null && bowAnchor != null)
		{
			base.transform.Rotate(new Vector3(0f, 0f, (0f - pivot.AdjustmentV.y) / radius * (180f / (float)Math.PI)));
		}
	}
}
