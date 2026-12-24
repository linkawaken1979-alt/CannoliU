using UnityEngine;

public class PlayParticleEffect : MonoBehaviour
{
	public Data.ParticleTypeId id;

	public int sortingLayerId = -1;

	public float scale = 1f;

	public bool playOnFloor;

	public float distanceFromFloor;

	private ParticleEffectType particleEffectType;

	private void Awake()
	{
		particleEffectType = Data.ParticleEffectTypeId2Object(id);
	}

	private void Update()
	{
		Play();
		Object.Destroy(this);
	}

	public void Preload()
	{
		particleEffectType.Preload();
	}

	public void Play()
	{
		Vector3 vector = base.transform.position;
		float num = base.transform.localRotation.eulerAngles.z;
		if (playOnFloor)
		{
			RaycastHit2D raycastHit2D = Physics2D.Raycast(vector, new Vector2(0f, -1f), 5f, 1 << Data.WORLD_LAYER);
			if ((bool)raycastHit2D)
			{
				vector = raycastHit2D.point + distanceFromFloor * raycastHit2D.normal.normalized;
				num = Vector2.Angle(Vector2.up, raycastHit2D.normal);
				if (raycastHit2D.normal.x > 0f)
				{
					num = 360f - num;
				}
			}
		}
		ParticleEffectType obj = particleEffectType;
		float num2 = scale;
		obj.Show(vector, num, false, num2, sortingLayerId);
	}
}
