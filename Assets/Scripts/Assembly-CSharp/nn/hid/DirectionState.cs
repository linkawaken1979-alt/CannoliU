using nn.util;

namespace nn.hid
{
	public struct DirectionState
	{
		public Float3 x;

		public Float3 y;

		public Float3 z;

		public override string ToString()
		{
			return string.Format("X{0} Y{1} Z{2}", x, y, z);
		}
	}
}
