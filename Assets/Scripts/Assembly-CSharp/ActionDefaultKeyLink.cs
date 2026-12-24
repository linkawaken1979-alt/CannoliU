public class ActionDefaultKeyLink
{
	public string Action { get; private set; }

	public string ActionDescription { get; private set; }

	public string DefaultKey { get; private set; }

	public bool VisibleInMenu { get; private set; }

	public ActionDefaultKeyLink(string action, string actionDescription, string defaultKey, bool visibleInMenu = true)
	{
		Action = action;
		ActionDescription = actionDescription;
		DefaultKey = defaultKey;
		VisibleInMenu = visibleInMenu;
	}
}
