using System;
using System.Collections.Generic;
using UnityEngine;

public class MultiChannelDemo2 : MonoBehaviour
{
	public GUISkin _guiSkin;

	public Texture2D _speaker;

	public Material _material;

	public int _numChannels = 8;

	private int _seed;

	private Vector2[] _speakerPositions;

	private bool _normalise;

	private float _falloff = 8f;

	private int _totalUserCount;

	private List<MultiChannelDemo2User> _activeUsers = new List<MultiChannelDemo2User>(16);

	private Texture2D _falloffTexture;

	public int NumChannels
	{
		get
		{
			return _numChannels;
		}
	}

	private void Start()
	{
		UnityEngine.Random.seed = 19092529 + _seed;
		_speakerPositions = new Vector2[_numChannels];
		UpdateSpeakerPositions();
		_falloffTexture = new Texture2D(128, 1, TextureFormat.ARGB32, false);
		_falloffTexture.filterMode = FilterMode.Bilinear;
		_falloffTexture.wrapMode = TextureWrapMode.Clamp;
		UpdateFalloffTexture();
	}

	private void UpdateFalloffTexture()
	{
		for (int i = 0; i < _falloffTexture.width; i++)
		{
			float d = (float)i / (float)(_falloffTexture.width - 1);
			float level = GetLevel(d);
			_falloffTexture.SetPixel(i, 1, Color.white * level);
		}
		_falloffTexture.Apply(false, false);
	}

	private void Update()
	{
		UpdateFalloffTexture();
	}

	public void DrawFalloff(Vector2 position)
	{
		_material.mainTexture = _falloffTexture;
		_material.SetPass(0);
		Matrix4x4 mat = Matrix4x4.TRS(position, Quaternion.identity, Vector3.one);
		GL.PushMatrix();
		GL.LoadPixelMatrix();
		GL.MultMatrix(mat);
		GL.Begin(4);
		int num = 36;
		float num2 = 0f;
		float num3 = (float)Math.PI * 2f / (float)num;
		for (int i = 0; i < num; i++)
		{
			float num4 = Mathf.Sin(num2);
			float num5 = Mathf.Cos(num2);
			num4 *= (float)Screen.width;
			num5 *= (float)Screen.height;
			num5 *= 1.777f;
			float z = 0.5f;
			GL.TexCoord2(0f, 0f);
			GL.Vertex3(0f, 0f, z);
			GL.TexCoord2(1f, 0f);
			GL.Vertex3(num4, num5, z);
			num2 += num3;
			num4 = Mathf.Sin(num2);
			num5 = Mathf.Cos(num2);
			num4 *= (float)Screen.width;
			num5 *= (float)Screen.height;
			num5 *= 1.777f;
			GL.TexCoord2(1f, 0f);
			GL.Vertex3(num4, num5, z);
		}
		GL.End();
		GL.PopMatrix();
	}

	public float GetLevel(float d)
	{
		return 1f - Mathf.Clamp01(d * _falloff);
	}

	public void UpdateAudioMatrix(Vector2 userPosition, ref float[] values)
	{
		float num = 0f;
		for (int i = 0; i < values.Length; i++)
		{
			Vector2 a = _speakerPositions[i];
			a.x /= Screen.width;
			a.y /= Screen.height;
			values[i] = 1f - Mathf.Clamp01(Vector2.Distance(a, userPosition) * _falloff);
			num += values[i];
		}
		if (_normalise && num > 0f)
		{
			for (int j = 0; j < values.Length; j++)
			{
				values[j] /= num;
			}
		}
	}

	private void UpdateSpeakerPositions()
	{
		if (_seed == 0)
		{
			for (int i = 0; i < _speakerPositions.Length; i++)
			{
				_speakerPositions[i] = new Vector2(_speaker.width / 2 + i * (Screen.width - _speaker.width) / _speakerPositions.Length, Screen.height / 2);
			}
		}
		else
		{
			for (int j = 0; j < _speakerPositions.Length; j++)
			{
				_speakerPositions[j] = new Vector2(UnityEngine.Random.Range(_speaker.width / 2, Screen.width - _speaker.width / 2), UnityEngine.Random.Range(_speaker.height / 2, Screen.height - _speaker.height / 2));
			}
		}
	}

	private void CreateUser()
	{
		GameObject gameObject = new GameObject("User" + _totalUserCount++);
		MultiChannelDemo2User multiChannelDemo2User = gameObject.AddComponent<MultiChannelDemo2User>();
		multiChannelDemo2User.name = gameObject.name;
		multiChannelDemo2User._guiSkin = _guiSkin;
		multiChannelDemo2User._parent = this;
		_activeUsers.Add(multiChannelDemo2User);
	}

	private void OnGUI()
	{
		GUI.skin = _guiSkin;
		for (int i = 0; i < _speakerPositions.Length; i++)
		{
			Rect position = new Rect(_speakerPositions[i].x - (float)(_speaker.width / 2), _speakerPositions[i].y - (float)(_speaker.height / 2), _speaker.width, _speaker.height);
			GUI.DrawTexture(position, _speaker);
			position.width = 16f;
			position.y -= _speaker.height;
			position.x += (float)(_speaker.width / 2) - position.width / 2f;
			GUI.Label(position, i.ToString());
		}
		GUILayout.BeginVertical("box");
		if (GUILayout.Button("Create User"))
		{
			CreateUser();
		}
		GUILayout.BeginHorizontal();
		GUILayout.Label("Speaker Layout:");
		if (GUILayout.Button("Linear"))
		{
			_seed = 0;
			UpdateSpeakerPositions();
		}
		if (GUILayout.Button("Random"))
		{
			_seed++;
			UpdateSpeakerPositions();
		}
		GUILayout.EndHorizontal();
		_normalise = GUILayout.Toggle(_normalise, "Normalise");
		GUILayout.BeginHorizontal();
		GUILayout.Label("Falloff");
		_falloff = GUILayout.HorizontalSlider(_falloff, 1f, 20f);
		GUILayout.Label(_falloff.ToString("F1"));
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
	}
}
