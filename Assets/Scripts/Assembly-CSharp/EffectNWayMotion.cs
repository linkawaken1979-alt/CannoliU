using System.Collections;
using UnityEngine;

public class EffectNWayMotion : MonoBehaviour
{
	public int DirectionWay = 8;

	public Transform WayChild;

	public bool UseSpreadDirection;

	public int SpreadAngle = 120;

	public float StopEffectsTime;

	private GameObject effectRoot;

	private void CreateWayMotion()
	{
		if (WayChild == null)
		{
			Debug.Log("WayChild is Null!");
			return;
		}
		if (StopEffectsTime > 0f)
		{
			StopCoroutine("StopEffects");
			StartCoroutine(StopEffects(StopEffectsTime));
		}
		if (effectRoot == null)
		{
			effectRoot = new GameObject();
			effectRoot.name = "effectRoot(clone)";
			effectRoot.transform.parent = base.transform;
		}
		float num = 0f;
		if (!UseSpreadDirection)
		{
			WayChild.gameObject.SetActive(true);
			num = 360 / DirectionWay;
			for (int i = 1; i < DirectionWay; i++)
			{
				Quaternion rotation = Quaternion.Euler(new Vector3(0f, base.transform.localEulerAngles.y + num * (float)i, 0f));
				Transform transform = Object.Instantiate(WayChild, base.transform.position, rotation) as Transform;
				transform.parent = effectRoot.transform;
			}
			return;
		}
		WayChild.gameObject.SetActive(false);
		num = SpreadAngle / DirectionWay;
		for (int j = 0; j < DirectionWay; j++)
		{
			float num2 = 0f;
			if (DirectionWay % 2 == 0)
			{
				num2 = num / 2f;
			}
			Quaternion rotation2 = Quaternion.Euler(new Vector3(0f, base.transform.localEulerAngles.y + num2 + num * (float)(-DirectionWay / 2 + j), 0f));
			Transform transform2 = Object.Instantiate(WayChild, base.transform.position, rotation2) as Transform;
			transform2.parent = effectRoot.transform;
			transform2.gameObject.SetActive(true);
		}
	}

	private void OnEnable()
	{
		CreateWayMotion();
	}

	private void OnDisable()
	{
		if (effectRoot != null)
		{
			Object.Destroy(effectRoot);
		}
	}

	private IEnumerator StopEffects(float waitTime)
	{
		yield return new WaitForSeconds(waitTime);
		WayChild.gameObject.SetActive(false);
		effectRoot.gameObject.SetActive(false);
		OnDisable();
	}
}
