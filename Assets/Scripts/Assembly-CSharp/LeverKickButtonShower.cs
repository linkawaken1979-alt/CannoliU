using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class LeverKickButtonShower : MonoBehaviour
{
	public float maxTriggerTime = 5f;

	private float timer;

	private bool hasFinishedCounting;

	private bool hasStartedCounting;

	private Animator animator;

	private void Awake()
	{
		animator = GetComponent<Animator>();
	}

	public void DeactivateKickButton()
	{
		if (animator != null)
		{
			animator.SetBool("isActive", false);
		}
		hasFinishedCounting = true;
	}

	public void ResetKickButton()
	{
		if (animator != null)
		{
			animator.SetBool("isActive", false);
		}
		timer = 0f;
		hasFinishedCounting = false;
		hasStartedCounting = false;
	}

	private void Update()
	{
		if (!hasFinishedCounting && hasStartedCounting)
		{
			timer += Time.deltaTime;
			if (timer >= maxTriggerTime && animator != null)
			{
				animator.SetBool("isActive", true);
				hasFinishedCounting = true;
			}
		}
	}

	private void OnTriggerEnter2D(Collider2D collider)
	{
		if (!hasStartedCounting)
		{
			hasStartedCounting = true;
		}
	}
}
