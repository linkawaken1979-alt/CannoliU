public class ScreenResolutionType
{
	public int Width { get; private set; }

	public int Height { get; private set; }

	public AspectRatioType AspectRatioType { get; private set; }

	public ScreenResolutionType(int width, int height, AspectRatioType aspectRatioType)
	{
		Width = width;
		Height = height;
		AspectRatioType = aspectRatioType;
	}

	public override string ToString()
	{
		return string.Format("{0}x{1}", Width, Height);
	}
}
