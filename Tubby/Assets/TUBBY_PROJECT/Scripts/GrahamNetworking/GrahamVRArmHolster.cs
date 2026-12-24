using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR.Networking
{
	[DefaultExecutionOrder(10150)]
	public class GrahamVRArmHolster : MonoBehaviourPunCallbacks
	{
		public XRNode Hand;

		public byte Channel;

		public Transform HolsterAnchor;

		public Transform HandSlot;

		public Transform GrabPoint;

		public float GrabRadius;

		[Range(0.1f, 1f)]
		public float GripPress;

		[Range(0f, 0.9f)]
		public float GripRelease;

		[Header("Item pose on the arm (relative to HolsterAnchor, scale kept)")]
		public Vector3 ArmPosition;

		public Vector3 ArmEuler;

		public Vector3 GrabCenter;

		[Header("Feedback")]
		public AudioClip[] GrabSounds;

		public AudioClip[] StowSounds;

		[Range(0f, 1f)]
		public float Volume;

		[Range(0f, 1f)]
		public float Haptic;

		private Pose[] heldPose;

		private AudioSource audioSource;

		private bool gripWasDown;

		public bool Held { get; private set; }

		private bool IsOwner
		{
			get
			{
				// Rebuilt from native code (token 0x0600088E, RVA 0x2F9B08C)
				bool flag;
				if (!PhotonNetwork.InRoom) {
					flag = true;
				} else {
					flag = this.photonView.IsMine;
				}
				return flag;
			}
		}

		private Transform ActiveItem
		{
			get
			{
				// Rebuilt from native code (token 0x0600088F, RVA 0x2F9B110)
				Transform transform;
				Transform transform2;
				if (HandSlot == null) {
					transform2 = null;
				} else {
					var enumerator2 = HandSlot.GetEnumerator();
					try {
						while (true) {
							if (!enumerator2.MoveNext()) {
								transform = null;
								break;
							}
							var transform3 = (Transform)enumerator2.Current;
							if (!transform3.gameObject.activeSelf) {
								continue;
							}
							transform = transform3;
							break;
						}
					} finally {
						var disposable = enumerator2 as System.IDisposable;
						if (disposable != null) {
							disposable.Dispose();
						}
					}
					transform2 = transform;
				}
				return transform2;
			}
		}

		private Vector3 ArmWorldPoint
		{
			get
			{
				// Rebuilt from native code (token 0x06000890, RVA 0x2F9B420)
				return HolsterAnchor.TransformPoint(ArmPosition);
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600088C, RVA 0x2F9AD78)
			if (HandSlot != null) {
				heldPose = new Pose[HandSlot.childCount];
				for (int i = 0; i < HandSlot.childCount; i++) {
					Transform child = HandSlot.GetChild(i);
					heldPose[i] = new Pose(child.localPosition, child.localRotation);
				}
			}
			GameObject host = (HolsterAnchor != null ? (Component)HolsterAnchor : this).gameObject;
			audioSource = host.GetComponent<AudioSource>();
			if (audioSource == null) {
				audioSource = host.AddComponent<AudioSource>();
			}
			audioSource.playOnAwake = false;
			audioSource.spatialBlend = 1f;
			audioSource.minDistance = 0.5f;
			audioSource.maxDistance = 12f;
			audioSource.rolloffMode = AudioRolloffMode.Linear;
		}

		public override void OnEnable()
		{
			// Rebuilt from native code (token 0x0600088D, RVA 0x2F9B068)
			base.OnEnable();
			Held = false;
			gripWasDown = true;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000891, RVA 0x2F9B444)
			if (!IsOwner || HolsterAnchor == null || GrabPoint == null) return;
			Transform item = ActiveItem;
			bool down = ReadGrip() > (gripWasDown ? GripRelease : GripPress);
			if (item == null) {
				if (Held) {
					SetHeld(false, true);
				}
			} else if (down && !Held && !gripWasDown) {
				if (Vector3.Distance(GrabPoint.position, HolsterAnchor.TransformPoint(GrabCenter)) <= GrabRadius) {
					SetHeld(true, true);
				}
			} else if (Held && !down) {
				SetHeld(false, true);
			}
			gripWasDown = down;
		}

		private float ReadGrip()
		{
			// Rebuilt from native code (token 0x06000892, RVA 0x2F9B604)
			float num;
			bool flag = false;
			var num2 = 0f;
			var deviceAtXRNode = InputDevices.GetDeviceAtXRNode(Hand);
			if (!deviceAtXRNode.isValid) {
				num = 0;
			} else if (!deviceAtXRNode.TryGetFeatureValue(UnityEngine.XR.CommonUsages.grip, out num2)) {
				if (!deviceAtXRNode.TryGetFeatureValue(UnityEngine.XR.CommonUsages.gripButton, out flag)) {
					num = 0;
				} else {
					num = (!flag ? 0 : 1f);
				}
			} else {
				num = num2;
			}
			return num;
		}

		private void SetHeld(bool held, bool tellOthers)
		{
			// Rebuilt from native code (token 0x06000893, RVA 0x2F9B704)
			if (Held == held) return;
			Held = held;
			PlayFeedback(held);
			if (!tellOthers) return;
			if (!PhotonNetwork.InRoom) return;
			if (!this.photonView.IsMine) return;
			var photonView = this.photonView;
			var array = new object[] { held, Channel };
			photonView.RPC("RPC_ArmHolster", RpcTarget.Others, array);
		}

		[PunRPC]
		private void RPC_ArmHolster(bool held, byte channel, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x06000894, RVA 0x2F9BA60)
			if (Channel != (byte)channel) return;
			if (info.Sender == null || info.Sender == this.photonView.Owner) {
				SetHeld(held, false);
			}
		}

		public override void OnPlayerEnteredRoom(Player newPlayer)
		{
			// Rebuilt from native code (token 0x06000895, RVA 0x2F9BAC8)
			if (!Held) return;
			if (!this.photonView.IsMine) return;
			var photonView = this.photonView;
			var array = new object[] { true, Channel };
			photonView.RPC("RPC_ArmHolster", newPlayer, array);
		}

		private void PlayFeedback(bool grabbed)
		{
			// Rebuilt from native code (token 0x06000896, RVA 0x2F9B8D4)
			AudioClip[] clips = grabbed ? GrabSounds : StowSounds;
			if (clips != null && clips.Length != 0 && audioSource != null) {
				AudioClip clip = clips[Random.Range(0, clips.Length)];
				if (clip != null) {
					audioSource.pitch = Random.Range(0.93f, 1.07f);
					audioSource.PlayOneShot(clip, Volume);
				}
			}
			if (!IsOwner || !(Haptic > 0f)) return;
			InputDevice device = InputDevices.GetDeviceAtXRNode(Hand);
			if (device.isValid) {
				device.SendHapticImpulse(0u, Haptic, 0.08f);
			}
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000897, RVA 0x2F9BC44)
			if (HandSlot == null || heldPose == null) return;
			int count = Mathf.Min(HandSlot.childCount, heldPose.Length);
			for (int i = 0; i < count; i++) {
				Transform child = HandSlot.GetChild(i);
				if (!child.gameObject.activeSelf) continue;
				if (Held || HolsterAnchor == null) {
					child.SetLocalPositionAndRotation(heldPose[i].position, heldPose[i].rotation);
				} else {
					child.SetPositionAndRotation(ArmWorldPoint, HolsterAnchor.rotation * Quaternion.Euler(ArmEuler));
				}
			}
		}

		private void OnDrawGizmosSelected()
		{
			// Rebuilt from native code (token 0x06000898, RVA 0x2F9BECC)
			if (HolsterAnchor != null) {
				Gizmos.color = new Color(0.2f, 1f, 0.8f, 0.6f);
				Gizmos.DrawWireSphere(HolsterAnchor.TransformPoint(GrabCenter), GrabRadius);
			}
		}

		public GrahamVRArmHolster()
		{
			// Rebuilt from native code (token 0x06000899, RVA 0x2F9BF88)
			Hand = XRNode.RightHand;
			GrabRadius = 0.16f; GripPress = 0.6f;
			GripRelease = 0.35f;
			ArmPosition = Vector3.zero;
			var x = Vector3.zero.x;
			var y = Vector3.zero.y;
			var z_2 = Vector3.zero.z;
			GrabCenter = new Vector3(0.09f, 0.17f, 0f);
			ArmEuler = new Vector3(x, y, z_2);
			GrabSounds = new UnityEngine.AudioClip[0];
			StowSounds = new UnityEngine.AudioClip[0];
			Volume = 0.8f; Haptic = 0.35f;
		}
	}
}
