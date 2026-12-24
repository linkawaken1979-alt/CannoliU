using System.Collections;
using UnityEngine;

public class EffectPlay : MonoBehaviour
{
	public Transform surround_point;

	public Transform ground;

	public Transform[] effects = new Transform[1];

	private int effectIndex;

	private int goIndex;

	private int fpsNumber;

	private float repeatTime = 4f;

	private float timer;

	private float fpsTimer;

	private Transform effect;

	private float fps;

	private float fpsTotal;

	private bool isRepeat = true;

	private string effectName;

	private void Start()
	{
		InitEffect();
	}

	private void OnGUI()
	{
		GUILayout.Label("Effect Name : " + effectName.Replace("(Clone)", string.Empty));
		GUILayout.Label("Effect Index : " + effectIndex);
		GUILayout.Label("Total Effects : " + effects.Length);
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Go Effect Index", GUILayout.Width(120f)))
		{
			if (goIndex == effectIndex || goIndex < 0 || goIndex >= effects.Length)
			{
				return;
			}
			if (effect != null)
			{
				Object.Destroy(effect.gameObject);
			}
			effectIndex = goIndex;
			InitEffect();
		}
		GUILayout.Label(" ==> ", GUILayout.Width(30f));
		goIndex = int.Parse(GUILayout.TextField(goIndex.ToString(), GUILayout.MaxWidth(50f)));
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label("Repeat Time : ", GUILayout.MaxWidth(85f));
		repeatTime = float.Parse(GUILayout.TextField(repeatTime.ToString(), GUILayout.MaxWidth(50f)));
		GUILayout.EndHorizontal();
		if (GUILayout.Button("Show/Hide Ground", GUILayout.Width(120f)) && ground != null)
		{
			ground.gameObject.SetActive(!ground.gameObject.activeSelf);
		}
		GUILayout.Space(6f);
		if (GUILayout.Button("Previous Effect", GUILayout.Width(120f)))
		{
			if (effect != null)
			{
				Object.Destroy(effect.gameObject);
			}
			effectIndex--;
			if (effectIndex < 0)
			{
				effectIndex = effects.Length - 1;
			}
			InitEffect();
		}
		else if (GUILayout.Button("Next Effect", GUILayout.Width(120f)))
		{
			if (effect != null)
			{
				Object.Destroy(effect.gameObject);
			}
			effectIndex++;
			if (effectIndex >= effects.Length)
			{
				effectIndex = 0;
			}
			InitEffect();
		}
		GUILayout.Space(6f);
		GUILayout.Label("fps = " + fps);
	}

	private void Update()
	{
		if (timer >= repeatTime && isRepeat)
		{
			if (effect != null)
			{
				effect.gameObject.SetActive(false);
				StartCoroutine(DelayActive(effect.gameObject));
			}
			timer = 0f;
		}
		else
		{
			timer += Time.deltaTime;
		}
		if (Time.time > fpsTimer)
		{
			fps = fpsTotal / (float)fpsNumber;
			fpsTimer = Time.time + 0.5f;
		}
		else
		{
			fpsTotal += 1f / Time.deltaTime;
			fpsNumber++;
		}
	}

	private void InitEffect()
	{
		effect = null;
		effect = effects[effectIndex];
		if (effect != null)
		{
			effect = Object.Instantiate(effect) as Transform;
		}
		if (effectIndex >= 6 && effectIndex <= 21)
		{
			if (surround_point != null)
			{
				effect.parent = surround_point;
				if (effectIndex >= 6 && effectIndex <= 9)
				{
					effect.localPosition = new Vector3(0f, effect.localPosition.y, 0f);
				}
				else
				{
					effect.localPosition = Vector3.zero;
				}
				isRepeat = false;
			}
		}
		else if (effectIndex >= 22 && effectIndex <= 24)
		{
			isRepeat = false;
		}
		else
		{
			isRepeat = true;
		}
		if (effectIndex >= 29 && effectIndex <= 32)
		{
			effect.localEulerAngles = new Vector3(0f, -45f, 0f);
		}
		timer = 0f;
		effectName = effect.name;
	}

	private IEnumerator DelayActive(GameObject effect)
	{
		yield return new WaitForSeconds(0.1f);
		if (effect != null)
		{
			effect.SetActive(true);
		}
	}
}
