using UnityEngine;

public class OffsetSoundRangeType : SoundRangeType
{
	private Vector2 maxVolumeRange;

	private Vector2 targetOffset;

	private AdvancedFixedRange fadingRange;

	public OffsetSoundRangeType(Vector2 maxVolumeRange, Vector2 fadingRange, Vector2 targetOffset)
	{
		this.maxVolumeRange = maxVolumeRange;
		this.targetOffset = targetOffset;
		this.fadingRange = new AdvancedFixedRange(fadingRange.x, fadingRange.x, fadingRange.y, fadingRange.y);
	}

	public override float GetDistanceFactor(Vector2 position)
	{
		Vector2 position2 = position + targetOffset;
		return GetCameraViewDistanceFactor(position2, fadingRange, maxVolumeRange);
	}

	public override bool IsInsideRange(Vector2 position, float extraRangeToCheck)
	{
		Vector2 position2 = position + targetOffset;
		return IsInsideCameraViewRange(extraRange: new Vector2(targetOffset.x + extraRangeToCheck, targetOffset.y + extraRangeToCheck), position: position2, advancedFixedRange: fadingRange);
	}
}
