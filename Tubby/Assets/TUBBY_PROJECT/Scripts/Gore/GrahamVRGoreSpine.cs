using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR
{
	[DefaultExecutionOrder(32061)]
	public class GrahamVRGoreSpine : MonoBehaviour
	{
		private const float Grip = 0.55f;

		private const float Centring = 30f;

		private const float Clear = 0.004f;

		public Action Popped;

		private Rigidbody head;

		private Transform headBase;

		private Transform stump;

		private Transform root;

		private Transform[] guides;

		private Rigidbody[] guideBodies;

		private Vector3[] line;

		private Collider[] avoid;

		private Collider[] headCols;

		private readonly List<Rigidbody> links;

		private readonly List<Collider> cols;

		private readonly List<(Collider link, Collider other)> through;

		private bool[] isOut;

		private ParticleSystem drips;

		private float spacing;

		private float length;

		private float born;

		private float nextSound;

		private float nextDrip;

		private float nextMark;

		private float nextSolid;

		private float solidAt;

		private int stains;

		private bool free;

		public bool Done
		{
			get
			{
				// Rebuilt from native code (token 0x060001B5, RVA 0x30F94DC)
				return free;
			}
		}

		private static bool Lean
		{
			get
			{
				// Rebuilt from native code (token 0x060001B6, RVA 0x30F94E4)
				return UnityEngine.Application.isMobilePlatform;
			}
		}

		public static GrahamVRGoreSpine Begin(Rigidbody head, Transform headBase, Transform stump, Transform[] spineBones, Vector3 frontWorld, Transform container, Collider[] avoid)
		{
			// Rebuilt from native code (token 0x060001B7, RVA 0x30F9534)
			var a = GrahamVRGoreFX.A;
			if (a == null) return null;
			var slices = a.spineSlices;
			if (slices == null || slices.Length == 0) return null;
			if (head == null || headBase == null || stump == null) return null;
			var list = new List<Transform>();
			list.Add(stump);
			var forward = stump.forward;
			var next = 0.03f;
			foreach (var bone in spineBones)
			{
				if (bone == null) continue;
				var d = Vector3.Dot(bone.position - stump.position, -forward);
				if (d < next) continue;
				list.Add(bone);
				next = d + 0.03f;
			}
			if (list.Count < 2) return null;
			var spine = head.gameObject.AddComponent<GrahamVRGoreSpine>();
			spine.head = head;
			spine.headBase = headBase;
			spine.stump = stump;
			spine.avoid = avoid;
			spine.headCols = head.GetComponentsInChildren<Collider>();
			spine.born = Time.time;
			spine.guides = list.ToArray();
			spine.guideBodies = new Rigidbody[list.Count];
			spine.line = new Vector3[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				spine.guideBodies[i] = list[i].GetComponentInParent<Rigidbody>();
			}
			spine.ReadLine();
			for (int i = 1; i < spine.line.Length; i++)
			{
				spine.length += Vector3.Distance(spine.line[i - 1], spine.line[i]);
			}
			int n = slices.Length;
			spine.spacing = spine.length / n;
			spine.isOut = new bool[n];
			spine.root = new GameObject("Gore Spine").transform;
			spine.root.SetParent(container, false);
			if (head.mass < 3f) head.mass = 3f;
			var basePos = headBase.position;
			var down = headBase.forward;
			var front = Vector3.ProjectOnPlane(frontWorld, down);
			if (front.sqrMagnitude <= 1e-6f) front = headBase.up;
			var rest = Quaternion.LookRotation(front, -down);
			var scale = spine.length / Mathf.Max(spine.root.lossyScale.x, 0.0001f);
			var half = 0.5f / n;
			var prev = head;
			for (int i = 0; i < n; i++)
			{
				var go = new GameObject("Vertebra " + i);
				go.transform.SetParent(spine.root, false);
				go.transform.SetPositionAndRotation(basePos + down * (spine.spacing * (i + 0.5f)), rest);
				go.transform.localScale = scale * Vector3.one;
				var mr = GrahamVRGoreFX.Model(go, slices[i], a.spineMaterial != null ? a.spineMaterial : a.bone);
				if (a.spineMaterial == null)
				{
					var block = new MaterialPropertyBlock();
					block.SetColor("_Color", new Color(0.72f, 0.36f, 0.32f, 1f));
					mr.SetPropertyBlock(block);
				}
				var col = go.AddComponent<CapsuleCollider>();
				col.direction = 1;
				col.radius = 0.035f;
				col.height = half * 2f;
				col.enabled = false;
				var rb = go.AddComponent<Rigidbody>();
				rb.mass = 0.14f;
				rb.linearDamping = 0.15f;
				rb.angularDamping = 1.5f;
				rb.automaticInertiaTensor = false;
				rb.inertiaTensor = Vector3.one * 0.0006f;
				rb.inertiaTensorRotation = Quaternion.identity;
				rb.interpolation = RigidbodyInterpolation.Interpolate;
				rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
				rb.solverIterations = Lean ? 8 : 12;
				rb.solverVelocityIterations = Lean ? 3 : 4;
				rb.maxAngularVelocity = 20f;
				rb.maxDepenetrationVelocity = 1.5f;
				var swing = i == 0 ? 50f : 24f;
				var joint = go.AddComponent<ConfigurableJoint>();
				joint.autoConfigureConnectedAnchor = false;
				joint.connectedBody = prev;
				joint.anchor = new Vector3(0f, half, 0f);
				joint.connectedAnchor = prev == head ? head.transform.InverseTransformPoint(basePos) : new Vector3(0f, -half, 0f);
				joint.xMotion = joint.yMotion = joint.zMotion = ConfigurableJointMotion.Locked;
				joint.angularXMotion = joint.angularYMotion = joint.angularZMotion = ConfigurableJointMotion.Limited;
				joint.lowAngularXLimit = new SoftJointLimit { limit = -swing };
				joint.highAngularXLimit = new SoftJointLimit { limit = swing };
				joint.angularZLimit = new SoftJointLimit { limit = swing };
				joint.angularYLimit = new SoftJointLimit { limit = i == 0 ? 10f : 4f };
				joint.rotationDriveMode = RotationDriveMode.Slerp;
				joint.slerpDrive = new JointDrive { positionSpring = 3f, positionDamper = 0.2f, maximumForce = float.MaxValue };
				joint.projectionMode = JointProjectionMode.PositionAndRotation;
				joint.projectionDistance = 0.01f;
				joint.projectionAngle = 5f;
				joint.enableCollision = false;
				var grab = go.AddComponent<GrahamVRGrabData>();
				grab.canGrab = false;
				grab.allowTwoHanded = true;
				go.AddComponent<GrahamGoreSpineBone>().spine = spine;
				spine.links.Add(rb);
				spine.cols.Add(col);
				prev = rb;
			}
			spine.drips = GrahamVRGoreFX.DripSystem(spine.root);
			spine.Lay(rest);
			GrahamVRGoreFX.Sound(a.pull, stump.position, 1f, 0.04f);
			return spine;
		}

		private void ReadLine()
		{
			// Rebuilt from native code (token 0x060001B8, RVA 0x30FA66C)
			var local = 0;
			for (int local2 = 4; local2 - 4 < (int)guides.Length; local2++) {
				if (guides[local2 - 4] != null) {
					var position = guides[local2 - 4].position;
					var local3 = local;
					line[local3 / 12].x = position.x; line[local3 / 12].y = position.y;
					line[local3 / 12].z = position.z;
				}
				local = local + 12;
			}
		}

		private Vector3 Near(Vector3 x, out float depth, out Vector3 axis, out int segment)
		{
			// Rebuilt from native code (token 0x060001B9, RVA 0x30FB3B8)
			var best = line[0];
			depth = 0f;
			axis = Vector3.down;
			segment = 0;
			var bestSqr = float.MaxValue;
			var along = 0f;
			for (int i = 0; i < line.Length - 1; i++)
			{
				var d = line[i + 1] - line[i];
				var len = d.magnitude;
				if (len < 1e-5f) continue;
				var dir = d / len;
				var t = Vector3.Dot(x - line[i], dir);
				if (t <= 0f && i != 0) t = 0f;
				if (i < line.Length - 2) t = Mathf.Min(t, len);
				var p = line[i] + dir * t;
				var sqr = (x - p).sqrMagnitude;
				if (sqr < bestSqr)
				{
					bestSqr = sqr;
					best = p;
					depth = along + t;
					axis = dir;
					segment = i;
				}
				along += len;
			}
			return best;
		}

		private void Lay(Quaternion rest)
		{
			// Rebuilt from native code (token 0x060001BA, RVA 0x30FA768)
			var n = links.Count;
			var from = headBase.position;
			var to = line[0];
			var gap = Vector3.Distance(from, to);
			var up = rest * Vector3.up;
			var entry = (line[1] - line[0]).normalized;
			var path = new List<Vector3>();
			var c1 = from - up * (gap * 0.4f);
			var c2 = to - entry * (gap * 0.4f);
			for (int i = 0; i < 16; i++)
			{
				var t = i / 16f;
				var u = 1f - t;
				path.Add(from * (u * u * u) + c1 * (3f * u * u * t) + c2 * (3f * u * t * t) + to * (t * t * t));
			}
			path.AddRange(line);
			var exit = (line[line.Length - 1] - line[line.Length - 2]).normalized;
			path.Add(line[line.Length - 1] + exit * length);
			var lead = 0f;
			for (int i = 0; i < 16; i++)
			{
				lead += Vector3.Distance(path[i], path[i + 1]);
			}
			var points = new Vector3[n + 1];
			var walked = 0f;
			var seg = 0;
			for (int k = 0; k <= n; k++)
			{
				var want = spacing * k;
				var segLen = Vector3.Distance(path[seg], path[seg + 1]);
				while (seg < path.Count - 2 && walked + segLen < want)
				{
					walked += segLen;
					seg++;
					segLen = Vector3.Distance(path[seg], path[seg + 1]);
				}
				points[k] = segLen > 1e-6f ? Vector3.Lerp(path[seg], path[seg + 1], (want - walked) / segLen) : path[seg];
			}
			var prevDir = rest * Vector3.up;
			var rot = rest;
			for (int i = 0; i < n; i++)
			{
				var d = points[i] - points[i + 1];
				var dir = d.sqrMagnitude > 1e-10f ? d.normalized : prevDir;
				rot = Quaternion.FromToRotation(prevDir, dir) * rot;
				var mid = (points[i] + points[i + 1]) * 0.5f;
				var rb = links[i];
				rb.transform.SetPositionAndRotation(mid, rot);
				rb.position = mid;
				rb.rotation = rot;
				rb.linearVelocity = head.linearVelocity;
				rb.angularVelocity = Vector3.zero;
				if ((i + 0.5f) * spacing < lead - Clear) Emerge(i);
				prevDir = dir;
			}
			Physics.SyncTransforms();
		}

		private void Emerge(int i)
		{
			// Rebuilt from native code (token 0x060001BB, RVA 0x30FB63C)
			isOut[i] = true;
			var col = cols[i];
			col.enabled = true;
			foreach (var other in headCols)
			{
				Ignore(col, other);
			}
			for (int j = 0; j < cols.Count; j++)
			{
				if (i != j) Ignore(col, cols[j]);
			}
			foreach (var other in avoid)
			{
				if (Ignore(col, other)) through.Add((col, other));
			}
			var grab = links[i].GetComponent<GrahamVRGrabData>();
			if (grab == null) return;
			grab.canGrab = true;
		}

		private static bool Ignore(Collider a, Collider b)
		{
			// Rebuilt from native code (token 0x060001BC, RVA 0x30FB910)
			bool flag;
			if (!(a == null)) {
				if (!(b == null || !a.enabled || !b.enabled || !a.gameObject.activeInHierarchy || !b.gameObject.activeInHierarchy)) {
					Physics.IgnoreCollision(a, b);
					flag = true;
					return flag;
				}
			}
			flag = false;
			return flag;
		}

		public void PassThrough(List<Collider> others)
		{
			// Rebuilt from native code (token 0x060001BD, RVA 0x30FBA48)
			foreach (var link in cols)
			{
				foreach (var other in others)
				{
					if (Ignore(link, other)) through.Add((link, other));
				}
			}
		}

		private void Shed(int i, Vector3 outward)
		{
			// Rebuilt from native code (token 0x060001BE, RVA 0x30FBD18)
			Emerge(i);
			var a = GrahamVRGoreFX.A;
			var rigidbody = links[i];
			var linearVelocity = rigidbody.linearVelocity;
			GrahamVRGoreFX.Fling(drips, line[0], new Vector3(outward.x * 0.7f + linearVelocity.x * 0.35f, outward.y * 0.7f + linearVelocity.y * 0.35f, outward.z * 0.7f + linearVelocity.z * 0.35f), (GrahamVRGoreSpine.Lean ? 4 : 9), 0.6f);
			UnityEngine.AudioClip[] bone_;
			if (!(!(Time.time >= nextSound))) {
				if (a != null) {
					if (!(UnityEngine.Random.value < 0.55f)) {
						bone_ = a.bone_;
					} else {
						bone_ = a.squelch;
					}
					GrahamVRGoreFX.Sound(bone_, line[0], 0.8f, 0.08f, 14f);
					nextSound = Time.time + 0.16f;
				}
			}
			var lean = GrahamVRGoreSpine.Lean;
			if (i - i / (lean ? 3 : 2) * (lean ? 3 : 2) == 0) {
				GrahamVRGoreStrings.Make(stump, rigidbody.transform, 1, 0.03f);
			}
			Popped?.Invoke();
		}

		private void Free()
		{
			// Rebuilt from native code (token 0x060001BF, RVA 0x30FC830)
			Transform transform = default;
			if (free) return;
			free = true;
			solidAt = Time.time + 0.4f;
			for (int local = 0; local < links.Count; local++) {
				if (!isOut[local]) {
					if (links[local] != null) {
						Emerge(local);
					}
				}
			}
			var a = GrahamVRGoreFX.A;
			if (links.Count < 1) {
				transform = null;
			} else if (links[links.Count - 1] == null) {
				transform = null;
			} else {
				transform = links[links.Count - 1].transform;
			}
			if (stump == null) return;
			if (transform != null) {
				if (a != null) {
					GrahamVRGoreFX.Sound(a.tear, stump.position, 1f, 0.08f, 14f);
					GrahamVRGoreFX.Sound(a.bone_, stump.position, 0.9f, 0.08f, 14f);
				}
				GrahamVRGoreFX.Burst(stump.position, stump.forward, 30, 1f, root);
				GrahamVRGoreFX.Spurt(stump, 4f, 0.8f);
				GrahamVRGoreFX.Pool(transform, 15f);
				GrahamVRGoreStrings.Make(stump, transform, 4, 0.04f); return;
			}
		}

		public void ReleaseAll()
		{
			// Rebuilt from native code (token 0x060001C0, RVA 0x30FCC1C)
			Free();
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x060001C1, RVA 0x30FCC20)
			if (head == null || links.Count == 0 || links[0] == null)
			{
				Destroy(this);
				return;
			}
			Slide();
			Bleed();
			if (through.Count == 0) return;
			if (Time.time < solidAt) return;
			if (Time.time < nextSolid) return;
			nextSolid = Time.time + 0.1f;
			for (int i = through.Count - 1; i >= 0; i--)
			{
				var (link, other) = through[i];
				if (link == null || other == null || !other.enabled)
				{
					through.RemoveAt(i);
					continue;
				}
				var p = link.attachedRigidbody.position;
				if ((other.ClosestPoint(p) - p).sqrMagnitude >= 0.0004f)
				{
					Physics.IgnoreCollision(link, other, false);
					through.RemoveAt(i);
				}
			}
		}

		private void Slide()
		{
			// Rebuilt from native code (token 0x060001C2, RVA 0x30FCF30)
			float x;
			float y;
			float z;
			float x_2;
			float y_2;
			float z_2;
			int num;
			int num2 = 0;
			Vector3 vector3 = default;
			if (!free) {
				if (stump == null) {
					Free();
					return;
				}
				if (headBase == null) {
					Free();
					return;
				}
				ReadLine();
				var position = headBase.position;
				if (Mathf.Sqrt((position.z - line[0].z) * (position.z - line[0].z) + ((position.x - line[0].x) * (position.x - line[0].x) + (position.y - line[0].y) * (position.y - line[0].y))) > (length * 1.15f)) {
					Free();
					return;
				}
				var local = 0;
				var local2 = 0;
				while (!(local >= links.Count)) {
					var rigidbody = links[local];
					if (rigidbody == null) {
						num = local2;
						local++;
						local2 = num;
						continue;
					}
					if (isOut[local]) {
						num = local2;
						local++;
						local2 = num;
						continue;
					}
					var vector32 = Near(rigidbody.position, out var slot_2C, out vector3, out num2);
					if (!(slot_2C < -0.004f)) {
						var rigidbody2 = guideBodies[num2];
						if (rigidbody2 == null) {
							x = Vector3.zero.x;
							y = Vector3.zero.y;
							z = Vector3.zero.z;
						} else {
							var pointVelocity = rigidbody2.GetPointVelocity(rigidbody.position);
							x = pointVelocity.x;
							y = pointVelocity.y;
							z = pointVelocity.z;
						}
						var linearVelocity = rigidbody.linearVelocity;
						var z_3 = vector3.z;
						var y_3 = vector3.y;
						var x_3 = vector3.x;
						var local3 = (linearVelocity.z - z) * z_3 + (vector3.x * (linearVelocity.x - x) + (linearVelocity.y - y) * y_3);
						var position2 = rigidbody.position;
						rigidbody.linearVelocity = new Vector3((vector32.x - position2.x) * 30f + (x + vector3.x * (local3 * 0.55f)), (vector32.y - position2.y) * 30f + (y + y_3 * (local3 * 0.55f)), (vector32.z - position2.z) * 30f + (z + z_3 * (local3 * 0.55f)));
						if (rigidbody2 == null) {
							x_2 = Vector3.zero.x;
							y_2 = Vector3.zero.y;
							z_2 = Vector3.zero.z;
						} else {
							var angularVelocity = rigidbody2.angularVelocity;
							x_2 = angularVelocity.x;
							y_2 = angularVelocity.y;
							z_2 = angularVelocity.z;
						}
						rigidbody.angularVelocity = new Vector3(x_2, y_2, z_2);
						var quaternion = Quaternion.FromToRotation(rigidbody.rotation * Vector3.up, new Vector3(-x_3, -y_3, -z_3));
						var rotation = rigidbody.rotation;
						rigidbody.MoveRotation(Quaternion.Slerp(rigidbody.rotation, new Quaternion(quaternion.y * rotation.z + (quaternion.w * rotation.x + quaternion.x * rotation.w) - quaternion.z * rotation.y, quaternion.z * rotation.x + (quaternion.w * rotation.y + quaternion.y * rotation.w) - quaternion.x * rotation.z, quaternion.x * rotation.y + (quaternion.w * rotation.z + quaternion.z * rotation.w) - quaternion.y * rotation.x, quaternion.w * rotation.w - quaternion.x * rotation.x - quaternion.y * rotation.y - quaternion.z * rotation.z), 0.4f));
						var gravity = Physics.gravity;
						var mass = rigidbody.mass;
						rigidbody.AddForce(new Vector3(-(gravity.x * mass), -(gravity.y * mass), -(gravity.z * mass)));
						num = 1;
						local++;
						local2 = num;
						continue;
					}
					Shed(local, new Vector3(-vector3.x, -vector3.y, -vector3.z));
					num = local2;
					local++;
					local2 = num;
				}
				if ((local2 & (1L << 0)) != 0) {
					return;
				}
				Free();
			}
		}

		private void Bleed()
		{
			// Rebuilt from native code (token 0x060001C3, RVA 0x30FD580)
			if (Time.time < nextDrip) return;
			var num3 = UnityEngine.Random.Range(0, links.Count);
			var rigidbody = links[num3];
			float time;
			float local;
			float num;
			if (rigidbody == null || !isOut[(int)num3]) {
				time = Time.time;
				local = 0.05f;
				num = time + local;
				nextDrip = num;
				return;
			}
			var linearVelocity = rigidbody.linearVelocity;
			var position = rigidbody.position;
			var local2 = Time.time - born;
			var right = rigidbody.transform.right;
			var num4 = UnityEngine.Random.Range(-0.03f, 0.03f);
			float num2;
			if (!(local2 < 60f)) {
				num2 = right.z * num4;
			} else if (!(Mathf.Sqrt(linearVelocity.z * linearVelocity.z + (linearVelocity.x * linearVelocity.x + linearVelocity.y * linearVelocity.y)) > 3.5f)) {
				num2 = Mathf.Sqrt(linearVelocity.z * linearVelocity.z + (linearVelocity.x * linearVelocity.x + linearVelocity.y * linearVelocity.y));
			} else {
				var linearVelocity2 = rigidbody.linearVelocity;
				GrahamVRGoreFX.Fling(drips, new Vector3(position.x + right.x * num4, position.y + right.y * num4, position.z + right.z * num4), new Vector3(linearVelocity2.x * 0.8f, linearVelocity2.y * 0.8f, linearVelocity2.z * 0.8f), 2, 0.25f);
				time = Time.time;
				local = 0.16f;
				num = time + local;
				nextDrip = num;
				return;
			}
			if (!(local2 < 16f)) {
				time = Time.time;
				local = 0.5f;
				num = time + local;
				nextDrip = num;
				return;
			}
			GrahamVRGoreFX.Drip(drips, new Vector3(position.x + right.x * num4, position.y + right.y * num4, position.z + right.z * num4), 1, 0.2f);
			var lean = GrahamVRGoreSpine.Lean;
			num = Time.time + ((lean ? 0.12f : 0.07f) + (Mathf.Sqrt(local2 * 0.0625f) > 1f ? 1f : Mathf.Sqrt(local2 * 0.0625f)) * (0.9f - (lean ? 0.12f : 0.07f)));
			nextDrip = num;
		}

		internal void Hit(Collision c)
		{
			// Rebuilt from native code (token 0x060001C4, RVA 0x30FD908)
			var speed = c.relativeVelocity.magnitude;
			if (speed < 1.1f || c.contactCount == 0) return;
			if (Time.time < nextMark) return;
			nextMark = Time.time + 0.08f;
			var contact = c.GetContact(0);
			var t = Mathf.Clamp01((speed - 1.1f) / 5.9f);
			if ((c.rigidbody == null || c.rigidbody.isKinematic) && stains < 40)
			{
				stains++;
				GrahamVRGoreFX.Decal(contact.point, contact.normal, Mathf.Lerp(0.06f, 0.16f, t), false, -c.relativeVelocity);
			}
			GrahamVRGoreFX.Fling(drips, contact.point + contact.normal * 0.01f, contact.normal * Mathf.Lerp(1.4f, 3.6f, t), Mathf.RoundToInt(Mathf.Lerp(4f, 12f, t)), 0.8f);
			var a = GrahamVRGoreFX.A;
			if (a == null) return;
			GrahamVRGoreFX.Sound(a.splat, contact.point, Mathf.Lerp(0.3f, 1f, t));
			if (t > 0.5f) GrahamVRGoreFX.Sound(a.bone_, contact.point, Mathf.Lerp(0.5f, 1f, t));
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x060001C5, RVA 0x30FDE8C)
			if (root == null) return;
			Destroy(root.gameObject);
		}

		public GrahamVRGoreSpine()
		{
			// Rebuilt from native code (token 0x060001C6, RVA 0x30FDF34)
			links = new List<Rigidbody>();
			cols = new List<Collider>();
			through = new List<System.ValueTuple<Collider, Collider>>();
			solidAt = float.MaxValue;
		}
	}
}
