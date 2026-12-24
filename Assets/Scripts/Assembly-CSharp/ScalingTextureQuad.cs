using UnityEngine;

public class ScalingTextureQuad : MonoBehaviour, ICanUpdateNotifier
{
	private bool bCanUpdate;

	private static int[] triangles = new int[6] { 0, 1, 2, 0, 2, 3 };

	private Vector3[] vertices = new Vector3[4];

	private Vector2[] uv = new Vector2[4];

	private Mesh cordMesh;

	public bool isMover;

	[Range(-0.5f, 0.5f)]
	public float centerOffsetX;

	[Range(-0.5f, 0.5f)]
	public float centerOffsetY;

	public Vector2 textureScale = new Vector2(1f, 1f);

	private static readonly Vector3 topLeft = new Vector3(-0.5f, 0.5f, 0f);

	private static readonly Vector3 topRight = new Vector3(0.5f, 0.5f, 0f);

	private static readonly Vector3 bottomLeft = new Vector3(-0.5f, -0.5f, 0f);

	private static readonly Vector3 bottomRight = new Vector3(0.5f, -0.5f, 0f);

	private float maxScaleY = 1f;

	public bool CanUpdate
	{
		set
		{
			bCanUpdate = value;
		}
	}

	private void Start()
	{
		cordMesh = GetComponent<MeshFilter>().mesh;
		cordMesh.vertices = vertices;
		cordMesh.uv = uv;
		cordMesh.triangles = triangles;
		Vector3 scale;
		Quaternion rotation;
		Misc.GetScaleAndRotation(base.transform, out scale, out rotation);
		float b = scale.y / textureScale.y;
		maxScaleY = Mathf.Max(1f, b);
		UpdateMesh(true);
	}

	private void Update()
	{
		if (bCanUpdate)
		{
			UpdateMesh();
		}
	}

	private void UpdateMesh(bool forceUpdate = false)
	{
		if (isMover || forceUpdate)
		{
			vertices[0] = topLeft + new Vector3(centerOffsetX, centerOffsetY);
			vertices[1] = topRight + new Vector3(centerOffsetX, centerOffsetY);
			vertices[2] = bottomRight + new Vector3(centerOffsetX, centerOffsetY);
			vertices[3] = bottomLeft + new Vector3(centerOffsetX, centerOffsetY);
			Vector3 scale;
			Quaternion rotation;
			Misc.GetScaleAndRotation(base.transform, out scale, out rotation);
			float num = scale.y / textureScale.y;
			uv[0] = new Vector2(0f, num / maxScaleY);
			uv[1] = new Vector2(1f, num / maxScaleY);
			uv[2] = new Vector2(1f, 0f);
			uv[3] = new Vector2(0f, 0f);
			cordMesh.vertices = vertices;
			cordMesh.uv = uv;
			cordMesh.triangles = triangles;
			cordMesh.RecalculateBounds();
		}
	}
}
