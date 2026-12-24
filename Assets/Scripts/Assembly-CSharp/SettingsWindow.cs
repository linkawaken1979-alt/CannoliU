using System;
using System.Collections.Generic;
using UnityEngine;

public class SettingsWindow : UIWindow
{
	private bool changedSomething;

	private UIToggle subtitlesToggle;
	private float cachedTempMusic = -1f;

	private float cachedTempSound = -1f;

	private UIPopupList performancePopList;

	private UIPopupList effectsPopList;

	private UIPopupList textureQualityPopList;

	private UIPopupList frameLimitPopList;

	private UIPopupList displayModePopList;

	private UIPopupList resolutionPopList;

	private UILabel displayModeLabel;

	private UILabel performanceLabel;

	private UILabel effectsLabel;

	private UILabel textureQualityLabel;

	private UILabel frameLimitLabel;

	private UILabel performanceLbl;

	private UILabel effectsLbl;

	private UILabel textureQualityLbl;

	private UILabel frameLimitLbl;


	private UIPopupList physicsLimitPopList;

	private UIPopupList zombieLimitPopList;

	private UILabel physicsLimitLabel;

	private UILabel zombieLimitLabel;

	private UILabel physicsLimitLbl;

	private UILabel zombieLimitLbl;

	private UIPopupList particleDensityPopList;

	private UIPopupList effectDistancePopList;

	private UIPopupList debrisTimePopList;

	private UIPopupList dynamicLightsPopList;

	private UIPopupList overlayModePopList;

	private UILabel particleDensityLabel;

	private UILabel effectDistanceLabel;

	private UILabel debrisTimeLabel;

	private UILabel dynamicLightsLabel;

	private UILabel overlayModeLabel;

	private UILabel particleDensityLbl;

	private UILabel effectDistanceLbl;

	private UILabel debrisTimeLbl;

	private UILabel dynamicLightsLbl;

	private UILabel overlayModeLbl;

	private UIButton graphicsBtn;

	private UILabel headerLabel;


	private GameObject graphicsBtnObj;

	private GameObject languageBtnObj;

	private bool languageEnabled;

	private GameObject backBtnObj;

	private GameObject revertBtnObj;

	private GameObject physicsPopupObj;

	private GameObject zombiePopupObj;

	private GameObject particleDensityPopupObj;

	private GameObject effectDistancePopupObj;

	private GameObject debrisTimePopupObj;

	private GameObject dynamicLightsPopupObj;

	private GameObject overlayModePopupObj;

	private GameObject performancePopupObj;

	private GameObject effectsPopupObj;

	private GameObject textureQualityPopupObj;

	private GameObject frameLimitPopupObj;

	private GameObject[] mainPageObjects;

	private GameObject[] graphicsPageObjects;

	private GameObject graphicsScrollBarObj;

	private UISprite graphicsScrollTrack;

	private UISprite graphicsScrollThumb;

	private const float GraphicsScrollBarAnchorX = 0.22f;

	private const float GraphicsScrollBarAnchorY = 0.09f;

	private const int GraphicsScrollTrackHeight = 280;
	private bool graphicsPageOpen;

	private bool updatingUi;

	private const int GraphicsVisibleRows = 6;

	private const float GraphicsLabelAnchorX = -0.22f;

	private const float GraphicsPopupAnchorX = -0.08f;

	private const float GraphicsHiddenAnchorY = -20f;

	private static readonly float[] GraphicsLabelSlotY = new float[6] { 0.27f, 0.2f, 0.13f, 0.06f, -0.01f, -0.08f };

	private static readonly float[] GraphicsPopupSlotY = new float[6] { 0.26f, 0.195f, 0.125f, 0.055f, -0.015f, -0.085f };

	private UILabel[] graphicsLabels;

	private UIPopupList[] graphicsPopups;

	private int graphicsScrollRow;

	private string graphicsText = "Graphics";

	private string settingsText = "Settings";

	private string physicsLimitText = "Physics limit";

	private string physicsLowText = "Low";

	private string physicsNormalText = "Normal";

	private string physicsHighText = "High";

	private string zombieLimitText = "Zombie limit";

	private string zombieNoLimitText = "No limit";

	private string displayModeText = "Display mode";

	private string displayTVGamePadText = "TV + GamePad";

	private string displayTVOnlyText = "TV Only";

	private string displayGamePadOnlyText = "GamePad Only";

	private string performanceText = "Performance";

	private string performanceFastText = "Fast";

	private string performanceBalancedText = "Balanced";

	private string performanceQualityText = "Quality";

	private string performanceCustomText = "Custom";

	private string effectsText = "Effects";

	private string effectsLowText = "Low";

	private string effectsNormalText = "Normal";

	private string effectsHighText = "High";

	private string textureQualityText = "Texture quality";

	private string textureFullText = "Full";

	private string textureHalfText = "Half";

	private string textureQuarterText = "Quarter";

	private string textureEighthText = "Eighth";

	private string particleDensityText = "Particle density";

	private string particleDensityLowText = "Low";

	private string particleDensityMediumText = "Medium";

	private string particleDensityHighText = "High";

	private string effectDistanceText = "Effect distance";

	private string effectDistanceShortText = "Short";

	private string effectDistanceNormalText = "Normal";

	private string effectDistanceFarText = "Far";

	private string debrisTimeText = "Debris time";

	private string debrisTimeShortText = "Short";

	private string debrisTimeNormalText = "Normal";

	private string debrisTimeLongText = "Long";

	private string debrisTimeOffText = "Off";

	private string dynamicLightsText = "Dynamic lights";

	private string dynamicLightsOffText = "Off";

	private string dynamicLightsLowText = "Low";

	private string dynamicLightsHighText = "High";

	private string overlayModeText = "Performance overlay";

	private string overlayOffText = "Off";

	private string overlayFpsText = "FPS";

	private string overlayFullText = "Full stats";

	private string frameLimitText = "Frame limit";

	private string frameLimit30Text = "30 FPS";

	private string frameLimit60Text = "60 FPS";


	private LanguageWindow languageWindow;

	private UISlider musicSlider;

	private UISlider soundSlider;

	private UIWindow confirmationWindow;

	private UIToggle vibrationToggle;

	private UIToggle flipYCutscenesToggle;

	private UIToggle achievementHelpToggle;

	private UIToggle alternativeCutscenesToggle;

	private AudioSource sliderAudioSource;

	public SettingsWindow()
	{
		Open();
	}

	public override void Update()
	{
		base.Update();
		if (confirmationWindow != null)
		{
			confirmationWindow.Update();
		}
		if (languageWindow != null)
		{
			languageWindow.Update();
		}
		if (graphicsPageOpen)
		{
			ScrollGraphicsToSelected();
		}
	}

	public override void Open()
	{
		base.Open();
		InitSettingsMenu();
		menu = UIManager.Instance.FindWindowRoot("SettingsMenu").transform;
		UIManager.Instance.ActivateMenu("SettingsMenu", true);
	}

	public override void Hide()
	{
		base.Hide();
		UIManager.Instance.ActivateMenu("SettingsMenu", false);
	}

	public override void Close()
	{
		base.Close();
		if (displayModePopList != null)
		{
			EventDelegate.Remove(displayModePopList.onChange, OnChangeDisplayMode);
		}
		if (performancePopList != null)
		{
			EventDelegate.Remove(performancePopList.onChange, OnChangePerformancePreset);
		}
		if (physicsLimitPopList != null)
		{
			EventDelegate.Remove(physicsLimitPopList.onChange, OnChangePhysicsLimit);
		}
		if (zombieLimitPopList != null)
		{
			EventDelegate.Remove(zombieLimitPopList.onChange, OnChangeZombieLimit);
		}
		if (particleDensityPopList != null)
		{
			EventDelegate.Remove(particleDensityPopList.onChange, OnChangeParticleDensity);
		}
		if (effectDistancePopList != null)
		{
			EventDelegate.Remove(effectDistancePopList.onChange, OnChangeEffectDistance);
		}
		if (debrisTimePopList != null)
		{
			EventDelegate.Remove(debrisTimePopList.onChange, OnChangeDebrisTime);
		}
		if (dynamicLightsPopList != null)
		{
			EventDelegate.Remove(dynamicLightsPopList.onChange, OnChangeDynamicLights);
		}
		if (overlayModePopList != null)
		{
			EventDelegate.Remove(overlayModePopList.onChange, OnChangeOverlayMode);
		}
		if (effectsPopList != null)
		{
			EventDelegate.Remove(effectsPopList.onChange, OnChangeEffectsQuality);
		}
		if (textureQualityPopList != null)
		{
			EventDelegate.Remove(textureQualityPopList.onChange, OnChangeTextureQuality);
		}
		if (frameLimitPopList != null)
		{
			EventDelegate.Remove(frameLimitPopList.onChange, OnChangeFrameLimit);
		}
		if (musicSlider != null)
		{
			EventDelegate.Remove(musicSlider.onChange, OnChangeMusicSlider);
		}
		if (soundSlider != null)
		{
			EventDelegate.Remove(soundSlider.onChange, OnChangeSoundSlider);
		}
	}

	private static string GetText(string key, string fallback)
	{
		return Language.Has(key) ? Language.Get(key) : fallback;
	}

	private void InitSettingsMenu()
	{
		cachedTempMusic = -1f;
		cachedTempSound = -1f;
		Transform root = UIManager.Instance.FindWindowRoot("SettingsMenu");
		vibrationToggle = UIManager.Instance.FindToggle(root, "VibrationToggle");
		UIManager.Instance.AddClickEvent(vibrationToggle, OnVibrationToggle);
		flipYCutscenesToggle = UIManager.Instance.FindToggle(root, "FlipYToggle");
		UIManager.Instance.AddClickEvent(flipYCutscenesToggle, OnFlipYCutscenesToggle);
		achievementHelpToggle = UIManager.Instance.FindToggle(root, "AchievementHelpToggle");
		UIManager.Instance.AddClickEvent(achievementHelpToggle, OnAchievementHelpToggle);
		subtitlesToggle = UIManager.Instance.FindToggle(root, "SubtitlesToggle");
		UIManager.Instance.AddClickEvent(subtitlesToggle, OnSubtitlesToggle);
		musicSlider = UIManager.Instance.FindSlider(root, "MusicVolumeSlider");
		EventDelegate.Add(musicSlider.onChange, OnChangeMusicSlider);
		soundSlider = UIManager.Instance.FindSlider(root, "SoundVolumeSlider");
		EventDelegate.Add(soundSlider.onChange, OnChangeSoundSlider);
		UIToggle fullScreenToggle = UIManager.Instance.FindToggle(root, "FullScreenToggle");
		UIPopupList aspectPopup = UIManager.Instance.FindPopupList(root, "AspectRatioPopupList");
		resolutionPopList = UIManager.Instance.FindPopupList(root, "ResolutionPopupList");
		UIButton backBtn = UIManager.Instance.FindButton(root, "BackBtn");
		UIManager.Instance.AddClickEvent(backBtn, OnBack);
		UIButton revertBtn = UIManager.Instance.FindButton(root, "RevertToDefaultsBtn");
		UIManager.Instance.AddClickEvent(revertBtn, OnRevertsToDefaultsClick);
		alternativeCutscenesToggle = UIManager.Instance.FindToggle(root, "AlternativeCutscenePlayerToggle");
		UIManager.Instance.AddClickEvent(alternativeCutscenesToggle, OnAlternativeCutsceneToggle);
		UIButton languageBtn = UIManager.Instance.FindButton(root, "LanguageBtn");
		if (Data.LANGUAGE_SELECTION_ENABLED)
		{
			UIManager.Instance.AddClickEvent(languageBtn, OpenLanguageWindow);
		}
		languageBtn.isEnabled = Data.LANGUAGE_SELECTION_ENABLED;
		languageBtn.gameObject.SetActive(Data.LANGUAGE_SELECTION_ENABLED);

		displayModeText = GetText("DISPLAY_MODE", "Display mode");
		displayTVGamePadText = GetText("DISPLAY_TV_GAMEPAD", "TV + GamePad");
		displayTVOnlyText = GetText("DISPLAY_TV_ONLY", "TV Only");
		displayGamePadOnlyText = GetText("DISPLAY_GAMEPAD_ONLY", "GamePad Only");
		performanceText = GetText("DISPLAY_PERFORMANCE", "Performance");
		performanceFastText = GetText("DISPLAY_PERFORMANCE_FAST", "Fast");
		performanceBalancedText = GetText("DISPLAY_PERFORMANCE_BALANCED", "Balanced");
		performanceQualityText = GetText("DISPLAY_PERFORMANCE_QUALITY", "Quality");
		performanceCustomText = GetText("DISPLAY_PERFORMANCE_CUSTOM", "Custom");
		effectsText = GetText("DISPLAY_EFFECTS", "Effects");
		effectsLowText = GetText("DISPLAY_EFFECTS_LOW", "Low");
		effectsNormalText = GetText("DISPLAY_EFFECTS_NORMAL", "Normal");
		effectsHighText = GetText("DISPLAY_EFFECTS_HIGH", "High");
		textureQualityText = GetText("DISPLAY_TEXTURE_QUALITY", "Texture quality");
		textureFullText = GetText("DISPLAY_TEXTURE_FULL", "Full");
		textureHalfText = GetText("DISPLAY_TEXTURE_HALF", "Half");
		textureQuarterText = GetText("DISPLAY_TEXTURE_QUARTER", "Quarter");
		textureEighthText = GetText("DISPLAY_TEXTURE_EIGHTH", "Eighth");
		particleDensityText = GetText("DISPLAY_PARTICLE_DENSITY", "Particle density");
		particleDensityLowText = GetText("DISPLAY_PARTICLE_DENSITY_LOW", "Low");
		particleDensityMediumText = GetText("DISPLAY_PARTICLE_DENSITY_MEDIUM", "Medium");
		particleDensityHighText = GetText("DISPLAY_PARTICLE_DENSITY_HIGH", "High");
		effectDistanceText = GetText("DISPLAY_EFFECT_DISTANCE", "Effect distance");
		effectDistanceShortText = GetText("DISPLAY_EFFECT_DISTANCE_SHORT", "Short");
		effectDistanceNormalText = GetText("DISPLAY_EFFECT_DISTANCE_NORMAL", "Normal");
		effectDistanceFarText = GetText("DISPLAY_EFFECT_DISTANCE_FAR", "Far");
		debrisTimeText = GetText("DISPLAY_DEBRIS_TIME", "Debris time");
		debrisTimeShortText = GetText("DISPLAY_DEBRIS_TIME_SHORT", "Short");
		debrisTimeNormalText = GetText("DISPLAY_DEBRIS_TIME_NORMAL", "Normal");
		debrisTimeLongText = GetText("DISPLAY_DEBRIS_TIME_LONG", "Long");
		debrisTimeOffText = GetText("DISPLAY_DEBRIS_TIME_OFF", "Off");
		dynamicLightsText = GetText("DISPLAY_DYNAMIC_LIGHTS", "Dynamic lights");
		dynamicLightsOffText = GetText("DISPLAY_DYNAMIC_LIGHTS_OFF", "Off");
		dynamicLightsLowText = GetText("DISPLAY_DYNAMIC_LIGHTS_LOW", "Low");
		dynamicLightsHighText = GetText("DISPLAY_DYNAMIC_LIGHTS_HIGH", "High");
		overlayModeText = GetText("DISPLAY_PERFORMANCE_OVERLAY", "Performance overlay");
		overlayOffText = GetText("DISPLAY_OVERLAY_OFF", "Off");
		overlayFpsText = GetText("DISPLAY_OVERLAY_FPS", "FPS");
		overlayFullText = GetText("DISPLAY_OVERLAY_FULL", "Full stats");
		frameLimitText = GetText("DISPLAY_FRAME_LIMIT", "Frame limit");
		frameLimit30Text = GetText("DISPLAY_FRAME_LIMIT_30", "30 FPS");
		frameLimit60Text = GetText("DISPLAY_FRAME_LIMIT_60", "60 FPS");
		graphicsText = GetText("DISPLAY_GRAPHICS", "Graphics");
		settingsText = GetText("SETTINGS", "Settings");
		physicsLimitText = GetText("DISPLAY_PHYSICS_LIMIT", "Physics limit");
		physicsLowText = GetText("DISPLAY_PHYSICS_LOW", "Low");
		physicsNormalText = GetText("DISPLAY_PHYSICS_NORMAL", "Normal");
		physicsHighText = GetText("DISPLAY_PHYSICS_HIGH", "High");
		zombieLimitText = GetText("DISPLAY_ZOMBIE_LIMIT", "Zombie limit");
		zombieNoLimitText = GetText("DISPLAY_ZOMBIE_NO_LIMIT", "No limit");

		UILabel fullScreenLabel = UIManager.Instance.FindLabel(root, "FullScreenLbl");
		if (fullScreenLabel != null)
		{
			UITranslatable translatable = fullScreenLabel.GetComponent<UITranslatable>();
			if (translatable != null)
			{
				translatable.ID = "DISPLAY_MODE";
			}
			fullScreenLabel.text = displayModeText;
		}
		UILabel aspectLabel = UIManager.Instance.FindLabel(root, "AspectratioLbl");
		if (aspectLabel != null)
		{
			aspectLabel.gameObject.SetActive(false);
		}
		UILabel resolutionLabel = UIManager.Instance.FindLabel(root, "ResolutionLbl");
		if (resolutionLabel != null)
		{
			resolutionLabel.gameObject.SetActive(false);
		}
		Transform settingsControls = root.Find("Controls");
		Transform existingFpsToggle = ((settingsControls != null) ? settingsControls.Find("FpsToggle") : null);
		if (existingFpsToggle != null)
		{
			existingFpsToggle.gameObject.SetActive(false);
		}

		UILabel vibrationLabel = UIManager.Instance.FindLabel(root, "VibrationLbl");
		if (vibrationLabel != null)
		{
			vibrationLabel.gameObject.SetActive(true);
			vibrationLabel.text = GetText("VIBRATION", "Vibration");
			UIAnchor vibrationLabelAnchor = vibrationLabel.GetComponent<UIAnchor>();
			if (vibrationLabelAnchor != null)
			{
				vibrationLabelAnchor.relativeOffset = new Vector2(vibrationLabelAnchor.relativeOffset.x, -0.08f);
				vibrationLabelAnchor.runOnlyOnce = false;
				vibrationLabelAnchor.enabled = true;
			}
		}
		if (vibrationToggle != null)
		{
			vibrationToggle.gameObject.SetActive(true);
			vibrationToggle.enabled = true;
			UIAnchor vibrationToggleAnchor = vibrationToggle.GetComponent<UIAnchor>();
			if (vibrationToggleAnchor != null)
			{
				vibrationToggleAnchor.relativeOffset = new Vector2(-0.16f, -0.08f);
				vibrationToggleAnchor.runOnlyOnce = false;
				vibrationToggleAnchor.enabled = true;
			}
		}
		if (fullScreenToggle != null)
		{
			fullScreenToggle.gameObject.SetActive(false);
		}
		if (resolutionPopList != null)
		{
			resolutionPopList.gameObject.SetActive(false);
		}
		if (flipYCutscenesToggle != null)
		{
			flipYCutscenesToggle.gameObject.SetActive(false);
		}
		SetLabelActive(root, "FlipYCutscenes");
		SetLabelActive(root, "UseNativeCutscenesLbl");
		if (alternativeCutscenesToggle != null)
		{
			alternativeCutscenesToggle.gameObject.SetActive(false);
		}

		SetupDisplayModePopup(root, aspectPopup, fullScreenToggle);
		SetupGraphicsPage(root, aspectPopup, backBtn, revertBtn);
		if (aspectPopup != null)
		{
			aspectPopup.gameObject.SetActive(false);
		}

		UISlider cutsceneSlider = UIManager.Instance.FindSlider(root, "CutsceneVolumeSlider");
		GameObject cutsceneObj = ((cutsceneSlider != null) ? cutsceneSlider.gameObject : musicSlider.gameObject);
		GameObject musicObj = musicSlider.gameObject;
		GameObject subtitlesObj = subtitlesToggle.gameObject;
		GameObject displayObj = displayModePopList.gameObject;
		GameObject vibrationObj = ((vibrationToggle != null) ? vibrationToggle.gameObject : displayObj);
		GameObject backObj = backBtn.gameObject;
		GameObject revertObj = ((revertBtn != null) ? revertBtn.gameObject : null);
		SetKeyNavigation(soundSlider.GetComponent<UIKeyNavigation>(), backObj, cutsceneObj, null, null);
		SetKeyNavigation((cutsceneSlider != null) ? cutsceneSlider.GetComponent<UIKeyNavigation>() : null, soundSlider.gameObject, musicObj, null, null);
		SetKeyNavigation(musicSlider.GetComponent<UIKeyNavigation>(), cutsceneObj, subtitlesObj, null, null);
		SetKeyNavigation(subtitlesToggle.GetComponent<UIKeyNavigation>(), musicObj, displayObj, null, null);
		SetKeyNavigation(EnsureKeyNavigation(displayObj), subtitlesObj, vibrationObj, null, graphicsBtnObj);
		GameObject languageObj = (languageEnabled ? languageBtnObj : null);
		SetKeyNavigation(EnsureKeyNavigation(vibrationObj), displayObj, backObj, null, graphicsBtnObj);
		SetKeyNavigation(EnsureKeyNavigation(graphicsBtnObj), vibrationObj, ((languageObj != null) ? languageObj : revertObj), backObj, null);
		SetKeyNavigation(EnsureKeyNavigation(languageObj), graphicsBtnObj, revertObj, backObj, null);
		SetKeyNavigation(backBtn.GetComponent<UIKeyNavigation>(), vibrationObj, soundSlider.gameObject, null, revertObj);
		SetKeyNavigation((revertBtn != null) ? revertBtn.GetComponent<UIKeyNavigation>() : null, ((languageObj != null) ? languageObj : graphicsBtnObj), null, backObj, null);
		LoadCurrentSettings();
		ShowGraphicsPage(false);
	}

	private void SetupGraphicsPage(Transform root, UIPopupList popupTemplate, UIButton backBtn, UIButton revertBtn)
	{
		Transform textRoot = root.Find("Text");
		Transform labelTemplate = ((textRoot != null) ? textRoot.Find("SoundText") : null);
		performanceLbl = EnsureGraphicsLabel(labelTemplate, "PerformanceLbl", performanceText, 0.27f);
		physicsLimitLbl = EnsureGraphicsLabel(labelTemplate, "PhysicsLimitLbl", physicsLimitText, 0.20f);
		zombieLimitLbl = EnsureGraphicsLabel(labelTemplate, "ZombieLimitLbl", zombieLimitText, 0.13f);
		effectsLbl = EnsureGraphicsLabel(labelTemplate, "EffectsLbl", effectsText, 0.06f);
		textureQualityLbl = EnsureGraphicsLabel(labelTemplate, "TextureQualityLbl", textureQualityText, -0.01f);
		frameLimitLbl = EnsureGraphicsLabel(labelTemplate, "FrameLimitLbl", frameLimitText, -0.08f);
		particleDensityLbl = EnsureGraphicsLabel(labelTemplate, "ParticleDensityLbl", particleDensityText, 0.27f);
		effectDistanceLbl = EnsureGraphicsLabel(labelTemplate, "EffectDistanceLbl", effectDistanceText, 0.20f);
		debrisTimeLbl = EnsureGraphicsLabel(labelTemplate, "DebrisTimeLbl", debrisTimeText, 0.13f);
		dynamicLightsLbl = EnsureGraphicsLabel(labelTemplate, "DynamicLightsLbl", dynamicLightsText, 0.06f);
		overlayModeLbl = EnsureGraphicsLabel(labelTemplate, "OverlayModeLbl", overlayModeText, -0.01f);
		UIButton languageBtn = UIManager.Instance.FindButton(root, "LanguageBtn");
		languageEnabled = Data.LANGUAGE_SELECTION_ENABLED;
		languageBtnObj = ((languageBtn != null) ? languageBtn.gameObject : null);
		SetupGraphicsButton(root, languageBtn);
		SetupPerformancePopup(root, popupTemplate, 0.26f);
		SetupPhysicsPopup(root, popupTemplate, 0.195f);
		SetupZombiePopup(root, popupTemplate, 0.125f);
		SetupEffectsPopup(root, popupTemplate, 0.055f);
		SetupTextureQualityPopup(root, popupTemplate, -0.015f);
		SetupFrameLimitPopup(root, popupTemplate, -0.085f);
		SetupParticleDensityPopup(root, popupTemplate, 0.26f);
		SetupEffectDistancePopup(root, popupTemplate, 0.195f);
		SetupDebrisTimePopup(root, popupTemplate, 0.125f);
		SetupDynamicLightsPopup(root, popupTemplate, 0.055f);
		SetupOverlayModePopup(root, popupTemplate, -0.015f);
		SetupGraphicsScrollBar(root);
		headerLabel = UIManager.Instance.FindLabel(root, "HeaderLabel");
		backBtnObj = ((backBtn != null) ? backBtn.gameObject : null);
		revertBtnObj = ((revertBtn != null) ? revertBtn.gameObject : null);
		graphicsBtnObj = ((graphicsBtn != null) ? graphicsBtn.gameObject : null);
		performancePopupObj = ((performancePopList != null) ? performancePopList.gameObject : null);
		physicsPopupObj = ((physicsLimitPopList != null) ? physicsLimitPopList.gameObject : null);
		zombiePopupObj = ((zombieLimitPopList != null) ? zombieLimitPopList.gameObject : null);
		effectsPopupObj = ((effectsPopList != null) ? effectsPopList.gameObject : null);
		textureQualityPopupObj = ((textureQualityPopList != null) ? textureQualityPopList.gameObject : null);
		frameLimitPopupObj = ((frameLimitPopList != null) ? frameLimitPopList.gameObject : null);
		particleDensityPopupObj = ((particleDensityPopList != null) ? particleDensityPopList.gameObject : null);
		effectDistancePopupObj = ((effectDistancePopList != null) ? effectDistancePopList.gameObject : null);
		debrisTimePopupObj = ((debrisTimePopList != null) ? debrisTimePopList.gameObject : null);
		dynamicLightsPopupObj = ((dynamicLightsPopList != null) ? dynamicLightsPopList.gameObject : null);
		overlayModePopupObj = ((overlayModePopList != null) ? overlayModePopList.gameObject : null);
		List<GameObject> list = new List<GameObject>();
		AddLabelObject(list, root, "SoundText");
		AddLabelObject(list, root, "CutsceneText");
		AddLabelObject(list, root, "Musictext");
		AddLabelObject(list, root, "Subtitles");
		AddLabelObject(list, root, "VibrationLbl");
		AddLabelObject(list, root, "FullScreenLbl");
		AddSliderObject(list, root, "SoundVolumeSlider");
		AddSliderObject(list, root, "CutsceneVolumeSlider");
		AddSliderObject(list, root, "MusicVolumeSlider");
		AddToggleObject(list, root, "SubtitlesToggle");
		AddToggleObject(list, root, "VibrationToggle");
		AddPopupObject(list, root, "DisplayModePopupList");
		mainPageObjects = list.ToArray();
		List<GameObject> list2 = new List<GameObject>();
		AddObject(list2, performanceLbl);
		AddObject(list2, physicsLimitLbl);
		AddObject(list2, zombieLimitLbl);
		AddObject(list2, effectsLbl);
		AddObject(list2, textureQualityLbl);
		AddObject(list2, frameLimitLbl);
		AddObject(list2, particleDensityLbl);
		AddObject(list2, effectDistanceLbl);
		AddObject(list2, debrisTimeLbl);
		AddObject(list2, dynamicLightsLbl);
		AddObject(list2, overlayModeLbl);
		AddObject(list2, performancePopList);
		AddObject(list2, physicsLimitPopList);
		AddObject(list2, zombieLimitPopList);
		AddObject(list2, effectsPopList);
		AddObject(list2, textureQualityPopList);
		AddObject(list2, frameLimitPopList);
		AddObject(list2, particleDensityPopList);
		AddObject(list2, effectDistancePopList);
		AddObject(list2, debrisTimePopList);
		AddObject(list2, dynamicLightsPopList);
		AddObject(list2, overlayModePopList);
		if (graphicsScrollBarObj != null)
		{
			list2.Add(graphicsScrollBarObj);
		}
		graphicsPageObjects = list2.ToArray();
		graphicsLabels = new UILabel[11] { performanceLbl, physicsLimitLbl, zombieLimitLbl, effectsLbl, textureQualityLbl, frameLimitLbl, particleDensityLbl, effectDistanceLbl, debrisTimeLbl, dynamicLightsLbl, overlayModeLbl };
		graphicsPopups = new UIPopupList[11] { performancePopList, physicsLimitPopList, zombieLimitPopList, effectsPopList, textureQualityPopList, frameLimitPopList, particleDensityPopList, effectDistancePopList, debrisTimePopList, dynamicLightsPopList, overlayModePopList };
		graphicsScrollRow = 0;
		ApplyGraphicsScroll();
		ApplyGraphicsNavigation();
	}

	private UILabel EnsureGraphicsLabel(Transform templateTransform, string name, string text, float anchorY, float anchorX = -0.22f, float width = 0f)
	{
		UILabel label = null;
		if (templateTransform != null)
		{
			Transform parent = templateTransform.parent;
			Transform existing = ((parent != null) ? parent.Find(name) : null);
			if (existing != null)
			{
				label = existing.GetComponent<UILabel>();
			}
			else
			{
				GameObject clone = UnityEngine.Object.Instantiate(templateTransform.gameObject);
				clone.name = name;
				clone.transform.SetParent(parent, false);
				clone.transform.localScale = templateTransform.localScale;
				clone.transform.localRotation = Quaternion.identity;
				clone.transform.localPosition = templateTransform.localPosition;
				UIAnchor anchor = clone.GetComponent<UIAnchor>();
				if (anchor != null)
				{
					anchor.relativeOffset = new Vector2(anchorX, anchorY);
					anchor.runOnlyOnce = false;
					anchor.enabled = true;
				}
				UITranslatable translatable = clone.GetComponent<UITranslatable>();
				if (translatable != null)
				{
					UnityEngine.Object.DestroyImmediate(translatable);
				}
				label = clone.GetComponent<UILabel>();
			}
		}
		if (label != null)
		{
			label.text = text;
			if (width > 0f)
			{
				label.width = Mathf.RoundToInt(width);
			}
		}
		return label;
	}

	private void SetupGraphicsButton(Transform root, UIButton template)
	{
		Transform existing = root.Find("GraphicsBtn");
		if (existing != null)
		{
			graphicsBtn = existing.GetComponent<UIButton>();
		}
		else if (template != null)
		{
			GameObject clone = UnityEngine.Object.Instantiate(template.gameObject);
			clone.name = "GraphicsBtn";
			clone.transform.SetParent(template.transform.parent, false);
			clone.transform.localScale = template.transform.localScale;
			clone.transform.localRotation = Quaternion.identity;
			clone.transform.localPosition = template.transform.localPosition;
			UIAnchor anchor = clone.GetComponent<UIAnchor>();
			if (anchor != null)
			{
				anchor.relativeOffset = new Vector2(0.32f, -0.155f);
				anchor.runOnlyOnce = false;
				anchor.enabled = true;
			}
			graphicsBtn = clone.GetComponent<UIButton>();
			if (graphicsBtn != null)
			{
				graphicsBtn.enabled = true;
				graphicsBtn.isEnabled = true;
			}
		}
		if (graphicsBtn != null)
		{
			Transform labelTransform = graphicsBtn.transform.Find("label");
			if (labelTransform != null)
			{
				UILabel label = labelTransform.GetComponent<UILabel>();
				if (label != null)
				{
					UITranslatable translatable = label.GetComponent<UITranslatable>();
					if (translatable != null)
					{
						translatable.enabled = false;
						UnityEngine.Object.DestroyImmediate(translatable);
					}
					label.text = GetText("DISPLAY_GRAPHICS_BUTTON", "Graphics settings");
				}
			}
			UIManager.Instance.AddClickEvent(graphicsBtn, OnOpenGraphics);
		}
	}

	private UIPopupList EnsureGraphicsPopup(Transform root, UIPopupList template, string name, float anchorY, float anchorX = -0.08f)
	{
		Transform controls = root.Find("Controls");
		if (controls == null)
		{
			return null;
		}
		Transform existing = controls.Find(name);
		if (existing != null)
		{
			return existing.GetComponent<UIPopupList>();
		}
		if (template == null)
		{
			return null;
		}
		GameObject clone = UnityEngine.Object.Instantiate(template.gameObject);
		clone.name = name;
		clone.transform.SetParent(template.transform.parent, false);
		clone.transform.localScale = template.transform.localScale;
		clone.transform.localRotation = Quaternion.identity;
		clone.transform.localPosition = template.transform.localPosition;
		UIAnchor anchor = clone.GetComponent<UIAnchor>();
		if (anchor != null)
		{
			anchor.relativeOffset = new Vector2(anchorX, anchorY);
			anchor.runOnlyOnce = false;
			anchor.enabled = true;
		}
		UIPopupList popup = clone.GetComponent<UIPopupList>();
		if (popup != null && popup.onChange != null)
		{
			popup.onChange.Clear();
		}
		return popup;
	}

	private void SetupPhysicsPopup(Transform root, UIPopupList template, float anchorY)
	{
		physicsLimitPopList = EnsureGraphicsPopup(root, template, "PhysicsLimitPopupList", anchorY);
		if (physicsLimitPopList == null)
		{
			return;
		}
		physicsLimitLabel = null;
		Transform labelTransform = physicsLimitPopList.transform.Find("Label");
		if (labelTransform != null)
		{
			physicsLimitLabel = labelTransform.GetComponent<UILabel>();
		}
		if (physicsLimitPopList.onChange != null)
		{
			physicsLimitPopList.onChange.Clear();
			if (physicsLimitLabel != null)
			{
				EventDelegate.Add(physicsLimitPopList.onChange, physicsLimitLabel.SetCurrentSelection);
			}
		}
		physicsLimitPopList.items.Clear();
		physicsLimitPopList.items.Add(physicsLowText);
		physicsLimitPopList.items.Add(physicsNormalText);
		physicsLimitPopList.items.Add(physicsHighText);
		physicsLimitPopList.value = GetPhysicsLimitText(WiiUOptions.PhysicsLimit);
		if (physicsLimitLabel != null)
		{
			physicsLimitLabel.text = physicsLimitPopList.value;
		}
		EventDelegate.Add(physicsLimitPopList.onChange, OnChangePhysicsLimit);
	}

	private void SetupZombiePopup(Transform root, UIPopupList template, float anchorY)
	{
		zombieLimitPopList = EnsureGraphicsPopup(root, template, "ZombieLimitPopupList", anchorY);
		if (zombieLimitPopList == null)
		{
			return;
		}
		zombieLimitLabel = null;
		Transform labelTransform = zombieLimitPopList.transform.Find("Label");
		if (labelTransform != null)
		{
			zombieLimitLabel = labelTransform.GetComponent<UILabel>();
		}
		if (zombieLimitPopList.onChange != null)
		{
			zombieLimitPopList.onChange.Clear();
			if (zombieLimitLabel != null)
			{
				EventDelegate.Add(zombieLimitPopList.onChange, zombieLimitLabel.SetCurrentSelection);
			}
		}
		zombieLimitPopList.items.Clear();
		zombieLimitPopList.items.Add(zombieNoLimitText);
		for (int i = 1; i < WiiUOptions.ZombieLimitValues.Length; i++)
		{
			zombieLimitPopList.items.Add(WiiUOptions.ZombieLimitValues[i].ToString());
		}
		zombieLimitPopList.value = GetZombieLimitText(WiiUOptions.ZombieLimitIndex);
		if (zombieLimitLabel != null)
		{
			zombieLimitLabel.text = zombieLimitPopList.value;
		}
		EventDelegate.Add(zombieLimitPopList.onChange, OnChangeZombieLimit);
	}

	private UIPopupList PrepareGraphicsPopup(Transform root, UIPopupList template, string name, float anchorY, out UILabel label, float anchorX = -0.08f)
	{
		UIPopupList popup = EnsureGraphicsPopup(root, template, name, anchorY, anchorX);
		label = null;
		if (popup == null)
		{
			return null;
		}
		Transform labelTransform = popup.transform.Find("Label");
		if (labelTransform != null)
		{
			label = labelTransform.GetComponent<UILabel>();
		}
		if (popup.onChange != null)
		{
			popup.onChange.Clear();
			if (label != null)
			{
				EventDelegate.Add(popup.onChange, label.SetCurrentSelection);
			}
		}
		popup.items.Clear();
		return popup;
	}

	private void SetupPerformancePopup(Transform root, UIPopupList template, float anchorY)
	{
		UILabel label;
		performancePopList = PrepareGraphicsPopup(root, template, "PerformancePopupList", anchorY, out label);
		performanceLabel = label;
		if (performancePopList == null)
		{
			return;
		}
		performancePopList.items.Add(performanceFastText);
		performancePopList.items.Add(performanceBalancedText);
		performancePopList.items.Add(performanceQualityText);
		performancePopList.items.Add(performanceCustomText);
		performancePopList.value = GetPerformancePresetText(WiiUOptions.PerformancePreset);
		if (performanceLabel != null)
		{
			performanceLabel.text = performancePopList.value;
		}
		EventDelegate.Add(performancePopList.onChange, OnChangePerformancePreset);
	}

	private void SetupEffectsPopup(Transform root, UIPopupList template, float anchorY)
	{
		UILabel label;
		effectsPopList = PrepareGraphicsPopup(root, template, "EffectsPopupList", anchorY, out label);
		effectsLabel = label;
		if (effectsPopList == null)
		{
			return;
		}
		effectsPopList.items.Add(effectsLowText);
		effectsPopList.items.Add(effectsNormalText);
		effectsPopList.items.Add(effectsHighText);
		effectsPopList.value = GetEffectsQualityText(WiiUOptions.EffectsQuality);
		if (effectsLabel != null)
		{
			effectsLabel.text = effectsPopList.value;
		}
		EventDelegate.Add(effectsPopList.onChange, OnChangeEffectsQuality);
	}

	private void SetupTextureQualityPopup(Transform root, UIPopupList template, float anchorY)
	{
		UILabel label;
		textureQualityPopList = PrepareGraphicsPopup(root, template, "TextureQualityPopupList", anchorY, out label);
		textureQualityLabel = label;
		if (textureQualityPopList == null)
		{
			return;
		}
		textureQualityPopList.items.Add(textureFullText);
		textureQualityPopList.items.Add(textureHalfText);
		textureQualityPopList.items.Add(textureQuarterText);
		textureQualityPopList.items.Add(textureEighthText);
		textureQualityPopList.value = GetTextureQualityText(WiiUOptions.TextureQuality);
		if (textureQualityLabel != null)
		{
			textureQualityLabel.text = textureQualityPopList.value;
		}
		EventDelegate.Add(textureQualityPopList.onChange, OnChangeTextureQuality);
	}

	private void SetupFrameLimitPopup(Transform root, UIPopupList template, float anchorY)
	{
		UILabel label;
		frameLimitPopList = PrepareGraphicsPopup(root, template, "FrameLimitPopupList", anchorY, out label);
		frameLimitLabel = label;
		if (frameLimitPopList == null)
		{
			return;
		}
		frameLimitPopList.items.Add(frameLimit30Text);
		frameLimitPopList.items.Add(frameLimit60Text);
		frameLimitPopList.value = GetFrameLimitText(WiiUOptions.FrameLimit);
		if (frameLimitLabel != null)
		{
			frameLimitLabel.text = frameLimitPopList.value;
		}
		EventDelegate.Add(frameLimitPopList.onChange, OnChangeFrameLimit);
	}

	private void SetupParticleDensityPopup(Transform root, UIPopupList template, float anchorY, float anchorX = -0.08f)
	{
		UILabel label;
		particleDensityPopList = PrepareGraphicsPopup(root, template, "ParticleDensityPopupList", anchorY, out label, anchorX);
		particleDensityLabel = label;
		if (particleDensityPopList == null)
		{
			return;
		}
		particleDensityPopList.items.Add(particleDensityLowText);
		particleDensityPopList.items.Add(particleDensityMediumText);
		particleDensityPopList.items.Add(particleDensityHighText);
		particleDensityPopList.value = GetParticleDensityText(WiiUOptions.ParticleDensity);
		if (particleDensityLabel != null)
		{
			particleDensityLabel.text = particleDensityPopList.value;
		}
		EventDelegate.Add(particleDensityPopList.onChange, OnChangeParticleDensity);
	}

	private void SetupEffectDistancePopup(Transform root, UIPopupList template, float anchorY, float anchorX = -0.08f)
	{
		UILabel label;
		effectDistancePopList = PrepareGraphicsPopup(root, template, "EffectDistancePopupList", anchorY, out label, anchorX);
		effectDistanceLabel = label;
		if (effectDistancePopList == null)
		{
			return;
		}
		effectDistancePopList.items.Add(effectDistanceShortText);
		effectDistancePopList.items.Add(effectDistanceNormalText);
		effectDistancePopList.items.Add(effectDistanceFarText);
		effectDistancePopList.value = GetEffectDistanceText(WiiUOptions.EffectDistance);
		if (effectDistanceLabel != null)
		{
			effectDistanceLabel.text = effectDistancePopList.value;
		}
		EventDelegate.Add(effectDistancePopList.onChange, OnChangeEffectDistance);
	}

	private void SetupDebrisTimePopup(Transform root, UIPopupList template, float anchorY, float anchorX = -0.08f)
	{
		UILabel label;
		debrisTimePopList = PrepareGraphicsPopup(root, template, "DebrisTimePopupList", anchorY, out label, anchorX);
		debrisTimeLabel = label;
		if (debrisTimePopList == null)
		{
			return;
		}
		debrisTimePopList.items.Add(debrisTimeShortText);
		debrisTimePopList.items.Add(debrisTimeNormalText);
		debrisTimePopList.items.Add(debrisTimeLongText);
		debrisTimePopList.items.Add(debrisTimeOffText);
		debrisTimePopList.value = GetDebrisTimeText(WiiUOptions.DebrisTime);
		if (debrisTimeLabel != null)
		{
			debrisTimeLabel.text = debrisTimePopList.value;
		}
		EventDelegate.Add(debrisTimePopList.onChange, OnChangeDebrisTime);
	}

	private void SetupDynamicLightsPopup(Transform root, UIPopupList template, float anchorY, float anchorX = -0.08f)
	{
		UILabel label;
		dynamicLightsPopList = PrepareGraphicsPopup(root, template, "DynamicLightsPopupList", anchorY, out label, anchorX);
		dynamicLightsLabel = label;
		if (dynamicLightsPopList == null)
		{
			return;
		}
		dynamicLightsPopList.items.Add(dynamicLightsOffText);
		dynamicLightsPopList.items.Add(dynamicLightsLowText);
		dynamicLightsPopList.items.Add(dynamicLightsHighText);
		dynamicLightsPopList.value = GetDynamicLightsText(WiiUOptions.DynamicLights);
		if (dynamicLightsLabel != null)
		{
			dynamicLightsLabel.text = dynamicLightsPopList.value;
		}
		EventDelegate.Add(dynamicLightsPopList.onChange, OnChangeDynamicLights);
	}

	private void SetupOverlayModePopup(Transform root, UIPopupList template, float anchorY, float anchorX = -0.08f)
	{
		UILabel label;
		overlayModePopList = PrepareGraphicsPopup(root, template, "OverlayModePopupList", anchorY, out label, anchorX);
		overlayModeLabel = label;
		if (overlayModePopList == null)
		{
			return;
		}
		overlayModePopList.items.Add(overlayOffText);
		overlayModePopList.items.Add(overlayFpsText);
		overlayModePopList.items.Add(overlayFullText);
		overlayModePopList.value = GetOverlayModeText(WiiUOptions.OverlayMode);
		if (overlayModeLabel != null)
		{
			overlayModeLabel.text = overlayModePopList.value;
		}
		EventDelegate.Add(overlayModePopList.onChange, OnChangeOverlayMode);
	}

	private void ShowGraphicsPage(bool show)
	{
		graphicsPageOpen = show;
		if (mainPageObjects != null)
		{
			for (int i = 0; i < mainPageObjects.Length; i++)
			{
				if (mainPageObjects[i] != null)
				{
					mainPageObjects[i].SetActive(!show);
				}
			}
		}
		if (graphicsPageObjects != null)
		{
			for (int i = 0; i < graphicsPageObjects.Length; i++)
			{
				if (graphicsPageObjects[i] != null)
				{
					graphicsPageObjects[i].SetActive(show);
				}
			}
		}
		if (graphicsBtn != null)
		{
			graphicsBtn.gameObject.SetActive(!show);
		}
		if (languageBtnObj != null)
		{
			languageBtnObj.SetActive(!show && languageEnabled);
		}
		if (headerLabel != null)
		{
			headerLabel.text = (show ? graphicsText : settingsText);
		}
		if (show)
		{
			ApplyGraphicsScroll();
			ApplyGraphicsNavigation();
		}
		else
		{
			ApplyMainNavigation();
		}
	}

	private void ApplyMainNavigation()
	{
		GameObject displayObj = ((displayModePopList != null) ? displayModePopList.gameObject : null);
		GameObject vibrationObj = ((vibrationToggle != null) ? vibrationToggle.gameObject : displayObj);
		if (vibrationObj != null)
		{
			SetKeyNavigation(EnsureKeyNavigation(vibrationObj), displayObj, backBtnObj, null, graphicsBtnObj);
		}
		if (displayObj != null)
		{
			SetKeyNavigation(EnsureKeyNavigation(displayObj), ((subtitlesToggle != null) ? subtitlesToggle.gameObject : null), vibrationObj, null, graphicsBtnObj);
		}
		if (backBtnObj != null)
		{
			SetKeyNavigation(EnsureKeyNavigation(backBtnObj), vibrationObj, ((soundSlider != null) ? soundSlider.gameObject : null), null, revertBtnObj);
		}
		GameObject languageObj = (languageEnabled ? languageBtnObj : null);
		if (languageObj != null)
		{
			SetKeyNavigation(EnsureKeyNavigation(languageObj), graphicsBtnObj, revertBtnObj, backBtnObj, null);
		}
		if (revertBtnObj != null)
		{
			SetKeyNavigation(EnsureKeyNavigation(revertBtnObj), ((languageObj != null) ? languageObj : graphicsBtnObj), null, backBtnObj, null);
		}
		if (graphicsBtnObj != null)
		{
			SetKeyNavigation(EnsureKeyNavigation(graphicsBtnObj), vibrationObj, ((languageObj != null) ? languageObj : revertBtnObj), backBtnObj, null);
		}
	}

	private void ApplyGraphicsNavigation()
	{
		if (graphicsPopups == null)
		{
			return;
		}
		GameObject[] rows = new GameObject[graphicsPopups.Length];
		for (int i = 0; i < graphicsPopups.Length; i++)
		{
			if (graphicsPopups[i] != null)
			{
				rows[i] = graphicsPopups[i].gameObject;
			}
		}
		for (int j = 0; j < rows.Length; j++)
		{
			if (rows[j] == null)
			{
				continue;
			}
			UIKeyNavigation nav = EnsureKeyNavigation(rows[j]);
			nav.onUp = ((j == 0) ? backBtnObj : rows[j - 1]);
			nav.onDown = ((j == rows.Length - 1) ? revertBtnObj : rows[j + 1]);
			nav.onLeft = null;
			nav.onRight = null;
		}
		GameObject firstRow = ((rows.Length > 0) ? rows[0] : null);
		GameObject lastRow = ((rows.Length > 0) ? rows[rows.Length - 1] : null);
		if (backBtnObj != null)
		{
			SetKeyNavigation(EnsureKeyNavigation(backBtnObj), firstRow, firstRow, null, revertBtnObj);
		}
		if (revertBtnObj != null)
		{
			SetKeyNavigation(EnsureKeyNavigation(revertBtnObj), lastRow, null, backBtnObj, null);
		}
		UpdateGraphicsBottomNavigation();
	}

	private void ApplyGraphicsScroll()
	{
		if (graphicsPopups == null)
		{
			return;
		}
		int maxScroll = Mathf.Max(0, graphicsPopups.Length - GraphicsVisibleRows);
		graphicsScrollRow = Mathf.Clamp(graphicsScrollRow, 0, maxScroll);
		for (int i = 0; i < graphicsPopups.Length; i++)
		{
			int slot = i - graphicsScrollRow;
			bool visible = slot >= 0 && slot < GraphicsVisibleRows;
			if (graphicsLabels != null && i < graphicsLabels.Length && graphicsLabels[i] != null)
			{
				SetGraphicsAnchor(graphicsLabels[i].gameObject, GraphicsLabelAnchorX, visible ? GraphicsLabelSlotY[slot] : GraphicsHiddenAnchorY);
			}
			if (graphicsPopups[i] != null)
			{
				SetGraphicsAnchor(graphicsPopups[i].gameObject, GraphicsPopupAnchorX, visible ? GraphicsPopupSlotY[slot] : GraphicsHiddenAnchorY);
			}
		}
		UpdateGraphicsScrollBar(maxScroll);
		UpdateGraphicsBottomNavigation();
	}

	private void UpdateGraphicsScrollBar(int maxScroll)
	{
		if (graphicsScrollThumb == null)
		{
			return;
		}
		int totalRows = ((graphicsPopups != null) ? graphicsPopups.Length : 0);
		float visibleRatio = ((totalRows > 0) ? ((float)GraphicsVisibleRows / (float)totalRows) : 1f);
		int thumbHeight = Mathf.Clamp(Mathf.RoundToInt(GraphicsScrollTrackHeight * visibleRatio), 40, GraphicsScrollTrackHeight);
		graphicsScrollThumb.SetDimensions(graphicsScrollThumb.width, thumbHeight);
		float travel = (GraphicsScrollTrackHeight - thumbHeight) * 0.5f;
		float t = ((maxScroll > 0) ? ((float)graphicsScrollRow / (float)maxScroll) : 0f);
		graphicsScrollThumb.transform.localPosition = new Vector3(0f, Mathf.Round(Mathf.Lerp(travel, 0f - travel, t)), 0f);
	}

	private void SetupGraphicsScrollBar(Transform root)
	{
		Transform window = root.Find("Window");
		Transform existing = root.Find("GraphicsScrollBar");
		if (existing != null)
		{
			graphicsScrollBarObj = existing.gameObject;
			Transform existingTrack = existing.Find("Track");
			if (existingTrack != null)
			{
				graphicsScrollTrack = existingTrack.GetComponent<UISprite>();
			}
			Transform existingThumb = existing.Find("Thumb");
			if (existingThumb != null)
			{
				graphicsScrollThumb = existingThumb.GetComponent<UISprite>();
			}
		}
		if (graphicsScrollBarObj == null)
		{
			graphicsScrollBarObj = new GameObject("GraphicsScrollBar");
			graphicsScrollBarObj.layer = root.gameObject.layer;
			graphicsScrollBarObj.transform.SetParent(root, false);
		}
		UIAnchor anchor = graphicsScrollBarObj.GetComponent<UIAnchor>();
		if (anchor == null)
		{
			anchor = graphicsScrollBarObj.AddComponent<UIAnchor>();
		}
		anchor.container = ((window != null) ? window.gameObject : null);
		anchor.side = UIAnchor.Side.Center;
		anchor.relativeOffset = new Vector2(GraphicsScrollBarAnchorX, GraphicsScrollBarAnchorY);
		anchor.runOnlyOnce = false;
		anchor.enabled = true;
		UIAtlas atlas = null;
		if (musicSlider != null)
		{
			UISprite sourceSprite = musicSlider.GetComponent<UISprite>();
			if (sourceSprite != null)
			{
				atlas = sourceSprite.atlas;
			}
		}
		if (atlas == null)
		{
			UISprite fallbackSprite = root.GetComponentInChildren<UISprite>();
			if (fallbackSprite != null)
			{
				atlas = fallbackSprite.atlas;
			}
		}
		if (graphicsScrollTrack == null)
		{
			GameObject trackObj = new GameObject("Track");
			trackObj.layer = root.gameObject.layer;
			trackObj.transform.SetParent(graphicsScrollBarObj.transform, false);
			graphicsScrollTrack = trackObj.AddComponent<UISprite>();
			graphicsScrollTrack.atlas = atlas;
			graphicsScrollTrack.spriteName = "SliderBar";
			graphicsScrollTrack.SetDimensions(12, GraphicsScrollTrackHeight);
			graphicsScrollTrack.color = new Color(0f, 0f, 0f, 0.55f);
			graphicsScrollTrack.depth = 16;
		}
		if (graphicsScrollThumb == null)
		{
			GameObject thumbObj = new GameObject("Thumb");
			thumbObj.layer = root.gameObject.layer;
			thumbObj.transform.SetParent(graphicsScrollBarObj.transform, false);
			graphicsScrollThumb = thumbObj.AddComponent<UISprite>();
			graphicsScrollThumb.atlas = atlas;
			graphicsScrollThumb.spriteName = "SliderButton";
			graphicsScrollThumb.SetDimensions(16, 150);
			graphicsScrollThumb.color = new Color(0.9f, 0.89f, 0.75f, 1f);
			graphicsScrollThumb.depth = 17;
		}
		graphicsScrollTrack.transform.localPosition = Vector3.zero;
		graphicsScrollBarObj.SetActive(false);
	}

	private void UpdateGraphicsBottomNavigation()
	{
		if (graphicsPopups == null)
		{
			return;
		}
		int firstSlot = Mathf.Clamp(graphicsScrollRow, 0, graphicsPopups.Length - 1);
		int lastSlot = Mathf.Min(firstSlot + GraphicsVisibleRows - 1, graphicsPopups.Length - 1);
		GameObject bottomRow = null;
		for (int i = lastSlot; i >= firstSlot; i--)
		{
			if (graphicsPopups[i] != null)
			{
				bottomRow = graphicsPopups[i].gameObject;
				break;
			}
		}
		if (backBtnObj != null)
		{
			EnsureKeyNavigation(backBtnObj).onUp = bottomRow;
		}
		if (revertBtnObj != null)
		{
			EnsureKeyNavigation(revertBtnObj).onUp = bottomRow;
		}
	}

	private void ScrollGraphicsToSelected()
	{
		if (!graphicsPageOpen || graphicsPopups == null)
		{
			return;
		}
		GameObject selected = UICamera.selectedObject;
		if (selected == null)
		{
			return;
		}
		int index = -1;
		for (int i = 0; i < graphicsPopups.Length; i++)
		{
			if (graphicsPopups[i] != null && graphicsPopups[i].gameObject == selected)
			{
				index = i;
				break;
			}
		}
		if (index < 0)
		{
			return;
		}
		int maxScroll = Mathf.Max(0, graphicsPopups.Length - GraphicsVisibleRows);
		int newScroll = graphicsScrollRow;
		if (index < newScroll)
		{
			newScroll = index;
		}
		else if (index >= newScroll + GraphicsVisibleRows)
		{
			newScroll = index - GraphicsVisibleRows + 1;
		}
		newScroll = Mathf.Clamp(newScroll, 0, maxScroll);
		if (newScroll != graphicsScrollRow)
		{
			graphicsScrollRow = newScroll;
			ApplyGraphicsScroll();
		}
	}

	private static void SetGraphicsAnchor(GameObject gameObject, float anchorX, float anchorY)
	{
		if (gameObject == null)
		{
			return;
		}
		UIAnchor anchor = gameObject.GetComponent<UIAnchor>();
		if (anchor != null)
		{
			anchor.relativeOffset = new Vector2(anchorX, anchorY);
			anchor.runOnlyOnce = false;
			anchor.enabled = true;
		}
	}

	private static UIKeyNavigation EnsureKeyNavigation(GameObject gameObject)
	{
		if (gameObject == null)
		{
			return null;
		}
		UIKeyNavigation nav = gameObject.GetComponent<UIKeyNavigation>();
		if (nav == null)
		{
			nav = gameObject.AddComponent<UIKeyNavigation>();
		}
		return nav;
	}

	private static void AddObject(List<GameObject> list, Component component)
	{
		if (component != null)
		{
			list.Add(component.gameObject);
		}
	}

	private static void AddLabelObject(List<GameObject> list, Transform root, string name)
	{
		AddObject(list, UIManager.Instance.FindLabel(root, name));
	}

	private static void AddSliderObject(List<GameObject> list, Transform root, string name)
	{
		AddObject(list, UIManager.Instance.FindSlider(root, name));
	}

	private static void AddToggleObject(List<GameObject> list, Transform root, string name)
	{
		AddObject(list, UIManager.Instance.FindToggle(root, name));
	}

	private static void AddPopupObject(List<GameObject> list, Transform root, string name)
	{
		AddObject(list, UIManager.Instance.FindPopupList(root, name));
	}

	private void SetupDisplayModePopup(Transform root, UIPopupList template, UIToggle fullScreenToggle)
	{
		Transform controls = root.Find("Controls");
		Transform existing = ((controls != null) ? controls.Find("DisplayModePopupList") : null);
		if (existing != null)
		{
			displayModePopList = existing.GetComponent<UIPopupList>();
		}
		else if (template != null)
		{
			GameObject clone = UnityEngine.Object.Instantiate(template.gameObject);
			clone.name = "DisplayModePopupList";
			clone.transform.SetParent(template.transform.parent, false);
			clone.transform.localScale = template.transform.localScale;
			clone.transform.localRotation = Quaternion.identity;
			Vector3 pos = template.transform.localPosition;
			if (fullScreenToggle != null)
			{
				pos.y = fullScreenToggle.transform.localPosition.y;
			}
			clone.transform.localPosition = pos;
			UIAnchor anchor = clone.GetComponent<UIAnchor>();
			if (anchor != null)
			{
				anchor.relativeOffset = new Vector2(-0.08f, -0.01f);
				anchor.runOnlyOnce = false;
				anchor.enabled = true;
			}
			displayModePopList = clone.GetComponent<UIPopupList>();
			if (displayModePopList != null && displayModePopList.onChange != null)
			{
				displayModePopList.onChange.Clear();
			}
		}
		if (displayModePopList == null)
		{
			return;
		}
		displayModeLabel = null;
		Transform labelTransform = displayModePopList.transform.Find("Label");
		if (labelTransform != null)
		{
			displayModeLabel = labelTransform.GetComponent<UILabel>();
		}
		if (displayModePopList.onChange != null)
		{
			displayModePopList.onChange.Clear();
			if (displayModeLabel != null)
			{
				EventDelegate.Add(displayModePopList.onChange, displayModeLabel.SetCurrentSelection);
			}
		}
		displayModePopList.items.Clear();
		displayModePopList.items.Add(displayTVGamePadText);
		displayModePopList.items.Add(displayTVOnlyText);
		displayModePopList.items.Add(displayGamePadOnlyText);
		int mode = WiiUOptions.DisplayMode;
		displayModePopList.value = ((mode == WiiUOptions.DisplayTVOnly) ? displayTVOnlyText : ((mode == WiiUOptions.DisplayGamePadOnly) ? displayGamePadOnlyText : displayTVGamePadText));
		if (displayModeLabel != null)
		{
			displayModeLabel.text = displayModePopList.value;
		}
		EventDelegate.Add(displayModePopList.onChange, OnChangeDisplayMode);
	}

	private static void SetKeyNavigation(UIKeyNavigation nav, GameObject up, GameObject down, GameObject left, GameObject right)
	{
		if (!(nav == null))
		{
			nav.onUp = up;
			nav.onDown = down;
			nav.onLeft = left;
			nav.onRight = right;
		}
	}

	private void OnChangeDisplayMode()
	{
		if (displayModePopList == null)
		{
			return;
		}
		if (displayModeLabel != null)
		{
			displayModeLabel.text = displayModePopList.value;
		}
		if (updatingUi)
		{
			return;
		}
		int num = displayModePopList.items.IndexOf(displayModePopList.value);
		if (num < 0)
		{
			num = WiiUOptions.DisplayTVAndGamePad;
		}
		if (WiiUOptions.DisplayMode != num)
		{
			WiiUOptions.DisplayMode = num;
			RefreshPerformancePresetDisplay();
		}
	}

	private void OnChangePerformancePreset()
	{
		if (performancePopList == null)
		{
			return;
		}
		if (performanceLabel != null)
		{
			performanceLabel.text = performancePopList.value;
		}
		if (updatingUi)
		{
			return;
		}
		int index = performancePopList.items.IndexOf(performancePopList.value);
		if (index < 0)
		{
			return;
		}
		if (index >= WiiUOptions.PerformanceCustom)
		{
			WiiUOptions.PerformancePreset = WiiUOptions.PerformanceCustom;
			return;
		}
		WiiUOptions.PerformancePreset = index;
		RefreshGraphicsControls();
	}

	private void OnChangeEffectsQuality()
	{
		if (effectsPopList == null)
		{
			return;
		}
		if (effectsLabel != null)
		{
			effectsLabel.text = effectsPopList.value;
		}
		if (updatingUi)
		{
			return;
		}
		int index = effectsPopList.items.IndexOf(effectsPopList.value);
		if (index < 0)
		{
			index = WiiUOptions.EffectsNormal;
		}
		if (WiiUOptions.EffectsQuality != index)
		{
			WiiUOptions.EffectsQuality = index;
			RefreshPerformancePresetDisplay();
		}
	}

	private void OnChangeParticleDensity()
	{
		if (particleDensityPopList == null)
		{
			return;
		}
		if (particleDensityLabel != null)
		{
			particleDensityLabel.text = particleDensityPopList.value;
		}
		if (updatingUi)
		{
			return;
		}
		int index = particleDensityPopList.items.IndexOf(particleDensityPopList.value);
		if (index < 0)
		{
			index = WiiUOptions.ParticleDensityMedium;
		}
		if (WiiUOptions.ParticleDensity != index)
		{
			WiiUOptions.ParticleDensity = index;
			RefreshPerformancePresetDisplay();
		}
	}

	private void OnChangeEffectDistance()
	{
		if (effectDistancePopList == null)
		{
			return;
		}
		if (effectDistanceLabel != null)
		{
			effectDistanceLabel.text = effectDistancePopList.value;
		}
		if (updatingUi)
		{
			return;
		}
		int index = effectDistancePopList.items.IndexOf(effectDistancePopList.value);
		if (index < 0)
		{
			index = WiiUOptions.EffectDistanceNormal;
		}
		if (WiiUOptions.EffectDistance != index)
		{
			WiiUOptions.EffectDistance = index;
			RefreshPerformancePresetDisplay();
		}
	}

	private void OnChangeDebrisTime()
	{
		if (debrisTimePopList == null)
		{
			return;
		}
		if (debrisTimeLabel != null)
		{
			debrisTimeLabel.text = debrisTimePopList.value;
		}
		if (updatingUi)
		{
			return;
		}
		int index = debrisTimePopList.items.IndexOf(debrisTimePopList.value);
		if (index < 0)
		{
			index = WiiUOptions.DebrisNormal;
		}
		if (WiiUOptions.DebrisTime != index)
		{
			WiiUOptions.DebrisTime = index;
			RefreshPerformancePresetDisplay();
		}
	}

	private void OnChangeDynamicLights()
	{
		if (dynamicLightsPopList == null)
		{
			return;
		}
		if (dynamicLightsLabel != null)
		{
			dynamicLightsLabel.text = dynamicLightsPopList.value;
		}
		if (updatingUi)
		{
			return;
		}
		int index = dynamicLightsPopList.items.IndexOf(dynamicLightsPopList.value);
		if (index < 0)
		{
			index = WiiUOptions.DynamicLightsOff;
		}
		if (WiiUOptions.DynamicLights != index)
		{
			WiiUOptions.DynamicLights = index;
			RefreshPerformancePresetDisplay();
		}
	}

	private void OnChangeOverlayMode()
	{
		if (overlayModePopList == null)
		{
			return;
		}
		if (overlayModeLabel != null)
		{
			overlayModeLabel.text = overlayModePopList.value;
		}
		if (updatingUi)
		{
			return;
		}
		int index = overlayModePopList.items.IndexOf(overlayModePopList.value);
		if (index < 0)
		{
			index = WiiUOptions.OverlayOff;
		}
		if (WiiUOptions.OverlayMode != index)
		{
			WiiUOptions.OverlayMode = index;
		}
	}

	private void OnChangeTextureQuality()
	{
		if (textureQualityPopList == null)
		{
			return;
		}
		if (textureQualityLabel != null)
		{
			textureQualityLabel.text = textureQualityPopList.value;
		}
		if (updatingUi)
		{
			return;
		}
		int index = textureQualityPopList.items.IndexOf(textureQualityPopList.value);
		if (index < 0)
		{
			index = WiiUOptions.TextureHalf;
		}
		if (WiiUOptions.TextureQuality != index)
		{
			WiiUOptions.TextureQuality = index;
			RefreshPerformancePresetDisplay();
		}
	}

	private void OnChangeFrameLimit()
	{
		if (frameLimitPopList == null)
		{
			return;
		}
		if (frameLimitLabel != null)
		{
			frameLimitLabel.text = frameLimitPopList.value;
		}
		if (updatingUi)
		{
			return;
		}
		int index = frameLimitPopList.items.IndexOf(frameLimitPopList.value);
		int limit = ((index == 0) ? WiiUOptions.FrameLimit30 : WiiUOptions.FrameLimit60);
		WiiUOptions.FrameLimit = limit;
	}

	private void OnOpenGraphics()
	{
		graphicsScrollRow = 0;
		ShowGraphicsPage(true);
		if (performancePopList != null)
		{
			UICamera.selectedObject = performancePopList.gameObject;
		}
		else if (physicsLimitPopList != null)
		{
			UICamera.selectedObject = physicsLimitPopList.gameObject;
		}
		ScrollGraphicsToSelected();
	}

	private void OnChangePhysicsLimit()
	{
		if (physicsLimitPopList == null)
		{
			return;
		}
		if (physicsLimitLabel != null)
		{
			physicsLimitLabel.text = physicsLimitPopList.value;
		}
		if (updatingUi)
		{
			return;
		}
		int index = physicsLimitPopList.items.IndexOf(physicsLimitPopList.value);
		if (index < 0)
		{
			index = WiiUOptions.PhysicsNormal;
		}
		if (WiiUOptions.PhysicsLimit != index)
		{
			WiiUOptions.PhysicsLimit = index;
			RefreshPerformancePresetDisplay();
		}
	}

	private void OnChangeZombieLimit()
	{
		if (zombieLimitPopList == null)
		{
			return;
		}
		if (zombieLimitLabel != null)
		{
			zombieLimitLabel.text = zombieLimitPopList.value;
		}
		if (updatingUi)
		{
			return;
		}
		int index = zombieLimitPopList.items.IndexOf(zombieLimitPopList.value);
		if (index < 0)
		{
			index = 0;
		}
		if (WiiUOptions.ZombieLimitIndex != index)
		{
			WiiUOptions.ZombieLimitIndex = index;
			RefreshPerformancePresetDisplay();
		}
	}

	private void RefreshPerformancePresetDisplay()
	{
		updatingUi = true;
		if (performancePopList != null)
		{
			performancePopList.value = GetPerformancePresetText(WiiUOptions.PerformancePreset);
			if (performanceLabel != null)
			{
				performanceLabel.text = performancePopList.value;
			}
		}
		updatingUi = false;
	}

	private void RefreshGraphicsControls()
	{
		updatingUi = true;
		if (displayModePopList != null)
		{
			int mode = WiiUOptions.DisplayMode;
			displayModePopList.value = ((mode == WiiUOptions.DisplayTVOnly) ? displayTVOnlyText : ((mode == WiiUOptions.DisplayGamePadOnly) ? displayGamePadOnlyText : displayTVGamePadText));
			if (displayModeLabel != null)
			{
				displayModeLabel.text = displayModePopList.value;
			}
		}
		if (performancePopList != null)
		{
			performancePopList.value = GetPerformancePresetText(WiiUOptions.PerformancePreset);
			if (performanceLabel != null)
			{
				performanceLabel.text = performancePopList.value;
			}
		}
		if (physicsLimitPopList != null)
		{
			physicsLimitPopList.value = GetPhysicsLimitText(WiiUOptions.PhysicsLimit);
			if (physicsLimitLabel != null)
			{
				physicsLimitLabel.text = physicsLimitPopList.value;
			}
		}
		if (zombieLimitPopList != null)
		{
			zombieLimitPopList.value = GetZombieLimitText(WiiUOptions.ZombieLimitIndex);
			if (zombieLimitLabel != null)
			{
				zombieLimitLabel.text = zombieLimitPopList.value;
			}
		}
		if (effectsPopList != null)
		{
			effectsPopList.value = GetEffectsQualityText(WiiUOptions.EffectsQuality);
			if (effectsLabel != null)
			{
				effectsLabel.text = effectsPopList.value;
			}
		}
		if (textureQualityPopList != null)
		{
			textureQualityPopList.value = GetTextureQualityText(WiiUOptions.TextureQuality);
			if (textureQualityLabel != null)
			{
				textureQualityLabel.text = textureQualityPopList.value;
			}
		}
		if (frameLimitPopList != null)
		{
			frameLimitPopList.value = GetFrameLimitText(WiiUOptions.FrameLimit);
			if (frameLimitLabel != null)
			{
				frameLimitLabel.text = frameLimitPopList.value;
			}
		}
		if (particleDensityPopList != null)
		{
			particleDensityPopList.value = GetParticleDensityText(WiiUOptions.ParticleDensity);
			if (particleDensityLabel != null)
			{
				particleDensityLabel.text = particleDensityPopList.value;
			}
		}
		if (effectDistancePopList != null)
		{
			effectDistancePopList.value = GetEffectDistanceText(WiiUOptions.EffectDistance);
			if (effectDistanceLabel != null)
			{
				effectDistanceLabel.text = effectDistancePopList.value;
			}
		}
		if (debrisTimePopList != null)
		{
			debrisTimePopList.value = GetDebrisTimeText(WiiUOptions.DebrisTime);
			if (debrisTimeLabel != null)
			{
				debrisTimeLabel.text = debrisTimePopList.value;
			}
		}
		if (dynamicLightsPopList != null)
		{
			dynamicLightsPopList.value = GetDynamicLightsText(WiiUOptions.DynamicLights);
			if (dynamicLightsLabel != null)
			{
				dynamicLightsLabel.text = dynamicLightsPopList.value;
			}
		}
		if (overlayModePopList != null)
		{
			overlayModePopList.value = GetOverlayModeText(WiiUOptions.OverlayMode);
			if (overlayModeLabel != null)
			{
				overlayModeLabel.text = overlayModePopList.value;
			}
		}
		updatingUi = false;
	}

	private void OnBack()
	{
		if (graphicsPageOpen)
		{
			ShowGraphicsPage(false);
			if (graphicsBtnObj != null)
			{
				UICamera.selectedObject = graphicsBtnObj;
			}
			return;
		}
		SaveSettings();
		if (changedSomething)
		{
			changedSomething = false;
			confirmationWindow = new ConfirmationWindow(string.Empty, Language.Get("SURE_TO_DISCARD"), Language.Get("YES"), Language.Get("NO"), OnDiscardChanges, null);
			confirmationWindow.Closed += ClosedConfirmationWindow;
		}
		else
		{
			CloseSettingsWithoutSave();
		}
	}

	private void OnDiscardChanges()
	{
		if (cachedTempMusic != -1f)
		{
			SettingsSave.MAX_MUSIC_VOLUME = cachedTempMusic;
		}
		if (cachedTempSound != -1f)
		{
			SettingsSave.MAX_SFX_VOLUME = cachedTempSound;
		}
		CloseSettingsWithoutSave();
	}

	private void CloseSettingsWithoutSave()
	{
		Close();
	}

	private void OnAchievementHelpToggle()
	{
		changedSomething = true;
	}

	private void OnFlipYCutscenesToggle()
	{
		changedSomething = true;
	}

	private void OnChangeMusicSlider()
	{
		float value = UIManager.Instance.FindSlider(UIManager.Instance.FindWindowRoot("SettingsMenu"), "MusicVolumeSlider").value;
		if (value != SettingsSave.MAX_MUSIC_VOLUME)
		{
			if (cachedTempMusic == -1f)
			{
				cachedTempMusic = SettingsSave.MAX_MUSIC_VOLUME;
			}
			changedSomething = true;
			SettingsSave.MAX_MUSIC_VOLUME = value;
			SoundManager.Instance.OnMusicVolumeChanged();
		}
	}

	private void OnChangeSoundSlider()
	{
		float value = UIManager.Instance.FindSlider(UIManager.Instance.FindWindowRoot("SettingsMenu"), "SoundVolumeSlider").value;
		if (value != SettingsSave.MAX_SFX_VOLUME)
		{
			if (cachedTempSound == -1f)
			{
				cachedTempSound = SettingsSave.MAX_SFX_VOLUME;
			}
			changedSomething = true;
			SettingsSave.MAX_SFX_VOLUME = value;
			if (sliderAudioSource == null || !sliderAudioSource.isPlaying)
			{
				sliderAudioSource = NGUITools.PlaySound((AudioClip)Resources.Load("sound/ui/ButtonSound_Short"), SettingsSave.MAX_SFX_VOLUME, 1f);
			}
		}
	}

	private void OnAlternativeCutsceneToggle()
	{
		SettingsSave.alternativeCutscenesPlayerEnabled = !SettingsSave.alternativeCutscenesPlayerEnabled;
		SettingsSave.WriteSaveSettingsFileToPlayerPrefs();
	}

	private void OnSubtitlesToggle()
	{
		changedSomething = true;
	}

	private void OnVibrationToggle()
	{
		changedSomething = true;
	}

	private void OnTipsToggle()
	{
		changedSomething = true;
	}

	private void OnRevertsToDefaultsClick()
	{
		confirmationWindow = new ConfirmationWindow(string.Empty, Language.Get("REVERT_SAVE_CONFIRMATION"), Language.Get("YES"), Language.Get("NO"), RevertToDefaults, null);
		confirmationWindow.Closed += ClosedConfirmationWindow;
	}

	private void RevertToDefaults()
	{
		changedSomething = false;
		cachedTempMusic = -1f;
		cachedTempSound = -1f;
		SettingsSave.MAX_MUSIC_VOLUME = SettingsSave.DEFAULT_MAX_MUSIC_VOLUME;
		SettingsSave.MAX_SFX_VOLUME = SettingsSave.DEFAULT_MAX_SFX_VOLUME;
		SettingsSave.subtitlesEnabled = SettingsSave.DEFAULT_SUBTITLES_ENABLED;
		SettingsSave.vibrationEnabled = SettingsSave.DEFAULT_VIBRATION_ENABLED;
		SettingsSave.achievementHelpEnabled = SettingsSave.DEFAULT_ACHIEVEMENT_HELP_ENABLED;
		SettingsSave.fullscreenEnabled = SettingsSave.DEFAULT_FULLSCREEN_ENABLED;
		SettingsSave.currentResolution = SettingsSave.DEFAULT_RESOLUTION;
		WiiUOptions.ResetToDefaults();
		LoadCurrentSettings();
	}

	private void ResetGame()
	{
		Debug.Log("TODO Reset Game progress");
	}

	private void SaveSettings()
	{
		SettingsSave.MAX_MUSIC_VOLUME = UIManager.Instance.FindSlider(UIManager.Instance.FindWindowRoot("SettingsMenu"), "MusicVolumeSlider").value;
		SettingsSave.MAX_SFX_VOLUME = UIManager.Instance.FindSlider(UIManager.Instance.FindWindowRoot("SettingsMenu"), "SoundVolumeSlider").value;
		if (vibrationToggle != null && vibrationToggle.enabled)
		{
			SettingsSave.vibrationEnabled = vibrationToggle.value;
		}
		SettingsSave.subtitlesEnabled = GetToggleValue("SubtitlesToggle", SettingsSave.subtitlesEnabled);
		SettingsSave.flipYCutscenesEnabled = GetToggleValue("FlipYToggle", SettingsSave.flipYCutscenesEnabled);
		SettingsSave.achievementHelpEnabled = GetToggleValue("AchievementHelpToggle", SettingsSave.achievementHelpEnabled);
		SettingsSave.alternativeCutscenesPlayerEnabled = GetToggleValue("AlternativeCutscenePlayerToggle", SettingsSave.alternativeCutscenesPlayerEnabled);
		SettingsSave.WriteSaveSettingsFileToPlayerPrefs();
		changedSomething = false;
	}

	private void LoadCurrentSettings()
	{
		UIManager.Instance.FindSlider(UIManager.Instance.FindWindowRoot("SettingsMenu"), "MusicVolumeSlider").value = SettingsSave.MAX_MUSIC_VOLUME + 0.0001f;
		UIManager.Instance.FindSlider(UIManager.Instance.FindWindowRoot("SettingsMenu"), "SoundVolumeSlider").value = SettingsSave.MAX_SFX_VOLUME + 0.0001f;
		RefreshGraphicsControls();
		SetToggleValue("SubtitlesToggle", SettingsSave.subtitlesEnabled);
		SetToggleValue("VibrationToggle", SettingsSave.vibrationEnabled);
		SetToggleValue("FlipYToggle", SettingsSave.flipYCutscenesEnabled);
		SetToggleValue("AchievementHelpToggle", SettingsSave.achievementHelpEnabled);
		SetToggleValue("AlternativeCutscenePlayerToggle", SettingsSave.alternativeCutscenesPlayerEnabled);
	}

	private string GetPerformancePresetText(int preset)
	{
		if (preset == WiiUOptions.PerformanceFast)
		{
			return performanceFastText;
		}
		if (preset == WiiUOptions.PerformanceBalanced)
		{
			return performanceBalancedText;
		}
		if (preset == WiiUOptions.PerformanceQuality)
		{
			return performanceQualityText;
		}
		return performanceCustomText;
	}

	private string GetEffectsQualityText(int effects)
	{
		if (effects == WiiUOptions.EffectsLow)
		{
			return effectsLowText;
		}
		if (effects == WiiUOptions.EffectsHigh)
		{
			return effectsHighText;
		}
		return effectsNormalText;
	}

	private string GetTextureQualityText(int texture)
	{
		if (texture == WiiUOptions.TextureFull)
		{
			return textureFullText;
		}
		if (texture == WiiUOptions.TextureQuarter)
		{
			return textureQuarterText;
		}
		if (texture == WiiUOptions.TextureEighth)
		{
			return textureEighthText;
		}
		return textureHalfText;
	}

	private string GetParticleDensityText(int density)
	{
		if (density == WiiUOptions.ParticleDensityLow)
		{
			return particleDensityLowText;
		}
		if (density == WiiUOptions.ParticleDensityHigh)
		{
			return particleDensityHighText;
		}
		return particleDensityMediumText;
	}

	private string GetEffectDistanceText(int distance)
	{
		if (distance == WiiUOptions.EffectDistanceShort)
		{
			return effectDistanceShortText;
		}
		if (distance == WiiUOptions.EffectDistanceFar)
		{
			return effectDistanceFarText;
		}
		return effectDistanceNormalText;
	}

	private string GetDebrisTimeText(int debrisTime)
	{
		if (debrisTime == WiiUOptions.DebrisShort)
		{
			return debrisTimeShortText;
		}
		if (debrisTime == WiiUOptions.DebrisLong)
		{
			return debrisTimeLongText;
		}
		if (debrisTime == WiiUOptions.DebrisOff)
		{
			return debrisTimeOffText;
		}
		return debrisTimeNormalText;
	}

	private string GetDynamicLightsText(int lights)
	{
		if (lights == WiiUOptions.DynamicLightsLow)
		{
			return dynamicLightsLowText;
		}
		if (lights == WiiUOptions.DynamicLightsHigh)
		{
			return dynamicLightsHighText;
		}
		return dynamicLightsOffText;
	}

	private string GetOverlayModeText(int mode)
	{
		if (mode == WiiUOptions.OverlayFps)
		{
			return overlayFpsText;
		}
		if (mode == WiiUOptions.OverlayFull)
		{
			return overlayFullText;
		}
		return overlayOffText;
	}

	private string GetFrameLimitText(int limit)
	{
		return (limit == WiiUOptions.FrameLimit30) ? frameLimit30Text : frameLimit60Text;
	}

	private string GetPhysicsLimitText(int limit)
	{
		if (limit == WiiUOptions.PhysicsHigh)
		{
			return physicsHighText;
		}
		if (limit == WiiUOptions.PhysicsLow)
		{
			return physicsLowText;
		}
		return physicsNormalText;
	}

	private string GetZombieLimitText(int index)
	{
		if (index <= 0)
		{
			return zombieNoLimitText;
		}
		index = Mathf.Clamp(index, 0, WiiUOptions.ZombieLimitValues.Length - 1);
		return WiiUOptions.ZombieLimitValues[index].ToString();
	}

	private static void SetLabelActive(Transform root, string labelName)
	{
		UILabel label = UIManager.Instance.FindLabel(root, labelName);
		if (label != null)
		{
			label.gameObject.SetActive(false);
		}
	}

	private static void SetToggleValue(string toggleName, bool value)
	{
		UIToggle toggle = UIManager.Instance.FindToggle(UIManager.Instance.FindWindowRoot("SettingsMenu"), toggleName);
		if (toggle != null)
		{
			toggle.value = value;
		}
	}

	private static bool GetToggleValue(string toggleName, bool fallbackValue)
	{
		UIToggle toggle = UIManager.Instance.FindToggle(UIManager.Instance.FindWindowRoot("SettingsMenu"), toggleName);
		if (toggle == null)
		{
			return fallbackValue;
		}
		return toggle.value;
	}

	private void OpenDifficultyWindow()
	{
		UIManager.Instance.ActivateMenu("DifficultyMenu", true);
	}

	private void OpenLanguageWindow()
	{
		Hide();
		languageWindow = new LanguageWindow();
		languageWindow.Closed += ClosedLanguageWindow;
	}

	private void ClosedLanguageWindow()
	{
		languageWindow = null;
		Open();
	}

	private void ClosedConfirmationWindow()
	{
		confirmationWindow = null;
	}
}
