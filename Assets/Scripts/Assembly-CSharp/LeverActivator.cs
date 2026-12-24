using System.Collections;
using UnityEngine;

public class LeverActivator : MonoBehaviour, ITrigger, IUnitTrigger
{
	private enum State
	{
		DISABLED = 0,
		ENABLED = 1
	}

	public LevelAction levelAction;

	private State state;

	private Animator animator;

	private LeverCollider leverCollider;

	public LeverKickButtonShower leverKickButtonShower;

	private Unit lastTriggeringUnit;

	public Unit TriggeringUnit
	{
		get
		{
			return lastTriggeringUnit;
		}
	}

	private void Awake()
	{
		animator = GetComponent<Animator>();
		leverCollider = ((GameObject)Object.Instantiate(Resources.Load<GameObject>("Prefabs/Props/LeverCollider"))).GetComponent<LeverCollider>();
		leverCollider.Init(base.transform.Find("Lever"), this);
	}

	public void OnKicked(bool right, Object source)
	{
		if (state != State.DISABLED)
		{
			return;
		}
		if (right == base.transform.localScale.x > 0f)
		{
			ChangeState(State.ENABLED);
			animator.SetBool(Data.ANIMATOR_ENABLE_PARAMETER, true);
			Data.leverSound.PlayStationary3DSoundClip(base.transform.position);
			StartCoroutine(DelayedAction(source));
			if (leverKickButtonShower != null)
			{
				leverKickButtonShower.DeactivateKickButton();
			}
		}
		else
		{
			animator.SetTrigger(Data.ANIMATOR_WRONG_SIDE_ANIMATOR);
			Data.leverSound.PlayStationary3DSoundClip(base.transform.position);
		}
	}

	public void ResetLever()
	{
		animator.SetBool(Data.ANIMATOR_ENABLE_PARAMETER, false);
		ChangeState(State.DISABLED);
		if (leverKickButtonShower != null)
		{
			leverKickButtonShower.ResetKickButton();
		}
	}

	private IEnumerator DelayedAction(Object source)
	{
		yield return new WaitForSeconds(0.3f);
		if (state == State.ENABLED && levelAction != null)
		{
			lastTriggeringUnit = source as Unit;
			levelAction.DoAction(this);
		}
	}

	private IEnumerator DelayedKick(float delay)
	{
		yield return new WaitForSeconds(0.3f);
		if (state == State.ENABLED && levelAction != null)
		{
			levelAction.DoAction(this);
		}
	}

	private void ChangeState(State newState)
	{
		state = newState;
	}
}
