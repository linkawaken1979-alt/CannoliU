using UnityEngine;

[RequireComponent(typeof(Light))]
public class CFX_LightIntensityFade : MonoBehaviour
{
	public float duration = 1f;

	public float delay;

	public float finalIntensity;

	private float baseIntensity;

	public bool autodestruct;

	private float p_lifetime;

	private float p_delay;

	private void Start()
	{
		baseIntensity = base.GetComponent<Light>().intensity;
	}

	private void OnEnable()
	{
		p_lifetime = 0f;
		p_delay = delay;
		if (delay > 0f)
		{
			base.GetComponent<Light>().enabled = false;
		}
	}

	private void Update()
	{
		bool lightsOff = WiiUOptions.DynamicLights == WiiUOptions.DynamicLightsOff;
		Light light = base.GetComponent<Light>();
		if (lightsOff && light != null && light.enabled)
		{
			light.enabled = false;
		}
		if (p_delay > 0f)
		{
			p_delay -= Time.deltaTime;
			if (p_delay <= 0f && !lightsOff)
			{
				light.enabled = true;
			}
		}
		else if (p_lifetime / duration < 1f)
		{
			if (!lightsOff)
			{
				light.intensity = Mathf.Lerp(baseIntensity, finalIntensity, p_lifetime / duration);
			}
			p_lifetime += Time.deltaTime;
		}
		else if (autodestruct)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
