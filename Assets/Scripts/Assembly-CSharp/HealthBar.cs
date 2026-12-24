using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthBar
{
	public const float DEFAULT_HP_UPDATE_SIZE_SPEED = 2.5f;

	private const float HP_SCALE_PINGPONG_TIME = 0.3f;

	private const float hpScalePingPongMaxScale = 0.04f;

	private const float MAX_HEALED_PER_EFFECT = 15f;

	private const float TIME_BETWEEN_EFFECTS = 0.08f;

	private HealthBarType healthBarType;

	private Color currentColor;

	private GameObject colorBar;

	private UISprite colorBarSprite;

	private GameObject tube;

	private float defeatedSize;

	private bool hpScalePingPongEnabled;

	private float hpScalePingPongTimer;

	private Vector3 hpScalePingPongstartScale = default(Vector3);

	private Vector3 tubeStartScale;

	private bool hpSizeUpdateEnabled;

	private float currentHp;

	private float maxHp;

	private float hpUpdateSizeSpeed;

	private float hpUpdateSizetimer;

	private int hpSizeStartWidth;

	private int hpSizeTargetWidth;

	private float hiddenHp;

	private float unitHp;

	private List<GameObject> armorPieces = new List<GameObject>();

	private Animator animatorUI;

	private float colorScale;

	private bool animatorWantsToUpdateColor;

	private static readonly Color[] colors = new Color[3]
	{
		new Color(1f, 121f / 255f, 0f),
		new Color(200f / 255f, 200f / 255f, 100f / 255f),
		new Color(200f / 255f, 200f / 255f, 100f / 255f)
	};

	private List<HealthPickupEffect> healthPickupeffects = new List<HealthPickupEffect>();

	public HealthBar(Transform root, HealthBarType healthBarType)
	{
		this.healthBarType = healthBarType;
		tube = root.Find("Tube").gameObject;
		tube.GetComponent<UISprite>().width = healthBarType.PixelSize;
		colorBar = tube.transform.Find("ColorBar").gameObject;
		colorBarSprite = colorBar.GetComponent<UISprite>();
		if (healthBarType.IsArmored)
		{
			InitArmor(root, healthBarType.ArmorPieces);
		}
		tubeStartScale = tube.transform.localScale;
		ResetHPUpdateSizeSpeed();
		if (root.parent != null)
		{
			animatorUI = root.parent.GetComponent<Animator>();
		}
	}

	private void InitArmor(Transform root, int pieceCount)
	{
		Transform transform = root.Find("Armor");
		Transform transform2 = transform.Find("PFirst");
		Transform transform3 = transform.Find("PLast");
		Vector3 position = transform2.position;
		Vector3 position2 = transform3.position;
		UISprite component = transform2.GetComponent<UISprite>();
		int depth = component.depth;
		armorPieces.Add(transform2.gameObject);
		for (int i = 1; i < pieceCount - 1; i++)
		{
			float num = (float)i / (float)(pieceCount - 1);
			Vector3 position3 = (1f - num) * position + num * position2;
			Transform transform4 = (Transform)Object.Instantiate(transform2);
			transform4.parent = transform2.parent;
			transform4.localScale = transform2.localScale;
			transform4.position = position3;
			UISprite component2 = transform4.GetComponent<UISprite>();
			component2.depth = depth + i;
			armorPieces.Add(transform4.gameObject);
		}
		armorPieces.Add(transform3.gameObject);
	}

	public void RegisterArmor(ZeppelinArmor armor)
	{
		armor.EventLostArmor += OnArmorLost;
		armor.EventLostAllArmor += OnAllArmorLost;
	}

	public void OnTakeDamage(Unit unit, float amount)
	{
		if (animatorUI != null)
		{
			animatorUI.SetTrigger(Data.ANIMATOR_ON_TAKE_DAMAGE_PARAMETER);
		}
	}

	private void OnArmorLost(ZeppelinArmor zeppelinArmor)
	{
		RemoveArmorPiece();
	}

	private void OnAllArmorLost(ZeppelinArmor zeppelinArmor)
	{
		RemoveAllArmorPiecesInstantly();
	}

	private void RemoveArmorPiece()
	{
		if (armorPieces.Count <= 0)
		{
			return;
		}
		int index = armorPieces.Count - 1;
		GameObject gameObject = armorPieces[index];
		if (gameObject != null)
		{
			UISprite component = gameObject.GetComponent<UISprite>();
			if (component != null)
			{
				LevelCoroutineHelper.BeginCoroutine(FadeArmorPiece(component));
			}
		}
		armorPieces.RemoveAt(index);
	}

	private void RemoveAllArmorPiecesInstantly()
	{
		for (int i = 0; i < armorPieces.Count; i++)
		{
			GameObject gameObject = armorPieces[i];
			if (gameObject != null)
			{
				Object.Destroy(gameObject);
			}
		}
		armorPieces.Clear();
	}

	private IEnumerator FadeArmorPiece(UISprite sprite)
	{
		float startDuration = 1f;
		float remainingDuration = startDuration;
		while (remainingDuration > 0f)
		{
			yield return null;
			remainingDuration = Mathf.Max(0f, remainingDuration - Time.deltaTime);
			if (sprite != null)
			{
				sprite.alpha = remainingDuration / startDuration;
			}
		}
		if (sprite != null)
		{
			Object.Destroy(sprite.gameObject);
		}
	}

	public void Update()
	{
		Update(true);
	}

	private void Update(bool updateTime)
	{
		UpdateHealthPickupEffects();
		if (hpScalePingPongEnabled)
		{
			ScalePingPongEffect(updateTime);
		}
		if (hpSizeUpdateEnabled)
		{
			UpdateHpBarSize(updateTime);
			UpdateColor();
			return;
		}
		if (animatorWantsToUpdateColor)
		{
			UpdateColor();
			if (colorScale <= 0f)
			{
				animatorWantsToUpdateColor = false;
			}
		}
		if (currentHp <= 0f && colorBar != null)
		{
			colorBar.SetActive(false);
		}
	}

	private void UpdateHealthPickupEffects()
	{
		hiddenHp = 0f;
		bool flag = false;
		for (int num = healthPickupeffects.Count - 1; num >= 0; num--)
		{
			HealthPickupEffect healthPickupEffect = healthPickupeffects[num];
			healthPickupEffect.Update();
			if (healthPickupEffect.IsDone())
			{
				flag = true;
				StartHpScalePingPong();
				healthPickupeffects.RemoveAt(num);
			}
			else
			{
				hiddenHp += healthPickupEffect.Health;
			}
		}
		if (flag)
		{
			ChangedVisibleHP();
		}
	}

	public void AddHealthPickupEffect(float amount, Vector3 startPosition)
	{
		int num = Mathf.Max(1, Mathf.CeilToInt(amount / 15f));
		float health = amount / (float)num;
		Vector3 position = tube.transform.position;
		Vector3 position2 = UICamera.currentCamera.WorldToScreenPoint(position);
		Vector3 vector = Camera.main.ScreenToWorldPoint(position2);
		Vector3 mainCameraOffset = vector - Camera.main.transform.position;
		for (int i = 0; i < num; i++)
		{
			float waitBeforeEffectTime = (float)i * 0.08f;
			HealthPickupEffect item = new HealthPickupEffect(health, startPosition, waitBeforeEffectTime, mainCameraOffset);
			healthPickupeffects.Add(item);
		}
		hiddenHp += amount;
	}

	public void StartHpScalePingPong()
	{
		if (tube == null)
		{
			Debug.LogWarning("Missing hp tube");
			return;
		}
		hpScalePingPongstartScale = tube.transform.localScale;
		hpScalePingPongEnabled = true;
		hpScalePingPongTimer = 0f;
	}

	public void SetHpUpdateSizeSpeed(float newValue)
	{
		hpUpdateSizeSpeed = newValue;
	}

	public void ResetHPUpdateSizeSpeed()
	{
		hpUpdateSizeSpeed = 2.5f;
	}

	public void OnUnitRespawned()
	{
		if (colorBar != null)
		{
			colorBar.SetActive(true);
		}
	}

	private void ScalePingPongEffect(bool updateTime)
	{
		if (updateTime)
		{
			hpScalePingPongTimer = Mathf.Min(0.3f, hpScalePingPongTimer + Time.deltaTime);
		}
		Vector3 vector = new Vector3(hpScalePingPongstartScale.x * 1.04f, hpScalePingPongstartScale.y * 1.04f, hpScalePingPongstartScale.z);
		float num = hpScalePingPongTimer / 0.3f;
		if (num < 0.5f)
		{
			tube.transform.localScale = Vector3.Slerp(hpScalePingPongstartScale, vector, num * 2f);
		}
		else
		{
			tube.transform.localScale = Vector3.Slerp(vector, tubeStartScale, (num - 0.5f) * 2f);
		}
		if (hpScalePingPongTimer >= 0.3f)
		{
			hpScalePingPongEnabled = false;
		}
	}

	public void UpdateHP(Unit unit, bool instant = false)
	{
		if (unit == null)
		{
			Debug.LogWarning("Can't update hp size cause unit is null");
			return;
		}
		unitHp = unit.HitPoints;
		maxHp = unit.UnitType.StartHitPoints;
		ChangedVisibleHP();
		if (instant && healthBarType.StartsFull)
		{
			hpUpdateSizetimer = 1f;
		}
		Update(false);
	}

	private void ChangedVisibleHP()
	{
		hpSizeUpdateEnabled = true;
		hpUpdateSizetimer = 0f;
		currentHp = unitHp;
		hpSizeStartWidth = colorBarSprite.width;
		float num = currentHp - hiddenHp;
		if (num < 1f && hiddenHp > 1f)
		{
			num = 1f;
		}
		hpSizeTargetWidth = (int)Mathf.Lerp(healthBarType.DefeatedPixelSize, healthBarType.PixelSize, num / maxHp);
	}

	private void UpdateHpBarSize(bool updateTime)
	{
		if (updateTime)
		{
			hpUpdateSizetimer += Time.deltaTime * hpUpdateSizeSpeed;
		}
		colorBarSprite.width = (int)Mathf.Lerp(hpSizeStartWidth, hpSizeTargetWidth, hpUpdateSizetimer);
		if (hpUpdateSizetimer >= 1f)
		{
			animatorWantsToUpdateColor = true;
			hpSizeUpdateEnabled = false;
			hpUpdateSizetimer = 0f;
		}
	}

	private void UpdateColor()
	{
		float num = (currentHp - hiddenHp) / maxHp;
		int num2 = Mathf.Clamp((int)(num * (float)colors.Length), 0, colors.Length - 1);
		Color color = colors[num2];
		if (animatorUI != null && animatorUI.gameObject.activeInHierarchy)
		{
			colorScale = animatorUI.GetFloat(Data.ANIMATOR_COLOR_PARAMETER);
		}
		else
		{
			colorScale = Mathf.Max(0f, colorScale - 2f * Time.deltaTime);
		}
		Color color2 = new Color(color.r + 0.5f, color.g - 0.5f, color.b - 0.5f);
		color = color * (1f - colorScale) + color2 * colorScale;
		if (color != currentColor)
		{
			colorBarSprite.color = color;
			currentColor = color;
		}
	}
}
