using System;
using System.Collections.Generic;
using UnityEngine;

public static class PathManager
{
	public delegate float PathScore(LevelPath path, Vector2 start, Vector2 end, float pathDistance, float distanceSoFar);

	private static List<LevelPath> paths = new List<LevelPath>();

	private static List<LevelPathHelper> visited = new List<LevelPathHelper>();

	private static List<LevelPath> used = new List<LevelPath>();

	private static List<int> cameFrom = new List<int>();

	private static List<float> traveledScore = new List<float>();

	private static List<float> expectedScore = new List<float>();

	private static List<float> traveledDistance = new List<float>();

	public static LevelPathHelper LastGoalNode { get; private set; }

	public static void OnNewGameLevelWillLoad()
	{
		paths.Clear();
		LastGoalNode = null;
	}

	public static List<LevelPath> GetAllPaths()
	{
		return paths;
	}

	public static void RegisterNewPath(LevelPath path)
	{
		if (!paths.Contains(path))
		{
			paths.Add(path);
			if (path.Inverse != null)
			{
				paths.Add(path.Inverse);
			}
			if (path.source.isStartGoalNode)
			{
				SetStartGoalNode(path.source);
			}
			if (path.destination.isStartGoalNode)
			{
				SetStartGoalNode(path.destination);
			}
		}
	}

	public static void BeforeRemovingPath(LevelPath levelPath, bool alsoRemovingInverse)
	{
		if (LastGoalNode != null)
		{
			LastGoalNode.ResetDistanceToGoalNode();
		}
	}

	public static void AfterRemovingPath(LevelPath levelPath, bool alsoRemovingInverse)
	{
		paths.Remove(levelPath);
		if (alsoRemovingInverse && levelPath.Inverse != null)
		{
			paths.Remove(levelPath.Inverse);
		}
		if (LastGoalNode != null)
		{
			LastGoalNode.SetAsGoalNode();
		}
		ResetOvershootNodes(levelPath.source);
		ResetOvershootNodes(levelPath.destination);
	}

	private static void ResetOvershootNodes(LevelPathHelper overShootNode)
	{
		overShootNode.ResetOvershoot();
		ResetOvershootNodes(overShootNode, true);
		ResetOvershootNodes(overShootNode, false);
	}

	private static void ResetOvershootNodes(LevelPathHelper overShootNode, bool right)
	{
		overShootNode.ResetOvershoot();
		for (int i = 0; i < overShootNode.paths.Count; i++)
		{
			LevelPath levelPath = overShootNode.paths[i];
			if (levelPath.GoRight == right && !levelPath.noFloor && !levelPath.jumpAtEnd && !levelPath.noReturn && !levelPath.Inverse.jumpAtEnd)
			{
				ResetOvershootNodes(levelPath.destination, right);
			}
		}
	}

	public static void InitGoalNodes(LevelPathHelper newGoalNode)
	{
		if (newGoalNode != null)
		{
			LastGoalNode = newGoalNode;
		}
		if (LastGoalNode != null)
		{
			LastGoalNode.SetAsGoalNode();
		}
	}

	public static void ChangeGoalNode(LevelPathHelper newGoalNode)
	{
		if (newGoalNode != null && newGoalNode != LastGoalNode)
		{
			if (LastGoalNode != null)
			{
				LastGoalNode.ResetDistanceToGoalNode();
			}
			if (newGoalNode != null)
			{
				newGoalNode.SetAsGoalNode();
				LastGoalNode = newGoalNode;
			}
		}
	}

	private static void SetStartGoalNode(LevelPathHelper goalNode)
	{
		LastGoalNode = goalNode;
	}

	public static LevelPath GetClosestPath(Vector2 point)
	{
		float num = float.PositiveInfinity;
		float num2 = float.PositiveInfinity;
		LevelPath levelPath = null;
		LevelPath levelPath2 = null;
		for (int i = 0; i < paths.Count; i++)
		{
			LevelPath levelPath3 = paths[i];
			if (levelPath3.noFloor || levelPath3.noReturn)
			{
				if (levelPath2 == null || levelPath2.Inverse != levelPath3)
				{
					float num3 = levelPath3.SqrDistanceToPoint(point);
					if (num2 > num3)
					{
						levelPath2 = levelPath3;
						num2 = num3;
					}
				}
			}
			else if (levelPath == null || levelPath.Inverse != levelPath3)
			{
				float num4 = levelPath3.SqrDistanceToPoint(point);
				if (num > num4)
				{
					levelPath = levelPath3;
					num = num4;
				}
			}
		}
		if (levelPath2 == null)
		{
			return levelPath;
		}
		if (levelPath == null)
		{
			return levelPath2;
		}
		float num5 = Mathf.Sqrt(num2) + 0.63245f;
		float num6 = Mathf.Sqrt(num);
		if (num6 <= num5)
		{
			return levelPath;
		}
		return levelPath2;
	}

	public static LevelPath GetClosestPath(Vector2 point, out float safetyMargin)
	{
		float num = float.PositiveInfinity;
		float num2 = float.PositiveInfinity;
		float num3 = float.PositiveInfinity;
		float num4 = float.PositiveInfinity;
		LevelPath levelPath = null;
		LevelPath levelPath2 = null;
		for (int i = 0; i < paths.Count; i++)
		{
			LevelPath levelPath3 = paths[i];
			if (levelPath3.noFloor || levelPath3.noReturn)
			{
				if (levelPath2 == null || levelPath2.Inverse != levelPath3)
				{
					float num5 = levelPath3.SqrDistanceToPoint(point);
					if (num3 > num5)
					{
						levelPath2 = levelPath3;
						num4 = num3;
						num3 = num5;
					}
					else if (num4 > num5)
					{
						num4 = num5;
					}
				}
			}
			else if (levelPath == null || levelPath.Inverse != levelPath3)
			{
				float num6 = levelPath3.SqrDistanceToPoint(point);
				if (num > num6)
				{
					levelPath = levelPath3;
					num2 = num;
					num = num6;
				}
				else if (num2 > num6)
				{
					num2 = num6;
				}
			}
		}
		if (levelPath2 == null)
		{
			if (levelPath == null)
			{
				safetyMargin = 1f;
				return null;
			}
			float num7 = Mathf.Sqrt(num);
			float num8 = ((!float.IsPositiveInfinity(num2)) ? Mathf.Sqrt(num2) : num2);
			safetyMargin = Mathf.Abs(num8 - num7);
			return levelPath;
		}
		if (levelPath == null)
		{
			float num9 = Mathf.Sqrt(num3) + 0.63245f;
			float num10 = ((!float.IsPositiveInfinity(num4)) ? Mathf.Sqrt(num4) : num4) + 0.63245f;
			safetyMargin = Mathf.Abs(num10 - num9);
			return levelPath2;
		}
		float num11 = Mathf.Sqrt(num3) + 0.63245f;
		float num12 = Mathf.Sqrt(num);
		if (num12 <= num11)
		{
			float b = Mathf.Sqrt(num2);
			float num13 = Mathf.Min(num11, b);
			safetyMargin = Mathf.Abs(num13 - num12);
			return levelPath;
		}
		float b2 = Mathf.Sqrt(num4) + 0.63245f;
		float num14 = Mathf.Min(num12, b2);
		safetyMargin = Mathf.Abs(num14 - num11);
		return levelPath2;
	}

	public static void PredictRandomUnitPosition(Unit unit, Vector2[] predictions, float[] certainties, float timeStep)
	{
		LevelPath levelPath = unit.GetCurrentPath();
		Vector2 vector = unit.BottomPosition;
		Vector2 velocity = unit.Velocity;
		float x = velocity.x;
		int i = 0;
		UnitType unitType = unit.UnitType;
		float num = unitType.FallSpeedFactor * Physics2D.gravity.y;
		float num2 = 1f;
		if (levelPath == null || x == 0f)
		{
			if (unit.IsAirborn(true))
			{
				float num3 = num * timeStep;
				Vector2 centerFloor = levelPath.destination.CenterFloor;
				Vector2 centerFloor2 = levelPath.source.CenterFloor;
				float num4 = Mathf.Clamp01((vector.x - centerFloor2.x) / (centerFloor.x - centerFloor2.x));
				float num5 = centerFloor2.y * (1f - num4) + num4 * centerFloor.y;
				while (i < predictions.Length)
				{
					float num6 = vector.y + (velocity.y + num3 / 2f) * timeStep;
					num2 = (certainties[i] = num2 / (1f + timeStep));
					if (num6 <= num5)
					{
						vector.y = num5;
						predictions[i] = vector;
						i++;
						velocity.y = 0f;
						break;
					}
					vector.y = num6;
					predictions[i] = vector;
					i++;
					velocity.y += num3;
				}
			}
			for (; i < predictions.Length; i++)
			{
				predictions[i] = vector;
				float num7 = timeStep * (float)i;
				certainties[i] = 1f / (1f + num7 * num7 * num7);
			}
			return;
		}
		LevelPathHelper levelPathHelper = null;
		float num8 = 0f;
		bool flag = ((x != 0f) ? (x > 0f) : unit.FacingRight);
		if (levelPath.GoRight != flag && levelPath.Inverse != null)
		{
			levelPath = levelPath.Inverse;
		}
		flag = levelPath.GoRight;
		float maxSpeed = unitType.MaxSpeed;
		float num9 = (vector - levelPath.destination.CenterFloor).magnitude / maxSpeed;
		float airAcceleration = unitType.AirControl * unitType.MoveVelocity;
		float jumpVelocity = unitType.JumpVelocity;
		float fixedDeltaTime = Time.fixedDeltaTime;
		Vector2 centerFloor3 = levelPath.destination.CenterFloor;
		float num10 = (vector - levelPath.destination.CenterFloor).magnitude / maxSpeed;
		float num11 = 0f;
		if (unit.IsAirborn(true))
		{
			float num12 = num * timeStep;
			float num13 = x * timeStep;
			while (i < predictions.Length)
			{
				float num14 = vector.x + num13;
				float num15 = vector.y + (velocity.y + num12 / 2f) * timeStep;
				Vector2 centerFloor4 = levelPath.destination.CenterFloor;
				if (flag == centerFloor4.x < num14)
				{
					LevelPath levelPath2 = ((!flag) ? levelPath.destination.FirstOverShootPathLeft : levelPath.destination.FirstOverShootPathRight);
					if (levelPath2 != null)
					{
						levelPath = levelPath2;
						centerFloor4 = levelPath.destination.CenterFloor;
					}
				}
				Vector2 centerFloor5 = levelPath.source.CenterFloor;
				float num16 = Mathf.Clamp01((num14 - centerFloor5.x) / (centerFloor4.x - centerFloor5.x));
				float num17 = centerFloor5.y * (1f - num16) + num16 * centerFloor4.y;
				num2 = (certainties[i] = num2 / (1f + timeStep));
				if (num15 <= num17)
				{
					vector.x = num14;
					vector.y = num17;
					predictions[i] = vector;
					i++;
					velocity.y = 0f;
					break;
				}
				vector.x = num14;
				vector.y = num15;
				predictions[i] = vector;
				i++;
				velocity.y += num12;
			}
		}
		while (i < predictions.Length)
		{
			List<LevelPath> list = levelPath.destination.paths;
			LevelPath levelPath3 = null;
			float num18 = 0f;
			bool flag2 = false;
			for (int j = 0; j < list.Count; j++)
			{
				LevelPath candidatePath = list[j];
				if (candidatePath == levelPath.Inverse)
				{
					flag2 = true;
				}
				else if (candidatePath.CanUsePath(airAcceleration, maxSpeed, jumpVelocity, num, fixedDeltaTime))
				{
					float num19 = ((float)candidatePath.destination.paths.Count + 0.15f) * ((candidatePath.GoRight != flag) ? 0.4f : 1f);
					if (levelPathHelper != null && levelPathHelper.paths.Find((LevelPath p) => p.destination == candidatePath.destination) != null)
					{
						num19 *= 0.1f;
					}
					num18 += num19;
					if (UnityEngine.Random.Range(0f, num18) <= num19)
					{
						levelPath3 = candidatePath;
					}
				}
			}
			if (levelPath3 == null)
			{
				for (; i < predictions.Length; i++)
				{
					predictions[i] = vector;
					float num20 = timeStep * (float)i;
					certainties[i] = num2 / (1f + num20 * num20 * num20);
				}
				break;
			}
			centerFloor3 = levelPath.destination.CenterFloor;
			num10 = (vector - levelPath.destination.CenterFloor).magnitude / maxSpeed;
			num11 = 0f;
			while (i < predictions.Length && num10 + num8 >= timeStep * (1f + num11))
			{
				float num21 = ((1f + num11) * timeStep - num8) / num10;
				predictions[i] = vector * (1f - num21) + num21 * centerFloor3;
				num2 = (certainties[i] = num2 / (1f + num8));
				i++;
				num11++;
			}
			num8 += num10 - num11 * timeStep;
			levelPath = levelPath3;
			flag = levelPath.GoRight;
			vector = levelPath.source.CenterFloor;
			num2 /= (((!flag2) ? 0f : (-0.8f)) + (float)list.Count) * (1f + num9 * num9);
			levelPathHelper = levelPath.source;
		}
	}

	public static List<LevelPath> FindNewTarget<T>(T[] targets, Predicate<T> isValidTarget, Func<T, LevelPath> getClosestPath, Func<T, Vector3> getPosition, PathScore getPathScore, Func<T, float, float, float> getFinalScore, LevelPath startPath, Vector2 preciseStart, float airAcceleration, float maxMoveSpeed, float jumpVelocity, float gravityScale, out T bestTarget, out float bestScore)
	{
		if (startPath == null)
		{
			bestTarget = default(T);
			bestScore = float.PositiveInfinity;
			return null;
		}
		if (startPath.Inverse != null && startPath.Inverse.Id < startPath.Id)
		{
			startPath = startPath.Inverse;
		}
		visited.Clear();
		used.Clear();
		cameFrom.Clear();
		traveledScore.Clear();
		traveledDistance.Clear();
		PriorityQueue<int> priorityQueue = new PriorityQueue<int>((int i, int j) => traveledScore[i] <= traveledScore[j]);
		bestScore = float.PositiveInfinity;
		bestTarget = default(T);
		visited.Add(startPath.destination);
		float magnitude = (preciseStart - startPath.DestinationPosition).magnitude;
		float item = getPathScore(startPath, preciseStart, startPath.DestinationPosition, magnitude, 0f);
		traveledDistance.Add(magnitude);
		traveledScore.Add(item);
		used.Add(startPath);
		cameFrom.Add(-1);
		priorityQueue.Add(0);
		if (startPath.Inverse != null)
		{
			visited.Add(startPath.source);
			magnitude = (preciseStart - startPath.SourcePosition).magnitude;
			item = getPathScore(startPath.Inverse, preciseStart, startPath.SourcePosition, magnitude, 0f);
			traveledScore.Add(item);
			traveledDistance.Add(magnitude);
			used.Add(startPath.Inverse);
			cameFrom.Add(-1);
			priorityQueue.Add(1);
		}
		float gravity = Physics2D.gravity.y * gravityScale;
		while (!priorityQueue.IsEmpty())
		{
			int best = priorityQueue.GetBest();
			LevelPathHelper levelPathHelper = visited[best];
			float num = traveledScore[best];
			float num2 = traveledDistance[best];
			for (int num3 = 0; num3 < levelPathHelper.paths.Count; num3++)
			{
				LevelPath levelPath = levelPathHelper.paths[num3];
				if (levelPath.CanUsePath(airAcceleration, maxMoveSpeed, jumpVelocity, gravity, Time.fixedDeltaTime))
				{
					LevelPathHelper destination = levelPath.destination;
					int num4 = visited.IndexOf(destination);
					float num5 = num + getPathScore(levelPath, levelPath.source.CenterFloor, levelPath.destination.CenterFloor, levelPath.Distance, traveledDistance[best]);
					if (num4 < 0)
					{
						visited.Add(destination);
						used.Add(levelPath);
						cameFrom.Add(best);
						traveledScore.Add(num5);
						traveledDistance.Add(num2 + levelPath.Distance);
						priorityQueue.Add(visited.Count - 1);
					}
					else if (num5 < traveledScore[num4])
					{
						cameFrom[num4] = best;
						traveledScore[num4] = num5;
						traveledDistance[num4] = num2 + levelPath.Distance;
					}
				}
			}
		}
		int num6 = -1;
		foreach (T val in targets)
		{
			if (!isValidTarget(val))
			{
				continue;
			}
			LevelPath levelPath2 = getClosestPath(val);
			float num8;
			int num9;
			float arg;
			if (levelPath2 == startPath || levelPath2 == startPath.Inverse)
			{
				Vector2 vector = getPosition(val);
				num8 = (preciseStart - vector).magnitude;
				arg = getFinalScore(val, getPathScore(levelPath2, preciseStart, vector, num8, 0f), num8);
				num9 = -1;
			}
			else
			{
				int num10 = visited.IndexOf(levelPath2.source);
				if (num10 < 0)
				{
					continue;
				}
				int num11 = visited.IndexOf(levelPath2.destination);
				if (num11 < 0)
				{
					continue;
				}
				float num12 = traveledScore[num10];
				float num13 = traveledScore[num11];
				if (num12 <= num13)
				{
					num9 = num10;
					num8 = traveledDistance[num10] + (preciseStart - levelPath2.source.CenterFloor).magnitude;
					arg = num12;
				}
				else
				{
					num9 = num11;
					num8 = traveledDistance[num11] + (preciseStart - levelPath2.destination.CenterFloor).magnitude;
					arg = num13;
				}
			}
			arg = getFinalScore(val, num8, arg);
			if (arg < bestScore)
			{
				bestTarget = val;
				bestScore = arg;
				num6 = num9;
			}
		}
		if (bestTarget != null)
		{
			List<LevelPath> list = new List<LevelPath>();
			if (num6 < 0)
			{
				if (preciseStart.x < getPosition(bestTarget).x == startPath.GoRight)
				{
					list.Add(startPath);
				}
				else
				{
					list.Add(startPath.Inverse);
				}
			}
			else
			{
				LevelPath levelPath3 = getClosestPath(bestTarget);
				if (visited[num6] == levelPath3.source)
				{
					list.Add(levelPath3);
				}
				else
				{
					list.Add(levelPath3.Inverse);
				}
				for (int num14 = num6; num14 >= 0; num14 = cameFrom[num14])
				{
					list.Add(used[num14]);
				}
				list.Reverse();
			}
			return list;
		}
		return null;
	}

	public static List<LevelPath> GetPath(LevelPath startPath, LevelPath goalPath, Vector2 preciseStart, Vector2 preciseGoal, float airAcceleration, float maxMoveSpeed, float jumpVelocity, float gravityScale, bool returnBestPathWhenFailed)
	{
		if (startPath == null)
		{
			return null;
		}
		if (goalPath == null)
		{
			return null;
		}
		if (startPath == goalPath || startPath.Inverse == goalPath)
		{
			List<LevelPath> list = new List<LevelPath>(1);
			if (preciseStart.x <= preciseGoal.x == startPath.GoRight || startPath.Inverse == null)
			{
				list.Add(startPath);
			}
			else
			{
				list.Add(startPath.Inverse);
			}
			return list;
		}
		Func<Vector2, float> func = (Vector2 v2) => (v2 - preciseGoal).magnitude;
		visited.Clear();
		used.Clear();
		cameFrom.Clear();
		traveledScore.Clear();
		expectedScore.Clear();
		PriorityQueue<int> priorityQueue = new PriorityQueue<int>((int i, int j) => expectedScore[i] <= expectedScore[j]);
		visited.Add(startPath.destination);
		float magnitude = (preciseStart - startPath.DestinationPosition).magnitude;
		traveledScore.Add(magnitude);
		expectedScore.Add(magnitude + func(startPath.DestinationPosition));
		used.Add(startPath);
		cameFrom.Add(-1);
		priorityQueue.Add(0);
		if (startPath.Inverse != null)
		{
			visited.Add(startPath.source);
			magnitude = (preciseStart - startPath.SourcePosition).magnitude;
			traveledScore.Add(magnitude);
			expectedScore.Add(magnitude + func(startPath.SourcePosition));
			used.Add(startPath.Inverse);
			cameFrom.Add(-1);
			priorityQueue.Add(1);
		}
		float gravity = Physics2D.gravity.y * gravityScale;
		bool flag = !goalPath.noReturn || (goalPath.destination.CenterFloor - preciseGoal).sqrMagnitude < 0.39999297f;
		while (!priorityQueue.IsEmpty())
		{
			int best = priorityQueue.GetBest();
			LevelPathHelper levelPathHelper = visited[best];
			if (levelPathHelper == goalPath.source || (flag && levelPathHelper == goalPath.destination))
			{
				List<LevelPath> list2 = new List<LevelPath>();
				if (levelPathHelper == goalPath.source)
				{
					list2.Add(goalPath);
				}
				else if (goalPath.Inverse != null)
				{
					list2.Add(goalPath.Inverse);
				}
				for (int num = best; num >= 0; num = cameFrom[num])
				{
					list2.Add(used[num]);
				}
				list2.Reverse();
				return list2;
			}
			float num2 = traveledScore[best];
			for (int num3 = 0; num3 < levelPathHelper.paths.Count; num3++)
			{
				LevelPath levelPath = levelPathHelper.paths[num3];
				if (levelPath.CanUsePath(airAcceleration, maxMoveSpeed, jumpVelocity, gravity, Time.fixedDeltaTime))
				{
					LevelPathHelper destination = levelPath.destination;
					int num4 = visited.IndexOf(destination);
					float num5 = num2 + levelPath.Distance;
					if (num4 < 0)
					{
						visited.Add(destination);
						used.Add(levelPath);
						cameFrom.Add(best);
						traveledScore.Add(num5);
						expectedScore.Add(num5 + func(levelPath.DestinationPosition));
						priorityQueue.Add(expectedScore.Count - 1);
					}
					else if (num5 < traveledScore[num4])
					{
						cameFrom[num4] = best;
						traveledScore[num4] = num5;
						expectedScore[num4] = num5 + func(levelPath.DestinationPosition);
					}
				}
			}
		}
		if (returnBestPathWhenFailed)
		{
			float num6 = -1f;
			int num7 = -1;
			for (int num8 = 0; num8 < visited.Count; num8++)
			{
				float sqrMagnitude = (preciseGoal - (Vector2)visited[num8].transform.position).sqrMagnitude;
				if (num7 < 0 || num6 > sqrMagnitude)
				{
					num7 = num8;
					num6 = sqrMagnitude;
				}
			}
			List<LevelPath> list3 = new List<LevelPath>();
			for (int num9 = num7; num9 >= 0; num9 = cameFrom[num9])
			{
				list3.Add(used[num9]);
			}
			list3.Reverse();
			return list3;
		}
		return null;
	}
}
