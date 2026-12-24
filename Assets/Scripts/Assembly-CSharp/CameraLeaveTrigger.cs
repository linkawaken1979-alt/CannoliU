using UnityEngine;

public class CameraLeaveTrigger : MonoBehaviour, IComponentTrigger, ITrigger
{
	public LevelAction levelAction;

	public bool allowLeaveRight = true;

	public bool allowLeaveLeft;

	public bool allowLeaveTop;

	public bool allowLeaveBottom;

	public Component TriggeringComponent
	{
		get
		{
			return this;
		}
	}

	private void OnCollisionExit2D(Collision2D collision)
	{
		OnExit(collision.collider);
	}

	private void OnTriggerExit2D(Collider2D collider)
	{
		OnExit(collider);
	}

	private void OnExit(Collider2D collider)
	{
		bool flag = collider.transform.position.x > base.transform.position.x;
		bool flag2 = collider.transform.position.y > base.transform.position.y;
		if ((flag && allowLeaveRight) || (!flag && allowLeaveLeft) || (flag2 && allowLeaveTop) || (!flag2 && allowLeaveBottom))
		{
			if (levelAction != null)
			{
				levelAction.DoAction(this);
			}
			else
			{
				Object.Destroy(this);
			}
		}
	}
}
