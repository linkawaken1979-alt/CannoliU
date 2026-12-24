using UnityEngine;

public class OriginalObjectFlyingUIElementType : IFlyingUIElementType
{
	private float endScale;

	private float endRotation;

	public string PrefabPath
	{
		get
		{
			return null;
		}
	}

	public bool UsesOriginalObject
	{
		get
		{
			return true;
		}
	}

	public float RandomStartRotation
	{
		get
		{
			return 0f;
		}
	}

	public OriginalObjectFlyingUIElementType(float endRotation, float endScale)
	{
		this.endRotation = endRotation;
		this.endScale = endScale;
	}

	public Vector3 EndScale(Vector3 startScale)
	{
		return new Vector3(Mathf.Sign(startScale.x) * endScale, endScale, 1f);
	}

	public float RandomEndRotation(float startRotation)
	{
		float num = endRotation - startRotation;
		if (num > 180f)
		{
			return endRotation - 360f;
		}
		if (0f - num > 180f)
		{
			return endRotation + 360f;
		}
		return endRotation;
	}

	public int GetAmountSpawned(int amount)
	{
		return 1;
	}

	public float GetDelayBetweenSpawns()
	{
		return 0f;
	}
}
