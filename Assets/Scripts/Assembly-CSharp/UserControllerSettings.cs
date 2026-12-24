public class UserControllerSettings
{
	public int userID = -1;

	public uint joystickID = 99999u;

	public int heroTypeIndex = -1;

	public int heroIndex;

	public bool UserSignedOut;

	public bool ControllerDisconnected;

	public bool KeybindingsUpdateRequired;

	public UserControllerSettings(int userID, uint joystickID, int heroTypeIndex, int heroIndex)
	{
		this.userID = userID;
		this.joystickID = joystickID;
		this.heroTypeIndex = heroTypeIndex;
		this.heroIndex = heroIndex;
	}
}
