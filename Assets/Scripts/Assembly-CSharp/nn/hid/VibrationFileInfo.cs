namespace nn.hid
{
	public struct VibrationFileInfo
	{
		public uint metaDataSize;

		public ushort formatId;

		public ushort samplingRate;

		public uint dataSize;

		public int sampleLength;

		public int isLoop;

		public uint loopStartPosition;

		public uint loopEndPosition;

		public uint loopInterval;

		public override string ToString()
		{
			return string.Format("({0} {1}) SamplingRate:{2} DataSize:{3} SampleLength:{4} Loop:{5}({6} - {7}, {8})", metaDataSize, formatId, samplingRate, dataSize, sampleLength, isLoop, loopStartPosition, loopEndPosition, loopInterval);
		}
	}
}
