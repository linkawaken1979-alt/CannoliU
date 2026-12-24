public class HealthBarType
{
	public int PixelSize { get; private set; }

	public int DefeatedPixelSize { get; private set; }

	public bool StartsFull { get; private set; }

	public bool IsArmored
	{
		get
		{
			return ArmorPieces > 0;
		}
	}

	public int ArmorPieces { get; private set; }

	public bool IsBossHP { get; private set; }

	public HealthBarType(int pixelSize, int defeatedPixelSize, bool startsFull = true, int armorPieces = 0, bool isBossHp = false)
	{
		PixelSize = pixelSize;
		DefeatedPixelSize = defeatedPixelSize;
		StartsFull = startsFull;
		ArmorPieces = armorPieces;
		IsBossHP = isBossHp;
	}
}
