using System.Collections.Generic;
using UnityEngine;

public class EffectLightsFade : MonoBehaviour
{
	public float totalTime;

	public float fadeInTime;

	public float fadeOutTime;

	private Light dynamicLight;

	private void Awake()
	{
		dynamicLight = GetComponent<Light>();
		if (!(dynamicLight != null))
		{
			return;
		}
		if (WiiUOptions.DynamicLights == WiiUOptions.DynamicLightsOff)
		{
			dynamicLight.enabled = false;
			return;
		}
		float intensity = dynamicLight.intensity;
		Animation component = GetComponent<Animation>();
		if (!(component == null))
		{
			return;
		}
		base.gameObject.AddComponent<Animation>();
		if (fadeInTime < 0f)
		{
			fadeInTime = 0f;
		}
		if (fadeInTime > totalTime)
		{
			fadeInTime = totalTime;
		}
		if (fadeOutTime < 0f)
		{
			fadeOutTime = 0f;
		}
		if (fadeOutTime > totalTime)
		{
			fadeOutTime = totalTime;
		}
		if (fadeInTime + fadeOutTime > totalTime)
		{
			fadeInTime = 0f;
		}
		List<Keyframe> list = new List<Keyframe>();
		if (fadeInTime != 0f)
		{
			AnimationCurve animationCurve = AnimationCurve.Linear(0f, 0f, fadeInTime, intensity);
			list.Add(animationCurve[0]);
			list.Add(animationCurve[1]);
		}
		if (fadeOutTime != 0f)
		{
			AnimationCurve animationCurve2 = AnimationCurve.Linear(totalTime - fadeOutTime, intensity, totalTime, 0f);
			if (fadeInTime == 0f || fadeInTime != totalTime - fadeOutTime)
			{
				list.Add(animationCurve2[0]);
			}
			else
			{
				Keyframe value = list[1];
				value.outTangent = animationCurve2[0].outTangent;
				list[1] = value;
			}
			list.Add(animationCurve2[1]);
		}
		AnimationCurve curve = new AnimationCurve(list.ToArray());
		AnimationClip animationClip = new AnimationClip();
		animationClip.SetCurve(string.Empty, typeof(Light), "m_Intensity", curve);
		base.GetComponent<Animation>().clip = animationClip;
		base.GetComponent<Animation>().clip.name = "light_fade";
		base.gameObject.SetActive(false);
		base.gameObject.SetActive(true);
	}

	private void Reset()
	{
		totalTime = 1f;
		fadeInTime = 0f;
		fadeOutTime = 1f;
	}
}
