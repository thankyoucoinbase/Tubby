using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

namespace GrahamVR
{
	[RequireComponent(typeof(PhotonView))]
	public class GrahamVRGoreProp : MonoBehaviourPun, IPunObservable
	{
		public string prefabPath;

		public Color furColour;

		public int goreSeed;

		public float resetAfter;

		[Header("Antenna (optional)")]
		public Mesh antennaMesh;

		public Material antennaMaterial;

		public Vector3 antennaPosition;

		public Quaternion antennaRotation;

		public Vector3 antennaScale;

		private const int SplitBit = 32768;

		private GrahamVRGoreRagdoll rag;

		private Rigidbody[] bodies;

		private GrahamVRGoreRagdoll.Limb[] limbs;

		private Rigidbody halfL;

		private Rigidbody halfR;

		private int torn;

		private bool applying;

		private float firstTear;

		private float nextHandSearch;

		private readonly List<GrahamVRGrabPhysics> hands;

		private Vector3[] netPos;

		private Quaternion[] netRot;

		private bool haveNet;

		private bool Networked
		{
			get
			{
				// Rebuilt from native code (token 0x0600011B, RVA 0x30F3DB0)
				bool flag;
				if (PhotonNetwork.InRoom) {
					if (this.photonView != null) {
						flag = this.photonView.ViewID != 0;
						return flag;
					}
				}
				flag = false;
				return flag;
			}
		}

		private bool InControl
		{
			get
			{
				// Rebuilt from native code (token 0x0600011C, RVA 0x30F3E80)
				bool flag;
				if (!this.Networked) {
					flag = true;
				} else {
					flag = this.photonView.IsMine;
				}
				return flag;
			}
		}

		private int Tracked
		{
			get
			{
				// Rebuilt from native code (token 0x0600011D, RVA 0x30F3EC0)
				return bodies.Length + 2;
			}
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x0600011E, RVA 0x30F3EDC)
			Spawn();
		}

		private void Spawn()
		{
			// Rebuilt from native code (token 0x0600011F, RVA 0x30F3EE0)
			var gameObject = UnityEngine.Resources.Load<GameObject>(prefabPath);
			if (gameObject != null) {
				var spawned = Instantiate(gameObject, this.transform.position, this.transform.rotation);
				spawned.name = this.name + " Body";
				rag = spawned.GetComponent<GrahamVRGoreRagdoll>();
				if (rag != null) {
					rag.randomColour = false;
					rag.goreSeed = goreSeed;
					rag.Paint(furColour);
					AddAntenna(spawned.transform);
					Physics.SyncTransforms();
					bodies = spawned.GetComponentsInChildren<Rigidbody>(true);
					limbs = rag.AllLimbs;
					halfR = null;
					halfL = null;
					torn = 0;
					firstTear = -1f;
					haveNet = false;
					netPos = new Vector3[bodies.Length + 2];
					netRot = new Quaternion[bodies.Length + 2];
					rag.Severed += OnSevered;
					var grahamVRGoreRagdoll2 = rag;
					var action2 = new System.Action(OnSplit);
					grahamVRGoreRagdoll2.TorsoSplitOpen += action2;
					return;
				}
				Object.Destroy(spawned);
				this.enabled = false;
				return;
			}
			Debug.LogWarning(this.name + ": no Resources/" + prefabPath + " - no body here.", this);
			this.enabled = false;
		}

		private void AddAntenna(Transform body)
		{
			// Rebuilt from native code (token 0x06000120, RVA 0x30F43A8)
			if (antennaMesh == null) return;
			var componentsInChildren = body.GetComponentsInChildren<Transform>(true);
			Transform transform;
			if (componentsInChildren.Length < 1) {
				transform = null;
			} else {
				var local = 0;
				while (true) {
					var transform2 = componentsInChildren[local];
					if (transform2.name == "Bone.005") {
						transform = transform2;
						break;
					}
					if (local + 1 < componentsInChildren.Length) {
						local++;
						continue;
					}
					transform = null;
					break;
				}
			}
			if (transform != null) {
				var gameObject = new GameObject("Antenna");
				gameObject.transform.SetParent(transform, false);
				gameObject.transform.localPosition = antennaPosition;
				gameObject.transform.localRotation = antennaRotation;
				gameObject.transform.localScale = antennaScale;
				gameObject.AddComponent<MeshFilter>().sharedMesh = antennaMesh;
				var meshRenderer = gameObject.AddComponent<MeshRenderer>();
				meshRenderer.sharedMaterial = antennaMaterial;
			}
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000121, RVA 0x30F461C)
			if (rag == null) return;
			Destroy(rag.gameObject);
		}

		private Rigidbody Part(int i)
		{
			// Rebuilt from native code (token 0x06000122, RVA 0x30F46C4)
			if (i < bodies.Length) {
				return bodies[i];
			}
			return i == bodies.Length ? halfL : halfR;
		}

		private void FindHands()
		{
			// Rebuilt from native code (token 0x06000123, RVA 0x30F470C)
			if (Time.unscaledTime < nextHandSearch) return;
			nextHandSearch = Time.unscaledTime + 1f;
			var count = hands.Count;
			hands.Clear();
			if (!(count < 1)) {
			}
			var objectsByType = Object.FindObjectsByType<GrahamVRGrabPhysics>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			for (int local = 0; local < objectsByType.Length; local++) {
				var grahamVRGrabPhysics = objectsByType[(int)local];
				if (grahamVRGrabPhysics.GetComponentInParent<GrahamVR.Networking.GrahamVRNetworkPlayer>() == null) {
					hands.Add(grahamVRGrabPhysics);
				}
			}
		}

		private bool Holding(GrahamVRGrabPhysics h)
		{
			// Rebuilt from native code (token 0x06000124, RVA 0x30F4900)
			bool num;
			if (!(h == null || !h.isGrabbing)) {
				if (!(h.fixedJoint == null)) {
					var connectedBody = h.fixedJoint.connectedBody;
					if (connectedBody != null) {
						var local = 0;
						while (true) {
							var local2 = local < bodies.Length + 2;
							if (local >= bodies.Length + 2) {
								num = local2;
								break;
							}
							if (Part(local) == connectedBody) {
								num = local2;
								return num;
							}
							local++;
						}
						return num;
					}
				}
			}
			num = false;
			return num;
		}

		private bool AnyLocalHold()
		{
			// Rebuilt from native code (token 0x06000125, RVA 0x30F4A58)
			foreach (var h in hands) {
				if (Holding(h)) {
					return true;
				}
			}
			return false;
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x06000126, RVA 0x30F4B94)
			if (rag == null) return;
			if ((torn & SplitBit) != 0 && halfL == null && halfR == null) {
				FindHalves();
			}
			FindHands();
			var held = AnyLocalHold();
			if (held && Networked && !photonView.IsMine) {
				photonView.RequestOwnership();
			}
			var inControl = InControl;
			var simulate = held | inControl;
			for (int i = 0; i < Tracked; i++) {
				var rb = Part(i);
				if (rb != null && rb.isKinematic == simulate) {
					rb.isKinematic = !simulate;
				}
			}
			if (!simulate) {
				if (!haveNet) return;
				for (int i = 0; i < Tracked && i < netPos.Length; i++) {
					var rb = Part(i);
					if (rb == null) continue;
					rb.MovePosition(Vector3.Lerp(rb.position, netPos[i], 0.35f));
					rb.MoveRotation(Quaternion.Slerp(rb.rotation, netRot[i], 0.35f));
				}
				return;
			}
			if (!(resetAfter > 0f) || !(firstTear > 0f) || !(Time.time - firstTear > resetAfter)) return;
			if (Networked && !PhotonNetwork.IsMasterClient) return;
			if (held) return;
			if (!Networked) {
				ResetBody();
				return;
			}
			photonView.RPC("RPC_GoreReset", RpcTarget.All);
		}

		private void FindHalves()
		{
			// Rebuilt from native code (token 0x06000127, RVA 0x30F4FD4)
			var debris = rag.DebrisRoot;
			if (debris == null) return;
			foreach (var current in debris) {
				var transform = (Transform)current;
				if (transform.name != "Torso Left") {
					if (transform.name == "Torso Right") {
						halfR = transform.GetComponent<Rigidbody>();
					}
				} else {
					halfL = transform.GetComponent<Rigidbody>();
				}
			}
		}

		private void OnSevered(GrahamVRGoreRagdoll.Limb l)
		{
			// Rebuilt from native code (token 0x06000128, RVA 0x30F5624)
			var num = System.Array.IndexOf<GrahamVRGoreRagdoll.Limb>(limbs, l);
			if ((ulong)num > (ulong)(14)) return;
			torn = torn | (1 << num);
			if (!(!(firstTear < 0))) {
				firstTear = Time.time;
			}
			if (applying) return;
			if (!this.Networked) return;
			var photonView = this.photonView;
			var array = new object[] { (byte)num };
			photonView.RPC("RPC_GoreTear", RpcTarget.Others, array);
		}

		private void OnSplit()
		{
			// Rebuilt from native code (token 0x06000129, RVA 0x30F5798)
			torn = torn | 0x8000;
			if (!(!(firstTear < 0))) {
				firstTear = Time.time;
			}
			if (applying) return;
			if (!this.Networked) return;
			this.photonView.RPC("RPC_GoreSplit", RpcTarget.Others, System.Array.Empty<object>());
		}

		[PunRPC]
		private void RPC_GoreTear(byte index)
		{
			// Rebuilt from native code (token 0x0600012A, RVA 0x30F58B0)
			Apply(1 << index);
		}

		[PunRPC]
		private void RPC_GoreSplit()
		{
			// Rebuilt from native code (token 0x0600012B, RVA 0x30F5A14)
			Apply(0x8000);
		}

		private void Apply(int mask)
		{
			// Rebuilt from native code (token 0x0600012C, RVA 0x30F58BC)
			if (rag == null) return;
			applying = true;
			for (int i = 0; i < 15 && i < limbs.Length; i++) {
				if ((mask >> i & 1) != 0 && limbs[i] != null && !limbs[i].severed) {
					rag.ForceSever(limbs[i], false);
				}
			}
			if ((mask & SplitBit) != 0 && !rag.IsTorsoSplit) {
				rag.ForceSplitTorso();
			}
			applying = false;
		}

		[PunRPC]
		private void RPC_GoreReset()
		{
			// Rebuilt from native code (token 0x0600012D, RVA 0x30F5A1C)
			ResetBody();
		}

		private void ResetBody()
		{
			// Rebuilt from native code (token 0x0600012E, RVA 0x30F5380)
			foreach (var current in hands) {
				if (!Holding(current)) {
					continue;
				}
				current.ForceRelease();
			}
			if (rag != null) {
				rag.Severed -= OnSevered;
				rag.TorsoSplitOpen -= OnSplit;
				Object.Destroy(rag.gameObject);
				rag = null;
			}
			Spawn();
		}

		public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x0600012F, RVA 0x30F5A20)
			if (stream.IsWriting) {
				var count = rag == null ? 0 : Tracked;
				stream.SendNext((short)torn);
				stream.SendNext((byte)count);
				for (int i = 0; i < count; i++) {
					var rb = Part(i);
					stream.SendNext(rb != null ? rb.position : Vector3.zero);
					stream.SendNext(rb != null ? rb.rotation : Quaternion.identity);
				}
				return;
			}
			int mask = (short)stream.ReceiveNext();
			int n = (byte)stream.ReceiveNext();
			for (int i = 0; i < n; i++) {
				var p = (Vector3)stream.ReceiveNext();
				var r = stream.ReceiveNext();
				if (i < netPos.Length) {
					netPos[i] = p;
					netRot[i] = (Quaternion)r;
				}
			}
			if (rag == null || n == 0) return;
			if ((mask & ~torn) != 0) {
				Apply(mask);
			}
			var had = haveNet;
			haveNet = true;
			if (had || InControl) return;
			for (int i = 0; i < n && i < Tracked; i++) {
				var rb = Part(i);
				if (rb != null) {
					rb.position = netPos[i];
					rb.rotation = netRot[i];
				}
			}
		}

		public GrahamVRGoreProp()
		{
			// Rebuilt from native code (token 0x06000130, RVA 0x30F5F0C)
			prefabPath = "Gore/GoreTubby";
			goreSeed = 41; resetAfter = 120f;
			furColour = new Color(0.32f, 0.8f, 0.25f, 1f);
			antennaRotation = Quaternion.identity;
			antennaScale = Vector3.one;
			bodies = new Rigidbody[0];
			limbs = new GrahamVRGoreRagdoll.Limb[0];
			firstTear = -1f;
			hands = new List<GrahamVRGrabPhysics>();
			netPos = new Vector3[0];
			netRot = new Quaternion[0];
		}
	}
}
