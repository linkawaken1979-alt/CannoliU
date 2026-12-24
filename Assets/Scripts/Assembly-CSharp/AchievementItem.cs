public class AchievementItem
{
	public bool Achieved;

	public AchievementManager.AchievementId ID { get; set; }

	public string Name { get; set; }

	public string Description { get; set; }

	public int Target { get; set; }

	public AchievementItem(AchievementManager.AchievementId id, bool achieved, int target = 0)
	{
		ID = id;
		Achieved = achieved;
		Target = target;
	}

	public override string ToString()
	{
		return string.Format("[AchievementItem: ID={0}, Name={1}, Description={2}, Target={3}]", ID, Name, Description, Target);
	}
}
