#if UNITY_WIIU
using System.Collections.Generic;
using UnityEngine;

// Wii U only: stop decorative Animators (water, fire, doors) that are off screen.
// Animators that also drive gameplay are never culled: Unit animators, animators
// that level actions control, and animators that fire AnimatorActionChoices events
// (for example the boss zeppelin, which must keep running off screen).
public class WiiUAnimatorOptimizer : MonoBehaviour
{
	private static WiiUAnimatorOptimizer instance;

	private readonly Dictionary<int, Animator> changed = new Dictionary<int, Animator>();

	private readonly Dictionary<int, AnimatorCullingMode> originalModes = new Dictionary<int, AnimatorCullingMode>();

	private readonly HashSet<int> scannedIds = new HashSet<int>();

	private readonly HashSet<int> protectedIds = new HashSet<int>();

	private int lastQuality = -1;

	private int pendingScans;

	private float nextScanTime;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Boot()
	{
		if (!(instance != null))
		{
			GameObject gameObject = new GameObject("WiiUAnimatorOptimizer");
			Object.DontDestroyOnLoad(gameObject);
			instance = gameObject.AddComponent<WiiUAnimatorOptimizer>();
		}
	}

	private void OnLevelWasLoaded(int level)
	{
		changed.Clear();
		originalModes.Clear();
		scannedIds.Clear();
		protectedIds.Clear();
		lastQuality = -1;
		pendingScans = 1;
		nextScanTime = Time.unscaledTime + 0.5f;
	}

	private void Update()
	{
		int qualityLevel = WiiUOptions.EffectsQuality;
		if (qualityLevel != lastQuality)
		{
			RestoreAll();
			scannedIds.Clear();
			lastQuality = qualityLevel;
			pendingScans = 1;
			nextScanTime = Time.unscaledTime + 0.1f;
		}
		if (qualityLevel == WiiUOptions.EffectsHigh)
		{
			if (changed.Count > 0)
			{
				RestoreAll();
			}
			return;
		}
		if (pendingScans > 0 && Time.unscaledTime >= nextScanTime)
		{
			pendingScans--;
			nextScanTime = Time.unscaledTime + 2f;
			ApplyCulling();
		}
	}

	private void CollectProtectedAnimators()
	{
		protectedIds.Clear();
		AnimatorActionChoices[] choices = Object.FindObjectsOfType<AnimatorActionChoices>();
		for (int i = 0; i < choices.Length; i++)
		{
			if (choices[i] != null)
			{
				Protect(choices[i].GetComponent<Animator>());
			}
		}
		LevelSetAnimatorTriggerAction[] triggers = Object.FindObjectsOfType<LevelSetAnimatorTriggerAction>();
		for (int j = 0; j < triggers.Length; j++)
		{
			if (triggers[j] != null)
			{
				Protect(triggers[j].animator);
			}
		}
		LevelSetAnimatorBool[] bools = Object.FindObjectsOfType<LevelSetAnimatorBool>();
		for (int k = 0; k < bools.Length; k++)
		{
			if (bools[k] != null)
			{
				Protect(bools[k].animator);
			}
		}
		ChangeAnimationSpeedAction[] speeds = Object.FindObjectsOfType<ChangeAnimationSpeedAction>();
		for (int l = 0; l < speeds.Length; l++)
		{
			if (speeds[l] != null)
			{
				Protect(speeds[l].animator);
			}
		}
		ForwardAnimatorAction[] forwards = Object.FindObjectsOfType<ForwardAnimatorAction>();
		for (int m = 0; m < forwards.Length; m++)
		{
			if (forwards[m] != null)
			{
				Protect(forwards[m].animator);
			}
		}
		StartAnimationAction[] starts = Object.FindObjectsOfType<StartAnimationAction>();
		for (int n = 0; n < starts.Length; n++)
		{
			if (starts[n] != null)
			{
				Protect(starts[n].animator);
			}
		}
	}

	private void Protect(Animator animator)
	{
		if (animator != null)
		{
			protectedIds.Add(animator.GetInstanceID());
		}
	}

	private void ApplyCulling()
	{
		CollectProtectedAnimators();
		Animator[] array = Object.FindObjectsOfType<Animator>();
		for (int i = 0; i < array.Length; i++)
		{
			Animator animator = array[i];
			if (animator == null)
			{
				continue;
			}
			int instanceID = animator.GetInstanceID();
			if (scannedIds.Contains(instanceID))
			{
				continue;
			}
			scannedIds.Add(instanceID);
			if (protectedIds.Contains(instanceID))
			{
				continue;
			}
			if (animator.GetComponentInParent<Unit>() != null)
			{
				continue;
			}
			if (animator.GetComponentInChildren<Unit>(true) != null)
			{
				continue;
			}
			if (animator.GetComponent<AnimatorActionChoices>() != null)
			{
				continue;
			}
			if (animator.GetComponentInChildren<AnimatorMessageReceiver>(true) != null)
			{
				continue;
			}
			if (animator.GetComponentInChildren<Renderer>() == null)
			{
				continue;
			}
			originalModes[instanceID] = animator.cullingMode;
			animator.cullingMode = AnimatorCullingMode.CullCompletely;
			changed[instanceID] = animator;
		}
	}

	private void RestoreAll()
	{
		foreach (KeyValuePair<int, Animator> item in changed)
		{
			Animator value = item.Value;
			if (value == null)
			{
				continue;
			}
			AnimatorCullingMode animatorCullingMode;
			if (originalModes.TryGetValue(item.Key, out animatorCullingMode))
			{
				value.cullingMode = animatorCullingMode;
			}
			else
			{
				value.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			}
		}
		changed.Clear();
		originalModes.Clear();
	}
}
#endif
