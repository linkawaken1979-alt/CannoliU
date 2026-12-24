namespace nn.hid
{
	public struct NpadStateArrayItem
	{
		public long samplingNumber;

		private NpadButton buttons;

		public AnalogStickState analogStickL;

		public AnalogStickState analogStickR;

		public NpadAttribute attributes;

		public override string ToString()
		{
			return string.Format("L{0} R{1} [{2}] {3} {4}", analogStickL, analogStickR, buttons, attributes, samplingNumber);
		}
	}
}
