using System.Collections.Generic;
using UnityEngine;

public class LevelPathHelper : MonoBehaviour
{
	public const float LEFT_AND_RIGHT_FLOOR_PRECISION = 0.1f;

	private const float HEIGHT = 0.2f;

	private const int TOTAL_STEPS = 10;

	public List<LevelPath> paths = new List<LevelPath>();

	public bool isStartGoalNode;

	[HideInInspector]
	public List<LevelPath> pathsThatEndHere = new List<LevelPath>();

	private Vector2 velocity;

	public Vector2 LeftFloor { get; private set; }

	public Vector2 RightFloor { get; private set; }

	public Vector2 CenterFloor { get; private set; }

	public Vector2 OverShootLeft { get; private set; }

	public Vector2 OverShootRight { get; private set; }

	public LevelPath FirstOverShootPathLeft { get; private set; }

	public LevelPath FirstOverShootPathRight { get; private set; }

	public float DistanceToGoalNode { get; private set; }

	public void SetAsGoalNode()
	{
		DistanceToGoalNode = 0f;
		PriorityQueue<LevelPathHelper> priorityQueue = new PriorityQueue<LevelPathHelper>((LevelPathHelper lph1, LevelPathHelper lph2) => lph1.DistanceToGoalNode <= lph2.DistanceToGoalNode);
		priorityQueue.Add(this);
		while (!priorityQueue.IsEmpty())
		{
			LevelPathHelper best = priorityQueue.GetBest();
			int count = best.pathsThatEndHere.Count;
			for (int num = 0; num < count; num++)
			{
				LevelPath levelPath = best.pathsThatEndHere[num];
				if (levelPath == null)
				{
					continue;
				}
				float num2 = levelPath.destination.DistanceToGoalNode + levelPath.Distance;
				if (levelPath.source.DistanceToGoalNode > num2)
				{
					levelPath.source.DistanceToGoalNode = num2;
					if (!priorityQueue.Contains(levelPath.source))
					{
						priorityQueue.Add(levelPath.source);
					}
					else
					{
						priorityQueue.HigherPriority(levelPath.source);
					}
				}
			}
		}
	}

	public void ResetDistanceToGoalNode()
	{
		if (float.IsPositiveInfinity(DistanceToGoalNode))
		{
			return;
		}
		DistanceToGoalNode = float.PositiveInfinity;
		int count = pathsThatEndHere.Count;
		for (int i = 0; i < count; i++)
		{
			LevelPath levelPath = pathsThatEndHere[i];
			if (levelPath != null)
			{
				levelPath.source.ResetDistanceToGoalNode();
			}
		}
	}

	public void RemovePath(LevelPathHelper destination, bool alsoRemoveInverse)
	{
		int num = paths.FindIndex((LevelPath p) => p.destination == destination);
		if (num >= 0)
		{
			LevelPath levelPath = paths[num];
			PathManager.BeforeRemovingPath(levelPath, alsoRemoveInverse);
			paths.RemoveAt(num);
			destination.pathsThatEndHere.Remove(levelPath);
			if (alsoRemoveInverse && levelPath.Inverse != null)
			{
				pathsThatEndHere.Remove(levelPath.Inverse);
				destination.paths.Remove(levelPath.Inverse);
			}
			else
			{
				levelPath.Inverse.noReturn = true;
				levelPath.Inverse.Inverse = null;
			}
			PathManager.AfterRemovingPath(levelPath, alsoRemoveInverse);
		}
	}

	public void Init1()
	{
		DistanceToGoalNode = float.PositiveInfinity;
		FindRoomOnNode();
		for (int num = paths.Count - 1; num >= 0; num--)
		{
			LevelPath levelPath = paths[num];
			levelPath.source = this;
			if (levelPath.destination == null)
			{
				paths.RemoveAt(num);
			}
			else
			{
				levelPath.Awake();
				if (!levelPath.noReturn)
				{
					LevelPath levelPath2 = levelPath.destination.paths.Find((LevelPath p) => p.destination == this);
					if (levelPath2 == null)
					{
						levelPath2 = levelPath.CreateInverse();
						levelPath.destination.paths.Add(levelPath2);
						levelPath.source.pathsThatEndHere.Add(levelPath2);
					}
					else
					{
						levelPath.Inverse = levelPath2;
					}
					levelPath2.Inverse = levelPath;
				}
				levelPath.destination.pathsThatEndHere.Add(levelPath);
				PathManager.RegisterNewPath(levelPath);
			}
		}
	}

	public void Init2()
	{
		ResetOvershoot();
	}

	public void MoveInstantely(Vector2 delta)
	{
		OverShootLeft += delta;
		OverShootRight += delta;
		LeftFloor += delta;
		RightFloor += delta;
		CenterFloor += delta;
		for (int i = 0; i < paths.Count; i++)
		{
			paths[i].SourcePosition = base.transform.position;
		}
		for (int i = 0; i < pathsThatEndHere.Count; i++)
		{
			pathsThatEndHere[i].DestinationPosition = base.transform.position;
		}
	}

	private void Awake()
	{
		velocity = Vector2.zero;
		base.enabled = false;
	}

	public void StartMoving(Vector2 velocity)
	{
		this.velocity = velocity;
		base.enabled = velocity.x != 0f || velocity.y != 0f;
	}

	public void StopMoving()
	{
		velocity = Vector2.zero;
		base.enabled = false;
	}

	private void Update()
	{
		if (velocity.y != 0f || velocity.x != 0f)
		{
			MoveInstantely(Time.deltaTime * velocity);
		}
	}

	public void ResetOvershoot()
	{
		for (int i = 0; i < 2; i++)
		{
			bool flag = i == 0;
			LevelPathHelper levelPathHelper = this;
			LevelPathHelper levelPathHelper2 = this;
			LevelPath levelPath = null;
			bool flag2 = true;
			while (levelPathHelper2 != null)
			{
				levelPathHelper = levelPathHelper2;
				levelPathHelper2 = null;
				for (int j = 0; j < levelPathHelper.paths.Count; j++)
				{
					LevelPath levelPath2 = levelPathHelper.paths[j];
					if (levelPath2.GoRight != flag)
					{
						continue;
					}
					if (!levelPath2.noFloor && !levelPath2.jumpAtEnd && !levelPath2.noReturn && !levelPath2.Inverse.jumpAtEnd)
					{
						levelPathHelper2 = levelPath2.destination;
						levelPath = levelPath2;
						if (levelPath2.oneWayInfoToUse != null)
						{
							break;
						}
					}
					else
					{
						if (!flag2)
						{
							continue;
						}
						if (flag)
						{
							if (FirstOverShootPathRight == null)
							{
								FirstOverShootPathRight = levelPath2;
							}
						}
						else if (FirstOverShootPathLeft == null)
						{
							FirstOverShootPathLeft = levelPath2;
						}
					}
				}
				if (!flag2)
				{
					continue;
				}
				if (levelPath != null)
				{
					if (flag)
					{
						FirstOverShootPathRight = levelPath;
					}
					else
					{
						FirstOverShootPathLeft = levelPath;
					}
				}
				flag2 = false;
			}
			if (flag)
			{
				OverShootRight = levelPathHelper.RightFloor;
			}
			else
			{
				OverShootLeft = levelPathHelper.LeftFloor;
			}
		}
	}

	private void FindRoomOnNode()
	{
		int num = 1 << Data.WORLD_LAYER;
		Vector2 origin = base.transform.position;
		RaycastHit2D raycastHit2D = Physics2D.Raycast(origin, new Vector2(0f, -1f), 1f, (1 << Data.WORLD_LAYER) | (1 << Data.WORLD_ONE_WAY_LAYER));
		if (!raycastHit2D)
		{
			Debug.LogError("Could not find collider beneath " + Misc.GameObjectFullName(base.gameObject));
			return;
		}
		num |= 1 << (raycastHit2D.collider.gameObject.layer & 0x1F);
		float y = raycastHit2D.point.y;
		CenterFloor = raycastHit2D.point;
		for (float num2 = -1f; num2 <= 1f; num2 += 2f)
		{
			Vector2 vector = new Vector2(origin.x, y + 0.2f);
			for (int i = 0; i < 10; i++)
			{
				if ((bool)Physics2D.Raycast(vector, new Vector2(num2, 0f), 0.1f, (1 << Data.WORLD_LAYER) | (1 << Data.WORLD_ONE_WAY_LAYER)))
				{
					break;
				}
				vector.x += 0.1f * num2;
				raycastHit2D = Physics2D.Raycast(vector, new Vector2(0f, -1f), 0.4f, num);
				if ((bool)raycastHit2D)
				{
					vector.y = raycastHit2D.point.y + 0.2f;
					continue;
				}
				vector.x -= 0.1f * num2;
				break;
			}
			vector.y -= 0.2f;
			if (num2 < 0f)
			{
				LeftFloor = vector;
			}
			else
			{
				RightFloor = vector;
			}
		}
	}
}
