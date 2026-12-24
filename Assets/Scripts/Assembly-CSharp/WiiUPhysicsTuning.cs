#if UNITY_WIIU
using UnityEngine;

// Wii U only: physics solver steps come from the Graphics setting.
// The project settings stay at the original values so the PC editor is not changed.
public class WiiUPhysicsTuning : MonoBehaviour
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Boot()
	{
		Apply();
	}

	public static void Apply()
	{
		Physics2D.velocityIterations = WiiUOptions.PhysicsVelocityIterations;
		Physics2D.positionIterations = WiiUOptions.PhysicsPositionIterations;
	}
}
#endif
