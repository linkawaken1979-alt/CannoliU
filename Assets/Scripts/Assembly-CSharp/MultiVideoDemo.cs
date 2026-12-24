using System.Collections.Generic;
using UnityEngine;

public class MultiVideoDemo : MonoBehaviour
{
	public GUISkin _skin;

	public int _guiDepth;

	private string _folder = string.Empty;

	private string _filename = string.Empty;

	private bool _visible = true;

	private float _alpha = 1f;

	private GameObject _root;

	private List<AVProWindowsMediaGUIDisplay> _movies;

	private AVProWindowsMediaGUIDisplay _activeMovie;

	private AVProWindowsMediaGUIDisplay _removeMovie;

	private void Update()
	{
		Vector2 point = new Vector2(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y);
		if (new Rect(0f, 0f, Screen.width / 2, Screen.height).Contains(point))
		{
			_visible = true;
			_alpha = 1f;
		}
		else
		{
			_alpha -= Time.deltaTime * 4f;
			if (_alpha <= 0f)
			{
				_alpha = 0f;
				_visible = false;
			}
		}
		if ((bool)_removeMovie)
		{
			Remove(_removeMovie);
			_removeMovie = null;
		}
		_activeMovie = null;
		foreach (AVProWindowsMediaGUIDisplay movie in _movies)
		{
			if (movie.GetRect().Contains(point))
			{
				movie._color = Color.white;
				_activeMovie = movie;
			}
			else
			{
				movie._color = new Color(0.5f, 0.5f, 0.5f, 0.9f);
			}
		}
	}

	private void Start()
	{
		_root = new GameObject("Movies");
		_movies = new List<AVProWindowsMediaGUIDisplay>();
		Add("Assets/AVProWindowsMedia/Demos/Shared/", "blue-480x256-divx.avi.bin");
		Add("Assets/AVProWindowsMedia/Demos/Shared/", "green-480x256-divx.avi.bin");
		Add("Assets/AVProWindowsMedia/Demos/Shared/", "purple-480x256-divx.avi.bin");
		Add("Assets/AVProWindowsMedia/Demos/Shared/", "yellow-480x256-divx.avi.bin");
	}

	private void Add(string folder, string filename)
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.parent = _root.transform;
		AVProWindowsMediaMovie aVProWindowsMediaMovie = gameObject.AddComponent<AVProWindowsMediaMovie>();
		aVProWindowsMediaMovie._folder = folder;
		aVProWindowsMediaMovie._filename = filename;
		aVProWindowsMediaMovie._loop = true;
		aVProWindowsMediaMovie._loadOnStart = false;
		aVProWindowsMediaMovie._playOnStart = false;
		AVProWindowsMediaGUIDisplay aVProWindowsMediaGUIDisplay = gameObject.AddComponent<AVProWindowsMediaGUIDisplay>();
		aVProWindowsMediaGUIDisplay._movie = aVProWindowsMediaMovie;
		aVProWindowsMediaGUIDisplay._scaleMode = ScaleMode.StretchToFill;
		aVProWindowsMediaGUIDisplay._fullScreen = false;
		aVProWindowsMediaGUIDisplay._alphaBlend = false;
		aVProWindowsMediaGUIDisplay._depth = 5;
		aVProWindowsMediaGUIDisplay._color = new Color(0.8f, 0.8f, 0.8f, 1f);
		_movies.Add(aVProWindowsMediaGUIDisplay);
		if (!aVProWindowsMediaMovie.LoadMovie(true))
		{
			Remove(aVProWindowsMediaGUIDisplay);
		}
		else
		{
			UpdateLayout();
		}
	}

	private void Remove(AVProWindowsMediaGUIDisplay movie)
	{
		if ((bool)movie)
		{
			_movies.Remove(movie);
			Object.Destroy(movie.gameObject);
			UpdateLayout();
		}
	}

	private void UpdateLayout()
	{
		int count = _movies.Count;
		int num = Mathf.CeilToInt(Mathf.Sqrt(count));
		float num2 = 1f / (float)num;
		float num3 = 1f / (float)num;
		for (int i = 0; i < count; i++)
		{
			AVProWindowsMediaGUIDisplay aVProWindowsMediaGUIDisplay = _movies[i];
			int num4 = i % num;
			int num5 = i / num;
			aVProWindowsMediaGUIDisplay._x = num2 * (float)num4;
			aVProWindowsMediaGUIDisplay._y = num3 * (float)num5;
			aVProWindowsMediaGUIDisplay._width = num2;
			aVProWindowsMediaGUIDisplay._height = num3;
		}
	}

	public void ControlWindow(int id)
	{
		GUILayout.BeginVertical("box", GUILayout.MinWidth(400f));
		GUILayout.BeginHorizontal();
		GUILayout.Label("Folder: ", GUILayout.Width(100f));
		_folder = GUILayout.TextField(_folder, 192);
		GUILayout.EndHorizontal();
		GUILayout.Space(16f);
		GUILayout.BeginHorizontal();
		GUILayout.Label("File Name: ", GUILayout.Width(100f));
		_filename = GUILayout.TextField(_filename, 192, GUILayout.MinWidth(256f));
		if (GUILayout.Button("Add Video", GUILayout.Width(128f)))
		{
			Add(_folder, _filename);
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(16f);
		if (GUILayout.Button("Remove All"))
		{
			for (int i = 0; i < _movies.Count; i++)
			{
				Object.Destroy(_movies[i].gameObject);
				_movies[i] = null;
			}
			_movies.Clear();
			UpdateLayout();
		}
		GUILayout.EndVertical();
	}

	private void DrawVideoControls(Rect area, AVProWindowsMediaGUIDisplay movieGUI)
	{
		AVProWindowsMediaMovie movie = movieGUI._movie;
		AVProWindowsMedia movieInstance = movie.MovieInstance;
		if (movieInstance == null)
		{
			return;
		}
		if (GUI.Button(new Rect(area.x + (area.width - 32f), area.y, 32f, 32f), "X"))
		{
			_removeMovie = movieGUI;
		}
		if (GUI.Button(new Rect(area.x + (area.width - 64f), area.y, 32f, 32f), "+"))
		{
			Add(movie._folder, movie._filename);
		}
		GUILayout.BeginArea(new Rect(area.x, area.y, area.width / 2f, area.height / 2f));
		GUILayout.Label(movieInstance.Width + "x" + movieInstance.Height + "/" + movieInstance.FrameRate.ToString("F2") + "hz");
		GUILayout.EndArea();
		GUILayout.BeginArea(new Rect(area.x, area.y + (area.height - 32f), area.width, 32f));
		GUILayout.BeginHorizontal();
		float positionSeconds = movieInstance.PositionSeconds;
		float num = GUILayout.HorizontalSlider(positionSeconds, 0f, movieInstance.DurationSeconds, GUILayout.ExpandWidth(true));
		if (positionSeconds != num)
		{
			movieInstance.PositionSeconds = num;
		}
		if (movieInstance.IsPlaying)
		{
			if (GUILayout.Button("Pause", GUILayout.ExpandWidth(false)))
			{
				movieInstance.Pause();
			}
		}
		else if (GUILayout.Button("Play", GUILayout.ExpandWidth(false)))
		{
			movieInstance.Play();
		}
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
	}

	private void OnGUI()
	{
		GUI.skin = _skin;
		GUI.depth = _guiDepth;
		if ((bool)_activeMovie)
		{
			DrawVideoControls(_activeMovie.GetRect(), _activeMovie);
		}
		if (_visible)
		{
			GUI.color = new Color(1f, 1f, 1f, _alpha);
			GUILayout.Box("Demo Controls");
			ControlWindow(0);
		}
		else
		{
			GUI.color = new Color(1f, 1f, 1f, 1f - _alpha);
			GUI.Box(new Rect(0f, 0f, 128f, 32f), "Demo Controls");
		}
	}
}
