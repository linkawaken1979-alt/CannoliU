using System;
using UnityEngine;

public class UnitQuoteType
{
	private float lastUsedQuote = float.NegativeInfinity;

	public SoundType SoundType { get; private set; }

	public Predicate<UnitType> UnitCondition { get; private set; }

	public Predicate<DamageType> DamageCondition { get; private set; }

	public Predicate<WeaponType> WeaponCondition { get; private set; }

	public bool HeadshotOnly { get; private set; }

	public float Weight { get; private set; }

	public float MinRepeatTime { get; private set; }

	public bool CanBePlayedSimultaneous { get; private set; }

	public bool WasNotPlayedTooRecent
	{
		get
		{
			return Time.realtimeSinceStartup - lastUsedQuote >= MinRepeatTime;
		}
	}

	public UnitQuoteType(SoundType soundType, float weight = 1f, Predicate<UnitType> unitCondition = null, Predicate<DamageType> damageCondition = null, Predicate<WeaponType> weaponCondition = null, float minRepeatTime = 300f, bool canBePlayedSimultaneous = false, bool headshotOnly = false)
	{
		SoundType = soundType;
		Weight = weight;
		UnitCondition = unitCondition;
		DamageCondition = damageCondition;
		WeaponCondition = weaponCondition;
		MinRepeatTime = minRepeatTime;
		CanBePlayedSimultaneous = canBePlayedSimultaneous;
		HeadshotOnly = headshotOnly;
	}

	public void OnUsedQuote()
	{
		lastUsedQuote = Time.realtimeSinceStartup;
	}
}
