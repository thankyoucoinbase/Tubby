using UnityEngine;

namespace GrahamVR.BTM
{
	public class GrahamVRBtmForkliftHazard : MonoBehaviour
	{
		[Header("Monster punches")]
		public float punchSpeed;

		public float punchDamage;

		public float punchRadius;

		public float punchCooldown;

		[Header("Blast")]
		public float killRadius;

		public float maimRadius;

		public float knockRadius;

		public float knockForce;

		private readonly Vector3[] lastPos;

		private readonly float[] readyAt;

		private readonly Collider[] hits;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000D23, RVA 0x2FFAB74)
			GrahamVRForklift.LocalMayDrive = new System.Func<bool>(GrahamVRBtmForkliftHazard.MayDrive);
			GrahamVRForklift.Exploded += OnExploded;
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000D24, RVA 0x2FFAC78)
			if (GrahamVRForklift.LocalMayDrive == new System.Func<bool>(GrahamVRBtmForkliftHazard.MayDrive)) {
				GrahamVRForklift.LocalMayDrive = null;
			}
			GrahamVRForklift.Exploded -= OnExploded;
		}

		private static bool MayDrive()
		{
			// Rebuilt from native code (token 0x06000D25, RVA 0x2FFADBC)
			bool flag;
			var instance = GrahamVRBtmRoundManager.Instance;
			if (!BtmLocalFreeze.Active) {
				if (!(bool)instance || !instance.round.active) {
					flag = true;
				} else {
					flag = !instance.LocalIsMonster;
				}
			} else {
				flag = false;
			}
			return flag;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000D26, RVA 0x2FFAEE4)
			var instance = GrahamVRBtmRoundManager.Instance;
			if (!(bool)instance) return;
			if (!instance.round.active) return;
			if (!instance.LocalIsMonster) return;
			var manager = GrahamVR.Networking.GrahamVRNetworkManager.Manager;
			GrahamVR.Networking.GrahamVRNetworkPlayer playerByActorId;
			if (manager == null) {
				playerByActorId = null;
			} else {
				playerByActorId = manager.GetPlayerByActorId(GrahamVRBtmRoundManager.LocalActor);
			}
			if (!(bool)playerByActorId) return;
			var local = 0;
			Transform leftHand;
			float num;
			float num2;
			float num3;
			int num4;
			while (true) {
				if (local == 0) {
					leftHand = playerByActorId.LeftHand;
				} else {
					leftHand = playerByActorId.RightHand;
				}
				var transform = leftHand;
				if (!(bool)transform) {
					num4 = local;
				} else {
					var position = transform.position;
					if (!(Time.deltaTime > 0)) {
						num = 0;
					} else {
						var z = lastPos[local].z;
						var deltaTime = Time.deltaTime;
						num = Mathf.Sqrt((position.x - lastPos[local].x) * (position.x - lastPos[local].x) + (position.y - lastPos[local].y) * (position.y - lastPos[local].y) + (position.z - z) * (position.z - z)) / deltaTime;
					}
					var local2 = local;
					lastPos[local2].x = position.x;
					lastPos[local2].y = position.y;
					lastPos[local2].z = position.z;
					if (num > 40f) {
						num4 = local;
					} else if (num < punchSpeed) {
						num4 = local;
					} else if (Time.time < readyAt[local]) {
						num4 = local;
					} else {
						if (GrahamVRBtmMonsterAvatars.LocalMonster == null) {
							num2 = 1f;
						} else {
							num2 = GrahamVRBtmMonsterAvatars.LocalMonster.reachMultiplier;
						}
						var num5 = Physics.OverlapSphereNonAlloc(position, punchRadius * num2, hits, -1, QueryTriggerInteraction.Ignore);
						if (num5 < 1) {
							num4 = local;
						} else {
							var local3 = local;
							var local4 = 0;
							while (true) {
								var grahamVRForklift = hits[local4].GetComponentInParent<GrahamVRForklift>();
								if ((bool)grahamVRForklift) {
									var localMonster = GrahamVRBtmMonsterAvatars.LocalMonster;
									if (localMonster == null) {
										num3 = 1f;
									} else {
										num3 = (localMonster.sizeMultiplier < 0.6f ? 0.6f : localMonster.sizeMultiplier);
									}
									grahamVRForklift.TakeDamage(num3 * (punchDamage * (num / punchSpeed > 2.5f ? 2.5f : num / punchSpeed)), position);
									readyAt[local3] = Time.time + punchCooldown;
									var deviceAtXRNode = UnityEngine.XR.InputDevices.GetDeviceAtXRNode((local3 != 0 ? UnityEngine.XR.XRNode.RightHand : UnityEngine.XR.XRNode.LeftHand));
									if (deviceAtXRNode.isValid) {
										deviceAtXRNode.SendHapticImpulse(0, 0.9f, 0.12f);
									}
									if (GrahamVRGoreFX.A == null) {
										num4 = local3;
										break;
									}
									GrahamVRGoreFX.Sound(GrahamVRGoreFX.A.splat, position, 0.6f, 0.08f, 14f);
									num4 = local3;
									break;
								}
								if (num5 != local4 + 1) {
									local4++;
									continue;
								}
								num4 = local3;
								break;
							}
						}
					}
				}
				if (num4 + 1 != 2) {
					local = num4 + 1;
					continue;
				}
				break;
			}
		}

		private void OnExploded(GrahamVRForklift f, Vector3 at)
		{
			// Rebuilt from native code (token 0x06000D27, RVA 0x2FFB5D4)
			GrahamVRBtmRoundManager instance = GrahamVRBtmRoundManager.Instance;
			if (!(bool)instance || !instance.round.active || !instance.LocalIsSurvivor) return;
			Vector3 center = GrahamVR.Company.GrahamVRLocalPlayer.Center;
			float distance = Vector3.Distance(center, at);
			if (distance > knockRadius) return;
			Vector3 flat = new Vector3(center.x - at.x, 0f, center.z - at.z);
			Vector3 away = flat.sqrMagnitude > 0.01f ? flat.normalized : Vector3.forward;
			float strength = 1f - distance / knockRadius + 0.4f;
			GrahamVR.Company.GrahamVRLocalPlayer.SetVelocity(away * knockForce * strength + Vector3.up * knockForce * 0.6f * strength);
			GrahamVRContinuousMovementPhysics movement = GrahamVR.Company.GrahamVRLocalPlayer.Movement;
			if ((bool)movement)
			{
				movement.AddKnockback(1f);
			}
			foreach (UnityEngine.XR.XRNode node in new UnityEngine.XR.XRNode[] { UnityEngine.XR.XRNode.LeftHand, UnityEngine.XR.XRNode.RightHand })
			{
				UnityEngine.XR.InputDevice device = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(node);
				if (device.isValid)
				{
					device.SendHapticImpulse(0u, 1f, 0.5f);
				}
			}
			GrahamVRBtmDismember dismember = GrahamVRBtmDismember.Instance;
			if (!(bool)dismember) return;
			if (distance <= killRadius)
			{
				dismember.RequestBlastWound(5);
				return;
			}
			float roll = Random.value;
			int maims = distance <= maimRadius ? (roll < 0.5f ? 2 : 1) : (roll < 0.3f ? 1 : 0);
			Vector3 right = (bool)GrahamVR.Company.GrahamVRLocalPlayer.Head ? GrahamVR.Company.GrahamVRLocalPlayer.Head.right : Vector3.right;
			int[] order = Vector3.Dot(at - center, right) < 0f ? new int[] { 0, 2, 1, 3 } : new int[] { 1, 3, 0, 2 };
			if (Random.value < 0.5f)
			{
				(order[0], order[1]) = (order[1], order[0]);
			}
			int actor = GrahamVRBtmRoundManager.LocalActor;
			foreach (int part in order)
			{
				if (maims < 1) break;
				if (!dismember.Has(actor, part))
				{
					dismember.RequestBlastWound(part);
					maims--;
				}
			}
		}

		public GrahamVRBtmForkliftHazard()
		{
			// Rebuilt from native code (token 0x06000D28, RVA 0x2FFBBD0)
			punchSpeed = 2.2f; punchDamage = 9f; punchRadius = 0.22f; punchCooldown = 0.35f; killRadius = 2.2f; maimRadius = 4.2f; knockRadius = 7f; knockForce = 9f;
			lastPos = new Vector3[2];
			readyAt = new float[2];
			hits = new Collider[16];
		}
	}
}
