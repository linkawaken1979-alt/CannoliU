using UnityEngine;

public class SceneObjectBehaviour : MonoBehaviour
{
	public bool scalingEnabled;

	public float scaleSpeed;

	public Vector3 scaleFrom = Vector3.one;

	public Vector3 scaleTo = Vector3.one;

	private float scaleTimer;

	public float disableAfterSeconds = float.PositiveInfinity;

	public bool rotateParticleBasedOnNegativexScale;

	private float startTime;

	public void Start()
	{
		startTime = Time.realtimeSinceStartup;
		if (rotateParticleBasedOnNegativexScale && base.transform.parent.lossyScale.x < 0f)
		{
			base.transform.Rotate(new Vector3(0f, 0f, 180f));
		}
	}

	public void Update()
	{
		if (scalingEnabled && scaleTimer < 1f)
		{
			scaleTimer += Time.deltaTime * scaleSpeed;
			scaleTimer = Mathf.Clamp01(scaleTimer);
			base.transform.localScale = Vector3.Lerp(scaleFrom, scaleTo, scaleTimer);
		}
		if (disableAfterSeconds != float.PositiveInfinity && base.gameObject.activeSelf && Time.timeSinceLevelLoad - startTime >= disableAfterSeconds)
		{
			base.gameObject.SetActive(false);
		}
	}
}
