using System;
using System.Collections.Generic;
using UnityEngine;

public class AchievementUI : MonoBehaviour
{
	private struct ToastData
	{
		public string name;

		public string description;
	}

	private const float ToastDuration = 5f;

	private const float ToastFadeIn = 0.25f;

	private const float ToastFadeOut = 0.6f;

	private const float GlyphCenterFromTop = 29.5f;

	private static readonly Color TextBlack = new Color(0f, 0f, 0f, 1f);

	private static readonly Color TextRed = new Color(0.83823526f, 0f, 0f, 1f);

	private static readonly Color TextFaded = new Color(0f, 0f, 0f, 0.4f);

	private static AchievementUI instance;

	private bool isOpen;

	private int openedFrame = -1;

	private Action closedCallback;

	private bool closeRequested;

	private int selectedIndex;

	private float scrollRow;

	private float targetScrollRow;

	private int visibleRows = 1;

	private KeybindingType controllerBinding;

	private float nextMoveTime;

	private bool mouseBlocked;

	private readonly List<UICamera> blockedCameras = new List<UICamera>();

	private readonly List<bool> savedUseMouse = new List<bool>();

	private Rect windowPaperRect;

	private Rect windowBackRect;

	private readonly Queue<ToastData> toastQueue = new Queue<ToastData>();

	private bool toastActive;

	private string toastName = string.Empty;

	private string toastDescription = string.Empty;

	private float toastStartTime;

	private Texture2D paperTexture;

	private Texture2D solidTexture;

	private UIFont gameFont;

	private BMFont bitmapFont;

	private Texture2D fontTexture;

	private UIAtlas iconAtlas;

	private GUIStyle fallbackStyle;

	private float fallbackScale = -1f;

	public static void OpenWindow(Action onClosed)
	{
		EnsureInstance();
		instance.isOpen = true;
		instance.closedCallback = onClosed;
		instance.closeRequested = false;
		instance.openedFrame = Time.frameCount;
		instance.selectedIndex = 0;
		instance.scrollRow = 0f;
		instance.targetScrollRow = 0f;
		instance.nextMoveTime = 0f;
		instance.controllerBinding = FindControllerBinding();
		instance.BlockUICameraMouse();
	}

	public static void CloseWindow()
	{
		if (instance == null)
		{
			return;
		}
		instance.closedCallback = null;
		instance.closeRequested = false;
		instance.isOpen = false;
		instance.RestoreUICameraMouse();
	}

	public static void ShowToast(string name, string description)
	{
		EnsureInstance();
		ToastData toastData = default(ToastData);
		toastData.name = ((name != null) ? name : string.Empty);
		toastData.description = ((description != null) ? description : string.Empty);
		instance.toastQueue.Enqueue(toastData);
	}

	private static void EnsureInstance()
	{
		if (!(instance != null))
		{
			GameObject gameObject = new GameObject("AchievementUI");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			instance = gameObject.AddComponent<AchievementUI>();
		}
	}

	private static string L(string key, string fallback)
	{
		if (Language.Has(key))
		{
			string text = Language.Get(key);
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		return fallback;
	}

	private static KeybindingType FindControllerBinding()
	{
		for (int pad = 0; pad < 4; pad++)
		{
			if (Data.IsDualSenseConnected(pad))
			{
				return Data.KeybindingTypeId2Object((Data.KeybindingTypeId)((int)Data.KeybindingTypeId.PS4_CONTROLLER1 + pad));
			}
		}
		string[] joystickNames = Input.GetJoystickNames();
		for (int pad = 0; pad < 4 && pad < joystickNames.Length; pad++)
		{
			if (!string.IsNullOrEmpty(joystickNames[pad]))
			{
				return Data.KeybindingTypeId2Object((Data.KeybindingTypeId)((int)Data.KeybindingTypeId.PS4_CONTROLLER1 + pad));
			}
		}
		return Data.KeybindingTypeId2Object(Data.KeybindingTypeId.PS4_CONTROLLER1);
	}

	private void BlockUICameraMouse()
	{
		if (mouseBlocked)
		{
			return;
		}
		blockedCameras.Clear();
		savedUseMouse.Clear();
		for (int i = 0; i < UICamera.list.size; i++)
		{
			UICamera uICamera = UICamera.list.buffer[i];
			if (uICamera != null)
			{
				blockedCameras.Add(uICamera);
				savedUseMouse.Add(uICamera.useMouse);
				uICamera.useMouse = false;
			}
		}
		mouseBlocked = true;
	}

	private void RestoreUICameraMouse()
	{
		if (!mouseBlocked)
		{
			return;
		}
		for (int i = 0; i < blockedCameras.Count && i < savedUseMouse.Count; i++)
		{
			if (blockedCameras[i] != null)
			{
				blockedCameras[i].useMouse = savedUseMouse[i];
			}
		}
		blockedCameras.Clear();
		savedUseMouse.Clear();
		mouseBlocked = false;
	}

	private static bool IsActionDown(KeybindingType bindingType, int actionIndex)
	{
		string action = bindingType.GetAction(actionIndex);
		return !string.IsNullOrEmpty(action) && cInput.IsKeyDefined(action) && cInput.GetKeyDown(action);
	}

	private static bool IsActionHeld(KeybindingType bindingType, int actionIndex)
	{
		string action = bindingType.GetAction(actionIndex);
		return !string.IsNullOrEmpty(action) && cInput.IsKeyDefined(action) && cInput.GetKey(action);
	}

	private void Update()
	{
		UpdateToast();
		if (!isOpen)
		{
			return;
		}
		if (closeRequested)
		{
			FinishClose();
			return;
		}
		if (Time.frameCount <= openedFrame)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		if (WiiUControllerInput.IsWiiU)
		{
			WiiUControllerInput.PadState padState = WiiUControllerInput.GetPad(0);
			flag3 = padState.Triggered(WiiUControllerInput.PadButton.A);
			flag4 = padState.Triggered(WiiUControllerInput.PadButton.B);
			if (padState.Triggered(WiiUControllerInput.PadButton.Up))
			{
				flag = true;
			}
			else if (padState.Triggered(WiiUControllerInput.PadButton.Down))
			{
				flag2 = true;
			}
			if (!flag && !flag2 && Time.unscaledTime >= nextMoveTime)
			{
				if (padState.leftStick.y > 0.5f)
				{
					flag = true;
				}
				else if (padState.leftStick.y < -0.5f)
				{
					flag2 = true;
				}
				if (flag || flag2)
				{
					nextMoveTime = Time.unscaledTime + 0.22f;
				}
			}
			else if (flag || flag2)
			{
				nextMoveTime = Time.unscaledTime + 0.3f;
			}
		}
		else if (controllerBinding != null)
		{
			flag |= IsActionDown(controllerBinding, 16);
			flag2 |= IsActionDown(controllerBinding, 17);
			if (!flag && !flag2 && Time.unscaledTime >= nextMoveTime)
			{
				if (IsActionHeld(controllerBinding, 13))
				{
					flag = true;
				}
				if (IsActionHeld(controllerBinding, 3))
				{
					flag2 = true;
				}
				if (flag || flag2)
				{
					nextMoveTime = Time.unscaledTime + 0.22f;
				}
			}
			flag3 = IsActionDown(controllerBinding, 2);
			flag4 = IsActionDown(controllerBinding, 12);
		}
		if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
		{
			FinishClose();
			return;
		}
		if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.PageUp))
		{
			flag = true;
		}
		if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.PageDown))
		{
			flag2 = true;
		}
		float axis = Input.GetAxis("Mouse ScrollWheel");
		if (axis > 0.01f)
		{
			flag = true;
		}
		else if (axis < -0.01f)
		{
			flag2 = true;
		}
		if (flag3 || flag4)
		{
			FinishClose();
			return;
		}
		if (flag)
		{
			MoveSelection(-1);
		}
		else if (flag2)
		{
			MoveSelection(1);
		}
	}

	private void FinishClose()
	{
		if (!isOpen)
		{
			return;
		}
		isOpen = false;
		closeRequested = false;
		RestoreUICameraMouse();
		Action action = closedCallback;
		closedCallback = null;
		if (action != null)
		{
			action();
		}
	}

	private void MoveSelection(int delta)
	{
		int num = AchievementManager.Instance.achievements.Length;
		if (num > 0)
		{
			selectedIndex = (selectedIndex + delta + num) % num;
			EnsureSelectionVisible();
		}
	}

	private void EnsureSelectionVisible()
	{
		int num = AchievementManager.Instance.achievements.Length;
		int num2 = Mathf.Max(0, num - visibleRows);
		int num3 = Mathf.Clamp(Mathf.RoundToInt(targetScrollRow), 0, num2);
		if (selectedIndex < num3)
		{
			targetScrollRow = selectedIndex;
		}
		else if (selectedIndex >= num3 + visibleRows)
		{
			targetScrollRow = selectedIndex - visibleRows + 1;
		}
		targetScrollRow = Mathf.Clamp(targetScrollRow, 0, num2);
	}

	private void UpdateToast()
	{
		if (!toastActive)
		{
			if (toastQueue.Count > 0)
			{
				ToastData toastData = toastQueue.Dequeue();
				toastName = toastData.name;
				toastDescription = toastData.description;
				toastStartTime = Time.unscaledTime;
				toastActive = true;
				PlayUnlockSound();
			}
		}
		else if (Time.unscaledTime - toastStartTime >= ToastDuration)
		{
			toastActive = false;
		}
	}

	private void PlayUnlockSound()
	{
		AudioClip audioClip = Resources.Load<AudioClip>("sound/ui/ButtonSound_Short");
		if (audioClip != null)
		{
			NGUITools.PlaySound(audioClip, SettingsSave.MAX_SFX_VOLUME, 1f);
		}
	}

	private void OnGUI()
	{
		if (!isOpen && !toastActive)
		{
			return;
		}
		GUI.depth = -100;
		if (isOpen)
		{
			DrawAchievementsWindow();
		}
		if (toastActive)
		{
			DrawToast();
		}
	}

	private void DrawAchievementsWindow()
	{
		float scale = GetScale();
		EnsureAssets();
		AchievementManager achievementManager = AchievementManager.Instance;
		AchievementItem[] array = achievementManager.achievements;
		int num = array.Length;
		if (selectedIndex >= num)
		{
			selectedIndex = Mathf.Max(0, num - 1);
		}
		GUI.color = new Color(0f, 0f, 0f, 0.55f);
		GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), solidTexture);
		GUI.color = Color.white;
		float num2 = Mathf.Min(Screen.height * 0.94f, Screen.width * 0.92f * 0.75f);
		float num3 = num2 * 4f / 3f;
		float num4 = (Screen.width - num3) * 0.5f;
		float num5 = (Screen.height - num2) * 0.5f;
		windowPaperRect = new Rect(num4, num5, num3, num2);
		if (paperTexture != null)
		{
			GUI.DrawTexture(windowPaperRect, paperTexture);
		}
		float num6 = num4 + num3 * 0.5f;
		DrawTextCentered(L("ACHIEVEMENTS", "Achievements"), num6, num5 + num2 * 0.085f, 1.12f * scale, TextBlack);
		string text = achievementManager.GetAchievedCount() + " / " + num + " " + L("ACHIEVEMENT_UNLOCKED", "unlocked");
		DrawTextCentered(text, num6, num5 + num2 * 0.148f, 0.52f * scale, TextRed);
		float num7 = num4 + num3 * 0.075f;
		float num8 = num4 + num3 * 0.925f;
		float num9 = num8 - num7;
		float num10 = num5 + num2 * 0.2f;
		float num11 = num5 + num2 * 0.8f;
		float num12 = num11 - num10;
		float num13 = 86f * scale;
		visibleRows = Mathf.Max(1, Mathf.FloorToInt(num12 / num13));
		int num14 = Mathf.Max(0, num - visibleRows);
		EnsureSelectionVisible();
		if (targetScrollRow > (float)num14)
		{
			targetScrollRow = num14;
		}
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		scrollRow = Mathf.Lerp(scrollRow, targetScrollRow, 1f - Mathf.Exp(-16f * unscaledDeltaTime));
		if (Mathf.Abs(scrollRow - targetScrollRow) < 0.002f)
		{
			scrollRow = targetScrollRow;
		}
		if (num == 0)
		{
			DrawTextCentered(L("ACHIEVEMENT_LOCKED", "Locked"), num6, num10 + 20f * scale, 0.5f * scale, TextFaded);
		}
		else
		{
			float num15 = 0.68f * scale;
			float num16 = 0.5f * scale;
			float num17 = 0.42f * scale;
			string text2 = L("ACHIEVEMENT_UNLOCKED", "Unlocked");
			string text3 = L("ACHIEVEMENT_LOCKED", "Locked");
			GUI.BeginClip(new Rect(num7, num10, num9, num12));
			for (int i = 0; i < num; i++)
			{
				float num18 = ((float)i - scrollRow) * num13;
				if (num18 + num13 < -2f || num18 > num12 + 2f)
				{
					continue;
				}
				AchievementItem achievementItem = array[i];
				bool achieved = achievementItem.Achieved;
				bool flag = i == selectedIndex;
				if (flag)
				{
					GUI.color = TextRed;
					GUI.DrawTexture(new Rect(2f * scale, num18 + 8f * scale, 5f * scale, num13 - 18f * scale), solidTexture);
					GUI.color = Color.white;
				}
				Color color = achieved ? (flag ? TextRed : TextBlack) : TextFaded;
				Color color2 = achieved ? TextBlack : TextFaded;
				DrawText(achievementItem.Name, 20f * scale, num18 + 4f * scale, num15, color);
				string text4 = achievementItem.Description ?? string.Empty;
				int current;
				int target;
				if (AchievementManager.GetCounterProgress(achievementItem, out current, out target))
				{
					text4 = text4 + " (" + Mathf.Min(current, target) + "/" + target + ")";
				}
				DrawText(text4, 20f * scale, num18 + 45f * scale, num16, color2);
				string text5 = achieved ? text2 : text3;
				float textWidth = GetTextWidth(text5, num17);
				DrawText(text5, num9 - textWidth - 14f * scale, num18 + 12f * scale, num17, achieved ? TextRed : TextFaded);
			}
			GUI.EndClip();
		}
		GUI.color = Color.white;
		float num19 = 0.54f * scale;
		float num20 = 42f * scale;
		float num21 = 26f * scale;
		float num22 = 12f * scale;
		string spriteName = "BButtonWiiU";
		string text6 = L("ACHIEVEMENT_SCROLL", "Scroll");
		string text7 = L("BACK", "Back").ToUpperInvariant();
		float num23 = num21 + 2f * scale + num21 + 8f * scale + GetTextWidth(text6, num19) + 34f * scale + num20 + 8f * scale + GetTextWidth(text7, num19);
		float num24 = num6 - num23 * 0.5f;
		float num25 = num5 + num2 * 0.875f;
		float num26 = num25 - GlyphCenterFromTop * num19;
		float num27 = num26 + 16f * scale;
		DrawIcon("ArrowUp", num24 + num21 * 0.5f, num27, num21);
		num24 += num21 + 2f * scale;
		DrawIcon("ArrowDown", num24 + num21 * 0.5f, num27, num21);
		num24 += num21 + 8f * scale;
		DrawText(text6, num24, num26, num19, TextBlack);
		num24 += GetTextWidth(text6, num19) + 34f * scale;
		windowBackRect = new Rect(num24 - 8f * scale, num25 - num20 * 0.7f, num20 + 16f * scale + 8f * scale + GetTextWidth(text7, num19), num20 * 1.4f);
		DrawIcon(spriteName, num24 + num20 * 0.5f, num27, num20);
		num24 += num20 + 8f * scale;
		DrawText(text7, num24, num26, num19, TextBlack);
		if (Event.current != null && Event.current.type == EventType.MouseDown && Event.current.button == 0)
		{
			Vector2 mousePosition = Event.current.mousePosition;
			if (windowBackRect.Contains(mousePosition) || !windowPaperRect.Contains(mousePosition))
			{
				closeRequested = true;
			}
		}
	}

	private void DrawToast()
	{
		float num = Time.unscaledTime - toastStartTime;
		float num2 = Mathf.Clamp01(num / ToastFadeIn);
		float num3 = Mathf.Clamp01((ToastDuration - num) / ToastFadeOut);
		float alpha = Mathf.Min(num2, num3);
		if (alpha <= 0f)
		{
			return;
		}
		float scale = GetScale();
		EnsureAssets();
		float num4 = Mathf.Min(520f * scale, Screen.width * 0.42f);
		float num5 = 148f * scale;
		float num6 = Screen.width - num4 - 28f * scale;
		float num7 = 90f * scale - (1f - num2) * 14f * scale;
		if (paperTexture == null)
		{
			return;
		}
		GUI.color = new Color(0f, 0f, 0f, 0.35f * alpha);
		GUI.DrawTexture(new Rect(num6 + 5f * scale, num7 + 5f * scale, num4, num5), solidTexture);
		GUI.color = new Color(1f, 1f, 1f, alpha);
		GUI.DrawTexture(new Rect(num6, num7, num4, num5), paperTexture);
		GUI.color = Color.white;
		float num8 = 0.34f * scale;
		float num9 = 0.52f * scale;
		float num10 = 0.34f * scale;
		float num11 = num4 - 52f * scale;
		string text = FitText(L("ACHIEVEMENT_TOAST_TITLE", "Achievement unlocked").ToUpperInvariant(), num8, num11);
		string text2 = FitText(toastName, num9, num11);
		string text3 = FitText(toastDescription, num10, num11);
		float num12 = num6 + 26f * scale;
		DrawText(text, num12, num7 + 16f * scale, num8, WithAlpha(TextRed, alpha));
		DrawText(text2, num12, num7 + 52f * scale, num9, WithAlpha(TextBlack, alpha));
		DrawText(text3, num12, num7 + 96f * scale, num10, WithAlpha(TextFaded, alpha));
	}

	private static Color WithAlpha(Color color, float alpha)
	{
		color.a *= alpha;
		return color;
	}

	private string FitText(string text, float fontScale, float maxWidth)
	{
		if (string.IsNullOrEmpty(text) || GetTextWidth(text, fontScale) <= maxWidth)
		{
			return text;
		}
		string text2 = text;
		while (text2.Length > 3 && GetTextWidth(text2 + "..", fontScale) > maxWidth)
		{
			text2 = text2.Substring(0, text2.Length - 1);
		}
		return text2.TrimEnd() + "..";
	}

	private static float GetScale()
	{
		return Mathf.Clamp(Screen.height / 1080f, 0.5f, 4f);
	}

	private bool HasBitmapFont()
	{
		return bitmapFont != null && bitmapFont.isValid && fontTexture != null;
	}

	private float GetTextWidth(string text, float fontScale)
	{
		if (string.IsNullOrEmpty(text))
		{
			return 0f;
		}
		if (!HasBitmapFont())
		{
			return text.Length * 30f * fontScale;
		}
		float num = 0f;
		int num2 = 0;
		for (int i = 0; i < text.Length; i++)
		{
			int num3 = text[i];
			BMGlyph glyph = bitmapFont.GetGlyph(num3);
			if (glyph == null)
			{
				num2 = 0;
				continue;
			}
			num += (float)(glyph.advance + glyph.GetKerning(num2)) * fontScale;
			num2 = num3;
		}
		return num;
	}

	private void DrawText(string text, float x, float topY, float fontScale, Color color)
	{
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (!HasBitmapFont())
		{
			if (fallbackStyle == null)
			{
				fallbackStyle = new GUIStyle(GUI.skin.label);
			}
			fallbackStyle.alignment = TextAnchor.UpperLeft;
			fallbackStyle.normal.textColor = color;
			GUI.color = Color.white;
			GUI.Label(new Rect(x, topY, 1500f, 80f * fontScale + 20f), text, fallbackStyle);
			return;
		}
		Rect uVRect = gameFont.uvRect;
		if (uVRect.width <= 0f || uVRect.height <= 0f)
		{
			uVRect = new Rect(0f, 0f, 1f, 1f);
		}
		float num = uVRect.width / (float)bitmapFont.texWidth;
		float num2 = uVRect.height / (float)bitmapFont.texHeight;
		GUI.color = color;
		float num3 = x;
		int num4 = 0;
		for (int i = 0; i < text.Length; i++)
		{
			int num5 = text[i];
			BMGlyph glyph = bitmapFont.GetGlyph(num5);
			if (glyph == null)
			{
				num4 = 0;
				continue;
			}
			int kerning = glyph.GetKerning(num4);
			if (glyph.width > 0 && glyph.height > 0)
			{
				float num6 = uVRect.xMin + num * (float)glyph.x;
				float num7 = num * (float)glyph.width;
				float num8 = uVRect.yMax - num2 * (float)glyph.y;
				float num9 = uVRect.yMax - num2 * (float)(glyph.y + glyph.height);
				Rect uV = new Rect(num6, num9, num7, num8 - num9);
				Rect rect = new Rect(num3 + (float)(glyph.offsetX + kerning) * fontScale, topY + (float)glyph.offsetY * fontScale, (float)glyph.width * fontScale, (float)glyph.height * fontScale);
				GUI.DrawTextureWithTexCoords(rect, fontTexture, uV);
			}
			num3 += (float)(glyph.advance + kerning) * fontScale;
			num4 = num5;
		}
		GUI.color = Color.white;
	}

	private void DrawTextCentered(string text, float centerX, float topY, float fontScale, Color color)
	{
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (!HasBitmapFont())
		{
			DrawText(text, centerX - 750f, topY, fontScale, color);
			return;
		}
		DrawText(text, centerX - GetTextWidth(text, fontScale) * 0.5f, topY, fontScale, color);
	}

	private void DrawIcon(string spriteName, float centerX, float centerY, float size)
	{
		if (iconAtlas == null)
		{
			return;
		}
		UISpriteData sprite = iconAtlas.GetSprite(spriteName);
		Texture texture = iconAtlas.texture;
		if (sprite == null || texture == null)
		{
			return;
		}
		float num = texture.width;
		float num2 = texture.height;
		Rect uV = new Rect((float)sprite.x / num, 1f - (float)(sprite.y + sprite.height) / num2, (float)sprite.width / num, (float)sprite.height / num2);
		Color color = GUI.color;
		GUI.color = Color.white;
		GUI.DrawTextureWithTexCoords(new Rect(centerX - size * 0.5f, centerY - size * 0.5f, size, size), texture, uV);
		GUI.color = color;
	}

	private void EnsureAssets()
	{
		if (solidTexture == null)
		{
			solidTexture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
			solidTexture.hideFlags = HideFlags.HideAndDontSave;
			solidTexture.SetPixel(0, 0, Color.white);
			solidTexture.Apply();
		}
		if (paperTexture == null)
		{
			paperTexture = Resources.Load<Texture2D>("textures/ui/MainWindow1");
		}
		if (gameFont == null)
		{
			gameFont = Resources.Load<UIFont>("fonts/InterfaceFont");
		}
		if (gameFont != null)
		{
			if (bitmapFont == null)
			{
				bitmapFont = gameFont.bmFont;
			}
			if (fontTexture == null)
			{
				fontTexture = gameFont.texture;
			}
		}
		if (iconAtlas == null)
		{
			iconAtlas = Resources.Load<UIAtlas>("atlases/OldTypoGraphyAtlas");
			if (iconAtlas == null && gameFont != null)
			{
				iconAtlas = gameFont.atlas;
			}
		}
		float scale = GetScale();
		if (fallbackScale != scale)
		{
			fallbackScale = scale;
			if (fallbackStyle == null)
			{
				fallbackStyle = new GUIStyle(GUI.skin.label);
			}
			fallbackStyle.fontSize = Mathf.RoundToInt(30f * scale);
		}
	}

	private void OnDestroy()
	{
		RestoreUICameraMouse();
		if (instance == this)
		{
			instance = null;
		}
		if (solidTexture != null)
		{
			UnityEngine.Object.Destroy(solidTexture);
		}
	}
}
