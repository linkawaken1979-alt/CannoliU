using System.Collections.Generic;
using UnityEngine;

public class AIVersusController : AIController
{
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
		RELOADING = 2
	}

	private enum HighLevelMovementState
	{
		INITIAL = 0,
		AGGRESSIVE = 1,
		DEFENSIVE = 2,
		CAMPING = 3,
		COLLECTING_PICKUPS = 4
	}

	private const float TIME_BETWEEN_DANGER_CHECKS = 0.2f;

	private const float CONSECUTIVE_THROW_DELAY = 0.6f;

	private const float LONG_THROW_DELAY = 5f;

	private const int GRENADES_THROWN = 3;

	private LowLevelMovementState lowLevelMovementState = LowLevelMovementState.TARGETING;

	private AttackingState attackingState;

	private VersusLevelInfo aiInfo;

	private ThrowableWeaponAIInformation.ThrowInfo throwInfo = new ThrowableWeaponAIInformation.ThrowInfo();

	private float lastThrowAttempt;

	private float timeUntilDoneThrowing;

	private float noMoveEndTime = -1f;

	private float nextDangerCheck;

	private float lastWantToKickStart;

	private bool isDelayingKick;

	private float wantToAttackMeter;

	private float reloadingTime;

	private HighLevelMovementState highLevelMovementState;

	private float timeUntilSwitch;

	private LevelPath targetPath;

	private Vector2 targetPoint;

	private Pickup targetPickup;

	private bool avoiding;

	private bool firstCollecting = true;

	private float lastAttack = -1f;

	private float nextTurnAttackAllowed = -1f;

	private float noWeaponSwitch;

	private AIPersonalityType AIPersonalityType
	{
		get
		{
			return controlledUnit.UnitType.AIPersonalityType;
		}
	}

	public AIVersusController()
	{
		aiInfo = VersusLevelInfo.Instance;
	}

	private float KickDelay()
	{
		return VersusSettings.Instance.aiDifficultyType.KickDelay;
	}

	private float AttackDelay()
	{
		return VersusSettings.Instance.aiDifficultyType.AttackDelay;
	}

	private float GrenadeCheckDelay()
	{
		float num = 1f;
		AIPersonalityType aIPersonalityType = AIPersonalityType;
		if (aIPersonalityType.FavoriteWeapon == Data.grenadeWeaponType)
		{
			num = 0.5f;
		}
		return num * VersusSettings.Instance.aiDifficultyType.GrenadeCheckDelay;
	}

	public override void Update()
	{
		if (base.TargetEnemy == null || CanDoEnemySearch())
		{
			SearchTargetEnemy();
		}
		if (CanDoProjectileSearch() && CheckForProjectilesToDodge())
		{
			avoiding = true;
		}
		UpdateHighLevelMovement();
		UpdateLowLevelMovement();
		UpdateAttacking();
		UpdateWeaponPick();
		UpdateAttackDelays();
	}

	private void UpdateHighLevelMovement()
	{
		if (highLevelMovementState == HighLevelMovementState.AGGRESSIVE)
		{
			UpdateAggressiveMovement();
		}
		else if (highLevelMovementState == HighLevelMovementState.COLLECTING_PICKUPS)
		{
			UpdateCollectingPickups();
		}
		else if (highLevelMovementState == HighLevelMovementState.DEFENSIVE)
		{
			UpdateDefensiveMovement();
		}
		else if (highLevelMovementState == HighLevelMovementState.CAMPING)
		{
			UpdateCampingMovement();
		}
		else if (highLevelMovementState == HighLevelMovementState.INITIAL)
		{
			ChangeHighLevelMovementState(HighLevelMovementState.COLLECTING_PICKUPS);
		}
	}

	private void UpdateAggressiveMovement()
	{
		timeUntilSwitch -= Time.deltaTime;
		if (base.TargetEnemy == null || !base.TargetEnemy.IsAlive)
		{
			SearchTargetEnemy();
			if (base.TargetEnemy == null || !base.TargetEnemy.IsAlive)
			{
				ChangeHighLevelMovementState(HighLevelMovementState.COLLECTING_PICKUPS);
				return;
			}
		}
		if (timeUntilSwitch <= 0f)
		{
			ChangeHighLevelMovementState(HighLevelMovementState.COLLECTING_PICKUPS);
		}
		else
		{
			CalculatePath();
		}
	}

	private float GetPickupScore(Pickup pickup, float distance)
	{
		if (pickup is WeaponPickup)
		{
			WeaponPickup weaponPickup = (WeaponPickup)pickup;
			for (int i = 0; i < 2; i++)
			{
				List<InventoryWeapon> list = ((i != 0) ? controlledUnit.GetThrowableInventoryWeapons() : controlledUnit.GetInventoryWeapons());
				for (int j = 0; j < list.Count; j++)
				{
					InventoryWeapon inventoryWeapon = list[j];
					if (inventoryWeapon.WeaponType.ID == weaponPickup.weaponTypeId)
					{
						float availableAmmoPercent = inventoryWeapon.AvailableAmmoPercent;
						float num = 1f;
						if (AIPersonalityType.FavoriteWeapon == inventoryWeapon.WeaponType)
						{
							num = 0.5f;
						}
						return (availableAmmoPercent * availableAmmoPercent + 0.125f) * num;
					}
				}
			}
			return 100f;
		}
		if (pickup is HealthPickup)
		{
			HealthPickup healthPickup = (HealthPickup)pickup;
			float startHitPoints = controlledUnit.UnitType.StartHitPoints;
			float num2 = Mathf.Min(healthPickup.amount, startHitPoints - controlledUnit.HitPoints);
			float num3 = 0f;
			float num4 = 0f;
			for (int k = 0; k < base.DefaultTargetEnemies.Count; k++)
			{
				Unit unit = base.DefaultTargetEnemies[k];
				if (unit != null && unit.IsAlive && unit != controlledUnit)
				{
					num3 += Mathf.Min(healthPickup.amount, unit.UnitType.StartHitPoints - controlledUnit.HitPoints);
					num4++;
				}
			}
			return 1f - num2 / startHitPoints + (1f - num3 / startHitPoints * num4);
		}
		return 100f;
	}

	private bool DefensiveSpotHelp_IsValidPath(LevelPath p)
	{
		return !p.noFloor && p.Inverse != null && !p.jumpAtEnd && !p.Inverse.jumpAtEnd;
	}

	private LevelPath DefensiveSpotHelp_GetClosestPath(LevelPath p)
	{
		return p;
	}

	private Vector3 DefensiveSpotHelp_GetPosition(LevelPath p)
	{
		return 0.5f * (p.source.CenterFloor + p.destination.CenterFloor);
	}

	private float DefensiveSpotHelp_GetPathScore(LevelPath path, Vector2 startPos, Vector2 endPos, float pathDistance, float distanceSoFar)
	{
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < base.DefaultTargetEnemies.Count; i++)
		{
			Unit unit = base.DefaultTargetEnemies[i];
			if (unit != controlledUnit && unit != null && unit.IsAlive)
			{
				Vector2 vector = unit.BottomPosition;
				Vector2 vector2 = vector - startPos;
				Vector2 vector3 = vector - endPos;
				float num3 = Mathf.Abs(vector2.x) + 2f * Mathf.Abs(vector2.y);
				float num4 = Mathf.Abs(vector3.x) + 2f * Mathf.Abs(vector3.y);
				num += num3 - num4;
				if (vector2.x * vector3.x < 0f)
				{
					num += Mathf.Max(3f, 12f - 2f * (Mathf.Abs(vector3.y) + Mathf.Abs(vector2.y))) / 3f;
				}
				if (vector2.y * vector3.y < 0f)
				{
					num += Mathf.Max(3f, 12f - (Mathf.Abs(vector3.x) + Mathf.Abs(vector2.x))) / 3f;
				}
				num2++;
			}
		}
		if (num2 > 0f)
		{
			num /= num2;
		}
		return num + 2f * pathDistance;
	}

	private float DefensiveSpotHelp_GetFinalScore(LevelPath p, float distance, float score)
	{
		float num = Mathf.Abs(distance - 15f);
		if (num > 5f)
		{
			score += (num * num - 25f) / 4f;
		}
		return score;
	}

	private void FindNewDefensiveSpot()
	{
		LevelPath currentPath = controlledUnit.GetCurrentPath();
		LevelPath[] targets = PathManager.GetAllPaths().ToArray();
		UnitType unitType = controlledUnit.UnitType;
		LevelPath bestTarget;
		float bestScore;
		List<LevelPath> list = PathManager.FindNewTarget(targets, DefensiveSpotHelp_IsValidPath, DefensiveSpotHelp_GetClosestPath, DefensiveSpotHelp_GetPosition, DefensiveSpotHelp_GetPathScore, DefensiveSpotHelp_GetFinalScore, currentPath, controlledUnit.transform.position, unitType.AirControl * unitType.MoveVelocity, unitType.MaxSpeed, unitType.JumpVelocity, unitType.FallSpeedFactor, out bestTarget, out bestScore);
		if (bestTarget != null)
		{
			float num = Random.Range(0.2f, 0.8f);
			targetPoint = num * bestTarget.source.CenterFloor + (1f - num) * bestTarget.destination.CenterFloor;
			targetPath = bestTarget;
			pathsToFollow = list;
			pathIndex = 0;
		}
	}

	private void UpdateDefensiveMovement()
	{
		if (base.TargetEnemy == null || !base.TargetEnemy.IsAlive)
		{
			SearchTargetEnemy();
			if (base.TargetEnemy == null || !base.TargetEnemy.IsAlive)
			{
				ChangeHighLevelMovementState(HighLevelMovementState.COLLECTING_PICKUPS);
				return;
			}
		}
		timeUntilSwitch -= Time.deltaTime;
		if (timeUntilSwitch <= 0f)
		{
			if (controlledUnit.IsReloading())
			{
				ChangeHighLevelMovementState(HighLevelMovementState.DEFENSIVE);
			}
			else
			{
				ChangeHighLevelMovementState(HighLevelMovementState.AGGRESSIVE);
			}
		}
	}

	private void UpdateCampingMovement()
	{
		timeUntilSwitch -= Time.deltaTime;
		if (base.TargetEnemy == null || !base.TargetEnemy.IsAlive)
		{
			SearchTargetEnemy();
			if (base.TargetEnemy == null || !base.TargetEnemy.IsAlive)
			{
				ChangeHighLevelMovementState(HighLevelMovementState.COLLECTING_PICKUPS);
			}
		}
		if (timeUntilSwitch <= 0f)
		{
			if (2f * AIPersonalityType.Aggressiveness * Random.value > (1f - AIPersonalityType.Aggressiveness) * Random.value)
			{
				ChangeHighLevelMovementState(HighLevelMovementState.AGGRESSIVE);
			}
			else
			{
				ChangeHighLevelMovementState(HighLevelMovementState.COLLECTING_PICKUPS);
			}
		}
	}

	private void UpdateAvoiding()
	{
		if (!MoveInTargetPointDirection())
		{
			avoiding = false;
		}
	}

	private bool PickupHelp_IsValidPickup(Pickup p)
	{
		return p != null && p.gameObject.activeSelf;
	}

	private LevelPath PickupHelp_GetClosestPath(Pickup p)
	{
		return p.ClosestPath();
	}

	private Vector3 PickupHelp_GetPosition(Pickup p)
	{
		return p.transform.position;
	}

	public float PickupHelp_GetPathScore(LevelPath path, Vector2 startPos, Vector2 endPos, float pathDistance, float distanceSoFar)
	{
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < base.DefaultTargetEnemies.Count; i++)
		{
			Unit unit = base.DefaultTargetEnemies[i];
			if (unit != controlledUnit && unit != null && unit.IsAlive)
			{
				Vector2 vector = unit.BottomPosition;
				Vector2 vector2 = vector - startPos;
				Vector2 vector3 = vector - endPos;
				float num3 = Mathf.Abs(vector2.x) + 2f * Mathf.Abs(vector2.y);
				float num4 = Mathf.Abs(vector3.x) + 2f * Mathf.Abs(vector3.y);
				num += num3 - num4;
				if (vector2.x * vector3.x < 0f)
				{
					num += Mathf.Max(3f, 12f - 2f * (Mathf.Abs(vector3.y) + Mathf.Abs(vector2.y))) / 3f;
				}
				if (vector2.y * vector3.y < 0f)
				{
					num += Mathf.Max(3f, 12f - (Mathf.Abs(vector3.x) + Mathf.Abs(vector2.x))) / 3f;
				}
				num2++;
			}
		}
		if (num2 > 0f)
		{
			num /= num2;
		}
		return Mathf.Max(0.01f, 2f + num * (1f - AIPersonalityType.Aggressiveness)) * pathDistance;
	}

	private float PickupHelp_GetFinalScore(Pickup p, float distance, float score)
	{
		return score * GetPickupScore(p, distance);
	}

	private void FindNewTargetPickup()
	{
		LevelPath currentPath = controlledUnit.GetCurrentPath();
		Pickup[] pickups = aiInfo.GetPickups();
		UnitType unitType = controlledUnit.UnitType;
		Pickup bestTarget;
		float bestScore;
		List<LevelPath> list = PathManager.FindNewTarget(pickups, PickupHelp_IsValidPickup, PickupHelp_GetClosestPath, PickupHelp_GetPosition, PickupHelp_GetPathScore, PickupHelp_GetFinalScore, currentPath, controlledUnit.transform.position, unitType.AirControl * unitType.MoveVelocity, unitType.MaxSpeed, unitType.JumpVelocity, unitType.FallSpeedFactor, out bestTarget, out bestScore);
		if (bestTarget != null)
		{
			targetPoint = bestTarget.transform.position;
			targetPath = bestTarget.ClosestPath();
			pathsToFollow = list;
			pathIndex = 0;
			targetPickup = bestTarget;
		}
	}

	private void UpdateCollectingPickups()
	{
		if (targetPickup == null || !targetPickup.gameObject.activeSelf)
		{
			FindNewTargetPickup();
			if (targetPickup == null || !targetPickup.gameObject.activeSelf)
			{
				if (Random.value <= AIPersonalityType.Aggressiveness)
				{
					ChangeHighLevelMovementState(HighLevelMovementState.AGGRESSIVE);
				}
				else
				{
					ChangeHighLevelMovementState(HighLevelMovementState.DEFENSIVE);
				}
			}
			return;
		}
		timeUntilSwitch -= Time.deltaTime;
		if (timeUntilSwitch <= 0f)
		{
			if (Random.value <= AIPersonalityType.Aggressiveness)
			{
				ChangeHighLevelMovementState(HighLevelMovementState.AGGRESSIVE);
			}
			else
			{
				ChangeHighLevelMovementState(HighLevelMovementState.DEFENSIVE);
			}
		}
		else
		{
			CalculatePath(targetPath, targetPoint);
		}
	}

	private bool CanStandOnPath(LevelPath path)
	{
		return path.Inverse != null && !path.jumpAtEnd && !path.noFloor && !path.Inverse.jumpAtEnd;
	}

	private Vector2 RandomPointOnPath(LevelPath levelPath)
	{
		float num = Random.Range(0.1f, 0.9f);
		return num * levelPath.source.CenterFloor + (1f - num) * levelPath.destination.CenterFloor;
	}

	private void ChangeHighLevelMovementState(HighLevelMovementState newState)
	{
		switch (newState)
		{
		case HighLevelMovementState.AGGRESSIVE:
			CalculatePath();
			timeUntilSwitch = 1f + AIPersonalityType.Aggressiveness * Random.Range(6f, 8f);
			ChangeLowLevelMovementState(LowLevelMovementState.FOLLOWING_PATH);
			break;
		case HighLevelMovementState.COLLECTING_PICKUPS:
			FindNewTargetPickup();
			if (firstCollecting)
			{
				firstCollecting = false;
				timeUntilSwitch = Random.Range(8f, 9f) + (1f - AIPersonalityType.Aggressiveness) * Random.Range(3f, 4f);
			}
			else
			{
				timeUntilSwitch = Random.Range(2.5f, 3f) + (1f - AIPersonalityType.Aggressiveness) * Random.Range(4f, 6f);
			}
			ChangeLowLevelMovementState(LowLevelMovementState.FOLLOWING_PATH);
			break;
		case HighLevelMovementState.DEFENSIVE:
			FindNewDefensiveSpot();
			timeUntilSwitch = Random.Range(1f, 1.4f);
			ChangeLowLevelMovementState(LowLevelMovementState.FOLLOWING_PATH);
			break;
		case HighLevelMovementState.CAMPING:
			timeUntilSwitch = 1f + Random.Range(2f, 2.5f);
			ChangeLowLevelMovementState(LowLevelMovementState.TARGETING);
			break;
		}
		highLevelMovementState = newState;
	}

	private void UpdateLowLevelMovement()
	{
		if (avoiding)
		{
			UpdateAvoiding();
		}
		else
		{
			if (noMoveEndTime > Time.timeSinceLevelLoad)
			{
				return;
			}
			if (!controlledUnit.IsAirborn(true) && Time.timeSinceLevelLoad >= nextDangerCheck)
			{
				nextDangerCheck = Time.timeSinceLevelLoad + 0.2f;
				if (WillEncounterDangersOnPath(0.5f))
				{
					base.HorizontalMovement = 0f;
					noMoveEndTime = Time.timeSinceLevelLoad + 1f;
					return;
				}
			}
			if (lowLevelMovementState == LowLevelMovementState.FOLLOWING_PATH)
			{
				UpdateFollowingPath();
			}
			else if (lowLevelMovementState == LowLevelMovementState.TARGETING)
			{
				UpdateTargeting();
			}
		}
	}

	private void UpdateFollowingPath()
	{
		if (!FollowPlan())
		{
			Vector3 bottomPosition = base.ControlledUnit.BottomPosition;
			if (Mathf.Abs(bottomPosition.x - targetPoint.x) < 0.15f && Mathf.Abs(bottomPosition.y - targetPoint.y) < 0.5f)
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
		else if (attackingState == AttackingState.RELOADING)
		{
			UpdateReloading();
		}
	}

	private void UpdateAttackInRange()
	{
		if (controlledUnit.IsReloading())
		{
			base.WantToAttack = false;
			base.WantToKick = false;
			base.WantToCrouch = false;
			ChangeAttackingState(AttackingState.RELOADING);
			return;
		}
		if (base.TargetEnemy != null && base.TargetEnemy.IsAlive)
		{
			if (controlledUnit.CanKickNow() && controlledUnit.KickWeaponAIInformation.WorthTryingToAttack(controlledUnit, base.TargetEnemy))
			{
				base.WantToKick = true;
				base.HorizontalMovement = 0f;
			}
			else
			{
				base.WantToKick = false;
				bool crouch = true;
				bool jump = false;
				VersusDifficultyType aiDifficultyType = VersusSettings.Instance.aiDifficultyType;
				bool turn = nextTurnAttackAllowed <= Time.timeSinceLevelLoad && !WillSwitchDirection() && aiDifficultyType.AllowTurnToShoot;
				IWeaponAIInformation weaponAIInformation = controlledUnit.WeaponAIInformation;
				float attackScore = weaponAIInformation.GetAttackScore(controlledUnit, base.DefaultTargetEnemies, aiDifficultyType.PredictFactor, ref crouch, ref jump, ref turn);
				base.WantToAttack = !WillSwitchDirection() && attackScore > 0f;
				if (!base.WantToAttack && !WillSwitchDirection() && !controlledUnit.IsAirborn(false) && Time.timeSinceLevelLoad - lastThrowAttempt >= GrenadeCheckDelay())
				{
					lastThrowAttempt = Time.timeSinceLevelLoad;
					CalculateThrowScore(throwInfo);
					if (throwInfo.score > attackScore + 0.5f)
					{
						ChangeAttackingState(AttackingState.THROWING);
						return;
					}
				}
				if (base.WantToAttack)
				{
					lastAttack = Time.timeSinceLevelLoad;
					base.WantToCrouch = crouch;
					base.WantToFlip = turn;
					if (turn)
					{
						nextTurnAttackAllowed = Time.timeSinceLevelLoad + 1f;
						noMoveEndTime = Time.timeSinceLevelLoad + 0.5f;
					}
					else if (weaponAIInformation.RequiresPreciseAttack)
					{
						noMoveEndTime = Time.timeSinceLevelLoad + 0.5f;
					}
				}
				else if (Time.timeSinceLevelLoad - lastAttack < 0.2f)
				{
					base.WantToAttack = true;
				}
				else
				{
					base.WantToCrouch = false;
				}
			}
		}
		else
		{
			base.WantToKick = false;
			base.WantToAttack = false;
			base.WantToCrouch = false;
			if (controlledUnit.GetInventoryWeapon().CanReloadNow)
			{
				base.WantToReload = true;
				ChangeAttackingState(AttackingState.RELOADING);
			}
		}
		if (!controlledUnit.IsAirborn(true) && !controlledUnit.IsReloading() && !base.WantToJump && !avoiding && lastAttack == Time.timeSinceLevelLoad)
		{
			base.HorizontalMovement = 0f;
		}
	}

	private void UpdateReloading()
	{
		if (controlledUnit.IsReloading())
		{
			reloadingTime += Time.deltaTime;
			if (highLevelMovementState == HighLevelMovementState.AGGRESSIVE && reloadingTime >= VersusSettings.Instance.aiDifficultyType.ReloadReactionTime)
			{
				ChangeHighLevelMovementState(HighLevelMovementState.DEFENSIVE);
			}
			if (base.TargetEnemy != null && base.TargetEnemy.IsAlive)
			{
				if (controlledUnit.CanKickNow() && controlledUnit.KickWeaponAIInformation.WorthTryingToAttack(controlledUnit, base.TargetEnemy))
				{
					base.WantToKick = true;
				}
				else
				{
					base.WantToKick = false;
				}
			}
		}
		else
		{
			ChangeAttackingState(AttackingState.ATTACK_IN_RANGE);
		}
	}

	private void CalculateThrowScore(ThrowableWeaponAIInformation.ThrowInfo throwInfo)
	{
		List<InventoryWeapon> throwableInventoryWeapons = controlledUnit.GetThrowableInventoryWeapons();
		throwInfo.score = 0f;
		for (int i = 0; i < throwableInventoryWeapons.Count; i++)
		{
			InventoryWeapon inventoryWeapon = throwableInventoryWeapons[i];
			if (!inventoryWeapon.HasAmmoSomewhere)
			{
				continue;
			}
			IWeaponAIInformation aIInformation = inventoryWeapon.WeaponType.AIInformation;
			ThrowableWeaponAIInformation throwableWeaponAIInformation = aIInformation as ThrowableWeaponAIInformation;
			if (throwableWeaponAIInformation != null)
			{
				float attackScore = throwableWeaponAIInformation.GetAttackScore(controlledUnit, base.DefaultTargetEnemies, VersusSettings.Instance.aiDifficultyType.PredictFactor, throwInfo);
				if (throwInfo.score < attackScore)
				{
					throwInfo.score = attackScore;
				}
			}
		}
	}

	private void UpdateThrowing()
	{
		timeUntilDoneThrowing -= Time.deltaTime;
		base.HorizontalMovement = 0f;
		if (timeUntilDoneThrowing <= 0f)
		{
			ChangeAttackingState(AttackingState.ATTACK_IN_RANGE);
		}
	}

	private void ChangeAttackingState(AttackingState newState)
	{
		if (attackingState == AttackingState.ATTACK_IN_RANGE)
		{
			base.WantToAttack = false;
			base.WantToCrouch = false;
		}
		else if (attackingState == AttackingState.THROWING)
		{
			base.WantToThrowActiveThrowableWeapon = false;
		}
		switch (newState)
		{
		case AttackingState.THROWING:
			if (throwInfo.weaponType == Data.grenadeWeaponType)
			{
				base.WantToGrenade = true;
			}
			else
			{
				base.WantToMolotov = true;
			}
			if (throwInfo.requiresCrouch)
			{
				base.WantToCrouch = true;
				noMoveEndTime = Time.timeSinceLevelLoad + 0.4f;
			}
			else if (throwInfo.requiresJump)
			{
				base.WantToJump = true;
				base.HorizontalMovement = 0f;
				base.JumpLaunchVelocityFactor = 1f;
			}
			base.ExtraThrowVelocityFactor = throwInfo.throwFactor;
			timeUntilDoneThrowing = 0.6f;
			if (timeUntilSwitch < timeUntilDoneThrowing)
			{
				timeUntilSwitch = timeUntilDoneThrowing;
			}
			if (noWeaponSwitch < timeUntilDoneThrowing)
			{
				noWeaponSwitch = timeUntilDoneThrowing;
			}
			break;
		case AttackingState.RELOADING:
			reloadingTime = 0f;
			break;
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
		CheckForBetterWeapon();
	}

	private void CheckForBetterWeapon()
	{
		InventoryWeapon inventoryWeapon = controlledUnit.GetInventoryWeapon();
		WeaponType favoriteWeapon = AIPersonalityType.FavoriteWeapon;
		float num;
		if (controlledUnit.GetInventoryWeapon().HasAmmoSomewhere)
		{
			num = 1f + 1.1f * inventoryWeapon.WeaponType.AIInformation.GetSwapScore(controlledUnit, base.DefaultTargetEnemies);
			if (inventoryWeapon.WeaponType == favoriteWeapon)
			{
				num *= 1.75f;
			}
		}
		else
		{
			num = -1f;
		}
		InventoryWeapon inventoryWeapon2 = null;
		List<InventoryWeapon> inventoryWeapons = controlledUnit.GetInventoryWeapons();
		for (int i = 0; i < inventoryWeapons.Count; i++)
		{
			InventoryWeapon inventoryWeapon3 = inventoryWeapons[i];
			if (inventoryWeapon3.HasAmmoSomewhere)
			{
				float swapScore = inventoryWeapon3.WeaponType.AIInformation.GetSwapScore(controlledUnit, base.DefaultTargetEnemies);
				float availableAmmoInsideWeaponPercent = inventoryWeapon3.AvailableAmmoInsideWeaponPercent;
				swapScore *= 0.5f + 0.5f * Mathf.Sqrt(availableAmmoInsideWeaponPercent);
				if (inventoryWeapon3.WeaponType == favoriteWeapon)
				{
					swapScore *= 1.75f;
				}
				if (swapScore > num)
				{
					inventoryWeapon2 = inventoryWeapon3;
					num = swapScore;
				}
			}
		}
		if (inventoryWeapon2 == null)
		{
			noWeaponSwitch = 0.25f;
			return;
		}
		base.NextWeaponType = inventoryWeapon2.WeaponType;
		noWeaponSwitch = 1.5f;
	}

	private void UpdateAttackDelays()
	{
		if (base.WantToKick)
		{
			if (!isDelayingKick)
			{
				isDelayingKick = true;
				lastWantToKickStart = Time.timeSinceLevelLoad;
			}
			base.WantToKick = Time.timeSinceLevelLoad - lastWantToKickStart >= KickDelay();
		}
		else
		{
			isDelayingKick = false;
		}
		if (base.WantToAttack)
		{
			wantToAttackMeter = Mathf.Min(2f, wantToAttackMeter + Time.deltaTime);
			base.WantToAttack = wantToAttackMeter >= AttackDelay();
		}
		else
		{
			wantToAttackMeter = Mathf.Max(0f, wantToAttackMeter - Time.deltaTime / 2f);
		}
	}
}
