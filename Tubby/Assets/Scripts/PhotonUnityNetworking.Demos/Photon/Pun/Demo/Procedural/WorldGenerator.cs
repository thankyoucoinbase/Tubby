using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Photon.Pun.Demo.Procedural
{
	public class WorldGenerator : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CGenerateWorld_003Ed__31 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public WorldGenerator _003C_003E4__this;

			private Dictionary<int, GameObject>.ValueCollection.Enumerator _003C_003E7__wrap1;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CGenerateWorld_003Ed__31(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void _003C_003Em__Finally1()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		public readonly string SeedPropertiesKey;

		public readonly string WorldSizePropertiesKey;

		public readonly string ClusterSizePropertiesKey;

		public readonly string WorldTypePropertiesKey;

		private static WorldGenerator instance;

		private Dictionary<int, GameObject> clusterList;

		public Material[] WorldMaterials;

		public static WorldGenerator Instance
		{
			get
			{
				// Rebuilt from native code (token 0x06000268, RVA 0x577CE20)
				if (WorldGenerator.instance == null) {
					WorldGenerator.instance = UnityEngine.Object.FindFirstObjectByType<WorldGenerator>();
				}
				return WorldGenerator.instance;
			}
		}

		public int Seed { get; set; }

		public WorldSize WorldSize { get; set; }

		public ClusterSize ClusterSize { get; set; }

		public WorldType WorldType { get; set; }

		public void Awake()
		{
			// Rebuilt from native code (token 0x06000271, RVA 0x577DBAC)
			clusterList = new Dictionary<int, GameObject>();
			WorldType = Photon.Pun.Demo.Procedural.WorldType.Standard;
			WorldSize = Photon.Pun.Demo.Procedural.WorldSize.Tiny; ClusterSize = Photon.Pun.Demo.Procedural.ClusterSize.Small;
		}

		public void CreateWorld()
		{
			// Rebuilt from native code (token 0x06000272, RVA 0x577CEF4)
			StopAllCoroutines();
			DestroyWorld();
			StartCoroutine(GenerateWorld());
		}

		private void DestroyWorld()
		{
			// Rebuilt from native code (token 0x06000273, RVA 0x577DC40)
			var hashtable = new ExitGames.Client.Photon.Hashtable();
			foreach (var current in clusterList.Values) {
				var cluster = current.GetComponent<Cluster>();
				hashtable.Add(cluster.ClusterPropKey, null);
				cluster.DestroyCluster(false);
				UnityEngine.Object.Destroy(current);
			}
			PhotonNetwork.CurrentRoom.SetCustomProperties(hashtable, null, null);
			clusterList.Clear();
		}

		public void ConfirmAndUpdateProperties()
		{
			// Rebuilt from native code (token 0x06000274, RVA 0x577D0D0)
			if (!PhotonNetwork.IsMasterClient) return;
			var hashtable = new ExitGames.Client.Photon.Hashtable();
			hashtable.Add(SeedPropertiesKey, (object)Seed);
			hashtable.Add(WorldSizePropertiesKey, (object)(int)WorldSize);
			hashtable.Add(ClusterSizePropertiesKey, (object)(int)ClusterSize);
			hashtable.Add(WorldTypePropertiesKey, (object)(int)WorldType);
			PhotonNetwork.CurrentRoom.SetCustomProperties(hashtable, null, null);
		}

		public void DecreaseBlockHeight(int clusterId, int blockId)
		{
			// Rebuilt from native code (token 0x06000275, RVA 0x577D99C)
			var cluster = clusterList[clusterId].GetComponent<Cluster>();
			if (cluster == null) return;
			cluster.DecreaseBlockHeight(blockId);
		}

		public void IncreaseBlockHeight(int clusterId, int blockId)
		{
			// Rebuilt from native code (token 0x06000276, RVA 0x577DA80)
			var cluster = clusterList[clusterId].GetComponent<Cluster>();
			if (cluster == null) return;
			cluster.IncreaseBlockHeight(blockId);
		}

		[IteratorStateMachine(typeof(_003CGenerateWorld_003Ed__31))]
		private IEnumerator GenerateWorld()
		{
			return null;
		}

		public WorldGenerator()
		{
			// Rebuilt from native code (token 0x06000278, RVA 0x577DF80)
			SeedPropertiesKey = "Seed";
			WorldSizePropertiesKey = "WorldSize";
			ClusterSizePropertiesKey = "ClusterSize";
			WorldTypePropertiesKey = "WorldType";
		}
	}
}
