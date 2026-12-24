using UnityEngine;

public class FixedSoundRangeType : SoundRangeType
{
	protected Vector2 maxVolumeRange;

	protected AdvancedFixedRange fadingRange;

	public FixedSoundRangeType(Vector2 maxVolumeRange, AdvancedFixedRange fadingRange)
	{
		this.maxVolumeRange = maxVolumeRange;
		this.fadingRange = fadingRange;
	}

	public override float GetDistanceFactor(Vector2 position)
	{
		return GetCameraDistanceFactor(position, fadingRange, maxVolumeRange);
	}

	public override bool IsInsideRange(Vector2 position, float extraRangeToCheck)
	{
		return IsInsideCameraRange(extraRange: new Vector2(maxVolumeRange.x + extraRangeToCheck, maxVolumeRange.y + extraRangeToCheck), position: position, fadingRange: fadingRange);
	}
}
