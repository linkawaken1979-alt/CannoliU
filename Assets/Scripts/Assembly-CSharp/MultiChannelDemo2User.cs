using UnityEngine;

public class MultiChannelDemo2User : MonoBehaviour
{
	public GUISkin _guiSkin;

	public MultiChannelDemo2 _parent;

	private AVProWindowsMediaMovie _movie;

	private Rect windowRect = new Rect(0f, 0f, 320f, 220f);

	private float[] _audioMatrixValues;

	private Vector2 Position
	{
		get
		{
			return new Vector2((windowRect.x + windowRect.width / 2f) / (float)Screen.width, windowRect.y / (float)Screen.height);
		}
	}

	private void Start()
	{
		_audioMatrixValues = new float[_parent.NumChannels];
		windowRect = new Rect(Screen.width / 2, Screen.height / 2, windowRect.width, windowRect.height);
		_movie = base.gameObject.AddComponent<AVProWindowsMediaMovie>();
		_movie._useAudioMixer = true;
		_movie._loadOnStart = false;
		_movie._playOnStart = false;
	}

	private void Update()
	{
		if (_movie.MovieInstance != null)
		{
			_parent.UpdateAudioMatrix(Position, ref _audioMatrixValues);
			AVProWindowsMediaPlugin.SetAudioChannelMatrix(_movie.MovieInstance.Handle, _audioMatrixValues, _audioMatrixValues.Length);
		}
	}

	private void OnGUI()
	{
		GUI.skin = _guiSkin;
		windowRect = GUI.Window(base.name.GetHashCode(), windowRect, DoMyWindow, base.name);
		_parent.DrawFalloff(new Vector2(Position.x * (float)Screen.width, (1f - Position.y) * (float)Screen.height));
	}

	private void DoMyWindow(int windowID)
	{
		if (GUILayout.Button("Play Video"))
		{
			_movie._folder = "Assets/AVProWindowsMedia/Demos/Shared/";
			_movie._filename = "sample-1920x1024-divx.avi.bin";
			_movie._volume = 1f;
			_movie._loop = true;
			if (_movie.LoadMovie(false))
			{
				_movie.Play();
			}
		}
		if ((bool)_movie.OutputTexture)
		{
			Rect rect = GUILayoutUtility.GetRect(320f, 180f);
			GUI.DrawTexture(rect, _movie.OutputTexture, ScaleMode.ScaleToFit);
		}
		GUI.DragWindow();
	}
}
