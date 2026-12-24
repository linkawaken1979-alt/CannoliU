using UnityEngine;

public class TextureAnimationType
{
	private string[] TextureNames;

	private Texture[] textures;

	public Texture[] Textures
	{
		get
		{
			if (textures == null)
			{
				Preload();
			}
			return textures;
		}
	}

	public float FramesPerSecond { get; private set; }

	public float FrameDuration { get; private set; }

	public bool Loops { get; private set; }

	public TextureAnimationType(string baseTextureNames, int firstIndex, int lastIndex, float framesPerSecond, bool loops)
	{
		TextureNames = new string[lastIndex - firstIndex + 1];
		for (int i = firstIndex; i <= lastIndex; i++)
		{
			TextureNames[i - firstIndex] = baseTextureNames + i.ToString("D" + lastIndex.ToString().Length);
		}
		FramesPerSecond = framesPerSecond;
		FrameDuration = 1f / framesPerSecond;
		Loops = loops;
	}

	public void Preload()
	{
		if (textures == null)
		{
			textures = new Texture[TextureNames.Length];
			int num = 0;
			string[] textureNames = TextureNames;
			foreach (string path in textureNames)
			{
				UnityEngine.Object asset = Resources.Load(path);
				Texture texture = asset as Texture;
				if (texture == null)
				{
					Sprite sprite = asset as Sprite;
					if (sprite != null)
					{
						texture = sprite.texture;
					}
				}
				if (texture == null)
				{
					Debug.LogWarning("TextureAnimationType: missing texture " + path);
				}
				textures[num] = texture;
				num++;
			}
		}
	}
}
