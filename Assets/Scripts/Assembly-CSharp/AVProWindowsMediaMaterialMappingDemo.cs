using UnityEngine;

public class AVProWindowsMediaMaterialMappingDemo : MonoBehaviour
{
	public GUISkin _skin;

	public AVProWindowsMediaMovie _movie;

	private bool _visible = true;

	private float _alpha = 1f;

	public void OnGUI()
	{
		GUI.skin = _skin;
		if (_visible)
		{
			GUI.color = new Color(1f, 1f, 1f, _alpha);
			GUILayout.BeginArea(new Rect(0f, 0f, 740f, 300f), GUI.skin.box);
			ControlWindow(0);
			GUILayout.EndArea();
		}
		GUI.color = new Color(1f, 1f, 1f, 1f - _alpha);
		GUI.Box(new Rect(0f, 0f, 128f, 32f), "Demo Controls");
	}

	private void Update()
	{
		if (new Rect(0f, 0f, 740f, 310f).Contains(new Vector2(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y)))
		{
			_visible = true;
			_alpha = 1f;
			return;
		}
		_alpha -= Time.deltaTime * 4f;
		if (_alpha <= 0f)
		{
			_alpha = 0f;
			_visible = false;
		}
	}

	public void ControlWindow(int id)
	{
		if (_movie == null)
		{
			return;
		}
		GUILayout.Space(16f);
		GUILayout.BeginVertical();
		GUILayout.BeginHorizontal();
		GUILayout.Label("Folder: ", GUILayout.Width(80f));
		_movie._folder = GUILayout.TextField(_movie._folder, 192);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label("File: ", GUILayout.Width(80f));
		_movie._filename = GUILayout.TextField(_movie._filename, 128, GUILayout.Width(440f));
		if (GUILayout.Button("Load File", GUILayout.Width(90f)))
		{
			_movie.LoadMovie(true);
		}
		GUILayout.EndHorizontal();
		bool flag = _movie._colourFormat == AVProWindowsMediaMovie.ColourFormat.RGBA32;
		if ((!flag) ? GUILayout.Toggle(flag, "Render without Transparency") : GUILayout.Toggle(flag, "Render with Transparency (requires movie reload)"))
		{
			_movie._colourFormat = AVProWindowsMediaMovie.ColourFormat.RGBA32;
		}
		else
		{
			_movie._colourFormat = AVProWindowsMediaMovie.ColourFormat.YCbCr_HD;
		}
		AVProWindowsMedia movieInstance = _movie.MovieInstance;
		if (movieInstance != null)
		{
			GUILayout.BeginHorizontal();
			GUILayout.Label("Info:", GUILayout.Width(80f));
			GUILayout.Label(movieInstance.Width + "x" + movieInstance.Height + " @ " + movieInstance.FrameRate.ToString("F2") + " FPS");
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Volume ", GUILayout.Width(80f));
			float volume = _movie._volume;
			float num = GUILayout.HorizontalSlider(volume, 0f, 1f, GUILayout.Width(200f));
			if (volume != num)
			{
				_movie._volume = num;
			}
			GUILayout.Label(_movie._volume.ToString("F1"));
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Balance ", GUILayout.Width(80f));
			float audioBalance = movieInstance.AudioBalance;
			float num2 = GUILayout.HorizontalSlider(audioBalance, -1f, 1f, GUILayout.Width(200f));
			if (audioBalance != num2)
			{
				movieInstance.AudioBalance = num2;
			}
			GUILayout.Label(movieInstance.AudioBalance.ToString("F1"));
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Time ", GUILayout.Width(80f));
			float positionSeconds = movieInstance.PositionSeconds;
			float num3 = GUILayout.HorizontalSlider(positionSeconds, 0f, movieInstance.DurationSeconds, GUILayout.Width(200f));
			if (positionSeconds != num3)
			{
				movieInstance.PositionSeconds = num3;
			}
			GUILayout.Label(movieInstance.PositionSeconds.ToString("F1") + " / " + movieInstance.DurationSeconds.ToString("F1") + "s");
			if (GUILayout.Button("Play"))
			{
				movieInstance.Play();
			}
			if (GUILayout.Button("Pause"))
			{
				movieInstance.Pause();
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Frame", GUILayout.Width(80f));
			GUILayout.Label(movieInstance.PositionFrames + " / " + movieInstance.DurationFrames);
			if (GUILayout.Button("<", GUILayout.Width(50f)))
			{
				movieInstance.Pause();
				if (movieInstance.PositionFrames != 0)
				{
					movieInstance.PositionFrames--;
				}
			}
			if (GUILayout.Button(">", GUILayout.Width(50f)))
			{
				movieInstance.Pause();
				if (movieInstance.PositionFrames < movieInstance.DurationFrames)
				{
					movieInstance.PositionFrames++;
				}
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Rate ", GUILayout.Width(80f));
			GUILayout.Label(movieInstance.PlaybackRate.ToString("F2") + "x");
			if (GUILayout.Button("-", GUILayout.Width(50f)))
			{
				movieInstance.PlaybackRate *= 0.5f;
			}
			if (GUILayout.Button("+", GUILayout.Width(50f)))
			{
				movieInstance.PlaybackRate *= 2f;
			}
			GUILayout.EndHorizontal();
		}
		GUILayout.EndVertical();
	}
}
