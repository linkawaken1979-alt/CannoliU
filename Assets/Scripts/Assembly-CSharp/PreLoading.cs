using UnityEngine;

public class PreLoading : MonoBehaviour
{
	public enum LogoType
	{
		INITIAL = 0,
		LOGO_CMS = 1,
		LOGO_CLAEYS = 2,
		LOGO_INTRAGAMES = 3,
		LOGO_VAF = 4,
		LOGO_FISH = 5,
		READY = 6
	}

	private const int maximumPositions = 8;

	private LogoType logoType;

	private GameObject logoSprite;

	private float logoStartTime;

	public GameObject intragamesLogo;

	public GameObject cmsLogo;

	public GameObject claeysLogo;

	public GameObject vafLogo;

	private GameObject fishLogo;

	private SpriteRenderer fishLogoRenderer;

	private AsyncOperation asyncOperationPreloader;

	private GameObject loadingCircle;

	private int zAngle;

	private int currentCircleIndex;

	private float targetPercentage = 0.125f;

	private float lastStepUpdateTime;

	private float animationSpeed = 1f;

	public float LogoIndividualWaitTime
	{
		get
		{
			return 3f;
		}
	}

	public float VafLogoIndividualWaitTime
	{
		get
		{
			return 1f;
		}
	}

	public float FishLogoIndividualWaitTime
	{
		get
		{
			return 2f;
		}
	}

	private bool ShowLoadingCircle
	{
		get
		{
			return false;
		}
	}

	public void Start()
	{
		intragamesLogo.GetComponent<Renderer>().enabled = false;
		cmsLogo.GetComponent<Renderer>().enabled = false;
		claeysLogo.GetComponent<Renderer>().enabled = false;
		vafLogo.GetComponent<Renderer>().enabled = false;
		Object.DontDestroyOnLoad(vafLogo);
		CreateFishLogo();
		lastStepUpdateTime = Time.realtimeSinceStartup;
		if (ShowLoadingCircle)
		{
			loadingCircle = (GameObject)Object.Instantiate(Resources.Load("Prefabs/UI/LoadingCircle"), new Vector3(0f, -4f, 0f), Quaternion.identity);
			loadingCircle.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
			Object.DontDestroyOnLoad(loadingCircle);
		}
		if (Data.PS4_REGION == Data.PS4Region.SCEK || Data.PS4_REGION == Data.PS4Region.SCEJ)
		{
			ChangeLogo(LogoType.LOGO_INTRAGAMES);
		}
		else
		{
			ChangeLogo(LogoType.LOGO_CMS);
		}
		asyncOperationPreloader = Application.LoadLevelAdditiveAsync("preloader");
		SoundManager.Instance.MuteAllSoundEffects(true);
	}

	public void Update()
	{
		if (asyncOperationPreloader != null && asyncOperationPreloader.isDone && logoType == LogoType.READY)
		{
			asyncOperationPreloader = null;
			GoToMainMenu();
			return;
		}
		UpdateLogo();
		if (loadingCircle != null)
		{
			UpdateLoadingCircle();
		}
	}

	public void UpdateLogo()
	{
		if (logoType == LogoType.LOGO_INTRAGAMES && Time.time - logoStartTime > LogoIndividualWaitTime)
		{
			ChangeLogo(LogoType.LOGO_CMS);
		}
		else if (logoType == LogoType.LOGO_CMS && Time.time - logoStartTime > LogoIndividualWaitTime)
		{
			ChangeLogo(LogoType.LOGO_CLAEYS);
		}
		else if (logoType == LogoType.LOGO_CLAEYS && Time.time - logoStartTime > LogoIndividualWaitTime)
		{
			ChangeLogo(LogoType.LOGO_VAF);
		}
		else if (logoType == LogoType.LOGO_VAF && Time.time - logoStartTime > VafLogoIndividualWaitTime)
		{
			ChangeLogo(LogoType.LOGO_FISH);
		}
		else if (logoType == LogoType.LOGO_FISH && Time.time - logoStartTime > FishLogoIndividualWaitTime)
		{
			ChangeLogo(LogoType.READY);
		}
	}

	private void UpdateLoadingCircle()
	{
		if ((Time.realtimeSinceStartup - lastStepUpdateTime) * animationSpeed >= targetPercentage)
		{
			currentCircleIndex++;
			currentCircleIndex %= 8;
			lastStepUpdateTime = Time.realtimeSinceStartup;
		}
		zAngle = Mathf.RoundToInt((float)currentCircleIndex / 8f * -360f);
		loadingCircle.transform.eulerAngles = new Vector3(0f, 0f, zAngle);
	}

	private void GoToMainMenu()
	{
		if (loadingCircle != null)
		{
			Object.Destroy(loadingCircle);
		}
		Application.LoadLevel("Game");
	}

	private void ChangeLogo(LogoType nextLogo)
	{
		if (logoType == LogoType.LOGO_INTRAGAMES)
		{
			intragamesLogo.GetComponent<Renderer>().enabled = false;
		}
		else if (logoType == LogoType.LOGO_CMS)
		{
			cmsLogo.GetComponent<Renderer>().enabled = false;
		}
		else if (logoType == LogoType.LOGO_CLAEYS)
		{
			claeysLogo.GetComponent<Renderer>().enabled = false;
		}
		else if (logoType == LogoType.LOGO_VAF)
		{
			vafLogo.GetComponent<Renderer>().enabled = false;
		}
		else if (logoType == LogoType.LOGO_FISH)
		{
			SetFishLogoVisible(false);
		}
		switch (nextLogo)
		{
		case LogoType.LOGO_INTRAGAMES:
			logoStartTime = Time.time;
			intragamesLogo.GetComponent<Renderer>().enabled = true;
			break;
		case LogoType.LOGO_CMS:
			logoStartTime = Time.time;
			cmsLogo.GetComponent<Renderer>().enabled = true;
			break;
		case LogoType.LOGO_CLAEYS:
			logoStartTime = Time.time;
			claeysLogo.GetComponent<Renderer>().enabled = true;
			break;
		case LogoType.LOGO_VAF:
			logoStartTime = Time.time;
			vafLogo.GetComponent<Renderer>().enabled = true;
			break;
		case LogoType.LOGO_FISH:
			logoStartTime = Time.time;
			SetFishLogoVisible(true);
			break;
		}
		logoType = nextLogo;
	}

	private void CreateFishLogo()
	{
		if (fishLogo != null)
		{
			SetFishLogoVisible(false);
			return;
		}
		Texture2D texture = Resources.Load<Texture2D>("textures/ui/FishFace");
		if (texture == null)
		{
			return;
		}
		Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
		fishLogo = new GameObject("logoFish");
		fishLogo.transform.position = new Vector3(0f, 0f, 0f);
		fishLogoRenderer = fishLogo.AddComponent<SpriteRenderer>();
		fishLogoRenderer.sprite = sprite;
		fishLogoRenderer.enabled = false;
	}

	private void SetFishLogoVisible(bool visible)
	{
		if (fishLogoRenderer != null)
		{
			fishLogoRenderer.enabled = visible;
		}
	}

	private void ChangeBackgroundLogo(string logoPath)
	{
		logoStartTime = Time.time;
		if (logoSprite == null)
		{
			logoSprite = (GameObject)Object.Instantiate(Resources.Load("Prefabs/UI/logoCMS"), new Vector3(0f, 1f, 1f), Quaternion.identity);
			logoSprite.name = "logoSprite";
			Object.DontDestroyOnLoad(logoSprite);
		}
		logoSprite.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>(logoPath);
		SpriteFunctions.ResizeSpriteToScreen(logoSprite, Camera.main, 1.5f, 1.5f);
	}
}
