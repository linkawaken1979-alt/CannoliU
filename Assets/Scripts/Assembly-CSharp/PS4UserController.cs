#if UNITY_PS4
using UnityEngine.PS4;
#else
using UnityEngine;
#endif

public class PS4UserController
{
#if UNITY_PS4
	public PS4Input.LoggedInUser Info { get; private set; }

	public uint JoyStickID { get; private set; }

	public PS4UserController(uint joyStickID, PS4Input.LoggedInUser userDetail)
	{
		JoyStickID = joyStickID;
		Info = userDetail;
	}
#else
	public struct UserInfo
	{
		public int userId;

		public string userName;
	}

	public UserInfo Info { get; private set; }

	public uint JoyStickID { get; private set; }

	public PS4UserController(uint joyStickID)
	{
		JoyStickID = joyStickID;
		Info = default(UserInfo);
	}
#endif

	public KeybindingType GetKeyBindings()
	{
		return Data.KeybindingTypeId2Object((Data.KeybindingTypeId)SettingsSave.playerKeybindingTypes[JoyStickID]);
	}
}
