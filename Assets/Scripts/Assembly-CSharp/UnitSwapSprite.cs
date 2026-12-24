using UnityEngine;

public class UnitSwapSprite
{
	private SpriteRenderer spriteRendererToSwap;

	private SpritesToSwap spritesToSwap;

	public UnitSwapSprite(UnitSwapSpritesType unitSwapSpritesType, Transform unitRoot)
	{
		spritesToSwap = unitSwapSpritesType.GetSpritesToSwap();
		spriteRendererToSwap = Misc.FindChildRecursively(unitRoot, unitSwapSpritesType.RootGameObjectName).GetComponent<SpriteRenderer>();
	}

	public void DoSwap(bool right)
	{
		if (right)
		{
			spriteRendererToSwap.sprite = spritesToSwap.rightSprite;
		}
		else
		{
			spriteRendererToSwap.sprite = spritesToSwap.leftSprite;
		}
	}
}
