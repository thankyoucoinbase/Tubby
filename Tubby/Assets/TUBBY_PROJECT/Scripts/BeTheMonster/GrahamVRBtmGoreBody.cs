using System.Collections.Generic;
using GrahamVR.Networking;
using RootMotion.FinalIK;
using UnityEngine;

namespace GrahamVR.BTM
{
	[DefaultExecutionOrder(31000)]
	public class GrahamVRBtmGoreBody : MonoBehaviour
	{
		private class Fist
		{
			public int monster;

			public bool left;

			public Transform hand;

			public Rigidbody rb;

			public ConfigurableJoint joint;
		}

		private class Freed
		{
			public GrahamVRGoreRagdoll.Limb limb;

			public Transform parent;

			public float back;

			public Freed()
			{
				// Rebuilt from native code (token 0x06000D8C, RVA 0x30053E0)
				back = -1f;
			}
		}

		private class Tug
		{
			public GrahamVRGoreRagdoll.Limb limb;

			public Transform hand;

			public Rigidbody grabbed;

			public Vector3 grabLocal;

			public bool holding;

			public float amount;

			public float taught;

			public Vector3 dir;

			public Quaternion turn;

			public Tug()
			{
				// Rebuilt from native code (token 0x06000D8D, RVA 0x3005D44)
				turn = Quaternion.identity;
			}
		}

		public static readonly Dictionary<int, GrahamVRBtmGoreBody> Worn;

		private static GameObject prefab;

		private static readonly List<GrahamVRBtmGoreBody> fallen;

		private GrahamVRNetworkPlayer player;

		private VRIK ik;

		private Transform goreBone;

		private Transform srcBone;

		private Transform srcHead;

		private readonly List<KeyValuePair<Transform, Transform>> pairs;

		private readonly Dictionary<Transform, Transform> srcOf;

		private readonly HashSet<Transform> loose;

		private SkinnedMeshRenderer[] playerSkins;

		private readonly List<Renderer> hidden;

		private Vector3 lastPelvis;

		private Vector3 pelvisVel;

		private bool goreShown;

		private readonly List<Renderer> goreRenderers;

		private float concealAt;

		private Transform shoulderL;

		private Transform shoulderR;

		private Transform upArmL;

		private Transform upArmR;

		private Transform srcUpArmL;

		private Transform srcUpArmR;

		private Quaternion shoulderRestL;

		private Quaternion shoulderRestR;

		private readonly List<Fist> fists;

		private readonly List<Freed> freed;

		private float deadUntil;

		private Vector3 deadAt;

		private readonly List<Tug> tugs;

		public float maxArmTurn;

		public float maxLegTurn;

		public float maxHeadTurn;

		public int Actor { get; private set; }

		public GrahamVRGoreRagdoll Rag { get; private set; }

		public bool Dead { get; private set; }

		public GrahamVRNetworkPlayer Player
		{
			get
			{
				// Rebuilt from native code (token 0x06000D57, RVA 0x3000368)
				return player;
			}
		}

		public bool IsDummy { get; private set; }

		public Transform DummyPose
		{
			get
			{
				// Rebuilt from native code (token 0x06000D62, RVA 0x3003310)
				if (!IsDummy) {
					return null;
				}
				return srcBone;
			}
		}

		public bool GoreShown
		{
			get
			{
				// Rebuilt from native code (token 0x06000D6A, RVA 0x300484C)
				return goreShown;
			}
		}

		public static GrahamVRBtmGoreBody Fallen(int actor)
		{
			// Rebuilt from native code (token 0x06000D4F, RVA 0x2FFFF64)
			foreach (GrahamVRBtmGoreBody b in fallen) {
				if (b && b.Actor == actor) {
					return b;
				}
			}
			return null;
		}

		public static void RemoveFallen()
		{
			// Rebuilt from native code (token 0x06000D50, RVA 0x3000114)
			var grahamVRBtmGoreBodyArray = GrahamVRBtmGoreBody.fallen.ToArray();
			if (!(grahamVRBtmGoreBodyArray.Length < 1)) {
				var local2 = 0;
				var num = grahamVRBtmGoreBodyArray.Length & 0xFFFFFFFF;
				while (true) {
					var grahamVRBtmGoreBody = grahamVRBtmGoreBodyArray[local2];
					if (!(!((bool)grahamVRBtmGoreBody) || grahamVRBtmGoreBody.IsDummy)) {
						Object.Destroy(grahamVRBtmGoreBody.gameObject);
					}
					if (local2 + 1 < (int)grahamVRBtmGoreBodyArray.Length) {
						local2++;
						num = grahamVRBtmGoreBodyArray.Length;
						continue;
					}
					break;
				}
			}
			var fallen2 = GrahamVRBtmGoreBody.fallen;
			fallen2.RemoveAll(b => {
				bool flag = default;
				if (!(bool)b) {
					flag = true;
				} else {
					flag = b.IsDummy == false;
				}
				return flag;
			});
		}

		public bool Hides(Renderer r)
		{
			// Rebuilt from native code (token 0x06000D5A, RVA 0x3000380)
			return hidden.Contains(r);
		}

		public static GrahamVRBtmGoreBody Get(int actor)
		{
			// Rebuilt from native code (token 0x06000D5B, RVA 0x2FF9A74)
			GrahamVRBtmGoreBody grahamVRBtmGoreBody;
			GrahamVRBtmGoreBody grahamVRBtmGoreBody2 = default;
			if (!GrahamVRBtmGoreBody.Worn.TryGetValue(actor, out grahamVRBtmGoreBody2)) {
				grahamVRBtmGoreBody = null;
			} else if (!(bool)grahamVRBtmGoreBody2) {
				grahamVRBtmGoreBody = null;
			} else {
				grahamVRBtmGoreBody = (!grahamVRBtmGoreBody2.Dead ? grahamVRBtmGoreBody2 : null);
			}
			return grahamVRBtmGoreBody;
		}

		public static GrahamVRBtmGoreBody Wear(GrahamVRNetworkPlayer p, int actor)
		{
			// Rebuilt from native code (token 0x06000D5C, RVA 0x30003D8)
			GrahamVRBtmGoreBody grahamVRBtmGoreBody;
			var num = actor;
			if (!(bool)p) {
				grahamVRBtmGoreBody = null;
				return grahamVRBtmGoreBody;
			}
			var grahamVRBtmGoreBody2 = GrahamVRBtmGoreBody.Get(actor);
			if ((bool)grahamVRBtmGoreBody2) {
				if (grahamVRBtmGoreBody2.player == p) {
					grahamVRBtmGoreBody = grahamVRBtmGoreBody2;
					return grahamVRBtmGoreBody;
				}
			}
			if ((bool)grahamVRBtmGoreBody2) {
				grahamVRBtmGoreBody2.Remove();
			}
			var activeIk = GrahamVRBtmMonsterAvatars.FindActiveIk(p.transform);
			if (!(bool)activeIk) {
				grahamVRBtmGoreBody = null;
				return grahamVRBtmGoreBody;
			}
			var transform = GrahamVRBtmGoreBody.Find(activeIk.transform, "Bone");
			if (!(bool)transform) {
				grahamVRBtmGoreBody = null;
				return grahamVRBtmGoreBody;
			}
			if (!(bool)transform.parent) {
				grahamVRBtmGoreBody = null;
				return grahamVRBtmGoreBody;
			}
			if ((bool)GrahamVRBtmGoreBody.prefab) {
			} else {
				GrahamVRBtmGoreBody.prefab = UnityEngine.Resources.Load<GameObject>("Gore/GoreTubby");
			}
			if (!(bool)GrahamVRBtmGoreBody.prefab) {
				grahamVRBtmGoreBody = null;
				return grahamVRBtmGoreBody;
			}
			var spawned = Instantiate(GrahamVRBtmGoreBody.prefab, activeIk.transform.position, activeIk.transform.rotation);
			spawned.name = "BTM Gore Body " + num.ToString();
			var grahamVRGoreRagdoll = spawned.GetComponent<GrahamVRGoreRagdoll>();
			if (!(bool)grahamVRGoreRagdoll) {
				Object.Destroy(spawned);
				grahamVRBtmGoreBody = null;
				return grahamVRBtmGoreBody;
			}
			if (GrahamVRGoreFX.A == null) {
				if ((bool)grahamVRGoreRagdoll.assets) {
					GrahamVRGoreFX.A = grahamVRGoreRagdoll.assets;
				}
			}
			var grahamVRBtmGoreBody3 = spawned.AddComponent<GrahamVRBtmGoreBody>();
			grahamVRBtmGoreBody3.Init(p, activeIk, num, grahamVRGoreRagdoll, transform);
			GrahamVRBtmGoreBody.Worn[num] = grahamVRBtmGoreBody3;
			grahamVRBtmGoreBody = grahamVRBtmGoreBody3;
			return grahamVRBtmGoreBody;
		}

		private void Init(GrahamVRNetworkPlayer p, VRIK ik, int actor, GrahamVRGoreRagdoll rag, Transform src)
		{
			// Rebuilt from native code (token 0x06000D5D, RVA 0x3000CB8)
			player = p;
			this.ik = ik;
			Actor = actor;
			Rag = rag;
			srcBone = src;
			rag.goreSeed = actor;
			srcHead = Find(ik.transform, "Bone.005");
			rag.blockAutoSever = true;
			rag.ExtraHeld = HeldByFist;
			rag.maxStretch = 0.09f;
			rag.stretchSpring = 3800f;
			Vector3 lossy = src.parent.lossyScale;
			float armature = prefab.transform.Find("Model/Armature") ? prefab.transform.Find("Model/Armature").lossyScale.y : 1f;
			transform.localScale = lossy.y / Mathf.Max(armature, 0.0001f) * prefab.transform.localScale;
			if (TryColour(p, out Color colour)) {
				rag.Paint(colour);
			}
			foreach (GrahamVRGrabData grab in GetComponentsInChildren<GrahamVRGrabData>(true)) {
				Object.Destroy(grab);
			}
			foreach (Rigidbody body in GetComponentsInChildren<Rigidbody>(true)) {
				body.isKinematic = true;
				body.detectCollisions = false;
				body.interpolation = RigidbodyInterpolation.None;
			}
			foreach (SkinnedMeshRenderer skin in GetComponentsInChildren<SkinnedMeshRenderer>(true)) {
				skin.updateWhenOffscreen = true;
			}
			Dictionary<string, Transform> byName = new Dictionary<string, Transform>();
			foreach (Transform t in ik.transform.GetComponentsInChildren<Transform>(true)) {
				if (!byName.ContainsKey(t.name)) {
					byName[t.name] = t;
				}
			}
			goreBone = Find(transform, "Bone");
			if (goreBone) {
				foreach (Transform t in goreBone.GetComponentsInChildren<Transform>(true)) {
					if (byName.TryGetValue(t.name, out Transform s)) {
						pairs.Add(new KeyValuePair<Transform, Transform>(t, s));
						srcOf[t] = s;
					}
				}
			}
			ReStump(rag.armL, "shouder.L");
			ReStump(rag.armR, "shouder.R");
			ReStump(rag.head, "Bone.004");
			playerSkins = p.GetComponentsInChildren<SkinnedMeshRenderer>(true);
			IgnorePlayers(GetComponentsInChildren<Collider>(true));
			CacheShoulders();
			ConcealGore();
			Follow();
			lastPelvis = (goreBone ? goreBone : transform).position;
		}

		public static GrahamVRBtmGoreBody SpawnDummy(int actor, Vector3 pos, Quaternion rot, float scale, Color colour)
		{
			// Rebuilt from native code (token 0x06000D5E, RVA 0x3002468)
			var num = actor;
			if ((bool)GrahamVRBtmGoreBody.prefab) {
			} else {
				GrahamVRBtmGoreBody.prefab = UnityEngine.Resources.Load<GameObject>("Gore/GoreTubby");
			}
			GrahamVRBtmGoreBody grahamVRBtmGoreBody;
			if (!(bool)GrahamVRBtmGoreBody.prefab) {
				grahamVRBtmGoreBody = null;
				return grahamVRBtmGoreBody;
			}
			var grahamVRBtmGoreBody2 = GrahamVRBtmGoreBody.Get(actor);
			if ((bool)grahamVRBtmGoreBody2) {
				grahamVRBtmGoreBody2.Remove();
			}
			var spawned = Instantiate(GrahamVRBtmGoreBody.prefab, pos, rot);
			spawned.name = "BTM Test Dummy " + num.ToString();
			var grahamVRGoreRagdoll = spawned.GetComponent<GrahamVRGoreRagdoll>();
			if ((bool)grahamVRGoreRagdoll) {
				if (GrahamVRGoreFX.A == null) {
					if ((bool)grahamVRGoreRagdoll.assets) {
						GrahamVRGoreFX.A = grahamVRGoreRagdoll.assets;
					}
				}
				var grahamVRBtmGoreBody3 = spawned.AddComponent<GrahamVRBtmGoreBody>();
				if (grahamVRBtmGoreBody3.InitDummy(num, grahamVRGoreRagdoll, scale, colour)) {
					GrahamVRBtmGoreBody.Worn[num] = grahamVRBtmGoreBody3;
					grahamVRBtmGoreBody = grahamVRBtmGoreBody3;
					return grahamVRBtmGoreBody;
				}
			}
			Object.Destroy(spawned);
			grahamVRBtmGoreBody = null;
			return grahamVRBtmGoreBody;
		}

		private bool InitDummy(int actor, GrahamVRGoreRagdoll rag, float scale, Color colour)
		{
			// Rebuilt from native code (token 0x06000D5F, RVA 0x300288C)
			Rag = rag;
			IsDummy = true;
			Actor = actor;
			rag.goreSeed = actor;
			rag.blockAutoSever = true;
			rag.ExtraHeld = new System.Func<Rigidbody[], bool>(HeldByFist);
			rag.maxStretch = 0.09f; rag.stretchSpring = 3800f;
			var localScale = GrahamVRBtmGoreBody.prefab.transform.localScale;
			this.transform.localScale = new Vector3(localScale.x * scale, localScale.y * scale, localScale.z * scale);
			rag.Paint(colour);
			var componentsInChildren = GetComponentsInChildren<GrahamVRGrabData>(true);
			if (!(componentsInChildren.Length < 1)) {
				var local = 0;
				var num = componentsInChildren.Length & 0xFFFFFFFF;
				while (true) {
					Object.Destroy(componentsInChildren[local]);
					if (local + 1 < (int)componentsInChildren.Length) {
						local = local + 1; num = componentsInChildren.Length;
						continue;
					}
					break;
				}
			}
			var componentsInChildren2 = GetComponentsInChildren<Rigidbody>(true);
			foreach (var rigidbody in componentsInChildren2) {
				rigidbody.isKinematic = true;
				rigidbody.detectCollisions = false;
				rigidbody.interpolation = RigidbodyInterpolation.None;
			}
			var componentsInChildren3 = GetComponentsInChildren<SkinnedMeshRenderer>(true);
			for (int local3 = 0; local3 < componentsInChildren3.Length; local3++) {
				componentsInChildren3[local3].updateWhenOffscreen = true;
			}
			goreBone = GrahamVRBtmGoreBody.Find(this.transform, "Bone");
			var flag = (bool)goreBone;
			if (flag) {
				srcBone = Mirror(goreBone, null);
				srcBone.name = this.name + " Pose";
				GrahamVRBtmGoreBody.IgnorePlayers(GetComponentsInChildren<Collider>(true));
				Follow();
				var position = goreBone.position;
				lastPelvis = position;
			}
			return flag;
		}

		private Transform Mirror(Transform t, Transform parent)
		{
			// Rebuilt from native code (token 0x06000D60, RVA 0x3002D08)
			Transform m = new GameObject(parent ? "p" : t.name).transform;
			if (parent) {
				m.SetParent(parent, false);
				m.localPosition = t.localPosition;
				m.localRotation = t.localRotation;
				m.localScale = t.localScale;
			} else {
				m.SetPositionAndRotation(t.position, t.rotation);
			}
			pairs.Add(new KeyValuePair<Transform, Transform>(t, m));
			srcOf[t] = m;
			foreach (Transform child in t) {
				if (IsBone(child)) {
					Mirror(child, m);
				}
			}
			return m;
		}

		private static bool IsBone(Transform t)
		{
			// Rebuilt from native code (token 0x06000D61, RVA 0x3003268)
			bool flag;
			if (!t.name.StartsWith("Stump")) {
				flag = !t.name.StartsWith("End_");
			} else {
				flag = false;
			}
			return flag;
		}

		private void ReStump(GrahamVRGoreRagdoll.Limb l, string bone)
		{
			// Rebuilt from native code (token 0x06000D63, RVA 0x3001778)
			var transform = GrahamVRBtmGoreBody.Find(this.transform, bone);
			if (l == null) return;
			if (!(bool)l.stump) return;
			if (!(bool)transform) return;
			l.stump.SetParent(transform, true);
		}

		private static void IgnorePlayers(Collider[] cols)
		{
			// Rebuilt from native code (token 0x06000D64, RVA 0x3001880)
			int num = default;
			var list = new List<Collider>();
			if ((bool)GrahamVR.Company.GrahamVRLocalPlayer.Root) {
				list.AddRange(GrahamVR.Company.GrahamVRLocalPlayer.Root.root.GetComponentsInChildren<Collider>(true));
			}
			var objectsByType = Object.FindObjectsByType<GrahamVRNetworkPlayer>(FindObjectsSortMode.None);
			for (int local = 0; local < objectsByType.Length; local++) {
				list.AddRange(objectsByType[local].GetComponentsInChildren<Collider>(true));
			}
			if (cols.Length < 1) return;
			var local2 = 0;
			var num2 = cols.Length & 0xFFFFFFFF;
			while (true) {
				var collider = cols[local2];
				if (!(bool)collider) {
					num = local2;
				} else {
					var local3 = local2;
					foreach (var current in list) {
						if (!(bool)current) {
							continue;
						}
						if (current == collider) {
							continue;
						}
						Physics.IgnoreCollision(collider, current, true);
					}
					num = local3;
				}
				if (num + 1 < (int)cols.Length) {
					local2 = num + 1; num2 = cols.Length;
					continue;
				}
				break;
			}
		}

		private void HideOriginal()
		{
			// Rebuilt from native code (token 0x06000D65, RVA 0x3003328)
			var skinnedMeshRendererArray = playerSkins;
			if (skinnedMeshRendererArray.Length < 1) return;
			var local = 0;
			var num = skinnedMeshRendererArray.Length & 0xFFFFFFFF;
			while (true) {
				var skinnedMeshRenderer = skinnedMeshRendererArray[local];
				if (!(!((bool)skinnedMeshRenderer) || !skinnedMeshRenderer.enabled)) {
					skinnedMeshRenderer.enabled = false;
					if (!hidden.Contains(skinnedMeshRenderer)) {
						hidden.Add(skinnedMeshRenderer);
					}
				}
				if (local + 1 < (int)skinnedMeshRendererArray.Length) {
					local++;
					num = skinnedMeshRendererArray.Length;
					continue;
				}
				break;
			}
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000D66, RVA 0x30034AC)
			if (Dead) {
				if (hidden.Count == 0) {
					return;
				}
				if (player && player.Head && (player.Head.position - deadAt).sqrMagnitude <= 16f && Time.time <= deadUntil) {
					HideOriginal();
					return;
				}
				foreach (Renderer r in hidden) {
					if (r) {
						r.enabled = true;
					}
				}
				hidden.Clear();
				return;
			}
			if (!IsDummy) {
				if (!player || !ik || !srcBone || !player.isActiveAndEnabled) {
					Remove();
					return;
				}
				if (goreShown) {
					HideOriginal();
				}
				if (goreShown && concealAt < 0f && Untouched()) {
					concealAt = Time.time + 1.5f;
				} else if (!Untouched()) {
					concealAt = -1f;
				}
				if (concealAt > 0f && Time.time > concealAt) {
					ConcealGore();
				}
			} else if (!srcBone) {
				Remove();
				return;
			}
			if (!goreShown && !IsDummy && Untouched()) {
				return;
			}
			Follow();
			EaseBack();
			ApplyTugs();
			if (!goreBone || !(Time.deltaTime > 0f)) {
				return;
			}
			pelvisVel = Vector3.Lerp(pelvisVel, (goreBone.position - lastPelvis) / Time.deltaTime, 0.5f);
			lastPelvis = goreBone.position;
		}

		private void Follow()
		{
			// Rebuilt from native code (token 0x06000D67, RVA 0x3002208)
			for (int i = 0; i < pairs.Count; i++) {
				Transform gore = pairs[i].Key;
				Transform src = pairs[i].Value;
				if (!gore || !src || loose.Contains(gore)) {
					continue;
				}
				if (gore == goreBone) {
					gore.SetPositionAndRotation(src.position, src.rotation);
				} else {
					gore.localPosition = src.localPosition;
					gore.localRotation = src.localRotation;
				}
			}
			HoldShoulder(shoulderL, shoulderRestL, upArmL, srcUpArmL);
			HoldShoulder(shoulderR, shoulderRestR, upArmR, srcUpArmR);
		}

		private void HoldShoulder(Transform shoulder, Quaternion rest, Transform upArm, Transform srcUpArm)
		{
			// Rebuilt from native code (token 0x06000D68, RVA 0x30046D0)
			if (!(bool)shoulder) return;
			if (!(bool)upArm) return;
			if (!(bool)srcUpArm) return;
			if (loose.Contains(shoulder)) return;
			if (!loose.Contains(upArm)) {
				shoulder.localRotation = rest;
				upArm.rotation = srcUpArm.rotation;
			}
		}

		private void CacheShoulders()
		{
			// Rebuilt from native code (token 0x06000D69, RVA 0x3001C24)
			shoulderL = GrahamVRBtmGoreBody.Find(this.transform, "shouder.L");
			shoulderR = GrahamVRBtmGoreBody.Find(this.transform, "shouder.R");
			upArmL = GrahamVRBtmGoreBody.Find(this.transform, "uparm.L");
			upArmR = GrahamVRBtmGoreBody.Find(this.transform, "uparm.R");
			if ((bool)shoulderL) {
				shoulderRestL = shoulderL.localRotation;
			}
			if ((bool)shoulderR) {
				shoulderRestR = shoulderR.localRotation;
			}
			if ((bool)upArmL) {
				srcOf.TryGetValue(upArmL, out srcUpArmL);
			}
			if (!(bool)upArmR) return;
			srcOf.TryGetValue(upArmR, out srcUpArmR);
		}

		public void ShowGore()
		{
			// Rebuilt from native code (token 0x06000D6B, RVA 0x3004854)
			concealAt = -1f;
			if (goreShown) return;
			goreShown = true;
			if ((bool)Rag) {
				Rag.enabled = true;
			}
			foreach (var current in goreRenderers) {
				if (!(bool)current) {
					continue;
				}
				current.enabled = true;
			}
			var count = goreRenderers.Count;
			goreRenderers.Clear();
			if (!(count < 1)) {
			}
			Follow();
			if ((bool)goreBone) {
				lastPelvis = goreBone.position;
				pelvisVel = Vector3.zero;
			}
			HideOriginal();
		}

		private void ConcealGore()
		{
			// Rebuilt from native code (token 0x06000D6C, RVA 0x3001EB8)
			concealAt = -1f;
			if (!goreShown) return;
			if (IsDummy) return;
			if (Dead) return;
			goreShown = false;
			var count = goreRenderers.Count;
			goreRenderers.Clear();
			if (!(count < 1)) {
			}
			var componentsInChildren = GetComponentsInChildren<Renderer>(false);
			for (int local = 0; local < componentsInChildren.Length; local++) {
				var renderer = componentsInChildren[(int)local];
				if (renderer.enabled) {
					renderer.enabled = false;
					goreRenderers.Add(renderer);
				}
			}
			foreach (var current in hidden) {
				if (!(bool)current) {
					continue;
				}
				current.enabled = true;
			}
			var count2 = hidden.Count;
			hidden.Clear();
			if (!(count2 < 1)) {
			}
			if (!(bool)Rag) return;
			Rag.enabled = false;
		}

		public void ConcealIfUntouched()
		{
			// Rebuilt from native code (token 0x06000D6D, RVA 0x2FF9CCC)
			if (!goreShown) return;
			if (!Untouched()) return;
			ConcealGore();
		}

		private bool Untouched()
		{
			// Rebuilt from native code (token 0x06000D6E, RVA 0x30039B4)
			bool flag;
			if (!(Dead || fists.Count > 0 || tugs.Count > 0 || freed.Count > 0 || loose.Count > 0 || Rag.IsTorsoSplit)) {
				var local = 0;
				while (true) {
					var limb = LimbOf(local);
					if (limb == null || !limb.severed) {
						if (local + 1 != 5) {
							local++;
							continue;
						}
						flag = true;
						return flag;
					}
					break;
				}
			}
			flag = false;
			return flag;
		}

		private void EaseBack()
		{
			// Rebuilt from native code (token 0x06000D6F, RVA 0x3003AB0)
			var local = freed.Count - 1;
			if (freed.Count < 1) return;
			var local2 = local;
			int num;
			int num2;
			int num3;
			Transform transform = default;
			while (true) {
				var freed2 = freed[local2];
				if (freed2.back < 0) {
					num3 = local2;
				} else {
					var limb = freed2.limb;
					if (limb.severed) {
						num2 = local2;
						freed.RemoveAt(num2);
						num3 = num2;
					} else if (!(bool)limb.root) {
						num2 = local2;
						freed.RemoveAt(num2);
						num3 = num2;
					} else {
						var local3 = freed2.back + Time.deltaTime / 0.3f;
						freed2.back = local3;
						var local4 = ((local3 < 0 ? 0 : (local3 > 1f ? 1f : local3)) < 0 ? 0 : (local3 < 0 ? 0 : (local3 > 1f ? 1f : local3)));
						var componentsInChildren = limb.root.GetComponentsInChildren<Transform>(true);
						var local5 = local4 * (local4 * 3f) - local4 * (local4 * (local4 + local4)) + (1f - (local4 * (local4 * 3f) - local4 * (local4 * (local4 + local4)))) * 0;
						if (componentsInChildren.Length < 1) {
							num = local2;
						} else {
							var local6 = local2;
							var local7 = 0;
							var num4 = componentsInChildren.Length & 0xFFFFFFFF;
							while (true) {
								var transform2 = componentsInChildren[local7];
								if (srcOf.TryGetValue(transform2, out transform)) {
									var localPosition = transform2.localPosition;
									var localPosition2 = transform.localPosition;
									transform2.localPosition = new Vector3(localPosition.x + (local5 < 0 ? 0 : (local5 > 1f ? 1f : local5)) * (localPosition2.x - localPosition.x), localPosition.y + (local5 < 0 ? 0 : (local5 > 1f ? 1f : local5)) * (localPosition2.y - localPosition.y), localPosition.z + (local5 < 0 ? 0 : (local5 > 1f ? 1f : local5)) * (localPosition2.z - localPosition.z));
									transform2.localRotation = Quaternion.Slerp(transform2.localRotation, transform.localRotation, local5);
								}
								if (local7 + 1 < (int)componentsInChildren.Length) {
									local7++;
									num4 = componentsInChildren.Length;
									continue;
								}
								break;
							}
							num = local6;
						}
						if (!(freed2.back >= 1f)) {
							num3 = num;
						} else {
							var componentsInChildren2 = limb.root.GetComponentsInChildren<Transform>(true);
							if (componentsInChildren2.Length < 1) {
								num2 = num;
								freed.RemoveAt(num2);
								num3 = num2;
							} else {
								var local8 = num;
								var local9 = 0;
								var num5 = componentsInChildren2.Length & 0xFFFFFFFF;
								while (true) {
									loose.Remove(componentsInChildren2[local9]);
									if (local9 + 1 < (int)componentsInChildren2.Length) {
										local9++;
										num5 = componentsInChildren2.Length;
										continue;
									}
									break;
								}
								num2 = local8;
								freed.RemoveAt(num2);
								num3 = num2;
							}
						}
					}
				}
				if (num3 > 0) {
					local2 = num3 - 1;
					continue;
				}
				break;
			}
		}

		private void ApplyTugs()
		{
			// Rebuilt from native code (token 0x06000D70, RVA 0x3003E7C)
			float dt = Time.deltaTime;
			for (int i = tugs.Count - 1; i >= 0; i--) {
				Tug tug = tugs[i];
				GrahamVRGoreRagdoll.Limb limb = tug.limb;
				if (limb.severed || !limb.root || !tug.grabbed) {
					tugs.RemoveAt(i);
					continue;
				}
				Transform root = limb.root.transform;
				bool pulling = tug.holding && tug.hand && HeldByFist(limb.bodies);
				Quaternion want = Quaternion.identity;
				Vector3 wantDir = tug.dir;
				float rate = 7f;
				float wantAmount = 0f;
				if (pulling) {
					Vector3 from = tug.grabbed.transform.TransformPoint(tug.grabLocal) - root.position;
					Vector3 to = tug.hand.position - root.position;
					if (from.sqrMagnitude > 1e-06f && to.sqrMagnitude > 1e-06f) {
						Quaternion q = Quaternion.FromToRotation(from, to);
						float angle = Quaternion.Angle(q, Quaternion.identity);
						float max = limb == Rag.head ? maxHeadTurn : ((limb == Rag.legL || limb == Rag.legR) ? maxLegTurn : maxArmTurn);
						want = angle > max ? Quaternion.Slerp(Quaternion.identity, q, max / angle) : q;
					}
					Vector3 gap = tug.hand.position - (root.position + want * from);
					wantAmount = Mathf.Clamp(gap.magnitude * 0.6f, 0f, Rag.maxStretch);
					if (gap.sqrMagnitude > 1e-06f) {
						wantDir = gap.normalized;
					}
					rate = 16f;
				}
				float k = 1f - Mathf.Exp(-rate * dt);
				tug.turn = Quaternion.Slerp(tug.turn, want, k);
				tug.amount = Mathf.Lerp(tug.amount, wantAmount, k);
				tug.dir = Vector3.Slerp(tug.dir.sqrMagnitude > 0f ? tug.dir : wantDir, wantDir, k);
				root.rotation = tug.turn * root.rotation;
				root.position += tug.dir * tug.amount;
				if (pulling) {
					tug.taught = tug.amount > Rag.maxStretch * 0.85f ? tug.taught + dt : 0f;
				} else {
					tug.taught = 0f;
					if (tug.amount < 0.002f && Quaternion.Angle(tug.turn, Quaternion.identity) < 0.5f) {
						tugs.RemoveAt(i);
					}
				}
			}
		}

		private Tug TugOf(GrahamVRGoreRagdoll.Limb l)
		{
			// Rebuilt from native code (token 0x06000D71, RVA 0x3004DB8)
			foreach (Tug t in tugs) {
				if (t.limb == l) {
					return t;
				}
			}
			return null;
		}

		public GrahamVRGoreRagdoll.Limb LimbOf(int part)
		{
			// Rebuilt from native code (token 0x06000D72, RVA 0x3004AFC)
			GrahamVRGoreRagdoll.Limb armL;
			GrahamVRGoreRagdoll.Limb limb;
			if (part <= 1) {
				if (part == 0) {
					armL = Rag.armL;
				} else {
					if (part != 1) {
						limb = null;
						return limb;
					}
					armL = Rag.armR;
				}
			} else if (part == 2) {
				armL = Rag.legL;
			} else if (part == 3) {
				armL = Rag.legR;
			} else {
				if (part != 4) {
					limb = null;
					return limb;
				}
				armL = Rag.head;
			}
			limb = armL;
			return limb;
		}

		private void Free(GrahamVRGoreRagdoll.Limb l)
		{
			// Rebuilt from native code (token 0x06000D73, RVA 0x3004F04)
			if (l == null || !l.root || l.severed) {
				return;
			}
			foreach (Freed f in freed) {
				if (f.limb == l) {
					if (f.back >= 0f) {
						f.back = -1f;
						// TODO(recon): SetPhysics ignores its parent argument, so the binary drops it; the value passed here is inferred (token 0x06000D73)
						SetPhysics(l.root, f.parent);
					}
					return;
				}
			}
			Freed added = new Freed { limb = l, parent = l.root.transform.parent };
			freed.Add(added);
			foreach (Transform t in l.root.GetComponentsInChildren<Transform>(true)) {
				loose.Add(t);
			}
			SetPhysics(l.root, added.parent);
		}

		private void SetPhysics(Rigidbody root, Transform parent)
		{
			// Rebuilt from native code (token 0x06000D74, RVA 0x3005258)
			root.transform.SetParent(Rag.DebrisRoot, true);
			var componentsInChildren = root.GetComponentsInChildren<Rigidbody>(true);
			for (int local = 0; local < componentsInChildren.Length; local++) {
				var rigidbody = componentsInChildren[(int)local];
				rigidbody.isKinematic = false;
				rigidbody.detectCollisions = true;
				rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
				rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
				rigidbody.solverIterations = 30;
				rigidbody.solverVelocityIterations = 10;
				rigidbody.linearVelocity = pelvisVel;
				rigidbody.angularVelocity = Vector3.zero;
			}
		}

		private void Unfree(Freed f)
		{
			// Rebuilt from native code (token 0x06000D75, RVA 0x30053F0)
			var limb = f.limb;
			if (!(bool)limb.root) return;
			if (limb.severed) return;
			foreach (var rigidbody in limb.root.GetComponentsInChildren<Rigidbody>(true)) {
				rigidbody.isKinematic = true;
				rigidbody.detectCollisions = false;
				rigidbody.interpolation = RigidbodyInterpolation.None;
			}
			if ((bool)f.parent) {
				limb.root.transform.SetParent(f.parent, true);
			}
			f.back = 0f;
		}

		public void Grip(int monster, bool left, Transform hand, int part)
		{
			// Rebuilt from native code (token 0x06000D76, RVA 0x3005560)
			var limb2 = LimbOf(part);
			if (Dead) return;
			if (limb2 == null) return;
			if (!(bool)limb2.root) return;
			if (limb2.severed) return;
			if (!(bool)hand) return;
			ShowGore();
			var bodies = limb2.bodies;
			float num;
			Rigidbody rigidbody;
			Rigidbody rigidbody2;
			if (bodies.Length < 1) {
				rigidbody2 = null;
			} else {
				var num2 = float.MaxValue;
				Rigidbody rigidbody3 = null;
				var local = 0;
				var num3 = bodies.Length & 0xFFFFFFFF;
				while (true) {
					var rigidbody4 = bodies[local];
					if (!(bool)rigidbody4) {
						num = num2;
						rigidbody = rigidbody3;
					} else {
						var worldCenterOfMass = rigidbody4.worldCenterOfMass;
						var position = hand.position;
						var local2 = (worldCenterOfMass.z - position.z) * (worldCenterOfMass.z - position.z) + ((worldCenterOfMass.x - position.x) * (worldCenterOfMass.x - position.x) + (worldCenterOfMass.y - position.y) * (worldCenterOfMass.y - position.y));
						if (!(local2 < num2)) {
							num = num2;
							rigidbody = rigidbody3;
						} else {
							num = local2;
							rigidbody = rigidbody4;
						}
					}
					if (local + 1 < (int)bodies.Length) {
						num2 = num;
						rigidbody3 = rigidbody;
						local++;
						num3 = bodies.Length;
						continue;
					}
					break;
				}
				rigidbody2 = rigidbody;
			}
			if (!(bool)rigidbody2) return;
			Attach(monster, left, hand, rigidbody2);
			var tug2 = TugOf(limb2);
			Tug tug;
			if (tug2 != null) {
				tug = tug2;
			} else {
				var tug3 = new Tug { limb = limb2 };
				tugs.Add(tug3);
				tug = tug3;
			}
			tug.hand = hand;
			tug.grabbed = rigidbody2;
			tug.taught = 0f;
			tug.holding = true;
			var vector3 = rigidbody2.transform.InverseTransformPoint(hand.position);
			tug.grabLocal = vector3;
		}

		private void Attach(int monster, bool left, Transform hand, Rigidbody target)
		{
			// Rebuilt from native code (token 0x06000D77, RVA 0x300583C)
			ReleaseFist(monster, left, Vector3.zero, false);
			GameObject go = new GameObject("BTM Fist " + monster.ToString() + (left ? "L" : "R"));
			go.transform.SetPositionAndRotation(hand.position, hand.rotation);
			Rigidbody body = go.AddComponent<Rigidbody>();
			body.isKinematic = true;
			body.interpolation = RigidbodyInterpolation.None;
			ConfigurableJoint joint = go.AddComponent<ConfigurableJoint>();
			joint.autoConfigureConnectedAnchor = false;
			joint.anchor = Vector3.zero;
			joint.connectedBody = target;
			joint.connectedAnchor = target.transform.InverseTransformPoint(hand.position);
			joint.zMotion = ConfigurableJointMotion.Free;
			joint.yMotion = ConfigurableJointMotion.Free;
			joint.xMotion = ConfigurableJointMotion.Free;
			joint.angularZMotion = ConfigurableJointMotion.Free;
			joint.angularYMotion = ConfigurableJointMotion.Free;
			joint.angularXMotion = ConfigurableJointMotion.Free;
			JointDrive drive = new JointDrive { positionSpring = 3000f, positionDamper = 60f, maximumForce = 1200f };
			joint.zDrive = drive;
			joint.yDrive = drive;
			joint.xDrive = drive;
			joint.rotationDriveMode = RotationDriveMode.Slerp;
			joint.slerpDrive = new JointDrive { positionSpring = 40f, positionDamper = 3f, maximumForce = 200f };
			joint.enableCollision = false;
			fists.Add(new Fist { monster = monster, left = left, hand = hand, rb = body, joint = joint });
		}

		public void ReleaseFist(int monster, bool left, Vector3 velocity, bool fling = true)
		{
			// Rebuilt from native code (token 0x06000D78, RVA 0x3005D9C)
			var local = fists.Count - 1;
			if (fists.Count < 1) return;
			var local2 = local;
			Rigidbody connectedBody;
			float x;
			float y;
			float z;
			int num;
			while (true) {
				var fist = fists[local2];
				if (fist.monster != monster) {
					num = local2;
				} else if (fist.left != left) {
					num = local2;
				} else {
					if (!(bool)fist.joint) {
						connectedBody = null;
					} else {
						connectedBody = fist.joint.connectedBody;
					}
					if ((bool)fist.rb) {
						Object.Destroy(fist.rb.gameObject);
					}
					fists.RemoveAt(local2);
					if (!(!((bool)connectedBody) || !fling || !(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y) > 0.01f) || connectedBody.isKinematic)) {
						if (!(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y) > 196f)) {
							x = velocity.x;
							y = velocity.y;
							z = velocity.z;
						} else {
							x = velocity.x / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) * 14f;
							y = velocity.y / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) * 14f;
							z = velocity.z / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) * 14f;
						}
						connectedBody.linearVelocity = new Vector3(x, y, z);
					}
					if (Dead) {
						num = local2;
					} else if (!(bool)connectedBody) {
						num = local2;
					} else {
						var local3 = local2;
						foreach (var current in freed) {
							if (!(current.back < 0)) {
								continue;
							}
							if ((System.Array.IndexOf<Rigidbody>(current.limb.bodies, connectedBody) & (1L << 31)) != 0) {
								continue;
							}
							if (HeldByFist(current.limb.bodies)) {
								continue;
							}
							Unfree(current);
						}
						num = local3;
					}
				}
				if (num > 0) {
					local2 = num - 1;
					continue;
				}
				break;
			}
		}

		public void DropAllIn(Transform[] roots)
		{
			// Rebuilt from native code (token 0x06000D79, RVA 0x300622C)
			var local = fists.Count - 1;
			if (fists.Count < 1) return;
			var local2 = local;
			Rigidbody connectedBody;
			int num;
			while (true) {
				if (!(bool)fists[local2].joint) {
					connectedBody = null;
				} else {
					connectedBody = fists[local2].joint.connectedBody;
				}
				if (!(bool)connectedBody) {
					num = local2;
				} else if (roots.Length < 1) {
					num = local2;
				} else {
					var local3 = local2;
					var local4 = 0;
					var num2 = roots.Length & 0xFFFFFFFF;
					while (true) {
						var transform = roots[local4];
						if ((bool)transform) {
							if (connectedBody.transform.IsChildOf(transform)) {
								ReleaseFist(fists[local3].monster, (fists[local3].left != false), Vector3.zero, false);
								num = local3;
								break;
							}
						}
						if (local4 + 1 < (int)roots.Length) {
							local4++;
							num2 = roots.Length;
							continue;
						}
						num = local3;
						break;
					}
				}
				if (num > 0) {
					local2 = num - 1;
					continue;
				}
				break;
			}
		}

		public Rigidbody FistHolds(int monster, bool left)
		{
			// Rebuilt from native code (token 0x06000D7A, RVA 0x3006470)
			foreach (Fist f in fists) {
				if (f.monster == monster && f.left == left && f.joint) {
					return f.joint.connectedBody;
				}
			}
			return null;
		}

		public bool HasFist(int monster, bool left)
		{
			// Rebuilt from native code (token 0x06000D7B, RVA 0x2FF9B68)
			foreach (Fist f in fists) {
				if (f.monster == monster && f.left == left) {
					return true;
				}
			}
			return false;
		}

		private bool HeldByFist(Rigidbody[] bodies)
		{
			// Rebuilt from native code (token 0x06000D7C, RVA 0x3004B90)
			foreach (Fist f in fists) {
				if (f.joint && f.joint.connectedBody && System.Array.IndexOf(bodies, f.joint.connectedBody) >= 0) {
					return true;
				}
			}
			return false;
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x06000D7D, RVA 0x3006650)
			if (fists.Count < 1) return;
			var count = fists.Count;
			do {
				var fist = fists[count - 1];
				if (!((bool)fist.rb) || !(bool)fist.hand || !(bool)fist.joint || !(bool)fist.joint.connectedBody) {
					if ((bool)fist.rb) {
						Object.Destroy(fist.rb.gameObject);
					}
					fists.RemoveAt(count - 1);
				} else {
					fist.rb.MovePosition(fist.hand.position);
					fist.rb.MoveRotation(fist.hand.rotation);
				}
				count--;
			} while (count > 0);
		}

		public float StretchOf(int part)
		{
			// Rebuilt from native code (token 0x06000D7E, RVA 0x3006870)
			float num;
			var limb = LimbOf(part);
			if (limb == null) {
				num = 0;
			} else if (limb.severed) {
				num = 0;
			} else {
				var tug = TugOf(limb);
				if (tug == null) {
					num = 0;
				} else {
					num = ((tug.amount / (Rag.maxStretch < 0.01f ? 0.01f : Rag.maxStretch)) < 0 ? 0 : ((tug.amount / (Rag.maxStretch < 0.01f ? 0.01f : Rag.maxStretch)) > 1f ? 1f : tug.amount / (Rag.maxStretch < 0.01f ? 0.01f : Rag.maxStretch)));
				}
			}
			return num;
		}

		public bool ReadyToTear(int part, float mul = 1f)
		{
			// Rebuilt from native code (token 0x06000D7F, RVA 0x30068F0)
			bool flag;
			var limb = LimbOf(part);
			if (limb == null) {
				flag = false;
			} else if (!limb.severed) {
				var tug = TugOf(limb);
				if (tug == null) {
					flag = false;
				} else {
					flag = tug.taught >= Rag.snapAfter / (mul < 0.5f ? 0.5f : mul);
				}
			} else {
				flag = false;
			}
			return flag;
		}

		public Rigidbody Rip(int part)
		{
			// Rebuilt from native code (token 0x06000D80, RVA 0x3006960)
			GrahamVRGoreRagdoll.Limb l = LimbOf(part);
			if (Dead || l == null || !l.root || l.severed) {
				return null;
			}
			ShowGore();
			bool held = HeldByFist(l.bodies);
			int monster = -1;
			bool leftHand = false;
			bool rightHand = false;
			foreach (Fist f in fists) {
				if (f.joint && f.joint.connectedBody && System.Array.IndexOf(l.bodies, f.joint.connectedBody) >= 0) {
					rightHand |= !f.left;
					monster = f.monster;
					leftHand |= f.left;
				}
			}
			GrahamVRBtmBloodSplash.Splash(l.root.position, monster == GrahamVRBtmTestRoom.TesterId ? GrahamVRBtmRoundManager.LocalActor : monster, Actor, part == 4, leftHand, rightHand);
			tugs.RemoveAll(t => t.limb == l);
			Free(l);
			Vector3 rootPos = l.root.position;
			Vector3 dir = rootPos - (l.stump ? l.stump.position : rootPos);
			dir = dir.sqrMagnitude > 1e-06f ? dir.normalized : Vector3.up;
			Rigidbody root = l.root;
			Rag.ForceSever(l, part == 4);
			freed.RemoveAll(f => f.limb == l);
			root.AddForce((held ? 2.2f : 3f) * dir + (held ? Vector3.zero : Vector3.up), ForceMode.VelocityChange);
			if (part == 4) {
				HideOnPlayerHead();
			}
			return root;
		}

		private void HideOnPlayerHead()
		{
			// Rebuilt from native code (token 0x06000D81, RVA 0x3006F98)
			if (!(bool)srcHead) return;
			var componentsInChildren = srcHead.GetComponentsInChildren<Renderer>(false);
			for (int local = 0; local < componentsInChildren.Length; local++) {
				var renderer = componentsInChildren[(int)local];
				if (renderer.enabled) {
					renderer.enabled = false;
					if (!hidden.Contains(renderer)) {
						hidden.Add(renderer);
					}
				}
			}
		}

		public void Split(int killer, Transform leftHand, Transform rightHand)
		{
			// Rebuilt from native code (token 0x06000D82, RVA 0x300713C)
			if (Rag.IsTorsoSplit) return;
			ShowGore();
			Transform transform;
			if (!(bool)goreBone) {
				transform = this.transform;
			} else {
				transform = goreBone;
			}
			var position = transform.position;
			int num;
			if (killer != -77) {
				num = killer;
				GrahamVRBtmBloodSplash.Splash(position, num, Actor, true, true, true);
				Die(Vector3.zero);
				ReleaseFist(killer, true, Vector3.zero, false);
			} else {
				num = GrahamVRBtmRoundManager.LocalActor;
				GrahamVRBtmBloodSplash.Splash(position, num, Actor, true, true, true);
				Die(Vector3.zero);
				ReleaseFist(killer, true, Vector3.zero, false);
			}
			ReleaseFist(killer, false, Vector3.zero, false);
			Rag.ForceSplitTorso();
			var componentsInChildren = Rag.DebrisRoot.GetComponentsInChildren<GrahamVRGrabData>(true);
			if (!(componentsInChildren.Length < 1)) {
				var local2 = 0;
				var num2 = componentsInChildren.Length & 0xFFFFFFFF;
				while (true) {
					Object.Destroy(componentsInChildren[local2]);
					if (local2 + 1 < (int)componentsInChildren.Length) {
						local2++;
						num2 = componentsInChildren.Length;
						continue;
					}
					break;
				}
			}
			var local3 = rightHand;
			Transform local = leftHand;
			Rigidbody rigidbody3 = null;
			Rigidbody rigidbody4 = null;
			var rigidbody5 = rigidbody4;
			var rigidbody6 = rigidbody3;
			Rigidbody rigidbody = rigidbody5;
			Rigidbody rigidbody2 = rigidbody6;
			foreach (var current in Rag.DebrisRoot) {
				var transform2 = (Transform)current;
				if (transform2.name == "Torso Left") {
					rigidbody5 = transform2.GetComponent<Rigidbody>();
					rigidbody6 = rigidbody2;
					rigidbody = rigidbody5;
					rigidbody2 = rigidbody6;
					continue;
				}
				if (transform2.name != "Torso Right") {
					continue;
				}
				rigidbody3 = transform2.GetComponent<Rigidbody>();
				rigidbody4 = rigidbody;
				rigidbody5 = rigidbody4;
				rigidbody6 = rigidbody3;
				rigidbody = rigidbody5;
				rigidbody2 = rigidbody6;
			}
			var local4 = local3;
			var local5 = local;
			if (!(!((bool)rigidbody) || !(bool)rigidbody2 || !(bool)local5 || !(bool)local4)) {
				var worldCenterOfMass = rigidbody.worldCenterOfMass;
				var worldCenterOfMass2 = rigidbody2.worldCenterOfMass;
				var position2 = local5.position;
				var position3 = local4.position;
				var position4 = local5.position;
				var position5 = local4.position;
				var local6 = (worldCenterOfMass.z - position2.z) * (worldCenterOfMass.z - position2.z) + ((worldCenterOfMass.x - position2.x) * (worldCenterOfMass.x - position2.x) + (worldCenterOfMass.y - position2.y) * (worldCenterOfMass.y - position2.y));
				var local7 = (worldCenterOfMass2.z - position3.z) * (worldCenterOfMass2.z - position3.z) + ((worldCenterOfMass2.x - position3.x) * (worldCenterOfMass2.x - position3.x) + (worldCenterOfMass2.y - position3.y) * (worldCenterOfMass2.y - position3.y));
				var local8 = (worldCenterOfMass2.z - position4.z) * (worldCenterOfMass2.z - position4.z) + ((worldCenterOfMass2.x - position4.x) * (worldCenterOfMass2.x - position4.x) + (worldCenterOfMass2.y - position4.y) * (worldCenterOfMass2.y - position4.y));
				var local9 = (worldCenterOfMass.z - position5.z) * (worldCenterOfMass.z - position5.z) + ((worldCenterOfMass.x - position5.x) * (worldCenterOfMass.x - position5.x) + (worldCenterOfMass.y - position5.y) * (worldCenterOfMass.y - position5.y));
				Attach(killer, true, local5, (local6 + local7 > (local8 + local9) ? rigidbody2 : rigidbody));
				Attach(killer, false, local4, (local6 + local7 > (local8 + local9) ? rigidbody : rigidbody2));
			}
			GrahamVRBtmGoreBody.IgnorePlayers(Rag.DebrisRoot.GetComponentsInChildren<Collider>(true));
		}

		public void Die(Vector3 fling)
		{
			// Rebuilt from native code (token 0x06000D83, RVA 0x3007990)
			if (Dead) return;
			ShowGore();
			Dead = true;
			var fallen2 = GrahamVRBtmGoreBody.fallen;
			fallen2.RemoveAll(b => !(bool)b);
			GrahamVRBtmGoreBody.fallen.Add(this);
			if (!IsDummy) {
				GrahamVRBtmCorpseSink.Sink(this.gameObject, 15f);
			}
			GrahamVRBtmGoreBody grahamVRBtmGoreBody = default;
			if (!(!GrahamVRBtmGoreBody.Worn.TryGetValue(Actor, out grahamVRBtmGoreBody) || !(grahamVRBtmGoreBody == this))) {
				GrahamVRBtmGoreBody.Worn.Remove(Actor);
			}
			loose.Clear();
			var count = freed.Count;
			freed.Clear();
			if (!(count < 1)) {
			}
			foreach (var rigidbody in GetComponentsInChildren<Rigidbody>(true)) {
				rigidbody.isKinematic = false;
				rigidbody.detectCollisions = true;
				rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
				rigidbody.linearVelocity = new Vector3(fling.x + pelvisVel.x, fling.y + pelvisVel.y, fling.z + pelvisVel.z);
			}
			Rag.blockAutoSever = false;
			deadUntil = Time.time + 6f;
			Transform transform;
			if (!(bool)player || !(bool)player.Head) {
				transform = this.transform;
			} else {
				transform = player.Head;
			}
			deadAt = transform.position;
		}

		public void Remove()
		{
			// Rebuilt from native code (token 0x06000D84, RVA 0x2FF9CF8)
			GrahamVRBtmGoreBody grahamVRBtmGoreBody = default;
			if (GrahamVRBtmGoreBody.Worn.TryGetValue(Actor, out grahamVRBtmGoreBody)) {
				if (grahamVRBtmGoreBody == this) {
					GrahamVRBtmGoreBody.Worn.Remove(Actor);
				}
			}
			if (!(bool)this) return;
			if (!(bool)this.gameObject) return;
			Object.Destroy(this.gameObject);
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000D85, RVA 0x3007E40)
			GrahamVRBtmGoreBody.fallen.Remove(this);
			foreach (var current in fists) {
				if (!(bool)current.rb) {
					continue;
				}
				Object.Destroy(current.rb.gameObject);
			}
			var count = fists.Count;
			fists.Clear();
			if (!(count < 1)) {
			}
			foreach (var current2 in hidden) {
				if (!(bool)current2) {
					continue;
				}
				current2.enabled = true;
			}
			var count2 = hidden.Count;
			hidden.Clear();
			if (!(count2 < 1)) {
			}
			if (IsDummy) {
				if ((bool)srcBone) {
					Object.Destroy(srcBone.gameObject);
				}
			}
			GrahamVRBtmGoreBody grahamVRBtmGoreBody = default;
			if (!GrahamVRBtmGoreBody.Worn.TryGetValue(Actor, out grahamVRBtmGoreBody)) return;
			if (grahamVRBtmGoreBody != this) return;
			GrahamVRBtmGoreBody.Worn.Remove(Actor);
		}

		public static void RemoveAll()
		{
			// Rebuilt from native code (token 0x06000D86, RVA 0x3008308)
			foreach (var current in new List<GrahamVRBtmGoreBody>(GrahamVRBtmGoreBody.Worn.Values)) {
				if (!(bool)current) {
					continue;
				}
				current.Remove();
			}
			GrahamVRBtmGoreBody.Worn.Clear();
		}

		private static Transform Find(Transform root, string name)
		{
			// Rebuilt from native code (token 0x06000D87, RVA 0x3000BF0)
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

		private static bool TryColour(GrahamVRNetworkPlayer p, out Color c)
		{
			// Rebuilt from native code (token 0x06000D88, RVA 0x30015A4)
			c = Color.white;
			if (!p.photonView) {
				return false;
			}
			Photon.Pun.PhotonView view = p.photonView;
			if (view.Owner != null && view.Owner.CustomProperties.TryGetValue("Colour", out object value) && value is string json) {
				Color colour = JsonUtility.FromJson<Color>(json);
				c = new Color(colour.r, colour.g, colour.b, 1f);
				return true;
			}
			return false;
		}

		public GrahamVRBtmGoreBody()
		{
			// Rebuilt from native code (token 0x06000D89, RVA 0x3008554)
			pairs = new List<KeyValuePair<Transform, Transform>>();
			srcOf = new Dictionary<Transform, Transform>();
			loose = new HashSet<Transform>();
			playerSkins = new SkinnedMeshRenderer[0];
			hidden = new List<Renderer>();
			goreShown = true;
			goreRenderers = new List<Renderer>();
			concealAt = -1f;
			fists = new List<Fist>();
			freed = new List<Freed>();
			tugs = new List<Tug>();
			maxHeadTurn = 12f;
			maxArmTurn = 50f; maxLegTurn = 25f;
		}

		static GrahamVRBtmGoreBody()
		{
			// Rebuilt from native code (token 0x06000D8A, RVA 0x3008834)
			GrahamVRBtmGoreBody.Worn = new Dictionary<int, GrahamVRBtmGoreBody>();
			GrahamVRBtmGoreBody.fallen = new List<GrahamVRBtmGoreBody>();
		}
	}
}
