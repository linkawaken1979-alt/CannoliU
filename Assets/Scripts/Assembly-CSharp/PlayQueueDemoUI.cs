using UnityEngine;

public class PlayQueueDemoUI : MonoBehaviour
{
	public GUISkin _skin;

	public PlayQueueDemo _demo;

	private bool _visible = true;

	private float _alpha = 1f;

	private void Update()
	{
		if (new Rect(0f, 0f, Screen.width / 2, Screen.height).Contains(new Vector2(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y)))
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
		if (_demo == null)
		{
			return;
		}
		GUILayout.Space(16f);
		GUILayout.BeginVertical("box");
		AVProWindowsMediaMovie playingMovie = _demo.PlayingMovie;
		if (playingMovie != null)
		{
			AVProWindowsMedia movieInstance = playingMovie.MovieInstance;
			if (movieInstance != null)
			{
				GUILayout.BeginHorizontal();
				GUILayout.Label("Playing", GUILayout.Width(80f));
				GUILayout.Label(playingMovie._filename + " (" + movieInstance.Width + "x" + movieInstance.Height + " @ " + movieInstance.FrameRate.ToString("F2") + ")");
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal();
				GUILayout.Label("Time ", GUILayout.Width(80f));
				GUILayout.HorizontalSlider(movieInstance.PositionSeconds, 0f, movieInstance.DurationSeconds, GUILayout.ExpandWidth(true));
				GUILayout.Label(movieInstance.PositionSeconds.ToString("F1") + "/" + movieInstance.DurationSeconds.ToString("F1") + "s", GUILayout.ExpandWidth(false));
				GUILayout.EndHorizontal();
			}
		}
		GUILayout.BeginHorizontal();
		GUILayout.Label(string.Empty, GUILayout.Width(80f));
		if (GUILayout.Button("Prev"))
		{
			_demo.Previous();
		}
		if (_demo.IsPaused)
		{
			if (GUILayout.Button("Play"))
			{
				_demo.Unpause();
			}
		}
		else if (GUILayout.Button("Pause"))
		{
			_demo.Pause();
		}
		if (GUILayout.Button("Next"))
		{
			_demo.Next();
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(32f);
		GUILayout.BeginHorizontal();
		GUILayout.Label("Folder: ", GUILayout.Width(80f));
		_demo._folder = GUILayout.TextField(_demo._folder, 192);
		GUILayout.EndHorizontal();
		GUILayout.Space(32f);
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		int num4 = -1;
		GUILayout.Label("Playlist");
		for (int i = 0; i < _demo._filenames.Count; i++)
		{
			Color backgroundColor = GUI.backgroundColor;
			if (i == _demo.PlayingItemIndex)
			{
				GUI.backgroundColor = Color.green;
			}
			GUILayout.BeginHorizontal();
			GUILayout.Label((i + 1).ToString(), GUILayout.Width(80f));
			_demo._filenames[i] = GUILayout.TextField(_demo._filenames[i], 192, GUILayout.MinWidth(256f));
			if (GUILayout.Button("X", GUILayout.Width(24f)))
			{
				num = i;
			}
			if (GUILayout.Button("Clone", GUILayout.Width(64f)))
			{
				num2 = i;
			}
			if (GUILayout.Button("Up", GUILayout.Width(32f)))
			{
				num3 = i;
			}
			if (GUILayout.Button("Down", GUILayout.Width(48f)))
			{
				num4 = i;
			}
			GUILayout.EndHorizontal();
			if (i == _demo.PlayingItemIndex)
			{
				GUI.backgroundColor = backgroundColor;
			}
		}
		if (num >= 0)
		{
			_demo._filenames.RemoveAt(num);
			num = -1;
		}
		if (num2 >= 0)
		{
			_demo._filenames.Insert(num2 + 1, _demo._filenames[num2]);
		}
		if (num3 > 0)
		{
			int index = num3 - 1;
			int index2 = num3;
			string value = _demo._filenames[index];
			_demo._filenames[index] = _demo._filenames[index2];
			_demo._filenames[index2] = value;
		}
		if (num4 > 0 && num4 + 1 < _demo._filenames.Count)
		{
			int index3 = num4 + 1;
			int index4 = num4;
			string value2 = _demo._filenames[index3];
			_demo._filenames[index3] = _demo._filenames[index4];
			_demo._filenames[index4] = value2;
		}
		if (GUILayout.Button("+"))
		{
			_demo._filenames.Add(string.Empty);
		}
		GUILayout.EndVertical();
	}

	private void OnGUI()
	{
		GUI.skin = _skin;
		GUI.color = new Color(1f, 1f, 1f, 1f - _alpha);
		GUI.Box(new Rect(0f, 0f, 128f, 32f), "Demo Controls");
		if (_visible)
		{
			GUI.color = new Color(1f, 1f, 1f, _alpha);
			GUILayout.Box("Demo Controls");
			ControlWindow(0);
		}
	}
}
