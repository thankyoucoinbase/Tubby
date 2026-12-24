using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace GrahamVR.Networking
{
	public class GrahamVRPlayerSpawner : MonoBehaviourPunCallbacks
	{
		public string PrefabLocation;

		public Transform PlayerParent;

		private GameObject playerInstance;

		public static GrahamVRPlayerSpawner Instance { get; private set; }

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000ABB, RVA 0x2FC2610)
			if (GrahamVRPlayerSpawner.Instance != null) {
				if (GrahamVRPlayerSpawner.Instance != this) {
					Destroy(this.gameObject); return;
				}
			}
			GrahamVRPlayerSpawner.Instance = this;
		}

		public override void OnJoinedRoom()
		{
			// Rebuilt from native code (token 0x06000ABC, RVA 0x2FC2770)
			SpawnPlayer();
		}

		public override void OnLeftRoom()
		{
			// Rebuilt from native code (token 0x06000ABD, RVA 0x2FC2AE8)
			DestroyPlayer();
		}

		public override void OnDisconnected(DisconnectCause cause)
		{
			// Rebuilt from native code (token 0x06000ABE, RVA 0x2FC2BC8)
			playerInstance = null;
		}

		private void SpawnPlayer()
		{
			// Rebuilt from native code (token 0x06000ABF, RVA 0x2FC2774)
			if (playerInstance != null) return;
			float z;
			float x;
			float y;
			if (GrahamVRNetworkManager.Manager == null || GrahamVRNetworkManager.Manager.Head == null) {
				z = Vector3.zero.z;
				x = Vector3.zero.x;
				y = Vector3.zero.y;
			} else {
				var position = GrahamVRNetworkManager.Manager.Head.position;
				z = position.z;
				x = position.x;
				y = position.y;
			}
			playerInstance = PhotonNetwork.Instantiate(PrefabLocation, new Vector3(x, y, z), Quaternion.identity, (byte)0, null);
			if (playerInstance == null) return;
			if (PlayerParent == null) return;
			playerInstance.transform.SetParent(PlayerParent, true);
		}

		public void DestroyPlayer()
		{
			// Rebuilt from native code (token 0x06000AC0, RVA 0x2FC2AEC)
			if (playerInstance != null) {
				if (!(!PhotonNetwork.InRoom || !playerInstance.activeSelf)) {
					PhotonNetwork.Destroy(playerInstance);
				}
			}
			playerInstance = null;
		}

		public GameObject GetPlayerInstance()
		{
			// Rebuilt from native code (token 0x06000AC1, RVA 0x2FC2BD4)
			return playerInstance;
		}

		public GrahamVRPlayerSpawner()
		{
			// Rebuilt from native code (token 0x06000AC2, RVA 0x2FC2BDC)
			PrefabLocation = "GrahamNetworking/NetworkTubby";
		}
	}
}
