using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR.Company
{
	[DefaultExecutionOrder(1000)]
	public class GrahamVRLiveCamera : MonoBehaviour
	{
		public enum Side
		{
			Left = 0,
			Right = 1
		}

		private sealed class HandState
		{
			public readonly XRNode node;

			public readonly GrahamVRHandFollower.Hand side;

			public Transform transform;

			public float nextSearch;

			public bool gripDown;

			public Vector3 holdPosition;

			public Quaternion holdRotation;

			public HandState(XRNode node, GrahamVRHandFollower.Hand side)
			{
				// Rebuilt from native code (token 0x060013AB, RVA 0x30A18DC)
				this.node = node; this.side = side;
			}
		}

		public GameObject tabletPrefab;

		public GameObject serviceHelperPrefab;

		public GameObject tablet;

		public Transform head;

		[Header("Placement (first Turn On + Reset Position)")]
		public Side side;

		public float sideDistance;

		public float sideGap;

		[Header("Grabbing")]
		public bool grabbable;

		public float grabReach;

		[Range(0f, 1f)]
		public float hapticStrength;

		[Header("LIV setup")]
		public string handTag;

		public string tabletLayer;

		private readonly HandState[] hands;

		private GameObject live;

		private Rigidbody body;

		private readonly List<Collider> handles;

		private Bounds fallbackHandle;

		private float tabletHalfWidth;

		private bool placedOnce;

		private HandState holder;

		private RigidbodyInterpolation interpolationBeforeHold;

		public static GrahamVRLiveCamera Instance { get; private set; }

		public bool HasTablet
		{
			get
			{
				// Rebuilt from native code (token 0x0600138D, RVA 0x309E6C8)
				if (live == null) {
					return tabletPrefab != null;
				}
				return true;
			}
		}

		public bool IsOn
		{
			get
			{
				// Rebuilt from native code (token 0x0600138E, RVA 0x309E760)
				if (live == null) {
					return false;
				}
				return live.activeSelf;
			}
		}

		public bool IsHeld
		{
			get
			{
				// Rebuilt from native code (token 0x0600138F, RVA 0x309E7E8)
				return holder != null;
			}
		}

		private Transform Head
		{
			get
			{
				// Rebuilt from native code (token 0x06001390, RVA 0x309E7F8)
				Transform transform;
				if (head == null) {
					if (Camera.main == null) {
						transform = null;
						return transform;
					}
					return Camera.main.transform;
				}
				transform = head;
				return transform;
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x06001391, RVA 0x309E8C4)
			if (GrahamVRLiveCamera.Instance != null) {
				if (GrahamVRLiveCamera.Instance != this) {
					Debug.LogWarning("[GrahamLiveCamera] More than one GrahamLiveCamera in the scene.");
				}
			}
			GrahamVRLiveCamera.Instance = this;
			var instance = Liv.Lck.Settings.LckSettings.Instance;
			if (instance != null) {
				if (!System.String.IsNullOrEmpty(handTag)) {
					instance.TriggerEnterTag = handTag;
				}
			}
			live = FindTablet();
			if (live == null) {
				if (tabletPrefab != null) return;
				Debug.LogWarning("[GrahamLiveCamera] No Tablet Prefab set. Run Tools > Tubby > Graham Menu > Rebuild In Main Scene."); return;
			}
			Prepare();
			live.SetActive(false);
		}

		private bool EnsureTablet()
		{
			// Rebuilt from native code (token 0x06001392, RVA 0x309F074)
			bool flag;
			if (!(live != null)) {
				if (tabletPrefab != null) {
					if (serviceHelperPrefab != null) {
						if (Object.FindAnyObjectByType<Liv.Lck.LckServiceInitializer>(FindObjectsInactive.Include) == null) {
							Instantiate(serviceHelperPrefab).name = serviceHelperPrefab.name;
						}
					}
					live = Instantiate(tabletPrefab);
					live.name = tabletPrefab.name;
					Prepare();
				} else {
					flag = false;
					return flag;
				}
			}
			flag = true;
			return flag;
		}

		private GameObject FindTablet()
		{
			// Rebuilt from native code (token 0x06001393, RVA 0x309EB64)
			GameObject gameObject;
			if (tablet != null) {
				if (tablet.scene.IsValid()) {
					gameObject = tablet;
					return gameObject;
				}
			}
			if (tablet != null) {
				if (tabletPrefab == null) {
					tabletPrefab = tablet;
				}
			}
			var lckCameraController = Object.FindAnyObjectByType<Liv.Lck.Tablet.LCKCameraController>(FindObjectsInactive.Include);
			if (lckCameraController == null) {
				gameObject = null;
				return gameObject;
			}
			gameObject = lckCameraController.gameObject;
			return gameObject;
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06001394, RVA 0x309F250)
			UnityEngine.Application.onBeforeRender += FollowHolder;
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06001395, RVA 0x309F2F4)
			UnityEngine.Application.onBeforeRender -= FollowHolder;
			Drop(false);
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06001396, RVA 0x309F46C)
			if (GrahamVRLiveCamera.Instance != this) return;
			GrahamVRLiveCamera.Instance = null;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06001397, RVA 0x309F548)
			var locked = !grabbable || !this.IsOn;
			foreach (var hand in hands) {
				var wasDown = hand.gripDown;
				hand.gripDown = ReadGrip(hand);
				if (locked) continue;
				if (holder == null && !wasDown && hand.gripDown && IsNearHandle(hand)) {
					PickUp(hand);
					continue;
				}
				if (holder == hand && !hand.gripDown) {
					Drop(true);
				}
			}
			if (locked && holder != null) {
				Drop(false);
			}
			FollowHolder();
		}

		public void Toggle()
		{
			// Rebuilt from native code (token 0x06001398, RVA 0x309FED4)
			SetOn(!this.IsOn);
		}

		public void SetOn(bool on)
		{
			// Rebuilt from native code (token 0x06001399, RVA 0x309FEF4)
			if (this.IsOn == on) return;
			if (!on) {
				if (live != null) {
					Drop(false);
					GrahamVRLiveCamera.StopCapture();
					live.SetActive(on); return;
				}
				return;
			}
			if (!EnsureTablet()) return;
			live.SetActive(on);
			if (!on) return;
			if (placedOnce) return;
			PlaceBesideMenu();
		}

		public void ResetPosition()
		{
			// Rebuilt from native code (token 0x0600139A, RVA 0x30A07F8)
			if (!EnsureTablet()) return;
			Drop(false);
			if (!this.IsOn) {
				live.SetActive(true);
			}
			PlaceBesideMenu();
		}

		private void Prepare()
		{
			// Rebuilt from native code (token 0x0600139B, RVA 0x309ECC8)
			Camera camera = default;
			body = live.GetComponent<Rigidbody>();
			if (body == null) {
				body = live.AddComponent<Rigidbody>();
			}
			body.isKinematic = true;
			body.useGravity = false;
			var componentsInChildren = live.GetComponentsInChildren<Collider>(true);
			for (int local = 0; local < componentsInChildren.Length; local++) {
				componentsInChildren[local].isTrigger = true;
			}
			var count = handles.Count;
			handles.Clear();
			if (!(count < 1)) {
			}
			var componentsInChildren2 = live.GetComponentsInChildren<Transform>(true);
			for (int local2 = 0; local2 < componentsInChildren2.Length; local2++) {
				var transform = componentsInChildren2[(int)local2];
				if (transform.name == "GrabHandles") {
					handles.AddRange(transform.GetComponentsInChildren<Collider>(true));
				}
			}
			fallbackHandle = GrahamVRLiveCamera.MeasureTablet(live.transform);
			tabletHalfWidth = MeasureHalfWidth();
			var num = LayerMask.NameToLayer(tabletLayer);
			var head2 = this.Head;
			if (head2 == null) {
				camera = null;
			} else {
				camera = head2.GetComponent<Camera>();
			}
			if (num >= 0) {
				if (camera != null) {
					camera.cullingMask = camera.cullingMask | (1 << num);
				}
			}
			AddPostProcessing(camera);
		}

		private void AddPostProcessing(Camera headCamera)
		{
			// Rebuilt from native code (token 0x0600139C, RVA 0x30A0E70)
			UnityEngine.Rendering.PostProcessing.PostProcessLayer postProcessLayer;
			if (headCamera == null) {
				postProcessLayer = null;
			} else {
				postProcessLayer = headCamera.GetComponent<UnityEngine.Rendering.PostProcessing.PostProcessLayer>();
			}
			if (postProcessLayer == null) return;
			var field = typeof(UnityEngine.Rendering.PostProcessing.PostProcessLayer).GetField("m_Resources", (System.Reflection.BindingFlags)0x24);
			UnityEngine.Rendering.PostProcessing.PostProcessResources postProcessResources;
			if (field == null) {
				postProcessResources = null;
			} else {
				var value2 = field.GetValue(postProcessLayer);
				if (value2 == null) {
					postProcessResources = null;
				} else {
					postProcessResources = (value2.GetType() == typeof(UnityEngine.Rendering.PostProcessing.PostProcessResources) ? (UnityEngine.Rendering.PostProcessing.PostProcessResources)value2 : null);
				}
			}
			if (postProcessResources != null) {
				var componentsInChildren = live.GetComponentsInChildren<Camera>(true);
				if (componentsInChildren.Length < 1) return;
				var local = 0;
				var num = componentsInChildren.Length & 0xFFFFFFFF;
				while (true) {
					var camera2 = componentsInChildren[local];
					if (!(camera2 == headCamera)) {
						if (!(camera2.GetComponent<UnityEngine.Rendering.PostProcessing.PostProcessLayer>() != null)) {
							var postProcessLayer2 = camera2.gameObject.AddComponent<UnityEngine.Rendering.PostProcessing.PostProcessLayer>();
							postProcessLayer2.Init(postProcessResources);
							postProcessLayer2.volumeTrigger = camera2.transform;
							postProcessLayer2.volumeLayer = postProcessLayer.volumeLayer;
							postProcessLayer2.antialiasingMode = postProcessLayer.antialiasingMode;
							postProcessLayer2.stopNaNPropagation = postProcessLayer.stopNaNPropagation;
						}
					}
					if (local + 1 < (int)componentsInChildren.Length) {
						local++;
						num = componentsInChildren.Length;
						continue;
					}
					break;
				}
				return;
			}
			Debug.LogWarning("[GrahamLiveCamera] Couldn't read the post-processing resources off the headset camera: the live cameras stay without post-processing.");
		}

		private void PlaceBesideMenu()
		{
			// Rebuilt from native code (token 0x0600139D, RVA 0x30A022C)
			var head2 = this.Head;
			if (head2 == null) return;
			if (live == null) return;
			var lossyScale = head2.lossyScale;
			var side2 = side;
			var instance = GrahamVRMenu.Instance;
			float local;
			float local2;
			float local3;
			float z;
			float num;
			float num2;
			float num3;
			float num4;
			float x;
			float y;
			if (instance == null || !instance.IsOpen || instance.PanelTransform == null) {
				var vector3 = GrahamVRLiveCamera.Flat(head2.forward, head2);
				if (instance == null) {
					local = 0.38f;
				} else {
					local = instance.distance;
				}
				if (instance == null) {
					local2 = -0.15f;
				} else {
					local2 = instance.heightOffset;
				}
				if (instance == null) {
					local3 = 0.36f;
				} else {
					local3 = instance.unitSize * 360f;
				}
				var position = head2.position;
				var local4 = position.y + (lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * (vector3.y * local + local2 * Vector3.up.y);
				z = vector3.z;
				num = local4;
				num2 = position.x + (lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * (vector3.x * local + local2 * Vector3.up.x) + (lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * ((side2 == Side.Right ? 1f : -1f) * local3) * (vector3.z * Vector3.up.y - vector3.y * Vector3.up.z);
				num3 = local4 + (lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * ((side2 == Side.Right ? 1f : -1f) * local3) * (vector3.x * Vector3.up.z - vector3.z * Vector3.up.x);
				num4 = position.z + (lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * (vector3.z * local + local2 * Vector3.up.z) + (lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * ((side2 == Side.Right ? 1f : -1f) * local3) * (vector3.y * Vector3.up.x - vector3.x * Vector3.up.y);
				x = vector3.x;
				y = vector3.y;
			} else {
				var panel = instance.PanelTransform;
				var position2 = panel.position;
				var position3 = head2.position;
				var vector32 = GrahamVRLiveCamera.Flat(new Vector3(position2.x - position3.x, position2.y - position3.y, position2.z - position3.z), head2);
				var vector33 = instance.PanelEdge(side2 == Side.Right);
				z = vector32.z;
				num = panel.position.y;
				num2 = vector33.x;
				num3 = vector33.y;
				num4 = vector33.z;
				x = vector32.x;
				y = vector32.y;
			}
			var local5 = (lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * sideDistance;
			var position4 = head2.position;
			var vector34 = GrahamVRLiveCamera.Flat(new Vector3(num2 - position4.x, num3 - position4.y, num4 - position4.z), head2);
			var num5 = Vector3.SignedAngle(new Vector3(x, y, z), vector34, Vector3.up);
			var vector35 = Quaternion.AngleAxis((side2 == Side.Right ? 1f : -1f) * (((side2 == Side.Right ? 1f : -1f) * num5 < 0 ? 0 : (side2 == Side.Right ? 1f : -1f) * num5) + Mathf.Atan2(tabletHalfWidth + sideGap, local5) * 57.29578f), Vector3.up) * new Vector3(x, y, z);
			var position5 = head2.position;
			var position6 = head2.position;
			var quaternion = Quaternion.LookRotation(new Vector3(position6.x - (position5.x + local5 * vector35.x), position6.y - num, position6.z - (position5.z + local5 * vector35.z)), Vector3.up);
			SetPose(new Vector3(position5.x + local5 * vector35.x, num, position5.z + local5 * vector35.z), quaternion);
			placedOnce = true;
		}

		private static Vector3 Flat(Vector3 v, Transform h)
		{
			// Rebuilt from native code (token 0x0600139E, RVA 0x30A11E4)
			float x;
			float y;
			float z;
			var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
			if (local < Mathf.Epsilon) {
				x = v.x;
				y = v.y;
				z = v.z;
			} else {
				x = v.x - Vector3.up.x * (v.z * Vector3.up.z + (v.x * Vector3.up.x + v.y * Vector3.up.y)) / local;
				y = v.y - Vector3.up.y * (v.z * Vector3.up.z + (v.x * Vector3.up.x + v.y * Vector3.up.y)) / local;
				z = v.z - Vector3.up.z * (v.z * Vector3.up.z + (v.x * Vector3.up.x + v.y * Vector3.up.y)) / local;
			}
			float num;
			float num2;
			float num3;
			if (!(x * x + y * y + z * z < 0.001f)) {
				num = x;
				num2 = y;
				num3 = z;
			} else {
				var up = h.up;
				var local2 = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
				if (local2 < Mathf.Epsilon) {
					num = up.x;
					num2 = up.y;
					num3 = up.z;
				} else {
					num = up.x - Vector3.up.x * (up.z * Vector3.up.z + (up.x * Vector3.up.x + up.y * Vector3.up.y)) / local2;
					num2 = up.y - Vector3.up.y * (up.z * Vector3.up.z + (up.x * Vector3.up.x + up.y * Vector3.up.y)) / local2;
					num3 = up.z - Vector3.up.z * (up.z * Vector3.up.z + (up.x * Vector3.up.x + up.y * Vector3.up.y)) / local2;
				}
			}
			float x_2;
			float y_2;
			float z_2;
			if (!(Mathf.Sqrt(num3 * num3 + (num * num + num2 * num2)) > 1e-05f)) {
				x_2 = Vector3.zero.x;
				y_2 = Vector3.zero.y;
				z_2 = Vector3.zero.z;
			} else {
				x_2 = num / Mathf.Sqrt(num3 * num3 + (num * num + num2 * num2));
				y_2 = num2 / Mathf.Sqrt(num3 * num3 + (num * num + num2 * num2));
				z_2 = num3 / Mathf.Sqrt(num3 * num3 + (num * num + num2 * num2));
			}
			return new Vector3(x_2, y_2, z_2);
		}

		private float MeasureHalfWidth()
		{
			// Rebuilt from native code (token 0x0600139F, RVA 0x30A0BAC)
			var half = Mathf.Max(Mathf.Abs(fallbackHandle.min.x), Mathf.Abs(fallbackHandle.max.x));
			foreach (var handle in handles) {
				if (!(handle is BoxCollider box)) continue;
				var center = box.center;
				var size = box.size;
				for (var i = 0; i < 8; i++) {
					var corner = center + new Vector3((i & 1) == 0 ? -(size.x * 0.5f) : size.x * 0.5f, (i & 2) == 0 ? -(size.y * 0.5f) : size.y * 0.5f, (i & 4) == 0 ? -(size.z * 0.5f) : size.z * 0.5f);
					var local = live.transform.InverseTransformPoint(box.transform.TransformPoint(corner));
					half = Mathf.Max(half, Mathf.Abs(local.x));
				}
			}
			return half * live.transform.lossyScale.x;
		}

		private void SetPose(Vector3 position, Quaternion rotation)
		{
			// Rebuilt from native code (token 0x060013A0, RVA 0x30A14C0)
			live.transform.SetPositionAndRotation(position, rotation);
			if (body == null) return;
			body.position = position;
			body.rotation = rotation;
		}

		private static void StopCapture()
		{
			// Rebuilt from native code (token 0x060013A1, RVA 0x309FFE8)
			var instance = Liv.Lck.DependencyInjection.LckDiContainer.Instance;
			if (instance == null) return;
			if (!instance.HasService<Liv.Lck.ILckService>()) return;
			var service = instance.GetService<Liv.Lck.ILckService>();
			if (service == null) return;
			var lckResult = service.IsRecording();
			if (!(!lckResult.Success || !lckResult.Result)) {
				service.StopRecording();
			}
			var lckResult3 = service.IsStreaming();
			if (!lckResult3.Success) return;
			if (!lckResult3.Result) return;
			service.StopStreaming();
		}

		private bool ReadGrip(HandState hand)
		{
			// Rebuilt from native code (token 0x060013A2, RVA 0x309F65C)
			var num = GrahamVRPCInput.Grip(hand.node);
			return (!hand.gripDown ? (num > 0.6f) : (num > 0.35f));
		}

		private Transform HandTransform(HandState hand)
		{
			// Rebuilt from native code (token 0x060013A3, RVA 0x30A15F4)
			if (!(hand.transform != null || !(Time.unscaledTime >= hand.nextSearch))) {
				hand.nextSearch = Time.unscaledTime + 0.5f;
				hand.transform = GrahamVRHandFollower.FindHand(hand.side);
			}
			return hand.transform;
		}

		private bool IsNearHandle(HandState hand)
		{
			// Rebuilt from native code (token 0x060013A4, RVA 0x309F6F0)
			var t = HandTransform(hand);
			if (t == null) return false;
			var position = t.position;
			var reach = grabReach * Mathf.Max(t.lossyScale.y, 0.01f);
			var anyHandle = false;
			foreach (var handle in handles) {
				if (handle == null || !handle.enabled || !handle.gameObject.activeInHierarchy) continue;
				if ((handle.ClosestPoint(position) - position).sqrMagnitude <= reach * reach) return true;
				anyHandle = true;
			}
			if (anyHandle) return false;
			var closest = live.transform.TransformPoint(fallbackHandle.ClosestPoint(live.transform.InverseTransformPoint(position)));
			return (closest - position).sqrMagnitude <= reach * reach;
		}

		private void PickUp(HandState hand)
		{
			// Rebuilt from native code (token 0x060013A5, RVA 0x309FA60)
			var transform = HandTransform(hand);
			if (transform == null) return;
			if (live != null) {
				holder = hand;
				var quaternion = Quaternion.Inverse(transform.rotation);
				var position = live.transform.position;
				var position2 = transform.position;
				var vector3 = quaternion * new Vector3(position.x - position2.x, position.y - position2.y, position.z - position2.z);
				hand.holdPosition = vector3;
				var rotation = live.transform.rotation;
				hand.holdRotation = new Quaternion(quaternion.w * rotation.x + quaternion.x * rotation.w + quaternion.y * rotation.z - quaternion.z * rotation.y, quaternion.y * rotation.w + quaternion.w * rotation.y + quaternion.z * rotation.x - quaternion.x * rotation.z, quaternion.w * rotation.z + quaternion.z * rotation.w + quaternion.x * rotation.y - quaternion.y * rotation.x, quaternion.w * rotation.w - quaternion.x * rotation.x - quaternion.y * rotation.y - quaternion.z * rotation.z);
				if (body == null) {
				} else {
					interpolationBeforeHold = body.interpolation;
					body.interpolation = RigidbodyInterpolation.None;
				}
				Buzz(hand, hapticStrength);
			}
		}

		private void Drop(bool buzz)
		{
			// Rebuilt from native code (token 0x060013A6, RVA 0x309F3A4)
			var handState = holder;
			if (handState == null) return;
			holder = null;
			if (body == null) {
			} else {
				body.interpolation = interpolationBeforeHold;
			}
			if (!buzz) return;
			Buzz(handState, hapticStrength * 0.5f);
		}

		private void FollowHolder()
		{
			// Rebuilt from native code (token 0x060013A7, RVA 0x309FCE8)
			if (holder == null) return;
			if (live != null) {
				var transform = HandTransform(holder);
				if (transform != null) {
					var position = transform.position;
					var vector3 = transform.rotation * holder.holdPosition;
					var rotation = transform.rotation;
					var local = holder.holdRotation.z * rotation.w + rotation.z * holder.holdRotation.w + rotation.x * holder.holdRotation.y - rotation.y * holder.holdRotation.x;
					var local2 = holder.holdRotation.x * rotation.w + rotation.x * holder.holdRotation.w + rotation.y * holder.holdRotation.z - rotation.z * holder.holdRotation.y;
					var local3 = holder.holdRotation.y * rotation.w + rotation.y * holder.holdRotation.w + rotation.z * holder.holdRotation.x - rotation.x * holder.holdRotation.z;
					var local4 = holder.holdRotation.w * rotation.w - rotation.x * holder.holdRotation.x - rotation.y * holder.holdRotation.y - rotation.z * holder.holdRotation.z;
					SetPose(new Vector3(position.x + vector3.x, position.y + vector3.y, position.z + vector3.z), new Quaternion(local2, local3, local, local4));
					return;
				}
				Drop(false);
			}
		}

		private void Buzz(HandState hand, float strength)
		{
			// Rebuilt from native code (token 0x060013A8, RVA 0x30A16B0)
			if (!(strength > 0)) return;
			InputDevices.GetDeviceAtXRNode(hand.node).SendHapticImpulse(0, strength, 0.06f);
		}

		private static Bounds MeasureTablet(Transform root)
		{
			// Rebuilt from native code (token 0x060013A9, RVA 0x30A084C)
			var bounds = default(Bounds);
			var found = false;
			foreach (var r in root.GetComponentsInChildren<Renderer>()) {
				if (!(r is MeshRenderer) && !(r is SkinnedMeshRenderer)) continue;
				var lb = r.localBounds;
				var min = lb.min;
				var max = lb.max;
				for (var i = 0; i < 8; i++) {
					var p = root.InverseTransformPoint(r.transform.TransformPoint(new Vector3((i & 1) == 0 ? min.x : max.x, (i & 2) == 0 ? min.y : max.y, i < 4 ? min.z : max.z)));
					if (!found) {
						bounds = new Bounds(p, Vector3.zero);
						found = true;
					} else {
						bounds.Encapsulate(p);
					}
				}
			}
			if (!found) return new Bounds(Vector3.zero, new Vector3(0.3f, 0.2f, 0.04f));
			return bounds;
		}

		public GrahamVRLiveCamera()
		{
			// Rebuilt from native code (token 0x060013AA, RVA 0x30A1710)
			side = Side.Right;
			grabbable = true;
			sideDistance = 0.45f; sideGap = 0.04f;
			grabReach = 0.07f; hapticStrength = 0.3f;
			handTag = "HandTag";
			tabletLayer = "LCK Tablet";
			hands = new HandState[] { new HandState(XRNode.LeftHand, GrahamVRHandFollower.Hand.Left), new HandState(XRNode.RightHand, GrahamVRHandFollower.Hand.Right) };
			handles = new List<Collider>();
		}
	}
}
