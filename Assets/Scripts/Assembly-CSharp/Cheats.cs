using System;

public static class Cheats
{
	public static bool AllWeapons { get; private set; }

	public static bool IncreasedDamage { get; private set; }

	public static bool InfiniteAmmo { get; private set; }

	public static bool NoReload { get; private set; }

	public static bool Unstoppable { get; private set; }

	public static bool Invulnerable { get; private set; }

	public static bool CheatMenuEnabled { get; private set; }

	public static bool HasCheatsEnabled
	{
		get
		{
			return AllWeapons || IncreasedDamage || InfiniteAmmo || NoReload || Unstoppable || Invulnerable;
		}
	}

	public static event Action<bool> EventAllWeaponsChanged;

	public static event Action<bool> EventInfiniteAmmoChanged;

	public static event Action<bool> EventNoReloadChanged;

	public static event Action<bool> EventUnstoppableChanged;

	public static event Action<bool> EventInvulnerableChanged;

	public static event Action<bool> EventIncreasedDamageChanged;

	public static event Action<bool> EventCheatsMenuEnabledChanged;

	public static void EnableNoReload(bool enabled)
	{
		if (NoReload != enabled)
		{
			NoReload = enabled;
			if (EventNoReloadChanged != null)
			{
				EventNoReloadChanged(NoReload);
			}
		}
	}

	public static void EnableAllWeapons(bool enabled)
	{
		if (AllWeapons != enabled)
		{
			AllWeapons = enabled;
			if (EventAllWeaponsChanged != null)
			{
				EventAllWeaponsChanged(AllWeapons);
			}
		}
	}

	public static void EnableInfiniteAmmo(bool enabled)
	{
		if (InfiniteAmmo != enabled)
		{
			InfiniteAmmo = enabled;
			if (EventInfiniteAmmoChanged != null)
			{
				EventInfiniteAmmoChanged(InfiniteAmmo);
			}
		}
	}

	public static void EnableUnstoppableMode(bool enabled)
	{
		if (Unstoppable != enabled)
		{
			Unstoppable = enabled;
			if (EventUnstoppableChanged != null)
			{
				EventUnstoppableChanged(Unstoppable);
			}
		}
	}

	public static void EnableInvulnerableMode(bool enabled)
	{
		if (Invulnerable != enabled)
		{
			Invulnerable = enabled;
			if (EventInvulnerableChanged != null)
			{
				EventInvulnerableChanged(Invulnerable);
			}
		}
	}

	public static void EnableIncreasedDamage(bool enabled)
	{
		if (IncreasedDamage != enabled)
		{
			IncreasedDamage = enabled;
			if (EventIncreasedDamageChanged != null)
			{
				EventIncreasedDamageChanged(IncreasedDamage);
			}
		}
	}

	public static void EnableCheatsMenu(bool enabled)
	{
		if (CheatMenuEnabled != enabled)
		{
			CheatMenuEnabled = enabled;
			if (EventCheatsMenuEnabledChanged != null)
			{
				EventCheatsMenuEnabledChanged(CheatMenuEnabled);
			}
		}
	}
}
