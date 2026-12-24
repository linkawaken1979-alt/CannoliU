using System;
using UnityEngine;

public class ProjectileLaunchType
{
	public class SingleLaunchPattern
	{
		public Vector2 AngleOffsetLimits { get; private set; }

		public float LaunchAngle
		{
			get
			{
				return UnityEngine.Random.Range(AngleOffsetLimits.x, AngleOffsetLimits.y);
			}
		}

		public SingleLaunchPattern(Vector2 angleOffsetLimits)
		{
			AngleOffsetLimits = angleOffsetLimits;
		}
	}

	public SingleLaunchPattern[] LaunchPatterns { get; private set; }

	public ProjectileType ProjectileType { get; private set; }

	public bool FollowWeaponAngle { get; private set; }

	public int ProjectileCount
	{
		get
		{
			return LaunchPatterns.Length;
		}
	}

	public ProjectileLaunchType(ProjectileType projectileType, SingleLaunchPattern[] launchPatterns, bool followWeaponAngle)
	{
		ProjectileType = projectileType;
		LaunchPatterns = launchPatterns;
		FollowWeaponAngle = followWeaponAngle;
	}

	public Vector2 GetLaunchVelocity(float extraVelocityFactor)
	{
		if (LaunchPatterns != null)
		{
			SingleLaunchPattern singleLaunchPattern = LaunchPatterns[0];
			float launchAngle = singleLaunchPattern.LaunchAngle;
			if (launchAngle != 0f)
			{
				float num = ProjectileType.TravelVelocityLimits.y + extraVelocityFactor * ProjectileType.ExtraLaunchVelocity;
				launchAngle *= (float)Math.PI / 180f;
				return new Vector2(num * Mathf.Cos(launchAngle), num * Mathf.Sin(launchAngle));
			}
			Vector2 travelVelocityLimits = ProjectileType.TravelVelocityLimits;
			return new Vector2((travelVelocityLimits.x + travelVelocityLimits.y) / 2f + extraVelocityFactor * ProjectileType.ExtraLaunchVelocity, 0f);
		}
		return new Vector2(0f, 0f);
	}

	public float GetLifeTime(float extraVelocityFactor)
	{
		return ProjectileType.LifeTime + extraVelocityFactor * ProjectileType.ExtraLaunchLifeTime;
	}
}
