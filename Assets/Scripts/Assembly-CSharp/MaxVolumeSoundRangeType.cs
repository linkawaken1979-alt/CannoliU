using UnityEngine;

public class MaxVolumeSoundRangeType : SoundRangeType
{
	public override float GetDistanceFactor(Vector2 position)
	{
		return 1f;
	}

	public override bool IsInsideRange(Vector2 position, float extraRangeToCheck)
	{
		return true;
	}
}
