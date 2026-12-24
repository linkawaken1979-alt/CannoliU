using System.Runtime.InteropServices;

namespace nn.irsensor
{
	public struct IrCameraConfig
	{
		public long exposureTimeNanoSeconds;

		public IrCameraLightTarget lightTarget;

		public int gain;

		[MarshalAs(UnmanagedType.U1)]
		public bool isNegativeImageUsed;

		public override string ToString()
		{
			return string.Format("({0} {1} {2} {3})", exposureTimeNanoSeconds, lightTarget, gain, isNegativeImageUsed);
		}
	}
}
