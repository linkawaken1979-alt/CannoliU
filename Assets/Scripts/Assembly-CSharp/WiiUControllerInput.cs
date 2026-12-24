using System;
using UnityEngine;
#if UNITY_WIIU
using WiiU = UnityEngine.WiiU;
#endif

public static class WiiUControllerInput
{
	public const int GamePadSlot = 0;
	public const int RemoteSlotBase = 1;
	public const int SlotCount = 4;
	public const int NativeLayoutBase = 100;

	[Flags]
	public enum PadButton
	{
		None = 0,
		A = 1,
		B = 2,
		X = 4,
		Y = 8,
		Up = 16,
		Down = 32,
		Left = 64,
		Right = 128,
		L = 256,
		R = 512,
		ZL = 1024,
		ZR = 2048,
		Plus = 4096,
		Minus = 8192,
		StickL = 16384,
		StickR = 32768,
		Home = 65536
	}

	public enum PadKind
	{
		None,
		GamePad,
		ProController,
		Classic,
		Nunchuk,
		WiiRemote
	}

	public struct PadState
	{
		public bool connected;
		public PadKind kind;
		public PadButton hold;
		public PadButton triggered;
		public PadButton released;
		public Vector2 leftStick;
		public Vector2 rightStick;

		public bool Held(PadButton button)
		{
			return connected && (hold & button) != 0;
		}

		public bool Triggered(PadButton button)
		{
			return connected && (triggered & button) != 0;
		}

		public bool ReleasedNow(PadButton button)
		{
			return connected && (released & button) != 0;
		}

		public bool AnyHeld
		{
			get
			{
				return connected && hold != PadButton.None;
			}
		}

		public bool AnyTriggered
		{
			get
			{
				return connected && triggered != PadButton.None;
			}
		}
	}

	private static readonly PadState[] pads = new PadState[SlotCount];
	private static readonly PadState[] nextStates = new PadState[SlotCount];
	private static readonly PadState[] rawRemotes = new PadState[4];
	private static readonly int[] remoteSlotForChannel = new int[4] { -1, -1, -1, -1 };
	private static readonly int[] channelForSlot = new int[SlotCount] { -1, -1, -1, -1 };
#if UNITY_WIIU
	private const int GamePadRumbleBits = 12;
	private const int RemoteRumbleBits = 20;
	private const float GamePadRumbleRefresh = 0.08f;
	private const float RemoteRumbleRefresh = 0.16f;
	private static readonly byte[] gamePadRumblePattern = new byte[15];
	private static readonly byte[] remoteRumblePattern = new byte[4];
	private static readonly bool[] remoteRumbleActive = new bool[4];
	private static readonly int[] remoteRumbleOnBits = new int[4] { -1, -1, -1, -1 };
	private static readonly float[] remoteRumbleNextRefresh = new float[4];
	private static int gamePadRumbleOnBits = -1;
	private static float gamePadRumbleNextRefresh;
#endif
	private static int lastFrame = -1;
	private static bool prevSubmit;
	private static bool prevCancel;
	private static bool prevAny;
	private static bool anyPressed;
	private static bool submitPressed;
	private static bool submitReleased;
	private static bool cancelPressed;
	private static bool anyTriggeredNow;
	private static int vertical;
	private static int horizontal;
	private static int lastActiveSlot = -1;

	public static bool IsWiiU
	{
		get
		{
#if UNITY_WIIU && !UNITY_EDITOR
			return Application.platform == RuntimePlatform.WiiU;
#else
			return false;
#endif
		}
	}

	public static bool AnyPressed
	{
		get
		{
			Tick();
			return anyPressed;
		}
	}

	public static bool SubmitPressed
	{
		get
		{
			Tick();
			return submitPressed;
		}
	}

	public static bool SubmitReleased
	{
		get
		{
			Tick();
			return submitReleased;
		}
	}

	public static bool CancelPressed
	{
		get
		{
			Tick();
			return cancelPressed;
		}
	}

	public static int Vertical
	{
		get
		{
			Tick();
			return vertical;
		}
	}

	public static int Horizontal
	{
		get
		{
			Tick();
			return horizontal;
		}
	}

	public static bool AnyGameplayTriggered
	{
		get
		{
			Tick();
			return anyTriggeredNow;
		}
	}

	public static int LastActiveSlot
	{
		get
		{
			Tick();
			return lastActiveSlot;
		}
	}

	public static PadState GetPad(int slot)
	{
		Tick();
		if (slot < 0 || slot >= SlotCount)
		{
			return default(PadState);
		}
		return pads[slot];
	}

	public static bool IsSlotConnected(int slot)
	{
		Tick();
		if (slot < 0 || slot >= SlotCount)
		{
			return false;
		}
		return pads[slot].connected;
	}

	public static void SetRumble(int slot, bool enabled)
	{
		SetRumble(slot, enabled ? 1f : 0f);
	}

	public static void SetRumble(int slot, float intensity)
	{
		if (!IsWiiU || slot < 0 || slot >= SlotCount)
		{
			return;
		}
#if UNITY_WIIU
		try
		{
			if (slot == GamePadSlot)
			{
				SetGamePadRumble(intensity);
			}
			else
			{
				SetRemoteRumble(channelForSlot[slot], intensity);
			}
		}
		catch (Exception)
		{
		}
#endif
	}

	public static void StopRumble(int slot)
	{
		if (!IsWiiU || slot < 0 || slot >= SlotCount)
		{
			return;
		}
#if UNITY_WIIU
		try
		{
			if (slot == GamePadSlot)
			{
				StopGamePadRumble();
			}
			else
			{
				SetRemoteRumble(channelForSlot[slot], 0f);
			}
		}
		catch (Exception)
		{
		}
#endif
	}

#if UNITY_WIIU
	private static void FillRumblePattern(byte[] pattern, int bits, int onBits, bool msbFirst)
	{
		for (int i = 0; i < pattern.Length; i++)
		{
			pattern[i] = 0;
		}
		if (onBits <= 0 || bits <= 0)
		{
			return;
		}
		for (int i = 0; i < bits; i++)
		{
			// Spread the on bits evenly, so a lower intensity gives a lighter buzz.
			bool on = ((i + 1) * onBits) / bits > (i * onBits) / bits;
			if (on)
			{
				if (msbFirst)
				{
					pattern[i / 8] |= (byte)(128 >> (i % 8));
				}
				else
				{
					pattern[i / 8] |= (byte)(1 << (i % 8));
				}
			}
		}
	}

	private static void SetGamePadRumble(float intensity)
	{
		int onBits = Mathf.Clamp(Mathf.RoundToInt(Mathf.Clamp01(intensity) * GamePadRumbleBits), 0, GamePadRumbleBits);
		if (onBits <= 0)
		{
			StopGamePadRumble();
			return;
		}
		float now = Time.unscaledTime;
		bool changed = onBits != gamePadRumbleOnBits;
		if (!changed && now < gamePadRumbleNextRefresh)
		{
			return;
		}
		WiiU.GamePad gamePad = WiiU.GamePad.access;
		if (changed)
		{
			FillRumblePattern(gamePadRumblePattern, GamePadRumbleBits, onBits, false);
			gamePad.StopMotor();
			gamePadRumbleOnBits = onBits;
		}
		gamePad.ControlMotor(gamePadRumblePattern, GamePadRumbleBits);
		gamePadRumbleNextRefresh = now + GamePadRumbleRefresh;
	}

	private static void StopGamePadRumble()
	{
		if (gamePadRumbleOnBits == -1)
		{
			return;
		}
		gamePadRumbleOnBits = -1;
		gamePadRumbleNextRefresh = 0f;
		WiiU.GamePad.access.StopMotor();
	}

	private static void SetRemoteRumble(int channel, float intensity)
	{
		if (channel < 0 || channel >= 4)
		{
			return;
		}
		int onBits = Mathf.Clamp(Mathf.RoundToInt(Mathf.Clamp01(intensity) * RemoteRumbleBits), 0, RemoteRumbleBits);
		if (onBits <= 0)
		{
			if (!remoteRumbleActive[channel])
			{
				return;
			}
			remoteRumbleActive[channel] = false;
			remoteRumbleOnBits[channel] = -1;
			remoteRumbleNextRefresh[channel] = 0f;
			WiiU.Remote remote = WiiU.Remote.Access(channel);
			remote.StopRumblePattern();
			remote.motorRumble = false;
			return;
		}
		float now = Time.unscaledTime;
		bool changed = onBits != remoteRumbleOnBits[channel];
		if (!changed && remoteRumbleActive[channel] && now < remoteRumbleNextRefresh[channel])
		{
			return;
		}
		WiiU.Remote remote2 = WiiU.Remote.Access(channel);
		if (changed)
		{
			FillRumblePattern(remoteRumblePattern, RemoteRumbleBits, onBits, true);
			if (remoteRumbleActive[channel])
			{
				remote2.StopRumblePattern();
			}
			remoteRumbleOnBits[channel] = onBits;
			remoteRumbleActive[channel] = true;
		}
		remote2.PlayRumblePattern(remoteRumblePattern, RemoteRumbleBits);
		remoteRumbleNextRefresh[channel] = now + RemoteRumbleRefresh;
	}
#endif

	public static int LayoutForSlot(int slot)
	{
		return NativeLayoutBase + slot;
	}

	public static bool IsNativeLayout(int layout)
	{
		return layout >= NativeLayoutBase && layout < NativeLayoutBase + SlotCount;
	}

	public static int SlotForLayout(int layout)
	{
		if (!IsNativeLayout(layout))
		{
			return -1;
		}
		return layout - NativeLayoutBase;
	}

	public static string PadDisplayName(int slot)
	{
		PadState pad = GetPad(slot);
		switch (pad.kind)
		{
		case PadKind.GamePad:
			return "Wii U GamePad";
		case PadKind.ProController:
			return "Wii U Pro Controller";
		case PadKind.Classic:
			return "Wii U Classic Controller";
		case PadKind.Nunchuk:
			return "Wii Remote + Nunchuk";
		case PadKind.WiiRemote:
			return "Wii Remote";
		default:
			return "Wii U Controller";
		}
	}


	public static void Tick()
	{
		if (lastFrame == Time.frameCount)
		{
			return;
		}
		lastFrame = Time.frameCount;
		PollAll();
		bool submitHeld = false;
		bool cancelHeld = false;
		bool anyHeld = false;
		bool triggered = false;
		bool up = false;
		bool down = false;
		bool left = false;
		bool right = false;
		for (int i = 0; i < SlotCount; i++)
		{
			PadState pad = pads[i];
			if (!pad.connected)
			{
				continue;
			}
			submitHeld |= pad.Held(PadButton.A);
			cancelHeld |= pad.Held(PadButton.B);
			anyHeld |= pad.AnyHeld;
			triggered |= pad.AnyTriggered;
			up |= pad.Held(PadButton.Up);
			down |= pad.Held(PadButton.Down);
			left |= pad.Held(PadButton.Left);
			right |= pad.Held(PadButton.Right);
			if (pad.kind != PadKind.WiiRemote)
			{
				up |= pad.leftStick.y > 0.5f;
				down |= pad.leftStick.y < -0.5f;
				left |= pad.leftStick.x < -0.5f;
				right |= pad.leftStick.x > 0.5f;
			}
		}
		submitPressed = submitHeld && !prevSubmit;
		submitReleased = !submitHeld && prevSubmit;
		cancelPressed = cancelHeld && !prevCancel;
		anyPressed = anyHeld && !prevAny;
		anyTriggeredNow = triggered;
		vertical = ((up && !down) ? 1 : ((down && !up) ? (-1) : 0));
		horizontal = ((right && !left) ? 1 : ((left && !right) ? (-1) : 0));
		prevSubmit = submitHeld;
		prevCancel = cancelHeld;
		prevAny = anyHeld;
	}

	private static void PollAll()
	{
		for (int i = 0; i < SlotCount; i++)
		{
			nextStates[i] = default(PadState);
		}
#if UNITY_WIIU
		try
		{
			PollGamePad(ref nextStates[GamePadSlot]);
		}
		catch (Exception)
		{
			nextStates[GamePadSlot] = default(PadState);
		}
		for (int ch = 0; ch < 4; ch++)
		{
			try
			{
				PollRemote(ch, ref rawRemotes[ch]);
			}
			catch (Exception)
			{
				rawRemotes[ch] = default(PadState);
			}
		}
#endif
		for (int ch = 0; ch < 4; ch++)
		{
			if (!rawRemotes[ch].connected && remoteSlotForChannel[ch] != -1)
			{
#if UNITY_WIIU
				SetRemoteRumble(ch, 0f);
#endif
				int oldSlot = remoteSlotForChannel[ch];
				remoteSlotForChannel[ch] = -1;
				channelForSlot[oldSlot] = -1;
			}
		}
		for (int ch = 0; ch < 4; ch++)
		{
			if (!rawRemotes[ch].connected || remoteSlotForChannel[ch] != -1)
			{
				continue;
			}
			for (int slot = RemoteSlotBase; slot < SlotCount; slot++)
			{
				if (channelForSlot[slot] == -1)
				{
					channelForSlot[slot] = ch;
					remoteSlotForChannel[ch] = slot;
					break;
				}
			}
		}
		for (int slot = RemoteSlotBase; slot < SlotCount; slot++)
		{
			int ch = channelForSlot[slot];
			if (ch >= 0)
			{
				nextStates[slot] = rawRemotes[ch];
			}
		}
		for (int i = 0; i < SlotCount; i++)
		{
			PadState next = nextStates[i];
			PadState prev = pads[i];
			if (!next.connected)
			{
				next.hold = PadButton.None;
				next.leftStick = Vector2.zero;
				next.rightStick = Vector2.zero;
			}
			next.triggered = next.connected ? (next.hold & ~prev.hold) : PadButton.None;
			next.released = next.connected ? (prev.hold & ~next.hold) : PadButton.None;
			pads[i] = next;
			bool stickActive = next.connected && prev.connected && ((next.leftStick.sqrMagnitude > 0.25f && prev.leftStick.sqrMagnitude < 0.1f) || (next.rightStick.sqrMagnitude > 0.25f && prev.rightStick.sqrMagnitude < 0.1f));
			if (next.connected && (next.AnyTriggered || stickActive))
			{
				lastActiveSlot = i;
			}
		}
	}

#if UNITY_WIIU
	private static void PollGamePad(ref PadState pad)
	{
		WiiU.GamePadState state = WiiU.GamePad.access.state;
		if (state.gamePadErr != WiiU.GamePadError.None)
		{
			return;
		}
		pad.connected = true;
		pad.kind = PadKind.GamePad;
		PadButton buttons = PadButton.None;
		if (state.IsPressed(WiiU.GamePadButton.A)) buttons |= PadButton.A;
		if (state.IsPressed(WiiU.GamePadButton.B)) buttons |= PadButton.B;
		if (state.IsPressed(WiiU.GamePadButton.X)) buttons |= PadButton.X;
		if (state.IsPressed(WiiU.GamePadButton.Y)) buttons |= PadButton.Y;
		if (state.IsPressed(WiiU.GamePadButton.Up)) buttons |= PadButton.Up;
		if (state.IsPressed(WiiU.GamePadButton.Down)) buttons |= PadButton.Down;
		if (state.IsPressed(WiiU.GamePadButton.Left)) buttons |= PadButton.Left;
		if (state.IsPressed(WiiU.GamePadButton.Right)) buttons |= PadButton.Right;
		if (state.IsPressed(WiiU.GamePadButton.L)) buttons |= PadButton.L;
		if (state.IsPressed(WiiU.GamePadButton.R)) buttons |= PadButton.R;
		if (state.IsPressed(WiiU.GamePadButton.ZL)) buttons |= PadButton.ZL;
		if (state.IsPressed(WiiU.GamePadButton.ZR)) buttons |= PadButton.ZR;
		if (state.IsPressed(WiiU.GamePadButton.Plus)) buttons |= PadButton.Plus;
		if (state.IsPressed(WiiU.GamePadButton.Minus)) buttons |= PadButton.Minus;
		if (state.IsPressed(WiiU.GamePadButton.StickL)) buttons |= PadButton.StickL;
		if (state.IsPressed(WiiU.GamePadButton.StickR)) buttons |= PadButton.StickR;
		pad.hold = buttons;
		pad.leftStick = new Vector2(state.lStick.x, state.lStick.y);
		pad.rightStick = new Vector2(state.rStick.x, state.rStick.y);
	}

	private static void PollRemote(int remoteIndex, ref PadState pad)
	{
		pad = default(PadState);
		WiiU.RemoteState state = WiiU.Remote.Access(remoteIndex).state;
		if (state.err != WiiU.RemoteError.None)
		{
			return;
		}
		switch (state.devType)
		{
		case WiiU.RemoteDevType.ProController:
		{
			WiiU.ProControllerState pro = state.pro;
			PadButton buttons = PadButton.None;
			if (pro.IsPressed(WiiU.ProControllerButton.A)) buttons |= PadButton.A;
			if (pro.IsPressed(WiiU.ProControllerButton.B)) buttons |= PadButton.B;
			if (pro.IsPressed(WiiU.ProControllerButton.X)) buttons |= PadButton.X;
			if (pro.IsPressed(WiiU.ProControllerButton.Y)) buttons |= PadButton.Y;
			if (pro.IsPressed(WiiU.ProControllerButton.Up)) buttons |= PadButton.Up;
			if (pro.IsPressed(WiiU.ProControllerButton.Down)) buttons |= PadButton.Down;
			if (pro.IsPressed(WiiU.ProControllerButton.Left)) buttons |= PadButton.Left;
			if (pro.IsPressed(WiiU.ProControllerButton.Right)) buttons |= PadButton.Right;
			if (pro.IsPressed(WiiU.ProControllerButton.L)) buttons |= PadButton.L;
			if (pro.IsPressed(WiiU.ProControllerButton.R)) buttons |= PadButton.R;
			if (pro.IsPressed(WiiU.ProControllerButton.ZL)) buttons |= PadButton.ZL;
			if (pro.IsPressed(WiiU.ProControllerButton.ZR)) buttons |= PadButton.ZR;
			if (pro.IsPressed(WiiU.ProControllerButton.Plus)) buttons |= PadButton.Plus;
			if (pro.IsPressed(WiiU.ProControllerButton.Minus)) buttons |= PadButton.Minus;
			if (pro.IsPressed(WiiU.ProControllerButton.Home)) buttons |= PadButton.Home;
			if (pro.IsPressed(WiiU.ProControllerButton.StickL)) buttons |= PadButton.StickL;
			if (pro.IsPressed(WiiU.ProControllerButton.StickR)) buttons |= PadButton.StickR;
			pad.connected = true;
			pad.kind = PadKind.ProController;
			pad.hold = buttons;
			pad.leftStick = new Vector2(pro.leftStick.x, pro.leftStick.y);
			pad.rightStick = new Vector2(pro.rightStick.x, pro.rightStick.y);
			break;
		}
		case WiiU.RemoteDevType.Classic:
		case WiiU.RemoteDevType.MotionPlusClassic:
		{
			WiiU.ClassicState classic = state.classic;
			PadButton buttons = PadButton.None;
			if (classic.IsPressed(WiiU.ClassicButton.A)) buttons |= PadButton.A;
			if (classic.IsPressed(WiiU.ClassicButton.B)) buttons |= PadButton.B;
			if (classic.IsPressed(WiiU.ClassicButton.X)) buttons |= PadButton.X;
			if (classic.IsPressed(WiiU.ClassicButton.Y)) buttons |= PadButton.Y;
			if (classic.IsPressed(WiiU.ClassicButton.Up)) buttons |= PadButton.Up;
			if (classic.IsPressed(WiiU.ClassicButton.Down)) buttons |= PadButton.Down;
			if (classic.IsPressed(WiiU.ClassicButton.Left)) buttons |= PadButton.Left;
			if (classic.IsPressed(WiiU.ClassicButton.Right)) buttons |= PadButton.Right;
			if (classic.IsPressed(WiiU.ClassicButton.L)) buttons |= PadButton.L;
			if (classic.IsPressed(WiiU.ClassicButton.R)) buttons |= PadButton.R;
			if (classic.IsPressed(WiiU.ClassicButton.ZL) || classic.leftTrigger > 0.5f) buttons |= PadButton.ZL;
			if (classic.IsPressed(WiiU.ClassicButton.ZR) || classic.rightTrigger > 0.5f) buttons |= PadButton.ZR;
			if (classic.IsPressed(WiiU.ClassicButton.Plus)) buttons |= PadButton.Plus;
			if (classic.IsPressed(WiiU.ClassicButton.Minus)) buttons |= PadButton.Minus;
			pad.connected = true;
			pad.kind = PadKind.Classic;
			pad.hold = buttons;
			pad.leftStick = new Vector2(classic.leftStick.x, classic.leftStick.y);
			pad.rightStick = new Vector2(classic.rightStick.x, classic.rightStick.y);
			break;
		}
		case WiiU.RemoteDevType.Nunchuk:
		case WiiU.RemoteDevType.MotionPlusNunchuk:
		{
			PadButton buttons = PadButton.None;
			if (state.IsPressed(WiiU.RemoteButton.A)) buttons |= PadButton.A;
			if (state.IsPressed(WiiU.RemoteButton.B)) buttons |= PadButton.B;
			if (state.IsPressed(WiiU.RemoteButton.One)) buttons |= PadButton.ZR;
			if (state.IsPressed(WiiU.RemoteButton.Two)) buttons |= PadButton.ZL;
			if (state.IsPressed(WiiU.RemoteButton.Minus)) buttons |= PadButton.Minus;
			if (state.IsPressed(WiiU.RemoteButton.Plus)) buttons |= PadButton.Plus;
			if (state.IsPressed(WiiU.RemoteButton.Up)) buttons |= PadButton.Up;
			if (state.IsPressed(WiiU.RemoteButton.Down)) buttons |= PadButton.Down;
			if (state.IsPressed(WiiU.RemoteButton.Left)) buttons |= PadButton.Left;
			if (state.IsPressed(WiiU.RemoteButton.Right)) buttons |= PadButton.Right;
			if (state.IsPressed(WiiU.RemoteButton.NunchukZ)) buttons |= PadButton.Y;
			if (state.IsPressed(WiiU.RemoteButton.NunchukC)) buttons |= PadButton.X;
			pad.connected = true;
			pad.kind = PadKind.Nunchuk;
			pad.hold = buttons;
			pad.leftStick = new Vector2(state.nunchuk.stick.x, state.nunchuk.stick.y);
			break;
		}
		case WiiU.RemoteDevType.Core:
		case WiiU.RemoteDevType.MotionPlus:
		{
			PadButton buttons = PadButton.None;
			if (state.IsPressed(WiiU.RemoteButton.A)) buttons |= PadButton.A;
			if (state.IsPressed(WiiU.RemoteButton.B)) buttons |= PadButton.B;
			if (state.IsPressed(WiiU.RemoteButton.One)) buttons |= PadButton.Y;
			if (state.IsPressed(WiiU.RemoteButton.Two)) buttons |= PadButton.X;
			if (state.IsPressed(WiiU.RemoteButton.Minus)) buttons |= PadButton.Minus;
			if (state.IsPressed(WiiU.RemoteButton.Plus)) buttons |= PadButton.Plus;
			if (state.IsPressed(WiiU.RemoteButton.Up)) buttons |= PadButton.Up;
			if (state.IsPressed(WiiU.RemoteButton.Down)) buttons |= PadButton.Down;
			if (state.IsPressed(WiiU.RemoteButton.Left)) buttons |= PadButton.Left;
			if (state.IsPressed(WiiU.RemoteButton.Right)) buttons |= PadButton.Right;
			pad.connected = true;
			pad.kind = PadKind.WiiRemote;
			pad.hold = buttons;
			break;
		}
		}
	}
#endif
}
