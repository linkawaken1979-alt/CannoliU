public class SubtitleType
{
	public class SubtitleTiming
	{
		public string TextId { get; private set; }

		public float ActivationTime { get; private set; }

		public float DisplayTime { get; private set; }

		public SubtitleTiming(string textId, float activationTime, float displayTime = 0f)
		{
			TextId = textId;
			ActivationTime = activationTime;
			DisplayTime = displayTime;
		}
	}

	public SubtitleTiming[] Subtitles { get; private set; }

	public SubtitleType(SubtitleTiming[] subtitles)
	{
		Subtitles = subtitles;
	}
}
