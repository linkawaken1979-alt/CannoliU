using System;
using UnityEngine;

public class AIGangsterController : AIController
{
	private enum State
	{
		INITIAL = 0,
		WAITING_IN_COVER = 1,
		ATTACK_FROM_COVER = 2,
		WAITING_WITHOUT_COVER = 3,
		ATTACK_WITHOUT_COVER_FAR_RANGE_WEAPON = 4,
		ATTACK_WITHOUT_COVER_CLOSE_RANGE_WEAPON = 5,
		MOVE_CLOSER = 6,
		CHARGE_AT_ENEMY = 7,
		GOING_TO_POSITION = 8,
		DONE = 9
	}

	private const float TIME_CHARGING = 2f;

	private const float TIME_BETWEEN_COVER_CHECKS = 0.2f;

	private const float MOVE_CLOSER_ACTIVATION = 10f;

	private const float MOVE_CLOSER_STOP_MIN = 5f;

	private const float MOVE_CLOSER_STOP_MAX = 6.5f;

	private const float CHARGE_STOP_MIN = 2.4f;

	private const float CHARGE_STOP_MAX = 2.9f;

	private const float TIME_BETWEEN_MOVE_CLOSER_CHECKS = 0.22f;

	private State state;

	private AICyclus<AIGangsterController> coverCyclus;

	private AICyclus<AIGangsterController> outOfCoverCyclus;

	private AICyclus<AIGangsterController> closeNoCoverCyclus;

	private AICyclus<AIGangsterController> farNoCoverCyclus;

	private AICyclus<AIGangsterController> moveToTargetPointCyclus;

	private float lastCoverSearch;

	private float lastMoveCloserCheck;

	private float lastChargeStart;

	private bool hasThrownGrenadeWithCloseRangeWeapon;

	private float moveCloserStop;

	private static AICyclus<AIGangsterController>.ConditionalElementFactory kickOrThowGrenadeOrDoNothing;

	private static AICyclus<AIGangsterController>.IElementFactory[] coverCyclusElements;

	private static AICyclus<AIGangsterController>.IElementFactory[] noCoverCyclusElements;

	private static AICyclus<AIGangsterController>.IElementFactory[] moveToTargetPointElements;

	private static AICyclus<AIGangsterController>.ConditionalElementFactory shootOrThrowGrenadeAimed;

	private static AICyclus<AIGangsterController>.ConditionalElementFactory waitIfReloading;

	private static AICyclus<AIGangsterController>.IElementFactory[] closeRangeWeaponNoCoverCyclusElements;

	public AIGangsterController()
	{
		coverCyclus = new AICyclus<AIGangsterController>(coverCyclusElements, this);
		closeNoCoverCyclus = new AICyclus<AIGangsterController>(closeRangeWeaponNoCoverCyclusElements, this);
		farNoCoverCyclus = new AICyclus<AIGangsterController>(noCoverCyclusElements, this);
		moveToTargetPointCyclus = new AICyclus<AIGangsterController>(moveToTargetPointElements, this);
		base.EventControlledUnitChanged += OnControlledUnitChanged;
	}

	static AIGangsterController()
	{
		Predicate<AIGangsterController> condition = (AIGangsterController u) => u.WorthTryingToKick();
		Action<AIGangsterController, AICyclus<AIGangsterController>> onEnter = Kick;
		AICyclus<AIGangsterController>.Element factoryIfCondition = new AICyclus<AIGangsterController>.Element(0.3f, null, null, onEnter);
		Predicate<AIGangsterController> condition2 = (AIGangsterController u) => AimGrenadeAndCheckIfGoodIdea(u);
		onEnter = ThrowGrenadeWithExistingRange;
		kickOrThowGrenadeOrDoNothing = new AICyclus<AIGangsterController>.ConditionalElementFactory(condition, factoryIfCondition, new AICyclus<AIGangsterController>.ConditionalElementFactory(condition2, new AICyclus<AIGangsterController>.Element(0.9f, null, null, onEnter), new AICyclus<AIGangsterController>.Element(0f)));
		AICyclus<AIGangsterController>.IElementFactory[] obj = new AICyclus<AIGangsterController>.IElementFactory[16]
		{
			new AICyclus<AIGangsterController>.Element(0.4f, Crouch, StopCrouch),
			new AICyclus<AIGangsterController>.Element(0.4f),
			new AICyclus<AIGangsterController>.Element(GetAttackDuration, Attack, StopAttack),
			new AICyclus<AIGangsterController>.Element(0.2f),
			new AICyclus<AIGangsterController>.Element(1.1f, Crouch, StopCrouch),
			new AICyclus<AIGangsterController>.Element(0.4f),
			new AICyclus<AIGangsterController>.Element(GetAttackDuration, Attack, StopAttack),
			new AICyclus<AIGangsterController>.Element(0.2f),
			new AICyclus<AIGangsterController>.Element(1.1f, Crouch, StopCrouch),
			new AICyclus<AIGangsterController>.Element(0.4f),
			new AICyclus<AIGangsterController>.Element(GetAttackDuration, Attack, StopAttack),
			new AICyclus<AIGangsterController>.Element(0.3f),
			kickOrThowGrenadeOrDoNothing,
			new AICyclus<AIGangsterController>.Element(0.2f, Crouch),
			null,
			null
		};
		onEnter = Reload;
		obj[14] = new AICyclus<AIGangsterController>.Element(0f, null, null, onEnter);
		obj[15] = new AICyclus<AIGangsterController>.Element(2.5f, Crouch);
		coverCyclusElements = obj;
		AICyclus<AIGangsterController>.IElementFactory[] obj2 = new AICyclus<AIGangsterController>.IElementFactory[12]
		{
			new AICyclus<AIGangsterController>.Element(0.3f),
			new AICyclus<AIGangsterController>.Element(GetAttackDuration, Attack, StopAttack),
			new AICyclus<AIGangsterController>.Element(0.2f),
			new AICyclus<AIGangsterController>.Element(1.3f, Crouch),
			new AICyclus<AIGangsterController>.Element(GetAttackDuration, AttackAndCrouch, StopAttack),
			new AICyclus<AIGangsterController>.Element(0.2f, Crouch),
			new AICyclus<AIGangsterController>.Element(1.3f),
			new AICyclus<AIGangsterController>.Element(GetAttackDuration, Attack, StopAttack),
			new AICyclus<AIGangsterController>.Element(0.3f),
			kickOrThowGrenadeOrDoNothing,
			null,
			null
		};
		onEnter = Reload;
		obj2[10] = new AICyclus<AIGangsterController>.Element(0f, null, null, onEnter);
		obj2[11] = new AICyclus<AIGangsterController>.Element(2.1f);
		noCoverCyclusElements = obj2;
		moveToTargetPointElements = new AICyclus<AIGangsterController>.IElementFactory[1]
		{
			new AICyclus<AIGangsterController>.Element(5f)
		};
		Predicate<AIGangsterController> condition3 = (AIGangsterController u) => u.TargetEnemy == null || u.ControlledUnit.WeaponAIInformation.WorthTryingToAttack(u.ControlledUnit, u.TargetEnemy);
		AICyclus<AIGangsterController>.Element factoryIfCondition2 = new AICyclus<AIGangsterController>.Element(GetAttackDuration, Attack);
		Predicate<AIGangsterController> condition4 = (AIGangsterController u) => AimGrenadeAndCheckIfGoodIdea(u);
		onEnter = ThrowGrenadeWithExistingRange;
		AICyclus<AIGangsterController>.Element factoryIfCondition3 = new AICyclus<AIGangsterController>.Element(2f, null, null, onEnter);
		onEnter = StartChargingEnemy;
		shootOrThrowGrenadeAimed = new AICyclus<AIGangsterController>.ConditionalElementFactory(condition3, factoryIfCondition2, new AICyclus<AIGangsterController>.ConditionalElementFactory(condition4, factoryIfCondition3, new AICyclus<AIGangsterController>.Element(0f, null, null, onEnter)));
		waitIfReloading = new AICyclus<AIGangsterController>.ConditionalElementFactory((AIGangsterController u) => u.ControlledUnit.IsReloading(), new AICyclus<AIGangsterController>.Element(2.2f), new AICyclus<AIGangsterController>.Element(0f));
		closeRangeWeaponNoCoverCyclusElements = new AICyclus<AIGangsterController>.IElementFactory[5]
		{
			new AICyclus<AIGangsterController>.Element(0.1f),
			waitIfReloading,
			new AICyclus<AIGangsterController>.Element(0.2f),
			shootOrThrowGrenadeAimed,
			new AICyclus<AIGangsterController>.Element(0.7f)
		};
	}

	private static void Attack(AIGangsterController unitController, AICyclus<AIGangsterController> cyclus)
	{
		unitController.WantToAttack = true;
	}

	private static void AttackIfGoodIdea(AIGangsterController unitController, AICyclus<AIGangsterController> cyclus)
	{
		Unit targetEnemy = unitController.TargetEnemy;
		if (targetEnemy != null)
		{
			Unit unit = unitController.ControlledUnit;
			unitController.WantToAttack = unit.WeaponAIInformation.WorthTryingToAttack(unit, unitController.TargetEnemy);
		}
	}

	private static bool AimGrenadeAndCheckIfGoodIdea(UnitController unitController)
	{
		Unit unit = unitController.ControlledUnit;
		if (!unit.HasActiveThrowableWeapon())
		{
			return false;
		}
		unitController.ExtraThrowVelocityFactor = 0f;
		unitController.WantToIncreaseThrowRange = false;
		Unit targetEnemy = unitController.TargetEnemy;
		if (targetEnemy != null)
		{
			WeaponAIInformation weaponAIInformation = unit.ThrowWeaponAIInformation as WeaponAIInformation;
			if (weaponAIInformation != null)
			{
				float f = unit.transform.position.x - targetEnemy.transform.position.x;
				if (weaponAIInformation.MinRange != weaponAIInformation.MaxRange)
				{
					unitController.ExtraThrowVelocityFactor = Mathf.Clamp01((Mathf.Abs(f) - weaponAIInformation.MinRange) / (weaponAIInformation.MaxRange - weaponAIInformation.MinRange));
				}
			}
		}
		Vector2 throwVelocity = unit.GetThrowVelocity(unitController.ExtraThrowVelocityFactor);
		float throwExplosionRange = unit.GetThrowExplosionRange();
		return GoodIdeaToThrowGrenade(unit.GetThrowPosition(), throwVelocity, throwExplosionRange);
	}

	private static bool GoodIdeaToThrowGrenade(Vector2 startPosition, Vector2 startVelocity, float explosionRange)
	{
		float num = (explosionRange + 0.5f) / Mathf.Abs(startVelocity.x);
		int num2 = Mathf.CeilToInt(num / 0.36f);
		float num3 = num / (float)num2;
		Vector2 vector = startVelocity;
		Vector2 start = startPosition;
		Vector2 vector2 = startPosition;
		for (int i = 0; i < num2; i++)
		{
			vector2.x += num3 * vector.x;
			float num4 = vector.y + num3 * Physics2D.gravity.y;
			vector2.y += (vector.y + num4) * 0.5f * num3;
			RaycastHit2D raycastHit2D = Physics2D.Linecast(start, vector2, (1 << Data.WORLD_LAYER) | (1 << Data.DESTRUCTABLE_COLLISION_LAYER) | (1 << Data.WEAK_BARRICADE_LAYER));
			if ((bool)raycastHit2D)
			{
				return false;
			}
			start = vector2;
			vector.y = num4;
		}
		return true;
	}

	private static void StopAttack(AIGangsterController unitController, AICyclus<AIGangsterController> cyclus)
	{
		unitController.WantToAttack = false;
	}

	private static void Crouch(AIGangsterController unitController, AICyclus<AIGangsterController> cyclus)
	{
		unitController.WantToCrouch = true;
	}

	private static void StopCrouch(AIGangsterController unitController, AICyclus<AIGangsterController> cyclus)
	{
		unitController.WantToCrouch = false;
	}

	private static void Reload(AIGangsterController unitController, AICyclus<AIGangsterController> cyclus)
	{
		unitController.WantToReload = true;
	}

	private static void Kick(AIGangsterController unitController, AICyclus<AIGangsterController> cyclus)
	{
		unitController.WantToKick = true;
	}

	private static void AttackAndCrouch(AIGangsterController unitController, AICyclus<AIGangsterController> cyclus)
	{
		unitController.WantToAttack = true;
		unitController.WantToCrouch = true;
	}

	private static void StopAttackAndCrouch(AIGangsterController unitController, AICyclus<AIGangsterController> cyclus)
	{
		unitController.WantToAttack = false;
		unitController.WantToCrouch = false;
	}

	private static void StartChargingEnemy(AIGangsterController unitController, AICyclus<AIGangsterController> cyclus)
	{
		unitController.StartChargingAtEnemy();
	}

	private bool WorthTryingToKick()
	{
		if (base.TargetEnemy != null)
		{
			IWeaponAIInformation kickWeaponAIInformation = controlledUnit.KickWeaponAIInformation;
			return kickWeaponAIInformation != null && kickWeaponAIInformation.WorthTryingToAttack(controlledUnit, base.TargetEnemy);
		}
		return false;
	}

	private static void ThrowGrenadeFar(AIGangsterController unitController, AICyclus<AIGangsterController> cyclus)
	{
		unitController.WantToThrowActiveThrowableWeapon = true;
		unitController.ExtraThrowVelocityFactor = 1f;
		unitController.WantToIncreaseThrowRange = false;
	}

	private static void ThrowGrenadeClose(AIGangsterController unitController, AICyclus<AIGangsterController> cyclus)
	{
		unitController.WantToThrowActiveThrowableWeapon = true;
		unitController.ExtraThrowVelocityFactor = 0f;
		unitController.WantToIncreaseThrowRange = false;
	}

	private static void ThrowGrenadeWithExistingRange(AIGangsterController unitController, AICyclus<AIGangsterController> cyclus)
	{
		unitController.WantToThrowActiveThrowableWeapon = true;
	}

	private static void PossiblyThrowGrenade(AIGangsterController unitController, AICyclus<AIGangsterController> cyclus)
	{
		Unit unit = unitController.ControlledUnit;
		if (!unit.HasActiveThrowableWeapon())
		{
			return;
		}
		Unit targetEnemy = unitController.TargetEnemy;
		if (targetEnemy != null)
		{
			Vector3 position = targetEnemy.transform.position;
			Vector3 position2 = unit.transform.position;
			if (position.x > position2.x == unit.FacingRight)
			{
				unitController.WantToThrowActiveThrowableWeapon = true;
			}
		}
	}

	private static float GetAttackDuration(UnitController unitController)
	{
		return unitController.ControlledUnit.WeaponAIInformation.BurstDamageTime;
	}

	private static float GetThrowDuration(UnitController unitController)
	{
		return unitController.ControlledUnit.ThrowWeaponAIInformation.BurstDamageTime;
	}

	private void OnControlledUnitChanged(Unit oldControlledUnit, Unit newControlledUnit)
	{
		if (oldControlledUnit != null)
		{
			oldControlledUnit.EventStartReload -= OnReloadStart;
			oldControlledUnit.EventHealthChanged -= OnHPChange;
		}
		if (newControlledUnit != null)
		{
			newControlledUnit.EventStartReload += OnReloadStart;
			newControlledUnit.EventHealthChanged += OnHPChange;
		}
	}

	private bool IsUsingCloseRangeWeapon()
	{
		return controlledUnit.WeaponAIInformation.IsCloseRangeWeapon;
	}

	public override void Update()
	{
		if (state != State.DONE)
		{
			if (controlledUnit == null || !controlledUnit.IsAlive)
			{
				ChangeState(State.DONE);
			}
			if (state == State.WAITING_IN_COVER)
			{
				WaitInCoverUpdate();
			}
			else if (state == State.ATTACK_FROM_COVER)
			{
				AttackFromCoverUpdate();
			}
			else if (state == State.MOVE_CLOSER)
			{
				MoveCloserUpdate();
			}
			else if (state == State.CHARGE_AT_ENEMY)
			{
				ChargeAtEnemyUpdate();
			}
			else if (state == State.WAITING_WITHOUT_COVER)
			{
				WaitWithoutCoverUpdate();
			}
			else if (state == State.ATTACK_WITHOUT_COVER_FAR_RANGE_WEAPON)
			{
				AttackWithoutCoverFarRangeWeaponUpdate();
			}
			else if (state == State.ATTACK_WITHOUT_COVER_CLOSE_RANGE_WEAPON)
			{
				AttackWithoutCoverCloseRangeWeaponUpdate();
			}
			else if (state == State.GOING_TO_POSITION)
			{
				GoToPositionUpdate();
			}
			else if (state == State.INITIAL)
			{
				InitialUpdate();
			}
			if (CanDoEnemySearch())
			{
				SearchTargetEnemy();
			}
			else if (CanDoProjectileSearch() && CheckForProjectilesToDodge())
			{
				ChangeState(State.GOING_TO_POSITION);
				GoToPositionUpdate();
			}
		}
	}

	private void OnHPChange(Unit controlledUnit, bool instant)
	{
		if (state == State.WAITING_IN_COVER)
		{
			ChangeState(State.ATTACK_FROM_COVER);
		}
	}

	private void OnReloadStart(Unit controlledUnit)
	{
		if (state == State.ATTACK_FROM_COVER)
		{
			coverCyclus.GoToFirstElement((AICyclus<AIGangsterController>.IElement e) => e.OnEnter == new Action<AIGangsterController, AICyclus<AIGangsterController>>(Reload), false);
		}
		else if (state == State.ATTACK_WITHOUT_COVER_FAR_RANGE_WEAPON)
		{
			outOfCoverCyclus.GoToFirstElement((AICyclus<AIGangsterController>.IElement e) => e.OnEnter == new Action<AIGangsterController, AICyclus<AIGangsterController>>(Reload), false);
		}
		else if (state == State.ATTACK_WITHOUT_COVER_CLOSE_RANGE_WEAPON)
		{
			outOfCoverCyclus.GoToFirstElement((AICyclus<AIGangsterController>.IElement e) => e.OnEnter == new Action<AIGangsterController, AICyclus<AIGangsterController>>(Reload), false);
		}
		else if (state == State.GOING_TO_POSITION)
		{
			moveToTargetPointCyclus.GoToFirstElement((AICyclus<AIGangsterController>.IElement e) => e.OnEnter == new Action<AIGangsterController, AICyclus<AIGangsterController>>(Reload), false);
		}
		else if (state == State.MOVE_CLOSER)
		{
			moveToTargetPointCyclus.GoToFirstElement((AICyclus<AIGangsterController>.IElement e) => e.OnEnter == new Action<AIGangsterController, AICyclus<AIGangsterController>>(Reload), false);
		}
		base.WantToReload = false;
	}

	private void InitialUpdate()
	{
		if (base.TargetEnemy != null)
		{
			if (IsInCover())
			{
				ChangeState(State.WAITING_IN_COVER);
			}
			else
			{
				ChangeToAttackWithoutCover();
			}
			Update();
		}
	}

	private bool CheckToSeeToMoveCloser()
	{
		if (Time.timeSinceLevelLoad > lastMoveCloserCheck + 0.22f && !controlledUnit.IsAirborn(true))
		{
			lastMoveCloserCheck = Time.timeSinceLevelLoad;
			if (base.TargetEnemy.DistanceToGoal() + 10f < controlledUnit.DistanceToGoal())
			{
				ChangeState(State.MOVE_CLOSER);
				MoveCloserUpdate();
				return true;
			}
		}
		return false;
	}

	private void MoveCloserUpdate()
	{
		if (base.TargetEnemy == null)
		{
			ChangeState(State.WAITING_WITHOUT_COVER);
			return;
		}
		Vector2 vector = base.TargetEnemy.BottomPosition;
		CalculatePath(base.TargetEnemy.GetCurrentPath(), vector);
		if (!FollowPath(vector))
		{
			if (HasPath())
			{
				WalkBlindlyTowardsTargetBehaviour(vector);
			}
			else if (IsInCover())
			{
				ChangeState(State.WAITING_IN_COVER);
			}
			else
			{
				ChangeState(State.WAITING_WITHOUT_COVER);
			}
		}
		moveToTargetPointCyclus.Update();
		if (Time.timeSinceLevelLoad - lastMoveCloserCheck >= 0.22f && !controlledUnit.IsAirborn(true))
		{
			lastMoveCloserCheck = Time.timeSinceLevelLoad;
			if (base.TargetEnemy.DistanceToGoal() + moveCloserStop >= controlledUnit.DistanceToGoal())
			{
				ChangeToAttack();
			}
		}
	}

	private void StartChargingAtEnemy()
	{
		ChangeState(State.CHARGE_AT_ENEMY);
	}

	private void ChargeAtEnemyUpdate()
	{
		if (base.TargetEnemy == null)
		{
			ChangeState(State.WAITING_WITHOUT_COVER);
			return;
		}
		Vector2 vector = base.TargetEnemy.BottomPosition;
		CalculatePath(base.TargetEnemy.GetCurrentPath(), vector);
		if (!FollowPath(vector))
		{
			if (!HasPath())
			{
				if (IsInCover())
				{
					ChangeState(State.WAITING_IN_COVER);
				}
				else
				{
					ChangeState(State.WAITING_WITHOUT_COVER);
				}
				return;
			}
			WalkBlindlyTowardsTargetBehaviour(vector);
		}
		moveToTargetPointCyclus.Update();
		if (controlledUnit.IsAirborn(true))
		{
			return;
		}
		if (Time.timeSinceLevelLoad - lastChargeStart >= 2f)
		{
			ChangeToAttack();
		}
		else if (Time.timeSinceLevelLoad - lastMoveCloserCheck >= 0.22f)
		{
			lastMoveCloserCheck = 0.22f;
			if (PathDistance(vector) <= moveCloserStop)
			{
				ChangeToAttack();
			}
		}
	}

	private bool CanDoCoverCheck()
	{
		return Time.timeSinceLevelLoad - lastCoverSearch >= 0.2f;
	}

	private bool IsInCover()
	{
		lastCoverSearch = Time.timeSinceLevelLoad;
		if (base.TargetEnemy == null)
		{
			return true;
		}
		if (IsUsingCloseRangeWeapon())
		{
			return false;
		}
		Vector2 origin = controlledUnit.BottomPosition;
		if (controlledUnit.UnitType.CanCrouch)
		{
			origin.y += base.ControlledUnit.UnitType.HeightWhileCrouched * 0.7f;
		}
		else
		{
			origin.y += 0.6f;
		}
		float num = base.TargetEnemy.transform.position.x - origin.x;
		float x = Mathf.Sign(num);
		float num2 = Mathf.Min(2f, Mathf.Abs(num - base.TargetEnemy.Width));
		return num2 > 0f && (bool)Physics2D.Raycast(origin, new Vector2(x, 0f), num2, Data.UNIT_OBSTACLE_LAYERMASK);
	}

	private void ChangeToAttack()
	{
		if (IsInCover())
		{
			ChangeState(State.ATTACK_FROM_COVER);
		}
		else
		{
			ChangeToAttackWithoutCover();
		}
	}

	private void ChangeToAttackWithoutCover()
	{
		if (IsUsingCloseRangeWeapon())
		{
			ChangeState(State.ATTACK_WITHOUT_COVER_CLOSE_RANGE_WEAPON);
		}
		else
		{
			ChangeState(State.ATTACK_WITHOUT_COVER_FAR_RANGE_WEAPON);
		}
	}

	private void RoamingUpdate()
	{
		if (base.TargetEnemy != null && base.TargetEnemy.IsAlive)
		{
			if (IsInCover())
			{
				ChangeState(State.WAITING_IN_COVER);
			}
			else
			{
				ChangeToAttackWithoutCover();
			}
		}
		else if (CanDoRoamingMovementSwitch() && UnityEngine.Random.Range(0, Application.targetFrameRate) == 0)
		{
			SwitchMovement();
		}
		else
		{
			ContinueMovement();
		}
	}

	private void WaitInCoverUpdate()
	{
		if (CanDoCoverCheck() && !IsInCover())
		{
			ChangeState(State.WAITING_WITHOUT_COVER);
			Update();
		}
		else if (base.TargetEnemy != null && !CheckToSeeToMoveCloser())
		{
			if (controlledUnit.FacingRight != controlledUnit.transform.position.x < base.TargetEnemy.transform.position.x)
			{
				base.WantToFlip = true;
			}
			if (controlledUnit.WeaponAIInformation.WorthTryingToAttack(controlledUnit, base.TargetEnemy))
			{
				ChangeState(State.ATTACK_FROM_COVER);
			}
			base.WantToCrouch = true;
		}
	}

	private void AttackFromCoverUpdate()
	{
		if (CanDoCoverCheck() && !IsInCover())
		{
			ChangeToAttackWithoutCover();
			Update();
		}
		else if (!(base.TargetEnemy != null) || !CheckToSeeToMoveCloser())
		{
			base.WantToAttack = false;
			if (!controlledUnit.IsHit())
			{
				base.WantToCrouch = false;
				coverCyclus.Update();
			}
		}
	}

	private void WaitWithoutCoverUpdate()
	{
		if (base.TargetEnemy != null && !CheckToSeeToMoveCloser())
		{
			if (CanDoCoverCheck() && IsInCover())
			{
				ChangeState(State.WAITING_IN_COVER);
			}
			if (controlledUnit.WeaponAIInformation.WorthTryingToAttack(controlledUnit, base.TargetEnemy))
			{
				ChangeToAttackWithoutCover();
			}
			float x = base.TargetEnemy.transform.position.x;
			float x2 = controlledUnit.transform.position.x;
			if (x > x2 != controlledUnit.FacingRight)
			{
				Flip();
			}
		}
	}

	private void AttackWithoutCoverFarRangeWeaponUpdate()
	{
		if (base.TargetEnemy != null)
		{
			if (CheckToSeeToMoveCloser())
			{
				return;
			}
			if (CanDoCoverCheck() && IsInCover())
			{
				ChangeState(State.ATTACK_FROM_COVER);
			}
			float x = base.TargetEnemy.transform.position.x;
			float x2 = controlledUnit.transform.position.x;
			if (x > x2 != controlledUnit.FacingRight)
			{
				Flip();
			}
		}
		base.WantToAttack = false;
		if (!controlledUnit.IsHit())
		{
			base.WantToCrouch = false;
			outOfCoverCyclus.Update();
		}
	}

	private void AttackWithoutCoverCloseRangeWeaponUpdate()
	{
		if (base.TargetEnemy != null)
		{
			if (CheckToSeeToMoveCloser())
			{
				return;
			}
			if (CanDoCoverCheck() && IsInCover())
			{
				ChangeState(State.ATTACK_FROM_COVER);
			}
			float x = base.TargetEnemy.transform.position.x;
			float x2 = controlledUnit.transform.position.x;
			if (x > x2 != controlledUnit.FacingRight)
			{
				Flip();
			}
		}
		base.WantToAttack = false;
		if (controlledUnit.IsHit())
		{
			return;
		}
		base.WantToCrouch = false;
		outOfCoverCyclus.Update();
		if (base.WantToThrowActiveThrowableWeapon)
		{
			if (hasThrownGrenadeWithCloseRangeWeapon)
			{
				base.WantToThrowActiveThrowableWeapon = false;
				ChangeState(State.CHARGE_AT_ENEMY);
			}
			else
			{
				hasThrownGrenadeWithCloseRangeWeapon = true;
			}
		}
	}

	private void GoToPositionUpdate()
	{
		if (MoveInTargetPointDirection())
		{
			moveToTargetPointCyclus.Update();
			return;
		}
		base.HorizontalMovement = 0f;
		ChangeState(State.INITIAL);
		Update();
	}

	private void ChangeState(State newState)
	{
		if (state == State.GOING_TO_POSITION)
		{
			base.HorizontalMovement = 0f;
			base.WantToAttack = false;
		}
		else if (state == State.MOVE_CLOSER)
		{
			base.HorizontalMovement = 0f;
			base.WantToAttack = false;
		}
		else if (state == State.CHARGE_AT_ENEMY)
		{
			base.HorizontalMovement = 0f;
			base.WantToAttack = false;
		}
		switch (newState)
		{
		case State.ATTACK_FROM_COVER:
			coverCyclus.Reset();
			break;
		case State.ATTACK_WITHOUT_COVER_CLOSE_RANGE_WEAPON:
			hasThrownGrenadeWithCloseRangeWeapon = false;
			outOfCoverCyclus = closeNoCoverCyclus;
			outOfCoverCyclus.Reset();
			break;
		case State.ATTACK_WITHOUT_COVER_FAR_RANGE_WEAPON:
			outOfCoverCyclus = farNoCoverCyclus;
			outOfCoverCyclus.Reset();
			break;
		case State.GOING_TO_POSITION:
			base.WantToCrouch = false;
			moveToTargetPointCyclus.Reset();
			break;
		case State.MOVE_CLOSER:
			moveCloserStop = UnityEngine.Random.Range(5f, 6.5f);
			base.WantToCrouch = false;
			moveToTargetPointCyclus.Reset();
			break;
		case State.CHARGE_AT_ENEMY:
			moveCloserStop = UnityEngine.Random.Range(2.4f, 2.9f);
			base.WantToCrouch = false;
			lastChargeStart = Time.timeSinceLevelLoad;
			lastMoveCloserCheck = Time.timeSinceLevelLoad;
			moveToTargetPointCyclus.Reset();
			break;
		case State.DONE:
			base.HorizontalMovement = 0f;
			base.WantToAttack = false;
			break;
		}
		state = newState;
	}
}
