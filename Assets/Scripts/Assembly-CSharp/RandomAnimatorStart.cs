using UnityEngine;

public class RandomAnimatorStart : MonoBehaviour
{
	public float upperBound = 1f;

	private void Start()
	{
		Animator component = GetComponent<Animator>();
		if (component != null)
		{
			component.Update(Random.Range(0f, upperBound));
		}
	}
}
