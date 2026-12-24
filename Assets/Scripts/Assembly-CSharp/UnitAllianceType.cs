public class UnitAllianceType
{
	public bool IsHero { get; set; }

	public bool IsZombie { get; set; }

	public bool IsGangster { get; set; }

	public bool IsArmy { get; set; }

	public int DefaultUnitLayer { get; set; }

	public int ProjectileLayer { get; set; }

	public int WorldLayerMask { get; set; }

	public int AllyLayerMask { get; set; }

	public int EnemyLayerMask { get; set; }

	public int DestructableLayerMask { get; set; }

	public int HittableLayerMask
	{
		get
		{
			return EnemyLayerMask | DestructableLayerMask | (1 << Data.WORLD_LAYER);
		}
	}

	public int DamageableLayerMask
	{
		get
		{
			return EnemyLayerMask | DestructableLayerMask;
		}
	}

	public UnitAllianceType Clone()
	{
		return (UnitAllianceType)MemberwiseClone();
	}
}
