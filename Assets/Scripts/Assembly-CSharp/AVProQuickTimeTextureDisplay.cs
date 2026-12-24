using UnityEngine;

[AddComponentMenu("AVPro QuickTime/Texture Display")]
public class AVProQuickTimeTextureDisplay : MonoBehaviour
{
	public AVProQuickTimeMovie _movie;

	public ScaleMode _scaleMode = ScaleMode.ScaleToFit;

	public Color _color = Color.white;

	public Material _material;

	public bool _fullScreen = true;

	public int _depth;

	public float _x;

	public float _y;

	public float _width = 1f;

	public float _height = 1f;

	public Rect _videoRect = new Rect(0f, 0f, 1f, 1f);

	public void OnGUI()
	{
		if (_movie == null)
		{
			return;
		}
		_x = Mathf.Clamp01(_x);
		_y = Mathf.Clamp01(_y);
		_width = Mathf.Clamp01(_width);
		_height = Mathf.Clamp01(_height);
		if (_movie.OutputTexture != null)
		{
			GUI.depth = _depth;
			Rect screenRect = ((!_fullScreen) ? new Rect(_x * (float)(Screen.width - 1), _y * (float)(Screen.height - 1), _width * (float)Screen.width, _height * (float)Screen.height) : new Rect(0f, 0f, Screen.width, Screen.height));
			if (Event.current.type.Equals(EventType.Repaint))
			{
				Graphics.DrawTexture(screenRect, _movie.OutputTexture, _videoRect, 0, 0, 0, 0, _color, _material);
			}
		}
	}
}
