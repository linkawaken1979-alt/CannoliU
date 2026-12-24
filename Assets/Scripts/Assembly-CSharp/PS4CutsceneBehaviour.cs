#if UNITY_PS4
using UnityEngine;
using UnityEngine.PS4;

public class PS4CutsceneBehaviour : MonoBehaviour
{
	private PS4VideoPlayer video;

	private PS4ImageStream lumaTex;

	private PS4ImageStream chromaTex;

	private float movieLength;

	private float movieStartTime;

	private GameObject plane;

	private float cachedVideoTime;

	public bool IsStarted { get; private set; }

	public bool IsReady { get; private set; }

	public void Init(CutsceneType cutsceneType, GameObject plane)
	{
		this.plane = plane;
		video = new PS4VideoPlayer();
		video.PerformanceLevel = PS4VideoPlayer.Performance.Optimal;
		lumaTex = new PS4ImageStream();
		lumaTex.Create(1920, 1080, PS4ImageStream.Type.R8G8, 0);
		chromaTex = new PS4ImageStream();
		chromaTex.Create(960, 540, PS4ImageStream.Type.R8G8, 0);
		video.Init(lumaTex, chromaTex);
		plane.renderer.material = (Material)Resources.Load("Materials/CutsceneMaterialPS4");
		plane.renderer.material.mainTexture = lumaTex.GetTexture();
		plane.renderer.material.SetTexture("_CromaTex", chromaTex.GetTexture());
		MeshCollider meshCollider = plane.AddComponent<MeshCollider>();
		meshCollider.enabled = false;
		video.Play("StreamingAssets/" + ((cutsceneType.Mp4PathSD.Length > 0) ? cutsceneType.Mp4PathSD : cutsceneType.Mp4PathHD), PS4VideoPlayer.Looping.None);
		movieLength = video.Length;
		movieLength = ((AudioClip)Resources.Load("sound/" + cutsceneType.SoundType.BaseSoundPath)).length;
		video.SetVolume(SettingsSave.MAX_SFX_VOLUME * cutsceneType.SoundType.VolumeFactor);
		movieStartTime = Time.realtimeSinceStartup;
		IsStarted = true;
	}

	public float TimeElapsed()
	{
		if (video != null)
		{
			return (float)((double)video.CurrentTime / 1000.0);
		}
		return cachedVideoTime;
	}

	private void Update()
	{
		if (plane != null && video != null)
		{
			int l;
			int r;
			int t;
			int b;
			int w;
			int h;
			video.GetVideoCropValues(out l, out r, out t, out b, out w, out h);
			float x = 1f;
			float num = 1f;
			float z = 0f;
			float num2 = 0f;
			if (w > 0 && h > 0)
			{
				int num3 = w + l + r;
				x = (float)w / (float)num3;
				z = (float)l / (float)num3;
				int num4 = h + t + b;
				num = (float)h / (float)num4;
				num2 = (float)t / (float)num4;
			}
			plane.renderer.material.SetVector("_MainTex_ST", new Vector4(x, num * -1f, z, 1f - num2));
			if (IsStarted && !IsReady && Time.realtimeSinceStartup - movieStartTime >= movieLength)
			{
				IsReady = true;
			}
		}
	}

	private void OnPreRender()
	{
		if (video != null)
		{
			video.Update();
		}
	}

	public void OnStop()
	{
		if (video != null)
		{
			cachedVideoTime = (float)((double)video.CurrentTime / 1000.0);
			video.Stop();
			video.Dispose();
			video = null;
		}
	}
}
#endif
