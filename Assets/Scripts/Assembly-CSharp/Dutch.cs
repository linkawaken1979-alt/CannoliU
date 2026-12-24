using UnityEngine;

public class Dutch
{
	public static GameLanguage CreateObject()
	{
		GameLanguage gameLanguage = new GameLanguage(SystemLanguage.Dutch);
		gameLanguage.AddText("C_4_1_1", "Wie ben jij?");
		gameLanguage.AddText("C_4_1_2", "Ik ben de begrafenisondernemer en jullie kisten staan klaar!");
		gameLanguage.AddText("C_4_1_3", "Waar heb je het over?");
		gameLanguage.AddText("C_4_1_4", "Je hebt 5 seconden om me te zeggen waar je Frankie gevangen houdt?");
		gameLanguage.AddText("C_4_1_5", "voor ik je aan je eigen klanten voer.");
		gameLanguage.AddText("C_4_1_6", "Wie denkt deze kerel dat hij is? Louie, Cheech, breek zijn benen voor mij.");
		gameLanguage.AddText("C_4_2_1", "Biecht op Frankie. Ik wist dat je iets in je schild voerde.");
		gameLanguage.AddText("C_4_2_2", "Eerst kom je hier wat raaskallen en plotseling staat heel de stad op zijn kop.");
		gameLanguage.AddText("C_4_2_3", "En nu zoekt deze gek naar je. Wat heeft dat te betekenen?");
		gameLanguage.AddText("C_4_2_4", "Sonny, astublieft. Ik weet niks. Ik zweer het.");
		gameLanguage.AddText("C_4_2_5", "Maak me niet kwaad Frankie.");
		gameLanguage.AddText("C_4_2_6", "Oprotten jij randdebiel, ik neem het over van hier.");
		gameLanguage.AddText("C_4_2_7", "Je hebt lef, hier zo durven binnen lopen!");
		gameLanguage.AddText("C_4_2_8", "Ik zal je met plezier wat respect bijbrengen!");
		gameLanguage.AddText("C_4_3_1", "Er zaten meer hersenen in zijn kop dan ik dacht.");
		gameLanguage.AddText("C_4_3_2", "Dank je, ik dacht dat ze me gingen afmaken.");
		gameLanguage.AddText("C_4_3_3", "Laat zitten. Laten we vertrekken voordat ze doorhebben wat er gebeurd is.");
		gameLanguage.AddText("C_4_3_4", "Wacht op mij!");
		return gameLanguage;
	}
}
