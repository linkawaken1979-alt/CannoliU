using UnityEngine;

public class SpawnedFlyingUIElementType : IFlyingUIElementType
{
	private float minStartRotation;

	private float maxStartRotation;

	private float minRotationSpeed;

	private float maxRotationSpeed;

	private int maxAmount;

	public string PrefabPath { get; private set; }

	public bool UsesOriginalObject
	{
		get
		{
			return false;
		}
	}

	public float RandomStartRotation
	{
		get
		{
			return Random.Range(minStartRotation, maxStartRotation);
		}
	}

	public SpawnedFlyingUIElementType(string prefabPath, int maxAmount, float minStartRotation = 0f, float maxStartRotation = 360f, float minRotationSpeed = 90f, float maxRotationSpeed = 180f)
	{
		PrefabPath = prefabPath;
		this.maxAmount = maxAmount;
		this.minStartRotation = minStartRotation;
		this.maxStartRotation = maxStartRotation;
		this.minRotationSpeed = minRotationSpeed;
		this.maxRotationSpeed = maxRotationSpeed;
	}

	public float RandomEndRotation(float startRotation)
	{
		return startRotation + ((!(Random.value < 0.5f)) ? (-1f) : 1f) * Random.Range(minRotationSpeed, maxRotationSpeed);
	}

	public Vector3 EndScale(Vector3 startScale)
	{
		return startScale;
	}

	public int GetAmountSpawned(int amount)
	{
		return Mathf.Max(1, Mathf.CeilToInt((float)amount / (float)maxAmount));
	}

	public float GetDelayBetweenSpawns()
	{
		return 0.08f;
	}
}
