using System.Runtime.InteropServices;
using nn.util;

namespace nn.hid
{
	public struct ControllerSupportArg
	{
		private const int ExplainTextSize = 516;

		public byte playerCountMin;

		public byte playerCountMax;

		[MarshalAs(UnmanagedType.U1)]
		public bool enableTakeOverConnection;

		[MarshalAs(UnmanagedType.U1)]
		public bool enableLeftJustify;

		[MarshalAs(UnmanagedType.U1)]
		public bool enablePermitJoyDual;

		[MarshalAs(UnmanagedType.U1)]
		public bool enableSingleMode;

		[MarshalAs(UnmanagedType.U1)]
		public bool enableIdentificationColor;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public Color4u8[] identificationColor;

		[MarshalAs(UnmanagedType.I1)]
		public bool enableExplainText;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 516)]
		private byte[] explainText;

		public void SetDefault()
		{
			playerCountMin = 0;
			playerCountMax = 4;
			enableTakeOverConnection = true;
			enableLeftJustify = true;
			enablePermitJoyDual = true;
			enableSingleMode = false;
			enableIdentificationColor = false;
			identificationColor = new Color4u8[4];
			enableExplainText = false;
			explainText = new byte[516];
		}

		public override string ToString()
		{
			return string.Format("Min{0} Max{1} TOC{2} LJ{3} PJD{4} SM{5} IC{6} C0{7} C1{8} C2{9} C3{10} ET{11}", playerCountMin, playerCountMax, enableTakeOverConnection, enableLeftJustify, enablePermitJoyDual, enableSingleMode, enableIdentificationColor, identificationColor[0], identificationColor[1], identificationColor[2], identificationColor[3], enableExplainText);
		}
	}
}
