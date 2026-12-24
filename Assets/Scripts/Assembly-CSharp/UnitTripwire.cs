using UnityEngine;

public class UnitTripwire : MonoBehaviour, IComponentTrigger, ITrigger, IUnitTrigger
{
	public LevelAction levelAction;

	public bool runOnce;

	private bool hasRun;

	public Unit TriggeringUnit { get; protected set; }

	public Component TriggeringComponent
	{
		get
		{
			return this;
		}
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		OnTripwire(collision.collider);
	}

	private void OnTriggerEnter2D(Collider2D collider)
	{
		OnTripwire(collider);
	}

	private void OnTriggerStay2D(Collider2D collider)
	{
		OnTripwire(collider);
	}

	protected virtual void OnTripwire(Collider2D collider)
	{
		if (!(levelAction != null) || (runOnce && hasRun))
		{
			return;
		}
		TriggeringUnit = collider.GetComponent<Unit>();
		if (TriggeringUnit != null && TriggeringUnit.CanActivateTriggers())
		{
			levelAction.DoAction(this);
			hasRun = true;
			if (runOnce)
			{
				Object.Destroy(this);
			}
		}
	}
}
