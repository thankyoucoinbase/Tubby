using System.Collections.Generic;
using ExitGames.Client.Photon;
using UnityEngine;

namespace Photon.Pun.Demo.Procedural
{
	public class Cluster : MonoBehaviourPunCallbacks
	{
		private string propertiesKey;

		private Dictionary<int, float> propertiesValue;

		public string ClusterPropKey
		{
			get
			{
				// Rebuilt from native code (token 0x06000248, RVA 0x577B8D8)
				return propertiesKey;
			}
		}

		public int ClusterId { get; set; }

		public Dictionary<int, GameObject> Blocks { get; private set; }

		public void Awake()
		{
			// Rebuilt from native code (token 0x0600024D, RVA 0x577B900)
			Blocks = new Dictionary<int, GameObject>();
			propertiesValue = new Dictionary<int, float>();
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x0600024E, RVA 0x577B9D0)
			var num = ClusterId;
			propertiesKey = "cl_" + num.ToString();
		}

		public void AddBlock(int blockId, GameObject block)
		{
			// Rebuilt from native code (token 0x0600024F, RVA 0x577BA50)
			Blocks.Add(blockId, block);
		}

		public void DestroyCluster(bool removeClusterFromRoomProperties = true)
		{
			// Rebuilt from native code (token 0x06000250, RVA 0x577BAB8)
			foreach (var current in Blocks.Values) {
				Object.Destroy(current);
			}
			Blocks.Clear();
			if (!PhotonNetwork.IsMasterClient) return;
			if (!removeClusterFromRoomProperties) return;
			RemoveClusterFromRoomProperties();
		}

		public void DecreaseBlockHeight(int blockId)
		{
			// Rebuilt from native code (token 0x06000251, RVA 0x577BD68)
			SetBlockHeightLocal(blockId, System.Math.Max(Blocks[blockId].transform.localScale.y + -1f, 0));
		}

		public void IncreaseBlockHeight(int blockId)
		{
			// Rebuilt from native code (token 0x06000252, RVA 0x577BF08)
			SetBlockHeightLocal(blockId, System.Math.Min(Blocks[blockId].transform.localScale.y + 1f, 8f));
		}

		public void SetBlockHeightRemote(int blockId, float height)
		{
			// Rebuilt from native code (token 0x06000253, RVA 0x577BF94)
			var gameObject = Blocks[blockId];
			var localScale = gameObject.transform.localScale;
			var localPosition = gameObject.transform.localPosition;
			gameObject.transform.localScale = new Vector3(localScale.x, height, localScale.z);
			gameObject.transform.localPosition = new Vector3(localPosition.x, height * 0.5f, localPosition.z);
		}

		private void SetBlockHeightLocal(int blockId, float height)
		{
			// Rebuilt from native code (token 0x06000254, RVA 0x577BDF4)
			var gameObject = Blocks[blockId];
			var localScale = gameObject.transform.localScale;
			var localPosition = gameObject.transform.localPosition;
			gameObject.transform.localScale = new Vector3(localScale.x, height, localScale.z);
			gameObject.transform.localPosition = new Vector3(localPosition.x, height * 0.5f, localPosition.z);
			UpdateRoomProperties(blockId, height);
		}

		private void UpdateRoomProperties(int blockId, float height)
		{
			// Rebuilt from native code (token 0x06000255, RVA 0x577C098)
			propertiesValue[blockId] = height;
			var hashtable = new Hashtable();
			hashtable.Add(propertiesKey, propertiesValue);
			PhotonNetwork.CurrentRoom.SetCustomProperties(hashtable, null, null);
		}

		private void RemoveClusterFromRoomProperties()
		{
			// Rebuilt from native code (token 0x06000256, RVA 0x577BCA0)
			var hashtable = new Hashtable();
			hashtable.Add(propertiesKey, null);
			PhotonNetwork.CurrentRoom.SetCustomProperties(hashtable, null, null);
		}

		public override void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
		{
			// Rebuilt from native code (token 0x06000257, RVA 0x577C198)
			if (!propertiesThatChanged.ContainsKey(propertiesKey)) return;
			if (propertiesThatChanged[propertiesKey] == null) {
				propertiesValue = new Dictionary<int, float>();
				return;
			}
			var dictionary = (Dictionary<int, float>)propertiesThatChanged[propertiesKey];
			if (dictionary == null) {
				propertiesValue = null;
			} else {
				propertiesValue = dictionary;
			}
			foreach (var current in propertiesValue) {
				SetBlockHeightRemote(current.Key, current.Value);
			}
		}
	}
}
