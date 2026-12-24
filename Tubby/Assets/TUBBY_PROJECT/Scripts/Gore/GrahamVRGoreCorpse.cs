using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

namespace GrahamVR
{
	[RequireComponent(typeof(PhotonView))]
	public class GrahamVRGoreCorpse : MonoBehaviourPun, IPunObservable
	{
		private class Part
		{
			public HumanBodyBones id;

			public Transform bone;

			public Rigidbody rb;

			public Part parent;

			public Transform origParent;

			public Vector3 lp;

			public Quaternion lr;

			public float jx;

			public float jy;

			public float jz;
		}

		private class Limb
		{
			public int index;

			public Part root;

			public List<Part> parts;

			public Transform stump;

			public Transform end;

			public float radius;

			public float heldFor;

			public float slack;

			public float taughtFor;

			public float nextCreak;

			public ConfigurableJoint configured;

			public SkinnedMeshRenderer piece;

			public Limb()
			{
				// Rebuilt from native code (token 0x06000054, RVA 0x2F4B1BC)
				parts = new List<GrahamVRGoreCorpse.Part>();
			}
		}

		public const int ArmL = 0;

		public const int ArmR = 1;

		public const int LegL = 2;

		public const int LegR = 3;

		public const int Head = 4;

		public GrahamVRGoreAssets assets;

		public Animator animator;

		public SkinnedMeshRenderer skin;

		public float mass;

		[Header("Ripping")]
		public float holdBeforeTear;

		public float maxStretch;

		public float stretchSpring;

		public float stretchDamper;

		public float snapAfter;

		public float yankForce;

		[Header("Reset")]
		public float resetAfter;

		private readonly List<Part> parts;

		private readonly Limb[] limbs;

		private readonly Dictionary<Rigidbody, Part> byBody;

		private readonly List<GrahamVRGrabPhysics> hands;

		private Transform debris;

		private Mesh originalMesh;

		private Mesh bodyMesh;

		private Transform[] allBones;

		private Vector3[] bonePos;

		private Quaternion[] boneRot;

		private Transform[] boneParent;

		private int ripped;

		private float firstRipTime;

		private float nextHandSearch;

		private bool built;

		private Vector3[] netPos;

		private Quaternion[] netRot;

		private bool haveNet;

		private bool Networked
		{
			get
			{
				// Rebuilt from native code (token 0x06000037, RVA 0x2F43778)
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
				// Rebuilt from native code (token 0x06000038, RVA 0x2F43848)
				bool flag;
				if (!this.Networked) {
					flag = true;
				} else {
					flag = this.photonView.IsMine;
				}
				return flag;
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000039, RVA 0x2F43888)
			if (assets != null)
			{
				GrahamVRGoreFX.A = assets;
			}
			if (animator == null)
			{
				animator = GetComponentInChildren<Animator>();
			}
			if (skin == null)
			{
				skin = GetComponentInChildren<SkinnedMeshRenderer>();
			}
			if (animator == null || !animator.isHuman || skin == null)
			{
				Debug.LogWarning(name + ": GrahamGoreCorpse needs a humanoid Animator + SkinnedMeshRenderer", this);
				enabled = false;
				return;
			}
			if (!skin.sharedMesh.isReadable)
			{
				Debug.LogWarning(name + ": enable Read/Write on " + skin.sharedMesh.name + " or limbs can't be cut off", this);
			}
			animator.enabled = false;
			skin.updateWhenOffscreen = true;
			originalMesh = skin.sharedMesh;
			if (originalMesh.isReadable)
			{
				originalMesh = HeadOnItsBone(originalMesh);
			}
			skin.sharedMesh = originalMesh;
			debris = new GameObject(name + " (gore)").transform;
			allBones = animator.GetComponentsInChildren<Transform>(true);
			bonePos = new Vector3[allBones.Length];
			boneRot = new Quaternion[allBones.Length];
			boneParent = new Transform[allBones.Length];
			for (int i = 0; i < allBones.Length; i++)
			{
				bonePos[i] = allBones[i].localPosition;
				boneRot[i] = allBones[i].localRotation;
				boneParent[i] = allBones[i].parent;
			}
			Build();
			netPos = new Vector3[parts.Count];
			netRot = new Quaternion[parts.Count];
		}

		private Transform B(HumanBodyBones b)
		{
			// Rebuilt from native code (token 0x0600003A, RVA 0x2F45158)
			return animator.GetBoneTransform(b);
		}

		private Mesh HeadOnItsBone(Mesh src)
		{
			// Rebuilt from native code (token 0x0600003B, RVA 0x2F43F4C)
			Transform[] bones = skin.bones;
			int head = System.Array.IndexOf(bones, B(HumanBodyBones.Head));
			Transform neckBone = B(HumanBodyBones.Neck) != null ? B(HumanBodyBones.Neck) : B(HumanBodyBones.Head).parent;
			int neck = System.Array.IndexOf(bones, neckBone);
			if (head < 0 || neck < 0)
			{
				return src;
			}
			BoneWeight[] weights = src.boneWeights;
			float already = 0f;
			foreach (BoneWeight w in weights)
			{
				if (w.boneIndex0 == head) already += w.weight0;
				if (w.boneIndex1 == head) already += w.weight1;
				if (w.boneIndex2 == head) already += w.weight2;
				if (w.boneIndex3 == head) already += w.weight3;
			}
			if (already > weights.Length * 0.03f)
			{
				return src;
			}
			Matrix4x4[] bindposes = src.bindposes;
			Vector3 a = bindposes[neck].inverse.MultiplyPoint3x4(Vector3.zero);
			Vector3 b = bindposes[head].inverse.MultiplyPoint3x4(Vector3.zero);
			float len = (b - a).magnitude;
			if (len < 1e-5f)
			{
				return src;
			}
			Vector3 dir = (b - a) / len;
			Vector3[] vertices = src.vertices;
			var result = new BoneWeight[weights.Length];
			for (int i = 0; i < vertices.Length; i++)
			{
				float band = len * 0.35f;
				float share = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-band, band, Vector3.Dot(dir, vertices[i] - a)));
				if (share <= 0f)
				{
					result[i] = weights[i];
				}
				else if (share >= 1f)
				{
					result[i] = new BoneWeight { boneIndex0 = head, weight0 = 1f };
				}
				else
				{
					result[i] = GrahamGoreRagdollMix(weights[i], head, share);
				}
			}
			Mesh mesh = Instantiate(src);
			mesh.name = src.name + " (head)";
			mesh.boneWeights = result;
			return mesh;
		}

		private static BoneWeight GrahamGoreRagdollMix(BoneWeight b, int bone, float share)
		{
			// Rebuilt from native code (token 0x0600003C, RVA 0x2F45170)
			var d = new Dictionary<int, float>();
			Add(b.boneIndex0, (1f - share) * b.weight0);
			Add(b.boneIndex1, (1f - share) * b.weight1);
			Add(b.boneIndex2, (1f - share) * b.weight2);
			Add(b.boneIndex3, (1f - share) * b.weight3);
			Add(bone, share);
			var list = new List<KeyValuePair<int, float>>(d);
			list.Sort((x, y) => y.Value.CompareTo(x.Value));
			float total = 0f;
			for (int i = 0; i < list.Count && i < 4; i++)
			{
				total += list[i].Value;
			}
			var r = new BoneWeight();
			if (list.Count > 0)
			{
				r.boneIndex0 = list[0].Key;
				r.weight0 = list[0].Value / total;
			}
			if (list.Count > 1)
			{
				r.boneIndex1 = list[1].Key;
				r.weight1 = list[1].Value / total;
			}
			if (list.Count > 2)
			{
				r.boneIndex2 = list[2].Key;
				r.weight2 = list[2].Value / total;
			}
			if (list.Count > 3)
			{
				r.boneIndex3 = list[3].Key;
				r.weight3 = list[3].Value / total;
			}
			return r;

			void Add(int i, float x)
			{
				if (x <= 0f)
				{
					return;
				}
				d.TryGetValue(i, out float have);
				d[i] = have + x;
			}
		}

		private void Build()
		{
			// Rebuilt from native code (token 0x0600003D, RVA 0x2F445B0)
			parts.Clear();
			byBody.Clear();
			Transform hips = B(HumanBodyBones.Hips);
			Transform chest = B(HumanBodyBones.Chest);
			Transform spine = B(HumanBodyBones.Spine);
			float h = Vector3.Distance(hips.position, B(HumanBodyBones.Head).position);
			Add(HumanBodyBones.Hips, spine, h * 0.17f, 0.18f, 0f, 0f, 0f);
			if (spine != null && chest != null)
			{
				Add(HumanBodyBones.Spine, chest, h * 0.17f, 0.12f, 25f, 20f, 20f);
			}
			Add(chest != null ? HumanBodyBones.Chest : HumanBodyBones.Spine, B(HumanBodyBones.Neck) ?? B(HumanBodyBones.Head), h * 0.19f, 0.2f, 25f, 20f, 20f);
			Part head = Add(HumanBodyBones.Head, null, h * 0.16f, 0.08f, 40f, 35f, 35f);
			Part lua = Add(HumanBodyBones.LeftUpperArm, B(HumanBodyBones.LeftLowerArm), h * 0.07f, 0.04f, 80f, 70f, 70f);
			Part lla = Add(HumanBodyBones.LeftLowerArm, B(HumanBodyBones.LeftHand), h * 0.06f, 0.035f, 70f, 10f, 10f);
			Part rua = Add(HumanBodyBones.RightUpperArm, B(HumanBodyBones.RightLowerArm), h * 0.07f, 0.04f, 80f, 70f, 70f);
			Part rla = Add(HumanBodyBones.RightLowerArm, B(HumanBodyBones.RightHand), h * 0.06f, 0.035f, 70f, 10f, 10f);
			Part lul = Add(HumanBodyBones.LeftUpperLeg, B(HumanBodyBones.LeftLowerLeg), h * 0.09f, 0.07f, 60f, 30f, 30f);
			Part lll = Add(HumanBodyBones.LeftLowerLeg, B(HumanBodyBones.LeftFoot), h * 0.075f, 0.05f, 70f, 5f, 5f);
			Part rul = Add(HumanBodyBones.RightUpperLeg, B(HumanBodyBones.RightLowerLeg), h * 0.09f, 0.07f, 60f, 30f, 30f);
			Part rll = Add(HumanBodyBones.RightLowerLeg, B(HumanBodyBones.RightFoot), h * 0.075f, 0.05f, 70f, 5f, 5f);
			foreach (Part p in parts)
			{
				MakeJoint(p);
			}
			Collider[] cols = animator.GetComponentsInChildren<Collider>(true);
			for (int i = 0; i < cols.Length; i++)
			{
				for (int j = i + 1; j < cols.Length; j++)
				{
					Physics.IgnoreCollision(cols[i], cols[j]);
				}
			}
			limbs[ArmL] = L(ArmL, new[] { lua, lla });
			limbs[ArmR] = L(ArmR, new[] { rua, rla });
			limbs[LegL] = L(LegL, new[] { lul, lll });
			limbs[LegR] = L(LegR, new[] { rul, rll });
			limbs[Head] = L(Head, new[] { head });
			built = true;

			Part Add(HumanBodyBones id, Transform toward, float radius, float share, float jx, float jy, float jz)
			{
				Transform bone = B(id);
				if (bone == null)
				{
					return null;
				}
				var p = new Part
				{
					bone = bone,
					id = id,
					origParent = bone.parent,
					lp = bone.localPosition,
					lr = bone.localRotation,
					jx = jx,
					jy = jy,
					jz = jz
				};
				for (Transform t = bone.parent; t != null && p.parent == null; t = t.parent)
				{
					foreach (Part q in parts)
					{
						if (q.bone == t)
						{
							p.parent = q;
							break;
						}
					}
				}
				Rigidbody rb = bone.GetComponent<Rigidbody>();
				if (rb == null)
				{
					rb = bone.gameObject.AddComponent<Rigidbody>();
				}
				rb.mass = mass * share;
				rb.interpolation = RigidbodyInterpolation.Interpolate;
				rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
				rb.angularDamping = 0.6f;
				p.rb = rb;
				Vector3 end = bone.InverseTransformPoint(toward != null ? toward.position : bone.position + bone.up * radius * 3f);
				var cap = bone.gameObject.AddComponent<CapsuleCollider>();
				Vector3 axis = end.magnitude > 1e-5f ? end / end.magnitude : Vector3.up;
				Vector3 ls = bone.lossyScale;
				cap.direction = Mathf.Abs(axis.x) > Mathf.Abs(axis.y) ? (Mathf.Abs(axis.x) > Mathf.Abs(axis.z) ? 0 : 2) : (Mathf.Abs(axis.y) > Mathf.Abs(axis.z) ? 1 : 2);
				cap.center = end * 0.5f;
				float r = radius / Mathf.Max(ls.x, 1e-4f);
				cap.radius = r;
				cap.height = end.magnitude + r * 2f;
				var grab = bone.gameObject.AddComponent<GrahamVRGrabData>();
				grab.canGrab = true;
				grab.allowTwoHanded = true;
				parts.Add(p);
				byBody[rb] = p;
				return p;
			}

			static Limb L(int i, Part[] ps)
			{
				if (ps[0] == null)
				{
					return null;
				}
				var l = new Limb { index = i, root = ps[0] };
				foreach (Part p in ps)
				{
					if (p != null)
					{
						l.parts.Add(p);
					}
				}
				l.radius = Mathf.Clamp((i == Head ? 0.5f : 1f) * (l.root.bone.GetComponent<CapsuleCollider>().radius * l.root.bone.lossyScale.x), 0.02f, 0.1f);
				return l;
			}
		}

		private void MakeJoint(Part p)
		{
			// Rebuilt from native code (token 0x0600003E, RVA 0x2F45D84)
			if (p.parent == null) return;
			GrahamVRGoreRagdoll.Joint(p.bone.gameObject.AddComponent<ConfigurableJoint>(), p.parent.rb, p.jx, p.jy, p.jz);
		}

		private void FindHands()
		{
			// Rebuilt from native code (token 0x0600003F, RVA 0x2F46058)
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

		private Part HeldPart(GrahamVRGrabPhysics hnd)
		{
			// Rebuilt from native code (token 0x06000040, RVA 0x2F4624C)
			Part part;
			Part part2 = default;
			if (hnd == null) {
				part = null;
			} else if (!hnd.isGrabbing) {
				part = null;
			} else if (hnd.fixedJoint == null) {
				part = null;
			} else if (hnd.fixedJoint.connectedBody == null) {
				part = null;
			} else {
				byBody.TryGetValue(hnd.fixedJoint.connectedBody, out part2);
				part = part2;
			}
			return part;
		}

		private bool AnyLocalHold()
		{
			// Rebuilt from native code (token 0x06000041, RVA 0x2F46398)
			foreach (GrahamVRGrabPhysics h in hands)
			{
				if (HeldPart(h) != null)
				{
					return true;
				}
			}
			return false;
		}

		private bool Held(Limb l)
		{
			// Rebuilt from native code (token 0x06000042, RVA 0x2F464D4)
			foreach (GrahamVRGrabPhysics h in hands)
			{
				Part p = HeldPart(h);
				if (p != null && l.parts.Contains(p))
				{
					return true;
				}
			}
			return false;
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x06000043, RVA 0x2F46660)
			if (!built)
			{
				return;
			}
			FindHands();
			bool held = AnyLocalHold();
			if (held && Networked && !photonView.IsMine)
			{
				photonView.RequestOwnership();
			}
			bool simulate = held | InControl;
			foreach (Part p in parts)
			{
				if (p.rb != null && p.rb.isKinematic == simulate)
				{
					p.rb.isKinematic = !simulate;
				}
			}
			if (!simulate)
			{
				if (!haveNet)
				{
					return;
				}
				for (int i = 0; i < parts.Count; i++)
				{
					Rigidbody rb = parts[i].rb;
					if (rb != null)
					{
						rb.MovePosition(Vector3.Lerp(rb.position, netPos[i], 0.35f));
						rb.MoveRotation(Quaternion.Slerp(rb.rotation, netRot[i], 0.35f));
					}
				}
				return;
			}
			float dt = Time.fixedDeltaTime;
			foreach (Limb limb in limbs)
			{
				if (limb == null || ((ripped >> limb.index) & 1) != 0)
				{
					continue;
				}
				var j = limb.root.bone.GetComponent<ConfigurableJoint>();
				if (j == null || j.connectedBody == null)
				{
					continue;
				}
				bool snap;
				if (Held(limb))
				{
					limb.heldFor += dt;
					bool pulling = limb.heldFor > holdBeforeTear;
					snap = Stretch(limb, j, pulling, dt) || (pulling && limb.slack > maxStretch * 0.5f && j.currentForce.magnitude > yankForce);
				}
				else
				{
					limb.heldFor = 0f;
					snap = Stretch(limb, j, false, dt);
				}
				if (!snap)
				{
					continue;
				}
				Vector3 d = j.transform.TransformPoint(j.anchor) - j.connectedBody.transform.TransformPoint(j.connectedAnchor);
				Rip(limb.index, d.sqrMagnitude > 1e-6f ? d.normalized : Vector3.up);
			}
			if (resetAfter > 0f && firstRipTime > 0f && Time.time - firstRipTime > resetAfter && (!Networked || PhotonNetwork.IsMasterClient) && !held)
			{
				if (Networked)
				{
					photonView.RPC("RPC_Reset", RpcTarget.All);
				}
				else
				{
					ResetBody();
				}
			}
		}

		private bool Stretch(Limb l, ConfigurableJoint j, bool pulling, float dt)
		{
			// Rebuilt from native code (token 0x06000044, RVA 0x2F46E7C)
			if (l.configured != j)
			{
				l.configured = j;
				l.slack = 0f;
				Vector3 anchor = j.transform.TransformPoint(j.anchor);
				j.autoConfigureConnectedAnchor = false;
				j.connectedAnchor = j.connectedBody.transform.InverseTransformPoint(anchor);
				var drive = new JointDrive
				{
					positionSpring = stretchSpring,
					positionDamper = stretchDamper,
					maximumForce = float.MaxValue
				};
				j.xDrive = j.yDrive = j.zDrive = drive;
				j.targetPosition = Vector3.zero;
			}
			l.slack = Mathf.MoveTowards(l.slack, pulling ? maxStretch : 0f, (pulling ? 2.5f : 0.6f) * dt);
			var motion = l.slack > 0.002f ? ConfigurableJointMotion.Limited : ConfigurableJointMotion.Locked;
			if (j.xMotion != motion)
			{
				j.xMotion = j.yMotion = j.zMotion = motion;
			}
			if (l.slack > 0.002f)
			{
				j.linearLimit = new SoftJointLimit { limit = l.slack };
			}
			Vector3 a = j.transform.TransformPoint(j.anchor);
			Vector3 b = j.connectedBody.transform.TransformPoint(j.connectedAnchor);
			float stretch = Vector3.Distance(a, b) / Mathf.Max(maxStretch, 0.01f);
			if (stretch > 0.5f && pulling && Time.time > l.nextCreak && assets != null)
			{
				GrahamVRGoreFX.Sound(assets.squelch, a, stretch * 0.35f + 0.25f, 0.08f, 14f);
				l.nextCreak = Time.time + Mathf.Lerp(0.35f, 0.12f, stretch);
			}
			l.taughtFor = stretch > 0.85f && pulling ? l.taughtFor + dt : 0f;
			return l.taughtFor >= snapAfter;
		}

		private void Rip(int index, Vector3 dir)
		{
			// Rebuilt from native code (token 0x06000045, RVA 0x2F47374)
			if (((int)((uint)ripped >> index) & (1L << 0)) != 0) return;
			if (this.Networked) {
				var photonView = this.photonView;
				var array = new object[] { (byte)index, dir };
				photonView.RPC("RPC_Rip", RpcTarget.Others, array);
			}
			ApplyRip(index, dir, true, true);
		}

		[PunRPC]
		private void RPC_Rip(byte index, Vector3 dir, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x06000046, RVA 0x2F48A70)
			ApplyRip((index & 0xFF), dir, true, false);
		}

		private void ApplyRip(int index, Vector3 dir, bool fx, bool local)
		{
			// Rebuilt from native code (token 0x06000047, RVA 0x2F48308)
			var limb = limbs[(int)index];
			if (limb == null) return;
			Rigidbody rb;
			float x;
			float z;
			float y;
			float x_2;
			float z_2;
			float y_2;
			Transform transform;
			if ((ripped & (1 << index)) == 0) {
				ripped = ripped | (1 << index);
				if (!(!(firstRipTime < 0))) {
					firstRipTime = Time.time;
				}
				var configurableJoint = limb.root.bone.GetComponent<ConfigurableJoint>();
				if (configurableJoint == null) {
					if (limb.root.parent == null) {
						rb = null;
					} else {
						rb = limb.root.parent.rb;
					}
				} else {
					rb = configurableJoint.connectedBody;
				}
				var position = limb.root.bone.position;
				if (configurableJoint != null) {
					Object.Destroy(configurableJoint);
				}
				limb.configured = null;
				CutMesh(limb);
				limb.root.bone.SetParent(debris, true);
				if (rb == null) {
					z_2 = dir.z;
					x_2 = dir.x;
					y_2 = dir.y;
				} else {
					var worldCenterOfMass = rb.worldCenterOfMass;
					var local2 = (position.z - worldCenterOfMass.z) * (position.z - worldCenterOfMass.z) + ((position.x - worldCenterOfMass.x) * (position.x - worldCenterOfMass.x) + (position.y - worldCenterOfMass.y) * (position.y - worldCenterOfMass.y));
					if (!(Mathf.Sqrt(local2) > 1e-05f)) {
						x = Vector3.zero.x;
						z = Vector3.zero.z;
						y = Vector3.zero.y;
					} else {
						x = (position.x - worldCenterOfMass.x) / Mathf.Sqrt(local2);
						z = (position.z - worldCenterOfMass.z) / Mathf.Sqrt(local2);
						y = (position.y - worldCenterOfMass.y) / Mathf.Sqrt(local2);
					}
					z_2 = z;
					x_2 = x;
					y_2 = y;
				}
				var flag2 = rb != null;
				if (!flag2) {
					transform = debris;
				} else {
					transform = rb.transform;
				}
				limb.stump = this.Point("Stump", transform, position, new Vector3(x_2, y_2, z_2));
				limb.end = Point("End", limb.root.bone, position, new Vector3(-x_2, -y_2, -z_2));
				if (local) {
					if (limb.root.rb != null) {
						limb.root.rb.AddForce(new Vector3(dir.x * 2.2f, dir.y * 2.2f, dir.z * 2.2f), ForceMode.VelocityChange);
					}
					if (rb != null) {
						rb.AddForce(new Vector3(dir.x * -1.2f, dir.y * -1.2f, dir.z * -1.2f), ForceMode.VelocityChange);
					}
				}
				if (!fx) {
					GrahamVRGoreFX.Wound3D(limb.stump, limb.radius, (index != 4));
					GrahamVRGoreFX.Wound3D(limb.end, limb.radius, (index != 4));
					return;
				}
				var a = GrahamVRGoreFX.A;
				if (a != null) {
					GrahamVRGoreFX.Sound(a.tear, position, 1f, 0.08f, 14f);
					GrahamVRGoreFX.Sound(a.bone_, position, 0.9f, 0.08f, 14f);
					GrahamVRGoreFX.Sound(a.blood, position, 0.7f, 0.08f, 14f);
				}
				GrahamVRGoreFX.Burst(position, new Vector3(x_2, y_2, z_2), 110, 1.3f, debris);
				GrahamVRGoreFX.Burst(position, new Vector3(-x_2, -y_2, -z_2), 25, 0.8f, debris);
				GrahamVRGoreFX.Spurt(limb.stump, 14f, 1.4f);
				GrahamVRGoreFX.Spurt(limb.end, 8f, 1f);
				GrahamVRGoreFX.Wound3D(limb.stump, limb.radius, (index != 4));
				GrahamVRGoreFX.Wound3D(limb.end, limb.radius, (index != 4));
				GrahamVRGoreFX.Pool(limb.stump, 14f);
				GrahamVRGoreFX.Pool(limb.end, 12f);
				GrahamVRGoreFX.Strands(limb.stump, limb.end, 12, null, limb.radius, 3);
			}
		}

		private Transform Point(string n, Transform parent, Vector3 at, Vector3 forward)
		{
			// Rebuilt from native code (token 0x06000048, RVA 0x2F496A0)
			var gameObject = new GameObject(n).transform;
			gameObject.SetParent(parent, true);
			float z;
			float y;
			float x;
			if (forward.z * forward.z + (forward.x * forward.x + forward.y * forward.y) > 1e-06f) {
				z = forward.z;
				y = forward.y;
				x = forward.x;
			} else {
				z = Vector3.up.z;
				y = Vector3.up.y;
				x = Vector3.up.x;
			}
			gameObject.SetPositionAndRotation(at, Quaternion.LookRotation(new Vector3(x, y, z)));
			var lossyScale = parent.lossyScale;
			gameObject.localScale = new Vector3(1f / (lossyScale.x < 1e-04f ? 1e-04f : lossyScale.x), 1f / (lossyScale.y < 1e-04f ? 1e-04f : lossyScale.y), 1f / (lossyScale.z < 1e-04f ? 1e-04f : lossyScale.z));
			return gameObject;
		}

		private void CutMesh(Limb l)
		{
			// Rebuilt from native code (token 0x06000049, RVA 0x2F48A80)
			Mesh src = skin.sharedMesh;
			if (src == null || !src.isReadable)
			{
				return;
			}
			Transform[] bones = skin.bones;
			var inLimb = new bool[bones.Length];
			for (int i = 0; i < bones.Length; i++)
			{
				inLimb[i] = bones[i] != null && bones[i].IsChildOf(l.root.bone);
			}
			int parentIndex = System.Array.IndexOf(bones, l.root.bone.parent);
			if (parentIndex < 0)
			{
				parentIndex = System.Array.IndexOf(bones, skin.rootBone);
			}
			int rootIndex = System.Array.IndexOf(bones, l.root.bone);
			BoneWeight[] weights = src.boneWeights;
			var share = new float[weights.Length];
			for (int i = 0; i < weights.Length; i++)
			{
				BoneWeight w = weights[i];
				float s = 0f;
				if (inLimb[w.boneIndex0]) s += w.weight0;
				if (inLimb[w.boneIndex1]) s += w.weight1;
				if (inLimb[w.boneIndex2]) s += w.weight2;
				if (inLimb[w.boneIndex3]) s += w.weight3;
				share[i] = s;
			}
			Mesh body = Instantiate(src);
			body.name = originalMesh.name + " (cut)";
			Mesh piece = Instantiate(src);
			piece.name = originalMesh.name + " (" + l.root.bone.name + ")";
			for (int sm = 0; sm < src.subMeshCount; sm++)
			{
				int[] tris = src.GetTriangles(sm);
				var keep = new List<int>(tris.Length);
				var cut = new List<int>();
				for (int t = 0; t < tris.Length; t += 3)
				{
					List<int> into = (share[tris[t]] + share[tris[t + 1]] + share[tris[t + 2]]) / 3f > 0.5f ? cut : keep;
					into.Add(tris[t]);
					into.Add(tris[t + 1]);
					into.Add(tris[t + 2]);
				}
				body.SetTriangles(keep, sm);
				piece.SetTriangles(cut, sm);
			}
			var bodyWeights = new BoneWeight[weights.Length];
			var pieceWeights = new BoneWeight[weights.Length];
			for (int i = 0; i < weights.Length; i++)
			{
				bodyWeights[i] = Only(weights[i], inLimb, false, Mathf.Max(parentIndex, 0));
				pieceWeights[i] = Only(weights[i], inLimb, true, rootIndex);
			}
			body.boneWeights = bodyWeights;
			piece.boneWeights = pieceWeights;
			if (bodyMesh != null)
			{
				Destroy(bodyMesh);
			}
			bodyMesh = body;
			skin.sharedMesh = body;
			var go = new GameObject(skin.name + " " + l.root.bone.name);
			go.transform.SetParent(skin.transform.parent, false);
			go.transform.SetLocalPositionAndRotation(skin.transform.localPosition, skin.transform.localRotation);
			go.transform.localScale = skin.transform.localScale;
			var smr = go.AddComponent<SkinnedMeshRenderer>();
			smr.sharedMesh = piece;
			smr.bones = bones;
			smr.rootBone = l.root.bone;
			smr.sharedMaterials = skin.sharedMaterials;
			smr.updateWhenOffscreen = true;
			var block = new MaterialPropertyBlock();
			for (int i = 0; i < skin.sharedMaterials.Length; i++)
			{
				skin.GetPropertyBlock(block, i);
				smr.SetPropertyBlock(block, i);
			}
			l.piece = smr;
		}

		private static BoneWeight Only(BoneWeight b, bool[] inLimb, bool limb, int fallback)
		{
			// Rebuilt from native code (token 0x0600004A, RVA 0x2F4A81C)
			int[] idx = { b.boneIndex0, b.boneIndex1, b.boneIndex2, b.boneIndex3 };
			float[] w = { b.weight0, b.weight1, b.weight2, b.weight3 };
			float sum = 0f;
			for (int i = 0; i < 4; i++)
			{
				if (inLimb[idx[i]] != limb)
				{
					w[i] = 0f;
				}
				sum += w[i];
			}
			if (sum < 1e-5f)
			{
				return new BoneWeight { boneIndex0 = Mathf.Max(fallback, 0), weight0 = 1f };
			}
			return new BoneWeight
			{
				boneIndex0 = idx[0],
				weight0 = w[0] / sum,
				boneIndex1 = idx[1],
				weight1 = w[1] / sum,
				boneIndex2 = idx[2],
				weight2 = w[2] / sum,
				boneIndex3 = idx[3],
				weight3 = w[3] / sum
			};
		}

		[PunRPC]
		private void RPC_Reset()
		{
			// Rebuilt from native code (token 0x0600004B, RVA 0x2F4AB48)
			ResetBody();
		}

		private void ResetBody()
		{
			// Rebuilt from native code (token 0x0600004C, RVA 0x2F47534)
			foreach (GrahamVRGrabPhysics h in hands)
			{
				if (HeldPart(h) != null)
				{
					h.ForceRelease();
				}
			}
			foreach (Limb l in limbs)
			{
				if (l == null)
				{
					continue;
				}
				if (l.piece != null)
				{
					Destroy(l.piece.gameObject);
				}
				l.piece = null;
				if (l.stump)
				{
					Destroy(l.stump.gameObject);
				}
				if (l.end)
				{
					Destroy(l.end.gameObject);
				}
				l.configured = null;
				l.heldFor = 0f;
				l.slack = 0f;
				l.taughtFor = 0f;
			}
			foreach (Part p in parts)
			{
				foreach (ConfigurableJoint j in p.bone.GetComponents<ConfigurableJoint>())
				{
					DestroyImmediate(j);
				}
			}
			if (debris != null)
			{
				for (int i = debris.childCount - 1; i >= 0; i--)
				{
					Transform child = debris.GetChild(i);
					bool isPart = false;
					foreach (Part p in parts)
					{
						isPart |= p.bone == child;
					}
					if (!isPart)
					{
						Destroy(child.gameObject);
					}
				}
			}
			for (int i = 0; i < allBones.Length; i++)
			{
				if (allBones[i] == null)
				{
					continue;
				}
				if (allBones[i].parent != boneParent[i])
				{
					allBones[i].SetParent(boneParent[i], false);
				}
				allBones[i].SetLocalPositionAndRotation(bonePos[i], boneRot[i]);
			}
			foreach (Part p in parts)
			{
				if (p.rb == null)
				{
					continue;
				}
				p.rb.position = p.bone.position;
				p.rb.rotation = p.bone.rotation;
				if (!p.rb.isKinematic)
				{
					p.rb.linearVelocity = Vector3.zero;
					p.rb.angularVelocity = Vector3.zero;
				}
			}
			foreach (Part p in parts)
			{
				MakeJoint(p);
			}
			if (bodyMesh != null)
			{
				Destroy(bodyMesh);
			}
			bodyMesh = null;
			skin.sharedMesh = originalMesh;
			haveNet = false;
			ripped = 0;
			firstRipTime = -1f;
		}

		public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x0600004D, RVA 0x2F4AB4C)
			if (!built)
			{
				return;
			}
			if (stream.IsWriting)
			{
				stream.SendNext((byte)ripped);
				for (int i = 0; i < parts.Count; i++)
				{
					stream.SendNext(parts[i].rb.position);
					stream.SendNext(parts[i].rb.rotation);
				}
				return;
			}
			int mask = (byte)stream.ReceiveNext();
			for (int i = 0; i < parts.Count; i++)
			{
				netPos[i] = (Vector3)stream.ReceiveNext();
				netRot[i] = (Quaternion)stream.ReceiveNext();
			}
			bool had = haveNet;
			haveNet = true;
			for (int i = 0; i < limbs.Length; i++)
			{
				if ((mask & (1 << i)) != 0 && (ripped & (1 << i)) == 0)
				{
					ApplyRip(i, Vector3.up, false, false);
				}
			}
			if (!had)
			{
				for (int i = 0; i < parts.Count; i++)
				{
					parts[i].rb.position = netPos[i];
					parts[i].rb.rotation = netRot[i];
				}
			}
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x0600004E, RVA 0x2F4AF48)
			if (debris != null) {
				Object.Destroy(debris.gameObject);
			}
			if (bodyMesh == null) return;
			Destroy(bodyMesh);
		}

		public GrahamVRGoreCorpse()
		{
			// Rebuilt from native code (token 0x0600004F, RVA 0x2F4B038)
			mass = 45f; holdBeforeTear = 0.25f; maxStretch = 0.25f; stretchSpring = 1400f; stretchDamper = 40f; snapAfter = 0.12f; yankForce = 650f; resetAfter = 120f;
			parts = new List<Part>();
			limbs = new Limb[5];
			byBody = new Dictionary<Rigidbody, Part>();
			hands = new List<GrahamVRGrabPhysics>();
			firstRipTime = -1f;
		}
	}
}
