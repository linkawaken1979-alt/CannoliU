using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
	private enum State
	{
		IDLE = 0,
		GOING_P1 = 1,
		GOING_P2 = 2
	}

	public Transform position1;

	public Transform position2;

	public LevelPathHelper[] levelPathHelpers;

	public float meterPerSecond = 1f;

	public bool forceStartPositionBetweenP1andP2 = true;

	public bool alwaysMove;

	private AudioSourceSession middleAudioSession;

	private SoundRangeType soundRangeType;

	public List<GameObject> canUpdateNotifiers = new List<GameObject>();

	private Vector3 p1;

	private Vector3 p2;

	private Vector3 lastMovement = Vector3.zero;

	private Vector2 velocity;

	private State state;

	private bool inited;

	private void Init()
	{
		if (!inited)
		{
			inited = true;
			p1 = position1.position;
			p1.z = 0f;
			p2 = position2.position;
			p2.z = 0f;
			if (levelPathHelpers == null)
			{
				levelPathHelpers = new LevelPathHelper[0];
			}
			velocity = (p1 - p2).normalized * meterPerSecond;
			if (forceStartPositionBetweenP1andP2)
			{
				base.transform.position = Misc.ClosestPointOnLinePieceToPoint(base.transform.position, p1, p2);
			}
			AlwaysMove(alwaysMove);
			float fadeDistance = Data.platformStartSoundType.FadeDistance;
			Vector2 fadingRange = new Vector2(fadeDistance, fadeDistance * 0.666f);
			Vector2 vector = new Vector2(p2.x - p1.x, p2.y - p1.y);
			Vector2 targetOffset = new Vector2(vector.x / 2f, vector.y / 2f);
			Vector2 maxVolumeRange = new Vector2(Mathf.Abs(vector.x) / 2f, Mathf.Abs(vector.y) / 2f);
			soundRangeType = new OffsetSoundRangeType(maxVolumeRange, fadingRange, targetOffset);
		}
	}

	private void Start()
	{
		Init();
	}

	public void ChangeSpeed(float meterPerSecond)
	{
		Init();
		this.meterPerSecond = meterPerSecond;
		velocity = (p1 - p2).normalized * meterPerSecond;
	}

	public void GoToPosition1()
	{
		Init();
		ChangeState(State.GOING_P1);
	}

	public void GoToPosition2()
	{
		Init();
		ChangeState(State.GOING_P2);
	}

	public void GoToPosition1Instantly()
	{
		Init();
		GoToPositionInstantly(p1);
		ChangeState(State.IDLE);
	}

	public void GoToPosition2Instantly()
	{
		Init();
		GoToPositionInstantly(p2);
		ChangeState(State.IDLE);
	}

	private void GoToPositionInstantly(Vector3 position)
	{
		Vector3 vector = position - base.transform.position;
		base.transform.position = position;
		lastMovement = new Vector3(0f, 0f, 0f);
		for (int i = 0; i < levelPathHelpers.Length; i++)
		{
			levelPathHelpers[i].MoveInstantely(vector);
		}
	}

	public void StopMoving()
	{
		Init();
		ChangeState(State.IDLE);
	}

	public void AlwaysMove(bool enabled)
	{
		Init();
		alwaysMove = enabled;
		if (enabled)
		{
			if (state == State.IDLE)
			{
				ChangeState(State.GOING_P2);
			}
		}
		else
		{
			StopMoving();
		}
	}

	public Vector3 GetLastMovement()
	{
		return lastMovement;
	}

	private void Update()
	{
		if (Time.deltaTime > 0f)
		{
			if (state == State.GOING_P1)
			{
				GoToPointUpdate(p1);
			}
			else if (state == State.GOING_P2)
			{
				GoToPointUpdate(p2);
			}
			else
			{
				lastMovement = Vector3.zero;
			}
		}
		else
		{
			lastMovement = Vector3.zero;
		}
	}

	private void SwitchDirection()
	{
		if (state == State.GOING_P2)
		{
			ChangeState(State.GOING_P1);
		}
		else
		{
			ChangeState(State.GOING_P2);
		}
	}

	private void GoToPointUpdate(Vector3 point)
	{
		float num = Time.deltaTime * meterPerSecond;
		Vector3 position = base.transform.position;
		if (num * num >= (position - point).sqrMagnitude)
		{
			lastMovement = point - base.transform.position;
			base.transform.position = point;
			if (alwaysMove)
			{
				SwitchDirection();
			}
			else
			{
				ChangeState(State.IDLE);
			}
		}
		else
		{
			Vector3 translation = (lastMovement = num * (point - position).normalized);
			base.transform.Translate(translation);
		}
		if (middleAudioSession != null)
		{
			middleAudioSession.Move(base.transform.position);
		}
	}

	private void ChangeState(State newState)
	{
		if (state == State.IDLE)
		{
			Data.platformStartSoundType.PlayStationary3DSoundClip(base.transform.position, soundRangeType);
			if (middleAudioSession != null)
			{
				middleAudioSession.Stop();
				middleAudioSession = null;
			}
			middleAudioSession = Data.platformMiddleSoundType.PlayStationary3DSoundClip(base.transform.position, soundRangeType);
		}
		else if (state == State.GOING_P1)
		{
			for (int i = 0; i < levelPathHelpers.Length; i++)
			{
				levelPathHelpers[i].StopMoving();
			}
		}
		else if (state == State.GOING_P2)
		{
			for (int j = 0; j < levelPathHelpers.Length; j++)
			{
				levelPathHelpers[j].StopMoving();
			}
		}
		switch (newState)
		{
		case State.GOING_P1:
		{
			for (int k = 0; k < levelPathHelpers.Length; k++)
			{
				levelPathHelpers[k].StartMoving(velocity);
			}
			UpdateNotifiers(true);
			break;
		}
		case State.GOING_P2:
		{
			for (int l = 0; l < levelPathHelpers.Length; l++)
			{
				levelPathHelpers[l].StartMoving(-velocity);
			}
			UpdateNotifiers(true);
			break;
		}
		case State.IDLE:
			UpdateNotifiers(false);
			if (middleAudioSession != null)
			{
				middleAudioSession.Stop();
				middleAudioSession = null;
				Data.platformEndSoundType.PlayStationary3DSoundClip(base.transform.position, soundRangeType);
			}
			break;
		}
		state = newState;
	}

	private void UpdateNotifiers(bool updateEnabled)
	{
		for (int i = 0; i < canUpdateNotifiers.Count; i++)
		{
			if (!(canUpdateNotifiers[i] != null))
			{
				continue;
			}
			Component[] components = canUpdateNotifiers[i].GetComponents<Component>();
			for (int j = 0; j < components.Length; j++)
			{
				ICanUpdateNotifier canUpdateNotifier = components[j] as ICanUpdateNotifier;
				if (canUpdateNotifier != null)
				{
					canUpdateNotifier.CanUpdate = updateEnabled;
				}
			}
		}
	}
}
