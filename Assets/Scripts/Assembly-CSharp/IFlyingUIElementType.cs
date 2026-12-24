using UnityEngine;

public interface IFlyingUIElementType
{
	bool UsesOriginalObject { get; }

	string PrefabPath { get; }

	float RandomStartRotation { get; }

	int GetAmountSpawned(int amount);

	float GetDelayBetweenSpawns();

	float RandomEndRotation(float startRotation);

	Vector3 EndScale(Vector3 beginScale);
}
