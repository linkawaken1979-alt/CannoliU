using System;
using System.Collections.Generic;
using UnityEngine;

public static class Misc
{
	public static Transform FindChildRecursively(Transform transform, string name)
	{
		return FindChildRecursively(transform, (Transform t) => t.name == name);
	}

	public static Transform FindChildRecursively(Transform transform, Predicate<Transform> condition)
	{
		foreach (Transform item in transform)
		{
			if (condition(item))
			{
				return item;
			}
			Transform transform3 = FindChildRecursively(item, condition);
			if (transform3 != null)
			{
				return transform3;
			}
		}
		return null;
	}

	public static List<Transform> FindChildrenRecursively(Transform transform, Predicate<Transform> condition)
	{
		List<Transform> list = new List<Transform>();
		FindChildrenRecursively(transform, condition, list);
		return list;
	}

	private static void FindChildrenRecursively(Transform transform, Predicate<Transform> condition, List<Transform> matching)
	{
		foreach (Transform item in transform)
		{
			if (condition(item))
			{
				matching.Add(item);
			}
			FindChildrenRecursively(item, condition, matching);
		}
	}

	public static void ForEachChildRecursively(Transform root, Action<Transform> action, bool doActionOnRoot)
	{
		if (doActionOnRoot)
		{
			action(root);
		}
		foreach (Transform item in root)
		{
			ForEachChildRecursively(item, action, true);
		}
	}

	public static T GetComponentInChildrenIncludingInactive<T>(Transform t) where T : Component
	{
		T component = t.GetComponent<T>();
		if (component != null)
		{
			return component;
		}
		int childCount = t.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = t.GetChild(i);
			component = GetComponentInChildrenIncludingInactive<T>(child);
			if (component != null)
			{
				return component;
			}
		}
		return (T)null;
	}

	public static Vector2 AngleToV2(float angle)
	{
		Vector2 zero = Vector2.zero;
		zero.y = Mathf.Cos(angle * ((float)Math.PI / 180f));
		zero.x = Mathf.Sin(angle * ((float)Math.PI / 180f));
		return zero;
	}

	public static float V2ToAngle(Vector2 direction)
	{
		direction.Normalize();
		return Mathf.Atan2(direction.x, direction.y) * 57.29578f;
	}

	public static float DistancePointCollider(Vector2 point, Collider2D collider)
	{
		if (collider is BoxCollider2D)
		{
			BoxCollider2D boxCollider = (BoxCollider2D)collider;
			Vector2 center = boxCollider.offset;
			Vector2 halfSize = boxCollider.size / 2f;
			float num = Vector2.Distance(boxCollider.transform.TransformPoint(center), point);
			Func<int, Vector2> func = (int i) => boxCollider.transform.TransformPoint(center + new Vector2((float)(i / 2 * 2 - 1) * halfSize.x, (float)((i + 1) % 4 / 2 * 2 - 1) * halfSize.y));
			for (int num2 = 0; num2 < 4; num2++)
			{
				float num3 = ClosestSqrDistanceLinePieceToPoint(func(num2), func((num2 + 1) % 4), point);
				if (num > num3)
				{
					num = num3;
				}
			}
			return Mathf.Sqrt(num);
		}
		if (collider is CircleCollider2D)
		{
			CircleCollider2D circleCollider2D = (CircleCollider2D)collider;
			Vector2 a = circleCollider2D.transform.TransformPoint(circleCollider2D.offset);
			float num4 = circleCollider2D.radius * circleCollider2D.transform.localScale.y;
			return Mathf.Max(0f, Vector2.Distance(a, point) - num4);
		}
		if (collider is PolygonCollider2D)
		{
			PolygonCollider2D polygonCollider2D = (PolygonCollider2D)collider;
			float num5 = -1f;
			for (int num6 = 0; num6 < polygonCollider2D.points.Length; num6++)
			{
				Vector2 vector = polygonCollider2D.points[num6];
				Vector2 a2 = collider.transform.TransformPoint(vector);
				Vector2 vector2 = polygonCollider2D.points[(num6 + 1) % polygonCollider2D.points.Length];
				Vector2 b = collider.transform.TransformPoint(vector2);
				float num7 = ClosestSqrDistanceLinePieceToPoint(a2, b, point);
				if (num5 < 0f || num5 > num7)
				{
					num5 = num7;
				}
			}
			return Mathf.Sqrt(num5);
		}
		if (collider is EdgeCollider2D)
		{
			EdgeCollider2D edgeCollider2D = (EdgeCollider2D)collider;
			return Mathf.Sqrt(ClosestSqrDistanceLinePieceToPoint(edgeCollider2D.transform.TransformPoint(edgeCollider2D.points[0]), edgeCollider2D.transform.TransformPoint(edgeCollider2D.points[1]), point));
		}
		Debug.LogWarning("Unknown collider type");
		return Vector2.Distance(collider.transform.position, point);
	}

	public static bool IsInHalfPlane(Vector2 borderPoint, float angle, Vector2 point)
	{
		Vector2 vector = new Vector2(Mathf.Cos(angle * ((float)Math.PI / 180f)), Mathf.Sin(angle * ((float)Math.PI / 180f)));
		return Vector2.SqrMagnitude(point - (borderPoint + vector)) <= Vector2.SqrMagnitude(point - (borderPoint - vector));
	}

	public static bool TouchesHalfPlane(Vector2 borderPoint, float angle, Collider2D collider)
	{
		if (collider == null)
		{
			return false;
		}
		if (collider is BoxCollider2D)
		{
			BoxCollider2D boxCollider2D = (BoxCollider2D)collider;
			Vector2 center = boxCollider2D.offset;
			Vector2 vector = boxCollider2D.size / 2f;
			for (int num = 1; num >= -1; num -= 2)
			{
				for (int num2 = 1; num2 >= -1; num2 -= 2)
				{
					Vector2 vector2 = center;
					vector2.x += (float)num2 * vector.x;
					vector2.y += (float)num * vector.y;
					vector2 = boxCollider2D.transform.TransformPoint(vector2);
					if (IsInHalfPlane(borderPoint, angle, vector2))
					{
						return true;
					}
				}
			}
			return false;
		}
		if (collider is CircleCollider2D)
		{
			CircleCollider2D circleCollider2D = (CircleCollider2D)collider;
			Vector2 vector3 = circleCollider2D.transform.TransformPoint(circleCollider2D.offset);
			float num3 = circleCollider2D.radius * circleCollider2D.transform.localScale.y;
			return IsInHalfPlane(borderPoint, angle, vector3 + new Vector2(num3 * Mathf.Cos(angle * ((float)Math.PI / 180f)), num3 * Mathf.Sin(angle * ((float)Math.PI / 180f))));
		}
		if (collider is PolygonCollider2D)
		{
			PolygonCollider2D polygonCollider2D = (PolygonCollider2D)collider;
			for (int i = 0; i < polygonCollider2D.points.Length; i++)
			{
				Vector2 point = collider.transform.TransformPoint(polygonCollider2D.points[i]);
				if (IsInHalfPlane(borderPoint, angle, point))
				{
					return true;
				}
			}
			return false;
		}
		return IsInHalfPlane(borderPoint, angle, collider.transform.position);
	}

	public static void GetScaleAndRotation(Transform child, out Vector3 scale, out Quaternion rotation)
	{
		Transform transform = child;
		scale = Vector3.one;
		rotation = Quaternion.identity;
		while (transform != null)
		{
			Vector3 localScale = transform.localScale;
			scale = new Vector3(scale.x * localScale.x, scale.y * localScale.y, scale.z * localScale.z);
			if (localScale.x < 0f)
			{
				rotation = Quaternion.Inverse(rotation);
			}
			rotation = transform.localRotation * rotation;
			transform = transform.parent;
		}
	}

	public static Vector2 GetObjectSizeByChildren(GameObject gameObject)
	{
		Vector2 result = Vector2.zero;
		if (gameObject.GetComponentsInChildren<Transform>().Length >= 2)
		{
			result = GetParentSize(gameObject);
		}
		return result;
	}

	public static Vector2 GetObjectSizeByCollider(GameObject gameObject)
	{
		Vector2 result = Vector2.zero;
		if ((bool)gameObject.GetComponent<BoxCollider2D>())
		{
			result = new Vector2(gameObject.GetComponent<BoxCollider2D>().size.x * gameObject.transform.localScale.x, gameObject.GetComponent<BoxCollider2D>().size.y * gameObject.transform.localScale.y);
		}
		else
		{
			Debug.LogWarning("Missing object size");
		}
		return result;
	}

	public static Vector2 GetObjectSizeByRenderer(GameObject gameObject)
	{
		Vector2 result = Vector2.zero;
		SpriteRenderer component = gameObject.GetComponent<SpriteRenderer>();
		if (component != null)
		{
			result = new Vector2(component.bounds.size.x, component.bounds.size.y);
		}
		return result;
	}

	public static Vector2 GetParentSize(GameObject gameObjectParent)
	{
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		GameObject gameObject3 = null;
		GameObject gameObject4 = null;
		Vector2 result = Vector2.zero;
		Transform[] componentsInChildren = gameObjectParent.GetComponentsInChildren<Transform>();
		foreach (Transform transform in componentsInChildren)
		{
			if (!(transform.GetComponent<SpriteRenderer>() == null))
			{
				if (gameObject == null || transform.transform.position.y > gameObject.transform.position.y)
				{
					gameObject = transform.gameObject;
				}
				if (gameObject2 == null || transform.transform.position.y < gameObject2.transform.position.y)
				{
					gameObject2 = transform.gameObject;
				}
				if (gameObject3 == null || transform.transform.position.x < gameObject3.transform.position.x)
				{
					gameObject3 = transform.gameObject;
				}
				if (gameObject4 == null || transform.transform.position.x > gameObject4.transform.position.x)
				{
					gameObject4 = transform.gameObject;
				}
			}
		}
		if (gameObject != null && gameObject2 != null && gameObject != gameObject2)
		{
			float x = Mathf.Abs(gameObject4.transform.position.x - gameObject3.transform.position.x) + (gameObject4.transform.localScale.x / 2f + gameObject3.transform.localScale.x / 2f);
			float y = Mathf.Abs(gameObject2.transform.position.y - gameObject.transform.position.y) + (gameObject2.transform.localScale.y / 2f + gameObject.transform.localScale.y / 2f);
			result = new Vector2(x, y);
		}
		return result;
	}

	public static void CopyTransformValues(Transform source, Transform copy)
	{
		Vector3 scale;
		Quaternion rotation;
		GetScaleAndRotation(source, out scale, out rotation);
		copy.position = source.position;
		copy.localScale = scale;
		copy.rotation = rotation;
	}

	public static float UIScale()
	{
		return Camera.main.orthographicSize / 5.75f * (0.5625f / ((float)Screen.height / (float)Screen.width));
	}

	public static float DistanceCircleWithRectangle(Vector2 circleCenter, float circleRadius, Vector2 rectangleCenter, float rectangleWidth, float rectangleHeight)
	{
		float num = Mathf.Max(Mathf.Abs(circleCenter.x - rectangleCenter.x) - rectangleWidth / 2f, 0f);
		float num2 = Mathf.Max(Mathf.Abs(circleCenter.y - rectangleCenter.y) - rectangleHeight / 2f, 0f);
		float num3 = num * num + num2 * num2 - circleRadius * circleRadius;
		if (num3 > 0f)
		{
			return Mathf.Sqrt(num3);
		}
		return 0f;
	}

	public static bool IsPointInDistanceToRectangle(Vector2 point, Vector2 rectangleCenter, float rectangleWidth, float rectangleHeight, float distance)
	{
		float num = Mathf.Max(Mathf.Abs(point.x - rectangleCenter.x) - rectangleWidth / 2f, 0f);
		float num2 = Mathf.Max(Mathf.Abs(point.y - rectangleCenter.y) - rectangleHeight / 2f, 0f);
		return num * num + num2 * num2 <= distance * distance;
	}

	public static float DistancePointWithRectangle(Vector2 point, Vector2 rectangleCenter, float rectangleWidth, float rectangleHeight)
	{
		float num = Mathf.Max(Mathf.Abs(point.x - rectangleCenter.x) - rectangleWidth / 2f, 0f);
		float num2 = Mathf.Max(Mathf.Abs(point.y - rectangleCenter.y) - rectangleHeight / 2f, 0f);
		return Mathf.Sqrt(num * num + num2 * num2);
	}

	public static bool LineIntersectionPoint(Vector2 pointStart1, Vector2 pointEnd1, Vector2 pointStart2, Vector2 pointEnd2, out Vector2 intersection)
	{
		float num = pointEnd1.y - pointStart1.y;
		float num2 = pointStart1.x - pointEnd1.x;
		float num3 = num * pointStart1.x + num2 * pointStart1.y;
		float num4 = pointEnd2.y - pointStart2.y;
		float num5 = pointStart2.x - pointEnd2.x;
		float num6 = num4 * pointStart2.x + num5 * pointStart2.y;
		float num7 = num * num5 - num4 * num2;
		if (num7 == 0f)
		{
			intersection = Vector2.zero;
			return false;
		}
		intersection = new Vector2((num5 * num3 - num2 * num6) / num7, (num * num6 - num4 * num3) / num7);
		return true;
	}

	public static float ClosestSqrDistanceLinePieceToPoint(Vector2 a, Vector2 b, Vector2 p)
	{
		float sqrMagnitude = (a - b).sqrMagnitude;
		if (sqrMagnitude == 0f)
		{
			return (p - a).sqrMagnitude;
		}
		float num = Vector2.Dot(p - a, b - a) / sqrMagnitude;
		if (num <= 0f)
		{
			return (p - a).sqrMagnitude;
		}
		if (num >= 1f)
		{
			return (p - b).sqrMagnitude;
		}
		return (p - (a + num * (b - a))).sqrMagnitude;
	}

	public static Vector2 ClosestPointOnLinePieceToPoint(Vector2 a, Vector2 b, Vector2 p)
	{
		float sqrMagnitude = (a - b).sqrMagnitude;
		if (sqrMagnitude == 0f)
		{
			return a;
		}
		float num = Vector2.Dot(p - a, b - a) / sqrMagnitude;
		if (num <= 0f)
		{
			return a;
		}
		if (num >= 1f)
		{
			return b;
		}
		return a + num * (b - a);
	}

	public static float PeakHeight(float startVelocity, float gravity, float deltaTime)
	{
		return (0f - startVelocity) / 2f * (startVelocity / gravity + deltaTime);
	}

	public static float PeakTime(float startVelocity, float gravity)
	{
		return (0f - startVelocity) / gravity;
	}

	public static float FallTime(float heightDiff, float gravity, float deltaTime)
	{
		return deltaTime * (-0.5f + 0.5f * Mathf.Sqrt(1f - 8f * heightDiff / (gravity * deltaTime * deltaTime)));
	}

	public static Vector2 FuturePosition(Vector2 position, Vector2 velocity, Vector2 gravity, float drag, float duration, float deltaTime, out Vector2 finalVelocity)
	{
		float num = duration;
		deltaTime = Mathf.Max(deltaTime, 1f / 60f);
		Vector2 vector = deltaTime * gravity;
		float num2 = deltaTime * drag;
		while (num > 0f)
		{
			velocity = (velocity + vector) * (1f - num2);
			position += deltaTime * velocity;
			num -= deltaTime;
		}
		finalVelocity = velocity;
		return position;
	}

	public static float FutureHeight(float afterTime, float startPosition, float startVelocity, float gravity, float deltaTime)
	{
		float num = afterTime / deltaTime;
		return startPosition + num * startVelocity + gravity * deltaTime * num * (num + 1f) / 2f;
	}

	public static float FallTime(float startVelocity, float heightDiff, float gravity, float deltaTime)
	{
		float num = deltaTime * deltaTime;
		float num2 = startVelocity * startVelocity;
		float num3 = gravity * gravity;
		float num4 = num3 * num / 4f + startVelocity * gravity * deltaTime + num2 - 2f * gravity * heightDiff;
		if (num4 < 0f)
		{
			return 0f;
		}
		return (0f - (gravity * deltaTime / 2f + startVelocity) - Mathf.Sqrt(num4)) / gravity;
	}

	public static float TimeToReachTargetSpeed(float startSpeed, float targetSpeed, float accelerationPerSecond)
	{
		return Mathf.Abs(targetSpeed - startSpeed) / accelerationPerSecond;
	}

	public static float TimeToReachDistance(float distance, float startSpeed, float maxSpeed, float accelerationPerSecond, float deltaTime)
	{
		float num = TimeToReachTargetSpeed(startSpeed, maxSpeed, accelerationPerSecond);
		float num2 = (startSpeed + maxSpeed) * 0.5f * num;
		if (num2 <= distance)
		{
			return Mathf.Max(0f, num + (distance - num2) / maxSpeed);
		}
		float num3 = 0.25f + 2f * distance / (accelerationPerSecond * deltaTime * deltaTime);
		if (num3 < 0f)
		{
			return 0f;
		}
		return deltaTime * (-0.5f + Mathf.Sqrt(num3));
	}

	public static float TraveledDistance(float startVelocity, float maxSpeed, float accelerationPerSecond, float time)
	{
		float num = TimeToReachTargetSpeed(startVelocity, maxSpeed, accelerationPerSecond);
		if (num <= time)
		{
			return num * (startVelocity + maxSpeed) * 0.5f + (time - num) * maxSpeed;
		}
		float num2 = time / num;
		float num3 = maxSpeed * num2 + (1f - num2) * startVelocity;
		float num4 = (startVelocity + num3) * 0.5f;
		return num4 * time;
	}

	public static float VelocityRequiredToJump(float height, float gravity, float deltaTime)
	{
		return (0f - (FallTime(height, gravity, deltaTime) + deltaTime)) * gravity;
	}

	public static bool CanMakeJump(Vector2 start, Vector2 endLeft, Vector2 endRight, float horizontalStartSpeed, float maxHorizontalSpeed, float verticalStartSpeed, float airAcceleration, float gravity, float deltaTime)
	{
		if (start.x > endRight.x)
		{
			Vector2 vector = endLeft - start;
			Vector2 vector2 = endRight - start;
			start = new Vector2(0f, 0f);
			endRight = new Vector2(0f - vector.x, vector.y);
			endLeft = new Vector2(0f - vector2.x, vector2.y);
			horizontalStartSpeed *= -1f;
		}
		float num = PeakHeight(verticalStartSpeed, gravity, deltaTime);
		float num2 = PeakTime(verticalStartSpeed, gravity);
		float num3 = endLeft.y - start.y;
		if (num < num3)
		{
			return false;
		}
		float num4 = FallTime(num - num3, gravity, deltaTime);
		float num5 = num2 + num4;
		float num6 = TimeToReachTargetSpeed(horizontalStartSpeed, maxHorizontalSpeed, airAcceleration);
		if (num6 >= num5)
		{
			float num7 = num5 / num6;
			float num8 = maxHorizontalSpeed * num7 + (1f - num7) * horizontalStartSpeed;
			float num9 = (horizontalStartSpeed + num8) * 0.5f;
			float num10 = num9 * num5;
			if (num10 < endLeft.x - start.x)
			{
				return false;
			}
		}
		else
		{
			float num11 = num6 * (maxHorizontalSpeed + horizontalStartSpeed) / 2f;
			float num12 = (num5 - num6) * maxHorizontalSpeed;
			if (num11 + num12 < endLeft.x - start.x)
			{
				return false;
			}
		}
		return true;
	}

	public static Vector2 GravityEffect(Vector2 gravity, float steps, float deltaTime)
	{
		return deltaTime * deltaTime * (steps + 1f) * steps * 0.25f * gravity;
	}

	public static string GameObjectFullName(GameObject go)
	{
		string text = go.name;
		Transform parent = go.transform.parent;
		while (parent != null)
		{
			text = parent.name + "/" + text;
			parent = parent.parent;
		}
		return text;
	}

	public static List<T> RandomSubList<T>(List<T> list, int count)
	{
		int num = count;
		List<T> list2 = new List<T>();
		for (int i = 0; i < list.Count; i++)
		{
			if (UnityEngine.Random.Range(0, list.Count - i) < num)
			{
				list2.Add(list[i]);
				num--;
			}
		}
		ShuffleList(list2);
		return list2;
	}

	public static void ShuffleList<T>(List<T> list)
	{
		for (int i = 0; i < list.Count - 1; i++)
		{
			int index = UnityEngine.Random.Range(i, list.Count);
			T value = list[index];
			list[index] = list[i];
			list[i] = value;
		}
	}

	public static void ShuffleArray<T>(T[] array)
	{
		for (int i = 0; i < array.Length - 1; i++)
		{
			int num = UnityEngine.Random.Range(i, array.Length);
			T val = array[num];
			array[num] = array[i];
			array[i] = val;
		}
	}
}
