using UnityEngine;

public interface ISpawnInfo
{
	bool ContainsPoint(Vector3 point);

	Data.SpawnType CloserToGoalSpawnType();

	Data.SpawnType FurtherFromGoalSpawnType();
}
