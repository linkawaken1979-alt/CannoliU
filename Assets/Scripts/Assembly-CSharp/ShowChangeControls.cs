using UnityEngine;

public class ShowChangeControls : MonoBehaviour
{
	private bool show;

	private void Update()
	{
		bool flag = Camera.main.transform.position.x <= base.transform.position.x;
		if (flag != show)
		{
			show = flag;
			LevelGameState.Instance.ShowChangeControls(show);
			if (!show)
			{
				Object.Destroy(base.gameObject);
			}
		}
	}
}
