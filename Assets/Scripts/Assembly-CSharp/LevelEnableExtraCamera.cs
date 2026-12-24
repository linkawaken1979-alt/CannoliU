using UnityEngine;

public class LevelEnableExtraCamera : LevelAction
{
	private static Rect UPPER_RIGHT = new Rect(0.69f, 0.525f, 0.3f, 0.3f);

	public Vector3 cameraLocation = Vector3.zero;

	public float lifeTime = 3f;

	private new Camera camera;

	private float cameraSize = 4f;

	private Rect cameraViewPort = UPPER_RIGHT;

	public override void DoAction(ITrigger trigger)
	{
		camera = new GameObject("ExtraCamera", typeof(Camera)).GetComponent<Camera>();
		camera.transform.position = cameraLocation;
		camera.orthographic = true;
		camera.orthographicSize = cameraSize;
		camera.rect = cameraViewPort;
		camera.depth = 0f;
		camera.gameObject.AddComponent<CornerFocusCamera>();
		CameraBehaviour.Instance.AddExtraCamera(camera);
		Object.Destroy(camera, lifeTime);
	}
}
