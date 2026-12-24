public class ConeProjectileWeaponAIInformation : ProjectileWeaponAIInformation
{
	public float Angle { get; private set; }

	public ConeProjectileWeaponAIInformation(ProjectileWeaponType projectileWeaponType, float minRange, float maxRange, float standingHeightFactor, float crouchedHeightFactor, float burstDamageTime, float fireDelay, float strength, bool longReload = false)
		: base(projectileWeaponType, minRange, maxRange, standingHeightFactor, crouchedHeightFactor, burstDamageTime, fireDelay, strength, false, longReload)
	{
	}
}
