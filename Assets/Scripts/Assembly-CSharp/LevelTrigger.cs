using UnityEngine;

public class LevelTrigger : MonoBehaviour
{
	public string triggerMessage = string.Empty;

	public bool destroyAfterUse = true;

	private bool hasTriggered;

	private bool playerInside;

	private float triggerEnterFrame = -1f;

	public void Init()
	{
		if (hasTriggered)
		{
			SendMessageAndCleanup();
		}
	}

	private void OnTriggerEnter2D(Collider2D collider2D)
	{
		if ((float)Time.frameCount == triggerEnterFrame || playerInside)
		{
			return;
		}
		if (!hasTriggered || !destroyAfterUse)
		{
			hasTriggered = true;
			if (LevelGameState.Instance != null)
			{
				SendMessageAndCleanup();
			}
		}
		if (collider2D.gameObject.layer == Data.PLAYER_LAYER)
		{
			playerInside = true;
		}
		triggerEnterFrame = Time.frameCount;
	}

	private void OnTriggerExit2D(Collider2D collider2D)
	{
		if (playerInside && collider2D.gameObject.layer == Data.PLAYER_LAYER)
		{
			playerInside = false;
		}
	}

	private void SendMessageAndCleanup()
	{
		LevelGameState.Instance.TriggerMessage(triggerMessage);
		if (destroyAfterUse)
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void Start()
	{
		if (triggerMessage == "DisableUserControls")
		{
			Debug.Log("DisableUserControls found at " + Misc.GameObjectFullName(base.gameObject));
		}
	}
}
