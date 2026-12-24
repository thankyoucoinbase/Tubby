using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

namespace GrahamVR
{
	[RequireComponent(typeof(Rigidbody))]
	public class GrahamVRGrappler : MonoBehaviourPun, IPunObservable
	{
		private enum State
		{
			Idle = 0,
			Flying = 1,
			Attached = 2,
			Retracting = 3
		}

		[Header("Hook")]
		public float range;

		public float hookSpeed;

		[Header("Reeling in")]
		public float pullSpeed;

		public float pullAcceleration;

		public float arriveDistance;

		public float maxPullSeconds;

		public float arriveHop;

		public float momentumSeconds;

		[Header("Look & sound (set by Tools > Tubby > Set Up Grappler)")]
		public Material ropeMaterial;

		public Material sparkMaterial;

		public AudioClip fireClip;

		public AudioClip hitClip;

		public AudioClip missClip;

		public AudioClip reelClip;

		public AudioClip releaseClip;

		[Header("Effects (the AR's gunfire + impact, copied by Tools > Tubby > Grappler Effects)")]
		public ParticleSystem muzzleFlash;

		public ParticleSystem muzzleFire;

		public ParticleSystem muzzleSmoke;

		public ParticleSystem muzzleSparks;

		public Light muzzleLight;

		public ParticleSystem hitFlash;

		public ParticleSystem hitSparks;

		public ParticleSystem hitDust;

		public Light hitLight;

		public float lightIntensity;

		private State state;

		private Vector3 point;

		private Vector3 hitNormal;

		private bool willHit;

		private float travel;

		private float distance;

		private float slack;

		private float attachedAt;

		private GrahamVRContinuousMovementPhysics pausedMove;

		private Rigidbody body;

		private GrahamVRGrabData grabData;

		private GrahamVRGrabData[] allGrabData;

		private Transform plunger;

		private Transform shootPoint;

		private Transform bodyMesh;

		private LineRenderer line;

		private Transform hook;

		private AudioSource reel;

		private GameObject plungerCopy;

		private LineRenderer aimRing;

		private Transform aimDot;

		private const int Points = 20;

		private const int RingPoints = 28;

		private GrahamVRGrabPhysics[] hands;

		private float nextHandSearch;

		private GrahamVRGrabPhysics holder;

		private bool triggerDown;

		private bool heldByOther;

		private bool ignoredBody;

		private static GrahamVRContinuousMovementPhysics cachedMove;

		private bool Networked
		{
			get
			{
				// Rebuilt from native code (token 0x06000647, RVA 0x318F538)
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
				// Rebuilt from native code (token 0x06000648, RVA 0x318F608)
				bool flag;
				if (!this.Networked) {
					flag = true;
				} else {
					flag = this.photonView.IsMine;
				}
				return flag;
			}
		}

		private Vector3 MuzzlePoint
		{
			get
			{
				// Rebuilt from native code (token 0x0600064B, RVA 0x3190B24)
				if (shootPoint == null) {
					if (plunger == null) {
						return this.transform.position;
					}
					return GrahamVRGrappler.Centre(plunger);
				}
				return shootPoint.position;
			}
		}

		private Vector3 MuzzleDirection
		{
			get
			{
				// Rebuilt from native code (token 0x0600064C, RVA 0x3190CAC)
				Transform transform;
				float x;
				float y;
				float z;
				if (shootPoint == null) {
					if (plunger == null) {
						transform = this.transform;
					} else if (bodyMesh == null) {
						transform = this.transform;
					} else {
						var vector3 = GrahamVRGrappler.Centre(plunger);
						var vector32 = GrahamVRGrappler.Centre(bodyMesh);
						var local = (vector3.z - vector32.z) * (vector3.z - vector32.z) + ((vector3.x - vector32.x) * (vector3.x - vector32.x) + (vector3.y - vector32.y) * (vector3.y - vector32.y));
						if (!(local > 1e-04f)) {
							transform = this.transform;
						} else {
							if (!(Mathf.Sqrt(local) > 1e-05f)) {
								x = Vector3.zero.x;
								y = Vector3.zero.y;
								z = Vector3.zero.z;
								return new Vector3(x, y, z);
							}
							x = (vector3.x - vector32.x) / Mathf.Sqrt(local);
							y = (vector3.y - vector32.y) / Mathf.Sqrt(local);
							z = (vector3.z - vector32.z) / Mathf.Sqrt(local);
							return new Vector3(x, y, z);
						}
					}
				} else {
					transform = shootPoint;
				}
				var forward = transform.forward;
				x = forward.x;
				y = forward.y;
				z = forward.z;
				return new Vector3(x, y, z);
			}
		}

		private void IgnoreMyBody()
		{
			// Rebuilt from native code (token 0x06000646, RVA 0x318F2D8)
			ignoredBody = true;
			var transform = GrahamVRGrappler.LocalRigRoot();
			if (transform == null) return;
			var componentsInChildren = GetComponentsInChildren<Collider>(true);
			var componentsInChildren2 = transform.GetComponentsInChildren<Collider>(true);
			if (componentsInChildren2.Length < 1) return;
			var local = 0;
			var num2 = componentsInChildren2.Length & 0xFFFFFFFF;
			int num;
			while (true) {
				if (componentsInChildren.Length < 1) {
					num = local;
				} else {
					var collider = componentsInChildren2[local];
					var local2 = local;
					var local3 = 0;
					var num3 = componentsInChildren.Length & 0xFFFFFFFF;
					while (true) {
						var collider2 = componentsInChildren[local3];
						if (collider2 != null) {
							if (collider != null) {
								Physics.IgnoreCollision(collider2, collider, true);
							}
						}
						if (local3 + 1 < (int)componentsInChildren.Length) {
							local3++;
							num3 = componentsInChildren.Length;
							continue;
						}
						break;
					}
					num = local2;
				}
				if (num + 1 < (int)componentsInChildren2.Length) {
					local = num + 1;
					num2 = componentsInChildren2.Length;
					continue;
				}
				break;
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000649, RVA 0x318F648)
			GrahamVRGrabData grahamVRGrabData = default;
			ref Transform grahamVRGrappler = ref plunger;
			body = GetComponent<Rigidbody>();
			grabData = GetComponent<GrahamVRGrabData>();
			if (grabData == null) {
				grabData = this.gameObject.AddComponent<GrahamVRGrabData>();
				grabData.allowTwoHanded = true;
			}
			grabData.canGrab = true;
			var list = new List<GrahamVRGrabData>();
			list.Add(grabData);
			var componentsInChildren = GetComponentsInChildren<Collider>(true);
			for (int local = 0; local < componentsInChildren.Length; local++) {
				var collider = componentsInChildren[(int)local];
				if (!collider.isTrigger) {
					var grahamVRGrabData2 = collider.GetComponent<GrahamVRGrabData>();
					if (grahamVRGrabData2 != null) {
						grahamVRGrabData = grahamVRGrabData2;
					} else {
						var grahamVRGrabData3 = collider.gameObject.AddComponent<GrahamVRGrabData>();
						grahamVRGrabData3.leftHandGrabPosition = grabData.leftHandGrabPosition;
						grahamVRGrabData3.allowTwoHanded = grabData.allowTwoHanded;
						grahamVRGrabData3.rightHandGrabPosition = grabData.rightHandGrabPosition;
						grahamVRGrabData = grahamVRGrabData3;
					}
					grahamVRGrabData.canGrab = true;
					if (!list.Contains(grahamVRGrabData)) {
						list.Add(grahamVRGrabData);
					}
				}
			}
			allGrabData = list.ToArray();
			var componentsInChildren2 = GetComponentsInChildren<Transform>(true);
			if (componentsInChildren2.Length < 1) {
				AlignToBarrel();
				BuildRope(); return;
			}
			var local2 = 0;
			do {
				var transform = componentsInChildren2[(int)local2];
				switch (transform.name) {
					case "Cylinder.001":
						grahamVRGrappler = ref plunger;
						grahamVRGrappler = transform;
						break;
					case "Circle":
						grahamVRGrappler = ref bodyMesh;
						grahamVRGrappler = transform;
						break;
					case "ShootPoint":
						grahamVRGrappler = ref shootPoint;
						grahamVRGrappler = transform;
						break;
				}
				local2++;
			} while (local2 < componentsInChildren2.Length);
			AlignToBarrel();
			BuildRope();
		}

		public void AlignToBarrel()
		{
			// Rebuilt from native code (token 0x0600064A, RVA 0x318FB3C)
			if (grabData == null) grabData = GetComponent<GrahamVRGrabData>();
			if (shootPoint == null)
			{
				foreach (var t in GetComponentsInChildren<Transform>(true))
				{
					if (t.name == "ShootPoint") shootPoint = t;
				}
			}
			Renderer tube = null;
			foreach (var r in GetComponentsInChildren<Renderer>(true))
			{
				if (r.name.Contains("GlassTube") && !(r is LineRenderer))
				{
					tube = r;
					break;
				}
			}
			var grip = grabData == null ? null : grabData.rightHandGrabPosition != null ? grabData.rightHandGrabPosition : grabData.leftHandGrabPosition;
			var dir = transform.forward;
			var at = (shootPoint != null ? shootPoint : transform).position;
			Mesh mesh = null;
			if (tube != null)
			{
				if (tube.GetComponent<MeshFilter>() != null) mesh = tube.GetComponent<MeshFilter>().sharedMesh;
				else if (tube is SkinnedMeshRenderer skin) mesh = skin.sharedMesh;
			}
			if (mesh != null)
			{
				var bounds = mesh.bounds;
				var size = bounds.size;
				var axis = size.x >= size.y && size.x >= size.z ? Vector3.right : size.y >= size.z ? Vector3.up : Vector3.forward;
				var worldAxis = tube.transform.TransformDirection(axis).normalized;
				var centre = tube.transform.TransformPoint(bounds.center);
				var hold = (grip != null ? grip : transform).position;
				var half = Vector3.Dot(bounds.extents, axis) * tube.transform.lossyScale.magnitude;
				if (Vector3.Dot(worldAxis, centre - hold) < 0f) worldAxis = -worldAxis;
				dir = worldAxis;
				at = centre + worldAxis * (half / 1.7320508f);
			}
			var up = Vector3.ProjectOnPlane(transform.up, dir);
			if (up.sqrMagnitude < 0.0001f) up = Vector3.ProjectOnPlane(transform.forward, dir);
			var rot = Quaternion.LookRotation(dir, up.normalized);
			if (shootPoint != null) shootPoint.SetPositionAndRotation(at, rot);
			if (grabData == null) return;
			if (grabData.rightHandGrabPosition != null) grabData.rightHandGrabPosition.rotation = rot;
			if (grabData.leftHandGrabPosition != null) grabData.leftHandGrabPosition.rotation = rot;
		}

		private bool Aim(out RaycastHit best)
		{
			// Rebuilt from native code (token 0x0600064D, RVA 0x3190E7C)
			best = default;
			var hits = Physics.RaycastAll(MuzzlePoint, MuzzleDirection, range, ~(1 << 2), QueryTriggerInteraction.Ignore);
			var rig = LocalRigRoot();
			var found = false;
			var nearest = float.MaxValue;
			foreach (var hit in hits)
			{
				if (hit.collider.transform.IsChildOf(transform)) continue;
				if (rig != null && hit.collider.transform.IsChildOf(rig)) continue;
				if (hit.collider.GetComponentInParent<GrahamVR.Networking.GrahamVRNetworkPlayer>() != null) continue;
				if (!(hit.distance < nearest)) continue;
				nearest = hit.distance;
				best = hit;
				found = true;
			}
			return found;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600064E, RVA 0x3191134)
			holder = HeldBy();
			if (!(holder == null || ignoredBody)) {
				IgnoreMyBody();
			}
			if (!(holder == null || !this.Networked || this.photonView.IsMine)) {
				this.photonView.RequestOwnership();
			}
			var rigidbody = body;
			bool flag;
			if (!this.InControl) {
				flag = holder == null;
			} else {
				flag = false;
			}
			rigidbody.isKinematic = flag;
			bool flag2;
			if (!heldByOther) {
				flag2 = true;
			} else {
				flag2 = holder != null;
			}
			var grahamVRGrabDataArray = allGrabData;
			if (!(grahamVRGrabDataArray.Length < 1)) {
				var local = 0;
				var num = grahamVRGrabDataArray.Length & 0xFFFFFFFF;
				while (true) {
					var grahamVRGrabData = grahamVRGrabDataArray[local];
					if (grahamVRGrabData != null) {
						grahamVRGrabData.canGrab = flag2;
					}
					if (local + 1 < (int)grahamVRGrabDataArray.Length) {
						local++;
						num = grahamVRGrabDataArray.Length;
						continue;
					}
					break;
				}
			}
			if (holder == null) {
				if (triggerDown) {
					triggerDown = false;
					Release();
				}
			} else {
				HandleTrigger();
			}
			TickRope();
			UpdateAim();
		}

		private void HandleTrigger()
		{
			// Rebuilt from native code (token 0x0600064F, RVA 0x319168C)
			if (!(GrahamVRPCInput.Trigger((holder.eh != easyInputs.EasyHand.LeftHand ? UnityEngine.XR.XRNode.RightHand : UnityEngine.XR.XRNode.LeftHand)) > 0.6f)) {
				if (!triggerDown) return;
				triggerDown = false;
				Release(); return;
			}
			if (triggerDown) return;
			triggerDown = true;
			Fire();
		}

		private void Fire()
		{
			// Rebuilt from native code (token 0x06000650, RVA 0x3192198)
			if (state != State.Idle) return;
			var flag = Aim(out var slot_20);
			float y;
			float num;
			float num2;
			float num3;
			float x;
			float z;
			if (!flag) {
				var muzzlePoint = this.MuzzlePoint;
				var muzzleDirection = this.MuzzleDirection;
				var muzzleDirection2 = this.MuzzleDirection;
				y = -muzzleDirection2.y;
				num = muzzlePoint.x + muzzleDirection.x * range;
				num2 = muzzlePoint.z + muzzleDirection.z * range;
				num3 = muzzlePoint.y + muzzleDirection.y * range;
				x = -muzzleDirection2.x;
				z = -muzzleDirection2.z;
			} else {
				var point2 = slot_20.point;
				var normal = slot_20.normal;
				y = normal.y;
				num = point2.x;
				num2 = point2.z;
				num3 = point2.y;
				x = normal.x;
				z = normal.z;
			}
			StartRope(new Vector3(num, num3, num2), flag, new Vector3(x, y, z));
			Haptic(0.6f, 0.08f);
			if (!this.Networked) return;
			var photonView = this.photonView;
			var array = new object[] { (object)new Vector3(num, num3, num2), flag, (object)new Vector3(x, y, z) };
			photonView.RPC("RPC_Fire", RpcTarget.Others, array);
		}

		private void Release()
		{
			// Rebuilt from native code (token 0x06000651, RVA 0x319174C)
			if (state == State.Idle) return;
			if (state == State.Retracting) return;
			StopRope();
			if (!this.Networked) return;
			this.photonView.RPC("RPC_Release", RpcTarget.Others, System.Array.Empty<object>());
		}

		[PunRPC]
		private void RPC_Fire(Vector3 p, bool hit, Vector3 n)
		{
			// Rebuilt from native code (token 0x06000652, RVA 0x3192828)
			StartRope(p, hit, n);
		}

		[PunRPC]
		private void RPC_Release()
		{
			// Rebuilt from native code (token 0x06000653, RVA 0x319282C)
			StopRope();
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x06000654, RVA 0x3192830)
			if (state != State.Attached) return;
			if (holder == null) return;
			var move = LocalMove();
			if (move == null) return;
			var rb = move.rb == null ? move.GetComponent<Rigidbody>() : move.rb;
			if (rb == null || rb.isKinematic)
			{
				Release();
				return;
			}
			if (move.enabled)
			{
				move.enabled = false;
				pausedMove = move;
			}
			var cam = move.GetComponentInChildren<Camera>();
			var from = cam == null ? rb.position : cam.transform.position;
			var toPoint = point - from;
			if (toPoint.magnitude < arriveDistance || Time.time - attachedAt > maxPullSeconds)
			{
				rb.linearVelocity = rb.linearVelocity * 0.4f + Vector3.up * arriveHop;
				triggerDown = false;
				Release();
				return;
			}
			rb.linearVelocity = Vector3.MoveTowards(rb.linearVelocity, toPoint.normalized * pullSpeed, pullAcceleration * Time.fixedDeltaTime);
		}

		private void BuildRope()
		{
			// Rebuilt from native code (token 0x06000655, RVA 0x319066C)
			var gameObject = new GameObject("Grapple Rope");
			gameObject.transform.SetParent(this.transform, false);
			line = gameObject.AddComponent<LineRenderer>();
			line.positionCount = 20;
			line.useWorldSpace = true;
			line.widthMultiplier = 0.018f;
			line.numCapVertices = 2;
			line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			line.receiveShadows = false;
			line.sharedMaterial = ropeMaterial;
			var lineRenderer = line;
			lineRenderer.endColor = new Color(0.22f, 0.17f, 0.12f, 1f);
			lineRenderer.startColor = new Color(0.22f, 0.17f, 0.12f, 1f);
			line.enabled = false;
			hook = new GameObject("Grapple Hook").transform;
			hook.SetParent(gameObject.transform, false);
			var primitive = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			UnityEngine.Object.Destroy(primitive.GetComponent<Collider>());
			primitive.name = "Blob";
			primitive.transform.SetParent(hook, false);
			primitive.transform.localScale = new Vector3(0.09f, 0.09f, 0.05f);
			var renderer = primitive.GetComponent<Renderer>();
			renderer.sharedMaterial = ropeMaterial;
			var materialPropertyBlock = new MaterialPropertyBlock();
			materialPropertyBlock.SetColor("_Color", new Color(0.75f, 0.12f, 0.12f, 1f));
			renderer.SetPropertyBlock(materialPropertyBlock);
			hook.gameObject.SetActive(false);
			reel = gameObject.AddComponent<AudioSource>();
			reel.clip = reelClip;
			reel.loop = true;
			reel.spatialBlend = 1f;
			reel.minDistance = 1f;
			reel.maxDistance = 20f;
			reel.volume = 0.45f;
			reel.playOnAwake = false;
		}

		private void StartRope(Vector3 p, bool hit, Vector3 n)
		{
			// Rebuilt from native code (token 0x06000656, RVA 0x3192454)
			point.x = p.x;
			point.y = p.y;
			willHit = hit;
			point.z = p.z;
			hitNormal = n;
			travel = 0f;
			slack = 1f;
			var muzzlePoint = this.MuzzlePoint;
			state = State.Flying;
			distance = Mathf.Sqrt((muzzlePoint.z - p.z) * (muzzlePoint.z - p.z) + ((muzzlePoint.x - p.x) * (muzzlePoint.x - p.x) + (muzzlePoint.y - p.y) * (muzzlePoint.y - p.y)));
			line.enabled = true;
			hook.gameObject.SetActive(true);
			hook.SetParent(null, true);
			hook.position = muzzlePoint;
			float x;
			float y;
			float z;
			if (!(Mathf.Sqrt((p.z - muzzlePoint.z) * (p.z - muzzlePoint.z) + ((p.x - muzzlePoint.x) * (p.x - muzzlePoint.x) + (p.y - muzzlePoint.y) * (p.y - muzzlePoint.y))) > 1e-05f)) {
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			} else {
				var local = (p.x - muzzlePoint.x) / Mathf.Sqrt((p.z - muzzlePoint.z) * (p.z - muzzlePoint.z) + ((p.x - muzzlePoint.x) * (p.x - muzzlePoint.x) + (p.y - muzzlePoint.y) * (p.y - muzzlePoint.y)));
				var local2 = (p.y - muzzlePoint.y) / Mathf.Sqrt((p.z - muzzlePoint.z) * (p.z - muzzlePoint.z) + ((p.x - muzzlePoint.x) * (p.x - muzzlePoint.x) + (p.y - muzzlePoint.y) * (p.y - muzzlePoint.y)));
				var local3 = (p.z - muzzlePoint.z) / Mathf.Sqrt((p.z - muzzlePoint.z) * (p.z - muzzlePoint.z) + ((p.x - muzzlePoint.x) * (p.x - muzzlePoint.x) + (p.y - muzzlePoint.y) * (p.y - muzzlePoint.y)));
				x = local;
				y = local2;
				z = local3;
			}
			UsePlunger(new Vector3(x, y, z));
			if (plunger != null) {
				plunger.gameObject.SetActive(false);
			}
			GrahamVRGrappler.Play(fireClip, muzzlePoint, 0.8f);
			MuzzleFX();
		}

		private void StopRope()
		{
			// Rebuilt from native code (token 0x06000657, RVA 0x31927BC)
			ResumeMove(true);
			if (state == State.Idle) return;
			if (!(state != State.Attached)) {
				GrahamVRGrappler.Play(releaseClip, point, 0.7f);
			}
			reel.Stop();
			state = State.Retracting;
			travel = (travel < distance ? travel : distance);
		}

		private void UsePlunger(Vector3 dir)
		{
			// Rebuilt from native code (token 0x06000658, RVA 0x3192D78)
			if (plunger == null) return;
			if (plungerCopy != null) Destroy(plungerCopy);
			var wasActive = plunger.gameObject.activeSelf;
			plunger.gameObject.SetActive(true);
			plungerCopy = Instantiate(plunger.gameObject, hook);
			plunger.gameObject.SetActive(wasActive);
			plungerCopy.name = "Plunger";
			foreach (var col in plungerCopy.GetComponentsInChildren<Collider>(true))
			{
				Destroy(col);
			}
			hook.rotation = Quaternion.LookRotation(dir);
			plungerCopy.transform.rotation = plunger.rotation;
			plungerCopy.transform.localScale = plunger.lossyScale;
			var renderers = plungerCopy.GetComponentsInChildren<Renderer>(true);
			if (renderers.Length != 0)
			{
				var bounds = renderers[0].bounds;
				foreach (var r in renderers)
				{
					bounds.Encapsulate(r.bounds);
				}
				var t = plungerCopy.transform;
				t.position += hook.position - bounds.center;
			}
			var blob = hook.Find("Blob");
			if (blob == null) return;
			blob.gameObject.SetActive(false);
		}

		private void TickRope()
		{
			// Rebuilt from native code (token 0x06000659, RVA 0x3191850)
			if (state == State.Idle) return;
			var from = MuzzlePoint;
			distance = Vector3.Distance(from, point);
			if (state == State.Retracting)
			{
				travel -= hookSpeed * 0.8f * Time.deltaTime;
				slack = Mathf.MoveTowards(slack, 1f, Time.deltaTime * 3f);
				if (travel <= 0f)
				{
					state = State.Idle;
					line.enabled = false;
					hook.SetParent(line.transform, false);
					hook.gameObject.SetActive(false);
					if (plunger == null) return;
					plunger.gameObject.SetActive(true);
					return;
				}
			}
			else if (state == State.Attached)
			{
				travel = distance;
				slack = Mathf.MoveTowards(slack, 0f, Time.deltaTime * 4f);
			}
			else if (state == State.Flying)
			{
				travel += hookSpeed * Time.deltaTime;
				if (travel >= distance)
				{
					travel = distance;
					if (willHit)
					{
						state = State.Attached;
						attachedAt = Time.time;
						Play(hitClip, point, 1f);
						HitFX(point, hitNormal.sqrMagnitude > 0.01f ? hitNormal : (from - point).normalized);
						reel.Play();
						Haptic(0.8f, 0.12f);
					}
					else
					{
						Play(missClip, point, 0.8f);
						state = State.Retracting;
					}
				}
			}
			Draw(from);
		}

		private void Draw(Vector3 from)
		{
			// Rebuilt from native code (token 0x0600065A, RVA 0x3193A14)
			float num = default;
			float num2 = default;
			float num3 = default;
			float num4 = default;
			float num5 = default;
			float num6 = default;
			float num7 = default;
			float x = default;
			float y = default;
			float z = default;
			float num8 = default;
			if (!(Mathf.Sqrt((point.x - from.x) * (point.x - from.x) + (point.y - from.y) * (point.y - from.y) + (point.z - from.z) * (point.z - from.z)) < 0.001f)) {
				var local = (point.z - from.z) / Mathf.Sqrt((point.x - from.x) * (point.x - from.x) + (point.y - from.y) * (point.y - from.y) + (point.z - from.z) * (point.z - from.z));
				var local2 = (travel < Mathf.Sqrt((point.x - from.x) * (point.x - from.x) + (point.y - from.y) * (point.y - from.y) + (point.z - from.z) * (point.z - from.z)) ? travel : Mathf.Sqrt((point.x - from.x) * (point.x - from.x) + (point.y - from.y) * (point.y - from.y) + (point.z - from.z) * (point.z - from.z)));
				var local3 = (point.x - from.x) / Mathf.Sqrt((point.x - from.x) * (point.x - from.x) + (point.y - from.y) * (point.y - from.y) + (point.z - from.z) * (point.z - from.z));
				var local4 = (point.y - from.y) / Mathf.Sqrt((point.x - from.x) * (point.x - from.x) + (point.y - from.y) * (point.y - from.y) + (point.z - from.z) * (point.z - from.z));
				var num9 = (point.z - from.z) / Mathf.Sqrt((point.x - from.x) * (point.x - from.x) + (point.y - from.y) * (point.y - from.y) + (point.z - from.z) * (point.z - from.z));
				var num10 = (point.x - from.x) / Mathf.Sqrt((point.x - from.x) * (point.x - from.x) + (point.y - from.y) * (point.y - from.y) + (point.z - from.z) * (point.z - from.z));
				var num11 = (point.y - from.y) / Mathf.Sqrt((point.x - from.x) * (point.x - from.x) + (point.y - from.y) * (point.y - from.y) + (point.z - from.z) * (point.z - from.z));
				var local5 = (num11 * Vector3.up.z - num9 * Vector3.up.y) * (num11 * Vector3.up.z - num9 * Vector3.up.y);
				var local6 = (num9 * Vector3.up.x - num10 * Vector3.up.z) * (num9 * Vector3.up.x - num10 * Vector3.up.z);
				if (!((num10 * Vector3.up.y - num11 * Vector3.up.x) * (num10 * Vector3.up.y - num11 * Vector3.up.x) + (local5 + local6) < 0.01f)) {
					num = num11 * Vector3.up.z - num9 * Vector3.up.y; num2 = num9 * Vector3.up.x - num10 * Vector3.up.z; num3 = num10 * Vector3.up.y - num11 * Vector3.up.x; num4 = local5 - local6; num5 = num9; num6 = num10; num7 = num11;
				} else {
					num = Vector3.right.x;
					num2 = Vector3.right.y;
					num3 = Vector3.right.z;
					num4 = 0f;
					num5 = num9;
					num6 = num10;
					num7 = num11;
				}
				var num12 = num5;
				var num13 = num6;
				var num14 = num7;
				var num15 = num13;
				var num16 = num14;
				if (!(Mathf.Sqrt(num3 * num3 + (num * num + num2 * num2)) > 1e-05f)) {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					z = Vector3.zero.z;
					num8 = num15;
				} else {
					x = num / Mathf.Sqrt(num3 * num3 + (num * num + num2 * num2));
					y = num2 / Mathf.Sqrt(num3 * num3 + (num * num + num2 * num2));
					z = num3 / Mathf.Sqrt(num3 * num3 + (num * num + num2 * num2));
					num8 = num15;
				}
				for (int local7 = 0; local7 < 20; local7++) {
					var num18 = Mathf.Sin((float)local7 / 19f * 3.1415927f);
					var num19 = Mathf.Sin((float)local7 / 19f * 10f + Time.time * -30f);
					line.SetPosition(local7, new Vector3(from.x + (from.x + num13 * local2 - from.x) * (((float)local7 / 19f) < 0 ? 0 : ((float)local7 / 19f > 1f ? 1f : (float)local7 / 19f)) + x * (num18 * (slack * (num19 * 0.06f))) + (num9 * y - num11 * z) * (num18 * (slack * (num19 * 0.06f))) * 0.5f - Vector3.up.x * ((local2 / 6f > 1f ? 1f : local2 / 6f) * (num18 * (slack * 0.25f))), from.y + (from.y + num14 * local2 - from.y) * (((float)local7 / 19f) < 0 ? 0 : ((float)local7 / 19f > 1f ? 1f : (float)local7 / 19f)) + y * (num18 * (slack * (num19 * 0.06f))) + (num10 * z - num9 * x) * (num18 * (slack * (num19 * 0.06f))) * 0.5f - Vector3.up.y * ((local2 / 6f > 1f ? 1f : local2 / 6f) * (num18 * (slack * 0.25f))), from.z + (from.z + num12 * local2 - from.z) * (((float)local7 / 19f) < 0 ? 0 : ((float)local7 / 19f > 1f ? 1f : (float)local7 / 19f)) + z * (num18 * (slack * (num19 * 0.06f))) + (num16 * x - num8 * y) * (num18 * (slack * (num19 * 0.06f))) * 0.5f - (local2 / 6f > 1f ? 1f : local2 / 6f) * (num18 * (slack * 0.25f)) * Vector3.up.z));
				}
				hook.position = new Vector3(from.x + num13 * local2, from.y + num14 * local2, from.z + num12 * local2);
				hook.rotation = Quaternion.LookRotation(new Vector3(local3, num16, local));
				reel.transform.position = from; return;
			}
		}

		private void UpdateAim()
		{
			// Rebuilt from native code (token 0x0600065B, RVA 0x3191C08)
			float y = default;
			float x = default;
			float num = default;
			float num2 = default;
			float num3 = default;
			float z = default;
			float local = default;
			float local2 = default;
			float y_2 = default;
			float num4 = default;
			float local3 = default;
			float x_2 = default;
			float num5 = default;
			if (holder == null || state != State.Idle) {
				if (aimRing == null) return;
				if (!aimRing.gameObject.activeSelf) return;
				aimRing.gameObject.SetActive(false); return;
			}
			if (aimRing == null) {
				MakeAim();
			}
			var flag = Aim(out var slot_30);
			var muzzlePoint = this.MuzzlePoint;
			var muzzleDirection = this.MuzzleDirection;
			if (!flag) {
				y_2 = -muzzleDirection.y; x_2 = -muzzleDirection.x;
				x = -muzzleDirection.x;
				y = -muzzleDirection.y;
				num = muzzlePoint.z + muzzleDirection.z * range;
				num2 = muzzlePoint.y + muzzleDirection.y * range;
				num3 = muzzlePoint.x + muzzleDirection.x * range;
				z = -muzzleDirection.z;
			} else {
				var point2 = slot_30.point;
				var normal = slot_30.normal;
				y_2 = normal.y; x_2 = normal.x;
				x = normal.x;
				y = normal.y;
				num = point2.z;
				num2 = point2.y;
				num3 = point2.x;
				z = normal.z;
			}
			var local4 = (muzzlePoint.z - num) * (muzzlePoint.z - num) + ((muzzlePoint.y - num2) * (muzzlePoint.y - num2) + (muzzlePoint.x - num3) * (muzzlePoint.x - num3));
			var num6 = Mathf.Sin(Time.time * 6f);
			if (!flag) {
				num4 = 1f;
				local2 = 0.6f; local3 = 0.3f;
				local = 0.3f;
			} else {
				local3 = 1f;
				num4 = 0.3f;
				local2 = 0.95f;
				local = 0.5f;
			}
			var transform = aimRing.transform;
			var local5 = (num6 * 0.08f + 1f) * ((Mathf.Sqrt(local4) / (range < 1f ? 1f : range)) < 0 ? 0.06f : ((Mathf.Sqrt(local4) / (range < 1f ? 1f : range)) > 1f ? 1f : Mathf.Sqrt(local4) / (range < 1f ? 1f : range)) * 0.29f + 0.06f);
			transform.position = new Vector3(num3 + x * 0.01f, num2 + y * 0.01f, num + z * 0.01f);
			transform.rotation = Quaternion.LookRotation(new Vector3(x, y, z));
			for (int local6 = 0; local6 < 28; local6++) {
				var lineRenderer = aimRing;
				var num7 = (float)local6 / 28f * 3.1415927f + (float)local6 / 28f * 3.1415927f;
				var sinResult = Mathf.Sin(num7); num5 = Mathf.Cos(num7);
				lineRenderer.SetPosition(local6, transform.TransformPoint(new Vector3(local5 * num5, local5 * sinResult, local5 * 0)));
			}
			aimRing.widthMultiplier = local5 * 0.12f;
			var local7 = local2;
			var local8 = local3;
			var lineRenderer2 = aimRing;
			var local9 = num4;
			lineRenderer2.endColor = new Color(local9, local8, local, local7);
			lineRenderer2.startColor = new Color(local9, local8, local, local7);
			aimDot.localScale = new Vector3(Vector3.one.x * local5 * 0.25f, Vector3.one.y * local5 * 0.25f, local5 * Vector3.one.z * 0.25f);
			var materialPropertyBlock = new MaterialPropertyBlock();
			materialPropertyBlock.SetColor("_Color", new Color(local9, local8, local, local7));
			aimDot.GetComponent<Renderer>().SetPropertyBlock(materialPropertyBlock);
			if (aimRing.gameObject.activeSelf) return;
			aimRing.gameObject.SetActive(true);
		}

		private void MakeAim()
		{
			// Rebuilt from native code (token 0x0600065C, RVA 0x3193F0C)
			var gameObject = new GameObject("Grapple Aim");
			aimRing = gameObject.AddComponent<LineRenderer>();
			aimRing.useWorldSpace = true;
			aimRing.loop = true;
			aimRing.positionCount = 28;
			aimRing.sharedMaterial = ropeMaterial;
			aimRing.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			aimRing.receiveShadows = false;
			var primitive = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			UnityEngine.Object.Destroy(primitive.GetComponent<Collider>());
			primitive.name = "Dot";
			primitive.transform.SetParent(gameObject.transform, false);
			var renderer = primitive.GetComponent<Renderer>();
			renderer.sharedMaterial = ropeMaterial;
			renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			aimDot = primitive.transform;
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x0600065D, RVA 0x319414C)
			ResumeMove(false);
			var componentArray = new Component[] { hitFlash, hitSparks, hitDust, hitLight };
			if (!(componentArray.Length < 1)) {
				var local = 0;
				var num = componentArray.Length & 0xFFFFFFFF;
				while (true) {
					var component = componentArray[local];
					if (component != null) {
						UnityEngine.Object.Destroy(component.gameObject);
					}
					if (local + 1 < (int)componentArray.Length) {
						local++;
						num = componentArray.Length;
						continue;
					}
					break;
				}
			}
			if (aimRing != null) {
				UnityEngine.Object.Destroy(aimRing.gameObject);
			}
			if (hook == null) return;
			if (hook.parent != null) return;
			Destroy(hook.gameObject);
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x0600065E, RVA 0x3194454)
			ResumeMove(false);
			if (aimRing == null) return;
			aimRing.gameObject.SetActive(false);
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x0600065F, RVA 0x31944F4)
			var particleSystemArray = new ParticleSystem[] { muzzleFlash, muzzleFire, muzzleSmoke, muzzleSparks, hitFlash, hitSparks, hitDust };
			if (!(particleSystemArray.Length < 1)) {
				var local = 0;
				var num = particleSystemArray.Length & 0xFFFFFFFF;
				while (true) {
					var particleSystem = particleSystemArray[local];
					if (!(particleSystem == null || particleSystem.isPlaying)) {
						particleSystem.Play(true);
					}
					if (local + 1 < (int)particleSystemArray.Length) {
						local++;
						num = particleSystemArray.Length;
						continue;
					}
					break;
				}
			}
			if (muzzleLight != null) {
				muzzleLight.enabled = false;
			}
			if (hitLight != null) {
				hitLight.enabled = false;
			}
			var componentArray = new Component[] { hitFlash, hitSparks, hitDust, hitLight };
			if (componentArray.Length < 1) return;
			var local2 = 0;
			var num2 = componentArray.Length & 0xFFFFFFFF;
			while (true) {
				var component = componentArray[local2];
				if (component != null) {
					component.transform.SetParent(null, true);
				}
				if (local2 + 1 < (int)componentArray.Length) {
					local2++;
					num2 = componentArray.Length;
					continue;
				}
				break;
			}
		}

		private void MuzzleFX()
		{
			// Rebuilt from native code (token 0x06000660, RVA 0x319335C)
			if (muzzleFlash != null) {
				muzzleFlash.Emit(1);
			}
			if (muzzleFire != null) {
				muzzleFire.Emit(1);
			}
			if (muzzleSmoke != null) {
				muzzleSmoke.Emit(3);
			}
			if (muzzleSparks != null) {
				muzzleSparks.Emit(UnityEngine.Random.Range(3, 6));
			}
			if (muzzleLight == null) return;
			StartCoroutine(GrahamVRGrappler.FlashLight(muzzleLight, lightIntensity, 0.07f));
		}

		private void HitFX(Vector3 at, Vector3 normal)
		{
			// Rebuilt from native code (token 0x06000661, RVA 0x3193658)
			var rot = Quaternion.LookRotation(normal);
			var spot = at + normal * 0.02f;
			var any = false;
			if (hitFlash != null)
			{
				hitFlash.transform.SetPositionAndRotation(spot, rot);
				hitFlash.Emit(1);
				any = true;
			}
			if (hitSparks != null)
			{
				hitSparks.transform.SetPositionAndRotation(spot, rot);
				hitSparks.Emit(UnityEngine.Random.Range(10, 16));
				any = true;
			}
			if (hitDust != null)
			{
				hitDust.transform.SetPositionAndRotation(spot, rot);
				hitDust.Emit(new ParticleSystem.EmitParams { startColor = new Color(0.75f, 0.74f, 0.7f, 0.55f) }, UnityEngine.Random.Range(3, 5));
				any = true;
			}
			if (hitLight != null)
			{
				hitLight.transform.position = spot + normal * 0.15f;
				StartCoroutine(FlashLight(hitLight, lightIntensity * 0.8f, 0.09f));
			}
			if (any) return;
			Sparks(at, normal);
		}

		private static IEnumerator FlashLight(Light l, float peak, float seconds)
		{
			// Rebuilt from native code (token 0x06000662, RVA 0x31948D4)
			l.enabled = true;
			var flicker = UnityEngine.Random.Range(0.85f, 1f);
			for (var t = 0f; t < seconds && l != null; t += Time.deltaTime)
			{
				l.intensity = (1f - t / seconds) * (flicker * peak);
				yield return null;
			}
			if (l != null) l.enabled = false;
		}

		private void ResumeMove(bool carry)
		{
			// Rebuilt from native code (token 0x06000663, RVA 0x31934F8)
			Rigidbody rigidbody;
			if (pausedMove != null) {
				if (pausedMove.rb == null) {
					rigidbody = pausedMove.GetComponent<Rigidbody>();
				} else {
					rigidbody = pausedMove.rb;
				}
				if (rigidbody == null || !rigidbody.isKinematic) {
					pausedMove.enabled = true;
					if (carry) {
						pausedMove.AddKnockback(momentumSeconds);
					}
				}
				pausedMove = null;
			}
		}

		private GrahamVRGrabPhysics HeldBy()
		{
			// Rebuilt from native code (token 0x06000664, RVA 0x3191384)
			GrahamVRGrabPhysics grahamVRGrabPhysics = default;
			if (!(!(Time.unscaledTime >= nextHandSearch))) {
				nextHandSearch = Time.unscaledTime + 2f;
				var objectsByType = UnityEngine.Object.FindObjectsByType<GrahamVRGrabPhysics>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
				var list = new List<GrahamVRGrabPhysics>();
				for (int local = 0; local < objectsByType.Length; local++) {
					var grahamVRGrabPhysics2 = objectsByType[(int)local];
					if (grahamVRGrabPhysics2.GetComponentInParent<GrahamVR.Networking.GrahamVRNetworkPlayer>() == null) {
						list.Add(grahamVRGrabPhysics2);
					}
				}
				hands = list.ToArray();
			}
			var grahamVRGrabPhysicsArray = hands;
			if (!(grahamVRGrabPhysicsArray.Length < 1)) {
				var local2 = 0;
				var num = grahamVRGrabPhysicsArray.Length & 0xFFFFFFFF;
				while (true) {
					var grahamVRGrabPhysics3 = grahamVRGrabPhysicsArray[local2];
					if (!(grahamVRGrabPhysics3 == null || !grahamVRGrabPhysics3.isGrabbing)) {
						if (grahamVRGrabPhysics3.fixedJoint != null) {
							if (grahamVRGrabPhysics3.fixedJoint.connectedBody == body) {
								grahamVRGrabPhysics = grahamVRGrabPhysics3;
								return grahamVRGrabPhysics;
							}
						}
					}
					if (local2 + 1 < (int)grahamVRGrabPhysicsArray.Length) {
						local2 = local2 + 1; num = grahamVRGrabPhysicsArray.Length;
						continue;
					}
					break;
				}
			}
			grahamVRGrabPhysics = null;
			return grahamVRGrabPhysics;
		}

		private static GrahamVRContinuousMovementPhysics LocalMove()
		{
			// Rebuilt from native code (token 0x06000665, RVA 0x3192BD0)
			GrahamVRContinuousMovementPhysics grahamVRContinuousMovementPhysics;
			GrahamVRContinuousMovementPhysics grahamVRContinuousMovementPhysics2;
			if (GrahamVRGrappler.cachedMove == null || !GrahamVRGrappler.cachedMove.isActiveAndEnabled) {
				var objectsByType = UnityEngine.Object.FindObjectsByType<GrahamVRContinuousMovementPhysics>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
				if (objectsByType.Length < 1) {
					grahamVRContinuousMovementPhysics = null;
					return grahamVRContinuousMovementPhysics;
				}
				var local = 0;
				while (true) {
					grahamVRContinuousMovementPhysics2 = objectsByType[(int)local];
					if (grahamVRContinuousMovementPhysics2.GetComponentInParent<GrahamVR.Networking.GrahamVRNetworkPlayer>() == null) {
						break;
					}
					if (local + 1 < objectsByType.Length) {
						local++;
						continue;
					}
					grahamVRContinuousMovementPhysics = null;
					return grahamVRContinuousMovementPhysics;
				}
				GrahamVRGrappler.cachedMove = grahamVRContinuousMovementPhysics2;
				grahamVRContinuousMovementPhysics = grahamVRContinuousMovementPhysics2;
				return grahamVRContinuousMovementPhysics;
			}
			grahamVRContinuousMovementPhysics = GrahamVRGrappler.cachedMove;
			return grahamVRContinuousMovementPhysics;
		}

		private static Transform LocalRigRoot()
		{
			// Rebuilt from native code (token 0x06000666, RVA 0x318F4A0)
			var grahamVRContinuousMovementPhysics = GrahamVRGrappler.LocalMove();
			if (grahamVRContinuousMovementPhysics == null) {
				return null;
			}
			return grahamVRContinuousMovementPhysics.transform.root;
		}

		private void Haptic(float a, float t)
		{
			// Rebuilt from native code (token 0x06000667, RVA 0x31926E8)
			if (holder == null) return;
			var deviceAtXRNode = UnityEngine.XR.InputDevices.GetDeviceAtXRNode((holder.eh != easyInputs.EasyHand.LeftHand ? UnityEngine.XR.XRNode.RightHand : UnityEngine.XR.XRNode.LeftHand));
			if (!deviceAtXRNode.isValid) return;
			deviceAtXRNode.SendHapticImpulse(0, a, t);
		}

		private static Vector3 Centre(Transform t)
		{
			// Rebuilt from native code (token 0x06000668, RVA 0x3190BE4)
			float x;
			float y;
			float z;
			var renderer = t.GetComponent<Renderer>();
			if (renderer == null) {
				var position = t.position;
				x = position.x;
				y = position.y;
				z = position.z;
			} else {
				var bounds = renderer.bounds;
				x = bounds.center.x;
				y = bounds.center.y;
				z = bounds.center.z;
			}
			return new Vector3(x, y, z);
		}

		private static void Play(AudioClip clip, Vector3 at, float volume)
		{
			// Rebuilt from native code (token 0x06000669, RVA 0x31932AC)
			if (clip == null) return;
			AudioSource.PlayClipAtPoint(clip, at, volume);
		}

		private void Sparks(Vector3 at, Vector3 normal)
		{
			// Rebuilt from native code (token 0x0600066A, RVA 0x3194954)
			var go = new GameObject("Grapple Sparks");
			go.transform.SetPositionAndRotation(at, Quaternion.LookRotation(normal));
			var ps = go.AddComponent<ParticleSystem>();
			ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
			var main = ps.main;
			main.duration = 0.3f;
			main.loop = false;
			main.startLifetime = new ParticleSystem.MinMaxCurve(0.15f, 0.4f);
			main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f, 4.5f);
			main.startSize = new ParticleSystem.MinMaxCurve(0.012f, 0.03f);
			main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.85f, 0.4f, 1f), new Color(1f, 1f, 0.85f, 1f));
			main.gravityModifier = 1.2f;
			main.maxParticles = 40;
			main.simulationSpace = ParticleSystemSimulationSpace.World;
			var emission = ps.emission;
			emission.rateOverTime = 0f;
			emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)28) });
			var shape = ps.shape;
			shape.shapeType = ParticleSystemShapeType.Cone;
			shape.angle = 55f;
			shape.radius = 0.02f;
			var fade = ps.colorOverLifetime;
			fade.enabled = true;
			var gradient = new Gradient();
			gradient.SetKeys(new[]
			{
				new GradientColorKey(new Color(1f, 1f, 1f, 1f), 0f),
				new GradientColorKey(new Color(1f, 0.5f, 0.1f, 1f), 1f)
			}, new[]
			{
				new GradientAlphaKey(1f, 0f),
				new GradientAlphaKey(0f, 1f)
			});
			fade.color = gradient;
			var psr = go.GetComponent<ParticleSystemRenderer>();
			psr.sharedMaterial = sparkMaterial;
			psr.renderMode = ParticleSystemRenderMode.Stretch;
			psr.velocityScale = 0.04f;
			psr.lengthScale = 1.5f;
			psr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			ps.Play();
			Destroy(go, 1.5f);
		}


		public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x0600066B, RVA 0x3195000)
			if (!stream.IsWriting) {
				heldByOther = (bool)stream.ReceiveNext();
				return;
			}
			stream.SendNext((object)(holder != null));
		}

		public GrahamVRGrappler()
		{
			// Rebuilt from native code (token 0x0600066C, RVA 0x31950F0)
			lightIntensity = 3f;
			range = 40f; hookSpeed = 110f; pullSpeed = 24f; pullAcceleration = 150f;
			arriveDistance = 1.3f; maxPullSeconds = 4f; arriveHop = 4f; momentumSeconds = 0.8f;
			allGrabData = new GrahamVRGrabData[0];
			hands = new GrahamVRGrabPhysics[0];
		}
	}
}
