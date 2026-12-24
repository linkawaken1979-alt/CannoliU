using UnityEngine;

public static class SpriteFunctions
{
	public static void ResizeSpriteToScreen(GameObject theSprite, Camera theCamera, float fitToScreenWidth, float fitToScreenHeight, bool respectSpriteAspectRatio = true)
	{
		SpriteRenderer component = theSprite.GetComponent<SpriteRenderer>();
		if (!(component == null))
		{
			theSprite.transform.localScale = new Vector3(1f, 1f, 1f);
			float x = component.sprite.bounds.size.x;
			float y = component.sprite.bounds.size.y;
			float num = theCamera.orthographicSize * 2f;
			float num2 = num / (float)Screen.height * (float)Screen.width;
			if (respectSpriteAspectRatio)
			{
				num2 = num / (y / x);
			}
			if (fitToScreenWidth != 0f)
			{
				theSprite.transform.localScale = new Vector3(num2 / x / fitToScreenWidth, theSprite.transform.localScale.y, theSprite.transform.localScale.z);
			}
			if (fitToScreenHeight != 0f)
			{
				theSprite.transform.localScale = new Vector3(theSprite.transform.localScale.x, num / y / fitToScreenHeight, theSprite.transform.localScale.z);
			}
		}
	}
}
