using UnityEngine;

public abstract class ManagePlayersWindowBase : UIWindow
{
	protected bool isVersusPlayerSelection;

	private static float countDownTimer;

	protected static ManagePlayersWindowBase countingWindow;

	private static int prevCountDownNumber = 3;

	protected virtual void ToggleCountDown(bool state)
	{
		if (state)
		{
			countingWindow = this;
		}
		else
		{
			countingWindow = null;
		}
	}

	protected abstract void CountDownTimerEnded();

	protected abstract void UpdateCountDownText(int timeRemaining);

	protected void RememberVersusPlayerSelection()
	{
		if (isVersusPlayerSelection)
		{
			VersusSettings.activeVersusPlayers = true;
		}
	}

	protected void CheckToResetVersusPlayerSelection()
	{
		if (!isVersusPlayerSelection)
		{
			VersusSettings.activeVersusPlayers = false;
			PlayerContainerManager.Instance.ResetAICounter();
		}
	}

	public static bool ResetCounting()
	{
		if (countingWindow != null)
		{
			countDownTimer = 0f;
			countingWindow.ToggleCountDown(false);
			prevCountDownNumber = 3;
			return true;
		}
		return false;
	}

	public void UpdateCountDownTimer()
	{
		if (countingWindow == null || countingWindow != this)
		{
			return;
		}
		if (countDownTimer > 3f)
		{
			CountDownTimerEnded();
			if (ResetCounting())
			{
				return;
			}
		}
		int num = (int)(3f - countDownTimer);
		int num2 = num + 1;
		if ((float)num2 > 3f)
		{
			num2 = 3;
		}
		UpdateCountDownText(num2);
		countDownTimer += Time.deltaTime;
		if (num != prevCountDownNumber)
		{
			Data.countdownSoundType.PlayStationary3DSoundClip(default(Vector3));
		}
		prevCountDownNumber = num;
	}

	protected bool IsCounting()
	{
		return countingWindow != null;
	}

	protected void GoToLevelState()
	{
		Hide();
		if (MainMenuWindow.continueGameClicked)
		{
			OnContinueGame();
		}
		else if (MainMenuWindow.newGameClicked)
		{
			if (Data.PROMO_DEMO)
			{
				MainMenuGameState.Instance.OnNewGame(Data.stripclubDemoLevelType);
			}
			else
			{
				MainMenuGameState.Instance.OnNewGame(Data.boatLevelType);
			}
		}
		else
		{
			MainMenuGameState.Instance.OnNewGame(Data.GetLevelType(MainMenuGameState.selectedLevelIndex));
		}
	}

	protected void OnContinueGame()
	{
		LevelSave lastCheckpointSave = SaveLoad.GetLastCheckpointSave();
		GameState.master.ChangeGameStateWithLoadingScreen(new LevelGameState(lastCheckpointSave, lastCheckpointSave.difficultyType));
	}
}
