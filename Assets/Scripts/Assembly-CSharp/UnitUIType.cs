public class UnitUIType
{
	public string PrefabName { get; private set; }

	public string PicName { get; private set; }

	public string DeadPicName { get; private set; }

	public HealthBarType HealthBarType { get; private set; }

	public UnitUIType(string prefabName, string picName, string deadPicName, HealthBarType healthBarType)
	{
		PrefabName = prefabName;
		PicName = picName;
		DeadPicName = deadPicName;
		HealthBarType = healthBarType;
	}
}
