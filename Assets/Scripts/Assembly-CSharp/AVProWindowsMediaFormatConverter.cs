using System;
using UnityEngine;

public class AVProWindowsMediaFormatConverter : IDisposable
{
	private int _movieHandle;

	private Texture2D _rawTexture;

	private bool _isExternalTexture;

	private RenderTexture _finalTexture;

	private Texture _outputTexture;

	private Material _conversionMaterial;

	private int _usedTextureWidth;

	private int _usedTextureHeight;

	private Vector4 _uv;

	private int _lastFrameUploaded = -1;

	private int _width;

	private int _height;

	private bool _flipX;

	private bool _flipY;

	private AVProWindowsMediaPlugin.VideoFrameFormat _sourceVideoFormat;

	private bool _useBT709;

	private bool _requiresTextureCrop;

	private bool _requiresConversion;

	public bool RequiresConversion
	{
		get
		{
			return _requiresTextureCrop;
		}
	}

	public Texture OutputTexture
	{
		get
		{
			return _outputTexture;
		}
	}

	public int DisplayFrame
	{
		get
		{
			return _lastFrameUploaded;
		}
	}

	public bool ValidPicture { get; private set; }

	public void Reset()
	{
		ValidPicture = false;
		_lastFrameUploaded = -1;
	}

	public Material GetConversionMaterial()
	{
		if (!_requiresConversion)
		{
			return _conversionMaterial;
		}
		return null;
	}

	public bool Build(int movieHandle, int width, int height, AVProWindowsMediaPlugin.VideoFrameFormat format, bool useBT709, bool flipX, bool flipY)
	{
		Reset();
		_outputTexture = null;
		_movieHandle = movieHandle;
		_width = width;
		_height = height;
		_sourceVideoFormat = format;
		_flipX = flipX;
		_flipY = flipY;
		_useBT709 = useBT709;
		if (AVProWindowsMediaManager.Instance._useExternalTextures)
		{
			CreateExternalTexture();
		}
		else
		{
			CreateTexture();
		}
		if (_rawTexture != null)
		{
			_requiresConversion = false;
			_requiresTextureCrop = _usedTextureWidth != _rawTexture.width || _usedTextureHeight != _rawTexture.height;
			if (_requiresTextureCrop)
			{
				CreateUVs(_flipX, _flipY);
				_requiresConversion = true;
			}
			if (!_isExternalTexture)
			{
				AVProWindowsMediaPlugin.SetTexturePointer(_movieHandle, _rawTexture.GetNativeTexturePtr());
			}
			if (!_requiresConversion)
			{
				bool flag = SystemInfo.graphicsDeviceVersion.StartsWith("Direct3D 11");
				if (_flipX || _flipY)
				{
					_requiresConversion = true;
				}
				else if (_sourceVideoFormat == AVProWindowsMediaPlugin.VideoFrameFormat.RAW_BGRA32 && flag)
				{
					_requiresConversion = true;
				}
				else if (_sourceVideoFormat != AVProWindowsMediaPlugin.VideoFrameFormat.Hap_RGB && _sourceVideoFormat != AVProWindowsMediaPlugin.VideoFrameFormat.Hap_RGBA && _sourceVideoFormat != AVProWindowsMediaPlugin.VideoFrameFormat.RAW_BGRA32)
				{
					_requiresConversion = true;
				}
			}
			if (_requiresConversion)
			{
				if (CreateMaterial())
				{
					CreateRenderTexture();
					_outputTexture = _finalTexture;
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
					if (_sourceVideoFormat != AVProWindowsMediaPlugin.VideoFrameFormat.RAW_BGRA32)
					{
						_conversionMaterial.SetFloat("_TextureWidth", _finalTexture.width);
					}
				}
			}
			else
			{
				if (_sourceVideoFormat != AVProWindowsMediaPlugin.VideoFrameFormat.RAW_BGRA32 && _sourceVideoFormat != AVProWindowsMediaPlugin.VideoFrameFormat.Hap_RGB && _sourceVideoFormat != AVProWindowsMediaPlugin.VideoFrameFormat.Hap_RGBA)
				{
					CreateMaterial();
					_conversionMaterial.SetFloat("_TextureWidth", _width);
					_rawTexture.filterMode = FilterMode.Point;
				}
				else
				{
					_rawTexture.filterMode = FilterMode.Bilinear;
				}
				_outputTexture = _rawTexture;
			}
		}
		return _outputTexture != null;
	}

	public bool Update()
	{
		bool flag = UpdateTexture();
		if (_requiresConversion)
		{
			if (flag)
			{
				DoFormatConversion();
			}
			else if (_finalTexture != null && !_finalTexture.IsCreated())
			{
				Reset();
			}
		}
		else if (flag)
		{
			ValidPicture = true;
		}
		return flag;
	}

	private bool UpdateTexture()
	{
		bool result = false;
		int lastFrameUploaded = AVProWindowsMediaPlugin.GetLastFrameUploaded(_movieHandle);
		if (_lastFrameUploaded != lastFrameUploaded)
		{
			_lastFrameUploaded = lastFrameUploaded;
			result = true;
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
		_outputTexture = null;
		if (_finalTexture != null)
		{
			RenderTexture.ReleaseTemporary(_finalTexture);
			_finalTexture = null;
		}
		if (_rawTexture != null)
		{
			if (!_isExternalTexture)
			{
				UnityEngine.Object.Destroy(_rawTexture);
			}
			_rawTexture = null;
		}
	}

	private bool CreateMaterial()
	{
		Shader pixelConversionShader = AVProWindowsMediaManager.Instance.GetPixelConversionShader(_sourceVideoFormat, _useBT709);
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
				_conversionMaterial.name = "AVProWindowsMedia-Material";
			}
		}
		return _conversionMaterial != null;
	}

	private void CreateExternalTexture()
	{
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
		case AVProWindowsMediaPlugin.VideoFrameFormat.RAW_BGRA32:
			textureFormat = TextureFormat.RGBA32;
			if (!SystemInfo.graphicsDeviceVersion.StartsWith("Direct3D 11"))
			{
			}
			break;
		case AVProWindowsMediaPlugin.VideoFrameFormat.Hap_RGBA:
		case AVProWindowsMediaPlugin.VideoFrameFormat.Hap_RGB_HQ:
			textureFormat = TextureFormat.DXT5;
			break;
		case AVProWindowsMediaPlugin.VideoFrameFormat.Hap_RGB:
			textureFormat = TextureFormat.DXT1;
			break;
		case AVProWindowsMediaPlugin.VideoFrameFormat.YUV_422_YUY2:
		case AVProWindowsMediaPlugin.VideoFrameFormat.YUV_422_UYVY:
		case AVProWindowsMediaPlugin.VideoFrameFormat.YUV_422_YVYU:
		case AVProWindowsMediaPlugin.VideoFrameFormat.YUV_422_HDYC:
		case AVProWindowsMediaPlugin.VideoFrameFormat.YUV_420_NV12:
			textureFormat = TextureFormat.RGBA32;
			if (SystemInfo.graphicsDeviceVersion.StartsWith("Direct3D 11"))
			{
			}
			_usedTextureWidth /= 2;
			num = _usedTextureWidth;
			break;
		}
		if (SystemInfo.npotSupport == NPOTSupport.None && (!Mathf.IsPowerOfTwo(_width) || !Mathf.IsPowerOfTwo(_height)))
		{
			num = Mathf.NextPowerOfTwo(num);
			num2 = Mathf.NextPowerOfTwo(num2);
		}
		if (_rawTexture != null && (_rawTexture.width != num || _rawTexture.height != num2 || _rawTexture.format != textureFormat))
		{
			UnityEngine.Object.Destroy(_rawTexture);
			_rawTexture = null;
		}
		if (_rawTexture == null)
		{
			bool linear = true;
			if (!_requiresConversion && (_sourceVideoFormat == AVProWindowsMediaPlugin.VideoFrameFormat.Hap_RGBA || _sourceVideoFormat == AVProWindowsMediaPlugin.VideoFrameFormat.Hap_RGB || _sourceVideoFormat == AVProWindowsMediaPlugin.VideoFrameFormat.RAW_BGRA32))
			{
				linear = false;
			}
			_rawTexture = new Texture2D(num, num2, textureFormat, false, linear);
			_rawTexture.wrapMode = TextureWrapMode.Clamp;
			_rawTexture.filterMode = FilterMode.Point;
			_rawTexture.name = "AVProWindowsMedia-RawTexture";
			_rawTexture.Apply(false, true);
			_isExternalTexture = false;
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
			_finalTexture = RenderTexture.GetTemporary(_width, _height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
			_finalTexture.wrapMode = TextureWrapMode.Clamp;
			_finalTexture.filterMode = FilterMode.Bilinear;
			_finalTexture.useMipMap = false;
			_finalTexture.name = "AVProWindowsMedia-FinalTexture";
			_finalTexture.Create();
		}
	}

	private void DoFormatConversion()
	{
		if (!(_finalTexture == null))
		{
			_finalTexture.DiscardContents();
			RenderTexture active = RenderTexture.active;
			if (!_requiresTextureCrop)
			{
				Graphics.Blit(_rawTexture, _finalTexture, _conversionMaterial, 0);
			}
			else
			{
				RenderTexture.active = _finalTexture;
				_conversionMaterial.SetPass(0);
				GL.PushMatrix();
				GL.LoadOrtho();
				DrawQuad(_uv);
				GL.PopMatrix();
			}
			RenderTexture.active = active;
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
