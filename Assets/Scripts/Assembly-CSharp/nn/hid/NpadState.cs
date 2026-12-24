namespace nn.hid
{
	public struct NpadState
	{
		public long samplingNumber;

		public NpadButton buttons;

		public AnalogStickState analogStickL;

		public AnalogStickState analogStickR;

		public NpadAttribute attributes;

		public NpadButton preButtons;

		public bool GetButton(NpadButton button)
		{
			return (buttons & button) != 0;
		}

		public bool GetButtonDown(NpadButton button)
		{
			return (preButtons & button) == 0 && (buttons & button) != 0;
		}

		public bool GetButtonUp(NpadButton button)
		{
			return (preButtons & button) != 0 && (buttons & button) == 0;
		}

		public override string ToString()
		{
			return string.Format("L{0} R{1} [{2}] {3} {4}", analogStickL, analogStickR, buttons, attributes, samplingNumber);
		}
	}
}
