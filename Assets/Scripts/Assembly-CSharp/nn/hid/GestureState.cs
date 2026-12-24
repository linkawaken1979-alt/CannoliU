using System.Runtime.InteropServices;
using nn.util;

namespace nn.hid
{
	public struct GestureState
	{
		public long eventNumber;

		public long contextNumber;

		public int _type;

		public int _direction;

		public int x;

		public int y;

		public int deltaX;

		public int deltaY;

		public Float2 velocity;

		public GestureAttribute attributes;

		public float scale;

		public float rotationAngle;

		public int pointCount;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public GesturePoint[] points;

		public GestureType type
		{
			get
			{
				return (GestureType)_type;
			}
		}

		public GestureDirection direction
		{
			get
			{
				return (GestureDirection)_direction;
			}
		}

		public bool isDoubleTap
		{
			get
			{
				return (attributes & GestureAttribute.IsDoubleTap) == GestureAttribute.IsDoubleTap;
			}
		}

		public void SetDefault()
		{
			points = new GesturePoint[4];
		}

		public override string ToString()
		{
			return string.Format("event:{0} con:{1} type:{2} dir:{3} pos:({4} {5}) delta:({6} {7}) vel:{8} attr:{9} scale:{10} rotA:{11} count:{12} p0:{13} p1:{14} p2:{15} p3:{16}", eventNumber, contextNumber, type, direction, x, y, deltaX, deltaY, velocity, attributes, scale, rotationAngle, pointCount, points[0], points[1], points[2], points[3]);
		}
	}
}
