using System.Collections.Generic;
using ExitGames.Client.Photon;
using GrahamVR.Networking;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR.Company
{
	public class GrahamVRSnowHands : MonoBehaviour, IOnEventCallback
	{
		private class Hand
		{
			public XRNode node;

			public GrahamVRGrabPhysics grab;

			public Transform ball;

			public Vector3 last;

			public Vector3 velocity;

			public bool gripWas;
		}

		public const byte SnowEvent = 194;

		private const byte KHold = 0;

		private const byte KThrow = 1;

		private const byte KLand = 2;

		private const float Reach = 0.38f;

		private const float Radius = 0.055f;

		private readonly Hand[] hands;

		private readonly Dictionary<int, Transform> others;

		private readonly List<int> stale;

		private float nextSearch;

		private int thrown;

		private GrahamVRSnowFX fx;

		private static int Me
		{
			get
			{
				// Rebuilt from native code (token 0x06001610, RVA 0x30DB72C)
				int num;
				if (Photon.Pun.PhotonNetwork.LocalPlayer == null) {
					num = -1;
				} else {
					num = Photon.Pun.PhotonNetwork.LocalPlayer.ActorNumber;
				}
				return num;
			}
		}

		public bool Holding(bool left)
		{
			// Rebuilt from native code (token 0x0600160D, RVA 0x30DB5B0)
			return hands[((!left) ? 1 : 0)].ball != null;
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x0600160E, RVA 0x30DB644)
			fx = GetComponent<GrahamVRSnowFX>();
			Photon.Pun.PhotonNetwork.AddCallbackTarget(this);
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x0600160F, RVA 0x30DB6D4)
			Photon.Pun.PhotonNetwork.RemoveCallbackTarget(this);
		}

		private void Send(params object[] data)
		{
			// Rebuilt from native code (token 0x06001611, RVA 0x30DB7B0)
			if (!Photon.Pun.PhotonNetwork.InRoom) return;
			Photon.Pun.PhotonNetwork.RaiseEvent((byte)0xC2, data, new RaiseEventOptions { Receivers = ReceiverGroup.Others }, SendOptions.SendReliable);
		}

		private Transform NewBall()
		{
			// Rebuilt from native code (token 0x06001612, RVA 0x30DB8B0)
			var gameObject = new GameObject("Snowball In Hand");
			gameObject.transform.SetParent(this.transform, false);
			gameObject.AddComponent<MeshFilter>().sharedMesh = fx.TheLook.ball;
			var meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.sharedMaterial = fx.TheLook.snow;
			meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			gameObject.transform.localScale = new Vector3(Vector3.one.x * 0.055f, Vector3.one.y * 0.055f, Vector3.one.z * 0.055f);
			return gameObject.transform;
		}

		private static Vector3 Palm(Transform hand)
		{
			// Rebuilt from native code (token 0x06001613, RVA 0x30DBA78)
			var position = hand.position;
			var forward = hand.forward;
			return new Vector3(position.x + forward.x * 0.05f, position.y + forward.y * 0.05f, position.z + forward.z * 0.05f);
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06001614, RVA 0x30DBAE0)
			if (Time.unscaledTime >= nextSearch && (hands[0].grab == null || hands[1].grab == null))
			{
				nextSearch = Time.unscaledTime + 1f;
				foreach (GrahamVRGrabPhysics grab in UnityEngine.Object.FindObjectsByType<GrahamVRGrabPhysics>(FindObjectsSortMode.None))
				{
					hands[grab.eh != easyInputs.EasyHand.LeftHand ? 1 : 0].grab = grab;
				}
			}
			for (int i = 0; i < 2; i++)
			{
				Drive(hands[i], i);
			}
			stale.Clear();
			foreach (KeyValuePair<int, Transform> pair in others)
			{
				GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
				GrahamVRNetworkPlayer player = manager != null ? manager.GetPlayerByActorId(pair.Key / 2) : null;
				Transform hand = player != null ? ((pair.Key & 1) != 0 ? player.RightHand : player.LeftHand) : null;
				if (hand != null)
				{
					pair.Value.position = Palm(hand);
					continue;
				}
				stale.Add(pair.Key);
			}
			foreach (int key in stale)
			{
				UnityEngine.Object.Destroy(others[key].gameObject);
				others.Remove(key);
			}
		}

		private void Drive(Hand h, int index)
		{
			// Rebuilt from native code (token 0x06001615, RVA 0x30DC1B0)
			if (h.grab == null) return;
			var transform = h.grab.transform;
			var deltaTime = Time.deltaTime;
			if (!(!(deltaTime > 0))) {
				var position = transform.position;
				var local2 = (position.z - h.last.z) / deltaTime - h.velocity.z;
				var z = h.velocity.z;
				h.velocity.x = h.velocity.x + ((position.x - h.last.x) / deltaTime - h.velocity.x) * 0.35f;
				h.velocity.y = h.velocity.y + ((position.y - h.last.y) / deltaTime - h.velocity.y) * 0.35f;
				h.velocity.z = z + local2 * 0.35f;
			}
			var position2 = transform.position;
			h.last = position2;
			var num5 = GrahamVRPCInput.Grip(h.node);
			object[] array;
			float num;
			float num2;
			float num3;
			float num4;
			float local;
			if (h.ball != null) {
				if (!h.grab.isGrabbing) {
					if (!(num5 > 0.5f)) {
						var position3 = h.ball.position;
						var local3 = h.velocity.z * 1.5f;
						var local4 = h.velocity.x * 1.5f;
						var local5 = h.velocity.y * 1.5f;
						num4 = h.velocity.x * 1.5f;
						local = h.velocity.y * 1.5f;
						var num6 = h.velocity.x * 1.5f;
						var num7 = h.velocity.y * 1.5f;
						if (!(local3 * local3 + (num6 * num6 + num7 * num7) > 484f)) {
							num2 = local5;
							num = local4;
							num3 = local3;
						} else {
							var num8 = num6;
							var num9 = num7;
							num4 = num8 / Mathf.Sqrt(local3 * local3 + (num6 * num6 + num7 * num7)) * 22f;
							local = num9 / Mathf.Sqrt(local3 * local3 + (num6 * num6 + num7 * num7)) * 22f;
							num2 = num9 / Mathf.Sqrt(local3 * local3 + (num6 * num6 + num7 * num7)) * 22f;
							num = num8 / Mathf.Sqrt(local3 * local3 + (num6 * num6 + num7 * num7)) * 22f;
							num3 = local3 / Mathf.Sqrt(local3 * local3 + (num6 * num6 + num7 * num7)) * 22f;
						}
						Object.Destroy(h.ball.gameObject);
						h.ball = null;
						var me = GrahamVRSnowHands.Me;
						var local6 = thrown + 1;
						thrown = local6;
						fx.ThrowByHand(local6 % 1000 + me * 1000, position3, new Vector3(num, num2, num3), 0.055f, true);
						Send(new object[] { (byte)0, (byte)index, false });
						var array3 = new object[4];
						array3[0] = (object)(byte)1;
						var local7 = local6 % 1000 + me * 1000;
						array3[1] = (object)((int)(local6 % 1000 + me * 1000));
						array3[2] = (object)position3;
						array3[3] = (object)new Vector3(num, num2, num3);
						Send(array3);
						GrahamVRSnowHands.Buzz(h.node, 0.3f, 0.05f);
					}
				} else {
					Object.Destroy(h.ball.gameObject);
					h.ball = null;
					array = new object[] { (byte)0, (byte)index, false };
					Send(array);
				}
			} else if (!(!(num5 > 0.5f) || h.gripWas || h.grab.isGrabbing || !fx.TakeSnow(transform.position, 0.38f))) {
				h.ball = NewBall();
				GrahamVRSnowHands.Buzz(h.node, 0.4f, 0.06f);
				array = new object[] { (byte)0, (byte)index, true };
				Send(array);
			}
			if (h.ball == null) {
				h.gripWas = num5 > 0.5f;
				return;
			}
			h.ball.position = GrahamVRSnowHands.Palm(transform);
			h.gripWas = num5 > 0.5f;
		}

		private static void Buzz(XRNode node, float amp, float seconds)
		{
			// Rebuilt from native code (token 0x06001616, RVA 0x30DCA6C)
			var deviceAtXRNode = InputDevices.GetDeviceAtXRNode(node);
			if (!deviceAtXRNode.isValid) return;
			deviceAtXRNode.SendHapticImpulse(0, amp, seconds);
		}

		public void Landed(int id, Vector3 point, Vector3 normal, int actor)
		{
			// Rebuilt from native code (token 0x06001617, RVA 0x30DA9D0)
			var num = UnityEngine.Random.Range(1, 1000000);
			fx.Small(point, normal, actor, num);
			var array = new object[6];
			var obj = (object)(byte)2;
			array[0] = obj;
			var obj2 = (object)id;
			array[1] = obj2;
			var obj3 = (object)point;
			array[2] = obj3;
			var obj4 = (object)normal;
			array[3] = obj4;
			var obj5 = (object)actor;
			array[4] = obj5;
			var obj6 = (object)num;
			array[5] = obj6;
			Send(array);
		}

		public void OnEvent(EventData e)
		{
			// Rebuilt from native code (token 0x06001618, RVA 0x30DCAC8)
			if (e.Code != SnowEvent) return;
			if (!(e.CustomData is object[] data) || data.Length < 3) return;
			if (!(data[0] is byte kind)) return;
			try
			{
				switch (kind)
				{
				case KHold:
				{
					int key = ((byte)data[1] & 1) | (e.Sender << 1);
					if (others.TryGetValue(key, out Transform old))
					{
						UnityEngine.Object.Destroy(old.gameObject);
						others.Remove(key);
					}
					if ((bool)data[2])
					{
						others[key] = NewBall();
					}
					break;
				}
				case KThrow:
				{
					if (data.Length < 4) break;
					int id = (int)data[1];
					if (id / 1000 != e.Sender) break;
					fx.ThrowByHand(id, (Vector3)data[2], Vector3.ClampMagnitude((Vector3)data[3], 25f), Radius, false);
					break;
				}
				case KLand:
				{
					if (data.Length < 6) break;
					int id = (int)data[1];
					if (id / 1000 != e.Sender) break;
					fx.Take(null, id);
					fx.Small((Vector3)data[2], (Vector3)data[3], (int)data[4], (int)data[5]);
					if ((int)data[4] != Me) break;
					fx.Knock((Vector3)data[2], 1.6f, e.Sender);
					break;
				}
				}
			}
			catch (System.Exception ex)
			{
				Debug.LogException(ex);
			}
		}

		public GrahamVRSnowHands()
		{
			// Rebuilt from native code (token 0x06001619, RVA 0x30DD100)
			var handArray = new Hand[2];
			var hand = new Hand { node = XRNode.LeftHand };
			if (hand == null) {
				throw new System.ArrayTypeMismatchException();
			}
			handArray[0] = hand;
			var hand2 = new Hand { node = XRNode.RightHand };
			if (hand2 == null) {
				throw new System.ArrayTypeMismatchException();
			}
			handArray[1] = hand2;
			hands = handArray;
			others = new Dictionary<int, Transform>();
			stale = new List<int>();
		}
	}
}
