public class CutsceneType
{
	public string Mp4PathSD { get; private set; }

	public string Mp4PathHD { get; private set; }

	public string OgvPathSD { get; private set; }

	public string OgvPathHD { get; private set; }

	public string AviPathSD { get; private set; }

	public string AviPathHD { get; private set; }

	public SoundType SoundType { get; private set; }

	public SubtitleType SubtitleType { get; private set; }

	public CutsceneType(string mp4PathSD, string mp4PathHD, string ogvPathSD, string ogvPathHD, string aviPathSD, string aviPathHD, SoundType soundType, SubtitleType subtitleType)
	{
		Mp4PathSD = mp4PathSD;
		Mp4PathHD = mp4PathHD;
		OgvPathSD = ogvPathSD;
		OgvPathHD = ogvPathHD;
		AviPathSD = aviPathSD;
		AviPathHD = aviPathHD;
		SoundType = soundType;
		SubtitleType = subtitleType;
	}
}
