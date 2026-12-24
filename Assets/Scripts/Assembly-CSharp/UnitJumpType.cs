using UnityEngine;

public class UnitJumpType
{
	public float JumpVelocity { get; private set; }

	public float JumpHeight { get; private set; }

	public float JumpTime { get; private set; }

	public SoundType JumpSoundType { get; private set; }

	public SoundType LandSoundType { get; private set; }

	public UnitJumpType(float jumpVelocity, SoundType landSoundType, SoundType jumpSoundType)
	{
		JumpVelocity = jumpVelocity;
		LandSoundType = landSoundType;
		JumpSoundType = jumpSoundType;
		CalculateJumpHeight();
	}

	private void CalculateJumpHeight()
	{
		float num = 0f - Physics2D.gravity.y;
		float fixedDeltaTime = Time.fixedDeltaTime;
		float jumpVelocity = JumpVelocity;
		JumpHeight = jumpVelocity / 2f * (jumpVelocity / num - fixedDeltaTime);
		JumpTime = 2f * jumpVelocity / num;
	}

	public bool CanMakePreciseJump(Vector2 start, Vector2 end, float startSpeed, float moveVelocity, float airControl, float maxSpeed, float fallSpeedFactor, out float preciseStartVelocity)
	{
		if (start.x > end.x)
		{
			float x = end.x;
			end.x = start.x;
			start.x = x;
			startSpeed *= -1f;
		}
		float accelerationPerSecond = moveVelocity * airControl;
		float fixedDeltaTime = Time.fixedDeltaTime;
		float num = Misc.TimeToReachDistance(end.x - start.x, startSpeed, maxSpeed, accelerationPerSecond, fixedDeltaTime);
		float num2 = fallSpeedFactor * Physics2D.gravity.y;
		float num3 = end.y - start.y;
		preciseStartVelocity = num3 / num - 0.5f * num2 * (num + fixedDeltaTime) + 0.1f;
		float num4 = preciseStartVelocity / (0f - num2);
		if (num4 > num)
		{
			preciseStartVelocity = Misc.VelocityRequiredToJump(num3, num2, fixedDeltaTime);
			if (preciseStartVelocity > JumpVelocity)
			{
				return false;
			}
			preciseStartVelocity = Mathf.Min(preciseStartVelocity + 0.2f, JumpVelocity);
			return true;
		}
		return preciseStartVelocity <= JumpVelocity;
	}
}
