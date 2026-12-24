namespace nn.irsensor
{
	public struct Rect
	{
		public short x;

		public short y;

		public short width;

		public short height;

		public Rect(short x, short y, short width, short height)
		{
			this.x = x;
			this.y = y;
			this.width = width;
			this.height = height;
		}

		public override string ToString()
		{
			return string.Format("(x:{0} y:{1} w:{2} h:{3})", x, y, width, height);
		}
	}
}
