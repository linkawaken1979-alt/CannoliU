using UnityEngine;

public class TextureAnimation : MonoBehaviour
{
	private TextureAnimationType textureAnimationType;

	private Renderer cachedRenderer;

	private float timeSinceLastFrameChange;

	private float frameDuration;

	private int currentIndex;

	public void Init(TextureAnimationType textureAnimationType)
	{
		this.textureAnimationType = textureAnimationType;
		timeSinceLastFrameChange = 0f;
		cachedRenderer = GetComponent<Renderer>();
		currentIndex = 0;
		UpdateTexture();
	}

	public void Update()
	{
		int num = (int)((timeSinceLastFrameChange + Time.deltaTime) / textureAnimationType.FrameDuration);
		timeSinceLastFrameChange = timeSinceLastFrameChange + Time.deltaTime - (float)num * textureAnimationType.FrameDuration;
		if (num > 0)
		{
			if (textureAnimationType.Loops)
			{
				currentIndex = (currentIndex + num) % textureAnimationType.Textures.Length;
			}
			else
			{
				currentIndex = Mathf.Min(currentIndex + num, textureAnimationType.Textures.Length - 1);
			}
			UpdateTexture();
		}
	}

	private void UpdateTexture()
	{
		cachedRenderer.material.mainTexture = textureAnimationType.Textures[currentIndex];
	}
}
