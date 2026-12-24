using System.Collections.Generic;
using UnityEngine;

public class ElectrocuteAction : LevelAction
{
	private enum State
	{
		INITIAL = 0,
		ACTIVE = 1,
		ELECTRIFYING_UNIT = 2,
		INACTIVE = 3
	}

	private const float TIME_ELECTROCUTED = 0.5f;

	private const float TIME_NOT_ACTIVE = 1f;

	private State state;

	private SpriteRenderer[] spriteRenderers;

	private float electrifyingStart = float.NegativeInfinity;

	private float inactiveStart = float.NegativeInfinity;

	private List<Unit> electrocutedUnits = new List<Unit>(8);

	private AudioSourceSession electricitySession;

	private SoundType electricitySoundType;

	private AudioSourceSession electrocutionSession;

	private void Start()
	{
		spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
		electricitySoundType = Data.GetSoundTypeObject(Data.SoundTypeId.ELECTRICITY_POLE);
	}

	private void Update()
	{
		switch (state)
		{
		case State.ELECTRIFYING_UNIT:
			if (Time.timeSinceLevelLoad - electrifyingStart > 0.5f)
			{
				ChangeState(State.INACTIVE);
			}
			break;
		case State.INACTIVE:
			if (Time.timeSinceLevelLoad - inactiveStart > 1f)
			{
				ChangeState(State.ACTIVE);
			}
			break;
		case State.INITIAL:
			if (electricitySoundType.SoundRangeType.IsInsideRange(base.transform.position, 2.5f))
			{
				ChangeState(State.ACTIVE);
			}
			break;
		case State.ACTIVE:
			if (!electricitySoundType.SoundRangeType.IsInsideRange(base.transform.position, 3f))
			{
				ChangeState(State.INITIAL);
			}
			break;
		}
	}

	public override void DoAction(ITrigger trigger)
	{
		if (!(trigger is IUnitTrigger))
		{
			return;
		}
		Unit triggeringUnit = (trigger as IUnitTrigger).TriggeringUnit;
		if (triggeringUnit != null && triggeringUnit.IsAlive && triggeringUnit.CanActivateTriggers() && triggeringUnit.IsUnitHittable() && !triggeringUnit.IsElectrocuted() && !electrocutedUnits.Contains(triggeringUnit))
		{
			electrocutedUnits.Add(triggeringUnit);
			if (state != State.ELECTRIFYING_UNIT)
			{
				ChangeState(State.ELECTRIFYING_UNIT);
			}
			float time = Mathf.Max(0.2f, 0.5f - (Time.timeSinceLevelLoad - electrifyingStart));
			triggeringUnit.Electrocute(time);
			triggeringUnit.TakeDamage(10f, null, Data.electricityDamageType, triggeringUnit.transform.position, Vector2.zero, Vector2.zero, false, false, this);
		}
	}

	private void ChangeState(State newState)
	{
		if (state == State.INACTIVE)
		{
			for (int i = 0; i < spriteRenderers.Length; i++)
			{
				spriteRenderers[i].enabled = true;
			}
			base.GetComponent<Collider2D>().enabled = true;
		}
		else if (state == State.ELECTRIFYING_UNIT && electrocutionSession != null)
		{
			electrocutionSession.FadeOut(0.2f);
			electrocutionSession = null;
		}
		switch (newState)
		{
		case State.INACTIVE:
		{
			for (int j = 0; j < spriteRenderers.Length; j++)
			{
				spriteRenderers[j].enabled = false;
			}
			base.GetComponent<Collider2D>().enabled = false;
			inactiveStart = Time.timeSinceLevelLoad;
			if (electricitySession != null)
			{
				electricitySession.Stop();
				electricitySession = null;
			}
			break;
		}
		case State.ELECTRIFYING_UNIT:
			electrifyingStart = Time.timeSinceLevelLoad;
			if (electrocutionSession == null)
			{
				electrocutionSession = Data.electrocutionSoundType.PlayStationary3DSoundClip(base.transform.position);
			}
			break;
		case State.ACTIVE:
			electrocutedUnits.Clear();
			electricitySession = electricitySoundType.PlayStationary3DSoundClip(base.transform.position);
			break;
		case State.INITIAL:
			if (electricitySession != null)
			{
				electricitySession.Stop();
				electricitySession = null;
			}
			break;
		}
		state = newState;
	}
}
