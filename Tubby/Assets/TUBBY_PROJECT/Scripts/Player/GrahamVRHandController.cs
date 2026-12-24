using Photon.Pun;
using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRHandController : MonoBehaviourPun, IPunObservable
	{
		public bool leftController;

		public bool offlineMode;

		public PhotonView playerPhotonView;

		public Transform[] indexBones;

		public bool indexTriggerPressed;

		public float indexRotationAmount;

		public float indexLerpValue;

		public Transform[] gripBones;

		public bool gripPressed;

		public float gripRotationAmount;

		public float gripLerpValue;

		public Transform[] thumbBones;

		public bool thumbPressed;

		public float thumbRotationAmount;

		public float thumbLerpValue;

		public float lerpSpeed;

		public float triggerThreshold;

		public float gripThreshold;

		public Vector3 indexCurlAxis;

		public Vector3 gripCurlAxis;

		public Vector3 thumbCurlAxis;

		private Quaternion[] initialIndexRotations;

		private Quaternion[] initialGripRotations;

		private Quaternion[] initialThumbRotations;

		private bool isOwner;

		private bool sync_indexPressed;

		private bool sync_gripPressed;

		private bool sync_thumbPressed;

		private void Start()
		{
			// Rebuilt from native code (token 0x06000265, RVA 0x31141FC)
			if (playerPhotonView == null)
			{
				playerPhotonView = GetComponent<PhotonView>();
				if (playerPhotonView == null) playerPhotonView = transform.root.GetComponent<PhotonView>();
			}
			isOwner = offlineMode || (playerPhotonView != null && playerPhotonView.IsMine);
			initialIndexRotations = new Quaternion[indexBones.Length];
			for (var i = 0; i < indexBones.Length; i++)
			{
				if (indexBones[i] != null) initialIndexRotations[i] = indexBones[i].localRotation;
			}
			initialGripRotations = new Quaternion[gripBones.Length];
			for (var i = 0; i < gripBones.Length; i++)
			{
				if (gripBones[i] != null) initialGripRotations[i] = gripBones[i].localRotation;
			}
			initialThumbRotations = new Quaternion[thumbBones.Length];
			for (var i = 0; i < thumbBones.Length; i++)
			{
				if (thumbBones[i] != null) initialThumbRotations[i] = thumbBones[i].localRotation;
			}
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000266, RVA 0x31145E4)
			if (isOwner) PollInputDevice();
			var index = isOwner ? indexTriggerPressed : sync_indexPressed;
			var grip = isOwner ? gripPressed : sync_gripPressed;
			var thumb = isOwner ? thumbPressed : sync_thumbPressed;
			var step = Time.deltaTime * lerpSpeed;
			indexLerpValue = Mathf.MoveTowards(indexLerpValue, index ? 1f : 0f, step);
			gripLerpValue = Mathf.MoveTowards(gripLerpValue, grip ? 1f : 0f, step);
			thumbLerpValue = Mathf.MoveTowards(thumbLerpValue, thumb ? 1f : 0f, step);
			ApplyFingerRotations();
		}

		private void PollInputDevice()
		{
			// Rebuilt from native code (token 0x06000267, RVA 0x31146E4)
			var local = (!leftController ? 5 : 4);
			indexTriggerPressed = GrahamVRPCInput.Trigger((UnityEngine.XR.XRNode)local) >= System.Math.Max(triggerThreshold, 0.01f);
			gripPressed = GrahamVRPCInput.Grip((UnityEngine.XR.XRNode)local) >= System.Math.Max(gripThreshold, 0.01f);
			bool flag;
			if (!GrahamVRPCInput.Button((UnityEngine.XR.XRNode)local, UnityEngine.XR.CommonUsages.primaryButton)) {
				flag = GrahamVRPCInput.Button((UnityEngine.XR.XRNode)local, UnityEngine.XR.CommonUsages.secondaryButton);
			} else {
				flag = true;
			}
			thumbPressed = flag;
		}

		private void ApplyFingerRotations()
		{
			// Rebuilt from native code (token 0x06000268, RVA 0x311481C)
			for (var i = 0; i < indexBones.Length; i++)
			{
				if (indexBones[i] == null) continue;
				var curl = initialIndexRotations[i] * Quaternion.AngleAxis(indexRotationAmount * Mathf.Rad2Deg, indexCurlAxis);
				indexBones[i].localRotation = Quaternion.Lerp(initialIndexRotations[i], curl, indexLerpValue);
			}
			for (var i = 0; i < gripBones.Length; i++)
			{
				if (gripBones[i] == null) continue;
				var curl = initialGripRotations[i] * Quaternion.AngleAxis(gripRotationAmount * Mathf.Rad2Deg, gripCurlAxis);
				gripBones[i].localRotation = Quaternion.Lerp(initialGripRotations[i], curl, gripLerpValue);
			}
			for (var i = 0; i < thumbBones.Length; i++)
			{
				if (thumbBones[i] == null) continue;
				var curl = initialThumbRotations[i] * Quaternion.AngleAxis(thumbRotationAmount * Mathf.Rad2Deg, thumbCurlAxis);
				thumbBones[i].localRotation = Quaternion.Lerp(initialThumbRotations[i], curl, thumbLerpValue);
			}
		}

		public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x06000269, RVA 0x3114CC4)
			if (!stream.IsWriting) {
				if (((bool)stream.ReceiveNext()) != leftController) return;
				sync_indexPressed = (bool)stream.ReceiveNext();
				sync_gripPressed = (bool)stream.ReceiveNext();
				sync_thumbPressed = (bool)stream.ReceiveNext();
				return;
			}
			stream.SendNext((object)leftController);
			stream.SendNext((object)indexTriggerPressed);
			stream.SendNext((object)gripPressed);
			stream.SendNext((object)thumbPressed);
		}

		public GrahamVRHandController()
		{
			// Rebuilt from native code (token 0x0600026A, RVA 0x3114E80)
			lerpSpeed = 5f;
			indexCurlAxis = new Vector3(0f, 0f, 1f); gripCurlAxis = new Vector3(0f, 0f, 1f);
			thumbCurlAxis = new Vector3(1f, 0f, 0f);
		}
	}
}
