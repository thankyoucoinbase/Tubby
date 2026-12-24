using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

namespace GrahamVR.Networking
{
	public class GrahamVRPlayerPool : MonoBehaviourPunCallbacks, IPunPrefabPool
	{
		public string[] PrefabIds;

		public int PreloadCount;

		private readonly Dictionary<string, Queue<GameObject>> pool;

		private readonly Dictionary<string, GameObject> prefabCache;

		private bool preloaded;

		private readonly HashSet<GameObject> waiting;

		public static GrahamVRPlayerPool Instance { get; private set; }

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000AB1, RVA 0x2FC1824)
			if (GrahamVRPlayerPool.Instance != null) {
				if (GrahamVRPlayerPool.Instance != this) {
					Destroy(this.gameObject); return;
				}
			}
			GrahamVRPlayerPool.Instance = this;
			PhotonNetwork.PrefabPool = this;
		}

		public override void OnJoinedRoom()
		{
			// Rebuilt from native code (token 0x06000AB2, RVA 0x2FC1B48)
			if (preloaded) return;
			preloaded = true;
			if (PrefabIds.Length < 1) return;
			var local = 0;
			var num = PrefabIds.Length & 0xFFFFFFFF;
			var array = PrefabIds;
			while (true) {
				var text = array[local];
				var queue = QueueFor(text);
				var local2 = local;
				var array2 = array;
				for (var count = queue.Count; count < PreloadCount; count++) {
					var gameObject = Create(text, Vector3.zero, Quaternion.identity);
					if (gameObject == null) {
						break;
					}
					queue.Enqueue(gameObject);
					waiting.Add(gameObject);
				}
				if (local2 + 1 < (int)array2.Length) {
					local = local2 + 1; num = array2.Length; array = array2;
					continue;
				}
				break;
			}
		}

		public GameObject Instantiate(string prefabId, Vector3 position, Quaternion rotation)
		{
			// Rebuilt from native code (token 0x06000AB3, RVA 0x2FC2188)
			if (IsPooled(prefabId)) {
				var queue = QueueFor(prefabId);
				if (!(queue.Count < 1)) {
					do {
						var gameObject = queue.Dequeue();
						if (!(gameObject == null)) {
							waiting.Remove(gameObject);
							if (!gameObject.activeSelf) {
								gameObject.transform.SetPositionAndRotation(position, rotation);
								return gameObject;
							}
						}
					} while (queue.Count > 0);
				}
			}
			return Create(prefabId, position, rotation);
		}

		public void Destroy(GameObject obj)
		{
			// Rebuilt from native code (token 0x06000AB4, RVA 0x2FC199C)
			if (obj != null) {
				obj.SetActive(false);
				var grahamVRPooledObject = obj.GetComponent<GrahamVRPooledObject>();
				if (!(grahamVRPooledObject == null)) {
					if (IsPooled(grahamVRPooledObject.PrefabId)) {
						if (!waiting.Add(obj)) {
							return;
						}
						obj.transform.SetParent(this.transform, false);
						QueueFor(grahamVRPooledObject.PrefabId).Enqueue(obj);
						return;
					}
				}
				Destroy(obj);
			}
		}

		private bool IsPooled(string id)
		{
			// Rebuilt from native code (token 0x06000AB5, RVA 0x2FC236C)
			bool num;
			if (PrefabIds == null) {
				num = false;
			} else {
				num = (int)System.Array.IndexOf<string>(PrefabIds, id) >= 0;
			}
			return num;
		}

		private Queue<GameObject> QueueFor(string id)
		{
			// Rebuilt from native code (token 0x06000AB6, RVA 0x2FC1D48)
			Queue<GameObject> queue = default;
			if (!pool.TryGetValue(id, out queue)) {
				var dictionary = pool;
				var queue2 = new Queue<GameObject>();
				queue = queue2;
				dictionary[id] = queue2;
			}
			return queue;
		}

		private GameObject Create(string prefabId, Vector3 position, Quaternion rotation)
		{
			// Rebuilt from native code (token 0x06000AB7, RVA 0x2FC1E2C)
			GameObject gameObject2;
			GameObject gameObject3 = default;
			if (!prefabCache.TryGetValue(prefabId, out gameObject3)) {
				var gameObject4 = UnityEngine.Resources.Load<GameObject>(prefabId);
				gameObject3 = gameObject4;
				if (gameObject4 != null) {
					prefabCache[prefabId] = gameObject4;
				} else {
					Debug.LogError("[Graham Networking] Can't find Resources/" + prefabId);
					gameObject2 = null;
					return gameObject2;
				}
			}
			var activeSelf = gameObject3.activeSelf;
			if (activeSelf) {
				gameObject3.SetActive(false);
			}
			GameObject gameObject;
			if (!IsPooled(prefabId)) {
				gameObject = Instantiate(gameObject3, position, rotation);
			} else {
				gameObject = Instantiate(gameObject3, position, rotation, this.transform);
			}
			if (activeSelf) {
				gameObject3.SetActive(true);
			}
			gameObject.name = gameObject3.name;
			var grahamVRPooledObject2 = gameObject.GetComponent<GrahamVRPooledObject>();
			GrahamVRPooledObject grahamVRPooledObject;
			if (grahamVRPooledObject2 != null) {
				grahamVRPooledObject = grahamVRPooledObject2;
			} else {
				grahamVRPooledObject = gameObject.AddComponent<GrahamVRPooledObject>();
			}
			grahamVRPooledObject.PrefabId = prefabId;
			gameObject2 = gameObject;
			return gameObject2;
		}

		public GrahamVRPlayerPool()
		{
			// Rebuilt from native code (token 0x06000AB8, RVA 0x2FC23CC)
			PrefabIds = new string[] { "GrahamNetworking/NetworkTubby" };
			PreloadCount = 4;
			pool = new Dictionary<string, Queue<GameObject>>();
			prefabCache = new Dictionary<string, GameObject>();
			waiting = new HashSet<GameObject>();
		}
	}
}
