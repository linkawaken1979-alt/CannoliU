using UnityEngine;

public class WeaponFireAction : LevelAction, IWeaponHolder
{
	public Data.WeaponTypeId weaponTypeId = Data.WeaponTypeId.BARREL_CONTAINER;

	private ActiveWeapon activeWeapon;

	public Transform overridingMuzzleTransform;

	[HideInInspector]
	public bool unitSortingLayerAndDepth = true;

	[HideInInspector]
	public bool prefabSortingLayerAndDepth;

	[HideInInspector]
	public bool customSortingLayerAndDepth;

	[HideInInspector]
	public int customSortingLayerID = 1;

	[HideInInspector]
	public int customSortingLayerOrder = 1;

	private WeaponFireActionSortingType sortingType;

	public Vector3 BottomPosition
	{
		get
		{
			return base.transform.position;
		}
	}

	public int AllyLayerMask
	{
		get
		{
			return Data.worldAllianceType.AllyLayerMask;
		}
	}

	public bool IsAlive
	{
		get
		{
			return true;
		}
	}

	public bool IsAttacking
	{
		get
		{
			return true;
		}
	}

	public UnitAllianceType UnitAllianceType
	{
		get
		{
			return Data.worldAllianceType;
		}
	}

	public int EnemyLayerMask
	{
		get
		{
			return Data.worldAllianceType.EnemyLayerMask;
		}
	}

	public int HittableLayerMask
	{
		get
		{
			return Data.worldAllianceType.HittableLayerMask;
		}
	}

	public int DamageableLayerMask
	{
		get
		{
			return Data.worldAllianceType.DamageableLayerMask;
		}
	}

	public int DestructableLayerMask
	{
		get
		{
			return Data.worldAllianceType.DestructableLayerMask;
		}
	}

	public int ProjectileLayer
	{
		get
		{
			return Data.worldAllianceType.ProjectileLayer;
		}
	}

	public Vector2 LookDirection
	{
		get
		{
			return (!FacingRight) ? new Vector2(-1f, 0f) : new Vector2(1f, 0f);
		}
	}

	public bool FacingRight
	{
		get
		{
			return base.transform.localScale.x > 0f;
		}
	}

	public Object DamageSource
	{
		get
		{
			return this;
		}
	}

	public Unit TargetEnemy
	{
		get
		{
			return null;
		}
	}

	public Vector2 Velocity
	{
		get
		{
			return (!(base.GetComponent<Rigidbody2D>() == null)) ? base.GetComponent<Rigidbody2D>().velocity : Vector2.zero;
		}
	}

	public int StartDepth
	{
		get
		{
			return 1;
		}
	}

	public float DamageGivenFactor
	{
		get
		{
			return 1f;
		}
	}

	Transform IWeaponHolder.transform
	{
		get
		{
			return base.transform;
		}
	}

	GameObject IWeaponHolder.gameObject
	{
		get
		{
			return base.gameObject;
		}
	}

	private void Start()
	{
		WeaponType weaponType = Data.WeaponTypeId2Object(weaponTypeId);
		InventoryAmmo inventoryAmmo = new InventoryAmmo(null, true, 0, 0);
		InventoryWeapon inventoryWeapon = new InventoryWeapon(weaponType, inventoryAmmo, false);
		activeWeapon = new ActiveWeapon(inventoryWeapon, this, base.transform);
		EWeaponFireActionSortingType sortType = EWeaponFireActionSortingType.UNIT;
		if (prefabSortingLayerAndDepth)
		{
			sortType = EWeaponFireActionSortingType.PREFAB;
		}
		else if (customSortingLayerAndDepth)
		{
			sortType = EWeaponFireActionSortingType.CUSTOM;
		}
		sortingType = new WeaponFireActionSortingType(overridingMuzzleTransform, sortType, customSortingLayerID, customSortingLayerOrder);
	}

	public override void DoAction(ITrigger trigger)
	{
		if (activeWeapon != null)
		{
			Vector2 v = base.transform.position;
			activeWeapon.DoEffect(CameraBehaviour.Instance.IsInView(v), true, sortingType);
		}
	}
}
