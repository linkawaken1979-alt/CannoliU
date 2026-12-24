using UnityEngine;

public class UnitBodyArmor
{
	private abstract class BodyArmorPiece
	{
		protected UnitBodyArmorType unitBodyArmorType;

		protected Transform armorRoot;

		public BodyArmorPiece(UnitBodyArmorType unitBodyArmorType, Transform unitRoot, bool backArmor)
		{
			this.unitBodyArmorType = unitBodyArmorType;
			armorRoot = Misc.FindChildRecursively(unitRoot, (!backArmor) ? unitBodyArmorType.NameInPrefab : unitBodyArmorType.BackNameInPrefab);
		}

		public abstract bool IsHit(Vector2 position, Vector2 impactVelocity);

		public virtual void OnHit(Vector2 impactPosition, Vector2 impactVelocity)
		{
			if (unitBodyArmorType.IsCircular)
			{
				float angle = Mathf.Atan2(impactVelocity.y, 0f - impactVelocity.x) * 57.29578f;
				Vector2 vector = armorRoot.position;
				float num = 0.06f;
				float num2 = impactPosition.y - vector.y;
				float num3 = num - num2 * num2;
				if (num3 < 0f)
				{
					if (impactPosition.y > vector.y)
					{
						impactPosition.y = vector.y + num;
					}
					else
					{
						impactPosition.y = vector.y - num;
					}
					impactPosition.x = vector.x;
				}
				else
				{
					impactPosition.x = vector.x - Mathf.Sign(impactVelocity.x) * Mathf.Sqrt(num3);
				}
				unitBodyArmorType.ParticleEffectType.Show(impactPosition, angle);
			}
			else
			{
				float angle2 = Mathf.Atan2(impactVelocity.x, impactVelocity.y) * 57.29578f;
				unitBodyArmorType.ParticleEffectType.Show(impactPosition, angle2);
			}
		}
	}

	private class SpriteArmorPiece : BodyArmorPiece
	{
		private SpriteRenderer spriteRenderer;

		public SpriteArmorPiece(UnitBodyArmorType unitBodyArmorType, Transform unitRoot, bool backArmor)
			: base(unitBodyArmorType, unitRoot, backArmor)
		{
			spriteRenderer = armorRoot.GetComponent<SpriteRenderer>();
		}

		public override bool IsHit(Vector2 position, Vector2 impactVelocity)
		{
			Bounds bounds = spriteRenderer.bounds;
			return bounds.min.y <= position.y && position.y <= bounds.max.y;
		}
	}

	private class TopAndBottomArmorPiece : BodyArmorPiece
	{
		private Transform top;

		private Transform bottom;

		public TopAndBottomArmorPiece(UnitBodyArmorType unitBodyArmorType, Transform unitRoot, bool backArmor)
			: base(unitBodyArmorType, unitRoot, backArmor)
		{
			top = armorRoot.Find("Top");
			bottom = armorRoot.Find("Bot");
		}

		public override bool IsHit(Vector2 position, Vector2 impactVelocity)
		{
			return bottom.position.y <= position.y && position.y <= top.position.y;
		}

		public override void OnHit(Vector2 impactPosition, Vector2 impactVelocity)
		{
			float angle = Mathf.Atan2(impactVelocity.x, impactVelocity.y) * 57.29578f;
			Vector2 vector = Misc.ClosestPointOnLinePieceToPoint(top.position, bottom.position, impactPosition);
			unitBodyArmorType.ParticleEffectType.Show(vector, angle);
		}
	}

	private UnitBodyArmorType unitBodyArmorType;

	private BodyArmorPiece frontArmor;

	private BodyArmorPiece backArmor;

	public UnitBodyArmor(UnitBodyArmorType unitBodyArmorType, Transform unitRoot)
	{
		this.unitBodyArmorType = unitBodyArmorType;
		frontArmor = GetArmorPiece(unitRoot, false);
		if (unitBodyArmorType.HasSeparateBackArmor)
		{
			backArmor = GetArmorPiece(unitRoot, true);
		}
	}

	public bool IsHit(Vector2 position, Vector2 impactVelocity, bool unitFacingRight)
	{
		return GetCorrectArmor(impactVelocity, unitFacingRight).IsHit(position, impactVelocity);
	}

	private BodyArmorPiece GetCorrectArmor(Vector2 impactVelocity, bool unitFacingRight)
	{
		if (backArmor == null || impactVelocity.x == 0f || unitFacingRight == impactVelocity.x < 0f)
		{
			return frontArmor;
		}
		return backArmor;
	}

	private BodyArmorPiece GetArmorPiece(Transform unitRoot, bool backArmor)
	{
		if (unitBodyArmorType.HasTopAndBottomPoints)
		{
			return new TopAndBottomArmorPiece(unitBodyArmorType, unitRoot, backArmor);
		}
		return new SpriteArmorPiece(unitBodyArmorType, unitRoot, backArmor);
	}

	public void OnHit(Vector2 impactPosition, Vector2 impactVelocity, bool unitFacingRight)
	{
		if (unitBodyArmorType.ParticleEffectType != null && impactVelocity != Vector2.zero)
		{
			GetCorrectArmor(impactVelocity, unitFacingRight).OnHit(impactPosition, impactVelocity);
		}
	}
}
