using UnityEngine;

public class DestroyAudioZoneAction : LevelAction
{
	public AudioZone audioZone;

	public override void DoAction(ITrigger trigger)
	{
		if (audioZone != null)
		{
			audioZone.DestroySelf();
			audioZone = null;
		}
		Object.Destroy(this);
	}
}
