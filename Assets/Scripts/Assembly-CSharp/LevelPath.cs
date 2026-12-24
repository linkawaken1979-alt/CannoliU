using System;
using UnityEngine;

[Serializable]
public class LevelPath
{
	[HideInInspector]
	public LevelPathHelper source;

	public LevelPathHelper destination;

	public EdgeCollider2D oneWayToUse;

	public OneWayInfo oneWayInfoToUse;

	public bool jumpAtEnd;

	public bool noJump;

	public bool noFloor;

	public bool noReturn;

	private static int lastId = int.MinValue;

	public LevelPath Inverse { get; set; }

	public float Distance { get; private set; }

	public float XDistance { get; private set; }

	public bool GoRight { get; private set; }

	public OneWayInfo OneWayInfo { get; private set; }

	public float RequiredSpeed { get; private set; }

	public float RequiredJumpHeight { get; private set; }

	public Vector2 SourcePosition { get; set; }

	public Vector2 DestinationPosition { get; set; }

	public int Id { get; private set; }

	public bool RequiresJump(float maxMoveSpeed)
	{
		return jumpAtEnd || (noFloor && !noJump);
	}

	public void Awake()
	{
		Id = lastId;
		lastId++;
		SourcePosition = source.transform.position;
		DestinationPosition = destination.transform.position;
		Distance = (SourcePosition - DestinationPosition).magnitude;
		XDistance = Mathf.Abs(SourcePosition.x - DestinationPosition.x);
		GoRight = SourcePosition.x < DestinationPosition.x;
		if (oneWayToUse != null && oneWayInfoToUse == null)
		{
			oneWayInfoToUse = oneWayToUse.GetComponent<OneWayInfo>();
		}
	}

	public bool CanUsePath(float airAcceleration, float maxMoveSpeed, float jumpVelocity, float gravity, float deltaTime)
	{
		if (noFloor)
		{
			Vector2 start = ((!GoRight) ? source.LeftFloor : source.RightFloor);
			if (noJump)
			{
				return Misc.CanMakeJump(start, destination.LeftFloor, destination.RightFloor, 0f, maxMoveSpeed, 0f, 100f * airAcceleration, gravity, deltaTime);
			}
			return Misc.CanMakeJump(start, destination.LeftFloor, destination.RightFloor, 0f, maxMoveSpeed, jumpVelocity, 100f * airAcceleration, gravity, deltaTime);
		}
		if (jumpAtEnd)
		{
			return jumpVelocity > 0f;
		}
		return true;
	}

	public LevelPath CreateInverse()
	{
		if (Inverse == null && !noReturn)
		{
			Inverse = new LevelPath();
			Inverse.source = destination;
			Inverse.destination = source;
			Inverse.oneWayToUse = oneWayToUse;
			Inverse.jumpAtEnd = false;
			Inverse.noFloor = noFloor;
			Inverse.Distance = Distance;
			Inverse.GoRight = !GoRight;
			Inverse.Inverse = this;
			Inverse.Awake();
		}
		return Inverse;
	}

	public float SqrDistanceToPoint(Vector2 point)
	{
		return Misc.ClosestSqrDistanceLinePieceToPoint(SourcePosition, DestinationPosition, point);
	}

	public bool IsNearSourceNode(Vector2 v2)
	{
		return (v2 - SourcePosition).sqrMagnitude <= 0.39999297f || Misc.ClosestSqrDistanceLinePieceToPoint(source.LeftFloor, source.RightFloor, v2) <= 0.39999297f;
	}

	public LevelPathHelper NearbyPathHelper(Vector2 v2)
	{
		if (oneWayInfoToUse != null)
		{
			return null;
		}
		float num = Mathf.Min((v2 - SourcePosition).sqrMagnitude, Misc.ClosestSqrDistanceLinePieceToPoint(source.LeftFloor, source.RightFloor, v2));
		float num2 = Mathf.Min((v2 - DestinationPosition).sqrMagnitude, Misc.ClosestSqrDistanceLinePieceToPoint(destination.LeftFloor, destination.RightFloor, v2));
		if (num < num2)
		{
			if (num < 0.39999297f)
			{
				return source;
			}
		}
		else if (num2 < 0.39999297f)
		{
			return destination;
		}
		return null;
	}

	public override string ToString()
	{
		return source.gameObject.name + " ===> " + destination.gameObject.name;
	}
}
