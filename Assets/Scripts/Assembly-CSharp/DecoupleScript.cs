using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DecoupleScript : MonoBehaviour
{
	public class MonitoredObject
	{
		public Transform TransformToDecouple { get; private set; }

		public Vector3 PreviousPosition { get; private set; }

		public Vector3 PreviousRotation { get; private set; }

		public float StartTime { get; private set; }

		public float RotationFactor { get; set; }

		public MonitoredObject(Transform transformToDecouple)
		{
			TransformToDecouple = transformToDecouple;
			PreviousPosition = TransformToDecouple.position;
			PreviousRotation = TransformToDecouple.eulerAngles;
			StartTime = Time.timeSinceLevelLoad;
			RotationFactor = 1f;
		}
	}

	public delegate void DecoupleEvent(Transform decoupledTransform);

	private List<MonitoredObject> primaryMonitoredObjects = new List<MonitoredObject>();

	private List<MonitoredObject> secondaryMonitoredObjects = new List<MonitoredObject>();

	public event DecoupleEvent EventDecoupled;

	public void MonitorBeforeDecouple(string objectName)
	{
		primaryMonitoredObjects.Clear();
		MonitorObject(objectName, true);
	}

	public void MonitorSecondaryBeforeDecouple(string objectName)
	{
		secondaryMonitoredObjects.Clear();
		MonitorObject(objectName, false);
	}

	public void MonitorAdditionallyBeforeDecouple(string objectName)
	{
		MonitorObject(objectName, true);
	}

	public void MonitorSecondaryAdditionallyBeforeDecouple(string objectName)
	{
		MonitorObject(objectName, false);
	}

	private void MonitorObject(string objectName, bool primary)
	{
		Transform transform = Misc.FindChildRecursively(base.transform, objectName);
		if (transform != null)
		{
			MonitoredObject item = new MonitoredObject(transform);
			if (primary)
			{
				primaryMonitoredObjects.Add(item);
			}
			else
			{
				secondaryMonitoredObjects.Add(item);
			}
		}
	}

	public void SetRotationFactor(float rotationFactor)
	{
		foreach (MonitoredObject primaryMonitoredObject in primaryMonitoredObjects)
		{
			primaryMonitoredObject.RotationFactor = rotationFactor;
		}
	}

	public void SetSecondaryRotationFactor(float rotationFactor)
	{
		foreach (MonitoredObject primaryMonitoredObject in primaryMonitoredObjects)
		{
			primaryMonitoredObject.RotationFactor = rotationFactor;
		}
	}

	public void Decouple(float timeBeforeDestroyed)
	{
		DecouplePrimaryOrSecondary(timeBeforeDestroyed, true);
	}

	public void DecoupleSecondary(float timeBeforeDestroyed)
	{
		DecouplePrimaryOrSecondary(timeBeforeDestroyed, false);
	}

	public void DecouplePrimaryOrSecondary(float timeBeforeDestroyed, bool primary)
	{
		List<MonitoredObject> list = ((!primary) ? secondaryMonitoredObjects : primaryMonitoredObjects);
		foreach (MonitoredObject item in list)
		{
			Transform transformToDecouple = item.TransformToDecouple;
			if (transformToDecouple == null || !transformToDecouple.gameObject.activeSelf)
			{
				continue;
			}
			if (transformToDecouple.childCount == 0)
			{
				Renderer renderer = transformToDecouple.GetComponent<Renderer>();
				if (renderer != null && !renderer.enabled)
				{
					continue;
				}
			}
			Vector3 position = transformToDecouple.position;
			Vector3 eulerAngles = transformToDecouple.eulerAngles;
			float num = Mathf.Max(Time.timeSinceLevelLoad - item.StartTime, 0.0001f);
			GameObject gameObject = (GameObject)Object.Instantiate(transformToDecouple.gameObject, position, transformToDecouple.rotation);
			Transform transform = gameObject.transform;
			Transform transform2 = transformToDecouple;
			Vector3 localScale = Vector3.one;
			bool flag = false;
			Quaternion quaternion = Quaternion.identity;
			while (transform2 != null)
			{
				Vector3 localScale2 = transform2.localScale;
				localScale = new Vector3(localScale.x * localScale2.x, localScale.y * localScale2.y, localScale.z * localScale2.z);
				if (localScale2.x < 0f)
				{
					quaternion = Quaternion.Inverse(quaternion);
					flag = !flag;
				}
				quaternion = transform2.localRotation * quaternion;
				transform2 = transform2.parent;
			}
			transform.position = transformToDecouple.position;
			transform.localScale = localScale;
			transform.rotation = quaternion;
			Animator componentInChildren = transformToDecouple.GetComponentInChildren<Animator>();
			if (componentInChildren != null)
			{
				AnimatorStateInfo currentAnimatorStateInfo = componentInChildren.GetCurrentAnimatorStateInfo(0);
				float deltaTime = currentAnimatorStateInfo.normalizedTime * currentAnimatorStateInfo.length;
				Animator componentInChildren2 = transform.GetComponentInChildren<Animator>();
				componentInChildren2.Update(deltaTime);
			}
			Rigidbody2D rigidbody2D = gameObject.AddMissingComponent<Rigidbody2D>();
			Pickup componentInChildrenIncludingInactive = Misc.GetComponentInChildrenIncludingInactive<Pickup>(gameObject.transform);
			if (componentInChildrenIncludingInactive != null)
			{
				componentInChildrenIncludingInactive.gameObject.SetActive(true);
			}
			if (gameObject.layer != Data.DEAD_UNITS_LAYER)
			{
				gameObject.layer = Data.PROPS_LAYER;
			}
			Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer2 in componentsInChildren)
			{
				renderer2.sortingLayerID = Data.ToSortingLayerID(9);
			}
			rigidbody2D.isKinematic = false;
			rigidbody2D.velocity = (position - item.PreviousPosition) / num;
			float z = item.PreviousRotation.z;
			float z2 = eulerAngles.z;
			float num2 = z2 - z;
			if (num2 > 180f)
			{
				num2 -= 360f;
			}
			else if (num2 < -180f)
			{
				num2 += 360f;
			}
			if (flag)
			{
				num2 *= -1f;
			}
			rigidbody2D.angularVelocity = num2 / num * item.RotationFactor;
			if (gameObject.GetComponent<Collider2D>() != null)
			{
				gameObject.GetComponent<Collider2D>().enabled = true;
			}
			if (timeBeforeDestroyed > 0f)
			{
				Object.Destroy(gameObject, timeBeforeDestroyed);
			}
			if (EventDecoupled != null)
			{
				EventDecoupled(transform);
			}
			StartCoroutine(EndOfFrameAdjustment(transform, transformToDecouple));
		}
		list.Clear();
	}

	private IEnumerator EndOfFrameAdjustment(Transform clone, Transform original)
	{
		yield return new WaitForEndOfFrame();
		if (clone != null && original != null)
		{
			clone.position = original.position;
		}
	}
}
