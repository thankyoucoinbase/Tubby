using System.Collections.Generic;
using GrahamVR.Bots;
using Photon.Pun;
using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR.Company
{
	[RequireComponent(typeof(Rigidbody), typeof(PhotonView))]
	public class GrahamVRSnowCannon : GrahamVRGrabData
	{
		[Header("Shooting")]
		public Transform shootPoint;

		public float secondsBetweenShots;

		public float triggerThreshold;

		public float snowballSpeed;

		public float snowballRadius;

		public LayerMask hitMask;

		[Header("Hitting")]
		public float damage;

		public float blastRadius;

		public float pushRadius;

		public float pushSpeed;

		public float knockSpeed;

		public float coverPerHit;

		[Header("Kick")]
		public Transform recoilVisual;

		public float recoilBack;

		public float recoilPitch;

		public float recoilReturn;

		public float recoilForce;

		public float hapticAmplitude;

		public float hapticDuration;

		[Header("Snow")]
		public GrahamVRSnowFX.Look look;

		public AudioSource audioSource;

		public AudioClip launchSound;

		public AudioClip[] splatSounds;

		private Rigidbody body;

		private PhotonView view;

		private GrahamVRGrabPhysics[] hands;

		private float nextHandSearch;

		private float nextShot;

		private float kick;

		private bool triggerWas;

		private int shotCount;

		private Vector3 restPosition;

		private Quaternion restRotation;

		private static readonly Collider[] near;

		private static readonly HashSet<object> done;

		private static readonly HashSet<int> hurt;

		private void Awake()
		{
			// Rebuilt from native code (token 0x060015D1, RVA 0x30D297C)
			body = GetComponent<Rigidbody>();
			view = GetComponent<PhotonView>();
			if (recoilVisual == null) return;
			restPosition = recoilVisual.localPosition;
			restRotation = recoilVisual.localRotation;
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x060015D2, RVA 0x30D2A84)
			IsHeld = false;
			triggerWas = false;
		}

		private float ReadTrigger(out XRNode node)
		{
			// Rebuilt from native code (token 0x060015D3, RVA 0x30D2A90)
			node = XRNode.RightHand;
			float num2;
			if (hands == null || hands.Length == 0 || hands[0] == null) {
				if (Time.unscaledTime < nextHandSearch) {
					num2 = 0;
					return num2;
				}
				nextHandSearch = Time.unscaledTime + 1f;
				hands = Object.FindObjectsByType<GrahamVRGrabPhysics>(FindObjectsSortMode.None);
			}
			var grahamVRGrabPhysicsArray = hands;
			if (grahamVRGrabPhysicsArray.Length < 1) {
				num2 = 0;
				return num2;
			}
			float num3 = 0f;
			var local = 0;
			var num4 = grahamVRGrabPhysicsArray.Length & 0xFFFFFFFF;
			float num;
			while (true) {
				var grahamVRGrabPhysics = grahamVRGrabPhysicsArray[local];
				if (grahamVRGrabPhysics == null) {
					num = num3;
				} else if (!grahamVRGrabPhysics.isGrabbing) {
					num = num3;
				} else if (grahamVRGrabPhysics.fixedJoint == null) {
					num = num3;
				} else if (grahamVRGrabPhysics.fixedJoint.connectedBody != body) {
					num = num3;
				} else {
					var local2 = (grahamVRGrabPhysics.eh != easyInputs.EasyHand.LeftHand ? 5 : 4);
					var num5 = GrahamVRPCInput.Trigger((XRNode)local2);
					if (!(num5 > num3)) {
						num = num3;
					} else {
						node = (XRNode)local2;
						num = num5;
					}
				}
				if (local + 1 < (int)grahamVRGrabPhysicsArray.Length) {
					num3 = num;
					local++;
					num4 = grahamVRGrabPhysicsArray.Length;
					continue;
				}
				break;
			}
			num2 = num;
			return num2;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060015D4, RVA 0x30D2CFC)
			bool pressed = false;
			if (IsHeld)
			{
				pressed = ReadTrigger(out XRNode node) >= triggerThreshold;
				if (pressed && !triggerWas && Time.time >= nextShot)
				{
					Fire();
					InputDevices.GetDeviceAtXRNode(node).SendHapticImpulse(0u, hapticAmplitude, hapticDuration);
				}
			}
			triggerWas = pressed;
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x060015D5, RVA 0x30D30D8)
			if (recoilVisual == null) return;
			if (kick <= 0f) return;
			kick = Mathf.Lerp(kick, 0f, 1f - Mathf.Exp(-recoilReturn * Time.deltaTime));
			if (kick < 0.001f) kick = 0f;
			recoilVisual.localPosition = restPosition + Vector3.back * (recoilBack * kick);
			recoilVisual.localRotation = Quaternion.Euler(-(kick * recoilPitch), 0f, 0f) * restRotation;
		}

		[ContextMenu("Test Fire (play mode)")]
		public void Fire()
		{
			// Rebuilt from native code (token 0x060015D6, RVA 0x30D2D9C)
			if (shootPoint == null) return;
			if (!UnityEngine.Application.isPlaying) return;
			var local = shotCount + 1;
			shotCount = local;
			nextShot = Time.time + secondsBetweenShots;
			var position = shootPoint.position;
			var forward = shootPoint.forward;
			var local2 = forward.x * snowballSpeed;
			var local3 = forward.y * snowballSpeed;
			var local4 = forward.z * snowballSpeed;
			Shoot(local, position, new Vector3(local2, local3, local4), true);
			if (!(!PhotonNetwork.InRoom || view.ViewID == 0)) {
				var array = new object[3];
				var photonView = view;
				array[0] = (object)(int)local;
				array[1] = (object)position;
				array[2] = (object)new Vector3(local2, local3, local4);
				photonView.RPC("RPC_SnowShot", RpcTarget.Others, array);
			}
			if (!(recoilForce > 0)) return;
			if (body.isKinematic) return;
			var forward2 = shootPoint.forward;
			body.AddForce(new Vector3(-(forward2.x * recoilForce), -(forward2.y * recoilForce), -(forward2.z * recoilForce)), ForceMode.Impulse);
		}

		private void Shoot(int id, Vector3 at, Vector3 velocity, bool mine)
		{
			// Rebuilt from native code (token 0x060015D7, RVA 0x30D32DC)
			kick = 1f;
			if (audioSource != null) {
				if (launchSound != null) {
					audioSource.pitch = UnityEngine.Random.Range(0.94f, 1.06f);
					audioSource.PlayOneShot(launchSound);
				}
			}
			var grahamVRSnowFX = GrahamVRSnowFX.Get(look);
			float x;
			float y;
			float z;
			if (!(Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) > 1e-05f)) {
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			} else {
				x = velocity.x / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y));
				y = velocity.y / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y));
				z = velocity.z / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y));
			}
			grahamVRSnowFX.Muzzle(at, new Vector3(x, y, z));
			float x_2;
			float y_2;
			float z_2;
			float z_3;
			float y_3;
			float x_3;
			if (!mine) {
				z_3 = at.z;
				y_3 = at.y;
				x_3 = at.x;
			} else {
				if (!(Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) > 1e-05f)) {
					x_2 = Vector3.zero.x;
					y_2 = Vector3.zero.y;
					z_2 = Vector3.zero.z;
				} else {
					x_2 = velocity.x / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y));
					y_2 = velocity.y / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y));
					z_2 = velocity.z / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y));
				}
				z_3 = at.z - z_2 * 0.35f;
				y_3 = at.y - y_2 * 0.35f;
				x_3 = at.x - x_2 * 0.35f;
			}
			var num = snowballRadius;
			var num2 = (int)hitMask;
			grahamVRSnowFX.Throw(this, id, new Vector3(x_3, y_3, z_3), velocity, num, num2, mine);
		}

		[PunRPC]
		private void RPC_SnowShot(int id, Vector3 at, Vector3 velocity, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x060015D8, RVA 0x30D3F2C)
			if (info.Sender == null) return;
			if (view.OwnerActorNr != info.Sender.ActorNumber) return;
			float y;
			float x;
			float z;
			if (!(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y) > 1600f)) {
				y = velocity.y;
				x = velocity.x;
				z = velocity.z;
			} else {
				y = velocity.y / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) * 40f;
				x = velocity.x / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) * 40f;
				z = velocity.z / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) * 40f;
			}
			Shoot(id, at, new Vector3(x, y, z), false);
		}

		public void Landed(int id, Vector3 point, Vector3 normal, int actor)
		{
			// Rebuilt from native code (token 0x060015D9, RVA 0x30D4064)
			var num = UnityEngine.Random.Range(1, 1000000);
			Burst(point, normal, actor, num);
			if (!PhotonNetwork.InRoom || view.ViewID == 0) {
				Hurt(point);
				return;
			}
			var array = new object[5];
			var obj = (object)id;
			var photonView = view;
			array[0] = obj;
			var obj2 = (object)point;
			array[1] = obj2;
			var obj3 = (object)normal;
			array[2] = obj3;
			var obj4 = (object)actor;
			array[3] = obj4;
			var obj5 = (object)num;
			array[4] = obj5;
			photonView.RPC("RPC_SnowLand", RpcTarget.Others, array);
			Hurt(point);
		}

		[PunRPC]
		private void RPC_SnowLand(int id, Vector3 point, Vector3 normal, int actor, int seed, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x060015DA, RVA 0x30D4BBC)
			if (info.Sender == null) return;
			if (view.OwnerActorNr != info.Sender.ActorNumber) return;
			GrahamVRSnowFX.Get(look).Take(this, id);
			Burst(point, normal, actor, seed);
		}

		private void Burst(Vector3 point, Vector3 normal, int actor, int seed)
		{
			// Rebuilt from native code (token 0x060015DB, RVA 0x30D436C)
			UnityEngine.AudioClip audioClip;
			if (splatSounds == null || splatSounds.Length == 0) {
				audioClip = null;
			} else {
				audioClip = splatSounds[(int)(seed - seed / splatSounds.Length * splatSounds.Length)];
			}
			GrahamVRSnowFX.Get(look).Burst(point, normal, actor, seed, (int)hitMask, this.transform, audioClip);
			Push(point);
			KnockMe(point, actor);
		}

		private void KnockMe(Vector3 point, int actor)
		{
			// Rebuilt from native code (token 0x060015DC, RVA 0x30D5E20)
			if (!(view.OwnerActorNr < 1)) {
				if (PhotonNetwork.LocalPlayer != null) {
					if (view.OwnerActorNr == PhotonNetwork.LocalPlayer.ActorNumber) return;
				}
			}
			if (!PhotonNetwork.InRoom) return;
			if (GrahamVRLocalPlayer.Head == null) return;
			var actorNumber = PhotonNetwork.LocalPlayer.ActorNumber;
			var center = GrahamVRLocalPlayer.Center;
			var local = (center.z - point.z) * (center.z - point.z) + ((center.x - point.x) * (center.x - point.x) + (center.y - point.y) * (center.y - point.y));
			var local2 = ((Mathf.Sqrt(local) / pushRadius) < 0 ? 1f : 1f - (Mathf.Sqrt(local) / pushRadius > 1f ? 1f : Mathf.Sqrt(local) / pushRadius));
			if (actorNumber == actor || !(local2 <= 0)) {
				GrahamVRSnowFX.Get(look).Knock(point, (actorNumber == actor ? knockSpeed : local2 * (knockSpeed * 0.6f)), view.OwnerActorNr);
			}
		}

		[PunRPC]
		private void RPC_SnowCover(string monster, int npcView, float cover, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x060015DD, RVA 0x30D6400)
			if (info.Sender == null) return;
			if (view.OwnerActorNr != info.Sender.ActorNumber) return;
			CoverNow(monster, npcView, cover);
		}

		private void CoverNow(string monster, int npcView, float cover)
		{
			// Rebuilt from native code (token 0x060015DE, RVA 0x30D6430)
			MonoBehaviour monoBehaviour;
			GrahamVR.Bots.GrahamVRMonsterGore grahamVRMonsterGore;
			if (npcView < 1) {
				var objectsByType = Object.FindObjectsByType<GrahamVR.Bots.GrahamVRMonsterGore>(FindObjectsSortMode.None);
				if (objectsByType.Length < 1) return;
				var local = 0;
				while (true) {
					grahamVRMonsterGore = objectsByType[local];
					if (grahamVRMonsterGore.name == monster) {
						break;
					}
					if (local + 1 < objectsByType.Length) {
						local++;
						continue;
					}
					return;
				}
				monoBehaviour = grahamVRMonsterGore;
			} else {
				var photonView = PhotonView.Find(npcView);
				if (photonView == null) return;
				if (photonView.GetComponent<GrahamVRSandboxNpc>() == null) return;
				monoBehaviour = photonView;
			}
			GrahamVRSnowedOn.Set(monoBehaviour.gameObject, cover, look);
		}

		private void Cover(GrahamVRDamageable hit, float close)
		{
			// Rebuilt from native code (token 0x060015DF, RVA 0x30D6620)
			GrahamVRMonsterGore gore = hit as GrahamVRMonsterGore;
			GrahamVRSandboxNpc npc = hit as GrahamVRSandboxNpc;
			if (gore == null && npc == null) return;
			GameObject target = (gore != null ? (MonoBehaviourPun)gore : npc).gameObject;
			if (npc != null && GrahamVRSandboxSafeZone.Inside(target.transform.position)) return;
			float cover = GrahamVRSnowedOn.On(target) + Mathf.Lerp(0.4f, 1f, close) * coverPerHit;
			int npcView = npc != null && npc.photonView != null ? npc.photonView.ViewID : 0;
			GrahamVRSnowedOn.Set(target, cover, look);
			if (gore == null && npcView == 0) return;
			if (!PhotonNetwork.InRoom || view.ViewID == 0) return;
			view.RPC("RPC_SnowCover", RpcTarget.Others, gore != null ? gore.name : "", npcView, cover);
		}

		private void Push(Vector3 point)
		{
			// Rebuilt from native code (token 0x060015E0, RVA 0x30D581C)
			float x = default;
			float y = default;
			float z = default;
			float z_2 = default;
			float x_2 = default;
			float y_2 = default;
			var num = Physics.OverlapSphereNonAlloc(point, pushRadius, GrahamVRSnowCannon.near, (int)hitMask, QueryTriggerInteraction.Ignore);
			GrahamVRSnowCannon.done.Clear();
			for (int local = 0; local < num; local++) {
				var attachedRigidbody = GrahamVRSnowCannon.near[local].attachedRigidbody;
				if (!(attachedRigidbody == null || attachedRigidbody == body || attachedRigidbody.isKinematic || !GrahamVRSnowCannon.done.Add(attachedRigidbody) || GrahamVRSnowFX.IsLocalPlayer(GrahamVRSnowCannon.near[local]))) {
					var photonView = attachedRigidbody.GetComponentInParent<PhotonView>();
					if (photonView == null || !PhotonNetwork.InRoom || photonView.IsMine) {
						var grahamVRGrabData = attachedRigidbody.GetComponent<GrahamVRGrabData>();
						if (grahamVRGrabData == null || !grahamVRGrabData.IsHeld) {
							var worldCenterOfMass = attachedRigidbody.worldCenterOfMass;
							var local2 = (worldCenterOfMass.z - point.z) * (worldCenterOfMass.z - point.z) + ((worldCenterOfMass.x - point.x) * (worldCenterOfMass.x - point.x) + (worldCenterOfMass.y - point.y) * (worldCenterOfMass.y - point.y));
							if (!(((Mathf.Sqrt(local2) / pushRadius) < 0 ? 1f : 1f - (Mathf.Sqrt(local2) / pushRadius > 1f ? 1f : Mathf.Sqrt(local2) / pushRadius)) <= 0)) {
								if (!(Mathf.Sqrt(local2) > 1e-05f)) {
									x = Vector3.zero.x;
									y = Vector3.zero.y;
									z = Vector3.zero.z;
								} else {
									x = (worldCenterOfMass.x - point.x) / Mathf.Sqrt(local2);
									y = (worldCenterOfMass.y - point.y) / Mathf.Sqrt(local2);
									z = (worldCenterOfMass.z - point.z) / Mathf.Sqrt(local2);
								}
								var local3 = (x + Vector3.up.x * 0.35f) * (x + Vector3.up.x * 0.35f) + (y + Vector3.up.y * 0.35f) * (y + Vector3.up.y * 0.35f);
								if (!(Mathf.Sqrt((z + Vector3.up.z * 0.35f) * (z + Vector3.up.z * 0.35f) + local3) > 1e-05f)) {
									z_2 = Vector3.zero.z;
									x_2 = Vector3.zero.x;
									y_2 = Vector3.zero.y;
								} else {
									var local4 = (x + Vector3.up.x * 0.35f) / Mathf.Sqrt((z + Vector3.up.z * 0.35f) * (z + Vector3.up.z * 0.35f) + local3);
									var local5 = (y + Vector3.up.y * 0.35f) / Mathf.Sqrt((z + Vector3.up.z * 0.35f) * (z + Vector3.up.z * 0.35f) + local3);
									z_2 = (z + Vector3.up.z * 0.35f) / Mathf.Sqrt((z + Vector3.up.z * 0.35f) * (z + Vector3.up.z * 0.35f) + local3);
									x_2 = local4;
									y_2 = local5;
								}
								var mass = attachedRigidbody.mass;
								var local6 = ((Mathf.Sqrt(local2) / pushRadius) < 0 ? 1f : 1f - (Mathf.Sqrt(local2) / pushRadius > 1f ? 1f : Mathf.Sqrt(local2) / pushRadius)) * pushSpeed * (8f / mass > 1f ? 1f : 8f / mass);
								attachedRigidbody.AddForce(new Vector3(x_2 * local6, y_2 * local6, z_2 * local6), ForceMode.VelocityChange);
							}
						}
					}
				}
			}
		}

		private void Hurt(Vector3 point)
		{
			// Rebuilt from native code (token 0x060015E1, RVA 0x30D4490)
			if (damage <= 0f) return;
			int count = Physics.OverlapSphereNonAlloc(point, blastRadius, near, hitMask, QueryTriggerInteraction.Collide);
			Dictionary<GrahamVRDamageable, float> best = new Dictionary<GrahamVRDamageable, float>();
			for (int i = 0; i < count; i++)
			{
				Collider c = near[i];
				if (c.transform.IsChildOf(transform)) continue;
				if (GrahamVRSnowFX.IsLocalPlayer(c)) continue;
				GrahamVRDamageable target = GrahamDamage.Find(c);
				if (target == null || target is GrahamVRSandboxSelfHit) continue;
				MeshCollider mesh = c as MeshCollider;
				Vector3 closest = mesh == null || mesh.convex ? c.ClosestPoint(point) : c.bounds.ClosestPoint(point);
				float amount = damage * (1f - Mathf.Clamp01(Vector3.Distance(closest, point) / blastRadius));
				if (!best.TryGetValue(target, out float previous) || amount > previous)
				{
					best[target] = amount;
				}
			}
			hurt.Clear();
			foreach (KeyValuePair<GrahamVRDamageable, float> pair in best)
			{
				Cover(pair.Key, pair.Value / damage);
				GrahamVRSandboxPlayerHitbox player = pair.Key as GrahamVRSandboxPlayerHitbox;
				if ((player == null || hurt.Add(player.actor)) && pair.Value > 0.5f)
				{
					pair.Key.TakeDamage(pair.Value, point);
				}
			}
		}

		public GrahamVRSnowCannon()
		{
			// Rebuilt from native code (token 0x060015E2, RVA 0x30D6C10)
			secondsBetweenShots = 0.6f; triggerThreshold = 0.5f; snowballSpeed = 20f; snowballRadius = 0.07f;
			hitMask = (LayerMask)0x11D3;
			damage = 8f; blastRadius = 1.3f; pushRadius = 2.4f; pushSpeed = 5f;
			knockSpeed = 7f; coverPerHit = 0.17f;
			recoilBack = 0.05f; recoilPitch = 7f; recoilReturn = 9f; recoilForce = 14f;
			hapticAmplitude = 0.8f; hapticDuration = 0.12f;
		}

		static GrahamVRSnowCannon()
		{
			// Rebuilt from native code (token 0x060015E3, RVA 0x30D6C74)
			GrahamVRSnowCannon.near = new Collider[96];
			GrahamVRSnowCannon.done = new HashSet<object>();
			GrahamVRSnowCannon.hurt = new HashSet<int>();
		}
	}
}
