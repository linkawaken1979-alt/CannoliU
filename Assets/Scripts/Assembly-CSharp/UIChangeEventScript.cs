using UnityEngine;

public class UIChangeEventScript : MonoBehaviour
{
	public UIManager.ChangeEvent onChange;

	private void OnChange()
	{
		Debug.Log("OnChange triggered");
		onChange();
	}

	private void OnSelectionChange()
	{
		Debug.Log("OnSelectionChange triggered");
		onChange();
	}
}
