using UnityEngine;

public abstract class GameState
{
	public static Master master;

	public static UIManager uiManager;

	public GameState()
	{
	}

	public virtual void Update()
	{
	}

	public virtual void FixedUpdate()
	{
	}

	public virtual void OnLevelWasLoaded(int level)
	{
	}

	public virtual AsyncOperation OnStateEnter()
	{
		return null;
	}

	public virtual void OnStateExit()
	{
	}

	public virtual void OnApplicationQuit()
	{
	}

	public virtual void OnApplicationFocus(bool focusState)
	{
	}
}
