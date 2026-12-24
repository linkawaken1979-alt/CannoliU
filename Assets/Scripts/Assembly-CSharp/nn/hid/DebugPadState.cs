namespace nn.hid
{
	public struct DebugPadState
	{
		public long samplingNumber;

		public DebugPadAttribute attributes;

		public DebugPadButton buttons;

		public AnalogStickState analogStickR;

		public AnalogStickState analogStickL;

		public override string ToString()
		{
			return string.Format("L{0} R{1} [{2}] {3} {4}", analogStickL, analogStickR, buttons, attributes, samplingNumber);
		}
	}
}
