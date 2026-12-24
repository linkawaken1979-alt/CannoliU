using System;
using System.Collections;
using UnityEngine;

[AddComponentMenu("AVPro QuickTime/Manager (required)")]
public class AVProQuickTimeManager : MonoBehaviour
{
	public enum ConversionMethod
	{
		Unknown = 0,
		Unity4 = 1,
		Unity35_OpenGL = 2,
		Unity34_OpenGL = 3,
		UnityScript = 4
	}

	private static AVProQuickTimeManager _instance;

	public Shader _shaderBGRA;

	public Shader _shaderYUV2;

	public Shader _shaderYUV2_709;

	public Shader _shaderCopy;

	public Shader _shaderHap_YCoCg;

	private bool _isInitialised;

	private ConversionMethod _conversionMethod;

	public static AVProQuickTimeManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = (AVProQuickTimeManager)UnityEngine.Object.FindObjectOfType(typeof(AVProQuickTimeManager));
				if (_instance == null)
				{
					Debug.LogError("AVProQuickTimeManager component required");
					return null;
				}
				if (!_instance._isInitialised)
				{
					_instance.Init();
				}
			}
			return _instance;
		}
	}

	public ConversionMethod TextureConversionMethod
	{
		get
		{
			return _conversionMethod;
		}
	}

	private void Start()
	{
		if (!_isInitialised)
		{
			_instance = this;
			Init();
		}
	}

	private void OnDestroy()
	{
		Deinit();
	}

	protected bool Init()
	{
		try
		{
			if (!AVProQuickTimePlugin.Init())
			{
				Debug.LogError("[AVProQuickTime] failed to initialise.");
				base.enabled = false;
				Deinit();
				return false;
			}
		}
		catch (DllNotFoundException ex)
		{
			Debug.Log("[AVProQuickTime] Unity couldn't find the DLL, did you move the 'Plugins' folder to the root of your project?");
			throw ex;
		}
		GetConversionMethod();
		SetUnityFeatures();
		_isInitialised = true;
		return _isInitialised;
	}

	private void GetConversionMethod()
	{
		bool flag = false;
		_conversionMethod = ConversionMethod.UnityScript;
		_conversionMethod = ConversionMethod.Unity4;
		if (SystemInfo.graphicsDeviceVersion.StartsWith("Direct3D 11"))
		{
			flag = true;
		}
		if (flag)
		{
			Shader.DisableKeyword("SWAP_RED_BLUE_OFF");
			Shader.EnableKeyword("SWAP_RED_BLUE_ON");
		}
		else
		{
			Shader.DisableKeyword("SWAP_RED_BLUE_ON");
			Shader.EnableKeyword("SWAP_RED_BLUE_OFF");
		}
	}

	private void SetUnityFeatures()
	{
		bool supportsExternalTextures = false;
		bool supportsUnity35OpenGLTextures = false;
		AVProQuickTimePlugin.SetUnityFeatures(supportsExternalTextures, supportsUnity35OpenGLTextures);
	}

	private void Update()
	{
		GL.IssuePluginEvent(262406144);
	}

	private IEnumerator FinalRenderCapture()
	{
		while (Application.isPlaying)
		{
			yield return new WaitForEndOfFrame();
			GL.IssuePluginEvent(262406144);
		}
	}

	public void Deinit()
	{
		AVProQuickTimeMovie[] array = (AVProQuickTimeMovie[])UnityEngine.Object.FindObjectsOfType(typeof(AVProQuickTimeMovie));
		if (array != null && array.Length > 0)
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i].UnloadMovie();
			}
		}
		_instance = null;
		_isInitialised = false;
		AVProQuickTimePlugin.Deinit();
	}

	public Shader GetPixelConversionShader(AVProQuickTimePlugin.PixelFormat format, bool yuvHD)
	{
		Shader result = null;
		switch (format)
		{
		case AVProQuickTimePlugin.PixelFormat.RGBA32:
			result = _shaderBGRA;
			break;
		case AVProQuickTimePlugin.PixelFormat.YCbCr:
			result = _shaderYUV2;
			if (yuvHD)
			{
				result = _shaderYUV2_709;
			}
			break;
		case AVProQuickTimePlugin.PixelFormat.Hap_RGB:
			result = _shaderCopy;
			break;
		case AVProQuickTimePlugin.PixelFormat.Hap_RGBA:
			result = _shaderCopy;
			break;
		case AVProQuickTimePlugin.PixelFormat.Hap_RGB_HQ:
			result = _shaderHap_YCoCg;
			break;
		default:
			Debug.LogError("[AVProQuickTime] Unknown video format '" + format);
			break;
		}
		return result;
	}
}
