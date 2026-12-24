namespace nn.hid
{
	public struct VibrationDeviceInfo
	{
		public VibrationDeviceType deviceType;

		public VibrationDevicePosition position;

		public override string ToString()
		{
			return string.Format("{0} {1}", deviceType, position);
		}
	}
}
