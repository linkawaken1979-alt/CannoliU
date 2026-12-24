using UnityEngine;

public class WorldCollisionSound : MonoBehaviour
{
	public Data.SoundTypeId soundTypeId;

	private SoundType soundType;

	private void Start()
	{
		soundType = Data.GetSoundTypeObject(soundTypeId);
		if (soundType == null)
		{
			Debug.LogWarning(string.Concat("Destroyed world collision sound because the sound type id ", soundTypeId, " gave a null sound type."));
			Object.Destroy(this);
		}
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		if (collision.relativeVelocity.y < 0f && soundType != null)
		{
			soundType.PlayStationary3DSoundClip(collision.contacts[0].point);
			Object.Destroy(this);
		}
	}
}
