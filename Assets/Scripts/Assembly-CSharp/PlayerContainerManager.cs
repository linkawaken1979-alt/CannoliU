using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerContainerManager
{
	private class AIGenerator
	{
		private const uint defaultAIJoystickID = 12345u;

		private const int counterBeginValue = 0;

		private static AIGenerator instance;

		private int counter;

		private uint latestAIJoystickID = 12345u;

		public static AIGenerator Instance
		{
			get
			{
				if (instance == null)
				{
					instance = new AIGenerator();
				}
				return instance;
			}
		}

		public uint LatestAIJoystickID
		{
			get
			{
				latestAIJoystickID = (uint)(12345 + (counter - 1));
				return latestAIJoystickID;
			}
		}

		public string GetLatestName()
		{
			return Language.Get("AI_ENEMY") + " " + counter;
		}

		public void AddAI()
		{
			counter++;
		}

		public void RemoveAI()
		{
			if (counter > 0)
			{
				counter--;
			}
		}

		public void ResetCounter()
		{
			counter = 0;
		}
	}

	public delegate void OnUpdatePicture(GameObject containerGO, string picName);

	public delegate void UpdatePlayerContainer(PlayerContainer container);

	public delegate void ResetPlayerContainerTrigger(PlayerContainer container);

	public delegate void OnUpdateUnOccupiedContainer(PlayerContainer container);

	public delegate void TriggerContainerCallback(PlayerContainer container);

	private static PlayerContainerManager instance;

	private PlayerContainer[] playerContainers = new PlayerContainer[4];

	private List<int> addedPlayerJoystickIDs = new List<int>();

	private bool addedEventsToControllerManager;

	private List<int> disconnectedUserContainerIds = new List<int>();

	public static PlayerContainerManager Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new PlayerContainerManager();
			}
			return instance;
		}
	}

	public event OnUpdatePicture onUpdatePicture;

	public event UpdatePlayerContainer onUpdatePlayerContainer;

	public event ResetPlayerContainerTrigger onResetPlayerContainer;

	public event OnUpdateUnOccupiedContainer onUpdateUnOccupiedContainer;

	private event TriggerContainerCallback triggerContainerGOCallback;

	protected PlayerContainerManager()
	{
	}

	public void AddAIToContainer(bool isVersusSelection)
	{
		AIGenerator.Instance.AddAI();
		AddPlayerToContainer(AIGenerator.Instance.GetLatestName(), 99999, AIGenerator.Instance.LatestAIJoystickID, isVersusSelection);
	}

	public bool RemoveLatestAIFromContainer()
	{
		return UnlistUserFromContainer(AIGenerator.Instance.LatestAIJoystickID);
	}

	public void ResetAICounter()
	{
		AIGenerator.Instance.ResetCounter();
	}

	public void TriggerContainerCallbacks(TriggerContainerCallback callback)
	{
		if (callback != null)
		{
			triggerContainerGOCallback = (TriggerContainerCallback)Delegate.Combine(triggerContainerGOCallback, callback);
			for (int i = 0; i < playerContainers.Length; i++)
			{
				triggerContainerGOCallback(playerContainers[i]);
			}
			triggerContainerGOCallback = (TriggerContainerCallback)Delegate.Remove(triggerContainerGOCallback, callback);
		}
	}

	private GameObject FindPlayerContainer(int index)
	{
		return GameObject.Find("Player" + (index + 1) + "Btn");
	}

	public void CreatePlayerContainers()
	{
		disconnectedUserContainerIds.Clear();
		addedPlayerJoystickIDs.Clear();
		for (int i = 0; i < playerContainers.Length; i++)
		{
			playerContainers[i] = new PlayerContainer(i, FindPlayerContainer(i), false, 0u, 0);
			ResetPlayerContainer(i, false);
		}
	}

	public void ResetPlayerContainers()
	{
		disconnectedUserContainerIds.Clear();
		addedPlayerJoystickIDs.Clear();
		for (int i = 0; i < playerContainers.Length; i++)
		{
			if (playerContainers[i] != null)
			{
				ResetPlayerContainer(i);
			}
		}
	}

	public int AmountOccupiedContainers()
	{
		int num = 0;
		for (int i = 0; i < playerContainers.Length; i++)
		{
			if (playerContainers[i] != null && playerContainers[i].Occupied)
			{
				num++;
			}
		}
		return num;
	}

	public int AmountSpecificOccupiedContainers(bool isPlayer = true)
	{
		int num = 0;
		for (int i = 0; i < playerContainers.Length; i++)
		{
			if (playerContainers[i] != null && playerContainers[i].Occupied && ((!isPlayer) ? playerContainers[i].IsAI : playerContainers[i].IsPlayer))
			{
				num++;
			}
		}
		return num;
	}

	private int GetNextAvailablePlayerContainerIndex()
	{
		int result = -1;
		for (int i = 0; i < playerContainers.Length; i++)
		{
			if (playerContainers[i] != null && !playerContainers[i].Occupied)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public bool GetNextUnOccupiedContainer(out PlayerContainer outContainer)
	{
		outContainer = null;
		int nextAvailablePlayerContainerIndex = GetNextAvailablePlayerContainerIndex();
		if (nextAvailablePlayerContainerIndex == -1)
		{
			return false;
		}
		outContainer = playerContainers[nextAvailablePlayerContainerIndex];
		return true;
	}

	public void UpdatePlayerContainers()
	{
		for (int i = 0; i < playerContainers.Length; i++)
		{
			if (disconnectedUserContainerIds.Contains(i))
			{
				ResetPlayerContainer(i, false);
				continue;
			}
			if (playerContainers[i] == null)
			{
				playerContainers[i] = new PlayerContainer(i, FindPlayerContainer(i), false, 0u, 0);
				ResetPlayerContainer(i, false);
			}
			else
			{
				playerContainers[i].GO = FindPlayerContainer(i);
			}
			if (playerContainers[i].Occupied)
			{
				if (onUpdatePlayerContainer != null)
				{
					onUpdatePlayerContainer(playerContainers[i]);
				}
				UpdatePicture(i, playerContainers[i].PictureID);
			}
			else if (onUpdateUnOccupiedContainer != null)
			{
				onUpdateUnOccupiedContainer(playerContainers[i]);
			}
		}
		disconnectedUserContainerIds.Clear();
	}

	public PlayerContainer GetContainerByID(int index)
	{
		if (index > 3)
		{
			return null;
		}
		return playerContainers[index];
	}

	public void AddPlayerToContainer(string userName, int userID, uint joystickID, bool isVersusSelection)
	{
		int nextAvailablePlayerContainerIndex = GetNextAvailablePlayerContainerIndex();
		playerContainers[nextAvailablePlayerContainerIndex].JoystickID = joystickID;
		playerContainers[nextAvailablePlayerContainerIndex].UserID = userID;
		playerContainers[nextAvailablePlayerContainerIndex].Occupied = true;
		playerContainers[nextAvailablePlayerContainerIndex].UserName = userName;
		if (joystickID == AIGenerator.Instance.LatestAIJoystickID)
		{
			playerContainers[nextAvailablePlayerContainerIndex].IsAI = true;
			UpdatePicture(nextAvailablePlayerContainerIndex, PlayerContainer.questionMarkID);
		}
		else
		{
			playerContainers[nextAvailablePlayerContainerIndex].IsAI = false;
			ChangeContainerPicture(nextAvailablePlayerContainerIndex, 1, isVersusSelection);
			addedPlayerJoystickIDs.Add((int)joystickID);
		}
		if (onUpdatePlayerContainer != null)
		{
			onUpdatePlayerContainer(playerContainers[nextAvailablePlayerContainerIndex]);
		}
	}

	private void ResetPlayerContainer(int containerIndex, bool removeFromAIGeneratorIfAI = true)
	{
		if (playerContainers[containerIndex].IsPlayer)
		{
			addedPlayerJoystickIDs.Remove((int)playerContainers[containerIndex].JoystickID);
		}
		playerContainers[containerIndex].JoystickID = 99999u;
		playerContainers[containerIndex].Occupied = false;
		playerContainers[containerIndex].PictureID = -1;
		playerContainers[containerIndex].UserName = "dummy";
		playerContainers[containerIndex].UserID = -1;
		playerContainers[containerIndex].IsQuestionMarkID = false;
		if (playerContainers[containerIndex].IsAI)
		{
			if (removeFromAIGeneratorIfAI)
			{
				AIGenerator.Instance.RemoveAI();
			}
			playerContainers[containerIndex].IsAI = false;
		}
		if (onResetPlayerContainer != null)
		{
			onResetPlayerContainer(playerContainers[containerIndex]);
		}
	}

	public bool RemoveLatestPlayerFromContainer()
	{
		for (int num = playerContainers.Length - 1; num >= 0; num--)
		{
			if (playerContainers[num] != null && playerContainers[num].Occupied && playerContainers[num].IsPlayer && playerContainers[num].JoystickID == addedPlayerJoystickIDs[addedPlayerJoystickIDs.Count - 1])
			{
				ResetPlayerContainer(num);
				return true;
			}
		}
		return false;
	}

	public bool UnlistUserFromContainer(uint joystickID, bool removeFromAIGeneratorIfAI = true)
	{
		if (GetContainerIndexForJoystickID(joystickID) >= 0)
		{
			ResetPlayerContainer(GetContainerIndexForJoystickID(joystickID), removeFromAIGeneratorIfAI);
			return true;
		}
		return false;
	}

	public bool GetContainerForHeroIndex(int heroIndex, out PlayerContainer container)
	{
		container = null;
		for (int i = 0; i < playerContainers.Length; i++)
		{
			if (playerContainers[i].HeroIndex == heroIndex)
			{
				container = playerContainers[i];
				return true;
			}
		}
		return false;
	}

	public int GetContainerIndexForJoystickID(uint joystickID)
	{
		for (int num = playerContainers.Length - 1; num >= 0; num--)
		{
			if (joystickID == playerContainers[num].JoystickID)
			{
				return num;
			}
		}
		return -1;
	}

	public int GetContainerIndexForUserID(int userID)
	{
		for (int i = 0; i < playerContainers.Length; i++)
		{
			if (userID == playerContainers[i].UserID)
			{
				return i;
			}
		}
		return -1;
	}

	public bool GetJoystickIDForUserID(int userID, out uint joystickID)
	{
		joystickID = 99999u;
		for (int i = 0; i < playerContainers.Length; i++)
		{
			if (playerContainers[i].UserID == userID)
			{
				joystickID = playerContainers[i].JoystickID;
				return true;
			}
		}
		return false;
	}

	private void ChangeContainerPicture(int containerIndex, int increment, bool isVersusSelection)
	{
		int num = Data.versusHeroTypes.Length + 1;
		int num2 = playerContainers[containerIndex].PictureID;
		int num3 = 0;
		bool flag = true;
		do
		{
			num2 += increment;
			num2 %= num;
			if (num2 < 0)
			{
				num2 += num;
			}
			num3++;
		}
		while (!CheckIfValidForGameMode(num2, isVersusSelection) || (CheckIfPictureIDUsed(num2) && num3 < num * 2));
		UpdatePicture(containerIndex, num2);
	}

	private void UpdatePicture(int containerIndex, int pictureID)
	{
		string pictureName = GetPictureName(pictureID);
		if (onUpdatePicture != null)
		{
			onUpdatePicture(playerContainers[containerIndex].GO, pictureName);
		}
		playerContainers[containerIndex].PictureID = pictureID;
	}

	private bool CheckIfValidForGameMode(int id, bool isVersusSelection)
	{
		if (id == PlayerContainer.questionMarkID)
		{
			return true;
		}
		if (id >= 0 && id < PlayerContainer.questionMarkID)
		{
			if (isVersusSelection)
			{
				return true;
			}
			return Data.versusHeroTypes[id].CanBeSelectedInCampaign;
		}
		return false;
	}

	public void ChangeUsersPicture(uint joystickID, bool isVersusSelection)
	{
		int containerIndexForJoystickID = GetContainerIndexForJoystickID(joystickID);
		if (containerIndexForJoystickID >= 0)
		{
			ChangeContainerPicture(containerIndexForJoystickID, 1, isVersusSelection);
		}
		else
		{
			Debug.Log("containerIndex issue " + containerIndexForJoystickID);
		}
	}

	public void ChangeUsersPicture(int containerID, int increment, bool isVersusSelection)
	{
		ChangeContainerPicture(containerID, increment, isVersusSelection);
	}

	public void ChangeUsersPicture(int containerID, bool isVersusSelection)
	{
		ChangeContainerPicture(containerID, 1, isVersusSelection);
	}

	private string GetPictureName(int id)
	{
		if (id == PlayerContainer.questionMarkID)
		{
			return "EmptyHealthbarPicQuestionmark";
		}
		if (id >= 0 && id < PlayerContainer.questionMarkID)
		{
			return Data.versusHeroTypes[id].UnitType.UnitUIType.PicName;
		}
		return "INVALID ID";
	}

	private bool CheckIfPictureIDUsed(int id)
	{
		for (int i = 0; i < playerContainers.Length; i++)
		{
			if (playerContainers[i].PictureID == id && id != PlayerContainer.questionMarkID)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckIfPictureIDUsed(List<int> IDList, int id)
	{
		for (int i = 0; i < IDList.Count; i++)
		{
			if (IDList[i] == id)
			{
				return true;
			}
		}
		return false;
	}

	public void ResetAllQuestionMarks()
	{
		for (int i = 0; i < playerContainers.Length; i++)
		{
			if (playerContainers[i].IsQuestionMarkID)
			{
				UpdatePicture(i, PlayerContainer.questionMarkID);
			}
		}
	}

	public void ToggleAddRemoveLabels(bool state)
	{
		for (int i = 0; i < playerContainers.Length; i++)
		{
			if (playerContainers[i].Occupied)
			{
				playerContainers[i].GO.transform.Find("removeUserLbl").gameObject.SetActive(!state);
			}
			else
			{
				playerContainers[i].GO.transform.Find("pressToStartLbl").gameObject.SetActive(!state);
			}
		}
	}

	public void CleanUnwantedUsers()
	{
		for (int i = 0; i < playerContainers.Length; i++)
		{
			PlayerContainer playerContainer = playerContainers[i];
			if (playerContainer != null && playerContainer.IsPlayer)
			{
				Debug.Log("userId: " + playerContainer.UserID + " joystickID: " + UserControllerManager.Instance.GetPairedJoystickIDForUserID(playerContainer.UserID));
				if (UserControllerManager.Instance.GetPairedJoystickIDForUserID(playerContainer.UserID) == 99999)
				{
					ResetPlayerContainer(i);
				}
			}
		}
	}

	public void ToggleQMarksIntoCharacters(bool isVersusSelection)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < playerContainers.Length; i++)
		{
			if (!playerContainers[i].Occupied)
			{
				continue;
			}
			int num = playerContainers[i].PictureID;
			if (num == PlayerContainer.questionMarkID)
			{
				int num2 = PlayerContainer.questionMarkID - 1;
				playerContainers[i].IsQuestionMarkID = true;
				int num3 = 0;
				for (int j = 0; j <= num2; j++)
				{
					if (CheckIfValidForGameMode(j, isVersusSelection) && !CheckIfPictureIDUsed(j) && !CheckIfPictureIDUsed(list, j))
					{
						num3++;
						if (UnityEngine.Random.Range(0, num3) == 0)
						{
							num = j;
						}
					}
				}
				list.Add(num);
			}
			else
			{
				playerContainers[i].IsQuestionMarkID = false;
			}
			UpdatePicture(i, num);
			playerContainers[i].HeroIndex = i;
		}
	}

	public void SynchroniseContainerDataWithControllerManager()
	{
		UserControllerManager.Instance.ClearPairedUsersList();
		int num = 0;
		for (int i = 0; i < playerContainers.Length; i++)
		{
			if (playerContainers[i].Occupied)
			{
				UserControllerManager.Instance.AddUser(playerContainers[i].UserID, playerContainers[i].JoystickID, playerContainers[i].PictureID, num);
				num++;
			}
		}
		SettingsSave.AMOUNT_PLAYERS = num;
	}

	public string FindUsernameForJoystickID(uint joystickID)
	{
		for (int i = 0; i < playerContainers.Length; i++)
		{
			if (playerContainers[i].JoystickID == joystickID)
			{
				return playerContainers[i].UserName;
			}
		}
		return "TestName";
	}

	public void AddStateChangeEventsToUserControllerManager()
	{
		if (!addedEventsToControllerManager)
		{
			UserControllerManager.Instance.OnUserStateChanged += OnUserStateChanged;
			UserControllerManager.Instance.OnJoystickStateChanged += OnJoystickStateChanged;
			UserControllerManager.Instance.OnJoystickTakeOver += OnJoystickTakeOver;
			addedEventsToControllerManager = true;
		}
	}

	public void RemoveStateChangeEventsFromUserControllerManager()
	{
		if (addedEventsToControllerManager)
		{
			UserControllerManager.Instance.OnUserStateChanged -= OnUserStateChanged;
			UserControllerManager.Instance.OnJoystickStateChanged -= OnJoystickStateChanged;
			UserControllerManager.Instance.OnJoystickTakeOver -= OnJoystickTakeOver;
			addedEventsToControllerManager = false;
		}
	}

	private void OnUserStateChanged(int userID, bool signedin)
	{
	}

	private void OnJoystickStateChanged(uint joystickID, bool connected)
	{
		int containerIndexForJoystickID = GetContainerIndexForJoystickID(joystickID);
		if (containerIndexForJoystickID == -1)
		{
			return;
		}
		if (connected)
		{
			if (disconnectedUserContainerIds.Remove(containerIndexForJoystickID))
			{
				OnScreenLog.Add("PlayerContainerManager: Removed RemovalFlag containerID  " + containerIndexForJoystickID + " for joystickID " + joystickID);
			}
		}
		else
		{
			disconnectedUserContainerIds.Add(containerIndexForJoystickID);
			OnScreenLog.Add("PlayerContainerManager: Added RemovalFlag containerID  " + containerIndexForJoystickID + " for joystickID " + joystickID);
		}
	}

	public bool OnJoystickTakeOver(uint oldJoystickID, uint newJoystickID, int newUserID)
	{
		int containerIndexForJoystickID = GetContainerIndexForJoystickID(oldJoystickID);
		if (containerIndexForJoystickID != -1)
		{
			OnScreenLog.Add("PlayerContainerManager: OnJoystickTakeOver() - Found container for joystickID " + oldJoystickID);
			PlayerContainer playerContainer = playerContainers[containerIndexForJoystickID];
			playerContainer.JoystickID = newJoystickID;
			playerContainer.UserID = newUserID;
			playerContainer.UserName = UserControllerManager.Instance.GetUsernameForJoystickID((int)newJoystickID);
			if (disconnectedUserContainerIds.Remove(containerIndexForJoystickID))
			{
				OnScreenLog.Add("PlayerContainerManager: OnJoystickTakeOver() - Removed RemovalFlag containerID  " + containerIndexForJoystickID + " for old joystickID " + oldJoystickID);
			}
			return true;
		}
		return false;
	}
}
