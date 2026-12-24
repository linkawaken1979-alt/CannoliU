using UnityEngine;

public class Buoyancy : MonoBehaviour
{
	private Vector3 basePosition;

	private Vector3 startPosition;

	private Vector3 targetPosition = default(Vector3);

	private float translationSpeed = 0.1f;

	private float translationTimer;

	private float translationForce = 0.3f;

	private Quaternion baseRotation;

	private Quaternion startRotation;

	private Quaternion targetRotation = Quaternion.identity;

	private float rotationSpeed = 0.1f;

	private float rotationTimer;

	private float rotationForce = 0.025f;

	private void Start()
	{
		basePosition = base.gameObject.transform.localPosition;
		startPosition = basePosition;
		baseRotation = base.gameObject.transform.localRotation;
		startRotation = (targetRotation = baseRotation);
	}

	private void Update()
	{
		if (translationTimer >= 1f || targetPosition == default(Vector3))
		{
			Vector3 vector = Random.insideUnitSphere * translationForce / base.transform.root.localScale.x;
			vector.z = 0f;
			startPosition = base.gameObject.transform.localPosition;
			targetPosition = basePosition + vector;
			translationTimer = 0f;
		}
		if (rotationTimer >= 1f || targetRotation == Quaternion.identity)
		{
			startRotation = base.gameObject.transform.localRotation;
			targetRotation = baseRotation * Quaternion.Euler(new Vector3(0f, 0f, Random.Range(-365f, 365f) * rotationForce));
			rotationTimer = 0f;
		}
		translationTimer += Time.deltaTime * translationSpeed;
		rotationTimer += Time.deltaTime * rotationSpeed;
		base.gameObject.transform.localPosition = Vector3.Slerp(startPosition, targetPosition, translationTimer);
		base.gameObject.transform.localRotation = Quaternion.Slerp(startRotation, targetRotation, rotationTimer);
	}
}
