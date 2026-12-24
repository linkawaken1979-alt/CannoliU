using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
[AddComponentMenu("UI/LocalizeM2H")]
public class UGUILocalizeM2H : MonoBehaviour
{
	public string key;

	private string sheet = "Localisation";

	private void OnEnable()
	{
		Localize();
	}

	private void Start()
	{
		Localize();
	}

	public void ChangedLanguage(LanguageCode code)
	{
		Localize();
	}

	public void Localize()
	{
		Text component = GetComponent<Text>();
		Texture component2 = GetComponent<Texture>();
		string text = (string.IsNullOrEmpty(key) ? string.Empty : (string.IsNullOrEmpty(sheet) ? Language.Get(key) : Language.Get(key, sheet)));
		if (component != null)
		{
			component.text = text;
		}
		else if (component2 != null)
		{
			component2.name = text;
		}
	}
}
