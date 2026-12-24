using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class AudioZone : MonoBehaviour
{
	public Data.SoundTypeId[] soundTypeIds;

	[SerializeField]
	[HideInInspector]
	public AdvancedFixedRange fadeOutsideRange = new AdvancedFixedRange(3f, 3f, 3f, 3f);

	public bool movingAudio;

	private List<AudioSourceSession> audioSourceSessionList = new List<AudioSourceSession>();

	private Vector2 colliderCenterPosition;

	private Vector2 originalBoxColliderSize;

	private Vector2 actualSoundRange;

	private bool hasSpawnedSources;

	private SoundRangeType soundRangeType;

	private BoxCollider2D boxCollider;

	private void Awake()
	{
		boxCollider = (BoxCollider2D)base.GetComponent<Collider2D>();
		originalBoxColliderSize = boxCollider.size;
		colliderCenterPosition = base.transform.TransformPoint(boxCollider.offset);
	}

	private void Start()
	{
		Vector2 size = boxCollider.size;
		Vector2 center = boxCollider.offset;
		Vector3 vector = base.transform.TransformPoint(center - size / 2f);
		Vector3 vector2 = base.transform.TransformPoint(center + size / 2f);
		Vector2 maxVolumeRange = new Vector2(Mathf.Abs(vector2.x - vector.x) / 2f, Mathf.Abs(vector2.y - vector.y) / 2f);
		soundRangeType = new FixedSoundRangeType(maxVolumeRange, fadeOutsideRange);
		Vector2 vector3 = default(Vector2);
		vector3.x = fadeOutsideRange.left;
		if (fadeOutsideRange.right > vector3.x)
		{
			vector3.x = fadeOutsideRange.right;
		}
		vector3.y = fadeOutsideRange.up;
		if (fadeOutsideRange.down > vector3.y)
		{
			vector3.y = fadeOutsideRange.down;
		}
		vector = base.transform.TransformPoint(center - size / 2f);
		vector2 = base.transform.TransformPoint(center + size / 2f);
		Vector2 vector4 = new Vector2(vector2.x - vector.x + vector3.x * 2f, vector2.y - vector.y + vector3.y * 2f);
		vector = base.transform.InverseTransformPoint(center - vector4 / 2f);
		vector2 = base.transform.InverseTransformPoint(center + vector4 / 2f);
		boxCollider.size = new Vector2(vector2.x - vector.x, vector2.y - vector.y);
	}

	private void Update()
	{
		if (movingAudio && boxCollider != null)
		{
			colliderCenterPosition = base.transform.TransformPoint(boxCollider.offset);
			for (int i = 0; i < audioSourceSessionList.Count; i++)
			{
				audioSourceSessionList[i].Move(colliderCenterPosition);
			}
		}
	}

	public void DestroySelf()
	{
		foreach (AudioSourceSession audioSourceSession in audioSourceSessionList)
		{
			audioSourceSession.Stop();
		}
		Object.Destroy(this);
	}

	public void StopAllAudio(bool instant)
	{
		foreach (AudioSourceSession audioSourceSession in audioSourceSessionList)
		{
			if (instant)
			{
				audioSourceSession.Stop();
			}
			else
			{
				audioSourceSession.FadeOut(2f);
			}
		}
		audioSourceSessionList.Clear();
	}

	private void OnTriggerEnter2D(Collider2D triggerCollider)
	{
		if (!hasSpawnedSources)
		{
			hasSpawnedSources = true;
			Data.SoundTypeId[] array = soundTypeIds;
			foreach (Data.SoundTypeId id in array)
			{
				SoundType soundTypeObject = Data.GetSoundTypeObject(id);
				AudioSourceSession item = soundTypeObject.PlayStationary3DSoundClip(colliderCenterPosition, soundRangeType);
				audioSourceSessionList.Add(item);
			}
		}
	}

	private void OnTriggerExit2D(Collider2D triggerCollider)
	{
		if (hasSpawnedSources)
		{
			StopAllAudio(true);
			hasSpawnedSources = false;
		}
	}
}
