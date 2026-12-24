using System.Collections.Generic;
using UnityEngine;

public class UIManager
{
	public delegate void ClickEvent();

	public delegate void ChangeEvent();

	public delegate void SliderEvent();

	private Transform windowsRoot;

	private UIMenuManager uiMenuManager;

	private static UIManager instance;

	public static UIManager Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new UIManager();
			}
			return instance;
		}
	}

	public float fontScale { get; private set; }

	private UIManager()
	{
		windowsRoot = GameObject.Find("UI Root").transform;
		uiMenuManager = windowsRoot.GetComponent<UIMenuManager>();
		string text = ((Screen.height > 768) ? "HD" : "SD");
		string text2 = "Atlases/HudAtlas";
		UIAtlas component = ((GameObject)Resources.Load(text2, typeof(GameObject))).GetComponent<UIAtlas>();
		component.replacement = ((GameObject)Resources.Load(text2 + text, typeof(GameObject))).GetComponent<UIAtlas>();
		text2 = "Atlases/MenuAtlas";
		component = ((GameObject)Resources.Load(text2, typeof(GameObject))).GetComponent<UIAtlas>();
		component.replacement = ((GameObject)Resources.Load(text2 + text, typeof(GameObject))).GetComponent<UIAtlas>();
	}

	public void Update()
	{
	}

	public void UpdateFontAtlas()
	{
		FontType fontType = Data.GetFontType(Data.FontTypeId.OLD_TYPOGRAPHY);
		FontType fontType2 = Data.GetFontType(Data.FontTypeId.ARIAL_NARROW);
		FontType fontType3 = Data.GetFontType(Data.FontTypeId.HINT);
		FontType fontType4 = Data.GetFontType(Data.FontTypeId.RUSSIAN);
		FontType fontType5 = Data.GetFontType(Data.FontTypeId.DCC);
		FontType fontType6 = Data.GetFontType(Data.FontTypeId.KOREAN);
		FontType fontType7 = Data.GetFontType(Data.FontTypeId.JAPANESE);
		FontType fontType8 = Data.GetFontType(Data.FontTypeId.CHINESE);
		FontType fontType9 = Data.GetFontType(Data.FontTypeId.KOREAN_OUTLINED);
		FontType fontType10 = Data.GetFontType(Data.FontTypeId.JAPANESE_OUTLINED);
		FontType fontType11 = Data.GetFontType(Data.FontTypeId.CHINESE_OUTLINED);
		if (Language.CurrentLanguage() == LanguageCode.PL)
		{
			fontType = Data.GetFontType(Data.FontTypeId.POLISH);
			fontType2 = Data.GetFontType(Data.FontTypeId.ARIAL_NARROW);
			fontType3 = Data.GetFontType(Data.FontTypeId.POLISH);
		}
		if (Language.CurrentLanguage() == LanguageCode.TR)
		{
			fontType = Data.GetFontType(Data.FontTypeId.TURKISH_POLISH);
			fontType3 = Data.GetFontType(Data.FontTypeId.TURKISH_POLISH);
		}
		if (Language.CurrentLanguage() == LanguageCode.RU)
		{
			fontType = fontType4;
		}
		else if (Language.CurrentLanguage() == LanguageCode.KO)
		{
			fontType = fontType6;
			fontType2 = fontType9;
			fontType3 = fontType9;
		}
		else if (Language.CurrentLanguage() == LanguageCode.JA)
		{
			fontType = fontType7;
			fontType2 = fontType10;
			fontType3 = fontType10;
		}
		else if (Language.CurrentLanguage() == LanguageCode.ZH)
		{
			fontType = fontType8;
			fontType2 = fontType11;
			fontType3 = fontType11;
		}
		string pCMaterialPath = fontType.PCMaterialPath;
		string pCMaterialPath2 = fontType2.PCMaterialPath;
		string pCMaterialPath3 = fontType3.PCMaterialPath;
		string pCMaterialPath4 = fontType4.PCMaterialPath;
		string pCMaterialPath5 = fontType5.PCMaterialPath;
		fontScale = fontType.FontScale;
		pCMaterialPath = fontType.PS4MaterialPath;
		pCMaterialPath2 = fontType2.PS4MaterialPath;
		pCMaterialPath3 = fontType3.PS4MaterialPath;
		pCMaterialPath4 = fontType4.PS4MaterialPath;
		pCMaterialPath5 = fontType5.PS4MaterialPath;
		UIFont component = ((GameObject)Resources.Load("Fonts/InterfaceFont", typeof(GameObject))).GetComponent<UIFont>();
		component.replacement = ((GameObject)Resources.Load(fontType.Path, typeof(GameObject))).GetComponent<UIFont>();
		component.replacement.material = (Material)Resources.Load(pCMaterialPath, typeof(Material));
		UIFont component2 = ((GameObject)Resources.Load("Fonts/SubtitleFont", typeof(GameObject))).GetComponent<UIFont>();
		component2.replacement = ((GameObject)Resources.Load(fontType2.Path, typeof(GameObject))).GetComponent<UIFont>();
		component2.replacement.material = (Material)Resources.Load(pCMaterialPath2, typeof(Material));
		UIFont component3 = ((GameObject)Resources.Load("Fonts/HintsFont", typeof(GameObject))).GetComponent<UIFont>();
		component3.replacement = ((GameObject)Resources.Load(fontType3.Path, typeof(GameObject))).GetComponent<UIFont>();
		component3.replacement.material = (Material)Resources.Load(pCMaterialPath3, typeof(Material));
		UIFont component4 = ((GameObject)Resources.Load(fontType4.Path, typeof(GameObject))).GetComponent<UIFont>();
		component4.material = (Material)Resources.Load(pCMaterialPath4, typeof(Material));
		UIFont component5 = ((GameObject)Resources.Load(fontType5.Path, typeof(GameObject))).GetComponent<UIFont>();
		component5.material = (Material)Resources.Load(pCMaterialPath5, typeof(Material));
	}

	public Transform FindWindowRoot(string windowName)
	{
		return windowsRoot.Find(windowName);
	}

	public UIButton FindButton(Transform root, string buttonName)
	{
		return GetComponentBreadthFirst<UIButton>(root, buttonName);
	}

	public UILabel FindLabel(Transform root, string labelName)
	{
		return GetComponentBreadthFirst<UILabel>(root, labelName);
	}

	public UISprite FindSprite(Transform root, string spriteName)
	{
		return GetComponentBreadthFirst<UISprite>(root, spriteName);
	}

	public UI2DSprite Find2DSprite(Transform root, string spriteName)
	{
		return GetComponentBreadthFirst<UI2DSprite>(root, spriteName);
	}

	public UITexture FindTexture(Transform root, string spriteName)
	{
		return GetComponentBreadthFirst<UITexture>(root, spriteName);
	}

	public UIToggle FindToggle(Transform root, string spriteName)
	{
		return GetComponentBreadthFirst<UIToggle>(root, spriteName);
	}

	public UISlider FindSlider(Transform root, string spriteName)
	{
		return GetComponentBreadthFirst<UISlider>(root, spriteName);
	}

	public UIPopupList FindPopupList(Transform root, string spriteName)
	{
		return GetComponentBreadthFirst<UIPopupList>(root, spriteName);
	}

	public UIHoldClickEventScript AddHoldClickEvent(UIButton button, ClickEvent onHold)
	{
		return AddHoldClickEvent(button, onHold, null);
	}

	public UIHoldClickEventScript AddHoldClickEvent(UIButton button, ClickEvent onHold, ClickEvent onNotHolding)
	{
		UIHoldClickEventScript uIHoldClickEventScript = button.gameObject.AddComponent<UIHoldClickEventScript>();
		uIHoldClickEventScript.onHold = onHold;
		uIHoldClickEventScript.onNotHolding = onNotHolding;
		return uIHoldClickEventScript;
	}

	public void RemoveHoldClickEvent(UIButton button, ref UIHoldClickEventScript uiHoldClickEventScript)
	{
		RemoveEvent(button, ref uiHoldClickEventScript);
	}

	public UIClickEventScript AddClickEvent(UIButton button, ClickEvent onClick)
	{
		if (button.GetComponent<UIClickEventScript>() != null)
		{
			Object.DestroyImmediate(button.GetComponent<UIClickEventScript>());
		}
		UIClickEventScript uIClickEventScript;
		if (button.gameObject.GetComponent<UIClickEventScript>() == null)
		{
			uIClickEventScript = button.gameObject.AddComponent<UIClickEventScript>();
			uIClickEventScript.onClick = onClick;
		}
		else
		{
			uIClickEventScript = button.GetComponent<UIClickEventScript>();
		}
		return uIClickEventScript;
	}

	public UIChangeEventScript AddChangeEvent(UIPopupList popupList, ChangeEvent onChange)
	{
		if (popupList.GetComponent<UIChangeEventScript>() != null)
		{
			Object.DestroyImmediate(popupList.GetComponent<UIChangeEventScript>());
		}
		UIChangeEventScript uIChangeEventScript;
		if (popupList.gameObject.GetComponent<UIChangeEventScript>() == null)
		{
			uIChangeEventScript = popupList.gameObject.AddComponent<UIChangeEventScript>();
			uIChangeEventScript.onChange = onChange;
		}
		else
		{
			uIChangeEventScript = popupList.GetComponent<UIChangeEventScript>();
		}
		return uIChangeEventScript;
	}

	public UIClickEventScript AddClickEvent(UIToggle toggle, ClickEvent onClick)
	{
		if (toggle == null)
		{
			return null;
		}
		if (toggle.GetComponent<UIClickEventScript>() != null)
		{
			Object.DestroyImmediate(toggle.GetComponent<UIClickEventScript>());
		}
		UIClickEventScript uIClickEventScript;
		if (toggle.gameObject.GetComponent<UIClickEventScript>() == null)
		{
			uIClickEventScript = toggle.gameObject.AddComponent<UIClickEventScript>();
			uIClickEventScript.onClick = onClick;
		}
		else
		{
			uIClickEventScript = toggle.GetComponent<UIClickEventScript>();
		}
		return uIClickEventScript;
	}

	public UIDragSliderEventScript AddSlideEvent(UISlider slider, SliderEvent onChange)
	{
		if (slider.GetComponent<UIDragSliderEventScript>() != null)
		{
			Object.DestroyImmediate(slider.GetComponent<UIDragSliderEventScript>());
		}
		UIDragSliderEventScript uIDragSliderEventScript;
		if (slider.gameObject.GetComponent<UIDragSliderEventScript>() == null)
		{
			uIDragSliderEventScript = slider.gameObject.AddComponent<UIDragSliderEventScript>();
			uIDragSliderEventScript.onChange = onChange;
		}
		else
		{
			uIDragSliderEventScript = slider.GetComponent<UIDragSliderEventScript>();
		}
		return uIDragSliderEventScript;
	}

	public void RemoveClickEvent(UIButton button, ref UIClickEventScript uiClickEventScript)
	{
		RemoveEvent(button, ref uiClickEventScript);
	}

	public void RemoveEvent<T>(UIButton button, ref T uiEventScript) where T : Component
	{
		if (uiEventScript != null)
		{
			Object.Destroy(uiEventScript);
			uiEventScript = (T)null;
		}
	}

	public void RemoveClickEvent(UIButton button, ClickEvent onClick)
	{
		UIClickEventScript[] components = button.GetComponents<UIClickEventScript>();
		UIClickEventScript[] array = components;
		foreach (UIClickEventScript uIClickEventScript in array)
		{
			if (uIClickEventScript.onClick == onClick)
			{
				Object.Destroy(uIClickEventScript);
			}
		}
	}

	public void RemoveAllClickEvents(UIButton button)
	{
		UIClickEventScript[] components = button.GetComponents<UIClickEventScript>();
		UIClickEventScript[] array = components;
		foreach (UIClickEventScript obj in array)
		{
			Object.Destroy(obj);
		}
	}

	public Transform DeepCopy(Transform transform)
	{
		Transform transform2 = (Transform)Object.Instantiate(transform, transform.position, transform.rotation);
		foreach (Transform item in transform)
		{
			Transform transform4 = DeepCopy(item);
			transform4.parent = transform2;
		}
		return transform2;
	}

	public Vector3 TransformWorldToCenterAnchorUI(Vector3 position)
	{
		position = Camera.main.WorldToScreenPoint(position);
		float x = Mathf.Lerp((float)(-Screen.width) / 2f, (float)Screen.width / 2f, position.x / (float)Screen.width);
		float y = Mathf.Lerp((float)(-Screen.height) / 2f, (float)Screen.height / 2f, position.y / (float)Screen.height);
		return new Vector3(x, y, 0f);
	}

	public Vector3 ClampPanelPositionInsideView(Vector3 targetPos, float panelWidth, float panelHeight)
	{
		Vector3 result = targetPos;
		if (targetPos.y + panelHeight / 2f > (float)Screen.height / 2f)
		{
			result.y -= targetPos.y + panelHeight / 2f - (float)Screen.height / 2f;
		}
		if (targetPos.x - panelWidth / 2f < (float)(-Screen.width) / 2f)
		{
			result.x += targetPos.x + (float)Screen.width / 2f;
		}
		if (targetPos.x + panelWidth / 2f > (float)Screen.width / 2f)
		{
			result.x -= targetPos.x + panelWidth - (float)Screen.width / 2f;
		}
		return result;
	}

	public Vector3 GetObjectScreenDims(Transform trans, Camera cam)
	{
		Collider collider = trans.GetComponent<Collider>();
		Bounds bounds;
		if (collider != null)
		{
			bounds = collider.bounds;
		}
		else
		{
			Renderer renderer = trans.GetComponent<Renderer>();
			bounds = ((!(renderer != null)) ? NGUIMath.CalculateAbsoluteWidgetBounds(trans) : renderer.bounds);
		}
		Debug.Log(bounds);
		Vector3 vector = cam.WorldToScreenPoint(bounds.max);
		Vector3 vector2 = cam.WorldToScreenPoint(bounds.min);
		return vector - vector2;
	}

	public GameObject ActivateMenu(string name, bool state)
	{
		GameObject gameObject = FindMenu(name);
		if (gameObject == null)
		{
			Debug.LogError("Could not find menu " + name);
		}
		gameObject.SetActive(state);
		return gameObject;
	}

	public GameObject AddUIElement(string prefabPath, string name, string windowRoot, float scale = 1f)
	{
		GameObject gameObject = (GameObject)Object.Instantiate(Resources.Load(prefabPath), Vector3.zero, Quaternion.identity);
		gameObject.name = name;
		gameObject.transform.parent = Instance.FindWindowRoot(windowRoot);
		gameObject.transform.localScale = new Vector3(scale, scale, scale);
		return gameObject;
	}

	public UIButton AddUIButton(string prefabPath, string name, string windowRoot, float scale = 1f)
	{
		return AddUIElement(prefabPath, name, windowRoot, scale).GetComponent<UIButton>();
	}

	public void HideAllMenus(bool includingMesageWindow = true)
	{
		foreach (GameObject menu in uiMenuManager.menus)
		{
			if (includingMesageWindow || menu.name != "MessageMenu")
			{
				menu.SetActive(false);
			}
		}
	}

	private GameObject FindMenu(string name)
	{
		GameObject result = null;
		foreach (GameObject menu in uiMenuManager.menus)
		{
			if (menu.name == name)
			{
				result = menu;
				break;
			}
		}
		return result;
	}

	private T GetComponentBreadthFirst<T>(Transform root, string gameObjectName) where T : Component
	{
		Queue<Transform> queue = new Queue<Transform>();
		queue.Enqueue(root);
		while (queue.Count > 0)
		{
			Transform transform = queue.Dequeue();
			foreach (Transform item in transform)
			{
				if (item.name == gameObjectName)
				{
					T component = item.GetComponent<T>();
					if (component != null)
					{
						return component;
					}
				}
				queue.Enqueue(item);
			}
		}
		return (T)null;
	}
}
