public class AIPersonalityType
{
	public float Aggressiveness { get; private set; }

	public WeaponType FavoriteWeapon { get; private set; }

	public AIPersonalityType(float aggressiveness, WeaponType favoriteWeapon)
	{
		Aggressiveness = aggressiveness;
		FavoriteWeapon = favoriteWeapon;
	}
}
