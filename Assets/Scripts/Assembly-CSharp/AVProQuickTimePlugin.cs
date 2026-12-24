using System;
using System.Runtime.InteropServices;

public class AVProQuickTimePlugin
{
	public enum MovieSource
	{
		LocalFile = 0,
		URL = 1,
		Memory = 2
	}

	public enum PlaybackState
	{
		Unknown = 0,
		Loading = 1,
		Loaded = 2,
		Playing = 3,
		Stopped = 4
	}

	public enum PixelFormat
	{
		Unknown = 0,
		RGBA32 = 1,
		YCbCr = 2,
		Hap_RGB = 3,
		Hap_RGB_HQ = 4,
		Hap_RGBA = 5
	}

	public enum PluginEvent
	{
		UpdateAllTextures = 0
	}

	public const int PluginID = 262406144;

	[DllImport("AVProQuickTime")]
	public static extern bool IsQuickTimeInstalled();

	[DllImport("AVProQuickTime")]
	public static extern bool Init();

	[DllImport("AVProQuickTime")]
	public static extern void Deinit();

	[DllImport("AVProQuickTime")]
	public static extern float GetPluginVersion();

	[DllImport("AVProQuickTime")]
	public static extern void SetUnityFeatures(bool supportsExternalTextures, bool supportsUnity35OpenGLTextures);

	[DllImport("AVProQuickTime")]
	public static extern int GetInstanceHandle();

	[DllImport("AVProQuickTime")]
	public static extern void FreeInstanceHandle(int handle);

	[DllImport("AVProQuickTime")]
	public static extern bool LoadMovieFromFile(int handle, IntPtr filename, bool loop, bool isYUV);

	[DllImport("AVProQuickTime")]
	public static extern bool LoadMovieFromURL(int handle, [MarshalAs(UnmanagedType.LPStr)] string filenameURL, bool loop, bool isYUV);

	[DllImport("AVProQuickTime")]
	public static extern bool LoadMovieFromMemory(int handle, IntPtr buffer, uint bufferSize, bool loop, bool isYUV);

	[DllImport("AVProQuickTime")]
	public static extern bool IsMovieLoadable(int handle);

	[DllImport("AVProQuickTime")]
	public static extern bool IsMoviePlayable(int handle);

	[DllImport("AVProQuickTime")]
	public static extern bool IsMoviePropertiesLoaded(int handle);

	[DllImport("AVProQuickTime")]
	public static extern bool LoadMovieProperties(int handle);

	[DllImport("AVProQuickTime")]
	public static extern float GetLoadedFraction(int handle);

	[DllImport("AVProQuickTime")]
	public static extern void Play(int handle);

	[DllImport("AVProQuickTime")]
	public static extern void Stop(int handle);

	[DllImport("AVProQuickTime")]
	public static extern bool SeekToNextFrame(int handle);

	[DllImport("AVProQuickTime")]
	public static extern bool SeekToPreviousFrame(int handle);

	[DllImport("AVProQuickTime")]
	public static extern void SeekUnit(int handle, float position);

	[DllImport("AVProQuickTime")]
	public static extern void SeekSeconds(int handle, float position);

	[DllImport("AVProQuickTime")]
	public static extern void SeekFrame(int handle, uint frame);

	[DllImport("AVProQuickTime")]
	public static extern void SetVolume(int handle, float volume);

	[DllImport("AVProQuickTime")]
	public static extern void SetAudioBalance(int handle, float volume);

	[DllImport("AVProQuickTime")]
	public static extern void SetPlaybackRate(int handle, float rate);

	[DllImport("AVProQuickTime")]
	public static extern void SetLooping(int handle, bool loop);

	[DllImport("AVProQuickTime")]
	public static extern void Update(int handle);

	[DllImport("AVProQuickTime")]
	public static extern void SetActive(int handle, bool active);

	[DllImport("AVProQuickTime")]
	public static extern int GetWidth(int handle);

	[DllImport("AVProQuickTime")]
	public static extern int GetHeight(int handle);

	[DllImport("AVProQuickTime")]
	public static extern int GetFramePixelFormat(int handle);

	[DllImport("AVProQuickTime")]
	public static extern float GetDurationSeconds(int handle);

	[DllImport("AVProQuickTime")]
	public static extern float GetFrameRate(int handle);

	[DllImport("AVProQuickTime")]
	public static extern float GetFrameCount(int handle);

	[DllImport("AVProQuickTime")]
	public static extern float GetCurrentPositionSeconds(int handle);

	[DllImport("AVProQuickTime")]
	public static extern uint GetCurrentFrame(int handle);

	[DllImport("AVProQuickTime")]
	public static extern float GetCurrentPosition(int handle);

	[DllImport("AVProQuickTime")]
	public static extern float GetNextPosition(int handle);

	[DllImport("AVProQuickTime")]
	public static extern float GetPlaybackRate(int handle);

	[DllImport("AVProQuickTime")]
	public static extern bool IsFinishedPlaying(int handle);

	[DllImport("AVProQuickTime")]
	public static extern uint GetNumFramesDrawn(int handle);

	[DllImport("AVProQuickTime")]
	public static extern int GetLastFrameUploaded(int handle);

	[DllImport("AVProQuickTime")]
	public static extern int GetFrameUploadCount(int handle);

	[DllImport("AVProQuickTime")]
	public static extern bool GetFramePixelsRGBA32(int handle, IntPtr data, int bufferWidth, int bufferHeight, ref int frameNumber);

	[DllImport("AVProQuickTime")]
	public static extern bool GetFramePixelsYUV2(int handle, IntPtr data, int bufferWidth, int bufferHeight, ref int frameNumber);

	[DllImport("AVProQuickTime")]
	public static extern bool UpdateTextureGL(int handle, int textureID);

	[DllImport("AVProQuickTime")]
	public static extern bool SetTexturePointer(int handle, IntPtr data);

	[DllImport("AVProQuickTime")]
	public static extern IntPtr GetTexturePointer(int handle);
}
