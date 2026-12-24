using UnityEngine;

namespace GrahamVR.BTM
{
	[DefaultExecutionOrder(-50)]
	public class GrahamVRBtmMonsterSize : MonoBehaviour
	{
		public const string ScaleKey = "Scale";

		public float speed;

		private Transform root;

		private Vector3 rootBase;

		private float published;

		private float nextPublish;

		private GrahamVRContinuousMovementPhysics movement;

		private float baseStep;

		private readonly RaycastHit[] hits;

		public static float Current { get; private set; }

		private static float Wanted()
		{
			// Rebuilt from native code (token 0x06000E3D, RVA 0x301EE2C)
			float num;
			var localMonster = GrahamVRBtmMonsterAvatars.LocalMonster;
			if (localMonster == null) {
				num = 1f;
			} else {
				num = (localMonster.sizeMultiplier < 0.5f ? 0.5f : (localMonster.sizeMultiplier > 3f ? 3f : localMonster.sizeMultiplier));
			}
			return num;
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x06000E3E, RVA 0x301EEA8)
			float num = default;
			bool flag = default;
			var body = GrahamVR.Company.GrahamVRLocalPlayer.Body;
			var root2 = GrahamVR.Company.GrahamVRLocalPlayer.Root;
			if (!(bool)body) return;
			if (!(bool)root2) return;
			if (root2 != root) {
				root = root2;
				var localScale = root2.localScale;
				rootBase = new Vector3(localScale.x / (GrahamVRBtmMonsterSize.Current < 0.01f ? 0.01f : GrahamVRBtmMonsterSize.Current), localScale.y / (GrahamVRBtmMonsterSize.Current < 0.01f ? 0.01f : GrahamVRBtmMonsterSize.Current), localScale.z / (GrahamVRBtmMonsterSize.Current < 0.01f ? 0.01f : GrahamVRBtmMonsterSize.Current));
			}
			var num2 = GrahamVRBtmMonsterSize.Wanted();
			if (!(num2 > GrahamVRBtmMonsterSize.Current)) {
				num = num2;
			} else {
				var current = GrahamVRBtmMonsterSize.Current;
				var num3 = CeilingRoom(body);
				num = (num2 < (current > num3 ? current : num3) ? num2 : (current > num3 ? current : num3));
			}
			if (Mathf.Abs(num - GrahamVRBtmMonsterSize.Current) < ((Mathf.Abs(GrahamVRBtmMonsterSize.Current) > Mathf.Abs(num) ? Mathf.Abs(GrahamVRBtmMonsterSize.Current) : Mathf.Abs(num)) * 1e-06f > (Mathf.Epsilon * 8f) ? (Mathf.Abs(GrahamVRBtmMonsterSize.Current) > Mathf.Abs(num) ? Mathf.Abs(GrahamVRBtmMonsterSize.Current) : Mathf.Abs(num)) * 1e-06f : Mathf.Epsilon * 8f)) return;
			var current2 = GrahamVRBtmMonsterSize.Current;
			var fixedDeltaTime = Time.fixedDeltaTime;
			GrahamVRBtmMonsterSize.Current = (!(Mathf.Abs(num - GrahamVRBtmMonsterSize.Current) <= speed * fixedDeltaTime) ? GrahamVRBtmMonsterSize.Current + (!(num - GrahamVRBtmMonsterSize.Current >= 0) ? -(speed * fixedDeltaTime) : speed * fixedDeltaTime) : num);
			var num4 = FloorBelow(body, out flag);
			var position = body.transform.position;
			root.localScale = new Vector3(rootBase.x * GrahamVRBtmMonsterSize.Current, rootBase.y * GrahamVRBtmMonsterSize.Current, rootBase.z * GrahamVRBtmMonsterSize.Current);
			var position2 = root.position;
			var position3 = body.transform.position;
			root.position = new Vector3(position2.x + (position.x - position3.x), position2.y + (position.y - position3.y), position2.z + (position.z - position3.z));
			Physics.SyncTransforms();
			if (!(!flag)) {
				var num5 = RigBottom();
				if (!(!(num5 < num4 + 0.01f))) {
					var position4 = root.position;
					root.position = new Vector3(position4.x + (num4 + 0.01f - num5) * Vector3.up.x, position4.y + (num4 + 0.01f - num5) * Vector3.up.y, position4.z + (num4 + 0.01f - num5) * Vector3.up.z);
					Physics.SyncTransforms();
				}
			}
			if (!(!(GrahamVRBtmMonsterSize.Current > current2))) {
				var componentsInChildren = root.GetComponentsInChildren<Rigidbody>();
				for (int local = 0; local < componentsInChildren.Length; local++) {
					if (!componentsInChildren[(int)local].isKinematic) {
						var vector3 = componentsInChildren[(int)local].linearVelocity;
						componentsInChildren[(int)local].linearVelocity = new Vector3(vector3.x, (vector3.y > 0 ? 0 : vector3.y), vector3.z);
					}
				}
			}
			ApplyStep();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000E3F, RVA 0x301FF24)
			if (!(bool)root) return;
			var manager = GrahamVR.Networking.GrahamVRNetworkManager.Manager;
			GrahamVR.Networking.GrahamVRNetworkPlayer localPlayer;
			if (manager == null) {
				localPlayer = null;
			} else {
				localPlayer = manager.LocalPlayer;
			}
			if ((bool)localPlayer) {
				var localScale = localPlayer.transform.localScale;
				var local = (Mathf.Abs(localScale.x) > Mathf.Abs(GrahamVRBtmMonsterSize.Current) ? Mathf.Abs(localScale.x) : Mathf.Abs(GrahamVRBtmMonsterSize.Current)) * 1e-06f;
				if (!(Mathf.Abs(GrahamVRBtmMonsterSize.Current - localScale.x) < (local > (Mathf.Epsilon * 8f) ? local : Mathf.Epsilon * 8f))) {
					localPlayer.transform.localScale = new Vector3(Vector3.one.x * GrahamVRBtmMonsterSize.Current, Vector3.one.y * GrahamVRBtmMonsterSize.Current, Vector3.one.z * GrahamVRBtmMonsterSize.Current);
				}
			}
			var current = GrahamVRBtmMonsterSize.Current;
			var num = GrahamVRBtmMonsterSize.Wanted();
			if (!Photon.Pun.PhotonNetwork.InRoom) return;
			if (Mathf.Abs(GrahamVRBtmMonsterSize.Current - published) < ((Mathf.Abs(published) > Mathf.Abs(GrahamVRBtmMonsterSize.Current) ? Mathf.Abs(published) : Mathf.Abs(GrahamVRBtmMonsterSize.Current)) * 1e-06f > (Mathf.Epsilon * 8f) ? (Mathf.Abs(published) > Mathf.Abs(GrahamVRBtmMonsterSize.Current) ? Mathf.Abs(published) : Mathf.Abs(GrahamVRBtmMonsterSize.Current)) * 1e-06f : Mathf.Epsilon * 8f)) return;
			if (!(Mathf.Abs(num - current) < ((Mathf.Abs(current) > Mathf.Abs(num) ? Mathf.Abs(current) : Mathf.Abs(num)) * 1e-06f > (Mathf.Epsilon * 8f) ? (Mathf.Abs(current) > Mathf.Abs(num) ? Mathf.Abs(current) : Mathf.Abs(num)) * 1e-06f : Mathf.Epsilon * 8f))) {
				if (!(Time.unscaledTime >= nextPublish)) return;
			}
			nextPublish = Time.unscaledTime + 0.3f;
			published = GrahamVRBtmMonsterSize.Current;
			var localPlayer2 = Photon.Pun.PhotonNetwork.LocalPlayer;
			var hashtable = new ExitGames.Client.Photon.Hashtable();
			hashtable.Add("Scale", (object)GrahamVRBtmMonsterSize.Current);
			localPlayer2.SetCustomProperties(hashtable, null, null);
		}

		private bool Ours(Collider c)
		{
			// Rebuilt from native code (token 0x06000E40, RVA 0x30204FC)
			bool flag;
			if (!(bool)c || c.isTrigger) {
				flag = true;
				return flag;
			}
			if (!(bool)root) {
				flag = false;
				return flag;
			}
			return c.transform.IsChildOf(root.root);
		}

		private float FloorBelow(Rigidbody body, out bool found)
		{
			// Rebuilt from native code (token 0x06000E41, RVA 0x301F8E4)
			found = false;
			int n = Physics.RaycastNonAlloc(body.position + Vector3.up * 0.1f, Vector3.down, hits, Mathf.Max(1f, Current) * 4f, -1, QueryTriggerInteraction.Ignore);
			float best = float.MaxValue;
			float y = 0f;
			for (int i = 0; i < n; i++) {
				if (Ours(hits[i].collider) || hits[i].distance >= best) {
					continue;
				}
				found = true;
				best = hits[i].distance;
				y = hits[i].point.y;
			}
			return y;
		}

		private float RigBottom()
		{
			// Rebuilt from native code (token 0x06000E42, RVA 0x301FBA0)
			float num;
			float num2;
			var componentsInChildren = root.GetComponentsInChildren<Collider>();
			if (componentsInChildren.Length < 1) {
				num2 = float.MaxValue;
			} else {
				var num4 = float.MaxValue;
				var local = 0;
				while (true) {
					var collider = componentsInChildren[(int)local];
					if (!collider.enabled) {
						num = num4;
					} else if (collider.isTrigger) {
						num = num4;
					} else if (!(bool)collider.attachedRigidbody) {
						num = num4;
					} else {
						var bounds = collider.bounds;
						num = (num4 < bounds.center.y - bounds.extents.y ? num4 : bounds.center.y - bounds.extents.y);
					}
					if (local + 1 < componentsInChildren.Length) {
						num4 = num;
						local++;
						continue;
					}
					break;
				}
				num2 = num;
			}
			float num3;
			if (num2 != float.MaxValue) {
				num3 = num2;
			} else {
				num3 = root.position.y;
			}
			return num3;
		}

		private float CeilingRoom(Rigidbody body)
		{
			// Rebuilt from native code (token 0x06000E43, RVA 0x301F5CC)
			Transform head = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			if (!head) {
				return 3f;
			}
			float floor = FloorBelow(body, out bool found);
			if (!found) {
				return 3f;
			}
			Vector3 eye = head.position;
			int n = Physics.SphereCastNonAlloc(head.position, Current * 0.12f, Vector3.up, hits, 6f, -1, QueryTriggerInteraction.Ignore);
			float up = 6f;
			for (int i = 0; i < n; i++) {
				if (!Ours(hits[i].collider) && hits[i].distance > 0f) {
					up = Mathf.Min(up, hits[i].distance);
				}
			}
			float height = Mathf.Max(0.3f, eye.y - floor);
			return (height + up - 0.15f) * Current / height;
		}

		private void ApplyStep()
		{
			// Rebuilt from native code (token 0x06000E44, RVA 0x301FD1C)
			if (!((bool)movement)) {
				movement = Object.FindAnyObjectByType<GrahamVRContinuousMovementPhysics>();
			}
			if (!(bool)movement) return;
			float num;
			if (!(baseStep < 0)) {
				num = baseStep;
			} else {
				baseStep = movement.stepHeight;
				num = movement.stepHeight;
			}
			movement.stepHeight = num * GrahamVRBtmMonsterSize.Current;
			if (!(Mathf.Abs(1f - GrahamVRBtmMonsterSize.Current) < (System.Math.Max(Mathf.Abs(GrahamVRBtmMonsterSize.Current), 1f) * 1e-06f > (Mathf.Epsilon * 8f) ? System.Math.Max(Mathf.Abs(GrahamVRBtmMonsterSize.Current), 1f) * 1e-06f : Mathf.Epsilon * 8f))) return;
			baseStep = -1f;
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000E45, RVA 0x30205F4)
			Transform transform;
			if ((bool)root) {
				if (!(Mathf.Abs(1f - GrahamVRBtmMonsterSize.Current) < (System.Math.Max(Mathf.Abs(GrahamVRBtmMonsterSize.Current), 1f) * 1e-06f > (Mathf.Epsilon * 8f) ? System.Math.Max(Mathf.Abs(GrahamVRBtmMonsterSize.Current), 1f) * 1e-06f : Mathf.Epsilon * 8f))) {
					var body = GrahamVR.Company.GrahamVRLocalPlayer.Body;
					if (!(bool)body) {
						transform = root;
					} else {
						transform = body.transform;
					}
					var position = transform.position;
					root.localScale = rootBase;
					if ((bool)body) {
						var position2 = root.position;
						var position3 = body.transform.position;
						root.position = new Vector3(position2.x + (position.x - position3.x), position2.y + (position.y - position3.y), position2.z + (position.z - position3.z));
						Physics.SyncTransforms();
					}
				}
			}
			GrahamVRBtmMonsterSize.Current = 1f;
			if (!(!((bool)movement) || !(baseStep >= 0))) {
				movement.stepHeight = baseStep;
			}
			baseStep = -1f;
			if (Photon.Pun.PhotonNetwork.InRoom) {
				if (!(Mathf.Abs(1f - published) < (System.Math.Max(Mathf.Abs(published), 1f) * 1e-06f > (Mathf.Epsilon * 8f) ? System.Math.Max(Mathf.Abs(published), 1f) * 1e-06f : Mathf.Epsilon * 8f))) {
					var localPlayer = Photon.Pun.PhotonNetwork.LocalPlayer;
					var hashtable = new ExitGames.Client.Photon.Hashtable();
					hashtable.Add("Scale", (object)1f);
					localPlayer.SetCustomProperties(hashtable, null, null);
				}
			}
			published = 1f;
		}

		public GrahamVRBtmMonsterSize()
		{
			// Rebuilt from native code (token 0x06000E46, RVA 0x3020A70)
			speed = 1.5f;
			published = 1f;
			baseStep = -1f;
			hits = new UnityEngine.RaycastHit[16];
		}

		static GrahamVRBtmMonsterSize()
		{
			// Rebuilt from native code (token 0x06000E47, RVA 0x3020AEC)
			GrahamVRBtmMonsterSize.Current = 1f;
		}
	}
}
