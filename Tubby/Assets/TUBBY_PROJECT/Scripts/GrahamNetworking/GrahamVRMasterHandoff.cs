using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace GrahamVR.Networking
{
	public class GrahamVRMasterHandoff : MonoBehaviourPunCallbacks
	{
		private const float TakeOverAfter = 4f;

		private float masterAwaySince;

		private float nextCheck;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Boot()
		{
			// Rebuilt from native code (token 0x06000942, RVA 0x2FA8360)
			if (Object.FindAnyObjectByType<GrahamVRMasterHandoff>() == null) {
				var gameObject = new GameObject("[Graham Master Handoff]");
				Object.DontDestroyOnLoad(gameObject);
				gameObject.AddComponent<GrahamVRMasterHandoff>();
			}
		}

		private void OnApplicationPause(bool paused)
		{
			// Rebuilt from native code (token 0x06000943, RVA 0x2FA8464)
			if (!paused) return;
			GrahamVRMasterHandoff.GiveAway();
		}

		private static bool IsAway(Player p)
		{
			// Rebuilt from native code (token 0x06000944, RVA 0x2FA851C)
			return p != null && p.CustomProperties.TryGetValue("Away", out object away) && away is int state && state == 1;
		}

		private static Player Successor()
		{
			// Rebuilt from native code (token 0x06000945, RVA 0x2FA85D0)
			Photon.Realtime.Player player5;
			Photon.Realtime.Player player6;
			var playerListOthers = PhotonNetwork.PlayerListOthers;
			if (playerListOthers.Length < 1) {
				player5 = null;
				player6 = null;
				return (player5 == null ? player6 : player5);
			}
			Photon.Realtime.Player player7 = null;
			var local = 0;
			Photon.Realtime.Player player8 = null;
			var num = playerListOthers.Length & 0xFFFFFFFF;
			Photon.Realtime.Player player;
			Photon.Realtime.Player player2;
			Photon.Realtime.Player player3;
			Photon.Realtime.Player player4;
			while (true) {
				var player9 = playerListOthers[local];
				if (player9 == null) {
					player2 = player7;
					player3 = player8;
					player4 = player2;
				} else if (player9.IsInactive) {
					player2 = player7;
					player3 = player8;
					player4 = player2;
				} else {
					if (player7 != null && player9.ActorNumber >= player7.ActorNumber) {
						player = player7;
					} else {
						player = player9;
					}
					if (GrahamVRMasterHandoff.IsAway(player9)) {
						player2 = player;
						player3 = player8;
						player4 = player2;
					} else if (player8 == null) {
						player3 = player9;
						player4 = player;
					} else if (player9.ActorNumber < player8.ActorNumber) {
						player3 = player9;
						player4 = player;
					} else {
						player2 = player;
						player3 = player8;
						player4 = player2;
					}
				}
				if (local + 1 < (int)playerListOthers.Length) {
					player7 = player4;
					local++;
					player8 = player3;
					num = playerListOthers.Length;
					continue;
				}
				break;
			}
			player5 = player3;
			player6 = player4;
			return (player5 == null ? player6 : player5);
		}

		private static void GiveAway()
		{
			// Rebuilt from native code (token 0x06000946, RVA 0x2FA8470)
			if (!PhotonNetwork.InRoom) return;
			if (!PhotonNetwork.IsMasterClient) return;
			var player = GrahamVRMasterHandoff.Successor();
			if (player == null) return;
			PhotonNetwork.SetMasterClient(player);
			PhotonNetwork.SendAllOutgoingCommands();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000947, RVA 0x2FA86E0)
			if (Time.unscaledTime < nextCheck) return;
			nextCheck = Time.unscaledTime + 1f;
			if (PhotonNetwork.InRoom) {
				if (!PhotonNetwork.IsMasterClient) {
					var masterClient = PhotonNetwork.MasterClient;
					if (masterClient != null) {
						if (GrahamVRMasterHandoff.IsAway(masterClient)) {
							if (!(masterAwaySince < 0)) {
								if (Time.unscaledTime - masterAwaySince < 4f) {
									return;
								}
								if (GrahamVRAwayStatus.Current == GrahamVRAwayStatus.AwayState.InMenu) {
									return;
								}
								var playerListOthers = PhotonNetwork.PlayerListOthers;
								if (!(playerListOthers.Length < 1)) {
									var local = 0;
									var num = playerListOthers.Length & 0xFFFFFFFF;
									while (true) {
										var player = playerListOthers[local];
										if (!(player == null || player == masterClient || player.IsInactive)) {
											if (!GrahamVRMasterHandoff.IsAway(player)) {
												if (player.ActorNumber < PhotonNetwork.LocalPlayer.ActorNumber) {
													return;
												}
											}
										}
										if (local + 1 < (int)playerListOthers.Length) {
											local++;
											num = playerListOthers.Length;
											continue;
										}
										break;
									}
								}
								masterAwaySince = -1f;
								Debug.Log("[Graham Networking] The host is away: taking over the room.");
								PhotonNetwork.SetMasterClient(PhotonNetwork.LocalPlayer);
								return;
							}
							masterAwaySince = Time.unscaledTime;
							return;
						}
					}
				}
			}
			masterAwaySince = -1f;
		}

		public override void OnMasterClientSwitched(Player newMasterClient)
		{
			// Rebuilt from native code (token 0x06000948, RVA 0x2FA895C)
			masterAwaySince = -1f;
		}

		public GrahamVRMasterHandoff()
		{
			// Rebuilt from native code (token 0x06000949, RVA 0x2FA8968)
			masterAwaySince = -1f;
		}
	}
}
