using UnityEngine;

[AddComponentMenu("AVPro QuickTime/GUI Display")]
public class AVProQuickTimeGUIDisplay : MonoBehaviour
{
	public AVProQuickTimeMovie _movie;

	public ScaleMode _scaleMode = ScaleMode.ScaleToFit;

	public Color _color = Color.white;

	public bool _alphaBlend;

	public bool _fullScreen = true;

	public int _depth;

	public float _x;

	public float _y;

	public float _width = 1f;

	public float _height = 1f;

	public void OnGUI()
	{
		if (!(_movie == null) && _movie.OutputTexture != null)
		{
			GUI.depth = _depth;
			GUI.color = _color;
			GUI.DrawTexture(GetRect(), _movie.OutputTexture, _scaleMode, _alphaBlend);
		}
	}

	public Rect GetRect()
	{
		return (!_fullScreen) ? new Rect(_x * (float)(Screen.width - 1), _y * (float)(Screen.height - 1), _width * (float)Screen.width, _height * (float)Screen.height) : new Rect(0f, 0f, Screen.width, Screen.height);
	}
}
