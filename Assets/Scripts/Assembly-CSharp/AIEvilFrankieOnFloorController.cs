using System.Collections.Generic;
using UnityEngine;

public class AIEvilFrankieOnFloorController : AIController, ITrigger, IUnitTrigger
{
	private enum WeaponState
	{
		TOMMYGUN = 0,
		LUPARA = 1,
		BAZOOKA = 2,
		FLAME_THROWER = 3,
		IDLE = 4
	}

	private enum LowLevelMovementState
	{
		IDLE = 0,
		FOLLOWING_PATH = 1,
		TARGETING = 2
	}

	private enum AttackingState
	{
		ATTACK_IN_RANGE = 0,
		THROWING = 1,
		DONE = 2
	}

	private enum HighLevelMovementState
	{
		AGGRESSIVE = 0,
		AVOIDING = 1,
		STAY_HIGH = 2,
		ROAMING = 3,
		GOING_TO_ZEPPELIN = 4,
		GOING_INSIDE_ZEPPELIN = 5,
		INITIAL = 6,
		DONE = 7
	}

	private const float CONSECUTIVE_THROW_DELAY = 0.6f;

	private const float LONG_THROW_DELAY = 5f;

	private const int GRENADES_THROWN = 3;

	private LowLevelMovementState lowLevelMovementState = LowLevelMovementState.TARGETING;

	private WeaponState weaponState;

	private List<LevelPathHelper> high;

	private List<LevelPathHelper> all;

	private LevelPathHelper doorBottomNode;

	private OneWayInfo doorCollider;

	private OneWayInfo zeppelinCollider;

	private Transform doorEntrance;

	private Transform gunPosition;

	private AttackingState attackingState;

	private bool hasChangedLayer;

	private LevelAction onRunsToZeppelin;

	private LevelAction onReachZeppelinDoor;

	private LevelAction onReachZeppelinGuns;

	private Transform belowGasPoint;

	private Transform reEntry;

	private Unit aggressiveTarget;

	private HighLevelMovementState highLevelMovementState = HighLevelMovementState.INITIAL;

	private float timeUntilSwitch;

	private LevelPath targetPath;

	private Vector2 targetPoint;

	private float nextThrow;

	private float lastThrow;

	private int throwIndex;

	private float noWeaponSwitch;

	public Unit TriggeringUnit
	{
		get
		{
			return controlledUnit;
		}
	}

	public AIEvilFrankieOnFloorController()
	{
		EvilFrankieOnFloorBossInfo evilFrankieOnFloorBossInfo = Object.FindObjectOfType<EvilFrankieOnFloorBossInfo>();
		high = evilFrankieOnFloorBossInfo.high;
		List<LevelPathHelper> low = evilFrankieOnFloorBossInfo.low;
		all = new List<LevelPathHelper>(high.Count + low.Count);
		all.AddRange(high);
		all.AddRange(low);
		doorBottomNode = evilFrankieOnFloorBossInfo.doorBottomNode;
		doorCollider = evilFrankieOnFloorBossInfo.doorCollider;
		zeppelinCollider = evilFrankieOnFloorBossInfo.zeppelinCollider;
		doorEntrance = evilFrankieOnFloorBossInfo.zeppelinDoor;
		gunPosition = evilFrankieOnFloorBossInfo.zeppelinWeapons;
		onRunsToZeppelin = evilFrankieOnFloorBossInfo.onFrankieRunsToZeppelin;
		onReachZeppelinDoor = evilFrankieOnFloorBossInfo.onFrankieRunsInZeppelin;
		onReachZeppelinGuns = evilFrankieOnFloorBossInfo.onFrankieIsAtWeapon;
		belowGasPoint = evilFrankieOnFloorBossInfo.belowGasPoint;
		reEntry = evilFrankieOnFloorBossInfo.reEntry;
	}

	public override void Update()
	{
		if (base.TargetEnemy == null || CanDoEnemySearch())
		{
			SearchTargetEnemy();
		}
		if (controlledUnit.transform.position.y <= belowGasPoint.position.y)
		{
			controlledUnit.SetBottomOnPosition(reEntry.position, true);
			controlledUnit.TakeDamage(90f, null, Data.gasDamageType, controlledUnit.transform.position, new Vector2(0f, 0f), new Vector2(0f, 0f), true, false, null);
		}
		UpdateHighLevelMovement();
		UpdateLowLevelMovement();
		UpdateAttacking();
		UpdateWeaponPick();
	}

	private bool IsUnitHigh(Unit u)
	{
		LevelPath currentPath = u.GetCurrentPath();
		Vector2 vector = u.BottomPosition;
		if (currentPath.noReturn || (vector - currentPath.destination.CenterFloor).sqrMagnitude <= (vector - currentPath.source.CenterFloor).sqrMagnitude)
		{
			return high.Contains(currentPath.destination);
		}
		return high.Contains(currentPath.source);
	}

	private void UpdateHighLevelMovement()
	{
		if (highLevelMovementState == HighLevelMovementState.AGGRESSIVE)
		{
			UpdateAggressiveMovement();
		}
		else if (highLevelMovementState == HighLevelMovementState.AVOIDING)
		{
			UpdateAvoiding();
		}
		else if (highLevelMovementState == HighLevelMovementState.STAY_HIGH)
		{
			UpdateStayHigh();
		}
		else if (highLevelMovementState == HighLevelMovementState.ROAMING)
		{
			UpdateRoaming();
		}
		else if (highLevelMovementState == HighLevelMovementState.GOING_TO_ZEPPELIN)
		{
			UpdateGoingToZeppelin();
		}
		else if (highLevelMovementState == HighLevelMovementState.GOING_INSIDE_ZEPPELIN)
		{
			UpdateGoingInsideZeppelin();
		}
		else if (highLevelMovementState == HighLevelMovementState.INITIAL)
		{
			ChangeHighLevelMovementState(HighLevelMovementState.STAY_HIGH);
		}
	}

	private void UpdateAggressiveMovement()
	{
		timeUntilSwitch -= Time.deltaTime;
		Vector3 position = base.TargetEnemy.transform.position;
		Vector3 position2 = controlledUnit.transform.position;
		if (timeUntilSwitch > 0.42f && Mathf.Abs(position.x - position2.x) < 1.5f && Mathf.Abs(position.y - position2.y) < 2f && !controlledUnit.IsAirborn(true))
		{
			timeUntilSwitch = 0.42f;
		}
		if (timeUntilSwitch <= 0f)
		{
			ChangeHighLevelMovementState(HighLevelMovementState.AVOIDING);
			return;
		}
		if (aggressiveTarget == null || !aggressiveTarget.IsAlive)
		{
			Unit randomDefaultTargetEnemy = GetRandomDefaultTargetEnemy();
			if (randomDefaultTargetEnemy != null)
			{
				aggressiveTarget = randomDefaultTargetEnemy;
			}
			else if (base.TargetEnemy != null)
			{
				aggressiveTarget = base.TargetEnemy;
			}
		}
		if (aggressiveTarget != null)
		{
			CalculatePath(aggressiveTarget.GetCurrentPath(), aggressiveTarget.BottomPosition);
		}
	}

	private void UpdateAvoiding()
	{
		if (base.TargetEnemy == null)
		{
			ChangeHighLevelMovementState(HighLevelMovementState.ROAMING);
			return;
		}
		timeUntilSwitch -= Time.deltaTime;
		if (timeUntilSwitch <= 0f)
		{
			ChangeHighLevelMovementState(HighLevelMovementState.STAY_HIGH);
		}
		else
		{
			CalculatePath(targetPath, targetPoint);
		}
	}

	private void UpdateStayHigh()
	{
		if (base.TargetEnemy == null)
		{
			ChangeHighLevelMovementState(HighLevelMovementState.ROAMING);
			return;
		}
		timeUntilSwitch -= Time.deltaTime;
		if (timeUntilSwitch <= 0f)
		{
			ChangeHighLevelMovementState(HighLevelMovementState.AGGRESSIVE);
		}
		else
		{
			CalculatePath(targetPath, targetPoint);
		}
	}

	private void UpdateRoaming()
	{
	}

	private void UpdateGoingToZeppelin()
	{
		CalculatePath(targetPath, targetPoint);
		FollowPath(targetPoint);
		Vector2 vector = controlledUnit.BottomPosition;
		if (controlledUnit.FacingRight && Mathf.Abs(vector.x - doorBottomNode.CenterFloor.x) < 0.2f)
		{
			ChangeHighLevelMovementState(HighLevelMovementState.GOING_INSIDE_ZEPPELIN);
			UpdateGoingInsideZeppelin();
		}
	}

	private void UpdateGoingInsideZeppelin()
	{
		float x = controlledUnit.transform.position.x;
		if (!hasChangedLayer && x >= doorEntrance.position.x)
		{
			hasChangedLayer = true;
			controlledUnit.MakeUnitHittable(false);
			controlledUnit.ChangeLayerOrder(2, 700);
			if (onReachZeppelinDoor != null)
			{
				onReachZeppelinDoor.DoAction(this);
			}
		}
		if (x >= gunPosition.position.x)
		{
			ChangeHighLevelMovementState(HighLevelMovementState.DONE);
			ChangeLowLevelMovementState(LowLevelMovementState.IDLE);
			ChangeWeaponState(WeaponState.IDLE);
			base.HorizontalMovement = 0f;
			base.WantToJump = false;
			base.WantToAttack = false;
			if (onReachZeppelinGuns != null)
			{
				onReachZeppelinGuns.DoAction(this);
			}
		}
		else
		{
			base.HorizontalMovement = 1f;
			JumpUpdate(1f, gunPosition.position);
			controlledUnit.UseOneWayCollider(zeppelinCollider);
			controlledUnit.UseOneWayCollider(doorCollider);
		}
	}

	private bool CanStandOnPath(LevelPath path)
	{
		return path.Inverse != null && !path.jumpAtEnd && !path.noFloor && !path.Inverse.jumpAtEnd;
	}

	private void FindAvoidPath(out LevelPath selectedPath, out Vector2 selectedPosition)
	{
		selectedPath = null;
		selectedPosition = Vector2.zero;
		float num = 0f;
		List<Vector2> list = new List<Vector2>();
		for (int i = 0; i < base.DefaultTargetEnemies.Count; i++)
		{
			Unit unit = base.DefaultTargetEnemies[i];
			if (unit != null && unit.IsAlive)
			{
				list.Add(unit.transform.position);
			}
		}
		Vector2 vector = controlledUnit.transform.position;
		int num2 = -1;
		for (int j = 0; j < all.Count; j++)
		{
			LevelPathHelper levelPathHelper = all[j];
			for (int k = 0; k < levelPathHelper.paths.Count; k++)
			{
				LevelPath levelPath = levelPathHelper.paths[k];
				if (!CanStandOnPath(levelPath))
				{
					continue;
				}
				Vector2 vector2 = RandomPointOnPath(levelPath);
				float num3 = Mathf.Abs(vector2.x - vector.x);
				float num4 = Mathf.Abs(vector2.y - vector.y);
				if (!(num3 + 2f * num4 > 2f))
				{
					continue;
				}
				int num5 = 0;
				float num6 = 0f;
				for (int l = 0; l < list.Count; l++)
				{
					Vector2 vector3 = list[l];
					float num7 = Mathf.Abs(vector2.x - vector3.x);
					float num8 = Mathf.Abs(vector2.y - vector3.y);
					if (!(num7 > 3f) || num8 > 1f)
					{
					}
					num6 += levelPath.Distance * num7 * num8;
				}
				if (num5 > num2)
				{
					num2 = num5;
					num = num6;
					selectedPath = levelPath;
					selectedPosition = vector2;
				}
				else if (num5 == num2)
				{
					num += num6;
					if (Random.Range(0f, num) <= num6)
					{
						selectedPath = levelPath;
						selectedPosition = vector2;
					}
				}
			}
		}
	}

	private void OnHealthChanged(Unit unit, bool instant)
	{
		if (controlledUnit.HitPoints < 10f && highLevelMovementState != HighLevelMovementState.GOING_TO_ZEPPELIN && highLevelMovementState != HighLevelMovementState.GOING_INSIDE_ZEPPELIN)
		{
			ChangeHighLevelMovementState(HighLevelMovementState.GOING_TO_ZEPPELIN);
		}
	}

	private void FindHighPath(out LevelPath selectedPath, out Vector2 selectedPosition)
	{
		selectedPath = null;
		selectedPosition = Vector2.zero;
		float num = 0f;
		Vector2 vector = controlledUnit.transform.position;
		for (int i = 0; i < high.Count; i++)
		{
			LevelPathHelper levelPathHelper = high[i];
			for (int j = 0; j < levelPathHelper.paths.Count; j++)
			{
				LevelPath levelPath = levelPathHelper.paths[j];
				if (!CanStandOnPath(levelPath) || !high.Contains(levelPath.destination))
				{
					continue;
				}
				Vector2 centerFloor = levelPath.source.CenterFloor;
				float num2 = Mathf.Abs(centerFloor.x - vector.x);
				float num3 = Mathf.Abs(centerFloor.y - vector.y);
				if (num3 > 1f || num2 < 1f)
				{
					float num4 = 1f;
					num += num4;
					if (Random.Range(0f, num) <= num4)
					{
						selectedPath = levelPath;
						selectedPosition = centerFloor;
					}
				}
			}
		}
	}

	private void FindRandomPath(out LevelPath selectedPath, out Vector2 selectedPosition)
	{
		selectedPath = null;
		selectedPosition = Vector2.zero;
	}

	private Vector2 RandomPointOnPath(LevelPath levelPath)
	{
		float num = Random.Range(0.1f, 0.9f);
		return num * levelPath.source.CenterFloor + (1f - num) * levelPath.destination.CenterFloor;
	}

	private void ChangeHighLevelMovementState(HighLevelMovementState newState)
	{
		if (highLevelMovementState == HighLevelMovementState.INITIAL)
		{
			controlledUnit.CanNotDie = true;
			controlledUnit.EventHealthChanged += OnHealthChanged;
		}
		switch (newState)
		{
		case HighLevelMovementState.AGGRESSIVE:
			aggressiveTarget = GetRandomDefaultTargetEnemy() ?? base.TargetEnemy;
			if (aggressiveTarget != null)
			{
				CalculatePath(aggressiveTarget.GetCurrentPath(), aggressiveTarget.BottomPosition);
			}
			timeUntilSwitch = Random.Range(4f, 6f);
			ChangeLowLevelMovementState(LowLevelMovementState.FOLLOWING_PATH);
			break;
		case HighLevelMovementState.AVOIDING:
			FindAvoidPath(out targetPath, out targetPoint);
			CalculatePath(targetPath, targetPoint);
			timeUntilSwitch = Random.Range(5f, 8f);
			ChangeLowLevelMovementState(LowLevelMovementState.FOLLOWING_PATH);
			break;
		case HighLevelMovementState.STAY_HIGH:
			FindHighPath(out targetPath, out targetPoint);
			CalculatePath(targetPath, targetPoint);
			timeUntilSwitch = Random.Range(2f, 3f);
			ChangeLowLevelMovementState(LowLevelMovementState.FOLLOWING_PATH);
			break;
		case HighLevelMovementState.ROAMING:
			FindRandomPath(out targetPath, out targetPoint);
			CalculatePath(targetPath, targetPoint);
			timeUntilSwitch = Random.Range(3f, 8f);
			ChangeLowLevelMovementState(LowLevelMovementState.FOLLOWING_PATH);
			break;
		case HighLevelMovementState.GOING_TO_ZEPPELIN:
			if (onRunsToZeppelin != null)
			{
				onRunsToZeppelin.DoAction(this);
			}
			targetPath = doorBottomNode.paths[0];
			targetPoint = doorBottomNode.CenterFloor;
			CalculatePath(targetPath, targetPoint);
			controlledUnit.MakeUnitHittable(false);
			ChangeLowLevelMovementState(LowLevelMovementState.FOLLOWING_PATH);
			ChangeAttackingState(AttackingState.DONE);
			break;
		}
		highLevelMovementState = newState;
	}

	private void UpdateLowLevelMovement()
	{
		if (lowLevelMovementState == LowLevelMovementState.FOLLOWING_PATH)
		{
			UpdateFollowingPath();
		}
		else if (lowLevelMovementState == LowLevelMovementState.TARGETING)
		{
			UpdateTargeting();
		}
	}

	private void UpdateFollowingPath()
	{
		if (!FollowPlan())
		{
			Vector3 bottomPosition = base.ControlledUnit.BottomPosition;
			LevelPath currentPath = controlledUnit.GetCurrentPath();
			if ((highLevelMovementState != HighLevelMovementState.AGGRESSIVE && (currentPath == targetPath || currentPath.Inverse == targetPath)) || (Mathf.Abs(bottomPosition.x - targetPoint.x) < 0.2f && Mathf.Abs(bottomPosition.y - targetPoint.y) < 0.5f))
			{
				ChangeLowLevelMovementState(LowLevelMovementState.TARGETING);
				UpdateLowLevelMovement();
			}
			else
			{
				FollowPath(targetPoint);
			}
		}
	}

	private void UpdateTargeting()
	{
		if (base.TargetEnemy == null)
		{
			ChangeLowLevelMovementState(LowLevelMovementState.IDLE);
			return;
		}
		Vector2 vector = controlledUnit.transform.position;
		Vector2 vector2 = base.TargetEnemy.transform.position;
		if (vector2.x < vector.x)
		{
			if (controlledUnit.FacingRight && CanDoGoingForTargetMovementSwitch())
			{
				Flip();
			}
		}
		else if (vector2.x > vector.x && !controlledUnit.FacingRight && CanDoGoingForTargetMovementSwitch())
		{
			Flip();
		}
	}

	private void ChangeLowLevelMovementState(LowLevelMovementState newState)
	{
		if (lowLevelMovementState == LowLevelMovementState.FOLLOWING_PATH)
		{
			base.HorizontalMovement = 0f;
		}
		if (newState == LowLevelMovementState.TARGETING)
		{
			timeUntilSwitch = Mathf.Min(0.7f, timeUntilSwitch);
		}
		lowLevelMovementState = newState;
	}

	private void UpdateAttacking()
	{
		if (attackingState == AttackingState.ATTACK_IN_RANGE)
		{
			UpdateAttackInRange();
		}
		else if (attackingState == AttackingState.THROWING)
		{
			UpdateThrowing();
		}
	}

	private void UpdateAttackInRange()
	{
		base.WantToAttack = !WillSwitchDirection() && controlledUnit.WeaponAIInformation.WorthTryingToAttack(controlledUnit, base.TargetEnemy);
		if (!base.WantToAttack && GoodIdeaToStartThrowing())
		{
			ChangeAttackingState(AttackingState.THROWING);
		}
	}

	private bool GoodIdeaToStartThrowing()
	{
		if (highLevelMovementState == HighLevelMovementState.GOING_TO_ZEPPELIN || highLevelMovementState == HighLevelMovementState.GOING_INSIDE_ZEPPELIN)
		{
			return false;
		}
		Vector2 vector = controlledUnit.transform.position;
		Vector2 vector2 = base.TargetEnemy.transform.position;
		return lastThrow + 5f < Time.timeSinceLevelLoad && vector.y - vector2.y > 2f && lowLevelMovementState == LowLevelMovementState.TARGETING && !controlledUnit.IsAirborn(true) && controlledUnit.FacingRight != base.WantToFlip == vector.x < vector2.x && Mathf.Abs(vector.x - vector2.x) > 3f;
	}

	private void UpdateThrowing()
	{
		nextThrow -= Time.deltaTime;
		if (nextThrow < 0f)
		{
			throwIndex++;
			if (throwIndex < 3)
			{
				nextThrow += 0.6f;
				base.WantToThrowActiveThrowableWeapon = true;
			}
			else
			{
				ChangeAttackingState(AttackingState.ATTACK_IN_RANGE);
			}
		}
		base.WantToIncreaseThrowRange = Time.frameCount % 2 < throwIndex;
	}

	private void ChangeAttackingState(AttackingState newState)
	{
		if (attackingState == AttackingState.ATTACK_IN_RANGE)
		{
			base.WantToAttack = false;
		}
		else if (attackingState == AttackingState.THROWING)
		{
			base.WantToThrowActiveThrowableWeapon = false;
			lastThrow = Time.timeSinceLevelLoad;
		}
		if (newState == AttackingState.THROWING)
		{
			nextThrow = 0f;
			throwIndex = -1;
			float num = 1.8000001f;
			if (timeUntilSwitch < num)
			{
				timeUntilSwitch = num;
			}
			if (noWeaponSwitch < num)
			{
				noWeaponSwitch = num;
			}
		}
		attackingState = newState;
	}

	private void UpdateWeaponPick()
	{
		if (base.TargetEnemy == null || controlledUnit.IsReloading())
		{
			return;
		}
		if (noWeaponSwitch > 0f)
		{
			noWeaponSwitch -= Time.deltaTime;
			if (noWeaponSwitch > 0f)
			{
				return;
			}
		}
		if (weaponState == WeaponState.LUPARA)
		{
			CheckChangeToTommygun();
		}
		else if (weaponState == WeaponState.TOMMYGUN)
		{
			CheckChangeToLupara();
		}
	}

	private void CheckChangeToTommygun()
	{
		Vector3 position = base.TargetEnemy.transform.position;
		Vector3 position2 = controlledUnit.transform.position;
		if (Mathf.Abs(position.x - position2.x) > 5f)
		{
			ChangeWeaponState(WeaponState.TOMMYGUN);
		}
	}

	private void CheckChangeToLupara()
	{
		Vector3 position = base.TargetEnemy.transform.position;
		Vector3 position2 = controlledUnit.transform.position;
		if (Mathf.Abs(position.x - position2.x) < 3.5f)
		{
			ChangeWeaponState(WeaponState.LUPARA);
		}
	}

	private void ChangeWeaponState(WeaponState newState)
	{
		switch (newState)
		{
		case WeaponState.LUPARA:
			base.NextWeaponType = Data.gangsterLuparaWeaponType;
			noWeaponSwitch = Mathf.Max(2f, noWeaponSwitch);
			break;
		case WeaponState.TOMMYGUN:
			base.NextWeaponType = Data.gangsterBossTommyGunWeaponType;
			noWeaponSwitch = Mathf.Max(2f, noWeaponSwitch);
			break;
		case WeaponState.BAZOOKA:
			base.NextWeaponType = Data.gangsterBazookaWeaponType;
			noWeaponSwitch = Mathf.Max(2f, noWeaponSwitch);
			break;
		case WeaponState.FLAME_THROWER:
			base.NextWeaponType = Data.gangsterFlameThrowerWeaponType;
			noWeaponSwitch = Mathf.Max(2f, noWeaponSwitch);
			break;
		}
		weaponState = newState;
	}
}
