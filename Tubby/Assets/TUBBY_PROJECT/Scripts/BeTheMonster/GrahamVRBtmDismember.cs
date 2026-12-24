using System;
using System.Collections;
using System.Collections.Generic;
using GrahamVR.Company;
using GrahamVR.Networking;
using Photon.Pun;
using RootMotion.FinalIK;
using UnityEngine;
using UnityEngine.Rendering;

namespace GrahamVR.BTM
{
	[DefaultExecutionOrder(32000)]
	[RequireComponent(typeof(PhotonView))]
	public class GrahamVRBtmDismember : MonoBehaviourPun
	{
		private class Piece
		{
			public GameObject owner;

			public Rigidbody limb;

			public int victim;

			public int part;

			public int killer;

			public bool left;

			public bool held;

			public float until;

			public Quaternion rotInHand;

			public Vector3 posInHand;

			public bool rotSet;

			public bool authority;

			public bool following;

			public Vector3 netPos;

			public Quaternion netRot;

			public float sendUntil;

			public float nextSend;

			public GrahamVRBtmGoreBody body;

			public bool fist;
		}

		private class Regrow
		{
			public int actor;

			public int part;

			public float start;

			public float seconds;

			public float nextDrip;

			public bool fleshSound;

			public readonly List<(Transform t, Vector3 scale)> wounds;

			public readonly List<Transform> segs;

			public Vector3 tip;

			public float socket;

			public readonly List<KeyValuePair<Renderer, Renderer>> skins;

			public float nextCover;

			public Regrow()
			{
				// Rebuilt from native code (token 0x06000D05, RVA 0x2FF9468)
				wounds = new List<System.ValueTuple<Transform, Vector3>>();
				segs = new List<Transform>();
				socket = -1f;
				skins = new List<KeyValuePair<Renderer, Renderer>>();
			}
		}

		public const int ArmL = 0;

		public const int ArmR = 1;

		public const int LegL = 2;

		public const int LegR = 3;

		public const int Head = 4;

		public const int Split = 5;

		public static readonly string[] PartNames;

		public int lethalDamage;

		private readonly Dictionary<int, int> torn;

		private GrahamVRBtmRoundManager gm;

		private static readonly string[][] BoneNames;

		private readonly HashSet<(int, int)> stumped;

		private readonly HashSet<int> doomed;

		private readonly Dictionary<int, int> confirmed;

		private static readonly Dictionary<Transform, Vector3> realScale;

		public int maxPieces;

		public float pieceLifetime;

		private const int MaxPieces = 12;

		private readonly List<Piece> pieces;

		private readonly List<(int actor, int part, GameObject go)> stumps;

		private GameObject gorePrefab;

		private float nextWear;

		private static readonly Dictionary<Transform, List<Transform>[]> boneCache;

		private bool noSplash;

		private const float KeepGoreBody = 30f;

		private readonly Dictionary<int, int> selfTouch;

		private readonly List<Regrow> regrows;

		private const float BoneShare = 0.38f;

		private const float GrowEnd = 0.7f;

		private const float HealStart = 0.72f;

		private static Material healMat;

		private static Material healBoneMat;

		private MaterialPropertyBlock healBlock;

		private static readonly int RegrowA;

		private static readonly int RegrowM;

		private static readonly int RegrowB;

		private static readonly int RegrowHeal;

		private static readonly int RegrowDense;

		private static readonly int BoneGrown;

		private static Mesh boneMesh;

		private MaterialPropertyBlock boneBlock;

		private Regrow poseG;

		private int poseN;

		private float poseGrown;

		private static readonly float[] FingerAcross;

		private static readonly float[] FingerFan;

		private static readonly float[][] FingerBones;

		private static readonly float[] ToeAcross;

		private static readonly float[] ToeFan;

		private static readonly float[][] ToeBones;

		public static GrahamVRBtmDismember Instance { get; private set; }

		private float PieceLife
		{
			get
			{
				// Rebuilt from native code (token 0x06000CC5, RVA 0x2FEAB18)
				return System.Math.Min(pieceLifetime, 15f);
			}
		}

		public static event Action<int, int, bool, int, int> Ripped;

		public static event Action<int, int> Regrown;

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000CB2, RVA 0x2FE86D4)
			GrahamVRBtmDismember.Instance = this;
			gm = GetComponent<GrahamVRBtmRoundManager>();
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000CB3, RVA 0x2FE8794)
			if (!((bool)gm)) {
				gm = GetComponent<GrahamVRBtmRoundManager>();
			}
			if (!(bool)gm) return;
			gm.PlayerKilled += OnKilled;
			gm.RoundEnded += OnRoundEnded;
			var grahamVRBtmRoundManager3 = gm;
			var action3 = new Action<int[], int[], string>(OnRoundStarted);
			grahamVRBtmRoundManager3.RoundStarted += action3;
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000CB4, RVA 0x2FE897C)
			if (!(bool)gm) return;
			gm.PlayerKilled -= OnKilled;
			gm.RoundEnded -= OnRoundEnded;
			var grahamVRBtmRoundManager3 = gm;
			var action3 = new Action<int[], int[], string>(OnRoundStarted);
			grahamVRBtmRoundManager3.RoundStarted -= action3;
		}

		public int MaskOf(int actor)
		{
			// Rebuilt from native code (token 0x06000CB5, RVA 0x2FE8B00)
			int num = 0;
			return (torn.TryGetValue(actor, out num) ? num : 0);
		}

		public bool Has(int actor, int part)
		{
			// Rebuilt from native code (token 0x06000CB6, RVA 0x2FE8B78)
			return ((int)((uint)MaskOf(actor) >> part) & 1) != 0;
		}

		public static bool IsLethal(int part)
		{
			// Rebuilt from native code (token 0x06000CB7, RVA 0x2FE8B94)
			return (part & 0xFFFFFFFE) == 4;
		}

		public int DamageOf(int actor)
		{
			// Rebuilt from native code (token 0x06000CB8, RVA 0x2FE8BA4)
			var num = MaskOf(actor);
			return (num & 1) + ((int)((uint)num >> 1) & 1) + ((int)((uint)num >> 2) & 1) + ((int)((uint)num >> 3) & 1);
		}

		public void RequestRip(int victim, int part, int hand = -1)
		{
			// Rebuilt from native code (token 0x06000CB9, RVA 0x2FE8BD4)
			if (!(bool)gm) return;
			if (!gm.round.active) return;
			if (!gm.LocalIsMonster) return;
			if (((int)((uint)MaskOf(victim) >> part) & (1L << 0)) != 0) return;
			var photonView = this.photonView;
			var array = new object[] { victim, part, hand };
			photonView.RPC("RPC_RequestRip", RpcTarget.MasterClient, array);
		}

		[PunRPC]
		private void RPC_RequestRip(int victim, int part, int hand, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x06000CBA, RVA 0x2FE8DE8)
			if (!PhotonNetwork.IsMasterClient) return;
			if (part < ArmL || part > Split) return;
			if (info.Sender == null) return;
			if (!gm.round.active) return;
			int killer = info.Sender.ActorNumber;
			if (Array.IndexOf(gm.round.monsters, killer) < 0) return;
			if (Array.IndexOf(gm.round.survivors, victim) < 0) return;
			if ((ConfirmedMask(victim) & (1 << part)) != 0) return;
			int mask = ConfirmedMask(victim) | (1 << part);
			bool dead = IsLethal(part) || (mask & 1) + ((mask >> 1) & 1) + ((mask >> 2) & 1) + ((mask >> 3) & 1) >= lethalDamage;
			photonView.RPC("RPC_Ripped", RpcTarget.All, victim, part, killer, dead, hand);
			if (dead)
			{
				gm.MasterKill(victim, killer);
			}
		}

		public void RequestBlastWound(int part)
		{
			// Rebuilt from native code (token 0x06000CBB, RVA 0x2FE9170)
			var localActor = GrahamVRBtmRoundManager.LocalActor;
			if (!(bool)gm) return;
			if (!gm.round.active) return;
			if (!gm.LocalIsSurvivor) return;
			if (((int)((uint)MaskOf(localActor) >> part) & (1L << 0)) != 0) return;
			var photonView = this.photonView;
			var array = new object[] { part };
			photonView.RPC("RPC_RequestBlast", RpcTarget.MasterClient, array);
		}

		[PunRPC]
		private void RPC_RequestBlast(int part, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x06000CBC, RVA 0x2FE92EC)
			if (!PhotonNetwork.IsMasterClient) return;
			if (part < ArmL || part > Split) return;
			if (info.Sender == null) return;
			if (!gm.round.active) return;
			int victim = info.Sender.ActorNumber;
			if (Array.IndexOf(gm.round.survivors, victim) < 0) return;
			if ((ConfirmedMask(victim) & (1 << part)) != 0) return;
			int mask = ConfirmedMask(victim) | (1 << part);
			bool dead = IsLethal(part) || (mask & 1) + ((mask >> 1) & 1) + ((mask >> 2) & 1) + ((mask >> 3) & 1) >= lethalDamage;
			photonView.RPC("RPC_Ripped", RpcTarget.All, victim, part, -1, dead, -1);
			if (dead)
			{
				gm.MasterKill(victim, -1);
			}
		}

		[PunRPC]
		private void RPC_Ripped(int victim, int part, int killer, bool dead, int hand, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x06000CBD, RVA 0x2FE95DC)
			if (info.Sender != null) {
				if (!info.Sender.IsMasterClient) return;
			}
			if (dead) {
				doomed.Add(victim);
			}
			Effects(victim, part, killer, hand, dead);
			torn[victim] = MaskOf(victim) | (1 << part);
			confirmed[victim] = ConfirmedMask(victim) | (1 << part);
			try {
				GrahamVRBtmDismember.Ripped?.Invoke(victim, part, dead, hand, killer);
			} catch (Exception exception) {
				UnityEngine.Debug.LogException(exception);
			}
			if (GrahamVRBtmRoundManager.LocalActor != victim) return;
			OnLocalLimbLost(part);
		}

		private void Effects(int victim, int part, int killer, int hand, bool dead)
		{
			// Rebuilt from native code (token 0x06000CC0, RVA 0x2FE9824)
			GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
			GrahamVRNetworkPlayer p = manager == null ? null : manager.GetPlayerByActorId(victim);
			if (!(bool)p) return;
			VRIK ik = GrahamVRBtmMonsterAvatars.FindActiveIk(p.transform);
			Transform pelvis = (bool)ik && (bool)ik.references.pelvis ? ik.references.pelvis : (bool)p.Body ? p.Body : p.transform;
			Transform bone = part == Split ? pelvis : VisibleBone(p.transform, ik, part);
			Transform at = (bool)bone ? bone : pelvis;
			Vector3 offset = at.position - pelvis.position;
			Vector3 dir = offset;
			if (part == Head || offset.sqrMagnitude < 1e-4f)
			{
				dir = Vector3.up + (offset.sqrMagnitude > 1e-4f ? offset.normalized * 0.3f : Vector3.zero);
			}
			dir = dir.normalized;
			GrahamVRBtmGoreBody body = GrahamVRBtmGoreBody.Get(victim);
			if (!(bool)body && !noSplash)
			{
				GrahamVRBtmBloodSplash.Splash(at.position, killer, victim, dead, hand == 0 || part == Split, hand == 1 || part == Split);
			}
			if (!(bool)body)
			{
				if (part != Split)
				{
					if (SpawnPiece(p, ik, part, at, dir, killer, hand)) return;
					GrahamVRGoreFX.Burst(at.position, dir, 110, 1.4f);
					Transform stump = new GameObject("BTM Stump").transform;
					stump.SetParent((bool)at.parent ? at.parent : pelvis, false);
					stump.SetPositionAndRotation(at.position, Quaternion.LookRotation(dir));
					stumps.Add((victim, part, stump.gameObject));
					GrahamVRGoreFX.Spurt(stump, 18f, 1.5f);
					GrahamVRGoreFX.Wound3D(stump, p.transform.lossyScale.y * 0.07f, part != Head);
					return;
				}
				GrahamVRGoreAssets assets = GrahamVRGoreFX.A;
				if (assets != null)
				{
					GrahamVRGoreFX.Sound(assets.tear, at.position, 1f);
					GrahamVRGoreFX.Sound(assets.squelch, at.position, 1f);
				}
				GrahamVRGoreFX.Burst(at.position, dir, 140, 1.4f);
				GrahamVRGoreFX.Meat(at.position, dir, 4, null);
				return;
			}
			if (part != Split)
			{
				Rigidbody limb = body.Rip(part);
				if (!(bool)limb) return;
				bool fist = hand >= 0 && killer >= 0 && body.HasFist(killer, hand == 0);
				Piece piece = new Piece
				{
					owner = limb.gameObject,
					limb = limb,
					killer = killer,
					victim = victim,
					part = part,
					left = hand == 0,
					until = Time.time + PieceLife,
					body = body,
					authority = killer >= 0 && GrahamVRBtmRoundManager.LocalActor == killer,
					fist = fist
				};
				if (!fist)
				{
					piece.sendUntil = Time.time + 6f;
				}
				pieces.Add(piece);
				while (pieces.Count > maxPieces)
				{
					SinkPiece(0);
				}
				return;
			}
			body.Split(killer, GrahamVRBtmMonsterGrab.HandOf(killer, true), GrahamVRBtmMonsterGrab.HandOf(killer, false));
		}

		private static Transform VisibleBone(Transform root, VRIK ik, int part)
		{
			// Rebuilt from native code (token 0x06000CC1, RVA 0x2FEA8D0)
			if (!(bool)ik) return Bone(root, part);
			foreach (Transform t in Bones(root, part))
			{
				if ((bool)t && t.IsChildOf(ik.transform))
				{
					return t;
				}
			}
			return Bone(root, part);
		}

		public bool Doomed(int actor)
		{
			// Rebuilt from native code (token 0x06000CC2, RVA 0x2FEC9E8)
			return doomed.Contains(actor);
		}

		private int ConfirmedMask(int actor)
		{
			// Rebuilt from native code (token 0x06000CC3, RVA 0x2FE90F8)
			int num = 0;
			return (confirmed.TryGetValue(actor, out num) ? num : 0);
		}

		public void AddStumps(int victim)
		{
			// Rebuilt from native code (token 0x06000CC4, RVA 0x2FECA40)
			GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
			GrahamVRNetworkPlayer p = manager == null ? null : manager.GetPlayerByActorId(victim);
			if (!(bool)p) return;
			VRIK ik = GrahamVRBtmMonsterAvatars.FindActiveIk(p.transform);
			Transform pelvis = (bool)ik && (bool)ik.references.pelvis ? ik.references.pelvis : p.transform;
			for (int part = 0; part < 4; part++)
			{
				if (!Has(victim, part) || stumped.Contains((victim, part))) continue;
				Transform bone = VisibleBone(p.transform, ik, part);
				if (!(bool)bone) continue;
				stumped.Add((victim, part));
				Transform parent = (bool)bone.parent ? bone.parent : pelvis;
				Vector3 offset = bone.position - pelvis.position;
				Vector3 dir = (offset.sqrMagnitude < 1e-4f ? Vector3.up : offset).normalized;
				Transform stump = new GameObject("BTM Stump").transform;
				stump.SetParent(parent, false);
				stump.SetPositionAndRotation(bone.position, Quaternion.LookRotation(dir));
				stump.localScale = new Vector3(1f / Mathf.Max(parent.lossyScale.x, 1e-4f), 1f / Mathf.Max(parent.lossyScale.y, 1e-4f), 1f / Mathf.Max(parent.lossyScale.z, 1e-4f));
				stumps.Add((victim, part, stump.gameObject));
				GrahamVRGoreFX.Wound3D(stump, p.transform.lossyScale.y * 0.07f, true);
				GrahamVRGoreFX.Spurt(stump, 8f, 1.2f);
			}
		}

		private bool SpawnPiece(GrahamVRNetworkPlayer p, VRIK ik, int part, Transform bone, Vector3 dir, int killer, int hand)
		{
			// Rebuilt from native code (token 0x06000CC6, RVA 0x2FEAC54)
			if (!(bool)gorePrefab)
			{
				gorePrefab = Resources.Load<GameObject>("Gore/GoreTubby");
			}
			if (!(bool)gorePrefab || !(bool)ik) return false;
			if (GrahamVRGoreFX.A == null)
			{
				GrahamVRGoreRagdoll prefabRag = gorePrefab.GetComponent<GrahamVRGoreRagdoll>();
				if ((bool)prefabRag && (bool)prefabRag.assets)
				{
					GrahamVRGoreFX.A = prefabRag.assets;
				}
			}
			GameObject spawned = Instantiate(gorePrefab, ik.transform.position, ik.transform.rotation);
			spawned.name = "BTM Torn " + PartNames[part];
			spawned.transform.localScale = gorePrefab.transform.localScale * p.transform.lossyScale.y;
			GrahamVRGoreRagdoll rag = spawned.GetComponent<GrahamVRGoreRagdoll>();
			if ((bool)rag)
			{
				GrahamVRGoreRagdoll.Limb limb = new GrahamVRGoreRagdoll.Limb[] { rag.armL, rag.armR, rag.legL, rag.legR, rag.head }[part];
				if (limb != null && (bool)limb.root)
				{
					Rigidbody[] bodies = spawned.GetComponentsInChildren<Rigidbody>(true);
					foreach (Rigidbody rb in bodies)
					{
						rb.isKinematic = true;
						rb.linearVelocity = Vector3.zero;
					}
					CopyPose(spawned.transform, ik.transform);
					spawned.transform.position += bone.position - limb.root.position;
					if (TryColour(p, out Color colour))
					{
						rag.Paint(colour);
					}
					Physics.SyncTransforms();
					Transform stumpParent = (bool)limb.stump ? limb.stump.parent : null;
					rag.Sever(limb, false);
					foreach (SkinnedMeshRenderer skin in spawned.GetComponentsInChildren<SkinnedMeshRenderer>(true))
					{
						skin.updateWhenOffscreen = true;
					}
					rag.enabled = false;
					Transform found = (bool)stumpParent ? FindBone(ik.transform, stumpParent.name) : null;
					Transform attach = (bool)found ? found : bone.parent;
					int victim = p.photonView.OwnerActorNr;
					if ((bool)limb.stump && (bool)attach)
					{
						limb.stump.SetParent(attach, true);
						stumps.Add((victim, part, limb.stump.gameObject));
					}
					foreach (GameObject cap in limb.stumpCaps)
					{
						SkinnedMeshRenderer capSkin = (bool)cap ? cap.GetComponent<SkinnedMeshRenderer>() : null;
						if (!(bool)capSkin || !(bool)attach) continue;
						Mesh mesh = new Mesh();
						capSkin.BakeMesh(mesh, true);
						GameObject baked = new GameObject(cap.name);
						baked.transform.SetPositionAndRotation(capSkin.transform.position, capSkin.transform.rotation);
						baked.AddComponent<MeshFilter>().sharedMesh = mesh;
						MeshRenderer mr = baked.AddComponent<MeshRenderer>();
						mr.sharedMaterials = capSkin.sharedMaterials;
						for (int i = 0; i < capSkin.sharedMaterials.Length; i++)
						{
							MaterialPropertyBlock block = new MaterialPropertyBlock();
							capSkin.GetPropertyBlock(block, i);
							if (!block.isEmpty)
							{
								mr.SetPropertyBlock(block, i);
							}
						}
						baked.transform.SetParent(attach, true);
						baked.AddComponent<GrahamGoreOwnedMesh>().mesh = mesh;
						stumps.Add((victim, part, baked));
					}
					string prefix = "Gore_" + (limb == rag.head ? "Head" : limb.name);
					HashSet<GameObject> caps = new HashSet<GameObject>(limb.endCaps);
					foreach (Renderer r in spawned.GetComponentsInChildren<Renderer>(true))
					{
						if (!r.name.StartsWith(prefix) && !caps.Contains(r.gameObject) && r.transform.parent.name != "Gore Stump Insides")
						{
							r.enabled = false;
						}
					}
					HashSet<Rigidbody> limbBodies = new HashSet<Rigidbody>(limb.root.GetComponentsInChildren<Rigidbody>(true));
					foreach (Rigidbody rb in bodies)
					{
						if (limbBodies.Contains(rb)) continue;
						rb.isKinematic = true;
						rb.detectCollisions = false;
						foreach (Collider c in rb.GetComponents<Collider>())
						{
							c.enabled = false;
						}
					}
					if ((bool)rag.pelvis)
					{
						spawned.AddComponent<BtmPieceGlue>().Init(rag.pelvis.transform, limb.root.transform);
					}
					Transform local = GrahamVRLocalPlayer.Root;
					foreach (Rigidbody rb in limbBodies)
					{
						rb.interpolation = RigidbodyInterpolation.Interpolate;
						rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
						foreach (Collider c in rb.GetComponents<Collider>())
						{
							GrahamVRGrabData grab = c.GetComponent<GrahamVRGrabData>();
							if ((bool)grab)
							{
								Destroy(grab);
							}
							if (!(bool)local) continue;
							foreach (Collider mine in local.root.GetComponentsInChildren<Collider>(true))
							{
								if ((bool)mine)
								{
									Physics.IgnoreCollision(c, mine, true);
								}
							}
						}
					}
					Piece piece = new Piece
					{
						owner = spawned,
						limb = limb.root,
						victim = victim,
						part = part,
						killer = killer,
						left = hand == 0,
						held = hand >= 0 && killer >= 0,
						until = Time.time + PieceLife,
						authority = killer >= 0 && GrahamVRBtmRoundManager.LocalActor == killer
					};
					if (!piece.held)
					{
						Let(piece, dir * UnityEngine.Random.Range(1.2f, 2.2f) + Vector3.up);
					}
					else
					{
						limb.root.isKinematic = true;
					}
					foreach (Rigidbody rb in limbBodies)
					{
						if (rb == limb.root) continue;
						rb.isKinematic = false;
					}
					pieces.Add(piece);
					while (pieces.Count > maxPieces)
					{
						SinkPiece(0);
					}
					return true;
				}
			}
			Destroy(spawned);
			return false;
		}

		private static void CopyPose(Transform gore, Transform avatar)
		{
			// Rebuilt from native code (token 0x06000CC7, RVA 0x2FED188)
			Transform transform = default;
			var dictionary = new Dictionary<string, Transform>();
			var componentsInChildren = avatar.GetComponentsInChildren<Transform>(true);
			for (int local = 0; local < componentsInChildren.Length; local++) {
				var transform2 = componentsInChildren[(int)local];
				if (!dictionary.ContainsKey(transform2.name)) {
					dictionary[transform2.name] = transform2;
				}
			}
			var componentsInChildren2 = gore.GetComponentsInChildren<Transform>(true);
			if (componentsInChildren2.Length < 1) return;
			var local2 = 0;
			var num = componentsInChildren2.Length & 0xFFFFFFFF;
			while (true) {
				var transform3 = componentsInChildren2[local2];
				if (!(transform3 == gore)) {
					if (dictionary.TryGetValue(transform3.name, out transform)) {
						if (transform3.name != "Bone") {
							transform3.localRotation = transform.localRotation;
						} else {
							transform3.SetPositionAndRotation(transform.position, transform.rotation);
						}
					}
				}
				if (local2 + 1 < (int)componentsInChildren2.Length) {
					local2 = local2 + 1; num = componentsInChildren2.Length;
					continue;
				}
				break;
			}
		}

		private static Transform FindBone(Transform root, string name)
		{
			// Rebuilt from native code (token 0x06000CC8, RVA 0x2FED648)
			Transform transform;
			foreach (var transform2 in root.GetComponentsInChildren<Transform>(true)) {
				if (transform2.name == name) {
					transform = transform2;
					return transform;
				}
			}
			transform = null;
			return transform;
		}

		public void DropPiece(bool left, Vector3 velocity)
		{
			// Rebuilt from native code (token 0x06000CC9, RVA 0x2FED9B0)
			var photonView = this.photonView;
			var array = new object[2];
			array[0] = (object)left;
			float x;
			float y;
			float z;
			if (!(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y) > 196f)) {
				x = velocity.x;
				y = velocity.y;
				z = velocity.z;
			} else {
				x = velocity.x / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) * 14f;
				y = velocity.y / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) * 14f;
				z = velocity.z / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) * 14f;
			}
			array[1] = (object)new Vector3(x, y, z);
			photonView.RPC("RPC_DropPiece", RpcTarget.All, array);
		}

		[PunRPC]
		private void RPC_DropPiece(bool left, Vector3 velocity, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x06000CCA, RVA 0x2FEDBBC)
			if (info.Sender == null) return;
			foreach (Piece pc in pieces)
			{
				if ((pc.held || pc.fist) && pc.killer == info.Sender.ActorNumber && pc.left == left)
				{
					Let(pc, velocity);
				}
			}
			foreach (GrahamVRBtmGoreBody body in FindObjectsByType<GrahamVRBtmGoreBody>(FindObjectsSortMode.None))
			{
				body.ReleaseFist(info.Sender.ActorNumber, left, velocity, true);
			}
		}

		[PunRPC]
		private void RPC_PiecePose(int victim, int part, Vector3 pos, Quaternion rot, bool final, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x06000CCB, RVA 0x2FEDE2C)
			foreach (Piece pc in pieces)
			{
				if (pc.victim != victim || pc.part != part || pc.authority) continue;
				if (!(bool)pc.limb) continue;
				if (info.Sender == null || info.Sender.ActorNumber != pc.killer) break;
				pc.held = false;
				pc.following = true;
				pc.netPos = pos;
				pc.netRot = rot;
				pc.limb.isKinematic = true;
				if (final)
				{
					pc.limb.transform.SetPositionAndRotation(pos, rot);
				}
			}
		}

		private void SinkPiece(int i)
		{
			// Rebuilt from native code (token 0x06000CCC, RVA 0x2FEAB28)
			var piece = pieces[i];
			pieces.RemoveAt(i);
			var flag = (bool)piece.owner;
			if (!flag) return;
			if (piece.held || piece.fist) {
				var local = flag;
				this.Let(piece, Vector3.zero);
			}
			GrahamVRBtmCorpseSink.Sink(piece.owner, 0);
		}

		private void Let(Piece pc, Vector3 velocity)
		{
			// Rebuilt from native code (token 0x06000CCD, RVA 0x2FED710)
			float x = default;
			float y = default;
			float z = default;
			pc.held = false;
			if (pc.fist) {
				pc.fist = false;
				if ((bool)pc.body) {
					pc.body.ReleaseFist(pc.killer, pc.left, velocity, true);
				}
			}
			if (!(bool)pc.limb) return;
			var componentsInChildren = pc.limb.GetComponentsInChildren<Rigidbody>();
			for (int local = 0; local < componentsInChildren.Length; local++) {
				var rigidbody = componentsInChildren[(int)local];
				rigidbody.isKinematic = false;
				rigidbody.useGravity = true;
				rigidbody.detectCollisions = true;
				if (!(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y) > 196f)) {
					x = velocity.x; y = velocity.y; z = velocity.z;
				} else {
					x = velocity.x / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) * 14f;
					y = velocity.y / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) * 14f;
					z = velocity.z / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) * 14f;
				}
				rigidbody.linearVelocity = new Vector3(x, y, z);
				rigidbody.angularVelocity = Vector3.zero;
			}
			pc.sendUntil = Time.time + 6f;
		}

		private void WearBodies()
		{
			// Rebuilt from native code (token 0x06000CCE, RVA 0x2FEE0D4)
			if (Time.time < nextWear) return;
			if (!(bool)gm) return;
			nextWear = Time.time + 0.5f;
			if (!gm.round.active) return;
			int[] survivors = gm.round.survivors;
			if (survivors == null) return;
			GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
			if (manager == null) return;
			foreach (KeyValuePair<int, GrahamVRBtmGoreBody> worn in new List<KeyValuePair<int, GrahamVRBtmGoreBody>>(GrahamVRBtmGoreBody.Worn))
			{
				if (worn.Key < 0 || !(bool)worn.Value) continue;
				if (Array.IndexOf(survivors, worn.Key) >= 0) continue;
				worn.Value.Remove();
			}
			foreach (int actor in survivors)
			{
				if ((bool)GrahamVRBtmGoreBody.Get(actor) || ConfirmedMask(actor) != 0 || doomed.Contains(actor)) continue;
				GrahamVRNetworkPlayer p = manager.GetPlayerByActorId(actor);
				if ((bool)p && !p.photonView.IsMine)
				{
					GrahamVRBtmGoreBody.Wear(p, actor);
				}
			}
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000CCF, RVA 0x2FEE524)
			WearBodies();
			GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
			for (int i = 0; i < pieces.Count - MaxPieces; i++)
			{
				if (!pieces[i].held && pieces[i].until > Time.time)
				{
					pieces[i].until = Time.time;
				}
			}
			for (int i = pieces.Count - 1; i >= 0; i--)
			{
				Piece pc = pieces[i];
				if (!(bool)pc.owner)
				{
					pieces.RemoveAt(i);
				}
				else if (Time.time > pc.until)
				{
					SinkPiece(i);
				}
				else if (pc.held)
				{
					GrahamVRNetworkPlayer killer = manager == null ? null : manager.GetPlayerByActorId(pc.killer);
					Transform hand = !(bool)killer ? null : pc.left ? killer.LeftHand : killer.RightHand;
					if (!(bool)hand || Time.time > pc.until - PieceLife + 20f)
					{
						Let(pc, Vector3.zero);
						continue;
					}
					if (!pc.rotSet)
					{
						pc.rotSet = true;
						pc.rotInHand = Quaternion.Inverse(hand.rotation) * pc.limb.rotation;
						pc.posInHand = Quaternion.Inverse(hand.rotation) * (pc.limb.position - hand.position);
						pc.posInHand = Vector3.ClampMagnitude(pc.posInHand, 0.12f);
					}
					pc.limb.transform.SetPositionAndRotation(hand.position + hand.rotation * pc.posInHand, hand.rotation * pc.rotInHand);
				}
				else if (pc.following && (bool)pc.limb)
				{
					float k = Mathf.Exp(Time.deltaTime * -14f);
					pc.limb.transform.SetPositionAndRotation(Vector3.Lerp(pc.limb.position, pc.netPos, 1f - k), Quaternion.Slerp(pc.limb.rotation, pc.netRot, 1f - k));
				}
				else if (pc.authority && (bool)pc.limb && Time.time < pc.sendUntil && Time.time >= pc.nextSend && PhotonNetwork.InRoom)
				{
					pc.nextSend = Time.time + 0.1f;
					bool final = pc.limb.IsSleeping() || Time.time + 0.1f >= pc.sendUntil;
					photonView.RPC("RPC_PiecePose", RpcTarget.Others, pc.victim, pc.part, pc.limb.position, pc.limb.rotation, final);
					if (final)
					{
						pc.sendUntil = 0f;
					}
				}
			}
		}

		private static bool TryColour(GrahamVRNetworkPlayer p, out Color c)
		{
			// Rebuilt from native code (token 0x06000CD0, RVA 0x2FED474)
			c = Color.white;
			if (!(bool)p.photonView) return false;
			PhotonView view = p.photonView;
			if (view.Owner == null) return false;
			if (view.Owner.CustomProperties.TryGetValue("Colour", out object value) && value is string json)
			{
				Color parsed = JsonUtility.FromJson<Color>(json);
				c = new Color(parsed.r, parsed.g, parsed.b, 1f);
				return true;
			}
			return false;
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000CD1, RVA 0x2FEF020)
			TickRegrow();
			if (torn.Count == 0) return;
			var manager = GrahamVRNetworkManager.Manager;
			GrahamVRNetworkPlayer playerByActorId;
			foreach (var current in torn) {
				var key = current.Key;
				var value2 = current.Value;
				if (manager == null) {
					playerByActorId = null;
				} else {
					playerByActorId = manager.GetPlayerByActorId(key);
				}
				if ((bool)playerByActorId) {
					HideBones(playerByActorId.transform, key, value2);
				}
				if (GrahamVRBtmRoundManager.LocalActor != key) {
					continue;
				}
				if (!(bool)GrahamVR.Company.GrahamVRLocalPlayer.Root) {
					continue;
				}
				HideBones(GrahamVR.Company.GrahamVRLocalPlayer.Root.root, key, value2);
			}
		}

		private void HideBones(Transform root, int actor, int mask)
		{
			// Rebuilt from native code (token 0x06000CD2, RVA 0x2FEF9F0)
			int num;
			var local = 0;
			while (true) {
				if (((int)((uint)mask >> local) & (1L << 0)) == 0) {
					num = local;
				} else {
					var num2 = Grow(actor, local);
					var local2 = local;
					foreach (var current in GrahamVRBtmDismember.Bones(root, local)) {
						if (!GrahamVRBtmDismember.realScale.ContainsKey(current)) {
							GrahamVRBtmDismember.realScale[current] = current.localScale;
						}
						var vector3 = GrahamVRBtmDismember.realScale[current];
						current.localScale = new Vector3(num2 * vector3.x, num2 * vector3.y, num2 * vector3.z);
					}
					num = local2;
				}
				if (num + 1 != 5) {
					local = num + 1;
					continue;
				}
				break;
			}
		}

		private static List<Transform> Bones(Transform root, int part)
		{
			// Rebuilt from native code (token 0x06000CD3, RVA 0x2FEC390)
			if (!boneCache.TryGetValue(root, out List<Transform>[] lists) || lists == null)
			{
				lists = new List<Transform>[5];
				Transform[] all = root.GetComponentsInChildren<Transform>(true);
				for (int i = 0; i < 5; i++)
				{
					lists[i] = new List<Transform>();
					foreach (Transform t in all)
					{
						if (Array.IndexOf(BoneNames[i], t.name) >= 0)
						{
							lists[i].Add(t);
						}
					}
				}
				boneCache[root] = lists;
			}
			lists[part].RemoveAll(t => !(bool)t);
			return lists[part];
		}

		public static Transform Bone(Transform root, int part)
		{
			// Rebuilt from native code (token 0x06000CD4, RVA 0x2FEC7C0)
			if (part < ArmL || part > Head) return null;
			foreach (Transform t in Bones(root, part))
			{
				if (t.gameObject.activeInHierarchy)
				{
					return t;
				}
			}
			List<Transform> list = Bones(root, part);
			return list.Count > 0 ? list[0] : null;
		}

		public static Vector3? GrabPoint(Transform root, int part)
		{
			// Rebuilt from native code (token 0x06000CD5, RVA 0x2FEFED8)
			Transform bone = Bone(root, part);
			if (!(bool)bone) return null;
			if (part == Head) return bone.position + Vector3.up * 0.12f;
			Transform end = bone;
			for (int i = 0; i < 2 && end.childCount > 0; i++)
			{
				end = end.GetChild(0);
			}
			return Vector3.Lerp(bone.position, end.position, 0.75f);
		}

		private void OnLocalLimbLost(int part)
		{
			// Rebuilt from native code (token 0x06000CD6, RVA 0x2FEA55C)
			bool flag = default;
			if ((ulong)part > (ulong)(1)) return;
			var objectsByType = UnityEngine.Object.FindObjectsByType<GrahamVRGrabPhysics>(FindObjectsSortMode.None);
			for (int local = 0; local < objectsByType.Length; local++) {
				var grahamVRGrabPhysics = objectsByType[(int)local];
				var text = grahamVRGrabPhysics.name.ToLowerInvariant();
				if (text.Contains("left") || text.StartsWith("l")) {
					flag = true;
				} else {
					flag = text.Contains("lhand");
				}
				if (!(((flag ? 1 : 0) ^ part) != 1)) {
					grahamVRGrabPhysics.enabled = false;
				}
			}
		}

		private void RestoreLocal()
		{
			// Rebuilt from native code (token 0x06000CD7, RVA 0x2FF00DC)
			var objectsByType = UnityEngine.Object.FindObjectsByType<GrahamVRGrabPhysics>(FindObjectsInactive.Include, FindObjectsSortMode.None);
			for (int local = 0; local < objectsByType.Length; local++) {
				objectsByType[local].enabled = true;
			}
		}

		private void Restore(int actor)
		{
			// Rebuilt from native code (token 0x06000CD8, RVA 0x2FF019C)
			confirmed.Remove(actor);
			for (int i = regrows.Count - 1; i >= 0; i--)
			{
				if (regrows[i].actor != actor) continue;
				KillBones(regrows[i]);
				regrows.RemoveAt(i);
			}
			if (!torn.ContainsKey(actor)) return;
			torn.Remove(actor);
			for (int i = stumps.Count - 1; i >= 0; i--)
			{
				if (stumps[i].actor != actor) continue;
				if ((bool)stumps[i].go)
				{
					Destroy(stumps[i].go);
				}
				stumps.RemoveAt(i);
			}
			stumped.RemoveWhere(k => k.Item1 == actor);
			GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
			GrahamVRNetworkPlayer p = manager == null ? null : manager.GetPlayerByActorId(actor);
			if ((bool)p)
			{
				ShowBones(p.transform);
			}
			if (actor != GrahamVRBtmRoundManager.LocalActor) return;
			if ((bool)GrahamVRLocalPlayer.Root)
			{
				ShowBones(GrahamVRLocalPlayer.Root.root);
			}
			RestoreLocal();
		}

		private static void ShowBones(Transform root)
		{
			// Rebuilt from native code (token 0x06000CD9, RVA 0x2FF09D4)
			for (int part = 0; part < 5; part++)
			{
				foreach (Transform t in Bones(root, part))
				{
					if (!realScale.TryGetValue(t, out Vector3 scale)) continue;
					t.localScale = scale;
					realScale.Remove(t);
				}
			}
		}

		private void OnKilled(int victim, int killer)
		{
			// Rebuilt from native code (token 0x06000CDA, RVA 0x2FF0C3C)
			doomed.Add(victim);
			StartCoroutine(RestoreNextFrame(victim));
		}

		private IEnumerator RestoreNextFrame(int victim)
		{
			// Rebuilt from native code (token 0x06000CDB, RVA 0x2FF0CB0)
			// Iterator rebuilt from _RestoreNextFrame_d__71.MoveNext.
			yield return null;
			this.Restore(victim);
		}

		private void OnRoundEnded(string winner)
		{
			// Rebuilt from native code (token 0x06000CDC, RVA 0x2FF0D34)
			RestoreAll();
		}

		private void OnRoundStarted(int[] s, int[] m, string map)
		{
			// Rebuilt from native code (token 0x06000CDD, RVA 0x2FF1454)
			RestoreAll();
		}

		private void RestoreAll()
		{
			// Rebuilt from native code (token 0x06000CDE, RVA 0x2FF0D38)
			foreach (int actor in new List<int>(torn.Keys))
			{
				Restore(actor);
			}
			torn.Clear();
			confirmed.Clear();
			RestoreLocal();
			foreach ((int actor, int part, GameObject go) stump in stumps)
			{
				if ((bool)stump.go)
				{
					Destroy(stump.go);
				}
			}
			stumps.Clear();
			foreach (Regrow g in regrows)
			{
				KillBones(g);
			}
			regrows.Clear();
			stumped.Clear();
			doomed.Clear();
			foreach (Piece pc in pieces)
			{
				if ((bool)pc.owner)
				{
					Destroy(pc.owner);
				}
			}
			pieces.Clear();
			GrahamVRBtmGoreBody.RemoveAll();
			if (!(bool)GrahamVRLocalPlayer.Root) return;
			ShowBones(GrahamVRLocalPlayer.Root.root);
		}

		private void EnsureAssets()
		{
			// Rebuilt from native code (token 0x06000CE1, RVA 0x2FF1640)
			if (GrahamVRGoreFX.A != null) return;
			if (!((bool)gorePrefab)) {
				gorePrefab = UnityEngine.Resources.Load<GameObject>("Gore/GoreTubby");
			}
			GrahamVRGoreRagdoll grahamVRGoreRagdoll;
			if (!(bool)gorePrefab) {
				grahamVRGoreRagdoll = null;
			} else {
				grahamVRGoreRagdoll = gorePrefab.GetComponent<GrahamVRGoreRagdoll>();
			}
			if (!(bool)grahamVRGoreRagdoll) return;
			if (!(bool)grahamVRGoreRagdoll.assets) return;
			GrahamVRGoreFX.A = grahamVRGoreRagdoll.assets;
		}

		public bool SelfRip(int actor, int part, int hand)
		{
			// Rebuilt from native code (token 0x06000CE2, RVA 0x2FF1820)
			if (part < ArmL || part > LegR) return false;
			if ((MaskOf(actor) & (1 << part)) != 0) return false;
			if (RegrowingAny(actor)) return false;
			Touch(actor);
			EnsureAssets();
			GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
			GrahamVRNetworkPlayer p = manager == null ? null : manager.GetPlayerByActorId(actor);
			GrahamVRBtmGoreBody body = GrahamVRBtmGoreBody.Get(actor);
			if (!(bool)body && (bool)p)
			{
				body = GrahamVRBtmGoreBody.Wear(p, actor);
			}
			if ((bool)body)
			{
				Transform grip = hand >= 0 ? GrahamVRBtmMonsterGrab.HandOf(actor, hand == 0) : null;
				if ((bool)grip)
				{
					body.Grip(actor, hand == 0, grip, part);
				}
			}
			noSplash = true;
			try
			{
				GrahamVRBtmBloodSplash.Mute = true;
				Effects(actor, part, actor, hand, false);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			noSplash = false;
			GrahamVRBtmBloodSplash.Mute = false;
			torn[actor] = MaskOf(actor) | (1 << part);
			if (GrahamVRBtmRoundManager.LocalActor == actor)
			{
				OnLocalLimbLost(part);
			}
			return true;
		}

		public bool SandboxRip(int victim, int part, int attacker, int hand)
		{
			// Rebuilt from native code (token 0x06000CE3, RVA 0x2FF1EBC)
			if (part < ArmL || part > LegR) return false;
			if ((MaskOf(victim) & (1 << part)) != 0) return false;
			if (RegrowingAny(victim)) return false;
			Touch(victim);
			EnsureAssets();
			GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
			GrahamVRNetworkPlayer p = manager == null ? null : manager.GetPlayerByActorId(victim);
			GrahamVRBtmGoreBody body = GrahamVRBtmGoreBody.Get(victim);
			if (!(bool)body && (bool)p)
			{
				body = GrahamVRBtmGoreBody.Wear(p, victim);
			}
			if ((bool)body)
			{
				Transform grip = hand >= 0 ? GrahamVRBtmMonsterGrab.HandOf(attacker, hand == 0) : null;
				if ((bool)grip)
				{
					body.Grip(attacker, hand == 0, grip, part);
				}
			}
			noSplash = true;
			try
			{
				GrahamVRBtmBloodSplash.Mute = true;
				Effects(victim, part, attacker, hand, false);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			noSplash = false;
			GrahamVRBtmBloodSplash.Mute = false;
			torn[victim] = MaskOf(victim) | (1 << part);
			if (GrahamVRBtmRoundManager.LocalActor == victim)
			{
				OnLocalLimbLost(part);
			}
			return true;
		}

		public void SelfGrab(int actor, int part, int hand)
		{
			// Rebuilt from native code (token 0x06000CE4, RVA 0x2FF2374)
			if (part < ArmL || part > LegR) return;
			if (hand < 0 || hand > 1) return;
			if (Has(actor, part)) return;
			if (RegrowingAny(actor)) return;
			Touch(actor);
			EnsureAssets();
			GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
			GrahamVRNetworkPlayer p = manager == null ? null : manager.GetPlayerByActorId(actor);
			GrahamVRBtmGoreBody body = GrahamVRBtmGoreBody.Get(actor);
			if (!(bool)body && (bool)p)
			{
				body = GrahamVRBtmGoreBody.Wear(p, actor);
			}
			Transform grip = GrahamVRBtmMonsterGrab.HandOf(actor, hand == 0);
			if (!(bool)body || !(bool)grip) return;
			body.Grip(actor, hand == 0, grip, part);
		}

		public void SelfLetGo(int actor, int hand)
		{
			// Rebuilt from native code (token 0x06000CE5, RVA 0x2FF25E0)
			var grahamVRBtmGoreBody = GrahamVRBtmGoreBody.Get(actor);
			if (!(bool)grahamVRBtmGoreBody) return;
			if (grahamVRBtmGoreBody.FistHolds(actor, (hand == 0)) != null) {
				if (!grahamVRBtmGoreBody.FistHolds(actor, (hand == 0)).isKinematic) return;
			}
			grahamVRBtmGoreBody.ReleaseFist(actor, (hand == 0), Vector3.zero, false);
			StartCoroutine(UnwearIfWhole(actor, Touch(actor)));
		}

		private int Touch(int actor)
		{
			// Rebuilt from native code (token 0x06000CE6, RVA 0x2FF1E18)
			int num = 0;
			selfTouch.TryGetValue(actor, out num);
			var local = num + 1;
			selfTouch[actor] = local;
			return local;
		}

		private IEnumerator UnwearIfWhole(int actor, int touch)
		{
			// Rebuilt from native code (token 0x06000CE7, RVA 0x2FF2788)
			// Iterator rebuilt from _UnwearIfWhole_d__87.MoveNext.
			int num = default;
			yield return new WaitForSeconds(0.6f);
			var grahamVRBtmGoreBody2 = GrahamVRBtmGoreBody.Get(actor);
			if ((bool)grahamVRBtmGoreBody2) {
				if (this.MaskOf(actor) == 0) {
					if (!this.RegrowingAny(actor)) {
						if (!grahamVRBtmGoreBody2.HasFist(actor, true)) {
							if (grahamVRBtmGoreBody2.HasFist(actor, false)) {
								yield break;
							}
							grahamVRBtmGoreBody2.ConcealIfUntouched();
							yield return new WaitForSeconds(30f);
							if (!(!this.selfTouch.TryGetValue(actor, out num) || num != touch)) {
								var grahamVRBtmGoreBody = GrahamVRBtmGoreBody.Get(actor);
								if ((bool)grahamVRBtmGoreBody) {
									if (this.MaskOf(actor) == 0) {
										if (!this.RegrowingAny(actor)) {
											if (!grahamVRBtmGoreBody.HasFist(actor, true)) {
												if (grahamVRBtmGoreBody.HasFist(actor, false)) {
													yield break;
												}
												grahamVRBtmGoreBody.Remove();
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		public void SelfMask(int actor, int part)
		{
			// Rebuilt from native code (token 0x06000CE8, RVA 0x2FF2814)
			if ((ulong)part > (ulong)(3)) return;
			if ((MaskOf(actor) & (1 << part)) == 0) {
				EnsureAssets();
				torn[actor] = MaskOf(actor) | (1 << part);
				AddStumps(actor);
			}
		}

		public void Forget(int actor)
		{
			// Rebuilt from native code (token 0x06000CE9, RVA 0x2FF28D4)
			var grahamVRBtmGoreBody = GrahamVRBtmGoreBody.Get(actor);
			if ((bool)grahamVRBtmGoreBody) {
				grahamVRBtmGoreBody.Remove();
			}
			Restore(actor);
		}

		public void ForgetAll()
		{
			// Rebuilt from native code (token 0x06000CEA, RVA 0x2FF2994)
			RestoreAll();
		}

		public bool RegrowingAny(int actor)
		{
			// Rebuilt from native code (token 0x06000CEB, RVA 0x2FF1CD0)
			foreach (Regrow g in regrows)
			{
				if (g.actor == actor)
				{
					return true;
				}
			}
			return false;
		}

		public bool Regrowing(int actor, int part)
		{
			// Rebuilt from native code (token 0x06000CEC, RVA 0x2FF2998)
			foreach (Regrow g in regrows)
			{
				if (g.actor == actor && g.part == part)
				{
					return true;
				}
			}
			return false;
		}

		private float Grow(int actor, int part)
		{
			// Rebuilt from native code (token 0x06000CED, RVA 0x2FEFD00)
			foreach (Regrow g in regrows)
			{
				if (g.actor != actor || g.part != part) continue;
				return Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(((Time.time - g.start) / g.seconds - BoneShare) / (GrowEnd - BoneShare)));
			}
			return 0f;
		}

		public void StartRegrow(int actor, int part, float seconds)
		{
			// Rebuilt from native code (token 0x06000CEE, RVA 0x2FF2AF0)
			if (part < ArmL || part > LegR) return;
			if (!Has(actor, part)) return;
			if (Regrowing(actor, part)) return;
			EnsureAssets();
			Regrow g = new Regrow
			{
				actor = actor,
				part = part,
				start = Time.time,
				seconds = Mathf.Max(seconds, 0.5f)
			};
			foreach ((int actor, int part, GameObject go) stump in stumps)
			{
				if (stump.actor != actor || stump.part != part || !(bool)stump.go) continue;
				g.wounds.Add((stump.go.transform, stump.go.transform.localScale));
			}
			regrows.Add(g);
			for (int i = pieces.Count - 1; i >= 0; i--)
			{
				if (pieces[i].victim == actor && pieces[i].part == part)
				{
					SinkPiece(i);
				}
			}
			Transform bone = RegrowBone(actor, part, out GrahamVRNetworkPlayer _);
			GrahamVRGoreAssets a = GrahamVRGoreFX.A;
			if (!(bool)bone || a == null) return;
			GrahamVRGoreFX.Sound(a.bone_, bone.position, 0.8f);
			GrahamVRGoreFX.Sound(a.squelch, bone.position, 0.7f);
		}

		private Transform RegrowBone(int actor, int part, out GrahamVRNetworkPlayer p)
		{
			// Rebuilt from native code (token 0x06000CEF, RVA 0x2FF3024)
			GrahamVRNetworkPlayer playerByActorId;
			var manager = GrahamVRNetworkManager.Manager;
			if (manager == null) {
				playerByActorId = null;
			} else {
				playerByActorId = manager.GetPlayerByActorId(actor);
			}
			p = playerByActorId;
			if (!(bool)p) {
				return null;
			}
			return GrahamVRBtmDismember.VisibleBone(p.transform, GrahamVRBtmMonsterAvatars.FindActiveIk(p.transform), part);
		}

		private void TickRegrow()
		{
			// Rebuilt from native code (token 0x06000CF0, RVA 0x2FEF350)
			for (int i = regrows.Count - 1; i >= 0; i--)
			{
				Regrow g = regrows[i];
				float t = Mathf.Clamp01((Time.time - g.start) / g.seconds);
				Transform bone = RegrowBone(g.actor, g.part, out GrahamVRNetworkPlayer p);
				if (!(bool)p || !(bool)bone || !Has(g.actor, g.part))
				{
					KillBones(g);
					regrows.RemoveAt(i);
					continue;
				}
				if (t >= 1f)
				{
					regrows.RemoveAt(i);
					FinishRegrow(g, bone);
					continue;
				}
				float flesh = Grow(g.actor, g.part);
				if (t >= HealStart)
				{
					GrahamVRBtmGoreBody body = GrahamVRBtmGoreBody.Get(g.actor);
					if ((bool)body)
					{
						body.Remove();
					}
				}
				PoseBones(g, bone, Mathf.Clamp01(t / BoneShare), p.transform.lossyScale.y);
				if (flesh > 0f)
				{
					CoverLimb(g, p, bone, flesh, Mathf.Clamp01((t - HealStart) / (1f - HealStart)), p.transform.lossyScale.y);
				}
				foreach ((Transform t, Vector3 scale) wound in g.wounds)
				{
					if ((bool)wound.t)
					{
						wound.t.localScale = (1f - flesh) * wound.scale;
					}
				}
				if (flesh > 0f && !g.fleshSound)
				{
					GrahamVRGoreAssets a = GrahamVRGoreFX.A;
					g.fleshSound = true;
					if (a != null)
					{
						GrahamVRGoreFX.Sound(a.squelch, bone.position, 0.9f);
					}
				}
				if (Time.time >= g.nextDrip)
				{
					g.nextDrip = Time.time + UnityEngine.Random.Range(0.25f, 0.5f);
					GrahamVRGoreFX.Burst(g.segs.Count > 0 ? g.tip : bone.position, Vector3.down, 5, 0.25f);
				}
			}
		}

		private static bool LimbLine(Transform bone, out Vector3 d1, out float len1, out Vector3 d2, out float len2)
		{
			// Rebuilt from native code (token 0x06000CF1, RVA 0x2FF5040)
			d2 = Vector3.up;
			d1 = Vector3.up;
			len2 = 0f;
			len1 = 0f;
			Transform mid = Longest(bone);
			Transform end = (bool)mid ? Longest(mid) : null;
			if (!(bool)mid) return false;
			Vector3 real = realScale.TryGetValue(bone, out Vector3 stored) ? stored : Vector3.one;
			float parentScale = (bool)bone.parent ? bone.parent.lossyScale.y : 1f;
			len1 = real.y * parentScale * mid.localPosition.magnitude;
			len2 = (bool)end ? real.y * parentScale * end.localPosition.magnitude * mid.localScale.y : 0f;
			if (len1 < 1e-4f) return false;
			d1 = bone.rotation * mid.localPosition.normalized;
			d2 = (bool)end ? bone.rotation * mid.localRotation * end.localPosition.normalized : d1;
			return true;
		}

		private void PoseBones(Regrow g, Transform bone, float grown, float size)
		{
			// Rebuilt from native code (token 0x06000CF2, RVA 0x2FF3850)
			if (!LimbLine(bone, out Vector3 d1, out float len1, out Vector3 d2, out float len2)) return;
			Transform mid = Longest(bone);
			Transform end = (bool)mid ? Longest(mid) : null;
			Quaternion rot = bone.rotation;
			Quaternion midRot = (bool)mid ? rot * mid.localRotation : rot;
			Quaternion endRot = (bool)end ? midRot * end.localRotation : midRot;
			Vector3 real = realScale.TryGetValue(bone, out Vector3 stored) ? stored : Vector3.one;
			float parentScale = (bool)bone.parent ? bone.parent.lossyScale.y : 1f;
			int part = g.part;
			poseG = g;
			poseN = 0;
			poseGrown = grown;
			g.tip = bone.position;
			Vector3 start = bone.position;
			if (g.socket < 0f)
			{
				GrahamVRBtmGoreBody body = GrahamVRBtmGoreBody.Get(g.actor);
				GrahamVRGoreRagdoll.Limb limb = (bool)body ? body.LimbOf(g.part) : null;
				g.socket = limb != null && (bool)limb.stump ? Mathf.Clamp(Vector3.Dot(d1, limb.stump.position - start), 0f, len1 * 0.6f) : 0f;
			}
			float socket = g.socket;
			SkeletonBone(start + d1 * socket, d1, rot * Vector3.forward, len1 - socket, (part > ArmR ? 1.15f : 1.3f) * len1 / (len1 - socket), 0f, 0.36f);
			Vector3 midFront = midRot * Vector3.forward;
			Vector3 elbow = start + d1 * len1;
			Vector3 midRight = midRot * Vector3.right;
			if (part <= ArmR)
			{
				Vector3 spread = len2 * 0.05f * midFront;
				SkeletonBone(elbow + spread, d2, midRight, len2, 0.68f, 0.34f, 0.66f);
				SkeletonBone(elbow - spread, d2, midRight, len2, 0.58f, 0.36f, 0.66f);
			}
			else
			{
				SkeletonBone(elbow + len2 * 0.015f * midFront, d2, midRight, len2, 0.95f, 0.34f, 0.66f);
				SkeletonBone(elbow - len2 * 0.085f * midFront + d2 * (len2 * 0.04f), d2, midRight, len2 * 0.94f, 0.36f, 0.38f, 0.66f);
			}
			if (!(bool)end) return;
			Vector3 wrist = elbow + d2 * len2;
			float reach = 0f;
			Transform t = end;
			for (int i = 0; i < 4 && (bool)t; i++)
			{
				Transform next = Longest(t);
				if ((bool)next)
				{
					reach += real.y * parentScale * next.localPosition.magnitude;
				}
				t = next;
			}
			float handLen = reach < 0.03f ? len2 * 0.4f : reach;
			Vector3 along = endRot * Vector3.up;
			Vector3 side;
			if (part <= ArmR)
			{
				float thumb = 1f;
				foreach (Transform child in end)
				{
					if (child.name.ToLowerInvariant().Contains("thumb"))
					{
						thumb = child.localPosition.z < 0f ? -1f : 1f;
						break;
					}
				}
				side = thumb * (endRot * Vector3.forward);
			}
			else
			{
				Vector3 c = Vector3.Cross(Vector3.up, along);
				Vector3 s = c.sqrMagnitude > 1e-4f ? c.normalized : endRot * Vector3.right;
				side = g.part == LegL ? -s : s;
			}
			Vector3 fwd = Vector3.Cross(along, side).normalized;
			if (part <= ArmR)
			{
				HandBones(wrist, along, side, fwd, handLen);
				return;
			}
			Foot(wrist, along, side, fwd, handLen);
		}

		public object MonsterRegrowBegin(int part, float socket)
		{
			// Rebuilt from native code (token 0x06000CF3, RVA 0x2FF6940)
			EnsureAssets();
			return new Regrow { actor = -0x309, part = part, socket = (socket < 0 ? 0 : socket) };
		}

		public Vector3 MonsterRegrowPose(object handle, Transform bone, float grown, float size)
		{
			// Rebuilt from native code (token 0x06000CF4, RVA 0x2FF69D8)
			if (handle is Regrow g && (bool)bone)
			{
				PoseBones(g, bone, grown, size);
				return g.tip;
			}
			return (bool)bone ? bone.position : Vector3.zero;
		}

		public void MonsterRegrowEnd(object handle)
		{
			// Rebuilt from native code (token 0x06000CF5, RVA 0x2FF6B28)
			if (handle is Regrow g)
			{
				KillBones(g);
			}
		}

		private void SkeletonBone(Vector3 from, Vector3 dir, Vector3 front, float full, float thick, float t0, float t1)
		{
			// Rebuilt from native code (token 0x06000CF6, RVA 0x2FF5C0C)
			var segs = poseG.segs;
			if (!(segs.Count > poseN)) {
				segs.Add(GrahamVRBtmDismember.MakeBone("Regrowing Bone"));
			}
			float num;
			if (t0 == t1) {
				num = 0;
			} else {
				num = (((poseGrown - t0) / (t1 - t0)) < 0 ? 0 : ((poseGrown - t0) / (t1 - t0) > 1f ? 1f : (poseGrown - t0) / (t1 - t0)));
			}
			var num2 = poseN;
			poseN = poseN + 1;
			PoseBone(poseG.segs[num2], from, dir, front, num * full, full, thick);
			if (!(num > 0)) return;
			if (!(num < 1f)) return;
			poseG.tip = new Vector3(from.x + dir.x * (num * full), from.y + dir.y * (num * full), from.z + dir.z * (num * full));
		}

		private void HandBones(Vector3 w, Vector3 f, Vector3 s, Vector3 up, float len)
		{
			// Rebuilt from native code (token 0x06000CF7, RVA 0x2FF63E0)
			for (int row = 0; row < 2; row++)
			{
				int count = 4 - row;
				for (int j = 0; j < count; j++)
				{
					float across = (row == 0 ? 0.85f : 1f) * Mathf.Lerp(0.17f, -0.15f, j / (3f - row));
					float ahead = row * 0.075f + 0.015f;
					SkeletonBone(w + (f * ahead + s * across) * len, f, up, len * 0.085f, 3.1f, row * 0.03f + 0.64f, row * 0.03f + 0.72f);
				}
			}
			for (int i = 0; i < 5; i++)
			{
				Vector3 dir = Quaternion.AngleAxis(FingerFan[i], up) * f;
				Vector3 pos = w + (f * (i == 0 ? 0.08f : 0.17f) + s * FingerAcross[i]) * len;
				float t0 = 0.71f;
				for (int b = 0; b < FingerBones[i].Length; b++)
				{
					float boneLen = FingerBones[i][b] * len;
					SkeletonBone(pos, dir, up, boneLen, b == 0 ? 1.9f : b / 4f + 2.3f, t0, t0 + 0.1f);
					Vector3 bent = Quaternion.AngleAxis(7f, Vector3.Cross(dir, up)) * dir;
					pos += dir * (boneLen * 1.02f);
					dir = bent;
					t0 += 0.07f;
				}
			}
		}

		private void Foot(Vector3 w, Vector3 f, Vector3 s, Vector3 up, float len)
		{
			// Rebuilt from native code (token 0x06000CF8, RVA 0x2FF5E70)
			SkeletonBone(w - f * (len * 0.2f), f, up, len * 0.3f, 2.3f, 0.64f, 0.71999997f);
			SkeletonBone(w + f * (len * 0.02f), f, up, len * 0.14f, 3.2f, 0.65999997f, 0.74f);
			for (int j = 0; j < 3; j++)
			{
				SkeletonBone(w + (f * 0.16f + s * Mathf.Lerp(0.1f, -0.1f, j / 2f)) * len, f, up, len * 0.1f, 3.3f, 0.68f, 0.76f);
			}
			for (int i = 0; i < 5; i++)
			{
				Vector3 dir = Quaternion.AngleAxis(ToeFan[i], up) * f;
				Vector3 pos = w + (f * 0.27f + s * ToeAcross[i]) * len;
				float t0 = 0.73f;
				for (int b = 0; b < ToeBones[i].Length; b++)
				{
					float boneLen = ToeBones[i][b] * len;
					SkeletonBone(pos, dir, up, boneLen, b == 0 ? (i == 0 ? 2.2f : 1.6f) : i == 0 ? 3.2f : b * 0.3f + 3f, t0, t0 + 0.1f);
					pos += dir * (boneLen * 1.03f);
					t0 += 0.065f;
				}
			}
		}

		private void CoverLimb(Regrow g, GrahamVRNetworkPlayer p, Transform bone, float flesh, float heal, float size)
		{
			// Rebuilt from native code (token 0x06000CF9, RVA 0x2FF4914)
			if (!(bool)healMat)
			{
				healMat = Resources.Load<Material>("Gore/GoreRegrow");
			}
			if (!(bool)healMat) return;
			if (Time.time >= g.nextCover)
			{
				g.nextCover = Time.time + 1f;
				CoverSkins(g, p.transform);
				if (g.actor == GrahamVRBtmRoundManager.LocalActor && (bool)GrahamVRLocalPlayer.Root)
				{
					CoverSkins(g, GrahamVRLocalPlayer.Root.root);
				}
			}
			if (!LimbLine(bone, out Vector3 d1, out float len1, out Vector3 d2, out float len2)) return;
			Vector3 a = bone.position;
			Vector3 m = a + d1 * (len1 * flesh);
			Vector3 b = m + d2 * ((size * 0.22f + len2) * flesh);
			if (healBlock == null)
			{
				healBlock = new MaterialPropertyBlock();
			}
			healBlock.SetVector(RegrowA, a);
			healBlock.SetVector(RegrowM, m);
			healBlock.SetVector(RegrowB, new Vector4(b.x, b.y, b.z, Mathf.Max(flesh, 0.35f) * ((g.part > ArmR ? 0.16f : 0.17f) * size)));
			healBlock.SetFloat(RegrowHeal, heal);
			healBlock.SetFloat(RegrowDense, flesh * flesh);
			GrahamVRBtmGoreBody body = GrahamVRBtmGoreBody.Get(g.actor);
			foreach (KeyValuePair<Renderer, Renderer> skin in g.skins)
			{
				Renderer src = skin.Key;
				Renderer dst = skin.Value;
				if (!(bool)src || !(bool)dst) continue;
				bool show;
				if (!src.gameObject.activeInHierarchy)
				{
					show = false;
				}
				else if ((bool)body && body.Hides(src))
				{
					show = !src.name.Contains("_LOD");
				}
				else
				{
					show = src.enabled && src.isVisible;
				}
				if (dst.enabled != show)
				{
					dst.enabled = show;
				}
				if (show)
				{
					dst.SetPropertyBlock(healBlock);
				}
			}
		}

		private void CoverSkins(Regrow g, Transform root)
		{
			// Rebuilt from native code (token 0x06000CFA, RVA 0x2FF72A8)
			foreach (SkinnedMeshRenderer src in root.GetComponentsInChildren<SkinnedMeshRenderer>(false))
			{
				if (!(bool)src.sharedMesh) continue;
				if ((bool)src.GetComponent<BtmBloodOverlay>()) continue;
				if ((bool)src.GetComponentInParent<Canvas>()) continue;
				bool covered = false;
				foreach (KeyValuePair<Renderer, Renderer> skin in g.skins)
				{
					if (skin.Key == src)
					{
						covered = true;
						break;
					}
				}
				if (covered) continue;
				GameObject go = new GameObject("Regrow") { layer = src.gameObject.layer };
				go.transform.SetParent(src.transform, false);
				go.AddComponent<BtmBloodOverlay>();
				SkinnedMeshRenderer dst = go.AddComponent<SkinnedMeshRenderer>();
				dst.sharedMesh = src.sharedMesh;
				dst.bones = src.bones;
				dst.rootBone = src.rootBone;
				dst.localBounds = src.localBounds;
				dst.updateWhenOffscreen = src.updateWhenOffscreen;
				dst.quality = src.quality;
				Material[] mats = new Material[Mathf.Max(src.sharedMesh.subMeshCount, 1)];
				for (int i = 0; i < mats.Length; i++)
				{
					mats[i] = healMat;
				}
				dst.sharedMaterials = mats;
				dst.shadowCastingMode = ShadowCastingMode.Off;
				dst.receiveShadows = false;
				g.skins.Add(new KeyValuePair<Renderer, Renderer>(src, dst));
			}
		}

		private static Transform Longest(Transform t)
		{
			// Rebuilt from native code (token 0x06000CFB, RVA 0x2FF56A0)
			float bestSq = 1e-6f;
			Transform best = null;
			foreach (Transform child in t)
			{
				float sq = child.localPosition.sqrMagnitude;
				if (sq > bestSq && child.childCount > 0)
				{
					bestSq = sq;
					best = child;
				}
			}
			if ((bool)best) return best;
			foreach (Transform child in t)
			{
				float sq = child.localPosition.sqrMagnitude;
				if (sq > bestSq)
				{
					bestSq = sq;
					best = child;
				}
			}
			return best;
		}

		private static Transform MakeBone(string name)
		{
			// Rebuilt from native code (token 0x06000CFC, RVA 0x2FF6BCC)
			GameObject go = new GameObject(name);
			if (!(bool)healBoneMat)
			{
				healBoneMat = Resources.Load<Material>("Gore/GoreRegrowBone");
			}
			GrahamVRGoreAssets a = GrahamVRGoreFX.A;
			go.AddComponent<MeshFilter>().sharedMesh = BoneMesh();
			MeshRenderer mr = go.AddComponent<MeshRenderer>();
			mr.sharedMaterial = (bool)healBoneMat ? healBoneMat : a == null ? null : (bool)a.bone ? a.bone : a.spineMaterial;
			mr.shadowCastingMode = ShadowCastingMode.Off;
			return go.transform;
		}

		private void PoseBone(Transform seg, Vector3 from, Vector3 dir, Vector3 front, float length, float full, float thick)
		{
			// Rebuilt from native code (token 0x06000CFD, RVA 0x2FF6E80)
			if (!(bool)seg) return;
			if (!((full > 1e-04f && length > 0.004f) == seg.gameObject.activeSelf)) {
				seg.gameObject.SetActive(full > 1e-04f && length > 0.004f);
			}
			if (!(full > 1e-04f && length > 0.004f)) return;
			var local = ((((length / full) < 0 ? 0 : (length / full > 1f ? 1f : length / full)) / 0.36f) > 1f ? 1f : ((length / full) < 0 ? 0 : (length / full > 1f ? 1f : length / full)) / 0.36f) * full;
			float num;
			float num2;
			float num3;
			if (!((dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y) < Mathf.Epsilon ? front.x : front.x - dir.x * (dir.z * front.z + (dir.x * front.x + dir.y * front.y)) / (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y))) * (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y) < Mathf.Epsilon ? front.x : front.x - dir.x * (dir.z * front.z + (dir.x * front.x + dir.y * front.y)) / (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y))) + (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y) < Mathf.Epsilon ? front.y : front.y - dir.y * (dir.z * front.z + (dir.x * front.x + dir.y * front.y)) / (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y))) * (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y) < Mathf.Epsilon ? front.y : front.y - dir.y * (dir.z * front.z + (dir.x * front.x + dir.y * front.y)) / (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y))) + (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y) < Mathf.Epsilon ? front.z : front.z - dir.z * (dir.z * front.z + (dir.x * front.x + dir.y * front.y)) / (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y))) * (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y) < Mathf.Epsilon ? front.z : front.z - dir.z * (dir.z * front.z + (dir.x * front.x + dir.y * front.y)) / (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y))) < 1e-06f)) {
				num = (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y) < Mathf.Epsilon ? front.x : front.x - dir.x * (dir.z * front.z + (dir.x * front.x + dir.y * front.y)) / (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y)));
				num2 = (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y) < Mathf.Epsilon ? front.y : front.y - dir.y * (dir.z * front.z + (dir.x * front.x + dir.y * front.y)) / (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y)));
				num3 = (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y) < Mathf.Epsilon ? front.z : front.z - dir.z * (dir.z * front.z + (dir.x * front.x + dir.y * front.y)) / (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y)));
			} else {
				var local2 = dir.x * (dir.z * Vector3.right.z + (dir.x * Vector3.right.x + dir.y * Vector3.right.y)) / (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y));
				var local3 = dir.y * (dir.z * Vector3.right.z + (dir.x * Vector3.right.x + dir.y * Vector3.right.y)) / (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y));
				var local4 = dir.z * (dir.z * Vector3.right.z + (dir.x * Vector3.right.x + dir.y * Vector3.right.y)) / (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y));
				num = (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y) < Mathf.Epsilon ? Vector3.right.x : Vector3.right.x - local2);
				num2 = (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y) < Mathf.Epsilon ? Vector3.right.y : Vector3.right.y - local3);
				num3 = (dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y) < Mathf.Epsilon ? Vector3.right.z : Vector3.right.z - local4);
			}
			seg.SetPositionAndRotation(from, Quaternion.LookRotation(new Vector3(num, num2, num3), dir));
			seg.localScale = new Vector3(local * thick, local, local * thick);
			if (boneBlock == null) {
				boneBlock = new MaterialPropertyBlock();
			}
			boneBlock.SetFloat(GrahamVRBtmDismember.BoneGrown, System.Math.Max(((length / full) < 0 ? 0 : (length / full > 1f ? 1f : length / full)), 0.36f));
			seg.GetComponent<MeshRenderer>().SetPropertyBlock(boneBlock);
		}

		internal static Mesh BoneMesh()
		{
			// Rebuilt from native code (token 0x06000CFE, RVA 0x2FF7904)
			if (!(bool)boneMesh)
			{
				Vector3[] verts = new Vector3[57 * 21];
				Vector2[] uvs = new Vector2[verts.Length];
				int[] tris = new int[56 * 20 * 6];
				for (int i = 0; i <= 56; i++)
				{
					float v = i / 56f;
					float k = (v - 0.07f) / 0.055f;
					float knob = Mathf.Exp(-(k * k));
					float end = Mathf.Clamp01((1f - v) / 0.06f);
					float mid = Mathf.Abs(v - 0.5f) * 2f;
					float b = (v - 0.05f) / 0.07f;
					float bulb = Mathf.Exp(-(b * b));
					float bow = Mathf.Sin(v * Mathf.PI);
					float head = Mathf.InverseLerp(0.74f, 0.95f, v);
					float shaft = Mathf.InverseLerp(0.66f, 0.93f, v);
					float bottom = 1f - Mathf.Clamp01(v / 0.06f);
					float top = 1f - end;
					float radius = (0.044f + mid * mid * 0.012f + knob * 0.075f + shaft * shaft * 0.042f) * (Mathf.Sqrt(1f - bottom * bottom) * Mathf.Sqrt(1f - top * top));
					for (int j = 0; j <= 20; j++)
					{
						float u = j / 20f;
						float a = u * Mathf.PI * 2f;
						float sin = Mathf.Sin(a);
						float cos = Mathf.Cos(a);
						float wobble = 1f + (1f - bulb) * ((1f - head) * (Mathf.Cos(a * 3f) * 0.07f));
						float x = bow * 0.012f + bulb * 0.045f + (1f + head * 0.16f * Mathf.Pow(Mathf.Abs(cos), 3f)) * ((1f + head * 0.32f) * (radius * cos * wobble));
						float y = v - end * ((1f - end) * (head * 0.022f * Mathf.Pow(Mathf.Abs(sin), 4f)));
						float z = (1f - head * 0.12f) * ((1f - head * 0.32f * Mathf.Pow(Mathf.Abs(sin), 6f)) * (radius * sin * wobble)) - bow * 0.008f;
						verts[i * 21 + j] = new Vector3(x, y, z);
						uvs[i * 21 + j] = new Vector2(u, v);
					}
				}
				int t = 0;
				for (int i = 0; i < 56; i++)
				{
					for (int j = 0; j < 20; j++)
					{
						int a = i * 21 + j;
						int c = a + 21;
						tris[t++] = a;
						tris[t++] = a + 1;
						tris[t++] = c;
						tris[t++] = a + 1;
						tris[t++] = c + 1;
						tris[t++] = c;
					}
				}
				boneMesh = new Mesh { name = "Regrowing Bone" };
				boneMesh.vertices = verts;
				boneMesh.uv = uvs;
				boneMesh.triangles = tris;
				boneMesh.RecalculateNormals();
				Vector3[] normals = boneMesh.normals;
				for (int i = 0; i < verts.Length; i += 21)
				{
					Vector3 n = (normals[i] + normals[i + 20]).normalized;
					normals[i] = n;
					normals[i + 20] = n;
				}
				boneMesh.normals = normals;
				boneMesh.bounds = new Bounds(new Vector3(0f, 0.5f, 0f), new Vector3(0.6f, 1.1f, 0.6f));
			}
			return boneMesh;
		}

		private static void KillBones(Regrow g)
		{
			// Rebuilt from native code (token 0x06000CFF, RVA 0x2FF065C)
			foreach (Transform seg in g.segs)
			{
				if ((bool)seg)
				{
					Destroy(seg.gameObject);
				}
			}
			g.segs.Clear();
			foreach (KeyValuePair<Renderer, Renderer> skin in g.skins)
			{
				if ((bool)skin.Value)
				{
					Destroy(skin.Value.gameObject);
				}
			}
			g.skins.Clear();
		}

		private void FinishRegrow(Regrow g, Transform bone)
		{
			// Rebuilt from native code (token 0x06000D00, RVA 0x2FF31F8)
			KillBones(g);
			int bit = 1 << g.part;
			int mask = MaskOf(g.actor) & ~bit;
			if (mask == 0)
			{
				torn.Remove(g.actor);
			}
			else
			{
				torn[g.actor] = mask;
			}
			if (confirmed.ContainsKey(g.actor))
			{
				confirmed[g.actor] = ConfirmedMask(g.actor) & ~bit;
			}
			for (int i = stumps.Count - 1; i >= 0; i--)
			{
				if (stumps[i].actor != g.actor || stumps[i].part != g.part) continue;
				if ((bool)stumps[i].go)
				{
					Destroy(stumps[i].go);
				}
				stumps.RemoveAt(i);
			}
			stumped.Remove((g.actor, g.part));
			GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
			GrahamVRNetworkPlayer p = manager == null ? null : manager.GetPlayerByActorId(g.actor);
			if ((bool)p)
			{
				ShowPart(p.transform, g.part);
			}
			if (g.actor == GrahamVRBtmRoundManager.LocalActor)
			{
				if ((bool)GrahamVRLocalPlayer.Root)
				{
					ShowPart(GrahamVRLocalPlayer.Root.root, g.part);
				}
				RestoreLocal();
				for (int part = ArmL; part <= ArmR; part++)
				{
					if (((mask >> part) & 1) != 0)
					{
						OnLocalLimbLost(part);
					}
				}
			}
			GrahamVRGoreAssets a = GrahamVRGoreFX.A;
			if ((bool)bone && a != null)
			{
				GrahamVRGoreFX.Sound(a.squelch, bone.position, 0.8f);
			}
			try
			{
				Regrown?.Invoke(g.actor, g.part);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		private static void ShowPart(Transform root, int part)
		{
			// Rebuilt from native code (token 0x06000D01, RVA 0x2FF8194)
			foreach (Transform t in Bones(root, part))
			{
				if (!realScale.TryGetValue(t, out Vector3 scale)) continue;
				t.localScale = scale;
				realScale.Remove(t);
			}
		}

		public GrahamVRBtmDismember()
		{
			// Rebuilt from native code (token 0x06000D02, RVA 0x2FF83CC)
			lethalDamage = 3;
			torn = new Dictionary<int, int>();
			stumped = new HashSet<System.ValueTuple<int, int>>();
			doomed = new HashSet<int>();
			confirmed = new Dictionary<int, int>();
			maxPieces = 8; pieceLifetime = 30f;
			pieces = new List<Piece>();
			stumps = new List<System.ValueTuple<int, int, GameObject>>();
			selfTouch = new Dictionary<int, int>();
			regrows = new List<Regrow>();
		}

		static GrahamVRBtmDismember()
		{
			// Rebuilt from native code (token 0x06000D03, RVA 0x2FF8644)
			GrahamVRBtmDismember.PartNames = new string[] { "left arm", "right arm", "left leg", "right leg", "head", "torso" };
			var array2 = new string[][] { new string[] { "uparm.L", "upperarm.L", "UpperArm.L", "LeftArm", "mixamorig:LeftArm" }, new string[] { "uparm.R", "upperarm.R", "UpperArm.R", "RightArm", "mixamorig:RightArm" }, new string[] { "thigh.L", "Thigh.L", "upperleg.L", "LeftUpLeg", "mixamorig:LeftUpLeg" }, new string[] { "thigh.R", "Thigh.R", "upperleg.R", "RightUpLeg", "mixamorig:RightUpLeg" }, new string[] { "Bone.004", "neck", "Neck", "mixamorig:Neck" } };
			GrahamVRBtmDismember.BoneNames = array2;
			GrahamVRBtmDismember.realScale = new Dictionary<Transform, Vector3>();
			GrahamVRBtmDismember.boneCache = new Dictionary<Transform, List<Transform>[]>();
			GrahamVRBtmDismember.RegrowA = Shader.PropertyToID("_RegrowA");
			GrahamVRBtmDismember.RegrowM = Shader.PropertyToID("_RegrowM");
			GrahamVRBtmDismember.RegrowB = Shader.PropertyToID("_RegrowB");
			GrahamVRBtmDismember.RegrowHeal = Shader.PropertyToID("_RegrowHeal");
			GrahamVRBtmDismember.RegrowDense = Shader.PropertyToID("_RegrowDense");
			GrahamVRBtmDismember.BoneGrown = Shader.PropertyToID("_BoneGrown");
			GrahamVRBtmDismember.FingerAcross = new float[] { 0.21f, 0.12f, 0.03f, -0.07f, -0.16f };
			GrahamVRBtmDismember.FingerFan = new float[] { 40f, 9f, 2f, -6f, -15f };
			var array10 = new float[][] { new float[] { 0.2f, 0.16f, 0.12f }, new float[] { 0.33f, 0.2f, 0.12f, 0.09f }, new float[] { 0.32f, 0.22f, 0.14f, 0.09f }, new float[] { 0.29f, 0.2f, 0.13f, 0.09f }, new float[] { 0.26f, 0.15f, 0.09f, 0.08f } };
			GrahamVRBtmDismember.FingerBones = array10;
			GrahamVRBtmDismember.ToeAcross = new float[] { 0.13f, 0.065f, 0f, -0.065f, -0.13f };
			GrahamVRBtmDismember.ToeFan = new float[] { 5f, 2.5f, 0f, -4f, -8f };
			var array18 = new float[][] { new float[] { 0.34f, 0.15f, 0.11f }, new float[] { 0.36f, 0.1f, 0.07f, 0.05f }, new float[] { 0.35f, 0.1f, 0.07f, 0.05f }, new float[] { 0.33f, 0.09f, 0.06f, 0.05f }, new float[] { 0.31f, 0.08f, 0.055f, 0.045f } };
			GrahamVRBtmDismember.ToeBones = array18;
		}
	}
}
