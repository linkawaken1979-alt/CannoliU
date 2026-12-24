using System;
using UnityEngine;

public class AVProQuickTimeFormatConverter : IDisposable
{
	private int _movieHandle;

	private Texture2D _rawTexture;

	private RenderTexture _finalTexture;

	private Material _conversionMaterial;

	private int _usedTextureWidth;

	private int _usedTextureHeight;

	private Vector4 _uv;

	private int _lastFrameUploaded;

	private int _frameUploadCount;

	private int _lastFrameDisplayed;

	private int _frameDisplayCount;

	private int _width;

	private int _height;

	private bool _flipX;

	private bool _flipY;

	private AVProQuickTimePlugin.PixelFormat _sourceVideoFormat;

	private bool _requiresTextureCrop;

	public Texture OutputTexture
	{
		get
		{
			return _finalTexture;
		}
	}

	public int DisplayFrame
	{
		get
		{
			return _lastFrameDisplayed;
		}
	}

	public int DisplayFrameCount
	{
		get
		{
			return _frameDisplayCount;
		}
	}

	public bool ValidPicture { get; private set; }

	public void Reset()
	{
		ValidPicture = false;
		_lastFrameUploaded = 0;
		_frameUploadCount = 0;
		_lastFrameDisplayed = 0;
		_frameDisplayCount = 0;
	}

	public bool Build(int movieHandle, int width, int height, AVProQuickTimePlugin.PixelFormat format, bool yuvHD, bool flipX, bool flipY)
	{
		Reset();
		_movieHandle = movieHandle;
		_width = width;
		_height = height;
		_sourceVideoFormat = format;
		_flipX = flipX;
		_flipY = flipY;
		if (CreateMaterial(yuvHD))
		{
			CreateTexture();
			if (_rawTexture != null)
			{
				_requiresTextureCrop = _usedTextureWidth != _rawTexture.width || _usedTextureHeight != _rawTexture.height;
				if (_requiresTextureCrop)
				{
					CreateUVs(_flipX, _flipY);
				}
				switch (AVProQuickTimeManager.Instance.TextureConversionMethod)
				{
				case AVProQuickTimeManager.ConversionMethod.Unity4:
					AVProQuickTimePlugin.SetTexturePointer(_movieHandle, _rawTexture.GetNativeTexturePtr());
					break;
				}
				CreateRenderTexture();
				_conversionMaterial.mainTexture = _rawTexture;
				if (!_requiresTextureCrop)
				{
					if (_flipX)
					{
						_conversionMaterial.mainTextureScale = new Vector2(-1f, _conversionMaterial.mainTextureScale.y);
						_conversionMaterial.mainTextureOffset = new Vector2(1f, _conversionMaterial.mainTextureOffset.y);
					}
					if (_flipY)
					{
						_conversionMaterial.mainTextureScale = new Vector2(_conversionMaterial.mainTextureScale.x, -1f);
						_conversionMaterial.mainTextureOffset = new Vector2(_conversionMaterial.mainTextureOffset.x, 1f);
					}
				}
				if (_sourceVideoFormat == AVProQuickTimePlugin.PixelFormat.YCbCr)
				{
					_conversionMaterial.SetFloat("_TextureWidth", _finalTexture.width);
				}
			}
		}
		return _conversionMaterial != null;
	}

	public bool Update()
	{
		bool flag = UpdateTexture();
		if (flag)
		{
			DoFormatConversion();
		}
		return flag;
	}

	private bool UpdateTexture()
	{
		bool result = false;
		AVProQuickTimeManager.ConversionMethod textureConversionMethod = AVProQuickTimeManager.Instance.TextureConversionMethod;
		if (textureConversionMethod == AVProQuickTimeManager.ConversionMethod.Unity4 || textureConversionMethod == AVProQuickTimeManager.ConversionMethod.Unity35_OpenGL)
		{
			int frameUploadCount = AVProQuickTimePlugin.GetFrameUploadCount(_movieHandle);
			if (_frameUploadCount != frameUploadCount)
			{
				_lastFrameUploaded = AVProQuickTimePlugin.GetLastFrameUploaded(_movieHandle);
				_frameUploadCount = frameUploadCount;
				result = true;
			}
			return true;
		}
		return result;
	}

	public void Dispose()
	{
		ValidPicture = false;
		_width = (_height = 0);
		if (_conversionMaterial != null)
		{
			_conversionMaterial.mainTexture = null;
			UnityEngine.Object.Destroy(_conversionMaterial);
			_conversionMaterial = null;
		}
		if (_finalTexture != null)
		{
			RenderTexture.ReleaseTemporary(_finalTexture);
			_finalTexture = null;
		}
		if (_rawTexture != null)
		{
			UnityEngine.Object.Destroy(_rawTexture);
			_rawTexture = null;
		}
	}

	private bool CreateMaterial(bool yuvHD)
	{
		Shader pixelConversionShader = AVProQuickTimeManager.Instance.GetPixelConversionShader(_sourceVideoFormat, yuvHD);
		if ((bool)pixelConversionShader)
		{
			if (_conversionMaterial != null && _conversionMaterial.shader != pixelConversionShader)
			{
				UnityEngine.Object.Destroy(_conversionMaterial);
				_conversionMaterial = null;
			}
			if (_conversionMaterial == null)
			{
				_conversionMaterial = new Material(pixelConversionShader);
				_conversionMaterial.name = "AVProQuickTime-Material";
			}
		}
		return _conversionMaterial != null;
	}

	private void CreateTexture()
	{
		_usedTextureWidth = _width;
		_usedTextureHeight = _height;
		int num = _usedTextureWidth;
		int num2 = _usedTextureHeight;
		TextureFormat textureFormat = TextureFormat.RGBA32;
		switch (_sourceVideoFormat)
		{
		case AVProQuickTimePlugin.PixelFormat.Hap_RGB_HQ:
		case AVProQuickTimePlugin.PixelFormat.Hap_RGBA:
			textureFormat = TextureFormat.DXT5;
			break;
		case AVProQuickTimePlugin.PixelFormat.Hap_RGB:
			textureFormat = TextureFormat.DXT1;
			break;
		case AVProQuickTimePlugin.PixelFormat.YCbCr:
			textureFormat = TextureFormat.RGBA32;
			_usedTextureWidth /= 2;
			num = _usedTextureWidth;
			break;
		}
		bool flag = true;
		if (SystemInfo.npotSupport == NPOTSupport.None && (!Mathf.IsPowerOfTwo(_width) || !Mathf.IsPowerOfTwo(_height)))
		{
			num = Mathf.NextPowerOfTwo(num);
			num2 = Mathf.NextPowerOfTwo(num2);
		}
		if (_rawTexture != null && (_rawTexture.width != num || _rawTexture.height < num2 || _rawTexture.format != textureFormat))
		{
			UnityEngine.Object.Destroy(_rawTexture);
			_rawTexture = null;
		}
		if (_rawTexture == null)
		{
			_rawTexture = new Texture2D(num, num2, textureFormat, false);
			_rawTexture.wrapMode = TextureWrapMode.Clamp;
			_rawTexture.filterMode = FilterMode.Point;
			_rawTexture.name = "AVProQuickTime-RawTexture";
			bool makeNoLongerReadable = true;
			_rawTexture.Apply(false, makeNoLongerReadable);
		}
	}

	private void CreateRenderTexture()
	{
		if (_finalTexture != null && (_finalTexture.width != _width || _finalTexture.height != _height))
		{
			RenderTexture.ReleaseTemporary(_finalTexture);
			_finalTexture = null;
		}
		if (_finalTexture == null)
		{
			ValidPicture = false;
			_finalTexture = RenderTexture.GetTemporary(_width, _height, 0, RenderTextureFormat.ARGB32);
			_finalTexture.wrapMode = TextureWrapMode.Clamp;
			_finalTexture.filterMode = FilterMode.Bilinear;
			_finalTexture.useMipMap = false;
			_finalTexture.name = "AVProQuickTime-FinalTexture";
			_finalTexture.Create();
		}
	}

	private void DoFormatConversion()
	{
		if (!(_finalTexture == null))
		{
			_finalTexture.DiscardContents();
			if (!_requiresTextureCrop)
			{
				Graphics.Blit(_rawTexture, _finalTexture, _conversionMaterial, 0);
			}
			else
			{
				RenderTexture active = RenderTexture.active;
				RenderTexture.active = _finalTexture;
				_conversionMaterial.SetPass(0);
				GL.PushMatrix();
				GL.LoadOrtho();
				DrawQuad(_uv);
				GL.PopMatrix();
				RenderTexture.active = active;
			}
			_lastFrameDisplayed = _lastFrameUploaded;
			_frameDisplayCount = _frameUploadCount;
			ValidPicture = true;
		}
	}

	private void CreateUVs(bool invertX, bool invertY)
	{
		float num;
		float num2;
		if (invertX)
		{
			num = 1f;
			num2 = 0f;
		}
		else
		{
			num = 0f;
			num2 = 1f;
		}
		float num3;
		float num4;
		if (invertY)
		{
			num3 = 1f;
			num4 = 0f;
		}
		else
		{
			num3 = 0f;
			num4 = 1f;
		}
		if (_usedTextureWidth != _rawTexture.width)
		{
			float num5 = (float)_usedTextureWidth / (float)_rawTexture.width;
			num *= num5;
			num2 *= num5;
		}
		if (_usedTextureHeight != _rawTexture.height)
		{
			float num6 = (float)_usedTextureHeight / (float)_rawTexture.height;
			num3 *= num6;
			num4 *= num6;
		}
		_uv = new Vector4(num, num3, num2, num4);
	}

	private static void DrawQuad(Vector4 uv)
	{
		GL.Begin(7);
		GL.TexCoord2(uv.x, uv.y);
		GL.Vertex3(0f, 0f, 0.1f);
		GL.TexCoord2(uv.z, uv.y);
		GL.Vertex3(1f, 0f, 0.1f);
		GL.TexCoord2(uv.z, uv.w);
		GL.Vertex3(1f, 1f, 0.1f);
		GL.TexCoord2(uv.x, uv.w);
		GL.Vertex3(0f, 1f, 0.1f);
		GL.End();
	}
}
