namespace nn.hid
{
	public struct AnalogStickState
	{
		public const int Max = 32767;

		public int x;

		public int y;

		public float fx
		{
			get
			{
				return (float)x / 32767f;
			}
		}

		public float fy
		{
			get
			{
				return (float)y / 32767f;
			}
		}

		public override string ToString()
		{
			return string.Format("({0,6} {1,6})", x, y);
		}
	}
}
