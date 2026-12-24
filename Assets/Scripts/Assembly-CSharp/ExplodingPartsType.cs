using System;
using UnityEngine;

public class ExplodingPartsType
{
	public enum PartsSpawnPattern
	{
		HORIZONTAL_LINE = 0,
		VERTICAL_LINE = 1,
		CIRCLE = 2,
		PUZZLED = 3
	}

	private int baseAmountSplinters;

	public string BaseSplinterPath { get; private set; }

	public string SplinterPath
	{
		get
		{
			return BaseSplinterPath + ((!HasSDVersion) ? string.Empty : Quality.Prefix);
		}
	}

	public bool HasSDVersion { get; private set; }

	public int AmountSplinters
	{
		get
		{
			float splinterFactor = Quality.SplinterFactor;
			int num = (int)(splinterFactor * (float)baseAmountSplinters);
			if (num == 0 && splinterFactor > 0f && baseAmountSplinters > 0)
			{
				return 1;
			}
			return num;
		}
	}

	public bool HasSplinterVariations
	{
		get
		{
			return baseAmountSplinters > 1;
		}
	}

	public Vector2 SplinterVariationLimits { get; set; }

	public Vector2 HorizontalForceLimits { get; private set; }

	public Vector2 VerticalForceLimits { get; private set; }

	public Vector2 TorqueLimits { get; private set; }

	public Vector2 RandomSplinterSpawnRotationLimits { get; private set; }

	public PartsSpawnPattern partsSpawnPattern { get; private set; }

	public int OverwritingPhysicsLayerId { get; set; }

	public bool RandomGravity { get; private set; }

	public float ExtraVelocityFactor { get; private set; }

	public ExplodingPartsType(string baseSplinterPath, bool hasSDVersion, int amountSplinters, Vector2 splinterVariationLimits, Vector2 horizontalForceLimits, Vector2 verticalForceLimits, Vector2 torqueLimits, Vector2 randomSplinterSpawnRotationLimits, PartsSpawnPattern partsSpawnPattern, bool randomGravity = false, float extraVelocityFactor = 1f)
	{
		BaseSplinterPath = baseSplinterPath;
		HasSDVersion = hasSDVersion;
		baseAmountSplinters = amountSplinters;
		SplinterVariationLimits = splinterVariationLimits;
		HorizontalForceLimits = horizontalForceLimits;
		VerticalForceLimits = verticalForceLimits;
		TorqueLimits = torqueLimits;
		RandomSplinterSpawnRotationLimits = randomSplinterSpawnRotationLimits;
		this.partsSpawnPattern = partsSpawnPattern;
		OverwritingPhysicsLayerId = -1;
		RandomGravity = randomGravity;
		ExtraVelocityFactor = extraVelocityFactor;
	}

	public void SpawnParts(Vector3 position, Vector2 objectSize, GameObject parentObject, Vector2 extraVelocity)
	{
		Vector3 bottomYPos = position - new Vector3(0f, objectSize.y * 0.5f, 0f);
		for (int i = 0; i < AmountSplinters; i++)
		{
			string suffix = (HasSplinterVariations ? UnityEngine.Random.Range((int)SplinterVariationLimits.x, (int)SplinterVariationLimits.y + 1).ToString() : string.Empty);
			string text = SplinterPath + suffix;
			UnityEngine.Object loaded = Resources.Load(text);
			if (loaded == null && HasSDVersion)
			{
				loaded = Resources.Load(BaseSplinterPath + suffix);
			}
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(loaded, GetNextPartPosition(partsSpawnPattern, i, AmountSplinters, position, objectSize, bottomYPos), Quaternion.Euler(new Vector3(0f, 0f, UnityEngine.Random.Range((int)RandomSplinterSpawnRotationLimits.x, (int)RandomSplinterSpawnRotationLimits.y))));
			if (parentObject != null && partsSpawnPattern == PartsSpawnPattern.PUZZLED)
			{
				gameObject.transform.localScale = parentObject.transform.localScale;
			}
			if (gameObject.GetComponent<Rigidbody2D>() != null)
			{
				gameObject.GetComponent<Rigidbody2D>().velocity = new Vector2(UnityEngine.Random.Range(HorizontalForceLimits.x, HorizontalForceLimits.y), UnityEngine.Random.Range(VerticalForceLimits.x, VerticalForceLimits.y)) + ExtraVelocityFactor * extraVelocity;
				gameObject.GetComponent<Rigidbody2D>().AddTorque(UnityEngine.Random.Range(TorqueLimits.x, TorqueLimits.y));
			}
			if (RandomGravity)
			{
				Rigidbody2D[] componentsInChildren = gameObject.GetComponentsInChildren<Rigidbody2D>();
				foreach (Rigidbody2D rigidbody2D in componentsInChildren)
				{
					rigidbody2D.gravityScale += UnityEngine.Random.Range(-0.5f, 0.5f);
					rigidbody2D.GetComponent<Rigidbody2D>().velocity = new Vector2(UnityEngine.Random.Range(HorizontalForceLimits.x, HorizontalForceLimits.y), UnityEngine.Random.Range(VerticalForceLimits.x, VerticalForceLimits.y)) + ExtraVelocityFactor * extraVelocity;
					rigidbody2D.GetComponent<Rigidbody2D>().AddTorque(UnityEngine.Random.Range(TorqueLimits.x, TorqueLimits.y));
				}
			}
			if (OverwritingPhysicsLayerId >= 0)
			{
				gameObject.layer = OverwritingPhysicsLayerId;
			}
			UnityEngine.Object.Destroy(gameObject, Quality.RandomDestructablePartsCleanTime);
		}
	}

	public void Preload()
	{
		if (HasSplinterVariations)
		{
			for (int i = (int)SplinterVariationLimits.x; i < (int)SplinterVariationLimits.y; i++)
			{
				Resources.Load(BaseSplinterPath + i);
			}
		}
		else
		{
			Resources.Load(BaseSplinterPath);
		}
	}

	private Vector3 GetNextPartPosition(PartsSpawnPattern pattern, int currentIndex, int amountParts, Vector3 position, Vector2 objectSize, Vector3 bottomYPos)
	{
		Vector3 result = Vector3.zero;
		switch (pattern)
		{
		case PartsSpawnPattern.VERTICAL_LINE:
		{
			float num2 = objectSize.y / (float)amountParts;
			result = bottomYPos + new Vector3(0f, num2 * (float)currentIndex, 0f);
			break;
		}
		case PartsSpawnPattern.HORIZONTAL_LINE:
		{
			float num = objectSize.x / (float)amountParts;
			result = position - new Vector3(objectSize.x / 2f, 0f, 0f) + new Vector3(num * (float)currentIndex, 0f, 0f);
			break;
		}
		case PartsSpawnPattern.CIRCLE:
		{
			float f = 360f / (float)amountParts * (float)currentIndex * ((float)Math.PI / 180f);
			Vector3 vector = new Vector3(Mathf.Sin(f), Mathf.Cos(f), 0f);
			result = position + vector * objectSize.y * 0.5f;
			break;
		}
		case PartsSpawnPattern.PUZZLED:
			result = position;
			break;
		}
		return result;
	}
}
