using System.Collections;
using UnityEngine;

public class Lightning : MonoBehaviour
{
	private GameObject target;

	public bool startActive;

	public float thunderInterval = 26.19f;

	public float thunderTimer = 2.7f;

	private bool thunderEnabled = true;

	public void ActivateThunder(GameObject target)
	{
		this.target = target;
		thunderEnabled = true;
	}

	public void DisableThunder()
	{
		thunderEnabled = false;
	}

	private void Update()
	{
		if (target != null)
		{
			base.transform.position = target.transform.position + new Vector3(0f, 0f, -15f);
		}
		Light lightningLight = base.GetComponent<Light>();
		if (lightningLight != null && WiiUOptions.DynamicLights == WiiUOptions.DynamicLightsOff && lightningLight.enabled)
		{
			lightningLight.enabled = false;
		}
		if (thunderEnabled)
		{
			thunderTimer -= Time.deltaTime;
			if (thunderTimer <= 0f)
			{
				thunderTimer = thunderInterval;
				StartCoroutine(ThunderFlash(Random.Range(5, 10)));
			}
		}
	}

	private IEnumerator ThunderFlash(float amount)
	{
		Light lightningLight = base.GetComponent<Light>();
		for (int i = 0; (float)i < amount; i++)
		{
			if (WiiUOptions.DynamicLights == WiiUOptions.DynamicLightsOff)
			{
				if (lightningLight != null)
				{
					lightningLight.enabled = false;
				}
				yield break;
			}
			if (lightningLight != null)
			{
				lightningLight.enabled = true;
			}
			yield return new WaitForSeconds(0.05f);
			if (lightningLight != null)
			{
				lightningLight.enabled = false;
			}
			yield return new WaitForSeconds(Random.Range(0f, 0.25f));
		}
	}
}
