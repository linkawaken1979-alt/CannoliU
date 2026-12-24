using System;
using System.Collections;
using UnityEngine;

[AddComponentMenu("AVPro Windows Media/Manager (required)")]
public class AVProWindowsMediaManager : MonoBehaviour
{
	private static AVProWindowsMediaManager _instance;

	public Shader _shaderBGRA32;

	public Shader _shaderYUY2;

	public Shader _shaderYUY2_709;

	public Shader _shaderUYVY;

	public Shader _shaderYVYU;

	public Shader _shaderHDYC;

	public Shader _shaderNV12;

	public Shader _shaderCopy;

	public Shader _shaderHap_YCoCg;

	private bool _isInitialised;

	[HideInInspector]
	public bool _useExternalTextures;

	public static AVProWindowsMediaManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = (AVProWindowsMediaManager)UnityEngine.Object.FindObjectOfType(typeof(AVProWindowsMediaManager));
				if (_instance == null)
				{
					Debug.LogError("AVProWindowsMediaManager component required");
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

	private void Awake()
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
			if (!AVProWindowsMediaPlugin.Init())
			{
				Debug.LogError("[AVProWindowsMedia] failed to initialise.");
				base.enabled = false;
				Deinit();
				return false;
			}
		}
		catch (DllNotFoundException ex)
		{
			Debug.Log("[AVProWindowsMedia] Unity couldn't find the DLL, did you move the 'Plugins' folder to the root of your project?");
			throw ex;
		}
		GetConversionMethod();
		SetUnityFeatures();
		_isInitialised = true;
		return _isInitialised;
	}

	private void SetUnityFeatures()
	{
		AVProWindowsMediaPlugin.SetUnityFeatures(_useExternalTextures);
	}

	private void GetConversionMethod()
	{
		bool flag = false;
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
		Shader.DisableKeyword("AVPRO_GAMMACORRECTION");
		Shader.EnableKeyword("AVPRO_GAMMACORRECTION_OFF");
		if (QualitySettings.activeColorSpace == ColorSpace.Linear)
		{
			Shader.DisableKeyword("AVPRO_GAMMACORRECTION_OFF");
			Shader.EnableKeyword("AVPRO_GAMMACORRECTION");
		}
	}

	private IEnumerator FinalRenderCapture()
	{
		while (Application.isPlaying)
		{
			GL.IssuePluginEvent(262209536);
			yield return new WaitForEndOfFrame();
		}
	}

	private void Update()
	{
		GL.IssuePluginEvent(262209536);
	}

	public void Deinit()
	{
		AVProWindowsMediaMovie[] array = (AVProWindowsMediaMovie[])UnityEngine.Object.FindObjectsOfType(typeof(AVProWindowsMediaMovie));
		if (array != null && array.Length > 0)
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i].UnloadMovie();
			}
		}
		_instance = null;
		_isInitialised = false;
		AVProWindowsMediaPlugin.Deinit();
	}

	public Shader GetPixelConversionShader(AVProWindowsMediaPlugin.VideoFrameFormat format, bool useBT709)
	{
		Shader result = null;
		switch (format)
		{
		case AVProWindowsMediaPlugin.VideoFrameFormat.YUV_422_YUY2:
			result = _shaderYUY2;
			if (useBT709)
			{
				result = _shaderYUY2_709;
			}
			break;
		case AVProWindowsMediaPlugin.VideoFrameFormat.YUV_422_UYVY:
			result = _shaderUYVY;
			if (useBT709)
			{
				result = _shaderHDYC;
			}
			break;
		case AVProWindowsMediaPlugin.VideoFrameFormat.YUV_422_YVYU:
			result = _shaderYVYU;
			break;
		case AVProWindowsMediaPlugin.VideoFrameFormat.YUV_422_HDYC:
			result = _shaderHDYC;
			break;
		case AVProWindowsMediaPlugin.VideoFrameFormat.YUV_420_NV12:
			result = _shaderNV12;
			break;
		case AVProWindowsMediaPlugin.VideoFrameFormat.Hap_RGB:
			result = _shaderCopy;
			break;
		case AVProWindowsMediaPlugin.VideoFrameFormat.Hap_RGBA:
			result = _shaderCopy;
			break;
		case AVProWindowsMediaPlugin.VideoFrameFormat.Hap_RGB_HQ:
			result = _shaderHap_YCoCg;
			break;
		case AVProWindowsMediaPlugin.VideoFrameFormat.RAW_BGRA32:
			result = _shaderBGRA32;
			break;
		default:
			Debug.LogError("[AVProWindowsMedia] Unknown pixel format '" + format);
			break;
		}
		return result;
	}
}
