using System;
using UnityEngine;

public abstract class ProjectileAddOn : MonoBehaviour
{
	public virtual void Init(Projectile projectile)
	{
	}

	public virtual void UpdateBeforeHit(int layerMask)
	{
	}

	public virtual void ForEachHit(Action<Collider2D> action, int layerMask)
	{
	}

	public virtual void OnDecoupled()
	{
	}

	public virtual void OnWeaponHolderDeath()
	{
	}
}
