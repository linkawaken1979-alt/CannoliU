using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class VersusScoreWindow : UIWindow
{
	private class VersusRankItem
	{
		private const string nameLabelSuffix = "NameLabel";

		private const string killLabelSuffix = "KillsLabel";

		private const string deathLabelSuffix = "DeathsLabel";

		private const string suicideSuffix = "SuicidesLabel";

		private const string picSuffix = "Picture";

		private const string scoreSuffix = "ScoreLabel";

		public static Transform windowRoot;

		private UILabel playerNameLabel;

		private UILabel playerKillsLabel;

		private UILabel playerDeathsLabel;

		private UILabel playerSuicidesLabel;

		private UILabel playerScoreLabel;

		private UISprite playerPicture;

		public VersusRankItem(string player, Hero hero)
		{
			UIManager instance = UIManager.Instance;
			playerNameLabel = instance.FindLabel(windowRoot, player + "NameLabel");
			playerKillsLabel = instance.FindLabel(windowRoot, player + "KillsLabel");
			playerDeathsLabel = instance.FindLabel(windowRoot, player + "DeathsLabel");
			playerPicture = instance.FindSprite(windowRoot, player + "Picture");
			playerScoreLabel = instance.FindLabel(windowRoot, player + "ScoreLabel");
			playerSuicidesLabel = instance.FindLabel(windowRoot, player + "SuicidesLabel");
			if (hero != null)
			{
				string empty = string.Empty;
				PlayerContainer container;
				empty = ((!PlayerContainerManager.Instance.GetContainerForHeroIndex(hero.HeroIndex, out container)) ? (string.Empty + hero.HeroType.UnitType.Name) : container.UserName);
				playerNameLabel.text = empty;
				playerKillsLabel.text = string.Empty + hero.Kills;
				playerDeathsLabel.text = string.Empty + hero.Deaths;
				playerPicture.spriteName = hero.HeroType.UnitType.UnitUIType.PicName;
				playerSuicidesLabel.text = string.Empty + hero.SuicideDeaths;
				playerScoreLabel.text = string.Empty + hero.Score;
			}
			else
			{
				SetActive(false);
			}
		}

		public void SetActive(bool activate)
		{
			playerNameLabel.transform.parent.gameObject.SetActive(activate);
		}
	}

	private const string versusScoreMenu = "VersusScoreMenu";

	private VersusRankItem[] versusRankings = new VersusRankItem[4];

	public VersusScoreWindow(UIManager.ClickEvent exitToVersusMenu, UIManager.ClickEvent restartLevel)
	{
		UIManager.Instance.ActivateMenu("HUD", false);
		Open();
		UIManager.Instance.AddClickEvent(UIManager.Instance.FindButton(menu, "BackBtn"), exitToVersusMenu);
		UIManager.Instance.AddClickEvent(UIManager.Instance.FindButton(menu, "RestartBtn"), restartLevel);
		Time.timeScale = 0f;
		LevelGameState.Instance.StopRumbleForAllConsoleControllers();
	}

	public override void Hide()
	{
		base.Hide();
		UIManager.Instance.ActivateMenu("VersusScoreMenu", false);
		UIManager.Instance.ActivateMenu("HUD", true);
		for (int i = 0; i < versusRankings.Length; i++)
		{
			versusRankings[i].SetActive(true);
		}
	}

	public override void Close()
	{
		Time.timeScale = LevelGameState.Instance.NormalTimeScale;
		base.Close();
	}

	public override void Open()
	{
		base.Open();
		menu = UIManager.Instance.ActivateMenu("VersusScoreMenu", true).transform;
		List<Hero> heroes = LevelGameState.Instance.Heroes;
		heroes = (from b in heroes
			orderby b.Deaths
			orderby b.Kills descending
			orderby b.Score descending
			select b).ToList();
		VersusRankItem.windowRoot = menu;
		for (int num = 0; num < versusRankings.Length; num++)
		{
			Hero hero = null;
			if (num < heroes.Count)
			{
				hero = heroes[num];
			}
			versusRankings[num] = new VersusRankItem("P" + (num + 1), hero);
		}
	}
}
