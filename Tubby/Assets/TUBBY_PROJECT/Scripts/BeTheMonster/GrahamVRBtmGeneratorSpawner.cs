using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR.BTM
{
	public class GrahamVRBtmGeneratorSpawner : MonoBehaviour
	{
		public GameObject generatorPrefab;

		public int perMap;

		public float scale;

		private readonly List<GameObject> spawned;

		private double spawnedFor;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000D47, RVA 0x2FFF310)
			GrahamVRBtmRoundManager instance = GrahamVRBtmRoundManager.Instance;
			if (instance == null) {
				return;
			}
			if (instance.round.active) {
				if (instance.round.startTime != spawnedFor) {
					Spawn(instance.round);
				}
				return;
			}
			if (spawnedFor >= 0.0) {
				Clear();
			}
		}

		private void Spawn(BtmRound r)
		{
			// Rebuilt from native code (token 0x06000D48, RVA 0x2FFF418)
			Clear();
			spawnedFor = r.startTime;
			if (generatorPrefab == null || string.IsNullOrEmpty(r.map)) {
				return;
			}
			List<GrahamVRBtmGeneratorSpawn> points = new List<GrahamVRBtmGeneratorSpawn>();
			foreach (GrahamVRBtmGeneratorSpawn p in GrahamVRBtmGeneratorSpawn.All) {
				if (p != null && p.mapId == r.map) {
					points.Add(p);
				}
			}
			points.Sort((a, b) => string.CompareOrdinal(Path(a.transform), Path(b.transform)));
			System.Random random = new System.Random(r.map.GetHashCode() ^ r.startTime.GetHashCode());
			for (int i = points.Count - 1; i > 0; i--) {
				int j = random.Next(i + 1);
				GrahamVRBtmGeneratorSpawn tmp = points[i];
				points[i] = points[j];
				points[j] = tmp;
			}
			for (int i = 0; i < perMap && i < points.Count; i++) {
				Transform t = points[i].transform;
				GameObject go = Instantiate(generatorPrefab, t.position, t.rotation, t.parent);
				go.transform.localScale = Vector3.one * scale;
				go.name = "Generator " + (i + 1).ToString();
				GrahamVRBtmGenerator gen = go.GetComponent<GrahamVRBtmGenerator>();
				gen.mapId = r.map;
				gen.index = i;
				spawned.Add(go);
			}
		}

		private void Clear()
		{
			// Rebuilt from native code (token 0x06000D49, RVA 0x2FFFB68)
			foreach (var current in spawned) {
				if (current == null) {
					continue;
				}
				Object.Destroy(current);
			}
			var count = spawned.Count;
			spawned.Clear();
			if (!(count < 1)) {
			}
			spawnedFor = -1.0;
		}

		private static string Path(Transform t)
		{
			// Rebuilt from native code (token 0x06000D4A, RVA 0x2FFFD28)
			if (t.parent != null) {
				return GrahamVRBtmGeneratorSpawner.Path(t.parent) + "/" + t.name;
			}
			return t.name;
		}

		public GrahamVRBtmGeneratorSpawner()
		{
			// Rebuilt from native code (token 0x06000D4B, RVA 0x2FFFE00)
			perMap = 4; scale = 0.7f;
			spawned = new List<GameObject>();
			spawnedFor = -1.0;
		}
	}
}
