using UnityEngine;

public class LanguageBtnInfo : MonoBehaviour
{
	public LanguageCode languageCode;

	public bool enabledForAllPlatforms = true;

	[HideInInspector]
	public bool enabledForPC = true;

	[HideInInspector]
	public bool enabledForConsoles = true;

	public bool IsEnabled()
	{
		bool flag = enabledForAllPlatforms;
		if (!flag)
		{
			flag = enabledForConsoles;
		}
		return flag;
	}

	public void Awake()
	{
		GetComponent<UIButton>().enabled = IsEnabled();
		GetComponent<UILabel>().enabled = IsEnabled();
	}
}
