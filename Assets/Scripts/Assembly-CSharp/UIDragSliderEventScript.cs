using UnityEngine;

public class UIDragSliderEventScript : MonoBehaviour
{
	public UIManager.SliderEvent onChange;

	private void OnKey()
	{
		onChange();
	}
}
