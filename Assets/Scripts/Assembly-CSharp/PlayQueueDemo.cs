using System.Collections.Generic;
using UnityEngine;

public class PlayQueueDemo : MonoBehaviour
{
	public AVProWindowsMediaMovie _movieA;

	public AVProWindowsMediaMovie _movieB;

	public string _folder;

	public List<string> _filenames;

	private AVProWindowsMediaMovie[] _movies;

	private int _moviePlayIndex;

	private int _movieLoadIndex;

	private int _index = -1;

	private bool _loadSuccess = true;

	private int _playItemIndex = -1;

	public AVProWindowsMediaMovie PlayingMovie
	{
		get
		{
			return _movies[_moviePlayIndex];
		}
	}

	public AVProWindowsMediaMovie LoadingMovie
	{
		get
		{
			return _movies[_movieLoadIndex];
		}
	}

	public int PlayingItemIndex
	{
		get
		{
			return _playItemIndex;
		}
	}

	public bool IsPaused
	{
		get
		{
			if (PlayingMovie.MovieInstance != null)
			{
				return !PlayingMovie.MovieInstance.IsPlaying;
			}
			return false;
		}
	}

	private void Start()
	{
		_movieA._loop = false;
		_movieB._loop = false;
		_movies = new AVProWindowsMediaMovie[2];
		_movies[0] = _movieA;
		_movies[1] = _movieB;
		_moviePlayIndex = 0;
		_movieLoadIndex = 1;
		NextMovie();
	}

	private void Update()
	{
		if (PlayingMovie.MovieInstance != null && (int)PlayingMovie.MovieInstance.PositionFrames >= PlayingMovie.MovieInstance.DurationFrames - 1)
		{
			NextMovie();
		}
		if (!_loadSuccess)
		{
			_loadSuccess = true;
			NextMovie();
		}
	}

	private void OnGUI()
	{
		Texture outputTexture = PlayingMovie.OutputTexture;
		if (outputTexture == null)
		{
			outputTexture = LoadingMovie.OutputTexture;
		}
		if (outputTexture != null)
		{
			GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), outputTexture, ScaleMode.ScaleToFit, false);
		}
	}

	public void Next()
	{
		NextMovie();
	}

	public void Previous()
	{
		_index -= 2;
		if (_index < 0)
		{
			_index += _filenames.Count;
		}
		NextMovie();
	}

	public void Pause()
	{
		if (PlayingMovie != null)
		{
			PlayingMovie.Pause();
		}
	}

	public void Unpause()
	{
		if (PlayingMovie != null)
		{
			PlayingMovie.Play();
		}
	}

	private void NextMovie()
	{
		Pause();
		if (_filenames.Count > 0)
		{
			_index = Mathf.Max(0, _index + 1) % _filenames.Count;
		}
		else
		{
			_index = -1;
		}
		if (_index >= 0)
		{
			LoadingMovie._folder = _folder;
			LoadingMovie._filename = _filenames[_index];
			LoadingMovie._playOnStart = true;
			_loadSuccess = LoadingMovie.LoadMovie(true);
			_playItemIndex = _index;
			_moviePlayIndex = (_moviePlayIndex + 1) % 2;
			_movieLoadIndex = (_movieLoadIndex + 1) % 2;
		}
	}
}
