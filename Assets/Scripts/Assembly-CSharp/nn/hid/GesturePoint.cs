namespace nn.hid
{
	public struct GesturePoint
	{
		public int x;

		public int y;

		public override string ToString()
		{
			return string.Format("({0} {1})", x, y);
		}
	}
}
