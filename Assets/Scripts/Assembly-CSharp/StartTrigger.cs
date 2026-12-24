using System.Collections;
using UnityEngine;

public class StartTrigger : MonoBehaviour, ITrigger
{
	public LevelAction levelAction;

	public bool doAtEndOfFrame;

	private void Start()
	{
		if (doAtEndOfFrame)
		{
			StartCoroutine(DoActionAtEndOfFrame());
		}
		else
		{
			DoAction();
		}
	}

	private void DoAction()
	{
		if (levelAction != null)
		{
			levelAction.DoAction(this);
		}
	}

	private IEnumerator DoActionAtEndOfFrame()
	{
		yield return new WaitForEndOfFrame();
		DoAction();
	}
}
