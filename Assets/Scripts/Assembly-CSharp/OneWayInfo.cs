using UnityEngine;

[RequireComponent(typeof(EdgeCollider2D))]
public class OneWayInfo : MonoBehaviour
{
	public bool alwaysUseLeft;

	public bool alwaysUseRight;

	private Vector3 lastCalculationPosition;

	private Vector2 leftPoint;

	private Vector2 rightPoint;

	public Vector2 LeftPoint
	{
		get
		{
			if (lastCalculationPosition != base.transform.position)
			{
				CalculatePoints();
			}
			return leftPoint;
		}
		private set
		{
			leftPoint = value;
		}
	}

	public Vector2 RightPoint
	{
		get
		{
			if (lastCalculationPosition != base.transform.position)
			{
				CalculatePoints();
			}
			return rightPoint;
		}
		private set
		{
			rightPoint = value;
		}
	}

	public Vector2 UpDirection { get; private set; }

	public EdgeCollider2D EdgeCollider { get; private set; }

	public int StartLayer { get; private set; }

	public bool UseThisOneWayCollider(Vector2 bottomPosition)
	{
		if (alwaysUseLeft == alwaysUseRight)
		{
			return alwaysUseLeft;
		}
		if ((bottomPosition - LeftPoint).sqrMagnitude < (bottomPosition - RightPoint).sqrMagnitude)
		{
			return alwaysUseLeft;
		}
		return alwaysUseRight;
	}

	private void CalculatePoints()
	{
		lastCalculationPosition = base.transform.position;
		Vector2 vector = base.transform.TransformPoint(EdgeCollider.points[0]);
		Vector2 vector2 = base.transform.TransformPoint(EdgeCollider.points[1]);
		if (vector.x <= vector2.x)
		{
			LeftPoint = vector;
			RightPoint = vector2;
		}
		else
		{
			LeftPoint = vector2;
			RightPoint = vector;
		}
		UpDirection = new Vector2(LeftPoint.y - RightPoint.y, RightPoint.x - LeftPoint.x);
	}

	private void Start()
	{
		EdgeCollider = GetComponent<EdgeCollider2D>();
		StartLayer = base.gameObject.layer;
		CalculatePoints();
	}
}
