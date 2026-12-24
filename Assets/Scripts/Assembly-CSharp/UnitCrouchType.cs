public class UnitCrouchType
{
	public float HeightWhileCrouched { get; private set; }

	public SoundType SoundType { get; private set; }

	public UnitCrouchType(float heightWhileCrouched, SoundType soundType)
	{
		HeightWhileCrouched = heightWhileCrouched;
		SoundType = soundType;
	}
}
