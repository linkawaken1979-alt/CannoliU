using UnityEngine;

public interface IFlyingUIElement
{
	void StartFlying(Vector3 startPosition);

	void UpdateFlying(float percent);

	void StopFlying();
}
