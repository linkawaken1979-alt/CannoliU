using System.Collections.Generic;
using UnityEngine;

public class AIController : UnitController
{
	private class Danger
	{
		public Vector2 Position { get; private set; }

		public float Range { get; private set; }

		public float StartTime { get; private set; }

		public bool InstantAlert { get; private set; }

		public float TimePassedSinceAlert
		{
			get
			{
				return Time.timeSinceLevelLoad - AlertCreatedTime;
			}
		}

		public float AlertCreatedTime { get; private set; }

		public float TimeUntilStart
		{
			get
			{
				return StartTime - Time.timeSinceLevelLoad;
			}
		}

		public float StopTime { get; private set; }

		public float TimeUntilStop
		{
			get
			{
				return StopTime - Time.timeSinceLevelLoad;
			}
		}

		public Object source { get; private set; }

		public Danger(Vector2 position, float range, float timeUntilStart, float duration, bool instantAlert, Object source)
		{
			Position = position;
			Range = range;
			AlertCreatedTime = Time.timeSinceLevelLoad;
			StartTime = Time.timeSinceLevelLoad + timeUntilStart;
			StopTime = StartTime + duration;
			InstantAlert = instantAlert;
			this.source = source;
		}

		public override string ToString()
		{
			return string.Format("[Danger: Position={0}, Range={1}, StartTime={2}, InstantAlert={3}, TimePassedSinceAlert={4}, AlertCreatedTime={5}, TimeUntilStart={6}, StopTime={7}, TimeUntilStop={8}, source={9}]", Position, Range, StartTime, InstantAlert, TimePassedSinceAlert, AlertCreatedTime, TimeUntilStart, StopTime, TimeUntilStop, source);
		}
	}

	private const float TIME_BETWEEN_ENEMY_SEARCHES = 0.5f;

	private const float TIME_BETWEEN_PROJECTILE_SEARCHES = 0.25f;

	private const float MIN_TIME_WHEN_WANDERING_BETWEEN_MOVEMENT_SWITCHES = 2f;

	private const float MAX_TIME_WHEN_WANDERING_BETWEEN_MOVEMENT_SWITCHES = 5f;

	private const float TIME_WHEN_GOING_FOR_TARGET_BETWEEN_MOVEMENT_SWITCHES = 1f;

	private const float TIME_BETWEEN_TELEPORTS = 0.5f;

	protected List<LevelPath> pathsToFollow = new List<LevelPath>();

	private LevelPath lastStartPath;

	private LevelPath lastGoalPath;

	protected int pathIndex;

	protected float lastEnemySearch;

	protected float lastProjectileSearch = -0.05f;

	private float nextRoamingMovementSwitch;

	private float nextGoingForTargetMovementSwitch;

	private Vector2 jumpTarget = Vector2.zero;

	private float timeUntilAttack;

	private Vector2 jumpVelocity;

	private float jumpHorizontalVelocity;

	private bool hasJumpTarget;

	private static List<Danger> dangers = new List<Danger>();

	private float lastAttackStart = float.NegativeInfinity;

	private float lastTeleportAttempt = float.NegativeInfinity;

	protected virtual float ReflexTimeAfterActivation
	{
		get
		{
			return 0.4f;
		}
	}

	protected virtual float ReflexTimeFromAllyBeforeDetonation
	{
		get
		{
			return 1f;
		}
	}

	protected virtual float ReflexTimeBeforeDetonation
	{
		get
		{
			return 0.4f;
		}
	}

	protected float MoveToTargetPointRemainingTime { get; private set; }

	protected Vector2 TargetPoint { get; private set; }

	protected LevelPath TargetPath { get; private set; }

	public AIController()
	{
		base.EventControlledUnitChanged += OnControlledUnitChange;
		base.WantToAscend = true;
	}

	public static void WarnForDanger(Vector2 position, float range, float timeUntilStart, float duration, bool instantAlert, Object source)
	{
		dangers.Add(new Danger(position, range, timeUntilStart, duration, instantAlert, source));
	}

	public static void ResetDangers()
	{
		dangers.Clear();
	}

	protected bool CanDoRoamingMovementSwitch()
	{
		return Time.timeSinceLevelLoad >= nextRoamingMovementSwitch && controlledUnit.CanFlipNow();
	}

	protected bool CanDoGoingForTargetMovementSwitch()
	{
		return Time.timeSinceLevelLoad >= nextGoingForTargetMovementSwitch && controlledUnit.CanFlipNow();
	}

	protected bool CanDoEnemySearch()
	{
		return Time.timeSinceLevelLoad - lastEnemySearch >= 0.5f;
	}

	protected bool CanDoProjectileSearch()
	{
		return Time.timeSinceLevelLoad - lastProjectileSearch >= 0.25f;
	}

	protected void HasDoneMovementSwitch()
	{
		DelayNextMovementSwitch();
	}

	protected void SwitchMovement()
	{
		base.HorizontalMovement = ((!controlledUnit.FacingRight) ? 1f : (-1f));
		DelayNextMovementSwitch();
	}

	protected void ContinueMovement()
	{
		base.HorizontalMovement = ((!controlledUnit.FacingRight) ? (-1f) : 1f);
	}

	public void Init()
	{
		if (SearchTargetEnemy())
		{
			if (base.ControlledUnit.FacingRight != base.TargetEnemy.transform.position.x > base.ControlledUnit.transform.position.x)
			{
				base.ControlledUnit.Flip();
			}
		}
		else if (controlledUnit.UnitType.IsZombie && Random.value < 0.5f)
		{
			base.ControlledUnit.Flip();
		}
	}

	public bool SearchTargetEnemy()
	{
		if (controlledUnit != null)
		{
			lastEnemySearch = Time.timeSinceLevelLoad;
			int enemyLayerMask = controlledUnit.EnemyLayerMask;
			Vector2 vector = controlledUnit.transform.position;
			float num = -1f;
			Unit unit = null;
			for (int i = 0; i < 3; i++)
			{
				Vector2 vector2 = new Vector2(4f + (float)i * 5f, 3f + (float)i * 2f);
				int num2 = Physics2D.OverlapAreaNonAlloc(vector - vector2, vector + vector2, Master.colliderHits, enemyLayerMask);
				for (int j = 0; j < num2; j++)
				{
					Collider2D collider2D = Master.colliderHits[j];
					Unit component = collider2D.GetComponent<Unit>();
					if (component != null && component.IsAlive && component != controlledUnit)
					{
						Vector3 position = collider2D.transform.position;
						float num3 = Mathf.Abs(position.x - vector.x) + 0.8f * Mathf.Abs(position.y - position.y);
						if (num3 < num || unit == null)
						{
							unit = component;
							num = num3;
						}
					}
				}
				if (unit != null)
				{
					base.TargetEnemy = unit;
					return true;
				}
			}
			if (base.DefaultTargetEnemies != null)
			{
				for (int k = 0; k < base.DefaultTargetEnemies.Count; k++)
				{
					Unit unit2 = base.DefaultTargetEnemies[k];
					if (unit2 != null && unit2.IsAlive && unit2 != controlledUnit)
					{
						Vector3 position2 = unit2.transform.position;
						float num4 = Mathf.Abs(position2.x - vector.x) + 0.8f * Mathf.Abs(position2.y - position2.y);
						if (num4 < num || unit == null)
						{
							unit = unit2;
							num = num4;
						}
					}
				}
				if (unit != null)
				{
					base.TargetEnemy = unit;
					return true;
				}
			}
		}
		return false;
	}

	protected Unit GetRandomDefaultTargetEnemy()
	{
		if (base.DefaultTargetEnemies != null)
		{
			Unit result = null;
			int num = 0;
			for (int i = 0; i < base.DefaultTargetEnemies.Count; i++)
			{
				Unit unit = base.DefaultTargetEnemies[i];
				if (unit != null && unit.IsAlive)
				{
					num++;
					if (Random.Range(0, num) == 0)
					{
						result = unit;
					}
				}
			}
			return result;
		}
		return null;
	}

	protected bool RandomDefaultTargetEnemy()
	{
		if (base.DefaultTargetEnemies != null)
		{
			int num = 0;
			for (int i = 0; i < base.DefaultTargetEnemies.Count; i++)
			{
				Unit unit = base.DefaultTargetEnemies[i];
				if (unit != null && unit.IsAlive && unit != controlledUnit)
				{
					num++;
					if (Random.Range(0, num) == 0)
					{
						base.TargetEnemy = unit;
					}
				}
			}
			return (float)num > 0f;
		}
		return false;
	}

	protected bool SearchDangers(out Vector2 runToPlace, out float runToDuration)
	{
		if (controlledUnit != null)
		{
			lastProjectileSearch = Time.timeSinceLevelLoad;
			Vector3 position = controlledUnit.transform.position;
			Vector2 vector = position;
			float num = float.PositiveInfinity;
			Vector2 vector2 = new Vector2(0f, 0f);
			float num2 = 0f;
			for (int num3 = dangers.Count - 1; num3 >= 0; num3--)
			{
				Danger danger = dangers[num3];
				if (danger.TimeUntilStop <= 0f)
				{
					dangers.RemoveAt(num3);
				}
				else if ((danger.InstantAlert || danger.TimePassedSinceAlert >= ReflexTimeAfterActivation) && danger.TimeUntilStart <= ReflexTimeBeforeDetonation && (danger.Position - vector).sqrMagnitude < (danger.Range + 1.7f) * (danger.Range + 1.7f) && danger.Position.y <= controlledUnit.TopPosition.y + 0.3f)
				{
					float num4 = Mathf.Max(0f, danger.TimeUntilStart);
					float num5 = danger.TimeUntilStop - num4;
					if (num4 < num || (num4 == num && num5 < num2))
					{
						num = num4;
						num2 = num5;
						vector2 = danger.Position;
					}
				}
			}
			if (num > 0f)
			{
				int num6 = Physics2D.OverlapCircleNonAlloc(position, 5f, Master.colliderHits, 1 << Data.THROWABLE_PROJECTILES_LAYER);
				if (num6 > 0)
				{
					for (int i = 0; i < num6; i++)
					{
						Collider2D collider2D = Master.colliderHits[i];
						Projectile component = collider2D.GetComponent<Projectile>();
						if (!(component != null))
						{
							continue;
						}
						float num7 = component.TimePassedSinceLaunched();
						if (!(num7 >= ReflexTimeAfterActivation))
						{
							continue;
						}
						ExplosionEffectType explosionEffectType = component.ExplosionEffectType;
						if (explosionEffectType == null || controlledUnit.UnitType.IsInvulnerableToDamageType(explosionEffectType.DamageType))
						{
							continue;
						}
						float range = explosionEffectType.Range;
						if (!(range > 0f))
						{
							continue;
						}
						Projectile.ExplosionPrediction explosionPrediction = component.EstimatedExplosionPosition();
						if (explosionPrediction != null && explosionPrediction.WillExplode && explosionPrediction.TimeUnilExplosion <= ((component.SourceAllianceType != controlledUnit.UnitAllianceType) ? ReflexTimeBeforeDetonation : ReflexTimeFromAllyBeforeDetonation))
						{
							float sqrMagnitude = (explosionPrediction.Position - vector).sqrMagnitude;
							if (sqrMagnitude < (range + 1.7f) * (range + 1.7f) && explosionPrediction.TimeUnilExplosion < num)
							{
								num = explosionPrediction.TimeUnilExplosion;
								vector2 = explosionPrediction.Position;
							}
						}
					}
				}
			}
			if (!float.IsPositiveInfinity(num))
			{
				Vector2 vector3;
				if (Mathf.Abs(vector.x - vector2.x) < 0.2f)
				{
					if (base.TargetEnemy != null)
					{
						float num8 = base.TargetEnemy.transform.position.x - vector.x;
						vector3 = new Vector2((!(num8 > 0f)) ? 1f : (-1f), 0f);
					}
					else
					{
						vector3 = new Vector2((!(vector.x >= vector2.x)) ? (-1f) : 1f, 0f);
					}
				}
				else
				{
					vector3 = vector - vector2;
					vector3 /= Mathf.Abs(vector3.x);
				}
				runToDuration = num + num2 + 0.13f;
				runToPlace = vector + 1.5f * runToDuration * controlledUnit.UnitType.MaxSpeed * vector3;
				return true;
			}
		}
		runToPlace = new Vector2(0f, 0f);
		runToDuration = 0f;
		return false;
	}

	protected void JumpUpdate(float xDirection, Vector2 targetPoint)
	{
		base.WantToJump = false;
		LevelPath currentPath = controlledUnit.GetCurrentPath();
		if ((currentPath != null && currentPath.noJump) || !controlledUnit.CanJumpNow() || base.WantToAttack)
		{
			return;
		}
		if (controlledUnit.IsStuck())
		{
			base.WantToJump = true;
			base.JumpLaunchVelocityFactor = 1f;
			return;
		}
		UnitType unitType = controlledUnit.UnitType;
		int uNIT_OBSTACLE_LAYERMASK = Data.UNIT_OBSTACLE_LAYERMASK;
		Vector2 direction = new Vector2(xDirection, 0f);
		Vector2 vector = controlledUnit.BottomPosition;
		float time = unitType.JumpTime / 2f;
		float accelerationPerSecond = unitType.AirControl * unitType.MoveVelocity;
		bool flag = xDirection > 0f;
		float a = Mathf.Max(0f, Misc.TraveledDistance(((!flag) ? (-1f) : 1f) * controlledUnit.Velocity.x, unitType.MaxSpeed, accelerationPerSecond, time));
		float num = Mathf.Min(a, (targetPoint - vector).magnitude);
		float num2 = controlledUnit.Width / 2f;
		float num3 = 1.82f * num2;
		RaycastHit2D raycastHit2D = Physics2D.Raycast(vector + new Vector2(0f, num3), direction, num, uNIT_OBSTACLE_LAYERMASK);
		bool flag2 = (bool)raycastHit2D && Vector2.Angle(Vector2.up, raycastHit2D.normal) > 52.1f;
		if (flag2)
		{
			num = Mathf.Min(num, Mathf.Abs(raycastHit2D.point.x - vector.x));
			float num4 = num;
			Vector2 cHARACTER_SLOPE_POINT = Data.CHARACTER_SLOPE_POINT;
			float num5 = (num4 - num2 * cHARACTER_SLOPE_POINT.x) * Data.CHARACTER_MAX_SLOPE;
			Vector2 cHARACTER_SLOPE_POINT2 = Data.CHARACTER_SLOPE_POINT;
			if (!(num5 < num3 - num2 * cHARACTER_SLOPE_POINT2.y))
			{
				int layerMask = uNIT_OBSTACLE_LAYERMASK | (1 << Data.WORLD_ONE_WAY_LAYER);
				float num6 = num3 / 2f;
				float num7 = num - (num3 - num6) / Data.CHARACTER_MAX_SLOPE;
				if (num7 > 0f && (bool)Physics2D.Raycast(vector + new Vector2(0f, num6), direction, num7, layerMask))
				{
					flag2 = false;
				}
			}
		}
		if (!flag2)
		{
			return;
		}
		float jumpHeight = unitType.JumpHeight;
		if ((bool)Physics2D.Raycast(vector + new Vector2((num + controlledUnit.Width * 0.5f) * xDirection, jumpHeight), direction, num + controlledUnit.Width / 2f, uNIT_OBSTACLE_LAYERMASK))
		{
			return;
		}
		base.WantToJump = true;
		raycastHit2D = Physics2D.Raycast(vector + new Vector2(xDirection * (num + controlledUnit.Width * 0.5f), jumpHeight), new Vector2(0f, -1f), jumpHeight, uNIT_OBSTACLE_LAYERMASK);
		if ((bool)raycastHit2D)
		{
			float preciseStartVelocity;
			if (unitType.CanMakePreciseJump(controlledUnit.BottomPosition, raycastHit2D.point, controlledUnit.Velocity.x, out preciseStartVelocity))
			{
				preciseStartVelocity = Mathf.Min(preciseStartVelocity + Random.Range(0.2f, 0.5f), unitType.JumpVelocity);
				base.JumpLaunchVelocityFactor = preciseStartVelocity / unitType.JumpVelocity;
			}
			else
			{
				base.JumpLaunchVelocityFactor = 1f;
			}
		}
		else
		{
			base.JumpLaunchVelocityFactor = 1f;
		}
	}

	public override void ResetPathing()
	{
		pathsToFollow = null;
		pathIndex = 0;
		lastStartPath = null;
		lastGoalPath = null;
	}

	protected bool HasPath()
	{
		return pathsToFollow != null;
	}

	protected void CalculatePath()
	{
		if (base.TargetEnemy != null)
		{
			CalculatePath(base.TargetEnemy.GetCurrentPath(), base.TargetEnemy.BottomPosition);
		}
	}

	protected bool WillEncounterDangersOnPath(float timeAhead)
	{
		Vector2 vector = controlledUnit.BottomPosition;
		Vector2 vector2 = FuturePathPosition(timeAhead);
		float x;
		float x2;
		if (vector.x < vector2.x)
		{
			x = vector.x;
			x2 = vector2.x;
		}
		else
		{
			x = vector2.x;
			x2 = vector.x;
		}
		float y;
		float y2;
		if (vector.y < vector2.y)
		{
			y = vector.y;
			y2 = vector2.y;
		}
		else
		{
			y = vector2.y;
			y2 = vector.y;
		}
		for (int i = 0; i < dangers.Count; i++)
		{
			Danger danger = dangers[i];
			float magnitude = (danger.Position - vector2).magnitude;
			if (magnitude < danger.Range + 1.7f && danger.TimeUntilStop >= timeAhead / 4f)
			{
				return true;
			}
		}
		float num = 5f;
		int num2 = Physics2D.OverlapAreaNonAlloc(new Vector2(x - num, y - num), new Vector2(x2 + num, y2 + num), Master.colliderHits, 1 << Data.THROWABLE_PROJECTILES_LAYER);
		for (int j = 0; j < num2; j++)
		{
			Collider2D collider2D = Master.colliderHits[j];
			Projectile component = collider2D.GetComponent<Projectile>();
			if (!(component != null) || controlledUnit != component.WeaponHolder)
			{
				continue;
			}
			Projectile.ExplosionPrediction explosionPrediction = component.EstimatedExplosionPosition();
			if (explosionPrediction != null && explosionPrediction.WillExplode)
			{
				float magnitude2 = (explosionPrediction.Position - vector2).magnitude;
				if (magnitude2 < component.ExplosionRange + 1.7f && explosionPrediction.TimeUnilExplosion >= timeAhead / 4f)
				{
					return true;
				}
			}
		}
		return false;
	}

	protected Vector2 FuturePathPosition(float timeAhead)
	{
		Vector2 vector = controlledUnit.BottomPosition;
		if (pathsToFollow == null)
		{
			return vector;
		}
		int i = pathIndex;
		float maxSpeed = controlledUnit.UnitType.MaxSpeed;
		float num = timeAhead;
		for (; i < pathsToFollow.Count; i++)
		{
			LevelPath levelPath = pathsToFollow[i];
			Vector2 centerFloor = levelPath.destination.CenterFloor;
			float num2 = (vector - centerFloor).magnitude / maxSpeed;
			if (num2 <= num)
			{
				num -= timeUntilAttack;
				vector = centerFloor;
				continue;
			}
			float num3 = num / num2;
			return vector * (1f - num3) + num3 * centerFloor;
		}
		return vector;
	}

	protected float PathDistance(Vector2 preciseTarget)
	{
		float num = 0f;
		if (pathsToFollow != null)
		{
			Vector2 vector = controlledUnit.BottomPosition;
			for (int i = pathIndex; i < pathsToFollow.Count - 1; i++)
			{
				LevelPath levelPath = pathsToFollow[i];
				num = ((i != pathIndex) ? (num + levelPath.Distance) : (num + (vector - levelPath.destination.CenterFloor).magnitude));
				vector = levelPath.destination.CenterFloor;
			}
			num += (vector - preciseTarget).magnitude;
		}
		return num;
	}

	protected void CalculatePath(LevelPath goal, Vector2 preciseGoal)
	{
		LevelPath currentPath = controlledUnit.GetCurrentPath();
		LevelPath levelPath = ((pathsToFollow == null || pathIndex >= pathsToFollow.Count) ? lastStartPath : pathsToFollow[pathIndex]);
		LevelPath levelPath2 = ((pathsToFollow == null || 0 >= pathsToFollow.Count) ? lastGoalPath : pathsToFollow[pathsToFollow.Count - 1]);
		if ((currentPath != levelPath && currentPath.Inverse != levelPath) || (goal != levelPath2 && goal.Inverse != levelPath2))
		{
			UnitType unitType = controlledUnit.UnitType;
			List<LevelPath> path = PathManager.GetPath(currentPath, goal, controlledUnit.BottomPosition, preciseGoal, unitType.MoveVelocity * unitType.AirControl, unitType.MaxSpeed, unitType.JumpVelocity, unitType.FallSpeedFactor, false);
			ChangePathsToFollow(path, currentPath, goal);
		}
	}

	private void ChangePathsToFollow(List<LevelPath> newPaths, LevelPath start, LevelPath goal)
	{
		lastStartPath = start;
		lastGoalPath = goal;
		pathIndex = 0;
		pathsToFollow = newPaths;
	}

	protected void Flip()
	{
		base.WantToFlip = true;
		base.HorizontalMovement = 0f;
		DelayNextMovementSwitch();
	}

	protected void DelayNextMovementSwitch()
	{
		nextRoamingMovementSwitch = Time.timeSinceLevelLoad + Random.Range(2f, 5f);
		nextGoingForTargetMovementSwitch = Time.timeSinceLevelLoad + 1f;
	}

	protected void FollowFinalPath(ref LevelPath path, Vector2 target)
	{
		if (FollowPlan())
		{
			return;
		}
		Vector2 vector = controlledUnit.BottomPosition;
		if (path.GoRight && target.x < vector.x)
		{
			if (!path.noReturn)
			{
				path = path.Inverse;
			}
		}
		else if (!path.GoRight && target.x > vector.x && !path.noReturn)
		{
			path = path.Inverse;
		}
		if (controlledUnit.CanJumpNow())
		{
			if (path.noFloor)
			{
				float sqrMagnitude = (path.source.CenterFloor - target).sqrMagnitude;
				float sqrMagnitude2 = (path.destination.CenterFloor - target).sqrMagnitude;
				LevelPathHelper levelPathHelper = ((!(sqrMagnitude < sqrMagnitude2)) ? path.destination : path.source);
				sqrMagnitude = (path.source.CenterFloor - vector).sqrMagnitude;
				sqrMagnitude2 = (path.destination.CenterFloor - vector).sqrMagnitude;
				LevelPathHelper levelPathHelper2 = ((!(sqrMagnitude < sqrMagnitude2)) ? path.destination : path.source);
				if (levelPathHelper != levelPathHelper2)
				{
					float preciseStartVelocity;
					if (controlledUnit.CanMakePreciseJumpNow(levelPathHelper.CenterFloor, out preciseStartVelocity))
					{
						float num = controlledUnit.UnitType.JumpVelocity;
						preciseStartVelocity = Mathf.Min(num, preciseStartVelocity + 0.1f);
						NewJumpTarget(levelPathHelper.CenterFloor, preciseStartVelocity / num);
					}
				}
				else if (vector.x < levelPathHelper2.LeftFloor.x + 0.1f)
				{
					base.HorizontalMovement = 1f;
				}
				else if (vector.x > levelPathHelper2.RightFloor.x - 0.1f)
				{
					base.HorizontalMovement = -1f;
				}
			}
			else if (path.jumpAtEnd)
			{
				LevelPathHelper destination = path.destination;
				float width = controlledUnit.Width;
				float num2 = 1.82f * width / 2f;
				if (target.y > path.destination.CenterFloor.y - num2 && destination.LeftFloor.x - width < target.x && target.x < destination.RightFloor.x + width && (Mathf.Abs(vector.y - destination.CenterFloor.y) > num2 || destination.LeftFloor.x - width > vector.x || destination.RightFloor.x + width < vector.x) && controlledUnit.CanMakeJumpNow(destination.LeftFloor, destination.RightFloor, destination.OverShootLeft, destination.OverShootRight))
				{
					float num3 = ((!path.GoRight) ? Random.Range(0.5f, 0.8f) : Random.Range(0.2f, 0.5f));
					NewJumpTarget(destination.OverShootLeft * num3 + (1f - num3) * destination.OverShootRight, 1f);
				}
				if (!hasJumpTarget)
				{
					WalkBlindlyTowardsTargetBehaviour(target);
				}
			}
			else
			{
				WalkBlindlyTowardsTargetBehaviour(target);
			}
		}
		else
		{
			WalkBlindlyTowardsTargetBehaviour(target);
		}
		if (path.oneWayInfoToUse != null)
		{
			controlledUnit.UseOneWayCollider(path.oneWayInfoToUse);
		}
	}

	protected void FollowPath(LevelPath path)
	{
		base.HorizontalMovement = ((!(path.DestinationPosition.x > controlledUnit.transform.position.x)) ? (-1f) : 1f);
		base.WantToJump = false;
		if (controlledUnit.CanJumpNow() && (path.jumpAtEnd || (path.noFloor && !path.noJump)))
		{
			Vector2 vector = controlledUnit.BottomPosition;
			float width = controlledUnit.Width;
			float num = 1.82f * width / 2f;
			if (Mathf.Abs(vector.y - path.DestinationPosition.y) > num || Mathf.Abs(vector.x - path.DestinationPosition.x) > width)
			{
				LevelPathHelper destination = path.destination;
				if (controlledUnit.CanMakeJumpNow(destination.LeftFloor, destination.RightFloor, destination.OverShootLeft, destination.OverShootRight))
				{
					float num2 = ((!path.GoRight) ? Random.Range(0.5f, 0.8f) : Random.Range(0.2f, 0.5f));
					NewJumpTarget(destination.OverShootLeft * num2 + (1f - num2) * destination.OverShootRight, 1f);
				}
			}
		}
		if (path.oneWayInfoToUse != null)
		{
			controlledUnit.UseOneWayCollider(path.oneWayInfoToUse);
		}
	}

	protected bool FollowPath(Vector2 finalTarget)
	{
		if (FollowPlan())
		{
			return true;
		}
		if (pathsToFollow != null && pathIndex < pathsToFollow.Count)
		{
			LevelPath path = pathsToFollow[pathIndex];
			bool flag = pathIndex >= pathsToFollow.Count - 1;
			if (!flag)
			{
				if (HasReachedDestination(path))
				{
					pathIndex++;
					if (pathIndex < pathsToFollow.Count)
					{
						controlledUnit.SuggestToSetCurrentPathToSource(pathsToFollow[pathIndex]);
					}
					return FollowPath(finalTarget);
				}
				if (controlledUnit.IsAirborn(true))
				{
					Vector2 velocity = controlledUnit.Velocity;
					Vector2 vector = controlledUnit.BottomPosition;
					if (path.GoRight)
					{
						Vector2 overShootRight = path.destination.OverShootRight;
						overShootRight.x -= controlledUnit.Width / 2f;
						float num = Misc.FallTime(velocity.y, vector.y - overShootRight.y, controlledUnit.FallAcceleration(), Time.fixedDeltaTime);
						if (overShootRight.x - vector.x > velocity.x * num)
						{
							base.HorizontalMovement = 1f;
						}
						else
						{
							base.HorizontalMovement = -1f;
						}
					}
					else
					{
						Vector2 overShootRight = path.destination.OverShootLeft;
						overShootRight.x += controlledUnit.Width / 2f;
						float num = Misc.FallTime(velocity.y, vector.y - overShootRight.y, controlledUnit.FallAcceleration(), Time.fixedDeltaTime);
						if (vector.x - overShootRight.x > (0f - velocity.x) * num)
						{
							base.HorizontalMovement = -1f;
						}
						else
						{
							base.HorizontalMovement = 1f;
						}
					}
				}
				else
				{
					base.HorizontalMovement = ((!path.GoRight) ? (-1f) : 1f);
				}
			}
			base.WantToJump = false;
			if (!flag && (path.jumpAtEnd || (path.noFloor && !path.noJump)) && controlledUnit.CanJumpNow())
			{
				Vector2 vector2 = controlledUnit.BottomPosition;
				float num2 = controlledUnit.Width / 2f;
				if (Mathf.Abs(vector2.y - path.destination.CenterFloor.y) > 1.82f * num2 || vector2.x - num2 > path.destination.RightFloor.x + 0.1f || vector2.x + num2 < path.destination.LeftFloor.x - 0.1f)
				{
					LevelPathHelper destination = path.destination;
					float preciseStartVelocity;
					if (controlledUnit.CanMakePreciseJumpNow(destination.CenterFloor, out preciseStartVelocity) && preciseStartVelocity > 0f)
					{
						float num3 = ((!path.GoRight) ? Random.Range(0.5f, 0.8f) : Random.Range(0.2f, 0.5f));
						NewJumpTarget(destination.OverShootLeft * num3 + (1f - num3) * destination.OverShootRight, preciseStartVelocity / controlledUnit.UnitType.JumpVelocity);
					}
				}
			}
			else if (flag)
			{
				FollowFinalPath(ref path, finalTarget);
			}
			else
			{
				JumpUpdate(base.HorizontalMovement, path.destination.CenterFloor);
			}
			if (path.oneWayInfoToUse != null)
			{
				controlledUnit.UseOneWayCollider(path.oneWayInfoToUse);
			}
			return true;
		}
		return false;
	}

	protected void UsePathOneWayCollider()
	{
		if (pathsToFollow != null && pathIndex < pathsToFollow.Count)
		{
			LevelPath levelPath = pathsToFollow[pathIndex];
			if (levelPath.oneWayInfoToUse != null)
			{
				controlledUnit.UseOneWayCollider(levelPath.oneWayInfoToUse);
			}
		}
	}

	protected bool WillSwitchDirection()
	{
		if (base.WantToFlip)
		{
			return true;
		}
		if (!controlledUnit.IsAirborn(true) || controlledUnit.UnitType.AllowInstantAirFlip)
		{
			if (base.HorizontalMovement < 0f)
			{
				return controlledUnit.FacingRight;
			}
			if (base.HorizontalMovement > 0f)
			{
				return !controlledUnit.FacingRight;
			}
		}
		return false;
	}

	protected bool HasReachedDestination(LevelPath path)
	{
		return ((!path.GoRight) ? (controlledUnit.transform.position.x <= path.DestinationPosition.x) : (controlledUnit.transform.position.x >= path.DestinationPosition.x)) && (!path.RequiresJump(controlledUnit.UnitType.MaxSpeed) || !controlledUnit.IsAirborn(true));
	}

	private void OnControlledUnitChange(Unit oldControlledUnit, Unit newControlledUnit)
	{
		if (pathsToFollow != null)
		{
			pathsToFollow.Clear();
		}
	}

	protected void NewJumpTarget(Vector2 target, float jumpVelocityFactor)
	{
		base.WantToJump = true;
		hasJumpTarget = true;
		jumpTarget = target;
		base.JumpLaunchVelocityFactor = jumpVelocityFactor;
		GoToJumpTarget(true);
	}

	protected void NewJumpAttackTarget(Vector2 target, float jumpVelocity)
	{
		base.WantToJumpAttack = true;
		hasJumpTarget = true;
		jumpTarget = target;
		base.JumpLaunchVelocityFactor = jumpVelocity / controlledUnit.GetInventoryWeapon().WeaponType.JumpType.JumpVelocity;
		GoToJumpTarget(true);
	}

	protected bool FollowPlan()
	{
		return FollowPreAttackPlan() || FollowJumpTarget();
	}

	protected bool FollowJumpTarget()
	{
		if (hasJumpTarget)
		{
			hasJumpTarget = controlledUnit.IsAirborn(true);
			if (hasJumpTarget)
			{
				GoToJumpTarget(false);
			}
			else
			{
				Vector2 vector = controlledUnit.BottomPosition;
				if ((vector - jumpTarget).sqrMagnitude < 0.39999297f && pathsToFollow != null && pathIndex < pathsToFollow.Count)
				{
					int num = pathIndex;
					float num2 = pathsToFollow[pathIndex].SqrDistanceToPoint(vector);
					for (int i = pathIndex + 1; i < pathsToFollow.Count; i++)
					{
						LevelPath levelPath = pathsToFollow[i];
						float num3 = levelPath.SqrDistanceToPoint(vector);
						if (num3 <= num2)
						{
							num2 = num3;
							num = i;
						}
					}
					pathIndex = num;
				}
			}
		}
		return hasJumpTarget;
	}

	protected bool FollowPreAttackPlan()
	{
		if (controlledUnit.IsPreAttacking)
		{
			timeUntilAttack -= Time.deltaTime;
			if (timeUntilAttack <= 0f)
			{
				controlledUnit.SetHorizontalVelocity(jumpHorizontalVelocity);
				NewJumpAttackTarget(jumpTarget, jumpVelocity.y);
			}
			return true;
		}
		return false;
	}

	protected void GoToJumpTarget(bool startingToJump)
	{
		Vector2 vector = controlledUnit.BottomPosition;
		UnitType unitType = controlledUnit.UnitType;
		Vector2 velocity = controlledUnit.Velocity;
		float num = unitType.MoveVelocity;
		if (startingToJump)
		{
			velocity.y = unitType.JumpVelocity;
		}
		else
		{
			num *= unitType.AirControl;
		}
		float fixedDeltaTime = Time.fixedDeltaTime;
		float gravity = unitType.FallSpeedFactor * Physics2D.gravity.y;
		float heightDiff = vector.y - jumpTarget.y;
		float num2 = Misc.FallTime(velocity.y, heightDiff, gravity, fixedDeltaTime);
		if (num2 == 0f)
		{
			num2 = Misc.PeakTime(velocity.y, gravity);
		}
		if (num2 > 0f)
		{
			float num3 = (jumpTarget.x - vector.x) / num2;
			if (startingToJump)
			{
				base.HorizontalMovement = (num3 - velocity.x) / num / Time.deltaTime;
				if (base.HorizontalMovement * (jumpTarget.x - vector.x) < 0f)
				{
					if (jumpTarget.x > vector.x)
					{
						base.HorizontalMovement = 1f;
					}
					else
					{
						base.HorizontalMovement = -1f;
					}
				}
			}
			else
			{
				base.HorizontalMovement = (num3 - velocity.x) / Time.deltaTime / num;
			}
			base.HorizontalMovement = Mathf.Clamp(base.HorizontalMovement, -1f, 1f);
		}
		else if (jumpTarget.x > vector.x)
		{
			base.HorizontalMovement = 1f;
		}
		else
		{
			base.HorizontalMovement = -1f;
		}
	}

	protected void GoingForTargetBehaviour()
	{
		if (FollowPlan())
		{
			return;
		}
		CalculatePath();
		IWeaponAIInformation kickWeaponAIInformation = controlledUnit.KickWeaponAIInformation;
		IWeaponAIInformation weaponAIInformation = controlledUnit.WeaponAIInformation;
		base.WantToKick = kickWeaponAIInformation != null && kickWeaponAIInformation.WorthTryingToAttack(controlledUnit, base.TargetEnemy);
		if (base.WantToKick)
		{
			base.HorizontalMovement = 0f;
			base.WantToAttack = false;
		}
		else if (weaponAIInformation.WorthTryingToAttack(controlledUnit, base.TargetEnemy) && Time.timeSinceLevelLoad - lastAttackStart >= weaponAIInformation.CooldownTime)
		{
			if (weaponAIInformation.RequiresJump)
			{
				if (controlledUnit.CanJumpNow() && controlledUnit.CanPreAttackNow())
				{
					Vector2 target = base.TargetEnemy.BottomPosition;
					float num = Mathf.Sign(target.x - controlledUnit.transform.position.x);
					target.x += num;
					float preciseStartVelocity;
					if (controlledUnit.CanMakePreciseJumpAttackNow(target, true, out preciseStartVelocity))
					{
						timeUntilAttack = 0.5f;
						base.WantToPreAttack = true;
						jumpVelocity = new Vector2(controlledUnit.Velocity.x, preciseStartVelocity + 0.1f);
						UnitType changeUnitType = controlledUnit.WeaponAIInformation.ChangeUnitType;
						if (changeUnitType != null)
						{
							jumpHorizontalVelocity = num * changeUnitType.MaxSpeed;
						}
						jumpTarget = target;
						lastAttackStart = Time.timeSinceLevelLoad;
						return;
					}
				}
			}
			else
			{
				base.WantToAttack = true;
				lastAttackStart = Time.timeSinceLevelLoad;
				base.HorizontalMovement = 0f;
			}
		}
		if ((!base.WantToAttack || base.ControlledUnit.UnitType.CanMoveWhileAttacking) && !base.WantToKick)
		{
			if (FollowPath(base.TargetEnemy.BottomPosition))
			{
				return;
			}
			if (HasPath())
			{
				WalkBlindlyTowardsTargetBehaviour(base.TargetEnemy.transform.position);
			}
			else if (controlledUnit.UnitType.MoveVelocity == 0f)
			{
				if (controlledUnit.transform.position.x < base.TargetEnemy.transform.position.x != controlledUnit.FacingRight && CanDoGoingForTargetMovementSwitch())
				{
					Flip();
				}
			}
			else
			{
				RoamingBehaviour();
			}
		}
		else
		{
			UsePathOneWayCollider();
		}
	}

	protected void WalkBlindlyTowardsTargetBehaviour(Vector2 target)
	{
		float x = target.x;
		float x2 = controlledUnit.transform.position.x;
		float deadZone = controlledUnit.UnitType.DeadZone;
		if (x < x2 - deadZone)
		{
			base.HorizontalMovement = -1f;
			if (controlledUnit.UnitType.CanJump)
			{
				JumpUpdate(base.HorizontalMovement, target);
			}
		}
		else if (x > x2 + deadZone)
		{
			base.HorizontalMovement = 1f;
			if (controlledUnit.UnitType.CanJump)
			{
				JumpUpdate(base.HorizontalMovement, target);
			}
		}
		else if (x > x2 != controlledUnit.FacingRight)
		{
			if (CanDoGoingForTargetMovementSwitch())
			{
				Flip();
				return;
			}
			ContinueMovement();
			JumpUpdate(base.HorizontalMovement, target);
		}
		else
		{
			DelayNextMovementSwitch();
			ContinueMovement();
			JumpUpdate(base.HorizontalMovement, target);
		}
	}

	protected void TeleportCloserBehaviour()
	{
		if (controlledUnit.IsAirborn(false) && !controlledUnit.IsAirbornForDuration(4f))
		{
			return;
		}
		lastTeleportAttempt = Time.timeSinceLevelLoad;
		Vector2 vector = controlledUnit.BottomPosition;
		Vector2 vector2 = controlledUnit.TopPosition;
		float width = controlledUnit.Width;
		CameraBehaviour instance = CameraBehaviour.Instance;
		if (instance.IsPartiallyInView(new Vector2(vector2.x + width, vector2.y), new Vector2(vector.x - width, vector.y), true))
		{
			return;
		}
		bool flag = true;
		if (pathsToFollow == null || pathIndex >= pathsToFollow.Count)
		{
			LevelCheckpoint lastCheckpoint = LevelGameState.Instance.LastCheckpoint;
			if (lastCheckpoint != null)
			{
				Vector2 vector3 = lastCheckpoint.GetSpawnPosition(0);
				LevelPath closestPath = PathManager.GetClosestPath(vector3);
				UnitType unitType = base.ControlledUnit.UnitType;
				List<LevelPath> path = PathManager.GetPath(closestPath, TargetPath, vector3, TargetPoint, unitType.MoveVelocity * unitType.AirControl, unitType.MaxSpeed, unitType.JumpVelocity, unitType.FallSpeedFactor, false);
				if (path != null)
				{
					controlledUnit.SetBottomOnPosition(vector3, true);
					ChangePathsToFollow(path, closestPath, TargetPath);
					controlledUnit.SuggestToSetCurrentPathToSource(closestPath);
				}
				else
				{
					flag = false;
					controlledUnit.SetBottomOnPosition(TargetPoint, false);
				}
			}
			else
			{
				flag = false;
			}
		}
		if (!flag)
		{
			return;
		}
		int num = pathIndex;
		float num2 = (vector2.y - vector.y) / 2f;
		bool flag2 = true;
		float extraHalfWidth = (width * 2f + 0.1f) / 2f;
		float num3 = (num2 * 1.2f + 0.3f) / 2f;
		Vector2 vector4 = vector;
		vector4.y += num3;
		while (num < pathsToFollow.Count)
		{
			LevelPath levelPath = pathsToFollow[num];
			Vector2 vector5;
			if (flag2)
			{
				vector5 = vector4;
			}
			else
			{
				vector5 = levelPath.SourcePosition;
				vector5.y += num3;
			}
			Vector2 destinationPosition = levelPath.DestinationPosition;
			destinationPosition.y += num3;
			Vector2 position;
			if (instance.IntersectsWithLine(vector5, destinationPosition, num3, extraHalfWidth, out position))
			{
				if (levelPath.noFloor)
				{
					position = vector5;
				}
				if ((position - vector4).sqrMagnitude >= 1f)
				{
					position.y -= num2 / 2f;
					controlledUnit.SetBottomOnPosition(position, true);
				}
				break;
			}
			num++;
			flag2 = false;
		}
	}

	protected void SetGoToPosition(Vector2 position, float maxTime, LevelPath targetPath = null)
	{
		TargetPoint = position;
		MoveToTargetPointRemainingTime = maxTime;
		TargetPath = targetPath;
	}

	protected bool CheckForProjectilesToDodge()
	{
		Vector2 runToPlace;
		float runToDuration;
		if (SearchDangers(out runToPlace, out runToDuration))
		{
			MoveToTargetPointRemainingTime = runToDuration;
			TargetPoint = runToPlace;
			return true;
		}
		return false;
	}

	protected bool MoveInTargetPointDirection()
	{
		MoveToTargetPointRemainingTime -= Time.deltaTime;
		if (MoveToTargetPointRemainingTime > 0f)
		{
			if (TargetPoint.x < controlledUnit.transform.position.x)
			{
				base.HorizontalMovement = -1f;
			}
			else
			{
				base.HorizontalMovement = 1f;
			}
			JumpUpdate(base.HorizontalMovement, TargetPoint);
			base.WantToAttack = false;
			base.WantToCrouch = false;
			base.WantToThrowActiveThrowableWeapon = false;
			return true;
		}
		MoveToTargetPointRemainingTime = 0f;
		return false;
	}

	private bool CanTeleportNow()
	{
		return Time.timeSinceLevelLoad - lastTeleportAttempt >= 0.5f;
	}

	protected void MoveToTargetPointBehaviour(bool allowTeleport)
	{
		CalculatePath(TargetPath, TargetPoint);
		if (!FollowPath(TargetPoint))
		{
			WalkBlindlyTowardsTargetBehaviour(TargetPoint);
		}
		if (allowTeleport && CanTeleportNow())
		{
			TeleportCloserBehaviour();
		}
	}

	protected void RoamingBehaviour()
	{
		LevelPath currentPath = controlledUnit.GetCurrentPath();
		if (currentPath == null)
		{
			if (base.HorizontalMovement == 0f)
			{
				if (controlledUnit.FacingRight)
				{
					base.HorizontalMovement = 1f;
				}
				else
				{
					base.HorizontalMovement = -1f;
				}
			}
			else if (CanDoRoamingMovementSwitch() && Random.Range(0, Application.targetFrameRate) == 0)
			{
				DelayNextMovementSwitch();
				base.HorizontalMovement *= -1f;
			}
			return;
		}
		if (HasReachedDestination(currentPath))
		{
			LevelPath levelPath = null;
			int num = 0;
			List<LevelPath> paths = currentPath.destination.paths;
			UnitType unitType = controlledUnit.UnitType;
			float maxSpeed = unitType.MaxSpeed;
			float airAcceleration = unitType.MoveVelocity * unitType.AirControl;
			float num2 = unitType.JumpVelocity;
			float gravity = unitType.FallSpeedFactor * Physics2D.gravity.y;
			for (int i = 0; i < paths.Count; i++)
			{
				LevelPath levelPath2 = paths[i];
				if (levelPath2 != currentPath.Inverse && !levelPath2.noReturn && levelPath2.CanUsePath(airAcceleration, maxSpeed, num2, gravity, Time.fixedDeltaTime) && levelPath2.Inverse.CanUsePath(airAcceleration, maxSpeed, num2, gravity, Time.fixedDeltaTime))
				{
					num++;
					if (Random.Range(0, num) == 0)
					{
						levelPath = levelPath2;
					}
				}
			}
			if (levelPath != null)
			{
				controlledUnit.SetCurrentPath(levelPath);
				currentPath = controlledUnit.GetCurrentPath();
				HasDoneMovementSwitch();
			}
			else if (currentPath.Inverse != null)
			{
				controlledUnit.SetCurrentPath(currentPath.Inverse);
			}
		}
		if (CanDoRoamingMovementSwitch() && Random.Range(0, Application.targetFrameRate) == 0 && currentPath.Inverse != null)
		{
			controlledUnit.SetCurrentPath(currentPath.Inverse);
			HasDoneMovementSwitch();
		}
		FollowPath(currentPath);
	}
}
