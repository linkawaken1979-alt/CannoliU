using System;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

public class AVProWindowsMedia : IDisposable
{
	private int _movieHandle = -1;

	private AVProWindowsMediaFormatConverter _formatConverter;

	private bool _isLooping;

	private int _audioDelay;

	private float _volume = 1f;

	public int Handle
	{
		get
		{
			return _movieHandle;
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

	public uint DurationFrames { get; private set; }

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
			AVProWindowsMediaPlugin.SetLooping(_movieHandle, value);
		}
	}

	public int AudioDelay
	{
		get
		{
			return _audioDelay;
		}
		set
		{
			_audioDelay = value;
			AVProWindowsMediaPlugin.SetAudioDelay(_movieHandle, _audioDelay);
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
			AVProWindowsMediaPlugin.SetVolume(_movieHandle, _volume);
		}
	}

	public float PlaybackRate
	{
		get
		{
			return AVProWindowsMediaPlugin.GetPlaybackRate(_movieHandle);
		}
		set
		{
			AVProWindowsMediaPlugin.SetPlaybackRate(_movieHandle, value);
		}
	}

	public float PositionSeconds
	{
		get
		{
			return AVProWindowsMediaPlugin.GetCurrentPositionSeconds(_movieHandle);
		}
		set
		{
			AVProWindowsMediaPlugin.SeekSeconds(_movieHandle, value);
		}
	}

	public uint PositionFrames
	{
		get
		{
			return (uint)DisplayFrame;
		}
		set
		{
			AVProWindowsMediaPlugin.SeekFrames(_movieHandle, value);
		}
	}

	public float AudioBalance
	{
		get
		{
			return AVProWindowsMediaPlugin.GetAudioBalance(_movieHandle);
		}
		set
		{
			AVProWindowsMediaPlugin.SetAudioBalance(_movieHandle, value);
		}
	}

	public bool IsFinishedPlaying
	{
		get
		{
			return AVProWindowsMediaPlugin.IsFinishedPlaying(_movieHandle);
		}
	}

	public bool RequiresFlipY { get; private set; }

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

	public bool StartVideo(string filename, bool allowNativeFormat, bool useBT709, bool useAudioDelay, bool useAudioMixer, bool useDisplaySync, bool ignoreFlips)
	{
		Filename = filename;
		if (!string.IsNullOrEmpty(Filename))
		{
			if (File.Exists(filename))
			{
				if (_movieHandle < 0)
				{
					_movieHandle = AVProWindowsMediaPlugin.GetInstanceHandle();
				}
				IntPtr intPtr = Marshal.StringToHGlobalUni(Filename);
				if (AVProWindowsMediaPlugin.LoadMovie(_movieHandle, intPtr, false, allowNativeFormat, useAudioDelay, useAudioMixer, useDisplaySync))
				{
					CompleteVideoLoad(useBT709, ignoreFlips);
				}
				else
				{
					Debug.LogError("[AVProWindowsMedia] Movie failed to load");
					Close();
				}
				Marshal.FreeHGlobal(intPtr);
			}
			else
			{
				Debug.LogError("[AVProWindowsMedia] File not found " + filename);
				Close();
			}
		}
		else
		{
			Debug.LogError("[AVProWindowsMedia] No movie file specified");
			Close();
		}
		return _movieHandle >= 0;
	}

	public bool StartVideoFromMemory(string name, IntPtr moviePointer, long movieLength, bool allowNativeFormat, bool useBT709, bool useAudioDelay, bool useAudioMixer, bool useDisplaySync, bool ignoreFlips)
	{
		Filename = name;
		if (moviePointer != IntPtr.Zero && movieLength > 0)
		{
			if (_movieHandle < 0)
			{
				_movieHandle = AVProWindowsMediaPlugin.GetInstanceHandle();
			}
			if (AVProWindowsMediaPlugin.LoadMovieFromMemory(_movieHandle, moviePointer, movieLength, allowNativeFormat, useAudioDelay, useAudioMixer, useDisplaySync))
			{
				CompleteVideoLoad(useBT709, ignoreFlips);
			}
			else
			{
				Debug.LogWarning("[AVProWindowsMedia] Movie failed to load");
				Close();
			}
		}
		else
		{
			Debug.LogWarning("[AVProWindowsMedia] No movie file specified");
			Close();
		}
		return _movieHandle >= 0;
	}

	public Material GetConversionMaterial()
	{
		Material result = null;
		if (_formatConverter != null)
		{
			result = _formatConverter.GetConversionMaterial();
		}
		return result;
	}

	private void CompleteVideoLoad(bool useBT709, bool ignoreFlips)
	{
		RequiresFlipY = false;
		Loop = false;
		Volume = _volume;
		Width = AVProWindowsMediaPlugin.GetWidth(_movieHandle);
		Height = AVProWindowsMediaPlugin.GetHeight(_movieHandle);
		FrameRate = AVProWindowsMediaPlugin.GetFrameRate(_movieHandle);
		DurationSeconds = AVProWindowsMediaPlugin.GetDurationSeconds(_movieHandle);
		DurationFrames = AVProWindowsMediaPlugin.GetDurationFrames(_movieHandle);
		AVProWindowsMediaPlugin.VideoFrameFormat format = (AVProWindowsMediaPlugin.VideoFrameFormat)AVProWindowsMediaPlugin.GetFormat(_movieHandle);
		if ((Width <= 0 || Width > 8192) && (Height <= 0 || Height > 8192))
		{
			int width = (Height = 0);
			Width = width;
			if (_formatConverter != null)
			{
				_formatConverter.Dispose();
				_formatConverter = null;
			}
		}
		else
		{
			bool flag = AVProWindowsMediaPlugin.IsOrientedTopDown(_movieHandle);
			if (_formatConverter == null)
			{
				_formatConverter = new AVProWindowsMediaFormatConverter();
			}
			bool flipX = false;
			bool flag2 = flag;
			if (ignoreFlips)
			{
				if (flag2)
				{
					RequiresFlipY = true;
				}
				flipX = (flag2 = false);
			}
			if (!_formatConverter.Build(_movieHandle, Width, Height, format, useBT709, flipX, flag2))
			{
				Debug.LogError("[AVProWindowsMedia] unable to convert video format");
				int width = (Height = 0);
				Width = width;
				if (_formatConverter != null)
				{
					_formatConverter.Dispose();
					_formatConverter = null;
					Close();
				}
			}
		}
		PreRoll();
	}

	public bool StartAudio(string filename)
	{
		Filename = filename;
		int width = (Height = 0);
		Width = width;
		if (!string.IsNullOrEmpty(Filename))
		{
			if (_movieHandle < 0)
			{
				_movieHandle = AVProWindowsMediaPlugin.GetInstanceHandle();
			}
			if (_formatConverter != null)
			{
				_formatConverter.Dispose();
				_formatConverter = null;
			}
			IntPtr intPtr = Marshal.StringToHGlobalUni(Filename);
			if (AVProWindowsMediaPlugin.LoadMovie(_movieHandle, intPtr, false, false, false, false, false))
			{
				Volume = _volume;
				DurationSeconds = AVProWindowsMediaPlugin.GetDurationSeconds(_movieHandle);
				Debug.Log("[AVProWindowsMedia] Loaded audio " + Filename + " " + DurationSeconds.ToString("F2") + " sec");
			}
			else
			{
				Debug.LogError("[AVProWindowsMedia] Movie failed to load");
				Close();
			}
			Marshal.FreeHGlobal(intPtr);
		}
		else
		{
			Debug.LogError("[AVProWindowsMedia] No movie file specified");
			Close();
		}
		return _movieHandle >= 0;
	}

	private void PreRoll()
	{
		if (_movieHandle >= 0)
		{
		}
	}

	public bool Update(bool force)
	{
		bool result = false;
		if (_movieHandle >= 0)
		{
			AVProWindowsMediaPlugin.Update(_movieHandle);
			if (_formatConverter != null)
			{
				result = _formatConverter.Update();
			}
		}
		return result;
	}

	public void Play()
	{
		if (_movieHandle >= 0)
		{
			AVProWindowsMediaPlugin.Play(_movieHandle);
			IsPlaying = true;
		}
	}

	public void Pause()
	{
		if (_movieHandle >= 0)
		{
			AVProWindowsMediaPlugin.Pause(_movieHandle);
			IsPlaying = false;
		}
	}

	public void Rewind()
	{
		if (_movieHandle >= 0)
		{
			PositionSeconds = 0f;
		}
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

	public void SetFrameRange(int min, int max)
	{
		AVProWindowsMediaPlugin.SetDisplayFrameRange(_movieHandle, min, max);
	}

	public void ClearFrameRange()
	{
		SetFrameRange(-1, -1);
	}

	private void Close()
	{
		int width = (Height = 0);
		Width = width;
		if (_movieHandle >= 0)
		{
			Pause();
			AVProWindowsMediaPlugin.Stop(_movieHandle);
			AVProWindowsMediaPlugin.FreeInstanceHandle(_movieHandle);
			_movieHandle = -1;
		}
	}
}
