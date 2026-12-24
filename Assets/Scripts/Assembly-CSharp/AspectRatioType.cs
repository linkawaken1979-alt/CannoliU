public class AspectRatioType
{
	public int X { get; private set; }

	public int Y { get; private set; }

	public float Ratio
	{
		get
		{
			return (float)X / (float)Y;
		}
	}

	public AspectRatioType(int x, int y)
	{
		X = x;
		Y = y;
	}

	public override string ToString()
	{
		if (X == 0 || Y == 0)
		{
			return "Other";
		}
		return string.Format("{0}:{1}", X, Y);
	}
}
