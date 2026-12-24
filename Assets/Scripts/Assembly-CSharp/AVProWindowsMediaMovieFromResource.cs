using System;
using System.Runtime.InteropServices;
using UnityEngine;

[AddComponentMenu("AVPro Windows Media/Movie From Resource")]
public class AVProWindowsMediaMovieFromResource : AVProWindowsMediaMovie
{
	private TextAsset _textAsset;

	private GCHandle _bytesHandle;

	public override void Start()
	{
		if (null == AVProWindowsMediaManager.Instance)
		{
			throw new Exception("You need to add AVProWindowsMediaManager component to your scene.");
		}
		if (_loadOnStart)
		{
			LoadMovieFromResource(_playOnStart, _filename);
		}
	}

	public bool LoadMovieFromResource(bool autoPlay, string path)
	{
		bool flag = false;
		UnloadMovie();
		_textAsset = Resources.Load(path, typeof(TextAsset)) as TextAsset;
		if (_textAsset != null && _textAsset.bytes != null && _textAsset.bytes.Length > 0)
		{
			_bytesHandle = GCHandle.Alloc(_textAsset.bytes, GCHandleType.Pinned);
			flag = LoadMovieFromMemory(autoPlay, path, _bytesHandle.AddrOfPinnedObject(), (uint)_textAsset.bytes.Length);
		}
		if (!flag)
		{
			Debug.LogError("[AVProWindowsMedia] Unable to load resource " + path);
		}
		return flag;
	}

	public override void UnloadMovie()
	{
		if (_moviePlayer != null)
		{
			_moviePlayer.Dispose();
			_moviePlayer = null;
		}
		UnloadResource();
	}

	private void UnloadResource()
	{
		if (_bytesHandle.IsAllocated)
		{
			_bytesHandle.Free();
		}
		if (_textAsset != null)
		{
			Resources.UnloadAsset(_textAsset);
			_textAsset = null;
		}
	}
}
