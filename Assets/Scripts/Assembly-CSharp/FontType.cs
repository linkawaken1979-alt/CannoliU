public class FontType
{
	public string Path { get; private set; }

	public string PCMaterialPath { get; private set; }

	public string XboxMaterialPath { get; private set; }

	public string PS4MaterialPath { get; private set; }

	public float FontScale { get; private set; }

	public FontType(string path, string pcMaterialPath, string xboxMaterialPath, string ps4MaterialPath, float fontScale = 1f)
	{
		Path = path;
		PCMaterialPath = pcMaterialPath;
		XboxMaterialPath = xboxMaterialPath;
		PS4MaterialPath = ps4MaterialPath;
		FontScale = FontScale;
	}
}
