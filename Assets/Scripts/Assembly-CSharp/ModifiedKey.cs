internal class ModifiedKey
{
	public string action = string.Empty;

	public string previousKey = string.Empty;

	public string newKey = string.Empty;

	public ModifiedKey(string action, string previousKey, string newKey)
	{
		this.action = action;
		this.previousKey = previousKey;
		this.newKey = newKey;
	}
}
