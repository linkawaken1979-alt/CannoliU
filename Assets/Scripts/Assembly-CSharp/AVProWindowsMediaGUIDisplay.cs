using UnityEngine;

[AddComponentMenu("AVPro Windows Media/IMGUI Display")]
public class AVProWindowsMediaGUIDisplay : MonoBehaviour
{
	public AVProWindowsMediaMovie _movie;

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
		if (_movie == null || !(_movie.OutputTexture != null) || (_alphaBlend && !(_color.a > 0f)))
		{
			return;
		}
		GUI.depth = _depth;
		GUI.color = _color;
		Rect rect = GetRect();
		Material conversionMaterial = _movie.MovieInstance.GetConversionMaterial();
		if (conversionMaterial == null)
		{
			if (_movie.MovieInstance.RequiresFlipY)
			{
				GUIUtility.ScaleAroundPivot(new Vector2(1f, -1f), new Vector2(0f, rect.y + rect.height / 2f));
			}
			GUI.DrawTexture(rect, _movie.OutputTexture, _scaleMode, _alphaBlend);
		}
		else if (!Event.current.type.Equals(EventType.Repaint))
		{
		}
	}

	public Rect GetRect()
	{
		return (!_fullScreen) ? new Rect(_x * (float)(Screen.width - 1), _y * (float)(Screen.height - 1), _width * (float)Screen.width, _height * (float)Screen.height) : new Rect(0f, 0f, Screen.width, Screen.height);
	}
}
