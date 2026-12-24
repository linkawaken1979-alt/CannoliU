using System.Collections;
using UnityEngine;

public class BillBoardBehaviour : MonoBehaviour
{
	public Data.SoundTypeId SoundTypeId;

	public float blinkTurnsPerSeconds = 0.5f;

	public Vector2 randomFlickerTimes = new Vector2(2f, 4f);

	public float blinkEffectTime = 0.05f;

	public string soundPath;

	private AudioSourceSession soundEffect;

	private float blinkTimer;

	private void Start()
	{
	}

	private void Update()
	{
		BlinkBehaviour();
	}

	private void BlinkBehaviour()
	{
		if (!(base.transform.GetComponent<Renderer>() == null) && !(blinkTurnsPerSeconds <= 0f))
		{
			blinkTimer = Mathf.Clamp(blinkTimer -= Time.deltaTime * blinkTurnsPerSeconds, 0f, float.PositiveInfinity);
			if (blinkTimer == 0f)
			{
				blinkTimer = 1f;
				StartCoroutine(Blink(Random.Range((int)randomFlickerTimes.x, (int)randomFlickerTimes.y + 1)));
			}
		}
	}

	private IEnumerator Blink(int turns)
	{
		if (SoundTypeId != Data.SoundTypeId.NONE)
		{
			soundEffect = Data.GetSoundTypeObject(SoundTypeId).PlayStationary3DSoundClip(base.transform.position);
		}
		else
		{
			Debug.Log("Missing billboard sound");
		}
		int remainingTurns = turns;
		do
		{
			if (base.transform.GetComponent<Renderer>().enabled)
			{
				base.transform.GetComponent<Renderer>().enabled = false;
			}
			else
			{
				base.transform.GetComponent<Renderer>().enabled = true;
				remainingTurns--;
			}
			yield return new WaitForSeconds(blinkEffectTime);
		}
		while (remainingTurns > 0);
		if (soundEffect != null)
		{
			soundEffect.FadeOut(0.3f);
			soundEffect = null;
		}
	}
}
