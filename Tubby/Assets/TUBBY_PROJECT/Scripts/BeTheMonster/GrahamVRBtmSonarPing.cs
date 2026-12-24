using System.Collections.Generic;
using GrahamVR.Networking;
using Photon.Pun;
using TMPro;
using UnityEngine;

namespace GrahamVR.BTM
{
	public class GrahamVRBtmSonarPing : MonoBehaviour
	{
		private struct Piece
		{
			public Mesh mesh;

			public Matrix4x4 m;

			public int sub;

			public Color c;
		}

		private struct Job
		{
			public GameObject root;

			public Color c;

			public Vector3 offset;
		}

		[Header("Timing")]
		public float interval;

		public float survivorShowTime;

		public float monsterShowTime;

		[Header("Who gets it")]
		public bool survivorsGetPing;

		public bool monstersGetPing;

		public float monsterBlur;

		public bool monstersSeeGenerators;

		[Header("Look")]
		public Color teamColor;

		public Color enemyColor;

		public Color generatorColor;

		public Shader markerShader;

		private readonly List<Piece> pieces;

		private readonly List<Mesh> baked;

		private int lastPing;

		private float shownAt;

		private float showTime;

		private Material mat;

		private MaterialPropertyBlock block;

		private readonly Queue<Job> waiting;

		private readonly Stack<Mesh> spare;

		private const float BudgetMs = 2.5f;

		private const int MaxSpare = 96;

		public static GrahamVRBtmSonarPing Instance { get; private set; }

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000F05, RVA 0x302F850)
			GrahamVRBtmSonarPing.Instance = this;
			Shader shader;
			if (markerShader == null) {
				shader = Shader.Find("GrahamVR/BTM Sonar Marker");
			} else {
				shader = markerShader;
			}
			mat = new Material(shader) { name = "Sonar Overlay" };
			block = new MaterialPropertyBlock();
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000F06, RVA 0x302F9CC)
			Clear();
			while (spare.Count > 0) {
				var mesh = spare.Pop();
				if (mesh == null) {
					continue;
				}
				Object.Destroy(mesh);
			}
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000F07, RVA 0x302FD28)
			var rm = GrahamVRBtmRoundManager.Instance;
			if (rm != null && PhotonNetwork.InRoom) {
				if (rm.round.active) {
					double since = PhotonNetwork.Time - (rm.round.startTime + rm.round.prep);
					int n = since > 0 ? Mathf.FloorToInt((float)(since / Mathf.Max(interval, 5f))) : 0;
					if (lastPing < 0) {
						lastPing = n;
					} else if (n > lastPing) {
						lastPing = n;
						Ping();
					}
				} else {
					lastPing = -1;
				}
			}
			TakeSnapshots();
			Draw();
		}

		[ContextMenu("Test: ping now")]
		public void Ping()
		{
			// Rebuilt from native code (token 0x06000F08, RVA 0x302FF1C)
			var rm = GrahamVRBtmRoundManager.Instance;
			bool localIsMonster = rm != null && rm.LocalIsMonster;
			bool localIsSurvivor = rm != null && rm.LocalIsSurvivor;
			if (rm != null && PhotonNetwork.InRoom) {
				if (!localIsMonster && !localIsSurvivor) return;
				if (localIsMonster && !monstersGetPing) return;
				if (localIsSurvivor && !survivorsGetPing) return;
			}
			Clear();
			int[] survivors = rm != null ? rm.round.survivors : null;
			int[] monsters = rm != null ? rm.round.monsters : null;
			string map = rm != null ? rm.round.map : null;
			if (!localIsMonster || monstersSeeGenerators) {
				foreach (var gen in GrahamVRBtmGenerator.All) {
					if (gen == null || gen.Done) continue;
					if (!string.IsNullOrEmpty(map) && gen.mapId != map) continue;
					waiting.Enqueue(new Job { root = gen.gameObject, c = generatorColor });
				}
			}
			var manager = GrahamVRNetworkManager.Manager;
			if (manager == null) return;
			foreach (var player in manager.Players) {
				if (player == null || player.photonView == null || player.photonView.IsMine || player.photonView.Owner == null) continue;
				int actor = player.photonView.Owner.ActorNumber;
				bool isMonster = Contains(monsters, actor);
				bool isSurvivor = Contains(survivors, actor);
				if (!isMonster && !isSurvivor) continue;
				var offset = Vector3.zero;
				if (localIsMonster && isSurvivor && monsterBlur > 0) {
					var blur = Random.insideUnitCircle;
					offset = new Vector3(blur.x * monsterBlur, 0f, blur.y * monsterBlur);
				}
				bool sameTeam = localIsMonster ? isMonster : isSurvivor;
				waiting.Enqueue(new Job { root = player.gameObject, c = sameTeam ? teamColor : enemyColor, offset = offset });
			}
			showTime = localIsMonster ? monsterShowTime : survivorShowTime;
			shownAt = Time.time;
		}

		private void TakeSnapshots()
		{
			// Rebuilt from native code (token 0x06000F09, RVA 0x3030724)
			if (waiting.Count == 0) return;
			float start = Time.realtimeSinceStartup;
			do {
				var job = waiting.Dequeue();
				if (job.root != null && job.root.activeInHierarchy) {
					Snapshot(job.root, job.c, job.offset);
				}
			} while (waiting.Count > 0 && (Time.realtimeSinceStartup - start) * 1000f < BudgetMs);
		}

		private void Snapshot(GameObject root, Color c, Vector3 offset)
		{
			// Rebuilt from native code (token 0x06000F0A, RVA 0x3030D18)
			foreach (var r in root.GetComponentsInChildren<Renderer>()) {
				if (!r.enabled) continue;
				if (r.GetComponent<TMP_Text>() != null) continue;
				if (r.name.Contains("_LOD")) continue;
				Mesh mesh;
				Matrix4x4 m;
				if (r is SkinnedMeshRenderer skinned) {
					if (skinned.sharedMesh == null) continue;
					mesh = spare.Count > 0 ? spare.Pop() : new Mesh { name = "Sonar Bake" };
					skinned.BakeMesh(mesh, true);
					baked.Add(mesh);
					m = Matrix4x4.TRS(offset + r.transform.position, r.transform.rotation, Vector3.one);
				} else if (r is MeshRenderer) {
					var filter = r.GetComponent<MeshFilter>();
					if (filter == null || filter.sharedMesh == null) continue;
					mesh = filter.sharedMesh;
					m = Matrix4x4.Translate(offset) * r.transform.localToWorldMatrix;
				} else {
					continue;
				}
				for (int i = 0; i < mesh.subMeshCount; i++) {
					pieces.Add(new Piece { mesh = mesh, m = m, sub = i, c = c });
				}
			}
		}

		private void Draw()
		{
			// Rebuilt from native code (token 0x06000F0B, RVA 0x3030894)
			if (pieces.Count == 0) {
				if (waiting.Count == 0) return;
				if (Time.time - shownAt >= showTime) {
					Clear();
				}
				return;
			}
			float age = Time.time - shownAt;
			if (age >= showTime) {
				Clear();
				return;
			}
			float fade = Mathf.Clamp01(age / 0.08f) * Mathf.Clamp01((showTime - age) * 2f);
			float fill = Mathf.Lerp(0f, 0.45f, Mathf.Clamp01(1f - age / 0.4f));
			foreach (var piece in pieces) {
				if (piece.mesh == null) continue;
				block.SetColor("_Color", piece.c);
				block.SetFloat("_Fade", fade);
				block.SetFloat("_Fill", fill + 0.25f);
				Graphics.DrawMesh(piece.mesh, piece.m, mat, 0, null, piece.sub, block, false, false, false);
			}
		}

		private void Clear()
		{
			// Rebuilt from native code (token 0x06000F0C, RVA 0x302FAAC)
			pieces.Clear();
			waiting.Clear();
			foreach (var mesh in baked) {
				if (mesh == null) continue;
				if (spare.Count < MaxSpare) {
					spare.Push(mesh);
				} else {
					Destroy(mesh);
				}
			}
			baked.Clear();
		}

		private static bool Contains(int[] a, int x)
		{
			// Rebuilt from native code (token 0x06000F0D, RVA 0x3030CB0)
			return a != null && System.Array.IndexOf(a, x) >= 0;
		}

		public GrahamVRBtmSonarPing()
		{
			// Rebuilt from native code (token 0x06000F0E, RVA 0x30313C8)
			monsterShowTime = 2f;
			interval = 90f; survivorShowTime = 4f;
			survivorsGetPing = true; monstersGetPing = true;
			teamColor = new Color(0.2f, 1f, 0.35f, 1f);
			monsterBlur = 4f;
			enemyColor = new Color(1f, 0.15f, 0.1f, 1f);
			monstersSeeGenerators = true;
			generatorColor = new Color(1f, 0.85f, 0.1f, 1f);
			pieces = new List<Piece>();
			baked = new List<UnityEngine.Mesh>();
			lastPing = -1; shownAt = -100f;
			waiting = new Queue<Job>();
			spare = new Stack<UnityEngine.Mesh>();
		}
	}
}
