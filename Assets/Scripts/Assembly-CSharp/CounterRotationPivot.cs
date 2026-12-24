using UnityEngine;

public class CounterRotationPivot : MonoBehaviour
{
	private Vector3 lastParentPosition;

	private Quaternion lastParentRotation;

	private Vector3 lastParentScale;

	private bool hasLast;

	private void Start()
	{
		Update();
	}

	private void Update()
	{
		Transform parent = base.transform.parent;
		if (!(parent != null))
		{
			return;
		}
		if (hasLast && parent.position == lastParentPosition && parent.rotation == lastParentRotation && parent.localScale == lastParentScale)
		{
			return;
		}
		hasLast = true;
		lastParentPosition = parent.position;
		lastParentRotation = parent.rotation;
		lastParentScale = parent.localScale;
		Vector3 scale;
		Quaternion rotation;
		Misc.GetScaleAndRotation(parent, out scale, out rotation);
		if (scale.x < 0f)
		{
			base.transform.localRotation = rotation;
		}
		else
		{
			base.transform.localRotation = Quaternion.Inverse(rotation);
		}
		base.transform.localScale = scale;
	}
}
