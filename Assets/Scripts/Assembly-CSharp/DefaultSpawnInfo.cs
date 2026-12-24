using UnityEngine;

public class DefaultSpawnInfo : ISpawnInfo
{
	private Data.SpawnType closerToGoal;

	private Data.SpawnType furtherFromGoal;

	public DefaultSpawnInfo(Data.SpawnType closerToGoal, Data.SpawnType furtherFromGoal)
	{
		this.closerToGoal = closerToGoal;
		this.furtherFromGoal = furtherFromGoal;
	}

	public bool ContainsPoint(Vector3 point)
	{
		return true;
	}

	public Data.SpawnType CloserToGoalSpawnType()
	{
		return closerToGoal;
	}

	public Data.SpawnType FurtherFromGoalSpawnType()
	{
		return furtherFromGoal;
	}
}
