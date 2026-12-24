using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRFallRespawn : MonoBehaviour
	{
		public float BelowLevel;

		private GrahamVRContinuousMovementPhysics move;

		private Rigidbody body;

		private Vector3 spawnPos;

		private Quaternion spawnRot;

		private float killY;

		private bool ready;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Boot()
		{
			// Rebuilt from native code (token 0x06000252, RVA 0x31125C8)
			if (Object.FindAnyObjectByType<GrahamVRFallRespawn>() == null) {
				new GameObject("[Graham Fall Respawn]").AddComponent<GrahamVRFallRespawn>();
			}
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x06000253, RVA 0x31126B0)
			Invoke("Setup", 0.5f);
		}

		private void Setup()
		{
			// Rebuilt from native code (token 0x06000254, RVA 0x3112700)
			foreach (GrahamVRContinuousMovementPhysics physics in Object.FindObjectsByType<GrahamVRContinuousMovementPhysics>(FindObjectsSortMode.None)) {
				if (physics.GetComponentInParent<GrahamVR.Networking.GrahamVRNetworkPlayer>() == null) {
					move = physics;
					break;
				}
			}
			if (move != null) {
				body = move.rb == null ? move.GetComponent<Rigidbody>() : move.rb;
				if (body != null) {
					spawnPos = body.position;
					spawnRot = body.rotation;
					float lowest = float.MaxValue;
					foreach (Collider col in Object.FindObjectsByType<Collider>(FindObjectsSortMode.None)) {
						if (col.isTrigger || !col.enabled || col.attachedRigidbody != null) continue;
						if (col.bounds.size.sqrMagnitude > 1e+08f) continue;
						lowest = Mathf.Min(lowest, col.bounds.min.y);
					}
					ready = true;
					killY = Mathf.Min(lowest == float.MaxValue ? spawnPos.y - 10f : lowest, spawnPos.y - 2f) - BelowLevel;
					return;
				}
			}
			Destroy(gameObject);
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x06000255, RVA 0x3112AF0)
			if (!ready) return;
			if (body == null) return;
			if (!(body.position.y < killY)) return;
			Respawn();
		}

		private void Respawn()
		{
			// Rebuilt from native code (token 0x06000256, RVA 0x3112B90)
			Transform transform;
			var y = spawnPos.y;
			var z = spawnPos.z;
			var x = spawnPos.x;
			var position = body.position;
			var transform3 = body.transform;
			if (Camera.main == null) {
				transform = null;
			} else {
				transform = Camera.main.transform;
			}
			var transform4 = transform3;
			while (transform4.parent != null) {
				if (transform == null) {
					break;
				}
				if (transform.IsChildOf(transform4)) {
					break;
				}
				transform4 = transform4.parent;
			}
			var hashSet = new System.Collections.Generic.HashSet<Rigidbody>(transform4.GetComponentsInChildren<Rigidbody>(true));
			var objectsByType = Object.FindObjectsByType<GrahamVRGrabPhysics>(FindObjectsSortMode.None);
			Transform transform2;
			if (objectsByType.Length < 1) {
				transform2 = transform4;
			} else {
				var local = 0;
				var transform5 = transform4;
				do {
					var grahamVRGrabPhysics = objectsByType[(int)local];
					if (!(grahamVRGrabPhysics.GetComponentInParent<GrahamVR.Networking.GrahamVRNetworkPlayer>() != null)) {
						var rigidbody = grahamVRGrabPhysics.GetComponent<Rigidbody>();
						if (rigidbody != null) {
							hashSet.Add(rigidbody);
						}
					}
					local++;
				} while (local < objectsByType.Length);
				transform2 = transform5;
			}
			var position2 = transform2.position;
			transform2.position = new Vector3(x - position.x + position2.x, y - position.y + position2.y, z - position.z + position2.z);
			var transform6 = transform2;
			foreach (var current in hashSet) {
				if (current == null) {
					continue;
				}
				if (!current.transform.IsChildOf(transform6)) {
					var transform7 = current.transform;
					var position3 = transform7.position;
					transform7.position = new Vector3(x - position.x + position3.x, y - position.y + position3.y, z - position.z + position3.z);
				}
				current.position = current.transform.position;
				if (current.isKinematic) {
					continue;
				}
				current.linearVelocity = Vector3.zero;
				current.angularVelocity = Vector3.zero;
			}
			body.rotation = spawnRot;
			Physics.SyncTransforms();
			Debug.Log("[Tubby] Fell off the map: back to the spawn.");
		}

		public GrahamVRFallRespawn()
		{
			// Rebuilt from native code (token 0x06000257, RVA 0x3113200)
			BelowLevel = 25f;
		}
	}
}
