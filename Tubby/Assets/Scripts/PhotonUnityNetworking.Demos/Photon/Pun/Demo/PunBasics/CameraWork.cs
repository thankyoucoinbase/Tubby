using UnityEngine;

namespace Photon.Pun.Demo.PunBasics
{
	public class CameraWork : MonoBehaviour
	{
		[Tooltip("The distance in the local x-z plane to the target")]
		[SerializeField]
		private float distance;

		[Tooltip("The height we want the camera to be above the target")]
		[SerializeField]
		private float height;

		[Tooltip("Allow the camera to be offseted vertically from the target, for example giving more view of the sceneray and less ground.")]
		[SerializeField]
		private Vector3 centerOffset;

		[Tooltip("Set this as false if a component of a prefab being instanciated by Photon Network, and manually call OnStartFollowing() when and if needed.")]
		[SerializeField]
		private bool followOnStart;

		[Tooltip("The Smoothing for the camera to follow the target")]
		[SerializeField]
		private float smoothSpeed;

		private Transform cameraTransform;

		private bool isFollowing;

		private Vector3 cameraOffset;

		private void Start()
		{
			// Rebuilt from native code (token 0x060001D8, RVA 0x5776684)
			if (!followOnStart) return;
			OnStartFollowing();
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x060001D9, RVA 0x57766D8)
			if (!(cameraTransform != null || !isFollowing)) {
				OnStartFollowing();
			}
			if (!isFollowing) return;
			Follow();
		}

		public void OnStartFollowing()
		{
			// Rebuilt from native code (token 0x060001DA, RVA 0x5776694)
			cameraTransform = Camera.main.transform;
			isFollowing = true;
			Cut();
		}

		private void Follow()
		{
			// Rebuilt from native code (token 0x060001DB, RVA 0x5776768)
			var transform = cameraTransform;
			cameraOffset.y = height; cameraOffset.z = -distance;
			var position = transform.position;
			var position2 = this.transform.position;
			var vector3 = this.transform.TransformVector(cameraOffset);
			var deltaTime = Time.deltaTime;
			transform.position = new Vector3(position.x + (position2.x + vector3.x - position.x) * ((smoothSpeed * deltaTime) < 0 ? 0 : (smoothSpeed * deltaTime > 1f ? 1f : smoothSpeed * deltaTime)), position.y + (position2.y + vector3.y - position.y) * ((smoothSpeed * deltaTime) < 0 ? 0 : (smoothSpeed * deltaTime > 1f ? 1f : smoothSpeed * deltaTime)), position.z + (position2.z + vector3.z - position.z) * ((smoothSpeed * deltaTime) < 0 ? 0 : (smoothSpeed * deltaTime > 1f ? 1f : smoothSpeed * deltaTime)));
			var position3 = this.transform.position;
			cameraTransform.LookAt(new Vector3(position3.x + centerOffset.x, position3.y + centerOffset.y, position3.z + centerOffset.z));
		}

		private void Cut()
		{
			// Rebuilt from native code (token 0x060001DC, RVA 0x57768B4)
			var transform = cameraTransform;
			cameraOffset.y = height; cameraOffset.z = -distance;
			var position = this.transform.position;
			var vector3 = this.transform.TransformVector(cameraOffset);
			transform.position = new Vector3(position.x + vector3.x, position.y + vector3.y, position.z + vector3.z);
			var position2 = this.transform.position;
			cameraTransform.LookAt(new Vector3(position2.x + centerOffset.x, position2.y + centerOffset.y, position2.z + centerOffset.z));
		}

		public CameraWork()
		{
			// Rebuilt from native code (token 0x060001DD, RVA 0x5776988)
			distance = 7f; height = 3f;
			smoothSpeed = 0.125f;
			centerOffset = Vector3.zero;
			cameraOffset = Vector3.zero;
		}
	}
}
