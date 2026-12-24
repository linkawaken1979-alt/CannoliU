using System;

[Serializable]
public class AVProWindowsMediaMovieClip
{
	public string name;

	public int inPoint;

	public int outPoint;

	public AVProWindowsMediaMovieClip(string name, int inPoint, int outPoint)
	{
		this.name = name;
		this.inPoint = inPoint;
		this.outPoint = outPoint;
	}
}
