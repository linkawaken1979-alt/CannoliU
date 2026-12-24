using UnityEngine;

public class German
{
	public static GameLanguage CreateObject()
	{
		GameLanguage gameLanguage = new GameLanguage(SystemLanguage.German);
		gameLanguage.AddText("C_4_1_1", "Wer zum Teufel bist du?");
		gameLanguage.AddText("C_4_1_2", "Ich bin der Leichenbestatter und deine Kisten sind klar!");
		gameLanguage.AddText("C_4_1_3", "Was zum Teufel redest du da?");
		gameLanguage.AddText("C_4_1_4", "Du hast 5 Sekunden um mir zu sagen, wo du Frankie fest hältst,");
		gameLanguage.AddText("C_4_1_5", "bevor ich dich deinen eigenen Kunden zum Fraß vorwerfe. ");
		gameLanguage.AddText("C_4_1_6", "Was denkt dieser Kerl, wer er ist? Louie, Cheech, brecht seine Beine für mich, okay?!");
		gameLanguage.AddText("C_4_2_1", "Spuck\u00b4s aus, Frankie. Ich wusste, dass du was im Schilde führst!");
		gameLanguage.AddText("C_4_2_2", "Erst kommst du hier und redest verrücktes Zeug und plötzlich flippt die ganze Stadt aus.");
		gameLanguage.AddText("C_4_2_3", "Und jetzt sucht auch noch dieser Idiot nach dir. Worum geht\u00b4s hier eigentlich?");
		gameLanguage.AddText("C_4_2_4", "Sonny, bitte. Ich weiß von nichts, ich schöre. Ich... Ich...");
		gameLanguage.AddText("C_4_2_5", "Zwing mich nicht, dir was anzutun, Frankie, ich schwöre zu Gott. ");
		gameLanguage.AddText("C_4_2_6", "Hau ab, Alter. Ich übernehme von hier. ");
		gameLanguage.AddText("C_4_2_7", "Du traust dich noch was, hier einfach so reinzukommen!");
		gameLanguage.AddText("C_4_2_8", "Ich bring dir etwas Respekt bei und ich werde es genießen!");
		return gameLanguage;
	}
}
