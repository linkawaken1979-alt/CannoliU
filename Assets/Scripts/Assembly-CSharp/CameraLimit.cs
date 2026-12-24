using UnityEngine;

public class CameraLimit : MonoBehaviour
{
	public bool limitLeft = true;

	public float extraLeftTriggerRange;

	public bool limitRight = true;

	public float extraRightTriggerRange;

	public bool limitTop = true;

	public float extraTopTriggerRange;

	public bool limitBottom = true;

	public float extraBottomTriggerRange;

	private float xLeft;

	private float xRight;

	private float yBottom;

	private float yTop;

	private CameraBehaviour cameraBehaviour;

	public void Init(CameraBehaviour cameraBehaviour)
	{
		this.cameraBehaviour = cameraBehaviour;
		BoxCollider2D boxCollider2D = (BoxCollider2D)base.GetComponent<Collider2D>();
		Vector2 vector = base.transform.TransformPoint(boxCollider2D.offset - boxCollider2D.size / 2f);
		Vector2 vector2 = base.transform.TransformPoint(boxCollider2D.offset + boxCollider2D.size / 2f);
		xLeft = vector.x;
		xRight = vector2.x;
		yBottom = vector.y;
		yTop = vector2.y;
	}

	public Vector3 GetLimitedPosition(Vector3 position)
	{
		Rect rect = GetRect(true, false);
		Vector2 vector = cameraBehaviour.CameraViewSize();
		bool flag = limitLeft && limitRight && xRight - xLeft < vector.x;
		bool flag2 = limitBottom && limitTop && yTop - yBottom < vector.y;
		if (flag)
		{
			position.x = rect.center.x;
		}
		else if (limitLeft && position.x < rect.xMin)
		{
			position.x = rect.xMin;
		}
		else if (limitRight && position.x > rect.xMax)
		{
			position.x = rect.xMax;
		}
		if (flag2)
		{
			position.y = rect.center.y;
		}
		else if (limitBottom && position.y < rect.yMin)
		{
			position.y = rect.yMin;
		}
		else if (limitTop && position.y > rect.yMax)
		{
			position.y = rect.yMax;
		}
		return position;
	}

	public Rect GetRect(bool withCameraOffset, bool triggerLimits)
	{
		Rect result = new Rect(xLeft, yBottom, xRight - xLeft, yTop - yBottom);
		if (withCameraOffset)
		{
			Vector2 vector = cameraBehaviour.CameraViewSize();
			result.x += vector.x / 2f;
			result.y += vector.y / 2f;
			result.width -= vector.x;
			result.height -= vector.y;
		}
		if (triggerLimits)
		{
			result.x -= extraLeftTriggerRange;
			result.y -= extraBottomTriggerRange;
			result.width += extraLeftTriggerRange + extraRightTriggerRange;
			result.height += extraBottomTriggerRange + extraTopTriggerRange;
		}
		return result;
	}

	public override string ToString()
	{
		return xLeft + " " + xRight + " " + yBottom + " " + yTop;
	}
}
