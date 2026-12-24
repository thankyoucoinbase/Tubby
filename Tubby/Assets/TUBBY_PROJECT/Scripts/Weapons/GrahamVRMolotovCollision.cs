using Photon.Pun;
using UnityEngine;

namespace GrahamVR.Company
{
	public class GrahamVRMolotovCollision : MonoBehaviourPunCallbacks
	{
		public GameObject firePrefab;

		public float velocityThreshold;

		public LayerMask collisionLayer;

		private Rigidbody ead;

		private void Awake()
		{
			// Rebuilt from native code (token 0x060015CB, RVA 0x30D24CC)
			if (!this.photonView.IsMine) {
				this.enabled = false;
			}
		}

		private void OnCollisionEnter(Collision collision)
		{
			// Rebuilt from native code (token 0x060015CC, RVA 0x30D2508)
			if (!this.enabled) return;
			var gameObject = collision.gameObject;
			if (gameObject == null) return;
			if (((int)((uint)collisionLayer.value >> gameObject.layer) & (1L << 0)) == 0) return;
			var relativeVelocity = collision.relativeVelocity;
			if (Mathf.Sqrt(relativeVelocity.z * relativeVelocity.z + (relativeVelocity.x * relativeVelocity.x + relativeVelocity.y * relativeVelocity.y)) < velocityThreshold) return;
			if (firePrefab != null) {
				var gameObject2 = PhotonNetwork.Instantiate("Weapons/" + firePrefab.name, this.transform.position, Quaternion.identity, (byte)0, null);
			}
			Destroy(this.gameObject);
		}
	}
}
