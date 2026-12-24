using System;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

public class AVProWindowsMediaPlayVideoDemo : MonoBehaviour
{
	public GUISkin _skin;

	public AVProWindowsMediaMovie _movie;

	public AVProWindowsMediaGUIDisplay _display;

	private bool _visible = true;

	private float _alpha = 1f;

	private bool _playFromMemory;

	private GCHandle _bytesHandle;

	private IntPtr _moviePtr;

	private uint _movieLength;

	private void ReleaseMemoryFile()
	{
		if (_bytesHandle.IsAllocated)
		{
			_bytesHandle.Free();
		}
		_moviePtr = IntPtr.Zero;
		_movieLength = 0u;
	}

	private void LoadFileToMemory(string folder, string filename)
	{
		string text = Path.Combine(folder, filename);
		if (!Application.isEditor && !Path.IsPathRooted(text))
		{
			string fullPath = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
			text = Path.Combine(fullPath, text);
		}
		ReleaseMemoryFile();
		if (File.Exists(text))
		{
			byte[] array = File.ReadAllBytes(text);
			if (array.Length > 0)
			{
				_bytesHandle = GCHandle.Alloc(array, GCHandleType.Pinned);
				_moviePtr = _bytesHandle.AddrOfPinnedObject();
				_movieLength = (uint)array.Length;
				_movie.LoadMovieFromMemory(true, filename, _moviePtr, _movieLength);
			}
		}
	}

	public void OnGUI()
	{
		GUI.skin = _skin;
		if (_visible)
		{
			GUI.color = new Color(1f, 1f, 1f, _alpha);
			GUILayout.BeginArea(new Rect(0f, 0f, 740f, 350f), GUI.skin.box);
			ControlWindow(0);
			GUILayout.EndArea();
		}
		GUI.color = new Color(1f, 1f, 1f, 1f - _alpha);
		GUI.Box(new Rect(0f, 0f, 128f, 32f), "Demo Controls");
	}

	private void Update()
	{
		if (new Rect(0f, 0f, 740f, 350f).Contains(new Vector2(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y)))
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
		GUILayout.Label("Folder: ", GUILayout.Width(100f));
		_movie._folder = GUILayout.TextField(_movie._folder, 192);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label("File: ", GUILayout.Width(100f));
		_movie._filename = GUILayout.TextField(_movie._filename, 128, GUILayout.Width(440f));
		if (GUILayout.Button("Load File", GUILayout.Width(90f)))
		{
			if (!_playFromMemory)
			{
				_movie.LoadMovie(true);
			}
			else
			{
				LoadFileToMemory(_movie._folder, _movie._filename);
			}
		}
		GUILayout.EndHorizontal();
		if (_display != null)
		{
			GUILayout.BeginHorizontal();
			GUILayout.Space(100f);
			if (_display._alphaBlend != GUILayout.Toggle(_display._alphaBlend, "Render with Transparency"))
			{
				_display._alphaBlend = !_display._alphaBlend;
				if (_display._alphaBlend)
				{
					_movie._colourFormat = AVProWindowsMediaMovie.ColourFormat.RGBA32;
				}
				else
				{
					_movie._colourFormat = AVProWindowsMediaMovie.ColourFormat.YCbCr_HD;
				}
				if (!_playFromMemory)
				{
					_movie.LoadMovie(true);
				}
				else
				{
					LoadFileToMemory(_movie._folder, _movie._filename);
				}
			}
			if (_playFromMemory != GUILayout.Toggle(_playFromMemory, "Play from Memory"))
			{
				_playFromMemory = !_playFromMemory;
				if (_movie.MovieInstance != null)
				{
					if (!_playFromMemory)
					{
						_movie.LoadMovie(true);
					}
					else
					{
						LoadFileToMemory(_movie._folder, _movie._filename);
					}
				}
			}
			GUILayout.EndHorizontal();
		}
		AVProWindowsMedia movieInstance = _movie.MovieInstance;
		if (movieInstance != null)
		{
			GUILayout.BeginHorizontal();
			GUILayout.Label("Info:", GUILayout.Width(100f));
			GUILayout.Label(movieInstance.Width + "x" + movieInstance.Height + " @ " + movieInstance.FrameRate.ToString("F2") + " FPS");
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Volume ", GUILayout.Width(100f));
			float volume = _movie._volume;
			float num = GUILayout.HorizontalSlider(volume, 0f, 1f, GUILayout.Width(200f));
			if (volume != num)
			{
				_movie._volume = num;
			}
			GUILayout.Label(_movie._volume.ToString("F1"));
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Balance ", GUILayout.Width(100f));
			float audioBalance = movieInstance.AudioBalance;
			float num2 = GUILayout.HorizontalSlider(audioBalance, -1f, 1f, GUILayout.Width(200f));
			if (audioBalance != num2)
			{
				movieInstance.AudioBalance = num2;
			}
			GUILayout.Label(movieInstance.AudioBalance.ToString("F1"));
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Audio Delay", GUILayout.Width(100f));
			int audioDelay = movieInstance.AudioDelay;
			int num3 = Mathf.FloorToInt(GUILayout.HorizontalSlider(audioDelay, -1000f, 1000f, GUILayout.Width(200f)));
			if (audioDelay != num3)
			{
				movieInstance.AudioDelay = num3;
			}
			float num4 = 1000f / movieInstance.FrameRate;
			int num5 = Mathf.FloorToInt((float)num3 / num4);
			GUILayout.Label(movieInstance.AudioDelay.ToString() + "ms (" + num5 + " frames)");
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Time ", GUILayout.Width(100f));
			float positionSeconds = movieInstance.PositionSeconds;
			float num6 = GUILayout.HorizontalSlider(positionSeconds, 0f, movieInstance.DurationSeconds, GUILayout.Width(200f));
			if (positionSeconds != num6)
			{
				movieInstance.PositionSeconds = num6;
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
			GUILayout.Label("Frame", GUILayout.Width(100f));
			uint positionFrames = movieInstance.PositionFrames;
			if (positionFrames != uint.MaxValue)
			{
				uint num7 = (uint)GUILayout.HorizontalSlider(positionFrames, 0f, (float)movieInstance.DurationFrames - 1f, GUILayout.Width(200f));
				if (positionFrames != num7)
				{
					movieInstance.PositionFrames = num7;
				}
				GUILayout.Label(movieInstance.PositionFrames + " / " + (movieInstance.DurationFrames - 1));
				if (GUILayout.RepeatButton("<", GUILayout.Width(50f)) && movieInstance.PositionFrames != 0)
				{
					movieInstance.PositionFrames--;
				}
				if (GUILayout.RepeatButton(">", GUILayout.Width(50f)) && movieInstance.PositionFrames < movieInstance.DurationFrames - 1)
				{
					movieInstance.PositionFrames++;
				}
				GUILayout.EndHorizontal();
			}
			GUILayout.BeginHorizontal();
			GUILayout.Label("Rate ", GUILayout.Width(100f));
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
