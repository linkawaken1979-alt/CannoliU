public class UnitSecondBehaviour
{
	public float HpPercentageActivator { get; private set; }

	public bool LoseTheHead { get; private set; }

	public UnitType NextUnitType { get; private set; }

	public bool ResetPathing { get; private set; }

	public UnitSecondBehaviour(float hpPercentageActivator = 0f, bool loseTheHead = false, UnitType nextUnitType = null, bool resetPathing = false)
	{
		HpPercentageActivator = hpPercentageActivator;
		LoseTheHead = loseTheHead;
		NextUnitType = nextUnitType;
		ResetPathing = resetPathing;
	}

	public bool CanStart(float currentHpPercentage)
	{
		if (currentHpPercentage <= HpPercentageActivator)
		{
			return true;
		}
		return false;
	}
}
