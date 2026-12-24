public class SingleProjectileWeaponAIInformation : ProjectileWeaponAIInformation
{
	public SingleProjectileWeaponAIInformation(ProjectileWeaponType projectileWeaponType, float minRange, float maxRange, float standingHeightFactor, float crouchedHeightFactor, float burstDamageTime, float fireDelay, float strength, bool requiresPreciseAttack = false, bool longReload = false)
		: base(projectileWeaponType, minRange, maxRange, standingHeightFactor, crouchedHeightFactor, burstDamageTime, fireDelay, strength, requiresPreciseAttack, longReload)
	{
	}
}
