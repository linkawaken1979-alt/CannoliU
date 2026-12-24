using System.Collections.Generic;
using UnityEngine;

public class UIFontResize : MonoBehaviour
{
	[HideInInspector]
	[SerializeField]
	private List<UIFontResizeExtension> fontResizeExtensions = new List<UIFontResizeExtension>();

	[SerializeField]
	[HideInInspector]
	private List<UILabel> labels = new List<UILabel>();

	[SerializeField]
	[HideInInspector]
	private List<int> origFontSizes = new List<int>();

	[HideInInspector]
	public List<UIFontResizeExtension> FontResizeExtensions
	{
		get
		{
			return fontResizeExtensions;
		}
	}

	public void UpdateLabels()
	{
		bool flag = false;
		for (int i = 0; i < fontResizeExtensions.Count; i++)
		{
			if (fontResizeExtensions[i].langCode != Language.CurrentLanguage())
			{
				continue;
			}
			for (int j = 0; j < labels.Count; j++)
			{
				if (labels[j] != null)
				{
					labels[j].fontSize = fontResizeExtensions[i].fontSize;
					flag = true;
				}
			}
			break;
		}
		if (flag)
		{
			return;
		}
		for (int k = 0; k < labels.Count; k++)
		{
			if (labels[k] != null)
			{
				labels[k].fontSize = origFontSizes[k];
			}
		}
	}
}
