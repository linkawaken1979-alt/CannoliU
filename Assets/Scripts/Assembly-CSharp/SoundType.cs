using System.Runtime.InteropServices;
using UnityEngine;

public class SoundType
{
	private bool interruptable;

	public SoundRangeType SoundRangeType { get; private set; }

	public string BaseSoundPath { get; set; }

	private string RandomSoundPath
	{
		get
		{
			if (HasVariations)
			{
				return BaseSoundPath + Random.Range(FirstVariationNumber, LastVariationNumber + 1);
			}
			return BaseSoundPath;
		}
	}

	public bool Loops { get; private set; }

	public bool Interruptable
	{
		get
		{
			return interruptable || Loops;
		}
		private set
		{
			interruptable = value;
		}
	}

	private Vector2 PitchLimits { get; set; }

	public float RandomPitch
	{
		get
		{
			return Random.Range(PitchLimits.x, PitchLimits.y);
		}
	}

	public bool HasVariations
	{
		get
		{
			return FirstVariationNumber < LastVariationNumber;
		}
	}

	private int FirstVariationNumber { get; set; }

	private int LastVariationNumber { get; set; }

	public float VolumeFactor { get; private set; }

	public int Priority { get; private set; }

	public bool IsMusic { get; private set; }

	public float FadeDistance { get; private set; }

	public SoundType(string baseSoundPath, int firstVariationNumber = 1, int lastVariationNumber = 1, bool oneShotSound = true, bool interruptable = false, float volumeFactor = 0.5f, Vector2 pitchLimits = default(Vector2), float fadeDistance = 2.25f, bool isMusic = false, int priority = 128, SoundRangeType soundRangeType = null)
	{
		BaseSoundPath = baseSoundPath;
		FirstVariationNumber = firstVariationNumber;
		LastVariationNumber = lastVariationNumber;
		Loops = !oneShotSound;
		this.interruptable = interruptable;
		VolumeFactor = volumeFactor;
		if (pitchLimits == default(Vector2))
		{
			PitchLimits = Vector2.one;
		}
		else
		{
			PitchLimits = pitchLimits;
		}
		FadeDistance = fadeDistance;
		IsMusic = isMusic;
		Priority = priority;
		SoundRangeType = soundRangeType ?? new CameraSoundRangeType(new Vector2(fadeDistance, fadeDistance * 0.6666f));
	}

	public AudioSourceSession PlayStationary3DSoundClip(Vector3 position)
	{
		return SoundManager.Instance.PlayStationary3DSoundClip(this, position, RandomSoundPath);
	}

	public AudioSourceSession PlayStationary3DSoundClip(Vector3 position, int variationCycle)
	{
		return SoundManager.Instance.PlayStationary3DSoundClip(this, position, SoundPath(variationCycle));
	}

	public AudioSourceSession PlayStationary3DSoundClip(Vector3 position, SoundRangeType soundRangeType)
	{
		return SoundManager.Instance.PlayStationary3DSoundClip(this, position, RandomSoundPath, soundRangeType);
	}

	private string SoundPath(int variationCycle)
	{
		if (HasVariations)
		{
			return BaseSoundPath + (FirstVariationNumber + variationCycle % (LastVariationNumber - FirstVariationNumber + 1));
		}
		return BaseSoundPath;
	}
}
