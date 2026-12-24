using Photon.Pun;
using Smooth;
using UnityEngine;

public class SmoothSyncExamplePlayerControllerPUN2 : MonoBehaviourPunCallbacks
{
	private Rigidbody rb;

	private Rigidbody2D rb2D;

	private SmoothSyncPUN2 smoothSync;

	private SmoothSyncPUN2 childSmoothSync;

	public float transformMovementSpeed;

	public float rigidbodyMovementForce;

	public GameObject childObjectToControl;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public static bool validateStateOfPlayer(StatePUN2 latestReceivedState, StatePUN2 latestValidatedState)
	{
		return false;
	}
}
