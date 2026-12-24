using UnityEngine;

public class PlayerContainer
{
	public static int questionMarkID = Data.versusHeroTypes.Length;

	private bool isPlayer;

	private bool isQuestionMarkID;

	private int heroIndex = -1;

	public int PlayerContainerID { get; private set; }

	public GameObject GO { get; set; }

	public bool Occupied { get; set; }

	public uint JoystickID { get; set; }

	public int UserID { get; set; }

	public int PictureID { get; set; }

	public string UserName { get; set; }

	public bool IsPlayer
	{
		get
		{
			return isPlayer;
		}
		set
		{
			isPlayer = value;
		}
	}

	public bool IsAI
	{
		get
		{
			return !isPlayer;
		}
		set
		{
			isPlayer = !value;
		}
	}

	public bool IsQuestionMarkID
	{
		get
		{
			return isQuestionMarkID;
		}
		set
		{
			isQuestionMarkID = value;
		}
	}

	public int HeroIndex
	{
		get
		{
			return heroIndex;
		}
		set
		{
			heroIndex = value;
		}
	}

	public PlayerContainer(int ID, GameObject go, bool occupied, uint joystickID, int userID, int pictureID = -1, string userName = "dummy")
	{
		GO = go;
		Occupied = occupied;
		JoystickID = joystickID;
		UserID = userID;
		PictureID = pictureID;
		UserName = userName;
		PlayerContainerID = ID;
	}
}
