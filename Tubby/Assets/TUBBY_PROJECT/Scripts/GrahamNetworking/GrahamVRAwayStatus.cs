using ExitGames.Client.Photon;
using GrahamVR.Company;
using Photon.Pun;
using UnityEngine;

namespace GrahamVR.Networking
{
	public class GrahamVRAwayStatus : MonoBehaviour
	{
		public enum AwayState
		{
			Here = 0,
			InMenu = 1,
			Idle = 2,
			GameMenu = 3
		}

		public float IdleSeconds;

		public float MoveThreshold;

		public float TurnThreshold;

		private bool focused;

		private bool paused;

		private float lastActive;

		private Vector3 lastPos;

		private Quaternion lastRot;

		private AwayState sent;

		public static AwayState Current { get; private set; }

		private void Start()
		{
			// Rebuilt from native code (token 0x0600089F, RVA 0x2F9C604)
			lastActive = Time.unscaledTime;
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			// Rebuilt from native code (token 0x060008A0, RVA 0x2F9C620)
			focused = hasFocus;
			Push();
		}

		private void OnApplicationPause(bool isPaused)
		{
			// Rebuilt from native code (token 0x060008A1, RVA 0x2F9C864)
			paused = isPaused;
			Push();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060008A2, RVA 0x2F9C86C)
			Transform head;
			if (GrahamVRNetworkManager.Manager == null) {
				head = null;
			} else {
				head = GrahamVRNetworkManager.Manager.Head;
			}
			if (head == null) {
				Push();
				return;
			}
			var position = head.position;
			float num;
			if (!(Mathf.Sqrt((position.z - lastPos.z) * (position.z - lastPos.z) + ((position.x - lastPos.x) * (position.x - lastPos.x) + (position.y - lastPos.y) * (position.y - lastPos.y))) > MoveThreshold)) {
				var rotation = head.rotation;
				if (System.Math.Min(Mathf.Abs(rotation.w * lastRot.w + (rotation.z * lastRot.z + (rotation.x * lastRot.x + rotation.y * lastRot.y))), 1f) > 0.999999f) {
					num = 0;
				} else {
					var num2 = Mathf.Acos(System.Math.Min(Mathf.Abs(rotation.w * lastRot.w + (rotation.z * lastRot.z + (rotation.x * lastRot.x + rotation.y * lastRot.y))), 1f));
					num = (num2 + num2) * 57.29578f;
				}
				if (!(num > TurnThreshold)) {
					Push();
					return;
				}
			}
			lastPos = head.position;
			lastRot = head.rotation;
			lastActive = Time.unscaledTime;
			Push();
		}

		private void Push()
		{
			// Rebuilt from native code (token 0x060008A3, RVA 0x2F9C628)
			AwayState state;
			if (!focused || paused) {
				state = AwayState.InMenu;
			} else {
				GrahamVRMenu menu = GrahamVRMenu.Instance;
				if (menu != null && menu.IsOpen) {
					state = AwayState.GameMenu;
				} else if (IdleSeconds > 0f && Time.unscaledTime - lastActive > IdleSeconds) {
					state = AwayState.Idle;
				} else {
					state = AwayState.Here;
				}
			}
			Current = state;
			if (state == sent) return;
			if (!PhotonNetwork.IsConnected || PhotonNetwork.LocalPlayer == null) return;
			sent = state;
			Hashtable properties = new Hashtable();
			properties["Away"] = (int)state;
			PhotonNetwork.LocalPlayer.SetCustomProperties(properties);
			PhotonNetwork.SendAllOutgoingCommands();
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060008A4, RVA 0x2F9CB04)
			sent = (AwayState)(-1);
		}

		public GrahamVRAwayStatus()
		{
			// Rebuilt from native code (token 0x060008A5, RVA 0x2F9CB10)
			TurnThreshold = 4f;
			focused = true;
			IdleSeconds = 90f; MoveThreshold = 0.03f;
			sent = (AwayState)(-1);
		}
	}
}
