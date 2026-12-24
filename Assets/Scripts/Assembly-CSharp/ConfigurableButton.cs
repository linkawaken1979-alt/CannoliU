using UnityEngine;

public class ConfigurableButton : MonoBehaviour
{
	public int order;

	public string KeyAction { get; private set; }

	public void UpdateSettings(ActionDefaultKeyLink keyInfo, bool showRawInput = false)
	{
		KeyAction = keyInfo.Action;
		base.transform.Find("ActionLbl").GetComponent<UILabel>().text = Language.Get(keyInfo.ActionDescription);
		string text = ((!showRawInput) ? Data.RawKeyFormatToText(cInput.GetText(KeyAction, 1), KeyAction) : cInput.GetText(KeyAction, 1));
		base.transform.Find("ButtonLbl").GetComponent<UILabel>().text = text;
	}

	public void SetWaitingForInput()
	{
		base.transform.Find("ButtonLbl").GetComponent<UILabel>().text = "-" + Language.Get("SELECT_NEW_INPUT") + "-";
	}
}
