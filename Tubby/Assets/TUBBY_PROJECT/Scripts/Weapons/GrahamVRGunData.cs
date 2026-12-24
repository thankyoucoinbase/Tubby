using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR
{
	public class GrahamVRGunData : GrahamVRGrabData, IPunOwnershipCallbacks
	{
		public Transform shootPoint;

		public string projectilePrefabPath;

		public bool isAutomatic;

		public float fireRate;

		public float recoilForce;

		public float triggerThreshold;

		public float hapticAmplitude;

		public float hapticDuration;

		private float dwo;

		private Rigidbody dwp;

		private PhotonView dwq;

		private bool dwr;

		private float dws;

		private InputDevice dwt;

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000673, RVA 0x3195378)
			dwp = GetComponent<Rigidbody>();
			dwq = GetComponent<PhotonView>();
			dws = 1f / fireRate;
			se();
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000674, RVA 0x31954E8)
			PhotonNetwork.AddCallbackTarget(this);
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000675, RVA 0x3195540)
			PhotonNetwork.RemoveCallbackTarget(this);
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000676, RVA 0x3195598)
			var num = 0f;
			if (!(bool)dwq) return;
			if (!dwq.IsMine) {
				se(); return;
			}
			if (!IsHeld) return;
			if (!dwt.isValid) {
				se(); return;
			}
			num = 0f;
			if (!dwt.TryGetFeatureValue(UnityEngine.XR.CommonUsages.trigger, out num) || !(num >= triggerThreshold)) {
				if (isAutomatic) return;
				if (!(num < triggerThreshold)) return;
				dwr = true;
				return;
			}
			if (!isAutomatic) {
				if (!dwr) return;
				sf();
				dwr = false;
				return;
			}
			sf();
		}

		private void se()
		{
			// Rebuilt from native code (token 0x06000677, RVA 0x3195420)
			var list = new System.Collections.Generic.List<UnityEngine.XR.InputDevice>();
			InputDevices.GetDevicesWithCharacteristics((InputDeviceCharacteristics)0x240, list);
			if (list.Count < 1) return;
			dwt = list[0];
		}

		private void sf()
		{
			// Rebuilt from native code (token 0x06000678, RVA 0x31956EC)
			if (!(Time.time >= dwo)) return;
			sh();
			sg();
			dwo = Time.time + dws;
		}

		private void sh()
		{
			// Rebuilt from native code (token 0x06000679, RVA 0x3195734)
			if (!(bool)shootPoint) return;
			PhotonNetwork.Instantiate(projectilePrefabPath, shootPoint.position, shootPoint.rotation, (byte)0, null);
			if (dwp == null) return;
			if (shootPoint == null) return;
			var forward = shootPoint.forward;
			dwp.AddForce(new Vector3(-(forward.x * recoilForce), -(forward.y * recoilForce), -(forward.z * recoilForce)), ForceMode.Impulse);
		}

		private void sg()
		{
			// Rebuilt from native code (token 0x0600067A, RVA 0x31958EC)
			if (!dwt.isValid) return;
			dwt.SendHapticImpulse(0, hapticAmplitude, hapticDuration);
		}

		public void OnOwnershipRequest(PhotonView targetView, Player requestingPlayer)
		{
			// Rebuilt from native code (token 0x0600067B, RVA 0x3195924)

		}

		public void OnOwnershipTransfered(PhotonView targetView, Player previousOwner)
		{
			// Rebuilt from native code (token 0x0600067C, RVA 0x3195928)

		}

		public void OnOwnershipTransferFailed(PhotonView targetView, Player senderOfFailedRequest)
		{
			// Rebuilt from native code (token 0x0600067D, RVA 0x319592C)

		}
	}
}
