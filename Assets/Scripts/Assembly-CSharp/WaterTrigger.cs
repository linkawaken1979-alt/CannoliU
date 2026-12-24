using System.Collections.Generic;
using UnityEngine;

public class WaterTrigger : MonoBehaviour
{
	public bool instantKill = true;

	public bool damaging;

	private static float WATER_DAMAGE = 3f;

	private float timeLastSplashOutgoing;

	public Color waterCharacterColor = new Color(88f / 255f, 94f / 255f, 148f / 255f);

	public Color waterSplashColor = new Color(88f / 255f, 94f / 255f, 148f / 255f);

	public Transform invulnerableUnitsPlaced;

	private List<GameObject> itemsInSea = new List<GameObject>();

	private void OnTriggerEnter2D(Collider2D col2D)
	{
		GameObject item = col2D.transform.root.gameObject;
		if (itemsInSea.Contains(item))
		{
			return;
		}
		float num = base.GetComponent<Collider2D>().transform.position.y + (((BoxCollider2D)base.GetComponent<Collider2D>()).offset.y + ((BoxCollider2D)base.GetComponent<Collider2D>()).size.y / 2f) * base.transform.lossyScale.y;
		if ((bool)col2D.GetComponent<Projectile>())
		{
			col2D.GetComponent<Projectile>().EnterWater(waterSplashColor);
		}
		Unit component = col2D.GetComponent<Unit>();
		if (component != null)
		{
			if (!(col2D is CircleCollider2D))
			{
				return;
			}
			itemsInSea.Add(item);
			component.EnableWaterBodySplashes(num, waterCharacterColor);
			if (component.Velocity.y < -1.75f)
			{
				CreateWaterSplash(col2D, num);
			}
			if (component.CanTakeDamageNow() && instantKill)
			{
				if (component.Invulnerable && invulnerableUnitsPlaced != null)
				{
					component.SetBottomOnPosition(invulnerableUnitsPlaced.position, true);
				}
				else
				{
					component.TakeFatalDamage(Vector2.zero, this);
				}
			}
		}
		else if ((bool)col2D.GetComponent<Hat>())
		{
			Renderer renderer = col2D.GetComponent<Renderer>();
			if (renderer != null)
			{
				renderer.enabled = false;
			}
		}
		else if (col2D.transform.position.y > base.transform.TransformPoint(GetComponent<BoxCollider2D>().offset).y + Misc.GetObjectSizeByCollider(base.gameObject).y * 0.45f)
		{
			Rigidbody2D component2 = col2D.GetComponent<Rigidbody2D>();
			if (component2 != null)
			{
				component2.drag = Mathf.Max(component2.drag, 10f);
				component2.angularDrag = Mathf.Max(component2.angularDrag, 10f);
			}
			CreateWaterSplash(col2D, num);
			itemsInSea.Add(item);
		}
	}

	private void OnTriggerExit2D(Collider2D col2D)
	{
		if (!itemsInSea.Contains(col2D.transform.root.gameObject))
		{
			return;
		}
		bool flag = true;
		if ((bool)col2D.gameObject.GetComponent<Unit>())
		{
			if (col2D is CircleCollider2D)
			{
				StartCoroutine(col2D.gameObject.GetComponent<Unit>().StopWaterBodySplashes());
			}
			else
			{
				flag = false;
			}
			if (col2D.GetComponent<Unit>().Velocity.y > 1.75f && col2D is CircleCollider2D && Time.realtimeSinceStartup > timeLastSplashOutgoing + 0.5f)
			{
				float colliderTopYPosition = base.GetComponent<Collider2D>().transform.position.y + (((BoxCollider2D)base.GetComponent<Collider2D>()).offset.y + ((BoxCollider2D)base.GetComponent<Collider2D>()).size.y / 2f) * base.transform.lossyScale.y;
				CreateWaterSplash(col2D, colliderTopYPosition);
				timeLastSplashOutgoing = Time.realtimeSinceStartup;
			}
		}
		if (flag)
		{
			itemsInSea.Remove(col2D.transform.root.gameObject);
		}
	}

	private void OnTriggerStay2D(Collider2D col2D)
	{
		if ((bool)col2D.GetComponent<WorldCollisionSound>())
		{
			Object.Destroy(col2D.GetComponent<WorldCollisionSound>());
		}
		if (col2D.gameObject.layer == Data.PLAYER_LAYER && damaging)
		{
			Unit component = col2D.GetComponent<Unit>();
			if (component != null && component.CanTakeDamageNow())
			{
				component.TakeDamage(WATER_DAMAGE * Time.fixedDeltaTime, null, Data.poisonWaterDamageType, Vector2.zero, Vector2.zero, Vector2.zero, true, false, this);
			}
		}
	}

	private void CreateWaterSplash(Collider2D col2D, float colliderTopYPosition)
	{
		Vector2 vector = col2D.transform.localScale;
		float value = 0f;
		if (col2D is CircleCollider2D)
		{
			value = ((CircleCollider2D)col2D).radius * Mathf.Abs(vector.x) * 2f;
		}
		else if (col2D is BoxCollider2D)
		{
			value = ((BoxCollider2D)col2D).size.x * Mathf.Abs(vector.x) * 1.5f;
		}
		value = Mathf.Clamp(value, 0.25f, 1f);
		GameObject gameObject = (GameObject)Object.Instantiate(Resources.Load("Prefabs/Particles/Water/WaterSplash"), new Vector3(col2D.transform.position.x, colliderTopYPosition, col2D.transform.position.z), Quaternion.identity);
		gameObject.transform.localScale = gameObject.transform.localScale * value;
		SpriteRenderer[] components = gameObject.GetComponents<SpriteRenderer>();
		for (int i = 0; i < components.Length; i++)
		{
			components[i].color = waterSplashColor;
		}
		Data.SoundTypeId soundTypeId = Data.SoundTypeId.NONE;
		soundTypeId = ((!col2D.GetComponent<Unit>()) ? Data.SoundTypeId.WATER_SPLASH_OBJECTS1 : Data.SoundTypeId.WATER_SPLASH_UNITS1);
		Data.GetSoundTypeObject(soundTypeId).PlayStationary3DSoundClip(gameObject.transform.position);
		Object.Destroy(gameObject, 3f);
	}

	private Vector3 GetColliderCenterPosition(Collider2D col2D)
	{
		Vector2 vector = col2D.transform.localScale;
		Vector2 vector2 = col2D.transform.position;
		Vector2 vector3 = Vector2.zero;
		float num = 0f;
		if (col2D is CircleCollider2D)
		{
			vector3 = ((CircleCollider2D)col2D).offset;
			num = ((CircleCollider2D)col2D).radius;
		}
		else if (col2D is BoxCollider2D)
		{
			vector3 = ((BoxCollider2D)col2D).offset;
		}
		return new Vector3(vector3.x * vector.x + vector2.x, (vector3.y - num) * vector.y + vector2.y, 0f);
	}
}
