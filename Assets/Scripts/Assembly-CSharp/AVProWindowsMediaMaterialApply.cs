using UnityEngine;

[AddComponentMenu("AVPro Windows Media/Material Apply")]
public class AVProWindowsMediaMaterialApply : MonoBehaviour
{
	public Material _material;

	public AVProWindowsMediaMovie _movie;

	public string _textureName;

	public Texture2D _defaultTexture;

	private static Texture2D _blackTexture;

	private static void CreateTexture()
	{
		_blackTexture = new Texture2D(1, 1, TextureFormat.ARGB32, false, false);
		_blackTexture.name = "AVProWindowsMedia-BlackTexture";
		_blackTexture.filterMode = FilterMode.Point;
		_blackTexture.wrapMode = TextureWrapMode.Clamp;
		_blackTexture.SetPixel(0, 0, Color.black);
		_blackTexture.Apply(false, true);
	}

	private void OnDestroy()
	{
		_defaultTexture = null;
		if (_blackTexture != null)
		{
			Object.Destroy(_blackTexture);
			_blackTexture = null;
		}
	}

	private void Start()
	{
		if (_blackTexture == null)
		{
			CreateTexture();
		}
		if (_defaultTexture == null)
		{
			_defaultTexture = _blackTexture;
		}
		Update();
	}

	private void Update()
	{
		if (_movie != null)
		{
			if (_movie.OutputTexture != null)
			{
				ApplyMapping(_movie.OutputTexture);
			}
			else
			{
				ApplyMapping(_defaultTexture);
			}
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
