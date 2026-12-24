using UMP;
using UnityEngine;
using UnityEngine.UI;

public class UMPTextureUpdator : MonoBehaviour
{
	public RawImage _image;

	public UniversalMediaPlayer _player;

	private Texture2D _texture;

	private void Start()
	{
		_player.AddPreparedEvent(OnPrepared);
		_player.AddStoppedEvent(OnStop);
	}

	private void Update()
	{
		if (_texture != null)
		{
			_texture.LoadRawTextureData(_player.FramePixels);
			_texture.Apply();
		}
	}

	private void OnDestroy()
	{
		_player.RemoveStoppedEvent(OnStop);
	}

	private void OnPrepared(Texture texture)
	{
		_texture = MediaPlayerHelper.GenVideoTexture(texture.width, texture.height);
		_image.texture = _texture;
	}

	private void OnStop()
	{
		if (_texture != null)
		{
			Object.Destroy(_texture);
		}
		_texture = null;
	}
}
