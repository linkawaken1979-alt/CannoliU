using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[AddComponentMenu("AVPro Windows Media/Movie")]
public class AVProWindowsMediaMovie : MonoBehaviour
{
	public enum ColourFormat
	{
		RGBA32 = 0,
		YCbCr_SD = 1,
		YCbCr_HD = 2
	}

	public delegate void SimpleEvent();

	protected AVProWindowsMedia _moviePlayer;

	public string _folder = "./";

	public string _filename = "movie.avi";

	public bool _loop;

	public ColourFormat _colourFormat = ColourFormat.YCbCr_HD;

	public bool _useAudioDelay;

	public bool _useAudioMixer;

	public bool _useDisplaySync;

	public bool _loadOnStart = true;

	public bool _playOnStart = true;

	public bool _editorPreview;

	public bool _ignoreFlips = true;

	public float _volume = 1f;

	[SerializeField]
	private List<AVProWindowsMediaMovieClip> _clips;

	private Dictionary<string, AVProWindowsMediaMovieClip> _clipLookup = new Dictionary<string, AVProWindowsMediaMovieClip>();

	private AVProWindowsMediaMovieClip _currentClip;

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

	public AVProWindowsMedia MovieInstance
	{
		get
		{
			return _moviePlayer;
		}
	}

	public int NumClips
	{
		get
		{
			if (_clips != null)
			{
				return _clips.Count;
			}
			return 0;
		}
	}

	public event SimpleEvent OnPlayMovie;

	public virtual void Start()
	{
		if (null == AVProWindowsMediaManager.Instance)
		{
			throw new Exception("You need to add AVProWindowsMediaManager component to your scene.");
		}
		if (_loadOnStart)
		{
			LoadMovie(_playOnStart);
		}
	}

	public bool LoadMovie(bool autoPlay)
	{
		bool result = true;
		if (_moviePlayer == null)
		{
			_moviePlayer = new AVProWindowsMedia();
		}
		LoadClips();
		bool allowNativeFormat = _colourFormat != ColourFormat.RGBA32;
		string text = Path.Combine(_folder, _filename);
		if (!Application.isEditor && !Path.IsPathRooted(text))
		{
			string fullPath = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
			text = Path.Combine(fullPath, text);
		}
		if (_moviePlayer.StartVideo(text, allowNativeFormat, _colourFormat == ColourFormat.YCbCr_HD, _useAudioDelay, _useAudioMixer, _useDisplaySync, _ignoreFlips))
		{
			_moviePlayer.Volume = _volume;
			_moviePlayer.Loop = _loop;
			if (autoPlay)
			{
				if (OnPlayMovie != null)
				{
					OnPlayMovie();
				}
				_moviePlayer.Play();
			}
		}
		else
		{
			Debug.LogWarning("[AVProWindowsMedia] Couldn't load movie " + _filename);
			UnloadMovie();
			result = false;
		}
		return result;
	}

	public bool LoadMovieFromMemory(bool autoPlay, string name, IntPtr moviePointer, long movieLength)
	{
		bool result = true;
		if (_moviePlayer == null)
		{
			_moviePlayer = new AVProWindowsMedia();
		}
		bool allowNativeFormat = _colourFormat != ColourFormat.RGBA32;
		if (_moviePlayer.StartVideoFromMemory(name, moviePointer, movieLength, allowNativeFormat, _colourFormat == ColourFormat.YCbCr_HD, _useAudioDelay, _useAudioMixer, _useDisplaySync, _ignoreFlips))
		{
			_moviePlayer.Volume = _volume;
			if (autoPlay)
			{
				if (OnPlayMovie != null)
				{
					OnPlayMovie();
				}
				_moviePlayer.Play();
			}
		}
		else
		{
			Debug.LogWarning("[AVProWindowsMedia] Couldn't load movie " + _filename);
			UnloadMovie();
			result = false;
		}
		return result;
	}

	public void Update()
	{
		if (_moviePlayer != null)
		{
			_volume = Mathf.Clamp01(_volume);
			if (_volume != _moviePlayer.Volume)
			{
				_moviePlayer.Volume = _volume;
			}
			if (_loop != _moviePlayer.Loop)
			{
				_moviePlayer.Loop = _loop;
			}
			_moviePlayer.Update(false);
			if (!_moviePlayer.Loop && _moviePlayer.IsPlaying && _moviePlayer.IsFinishedPlaying)
			{
				_moviePlayer.Pause();
				SendMessage("MovieFinished", this, SendMessageOptions.DontRequireReceiver);
			}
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

	public string GetClipName(int index)
	{
		string empty = string.Empty;
		if (_clips != null && index >= 0 && index < _clips.Count)
		{
			empty = _clips[index].name;
		}
		return empty;
	}

	public void ClearClips()
	{
		_currentClip = null;
		_clips.Clear();
		_clipLookup.Clear();
	}

	public void AddClip(string name, int inPoint, int outPoint)
	{
		AVProWindowsMediaMovieClip aVProWindowsMediaMovieClip = new AVProWindowsMediaMovieClip(name, inPoint, outPoint);
		_clips.Add(aVProWindowsMediaMovieClip);
		_clipLookup.Add(name, aVProWindowsMediaMovieClip);
	}

	public string GetCurrentClipName()
	{
		string empty = string.Empty;
		if (_currentClip != null)
		{
			empty = _currentClip.name;
		}
		return empty;
	}

	private void LoadClips()
	{
		_clipLookup.Clear();
		if (_clips != null && _clips.Count > 0)
		{
			for (int i = 0; i < _clips.Count; i++)
			{
				_clipLookup.Add(_clips[i].name, _clips[i]);
			}
		}
	}

	public void ResetClip()
	{
		_currentClip = null;
		MovieInstance.SetFrameRange(-1, -1);
	}

	public void PlayClip(string name, bool loop)
	{
		if (MovieInstance == null)
		{
			throw new Exception("Movie instance is null");
		}
		if (!_clipLookup.ContainsKey(name))
		{
			throw new Exception("Frame range key not found");
		}
		MovieInstance.Loop = loop;
		_currentClip = _clipLookup[name];
		MovieInstance.SetFrameRange(_currentClip.inPoint, _currentClip.outPoint);
		MovieInstance.PositionFrames = (uint)_currentClip.inPoint;
		MovieInstance.Play();
	}

	public virtual void UnloadMovie()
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
}
