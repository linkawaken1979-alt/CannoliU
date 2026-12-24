using System.Collections.Generic;
using UnityEngine;

public class CameraBehaviour : MonoBehaviour
{
	public enum VignettingState
	{
		FADING_IN = 0,
		FADED_IN = 1,
		FADING_OUT = 2,
		FADED_OUT = 3,
		FADING_OUT_EDGES = 4,
		FADED_OUT_EDGES = 5,
		INITIAL = 6
	}

	private enum FadingState
	{
		FADING_IN = 0,
		FADED_IN = 1,
		FADING_OUT = 2,
		FADED_OUT = 3
	}

	private class FollowUnit
	{
		private Unit unit;

		private float watchingOtherDirection;

		private float lastWeight;

		private bool facingRight;

		private float timeFacingSameDirection;

		private float timeCrouching;

		private bool follow = true;

		public FollowUnit(Unit unit)
		{
			this.unit = unit;
			facingRight = unit.FacingRight;
		}

		public float GetWeight()
		{
			return Mathf.Min(1f, lastWeight);
		}

		public bool IsUnit(Unit unit)
		{
			return this.unit == unit;
		}

		public bool FacingForDuration(bool right, float duration)
		{
			return facingRight == right && duration <= timeFacingSameDirection;
		}

		public bool CrouchingForDuration(float duration)
		{
			return timeCrouching >= duration;
		}

		public void Follow(bool enable)
		{
			follow = enable;
		}

		public Vector2 GetPosition()
		{
			if (unit != null)
			{
				return unit.transform.position;
			}
			return new Vector2(0f, 0f);
		}

		public void OnInstantFocus()
		{
			timeFacingSameDirection = 0f;
			if (unit != null && unit.WasAlive(1f) && follow)
			{
				lastWeight = 1f;
			}
			else
			{
				lastWeight = 0f;
			}
		}

		public void Update()
		{
			WeightUpdate();
			if (unit != null && unit.IsAlive)
			{
				UpdateFacingDirection();
				UpdateCrouching();
			}
		}

		private void WeightUpdate()
		{
			float num = 1f;
			if (unit != null && unit.WasAlive(1f) && follow)
			{
				lastWeight = Mathf.Min(1f, lastWeight + num);
			}
			else
			{
				lastWeight = Mathf.Max(0f, lastWeight - num);
			}
		}

		private void UpdateFacingDirection()
		{
			if (unit.FacingRight == facingRight)
			{
				timeFacingSameDirection += Time.deltaTime;
				return;
			}
			timeFacingSameDirection = 0f;
			facingRight = !facingRight;
		}

		private void UpdateCrouching()
		{
			if (unit.IsCrouching() && !unit.IsAttacking)
			{
				timeCrouching += Time.deltaTime;
			}
			else
			{
				timeCrouching = 0f;
			}
		}
	}

	private const float FOCUS_DIST_X = 2f;

	private const float FOCUS_DIST_Y = 0f;

	private const float FOCUS_TRIGGER_DIST_X = 0.6f;

	private const float FOCUS_TRIGGER_DIST_Y = 0f;

	private FadingState fadingState = FadingState.FADED_IN;

	private float fadingT;

	private UITexture fadingTexture;

	private float fadeSpeed;

	private List<CameraLimit> cameraLimits = new List<CameraLimit>();

	private List<FollowUnit> followUnits = new List<FollowUnit>(4);

	private bool calibratingCameraX;

	private bool calibratingCameraY;

	private float calibratePositionX;

	private float calibratePositionY;

	private float noMoveCenterX;

	private float noMoveCenterY;

	private Vector3 velocity;

	private BoxCollider2D boxCollider2D;

	private Vector2 lastTargetPosition;

	private float lastFocusMove = -100f;

	private List<FollowUnit>[] followUnitsSorted = new List<FollowUnit>[2];

	private float targetCameraSize = 4.5f;

	private float crouchOffset;

	private bool zoomLowAspectRatios;

	private Camera extraCamera;

	private Camera cachedCamera;

	private Vector2 extraCameraHalfSize;

	private int lastCameraWidth;

	private int lastCameraHeight;

	private Vignetting vignettingManager;

	private float vignettingTimer;

	private float vignettingSpeed = 1f;

	private float vignettingINLimit = 2000f;

	private float vignettingOutLimit;

	private float vignettingOutEdgesLimit = 3f;

	private static CameraBehaviour instance;

	public VignettingState VignettingCurrentState { get; private set; }

	public bool LimitsEnabled { get; set; }

	public static CameraBehaviour Instance
	{
		get
		{
			if (instance == null)
			{
				instance = Object.FindObjectOfType<CameraBehaviour>();
			}
			return instance;
		}
		private set
		{
			instance = value;
		}
	}

	private void Awake()
	{
		Instance = this;
		cachedCamera = GetComponent<Camera>();
		if (boxCollider2D == null)
		{
			boxCollider2D = GetComponent<BoxCollider2D>();
			VignettingCurrentState = VignettingState.INITIAL;
			vignettingManager = base.gameObject.GetComponent<Vignetting>();
			vignettingManager.enabled = false;
		}
		for (int i = 0; i < followUnitsSorted.Length; i++)
		{
			followUnitsSorted[i] = new List<FollowUnit>(followUnits.Count);
		}
	}

	private void Start()
	{
		fadingTexture = UIManager.Instance.ActivateMenu("Fading", true).GetComponent<UITexture>();
	}

	public void FadeOut(float duration)
	{
		if (duration <= 0f)
		{
			ChangeFadingState(FadingState.FADED_OUT);
			return;
		}
		fadeSpeed = 1f / duration;
		ChangeFadingState(FadingState.FADING_OUT);
	}

	public void FadeIn(float duration)
	{
		if (duration <= 0f)
		{
			ChangeFadingState(FadingState.FADED_IN);
			return;
		}
		fadeSpeed = 1f / duration;
		ChangeFadingState(FadingState.FADING_IN);
	}

	private void UpdateFadeAlpha()
	{
		fadingTexture.alpha = fadingT * fadingT * (3f - 2f * fadingT);
	}

	private void UpdateFadingState()
	{
		switch (fadingState)
		{
		case FadingState.FADED_IN:
			break;
		case FadingState.FADED_OUT:
			break;
		case FadingState.FADING_IN:
			fadingT -= Time.deltaTime * fadeSpeed;
			if (fadingT <= 0f)
			{
				ChangeFadingState(FadingState.FADED_IN);
			}
			else
			{
				UpdateFadeAlpha();
			}
			break;
		case FadingState.FADING_OUT:
			fadingT += Time.deltaTime * fadeSpeed;
			if (fadingT >= 1f)
			{
				ChangeFadingState(FadingState.FADED_OUT);
			}
			else
			{
				UpdateFadeAlpha();
			}
			break;
		}
	}

	private void ChangeFadingState(FadingState newState)
	{
		switch (fadingState)
		{
		case FadingState.FADED_IN:
			fadingTexture.enabled = true;
			break;
		}
		switch (newState)
		{
		case FadingState.FADED_IN:
			fadingT = 0f;
			fadingTexture.enabled = false;
			UpdateFadeAlpha();
			break;
		case FadingState.FADED_OUT:
			fadingT = 1f;
			UpdateFadeAlpha();
			break;
		}
		fadingState = newState;
	}

	public void ChangeVignettingState(VignettingState newState, bool instant = false)
	{
		if (VignettingCurrentState == VignettingState.FADED_OUT_EDGES)
		{
			vignettingManager.blur = 0f;
		}
		if (newState == VignettingState.FADING_OUT_EDGES)
		{
			vignettingManager.blur = 0.3f;
		}
		vignettingTimer = ((!instant) ? 0f : 1f);
		VignettingCurrentState = newState;
		UpdateVignetting();
	}

	public void EnableVignetting(bool state)
	{
		vignettingManager.enabled = state;
	}

	public void ChangeOrthographicSize(float size, bool smoothly)
	{
		targetCameraSize = size;
		if (!smoothly)
		{
			ChangeOrthographicSize(ActualTargetCameraSize());
		}
	}

	public void SetZoomLowAspectRatios(bool enabled)
	{
		if (zoomLowAspectRatios != enabled)
		{
			zoomLowAspectRatios = enabled;
			ChangeOrthographicSize(ActualTargetCameraSize());
		}
	}

	private float ActualTargetCameraSize()
	{
		if (zoomLowAspectRatios && Screen.width > 0)
		{
			return Mathf.Max(1.6f * (float)Screen.height / (float)Screen.width, 1f) * targetCameraSize;
		}
		return targetCameraSize;
	}

	private void UpdateCameraSize()
	{
		float num = ActualTargetCameraSize();
		float num2 = num - cachedCamera.orthographicSize;
		if (num2 != 0f)
		{
			float deltaTime = Time.deltaTime;
			if (deltaTime >= Mathf.Abs(num2))
			{
				ChangeOrthographicSize(num);
			}
			else if (num2 > 0f)
			{
				ChangeOrthographicSize(cachedCamera.orthographicSize + deltaTime);
			}
			else
			{
				ChangeOrthographicSize(cachedCamera.orthographicSize - deltaTime);
			}
		}
		else if (lastCameraWidth != Screen.width || lastCameraHeight != Screen.height)
		{
			ChangeOrthographicSize(cachedCamera.orthographicSize);
		}
	}

	private void ChangeOrthographicSize(float actualSize)
	{
		cachedCamera.orthographicSize = actualSize;
		lastCameraWidth = Screen.width;
		lastCameraHeight = Screen.height;
		float num = actualSize * 2f;
		if (boxCollider2D == null)
		{
			boxCollider2D = GetComponent<BoxCollider2D>();
		}
		boxCollider2D.size = new Vector2(num * (float)Screen.width / (float)Screen.height, num);
	}

	public Vector2 CameraViewSize()
	{
		return boxCollider2D.size;
	}

	public bool IsInsideCameraViewRange(Vector2 position, AdvancedFixedRange advancedFixedRange, Vector2 extraRange)
	{
		return IsInsideCameraViewRange(position, base.transform.position, boxCollider2D.size / 2f, advancedFixedRange, extraRange) || (HasExtraCamera() && IsInsideCameraViewRange(position, extraCamera.transform.position, extraCameraHalfSize, advancedFixedRange, extraRange));
	}

	private bool IsInsideCameraViewRange(Vector2 position, Vector2 cameraPosition, Vector2 cameraHalfSize, AdvancedFixedRange advancedFixedRange, Vector2 extraRange)
	{
		Vector2 vector = position - cameraPosition;
		if (vector.x > 0f)
		{
			if (vector.x > cameraHalfSize.x + advancedFixedRange.left + extraRange.x)
			{
				return false;
			}
		}
		else if (0f - vector.x > cameraHalfSize.x + advancedFixedRange.right + extraRange.x)
		{
			return false;
		}
		if (vector.y > 0f)
		{
			if (vector.y > cameraHalfSize.y + advancedFixedRange.up + extraRange.y)
			{
				return false;
			}
		}
		else if (0f - vector.y > cameraHalfSize.y + advancedFixedRange.down + extraRange.y)
		{
			return false;
		}
		return true;
	}

	public bool IsInsideCameraRange(Vector2 position, AdvancedFixedRange advancedFixedRange, Vector2 extraRange)
	{
		return IsInsideCameraViewRange(position, base.transform.position, advancedFixedRange, extraRange) || (HasExtraCamera() && IsInsideCameraViewRange(position, extraCamera.transform.position, advancedFixedRange, extraRange));
	}

	private bool IsInsideCameraViewRange(Vector2 position, Vector2 cameraPosition, AdvancedFixedRange advancedFixedRange, Vector2 extraRange)
	{
		Vector2 vector = position - cameraPosition;
		if (vector.x > 0f)
		{
			if (vector.x > advancedFixedRange.left + extraRange.x)
			{
				return false;
			}
		}
		else if (0f - vector.x > advancedFixedRange.right + extraRange.x)
		{
			return false;
		}
		if (vector.y > 0f)
		{
			if (vector.y > advancedFixedRange.up + extraRange.y)
			{
				return false;
			}
		}
		else if (0f - vector.y > advancedFixedRange.down + extraRange.y)
		{
			return false;
		}
		return true;
	}

	public Vector2 DistanceToMainCamera(Vector2 position, Vector2 reducedRange)
	{
		return DistanceToCameraView(position, base.transform.position, reducedRange);
	}

	public Vector2 DistanceToMainCameraView(Vector2 position)
	{
		return DistanceToCameraView(position, base.transform.position, boxCollider2D.size / 2f);
	}

	public Vector2 DistanceToMainCameraView(Vector2 position, Vector2 reducedRange)
	{
		return DistanceToCameraView(position, base.transform.position, boxCollider2D.size / 2f + reducedRange);
	}

	public bool HasExtraCamera()
	{
		return extraCamera != null;
	}

	public Vector2 DistanceToExtraCamera(Vector2 position, Vector2 reducedRange)
	{
		return DistanceToCameraView(position, extraCamera.transform.position, reducedRange);
	}

	public Vector2 DistanceToExtraCameraView(Vector2 position)
	{
		return DistanceToCameraView(position, extraCamera.transform.position, extraCameraHalfSize);
	}

	public Vector2 DistanceToExtraCameraView(Vector2 position, Vector2 maxSoundRange)
	{
		return DistanceToCameraView(position, extraCamera.transform.position, extraCameraHalfSize + maxSoundRange);
	}

	private Vector2 DistanceToCameraView(Vector2 position, Vector2 cameraPosition, Vector2 halfSize)
	{
		Vector2 vector = position - cameraPosition;
		Vector2 result = new Vector2(0f, 0f);
		if (vector.y < 0f - halfSize.y)
		{
			result.y = vector.y + halfSize.y;
		}
		else if (vector.y > halfSize.y)
		{
			result.y = vector.y - halfSize.y;
		}
		if (vector.x < 0f - halfSize.x)
		{
			result.x = vector.x + halfSize.x;
		}
		else if (vector.x > halfSize.x)
		{
			result.x = vector.x - halfSize.x;
		}
		return result;
	}

	public void FollowUnits(List<Unit> units, bool instantFocus)
	{
		followUnits.Clear();
		if (units != null)
		{
			for (int i = 0; i < units.Count; i++)
			{
				FollowUnit item = new FollowUnit(units[i]);
				followUnits.Add(item);
			}
		}
		if (instantFocus)
		{
			InstantFocus();
		}
	}

	public void StopFollowingUnits()
	{
		followUnits.Clear();
	}

	public void AlsoFollowUnit(Unit unit)
	{
		FollowUnit item = new FollowUnit(unit);
		followUnits.Add(item);
	}

	public void StopOrStartFollowingUnitSmoothly(Unit unit, bool enable)
	{
		for (int i = 0; i < followUnits.Count; i++)
		{
			FollowUnit followUnit = followUnits[i];
			if (followUnit.IsUnit(unit))
			{
				followUnit.Follow(enable);
				break;
			}
		}
	}

	public void SetCameraLevelLimits(List<CameraLimit> cameraLimits)
	{
		this.cameraLimits = cameraLimits;
	}

	public void RemoveCameraLimits()
	{
		cameraLimits.Clear();
	}

	public void InstantFocus()
	{
		for (int i = 0; i < followUnits.Count; i++)
		{
			followUnits[i].OnInstantFocus();
		}
		Vector3 vector = AveragePosition();
		CameraLimit currentCameraLimits = GetCurrentCameraLimits(vector);
		if (currentCameraLimits != null)
		{
			vector = currentCameraLimits.GetLimitedPosition(vector);
		}
		vector.z = base.transform.position.z;
		base.transform.position = vector;
		calibratingCameraX = false;
		calibratingCameraY = false;
		noMoveCenterX = vector.x;
		noMoveCenterY = vector.y;
		crouchOffset = 0f;
		velocity = Vector3.zero;
		calibratePositionX = 0f;
	}

	public float GetViewBoundaryLeftOrRight(bool right)
	{
		if (right)
		{
			return base.transform.position.x + 2f * cachedCamera.orthographicSize;
		}
		return base.transform.position.x - 2f * cachedCamera.orthographicSize;
	}

	public bool IsInView(Vector2 v)
	{
		if (!LimitsEnabled)
		{
			return true;
		}
		Vector2 vector = (Vector2)base.transform.InverseTransformPoint(v) - boxCollider2D.offset;
		Vector2 vector2 = boxCollider2D.size / 2f;
		return Mathf.Abs(vector.x) <= vector2.x && Mathf.Abs(vector.y) <= vector2.y;
	}

	public bool IsPartiallyInView(Vector2 topRight, Vector2 bottomLeft, bool requiresLimitsEnabled)
	{
		if (!LimitsEnabled && requiresLimitsEnabled)
		{
			return true;
		}
		Vector2 center = boxCollider2D.offset;
		Vector2 vector = boxCollider2D.size / 2f;
		Vector2 vector2 = (Vector2)base.transform.InverseTransformPoint(topRight) - center;
		Vector2 vector3 = (Vector2)base.transform.InverseTransformPoint(bottomLeft) - center;
		Vector2 vector4 = (Vector2)base.transform.InverseTransformPoint(new Vector2(topRight.x, bottomLeft.y)) - center;
		Vector2 vector5 = (Vector2)base.transform.InverseTransformPoint(new Vector2(bottomLeft.x, topRight.y)) - center;
		float num = Mathf.Min(Mathf.Min(vector2.x, vector3.x), Mathf.Min(vector4.x, vector5.x));
		if (num > vector.x)
		{
			return false;
		}
		float num2 = Mathf.Max(Mathf.Max(vector2.x, vector3.x), Mathf.Max(vector4.x, vector5.x));
		if (num2 < 0f - vector.x)
		{
			return false;
		}
		float num3 = Mathf.Min(Mathf.Min(vector2.y, vector3.y), Mathf.Min(vector4.y, vector5.y));
		if (num3 > vector.y)
		{
			return false;
		}
		float num4 = Mathf.Max(Mathf.Max(vector2.y, vector3.y), Mathf.Max(vector4.y, vector5.y));
		if (num4 < 0f - vector.y)
		{
			return false;
		}
		Vector2 vector6 = base.transform.TransformPoint(center + vector);
		Vector2 vector7 = base.transform.TransformPoint(center - vector);
		Vector2 vector8 = base.transform.TransformPoint(center + new Vector2(vector.x, 0f - vector.y));
		Vector2 vector9 = base.transform.TransformPoint(center + new Vector2(0f - vector.x, vector.y));
		float num5 = Mathf.Min(Mathf.Min(vector6.x, vector7.x), Mathf.Min(vector8.x, vector9.x));
		if (num5 > topRight.x)
		{
			return false;
		}
		float num6 = Mathf.Max(Mathf.Max(vector6.x, vector7.x), Mathf.Max(vector8.x, vector9.x));
		if (num6 < bottomLeft.x)
		{
			return false;
		}
		float num7 = Mathf.Min(Mathf.Min(vector6.y, vector7.y), Mathf.Min(vector8.y, vector9.y));
		if (num7 > topRight.y)
		{
			return false;
		}
		float num8 = Mathf.Max(Mathf.Max(vector6.y, vector7.y), Mathf.Max(vector8.y, vector9.y));
		if (num8 < bottomLeft.y)
		{
			return false;
		}
		return true;
	}

	public bool IsCompletelyInView(Vector2 topRight, Vector2 bottomLeft)
	{
		if (!LimitsEnabled)
		{
			return true;
		}
		Vector2 center = boxCollider2D.offset;
		Vector2 vector = boxCollider2D.size / 2f;
		Vector2 vector2 = (Vector2)base.transform.InverseTransformPoint(topRight) - center;
		Vector2 vector3 = (Vector2)base.transform.InverseTransformPoint(bottomLeft) - center;
		Vector2 vector4 = (Vector2)base.transform.InverseTransformPoint(new Vector2(topRight.x, bottomLeft.y)) - center;
		Vector2 vector5 = (Vector2)base.transform.InverseTransformPoint(new Vector2(bottomLeft.x, topRight.y)) - center;
		float num = Mathf.Min(Mathf.Min(vector2.x, vector3.x), Mathf.Min(vector4.x, vector5.x));
		if (num < 0f - vector.x)
		{
			return false;
		}
		float num2 = Mathf.Max(Mathf.Max(vector2.x, vector3.x), Mathf.Max(vector4.x, vector5.x));
		if (num2 > vector.x)
		{
			return false;
		}
		float num3 = Mathf.Min(Mathf.Min(vector2.y, vector3.y), Mathf.Min(vector4.y, vector5.y));
		if (num3 < 0f - vector.y)
		{
			return false;
		}
		float num4 = Mathf.Max(Mathf.Max(vector2.y, vector3.y), Mathf.Max(vector4.y, vector5.y));
		if (num4 > vector.y)
		{
			return false;
		}
		return true;
	}

	public bool IntersectsWithLine(Vector2 lineStartPoint, Vector2 lineEndPoint, float extraHalfHeight, float extraHalfWidth, out Vector2 position)
	{
		if (!LimitsEnabled)
		{
			position = Vector2.zero;
			return false;
		}
		Vector2 center = boxCollider2D.offset;
		Vector2 vector = boxCollider2D.size / 2f;
		vector.x += extraHalfWidth;
		vector.y += extraHalfHeight;
		Vector2 vector2 = (Vector2)base.transform.InverseTransformPoint(lineStartPoint) - center;
		if (0f - vector.x <= vector2.x && vector2.x <= vector.x && 0f - vector.y <= vector2.y && vector2.y <= vector.y)
		{
			position = lineStartPoint;
			return true;
		}
		Vector2 vector3 = (Vector2)base.transform.InverseTransformPoint(lineEndPoint) - center;
		float num = vector3.y - vector2.y;
		float num2 = vector3.x - vector2.x;
		float num3 = float.PositiveInfinity;
		position = Vector2.zero;
		if (num2 != 0f)
		{
			for (int i = 0; i < 2; i++)
			{
				float num4 = ((i != 0) ? (0f - vector.x) : vector.x);
				float num5 = num / num2 * (num4 - vector2.x) + vector2.y;
				if (0f - vector.y <= num5 && num5 <= vector.y && Mathf.Min(vector2.x, vector3.x) <= num4 && num4 <= Mathf.Max(vector2.x, vector3.x))
				{
					Vector2 vector4 = new Vector2(num4, num5);
					float sqrMagnitude = (vector2 - vector4).sqrMagnitude;
					if (sqrMagnitude < num3)
					{
						num3 = sqrMagnitude;
						position = vector4;
					}
				}
			}
		}
		if (num != 0f)
		{
			for (int j = 0; j < 2; j++)
			{
				float num6 = ((j != 0) ? (0f - vector.y) : vector.y);
				float num7 = num2 / num * (num6 - vector2.y) + vector2.x;
				if (0f - vector.x <= num7 && num7 <= vector.x && Mathf.Min(vector2.y, vector3.y) <= num6 && num6 <= Mathf.Max(vector2.y, vector3.y))
				{
					Vector2 vector5 = new Vector2(num7, num6);
					float sqrMagnitude2 = (vector2 - vector5).sqrMagnitude;
					if (sqrMagnitude2 < num3)
					{
						num3 = sqrMagnitude2;
						position = vector5;
					}
				}
			}
		}
		if (!float.IsPositiveInfinity(num3))
		{
			position = base.transform.TransformPoint(position);
			return true;
		}
		return false;
	}

	public void AddExtraCamera(Camera camera)
	{
		extraCamera = camera;
		if (camera != null)
		{
			float orthographicSize = camera.orthographicSize;
			if (boxCollider2D == null)
			{
				boxCollider2D = GetComponent<BoxCollider2D>();
			}
			extraCameraHalfSize = new Vector2(orthographicSize * camera.rect.width / camera.rect.height, orthographicSize);
		}
	}

	private void CheckMargins()
	{
		Vector2 vector = AveragePosition();
		if (Mathf.Abs(noMoveCenterX - vector.x) > 0.605f)
		{
			calibratingCameraX = true;
			bool flag = vector.x > noMoveCenterX;
			bool flag2 = false;
			for (int i = 0; i < followUnits.Count; i++)
			{
				FollowUnit followUnit = followUnits[i];
				if (followUnit.FacingForDuration(!flag, 0.4f))
				{
					flag2 = true;
					break;
				}
			}
			if (flag2)
			{
				calibratePositionX = ((!flag) ? (-1f) : 1f) * 0.6f / 2f;
				if (flag)
				{
					noMoveCenterX = vector.x - 0.6f;
				}
				else
				{
					noMoveCenterX = vector.x + 0.6f;
				}
			}
			else if (flag)
			{
				calibratePositionX = 1f;
				noMoveCenterX = vector.x - 0.6f;
			}
			else
			{
				calibratePositionX = -1f;
				noMoveCenterX = vector.x + 0.6f;
			}
			lastFocusMove = Time.timeSinceLevelLoad;
		}
		if (Mathf.Abs(calibratePositionX) != 0f && Time.timeSinceLevelLoad - lastFocusMove >= 0.4f)
		{
			for (int j = 0; j < followUnits.Count; j++)
			{
				FollowUnit followUnit2 = followUnits[j];
				if (followUnit2.FacingForDuration(calibratePositionX < 0f, 0.4f))
				{
					calibratePositionX = 0f;
					noMoveCenterX = vector.x;
					calibratingCameraX = true;
					break;
				}
			}
		}
		bool flag3 = false;
		bool flag4 = true;
		for (int k = 0; k < followUnits.Count; k++)
		{
			FollowUnit followUnit3 = followUnits[k];
			if (followUnit3.GetWeight() > 0f)
			{
				if (!followUnit3.CrouchingForDuration(1f))
				{
					flag4 = false;
					break;
				}
				flag3 = true;
			}
		}
		if (flag4 && flag3)
		{
			if (crouchOffset > -3f)
			{
				calibratingCameraY = true;
				crouchOffset = Mathf.Max(-3f, crouchOffset - 3f * Time.deltaTime);
			}
		}
		else if (crouchOffset < 0f)
		{
			calibratingCameraY = true;
			crouchOffset = Mathf.Min(0f, crouchOffset + 12f * Time.deltaTime);
		}
		if (Mathf.Abs(noMoveCenterY - vector.y - crouchOffset) > 0f)
		{
			calibratingCameraY = true;
			if (vector.y - crouchOffset > noMoveCenterY)
			{
				calibratePositionY = 1f;
				noMoveCenterY = vector.y;
			}
			else
			{
				calibratePositionY = -1f;
				noMoveCenterY = vector.y;
			}
		}
	}

	private void Update()
	{
		UpdateFadingState();
		UpdateVignetting();
	}

	private void LateUpdate()
	{
		if (base.enabled)
		{
			UpdateCameraSize();
			TrackPlayer();
		}
	}

	private void UpdateVignetting()
	{
		if (VignettingCurrentState == VignettingState.FADING_IN)
		{
			vignettingTimer += Time.deltaTime * vignettingSpeed;
			vignettingManager.intensity = Mathf.Lerp(vignettingManager.intensity, vignettingINLimit, vignettingTimer);
			if (vignettingManager.intensity == vignettingINLimit)
			{
				ChangeVignettingState(VignettingState.FADED_IN);
			}
		}
		else if (VignettingCurrentState == VignettingState.FADING_OUT)
		{
			vignettingTimer += Time.deltaTime * vignettingSpeed;
			vignettingManager.intensity = Mathf.Lerp(vignettingManager.intensity, vignettingOutLimit, vignettingTimer);
			if (vignettingManager.intensity == vignettingOutLimit)
			{
				ChangeVignettingState(VignettingState.FADED_OUT);
			}
		}
		else if (VignettingCurrentState == VignettingState.FADING_OUT_EDGES)
		{
			vignettingTimer += Time.deltaTime * vignettingSpeed;
			vignettingManager.intensity = Mathf.Lerp(vignettingManager.intensity, vignettingOutEdgesLimit, vignettingTimer);
			if (vignettingManager.intensity == vignettingOutEdgesLimit)
			{
				ChangeVignettingState(VignettingState.FADED_OUT_EDGES);
			}
		}
	}

	private Vector2 AveragePosition()
	{
		if (followUnits.Count <= 2)
		{
			Vector2 vector = new Vector2(0f, 0f);
			float num = 0f;
			for (int i = 0; i < followUnits.Count; i++)
			{
				FollowUnit followUnit = followUnits[i];
				float weight = followUnit.GetWeight();
				if (weight > 0f)
				{
					num += weight;
					vector += weight * followUnit.GetPosition();
				}
			}
			if (num > 0f)
			{
				lastTargetPosition = vector / num;
			}
		}
		else
		{
			for (int j = 0; j < followUnitsSorted.Length; j++)
			{
				followUnitsSorted[j].Clear();
			}
			float num2 = 0f;
			for (int k = 0; k < followUnits.Count; k++)
			{
				FollowUnit followUnit2 = followUnits[k];
				float weight2 = followUnit2.GetWeight();
				if (!(weight2 > 0f))
				{
					continue;
				}
				num2 += weight2;
				Vector2 position = followUnit2.GetPosition();
				for (int l = 0; l < 2; l++)
				{
					List<FollowUnit> list = followUnitsSorted[l];
					int m;
					for (m = 0; m < list.Count && !(position[l] < list[m].GetPosition()[l]); m++)
					{
					}
					list.Insert(m, followUnit2);
				}
			}
			if (num2 > 0f)
			{
				Vector2 vector2 = new Vector2(0f, 0f);
				for (int n = 0; n < 2; n++)
				{
					float num3 = 0f;
					float num4 = 0f;
					float num5 = 0f;
					List<FollowUnit> list2 = followUnitsSorted[n];
					for (int num6 = 0; num6 < list2.Count; num6++)
					{
						FollowUnit followUnit3 = list2[num6];
						float num7 = Mathf.Min(1f - num5, followUnit3.GetWeight());
						if (num7 > 0f)
						{
							num3 += followUnit3.GetPosition()[n] * num7;
							num5 += num7;
						}
					}
					num5 = 0f;
					for (int num8 = list2.Count - 1; num8 >= 0; num8--)
					{
						FollowUnit followUnit4 = list2[num8];
						float num9 = Mathf.Min(1f - num5, followUnit4.GetWeight());
						if (num9 > 0f)
						{
							num4 += followUnit4.GetPosition()[n] * num9;
							num5 += num9;
						}
					}
					if (num2 < 1f)
					{
						vector2[n] = (num3 + num4) / 2f / num2;
					}
					else
					{
						vector2[n] = (num3 + num4) / 2f;
					}
				}
				lastTargetPosition = vector2;
			}
		}
		return lastTargetPosition;
	}

	private void TrackPlayer()
	{
		if (followUnits.Count == 0 || !(Time.deltaTime > 0f))
		{
			return;
		}
		for (int i = 0; i < followUnits.Count; i++)
		{
			followUnits[i].Update();
		}
		Vector3 position = base.transform.position;
		CheckMargins();
		if (calibratingCameraX || calibratingCameraY)
		{
			Vector3 vector = position;
			if (calibratingCameraX)
			{
				vector.x = noMoveCenterX + calibratePositionX * 2f;
			}
			if (calibratingCameraY)
			{
				vector.y = noMoveCenterY + calibratePositionY * 0f;
			}
			CameraLimit currentCameraLimits = GetCurrentCameraLimits(vector);
			vector.y += crouchOffset;
			if (currentCameraLimits != null)
			{
				vector = currentCameraLimits.GetLimitedPosition(vector);
			}
			vector.z = position.z;
			Vector3 position2 = Vector3.SmoothDamp(base.transform.position, vector, ref velocity, 0.35f);
			base.transform.position = position2;
			calibratingCameraX = calibratingCameraX && Mathf.Abs(position2.x - vector.x) > 0.01f;
			calibratingCameraY = calibratingCameraY && Mathf.Abs(position2.y - vector.y) > 0.01f;
		}
		else
		{
			velocity = Vector2.zero;
		}
	}

	private CameraLimit GetCurrentCameraLimits(Vector2 cameraPosition)
	{
		for (int i = 0; i < cameraLimits.Count; i++)
		{
			CameraLimit cameraLimit = cameraLimits[i];
			if (cameraLimit != null && cameraLimit.gameObject.activeSelf && cameraLimit.GetRect(false, true).Contains(cameraPosition))
			{
				return cameraLimit;
			}
		}
		return null;
	}

	private Vector2 LimitCameraPosition(Vector2 cameraPosition)
	{
		for (int i = 0; i < cameraLimits.Count; i++)
		{
			CameraLimit cameraLimit = cameraLimits[i];
			if (cameraLimit != null && cameraLimit.gameObject.activeSelf && cameraLimit.GetRect(false, true).Contains(cameraPosition))
			{
				return cameraLimit.GetLimitedPosition(cameraPosition);
			}
		}
		return cameraPosition;
	}
}
