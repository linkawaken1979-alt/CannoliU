using UnityEngine;

public static class VectorExtensions
{
	public static Vector2 Add(this Vector2 v2, float fl)
	{
		return new Vector2(v2.x + fl, v2.y + fl);
	}

	public static Vector3 Inverse(this Vector3 v3)
	{
		return new Vector3(0f - v3.x, 0f - v3.y, 0f - v3.z);
	}

	public static Vector3 InverseX(this Vector3 v3)
	{
		return new Vector3(0f - v3.x, v3.y, v3.z);
	}

	public static Vector3 InverseY(this Vector3 v3)
	{
		return new Vector3(v3.x, 0f - v3.y, v3.z);
	}

	public static Vector3 InverseZ(this Vector3 v3)
	{
		return new Vector3(v3.x, v3.y, 0f - v3.z);
	}

	public static Vector3 Divide(this Vector3 v3, Vector3 other)
	{
		return new Vector3(v3.x / other.x, v3.y / other.y, v3.z / other.z);
	}

	public static Vector3 Multiply(this Vector3 v3, Vector3 other)
	{
		return new Vector3(v3.x * other.x, v3.y * other.y, v3.z * other.z);
	}
}
