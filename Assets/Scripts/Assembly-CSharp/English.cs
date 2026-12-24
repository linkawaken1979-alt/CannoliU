using UnityEngine;

public class English
{
	public static GameLanguage CreateObject()
	{
		GameLanguage gameLanguage = new GameLanguage(SystemLanguage.English);
		gameLanguage.AddText("C_4_1_1", "Who the hell are you?");
		gameLanguage.AddText("C_4_1_2", "I’m the undertaker, and your boxes are ready! ");
		gameLanguage.AddText("C_4_1_3", "What are you talking about?");
		gameLanguage.AddText("C_4_1_4", "You got 5 seconds to tell me where you’re holding Frankie");
		gameLanguage.AddText("C_4_1_5", "before i feed you to your own customers.");
		gameLanguage.AddText("C_4_1_6", "Who does this guy think he is? Louie, Cheech, break his legs for me will ya!");
		gameLanguage.AddText("C_4_2_1", "Spill it Frankie, I knew you were up to no good.");
		gameLanguage.AddText("C_4_2_2", "First you show up talking crazy and suddenly every crumb in the city goes bananas.");
		gameLanguage.AddText("C_4_2_3", "And now this whack-job out there lookin’ for you.  What’s that all ‘bout huh?");
		gameLanguage.AddText("C_4_2_4", "Sonny, please. I dunno nothin’, I swear. I… I…");
		gameLanguage.AddText("C_4_2_5", "Don’t make me hurt you Frankie, I swear to god.");
		gameLanguage.AddText("C_4_2_6", "Hit the bricks, punk. I’ll take it from here.");
		gameLanguage.AddText("C_4_2_7", "You got some balls you, walkin’ in here like that!");
		gameLanguage.AddText("C_4_2_8", "I’m gonna teach you some respect and i’m gonna have fun doin’ it!");
		gameLanguage.AddText("C_4_3_1", "He had more brains than I thought.");
		gameLanguage.AddText("C_4_3_2", "Thank God mister, they was gonna wack me.");
		gameLanguage.AddText("C_4_3_3", "Don't mention it. Now let's get out of here before they realise what hit them.");
		gameLanguage.AddText("C_4_3_4", "Wait for me!");
		return gameLanguage;
	}
}
