using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GrahamVR
{
	public class GrahamVRGoreRagdoll : MonoBehaviour, GrahamVRDamageable
	{
		[Serializable]
		public class Limb
		{
			public string name;

			public Rigidbody root;

			public Rigidbody[] bodies;

			public Transform stump;

			public Transform end;

			public GameObject[] stumpCaps;

			public GameObject[] endCaps;

			public float breakForce;

			public float damageToSever;

			[NonSerialized]
			public bool severed;

			[NonSerialized]
			public float force;

			[NonSerialized]
			public float heldFor;

			[NonSerialized]
			public float overFor;

			[NonSerialized]
			public float damage;

			[NonSerialized]
			public float radius;

			[NonSerialized]
			public float slack;

			[NonSerialized]
			public float stretch;

			[NonSerialized]
			public float taughtFor;

			[NonSerialized]
			public float nextCreak;

			[NonSerialized]
			public ConfigurableJoint stretchJoint;

			[NonSerialized]
			public Limb parent;

			[NonSerialized]
			public Limb[] parts;

			[NonSerialized]
			public Rigidbody[] chain;

			[NonSerialized]
			public int segment;

			[NonSerialized]
			public float give;

			[NonSerialized]
			public bool forced;

			public Limb()
			{
				// Rebuilt from native code (token 0x06000180, RVA 0x30F6124)
				bodies = new Rigidbody[0];
				stumpCaps = new GameObject[0];
				endCaps = new GameObject[0];
				breakForce = 360f; damageToSever = 12f;
				radius = 0.04f;
				parts = new GrahamVRGoreRagdoll.Limb[0];
				chain = new Rigidbody[0];
				give = 1f;
			}
		}

		private class SeamSkin
		{
			public SkinnedMeshRenderer smr;

			public Mesh original;

			public Mesh blended;

			public bool owned;

			public BoneWeight[] w;

			public Vector3[] v;

			public Vector3[] n;

			public Rigidbody[] owner;

			public int side;
		}

		private class Seam
		{
			public Limb limb;

			public Transform bone;

			public Transform parent;

			public Vector3[] ring;

			public Vector3 centre;

			public float band;

			public float far;
		}

		private class Cut
		{
			public Transform at;

			public Quaternion frame;

			public float radius;

			public float born;
		}

		private class Fur
		{
			public Renderer r;

			public int[] slots;

			public Cut[] cuts;
		}

		public GrahamVRGoreAssets assets;

		public Limb armL;

		public Limb armR;

		public Limb legL;

		public Limb legR;

		public Limb head;

		[Header("Torso")]
		public Rigidbody pelvis;

		public Rigidbody spine;

		public Rigidbody chest;

		public SkinnedMeshRenderer torsoL;

		public SkinnedMeshRenderer torsoR;

		public GameObject torsoMidL;

		public GameObject torsoMidR;

		public GameObject[] torsoCapsL;

		public GameObject[] torsoCapsR;

		[Header("Head halves")]
		public SkinnedMeshRenderer headL;

		public SkinnedMeshRenderer headR;

		public GameObject headMidL;

		public GameObject headMidR;

		public GameObject[] headCapsL;

		public GameObject[] headCapsR;

		[Header("Spine (cheese pull)")]
		public Transform[] spineBones;

		public float vertebraWidth;

		[Header("Directions (local)")]
		public Vector3 chestFront;

		public Vector3 chestRight;

		public Vector3 headRight;

		[Header("Feel")]
		public float splitPull;

		public float holdBeforeTear;

		public bool randomColour;

		[Header("Stretch before it snaps")]
		public float maxStretch;

		public float stretchSpring;

		public float stretchDamper;

		public float snapAfter;

		private bool torsoSplit;

		private bool headSplit;

		[NonSerialized]
		public Func<Rigidbody[], bool> ExtraHeld;

		[NonSerialized]
		public bool blockAutoSever;

		private bool forcing;

		[NonSerialized]
		public int goreSeed;

		private Rigidbody halfL;

		private Rigidbody halfR;

		private Transform debris;

		private GrahamVRGoreSpine pulledSpine;

		private readonly List<GrahamVRGrabPhysics> hands;

		private GrahamVRPhysicsRig rig;

		private float nextHandSearch;

		private float torsoDamage;

		private float splitBaseTorso;

		private float splitBaseHead;

		private Limb[] limbs;

		private static readonly Color[] Palette;

		private float nextCrush;

		private readonly List<SeamSkin> seamSkins;

		private readonly List<Seam> seams;

		private readonly List<Mesh> cutCaps;

		private Color skinColour;

		private Material lining;

		private static readonly Color Flesh;

		private readonly List<FixedJoint> pins;

		public readonly List<Rigidbody> grips;

		private readonly List<Rigidbody> held;

		private float bloodTarget;

		private float bloodNow;

		private readonly List<Cut> cuts;

		private readonly List<Fur> furs;

		private readonly Matrix4x4[] cutSpace;

		private readonly Vector4[] cutInfo;

		private MaterialPropertyBlock bloodBlock;

		private bool fursDirty;

		private readonly List<GameObject> bulletHoles;

		private readonly List<SkinnedMeshRenderer> holeSkins;

		public Limb[] AllLimbs
		{
			get
			{
				// Rebuilt from native code (token 0x06000135, RVA 0x30535AC)
				return limbs;
			}
		}

		public bool IsTorsoSplit
		{
			get
			{
				// Rebuilt from native code (token 0x06000136, RVA 0x30535B4)
				return torsoSplit;
			}
		}

		public Transform DebrisRoot
		{
			get
			{
				// Rebuilt from native code (token 0x06000137, RVA 0x30535BC)
				return debris;
			}
		}

		public event Action<Limb> Severed;

		public event Action TorsoSplitOpen;

		public void ForceSever(Limb l, bool byHand = true)
		{
			// Rebuilt from native code (token 0x06000138, RVA 0x30535C4)
			forcing = true;
			Sever(l, byHand);
			forcing = false;
		}

		public void ForceSplitTorso()
		{
			// Rebuilt from native code (token 0x06000139, RVA 0x30543D8)
			forcing = true;
			SplitTorso();
			forcing = false;
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600013A, RVA 0x305692C)
			if (assets != null) {
				GrahamVRGoreFX.A = assets;
			}
			limbs = new Limb[] { armL, armR, legL, legR, head };
			debris = new GameObject(name + " (gore)").transform;
			BuildParts();
			var colliders = GetComponentsInChildren<Collider>(true);
			for (int i = 0; i < colliders.Length; i++) {
				for (int j = i + 1; j < colliders.Length; j++) {
					Physics.IgnoreCollision(colliders[i], colliders[j]);
				}
			}
			foreach (var l in limbs) {
				foreach (var cap in l.stumpCaps) {
					if (cap) {
						cap.SetActive(false);
					}
				}
				foreach (var cap in l.endCaps) {
					if (cap) {
						cap.SetActive(false);
					}
				}
				var skin = l.endCaps.Length > 0 && l.endCaps[0] ? l.endCaps[0].GetComponent<SkinnedMeshRenderer>() : null;
				if (skin != null && skin.sharedMesh != null) {
					var e = skin.sharedMesh.bounds.extents;
					var sides = new float[] { e.x, e.y, e.z };
					Array.Sort(sides);
					l.radius = Mathf.Clamp((sides[1] + sides[2]) * 0.5f * (l == head ? 0.6f : 0.85f), 0.02f, 0.09f);
				}
			}
			MeatCaps();
			SetupSeams();
			if (assets != null && assets.lining != null) {
				lining = new Material(assets.lining);
				foreach (var s in seamSkins) {
					var mats = new List<Material>(s.smr.sharedMaterials);
					mats.Add(lining);
					s.smr.sharedMaterials = mats.ToArray();
				}
			}
			if (randomColour) {
				Paint(Palette[UnityEngine.Random.Range(0, Palette.Length)]);
			} else if (lining != null) {
				lining.color = new Color(0.3f, 0.3f, 0.3f, 1f);
			}
			foreach (var rb in GetComponentsInChildren<Rigidbody>()) {
				rb.gameObject.AddComponent<GrahamGoreHitRelay>().owner = this;
			}
		}

		private void MeatCaps()
		{
			// Rebuilt from native code (token 0x0600013B, RVA 0x3057FF0)
			var mat = GrahamVRGoreInsides.CapMaterial;
			if (mat == null) return;
			var caps = new List<GameObject> { torsoMidL, torsoMidR, headMidL, headMidR };
			caps.AddRange(torsoCapsL);
			caps.AddRange(torsoCapsR);
			caps.AddRange(headCapsL);
			caps.AddRange(headCapsR);
			foreach (var l in limbs) {
				caps.AddRange(l.stumpCaps);
				caps.AddRange(l.endCaps);
			}
			foreach (var cap in caps) {
				var r = cap ? cap.GetComponent<Renderer>() : null;
				if (r == null) continue;
				var mats = r.sharedMaterials;
				for (int i = 0; i < mats.Length; i++) {
					mats[i] = mat;
				}
				r.sharedMaterials = mats;
			}
		}

		public void OnBodyHit(Rigidbody part, Collision c)
		{
			// Rebuilt from native code (token 0x0600013C, RVA 0x305AF90)
			if (Time.time < nextCrush) return;
			var other = c.rigidbody;
			if (other == null || other.isKinematic) return;
			if (other.GetComponentInParent<GrahamVRForklift>() == null && other.mass < 150f) return;
			float speed = c.relativeVelocity.magnitude;
			if (speed < 1.6f) return;
			nextCrush = Time.time + 0.15f;
			var at = c.contactCount > 0 ? c.GetContact(0).point : part.position;
			GrahamVRGoreFX.Burst(at, Vector3.up, (int)(speed * 10f) + 30, speed * 0.2f + 1f, debris);
			GrahamVRGoreFX.Meat(at, Vector3.up, (int)speed + 2, debris);
			if (assets != null) {
				GrahamVRGoreFX.Sound(assets.bone_, at, 1f);
				GrahamVRGoreFX.Sound(assets.squelch, at, 1f);
			}
			Bloody(0.2f);
			for (int i = limbs.Length - 1; i >= 0; i--) {
				var l = limbs[i];
				if (l.severed || Array.IndexOf(l.bodies, part) < 0) continue;
				Sever(l, false);
				l.root?.AddForce(c.relativeVelocity * 0.6f + Vector3.up * 2f, ForceMode.VelocityChange);
				break;
			}
			if (part == pelvis || part == spine || part == chest) {
				if (speed > 2.5f) {
					SplitTorso();
				} else {
					torsoDamage += speed * 6f;
				}
			}
			if (!(speed > 4f)) return;
			foreach (var l in limbs) {
				if (l.severed || l.root == null) continue;
				if (Vector3.Distance(l.root.position, at) < 0.6f && UnityEngine.Random.value < 0.6f) {
					Sever(l, false);
				}
			}
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x0600013D, RVA 0x305B740)
			if (debris != null) {
				UnityEngine.Object.Destroy(debris.gameObject);
			}
			foreach (var current in seamSkins) {
				if (current.blended != null) {
					UnityEngine.Object.Destroy(current.blended);
				}
				if (!current.owned) {
					continue;
				}
				UnityEngine.Object.Destroy(current.original);
			}
			foreach (var current2 in cutCaps) {
				UnityEngine.Object.Destroy(current2);
			}
		}

		private void BuildParts()
		{
			// Rebuilt from native code (token 0x0600013E, RVA 0x305740C)
			var all = new List<Limb>(limbs);
			foreach (var l in limbs) {
				l.chain = (Rigidbody[])l.bodies.Clone();
			}
			foreach (var l in new Limb[] { armL, armR, legL, legR }) {
				if (l.root == null || l.bodies.Length < 2 || l.bodies[1] == null) continue;
				var lower = l.bodies[1];
				var upper = l.bodies[0];
				Transform tipBone = null;
				foreach (Transform child in lower.transform) {
					if (child.name.StartsWith("hand", StringComparison.OrdinalIgnoreCase) || child.name.StartsWith("foot", StringComparison.OrdinalIgnoreCase)) {
						tipBone = child;
					}
				}
				var tip = tipBone != null ? TipBody(tipBone, lower) : null;
				if (tip != null) {
					l.bodies = new Rigidbody[] { upper, lower, tip };
				}
				l.chain = (Rigidbody[])l.bodies.Clone();
				var parts = new List<Limb>();
				parts.Add(Part(l, "Lower", lower, tip == null ? new Rigidbody[] { lower } : new Rigidbody[] { lower, tip }, upper, 1));
				if (tip != null) {
					parts.Add(Part(l, "Tip", tip, new Rigidbody[] { tip }, lower, 2));
				}
				l.parts = parts.ToArray();
				all.AddRange(parts);
			}
			limbs = all.ToArray();
		}

		private static Rigidbody TipBody(Transform bone, Rigidbody lower)
		{
			// Rebuilt from native code (token 0x0600013F, RVA 0x305BA70)
			var existing = bone.GetComponent<Rigidbody>();
			if (existing != null) return existing;
			var sum = Vector3.zero;
			var children = bone.GetComponentsInChildren<Transform>(true);
			foreach (var t in children) {
				sum += bone.InverseTransformPoint(t.position);
			}
			var scale = bone.lossyScale;
			var box = bone.gameObject.AddComponent<BoxCollider>();
			var centre = sum / children.Length * 0.8f;
			box.center = centre;
			float s = Math.Max(scale.x, 1e-04f);
			box.size = Vector3.one * Mathf.Clamp(centre.magnitude * s * 2.4f, 0.07f, 0.13f) / s;
			if (bone.name.StartsWith("hand", StringComparison.OrdinalIgnoreCase) && lower.GetComponent<Collider>() is CapsuleCollider capsule) {
				float tipAt = bone.localPosition[capsule.direction];
				float lo = capsule.center[capsule.direction] - capsule.height * 0.5f;
				float hi = capsule.center[capsule.direction] + capsule.height * 0.5f;
				if (tipAt > capsule.center[capsule.direction]) {
					hi = Mathf.Min(hi, tipAt + capsule.radius * 0.3f);
				} else {
					lo = Mathf.Max(lo, tipAt - capsule.radius * 0.3f);
				}
				var c = capsule.center;
				c[capsule.direction] = (hi + lo) * 0.5f;
				capsule.center = c;
				capsule.height = Mathf.Max(hi - lo, capsule.radius * 2f);
			}
			var body = bone.gameObject.AddComponent<Rigidbody>();
			body.mass = 0.3f;
			body.interpolation = RigidbodyInterpolation.Interpolate;
			body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
			body.maxDepenetrationVelocity = 2f;
			body.linearDamping = 0.05f;
			body.angularDamping = 0.4f;
			var grab = bone.gameObject.AddComponent<GrahamVRGrabData>();
			grab.canGrab = true;
			grab.allowTwoHanded = true;
			Joint(bone.gameObject.AddComponent<ConfigurableJoint>(), lower, 40f, 25f, 25f);
			return body;
		}

		private static Limb Part(Limb main, string label, Rigidbody root, Rigidbody[] bodies, Rigidbody onto, int segment)
		{
			// Rebuilt from native code (token 0x06000140, RVA 0x305C204)
			float x;
			float y;
			float z;
			var position = root.transform.position;
			var position2 = onto.transform.position;
			var local = (position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y));
			if (!(Mathf.Sqrt(local) > 1e-05f)) {
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			} else {
				x = (position.x - position2.x) / Mathf.Sqrt(local);
				y = (position.y - position2.y) / Mathf.Sqrt(local);
				z = (position.z - position2.z) / Mathf.Sqrt(local);
			}
			var gameObject = new GameObject(label + " Stump").transform;
			gameObject.SetParent(onto.transform, true);
			gameObject.SetPositionAndRotation(position, Quaternion.LookRotation(new Vector3(x, y, z)));
			var gameObject2 = new GameObject(label + " End").transform;
			gameObject2.SetParent(root.transform, true);
			gameObject2.SetPositionAndRotation(position, Quaternion.LookRotation(new Vector3(-x, -y, -z)));
			var limb = new Limb { name = main.name + " " + label, root = root, bodies = bodies, chain = main.chain, stump = gameObject, end = gameObject2, parent = main };
			var local2 = (segment == 1 ? 0.75f : 0.55f) * main.breakForce;
			limb.breakForce = local2;
			limb.damageToSever = main.damageToSever;
			limb.segment = segment;
			limb.give = (segment == 1 ? 0.7f : 0.5f);
			return limb;
		}

		private void SetupSeams()
		{
			// Rebuilt from native code (token 0x06000141, RVA 0x3058554)
			var skip = new HashSet<GameObject> { torsoMidL, torsoMidR, headMidL, headMidR };
			foreach (var l in limbs) {
				foreach (var cap in l.stumpCaps) {
					skip.Add(cap);
				}
				foreach (var cap in l.endCaps) {
					skip.Add(cap);
				}
			}
			foreach (var cap in torsoCapsL) {
				skip.Add(cap);
			}
			foreach (var cap in torsoCapsR) {
				skip.Add(cap);
			}
			foreach (var cap in headCapsL) {
				skip.Add(cap);
			}
			foreach (var cap in headCapsR) {
				skip.Add(cap);
			}
			foreach (var smr in GetComponentsInChildren<SkinnedMeshRenderer>(true)) {
				if (skip.Contains(smr.gameObject) || smr.sharedMesh == null || !smr.sharedMesh.isReadable) continue;
				var w = smr.sharedMesh.boneWeights;
				var v = smr.sharedMesh.vertices;
				if (w.Length != v.Length) continue;
				seamSkins.Add(new SeamSkin { smr = smr, original = smr.sharedMesh, w = w, v = v, n = smr.sharedMesh.normals });
			}
			var bindOf = new Dictionary<Transform, Matrix4x4>();
			foreach (var s in seamSkins) {
				var bones = s.smr.bones;
				var poses = s.original.bindposes;
				for (int i = 0; i < bones.Length && i < poses.Length; i++) {
					if (bones[i] != null) {
						bindOf[bones[i]] = poses[i];
					}
				}
			}
			var bodies = GetComponentsInChildren<Rigidbody>(true);
			foreach (var s in seamSkins) {
				var bones = new List<Transform>(s.smr.bones);
				var poses = new List<Matrix4x4>(s.original.bindposes);
				if (bones.Count == poses.Count) {
					foreach (var rb in bodies) {
						if (!bones.Contains(rb.transform) && bindOf.TryGetValue(rb.transform, out var pose)) {
							bones.Add(rb.transform);
							poses.Add(pose);
						}
					}
				}
				if (bones.Count != s.smr.bones.Length) {
					s.original = Instantiate(s.original);
					s.original.name = s.smr.sharedMesh.name;
					s.original.bindposes = poses.ToArray();
					s.owned = true;
					s.smr.bones = bones.ToArray();
					s.smr.sharedMesh = s.original;
				}
				s.owner = new Rigidbody[bones.Count];
				for (int i = 0; i < bones.Count; i++) {
					s.owner[i] = bones[i] != null ? bones[i].GetComponentInParent<Rigidbody>(true) : null;
				}
			}
			foreach (var l in limbs) {
				if (l.parent == null || l.segment != 2) continue;
				if (!(l.root.GetComponent<Collider>() is BoxCollider box)) continue;
				Bounds b = default;
				bool any = false;
				foreach (var s in seamSkins) {
					int bone = Array.IndexOf(s.smr.bones, l.root.transform);
					if (bone < 0) continue;
					var pose = s.original.bindposes[bone];
					for (int i = 0; i < s.v.Length; i++) {
						if (s.owner[s.w[i].boneIndex0] != l.root) continue;
						var p = pose.MultiplyPoint3x4(s.v[i]);
						if (!any) {
							b = new Bounds(p, Vector3.zero);
							any = true;
						} else {
							b.Encapsulate(p);
						}
					}
				}
				if (any) {
					box.center = b.center;
					box.size = b.size * 0.9f;
				}
			}
			var welds = new Dictionary<Vector3Int, List<Vector2Int>>();
			for (int i = 0; i < seamSkins.Count; i++) {
				var v = seamSkins[i].v;
				for (int j = 0; j < v.Length; j++) {
					var key = Vector3Int.RoundToInt(v[j] * 4000f);
					if (!welds.TryGetValue(key, out var group)) {
						group = new List<Vector2Int>(2);
						welds[key] = group;
					}
					group.Add(new Vector2Int(i, j));
				}
			}
			var torso = new HashSet<Rigidbody> { pelvis, spine, chest };
			var rings = new Dictionary<Limb, List<Vector3>>();
			foreach (var group in welds.Values) {
				if (group.Count < 2) continue;
				bool shared = false;
				for (int k = 1; k < group.Count; k++) {
					if (group[k].x != group[0].x) {
						shared = true;
						break;
					}
				}
				if (!shared) continue;
				var sum = Vector3.zero;
				foreach (var e in group) {
					var s = seamSkins[e.x];
					if (s.n.Length != s.v.Length) continue;
					sum += s.n[e.y];
				}
				var normal = sum.normalized;
				foreach (var e in group) {
					var s = seamSkins[e.x];
					if (s.n.Length != s.v.Length || normal == Vector3.zero) continue;
					s.n[e.y] = normal;
				}
				foreach (var l in limbs) {
					if (l.parent != null || l.root == null) continue;
					bool inLimb = false;
					bool inTorso = false;
					foreach (var e in group) {
						var s = seamSkins[e.x];
						var rb = s.owner[s.w[e.y].boneIndex0];
						if (rb == null) continue;
						if (Array.IndexOf(l.chain, rb) >= 0) {
							inLimb = true;
						} else if (torso.Contains(rb)) {
							inTorso = true;
						}
					}
					if (!inLimb || !inTorso) continue;
					if (!rings.TryGetValue(l, out var ring)) {
						ring = new List<Vector3>();
						rings[l] = ring;
					}
					ring.Add(seamSkins[group[0].x].v[group[0].y]);
				}
			}
			foreach (var l in limbs) {
				if (l.parent != null) {
					l.radius = l.parent.radius * (l.segment == 1 ? 0.8f : 0.62f);
					continue;
				}
				if (l.root == null || !rings.TryGetValue(l, out var ring) || ring.Count < 3) continue;
				var j = l.root.GetComponent<ConfigurableJoint>();
				if (j == null || j.connectedBody == null) continue;
				var centre = Vector3.zero;
				foreach (var p in ring) {
					centre += p;
				}
				centre /= ring.Count;
				float far = 0f;
				float mean = 0f;
				foreach (var p in ring) {
					float d = Vector3.Distance(p, centre);
					far = Mathf.Max(far, d);
					mean += d;
				}
				float band = mean / ring.Count * (l == head ? 2.2f : 1.7f);
				seams.Add(new Seam { limb = l, bone = l.root.transform, parent = j.connectedBody.transform, ring = ring.ToArray(), centre = centre, band = band, far = far + band });
			}
			ApplySeams();
		}

		private static BoneWeight Sorted(Dictionary<int, float> d)
		{
			// Rebuilt from native code (token 0x06000142, RVA 0x305D2F0)
			var list = new List<KeyValuePair<int, float>>(d);
			list.Sort((x, y) => y.Value.CompareTo(x.Value));
			float sum = 0f;
			for (int i = 0; i < list.Count && i < 4; i++) {
				sum += list[i].Value;
			}
			BoneWeight b = default;
			if (sum <= 0f) return b;
			if (list.Count > 0) {
				b.boneIndex0 = list[0].Key;
				b.weight0 = list[0].Value / sum;
			}
			if (list.Count > 1) {
				b.boneIndex1 = list[1].Key;
				b.weight1 = list[1].Value / sum;
			}
			if (list.Count > 2) {
				b.boneIndex2 = list[2].Key;
				b.weight2 = list[2].Value / sum;
			}
			if (list.Count > 3) {
				b.boneIndex3 = list[3].Key;
				b.weight3 = list[3].Value / sum;
			}
			return b;
		}

		private static BoneWeight Blend(BoneWeight a, BoneWeight b, float t)
		{
			// Rebuilt from native code (token 0x06000143, RVA 0x305D644)
			BoneWeight result = default;
			Dictionary<int, float> d = new Dictionary<int, float>();
			Add(a.boneIndex0, (1f - t) * a.weight0);
			Add(a.boneIndex1, (1f - t) * a.weight1);
			Add(a.boneIndex2, (1f - t) * a.weight2);
			Add(a.boneIndex3, (1f - t) * a.weight3);
			Add(b.boneIndex0, b.weight0 * t);
			Add(b.boneIndex1, b.weight1 * t);
			Add(b.boneIndex2, b.weight2 * t);
			Add(b.boneIndex3, b.weight3 * t);
			result = GrahamVRGoreRagdoll.Sorted(d);
			return result;
			void Add(int i, float x) {
				var num = 0f;
				if (x <= 0) return;
				d.TryGetValue(i, out num);
				d[i] = num + x;
			}
		}

		private static BoneWeight Mix(BoneWeight b, int bone, float share)
		{
			// Rebuilt from native code (token 0x06000144, RVA 0x305D940)
			return Blend(b, new BoneWeight { boneIndex0 = bone, weight0 = 1f }, share);
		}

		private static BoneWeight Move(BoneWeight b, Rigidbody[] owner, HashSet<Rigidbody> set, bool inside, int target)
		{
			// Rebuilt from native code (token 0x06000145, RVA 0x305DA18)
			var d = new Dictionary<int, float>();
			Add(b.boneIndex0, b.weight0);
			Add(b.boneIndex1, b.weight1);
			Add(b.boneIndex2, b.weight2);
			Add(b.boneIndex3, b.weight3);
			return Sorted(d);
			void Add(int i, float x) {
				if (x <= 0f) return;
				int to = set.Contains(owner[i]) == inside ? target : i;
				d.TryGetValue(to, out float num);
				d[to] = num + x;
			}
		}

		private void ApplySeams()
		{
			// Rebuilt from native code (token 0x06000146, RVA 0x305C7E4)
			var torso = new HashSet<Rigidbody> { pelvis, spine, chest, halfL, halfR };
			foreach (var s in seamSkins) {
				if (s.smr == null) continue;
				var bones = s.smr.bones;
				BoneWeight[] w = null;
				for (int pass = 0; pass < 2; pass++) {
					foreach (var seam in seams) {
						if (seam.limb.severed) continue;
						if (seam.limb == head && headSplit) continue;
						if (torsoSplit && s.side != 0 && s.side != Side(seam.limb)) continue;
						int bone = Array.IndexOf(bones, seam.bone);
						int parent = Array.IndexOf(bones, seam.parent);
						if (bone < 0 || parent < 0) continue;
						float far = seam.far * seam.far;
						float core = seam.band * 0.01f;
						for (int i = 0; i < s.v.Length; i++) {
							if ((s.v[i] - seam.centre).sqrMagnitude > far) continue;
							var rb = s.owner[s.w[i].boneIndex0];
							if (rb == null) continue;
							if (Array.IndexOf(seam.limb.chain, rb) < 0 && !torso.Contains(rb)) continue;
							float best = float.MaxValue;
							foreach (var p in seam.ring) {
								best = Mathf.Min((p - s.v[i]).sqrMagnitude, best);
							}
							float dist = Mathf.Sqrt(best);
							if (dist >= seam.band || (pass == 1) != (dist <= core)) continue;
							if (w == null) {
								w = (BoneWeight[])s.w.Clone();
							}
							if (pass == 1) {
								w[i] = new BoneWeight { boneIndex0 = bone, weight0 = 0.5f, boneIndex1 = parent, weight1 = 0.5f };
							} else {
								float half = Mathf.SmoothStep(1f, 0f, dist / seam.band) * 0.5f;
								w[i] = Mix(Mix(w[i], bone, half / Mathf.Max(1f - half, 1e-04f)), parent, half);
							}
						}
					}
				}
				if (w == null) {
					s.smr.sharedMesh = s.original;
					continue;
				}
				if (s.blended == null) {
					s.blended = Instantiate(s.original);
					s.blended.name = s.original.name + " (seamed)";
					if (s.n.Length == s.v.Length) {
						s.blended.normals = s.n;
					}
				}
				s.blended.boneWeights = w;
				s.smr.sharedMesh = s.blended;
			}
		}

		private void SplitSkin(Limb part)
		{
			// Rebuilt from native code (token 0x06000147, RVA 0x305DD2C)
			var j = part.root.GetComponent<ConfigurableJoint>();
			if (j == null || j.connectedBody == null) return;
			var set = new HashSet<Rigidbody>(part.bodies);
			bool capped = false;
			foreach (var skin in seamSkins.ToArray()) {
				if (skin.smr == null || skin.original.subMeshCount != 1) continue;
				var bones = skin.smr.bones;
				var poses = skin.original.bindposes;
				var src = skin.original;
				int pi = Array.IndexOf(bones, j.connectedBody.transform);
				int ci = Array.IndexOf(bones, part.root.transform);
				if (ci < 0 || pi < 0 || poses.Length != bones.Length) continue;
				var joint = poses[ci].inverse.MultiplyPoint3x4(Vector3.zero);
				var parentAt = poses[pi].inverse.MultiplyPoint3x4(Vector3.zero);
				var axis = (joint - parentAt).normalized;
				float r = Vector3.Distance(joint, parentAt) * 0.6f;
				int n = skin.v.Length;
				var s = new float[n];
				for (int i = 0; i < n; i++) {
					var p = skin.v[i];
					if ((p - joint).sqrMagnitude < r * r) {
						s[i] = Vector3.Dot(axis, p - joint);
					} else {
						s[i] = set.Contains(skin.owner[skin.w[i].boneIndex0]) ? r : -r;
					}
					if (Mathf.Abs(s[i]) < 1e-06f) {
						s[i] = 1e-06f;
					}
				}
				var V = new List<Vector3>(skin.v);
				var N = new List<Vector3>(skin.n.Length == n ? skin.n : src.normals);
				var T = new List<Vector4>(src.tangents);
				var U = new List<Vector2>(src.uv);
				var U2 = new List<Vector2>(src.uv2);
				var C = new List<Color32>(src.colors32);
				var W = new List<BoneWeight>(skin.w);
				bool hasN = N.Count == n;
				bool hasT = T.Count == n;
				bool hasU = U.Count == n;
				bool hasU2 = U2.Count == n;
				bool hasC = C.Count == n;
				var made = new Dictionary<long, int>();
				var link = new Dictionary<int, List<int>>();
				var tris = src.triangles;
				var keep = new List<int>(tris.Length);
				var lose = new List<int>();
				for (int t = 0; t < tris.Length; t += 3) {
					int above = 0;
					for (int q = 0; q < 3; q++) {
						if (s[tris[t + q]] > 0f) {
							above++;
						}
					}
					if (above == 0 || above == 3) {
						var whole = above == 0 ? keep : lose;
						whole.Add(tris[t]);
						whole.Add(tris[t + 1]);
						whole.Add(tris[t + 2]);
						continue;
					}
					int k = 0;
					for (int q = 0; q < 3; q++) {
						if ((s[tris[t + q]] > 0f) == (above == 1)) {
							k = q;
						}
					}
					int a = tris[t + k];
					int b = tris[t + (k + 1) % 3];
					int c = tris[t + (k + 2) % 3];
					int ab = Cut(a, b);
					int ac = Cut(a, c);
					var lone = above == 1 ? lose : keep;
					var other = above == 1 ? keep : lose;
					lone.Add(a);
					lone.Add(ab);
					lone.Add(ac);
					other.Add(ab);
					other.Add(b);
					other.Add(c);
					other.Add(ab);
					other.Add(c);
					other.Add(ac);
					link[ab].Add(ac);
					link[ac].Add(ab);
				}
				if (lose.Count == 0 || keep.Count == 0) continue;
				var near = new BoneWeight[V.Count];
				var far = new BoneWeight[V.Count];
				for (int i = 0; i < V.Count; i++) {
					near[i] = Move(W[i], skin.owner, set, true, pi);
					far[i] = Move(W[i], skin.owner, set, false, ci);
				}
				var nearMesh = Remade(keep, near, " (near)");
				var farMesh = Remade(lose, far, " (far)");
				var go = new GameObject(skin.smr.name + " " + part.name) { layer = skin.smr.gameObject.layer };
				go.transform.SetParent(skin.smr.transform.parent, false);
				go.transform.SetLocalPositionAndRotation(skin.smr.transform.localPosition, skin.smr.transform.localRotation);
				go.transform.localScale = skin.smr.transform.localScale;
				var smr = go.AddComponent<SkinnedMeshRenderer>();
				smr.bones = bones;
				smr.rootBone = part.root.transform;
				smr.sharedMesh = farMesh;
				smr.sharedMaterials = skin.smr.sharedMaterials;
				smr.updateWhenOffscreen = true;
				smr.shadowCastingMode = skin.smr.shadowCastingMode;
				smr.receiveShadows = skin.smr.receiveShadows;
				smr.quality = skin.smr.quality;
				var block = new MaterialPropertyBlock();
				for (int i = 0; i < smr.sharedMaterials.Length; i++) {
					skin.smr.GetPropertyBlock(block, i);
					smr.SetPropertyBlock(block, i);
				}
				if (skin.blended != null) {
					Destroy(skin.blended);
				}
				if (skin.owned) {
					Destroy(skin.original);
				}
				var verts = V.ToArray();
				var norms = hasN ? N.ToArray() : new Vector3[0];
				skin.blended = null;
				skin.original = nearMesh;
				skin.owned = true;
				skin.w = near;
				skin.v = verts;
				skin.n = norms;
				skin.smr.sharedMesh = nearMesh;
				seamSkins.Add(new SeamSkin { smr = smr, original = farMesh, owned = true, w = far, v = verts, n = norms, owner = skin.owner });
				var seen = new HashSet<int>();
				foreach (int start in link.Keys) {
					if (!seen.Add(start)) continue;
					var loop = new List<int> { start };
					int cur = start;
					int prev = -1;
					while (true) {
						var nb = link[cur];
						int next = nb.Count == 2 ? (nb[0] != prev ? nb[0] : nb[1]) : -1;
						if (next == start) {
							if (loop.Count >= 3) {
								CutCap(skin.smr, poses, V, loop, near, pi, axis, capped ? null : part.stump, part);
								CutCap(smr, poses, V, loop, far, ci, -axis, capped ? null : part.end, null);
								capped = true;
							}
							break;
						}
						if (next < 0 || !seen.Add(next)) break;
						loop.Add(next);
						prev = cur;
						cur = next;
					}
				}

				int Cut(int a, int b) {
					long key = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
					if (made.TryGetValue(key, out int found)) return found;
					float t = s[a] / (s[a] - s[b]);
					V.Add(Vector3.Lerp(V[a], V[b], t));
					if (hasN) {
						N.Add(Vector3.Lerp(N[a], N[b], t).normalized);
					}
					if (hasT) {
						T.Add(Vector4.Lerp(T[a], T[b], t));
					}
					if (hasU) {
						U.Add(Vector2.Lerp(U[a], U[b], t));
					}
					if (hasU2) {
						U2.Add(Vector2.Lerp(U2[a], U2[b], t));
					}
					if (hasC) {
						C.Add(Color32.Lerp(C[a], C[b], t));
					}
					W.Add(Blend(W[a], W[b], t));
					made[key] = V.Count - 1;
					link[V.Count - 1] = new List<int>(2);
					return V.Count - 1;
				}

				Mesh Remade(List<int> t, BoneWeight[] w, string label) {
					var mesh = new Mesh { name = src.name + label };
					mesh.SetVertices(V);
					if (hasN) {
						mesh.SetNormals(N);
					}
					if (hasT) {
						mesh.SetTangents(T);
					}
					if (hasU) {
						mesh.SetUVs(0, U);
					}
					if (hasU2) {
						mesh.SetUVs(1, U2);
					}
					if (hasC) {
						mesh.SetColors(C);
					}
					mesh.boneWeights = w;
					mesh.bindposes = poses;
					mesh.SetTriangles(t, 0);
					mesh.RecalculateBounds();
					return mesh;
				}
			}
		}

		private void CutCap(SkinnedMeshRenderer skin, Matrix4x4[] poses, List<Vector3> V, List<int> ring, BoneWeight[] w, int bone, Vector3 outward, Transform mark, Limb sized)
		{
			// Rebuilt from native code (token 0x06000148, RVA 0x306070C)
			int n = ring.Count;
			var c = Vector3.zero;
			foreach (int i in ring) {
				c += V[i];
			}
			c /= n;
			float r = 0f;
			foreach (int i in ring) {
				r += Vector3.Distance(V[i], c);
			}
			r /= n;
			var tan = Vector3.Cross(outward, Mathf.Abs(outward.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
			var bit = Vector3.Cross(outward, tan);
			var verts = new Vector3[n * 2 + 1];
			var norms = new Vector3[verts.Length];
			var tans = new Vector4[verts.Length];
			var uvs = new Vector2[verts.Length];
			var weights = new BoneWeight[verts.Length];
			var solid = new BoneWeight { boneIndex0 = bone, weight0 = 1f };
			for (int i = 0; i < n; i++) {
				var d = V[ring[i]] - c;
				verts[i] = V[ring[i]];
				float a = Mathf.Atan2(Vector3.Dot(d, bit), Vector3.Dot(d, tan));
				uvs[i] = new Vector2(Mathf.Cos(a) * 0.48f + 0.5f, Mathf.Sin(a) * 0.48f + 0.5f);
				weights[i] = w[ring[i]];
				verts[n + i] = c + d * 0.5f + outward * (r * 0.07f);
				uvs[n + i] = new Vector2(Mathf.Cos(a) * 0.24f + 0.5f, Mathf.Sin(a) * 0.24f + 0.5f);
				weights[n + i] = solid;
			}
			verts[n * 2] = c + outward * (r * 0.1f);
			uvs[n * 2] = new Vector2(0.5f, 0.5f);
			weights[n * 2] = solid;
			for (int i = 0; i < verts.Length; i++) {
				norms[i] = outward;
				tans[i] = new Vector4(tan.x, tan.y, tan.z, 1f);
			}
			var tris = new int[n * 9];
			float winding = 0f;
			for (int i = 0; i < n; i++) {
				int j = i == n - 1 ? 0 : i + 1;
				int t = i * 9;
				tris[t] = i;
				tris[t + 1] = j;
				tris[t + 2] = n + j;
				tris[t + 3] = i;
				tris[t + 4] = n + j;
				tris[t + 5] = n + i;
				tris[t + 6] = n + i;
				tris[t + 7] = n + j;
				tris[t + 8] = n * 2;
				winding += Vector3.Dot(Vector3.Cross(verts[j] - verts[i], verts[n + j] - verts[i]), outward);
			}
			if (winding < 0f) {
				for (int k = 0; k < tris.Length; k += 3) {
					int swap = tris[k + 1];
					tris[k + 1] = tris[k + 2];
					tris[k + 2] = swap;
				}
			}
			var mesh = new Mesh { name = "Cut Cap", vertices = verts, normals = norms, tangents = tans, uv = uvs, boneWeights = weights, bindposes = poses, triangles = tris };
			mesh.RecalculateBounds();
			cutCaps.Add(mesh);
			var go = new GameObject("Cut Cap") { layer = skin.gameObject.layer };
			go.transform.SetParent(skin.transform.parent, false);
			go.transform.SetLocalPositionAndRotation(skin.transform.localPosition, skin.transform.localRotation);
			go.transform.localScale = skin.transform.localScale;
			var smr = go.AddComponent<SkinnedMeshRenderer>();
			smr.bones = skin.bones;
			smr.rootBone = skin.bones[bone];
			smr.sharedMesh = mesh;
			smr.updateWhenOffscreen = true;
			smr.sharedMaterial = GrahamVRGoreInsides.CapMaterial != null ? GrahamVRGoreInsides.CapMaterial : assets != null && assets.cutCap != null ? assets.cutCap : assets != null ? assets.meat : null;
			smr.shadowCastingMode = ShadowCastingMode.Off;
			if (mark == null) return;
			var m = skin.bones[bone].localToWorldMatrix * poses[bone];
			var dir = m.MultiplyVector(outward);
			mark.SetPositionAndRotation(m.MultiplyPoint3x4(c), Quaternion.LookRotation(dir));
			if (sized != null) {
				sized.radius = r * dir.magnitude;
			}
		}

		private void ModelledWound(Transform at, GameObject[] caps, float fallbackRadius, int seed, bool windpipe, float shrink, float flare)
		{
			// Rebuilt from native code (token 0x06000149, RVA 0x3061970)
			if (at == null) return;
			Bounds b = default;
			bool any = false;
			foreach (var cap in caps) {
				var r = cap ? cap.GetComponent<Renderer>() : null;
				if (r == null) continue;
				if (!any) {
					b = r.bounds;
					any = true;
				} else {
					b.Encapsulate(r.bounds);
				}
			}
			float radius = fallbackRadius;
			if (any) {
				var e = b.extents;
				var sides = new float[] { e.x, e.y, e.z };
				Array.Sort(sides);
				radius = (sides[1] + sides[2]) * 0.5f * 0.97f;
			}
			var stump = GrahamVRGoreInsides.Stump(at, Mathf.Clamp(radius * shrink, 0.025f, 0.25f), seed, windpipe, flare);
			if (stump == null) return;
			if (any) {
				var off = b.center - at.position;
				var fwd = at.forward;
				stump.position = off - fwd * Vector3.Dot(off, fwd) + stump.position;
			}
			foreach (var cap in caps) {
				var r = cap ? cap.GetComponent<Renderer>() : null;
				if (r == null) continue;
				var mats = r.sharedMaterials;
				for (int i = 0; i < mats.Length; i++) {
					mats[i] = GrahamVRGoreInsides.CapMaterial;
				}
				r.sharedMaterials = mats;
			}
		}

		private void CapBone(GameObject[] caps, Transform mark, Vector2 uv, float share)
		{
			// Rebuilt from native code (token 0x0600014A, RVA 0x3061F44)
			foreach (var cap in caps) {
				var smr = cap != null ? cap.GetComponent<SkinnedMeshRenderer>() : null;
				var mesh = smr != null ? smr.sharedMesh : null;
				if (mesh == null || !mesh.isReadable) continue;
				var uvs = mesh.uv;
				var tris = mesh.triangles;
				var verts = mesh.vertices;
				var bw = mesh.boneWeights;
				var poses = mesh.bindposes;
				var bones = smr.bones;
				if (uvs.Length != verts.Length || bw.Length != uvs.Length) continue;
				for (int t = 0; t < tris.Length; t += 3) {
					var a = uvs[tris[t]];
					var b = uvs[tris[t + 1]];
					var c = uvs[tris[t + 2]];
					float det = (a.x - c.x) * (b.y - c.y) + (c.x - b.x) * (a.y - c.y);
					if (Mathf.Abs(det) < 1e-09f) continue;
					float l1 = ((uv.x - c.x) * (b.y - c.y) + (c.x - b.x) * (uv.y - c.y)) / det;
					float l2 = ((uv.x - c.x) * (c.y - a.y) + (a.x - c.x) * (uv.y - c.y)) / det;
					float l3 = 1f - l1 - l2;
					if (l1 < 0f || l2 < 0f || l3 < 0f) continue;
					int bone = bw[tris[t]].boneIndex0;
					if (bone >= bones.Length || bone >= poses.Length || bones[bone] == null) continue;
					var m = bones[bone].localToWorldMatrix * poses[bone];
					var p0 = m.MultiplyPoint3x4(verts[tris[t]]);
					var p1 = m.MultiplyPoint3x4(verts[tris[t + 1]]);
					var p2 = m.MultiplyPoint3x4(verts[tris[t + 2]]);
					var size = mesh.bounds.size;
					GrahamVRGoreFX.BoneStub(mark, p0 * l1 + p1 * l2 + p2 * l3, m.lossyScale.x * ((size.x + size.y + size.z - Mathf.Min(size.x, Mathf.Min(size.y, size.z))) * 0.5f / 0.92f) * share);
					return;
				}
			}
		}

		public void Pin()
		{
			// Rebuilt from native code (token 0x0600014B, RVA 0x30625D4)
			if (pins.Count > 0) return;
			var rigidbodyArray = new Rigidbody[] { pelvis, chest };
			if (rigidbodyArray.Length < 1) return;
			var local = 0;
			var num = rigidbodyArray.Length & 0xFFFFFFFF;
			while (true) {
				var rigidbody = rigidbodyArray[local];
				if (rigidbody != null) {
					pins.Add(rigidbody.gameObject.AddComponent<FixedJoint>());
				}
				if (local + 1 < (int)rigidbodyArray.Length) {
					local++;
					num = rigidbodyArray.Length;
					continue;
				}
				break;
			}
		}

		public void Unpin()
		{
			// Rebuilt from native code (token 0x0600014C, RVA 0x30627F4)
			foreach (var current in pins) {
				if (current == null) {
					continue;
				}
				UnityEngine.Object.Destroy(current);
			}
			var count = pins.Count;
			pins.Clear();
			if (count < 1) return;
		}

		public void AutoPull(Limb l)
		{
			// Rebuilt from native code (token 0x0600014D, RVA 0x30629AC)
			StartCoroutine(Pull(l, 1f));
		}

		public void AutoPull(Limb main, int part)
		{
			// Rebuilt from native code (token 0x0600014E, RVA 0x3062A70)
			if (main.parts.Length <= part) return;
			StartCoroutine(Pull(main.parts[(int)part], 1f));
		}

		public void AutoSplit()
		{
			// Rebuilt from native code (token 0x0600014F, RVA 0x3062AC8)
			StartCoroutine(PullApart(1f));
		}

		public void AutoPullAll()
		{
			// Rebuilt from native code (token 0x06000150, RVA 0x3062B70)
			StartCoroutine(PullAll());
		}

		private IEnumerator PullAll()
		{
			// Rebuilt from native code (token 0x06000151, RVA 0x3062B90; iterator 0x06000198, RVA 0x30F6EA8)
			yield return new WaitForSeconds(1f);
			foreach (var l in new Limb[] { armL, armR, legL, legR }) {
				for (int i = l.parts.Length - 1; i >= 0; i--) {
					yield return Pull(l.parts[i], 0.3f);
				}
				yield return Pull(l, 0.3f);
			}
			yield return Pull(head, 0.4f);
			yield return PullApart(0.6f);
		}

		private IEnumerator Pull(Limb l, float wait)
		{
			// Rebuilt from native code (token 0x06000152, RVA 0x30629D0; iterator 0x06000192, RVA 0x30F66B4)
			yield return new WaitForSeconds(wait);
			if (l.severed || l.root == null || chest == null || l.bodies.Length == 0) yield break;
			var j = l.root.GetComponent<ConfigurableJoint>();
			if (j == null || j.connectedBody == null) yield break;
			bool pinned = pins.Count > 0;
			Pin();
			var grip = l.bodies[l.bodies.Length - 1];
			var main = l.parent ?? l;
			var right = chest.transform.TransformDirection(chestRight).normalized;
			var front = chest.transform.TransformDirection(chestFront).normalized;
			var dir = grip.worldCenterOfMass - j.connectedBody.worldCenterOfMass;
			if (main == legL || main == legR) {
				dir = right * Mathf.Sign(Vector3.Dot(right, grip.worldCenterOfMass - chest.worldCenterOfMass)) * 0.7f + front * 0.5f + Vector3.up * 0.25f;
			}
			dir.Normalize();
			l.forced = true;
			var target = grip.position;
			var step = new WaitForFixedUpdate();
			float t = 0f;
			float after = 0f;
			while (grip != null && after < (l == head ? 7f : 1.1f)) {
				if (!l.severed && t > 10f) {
					ForceSever(l, true);
				}
				if (l.severed) {
					after += Time.fixedDeltaTime;
				}
				if (l == head && l.severed && after > 0.5f && (pulledSpine == null || pulledSpine.Done)) break;
				t += Time.fixedDeltaTime;
				target += dir * (l.severed ? 0.22f : 0.09f) * Time.fixedDeltaTime;
				grip.linearVelocity = Vector3.ClampMagnitude((target - grip.position) * 15f, 3f);
				grip.angularVelocity *= 0.8f;
				yield return step;
			}
			l.forced = false;
			if (!pinned) {
				Unpin();
			}
		}

		private IEnumerator PullApart(float wait)
		{
			// Rebuilt from native code (token 0x06000153, RVA 0x3062AEC)
			yield return new WaitForSeconds(wait);
			Vector3 rightW = default;
			WaitForFixedUpdate step;
			float t;
			float z;
			float x;
			float y;
			if (this.torsoSplit || this.chest == null) {
				yield break;
			} else {
				var vector3 = this.chest.transform.TransformDirection(this.chestRight);
				if (!(Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)) > 1e-05f)) {
					z = Vector3.zero.z;
					x = Vector3.zero.x;
					y = Vector3.zero.y;
				} else {
					z = vector3.z / Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
					x = vector3.x / Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
					y = vector3.y / Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
				}
				rightW.x = x;
				rightW.y = y;
				rightW.z = z;
				this.Unpin();
				this.ForceSplitTorso();
				step = new WaitForFixedUpdate();
				t = 0f;
				if (this.halfL == null || this.halfR == null) {
					yield break;
				} else {
					this.halfL.linearVelocity = new Vector3(rightW.x * -0.14f, rightW.y * -0.14f, rightW.z * -0.14f);
					this.halfR.linearVelocity = new Vector3(rightW.x * 0.14f, rightW.y * 0.14f, rightW.z * 0.14f);
					var angularVelocity = this.halfL.angularVelocity;
					this.halfL.angularVelocity = new Vector3(angularVelocity.x * 0.7f, angularVelocity.y * 0.7f, angularVelocity.z * 0.7f);
					var angularVelocity2 = this.halfR.angularVelocity;
					this.halfR.angularVelocity = new Vector3(angularVelocity2.x * 0.7f, angularVelocity2.y * 0.7f, angularVelocity2.z * 0.7f);
					yield return step;
					while (true) {
						var fixedDeltaTime = Time.fixedDeltaTime;
						var local = t + fixedDeltaTime;
						t += fixedDeltaTime;
						if (!(local < 3.5f)) {
							yield break;
						}
						if (this.halfL == null || this.halfR == null) {
							yield break;
						}
						this.halfL.linearVelocity = new Vector3(rightW.x * -0.14f, rightW.y * -0.14f, rightW.z * -0.14f);
						this.halfR.linearVelocity = new Vector3(rightW.x * 0.14f, rightW.y * 0.14f, rightW.z * 0.14f);
						angularVelocity = this.halfL.angularVelocity;
						this.halfL.angularVelocity = new Vector3(angularVelocity.x * 0.7f, angularVelocity.y * 0.7f, angularVelocity.z * 0.7f);
						angularVelocity2 = this.halfR.angularVelocity;
						this.halfR.angularVelocity = new Vector3(angularVelocity2.x * 0.7f, angularVelocity2.y * 0.7f, angularVelocity2.z * 0.7f);
						yield return step;
					}
				}
			}
		}

		public void Paint(Color c)
		{
			// Rebuilt from native code (token 0x06000154, RVA 0x305ACD4)
			skinColour = c;
			float num;
			float num2;
			float num3;
			float num4;
			if (lining != null) {
				if (!(bloodTarget > 0)) {
					num = c.r * 0.3f;
					num2 = c.g * 0.3f;
					num3 = c.b * 0.3f;
					num4 = 1f;
				} else {
					num = GrahamVRGoreRagdoll.Flesh.r;
					num2 = GrahamVRGoreRagdoll.Flesh.g;
					num3 = GrahamVRGoreRagdoll.Flesh.b;
					num4 = GrahamVRGoreRagdoll.Flesh.a;
				}
				lining.color = new Color(num, num2, num3, num4);
			}
			var materialPropertyBlock = new MaterialPropertyBlock();
			var componentsInChildren = GetComponentsInChildren<SkinnedMeshRenderer>(true);
			if (componentsInChildren.Length < 1) return;
			var local = 0;
			int num5;
			while (true) {
				var skinnedMeshRenderer = componentsInChildren[local];
				var sharedMaterials = skinnedMeshRenderer.sharedMaterials;
				if (sharedMaterials.Length < 1) {
					num5 = local;
				} else {
					var local2 = 0;
					var local3 = local;
					var num6 = sharedMaterials.Length & 0xFFFFFFFF;
					while (true) {
						if (sharedMaterials[local2] != null) {
							if (sharedMaterials[local2].HasProperty("_ColorMap")) {
								skinnedMeshRenderer.GetPropertyBlock(materialPropertyBlock, local2);
								materialPropertyBlock.SetColor("_Color", c);
								skinnedMeshRenderer.SetPropertyBlock(materialPropertyBlock, local2);
							}
						}
						if (local2 + 1 < (int)sharedMaterials.Length) {
							local2++;
							num6 = sharedMaterials.Length;
							continue;
						}
						break;
					}
					num5 = local3;
				}
				if (num5 + 1 < componentsInChildren.Length) {
					local = num5 + 1;
					continue;
				}
				break;
			}
		}

		private void FindHands()
		{
			// Rebuilt from native code (token 0x06000155, RVA 0x3062C04)
			if (Time.unscaledTime < nextHandSearch) return;
			nextHandSearch = Time.unscaledTime + 1f;
			var count = hands.Count;
			hands.Clear();
			if (!(count < 1)) {
			}
			var objectsByType = UnityEngine.Object.FindObjectsByType<GrahamVRGrabPhysics>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			for (int local = 0; local < objectsByType.Length; local++) {
				var grahamVRGrabPhysics = objectsByType[(int)local];
				if (grahamVRGrabPhysics.GetComponentInParent<GrahamVR.Networking.GrahamVRNetworkPlayer>() == null) {
					hands.Add(grahamVRGrabPhysics);
				}
			}
			if (rig != null) return;
			var objectsByType2 = UnityEngine.Object.FindObjectsByType<GrahamVRPhysicsRig>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			for (int local2 = 0; local2 < objectsByType2.Length; local2++) {
				var grahamVRPhysicsRig = objectsByType2[(int)local2];
				if (grahamVRPhysicsRig.GetComponentInParent<GrahamVR.Networking.GrahamVRNetworkPlayer>() == null) {
					rig = grahamVRPhysicsRig;
					return;
				}
			}
		}

		private static bool Holds(GrahamVRGrabPhysics h, Rigidbody[] bodies)
		{
			// Rebuilt from native code (token 0x06000156, RVA 0x3062EF4)
			bool num;
			if (!(h == null || !h.isGrabbing)) {
				if (!(h.fixedJoint == null)) {
					var connectedBody = h.fixedJoint.connectedBody;
					if (connectedBody != null) {
						num = (int)System.Array.IndexOf<Rigidbody>(bodies, connectedBody) >= 0;
						return num;
					}
				}
			}
			num = false;
			return num;
		}

		private void FindHeld()
		{
			// Rebuilt from native code (token 0x06000157, RVA 0x306300C)
			var count = held.Count;
			held.Clear();
			if (!(count < 1)) {
			}
			foreach (var current in hands) {
				if (current == null || !current.isGrabbing) {
					continue;
				}
				if (current.fixedJoint == null) {
					continue;
				}
				if (current.fixedJoint.connectedBody == null) {
					continue;
				}
				held.Add(current.fixedJoint.connectedBody);
			}
			foreach (var current2 in grips) {
				if (current2 == null) {
					continue;
				}
				held.Add(current2);
			}
		}

		private bool Held(Rigidbody[] bodies)
		{
			// Rebuilt from native code (token 0x06000158, RVA 0x306346C)
			foreach (var rb in held) {
				if (Array.IndexOf(bodies, rb) >= 0) return true;
			}
			return ExtraHeld != null && ExtraHeld(bodies);
		}

		private bool Gripped(Limb l)
		{
			// Rebuilt from native code (token 0x06000159, RVA 0x30635F8)
			if (l.forced) return true;
			var main = l.parent ?? l;
			if (main.parts.Length == 0) return Held(l.bodies);
			int cut = main.chain.Length;
			foreach (var part in main.parts) {
				if (part.severed) {
					cut = Mathf.Min(cut, part.segment);
				}
			}
			int count = 0;
			int hi = -1;
			int lo = int.MaxValue;
			foreach (var rb in held) {
				int i = Array.IndexOf(main.chain, rb);
				if (i < 0) continue;
				if (i < cut) {
					count++;
				}
				hi = Mathf.Max(hi, i);
				lo = Mathf.Min(lo, i);
			}
			if (l.parent != null) return hi > lo && l.segment == hi;
			if (count > 0 && !(hi > lo && hi < cut)) return true;
			return ExtraHeld != null && ExtraHeld(l.bodies);
		}

		private void Rumble(Rigidbody[] bodies, float amplitude, float seconds)
		{
			// Rebuilt from native code (token 0x0600015A, RVA 0x3063874)
			if (!GrahamVR.Networking.GrahamVRSettingsData.Haptics) return;
			foreach (var current in hands) {
				if (!GrahamVRGoreRagdoll.Holds(current, bodies)) {
					continue;
				}
				var deviceAtXRNode = UnityEngine.XR.InputDevices.GetDeviceAtXRNode((current.eh != easyInputs.EasyHand.LeftHand ? UnityEngine.XR.XRNode.RightHand : UnityEngine.XR.XRNode.LeftHand));
				deviceAtXRNode.SendHapticImpulse(0, amplitude, seconds);
			}
		}

		private Vector3 ControllerOf(GrahamVRGrabPhysics h)
		{
			// Rebuilt from native code (token 0x0600015B, RVA 0x3063A68)
			Transform leftController;
			if (rig != null) {
				if (h.eh == easyInputs.EasyHand.LeftHand) {
					leftController = rig.leftController;
				} else {
					leftController = rig.rightController;
				}
				var transform2 = leftController;
				if (transform2 != null) {
					return transform2.position;
				}
			}
			return h.transform.position;
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x0600015C, RVA 0x3063B54)
			FindHands();
			FindHeld();
			var fixedDeltaTime = Time.fixedDeltaTime;
			var limbArray = limbs;
			if (limbArray.Length < 1) {
				if (torsoSplit) return;
			} else {
				var local = 0;
				do {
					var limb = limbArray[(int)local];
					if (!(limb.severed || limb.root == null)) {
						var configurableJoint = limb.root.GetComponent<ConfigurableJoint>();
						if (!(configurableJoint == null || configurableJoint.connectedBody == null)) {
							var currentForce = configurableJoint.currentForce;
							limb.force = limb.force + (Mathf.Sqrt(currentForce.z * currentForce.z + (currentForce.x * currentForce.x + currentForce.y * currentForce.y)) - limb.force) * 0.35f;
							if (!Gripped(limb)) {
								limb.heldFor = 0f;
								if (!Stretch(limb, configurableJoint, false, fixedDeltaTime)) {
									limb.overFor = 0f;
								}
							} else {
								var local2 = fixedDeltaTime + limb.heldFor;
								limb.heldFor = fixedDeltaTime + limb.heldFor;
								if (!Stretch(limb, configurableJoint, (local2 > holdBeforeTear), fixedDeltaTime)) {
									if (!(limb.heldFor > holdBeforeTear) || !(limb.stretch > (maxStretch * limb.give * 0.6f))) {
										limb.overFor = 0f;
									} else if (!(limb.force > limb.breakForce)) {
										limb.overFor = 0f;
										if (!(!(limb.force > (limb.breakForce * 1.2f)))) {
											Sever(limb, true);
										}
									} else {
										var local3 = fixedDeltaTime + limb.overFor;
										limb.overFor = fixedDeltaTime + limb.overFor;
										if (!(local3 > 0.05f)) {
											if (!(!(limb.force > (limb.breakForce * 1.2f)))) {
												Sever(limb, true);
											}
										} else {
											Sever(limb, true);
										}
									}
								}
							}
						}
					}
					local++;
				} while (local < limbArray.Length);
				if (torsoSplit) return;
			}
			if (pelvis == null) return;
			var rigidbodyArray = new Rigidbody[] { pelvis, spine, chest };
			var action = new Action(SplitTorso);
			CheckSplit(rigidbodyArray, ref splitBaseTorso, action);
		}

		private bool Stretch(Limb l, ConfigurableJoint j, bool pulling, float dt)
		{
			// Rebuilt from native code (token 0x0600015D, RVA 0x306400C)
			if (l.stretchJoint != j) {
				l.stretchJoint = j;
				l.slack = 0f;
				var anchor = j.transform.TransformPoint(j.anchor);
				j.autoConfigureConnectedAnchor = false;
				j.connectedAnchor = j.connectedBody.transform.InverseTransformPoint(anchor);
				var drive = new JointDrive { positionSpring = stretchSpring, positionDamper = stretchDamper, maximumForce = float.MaxValue };
				j.xDrive = j.yDrive = j.zDrive = drive;
				j.targetPosition = Vector3.zero;
			}
			float max = maxStretch * l.give;
			l.slack = Mathf.MoveTowards(l.slack, pulling ? max : 0f, (pulling ? 2.5f : 0.6f) * dt);
			var motion = l.slack > 0.002f ? ConfigurableJointMotion.Limited : ConfigurableJointMotion.Locked;
			if (j.xMotion != motion) {
				j.xMotion = j.yMotion = j.zMotion = motion;
			}
			if (l.slack > 0.002f) {
				j.linearLimit = new SoftJointLimit { limit = l.slack };
			}
			var a = j.transform.TransformPoint(j.anchor);
			var b = j.connectedBody.transform.TransformPoint(j.connectedAnchor);
			l.stretch = Vector3.Distance(a, b);
			float ratio = l.stretch / Mathf.Max(max, 0.01f);
			if (pulling && ratio > 0.2f) {
				Rumble(l.bodies, Mathf.Lerp(0.12f, 0.67f, ratio), 0.05f);
			}
			if (pulling && ratio > 0.5f && Time.time > l.nextCreak && assets != null) {
				GrahamVRGoreFX.Sound(assets.squelch, a, ratio * 0.35f + 0.25f);
				l.nextCreak = Time.time + Mathf.Lerp(0.35f, 0.12f, ratio);
			}
			l.taughtFor = pulling && ratio > 0.85f ? l.taughtFor + dt : 0f;
			if (l.taughtFor < snapAfter || blockAutoSever) return false;
			var dir = (a - b).sqrMagnitude > 1e-06f ? (a - b).normalized : Vector3.up;
			var root = l.root;
			var pb = j.connectedBody;
			Sever(l, true);
			if (root != null) {
				root.AddForce(dir * 2.2f, ForceMode.VelocityChange);
			}
			if (pb != null) {
				pb.AddForce(dir * -1.2f, ForceMode.VelocityChange);
			}
			return true;
		}

		private void CheckSplit(Rigidbody[] bodies, ref float baseDist, Action split)
		{
			// Rebuilt from native code (token 0x0600015E, RVA 0x3064724)
			GrahamVRGrabPhysics a = null;
			GrahamVRGrabPhysics b = null;
			foreach (var h in hands) {
				if (!Holds(h, bodies)) continue;
				if (a == null) {
					a = h;
					continue;
				}
				if (h.eh == a.eh) continue;
				b = h;
				break;
			}
			if (a == null || b == null) {
				baseDist = -1f;
				return;
			}
			var right = chest.transform.TransformDirection(chestRight).normalized;
			float da = Vector3.Dot(right, a.transform.position - chest.position);
			float db = Vector3.Dot(right, b.transform.position - chest.position);
			if (da * db >= 0f || Mathf.Min(Mathf.Abs(da), Mathf.Abs(db)) < 0.03f) {
				baseDist = -1f;
				return;
			}
			float d = Mathf.Abs(Vector3.Dot(right, ControllerOf(a) - ControllerOf(b)));
			if (baseDist < 0f) {
				baseDist = d;
				return;
			}
			float grown = d - Mathf.Min(baseDist, d);
			baseDist = Mathf.Min(baseDist, d);
			if (!(grown > splitPull)) return;
			baseDist = -1f;
			split();
		}

		private void Bloody(float amount)
		{
			// Rebuilt from native code (token 0x0600015F, RVA 0x305B650)
			bloodTarget = (amount * 1.6f + bloodTarget > 1f ? 1f : amount * 1.6f + bloodTarget);
			if (lining == null) return;
			lining.color = GrahamVRGoreRagdoll.Flesh;
		}

		private void Bleed(Transform at, float radius)
		{
			// Rebuilt from native code (token 0x06000160, RVA 0x3064C28)
			if (at == null) return;
			var list = cuts;
			var cut = new Cut { at = at, radius = radius, born = Time.time };
			var quaternion = Quaternion.Inverse(at.rotation);
			var quaternion2 = Quaternion.FromToRotation(Vector3.up, Vector3.down);
			cut.frame = new Quaternion(quaternion.w * quaternion2.x + quaternion.x * quaternion2.w + quaternion.y * quaternion2.z - quaternion.z * quaternion2.y, quaternion.y * quaternion2.w + quaternion.w * quaternion2.y + quaternion.z * quaternion2.x - quaternion.x * quaternion2.z, quaternion.w * quaternion2.z + quaternion.z * quaternion2.w + quaternion.x * quaternion2.y - quaternion.y * quaternion2.x, quaternion.w * quaternion2.w - quaternion.x * quaternion2.x - quaternion.y * quaternion2.y - quaternion.z * quaternion2.z);
			list.Add(cut);
			fursDirty = true;
		}

		private Transform Piece(Transform t)
		{
			// Rebuilt from native code (token 0x06000161, RVA 0x3064EC4)
			var transform = t;
			while (transform != null) {
				if (transform.parent == null) {
					break;
				}
				if (transform.parent == this.transform) {
					break;
				}
				if (transform.parent == debris) {
					break;
				}
				transform = transform.parent;
			}
			return transform;
		}

		private void AddFur(Renderer r, Transform piece)
		{
			// Rebuilt from native code (token 0x06000162, RVA 0x3065010)
			var mats = r.sharedMaterials;
			var slots = new List<int>();
			for (int i = 0; i < mats.Length; i++) {
				if (mats[i] != null && mats[i].HasProperty("_DeadAmount")) {
					slots.Add(i);
				}
			}
			if (slots.Count == 0) return;
			var centre = r.bounds.center;
			var near = cuts.FindAll(c => Piece(c.at) == piece);
			near.Sort((a, b) => (a.at.position - centre).sqrMagnitude.CompareTo((b.at.position - centre).sqrMagnitude));
			if (near.Count > 6) {
				near.RemoveRange(6, near.Count - 6);
			}
			furs.Add(new Fur { r = r, slots = slots.ToArray(), cuts = near.ToArray() });
		}

		private void FindFurs()
		{
			// Rebuilt from native code (token 0x06000163, RVA 0x3065498)
			fursDirty = false;
			furs.Clear();
			cuts.RemoveAll(c => c.at == null);
			foreach (var s in seamSkins) {
				if (s.smr == null || !s.smr.gameObject.activeInHierarchy) continue;
				var bones = s.smr.bones;
				var counts = new int[bones.Length];
				int best = 0;
				for (int i = 0; i < s.w.Length; i += 5) {
					int bone = s.w[i].boneIndex0;
					if (bone >= counts.Length) continue;
					counts[bone]++;
					if (counts[bone] > counts[best]) {
						best = bone;
					}
				}
				AddFur(s.smr, Piece(bones.Length > 0 && bones[best] != null ? bones[best] : s.smr.transform));
			}
			if (debris == null) return;
			foreach (var mr in debris.GetComponentsInChildren<MeshRenderer>()) {
				AddFur(mr, Piece(mr.transform));
			}
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000164, RVA 0x30659DC)
			if (cuts.Count == 0 || assets == null || assets.skinBlood == null) return;
			if (fursDirty) {
				FindFurs();
			}
			if (bloodBlock == null) {
				bloodBlock = new MaterialPropertyBlock();
			}
			bloodNow = Mathf.MoveTowards(bloodNow, bloodTarget, Time.deltaTime * 0.6f);
			float now = Time.time;
			foreach (var f in furs) {
				if (f.r == null) continue;
				int n = 0;
				foreach (var c in f.cuts) {
					if (c.at == null) continue;
					float age = now - c.born;
					float fresh = Mathf.Pow(1f - Mathf.Clamp01(age / 1.5f), 3f);
					cutSpace[n] = Matrix4x4.TRS(c.at.position, c.at.rotation * c.frame, Vector3.one * (Mathf.Lerp(0.45f, 1f, 1f - fresh) * c.radius)).inverse;
					cutInfo[n].z = 0f;
					cutInfo[n].y = 0f;
					cutInfo[n].x = Mathf.SmoothStep(0f, 1f, (age - 0.4f) / 9f);
					n++;
				}
				for (int i = n; i < 6; i++) {
					cutSpace[i] = Matrix4x4.identity;
					cutInfo[i] = Vector4.zero;
				}
				foreach (int slot in f.slots) {
					f.r.GetPropertyBlock(bloodBlock, slot);
					bloodBlock.SetFloat("_isDead", n > 0 ? 1f : 0f);
					bloodBlock.SetFloat("_DeadAmount", Mathf.Lerp(0.15f, 0.42f, bloodNow));
					bloodBlock.SetTexture("_DeadOverlay", assets.skinBlood);
					bloodBlock.SetVector("_DeadOverlay_ST", new Vector4(1.7f, 1.7f, 0f, 0f));
					bloodBlock.SetFloat("_GoreWoundCount", n);
					bloodBlock.SetMatrixArray("_GoreWounds", cutSpace);
					bloodBlock.SetVectorArray("_GoreWoundInfo", cutInfo);
					f.r.SetPropertyBlock(bloodBlock, slot);
				}
			}
		}

		public void Sever(Limb l, bool byHand)
		{
			// Rebuilt from native code (token 0x06000165, RVA 0x3053630)
			if (l.severed || l.root == null) return;
			if (blockAutoSever && !forcing) return;
			l.severed = true;
			if (byHand) {
				Rumble(l.bodies, 1f, 0.22f);
			}
			var parent = l.parent;
			if (parent != null) {
				SplitSkin(l);
				foreach (var other in limbs) {
					if (other == l || Array.IndexOf(other.bodies, l.root) < 0) continue;
					other.bodies = Array.FindAll(other.bodies, x => Array.IndexOf(l.bodies, x) < 0);
				}
			}
			ApplySeams();
			Bloody(parent == null ? 0.35f : 0.15f);
			var j = l.root.GetComponent<ConfigurableJoint>();
			if (j != null) {
				Destroy(j);
			}
			l.root.transform.SetParent(debris, true);
			foreach (var cap in l.stumpCaps) {
				if (cap) {
					cap.SetActive(true);
				}
			}
			foreach (var cap in l.endCaps) {
				if (cap) {
					cap.SetActive(true);
				}
			}
			var A = assets;
			var at = l.stump != null ? l.stump.position : l.root.position;
			var dir = l.stump != null ? l.stump.forward : Vector3.up;
			if (A != null) {
				GrahamVRGoreFX.Sound(A.tear, at, 1f);
				GrahamVRGoreFX.Sound(A.bone_, at, 0.9f);
				GrahamVRGoreFX.Sound(A.blood, at, 0.7f);
			}
			GrahamVRGoreFX.Burst(at, dir, parent == null ? 110 : 60, parent == null ? 1.3f : 1f, debris);
			if (l.end != null) {
				GrahamVRGoreFX.Burst(l.end.position, l.end.forward, 25, 0.8f, debris);
			}
			GrahamVRGoreFX.Spurt(l.stump, 16f, 1.4f);
			GrahamVRGoreFX.Spurt(l.end, 9f, 1f);
			if (parent != null) {
				GrahamVRGoreFX.BoneStub(l.stump, l.stump.position, l.radius * 0.36f);
				GrahamVRGoreFX.BoneStub(l.end, l.end.position, l.radius * 0.3f);
			} else if (l != head) {
				bool leg = l != armL && l != armR;
				var uv = l == armL ? new Vector2(0.524f, 0.529f) : l == armR ? new Vector2(0.476f, 0.529f) : new Vector2(0.5f, 0.569f);
				if (!GrahamVRGoreInsides.Ready) {
					CapBone(l.stumpCaps, l.stump, uv, leg ? 0.15f : 0.17f);
					CapBone(l.endCaps, l.end, uv, leg ? 0.13f : 0.15f);
				}
			}
			int seed = goreSeed + Array.IndexOf(limbs, l) * 2;
			ModelledWound(l.stump, l.stumpCaps, (l == head ? l.radius / 0.6f : l.radius) * (l == head ? 1.5f : 1.08f), seed + 11, l == head, l == head ? 0.94f : 0.97f, 1f);
			ModelledWound(l.end, l.endCaps, (l == head ? l.radius / 0.6f : l.radius) * (l == head ? 1.3f : 1.08f), seed + 12, false, l == head ? 0.88f : 0.97f, 1f);
			float bleed = Mathf.Clamp(l.radius * 3.3f, 0.14f, 0.28f);
			Bleed(l.stump, bleed);
			Bleed(l.end, bleed);
			GrahamVRGoreFX.Pool(l.stump, 14f);
			GrahamVRGoreFX.Pool(l.end, 12f);
			GrahamVRGoreFX.Meat(at, dir, 3, debris);
			GrahamVRGoreFX.Strands(l.stump, l.end, parent != null ? 7 : l == head ? 10 : 13, debris, l.radius, parent != null ? 2 : 3);
			if (l == head && byHand && !torsoSplit && chest != null && spineBones.Length >= 2) {
				pulledSpine = GrahamVRGoreSpine.Begin(head.root, head.end, head.stump, spineBones, chest.transform.TransformDirection(chestFront), debris, TorsoColliders());
				if (pulledSpine != null) {
					pulledSpine.Popped = () => Rumble(head.bodies, 0.6f, 0.05f);
				}
			}
			Severed?.Invoke(l);
		}

		private Collider[] TorsoColliders()
		{
			// Rebuilt from native code (token 0x06000166, RVA 0x30663B0)
			var list = new List<Collider>();
			var rigidbodyArray = new Rigidbody[] { pelvis, spine, chest, halfL, halfR };
			if (!(rigidbodyArray.Length < 1)) {
				var local = 0;
				var num = rigidbodyArray.Length & 0xFFFFFFFF;
				while (true) {
					var rigidbody = rigidbodyArray[local];
					if (rigidbody != null) {
						list.AddRange(rigidbody.GetComponentsInChildren<Collider>());
					}
					if (local + 1 < (int)rigidbodyArray.Length) {
						local++;
						num = rigidbodyArray.Length;
						continue;
					}
					break;
				}
			}
			return list.ToArray();
		}

		public void SplitTorso()
		{
			// Rebuilt from native code (token 0x06000167, RVA 0x3054444)
			if (torsoSplit || chest == null) return;
			if (blockAutoSever && !forcing) return;
			torsoSplit = true;
			Rumble(new Rigidbody[] { pelvis, spine, chest }, 1f, 0.3f);
			var top = spineBones.Length >= 2 ? spineBones[0] : null;
			var bottom = spineBones.Length >= 2 ? spineBones[spineBones.Length - 1] : null;
			float torsoLen = top != null && bottom != null ? Vector3.Distance(top.position, bottom.position) : 0.3f;
			var centre = top == null || bottom == null ? chest.position : (top.position + bottom.position) * 0.5f;
			TorsoSplitOpen?.Invoke();
			foreach (var s in seamSkins) {
				s.side = s.smr == null ? 0 : s.smr == torsoL ? 1 : s.smr == torsoR ? 2 : 0;
			}
			ApplySeams();
			Bloody(0.6f);
			if (pulledSpine != null && !pulledSpine.Done) {
				pulledSpine.ReleaseAll();
			}
			var A = assets;
			var rightW = chest.transform.TransformDirection(chestRight).normalized;
			var frontW = chest.transform.TransformDirection(chestFront).normalized;
			var chestUpW = Vector3.Cross(frontW, rightW).normalized;
			var spinePos = (spine != null ? spine : chest).position;
			var vel = chest.linearVelocity;
			float mass = (pelvis ? pelvis.mass : 0f) + (spine ? spine.mass : 0f) + chest.mass;
			var map = new Dictionary<GameObject, GameObject>();
			halfL = MakeHalf("Torso Left", torsoL, torsoMidL, torsoCapsL, mass * 0.5f, vel, map);
			halfR = MakeHalf("Torso Right", torsoR, torsoMidR, torsoCapsR, mass * 0.5f, vel, map);
			var halves = new List<Collider>();
			halves.AddRange(halfL.GetComponentsInChildren<Collider>());
			halves.AddRange(halfR.GetComponentsInChildren<Collider>());
			foreach (var l in limbs) {
				foreach (var rb in l.bodies) {
					if (rb == null) continue;
					foreach (var c in rb.GetComponentsInChildren<Collider>()) {
						foreach (var other in halves) {
							Physics.IgnoreCollision(c, other);
						}
					}
				}
			}
			if (pulledSpine != null) {
				pulledSpine.PassThrough(halves);
			}
			LiveSkins();
			Reattach(armL, halfL);
			Reattach(legL, halfL);
			Reattach(armR, halfR);
			Reattach(legR, halfR);
			Reattach(head, halfL);
			if (!head.severed) {
				foreach (var cap in head.endCaps) {
					if (cap) {
						cap.SetActive(true);
					}
				}
			}
			foreach (var l in new Limb[] { armL, legL, head }) {
				if (l.stump) {
					l.stump.SetParent(halfL.transform, true);
				}
			}
			foreach (var l in new Limb[] { armR, legR }) {
				if (l.stump) {
					l.stump.SetParent(halfR.transform, true);
				}
			}
			foreach (var l in limbs) {
				for (int i = 0; i < l.stumpCaps.Length; i++) {
					if (l.stumpCaps[i] && map.TryGetValue(l.stumpCaps[i], out var copy)) {
						l.stumpCaps[i] = copy;
					}
				}
			}
			TransferHands(new Rigidbody[] { pelvis, spine, chest }, halfL, halfR, rightW, centre);
			foreach (var go in new GameObject[] { torsoL ? torsoL.gameObject : null, torsoR ? torsoR.gameObject : null, torsoMidL, torsoMidR }) {
				if (go) {
					go.SetActive(false);
				}
			}
			foreach (var cap in torsoCapsL) {
				if (cap) {
					cap.SetActive(false);
				}
			}
			foreach (var cap in torsoCapsR) {
				if (cap) {
					cap.SetActive(false);
				}
			}
			KillBody(chest);
			KillBody(spine);
			KillBody(pelvis);
			pelvis = null;
			spine = null;
			chest = null;
			halfL.AddForce(rightW * -1.8f + Vector3.up * 0.5f, ForceMode.VelocityChange);
			halfR.AddForce(rightW * 1.8f + Vector3.up * 0.5f, ForceMode.VelocityChange);
			if (A != null && A.organMaterial != null && !GrahamVRGoreInsides.Ready) {
				var rot = Quaternion.LookRotation(frontW, chestUpW);
				float size = torsoLen / 0.45f;
				GrahamVRGoreFX.Organ("Heart", P(0.04f, 0.02f, 0.08f), rot, size, vel + frontW * 0.8f, debris, halfR, 7f);
				GrahamVRGoreFX.Organ("LungR", P(-0.17f, 0.06f, 0.02f), rot, size, vel, debris, halfL, 0f);
				GrahamVRGoreFX.Organ("LungL", P(0.17f, 0.06f, 0.02f), rot, size, vel, debris, halfR, 0f);
				GrahamVRGoreFX.Organ("Liver", P(-0.08f, -0.2f, 0.08f), rot, size, vel + frontW * 0.5f, debris, halfL, 0f);
				GrahamVRGoreFX.Organ("Stomach", P(0.1f, -0.22f, 0.08f), rot, size, vel + frontW * 0.5f, debris, halfR, 0f);
				GrahamVRGoreFX.Organ("Kidney", P(-0.1f, -0.36f, -0.04f), rot, size, vel, debris, halfL, 0f);
				GrahamVRGoreFX.Organ("Kidney", P(0.1f, -0.36f, -0.04f), rot * Quaternion.Euler(0f, 180f, 0f), size, vel, debris, halfR, 0f);
				GrahamVRGoreFX.Organ("Guts", P(0f, -0.48f, 0.1f), rot, size, vel + frontW * 1.2f, debris, null, 0f);
			}
			var gutsAt = spinePos + frontW * 0.05f;
			if (A != null) {
				GrahamVRGoreFX.Sound(A.guts, gutsAt, 1f);
				GrahamVRGoreFX.Sound(A.squelch, centre, 1f);
				GrahamVRGoreFX.Sound(A.tear, centre, 1f);
				GrahamVRGoreFX.Sound(A.bone_, centre, 0.8f);
			}
			GrahamVRGoreFX.Meat(gutsAt, frontW, 5, debris);
			GrahamVRGoreFX.Burst(gutsAt, frontW, 160, 1.5f, debris);
			GrahamVRGoreFX.Burst(centre, rightW, 35, 1f, debris);
			GrahamVRGoreFX.Burst(centre, -rightW, 35, 1f, debris);
			var woundL = Wound(halfL, centre, rightW);
			var woundR = Wound(halfR, centre, -rightW);
			for (int i = -1; i < 2; i++) {
				var p = centre + chestUpW * (torsoLen * i * 0.33f);
				var wl = Wound(halfL, p, rightW);
				var wr = Wound(halfR, p, -rightW);
				Bleed(wl, 0.24f);
				Bleed(wr, 0.24f);
				GrahamVRGoreFX.Spurt(wl, 9f - (i + i), 0.6f);
				GrahamVRGoreFX.Spurt(wr, 9f - (i + i), 0.6f);
			}
			GrahamVRGoreFX.Spurt(woundL, 14f, 1.3f);
			GrahamVRGoreFX.Spurt(woundR, 14f, 1.3f);
			GrahamVRGoreFX.Pool(woundL, 16f);
			GrahamVRGoreFX.Pool(woundR, 16f);
			if (!head.severed && torsoCapsR != null) {
				foreach (var cap in torsoCapsR) {
					if (!cap) continue;
					if (Array.IndexOf(head.stumpCaps, map.TryGetValue(cap, out var copy) ? copy : cap) < 0) continue;
					var rend = copy ? copy.GetComponent<Renderer>() : null;
					if (rend == null) continue;
					var neck = Wound(halfR, rend.bounds.center, chestUpW);
					ModelledWound(neck, new GameObject[] { copy }, 0.05f, goreSeed + 41, false, 0.8f, 0.8f);
					GrahamVRGoreFX.Spurt(neck, 10f, 0.9f);
					Bleed(neck, 0.16f);
				}
			}
			GrahamVRGoreFX.Strands(woundL, woundR, 24, debris, 0.15f, 7);
			if (A == null) return;
			var insideL = GrahamVRGoreInsides.Build(halfL, torsoMidL ? halfL.transform.Find(torsoMidL.name) : null, centre, rightW, chestUpW, frontW, goreSeed << 1, false);
			var insideR = GrahamVRGoreInsides.Build(halfR, torsoMidR ? halfR.transform.Find(torsoMidR.name) : null, centre, -rightW, chestUpW, frontW, (goreSeed << 1) | 1, true);
			GrahamVRGoreInsides.Bridge(insideL, insideR, torsoLen);
			CutInsides(halfL, centre, rightW, chestUpW, frontW, A, torsoLen, pulledSpine is null, insideL == null);
			CutInsides(halfR, centre, -rightW, chestUpW, frontW, A, torsoLen, false, insideR == null);

			Vector3 P(float r, float u, float f) {
				return centre + (rightW * r + chestUpW * u + frontW * f) * torsoLen;
			}
		}

		private int Side(Limb l)
		{
			// Rebuilt from native code (token 0x06000168, RVA 0x305DCEC)
			if ((l.parent == null ? l : l.parent) == armR || (l.parent == null ? l : l.parent) == legR) {
				return 2;
			}
			return 1;
		}

		private void LiveSkins()
		{
			// Rebuilt from native code (token 0x06000169, RVA 0x3066DC4)
			var torso = new HashSet<Rigidbody> { pelvis, spine, chest };
			var maps = new Dictionary<Transform, Transform>[] { new Dictionary<Transform, Transform>(), new Dictionary<Transform, Transform>() };
			var halves = new Rigidbody[] { halfL, halfR };
			foreach (var s in seamSkins) {
				if (s.smr == null) continue;
				int side;
				if (s.side >= 1) {
					side = s.side - 1;
				} else {
					var counts = new Dictionary<Rigidbody, int>();
					int bestCount = 0;
					Rigidbody best = null;
					for (int i = 0; i < s.w.Length; i += 5) {
						var rb = s.owner[s.w[i].boneIndex0];
						if (rb == null) continue;
						counts.TryGetValue(rb, out int c);
						counts[rb] = ++c;
						if (c > bestCount) {
							bestCount = c;
							best = rb;
						}
					}
					side = 0;
					foreach (var l in limbs) {
						if (l.parent != null || Array.IndexOf(l.chain, best) < 0) continue;
						side = l == armR || l == legR ? 1 : 0;
					}
				}
				var bones = s.smr.bones;
				for (int i = 0; i < bones.Length; i++) {
					if (bones[i] == null || s.owner[i] == null || !torso.Contains(s.owner[i])) continue;
					bones[i] = On(side, bones[i]);
				}
				s.owner = (Rigidbody[])s.owner.Clone();
				for (int i = 0; i < s.owner.Length; i++) {
					if (s.owner[i] != null && torso.Contains(s.owner[i])) {
						s.owner[i] = halves[side];
					}
				}
				var smr = s.smr;
				if (s.side == 0) {
					smr.bones = bones;
					continue;
				}
				var go = new GameObject(smr.name) { layer = smr.gameObject.layer };
				go.transform.SetPositionAndRotation(smr.transform.position, smr.transform.rotation);
				go.transform.localScale = smr.transform.lossyScale;
				go.transform.SetParent(halves[side].transform, true);
				var live = go.AddComponent<SkinnedMeshRenderer>();
				live.bones = bones;
				live.rootBone = On(side, chest.transform);
				live.sharedMesh = smr.sharedMesh;
				live.sharedMaterials = smr.sharedMaterials;
				live.updateWhenOffscreen = true;
				live.quality = smr.quality;
				live.shadowCastingMode = smr.shadowCastingMode;
				live.receiveShadows = smr.receiveShadows;
				var block = new MaterialPropertyBlock();
				for (int i = 0; i < smr.sharedMaterials.Length; i++) {
					smr.GetPropertyBlock(block, i);
					live.SetPropertyBlock(block, i);
				}
				s.smr = live;
			}
			foreach (var seam in seams) {
				if (seam.parent == null) continue;
				var main = seam.limb.parent ?? seam.limb;
				seam.parent = On(main == armR || main == legR ? 1 : 0, seam.parent);
			}
			fursDirty = true;

			Transform On(int s, Transform bone) {
				if (!maps[s].TryGetValue(bone, out var it)) {
					it = new GameObject(bone.name).transform;
					it.SetParent(halves[s].transform, false);
					it.SetPositionAndRotation(bone.position, bone.rotation);
					it.localScale = bone.lossyScale;
					maps[s][bone] = it;
				}
				return it;
			}
		}

		private static void CutInsides(Rigidbody half, Vector3 centre, Vector3 outward, Vector3 up, Vector3 front, GrahamVRGoreAssets A, float length, bool spine, bool meat = true)
		{
			// Rebuilt from native code (token 0x0600016A, RVA 0x30688AC)
			int num = default;
			if (half == null) return;
			var gameObject = new GameObject("Cut Insides").transform;
			gameObject.SetParent(half.transform, true);
			var quaternion = Quaternion.LookRotation(front, up);
			if (meat) {
				GrahamVRGoreRagdoll.Piece(gameObject, PrimitiveType.Sphere, A.meat, new Vector3(centre.x - outward.x * 0.012f + front.x * 0.01f - outward.x * 0.02f, centre.y - outward.y * 0.012f + front.y * 0.01f - outward.y * 0.02f, centre.z - outward.z * 0.012f + front.z * 0.01f - outward.z * 0.02f), quaternion, new Vector3(0.04f, length * 0.8f, length * 0.36f), new Color(0.45f, 0.02f, 0.03f, 1f), 0.92f);
			}
			if (!spine) return;
			if (A.spineMaterial == null) return;
			if (A.spineSlices == null) return;
			if (A.spineSlices.Length == 0) return;
			var local = length / (float)A.spineSlices.Length;
			num = 0;
			var local2 = 0;
			while (local2 < A.spineSlices.Length) {
				var gameObject2 = new GameObject("Spine " + num.ToString());
				gameObject2.transform.SetParent(gameObject, false);
				gameObject2.transform.SetPositionAndRotation(new Vector3(up.x * (length * 0.5f) + (centre.x - outward.x * 0.012f - front.x * (length * 0.17f)) - up.x * (local * ((float)num + 0.5f)), up.y * (length * 0.5f) + (centre.y - outward.y * 0.012f - front.y * (length * 0.17f)) - up.y * (local * ((float)num + 0.5f)), up.z * (length * 0.5f) + (centre.z - outward.z * 0.012f - front.z * (length * 0.17f)) - up.z * (local * ((float)num + 0.5f))), quaternion);
				var lossyScale = gameObject.lossyScale;
				gameObject2.transform.localScale = new Vector3(Vector3.one.x * length / System.Math.Max(lossyScale.x, 1e-04f), Vector3.one.y * length / System.Math.Max(lossyScale.x, 1e-04f), Vector3.one.z * length / System.Math.Max(lossyScale.x, 1e-04f));
				GrahamVRGoreFX.Model(gameObject2, A.spineSlices[num], A.spineMaterial);
				if (!meat) {
					var materialPropertyBlock = new MaterialPropertyBlock();
					materialPropertyBlock.SetColor("_Color", new Color(0.9f, 0.5f, 0.45f, 1f));
					var componentsInChildren = gameObject2.GetComponentsInChildren<Renderer>();
					for (int local3 = 0; local3 < componentsInChildren.Length; local3++) {
						componentsInChildren[local3].SetPropertyBlock(materialPropertyBlock);
					}
				}
				var local4 = num + 1;
				num = local4;
				local2 = local4;
			}
		}

		private static void Piece(Transform parent, PrimitiveType type, Material mat, Vector3 at, Quaternion rot, Vector3 size, Color tint, float gloss)
		{
			// Rebuilt from native code (token 0x0600016B, RVA 0x3069120)
			var primitive = GameObject.CreatePrimitive(type);
			UnityEngine.Object.Destroy(primitive.GetComponent<Collider>());
			primitive.name = "Inside";
			primitive.transform.SetParent(parent, true);
			primitive.transform.SetPositionAndRotation(at, rot);
			var lossyScale = parent.lossyScale;
			primitive.transform.localScale = new Vector3(size.x / System.Math.Max(lossyScale.x, 1e-04f), size.y / System.Math.Max(lossyScale.y, 1e-04f), size.z / System.Math.Max(lossyScale.z, 1e-04f));
			var meshRenderer = primitive.GetComponent<MeshRenderer>();
			meshRenderer.sharedMaterial = mat;
			meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			var materialPropertyBlock = new MaterialPropertyBlock();
			materialPropertyBlock.SetColor("_Color", tint);
			materialPropertyBlock.SetFloat("_GlossMapScale", gloss);
			meshRenderer.SetPropertyBlock(materialPropertyBlock);
		}

		public void SplitHead()
		{
			// Rebuilt from native code (token 0x0600016C, RVA 0x30693D0)
			float x = default;
			float z = default;
			float y = default;
			ConfigurableJoint configurableJoint = default;
			Rigidbody connectedBody = default;
			GameObject gameObject = default;
			GameObject gameObject2 = default;
			float x_2 = default;
			GameObject gameObject3 = default;
			if (headSplit) return;
			if (head.root == null) return;
			if (blockAutoSever) {
				if (!forcing) return;
			}
			headSplit = true;
			ApplySeams();
			var root = head.root;
			var grahamVRGoreAssets = assets;
			var vector3 = root.transform.TransformDirection(headRight);
			if (!(Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)) > 1e-05f)) {
				x_2 = Vector3.zero.x;
				x = Vector3.zero.x;
				z = Vector3.zero.z;
				y = Vector3.zero.y;
			} else {
				x_2 = vector3.x / Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
				x = vector3.x / Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
				z = vector3.z / Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
				y = vector3.y / Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
			}
			var worldCenterOfMass = root.worldCenterOfMass;
			if (!head.severed) {
				configurableJoint = root.GetComponent<ConfigurableJoint>();
			} else {
				configurableJoint = null;
			}
			if (configurableJoint == null) {
				connectedBody = null;
			} else {
				connectedBody = configurableJoint.connectedBody;
			}
			var dictionary = new Dictionary<GameObject, GameObject>();
			var half = MakeHalf("Head Left", headL, headMidL, headCapsL, root.mass * 0.5f, root.linearVelocity, dictionary);
			var half2 = MakeHalf("Head Right", headR, headMidR, headCapsR, root.mass * 0.5f, root.linearVelocity, dictionary);
			var local = 32;
			for (int local2 = 4; (local2 - 4) < (int)head.endCaps.Length; local2++) {
				if ((bool)head.endCaps[local2 - 4]) {
					if (dictionary.TryGetValue(head.endCaps[local2 - 4], out gameObject3)) {
						head.endCaps[local2 - 4] = gameObject3;
					}
				}
				local = local + 8;
			}
			if (connectedBody != null) {
				GrahamVRGoreRagdoll.HangOff(half, connectedBody, 260f);
				GrahamVRGoreRagdoll.HangOff(half2, connectedBody, 260f);
			}
			var objectsByType = UnityEngine.Object.FindObjectsByType<ConfigurableJoint>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			for (int local3 = 0; local3 < objectsByType.Length; local3++) {
				var configurableJoint2 = objectsByType[(int)local3];
				if (configurableJoint2.connectedBody == root) {
					if (configurableJoint2.GetComponent<Rigidbody>() != root) {
						var vector32 = configurableJoint2.transform.TransformPoint(configurableJoint2.anchor);
						configurableJoint2.autoConfigureConnectedAnchor = false;
						configurableJoint2.connectedBody = half;
						configurableJoint2.connectedAnchor = half.transform.InverseTransformPoint(vector32);
					}
				}
			}
			var rigidbodyArray = new Rigidbody[] { root };
			TransferHands(rigidbodyArray, half, half2, new Vector3(x_2, y, z), worldCenterOfMass);
			var gameObjectArray = new GameObject[4];
			if (!(bool)headL) {
				gameObject = null;
			} else {
				gameObject = headL.gameObject;
			}
			gameObjectArray[0] = gameObject;
			if (!(bool)headR) {
				gameObject2 = null;
			} else {
				gameObject2 = headR.gameObject;
			}
			gameObjectArray[1] = gameObject2;
			gameObjectArray[2] = headMidL;
			gameObjectArray[3] = headMidR;
			if (!(gameObjectArray.Length < 1)) {
				var local4 = 0;
				var num = gameObjectArray.Length & 0xFFFFFFFF;
				while (true) {
					var gameObject4 = gameObjectArray[local4];
					if ((bool)gameObject4) {
						gameObject4.SetActive(false);
					}
					if (local4 + 1 < (int)gameObjectArray.Length) {
						local4 = local4 + 1; num = gameObjectArray.Length;
						continue;
					}
					break;
				}
			}
			var gameObjectArray2 = headCapsL;
			if (!(gameObjectArray2.Length < 1)) {
				var local5 = 0;
				var num2 = gameObjectArray2.Length & 0xFFFFFFFF;
				while (true) {
					var gameObject5 = gameObjectArray2[local5];
					if ((bool)gameObject5) {
						gameObject5.SetActive(false);
					}
					if (local5 + 1 < (int)gameObjectArray2.Length) {
						local5 = local5 + 1; num2 = gameObjectArray2.Length;
						continue;
					}
					break;
				}
			}
			var gameObjectArray3 = headCapsR;
			if (!(gameObjectArray3.Length < 1)) {
				var local6 = 0;
				var num3 = gameObjectArray3.Length & 0xFFFFFFFF;
				while (true) {
					var gameObject6 = gameObjectArray3[local6];
					if ((bool)gameObject6) {
						gameObject6.SetActive(false);
					}
					if (local6 + 1 < (int)gameObjectArray3.Length) {
						local6 = local6 + 1; num3 = gameObjectArray3.Length;
						continue;
					}
					break;
				}
			}
			if (head.end != null) {
				head.end.SetParent(half.transform, true);
			}
			GrahamVRGoreRagdoll.KillBody(root);
			head.root = null;
			var local7 = x_2;
			head.severed = true;
			half.AddForce(new Vector3(local7 * -0.8f, y * -0.8f, z * -0.8f), ForceMode.VelocityChange);
			half2.AddForce(new Vector3(local7 * 0.8f, y * 0.8f, z * 0.8f), ForceMode.VelocityChange);
			var grahamVRGoreAssets2 = grahamVRGoreAssets;
			if (grahamVRGoreAssets2 != null) {
				GrahamVRGoreFX.Sound(grahamVRGoreAssets2.bone_, worldCenterOfMass, 1f, 0.08f, 14f);
				GrahamVRGoreFX.Sound(grahamVRGoreAssets2.squelch, worldCenterOfMass, 1f, 0.08f, 14f);
				GrahamVRGoreFX.Sound(grahamVRGoreAssets2.guts, worldCenterOfMass, 0.7f, 0.08f, 14f);
			}
			var local8 = x_2;
			var num4 = local8;
			GrahamVRGoreFX.Burst(worldCenterOfMass, new Vector3(num4, y, z), 30, 1f, debris);
			GrahamVRGoreFX.Burst(worldCenterOfMass, new Vector3(-local8, -y, -z), 30, 1f, debris);
			GrahamVRGoreFX.Spurt(Wound(half, worldCenterOfMass, new Vector3(num4, y, z)), 3f, 0.7f);
			GrahamVRGoreFX.Spurt(Wound(half2, worldCenterOfMass, new Vector3(-local8, -y, -z)), 3f, 0.7f);
		}

		private static void Organ(Rigidbody half, Mesh mesh, Material mat, Vector3 at, float size, Color tint)
		{
			// Rebuilt from native code (token 0x0600016D, RVA 0x306A0F8)
			var gameObject = new GameObject("Organ");
			gameObject.transform.SetParent(half.transform, false);
			gameObject.transform.SetPositionAndRotation(at, UnityEngine.Random.rotation);
			gameObject.transform.localScale = new Vector3(Vector3.one.x * size, Vector3.one.y * size, Vector3.one.z * size);
			gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
			var meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.sharedMaterial = mat;
			var materialPropertyBlock = new MaterialPropertyBlock();
			materialPropertyBlock.SetColor("_Color", tint);
			meshRenderer.SetPropertyBlock(materialPropertyBlock);
		}

		private Transform Wound(Rigidbody half, Vector3 at, Vector3 outward)
		{
			// Rebuilt from native code (token 0x0600016E, RVA 0x3068778)
			var gameObject = new GameObject("Wound").transform;
			gameObject.SetParent(half.transform, false);
			gameObject.SetPositionAndRotation(at, Quaternion.LookRotation(outward));
			return gameObject;
		}

		private Rigidbody MakeHalf(string n, SkinnedMeshRenderer skin, GameObject mid, GameObject[] caps, float mass, Vector3 vel, Dictionary<GameObject, GameObject> map)
		{
			// Rebuilt from native code (token 0x0600016F, RVA 0x306665C)
			bool flag = default;
			bool flag2 = default;
			var gameObject = new GameObject(n);
			gameObject.transform.SetParent(debris, false);
			gameObject.transform.SetPositionAndRotation(skin.transform.position, skin.transform.rotation);
			var gameObject2 = GrahamVRGoreRagdoll.Bake(skin, gameObject.transform, true);
			if (skin == torsoL || !(!(skin == torsoR))) {
				UnityEngine.Object.DestroyImmediate(gameObject2.GetComponent<MeshRenderer>());
			}
			if (mid != null) {
				GrahamVRGoreRagdoll.Bake(mid.GetComponent<SkinnedMeshRenderer>(), gameObject.transform, true);
			}
			if (!(caps.Length < 1)) {
				var local = 0;
				var num = caps.Length & 0xFFFFFFFF;
				while (true) {
					var gameObject4 = caps[local];
					if (!(gameObject4 == null)) {
						var activeSelf = gameObject4.activeSelf;
						if (skin != torsoR) {
							flag = activeSelf;
						} else if (head.severed) {
							flag = activeSelf;
						} else {
							flag = (System.Array.IndexOf<GameObject>(head.stumpCaps, gameObject4) >= 0) | activeSelf;
						}
						var skinnedMeshRenderer = gameObject4.GetComponent<SkinnedMeshRenderer>();
						var transform = gameObject.transform;
						if (skin == torsoL) {
							flag2 = flag;
						} else {
							flag2 = !(skin == torsoR) | flag;
						}
						var gameObject5 = GrahamVRGoreRagdoll.Bake(skinnedMeshRenderer, transform, flag2);
						if (gameObject5 != null) {
							map[gameObject4] = gameObject5;
						}
					}
					if (local + 1 < (int)caps.Length) {
						local = local + 1; num = caps.Length;
						continue;
					}
					break;
				}
			}
			var meshCollider = gameObject2.AddComponent<MeshCollider>();
			meshCollider.sharedMesh = gameObject2.GetComponent<MeshFilter>().sharedMesh;
			meshCollider.convex = true;
			var grahamVRGrabData = gameObject2.AddComponent<GrahamVRGrabData>();
			grahamVRGrabData.canGrab = true;
			grahamVRGrabData.allowTwoHanded = true;
			var rigidbody = gameObject.AddComponent<Rigidbody>();
			rigidbody.mass = (mass < 0.3f ? 0.3f : mass);
			rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
			rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
			rigidbody.linearVelocity = vel;
			var grahamGoreDebris = gameObject.AddComponent<GrahamGoreDebris>();
			grahamGoreDebris.life = 25f;
			var componentsInChildren = gameObject.GetComponentsInChildren<MeshFilter>(true);
			for (int local2 = 0; local2 < componentsInChildren.Length; local2++) {
				var meshFilter = componentsInChildren[(int)local2];
				if (meshFilter.sharedMesh != null) {
					grahamGoreDebris.owned.Add(meshFilter.sharedMesh);
				}
			}
			return rigidbody;
		}

		private static GameObject Bake(SkinnedMeshRenderer smr, Transform parent, bool active)
		{
			// Rebuilt from native code (token 0x06000170, RVA 0x306A384)
			GameObject gameObject = default;
			if (smr == null) {
				gameObject = null;
			} else {
				var activeSelf = smr.gameObject.activeSelf;
				if (!activeSelf) {
					smr.gameObject.SetActive(true);
				}
				var mesh = new UnityEngine.Mesh { name = smr.name + " (baked)" };
				smr.BakeMesh(mesh, true);
				var gameObject2 = new GameObject(smr.name);
				gameObject2.transform.SetPositionAndRotation(smr.transform.position, smr.transform.rotation);
				gameObject2.transform.SetParent(parent, true);
				gameObject2.AddComponent<MeshFilter>().sharedMesh = mesh;
				var meshRenderer = gameObject2.AddComponent<MeshRenderer>();
				meshRenderer.sharedMaterials = smr.sharedMaterials;
				var materialPropertyBlock = new MaterialPropertyBlock();
				var sharedMaterials = smr.sharedMaterials;
				for (int local = 0; local < sharedMaterials.Length; local++) {
					smr.GetPropertyBlock(materialPropertyBlock, local);
					meshRenderer.SetPropertyBlock(materialPropertyBlock, local);
					sharedMaterials = smr.sharedMaterials;
				}
				if (!activeSelf) {
					smr.gameObject.SetActive(false);
				}
				gameObject2.SetActive(active);
				gameObject = gameObject2;
			}
			return gameObject;
		}

		private void Reattach(Limb l, Rigidbody to)
		{
			// Rebuilt from native code (token 0x06000171, RVA 0x3067DF8)
			if (l.severed || l.root == null || to == null) return;
			var j = l.root.GetComponent<ConfigurableJoint>();
			float x = j ? j.highAngularXLimit.limit : 45f;
			float y = j ? j.angularYLimit.limit : 40f;
			float z = j ? j.angularZLimit.limit : 40f;
			if (j) {
				DestroyImmediate(j);
			}
			l.root.transform.SetParent(debris, true);
			Joint(l.root.gameObject.AddComponent<ConfigurableJoint>(), to, x, y, z);
		}

		private static void HangOff(Rigidbody piece, Rigidbody to, float breakForce)
		{
			// Rebuilt from native code (token 0x06000172, RVA 0x306A01C)
			var configurableJoint = piece.gameObject.AddComponent<ConfigurableJoint>();
			GrahamVRGoreRagdoll.Joint(configurableJoint, to, 40f, 35f, 35f);
			configurableJoint.breakForce = breakForce;
			configurableJoint.breakTorque = breakForce;
		}

		public static void Joint(ConfigurableJoint j, Rigidbody to, float x, float y, float z)
		{
			// Rebuilt from native code (token 0x06000173, RVA 0x305C624)
			j.connectedBody = to;
			j.autoConfigureConnectedAnchor = true;
			j.zMotion = ConfigurableJointMotion.Locked;
			j.yMotion = ConfigurableJointMotion.Locked;
			j.xMotion = ConfigurableJointMotion.Locked;
			j.angularZMotion = ConfigurableJointMotion.Limited;
			j.angularYMotion = ConfigurableJointMotion.Limited;
			j.angularXMotion = ConfigurableJointMotion.Limited;
			SoftJointLimit softJointLimit = default;
			softJointLimit.limit = -x;
			j.lowAngularXLimit = softJointLimit;
			softJointLimit = default;
			softJointLimit.limit = x;
			j.highAngularXLimit = softJointLimit;
			softJointLimit = default;
			softJointLimit.limit = y;
			j.angularYLimit = softJointLimit;
			softJointLimit = default;
			softJointLimit.limit = z;
			j.angularZLimit = softJointLimit;
			j.projectionMode = JointProjectionMode.PositionAndRotation;
			j.projectionDistance = 0.02f;
			j.projectionAngle = 6f;
			j.enablePreprocessing = false;
			j.enableCollision = false;
		}

		private void TransferHands(Rigidbody[] from, Rigidbody left, Rigidbody right, Vector3 rightW, Vector3 centre)
		{
			// Rebuilt from native code (token 0x06000174, RVA 0x30680C0)
			GrahamVRGrabData grahamVRGrabData;
			foreach (var current in hands) {
				if (!GrahamVRGoreRagdoll.Holds(current, from)) {
					continue;
				}
				var position = current.transform.position;
				current.fixedJoint.connectedBody = (rightW.z * (position.z - centre.z) + (rightW.x * (position.x - centre.x) + rightW.y * (position.y - centre.y)) > 0 ? right : left);
				current.fixedJoint.connectedAnchor = (rightW.z * (position.z - centre.z) + (rightW.x * (position.x - centre.x) + rightW.y * (position.y - centre.y)) > 0 ? right : left).transform.InverseTransformPoint(current.transform.position);
				var collider = (rightW.z * (position.z - centre.z) + (rightW.x * (position.x - centre.x) + rightW.y * (position.y - centre.y)) > 0 ? right : left).GetComponentInChildren<Collider>();
				if (collider != null) {
					if (current.handCollider != null) {
						Physics.IgnoreCollision(current.handCollider, collider);
					}
				}
				if (collider == null) {
					grahamVRGrabData = null;
				} else {
					grahamVRGrabData = collider.GetComponent<GrahamVRGrabData>();
				}
				if (grahamVRGrabData == null) {
					continue;
				}
				grahamVRGrabData.IsHeld = true;
			}
		}

		private static void KillBody(Rigidbody rb)
		{
			// Rebuilt from native code (token 0x06000175, RVA 0x3068504)
			if (rb != null) {
				var components = rb.GetComponents<UnityEngine.Joint>();
				if (!(components.Length < 1)) {
					var local = 0;
					var num = components.Length & 0xFFFFFFFF;
					while (true) {
						UnityEngine.Object.DestroyImmediate(components[local]);
						if (local + 1 < (int)components.Length) {
							local++;
							num = components.Length;
							continue;
						}
						break;
					}
				}
				var components2 = rb.GetComponents<Collider>();
				if (!(components2.Length < 1)) {
					var local2 = 0;
					var num2 = components2.Length & 0xFFFFFFFF;
					while (true) {
						UnityEngine.Object.Destroy(components2[local2]);
						if (local2 + 1 < (int)components2.Length) {
							local2++;
							num2 = components2.Length;
							continue;
						}
						break;
					}
				}
				var components3 = rb.GetComponents<GrahamVRGrabData>();
				if (!(components3.Length < 1)) {
					var local3 = 0;
					var num3 = components3.Length & 0xFFFFFFFF;
					while (true) {
						UnityEngine.Object.Destroy(components3[local3]);
						if (local3 + 1 < (int)components3.Length) {
							local3++;
							num3 = components3.Length;
							continue;
						}
						break;
					}
				}
				Destroy(rb);
			}
		}

		public void BulletHole(Vector3 point)
		{
			// Rebuilt from native code (token 0x06000176, RVA 0x306A6EC)
			var count = holeSkins.Count;
			holeSkins.Clear();
			if (!(count < 1)) {
			}
			GetComponentsInChildren<SkinnedMeshRenderer>(false, holeSkins);
			if (debris != null) {
				if (!debris.IsChildOf(this.transform)) {
					holeSkins.AddRange(debris.GetComponentsInChildren<SkinnedMeshRenderer>(false));
				}
			}
			var list = holeSkins;
			list.RemoveAll(s => {
				if (s == null) {
					return true;
				}
				if (s.name.StartsWith("Cap_")) {
					return true;
				}
				if (s.name != "Regrow") {
					return s.name == "Blood Soak";
				}
				return true;
			});
			Vector3 vector32 = default;
			Transform transform = default;
			Vector3 vector3 = default;
			if (!GrahamVRGoreFX.SkinPoint(holeSkins, point, 0.35f, out vector32, out vector3, out transform)) return;
			if (transform == null) return;
			if (!(bulletHoles.Count < 24)) {
				if ((bool)bulletHoles[0]) {
					UnityEngine.Object.Destroy(bulletHoles[0]);
				}
				bulletHoles.RemoveAt(0);
			}
			var x = vector32.x;
			var y = vector32.y;
			var x_2 = vector3.x;
			var y_2 = vector3.y;
			var z = vector32.z;
			var z_2 = vector3.z;
			var num2 = UnityEngine.Random.Range(0.022f, 0.032f);
			var transform2 = GrahamVRGoreFX.BulletHole(transform, new Vector3(x, y, z), new Vector3(x_2, y_2, z_2), num2, Time.frameCount + goreSeed - bulletHoles.Count + (bulletHoles.Count << 3));
			if (transform2 == null) return;
			bulletHoles.Add(transform2.gameObject);
			if (bulletHoles.Count > 4) return;
			Bleed(transform2, UnityEngine.Random.Range(0.05f, 0.08f));
		}

		public void TakeDamage(float amount, Vector3 point)
		{
			// Rebuilt from native code (token 0x06000177, RVA 0x306AC1C)
			Collider collider = default;
			float z = default;
			float x = default;
			float y = default;
			Collider collider2 = default;
			float num = default;
			var componentsInChildren = GetComponentsInChildren<Collider>();
			if (componentsInChildren.Length < 1) {
				collider = null;
			} else {
				var num2 = float.MaxValue;
				Collider collider3 = null;
				var local = 0;
				while (true) {
					collider2 = componentsInChildren[local];
					var vector3 = collider2.ClosestPoint(point);
					num = (vector3.z - point.z) * (vector3.z - point.z) + ((vector3.x - point.x) * (vector3.x - point.x) + (vector3.y - point.y) * (vector3.y - point.y));
					if (local + 1 < componentsInChildren.Length) {
						collider3 = (num < num2 ? collider2 : collider3); num2 = (num < num2 ? num : num2); local = local + 1;
						continue;
					}
					break;
				}
				collider = (num < num2 ? collider2 : collider3);
			}
			if (collider == null) return;
			var vector32 = collider.ClosestPoint(point);
			var bounds = collider.bounds;
			var local2 = (vector32.x - bounds.center.x) * (vector32.x - bounds.center.x) + (vector32.y - bounds.center.y) * (vector32.y - bounds.center.y);
			if (!(local2 + (vector32.z - bounds.center.z) * (vector32.z - bounds.center.z) > 1e-06f)) {
				z = Vector3.up.z;
				x = Vector3.up.x;
				y = Vector3.up.y;
			} else {
				var num3 = vector32.y - bounds.center.y;
				var num4 = vector32.z - bounds.center.z;
				var num5 = local2 + (vector32.z - bounds.center.z) * (vector32.z - bounds.center.z);
				var num6 = vector32.x - bounds.center.x;
				if (!(Mathf.Sqrt(num5) > 1e-05f)) {
					z = Vector3.zero.z;
					x = Vector3.zero.x;
					y = Vector3.zero.y;
				} else {
					z = num4 / Mathf.Sqrt(num5);
					x = num6 / Mathf.Sqrt(num5);
					y = num3 / Mathf.Sqrt(num5);
				}
			}
			GrahamVRGoreFX.Burst(vector32, new Vector3(x, y, z), (amount >= 25f ? 30 : 14), 0.8f, debris);
			if (assets != null) {
				GrahamVRGoreFX.Sound(assets.squelch, vector32, 0.6f, 0.08f, 14f);
			}
			Bloody((amount >= 25f ? 0.3f : 0.1f));
			if (!(amount >= 25f)) {
				BulletHole(point);
				var attachedRigidbody = collider.attachedRigidbody;
				if (!(limbs.Length < 1)) {
					var length = limbs.Length;
					do {
						var limb = limbs[(uint)(length - 1)];
						if (!limb.severed) {
							if ((System.Array.IndexOf<Rigidbody>(limb.bodies, attachedRigidbody) & (1L << 31)) == 0) {
								var local3 = limb.damage + amount;
								limb.damage = limb.damage + amount;
								if (!(local3 >= limb.damageToSever)) return;
								Sever(limb, false);
								return;
							}
						}
						length--;
					} while (length > 0);
				}
				if (attachedRigidbody == null) return;
				if (!(attachedRigidbody == pelvis)) {
					if (!(attachedRigidbody == spine)) {
						if (attachedRigidbody != chest) return;
					}
				}
				var local4 = torsoDamage + amount;
				torsoDamage = torsoDamage + amount;
				if (!(local4 >= 32f)) return;
				SplitTorso();
				return;
			}
			var limbArray = limbs;
			for (int local5 = 0; local5 < limbArray.Length; local5++) {
				var limb2 = limbArray[(int)local5];
				if (!limb2.severed) {
					if (!(limb2.root == null)) {
						var position = limb2.root.position;
						var local6 = (point.z - position.z) * (point.z - position.z) + ((point.x - position.x) * (point.x - position.x) + (point.y - position.y) * (point.y - position.y));
						if (!(!(UnityEngine.Random.value < (amount / 70f * ((Mathf.Sqrt(local6) * -0.5f + 1.4f) < 0 ? 0 : (Mathf.Sqrt(local6) * -0.5f + 1.4f > 1f ? 1f : Mathf.Sqrt(local6) * -0.5f + 1.4f)))))) {
							Sever(limb2, false);
						}
					}
				}
			}
			if (!torsoSplit) {
				var flag = chest != null;
				if (!(!(amount > 40f) || !flag)) {
					var position2 = chest.position;
					if (!(!(Mathf.Sqrt((point.z - position2.z) * (point.z - position2.z) + ((point.x - position2.x) * (point.x - position2.x) + (point.y - position2.y) * (point.y - position2.y))) < 1.3f))) {
						if (!(!(UnityEngine.Random.value < 0.75f))) {
							SplitTorso();
						}
					}
				}
			}
			var componentsInChildren2 = debris.GetComponentsInChildren<Rigidbody>();
			for (int local7 = 0; local7 < componentsInChildren2.Length; local7++) {
				componentsInChildren2[local7].AddExplosionForce(amount * 0.06f, point, 4f, 0.4f, ForceMode.VelocityChange);
			}
		}

		public GrahamVRGoreRagdoll()
		{
			// Rebuilt from native code (token 0x06000178, RVA 0x306B440)
			armL = new Limb { name = "Arm_L" };
			armR = new Limb { name = "Arm_R" };
			legL = new Limb { name = "Leg_L", breakForce = 400f };
			legR = new Limb { name = "Leg_R", breakForce = 400f };
			var limb = new Limb { name = "Head" };
			head = limb;
			limb.breakForce = 400f; limb.damageToSever = 16f;
			torsoCapsL = new GameObject[0];
			torsoCapsR = new GameObject[0];
			headCapsL = new GameObject[0];
			headCapsR = new GameObject[0];
			spineBones = new Transform[0];
			vertebraWidth = 0.035f;
			chestFront = Vector3.forward;
			chestRight = Vector3.right;
			var x = Vector3.right.x;
			var y = Vector3.right.y;
			var z_3 = Vector3.right.z;
			splitPull = 0.4f; holdBeforeTear = 0.25f;
			headRight.x = x; headRight.y = y;
			randomColour = true;
			headRight.z = z_3;
			maxStretch = 0.28f; stretchSpring = 1300f; stretchDamper = 40f; snapAfter = 0.12f;
			hands = new List<GrahamVRGrabPhysics>();
			splitBaseTorso = -1f; splitBaseHead = -1f;
			seamSkins = new List<SeamSkin>();
			seams = new List<Seam>();
			cutCaps = new List<UnityEngine.Mesh>();
			skinColour = new Color(1f, 1f, 1f, 1f);
			pins = new List<FixedJoint>();
			grips = new List<Rigidbody>();
			held = new List<Rigidbody>();
			cuts = new List<Cut>();
			furs = new List<Fur>();
			cutSpace = new Matrix4x4[6];
			cutInfo = new Vector4[6];
			bulletHoles = new List<GameObject>();
			holeSkins = new List<SkinnedMeshRenderer>();
		}

		static GrahamVRGoreRagdoll()
		{
			// Rebuilt from native code (token 0x06000179, RVA 0x306BB3C)
			var colorArray = new Color[10];
			colorArray[0].r = 0.58f; colorArray[0].g = 0.28f; colorArray[0].b = 0.9f; colorArray[0].a = 1f;
			colorArray[1].r = 0.58f; colorArray[1].g = 0.28f; colorArray[1].b = 0.9f; colorArray[1].a = 1f;
			colorArray[2].r = 1f; colorArray[2].g = 1f; colorArray[2].b = 1f; colorArray[2].a = 1f;
			colorArray[3].r = 0.92f; colorArray[3].g = 0.2f; colorArray[3].b = 0.2f; colorArray[3].a = 1f;
			colorArray[4].r = 1f; colorArray[4].g = 0.55f; colorArray[4].b = 0.12f; colorArray[4].a = 1f;
			colorArray[5].r = 0.98f; colorArray[5].g = 0.86f; colorArray[5].b = 0.2f; colorArray[5].a = 1f;
			colorArray[6].r = 0.32f; colorArray[6].g = 0.8f; colorArray[6].b = 0.25f; colorArray[6].a = 1f;
			colorArray[7].r = 0.16f; colorArray[7].g = 0.84f; colorArray[7].b = 0.92f; colorArray[7].a = 1f;
			colorArray[8].r = 0.22f; colorArray[8].g = 0.42f; colorArray[8].b = 0.95f; colorArray[8].a = 1f;
			colorArray[9].r = 1f; colorArray[9].g = 0.45f; colorArray[9].b = 0.75f; colorArray[9].a = 1f;
			GrahamVRGoreRagdoll.Palette = colorArray;
			GrahamVRGoreRagdoll.Flesh = new Color(0.2f, 0.01f, 0.015f, 1f);
		}
	}
}
