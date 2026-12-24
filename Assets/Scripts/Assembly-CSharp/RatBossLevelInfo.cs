using UnityEngine;

public class RatBossLevelInfo : MonoBehaviour
{
	public Transform left;

	public Transform right;

	public Transform[] platformCentersLeftToRight;

	public Transform[] boxesCentersLeftToRight;

	public Vector2[] boxesFloorsBeneath;

	private void Awake()
	{
		int num = boxesCentersLeftToRight.Length;
		boxesFloorsBeneath = new Vector2[num];
		for (int i = 0; i < num; i++)
		{
			Vector2 vector = boxesCentersLeftToRight[i].position;
			RaycastHit2D raycastHit2D = Physics2D.Raycast(vector, new Vector2(0f, -1f), 2f, 1 << Data.WORLD_LAYER);
			if ((bool)raycastHit2D)
			{
				boxesFloorsBeneath[i] = raycastHit2D.point;
			}
			else
			{
				boxesFloorsBeneath[i] = vector - new Vector2(0f, -2f);
			}
		}
	}
}
