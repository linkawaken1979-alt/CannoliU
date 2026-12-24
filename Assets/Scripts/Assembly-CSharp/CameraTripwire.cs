using UnityEngine;

public class CameraTripwire : MonoBehaviour, IComponentTrigger, ITrigger
{
	public LevelAction levelAction;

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

	private void OnTripwire(Collider2D collider)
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
