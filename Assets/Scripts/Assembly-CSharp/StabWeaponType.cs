using System.Runtime.InteropServices;
using UnityEngine;

public class StabWeaponType : WeaponType
{
	public const float HIT_BOX_WIDTH_UNTIL_CENTER = -1f;

	public const float HIT_BOX_HEIGHT_UNTIL_BOTTOM = -1f;

	private float damage;

	private DamageType damageType;

	public override float Damage
	{
		get
		{
			return damage;
		}
	}

	public override DamageType DamageType
	{
		get
		{
			return damageType;
		}
	}

	public float HitBoxHeight { get; private set; }

	public float HitBoxWidth { get; private set; }

	public bool HitBoxUntilUnitCenter
	{
		get
		{
			return HitBoxWidth == -1f;
		}
	}

	public bool HitBoxUntilUnitBottom
	{
		get
		{
			return HitBoxHeight == -1f;
		}
	}

	public bool OneHitPerAttack { get; private set; }

	public bool CanHitAllies { get; private set; }

	public StabWeaponType(string name, WeaponCategory weaponCategory, string nameInUnitPrefab, string animationParameterName, float damage, DamageType damageType, float hitBoxWidth = 0f, float hitBoxHeight = 0f, bool oneHitPerAttack = false, UnitJumpType jumpType = null, SoundType attackSound = null, bool animatorPlaysAttackSound = true, bool onlyNewSoundWhenPreviousIsDone = false, bool canMoveWhileAttacking = false, bool canHitAllies = false, Vector2 kickBackVelocity = default(Vector2), WeaponAIInformation aiInformation = null, SoundType impactAttackSound = null)
		: base(name, Data.WeaponTypeId.NONE, weaponCategory, nameInUnitPrefab, null, null, animationParameterName, jumpType, true, canMoveWhileAttacking, true, null, -1, attackSound, null, null, animatorPlaysAttackSound, onlyNewSoundWhenPreviousIsDone, null, kickBackVelocity, null, aiInformation, null, impactAttackSound)
	{
		this.damage = damage;
		this.damageType = damageType;
		HitBoxWidth = hitBoxWidth;
		HitBoxHeight = hitBoxHeight;
		OneHitPerAttack = oneHitPerAttack;
		CanHitAllies = canHitAllies;
	}
}
