public class ConditionalDifficultyAction : LevelAction
{
	public enum Condition
	{
		NONE = 0,
		EASY_OR_HARDER = 2,
		NORMAL_OR_HARDER = 3,
		HARD_OR_HARDER = 4,
		IMPOSSIBLE_OR_HARDER = 5,
		EASY_OR_EASIER = 12,
		NORMAL_OR_EASIER = 13,
		HARD_OR_EASIER = 14,
		IMPOSSIBLE_OR_EASIER = 15
	}

	public Condition condition;

	public LevelAction levelAction;

	private bool ConditionMet()
	{
		int iD = LevelGameState.Instance.DifficultyType.ID;
		switch (condition)
		{
		case Condition.EASY_OR_HARDER:
			return iD >= Data.easyDifficultyType.ID;
		case Condition.NORMAL_OR_HARDER:
			return iD >= Data.normalDifficultyType.ID;
		case Condition.HARD_OR_HARDER:
			return iD >= Data.hardDifficultyType.ID;
		case Condition.IMPOSSIBLE_OR_HARDER:
			return iD >= Data.impossibleDifficultyType.ID;
		case Condition.EASY_OR_EASIER:
			return iD <= Data.easyDifficultyType.ID;
		case Condition.NORMAL_OR_EASIER:
			return iD <= Data.normalDifficultyType.ID;
		case Condition.HARD_OR_EASIER:
			return iD <= Data.hardDifficultyType.ID;
		case Condition.IMPOSSIBLE_OR_EASIER:
			return iD <= Data.impossibleDifficultyType.ID;
		default:
			return true;
		}
	}

	public override void DoAction(ITrigger trigger)
	{
		if (ConditionMet() && levelAction != null)
		{
			levelAction.DoAction(trigger);
		}
	}
}
