using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

public class AVProQuickTime : IDisposable
{
	public enum PlaybackState
	{
		Unknown = 0,
		Loading = 1,
		Loaded = 2,
		Playing = 3,
		Stopped = 4
	}

	private int _movieHandle = -1;

	private AVProQuickTimeFormatConverter _formatConverter;

	private AVProQuickTimePlugin.MovieSource _movieSource;

	private uint _lastFrameDrawn = uint.MaxValue;

	private bool _isActive;

	private bool _yuvHD = true;

	private GCHandle _movieMemoryHandle;

	private IntPtr _movieMemoryPtr;

	private uint _movieMemoryLength;

	private bool _isLooping;

	private float _volume = 1f;

	private float _audioBalance = 1f;

	public bool IsActive
	{
		get
		{
			return _isActive;
		}
		set
		{
			_isActive = value;
			if (_movieHandle >= 0)
			{
				AVProQuickTimePlugin.SetActive(_movieHandle, _isActive);
			}
		}
	}

	public int Handle
	{
		get
		{
			return _movieHandle;
		}
	}

	public PlaybackState PlayState { get; private set; }

	protected bool IsPrepared { get; private set; }

	public bool IsPaused { get; private set; }

	protected AVProQuickTimePlugin.PixelFormat PixelFormat { get; private set; }

	public float LoadedSeconds
	{
		get
		{
			return AVProQuickTimePlugin.GetLoadedFraction(_movieHandle) * DurationSeconds;
		}
	}

	public string Filename { get; private set; }

	public int Width { get; private set; }

	public int Height { get; private set; }

	public float AspectRatio
	{
		get
		{
			return (float)Width / (float)Height;
		}
	}

	public float FrameRate { get; private set; }

	public float DurationSeconds { get; private set; }

	public uint FrameCount { get; private set; }

	private bool IsVisual { get; set; }

	public bool IsPlaying { get; private set; }

	public bool Loop
	{
		get
		{
			return _isLooping;
		}
		set
		{
			_isLooping = value;
			AVProQuickTimePlugin.SetLooping(_movieHandle, value);
		}
	}

	public float Volume
	{
		get
		{
			return _volume;
		}
		set
		{
			_volume = value;
			AVProQuickTimePlugin.SetVolume(_movieHandle, _volume);
		}
	}

	public float AudioBalance
	{
		get
		{
			return _audioBalance;
		}
		set
		{
			_audioBalance = value;
			AVProQuickTimePlugin.SetAudioBalance(_movieHandle, _audioBalance);
		}
	}

	public float PlaybackRate
	{
		get
		{
			return AVProQuickTimePlugin.GetPlaybackRate(_movieHandle);
		}
		set
		{
			AVProQuickTimePlugin.SetPlaybackRate(_movieHandle, value);
		}
	}

	public uint Frame
	{
		get
		{
			return AVProQuickTimePlugin.GetCurrentFrame(_movieHandle);
		}
		set
		{
			AVProQuickTimePlugin.SeekFrame(_movieHandle, value);
		}
	}

	public float PositionSeconds
	{
		get
		{
			return AVProQuickTimePlugin.GetCurrentPositionSeconds(_movieHandle);
		}
		set
		{
			if (value <= LoadedSeconds)
			{
				AVProQuickTimePlugin.SeekSeconds(_movieHandle, value);
			}
		}
	}

	public bool IsFinishedPlaying
	{
		get
		{
			return AVProQuickTimePlugin.IsFinishedPlaying(_movieHandle);
		}
	}

	public Texture OutputTexture
	{
		get
		{
			if (_formatConverter != null && _formatConverter.ValidPicture)
			{
				return _formatConverter.OutputTexture;
			}
			return null;
		}
	}

	public int DisplayFrame
	{
		get
		{
			if (_formatConverter != null && _formatConverter.ValidPicture)
			{
				return _formatConverter.DisplayFrame;
			}
			return -1;
		}
	}

	public int DisplayFrameCount
	{
		get
		{
			if (_formatConverter != null)
			{
				return _formatConverter.DisplayFrameCount;
			}
			return 0;
		}
	}

	public bool StartFromFile(string filename, bool loop, bool allowYUV, bool yuvHD)
	{
		Close();
		Filename = (filename = filename.Trim());
		if (!Application.isEditor && !Path.IsPathRooted(filename))
		{
			string fullPath = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
			Filename = Path.Combine(fullPath, filename);
		}
		_movieSource = AVProQuickTimePlugin.MovieSource.LocalFile;
		_yuvHD = yuvHD;
		return StartMovie(loop, allowYUV);
	}

	public bool StartFromURL(string url, bool loop, bool allowYUV, bool yuvHD)
	{
		Close();
		Filename = url.Trim();
		_movieSource = AVProQuickTimePlugin.MovieSource.URL;
		_yuvHD = yuvHD;
		return StartMovie(loop, allowYUV);
	}

	public bool StartFromMemory(byte[] movieData, string filename, bool loop, bool allowYUV, bool yuvHD)
	{
		Dispose();
		Close();
		if (movieData == null || movieData.Length < 8)
		{
			return false;
		}
		Filename = filename.Trim();
		_movieSource = AVProQuickTimePlugin.MovieSource.Memory;
		_movieMemoryHandle = GCHandle.Alloc(movieData, GCHandleType.Pinned);
		_movieMemoryPtr = _movieMemoryHandle.AddrOfPinnedObject();
		_movieMemoryLength = (uint)movieData.Length;
		_yuvHD = yuvHD;
		return StartMovie(loop, allowYUV);
	}

	private bool StartMovie(bool loop, bool allowYUV)
	{
		Loop = loop;
		if (_movieHandle < 0)
		{
			_movieHandle = AVProQuickTimePlugin.GetInstanceHandle();
		}
		AVProQuickTimePlugin.SetActive(_movieHandle, IsActive);
		bool flag = false;
		bool flag2 = false;
		switch (_movieSource)
		{
		case AVProQuickTimePlugin.MovieSource.LocalFile:
			if (!string.IsNullOrEmpty(Filename))
			{
				flag = true;
				byte[] bytes = Encoding.UTF8.GetBytes(Filename);
				int cb = Marshal.SizeOf(typeof(byte)) * (bytes.Length + 1);
				IntPtr intPtr = Marshal.AllocHGlobal(cb);
				Marshal.Copy(bytes, 0, intPtr, bytes.Length);
				Marshal.WriteByte(intPtr, bytes.Length, 0);
				flag2 = AVProQuickTimePlugin.LoadMovieFromFile(_movieHandle, intPtr, Loop, allowYUV);
				Marshal.FreeHGlobal(intPtr);
			}
			break;
		case AVProQuickTimePlugin.MovieSource.URL:
			if (!string.IsNullOrEmpty(Filename))
			{
				flag = true;
				flag2 = AVProQuickTimePlugin.LoadMovieFromURL(_movieHandle, Filename, Loop, allowYUV);
			}
			break;
		case AVProQuickTimePlugin.MovieSource.Memory:
			flag = true;
			flag2 = AVProQuickTimePlugin.LoadMovieFromMemory(_movieHandle, _movieMemoryPtr, _movieMemoryLength, Loop, allowYUV);
			break;
		}
		if (flag)
		{
			if (flag2)
			{
				PlayState = PlaybackState.Loading;
			}
			else
			{
				Debug.LogWarning("[AVProQuickTime] Movie failed to load");
				Close();
			}
		}
		else
		{
			Debug.LogWarning("[AVProQuickTime] Invalid movie file specified");
			Close();
		}
		return _movieHandle >= 0;
	}

	private bool PrepareMovie()
	{
		if (_movieSource != AVProQuickTimePlugin.MovieSource.Memory && !AVProQuickTimePlugin.LoadMovieProperties(_movieHandle))
		{
			Debug.LogWarning("[AVProQuickTime] Failed loading movie properties");
			Close();
			return false;
		}
		AVProQuickTimePlugin.SetVolume(_movieHandle, _volume);
		AVProQuickTimePlugin.SetAudioBalance(_movieHandle, _audioBalance);
		Width = AVProQuickTimePlugin.GetWidth(_movieHandle);
		Height = AVProQuickTimePlugin.GetHeight(_movieHandle);
		FrameCount = (uint)AVProQuickTimePlugin.GetFrameCount(_movieHandle);
		DurationSeconds = AVProQuickTimePlugin.GetDurationSeconds(_movieHandle);
		FrameRate = AVProQuickTimePlugin.GetFrameRate(_movieHandle);
		PixelFormat = (AVProQuickTimePlugin.PixelFormat)AVProQuickTimePlugin.GetFramePixelFormat(_movieHandle);
		IsPrepared = true;
		PlayState = PlaybackState.Loaded;
		if (Width > 0 && Height > 0)
		{
			if (Width <= 4096 && Height <= 4096)
			{
				if (PixelFormat != AVProQuickTimePlugin.PixelFormat.Unknown)
				{
					IsVisual = true;
					if (_formatConverter == null)
					{
						_formatConverter = new AVProQuickTimeFormatConverter();
					}
					if (!_formatConverter.Build(_movieHandle, Width, Height, PixelFormat, _yuvHD, false, true))
					{
						Debug.LogWarning("[AVProQuickTime] unable to convert video format");
						int width = (Height = 0);
						Width = width;
						if (_formatConverter != null)
						{
							_formatConverter.Dispose();
							_formatConverter = null;
						}
					}
				}
				else
				{
					Debug.LogWarning("[AVProQuickTime] unknown video format");
					int width = (Height = 0);
					Width = width;
					if (_formatConverter != null)
					{
						_formatConverter.Dispose();
						_formatConverter = null;
					}
				}
			}
			else
			{
				Debug.LogError("[AVProQuickTime] Movie resolution is too large");
				int width = (Height = 0);
				Width = width;
				if (_formatConverter != null)
				{
					_formatConverter.Dispose();
					_formatConverter = null;
				}
			}
		}
		else
		{
			int width = (Height = 0);
			Width = width;
			if (_formatConverter != null)
			{
				_formatConverter.Dispose();
				_formatConverter = null;
			}
		}
		return true;
	}

	public bool Update(bool force)
	{
		bool result = false;
		if (_movieHandle >= 0)
		{
			if (!AVProQuickTimePlugin.IsMovieLoadable(_movieHandle))
			{
				Debug.LogWarning("[AVProQuickTime] Unable to load movie: " + Filename);
				Close();
				return false;
			}
			if (IsPrepared)
			{
				AVProQuickTimePlugin.Update(_movieHandle);
				bool flag = false;
				if (AVProQuickTimeManager.Instance.TextureConversionMethod == AVProQuickTimeManager.ConversionMethod.Unity4 || AVProQuickTimeManager.Instance.TextureConversionMethod == AVProQuickTimeManager.ConversionMethod.Unity35_OpenGL)
				{
					flag = true;
				}
				else
				{
					uint numFramesDrawn = AVProQuickTimePlugin.GetNumFramesDrawn(_movieHandle);
					if (_lastFrameDrawn != numFramesDrawn)
					{
						flag = true;
						_lastFrameDrawn = numFramesDrawn;
					}
				}
				if (flag && IsVisual)
				{
					result = true;
					if (_formatConverter != null)
					{
						result = _formatConverter.Update();
					}
				}
			}
			else if (AVProQuickTimePlugin.IsMoviePropertiesLoaded(_movieHandle))
			{
				PrepareMovie();
			}
		}
		return result;
	}

	public void Play()
	{
		if (_movieHandle >= 0 && IsPaused)
		{
			AVProQuickTimePlugin.Play(_movieHandle);
			IsPaused = false;
			PlayState = PlaybackState.Playing;
			IsPlaying = true;
		}
	}

	public void Pause()
	{
		if (_movieHandle >= 0 && !IsPaused)
		{
			AVProQuickTimePlugin.Stop(_movieHandle);
			IsPaused = true;
			PlayState = PlaybackState.Stopped;
			IsPlaying = false;
		}
	}

	public bool SeekToNextFrame()
	{
		bool result = false;
		if (_movieHandle >= 0 && IsPaused)
		{
			result = AVProQuickTimePlugin.SeekToNextFrame(_movieHandle);
		}
		return result;
	}

	public bool SeekToPreviousFrame()
	{
		bool result = false;
		if (_movieHandle >= 0 && IsPaused)
		{
			result = AVProQuickTimePlugin.SeekToPreviousFrame(_movieHandle);
		}
		return result;
	}

	public void Dispose()
	{
		Close();
		if (_formatConverter != null)
		{
			_formatConverter.Dispose();
			_formatConverter = null;
		}
	}

	public void Close()
	{
		Pause();
		IsVisual = false;
		int width = (Height = 0);
		Width = width;
		PixelFormat = AVProQuickTimePlugin.PixelFormat.Unknown;
		IsPrepared = false;
		IsPaused = true;
		IsPlaying = false;
		PlayState = PlaybackState.Unknown;
		_lastFrameDrawn = uint.MaxValue;
		if (_formatConverter != null)
		{
			_formatConverter.Reset();
		}
		if (_movieMemoryHandle.IsAllocated)
		{
			_movieMemoryHandle.Free();
		}
		_movieMemoryPtr = IntPtr.Zero;
		_movieMemoryLength = 0u;
		if (_movieHandle >= 0)
		{
			AVProQuickTimePlugin.FreeInstanceHandle(_movieHandle);
			_movieHandle = -1;
		}
	}
}
