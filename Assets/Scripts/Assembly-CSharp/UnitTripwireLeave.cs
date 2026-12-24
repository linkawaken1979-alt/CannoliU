using UnityEngine;

public class UnitTripwireLeave : MonoBehaviour, IComponentTrigger, ITrigger, IUnitTrigger
{
	public LevelAction levelAction;

	public Unit TriggeringUnit { get; private set; }

	public Component TriggeringComponent
	{
		get
		{
			return this;
		}
	}

	private void OnCollisionExit2D(Collision2D collision)
	{
		OnTripwire(collision.collider);
	}

	private void OnTriggerExit2D(Collider2D collider)
	{
		OnTripwire(collider);
	}

	private void OnTripwire(Collider2D collider)
	{
		if (levelAction != null)
		{
			TriggeringUnit = collider.GetComponent<Unit>();
			if (TriggeringUnit != null)
			{
				levelAction.DoAction(this);
			}
		}
		else
		{
			Object.Destroy(this);
		}
	}
}
