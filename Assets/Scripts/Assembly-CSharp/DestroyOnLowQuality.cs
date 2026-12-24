using UnityEngine;

public class DestroyOnLowQuality : MonoBehaviour
{
	private void Start()
	{
		if (!WiiUOptions.IsLowQuality)
		{
			return;
		}
		if (HasSpriteOrTexture())
		{
			return;
		}
		Object.Destroy(base.gameObject);
	}

	private bool HasSpriteOrTexture()
	{
		if (GetComponent<SpriteRenderer>() != null)
		{
			return true;
		}
		if (GetComponent<UISprite>() != null)
		{
			return true;
		}
		if (GetComponent<UI2DSprite>() != null)
		{
			return true;
		}
		if (GetComponent<UITexture>() != null)
		{
			return true;
		}
		Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
		for (int i = 0; i < renderers.Length; i++)
		{
			Renderer renderer = renderers[i];
			if (renderer != null && renderer.sharedMaterial != null && renderer.sharedMaterial.mainTexture is Texture2D)
			{
				return true;
			}
		}
		return false;
	}
}
