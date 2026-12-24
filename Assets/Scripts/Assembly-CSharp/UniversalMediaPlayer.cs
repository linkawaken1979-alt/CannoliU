using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UMP;
using UnityEngine;
using UnityEngine.Events;

public class UniversalMediaPlayer : MonoBehaviour, IMediaListener, IPathPreparedListener, IPlayerPreparedListener, IPlayerTimeChangedListener, IPlayerPositionChangedListener, IPlayerSnapshotTakenListener, IPlayerOpeningListener, IPlayerBufferingListener, IPlayerPlayingListener, IPlayerPausedListener, IPlayerStoppedListener, IPlayerEndReachedListener, IPlayerEncounteredErrorListener
{
	[Serializable]
	private class EventTextType : UnityEvent<string>
	{
	}

	[Serializable]
	private class EventFloatType : UnityEvent<float>
	{
	}

	[Serializable]
	private class EventLongType : UnityEvent<long>
	{
	}

	[Serializable]
	private class EventTextureType : UnityEvent<Texture2D>
	{
	}

	private const float DEFAULT_POSITION_CHANGED_OFFSET = 0.05f;

	[SerializeField]
	private GameObject[] _renderingObjects;

	[SerializeField]
	private string _path;

	[SerializeField]
	private bool _autoPlay;

	[SerializeField]
	private bool _loop;

	[SerializeField]
	private bool _loopSmooth;

	[SerializeField]
	private bool _mute;

	[SerializeField]
	private int _volume = 50;

	[SerializeField]
	private float _playRate = 1f;

	[SerializeField]
	private float _position;

	[SerializeField]
	private int _fixedVideoWidth = -1;

	[SerializeField]
	private int _fixedVideoHeight = -1;

	[SerializeField]
	private AudioSource[] _audioSourcesDesktop;

	[SerializeField]
	private PlayerOptions.State _hardwareDecodingDesktop = PlayerOptions.State.Default;

	[SerializeField]
	private bool _flipVerticallyDesktop = true;

	[SerializeField]
	private bool _outputToFileDesktop;

	[SerializeField]
	private bool _displayOutputDesktop;

	[SerializeField]
	private string _outputFilePathDesktop;

	[SerializeField]
	private bool _rtspOverTcpDesktop;

	[SerializeField]
	private int _fileCachingDesktop = 300;

	[SerializeField]
	private int _liveCachingDesktop = 300;

	[SerializeField]
	private int _diskCachingDesktop = 300;

	[SerializeField]
	private int _networkCachingDesktop = 300;

	[SerializeField]
	private PlayerOptions.State _hardwareDecodingAndroid = PlayerOptions.State.Default;

	[SerializeField]
	private bool _playInBackgroundAndroid;

	[SerializeField]
	private bool _rtspOverTcpAndroid;

	[SerializeField]
	private int _fileCachingAndroid = 300;

	[SerializeField]
	private int _liveCachingAndroid = 300;

	[SerializeField]
	private int _diskCachingAndroid = 300;

	[SerializeField]
	private int _networkCachingAndroid = 300;

	[SerializeField]
	private bool _videoToolboxIPhone = true;

	[SerializeField]
	private int _videoToolboxMaxFrameWidthIPhone = 4096;

	[SerializeField]
	private bool _videoToolboxAsyncIPhone;

	[SerializeField]
	private bool _videoToolboxWaitAsyncIPhone = true;

	[SerializeField]
	private bool _playInBackgroundIPhone;

	[SerializeField]
	private bool _rtspOverTcpIPhone;

	[SerializeField]
	private bool _packetBufferingIPhone = true;

	[SerializeField]
	private int _maxBufferSizeIPhone = 15728640;

	[SerializeField]
	private int _minFramesIPhone = 50000;

	[SerializeField]
	private bool _infbufIPhone;

	[SerializeField]
	private int _framedropIPhone;

	[SerializeField]
	private int _maxFpsIPhone = 31;

	[SerializeField]
	private LogLevels _logDetail;

	[SerializeField]
	private bool _useAdvanced;

	[SerializeField]
	private bool _useFixedSize;

	[SerializeField]
	private int _chosenPlatform;

	[SerializeField]
	private string _lastEventMsg = string.Empty;

	[SerializeField]
	private bool _isParsing;

	[SerializeField]
	private EventTextType _pathPreparedEvent = new EventTextType();

	[SerializeField]
	private UnityEvent _openingEvent = new UnityEvent();

	[SerializeField]
	private EventFloatType _bufferingEvent = new EventFloatType();

	[SerializeField]
	private EventTextureType _preparedEvent = new EventTextureType();

	[SerializeField]
	private UnityEvent _playingEvent = new UnityEvent();

	[SerializeField]
	private UnityEvent _pausedEvent = new UnityEvent();

	[SerializeField]
	private UnityEvent _stoppedEvent = new UnityEvent();

	[SerializeField]
	private UnityEvent _endReachedEvent = new UnityEvent();

	[SerializeField]
	private UnityEvent _encounteredErrorEvent = new UnityEvent();

	[SerializeField]
	private EventLongType _timeChangedEvent = new EventLongType();

	[SerializeField]
	private EventFloatType _positionChangedEvent = new EventFloatType();

	[SerializeField]
	private EventTextType _snapshotTakenEvent = new EventTextType();

	private MediaPlayer _mediaPlayer;

	private MediaPlayer _mediaPlayerLoop;

	private VideoHostingParser _videoHostingParser;

	private string _tmpPath = string.Empty;

	private static Dictionary<string, string> _cachedVideoPaths;

	private IEnumerator _videoPathPreparingEnum;

	private bool _isFirstEditorStateChange = true;

	public GameObject[] RenderingObjects
	{
		get
		{
			if (_mediaPlayer != null)
			{
				return _mediaPlayer.VideoOutputObjects;
			}
			return null;
		}
		set
		{
			if (_mediaPlayer != null)
			{
				_mediaPlayer.VideoOutputObjects = value;
			}
			_renderingObjects = value;
		}
	}

	public AudioSource[] AudioObjects
	{
		get
		{
			return _audioSourcesDesktop;
		}
	}

	public object PlatformPlayer
	{
		get
		{
			return (_mediaPlayer == null) ? null : _mediaPlayer.PlatformPlayer;
		}
	}

	public string Path
	{
		get
		{
			return _path;
		}
		set
		{
			_path = value;
		}
	}

	public bool AutoPlay
	{
		get
		{
			return _autoPlay;
		}
		set
		{
			_autoPlay = value;
		}
	}

	public bool Loop
	{
		get
		{
			return _loop;
		}
		set
		{
			_loop = value;
		}
	}

	public bool Mute
	{
		get
		{
			return _mediaPlayer.Mute;
		}
		set
		{
			_mediaPlayer.Mute = value;
			_mute = value;
		}
	}

	public float Volume
	{
		get
		{
			return _mediaPlayer.Volume;
		}
		set
		{
			_mediaPlayer.Volume = (int)value;
			_volume = (int)value;
		}
	}

	public float Position
	{
		get
		{
			return _mediaPlayer.Position;
		}
		set
		{
			_mediaPlayer.Position = value;
		}
	}

	public long Time
	{
		get
		{
			if (_mediaPlayer != null)
			{
				return _mediaPlayer.Time;
			}
			return -1L;
		}
		set
		{
			if (_mediaPlayer != null)
			{
				_mediaPlayer.Time = value;
			}
		}
	}

	public float PlayRate
	{
		get
		{
			return _mediaPlayer.PlaybackRate;
		}
		set
		{
			_mediaPlayer.PlaybackRate = value;
			_playRate = value;
		}
	}

	public bool AbleToPlay
	{
		get
		{
			if (_mediaPlayer != null)
			{
				return _mediaPlayer.AbleToPlay;
			}
			return false;
		}
	}

	public bool IsPlaying
	{
		get
		{
			if (_mediaPlayer != null)
			{
				return _mediaPlayer.IsPlaying;
			}
			return false;
		}
	}

	public bool IsReady
	{
		get
		{
			if (_mediaPlayer != null)
			{
				return _mediaPlayer.IsReady;
			}
			return false;
		}
	}

	public bool IsParsing
	{
		get
		{
			return _isParsing;
		}
	}

	public float FrameRate
	{
		get
		{
			if (_mediaPlayer != null)
			{
				return _mediaPlayer.FrameRate;
			}
			return 0f;
		}
	}

	public long FramesCounter
	{
		get
		{
			if (_mediaPlayer != null)
			{
				return _mediaPlayer.FramesCounter;
			}
			return 0L;
		}
	}

	public byte[] FramePixels
	{
		get
		{
			if (_mediaPlayer != null)
			{
				return _mediaPlayer.FramePixels;
			}
			return null;
		}
	}

	public long Length
	{
		get
		{
			if (_mediaPlayer != null)
			{
				return _mediaPlayer.Length;
			}
			return 0L;
		}
	}

	public int VideoWidth
	{
		get
		{
			if (_mediaPlayer != null)
			{
				return _mediaPlayer.VideoWidth;
			}
			return 0;
		}
	}

	public int VideoHeight
	{
		get
		{
			if (_mediaPlayer != null)
			{
				return _mediaPlayer.VideoHeight;
			}
			return 0;
		}
	}

	public Vector2 VideoSize
	{
		get
		{
			if (_mediaPlayer != null)
			{
				return _mediaPlayer.VideoSize;
			}
			return new Vector2(0f, 0f);
		}
	}

	public MediaTrackInfo AudioTrack
	{
		get
		{
			if (_mediaPlayer != null)
			{
				return _mediaPlayer.AudioTrack;
			}
			return null;
		}
		set
		{
			if (_mediaPlayer != null)
			{
				_mediaPlayer.AudioTrack = value;
			}
		}
	}

	public MediaTrackInfo[] AudioTracks
	{
		get
		{
			if (_mediaPlayer != null)
			{
				return _mediaPlayer.AudioTracks;
			}
			return null;
		}
	}

	public MediaTrackInfo SpuTrack
	{
		get
		{
			if (_mediaPlayer != null)
			{
				return _mediaPlayer.SpuTrack;
			}
			return null;
		}
		set
		{
			if (_mediaPlayer != null)
			{
				_mediaPlayer.SpuTrack = value;
			}
		}
	}

	public MediaTrackInfo[] SpuTracks
	{
		get
		{
			if (_mediaPlayer != null)
			{
				return _mediaPlayer.SpuTracks;
			}
			return null;
		}
	}

	public PlayerManagerEvents EventManager
	{
		get
		{
			if (_mediaPlayer != null)
			{
				return _mediaPlayer.EventManager;
			}
			return null;
		}
	}

	private void Awake()
	{
		if (UMPSettings.Instance.UseAudioSource && (_audioSourcesDesktop == null || _audioSourcesDesktop.Length <= 0))
		{
			AudioSource audioSource = base.gameObject.AddComponent<AudioSource>();
			_audioSourcesDesktop = new AudioSource[1] { audioSource };
		}
		PlayerOptions options = new PlayerOptions(null);
		switch (UMPSettings.SupportedPlatform)
		{
		case UMPSettings.Platforms.Win:
		case UMPSettings.Platforms.Mac:
		case UMPSettings.Platforms.Linux:
		{
			if (UMPSettings.EditorBitMode == UMPSettings.BitModes.x86 && _hardwareDecodingDesktop == PlayerOptions.State.Default)
			{
				_hardwareDecodingDesktop = PlayerOptions.State.Enable;
			}
			PlayerOptionsStandalone playerOptionsStandalone = new PlayerOptionsStandalone(null);
			playerOptionsStandalone.FixedVideoSize = ((!_useFixedSize) ? Vector2.zero : new Vector2(_fixedVideoWidth, _fixedVideoHeight));
			playerOptionsStandalone.AudioOutputSources = _audioSourcesDesktop;
			playerOptionsStandalone.HardwareDecoding = _hardwareDecodingDesktop;
			playerOptionsStandalone.FlipVertically = _flipVerticallyDesktop;
			playerOptionsStandalone.UseTCP = _rtspOverTcpDesktop;
			playerOptionsStandalone.FileCaching = _fileCachingDesktop;
			playerOptionsStandalone.LiveCaching = _liveCachingDesktop;
			playerOptionsStandalone.DiskCaching = _diskCachingDesktop;
			playerOptionsStandalone.NetworkCaching = _networkCachingDesktop;
			PlayerOptionsStandalone playerOptionsStandalone2 = playerOptionsStandalone;
			if (_outputToFileDesktop)
			{
				playerOptionsStandalone2.RedirectToFile(_displayOutputDesktop, _outputFilePathDesktop);
			}
			playerOptionsStandalone2.SetLogDetail(_logDetail, UnityConsoleLogging);
			options = playerOptionsStandalone2;
			break;
		}
		case UMPSettings.Platforms.Android:
		{
			PlayerOptionsAndroid playerOptionsAndroid = new PlayerOptionsAndroid(null);
			playerOptionsAndroid.FixedVideoSize = ((!_useFixedSize) ? Vector2.zero : new Vector2(_fixedVideoWidth, _fixedVideoHeight));
			playerOptionsAndroid.HardwareDecoding = _hardwareDecodingAndroid;
			playerOptionsAndroid.PlayInBackground = _playInBackgroundAndroid;
			playerOptionsAndroid.UseTCP = _rtspOverTcpAndroid;
			playerOptionsAndroid.FileCaching = _fileCachingAndroid;
			playerOptionsAndroid.LiveCaching = _liveCachingAndroid;
			playerOptionsAndroid.DiscCaching = _diskCachingAndroid;
			playerOptionsAndroid.NetworkCaching = _networkCachingAndroid;
			PlayerOptionsAndroid playerOptionsAndroid2 = playerOptionsAndroid;
			options = playerOptionsAndroid2;
			break;
		}
		case UMPSettings.Platforms.iOS:
		{
			PlayerOptionsIPhone playerOptionsIPhone = new PlayerOptionsIPhone(null);
			playerOptionsIPhone.FixedVideoSize = ((!_useFixedSize) ? Vector2.zero : new Vector2(_fixedVideoWidth, _fixedVideoHeight));
			playerOptionsIPhone.VideoToolbox = _videoToolboxIPhone;
			playerOptionsIPhone.VideoToolboxFrameWidth = _videoToolboxMaxFrameWidthIPhone;
			playerOptionsIPhone.VideoToolboxAsync = _videoToolboxAsyncIPhone;
			playerOptionsIPhone.VideoToolboxWaitAsync = _videoToolboxWaitAsyncIPhone;
			playerOptionsIPhone.PlayInBackground = _playInBackgroundIPhone;
			playerOptionsIPhone.UseTCP = _rtspOverTcpIPhone;
			playerOptionsIPhone.PacketBuffering = _packetBufferingIPhone;
			playerOptionsIPhone.MaxBufferSize = _maxBufferSizeIPhone;
			playerOptionsIPhone.MinFrames = _minFramesIPhone;
			playerOptionsIPhone.Infbuf = _infbufIPhone;
			playerOptionsIPhone.Framedrop = _framedropIPhone;
			playerOptionsIPhone.MaxFps = _maxFpsIPhone;
			PlayerOptionsIPhone playerOptionsIPhone2 = playerOptionsIPhone;
			options = playerOptionsIPhone2;
			break;
		}
		}
		_mediaPlayer = new MediaPlayer(this, _renderingObjects, options);
		if (_cachedVideoPaths == null)
		{
			_cachedVideoPaths = new Dictionary<string, string>();
		}
		_videoHostingParser = new VideoHostingParser(this);
		AddListeners();
		if (_loopSmooth)
		{
			_mediaPlayerLoop = new MediaPlayer(this, _mediaPlayer);
			_mediaPlayerLoop.VideoOutputObjects = null;
			_mediaPlayerLoop.EventManager.RemoveAllEvents();
		}
	}

	private void Start()
	{
		if (_autoPlay)
		{
			Play();
		}
	}

	public void OnDisable()
	{
		if (_mediaPlayer != null && _mediaPlayer.IsPlaying)
		{
			Stop();
		}
	}

	private void OnDestroy()
	{
		if (_mediaPlayer != null)
		{
			Release();
		}
	}

	private void OnApplicationQuit()
	{
		OnDestroy();
	}

	private void AddListeners()
	{
		if (_mediaPlayer != null && _mediaPlayer.EventManager != null)
		{
			_mediaPlayer.AddMediaListener(this);
			_mediaPlayer.EventManager.PlayerPreparedListener += OnPlayerPrepared;
			_mediaPlayer.EventManager.PlayerTimeChangedListener += OnPlayerTimeChanged;
			_mediaPlayer.EventManager.PlayerPositionChangedListener += OnPlayerPositionChanged;
			_mediaPlayer.EventManager.PlayerSnapshotTakenListener += OnPlayerSnapshotTaken;
		}
	}

	private void RemoveListeners()
	{
		if (_mediaPlayer != null)
		{
			_mediaPlayer.RemoveMediaListener(this);
			_mediaPlayer.EventManager.PlayerPreparedListener -= OnPlayerPrepared;
			_mediaPlayer.EventManager.PlayerTimeChangedListener -= OnPlayerTimeChanged;
			_mediaPlayer.EventManager.PlayerPositionChangedListener -= OnPlayerPositionChanged;
			_mediaPlayer.EventManager.PlayerSnapshotTakenListener -= OnPlayerSnapshotTaken;
		}
	}

	private IEnumerator VideoPathPreparing(string path, bool playImmediately, IPathPreparedListener listener)
	{
		if (_cachedVideoPaths.ContainsKey(path))
		{
			listener.OnPathPrepared(_cachedVideoPaths[path], playImmediately);
			yield break;
		}
		if (UMPSettings.SupportedPlatform == UMPSettings.Platforms.Android && !UMPSettings.Instance.UseAndroidNative && MediaPlayerHelper.IsAssetsFile(path))
		{
			string filePath = path.Replace("file:///", string.Empty);
			string tempFilePath = System.IO.Path.Combine(Application.temporaryCachePath, filePath);
			if (File.Exists(tempFilePath))
			{
				_cachedVideoPaths.Add(path, tempFilePath);
				listener.OnPathPrepared(tempFilePath, playImmediately);
				yield break;
			}
			WWW www = new WWW(System.IO.Path.Combine(Application.streamingAssetsPath, filePath));
			yield return www;
			if (string.IsNullOrEmpty(www.error))
			{
				File.WriteAllBytes(tempFilePath, www.bytes);
				_cachedVideoPaths.Add(path, tempFilePath);
				path = tempFilePath;
			}
			else
			{
				Debug.LogError("Can't create temp file from asset folder: " + www.error);
			}
			www.Dispose();
		}
		if (_videoHostingParser.IsVideoHostingUrl(path))
		{
			VideoHostingInfo[] videoInfos = _videoHostingParser.GetCachedVideoInfos(path);
			if (videoInfos == null)
			{
				bool isError = false;
				_isParsing = true;
				_videoHostingParser.ParseVideoInfos(path, (VideoHostingInfo[] res) =>
				{
					_isParsing = false;
				}, (string error) =>
				{
					isError = true;
					Debug.LogError(error);
				});
				while (_isParsing)
				{
					if (isError)
					{
						_isParsing = false;
						yield break;
					}
					yield return null;
				}
				videoInfos = _videoHostingParser.GetCachedVideoInfos(path);
			}
			VideoHostingInfo videoInfo = _videoHostingParser.GetBestCompatibleVideo(videoInfos);
			string directLink = videoInfo.DownloadUrl;
			if (videoInfo.RequiresDecryption && !videoInfo.IsDecrypted)
			{
				bool isDecrypted = false;
				_videoHostingParser.DecryptVideoUrl(videoInfo, (VideoHostingInfo res) =>
				{
					directLink = videoInfo.DownloadUrl;
					isDecrypted = true;
				});
				while (!isDecrypted)
				{
					yield return null;
				}
			}
			_cachedVideoPaths.Add(path, directLink);
			path = directLink;
		}
		listener.OnPathPrepared(path, playImmediately);
		yield return null;
	}

	public void Prepare()
	{
		if (_videoPathPreparingEnum != null)
		{
			StopCoroutine(_videoPathPreparingEnum);
		}
		_videoPathPreparingEnum = VideoPathPreparing(_path, false, this);
		StartCoroutine(_videoPathPreparingEnum);
	}

	public void Play()
	{
		if (_videoPathPreparingEnum != null)
		{
			StopCoroutine(_videoPathPreparingEnum);
		}
		_videoPathPreparingEnum = VideoPathPreparing(_path, true, this);
		StartCoroutine(_videoPathPreparingEnum);
	}

	public void Pause()
	{
		if (_mediaPlayer != null && _mediaPlayer.IsPlaying)
		{
			_mediaPlayer.Pause();
		}
	}

	public void Stop()
	{
		Stop(true);
	}

	public void Stop(bool clearVideoTexture)
	{
		if (_videoPathPreparingEnum != null)
		{
			StopCoroutine(_videoPathPreparingEnum);
		}
		_position = 0f;
		if (_mediaPlayer != null)
		{
			_mediaPlayer.Stop(clearVideoTexture);
			if (_mediaPlayerLoop != null)
			{
				_mediaPlayerLoop.Stop(clearVideoTexture);
			}
		}
	}

	public void Release()
	{
		Stop();
		if (_mediaPlayer != null)
		{
			_mediaPlayer.Release();
			_mediaPlayer = null;
			if (_mediaPlayerLoop != null)
			{
				_mediaPlayerLoop.Release();
			}
			if (_videoHostingParser != null)
			{
				_videoHostingParser.Release();
			}
			RemoveListeners();
			_openingEvent.RemoveAllListeners();
			_bufferingEvent.RemoveAllListeners();
			_preparedEvent.RemoveAllListeners();
			_playingEvent.RemoveAllListeners();
			_pausedEvent.RemoveAllListeners();
			_stoppedEvent.RemoveAllListeners();
			_endReachedEvent.RemoveAllListeners();
			_encounteredErrorEvent.RemoveAllListeners();
			_timeChangedEvent.RemoveAllListeners();
			_positionChangedEvent.RemoveAllListeners();
			_snapshotTakenEvent.RemoveAllListeners();
		}
	}

	public string GetFormattedLength(bool detail)
	{
		if (_mediaPlayer != null)
		{
			return _mediaPlayer.GetFormattedLength(detail);
		}
		return string.Empty;
	}

	public void Snapshot(string path)
	{
		if (_mediaPlayer != null && _mediaPlayer.AbleToPlay && _mediaPlayer.PlatformPlayer is MediaPlayerStandalone)
		{
			(_mediaPlayer.PlatformPlayer as MediaPlayerStandalone).TakeSnapShot(path);
		}
	}

	private void UnityConsoleLogging(PlayerManagerLogs.PlayerLog args)
	{
		if (args.Level == _logDetail)
		{
			Debug.Log(args.Level.ToString() + ": " + args.Message);
		}
	}

	public void OnPathPrepared(string path, bool playImmediately)
	{
		_mediaPlayer.Mute = _mute;
		_mediaPlayer.Volume = _volume;
		_mediaPlayer.PlaybackRate = _playRate;
		if (!_path.Equals(_tmpPath))
		{
			if (IsPlaying)
			{
				Stop();
			}
			_tmpPath = _path;
			_mediaPlayer.DataSource = new Uri(path);
		}
		if (!playImmediately)
		{
			_mediaPlayer.Prepare();
		}
		else
		{
			_mediaPlayer.Play();
			if (_mediaPlayerLoop != null && !_mediaPlayerLoop.IsReady)
			{
				_mediaPlayerLoop.DataSource = _mediaPlayer.DataSource;
				_mediaPlayerLoop.Prepare();
			}
		}
		if (_pathPreparedEvent != null)
		{
			_pathPreparedEvent.Invoke(path);
		}
	}

	public void AddPathPreparedEvent(UnityAction<string> action)
	{
		_pathPreparedEvent.AddListener(action);
	}

	public void RemovePathPreparedEvent(UnityAction<string> action)
	{
		_pathPreparedEvent.RemoveListener(action);
	}

	public void OnPlayerOpening()
	{
		if (_openingEvent != null)
		{
			_openingEvent.Invoke();
		}
	}

	public void AddOpeningEvent(UnityAction action)
	{
		_openingEvent.AddListener(action);
	}

	public void RemoveOpeningEvent(UnityAction action)
	{
		_openingEvent.RemoveListener(action);
	}

	public void OnPlayerBuffering(float percentage)
	{
		if (_bufferingEvent != null)
		{
			_bufferingEvent.Invoke(percentage);
		}
	}

	public void AddBufferingEvent(UnityAction<float> action)
	{
		_bufferingEvent.AddListener(action);
	}

	public void RemoveBufferingEvent(UnityAction<float> action)
	{
		_bufferingEvent.RemoveListener(action);
	}

	public void OnPlayerPrepared(Texture2D videoTexture)
	{
		if (_preparedEvent != null)
		{
			_preparedEvent.Invoke(videoTexture);
		}
	}

	public void AddPreparedEvent(UnityAction<Texture2D> action)
	{
		_preparedEvent.AddListener(action);
	}

	public void RemovePreparedEvent(UnityAction<Texture2D> action)
	{
		_preparedEvent.RemoveListener(action);
	}

	public void OnPlayerPlaying()
	{
		if (_playingEvent != null)
		{
			_playingEvent.Invoke();
		}
	}

	public void AddPlayingEvent(UnityAction action)
	{
		_playingEvent.AddListener(action);
	}

	public void RemovePlayingEvent(UnityAction action)
	{
		_playingEvent.RemoveListener(action);
	}

	public void OnPlayerPaused()
	{
		if (_pausedEvent != null)
		{
			_pausedEvent.Invoke();
		}
	}

	public void AddPausedEvent(UnityAction action)
	{
		_pausedEvent.AddListener(action);
	}

	public void RemovePausedEvent(UnityAction action)
	{
		_pausedEvent.RemoveListener(action);
	}

	public void OnPlayerStopped()
	{
		if (_stoppedEvent != null)
		{
			_stoppedEvent.Invoke();
		}
	}

	public void AddStoppedEvent(UnityAction action)
	{
		_stoppedEvent.AddListener(action);
	}

	public void RemoveStoppedEvent(UnityAction action)
	{
		_stoppedEvent.RemoveListener(action);
	}

	public void OnPlayerEndReached()
	{
		if (_endReachedEvent != null)
		{
			_endReachedEvent.Invoke();
		}
		_position = 0f;
		_mediaPlayer.Stop(!_loop);
		if (_loop)
		{
			if (_mediaPlayerLoop != null)
			{
				_mediaPlayerLoop.EventManager.CopyPlayerEvents(_mediaPlayer.EventManager);
				_mediaPlayerLoop.VideoOutputObjects = _mediaPlayer.VideoOutputObjects;
				_mediaPlayer.VideoOutputObjects = null;
				_mediaPlayer.EventManager.RemoveAllEvents();
				MediaPlayer mediaPlayer = _mediaPlayer;
				_mediaPlayer = _mediaPlayerLoop;
				_mediaPlayerLoop = mediaPlayer;
			}
			if (!string.IsNullOrEmpty(_path))
			{
				Play();
			}
		}
	}

	public void AddEndReachedEvent(UnityAction action)
	{
		_endReachedEvent.AddListener(action);
	}

	public void RemoveEndReachedEvent(UnityAction action)
	{
		_endReachedEvent.RemoveListener(action);
	}

	public void OnPlayerEncounteredError()
	{
		Stop();
		if (_encounteredErrorEvent != null)
		{
			_encounteredErrorEvent.Invoke();
		}
	}

	public void AddEncounteredErrorEvent(UnityAction action)
	{
		_encounteredErrorEvent.AddListener(action);
	}

	public void RemoveEncounteredErrorEvent(UnityAction action)
	{
		_encounteredErrorEvent.RemoveListener(action);
	}

	public void OnPlayerTimeChanged(long time)
	{
		if (_timeChangedEvent != null)
		{
			_timeChangedEvent.Invoke(time);
		}
	}

	public void AddTimeChangedEvent(UnityAction<long> action)
	{
		_timeChangedEvent.AddListener(action);
	}

	public void RemoveTimeChangedEvent(UnityAction<long> action)
	{
		_timeChangedEvent.RemoveListener(action);
	}

	public void OnPlayerPositionChanged(float position)
	{
		_position = _mediaPlayer.Position;
		if (_positionChangedEvent != null)
		{
			_positionChangedEvent.Invoke(position);
		}
	}

	public void AddPositionChangedEvent(UnityAction<float> action)
	{
		_positionChangedEvent.AddListener(action);
	}

	public void RemovePositionChangedEvent(UnityAction<float> action)
	{
		_positionChangedEvent.RemoveListener(action);
	}

	public void OnPlayerSnapshotTaken(string path)
	{
		if (_snapshotTakenEvent != null)
		{
			_snapshotTakenEvent.Invoke(path);
		}
	}

	public void AddSnapshotTakenEvent(UnityAction<string> action)
	{
		_snapshotTakenEvent.AddListener(action);
	}

	public void RemoveSnapshotTakenEvent(UnityAction<string> action)
	{
		_snapshotTakenEvent.RemoveListener(action);
	}
}
