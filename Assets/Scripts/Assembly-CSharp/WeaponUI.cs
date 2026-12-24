using System;
using System.Collections.Generic;
using UnityEngine;

public class WeaponUI
{
	private class SingleWeaponUI
	{
		private enum State
		{
			INITIAL = 0,
			ACTIVE = 1,
			PASSIVE = 2,
			UNAVAILABLE = 3,
			NO_AMMO = 4
		}

		private enum VisibilityState
		{
			FADING_IN = 0,
			FADED_IN = 1,
			FADING_OUT = 2,
			FADED_OUT = 3
		}

		private VisibilityState visibilityState = VisibilityState.FADED_OUT;

		private bool isActive;

		private float fadeT;

		private float remainingShowTime;

		private int hiddenAmmo;

		private bool isVisible = true;

		private List<WeaponPickupEffect> weaponPickupEffects = new List<WeaponPickupEffect>();

		private List<AmmoPickupEffect> ammoPickupEffects = new List<AmmoPickupEffect>();

		private GameObject ammoIconGameObject;

		private UISprite sprite;

		private State state;

		public InventoryWeapon InventoryWeapon { get; private set; }

		public WeaponType WeaponType
		{
			get
			{
				return InventoryWeapon.WeaponType;
			}
		}

		public SingleWeaponUI(InventoryWeapon inventoryWeapon, GameObject ammoIconGameObject, UISprite sprite)
		{
			InventoryWeapon = inventoryWeapon;
			this.sprite = sprite;
			this.ammoIconGameObject = ammoIconGameObject;
			UpdateState();
			Show(1.5f);
		}

		public void SetActive(bool active)
		{
			isActive = active;
			UpdateState();
		}

		public void Update()
		{
			switch (visibilityState)
			{
			case VisibilityState.FADING_IN:
				fadeT += 5f * Time.deltaTime;
				if (fadeT >= 1f)
				{
					fadeT = 1f;
					ChangeVisibilityState(VisibilityState.FADED_IN);
				}
				UpdateFade();
				break;
			case VisibilityState.FADED_IN:
				remainingShowTime -= Time.deltaTime;
				if (remainingShowTime < 0f)
				{
					remainingShowTime = 0f;
					ChangeVisibilityState(VisibilityState.FADING_OUT);
				}
				break;
			case VisibilityState.FADING_OUT:
				fadeT -= Time.deltaTime;
				if (fadeT <= 0f)
				{
					fadeT = 0f;
					ChangeVisibilityState(VisibilityState.FADED_OUT);
				}
				UpdateFade();
				break;
			}
		}

		public void Show(float duration)
		{
			remainingShowTime = Mathf.Max(remainingShowTime, duration);
			switch (visibilityState)
			{
			case VisibilityState.FADED_OUT:
				ChangeVisibilityState(VisibilityState.FADING_IN);
				break;
			case VisibilityState.FADING_OUT:
				ChangeVisibilityState(VisibilityState.FADING_IN);
				break;
			}
		}

		private void UpdateFade()
		{
			if (sprite != null)
			{
				sprite.alpha = Mathfx.Sinerp(0f, GetBaseAlpha(), fadeT);
			}
		}

		private void ChangeVisibilityState(VisibilityState newVisibilityState)
		{
			visibilityState = newVisibilityState;
		}

		private void UpdateState()
		{
			if (!IsWeaponVisible())
			{
				ChangeState(State.UNAVAILABLE);
			}
			else if (isActive)
			{
				ChangeState(State.ACTIVE);
			}
			else if (!HasVisibleAmmo())
			{
				ChangeState(State.NO_AMMO);
			}
			else
			{
				ChangeState(State.PASSIVE);
			}
		}

		public Vector3 GetWeaponPosition()
		{
			if (sprite != null)
			{
				return sprite.transform.position;
			}
			return new Vector3(0f, 0f, 0f);
		}

		public void NewInventoryWeapon(InventoryWeapon inventoryWeapon)
		{
			InventoryWeapon = inventoryWeapon;
			UpdateState();
		}

		public void OnAmmoPickupStarted(AmmoPickupEffect ammoPickupEffect)
		{
			ammoPickupEffects.Add(ammoPickupEffect);
			hiddenAmmo += ammoPickupEffect.Amount;
			Show(1.5f);
			UpdateState();
		}

		public void OnAmmoPickupReached(AmmoPickupEffect ammoPickupEffect)
		{
			if (ammoPickupEffects.Remove(ammoPickupEffect))
			{
				hiddenAmmo -= ammoPickupEffect.Amount;
			}
			Show(1f);
			UpdateState();
		}

		public void OnWeaponPickupStarted(WeaponPickupEffect weaponPickupEffect)
		{
			bool flag = !isVisible || !InventoryWeapon.IsUnlocked;
			isVisible = !flag;
			weaponPickupEffects.Add(weaponPickupEffect);
			hiddenAmmo += weaponPickupEffect.Amount;
			Show(1.5f);
			UpdateState();
		}

		public void OnWeaponPickupReached(WeaponPickupEffect weaponPickupEffect)
		{
			isVisible = true;
			if (weaponPickupEffects.Remove(weaponPickupEffect))
			{
				hiddenAmmo -= weaponPickupEffect.Amount;
			}
			Show(1f);
			UpdateState();
		}

		public bool IsWeaponVisible()
		{
			return InventoryWeapon.IsUnlocked && isVisible;
		}

		private void ChangeState(State newState)
		{
			if (newState != state)
			{
				if (state == State.ACTIVE && ammoIconGameObject != null)
				{
					ammoIconGameObject.SetActive(false);
				}
				if (newState == State.ACTIVE && ammoIconGameObject != null)
				{
					ammoIconGameObject.SetActive(true);
				}
				state = newState;
				UpdateSprite();
				Show(0.5f);
			}
		}

		public void UpdateAmmo()
		{
			UpdateState();
		}

		private bool HasVisibleAmmo()
		{
			return InventoryWeapon.HasInfiniteAmmo || InventoryWeapon.TotalFiniteAmmo > hiddenAmmo;
		}

		private float GetBaseAlpha()
		{
			if (state == State.NO_AMMO)
			{
				return 0.6f;
			}
			return 1f;
		}

		private void UpdateSprite()
		{
			string text = WeaponType.SpriteNameInHudAtlas;
			switch (state)
			{
			case State.ACTIVE:
				text += "Active";
				break;
			case State.UNAVAILABLE:
				sprite.enabled = false;
				return;
			}
			if (sprite != null)
			{
				sprite.spriteName = text;
				sprite.enabled = true;
				UpdateFade();
			}
		}
	}

	private Transform root;

	private UISprite activeWeaponSprite;

	protected UISprite ammoSprite;

	private UISprite infinityAmmoSign;

	private UISprite infinityAmmoCenterSign;

	protected UILabel clipAmmoLbl;

	private UILabel totalAmmoLbl;

	private UILabel totalAmmoLeftLbl;

	protected UILabel amountGrenadesLbl;

	private UISprite infinityGrenadesSprite;

	protected UILabel amountMolotovsLbl;

	private UISprite infinityMolotovsSprite;

	private SingleWeaponUI[] weapons;

	private SingleWeaponUI activeWeapon;

	private List<WeaponPickupEffect> weaponPickupEffects = new List<WeaponPickupEffect>();

	private List<AmmoPickupEffect> ammoPickupEffects = new List<AmmoPickupEffect>();

	public WeaponUI(Transform root, List<InventoryWeapon> inventoryWeapons)
	{
		this.root = root;
		Transform transform = root.Find("AmmoFrame");
		totalAmmoLbl = transform.Find("RemainingAmmo").GetComponent<UILabel>();
		totalAmmoLeftLbl = transform.Find("RemainingAmmoLeft").GetComponent<UILabel>();
		infinityAmmoSign = transform.Find("Infinity").GetComponent<UISprite>();
		infinityAmmoCenterSign = transform.Find("InfinityCenter").GetComponent<UISprite>();
		if (inventoryWeapons != null)
		{
			InitWeapons(inventoryWeapons);
		}
		else
		{
			weapons = null;
		}
		Transform transform2 = root.Find("Grenade");
		amountGrenadesLbl = transform2.Find("Label").GetComponent<UILabel>();
		infinityGrenadesSprite = transform2.Find("Infinity").GetComponent<UISprite>();
		transform2 = root.Find("Molotov");
		amountMolotovsLbl = transform2.Find("Label").GetComponent<UILabel>();
		infinityMolotovsSprite = transform2.Find("Infinity").GetComponent<UISprite>();
	}

	private void InitWeapons(List<InventoryWeapon> inventoryWeapons)
	{
		weapons = new SingleWeaponUI[inventoryWeapons.Count];
		Transform transform = root.Find("Cycle");
		Transform transform2 = root.Find("AmmoIcons");
		for (int i = 0; i < weapons.Length; i++)
		{
			Transform transform3 = transform.Find("Weapon" + (i + 1));
			UISprite component = transform3.GetComponent<UISprite>();
			InventoryWeapon inventoryWeapon = inventoryWeapons[i];
			Transform transform4 = transform2.Find(inventoryWeapon.WeaponType.AmmoSpriteNameInHudAtlas);
			weapons[i] = new SingleWeaponUI(inventoryWeapon, transform4.gameObject, component);
		}
	}

	public void Update()
	{
		if (weapons != null)
		{
			for (int i = 0; i < weapons.Length; i++)
			{
				weapons[i].Update();
			}
		}
		for (int num = weaponPickupEffects.Count - 1; num >= 0; num--)
		{
			WeaponPickupEffect weaponPickupEffect = weaponPickupEffects[num];
			weaponPickupEffect.Update();
			if (weaponPickupEffect.IsDone())
			{
				SingleWeaponUI singleWeaponUI = Array.Find(weapons, (SingleWeaponUI w) => w.InventoryWeapon.WeaponType == weaponPickupEffect.WeaponType);
				if (singleWeaponUI != null)
				{
					singleWeaponUI.OnWeaponPickupReached(weaponPickupEffect);
				}
				weaponPickupEffects.RemoveAt(num);
			}
		}
		for (int num2 = ammoPickupEffects.Count - 1; num2 >= 0; num2--)
		{
			AmmoPickupEffect ammoPickupEffect = ammoPickupEffects[num2];
			ammoPickupEffect.Update();
			if (ammoPickupEffect.IsDone())
			{
				SingleWeaponUI singleWeaponUI2 = Array.Find(weapons, (SingleWeaponUI w) => w.InventoryWeapon.WeaponType == ammoPickupEffect.WeaponType);
				if (singleWeaponUI2 != null)
				{
					singleWeaponUI2.OnAmmoPickupReached(ammoPickupEffect);
				}
				ammoPickupEffects.RemoveAt(num2);
			}
		}
	}

	public void Enable(bool enabled)
	{
		root.gameObject.SetActive(enabled);
	}

	public void OnUnitChangeWeapon(Unit unit, InventoryWeapon inventoryWeapon)
	{
		ChangeWeapon(inventoryWeapon);
		if (weapons != null)
		{
			for (int i = 0; i < weapons.Length; i++)
			{
				weapons[i].Show(1f);
			}
		}
	}

	public void OnUnitChangeAmmo(Unit unit, InventoryWeapon inventoryWeapon)
	{
		UpdateAmmo(inventoryWeapon);
	}

	public void OnUnitChangeThrowableAmmo(Unit unit, InventoryWeapon inventoryWeapon)
	{
		UpdateThrowablesAmmo(inventoryWeapon);
	}

	public void OnUnitChanged(Unit unit)
	{
		List<InventoryWeapon> inventoryWeapons = unit.GetInventoryWeapons();
		if (weapons == null)
		{
			InitWeapons(inventoryWeapons);
		}
		else
		{
			for (int i = 0; i < weapons.Length; i++)
			{
				weapons[i].NewInventoryWeapon(inventoryWeapons[i]);
			}
		}
		inventoryWeapons = unit.GetThrowableInventoryWeapons();
		for (int j = 0; j < inventoryWeapons.Count; j++)
		{
			InventoryWeapon inventoryWeapon = inventoryWeapons[j];
			if (inventoryWeapon.WeaponType.ID == Data.WeaponTypeId.GRENADE)
			{
				if (amountGrenadesLbl != null)
				{
					amountGrenadesLbl.enabled = !inventoryWeapon.HasInfiniteAmmo;
					amountGrenadesLbl.text = inventoryWeapon.TotalFiniteAmmo.ToString();
				}
				if (infinityGrenadesSprite != null)
				{
					infinityGrenadesSprite.enabled = inventoryWeapon.HasInfiniteAmmo;
				}
			}
			else if (inventoryWeapon.WeaponType.ID == Data.WeaponTypeId.MOLOTOV)
			{
				if (amountMolotovsLbl != null)
				{
					amountMolotovsLbl.enabled = !inventoryWeapon.HasInfiniteAmmo;
					amountMolotovsLbl.text = inventoryWeapon.TotalFiniteAmmo.ToString();
				}
				if (infinityMolotovsSprite != null)
				{
					infinityMolotovsSprite.enabled = inventoryWeapon.HasInfiniteAmmo;
				}
			}
		}
	}

	private void ChangeWeapon(InventoryWeapon inventoryWeapon)
	{
		if (activeWeapon != null)
		{
			activeWeapon.SetActive(false);
		}
		activeWeapon = Array.Find(weapons, (SingleWeaponUI w) => w.InventoryWeapon == inventoryWeapon);
		if (activeWeapon != null)
		{
			activeWeapon.SetActive(true);
		}
		if (ammoSprite != null)
		{
			ammoSprite.spriteName = inventoryWeapon.WeaponType.AmmoSpriteNameInHudAtlas;
			ammoSprite.width = (int)((float)(ammoSprite.GetAtlasSprite().width + ammoSprite.GetAtlasSprite().paddingLeft + ammoSprite.GetAtlasSprite().paddingRight) * 0.8f);
			ammoSprite.height = (int)((float)(ammoSprite.GetAtlasSprite().height + ammoSprite.GetAtlasSprite().paddingTop + ammoSprite.GetAtlasSprite().paddingBottom) * 0.8f);
		}
		UpdateAmmo(inventoryWeapon);
	}

	private void UpdateActiveWeapon(InventoryWeapon inventoryWeapon)
	{
		if (clipAmmoLbl != null)
		{
			clipAmmoLbl.text = inventoryWeapon.FiniteAmmoInsideWeapon.ToString();
		}
		if (!(totalAmmoLbl != null))
		{
			return;
		}
		if (inventoryWeapon.HasInfiniteAmmo)
		{
			if (!inventoryWeapon.AmmoIsAlwaysInsideWeapon)
			{
				totalAmmoLbl.enabled = false;
				totalAmmoLeftLbl.enabled = true;
				totalAmmoLeftLbl.text = inventoryWeapon.FiniteAmmoInsideWeapon + "/";
				infinityAmmoSign.enabled = true;
				infinityAmmoCenterSign.enabled = false;
			}
			else
			{
				totalAmmoLeftLbl.enabled = false;
				totalAmmoLbl.enabled = false;
				infinityAmmoSign.enabled = false;
				infinityAmmoCenterSign.enabled = true;
			}
		}
		else
		{
			totalAmmoLeftLbl.enabled = false;
			infinityAmmoSign.enabled = false;
			infinityAmmoCenterSign.enabled = false;
			totalAmmoLbl.enabled = true;
			string text = inventoryWeapon.FiniteAmmoOutsideWeapon.ToString();
			text = (inventoryWeapon.AmmoIsAlwaysInsideWeapon ? inventoryWeapon.FiniteAmmoInsideWeapon.ToString() : (inventoryWeapon.FiniteAmmoInsideWeapon + "/" + text));
			totalAmmoLbl.text = text;
		}
	}

	private void UpdateAmmo(InventoryWeapon inventoryWeapon)
	{
		if (activeWeapon != null && inventoryWeapon == activeWeapon.InventoryWeapon)
		{
			UpdateActiveWeapon(inventoryWeapon);
		}
		SingleWeaponUI singleWeaponUI = Array.Find(weapons, (SingleWeaponUI w) => w.InventoryWeapon == inventoryWeapon);
		if (singleWeaponUI != null)
		{
			singleWeaponUI.UpdateAmmo();
		}
		else if (inventoryWeapon.WeaponType.ID == Data.WeaponTypeId.GRENADE)
		{
			if (amountGrenadesLbl != null)
			{
				amountGrenadesLbl.enabled = !inventoryWeapon.HasInfiniteAmmo;
				amountGrenadesLbl.text = inventoryWeapon.TotalFiniteAmmo.ToString();
			}
			if (infinityGrenadesSprite != null)
			{
				infinityGrenadesSprite.enabled = inventoryWeapon.HasInfiniteAmmo;
			}
		}
		else if (inventoryWeapon.WeaponType.ID == Data.WeaponTypeId.MOLOTOV)
		{
			if (amountMolotovsLbl != null)
			{
				amountGrenadesLbl.enabled = !inventoryWeapon.HasInfiniteAmmo;
				amountMolotovsLbl.text = inventoryWeapon.TotalFiniteAmmo.ToString();
			}
			if (infinityMolotovsSprite != null)
			{
				infinityMolotovsSprite.enabled = inventoryWeapon.HasInfiniteAmmo;
			}
		}
	}

	private void UpdateThrowableWeapon(InventoryWeapon inventoryWeapon)
	{
	}

	private void UpdateThrowablesAmmo(InventoryWeapon inventoryWeapon)
	{
		if (inventoryWeapon.WeaponType.ID != Data.WeaponTypeId.GRENADE && inventoryWeapon.WeaponType.ID != Data.WeaponTypeId.MOLOTOV)
		{
		}
	}

	private Vector3 GetWeaponPosition(WeaponType weaponType)
	{
		if (weapons != null)
		{
			SingleWeaponUI singleWeaponUI = Array.Find(weapons, (SingleWeaponUI w) => w.InventoryWeapon.WeaponType == weaponType);
			if (singleWeaponUI != null)
			{
				return singleWeaponUI.GetWeaponPosition();
			}
		}
		if (weaponType == Data.grenadeWeaponType)
		{
			if (amountGrenadesLbl != null)
			{
				return amountGrenadesLbl.transform.position;
			}
		}
		else if (weaponType == Data.molotovWeaponType && amountMolotovsLbl != null)
		{
			return amountMolotovsLbl.transform.position;
		}
		if (root != null)
		{
			return root.position;
		}
		return new Vector3(0f, 0f, 0f);
	}

	public void AddWeaponPickupEffect(GameObject weaponPickup, WeaponType weaponType, int ammo, Vector3 startPosition)
	{
		if (weapons == null)
		{
			return;
		}
		IFlyingUIElementType flyingUIElementType = weaponType.FlyingUIElementType;
		int amountSpawned = flyingUIElementType.GetAmountSpawned(ammo);
		int num = ammo;
		for (int i = 0; i < amountSpawned; i++)
		{
			int amount = num / (amountSpawned - i);
			num -= ammo;
			WeaponPickupEffect weaponPickupEffect = new WeaponPickupEffect(weaponPickup, flyingUIElementType, weaponType, amount, startPosition, (float)i * flyingUIElementType.GetDelayBetweenSpawns(), GetCameraOffset(GetWeaponPosition(weaponType)));
			weaponPickupEffects.Add(weaponPickupEffect);
			SingleWeaponUI singleWeaponUI = Array.Find(weapons, (SingleWeaponUI w) => w.InventoryWeapon.WeaponType == weaponType);
			if (singleWeaponUI != null)
			{
				singleWeaponUI.OnWeaponPickupStarted(weaponPickupEffect);
			}
		}
	}

	public void AddAmmoPickupEffect(GameObject ammoPickup, WeaponType weaponType, int ammo, Vector3 startPosition)
	{
		if (weapons == null)
		{
			return;
		}
		IFlyingUIElementType flyingUIElementType = weaponType.UsedAmmoType.FlyingUIElementType;
		int amountSpawned = flyingUIElementType.GetAmountSpawned(ammo);
		int num = ammo;
		for (int i = 0; i < amountSpawned; i++)
		{
			int amount = num / (amountSpawned - i);
			num -= ammo;
			AmmoPickupEffect ammoPickupEffect = new AmmoPickupEffect(ammoPickup, weaponType, flyingUIElementType, amount, startPosition, (float)i * flyingUIElementType.GetDelayBetweenSpawns(), GetCameraOffset(GetWeaponPosition(weaponType)));
			ammoPickupEffects.Add(ammoPickupEffect);
			SingleWeaponUI singleWeaponUI = Array.Find(weapons, (SingleWeaponUI w) => w.InventoryWeapon.WeaponType == weaponType);
			if (singleWeaponUI != null)
			{
				singleWeaponUI.OnAmmoPickupStarted(ammoPickupEffect);
			}
		}
	}

	private Vector3 GetCameraOffset(Vector3 targetPos)
	{
		Vector3 position = UICamera.currentCamera.WorldToScreenPoint(targetPos);
		Vector3 vector = Camera.main.ScreenToWorldPoint(position);
		return vector - Camera.main.transform.position;
	}
}
