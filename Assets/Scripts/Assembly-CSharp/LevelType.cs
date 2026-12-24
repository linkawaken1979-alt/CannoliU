public class LevelType
{
	public string Name { get; private set; }

	public string SubName { get; private set; }

	public string SceneName { get; private set; }

	public int Id { get; private set; }

	public bool IsCoopLevel { get; private set; }

	public bool IsVersusLevel { get; private set; }

	public float DefaultCameraSize { get; private set; }

	public HeroType FriendlyHeroType { get; private set; }

	public string MenuPictureName { get; private set; }

	public int HighestStartCheckpointId { get; private set; }

	public LevelType(string name, string subName, string sceneName, int id, bool isCoopLevel, bool isVersusLevel, float defaultCameraSize = 4.5f, string menuPictureName = "", HeroType friendlyHeroType = null, int highestStartCheckpointId = 0)
	{
		Name = name;
		SubName = subName;
		SceneName = sceneName;
		Id = id;
		IsCoopLevel = isCoopLevel;
		IsVersusLevel = isVersusLevel;
		DefaultCameraSize = defaultCameraSize;
		MenuPictureName = menuPictureName;
		FriendlyHeroType = friendlyHeroType;
		HighestStartCheckpointId = highestStartCheckpointId;
	}
}
