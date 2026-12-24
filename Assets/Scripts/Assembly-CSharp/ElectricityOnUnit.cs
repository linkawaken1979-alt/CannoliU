using UnityEngine;

public class ElectricityOnUnit : MonoBehaviour
{
	private const float MIN_DURATION = 0.4f;

	private const float MAX_DURATION = 0.4f;

	public Sprite[] sprites;

	private int lastIndex = -1;

	private float nextChange;

	private Unit unit;

	public void Init(Unit unit)
	{
		this.unit = unit;
		ChangeToIndex(Random.Range(0, sprites.Length));
	}

	private void ChangeToIndex(int newIndex)
	{
		lastIndex = newIndex;
		nextChange += Random.Range(0.4f, 0.4f);
	}

	private void LateUpdate()
	{
		if (unit == null)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		base.transform.position = unit.transform.position;
		nextChange -= Time.deltaTime;
		if (nextChange <= 0f)
		{
			int num = Random.Range(0, sprites.Length - 1);
			if (num >= lastIndex)
			{
				num++;
			}
			ChangeToIndex(num);
		}
	}
}
