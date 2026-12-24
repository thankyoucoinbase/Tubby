using Photon.Pun;
using UnityEngine;

namespace GrahamVR.BTM
{
	[RequireComponent(typeof(PhotonView))]
	public class GrahamVRBtmMonsterAbilities : MonoBehaviourPun
	{
		public float dashSpeed;

		public float dashTime;

		public float dashCooldown;

		public float poundRadius;

		public float poundForce;

		public float poundCooldown;

		public float chargeSpeed;

		public float chargeTime;

		public float chargeRadius;

		public float chargeForce;

		public float chargeCooldown;

		private float readyAt;

		private float activeUntil;

		private GrahamVRBtmMonsterCatalog.Ability activeAbility;

		private bool aWas;

		private float baseWalk;

		private float baseSprint;

		public float speedBoost;

		public float agileBoost;

		public string[] keepSlow;

		private string appliedFor;

		private float nextChargeHit;

		public static float CooldownLeft { get; private set; }

		public static float CooldownTotal { get; private set; }

		private void Update()
		{
			// Rebuilt from native code (token 0x06000DBA, RVA 0x300D7E4)
			GrahamVRBtmMonsterCatalog.Monster m = GrahamVRBtmMonsterAvatars.LocalMonster;
			ApplyStats(m);
			CooldownLeft = Mathf.Max(0f, readyAt - Time.time);
			if (m == null || GrahamVRBtmTestRoom.LocalTesting) {
				aWas = false;
				return;
			}
			if (GrahamVRBtmRoundProps.PrepLeft(GrahamVRBtmRoundManager.Instance.round) > 0f) {
				return;
			}
			bool a = GrahamVRPCInput.Button(UnityEngine.XR.XRNode.RightHand, UnityEngine.XR.CommonUsages.primaryButton);
			if (a && !aWas && Time.time >= readyAt) {
				Use(m.ability);
			}
			aWas = a;
			if (activeAbility != GrahamVRBtmMonsterCatalog.Ability.Charge || !(Time.time < activeUntil)) {
				return;
			}
			Vector3 dir = Flat(GrahamVR.Company.GrahamVRLocalPlayer.Head ? GrahamVR.Company.GrahamVRLocalPlayer.Head.forward : Vector3.forward);
			GrahamVR.Company.GrahamVRLocalPlayer.SetVelocity(dir * chargeSpeed + Vector3.up * Mathf.Min(Body().y, 0f));
			if (!(Time.time > nextChargeHit)) {
				return;
			}
			nextChargeHit = Time.time + 0.2f;
			photonView.RPC("RPC_Knock", RpcTarget.All, GrahamVR.Company.GrahamVRLocalPlayer.Center, chargeRadius, chargeForce, GrahamVRBtmRoundManager.LocalActor);
		}

		private static Vector3 Body()
		{
			// Rebuilt from native code (token 0x06000DBB, RVA 0x300E420)
			float x;
			float y;
			float z;
			var body = GrahamVR.Company.GrahamVRLocalPlayer.Body;
			if (!(bool)body) {
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			} else {
				var linearVelocity = body.linearVelocity;
				x = linearVelocity.x;
				y = linearVelocity.y;
				z = linearVelocity.z;
			}
			return new Vector3(x, y, z);
		}

		private void Use(GrahamVRBtmMonsterCatalog.Ability ability)
		{
			// Rebuilt from native code (token 0x06000DBC, RVA 0x300DE84)
			float local;
			float num;
			if (ability == GrahamVRBtmMonsterCatalog.Ability.Charge) {
				activeAbility = GrahamVRBtmMonsterCatalog.Ability.Charge;
				activeUntil = Time.time + chargeTime;
				Cooldown(chargeCooldown);
				local = 0.6f;
				num = chargeTime;
				GrahamVRBtmMonsterAbilities.Haptic(local, num);
				return;
			}
			if (ability == GrahamVRBtmMonsterCatalog.Ability.GroundPound) {
				var photonView = this.photonView;
				var array = new object[] { GrahamVR.Company.GrahamVRLocalPlayer.Center, poundRadius, poundForce, GrahamVRBtmRoundManager.LocalActor };
				photonView.RPC("RPC_Knock", RpcTarget.All, array);
				var photonView2 = this.photonView;
				var array2 = new object[] { GrahamVR.Company.GrahamVRLocalPlayer.Center };
				photonView2.RPC("RPC_PoundFx", RpcTarget.All, array2);
				Cooldown(poundCooldown);
				GrahamVRBtmMonsterAbilities.Haptic(1f, 0.4f);
				return;
			}
			if (ability != GrahamVRBtmMonsterCatalog.Ability.TwitchDash) return;
			var vector3 = GrahamVRBtmMonsterAbilities.Flat(GrahamVR.Company.GrahamVRLocalPlayer.Head.forward);
			GrahamVR.Company.GrahamVRLocalPlayer.SetVelocity(new Vector3(vector3.x * dashSpeed + Vector3.up.x * 1.5f, vector3.y * dashSpeed + Vector3.up.y * 1.5f, vector3.z * dashSpeed + Vector3.up.z * 1.5f));
			Cooldown(dashCooldown);
			local = 0.8f;
			num = 0.15f;
			GrahamVRBtmMonsterAbilities.Haptic(local, num);
		}

		private void Cooldown(float s)
		{
			// Rebuilt from native code (token 0x06000DBD, RVA 0x300E4DC)
			readyAt = Time.time + s;
			GrahamVRBtmMonsterAbilities.CooldownTotal = s;
		}

		[PunRPC]
		private void RPC_Knock(Vector3 origin, float radius, float force, int monster, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x06000DBE, RVA 0x300E5E4)
			GrahamVRBtmRoundManager gm = GrahamVRBtmRoundManager.Instance;
			if (!gm || info.Sender == null || info.Sender.ActorNumber != monster || System.Array.IndexOf(gm.round.monsters, monster) < 0 || !gm.LocalIsSurvivor) {
				return;
			}
			Vector3 d = GrahamVR.Company.GrahamVRLocalPlayer.Center - origin;
			if (d.magnitude > radius) {
				return;
			}
			Vector3 dir = Flat(d.sqrMagnitude > 0.01f ? d : Vector3.forward);
			float falloff = 1f - d.magnitude / radius * 0.5f;
			GrahamVR.Company.GrahamVRLocalPlayer.SetVelocity(dir * force * falloff + Vector3.up * force * 0.55f * falloff);
			var movement = GrahamVR.Company.GrahamVRLocalPlayer.Movement;
			if (movement) {
				movement.AddKnockback(0.8f);
			}
			UnityEngine.XR.InputDevice device = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(UnityEngine.XR.XRNode.LeftHand);
			if (device.isValid) {
				device.SendHapticImpulse(0, 0.9f, 0.3f);
			}
			device = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(UnityEngine.XR.XRNode.RightHand);
			if (device.isValid) {
				device.SendHapticImpulse(0, 0.9f, 0.3f);
			}
		}

		[PunRPC]
		private void RPC_PoundFx(Vector3 at)
		{
			// Rebuilt from native code (token 0x06000DBF, RVA 0x300E910)
			if (GrahamVRGoreFX.A == null) return;
			GrahamVRGoreFX.Sound(GrahamVRGoreFX.A.splat, at, 1f, 0.08f, 14f);
		}

		private void ApplyStats(GrahamVRBtmMonsterCatalog.Monster m)
		{
			// Rebuilt from native code (token 0x06000DC0, RVA 0x300DCF0)
			var movement = GrahamVR.Company.GrahamVRLocalPlayer.Movement;
			if (!movement) {
				return;
			}
			string id = m != null ? m.id : "";
			if (id == appliedFor) {
				return;
			}
			if (baseWalk < 0f) {
				baseWalk = movement.walkMaxSpeed;
				baseSprint = movement.sprintMaxSpeed;
			}
			if (m == null) {
				movement.walkMaxSpeed = baseWalk;
				movement.sprintMaxSpeed = baseSprint;
			} else {
				float boost = Mathf.Max(0.1f, speedBoost);
				if (keepSlow == null || System.Array.IndexOf(keepSlow, m.id) < 0) {
					boost *= Mathf.Max(0.1f, agileBoost);
				}
				float scale = boost * (m.walkSpeed / 3.5f);
				movement.walkMaxSpeed = baseWalk * scale;
				movement.sprintMaxSpeed = baseSprint * scale;
			}
			appliedFor = id;
		}

		private static Vector3 Flat(Vector3 v)
		{
			// Rebuilt from native code (token 0x06000DC1, RVA 0x300E2F8)
			float x;
			float y;
			float z;
			if (!(v.x * v.x + v.z * v.z > 1e-04f)) {
				x = Vector3.forward.x;
				y = Vector3.forward.y;
				z = Vector3.forward.z;
			} else if (!(Mathf.Sqrt(v.x * v.x + v.z * v.z) > 1e-05f)) {
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			} else {
				x = v.x / Mathf.Sqrt(v.x * v.x + v.z * v.z);
				y = 0f / Mathf.Sqrt(v.x * v.x + v.z * v.z);
				z = v.z / Mathf.Sqrt(v.x * v.x + v.z * v.z);
			}
			return new Vector3(x, y, z);
		}

		private static void Haptic(float amp, float dur)
		{
			// Rebuilt from native code (token 0x06000DC2, RVA 0x300E584)
			var deviceAtXRNode = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(UnityEngine.XR.XRNode.RightHand);
			if (!deviceAtXRNode.isValid) return;
			deviceAtXRNode.SendHapticImpulse(0, amp, dur);
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000DC3, RVA 0x300EA1C)
			ApplyStats(null);
		}

		public GrahamVRBtmMonsterAbilities()
		{
			// Rebuilt from native code (token 0x06000DC4, RVA 0x300EA24)
			dashSpeed = 11f; dashTime = 0.25f; dashCooldown = 4f; poundRadius = 4.5f;
			poundForce = 7f; poundCooldown = 9f; chargeSpeed = 8f; chargeTime = 1.2f;
			chargeRadius = 1.4f; chargeForce = 9f;
			chargeCooldown = 8f;
			baseWalk = -1f; baseSprint = -1f; speedBoost = 1.4f; agileBoost = 1.3f;
			keepSlow = new string[] { "tinkytank" };
			appliedFor = "";
		}

		static GrahamVRBtmMonsterAbilities()
		{
			// Rebuilt from native code (token 0x06000DC5, RVA 0x300EB20)
			GrahamVRBtmMonsterAbilities.CooldownTotal = 1f;
		}
	}
}
