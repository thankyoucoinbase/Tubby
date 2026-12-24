using GrahamVR.Bots;
using Photon.Pun;
using UnityEngine;

namespace GrahamVR
{
	[DefaultExecutionOrder(-9000)]
	public class GrahamVRSandboxMonster : MonoBehaviour
	{
		public float patrolRadius;

		public int patrolPoints;

		public float weaponDamage;

		public float deathThroes;

		private GrahamVRMonsterGore gore;

		private PhotonView view;

		private float downAt;

		private bool dying;

		private bool removed;

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600040F, RVA 0x3147FB0)
			view = GetComponent<PhotonView>();
			gore = GetComponent<GrahamVRMonsterGore>();
			if (gore != null) {
				gore.weaponDamage = weaponDamage;
				gore.downTime = 1e+05f;
			}
			var text = this.name.Replace("(Clone)", "").Trim();
			int instanceID;
			if (view == null) {
				instanceID = GetInstanceID();
			} else {
				instanceID = view.ViewID;
			}
			var num3 = instanceID;
			this.name = "Sandbox " + text + " " + num3.ToString();
			var grahamVRAi = GetComponent<GrahamVRAi>();
			int num = 0;
			float num2;
			if (!(grahamVRAi == null || !(grahamVRAi.points == null || grahamVRAi.points.Length == 0))) {
				var gameObject = new GameObject(this.name + " Patrol");
				gameObject.transform.position = this.transform.position;
				gameObject.AddComponent<GrahamVRSandboxPatrol>().owner = this.gameObject;
				var list = new System.Collections.Generic.List<Transform>();
				if (!(patrolPoints < 1)) {
					var local = 0;
					while (true) {
						var position = this.transform.position;
						var num4 = ((float)local * 3.1415927f + (float)local * 3.1415927f) / (float)patrolPoints;
						var sinResult = Mathf.Sin(num4);
						num2 = Mathf.Cos(num4);
						if (UnityEngine.AI.NavMesh.SamplePosition(new Vector3(position.x + num2 * patrolRadius, position.y + patrolRadius * 0, position.z + sinResult * patrolRadius), out var navMeshHit, 8f, -1)) {
							if (!GrahamVRSandboxSafeZone.Inside(new Vector3(navMeshHit.position.x, navMeshHit.position.y, navMeshHit.position.z))) {
								var gameObject2 = new GameObject("Point " + num.ToString()).transform;
								gameObject2.SetParent(gameObject.transform, false);
								gameObject2.position = new Vector3(navMeshHit.position.x, navMeshHit.position.y, navMeshHit.position.z);
								list.Add(gameObject2);
							}
						}
						var local2 = num + 1;
						num = local2;
						if (local2 < patrolPoints) {
							local = local2;
							continue;
						}
						break;
					}
				}
				grahamVRAi.points = list.ToArray();
			}
			var grahamVRKill = GetComponent<GrahamVRKill>();
			GrahamVRSandboxCombat grahamVRSandboxCombat;
			if (GrahamVRSandboxCombat.Instance == null) {
				grahamVRSandboxCombat = Object.FindAnyObjectByType<GrahamVRSandboxCombat>();
			} else {
				grahamVRSandboxCombat = GrahamVRSandboxCombat.Instance;
			}
			if (grahamVRKill == null) return;
			if (grahamVRKill.respawnPoint != null) return;
			if (grahamVRSandboxCombat == null) return;
			var gameObject3 = new GameObject(this.name + " Respawn").transform;
			gameObject3.position = grahamVRSandboxCombat.respawnPoint;
			gameObject3.rotation = Quaternion.Euler(0f, grahamVRSandboxCombat.respawnYaw, 0f);
			gameObject3.gameObject.AddComponent<GrahamVRSandboxPatrol>().owner = this.gameObject;
			grahamVRKill.respawnPoint = gameObject3;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000410, RVA 0x3148874)
			if (gore == null || removed) return;
			if (!gore.downed) {
				dying = false;
				downAt = -1f;
				return;
			}
			if (downAt < 0f) {
				downAt = Time.time;
			}
			float elapsed = Time.time - downAt;
			if (!dying && elapsed > deathThroes - 0.9f) {
				dying = true;
				Vector3 at = transform.position + Vector3.up * 0.5f;
				if (GrahamVRGoreFX.A != null) {
					GrahamVRGoreFX.Burst(at, Vector3.up, 90, 1.5f);
					GrahamVRGoreFX.Sound(GrahamVRGoreFX.A.splat, at, 1f);
				}
				if (GrahamVRSandboxCombat.Instance != null) {
					GrahamVRSandboxCombat.Instance.MonsterBeaten();
				}
			}
			if (elapsed < deathThroes) return;
			if (PhotonNetwork.InRoom && view != null && view.ViewID != 0 && !view.IsMine) return;
			removed = true;
			Destroy(gameObject);
		}

		public GrahamVRSandboxMonster()
		{
			// Rebuilt from native code (token 0x06000411, RVA 0x3148CA8)
			patrolRadius = 26f; patrolPoints = 6;
			weaponDamage = 2.4f; deathThroes = 6.5f;
			downAt = -1f;
		}
	}
}
