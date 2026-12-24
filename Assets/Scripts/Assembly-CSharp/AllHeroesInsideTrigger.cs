using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class AllHeroesInsideTrigger : MonoBehaviour, ITrigger
{
	public LevelAction levelAction;

	private Vector2 topRight;

	private Vector2 bottomLeft;

	private void Start()
	{
		BoxCollider2D component = GetComponent<BoxCollider2D>();
		Vector2 center = component.offset;
		Vector2 vector = component.size / 2f;
		bottomLeft = base.transform.TransformPoint(center - vector);
		topRight = base.transform.TransformPoint(center + vector);
		StartCoroutine(CheckForCondition());
	}

	private IEnumerator CheckForCondition()
	{
		do
		{
			yield return new WaitForSeconds(1f);
		}
		while (!LevelGameState.Instance.AllHeroesInsideRect(bottomLeft, topRight));
		if (levelAction != null)
		{
			levelAction.DoAction(this);
		}
		Object.Destroy(this);
	}
}
