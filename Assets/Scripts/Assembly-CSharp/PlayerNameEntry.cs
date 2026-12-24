using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerNameEntry : MonoBehaviour
{
	public const int MaxNameLength = 12;

	private const string Characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-_.";

	private const int GridColumns = 13;

	private static readonly string[] BottomLabels = new string[4] { "SPACE", "DEL", "CANCEL", "OK" };

	private static readonly int[] BottomStartColumns = new int[4] { 0, 4, 7, 10 };

	private static readonly int[] BottomColumnSpans = new int[4] { 4, 3, 3, 3 };

	private static PlayerNameEntry instance;

	private bool isOpen;

	private int closedFrame = -1;

	private string title = string.Empty;

	private string currentText = string.Empty;

	private string errorMessage = string.Empty;

	private Action<string> submittedCallback;

	private Action cancelledCallback;

	private Func<string, string> validationCallback;

	private KeybindingType controllerBinding;

	private int selectedIndex;

	private int openedFrame;

	private float blinkTime;

	private int wiiUSlot = -1;

	private float wiiUNextMoveTime;

	private Texture2D paperTexture;

	private Texture2D solidTexture;

	private UIFont gameFont;

	private BMFont bitmapFont;

	private Texture2D fontTexture;

	private UIAtlas iconAtlas;

	private GUIStyle fallbackStyle;

	private float fallbackScale = -1f;

	private readonly List<UICamera> blockedCameras = new List<UICamera>();

	private readonly List<bool> savedUseMouse = new List<bool>();

	private bool mouseBlocked;

	public static bool IsOpen
	{
		get
		{
			return instance != null && instance.isOpen;
		}
	}

	public static bool IsOpenOrJustClosed
	{
		get
		{
			if (instance == null)
			{
				return false;
			}
			return instance.isOpen || Time.frameCount <= instance.closedFrame;
		}
	}

	public static void Open(string title, string initialText, KeybindingType controllerBinding, Func<string, string> validation, Action<string> onSubmitted, Action onCancelled, int wiiUSlot = -1)
	{
		EnsureInstance();
		instance.OpenInternal(title, initialText, controllerBinding, validation, onSubmitted, onCancelled, wiiUSlot);
	}

	public static void CloseIfOpen()
	{
		if (instance != null && instance.isOpen)
		{
			instance.isOpen = false;
			instance.closedFrame = Time.frameCount;
			instance.submittedCallback = null;
			instance.cancelledCallback = null;
			instance.validationCallback = null;
			instance.RestoreUICameraMouse();
		}
	}

	private static void EnsureInstance()
	{
		if (instance != null)
		{
			return;
		}
		GameObject go = new GameObject("PlayerNameEntry");
		UnityEngine.Object.DontDestroyOnLoad(go);
		instance = go.AddComponent<PlayerNameEntry>();
	}

	private void OpenInternal(string title, string initialText, KeybindingType controllerBinding, Func<string, string> validation, Action<string> onSubmitted, Action onCancelled, int wiiUSlot)
	{
		isOpen = true;
		this.title = title;
		currentText = NormalizeName(SanitizeText(initialText));
		errorMessage = string.Empty;
		this.controllerBinding = ((controllerBinding != null) ? controllerBinding : FindAnyControllerBinding());
		validationCallback = validation;
		submittedCallback = onSubmitted;
		cancelledCallback = onCancelled;
		selectedIndex = 0;
		openedFrame = Time.frameCount;
		blinkTime = 0f;
		this.wiiUSlot = wiiUSlot;
		wiiUNextMoveTime = 0f;
		BlockUICameraMouse();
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

	private static KeybindingType FindAnyControllerBinding()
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
		return null;
	}

	private void Update()
	{
		if (!isOpen)
		{
			return;
		}
		blinkTime += Time.unscaledDeltaTime;
		if (Time.frameCount <= openedFrame)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		bool directSubmit = Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.KeypadMinus);
		if (WiiUControllerInput.IsWiiU && wiiUSlot >= 0)
		{
			WiiUControllerInput.PadState pad = WiiUControllerInput.GetPad(wiiUSlot);
			flag5 = pad.Triggered(WiiUControllerInput.PadButton.A);
			flag6 = pad.Triggered(WiiUControllerInput.PadButton.B);
			directSubmit |= pad.Triggered(WiiUControllerInput.PadButton.Minus);
			int num = 0;
			int num2 = 0;
			if (pad.Triggered(WiiUControllerInput.PadButton.Left))
			{
				num = -1;
			}
			else if (pad.Triggered(WiiUControllerInput.PadButton.Right))
			{
				num = 1;
			}
			if (pad.Triggered(WiiUControllerInput.PadButton.Up))
			{
				num2 = -1;
			}
			else if (pad.Triggered(WiiUControllerInput.PadButton.Down))
			{
				num2 = 1;
			}
			if (num == 0 && num2 == 0 && Time.unscaledTime >= wiiUNextMoveTime)
			{
				if (pad.leftStick.x < -0.5f)
				{
					num = -1;
				}
				else if (pad.leftStick.x > 0.5f)
				{
					num = 1;
				}
				else if (pad.leftStick.y > 0.5f)
				{
					num2 = -1;
				}
				else if (pad.leftStick.y < -0.5f)
				{
					num2 = 1;
				}
				if (num != 0 || num2 != 0)
				{
					wiiUNextMoveTime = Time.unscaledTime + 0.22f;
				}
			}
			else if (num != 0 || num2 != 0)
			{
				wiiUNextMoveTime = Time.unscaledTime + 0.3f;
			}
			flag = num < 0;
			flag2 = num > 0;
			flag3 = num2 < 0;
			flag4 = num2 > 0;
		}
		else if (controllerBinding != null)
		{
			flag |= IsActionDown(controllerBinding, 14);
			flag2 |= IsActionDown(controllerBinding, 15);
			flag3 |= IsActionDown(controllerBinding, 16);
			flag4 |= IsActionDown(controllerBinding, 17);
			if (!flag && !flag2 && !flag3 && !flag4 && Time.unscaledTime >= wiiUNextMoveTime)
			{
				if (IsActionHeld(controllerBinding, 0))
				{
					flag = true;
				}
				if (IsActionHeld(controllerBinding, 1))
				{
					flag2 = true;
				}
				if (IsActionHeld(controllerBinding, 13))
				{
					flag3 = true;
				}
				if (IsActionHeld(controllerBinding, 3))
				{
					flag4 = true;
				}
				if (flag || flag2 || flag3 || flag4)
				{
					wiiUNextMoveTime = Time.unscaledTime + 0.22f;
				}
			}
			flag5 = IsActionDown(controllerBinding, 2);
			flag6 = IsActionDown(controllerBinding, 12);
		}
		if (flag6)
		{
			Cancel();
			return;
		}
		if (directSubmit)
		{
			Submit();
			return;
		}
		if (flag)
		{
			MoveSelection(-1, 0);
		}
		if (flag2)
		{
			MoveSelection(1, 0);
		}
		if (flag3)
		{
			MoveSelection(0, -1);
		}
		if (flag4)
		{
			MoveSelection(0, 1);
		}
		if (flag5)
		{
			ActivateSelection();
		}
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

	private static bool IsAllowedCharacter(char c)
	{
		return (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == ' ' || c == '-' || c == '_' || c == '.';
	}

	private void AppendCharacter(char c)
	{
		errorMessage = string.Empty;
		if (c == ' ')
		{
			if (currentText.Length == 0 || currentText[currentText.Length - 1] == ' ')
			{
				return;
			}
		}
		if (currentText.Length < MaxNameLength)
		{
			currentText += c;
		}
	}

	private void DeleteLastCharacter()
	{
		errorMessage = string.Empty;
		if (currentText.Length > 0)
		{
			currentText = currentText.Substring(0, currentText.Length - 1);
		}
	}

	private void MoveSelection(int dx, int dy)
	{
		int length = Characters.Length;
		int num = length + BottomLabels.Length;
		if (dy < 0)
		{
			if (selectedIndex >= length)
			{
				int num2 = Mathf.Clamp(selectedIndex - length, 0, BottomStartColumns.Length - 1);
				int num3 = BottomStartColumns[num2] + BottomColumnSpans[num2] / 2;
				selectedIndex = 2 * GridColumns + Mathf.Clamp(num3, 0, GridColumns - 1);
			}
			else if (selectedIndex >= GridColumns)
			{
				selectedIndex -= GridColumns;
			}
		}
		else if (dy > 0)
		{
			if (selectedIndex < length)
			{
				int num4 = selectedIndex / GridColumns;
				int num5 = selectedIndex % GridColumns;
				if (num4 < 2)
				{
					selectedIndex += GridColumns;
				}
				else
				{
					int num6 = 0;
					for (int i = 0; i < BottomStartColumns.Length; i++)
					{
						if (num5 >= BottomStartColumns[i] && num5 < BottomStartColumns[i] + BottomColumnSpans[i])
						{
							num6 = i;
							break;
						}
					}
					selectedIndex = length + num6;
				}
			}
		}
		else if (dx < 0)
		{
			if (selectedIndex >= length)
			{
				if (selectedIndex > length)
				{
					selectedIndex--;
				}
			}
			else
			{
				int num7 = selectedIndex / GridColumns * GridColumns;
				if (selectedIndex > num7)
				{
					selectedIndex--;
				}
			}
		}
		else if (dx > 0)
		{
			if (selectedIndex >= length)
			{
				if (selectedIndex < num - 1)
				{
					selectedIndex++;
				}
			}
			else
			{
				int num8 = selectedIndex / GridColumns * GridColumns + GridColumns - 1;
				if (selectedIndex < num8)
				{
					selectedIndex++;
				}
			}
		}
	}

	private void ActivateSelection()
	{
		if (selectedIndex >= 0 && selectedIndex < Characters.Length)
		{
			AppendCharacter(Characters[selectedIndex]);
			return;
		}
		int num = selectedIndex - Characters.Length;
		if (num == 0)
		{
			AppendCharacter(' ');
		}
		else if (num == 1)
		{
			DeleteLastCharacter();
		}
		else if (num == 2)
		{
			Cancel();
		}
		else if (num == 3)
		{
			Submit();
		}
	}

	private void Submit()
	{
		string text = NormalizeName(currentText);
		if (text.Length == 0)
		{
			errorMessage = "Enter a name first.";
			return;
		}
		if (validationCallback != null)
		{
			string text2 = validationCallback(text);
			if (!string.IsNullOrEmpty(text2))
			{
				errorMessage = text2;
				return;
			}
		}
		Action<string> action = submittedCallback;
		isOpen = false;
		closedFrame = Time.frameCount;
		submittedCallback = null;
		cancelledCallback = null;
		validationCallback = null;
		RestoreUICameraMouse();
		if (action != null)
		{
			action(text);
		}
	}

	private void Cancel()
	{
		Action action = cancelledCallback;
		isOpen = false;
		closedFrame = Time.frameCount;
		submittedCallback = null;
		cancelledCallback = null;
		validationCallback = null;
		RestoreUICameraMouse();
		if (action != null)
		{
			action();
		}
	}

	private static string SanitizeText(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return string.Empty;
		}
		string text = string.Empty;
		for (int i = 0; i < input.Length && text.Length < MaxNameLength; i++)
		{
			char c = char.ToUpperInvariant(input[i]);
			if (IsAllowedCharacter(c))
			{
				text += c;
			}
		}
		return text;
	}

	private static string NormalizeName(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return string.Empty;
		}
		string text = string.Empty;
		bool flag = false;
		for (int i = 0; i < input.Length; i++)
		{
			char c = input[i];
			if (c == ' ')
			{
				if (text.Length == 0 || flag)
				{
					continue;
				}
				flag = true;
				text += ' ';
			}
			else
			{
				flag = false;
				text += c;
			}
		}
		return text.Trim();
	}

	private static float GetScale()
	{
		return Mathf.Clamp(Screen.height / 1080f, 0.5f, 4f);
	}

	private const float GlyphCenterFromTop = 29.5f;

	private static readonly Color TextBlack = new Color(0f, 0f, 0f, 1f);

	private static readonly Color TextRed = new Color(0.83823526f, 0f, 0f, 1f);

	private bool HasBitmapFont()
	{
		return bitmapFont != null && bitmapFont.isValid && fontTexture != null;
	}

	private void OnGUI()
	{
		if (!isOpen)
		{
			return;
		}
		GUI.depth = -100;
		float scale = GetScale();
		EnsureAssets(scale);
		GUI.color = new Color(0f, 0f, 0f, 0.55f);
		GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), solidTexture);
		GUI.color = Color.white;
		float paperH = Mathf.Min(Screen.height * 0.94f, Screen.width * 0.92f * 0.75f);
		float paperW = paperH * 4f / 3f;
		float paperX = (Screen.width - paperW) * 0.5f;
		float paperY = (Screen.height - paperH) * 0.5f;
		if (paperTexture != null)
		{
			GUI.DrawTexture(new Rect(paperX, paperY, paperW, paperH), paperTexture);
		}
		float centerX = paperX + paperW * 0.5f;
		float titleScale = 1.15f * scale;
		DrawTextCentered(title, centerX, paperY + paperH * 0.1f, titleScale, TextBlack);
		float nameScale = 1.25f * scale;
		float nameTop = paperY + paperH * 0.195f;
		float nameWidth = GetTextWidth(currentText, nameScale);
		float nameX = centerX - nameWidth * 0.5f;
		DrawText(currentText, nameX, nameTop, nameScale, TextBlack);
		if ((Mathf.FloorToInt(blinkTime * 2f) & 1) == 0)
		{
			GUI.color = TextRed;
			GUI.DrawTexture(new Rect(nameX + nameWidth + 3f * scale, nameTop + 12f * scale, 4f * scale, 40f * scale), solidTexture);
			GUI.color = Color.white;
		}
		if (!string.IsNullOrEmpty(errorMessage))
		{
			DrawTextCentered(errorMessage, centerX, nameTop + 51f * nameScale + 12f * scale, 0.55f * scale, TextRed);
		}
		float gridTop = paperY + paperH * 0.3f;
		float hintCenterY = paperY + paperH * 0.85f;
		float gridBottom = hintCenterY - 30f * scale;
		float gap = 7f * scale;
		float innerW = paperW * 0.87f;
		float gridLeft = paperX + (paperW - innerW) * 0.5f;
		float cellW = (innerW - gap * 12f) / 13f;
		float cellH = (gridBottom - gridTop - gap * 3f) / 4f;
		float keyScale = 1.15f * scale;
		float bottomScale = 1f * scale;
		int length = Characters.Length;
		for (int i = 0; i < length; i++)
		{
			int row = i / GridColumns;
			int col = i % GridColumns;
			float cx = gridLeft + (cellW + gap) * col + cellW * 0.5f;
			float cy = gridTop + (cellH + gap) * row + cellH * 0.5f;
			DrawTextCentered(Characters[i].ToString(), cx, cy - GlyphCenterFromTop * keyScale, keyScale, (selectedIndex == i) ? TextRed : TextBlack);
			if (!isOpen)
			{
				return;
			}
		}
		for (int j = 0; j < BottomLabels.Length; j++)
		{
			int index = length + j;
			float cx = gridLeft + (cellW + gap) * BottomStartColumns[j] + (BottomColumnSpans[j] * cellW + (BottomColumnSpans[j] - 1) * gap) * 0.5f;
			float cy = gridTop + (cellH + gap) * 3 + cellH * 0.5f;
			DrawTextCentered(BottomLabels[j], cx, cy - GlyphCenterFromTop * bottomScale, bottomScale, (selectedIndex == index) ? TextRed : TextBlack);
			if (!isOpen)
			{
				return;
			}
		}
		float hintScale = 0.5f * scale;
		float iconSize = 46f * scale;
		float itemGap = 14f * scale;
		string selectIcon = "AButtonWiiU";
		string backIcon = "BButtonWiiU";
		float moveW = GetTextWidth("MOVE", hintScale);
		float selectW = GetTextWidth("SELECT", hintScale);
		float backW = GetTextWidth("BACK", hintScale);
		float groupGap = itemGap * 2.5f;
		float totalW = iconSize + itemGap + backW + groupGap + moveW + groupGap + selectW + itemGap + iconSize;
		float hx = centerX - totalW * 0.5f;
		float hintTop = hintCenterY - GlyphCenterFromTop * hintScale;
		DrawIcon(backIcon, hx + iconSize * 0.5f, hintCenterY, iconSize);
		hx += iconSize + itemGap;
		DrawText("BACK", hx, hintTop, hintScale, TextBlack);
		hx += backW + groupGap;
		DrawText("MOVE", hx, hintTop, hintScale, TextBlack);
		hx += moveW + groupGap;
		DrawText("SELECT", hx, hintTop, hintScale, TextBlack);
		hx += selectW + itemGap;
		DrawIcon(selectIcon, hx + iconSize * 0.5f, hintCenterY, iconSize);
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
		float width = 0f;
		int prev = 0;
		for (int i = 0; i < text.Length; i++)
		{
			int ch = text[i];
			BMGlyph glyph = bitmapFont.GetGlyph(ch);
			if (glyph == null)
			{
				prev = 0;
				continue;
			}
			width += (float)(glyph.advance + glyph.GetKerning(prev)) * fontScale;
			prev = ch;
		}
		return width;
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
		Rect uvRect = gameFont.uvRect;
		if (uvRect.width <= 0f || uvRect.height <= 0f)
		{
			uvRect = new Rect(0f, 0f, 1f, 1f);
		}
		float scaleU = uvRect.width / (float)bitmapFont.texWidth;
		float scaleV = uvRect.height / (float)bitmapFont.texHeight;
		GUI.color = color;
		float penX = x;
		int prev = 0;
		for (int i = 0; i < text.Length; i++)
		{
			int ch = text[i];
			BMGlyph glyph = bitmapFont.GetGlyph(ch);
			if (glyph == null)
			{
				prev = 0;
				continue;
			}
			int kern = glyph.GetKerning(prev);
			if (glyph.width > 0 && glyph.height > 0)
			{
				float uMin = uvRect.xMin + scaleU * (float)glyph.x;
				float uWidth = scaleU * (float)glyph.width;
				float vHigh = uvRect.yMax - scaleV * (float)glyph.y;
				float vLow = uvRect.yMax - scaleV * (float)(glyph.y + glyph.height);
				Rect uv = new Rect(uMin, vLow, uWidth, vHigh - vLow);
				Rect rect = new Rect(penX + (float)(glyph.offsetX + kern) * fontScale, topY + (float)glyph.offsetY * fontScale, (float)glyph.width * fontScale, (float)glyph.height * fontScale);
				GUI.DrawTextureWithTexCoords(rect, fontTexture, uv);
			}
			penX += (float)(glyph.advance + kern) * fontScale;
			prev = ch;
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
		float texW = texture.width;
		float texH = texture.height;
		Rect uv = new Rect((float)sprite.x / texW, 1f - (float)(sprite.y + sprite.height) / texH, (float)sprite.width / texW, (float)sprite.height / texH);
		GUI.color = Color.white;
		GUI.DrawTextureWithTexCoords(new Rect(centerX - size * 0.5f, centerY - size * 0.5f, size, size), texture, uv);
	}

	private void EnsureAssets(float scale)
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
			Destroy(solidTexture);
		}
	}
}
