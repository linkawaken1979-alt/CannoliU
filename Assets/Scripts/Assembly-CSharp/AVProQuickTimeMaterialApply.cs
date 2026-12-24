using UnityEngine;

[AddComponentMenu("AVPro QuickTime/Material Apply")]
public class AVProQuickTimeMaterialApply : MonoBehaviour
{
	public Material _material;

	public AVProQuickTimeMovie _movie;

	public string _textureName;

	private void Start()
	{
		if (_movie != null && _movie.OutputTexture != null)
		{
			ApplyMapping(_movie.OutputTexture);
		}
	}

	private void Update()
	{
		if (_movie != null && _movie.OutputTexture != null)
		{
			ApplyMapping(_movie.OutputTexture);
		}
	}

	private void ApplyMapping(Texture texture)
	{
		if (_material != null)
		{
			if (string.IsNullOrEmpty(_textureName))
			{
				_material.mainTexture = texture;
			}
			else
			{
				_material.SetTexture(_textureName, texture);
			}
		}
	}

	public void OnDisable()
	{
		ApplyMapping(null);
	}
}
