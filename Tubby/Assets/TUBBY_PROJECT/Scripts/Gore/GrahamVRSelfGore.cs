using System.Collections.Generic;
using GrahamVR.BTM;
using GrahamVR.Company;
using GrahamVR.Networking;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR
{
	[RequireComponent(typeof(PhotonView))]
	[RequireComponent(typeof(GrahamVRBtmDismember))]
	public class GrahamVRSelfGore : MonoBehaviourPunCallbacks
	{
		private class Hand
		{
			public XRNode node;

			public bool left;

			public bool gripWas;

			public bool piece;

			public int part;

			public float startDist;

			public Vector3 lastPos;

			public Vector3 velocity;

			public Hand()
			{
				// Rebuilt from native code (token 0x060001FC, RVA 0x3107C94)
				part = -1;
			}
		}

		[Header("Button")]
		public TMP_Text label;

		public string offText;

		public string onText;

		public GrahamVRPokeButton button;

		public Color onColour;

		[Header("Tearing")]
		public float reach;

		public float pull;

		public float throwBoost;

		public float maxThrowSpeed;

		[Header("Growing back")]
		public float healAfter;

		public float regrowTime;

		private GrahamVRBtmDismember dis;

		private Color idleBorder;

		private Color idleLabel;

		private readonly Hand[] hands;

		private readonly List<(int actor, int part, float at)> healing;

		public bool On { get; private set; }

		private static int Me
		{
			get
			{
				// Rebuilt from native code (token 0x060001EE, RVA 0x3105A98)
				return GrahamVRBtmRoundManager.LocalActor;
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x060001EB, RVA 0x31057FC)
			dis = GetComponent<GrahamVRBtmDismember>();
			if (!((bool)button)) {
				button = GetComponent<GrahamVRPokeButton>();
			}
			if ((bool)button) {
				idleBorder = button.Idle;
				idleLabel = button.LabelIdle;
			}
			Show();
		}

		public void Toggle()
		{
			// Rebuilt from native code (token 0x060001EC, RVA 0x3105A30)
			var flag = On;
			On = !On;
			if (!(!flag || hands.Length < 1)) {
				var local = 0;
				do {
					hands[(int)local].part = -1;
					local++;
				} while (System.Math.Max(hands.Length, 0) != local);
			}
			Show();
		}

		private void Show()
		{
			// Rebuilt from native code (token 0x060001ED, RVA 0x3105910)
			if (label)
			{
				label.text = On ? onText : offText;
			}
			if (!button) return;
			button.Idle = On ? onColour : idleBorder;
			button.LabelIdle = On ? onColour : idleLabel;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060001EF, RVA 0x3105AA0)
			for (int i = healing.Count - 1; i >= 0; i--)
			{
				var entry = healing[i];
				if (Time.time >= entry.at)
				{
					healing.RemoveAt(i);
					dis.StartRegrow(entry.actor, entry.part, regrowTime);
				}
			}
			var manager = GrahamVRNetworkManager.Manager;
			if (manager == null) return;
			if (!PhotonNetwork.InRoom) return;
			var root = GrahamVRLocalPlayer.Root ? GrahamVRLocalPlayer.Root.root : null;
			var scale = manager.LocalPlayer ? manager.LocalPlayer.transform.lossyScale.y : 1f;
			foreach (var hand in hands)
			{
				var t = hand.left ? manager.LeftHand : manager.RightHand;
				if (t)
				{
					if (Time.deltaTime > 0f)
					{
						hand.velocity = Vector3.Lerp(hand.velocity, (t.position - hand.lastPos) / Time.deltaTime, 0.5f);
					}
					hand.lastPos = t.position;
				}
				var grip = GrahamVRPCInput.Grip(hand.node);
				var handIndex = hand.left ? 0 : 1;
				if (hand.piece)
				{
					if (!(grip > 0.55f))
					{
						hand.piece = false;
						dis.DropPiece(hand.left, Vector3.ClampMagnitude(hand.velocity * throwBoost, maxThrowSpeed));
					}
				}
				else if (hand.part < 0)
				{
					if (grip > 0.55f && On && !hand.gripWas && t && root && !dis.RegrowingAny(Me) && !dis.Has(Me, handIndex))
					{
						var best = scale * reach;
						var found = -1;
						for (int part = 0; part < 4; part++)
						{
							if (part == handIndex) continue;
							if (dis.Has(Me, part)) continue;
							var held = false;
							foreach (var other in hands)
							{
								if (other != hand && other.part == part) held = true;
							}
							if (held) continue;
							var bone = GrahamVRBtmDismember.Bone(root, part);
							if (!bone) continue;
							var d = DistanceToLimb(t.position, bone);
							if (d < best)
							{
								best = d;
								found = part;
							}
						}
						if (found >= 0)
						{
							hand.part = found;
							hand.startDist = Vector3.Distance(t.position, GrahamVRBtmDismember.Bone(root, found).position);
							photonView.RPC("RPC_SelfGrab", RpcTarget.All, found, handIndex);
							Haptic(hand.node, 0.6f, 0.12f);
							if (GrahamVRGoreFX.A != null)
							{
								GrahamVRGoreFX.Sound(GrahamVRGoreFX.A.pull, t.position, 0.7f, 0.08f, 14f);
							}
						}
					}
				}
				else
				{
					var bone = root ? GrahamVRBtmDismember.Bone(root, hand.part) : null;
					if (!(grip > 0.55f) || !On || !t || !bone || dis.Has(Me, hand.part))
					{
						if (!dis.Has(Me, hand.part))
						{
							photonView.RPC("RPC_SelfLetGo", RpcTarget.All, handIndex);
						}
						hand.part = -1;
					}
					else
					{
						var stretch = (Vector3.Distance(t.position, bone.position) - hand.startDist) / Mathf.Max(scale * pull, 0.02f);
						Haptic(hand.node, Mathf.Clamp01(stretch * 0.8f + 0.15f), 0.03f);
						if (stretch >= 1f)
						{
							photonView.RPC("RPC_SelfRip", RpcTarget.All, hand.part, handIndex);
							hand.part = -1;
							hand.piece = true;
							Haptic(XRNode.LeftHand, 1f, 0.3f);
							Haptic(XRNode.RightHand, 1f, 0.3f);
						}
					}
				}
				hand.gripWas = grip > 0.55f;
			}
		}

		private static float DistanceToLimb(Vector3 point, Transform bone)
		{
			// Rebuilt from native code (token 0x060001F0, RVA 0x310693C)
			Transform transform;
			var transform2 = GrahamVRSelfGore.Next(bone);
			if (!(bool)transform2) {
				transform = null;
			} else {
				transform = GrahamVRSelfGore.Next(transform2);
			}
			float num;
			float num2;
			if (!(bool)transform2) {
				var position = bone.position;
				num2 = Mathf.Sqrt((point.z - position.z) * (point.z - position.z) + ((point.x - position.x) * (point.x - position.x) + (point.y - position.y) * (point.y - position.y)));
			} else {
				var num3 = GrahamVRSelfGore.ToSegment(point, bone.position, transform2.position);
				if (!(bool)transform) {
					num = num3;
				} else {
					var num4 = GrahamVRSelfGore.ToSegment(point, transform2.position, transform.position);
					num = (num3 < num4 ? num3 : num4);
				}
				num2 = num;
			}
			return num2;
		}

		private static Transform Next(Transform t)
		{
			// Rebuilt from native code (token 0x060001F1, RVA 0x3106B6C)
			Transform best = null;
			var bestSq = 1e-06f;
			foreach (Transform child in t)
			{
				var sq = child.localPosition.sqrMagnitude;
				if (sq > bestSq && child.childCount > 0)
				{
					bestSq = sq;
					best = child;
				}
			}
			if (best) return best;
			foreach (Transform child in t)
			{
				var sq = child.localPosition.sqrMagnitude;
				if (sq > bestSq)
				{
					bestSq = sq;
					best = child;
				}
			}
			return best;
		}

		private static float ToSegment(Vector3 p, Vector3 a, Vector3 b)
		{
			// Rebuilt from native code (token 0x060001F2, RVA 0x31070D8)
			float num;
			if ((b.z - a.z) * (b.z - a.z) + ((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y)) < 1e-08f) {
				num = 0;
			} else {
				var local = ((p.z - a.z) * (b.z - a.z) + ((p.x - a.x) * (b.x - a.x) + (p.y - a.y) * (b.y - a.y))) / ((b.z - a.z) * (b.z - a.z) + ((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y)));
				num = (local < 0 ? 0 : (local > 1f ? 1f : local));
			}
			return Mathf.Sqrt((p.z - (a.z + (b.z - a.z) * num)) * (p.z - (a.z + (b.z - a.z) * num)) + ((p.x - (a.x + (b.x - a.x) * num)) * (p.x - (a.x + (b.x - a.x) * num)) + (p.y - (a.y + (b.y - a.y) * num)) * (p.y - (a.y + (b.y - a.y) * num))));
		}

		private static void Haptic(XRNode node, float amp, float dur)
		{
			// Rebuilt from native code (token 0x060001F3, RVA 0x31068E0)
			var deviceAtXRNode = InputDevices.GetDeviceAtXRNode(node);
			if (!deviceAtXRNode.isValid) return;
			deviceAtXRNode.SendHapticImpulse(0, amp, dur);
		}

		[PunRPC]
		private void RPC_SelfRip(int part, int hand, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x060001F4, RVA 0x310721C)
			if (part < 0 || part > 3) return;
			if (hand < 0 || hand > 1) return;
			if (info.Sender == null) return;
			if (part == hand) return;
			var actor = info.Sender.ActorNumber;
			if (!dis.SelfRip(actor, part, hand)) return;
			var at = Time.time + Mathf.Max(0f, healAfter - regrowTime);
			for (int i = 0; i < healing.Count; i++)
			{
				if (healing[i].actor == actor)
				{
					healing[i] = (actor, healing[i].part, at);
				}
			}
			healing.Add((actor, part, at));
		}

		[PunRPC]
		private void RPC_SelfGrab(int part, int hand, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x060001F5, RVA 0x3107408)
			if ((ulong)part > (ulong)(3)) return;
			if ((ulong)hand > (ulong)(1)) return;
			if (info.Sender == null) return;
			if ((hand != 0 ? 1 : 0) != part) {
				dis.SelfGrab(info.Sender.ActorNumber, part, hand);
			}
		}

		[PunRPC]
		private void RPC_SelfLetGo(int hand, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x060001F6, RVA 0x310745C)
			if ((ulong)hand > (ulong)(1)) return;
			if (info.Sender == null) return;
			dis.SelfLetGo(info.Sender.ActorNumber, hand);
		}

		public override void OnPlayerEnteredRoom(Player newPlayer)
		{
			// Rebuilt from native code (token 0x060001F7, RVA 0x3107494)
			foreach (var entry in healing)
			{
				if (entry.actor != Me) continue;
				photonView.RPC("RPC_SelfLate", newPlayer, entry.part, Mathf.Max(0f, entry.at - Time.time));
			}
		}

		[PunRPC]
		private void RPC_SelfLate(int part, float untilRegrow, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x060001F8, RVA 0x3107754)
			if (part < 0 || part > 3) return;
			if (info.Sender == null) return;
			var actor = info.Sender.ActorNumber;
			if (dis.Has(actor, part)) return;
			dis.SelfMask(actor, part);
			healing.Add((actor, part, Time.time + Mathf.Clamp(untilRegrow, 0f, 120f)));
		}

		public override void OnPlayerLeftRoom(Player otherPlayer)
		{
			// Rebuilt from native code (token 0x060001F9, RVA 0x31078C4)
			healing.RemoveAll(e => (otherPlayer.ActorNumber == e.Item1));
			dis.Forget(otherPlayer.ActorNumber);
		}

		public override void OnLeftRoom()
		{
			// Rebuilt from native code (token 0x060001FA, RVA 0x31079D8)
			healing.Clear();
			dis.ForgetAll();
			if (hands.Length < 1) return;
			var local = 0;
			do {
				hands[(int)local].part = -1;
				hands[(int)local].piece = false;
				local++;
			} while (System.Math.Max(hands.Length, 0) != local);
		}

		public GrahamVRSelfGore()
		{
			// Rebuilt from native code (token 0x060001FB, RVA 0x3107A84)
			offText = "SELF GORE\nOFF";
			onText = "SELF GORE\nON";
			onColour = new Color(1f, 0.16f, 0.2f, 1f); reach = 0.14f; pull = 0.16f; throwBoost = 1.2f; maxThrowSpeed = 9f;
			healAfter = 40f; regrowTime = 12f;
			var handArray = new Hand[2];
			var hand = new Hand { node = XRNode.LeftHand, left = true };
			if (hand == null) {
				throw new System.ArrayTypeMismatchException();
			}
			handArray[0] = hand;
			var hand2 = new Hand { left = false, node = XRNode.RightHand };
			if (hand2 == null) {
				throw new System.ArrayTypeMismatchException();
			}
			handArray[1] = hand2;
			hands = handArray;
			healing = new List<System.ValueTuple<int, int, float>>();
		}
	}
}
