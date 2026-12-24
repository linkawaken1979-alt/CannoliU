public class HeroType
{
	public UnitType UnitType { get; set; }

	public UnitType OutOfScreenUnitType { get; private set; }

	public int HeroIndex { get; private set; }

	public bool CanBePlayerControlled { get; private set; }

	public bool CanBeSelectedInCampaign { get; private set; }

	public HeroType(UnitType unitType, int heroIndex, bool canBePlayerControlled, bool canBeSelectedInCampaign = true)
	{
		UnitType = unitType;
		OutOfScreenUnitType = Data.GetNewOutOfScreenUnitType(unitType);
		HeroIndex = heroIndex;
		CanBePlayerControlled = canBePlayerControlled;
		CanBeSelectedInCampaign = canBeSelectedInCampaign;
	}
}
