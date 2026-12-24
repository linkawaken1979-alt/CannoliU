using UnityEngine;

public class DamageType
{
	private string standingDeathAnimationPath;

	private Object standingDeathAnimationObject;

	private string crawlingDeathAnimationPath;

	private Object crawlingDeathAnimationObject;

	private string floaterDeathAnimationPath;

	private Object floaterDeathAnimationObject;

	private string ratDeathAnimationPath;

	private Object ratDeathAnimationObject;

	private int lastPreload = -1;

	public bool CausesHit { get; private set; }

	public bool CanParalyse { get; private set; }

	public bool CanSlowDown { get; private set; }

	public bool IsMelee { get; private set; }

	public bool IsBullet { get; private set; }

	public bool IsElectric { get; private set; }

	public bool IsFire { get; private set; }

	public bool IsGas { get; private set; }

	public bool IsExplosive { get; private set; }

	public bool IsNasty { get; private set; }

	public SoundType UnitHitSoundType { get; private set; }

	public SoundType UnitDeathSoundType { get; private set; }

	public bool CanDestroyDestructables
	{
		get
		{
			return DestructableDamageFactor > 0f;
		}
	}

	public float DestructableDamageFactor { get; private set; }

	public bool ShowBlood { get; private set; }

	public bool CanBeBlockedByBodyArmor { get; private set; }

	public Object StandingDeathAnimationObject
	{
		get
		{
			if (standingDeathAnimationObject == null)
			{
				standingDeathAnimationObject = Resources.Load(standingDeathAnimationPath);
			}
			return standingDeathAnimationObject;
		}
	}

	public Object CrawlingDeathAnimationObject
	{
		get
		{
			if (crawlingDeathAnimationObject == null)
			{
				crawlingDeathAnimationObject = Resources.Load(crawlingDeathAnimationPath);
			}
			return crawlingDeathAnimationObject;
		}
	}

	public Object FloaterDeathAnimationObject
	{
		get
		{
			if (floaterDeathAnimationObject == null)
			{
				floaterDeathAnimationObject = Resources.Load(floaterDeathAnimationPath);
			}
			return floaterDeathAnimationObject;
		}
	}

	public Object RatDeathAnimationObject
	{
		get
		{
			if (ratDeathAnimationObject == null)
			{
				ratDeathAnimationObject = Resources.Load(ratDeathAnimationPath);
			}
			return ratDeathAnimationObject;
		}
	}

	public DamageType(bool causesHit, bool canParalyse, bool canSlowDown, float destructableDamageFactor, bool showBlood, bool canBeBlockedByBodyArmor, bool isMelee = false, bool isBullet = false, bool isElectric = false, bool isFire = false, bool isGas = false, bool isExplosive = false, bool isNasty = false, string standingDeathAnimationPath = "", string crawlingDeathAnimationPath = "", string floaterDeathAnimationPath = "", string ratDeathAnimationPath = "", SoundType unitHitSoundType = null, SoundType unitDeathSoundType = null)
	{
		CausesHit = causesHit;
		CanParalyse = canParalyse;
		CanSlowDown = canSlowDown;
		DestructableDamageFactor = destructableDamageFactor;
		ShowBlood = showBlood;
		CanBeBlockedByBodyArmor = canBeBlockedByBodyArmor;
		IsMelee = isMelee;
		IsBullet = isBullet;
		IsElectric = isElectric;
		IsFire = isFire;
		IsGas = isGas;
		IsExplosive = isExplosive;
		IsNasty = isNasty;
		this.standingDeathAnimationPath = standingDeathAnimationPath;
		this.crawlingDeathAnimationPath = crawlingDeathAnimationPath;
		this.floaterDeathAnimationPath = floaterDeathAnimationPath;
		this.ratDeathAnimationPath = ratDeathAnimationPath;
		UnitHitSoundType = unitHitSoundType;
		UnitDeathSoundType = unitDeathSoundType;
	}

	public void Preload()
	{
		if (lastPreload != Time.frameCount)
		{
			lastPreload = Time.frameCount;
			if (standingDeathAnimationObject == null && standingDeathAnimationPath.Length > 0)
			{
				standingDeathAnimationObject = Resources.Load(standingDeathAnimationPath);
			}
			if (crawlingDeathAnimationObject == null && crawlingDeathAnimationPath.Length > 0)
			{
				crawlingDeathAnimationObject = Resources.Load(crawlingDeathAnimationPath);
			}
			if (floaterDeathAnimationObject == null && floaterDeathAnimationPath.Length > 0)
			{
				floaterDeathAnimationObject = Resources.Load(floaterDeathAnimationPath);
			}
			if (ratDeathAnimationObject == null && ratDeathAnimationPath.Length > 0)
			{
				ratDeathAnimationObject = Resources.Load(ratDeathAnimationPath);
			}
		}
	}

	public bool HasSpecialDeathAnimations(UnitType unitType)
	{
		if (unitType.IsCrawler)
		{
			return CrawlingDeathAnimationObject != null;
		}
		if (unitType.IsRat)
		{
			return RatDeathAnimationObject != null;
		}
		if (unitType.IsFloater)
		{
			return FloaterDeathAnimationObject != null;
		}
		return StandingDeathAnimationObject != null;
	}
}
