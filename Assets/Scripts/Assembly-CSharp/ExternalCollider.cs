using UnityEngine;

public class ExternalCollider : DamageableMonoBehaviourProxy, IUnitAddOn
{
	private Transform rootInUnit;

	private void Awake()
	{
		Transform transform = base.transform;
		Vector3 position = transform.position;
		rootInUnit = new GameObject("ExtColl").transform;
		rootInUnit.parent = transform.parent;
		rootInUnit.localScale = transform.localScale;
		rootInUnit.position = position;
		rootInUnit.localRotation = transform.localRotation;
		Vector3 scale;
		Quaternion rotation;
		Misc.GetScaleAndRotation(base.transform, out scale, out rotation);
		transform.parent = null;
		transform.localScale = scale;
		transform.localRotation = rotation;
		transform.position = position;
	}

	public override bool RemoveProjectiles()
	{
		if (actualDamageable == null)
		{
			Object.Destroy(this);
			return false;
		}
		return actualDamageable.RemoveProjectiles();
	}

	public void OnUnitDestroyed()
	{
		if (this != null)
		{
			Object.Destroy(base.gameObject);
		}
	}

	public void OnUnitDied()
	{
		if (this != null)
		{
			Object.Destroy(base.gameObject);
		}
	}

	public void AfterUnitUpdate()
	{
		if (this != null)
		{
			if (rootInUnit == null)
			{
				Object.Destroy(base.gameObject);
			}
			else if (base.transform != null)
			{
				Misc.CopyTransformValues(rootInUnit, base.transform);
			}
		}
	}
}
