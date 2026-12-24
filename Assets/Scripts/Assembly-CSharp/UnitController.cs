using System.Collections.Generic;

public abstract class UnitController
{
	public delegate void ControlledUnitChange(Unit oldControlledUnit, Unit newControlledUnit);

	public int NextWeaponIndexStep;

	protected Unit controlledUnit;

	public int NextThrowableWeaponIndexStep;

	public Unit TargetEnemy { get; set; }

	public List<Unit> DefaultTargetEnemies { get; set; }

	public bool WantToJump { get; set; }

	public bool WantToJumpAttack { get; set; }

	public float JumpLaunchVelocityFactor { get; set; }

	public bool WantToAscend { get; set; }

	public bool WantToAttack { get; set; }

	public bool WantToPreAttack { get; set; }

	public bool WantToReload { get; set; }

	public bool WantToCrouch { get; set; }

	public bool WantToKick { get; set; }

	public bool WantToGrenade { get; set; }

	public bool WantToMolotov { get; set; }

	public bool WantToGasGrenade { get; set; }

	public float HorizontalMovement { get; protected set; }

	public bool WantToFlip { get; set; }

	public WeaponType NextWeaponType { get; set; }

	public Unit ControlledUnit
	{
		get
		{
			return controlledUnit;
		}
		set
		{
			if (EventControlledUnitChanged != null)
			{
				EventControlledUnitChanged(controlledUnit, value);
			}
			controlledUnit = value;
		}
	}

	public bool WantToThrowActiveThrowableWeapon { get; set; }

	public bool WantToIncreaseThrowRange { get; set; }

	public float ExtraThrowVelocityFactor { get; set; }

	public virtual bool CanActivateTriggers
	{
		get
		{
			return true;
		}
	}

	public bool WantAllWeapons { get; set; }

	public event ControlledUnitChange EventControlledUnitChanged;

	public UnitController()
	{
		JumpLaunchVelocityFactor = 1f;
	}

	public virtual void Update()
	{
		UpdateCheats();
	}

	public virtual void ResetPathing()
	{
	}

	protected virtual void UpdateCheats()
	{
	}
}
