using UnityEngine;

public class SteamPipe : MonoBehaviour
{
	public float waitTime;

	public float interval = 3f;

	public bool poisonous;

	public float poisonIntensityDonttouch;

	public bool steamEnabled = true;

	private float poisonDamage = 3f;

	private Color poisonColor;

	private float lastEmittingTime;

	private Animator animator;

	private PolygonCollider2D polyCollider2D;

	private AudioSourceSession sound;

	public float EffectiveDamage
	{
		get
		{
			if (!poisonous || !steamEnabled)
			{
				return 0f;
			}
			if (interval > 0f)
			{
				return (!polyCollider2D.enabled) ? 0f : (poisonIntensityDonttouch * poisonDamage);
			}
			return poisonDamage;
		}
	}

	private bool ConstantSteamEnabled
	{
		get
		{
			return interval == 0f && steamEnabled;
		}
	}

	public void Start()
	{
		polyCollider2D = GetComponent<PolygonCollider2D>();
		interval = Mathf.Clamp(interval, 0f, float.PositiveInfinity);
		animator = base.transform.GetComponent<Animator>();
		lastEmittingTime = waitTime - interval;
		if (poisonous)
		{
			poisonColor = new Color(9f / 255f, 105f / 255f, 20f / 255f);
			SpriteRenderer[] componentsInChildren = GetComponentsInChildren<SpriteRenderer>();
			foreach (SpriteRenderer spriteRenderer in componentsInChildren)
			{
				spriteRenderer.color = poisonColor;
			}
			polyCollider2D = GetComponentsInChildren<PolygonCollider2D>()[GetComponentsInChildren<PolygonCollider2D>().Length - 1];
		}
		if (interval == 0f)
		{
			StartConstantSteam();
		}
	}

	public void Update()
	{
		if (steamEnabled)
		{
			if (interval > 0f && Time.timeSinceLevelLoad > lastEmittingTime + interval)
			{
				SingleEmit();
			}
			if (ConstantSteamEnabled || (!ConstantSteamEnabled && Time.timeSinceLevelLoad - lastEmittingTime < 1.25f))
			{
				polyCollider2D.enabled = true;
			}
			else
			{
				polyCollider2D.enabled = false;
			}
		}
	}

	public void Enable()
	{
		steamEnabled = true;
		if (interval == 0f)
		{
			StartConstantSteam();
		}
	}

	public void FadeOut()
	{
		animator.SetTrigger("FadeOut");
		steamEnabled = false;
		polyCollider2D.enabled = false;
		sound.Stop();
	}

	public void Disable()
	{
		if (ConstantSteamEnabled)
		{
			sound.Stop();
		}
		steamEnabled = false;
		animator.SetBool("Constant", false);
	}

	private void SingleEmit()
	{
		animator.SetTrigger("EmitOnce");
		lastEmittingTime = Time.timeSinceLevelLoad;
		sound = Data.GetSoundTypeObject(Data.SoundTypeId.STEAM).PlayStationary3DSoundClip(base.transform.position);
	}

	private void StartConstantSteam()
	{
		animator.SetBool("Constant", ConstantSteamEnabled);
		if (ConstantSteamEnabled)
		{
			sound = Data.GetSoundTypeObject(Data.SoundTypeId.STEAM_CONSTANT).PlayStationary3DSoundClip(base.transform.position);
		}
		animator.Play("SteamConstant");
		animator.Update(Random.Range(0f, 2.25f));
	}
}
