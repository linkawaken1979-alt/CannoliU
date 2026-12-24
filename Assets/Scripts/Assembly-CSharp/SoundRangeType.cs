using UnityEngine;

public abstract class SoundRangeType
{
	public abstract float GetDistanceFactor(Vector2 position);

	public abstract bool IsInsideRange(Vector2 position, float extraRangeToCheck);

	protected bool IsInsideCameraRange(Vector2 position, AdvancedFixedRange fadingRange, Vector2 extraRange)
	{
		return CameraBehaviour.Instance.IsInsideCameraRange(position, fadingRange, extraRange);
	}

	protected bool IsInsideCameraViewRange(Vector2 position, AdvancedFixedRange advancedFixedRange, Vector2 extraRange)
	{
		return CameraBehaviour.Instance.IsInsideCameraViewRange(position, advancedFixedRange, extraRange);
	}

	protected float GetCameraViewDistanceFactor(Vector2 position, AdvancedFixedRange fadingRange)
	{
		CameraBehaviour instance = CameraBehaviour.Instance;
		float cameraFadingFactor = GetCameraFadingFactor(instance.DistanceToMainCameraView(position), fadingRange);
		if (instance.HasExtraCamera() && cameraFadingFactor < 0.15f)
		{
			return Mathf.Max(cameraFadingFactor, 0.15f * GetCameraFadingFactor(instance.DistanceToExtraCameraView(position), fadingRange));
		}
		return cameraFadingFactor;
	}

	protected float GetCameraViewDistanceFactor(Vector2 position, AdvancedFixedRange fadingRange, Vector2 maxSoundRange)
	{
		CameraBehaviour instance = CameraBehaviour.Instance;
		float cameraFadingFactor = GetCameraFadingFactor(instance.DistanceToMainCameraView(position, maxSoundRange), fadingRange);
		if (instance.HasExtraCamera() && cameraFadingFactor < 0.15f)
		{
			return Mathf.Max(cameraFadingFactor, 0.15f * GetCameraFadingFactor(instance.DistanceToExtraCameraView(position, maxSoundRange), fadingRange));
		}
		return cameraFadingFactor;
	}

	protected float GetCameraDistanceFactor(Vector2 position, AdvancedFixedRange fadingRange, Vector2 maxVolumeRange)
	{
		CameraBehaviour instance = CameraBehaviour.Instance;
		float cameraFadingFactor = GetCameraFadingFactor(instance.DistanceToMainCamera(position, maxVolumeRange), fadingRange);
		if (instance.HasExtraCamera() && cameraFadingFactor < 0.15f)
		{
			return Mathf.Max(cameraFadingFactor, 0.15f * GetCameraFadingFactor(instance.DistanceToExtraCamera(position, maxVolumeRange), fadingRange));
		}
		return cameraFadingFactor;
	}

	private float GetCameraFadingFactor(Vector2 distance, AdvancedFixedRange fadingRange)
	{
		float num = 1f;
		if (distance.x > 0f)
		{
			if (distance.x >= fadingRange.left)
			{
				return 0f;
			}
			num = (fadingRange.left - distance.x) / fadingRange.left;
		}
		else if (distance.x < 0f)
		{
			if (0f - distance.x >= fadingRange.right)
			{
				return 0f;
			}
			num = (fadingRange.right + distance.x) / fadingRange.right;
		}
		if (distance.y > 0f)
		{
			if (distance.y >= fadingRange.down)
			{
				return 0f;
			}
			num *= (fadingRange.down - distance.y) / fadingRange.down;
		}
		else if (distance.y < 0f)
		{
			if (0f - distance.y >= fadingRange.up)
			{
				return 0f;
			}
			num *= (fadingRange.up + distance.y) / fadingRange.up;
		}
		return num;
	}

	private bool IsInBox(Vector2 distanceBetween, Vector2 maxVolumeRange)
	{
		return distanceBetween.x <= maxVolumeRange.x && distanceBetween.y <= maxVolumeRange.y;
	}

	private float CalculateBoxFadingVolume(Vector2 distanceBetween, Vector2 position, Vector2 camCenterPos, Vector2 maxVolumeRange, AdvancedFixedRange fadingRange)
	{
		Vector2 distanceToSound = distanceBetween - maxVolumeRange;
		distanceToSound.x = Mathf.Max(0f, distanceToSound.x);
		distanceToSound.y = Mathf.Max(0f, distanceToSound.y);
		float num = 0f;
		Vector2 rangeOfSound = default(Vector2);
		if (camCenterPos.x < position.x)
		{
			rangeOfSound.x = fadingRange.left;
		}
		else
		{
			rangeOfSound.x = fadingRange.right;
		}
		if (camCenterPos.y > position.y)
		{
			rangeOfSound.y = fadingRange.up;
		}
		else
		{
			rangeOfSound.y = fadingRange.down;
		}
		if (rangeOfSound.x < 0.05f)
		{
			rangeOfSound.x = 0.05f;
		}
		if (rangeOfSound.y < 0.05f)
		{
			rangeOfSound.y = 0.05f;
		}
		return CalcVolume(rangeOfSound, distanceToSound);
	}

	private float CalcVolume(Vector2 rangeOfSound, Vector2 distanceToSound)
	{
		return Mathf.Clamp(rangeOfSound.x - distanceToSound.x, 0f, rangeOfSound.x) / rangeOfSound.x * (Mathf.Clamp(rangeOfSound.y - distanceToSound.y, 0f, rangeOfSound.y) / rangeOfSound.y);
	}
}
