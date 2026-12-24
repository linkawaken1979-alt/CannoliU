using UnityEngine;

public class ExplosionAction : LevelAction
{
	public Data.ExplosionEffectTypeId explosion;

	public bool removeGameObjectAfterUse;

	public override void DoAction(ITrigger trigger)
	{
		ExplosionEffectType explosionEffectType = Data.ExplosionEffectTypeId2Object(explosion);
		if (explosionEffectType != null)
		{
			explosionEffectType.Explode(base.gameObject, null, base.gameObject);
		}
		if (removeGameObjectAfterUse)
		{
			Object.Destroy(base.gameObject);
		}
		else
		{
			Object.Destroy(this);
		}
	}
}
