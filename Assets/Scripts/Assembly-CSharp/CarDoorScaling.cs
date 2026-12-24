using UnityEngine;

public class CarDoorScaling : MonoBehaviour
{
	private void Start()
	{
		if (base.transform.localScale.x < 0f)
		{
			Sprite sprite = new Sprite();
			Transform transform = base.transform.Find("BlackCarDoorFront");
			if (transform != null)
			{
				SpriteRenderer component = transform.GetComponent<SpriteRenderer>();
				if (component != null)
				{
					string text = component.sprite.name + "Reversed";
					sprite = (component.sprite = Resources.Load<Sprite>("Textures/Destructables/Vehicles/Cars/" + text));
					Transform child = transform.GetChild(0);
					if (child != null)
					{
						Transform transform2 = child.Find("CarDoorSpin1");
						if (transform2 != null)
						{
							SpriteRenderer component2 = transform2.GetComponent<SpriteRenderer>();
							if (component2 != null)
							{
								component2.sprite = sprite;
							}
						}
					}
				}
			}
			Transform transform3 = base.transform.Find("CarDoorInsideFront");
			Transform child2 = transform3.GetChild(0);
			if (child2 != null)
			{
				Transform transform4 = child2.Find("CarDoorSpin1");
				if (transform4 != null)
				{
					SpriteRenderer component3 = transform4.GetComponent<SpriteRenderer>();
					if (component3 != null)
					{
						component3.sprite = sprite;
					}
				}
			}
		}
		Object.Destroy(this);
	}
}
