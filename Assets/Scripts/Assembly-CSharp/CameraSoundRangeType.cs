using UnityEngine;

public class CameraSoundRangeType : SoundRangeType
{
	private AdvancedFixedRange fadingRange;

	public CameraSoundRangeType(Vector2 cameraFadingRange)
	{
		fadingRange = new AdvancedFixedRange(cameraFadingRange.x, cameraFadingRange.x, cameraFadingRange.y, cameraFadingRange.y);
	}

	public override float GetDistanceFactor(Vector2 position)
	{
		return GetCameraViewDistanceFactor(position, fadingRange);
	}

	public override bool IsInsideRange(Vector2 position, float extraRangeToCheck)
	{
		return IsInsideCameraViewRange(position, fadingRange, new Vector2(extraRangeToCheck, extraRangeToCheck));
	}
}
