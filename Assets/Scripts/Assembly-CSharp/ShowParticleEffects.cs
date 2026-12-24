using UnityEngine;

public class ShowParticleEffects : MonoBehaviour
{
	public Data.ParticleTypeId particleTypeId;

	public Transform[] positions;

	public float minTimeBetweenParticles = 1f;

	public float maxTimeBetweenParticles = 1f;

	public float minScale = 1f;

	public float maxScale = 1f;

	public int avoidLastPositions = 3;

	public float avoidRange = 1f;

	private float nextParticleEffect;

	private Vector2[] lastPositions;

	private int usedPositions;

	private ParticleEffectType particleEffectType;

	private void Awake()
	{
		minTimeBetweenParticles = Mathf.Max(minTimeBetweenParticles, 0.01f);
		maxTimeBetweenParticles = Mathf.Max(minTimeBetweenParticles, maxTimeBetweenParticles);
		minScale = Mathf.Max(minScale, 0.01f);
		maxScale = Mathf.Max(minScale, maxScale);
		particleEffectType = Data.ParticleEffectTypeId2Object(Data.ParticleTypeId.BAZOOKA);
		lastPositions = new Vector2[avoidLastPositions];
		usedPositions = 0;
	}

	private void Update()
	{
		nextParticleEffect -= Time.deltaTime;
		while (nextParticleEffect < 0f)
		{
			nextParticleEffect += Random.Range(minTimeBetweenParticles, maxTimeBetweenParticles);
			Vector2 vector = Vector2.zero;
			int num = 0;
			for (int i = 0; i < positions.Length; i++)
			{
				Transform transform = positions[i];
				if (!(transform != null))
				{
					continue;
				}
				Vector2 vector2 = positions[i].position;
				bool flag = true;
				for (int j = 0; j < lastPositions.Length && j < usedPositions; j++)
				{
					if ((vector2 - lastPositions[j]).sqrMagnitude <= avoidRange * avoidRange)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					num++;
					if (Random.Range(0, num) == 0)
					{
						vector = vector2;
					}
				}
			}
			if (num > 0)
			{
				usedPositions++;
				lastPositions[usedPositions % lastPositions.Length] = vector;
				GameObject gameObject = particleEffectType.Show(vector, 0f, Random.value < 0.5f, Random.Range(minScale, maxScale));
				gameObject.transform.parent = base.transform;
			}
		}
	}
}
