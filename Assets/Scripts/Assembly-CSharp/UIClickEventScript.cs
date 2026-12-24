using UnityEngine;

public class UIClickEventScript : MonoBehaviour
{
	public UIManager.ClickEvent onClick;

	private void OnClick()
	{
		onClick();
	}
}
