public class AmmoType
{
	public string Name { get; private set; }

	public int DefaultMaxAmmo { get; private set; }

	public SoundType PickupSound { get; private set; }

	public IFlyingUIElementType FlyingUIElementType { get; private set; }

	public AmmoType(string name, int defaultMaxAmmo, SoundType pickupSound, IFlyingUIElementType flyingUIElementType)
	{
		Name = name;
		DefaultMaxAmmo = defaultMaxAmmo;
		PickupSound = pickupSound;
		FlyingUIElementType = flyingUIElementType;
	}
}
