using System;
using System.IO;
using UnityEngine;

[AddComponentMenu("AVPro QuickTime/Movie")]
public class AVProQuickTimeMovie : MonoBehaviour
{
	public delegate void SimpleEvent();

	protected AVProQuickTime _moviePlayer;

	public AVProQuickTimePlugin.MovieSource _source;

	public string _folder = string.Empty;

	public string _filename = "movie.mov";

	public bool _loop;

	public bool _allowYUV = true;

	public bool _useYUVHD = true;

	public bool _loadOnStart = true;

	public bool _playOnStart = true;

	public bool _editorPreview;

	public float _volume = 1f;

	public float _audioBalance;

	[NonSerialized]
	public byte[] _movieData;

	public Texture OutputTexture
	{
		get
		{
			if (_moviePlayer != null)
			{
				return _moviePlayer.OutputTexture;
			}
			return null;
		}
	}

	public AVProQuickTime MovieInstance
	{
		get
		{
			return _moviePlayer;
		}
	}

	public event SimpleEvent OnPlayMovie;

	public void Start()
	{
		if (null == UnityEngine.Object.FindObjectOfType(typeof(AVProQuickTimeManager)))
		{
			throw new Exception("You need to add AVProQuickTimeManager component to your scene.");
		}
		if (_loadOnStart)
		{
			LoadMovie();
		}
	}

	public bool LoadMovie()
	{
		if (_moviePlayer == null)
		{
			_moviePlayer = new AVProQuickTime();
		}
		_moviePlayer.IsActive = base.enabled;
		bool flag = false;
		switch (_source)
		{
		case AVProQuickTimePlugin.MovieSource.LocalFile:
			flag = _moviePlayer.StartFromFile(Path.Combine(_folder, _filename), _loop, _allowYUV, _useYUVHD);
			break;
		case AVProQuickTimePlugin.MovieSource.URL:
			flag = _moviePlayer.StartFromURL(Path.Combine(_folder, _filename), _loop, _allowYUV, _useYUVHD);
			break;
		case AVProQuickTimePlugin.MovieSource.Memory:
			if (_movieData != null)
			{
				flag = _moviePlayer.StartFromMemory(_movieData, _filename, _loop, _allowYUV, _useYUVHD);
			}
			break;
		}
		if (flag)
		{
			_moviePlayer.Volume = _volume;
			_moviePlayer.AudioBalance = _audioBalance;
		}
		else
		{
			Debug.LogWarning("[AVProQuickTime] Couldn't load movie " + _filename);
			UnloadMovie();
		}
		return flag;
	}

	public void Update()
	{
		_volume = Mathf.Clamp01(_volume);
		_audioBalance = Mathf.Clamp(_audioBalance, -1f, 1f);
		if (_moviePlayer == null)
		{
			return;
		}
		if (_volume != _moviePlayer.Volume)
		{
			_moviePlayer.Volume = _volume;
		}
		if (_audioBalance != _moviePlayer.AudioBalance)
		{
			_moviePlayer.AudioBalance = _audioBalance;
		}
		if (_loop != _moviePlayer.Loop)
		{
			_moviePlayer.Loop = _loop;
		}
		if (!_moviePlayer.IsPlaying && _playOnStart && _moviePlayer.PlayState >= AVProQuickTime.PlaybackState.Loaded && _moviePlayer.LoadedSeconds > 0f)
		{
			if (OnPlayMovie != null)
			{
				OnPlayMovie();
			}
			_moviePlayer.Play();
			_playOnStart = false;
		}
		_moviePlayer.Update(false);
		if (!_moviePlayer.Loop && _moviePlayer.IsPlaying && _moviePlayer.IsFinishedPlaying)
		{
			_moviePlayer.Pause();
			SendMessage("MovieFinished", this, SendMessageOptions.DontRequireReceiver);
		}
	}

	public void Play()
	{
		if (_moviePlayer != null)
		{
			if (OnPlayMovie != null)
			{
				OnPlayMovie();
			}
			_moviePlayer.Play();
		}
	}

	public void Pause()
	{
		if (_moviePlayer != null)
		{
			_moviePlayer.Pause();
		}
	}

	public void UnloadMovie()
	{
		if (_moviePlayer != null)
		{
			_moviePlayer.Dispose();
			_moviePlayer = null;
		}
	}

	public void OnDestroy()
	{
		UnloadMovie();
	}

	private void OnEnable()
	{
		if (_moviePlayer != null)
		{
			_moviePlayer.IsActive = true;
		}
	}

	private void OnDisable()
	{
		if (_moviePlayer != null)
		{
			_moviePlayer.IsActive = false;
		}
	}
}
