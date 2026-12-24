using System;
using System.Collections.Generic;
using UnityEngine;

public class UnitUI
{
	private enum ETextValue
	{
		NONE = 0,
		RESPAWNING = 1,
		PRESS_FIRE_TO_JOIN = 2,
		PRESS_X_TO_JOIN = 3,
		COMPLETE = 4,
		GAME_OVER = 5
	}

	private HealthBar healthBar;

	private Unit unit;

	private Transform healthBarRoot;

	private Transform weaponsRoot;

	private Transform startRoot;

	private UILabel startLabel;

	private Transform root;

	private UISprite image;

	private HintShower hintShower;

	private Transform scoreRoot;

	private UILabel scoreLabel;

	private WeaponUI weaponUI;

	private bool unitDied;

	private bool usingKeyboard;

	private ETextValue textUpdateValue;

	private int lastRespawnSeconds = -1;

	public UnitUIType unitUIType { get; private set; }

	public Unit Unit
	{
		get
		{
			return unit;
		}
	}

	public UnitUI(UnitUIType unitUIType, List<InventoryWeapon> weapons, int positionIndex = 0)
	{
		this.unitUIType = unitUIType;
		root = ((GameObject)UnityEngine.Object.Instantiate(Resources.Load<GameObject>(unitUIType.PrefabName))).transform;
		root.parent = UIManager.Instance.FindWindowRoot("HUD");
		root.localScale = new Vector3(0.75f, 0.75f, 0.75f);
		if (positionIndex != 0)
		{
			UIAnchor component = root.GetComponent<UIAnchor>();
			Vector2 relativeOffset = component.relativeOffset;
			relativeOffset.x += (float)positionIndex * 0.24f;
			component.relativeOffset = relativeOffset;
		}
		Transform transform = root.Find("Image");
		image = transform.GetComponent<UISprite>();
		image.spriteName = unitUIType.PicName;
		startRoot = root.Find("Start");
		if (startRoot != null)
		{
			startLabel = startRoot.Find("StartLabel").GetComponent<UILabel>();
		}
		healthBarRoot = root.Find("HealthBar");
		healthBar = new HealthBar(healthBarRoot, unitUIType.HealthBarType);
		weaponsRoot = root.Find("Weapons");
		if (weaponsRoot != null)
		{
			weaponUI = new WeaponUI(weaponsRoot, weapons);
		}
		Transform transform2 = root.Find("Hints");
		if (transform2 != null)
		{
			UILabel label = null;
			UISprite sprite = null;
			Transform transform3 = transform2.Find("Label");
			if (transform3 != null)
			{
				label = transform3.GetComponent<UILabel>();
			}
			Transform transform4 = transform2.Find("Sprite");
			if (transform4 != null)
			{
				sprite = transform4.GetComponent<UISprite>();
			}
			hintShower = new HintShower(label, sprite);
		}
		scoreRoot = root.Find("Score");
		if (scoreRoot != null)
		{
			Transform transform5 = scoreRoot.Find("Label");
			if (transform5 != null)
			{
				scoreLabel = transform5.GetComponent<UILabel>();
			}
		}
	}

	public void Update()
	{
		healthBar.Update();
		if (weaponUI != null)
		{
			weaponUI.Update();
		}
		if (!unitDied && unit != null && unit.HitPoints <= 0f)
		{
			UnitDied();
		}
		if (hintShower != null)
		{
			hintShower.Update();
		}
	}

	public void AddWeaponPickupEffect(GameObject weaponPickupObject, WeaponType weaponType, int ammo, Vector3 startPosition)
	{
		weaponUI.AddWeaponPickupEffect(weaponPickupObject, weaponType, ammo, startPosition);
	}

	public void AddAmmoPickupEffect(GameObject ammoPickup, WeaponType weaponType, int ammo, Vector3 startPostion)
	{
		weaponUI.AddAmmoPickupEffect(ammoPickup, weaponType, ammo, startPostion);
	}

	public void AddHealthPickupEffect(float amount, Vector3 startPosition)
	{
		healthBar.AddHealthPickupEffect(amount, startPosition);
	}

	public void RegisterArmor(ZeppelinArmor armor)
	{
		healthBar.RegisterArmor(armor);
	}

	public void Enable(bool enabled)
	{
		root.gameObject.SetActive(enabled);
	}

	public void ChangeUnit(Unit newUnit)
	{
		bool flag = weaponUI != null;
		if (unit != null)
		{
			unit.EventHealthChanged -= healthBar.UpdateHP;
			unit.EventDamageTaken -= healthBar.OnTakeDamage;
			if (flag)
			{
				unit.EventAmmoChanged -= weaponUI.OnUnitChangeAmmo;
				unit.EventChangingWeapon -= weaponUI.OnUnitChangeWeapon;
				unit.EventChangedWeapon -= weaponUI.OnUnitChangeWeapon;
			}
			usingKeyboard = false;
		}
		if (newUnit != null)
		{
			healthBar.UpdateHP(newUnit, true);
			newUnit.EventHealthChanged += healthBar.UpdateHP;
			newUnit.EventDamageTaken += healthBar.OnTakeDamage;
			if (flag)
			{
				newUnit.EventAmmoChanged += weaponUI.OnUnitChangeAmmo;
				newUnit.EventChangingWeapon += weaponUI.OnUnitChangeWeapon;
				newUnit.EventChangedWeapon += weaponUI.OnUnitChangeWeapon;
				weaponUI.OnUnitChanged(newUnit);
				weaponUI.OnUnitChangeWeapon(newUnit, newUnit.GetInventoryWeapon());
			}
		}
		unit = newUnit;
	}

	public void UnitDied()
	{
		unitDied = true;
		image.spriteName = unitUIType.DeadPicName;
		SetVisibility(false, true, false);
	}

	public void UnitRemoved()
	{
		if (root != null)
		{
			root.gameObject.SetActive(false);
		}
	}

	public void SetHealthBarSpeed(float speed)
	{
		if (healthBar != null)
		{
			healthBar.SetHpUpdateSizeSpeed(speed);
		}
	}

	public void UpdateCurrentText()
	{
		string text = string.Empty;
		switch (textUpdateValue)
		{
		case ETextValue.RESPAWNING:
			text = Language.Get("RESPAWNING") + "\n" + lastRespawnSeconds;
			break;
		case ETextValue.PRESS_FIRE_TO_JOIN:
			text = Language.Get("PRESS_FIRE_TO_JOIN") + "\n";
			break;
		case ETextValue.PRESS_X_TO_JOIN:
		{
			string[] array = Language.Get("PRESS_X_TO_JOIN").Split(new string[1] { "{x}" }, StringSplitOptions.None);
			if (array != null && array.Length == 2)
			{
				string aBtn = Data.FontButtons.WIIU.ABtn;
				text = array[0] + aBtn + array[1] + "\n";
			}
			else
			{
				Debug.LogWarning("PRESS_X_TO_JOIN could not be split, issue in localisation");
			}
			break;
		}
		case ETextValue.COMPLETE:
			text = Language.Get("LEVEL_COMPLETE") + "\n";
			break;
		case ETextValue.GAME_OVER:
			text = Language.Get("GAME_OVER") + "\n";
			break;
		case ETextValue.NONE:
			return;
		}
		startLabel.text = text;
	}

	public void UpdateTimeUntilSpawn(bool willRespawn, int seconds)
	{
		if (willRespawn)
		{
			SetVisibility(false, false, true);
			startLabel.text = Language.Get("RESPAWNING") + "\n" + seconds;
			textUpdateValue = ETextValue.RESPAWNING;
			lastRespawnSeconds = seconds;
		}
		else
		{
			UnitCanRespawn(usingKeyboard);
		}
	}

	public void WillDoInstantRespawn(int seconds)
	{
		startLabel.text = Language.Get("RESPAWNING") + "\n" + seconds;
	}

	public void UnitCanRespawn(bool usingKeyboard)
	{
		this.usingKeyboard = usingKeyboard;
		if (usingKeyboard)
		{
			string text = Language.Get("PRESS_FIRE_TO_JOIN");
			startLabel.text = text + "\n";
			textUpdateValue = ETextValue.PRESS_FIRE_TO_JOIN;
		}
		else
		{
			string[] array = Language.Get("PRESS_X_TO_JOIN").Split(new string[1] { "{x}" }, StringSplitOptions.None);
			if (array != null && array.Length == 2)
			{
				string aBtn = Data.FontButtons.WIIU.ABtn;
				startLabel.text = array[0] + aBtn + array[1] + "\n";
				textUpdateValue = ETextValue.PRESS_X_TO_JOIN;
			}
			else
			{
				Debug.LogWarning("PRESS_X_TO_JOIN could not be split, issue in localisation");
			}
		}
		SetVisibility(false, false, true);
	}

	public void OnGameOver(bool levelSuccess)
	{
		if (levelSuccess)
		{
			startLabel.text = Language.Get("LEVEL_COMPLETE") + "\n";
			textUpdateValue = ETextValue.COMPLETE;
		}
		else
		{
			startLabel.text = Language.Get("GAME_OVER") + "\n";
			textUpdateValue = ETextValue.GAME_OVER;
		}
	}

	public void UnitIsInactive()
	{
		UnitCanRespawn(usingKeyboard);
	}

	public void UnitRespawned()
	{
		image.spriteName = unitUIType.PicName;
		if (healthBar != null)
		{
			healthBar.OnUnitRespawned();
		}
		SetVisibility(true, true, false);
	}

	public virtual void DestroyUI()
	{
		if (root != null)
		{
			SetVisibility(false, false, false);
			UnityEngine.Object.Destroy(root.gameObject);
		}
	}

	public void ShowHint(HintType hintType, string controlledPrefix, bool show)
	{
		hintShower.ShowHint(hintType, controlledPrefix, show);
	}

	public void ShowScore(int score)
	{
		if (scoreRoot != null)
		{
			scoreRoot.gameObject.SetActive(true);
			if (scoreLabel != null)
			{
				scoreLabel.text = score.ToString();
			}
		}
	}

	private void SetVisibility(bool weapons, bool health, bool start)
	{
		if (startRoot != null)
		{
			startRoot.gameObject.SetActive(start);
			if (!start)
			{
				textUpdateValue = ETextValue.NONE;
			}
		}
		if (healthBarRoot != null)
		{
			healthBarRoot.gameObject.SetActive(health);
		}
		if (weaponsRoot != null)
		{
			weaponsRoot.gameObject.SetActive(weapons);
		}
	}
}
