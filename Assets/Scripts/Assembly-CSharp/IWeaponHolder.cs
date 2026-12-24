using UnityEngine;

public interface IWeaponHolder
{
	Transform transform { get; }

	Vector3 BottomPosition { get; }

	GameObject gameObject { get; }

	bool IsAlive { get; }

	bool IsAttacking { get; }

	UnitAllianceType UnitAllianceType { get; }

	int EnemyLayerMask { get; }

	int AllyLayerMask { get; }

	int HittableLayerMask { get; }

	int DamageableLayerMask { get; }

	int DestructableLayerMask { get; }

	int ProjectileLayer { get; }

	Vector2 LookDirection { get; }

	Vector2 Velocity { get; }

	int StartDepth { get; }

	bool FacingRight { get; }

	Object DamageSource { get; }

	float DamageGivenFactor { get; }

	Unit TargetEnemy { get; }
}
