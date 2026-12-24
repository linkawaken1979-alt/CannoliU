using UnityEngine;

public class UIHoldClickEventScript : MonoBehaviour
{
	public UIManager.ClickEvent onHold;

	public UIManager.ClickEvent onNotHolding;

	private bool isDown;

	private void OnPress(bool isDown)
	{
		this.isDown = isDown;
	}

	private void Update()
	{
		if (isDown)
		{
			if (onHold != null)
			{
				onHold();
			}
		}
		else if (onNotHolding != null)
		{
			onNotHolding();
		}
	}
}
