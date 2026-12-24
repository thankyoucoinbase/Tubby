using System.Collections.Generic;
using ExitGames.Client.Photon;
using GrahamVR.Networking;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR.Company
{
	[DisallowMultipleComponent]
	[AddComponentMenu("Graham Company/Graham Punch")]
	public class GrahamVRPunch : MonoBehaviourPunCallbacks, IOnEventCallback
	{
		public const byte PunchEventCode = 155;

		public const string PropertyKey = "Punch";

		[Header("Hitting")]
		public float minHandSpeed;

		public float headRadius;

		public float bodyRadius;

		public float bodyLength;

		public float cooldown;

		[Header("Knockback (on the player who was hit)")]
		public float pushPerHandSpeed;

		public float minPush;

		public float maxPush;

		public float upward;

		[Header("Feedback")]
		public AudioClip[] hitSounds;

		[Range(0f, 1f)]
		public float volume;

		[Range(0f, 1f)]
		public float hapticStrength;

		private GrahamVRPhysicsRig rig;

		private readonly Vector3[] lastHandPos;

		private readonly bool[] hasLastHand;

		private readonly Dictionary<int, float> nextHitOn;

		public bool Active { get; private set; }

		private void Awake()
		{
			// Rebuilt from native code (token 0x06001596, RVA 0x30CE5BC)
			headRadius = System.Math.Max(headRadius, 0.32f); bodyRadius = System.Math.Max(bodyRadius, 0.34f);
		}

		public void SetActive(bool on)
		{
			// Rebuilt from native code (token 0x06001597, RVA 0x30CE5D4)
			Active = on;
			hasLastHand[0] = false; hasLastHand[1] = false;
			Publish();
		}

		public static bool HasPunching(Player p)
		{
			// Rebuilt from native code (token 0x06001598, RVA 0x30CE71C)
			return p != null && p.CustomProperties.TryGetValue("Punch", out object value) && value is bool on && on;
		}

		public override void OnJoinedRoom()
		{
			// Rebuilt from native code (token 0x06001599, RVA 0x30CE7D4)
			Publish();
		}

		public override void OnEnable()
		{
			// Rebuilt from native code (token 0x0600159A, RVA 0x30CE7D8)
			base.OnEnable();
			if (!Active) return;
			Publish();
		}

		public override void OnDisable()
		{
			// Rebuilt from native code (token 0x0600159B, RVA 0x30CE804)
			base.OnDisable();
			if (!Active) return;
			if (PhotonNetwork.LocalPlayer == null) return;
			var localPlayer = PhotonNetwork.LocalPlayer;
			var hashtable = new Hashtable();
			hashtable["Punch"] = (object)false;
			localPlayer.SetCustomProperties(hashtable, null, null);
		}

		private void Publish()
		{
			// Rebuilt from native code (token 0x0600159C, RVA 0x30CE604)
			if (PhotonNetwork.LocalPlayer == null) return;
			var localPlayer = PhotonNetwork.LocalPlayer;
			var hashtable = new Hashtable();
			hashtable["Punch"] = (object)Active;
			localPlayer.SetCustomProperties(hashtable, null, null);
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600159D, RVA 0x30CE92C)
			if (!Active) {
				hasLastHand[0] = false;
				hasLastHand[1] = false;
				return;
			}
			if (!PhotonNetwork.InRoom || Time.deltaTime <= 0) {
				hasLastHand[0] = false;
				hasLastHand[1] = false;
				return;
			}
			if (rig == null) {
				rig = Object.FindAnyObjectByType<GrahamVRPhysicsRig>();
			}
			if (rig == null) return;
			var body = GrahamVRLocalPlayer.Body;
			float z;
			float x;
			float y;
			if (body == null) {
				z = Vector3.zero.z;
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				CheckHand(0, rig.leftController, new Vector3(x, y, z), true);
				CheckHand(1, rig.rightController, new Vector3(x, y, z), false);
				return;
			}
			var linearVelocity = body.linearVelocity;
			z = linearVelocity.z;
			x = linearVelocity.x;
			y = linearVelocity.y;
			CheckHand(0, rig.leftController, new Vector3(x, y, z), true);
			CheckHand(1, rig.rightController, new Vector3(x, y, z), false);
		}

		private void CheckHand(int i, Transform hand, Vector3 bodyVel, bool left)
		{
			// Rebuilt from native code (token 0x0600159E, RVA 0x30CEBE8)
			if (hand == null) return;
			Vector3 pos = hand.position;
			if (!hasLastHand[i])
			{
				lastHandPos[i] = pos;
				hasLastHand[i] = true;
				return;
			}
			Vector3 handVel = (pos - lastHandPos[i]) / Time.deltaTime - bodyVel;
			lastHandPos[i] = pos;
			float speed = handVel.magnitude / Mathf.Max(Mathf.Max(hand.lossyScale.y, 0.25f), 1f);
			if (speed < minHandSpeed) return;
			GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
			if (manager == null) return;
			List<GrahamVRNetworkPlayer> players = manager.Players;
			for (int p = 0; p < players.Count; p++)
			{
				GrahamVRNetworkPlayer player = players[p];
				if (player == null || player.photonView == null || player.photonView.IsMine) continue;
				Player owner = player.photonView.Owner;
				if (owner == null) continue;
				if (nextHitOn.TryGetValue(owner.ActorNumber, out float until) && Time.time < until) continue;
				float scale = Mathf.Max(player.transform.lossyScale.y, 0.25f);
				if (player.Head == null) continue;
				Vector3 head = player.Head.position;
				if (!Touches(pos, head, head, scale * headRadius, out Vector3 point) && !Touches(pos, head + scale * 0.2f * Vector3.down, head + Vector3.down * (scale * bodyLength), scale * bodyRadius, out point)) continue;
				nextHitOn[owner.ActorNumber] = Time.time + cooldown;
				Vector3 dir = handVel.normalized;
				Vector3 push = dir * Mathf.Clamp(speed * pushPerHandSpeed, minPush, maxPush) + Vector3.up * upward;
				PhotonNetwork.RaiseEvent(PunchEventCode, new object[] { owner.ActorNumber, point, push }, new RaiseEventOptions { Receivers = ReceiverGroup.All }, SendOptions.SendReliable);
				Buzz(left ? XRNode.LeftHand : XRNode.RightHand);
				return;
			}
		}

		private static bool Touches(Vector3 hand, Vector3 a, Vector3 b, float radius, out Vector3 point)
		{
			// Rebuilt from native code (token 0x0600159F, RVA 0x30CF3B0)
			float num;
			if (!((b.z - a.z) * (b.z - a.z) + ((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y)) > 1e-06f)) {
				num = 0;
			} else {
				var local = ((hand.z - a.z) * (b.z - a.z) + ((hand.x - a.x) * (b.x - a.x) + (hand.y - a.y) * (b.y - a.y))) / ((b.z - a.z) * (b.z - a.z) + ((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y)));
				num = (local < 0 ? 0 : (local > 1f ? 1f : local));
			}
			point = hand;
			var local2 = (hand.x - (a.x + (b.x - a.x) * num)) * (hand.x - (a.x + (b.x - a.x) * num)) + (hand.y - (a.y + (b.y - a.y) * num)) * (hand.y - (a.y + (b.y - a.y) * num));
			if (!((hand.z - (a.z + (b.z - a.z) * num)) * (hand.z - (a.z + (b.z - a.z) * num)) + local2 > (radius * radius))) {
				point = new Vector3(hand.x + (a.x + (b.x - a.x) * num - hand.x) * 0.5f, hand.y + (a.y + (b.y - a.y) * num - hand.y) * 0.5f, hand.z + (a.z + (b.z - a.z) * num - hand.z) * 0.5f);
			}
			return !((hand.z - (a.z + (b.z - a.z) * num)) * (hand.z - (a.z + (b.z - a.z) * num)) + local2 > (radius * radius));
		}

		public void OnEvent(EventData e)
		{
			// Rebuilt from native code (token 0x060015A0, RVA 0x30CF508)
			if (e.Code != PunchEventCode) return;
			if (!(e.CustomData is object[] data) || data.Length < 3) return;
			if (!(data[0] is int target) || !(data[1] is Vector3 point) || !(data[2] is Vector3 push)) return;
			Player sender = PhotonNetwork.CurrentRoom != null ? PhotonNetwork.CurrentRoom.GetPlayer(e.Sender) : null;
			if (!HasPunching(sender)) return;
			PlaySound(point);
			if (PhotonNetwork.LocalPlayer == null || target != PhotonNetwork.LocalPlayer.ActorNumber) return;
			Rigidbody body = GrahamVRLocalPlayer.Body;
			if (body == null || body.isKinematic) return;
			float cap = maxPush + upward;
			if (push.sqrMagnitude > cap * cap)
			{
				push = push.normalized * cap;
			}
			GrahamVRLocalPlayer.SetVelocity(body.linearVelocity + push);
			GrahamVRContinuousMovementPhysics movement = GrahamVRLocalPlayer.Movement;
			if (movement != null)
			{
				movement.AddKnockback(0.5f);
			}
			Buzz(XRNode.LeftHand);
			Buzz(XRNode.RightHand);
		}

		private void PlaySound(Vector3 point)
		{
			// Rebuilt from native code (token 0x060015A1, RVA 0x30CF864)
			var audioClipArray = hitSounds;
			if (audioClipArray == null) return;
			if (audioClipArray.Length == 0) return;
			var audioClip = audioClipArray[(int)UnityEngine.Random.Range(0, audioClipArray.Length)];
			if (audioClip == null) return;
			AudioSource.PlayClipAtPoint(audioClip, point, volume);
		}

		private void Buzz(XRNode node)
		{
			// Rebuilt from native code (token 0x060015A2, RVA 0x30CF4B4)
			if (!(hapticStrength > 0)) return;
			InputDevices.GetDeviceAtXRNode(node).SendHapticImpulse(0, hapticStrength, 0.08f);
		}

		public GrahamVRPunch()
		{
			// Rebuilt from native code (token 0x060015A3, RVA 0x30CFB74)
			upward = 1.5f;
			minHandSpeed = 2.5f; headRadius = 0.32f; bodyRadius = 0.34f; bodyLength = 0.75f;
			cooldown = 0.5f; pushPerHandSpeed = 1.6f; minPush = 4f; maxPush = 11f;
			volume = 0.9f; hapticStrength = 0.7f;
			lastHandPos = new Vector3[2];
			hasLastHand = new bool[2];
			nextHitOn = new Dictionary<int, float>();
		}
	}
}
