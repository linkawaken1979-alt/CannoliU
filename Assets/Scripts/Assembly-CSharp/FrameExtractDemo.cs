using System.IO;
using UnityEngine;

public class FrameExtractDemo : MonoBehaviour
{
	public string _folder;

	public string _filename;

	public GUISkin _guiSkin;

	public bool _async = true;

	private static GUIStyle _gridStyle;

	private AVProWindowsMedia _movie;

	private GUIContent[] _contents;

	private Texture2D[] _textures;

	private bool _isExtracting;

	private int _textureIndex;

	private uint _targetFrame;

	private uint _frameStep;

	private void DestroyTextures()
	{
		if (_textures == null)
		{
			return;
		}
		for (int i = 0; i < _textures.Length; i++)
		{
			if ((bool)_textures[i])
			{
				Object.Destroy(_textures[i]);
				_textures[i] = null;
			}
		}
	}

	private bool StartExtractFrames(string filePath, uint numSamples)
	{
		DestroyTextures();
		if (_movie.StartVideo(filePath, true, true, false, false, false, false))
		{
			_textures = new Texture2D[numSamples];
			_contents = new GUIContent[numSamples];
			for (int i = 0; i < numSamples; i++)
			{
				_contents[i] = new GUIContent(" ");
			}
			uint durationFrames = _movie.DurationFrames;
			_frameStep = durationFrames / numSamples;
			_targetFrame = 0u;
			_textureIndex = 0;
			if (!_async)
			{
				_isExtracting = true;
				while (_isExtracting)
				{
					GL.IssuePluginEvent(262209536);
					UpdateExtracting();
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private void Start()
	{
		_movie = new AVProWindowsMedia();
	}

	private void Update()
	{
		if (_isExtracting)
		{
			UpdateExtracting();
		}
	}

	private Texture2D CopyRenderTexture(RenderTexture rt)
	{
		RenderTexture renderTexture = RenderTexture.active;
		RenderTexture.active = rt;
		Texture2D texture2D = new Texture2D(rt.width, rt.height, TextureFormat.ARGB32, false);
		texture2D.ReadPixels(new Rect(0f, 0f, rt.width, rt.height), 0, 0);
		texture2D.Apply(false, false);
		RenderTexture.active = renderTexture;
		return texture2D;
	}

	private void UpdateExtracting()
	{
		_movie.Update(false);
		if (_movie.DisplayFrame == _targetFrame)
		{
			if (_textureIndex < _textures.Length)
			{
				Texture2D texture2D = CopyRenderTexture((RenderTexture)_movie.OutputTexture);
				texture2D.Apply(false, false);
				_contents[_textureIndex] = new GUIContent("Frame " + _targetFrame, texture2D);
				_textures[_textureIndex++] = texture2D;
			}
			NextFrame();
		}
	}

	private void NextFrame()
	{
		_targetFrame += _frameStep;
		if (_targetFrame < _movie.DurationFrames)
		{
			_movie.PositionFrames = _targetFrame;
		}
		else
		{
			_isExtracting = false;
		}
	}

	private void OnDestroy()
	{
		DestroyTextures();
		if (_movie != null)
		{
			_movie.Dispose();
			_movie = null;
		}
	}

	private void OnGUI()
	{
		GUI.skin = _guiSkin;
		if (_gridStyle == null)
		{
			_gridStyle = GUI.skin.GetStyle("ExtractFrameGrid");
		}
		GUI.enabled = !_isExtracting;
		GUILayout.BeginVertical(GUILayout.Width(Screen.width));
		GUILayout.BeginHorizontal();
		GUILayout.Label("Folder: ", GUILayout.Width(80f));
		_folder = GUILayout.TextField(_folder, 192, GUILayout.ExpandWidth(true));
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label("File: ", GUILayout.Width(80f));
		_filename = GUILayout.TextField(_filename, 128, GUILayout.MinWidth(440f), GUILayout.ExpandWidth(true));
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Extract Frames", GUILayout.ExpandWidth(true)))
		{
			string text = Path.Combine(_folder, _filename);
			if (!Application.isEditor && !Path.IsPathRooted(text))
			{
				string fullPath = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
				text = Path.Combine(fullPath, text);
			}
			_isExtracting = StartExtractFrames(text, 24u);
		}
		_async = GUILayout.Toggle(_async, "ASync");
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
		GUI.enabled = true;
		if (_textures != null)
		{
			if (_gridStyle != null)
			{
				GUILayout.SelectionGrid(-1, _contents, 6, _gridStyle, GUILayout.Height(Screen.height - 96));
			}
			else
			{
				GUILayout.SelectionGrid(-1, _contents, 6, GUILayout.Height(Screen.height - 96));
			}
		}
	}
}
