using System;
using UnityEngine;

public class FlameThrowerFire : ProjectileAddOn
{
	private const float MAX_DISTANCE_CHECKED = 2.5f;

	private static readonly Vector3 rightHit = new Vector3(0.4f, -0.11f, 0f);

	private static readonly Vector3 topRightHit = new Vector3(0.32f, 0.1f, 0f);

	private static readonly Vector3 bottomRightHit = new Vector3(0.2f, -0.4f, 0f);

	private static readonly Vector3 topLeft = new Vector3(-0.5f, 0.5f, 0f);

	private static readonly Vector3 topRight = new Vector3(0.5f, 0.5f, 0f);

	private static readonly Vector3 bottomLeft = new Vector3(-0.5f, -0.5f, 0f);

	private static readonly Vector3 bottomRight = new Vector3(0.5f, -0.5f, 0f);

	private static Vector2 intersection;

	private static Vector2 localHit;

	private static Vector2 localNormal;

	private static Vector2 localHitLine;

	private static int[] triangles = new int[9] { 0, 1, 2, 0, 2, 3, 0, 3, 4 };

	private Vector3[] rayVertices = new Vector3[3];

	private Vector3[] vertices = new Vector3[5];

	private Vector2[] uv = new Vector2[5];

	private Mesh flameMesh;

	private Transform flameThrowerWallHit;

	private float lastNormalAngle;

	private float lastDistance = 2.5f;

	public override void Init(Projectile projectile)
	{
		flameThrowerWallHit = ((GameObject)UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Particles/flamethrowerAgainstWall"))).transform;
		UnityEngine.Object.Destroy(flameThrowerWallHit.gameObject, 0.5f);
		flameMesh = GetComponent<MeshFilter>().mesh;
		flameMesh.vertices = vertices;
		flameMesh.uv = uv;
		flameMesh.triangles = triangles;
		UpdateBeforeHit(projectile.WeaponHolder.HittableLayerMask);
	}

	private void UpdateNormal(Vector2 newNormal)
	{
		float angle = (0f - Mathf.Atan2(newNormal.x, newNormal.y)) * 57.29578f;
		UpdateNormalAngle(angle);
	}

	private void UpdateNormalAngle(float angle)
	{
		lastNormalAngle = angle;
	}

	public override void UpdateBeforeHit(int layerMask)
	{
		Vector2 vector = base.transform.parent.position;
		Vector2 vector2 = (Vector2)base.transform.parent.TransformPoint(Vector3.right) - vector;
		bool flag = false;
		int num = Physics2D.OverlapPointNonAlloc(vector, Master.colliderHits, layerMask);
		for (int i = 0; i < num; i++)
		{
			if (flag)
			{
				break;
			}
			Collider2D collider2D = Master.colliderHits[i];
			DamageableMonoBehaviour component = collider2D.GetComponent<DamageableMonoBehaviour>();
			if (component == null || component.StopsFlameThrower(vector2))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			base.GetComponent<Renderer>().enabled = false;
			float angle = Mathf.Atan2(vector2.y, vector2.x) * 57.29578f + 90f;
			UpdateNormalAngle(angle);
			if (flameThrowerWallHit != null)
			{
				flameThrowerWallHit.position = vector;
				flameThrowerWallHit.rotation = Quaternion.Euler(0f, 0f, lastNormalAngle - 90f);
			}
			Vector2 vector3 = new Vector2(0f - vector2.y, vector2.x);
			rayVertices[0] = vector;
			rayVertices[1] = vector + 0.8f * vector3;
			rayVertices[2] = vector - 0.8f * vector3;
			lastDistance = 0f;
			return;
		}
		base.GetComponent<Renderer>().enabled = true;
		lastDistance = Mathf.Min(2.5f, lastDistance + Time.deltaTime * 10f);
		num = Physics2D.RaycastNonAlloc(vector, vector2, Master.raycastHits, lastDistance, layerMask);
		Vector2 vector4 = Vector2.zero;
		for (int j = 0; j < num; j++)
		{
			if (flag)
			{
				break;
			}
			RaycastHit2D raycastHit2D = Master.raycastHits[j];
			DamageableMonoBehaviour component2 = raycastHit2D.collider.GetComponent<DamageableMonoBehaviour>();
			if (!(component2 != null) || component2.StopsFlameThrower(vector2))
			{
				vector4 = raycastHit2D.point;
				lastDistance = (vector4 - vector).magnitude;
				UpdateNormal(raycastHit2D.normal);
				flag = true;
				break;
			}
		}
		if (!flag && lastDistance < 2.5f)
		{
			vector4 = vector + vector2 * lastDistance;
			float angle2 = Mathf.Atan2(vector2.y, vector2.x) * 57.29578f + 90f;
			UpdateNormalAngle(angle2);
			flag = true;
		}
		int num2;
		if (flag)
		{
			if (flameThrowerWallHit != null)
			{
				flameThrowerWallHit.position = vector4;
				flameThrowerWallHit.rotation = Quaternion.Euler(0f, 0f, lastNormalAngle - 90f);
			}
			Vector2 vector5 = new Vector2(Mathf.Cos((lastNormalAngle + 90f) * ((float)Math.PI / 180f)), Mathf.Sin((lastNormalAngle + 90f) * ((float)Math.PI / 180f)));
			Vector2 vector6 = new Vector2(0f - vector5.y, vector5.x);
			rayVertices[0] = vector4;
			rayVertices[1] = vector4 + 0.8f * vector6;
			rayVertices[2] = vector4 - 0.8f * vector6;
			localHit = base.transform.InverseTransformPoint(vector4);
			localNormal = base.transform.InverseTransformPoint(vector5) - base.transform.InverseTransformPoint(new Vector3(0f, 0f, 0f));
			localHitLine = localHit + (Vector2)(Quaternion.Euler(0f, 0f, 90f) * localNormal);
			num2 = 0;
			if (localNormal.y >= 0f)
			{
				vertices[num2] = topLeft;
				num2++;
				if (Misc.LineIntersectionPoint(topLeft, topRight, localHit, localHitLine, out intersection))
				{
					Vector3 vector7 = topLeft;
					if (vector7.x <= intersection.x)
					{
						float x = intersection.x;
						Vector3 vector8 = topRight;
						if (x <= vector8.x)
						{
							vertices[num2] = intersection;
							goto IL_0547;
						}
					}
				}
				vertices[num2] = topRight;
				goto IL_0547;
			}
			vertices[num2] = bottomLeft;
			num2++;
			if (Misc.LineIntersectionPoint(topLeft, bottomLeft, localHit, localHitLine, out intersection))
			{
				Vector3 vector9 = bottomLeft;
				if (vector9.y <= intersection.y)
				{
					float y = intersection.y;
					Vector3 vector10 = topLeft;
					if (y <= vector10.y)
					{
						vertices[num2] = intersection;
						goto IL_081b;
					}
				}
			}
			vertices[num2] = topLeft;
			goto IL_081b;
		}
		if (flameThrowerWallHit != null)
		{
			flameThrowerWallHit.position = new Vector3(-3000f, 4000f, -2000f);
		}
		rayVertices[0] = base.transform.TransformPoint(rightHit);
		rayVertices[1] = base.transform.TransformPoint(topRightHit);
		rayVertices[2] = base.transform.TransformPoint(bottomRightHit);
		vertices[0] = topLeft;
		vertices[1] = topRight;
		vertices[2] = bottomRight;
		vertices[3] = bottomLeft;
		vertices[4] = topLeft;
		uv[0] = new Vector2(0f, 1f);
		uv[1] = new Vector2(1f, 1f);
		uv[2] = new Vector2(1f, 0f);
		uv[3] = new Vector2(0f, 0f);
		uv[4] = new Vector2(0f, 1f);
		goto IL_0c38;
		IL_08cf:
		num2++;
		if (Misc.LineIntersectionPoint(topRight, bottomRight, localHit, localHitLine, out intersection))
		{
			Vector3 vector11 = bottomRight;
			if (vector11.y <= intersection.y)
			{
				float y2 = intersection.y;
				Vector3 vector12 = topRight;
				if (y2 <= vector12.y)
				{
					vertices[num2] = intersection;
					goto IL_0983;
				}
			}
		}
		vertices[num2] = vertices[num2 - 1];
		goto IL_0983;
		IL_0a2e:
		for (int k = 0; k < uv.Length; k++)
		{
			uv[k] = new Vector2(vertices[k].x + 0.5f, vertices[k].y + 0.5f);
		}
		goto IL_0c38;
		IL_0754:
		num2++;
		goto IL_0a2e;
		IL_05fb:
		num2++;
		if (Misc.LineIntersectionPoint(bottomLeft, bottomRight, localHit, localHitLine, out intersection))
		{
			Vector3 vector13 = bottomLeft;
			if (vector13.x <= intersection.x)
			{
				float x2 = intersection.x;
				Vector3 vector14 = bottomRight;
				if (x2 <= vector14.x)
				{
					vertices[num2] = intersection;
					goto IL_06af;
				}
			}
		}
		vertices[num2] = vertices[num2 - 1];
		goto IL_06af;
		IL_0983:
		num2++;
		if (Misc.LineIntersectionPoint(bottomLeft, bottomRight, localHit, localHitLine, out intersection))
		{
			Vector3 vector15 = bottomLeft;
			if (vector15.x <= intersection.x)
			{
				float x3 = intersection.x;
				Vector3 vector16 = bottomRight;
				if (x3 <= vector16.x)
				{
					vertices[num2] = intersection;
					goto IL_0a28;
				}
			}
		}
		vertices[num2] = bottomRight;
		goto IL_0a28;
		IL_081b:
		num2++;
		if (Misc.LineIntersectionPoint(topLeft, topRight, localHit, localHitLine, out intersection))
		{
			Vector3 vector17 = topLeft;
			if (vector17.x <= intersection.x)
			{
				float x4 = intersection.x;
				Vector3 vector18 = topRight;
				if (x4 <= vector18.x)
				{
					vertices[num2] = intersection;
					goto IL_08cf;
				}
			}
		}
		vertices[num2] = vertices[num2 - 1];
		goto IL_08cf;
		IL_0c38:
		flameMesh.vertices = vertices;
		flameMesh.uv = uv;
		flameMesh.triangles = triangles;
		flameMesh.RecalculateBounds();
		return;
		IL_0a28:
		num2++;
		goto IL_0a2e;
		IL_06af:
		num2++;
		if (Misc.LineIntersectionPoint(topLeft, bottomLeft, localHit, localHitLine, out intersection))
		{
			Vector3 vector19 = bottomLeft;
			if (vector19.y <= intersection.y)
			{
				float y3 = intersection.y;
				Vector3 vector20 = topLeft;
				if (y3 <= vector20.y)
				{
					vertices[num2] = intersection;
					goto IL_0754;
				}
			}
		}
		vertices[num2] = bottomLeft;
		goto IL_0754;
		IL_0547:
		num2++;
		if (Misc.LineIntersectionPoint(topRight, bottomRight, localHit, localHitLine, out intersection))
		{
			Vector3 vector21 = bottomRight;
			if (vector21.y <= intersection.y)
			{
				float y4 = intersection.y;
				Vector3 vector22 = topRight;
				if (y4 <= vector22.y)
				{
					vertices[num2] = intersection;
					goto IL_05fb;
				}
			}
		}
		vertices[num2] = vertices[num2 - 1];
		goto IL_05fb;
	}

	public override void ForEachHit(Action<Collider2D> action, int layerMask)
	{
		Vector2 start = base.transform.parent.position;
		for (int i = 0; i < rayVertices.Length; i++)
		{
			Vector2 end = rayVertices[i];
			int num = Physics2D.LinecastNonAlloc(start, end, Master.raycastHits, layerMask);
			for (int j = 0; j < num; j++)
			{
				action(Master.raycastHits[j].collider);
			}
		}
	}
}
