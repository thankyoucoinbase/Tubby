using ExitGames.Client.Photon;
using Photon.Realtime;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Procedural
{
	public class IngameControlPanel : MonoBehaviourPunCallbacks
	{
		private bool isSeedValid;

		private InputField seedInputField;

		private Dropdown worldSizeDropdown;

		private Dropdown clusterSizeDropdown;

		private Dropdown worldTypeDropdown;

		private Button generateWorldButton;

		public void Awake()
		{
			// Rebuilt from native code (token 0x06000259, RVA 0x577C418)
			isSeedValid = false;
			seedInputField = GetComponentInChildren<InputField>();
			seedInputField.characterLimit = 10;
			seedInputField.characterValidation = InputField.CharacterValidation.Integer;
			seedInputField.interactable = PhotonNetwork.PhotonServerSettings.StartInOfflineMode;
			seedInputField.onValueChange.AddListener(value => {
				int num = default;
				if (!System.Int32.TryParse(value, out num)) {
					isSeedValid = false;
					UnityEngine.Debug.LogError("Invalid Seed entered. Only numeric Seeds are allowed.");
					return;
				}
				isSeedValid = true;
				WorldGenerator.Instance.Seed = num;
			});
			var inputField = seedInputField;
			var num = UnityEngine.Random.Range(0, 0x100);
			inputField.text = num.ToString();
			worldSizeDropdown = GetComponentsInChildren<UnityEngine.UI.Dropdown>()[0];
			worldSizeDropdown.interactable = PhotonNetwork.PhotonServerSettings.StartInOfflineMode;
			var onValueChanged = worldSizeDropdown.onValueChanged;
			onValueChanged.AddListener(value => {
				int num = default;
				if (value > 1) {
					if (value == 2) {
						num = 64;
					} else {
						if (value != 3) return;
						num = 0x80;
					}
				} else if (value == 0) {
					num = 16;
				} else {
					if (value != 1) return;
					num = 32;
				}
				WorldGenerator.Instance.WorldSize = (WorldSize)num;
			});
			clusterSizeDropdown = GetComponentsInChildren<UnityEngine.UI.Dropdown>()[1];
			clusterSizeDropdown.interactable = PhotonNetwork.PhotonServerSettings.StartInOfflineMode;
			var onValueChanged2 = clusterSizeDropdown.onValueChanged;
			onValueChanged2.AddListener(value => {
				int num = default;
				if (value == 2) {
					num = 64;
				} else if (value == 1) {
					num = 16;
				} else {
					if (value != 0) return;
					num = 4;
				}
				WorldGenerator.Instance.ClusterSize = (ClusterSize)num;
			});
			worldTypeDropdown = GetComponentsInChildren<UnityEngine.UI.Dropdown>()[2];
			worldTypeDropdown.interactable = PhotonNetwork.PhotonServerSettings.StartInOfflineMode;
			var onValueChanged3 = worldTypeDropdown.onValueChanged;
			onValueChanged3.AddListener(value => {
				int num = default;
				if (value == 2) {
					num = 16;
				} else if (value == 1) {
					num = 8;
				} else {
					if (value != 0) return;
					num = 4;
				}
				WorldGenerator.Instance.WorldType = (WorldType)num;
			});
			generateWorldButton = GetComponentInChildren<UnityEngine.UI.Button>();
			generateWorldButton.interactable = PhotonNetwork.PhotonServerSettings.StartInOfflineMode;
			generateWorldButton.onClick.AddListener(() => {
				string text = default;
				if (!PhotonNetwork.InRoom) {
					text = "Client is not in a room.";
					UnityEngine.Debug.LogError(text); return;
				}
				if (!isSeedValid) {
					text = "Invalid Seed entered. Only numeric Seeds are allowed.";
					UnityEngine.Debug.LogError(text); return;
				}
				WorldGenerator.Instance.ConfirmAndUpdateProperties();
			});
		}

		public override void OnJoinedRoom()
		{
			// Rebuilt from native code (token 0x0600025A, RVA 0x577C9D8)
			seedInputField.interactable = PhotonNetwork.IsMasterClient;
			worldSizeDropdown.interactable = PhotonNetwork.IsMasterClient;
			clusterSizeDropdown.interactable = PhotonNetwork.IsMasterClient;
			worldTypeDropdown.interactable = PhotonNetwork.IsMasterClient;
			generateWorldButton.interactable = PhotonNetwork.IsMasterClient;
		}

		public override void OnMasterClientSwitched(Player newMasterClient)
		{
			// Rebuilt from native code (token 0x0600025B, RVA 0x577CAC8)
			seedInputField.interactable = newMasterClient.IsLocal;
			worldSizeDropdown.interactable = newMasterClient.IsLocal;
			clusterSizeDropdown.interactable = newMasterClient.IsLocal;
			worldTypeDropdown.interactable = newMasterClient.IsLocal;
			generateWorldButton.interactable = newMasterClient.IsLocal;
		}

		public override void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
		{
			// Rebuilt from native code (token 0x0600025C, RVA 0x577CB4C)
			if (!propertiesThatChanged.ContainsKey(WorldGenerator.Instance.SeedPropertiesKey)) return;
			if (!propertiesThatChanged.ContainsKey(WorldGenerator.Instance.WorldSizePropertiesKey)) return;
			if (!propertiesThatChanged.ContainsKey(WorldGenerator.Instance.ClusterSizePropertiesKey)) return;
			if (!propertiesThatChanged.ContainsKey(WorldGenerator.Instance.WorldTypePropertiesKey)) return;
			var num4 = (int)propertiesThatChanged[WorldGenerator.Instance.SeedPropertiesKey];
			seedInputField.text = num4.ToString();
			var obj = propertiesThatChanged[WorldGenerator.Instance.WorldSizePropertiesKey];
			int num;
			if (((WorldSize)obj) <= WorldSize.Small) {
				if (((WorldSize)obj) == WorldSize.Tiny) {
					num = 0;
					worldSizeDropdown.value = num;
				} else if (!(((WorldSize)obj) != WorldSize.Small)) {
					num = 1;
					worldSizeDropdown.value = num;
				}
			} else if (((WorldSize)obj) == WorldSize.Medium) {
				num = 2;
				worldSizeDropdown.value = num;
			} else if (!(((WorldSize)obj) != WorldSize.Large)) {
				num = 3;
				worldSizeDropdown.value = num;
			}
			var obj2 = propertiesThatChanged[WorldGenerator.Instance.ClusterSizePropertiesKey];
			int num2;
			if (((ClusterSize)obj2) == ClusterSize.Large) {
				num2 = 2;
				clusterSizeDropdown.value = num2;
			} else if (((ClusterSize)obj2) == ClusterSize.Medium) {
				num2 = 1;
				clusterSizeDropdown.value = num2;
			} else if (!(((ClusterSize)obj2) != ClusterSize.Small)) {
				num2 = 0;
				clusterSizeDropdown.value = num2;
			}
			var obj3 = propertiesThatChanged[WorldGenerator.Instance.WorldTypePropertiesKey];
			int num3;
			if (((WorldType)obj3) == WorldType.Mountain) {
				num3 = 2;
				worldTypeDropdown.value = num3;
				WorldGenerator.Instance.CreateWorld();
				return;
			}
			if (((WorldType)obj3) == WorldType.Standard) {
				num3 = 1;
				worldTypeDropdown.value = num3;
				WorldGenerator.Instance.CreateWorld();
				return;
			}
			if (((WorldType)obj3) != WorldType.Flat) {
				WorldGenerator.Instance.CreateWorld();
				return;
			}
			num3 = 0;
			worldTypeDropdown.value = num3;
			WorldGenerator.Instance.CreateWorld();
		}
	}
}
