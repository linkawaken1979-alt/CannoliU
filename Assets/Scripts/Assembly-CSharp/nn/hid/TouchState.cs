namespace nn.hid
{
	public struct TouchState
	{
		public long deltaTimeNanoSeconds;

		public TouchAttribute attributes;

		public int fingerId;

		public int x;

		public int y;

		public int diameterX;

		public int diameterY;

		public int rotationAngle;

		private int _reserved;

		public override string ToString()
		{
			return string.Format("fId:{0} pos:({1} {2}) dia:({3} {4}) rotA:{5} attr:{6} delta:{7}", fingerId, x, y, diameterX, diameterY, rotationAngle, attributes, deltaTimeNanoSeconds);
		}
	}
}
