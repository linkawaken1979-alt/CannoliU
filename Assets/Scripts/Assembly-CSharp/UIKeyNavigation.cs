using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Key Navigation")]
public class UIKeyNavigation : MonoBehaviour
{
	public enum Constraint
	{
		None = 0,
		Vertical = 1,
		Horizontal = 2,
		Explicit = 3
	}

	public static BetterList<UIKeyNavigation> list = new BetterList<UIKeyNavigation>();

	public Constraint constraint;

	public GameObject onUp;

	public GameObject onDown;

	public GameObject onLeft;

	public GameObject onRight;

	public GameObject onClick;

	public bool startsSelected;

	public bool selectableOnConsoles = true;

	protected virtual void OnEnable()
	{
		list.Add(this);
		if (startsSelected && selectableOnConsoles && (UICamera.selectedObject == null || !NGUITools.GetActive(UICamera.selectedObject)))
		{
			UICamera.currentScheme = UICamera.ControlScheme.Controller;
			UICamera.selectedObject = base.gameObject;
		}
	}

	protected virtual void OnDisable()
	{
		list.Remove(this);
	}

	protected GameObject GetLeft()
	{
		if (NGUITools.GetActive(onLeft))
		{
			UIKeyNavigation component = onLeft.GetComponent<UIKeyNavigation>();
			if (component != null)
			{
				if (component.selectableOnConsoles)
				{
					return onLeft;
				}
				return component.GetLeft();
			}
			return onLeft;
		}
		if (onLeft != null)
		{
			UIKeyNavigation component2 = onLeft.GetComponent<UIKeyNavigation>();
			if (component2 != null)
			{
				return component2.GetLeft();
			}
		}
		if (constraint == Constraint.Vertical || constraint == Constraint.Explicit)
		{
			return null;
		}
		return Get(Vector3.left, true);
	}

	private GameObject GetRight()
	{
		if (NGUITools.GetActive(onRight))
		{
			UIKeyNavigation component = onRight.GetComponent<UIKeyNavigation>();
			if (component != null)
			{
				if (component.selectableOnConsoles)
				{
					return onRight;
				}
				return component.GetRight();
			}
			return onRight;
		}
		if (onRight != null)
		{
			UIKeyNavigation component2 = onRight.GetComponent<UIKeyNavigation>();
			if (component2 != null)
			{
				return component2.GetRight();
			}
		}
		if (constraint == Constraint.Vertical || constraint == Constraint.Explicit)
		{
			return null;
		}
		return Get(Vector3.right, true);
	}

	protected GameObject GetUp()
	{
		if (NGUITools.GetActive(onUp))
		{
			UIKeyNavigation component = onUp.GetComponent<UIKeyNavigation>();
			if (component != null)
			{
				if (component.selectableOnConsoles)
				{
					return onUp;
				}
				return component.GetUp();
			}
			return onUp;
		}
		if (onUp != null)
		{
			UIKeyNavigation component2 = onUp.GetComponent<UIKeyNavigation>();
			if (component2 != null)
			{
				return component2.GetUp();
			}
		}
		if (constraint == Constraint.Horizontal || constraint == Constraint.Explicit)
		{
			return null;
		}
		return Get(Vector3.up, false);
	}

	protected GameObject GetDown()
	{
		if (NGUITools.GetActive(onDown))
		{
			UIKeyNavigation component = onDown.GetComponent<UIKeyNavigation>();
			if (component != null)
			{
				if (component.selectableOnConsoles)
				{
					return onDown;
				}
				return component.GetDown();
			}
			return onDown;
		}
		if (onDown != null)
		{
			UIKeyNavigation component2 = onDown.GetComponent<UIKeyNavigation>();
			if (component2 != null)
			{
				return component2.GetDown();
			}
		}
		if (constraint == Constraint.Horizontal || constraint == Constraint.Explicit)
		{
			return null;
		}
		return Get(Vector3.down, false);
	}

	protected GameObject Get(Vector3 myDir, bool horizontal)
	{
		Transform transform = base.transform;
		myDir = transform.TransformDirection(myDir);
		Vector3 center = GetCenter(base.gameObject);
		float num = float.MaxValue;
		GameObject result = null;
		for (int i = 0; i < list.size; i++)
		{
			UIKeyNavigation uIKeyNavigation = list[i];
			if (uIKeyNavigation == this || !uIKeyNavigation.selectableOnConsoles)
			{
				continue;
			}
			UIButton component = uIKeyNavigation.GetComponent<UIButton>();
			if (component != null && !component.isEnabled)
			{
				continue;
			}
			Vector3 direction = GetCenter(uIKeyNavigation.gameObject) - center;
			float num2 = Vector3.Dot(myDir, direction.normalized);
			if (!(num2 < 0.707f))
			{
				direction = transform.InverseTransformDirection(direction);
				if (horizontal)
				{
					direction.y *= 2f;
				}
				else
				{
					direction.x *= 2f;
				}
				float sqrMagnitude = direction.sqrMagnitude;
				if (!(sqrMagnitude > num))
				{
					result = uIKeyNavigation.gameObject;
					num = sqrMagnitude;
				}
			}
		}
		return result;
	}

	protected static Vector3 GetCenter(GameObject go)
	{
		UIWidget component = go.GetComponent<UIWidget>();
		if (component != null)
		{
			Vector3[] worldCorners = component.worldCorners;
			return (worldCorners[0] + worldCorners[2]) * 0.5f;
		}
		return go.transform.position;
	}

	protected virtual void OnKey(KeyCode key)
	{
		if (!NGUITools.GetActive(this))
		{
			return;
		}
		GameObject gameObject = null;
		switch (key)
		{
		case KeyCode.LeftArrow:
			gameObject = GetLeft();
			break;
		case KeyCode.RightArrow:
			gameObject = GetRight();
			break;
		case KeyCode.UpArrow:
			gameObject = GetUp();
			break;
		case KeyCode.DownArrow:
			gameObject = GetDown();
			break;
		case KeyCode.Tab:
			if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
			{
				gameObject = GetLeft();
				if (gameObject == null)
				{
					gameObject = GetUp();
				}
				if (gameObject == null)
				{
					gameObject = GetDown();
				}
				if (gameObject == null)
				{
					gameObject = GetRight();
				}
			}
			else
			{
				gameObject = GetRight();
				if (gameObject == null)
				{
					gameObject = GetDown();
				}
				if (gameObject == null)
				{
					gameObject = GetUp();
				}
				if (gameObject == null)
				{
					gameObject = GetLeft();
				}
			}
			break;
		}
		if (gameObject != null && (bool)gameObject.GetComponent<UIButton>() && gameObject.GetComponent<UIButton>().enabled)
		{
			UICamera.selectedObject = gameObject;
		}
	}

	protected virtual void OnClick()
	{
		if (NGUITools.GetActive(this) && NGUITools.GetActive(onClick))
		{
			UICamera.selectedObject = onClick;
		}
	}
}
