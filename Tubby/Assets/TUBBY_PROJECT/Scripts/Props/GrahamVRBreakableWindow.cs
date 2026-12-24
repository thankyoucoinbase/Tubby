using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR
{
	[DisallowMultipleComponent]
	public class GrahamVRBreakableWindow : MonoBehaviour, GrahamVRDamageable
	{
		public class PendingShatter
		{
			private readonly GrahamVRBreakableWindow w;

			private readonly List<List<Vector2>> cells;

			private readonly int[] order;

			private readonly Vector2 hit;

			private readonly Vector3 pushDir;

			private readonly float speed;

			private readonly float farthest;

			private readonly int seed;

			private readonly int budget;

			private readonly int staysCap;

			private int at;

			private int made;

			private int staysMade;

			private bool cancelled;

			public bool Finished
			{
				get
				{
					// Rebuilt from native code (token 0x060002B4, RVA 0x311D7F4)
					if (cancelled || at >= order.Length) {
						return true;
					}
					if (made >= budget) {
						return staysMade >= staysCap;
					}
					return false;
				}
			}

			public PendingShatter(GrahamVRBreakableWindow window, Vector2 p, Vector3 localDir, float hitSpeed, int breakSeed, int shardBudget)
			{
				// Rebuilt from native code (token 0x060002B5, RVA 0x311D850)
				w = window;
				hit = p;
				speed = hitSpeed;
				seed = breakSeed;
				budget = shardBudget;
				staysCap = shardBudget >= 100 ? int.MaxValue : Mathf.Clamp(shardBudget / 2, -2, 14) + 2;
				cells = Fracture(p, window.paneSize, new System.Random(breakSeed));
				order = new int[cells.Count];
				float[] distances = new float[cells.Count];
				for (int i = 0; i < cells.Count; i++) {
					order[i] = i;
					distances[i] = Vector2.Distance(PolyCentroid(cells[i]), p);
				}
				Array.Sort(distances, order);
				farthest = 0f;
				foreach (Vector2 corner in Corners(window.paneSize)) {
					farthest = Mathf.Max(farthest, Vector2.Distance(corner, p));
				}
				Vector3 dir = localDir.sqrMagnitude > 0.01f ? localDir.normalized : Vector3.forward;
				if (Mathf.Abs(dir.z) < 0.2f) {
					dir.z = Mathf.Sign(dir.z == 0f ? 1f : dir.z) * 0.2f;
				}
				pushDir = dir.normalized;
			}

			public void Cancel()
			{
				// Rebuilt from native code (token 0x060002B6, RVA 0x311DDE4)
				cancelled = true;
			}

			public void SpawnNext()
			{
				// Rebuilt from native code (token 0x060002B7, RVA 0x311DDF0)
				if (cancelled) {
					at = order.Length;
					return;
				}
				while (at < order.Length && (made < budget || staysMade < staysCap)) {
					int index = order[at++];
					List<Vector2> cell = cells[index];
					float area = PolyArea(cell);
					if (area < 0.00015f) continue;
					float t = Vector2.Distance(PolyCentroid(cell), hit) / Mathf.Max(farthest, 0.01f);
					bool edge = TouchesEdge(cell, w.paneSize);
					if (area < 0.18f && t > 0.35f && edge && Rand01(seed, index, 11) < w.edgeShardStayChance) {
						if (staysMade >= staysCap) continue;
						w.MakeShard(cell, index, 0, true);
						staysMade++;
						return;
					}
					if (made < budget) {
						GrahamVRGlassShard shard = w.MakeShard(cell, index, 0, false);
						made++;
						float push = Mathf.Lerp(speed * 0.9f, 0.25f, Mathf.Clamp01(t * 1.6f));
						Vector3 velocity = pushDir * push + new Vector3((Rand01(seed, index, 1) - 0.5f) * 0.8f, (Rand01(seed, index, 2) - 0.3f) * 0.6f, (Rand01(seed, index, 3) - 0.5f) * 0.5f);
						shard.Launch(w.transform.TransformDirection(velocity), new Vector3((Rand01(seed, index, 4) - 0.5f) * 8f, (Rand01(seed, index, 5) - 0.5f) * 8f, (Rand01(seed, index, 6) - 0.5f) * 8f));
						shard.lifetime = w.shardLifetime * (Rand01(seed, index, 7) * 0.4f + 0.8f);
						return;
					}
				}
			}
		}

		public const byte WindowEventCode = 153;

		private const int MaxImpacts = 8;

		[Header("Window")]
		public int windowId;

		public Vector2 paneSize;

		public float thickness;

		public MeshRenderer pane;

		[Header("VIP only")]
		public bool vipOnly;

		public Material shardMaterial;

		[Header("Strength")]
		public float health;

		public float minHitSpeed;

		public float damagePerSpeed;

		public float bodyMultiplier;

		public float crackDamage;

		public float gunDamageMultiplier;

		[Header("Respawn")]
		public float repairAfter;

		public float respawnDuration;

		[Header("Shards")]
		public float shardLifetime;

		[Range(0f, 1f)]
		public float edgeShardStayChance;

		public int shardLayer;

		public int shardsNear;

		public int shardsMid;

		public int shardsFar;

		private const int AllPieces = 1000;

		[Header("Sounds")]
		public AudioClip[] shatterSounds;

		public AudioClip[] shatterLayerSounds;

		public AudioClip[] crackSounds;

		public AudioClip[] knockSounds;

		public AudioClip[] shardLandSounds;

		public AudioClip[] shardBreakSounds;

		public AudioSource audioSource;

		private float maxHealth;

		private bool broken;

		private readonly Vector4[] impacts;

		private int impactCount;

		private MaterialPropertyBlock mpb;

		private BoxCollider box;

		private readonly Dictionary<Rigidbody, float> lastHitBy;

		private readonly Dictionary<int, GrahamVRGlassShard> shards;

		private static readonly List<Rigidbody> staleHits;

		private int shardSoundsLeft;

		private int brokenStamp;

		private bool hasStamp;

		private float brokenAtLocal;

		private float respawnT;

		private bool respawning;

		private float barrierCheck;

		private float hitMapCleaned;

		private PendingShatter pendingShatter;

		private static readonly Collider[] overlapBuffer;

		internal static readonly Dictionary<int, GrahamVRBreakableWindow> Registry;

		private static readonly int PaneSizeId;

		private static readonly int ImpactsId;

		private static readonly int ImpactCountId;

		private static readonly int RespawnId;

		private static readonly List<Vector3> vertBuf;

		private static readonly List<Vector3> normBuf;

		private static readonly List<Vector2> uvBuf;

		private static readonly List<Color> colBuf;

		private static readonly List<int> triBuf;

		internal string RoomKey
		{
			get
			{
				// Rebuilt from native code (token 0x06000288, RVA 0x31171DC)
				return "GW" + windowId.ToString();
			}
		}

		public bool IsBroken
		{
			get
			{
				// Rebuilt from native code (token 0x06000289, RVA 0x3117238)
				return broken;
			}
		}

		private Material ShardMaterial
		{
			get
			{
				// Rebuilt from native code (token 0x0600029D, RVA 0x3119A28)
				Material material;
				if (shardMaterial == null) {
					if (pane == null) {
						material = null;
						return material;
					}
					return pane.sharedMaterial;
				}
				material = shardMaterial;
				return material;
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600028A, RVA 0x3117240)
			maxHealth = health;
			box = GetComponent<BoxCollider>();
			if (audioSource == null) {
				audioSource = GetComponent<AudioSource>();
			}
			ApplyShaderState();
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x0600028B, RVA 0x31174C0)
			GrahamVRBreakableWindow.Registry[windowId] = this;
			if (!vipOnly) return;
			GrahamVRGlassDirector.Instance.StartTicking(this);
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x0600028C, RVA 0x3117594)
			GrahamVRBreakableWindow grahamVRBreakableWindow = default;
			if (GrahamVRBreakableWindow.Registry.TryGetValue(windowId, out grahamVRBreakableWindow)) {
				if (grahamVRBreakableWindow == this) {
					GrahamVRBreakableWindow.Registry.Remove(windowId);
				}
			}
			var instance = GrahamVRGlassDirector.Existing;
			if (instance == null) return;
			instance.StopTicking(this);
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x0600028D, RVA 0x3117744)
			if (!Photon.Pun.PhotonNetwork.InRoom) return;
			SyncFromRoom();
		}

		internal void SyncFromRoom()
		{
			// Rebuilt from native code (token 0x0600028E, RVA 0x31177B0)
			Photon.Realtime.Room room = Photon.Pun.PhotonNetwork.CurrentRoom;
			if (room == null || room.CustomProperties == null) return;
			if (!room.CustomProperties.TryGetValue(RoomKey, out object value) || !(value is int stamp)) return;
			int now = Photon.Pun.PhotonNetwork.ServerTimestamp;
			float age = (now - stamp) / 1000f;
			if (age < 0f) return;
			if (repairAfter > 0f && age >= repairAfter) return;
			if (broken) return;
			respawning = false;
			broken = true;
			if (pane != null) {
				pane.enabled = false;
			}
			UpdateBarrier();
			brokenStamp = stamp;
			hasStamp = true;
			brokenAtLocal = Time.time - age;
			GrahamVRGlassDirector.Instance.StartTicking(this);
		}

		private void UpdateBarrier()
		{
			// Rebuilt from native code (token 0x0600028F, RVA 0x3117990)
			if (box == null) return;
			bool flag;
			if (!broken) {
				flag = true;
			} else if (!vipOnly) {
				flag = false;
			} else {
				flag = !GrahamVR.Networking.GrahamVRPlayFab.IsVIP;
			}
			if (flag == box.enabled) return;
			box.enabled = flag;
		}

		internal void Tick(float dt)
		{
			// Rebuilt from native code (token 0x06000290, RVA 0x3117A88)
			if (!(!vipOnly || !(Time.time - barrierCheck > 0.25f))) {
				barrierCheck = Time.time;
				UpdateBarrier();
			}
			if (broken) {
				if (RepairDue()) {
					if (!LocalPlayerInOpening()) {
						Repair();
					}
				}
			}
			if (respawning) {
				var local = ((respawnT + dt / (respawnDuration < 0.05f ? 0.05f : respawnDuration)) > 1f ? 1f : respawnT + dt / (respawnDuration < 0.05f ? 0.05f : respawnDuration));
				respawnT = ((respawnT + dt / (respawnDuration < 0.05f ? 0.05f : respawnDuration)) > 1f ? 1f : respawnT + dt / (respawnDuration < 0.05f ? 0.05f : respawnDuration));
				if (!(!(local >= 1f))) {
					respawning = false;
				}
				ApplyShaderState();
			}
			if (!((lastHitBy.Count < 1) || !(Time.time - hitMapCleaned > 5f))) {
				hitMapCleaned = Time.time;
				CleanHitMap();
			}
			if (broken) return;
			if (respawning) return;
			if (!vipOnly) {
				GrahamVRGlassDirector.Instance.StopTicking(this);
			}
		}

		private void CleanHitMap()
		{
			// Rebuilt from native code (token 0x06000291, RVA 0x3118264)
			var count = GrahamVRBreakableWindow.staleHits.Count;
			GrahamVRBreakableWindow.staleHits.Clear();
			if (!(count < 1)) {
			}
			foreach (var current in lastHitBy) {
				var key = current.Key;
				var value2 = current.Value;
				if (key == null || !(!(Time.time - value2 > 5f))) {
					GrahamVRBreakableWindow.staleHits.Add(key);
				}
			}
			foreach (var current2 in GrahamVRBreakableWindow.staleHits) {
				lastHitBy.Remove(current2);
			}
			var count2 = GrahamVRBreakableWindow.staleHits.Count;
			GrahamVRBreakableWindow.staleHits.Clear();
			if (count2 < 1) return;
		}

		private bool RepairDue()
		{
			// Rebuilt from native code (token 0x06000292, RVA 0x3117C2C)
			float num;
			bool flag;
			if (repairAfter <= 0) {
				flag = false;
			} else {
				if (!hasStamp || !Photon.Pun.PhotonNetwork.InRoom) {
					num = Time.time - brokenAtLocal;
				} else {
					num = (float)(Photon.Pun.PhotonNetwork.ServerTimestamp - brokenStamp) / 1000f;
				}
				flag = num >= repairAfter;
			}
			return flag;
		}

		private bool LocalPlayerInOpening()
		{
			// Rebuilt from native code (token 0x06000293, RVA 0x3117CF4)
			bool flag;
			var rotation = this.transform.rotation;
			var num = Physics.OverlapBoxNonAlloc(this.transform.position, new Vector3(paneSize.x * 0.5f, paneSize.y * 0.5f, 0.25f), GrahamVRBreakableWindow.overlapBuffer, rotation, -1, QueryTriggerInteraction.Ignore);
			if (num < 1) {
				flag = false;
			} else {
				var local = 0;
				var local2 = true;
				while (true) {
					var attachedRigidbody = GrahamVRBreakableWindow.overlapBuffer[local].attachedRigidbody;
					if (attachedRigidbody != null) {
						if (attachedRigidbody.GetComponentInParent<GrahamVRPhysicsRig>() != null) {
							flag = local2;
							break;
						}
					}
					if (num != local + 1) {
						local2 = local + 1 < num;
						local++;
						continue;
					}
					flag = local + 1 < num;
					break;
				}
			}
			return flag;
		}

		private void OnValidate()
		{
			// Rebuilt from native code (token 0x06000294, RVA 0x3118690)
			if (pane == null) return;
			ApplyShaderState();
		}

		private void OnCollisionEnter(Collision c)
		{
			// Rebuilt from native code (token 0x06000295, RVA 0x3118708)
			var num2 = 0f;
			if (broken) return;
			var rigidbody = c.rigidbody;
			if (rigidbody == null) return;
			if (rigidbody.isKinematic) return;
			if (lastHitBy.TryGetValue(rigidbody, out num2)) {
				if (Time.time - num2 < 0.2f) return;
			}
			var contact = c.GetContact(0);
			var relativeVelocity = c.relativeVelocity;
			var normal = contact.normal;
			if (Mathf.Abs(relativeVelocity.z * normal.z + (relativeVelocity.x * normal.x + relativeVelocity.y * normal.y)) < 0.5f) return;
			lastHitBy[rigidbody] = Time.time;
			float num;
			if (rigidbody.GetComponentInParent<GrahamVRPhysicsRig>() == null) {
				var mass = rigidbody.mass;
				num = (Mathf.Sqrt(mass / 1.25f) < 0.4f ? 0.4f : (Mathf.Sqrt(mass / 1.25f) > 3f ? 3f : Mathf.Sqrt(mass / 1.25f)));
			} else if (rigidbody.name.ToLowerInvariant().Contains("hand")) {
				num = 1f;
			} else {
				num = bodyMultiplier;
			}
			var relativeVelocity2 = c.relativeVelocity;
			var local = damagePerSpeed * (Mathf.Abs(relativeVelocity.z * normal.z + (relativeVelocity.x * normal.x + relativeVelocity.y * normal.y)) - minHitSpeed < 0 ? 0 : Mathf.Abs(relativeVelocity.z * normal.z + (relativeVelocity.x * normal.x + relativeVelocity.y * normal.y)) - minHitSpeed);
			float x;
			float y;
			float z;
			if (!(Mathf.Sqrt(relativeVelocity2.z * relativeVelocity2.z + (relativeVelocity2.x * relativeVelocity2.x + relativeVelocity2.y * relativeVelocity2.y)) > 1e-05f)) {
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			} else {
				x = relativeVelocity2.x / Mathf.Sqrt(relativeVelocity2.z * relativeVelocity2.z + (relativeVelocity2.x * relativeVelocity2.x + relativeVelocity2.y * relativeVelocity2.y));
				y = relativeVelocity2.y / Mathf.Sqrt(relativeVelocity2.z * relativeVelocity2.z + (relativeVelocity2.x * relativeVelocity2.x + relativeVelocity2.y * relativeVelocity2.y));
				z = relativeVelocity2.z / Mathf.Sqrt(relativeVelocity2.z * relativeVelocity2.z + (relativeVelocity2.x * relativeVelocity2.x + relativeVelocity2.y * relativeVelocity2.y));
			}
			var point = contact.point;
			var worldCenterOfMass = rigidbody.worldCenterOfMass;
			var local2 = -(y * (point.y - worldCenterOfMass.y)) - x * (point.x - worldCenterOfMass.x) - z * (point.z - worldCenterOfMass.z);
			Hit(contact.point, num * local, new Vector3((local2 < 0 ? x : -x), (local2 < 0 ? y : -y), (local2 < 0 ? z : -z)), Mathf.Abs(relativeVelocity.z * normal.z + (relativeVelocity.x * normal.x + relativeVelocity.y * normal.y)));
		}

		public void TakeDamage(float amount, Vector3 point)
		{
			// Rebuilt from native code (token 0x06000296, RVA 0x3118E00)
			if (amount <= 0) return;
			if (broken) return;
			var num = gunDamageMultiplier;
			var main = Camera.main;
			float x;
			float y;
			float z;
			float z_2;
			if (main == null) {
				var forward = this.transform.forward;
				x = forward.x;
				y = forward.y;
				z = forward.z;
				z_2 = forward.z;
			} else {
				var position = main.transform.position;
				x = point.x - position.x;
				y = point.y - position.y;
				z = point.z - position.z;
				z_2 = position.z;
			}
			float x_2;
			float y_2;
			float z_3;
			if (!(Mathf.Sqrt(z * z + (x * x + y * y)) > 1e-05f)) {
				x_2 = Vector3.zero.x;
				y_2 = Vector3.zero.y;
				z_3 = Vector3.zero.z;
			} else {
				x_2 = x / Mathf.Sqrt(z * z + (x * x + y * y));
				y_2 = y / Mathf.Sqrt(z * z + (x * x + y * y));
				z_3 = z / Mathf.Sqrt(z * z + (x * x + y * y));
			}
			Hit(point, num * amount, new Vector3(x_2, y_2, z_3), ((num * amount * 0.15f) < 3f ? 3f : (num * amount * 0.15f > 12f ? 12f : num * amount * 0.15f)));
		}

		public void Hit(Vector3 worldPoint, float damage, Vector3 worldDir, float speed)
		{
			// Rebuilt from native code (token 0x06000297, RVA 0x3118B10)
			int serverTimestamp;
			if (!broken) {
				if (vipOnly) {
					if (!GrahamVR.Networking.GrahamVRPlayFab.IsVIP) {
						var audioClipArray = knockSounds;
						var num = UnityEngine.Random.Range(0.85f, 1.05f);
						PlayOneOf(audioClipArray, ((speed * 0.2f + 0.25f) < 0 ? 0 : (speed * 0.2f + 0.25f > 1f ? 1f : speed * 0.2f + 0.25f)), num);
						return;
					}
				}
				var vector3 = this.transform.InverseTransformPoint(worldPoint);
				var vector32 = this.transform.InverseTransformDirection(worldDir);
				var num2 = UnityEngine.Random.Range(1, 100000);
				var inRoom = Photon.Pun.PhotonNetwork.InRoom;
				var local = health - damage;
				if (!inRoom) {
					serverTimestamp = 0;
				} else {
					serverTimestamp = Photon.Pun.PhotonNetwork.ServerTimestamp;
				}
				ApplyHit(vector3, damage, vector32, speed, num2, (local <= 0), serverTimestamp, inRoom);
				if (!inRoom) {
					return;
				}
				var instance = GrahamVRGlassDirector.Instance;
				instance.SendHit(windowId, vector3, damage, vector32, speed, num2, (local <= 0), serverTimestamp);
				if (!(local <= 0)) {
					return;
				}
				instance.SetRoomProperty(this.RoomKey, serverTimestamp);
			}
		}

		internal void ApplyHit(Vector2 p, float damage, Vector3 localDir, float speed, int seed, bool breaks, int stamp, bool stamped)
		{
			// Rebuilt from native code (token 0x06000298, RVA 0x3119130)
			if (broken) {
				if (RepairDue()) {
					Repair();
				}
				if (broken) {
					return;
				}
			}
			float local;
			float num;
			UnityEngine.AudioClip[] audioClipArray;
			if (!breaks) {
				health = (health - damage < 1f ? 1f : health - damage);
				if (crackDamage <= damage) {
					AddImpact(new Vector2((paneSize.x * -0.5f > p.x ? paneSize.x * -0.5f : (p.x > (paneSize.x * 0.5f) ? paneSize.x * 0.5f : p.x)), (paneSize.y * -0.5f > p.y ? paneSize.y * -0.5f : (p.y > (paneSize.y * 0.5f) ? paneSize.y * 0.5f : p.y))), damage, seed);
					PlayOneOf(crackSounds, ((damage / 60f + 0.45f) < 0 ? 0 : (damage / 60f + 0.45f > 1f ? 1f : damage / 60f + 0.45f)), UnityEngine.Random.Range(0.92f, 1.08f));
					if (!(health < maxHealth * 0.4f)) {
						return;
					}
					var audioClipArray2 = knockSounds;
					var num2 = UnityEngine.Random.Range(0.7f, 0.8f);
					local = 0.35f;
					num = num2;
					audioClipArray = audioClipArray2;
				} else {
					var audioClipArray3 = knockSounds;
					var num3 = UnityEngine.Random.Range(0.9f, 1.12f);
					local = ((speed * 0.2f + 0.25f) < 0 ? 0 : (speed * 0.2f + 0.25f > 1f ? 1f : speed * 0.2f + 0.25f));
					num = num3;
					audioClipArray = audioClipArray3;
				}
				PlayOneOf(audioClipArray, local, num);
				return;
			}
			brokenStamp = stamp;
			hasStamp = stamped;
			var local2 = (paneSize.x * -0.5f > p.x ? paneSize.x * -0.5f : (p.x > (paneSize.x * 0.5f) ? paneSize.x * 0.5f : p.x));
			var local3 = (paneSize.y * -0.5f > p.y ? paneSize.y * -0.5f : (p.y > (paneSize.y * 0.5f) ? paneSize.y * 0.5f : p.y));
			brokenAtLocal = Time.time;
			Shatter(new Vector2(local2, local3), localDir, System.Math.Max(speed, 2f), seed);
		}

		private void AddImpact(Vector2 p, float damage, int seed)
		{
			// Rebuilt from native code (token 0x06000299, RVA 0x31197A4)
			Vector2 uv = new Vector2(p.x + paneSize.x * 0.5f, p.y + paneSize.y * 0.5f);
			float maxRadius = Mathf.Max(paneSize.x, paneSize.y) * 0.9f;
			float radius = Mathf.Clamp(damage * 0.011f + 0.12f, 0.1f, maxRadius);
			for (int i = 0; i < impactCount; i++) {
				if (Vector2.Distance(impacts[i], uv) < 0.08f) {
					impacts[i].z = Mathf.Min(maxRadius, radius * 0.6f + impacts[i].z);
					ApplyShaderState();
					return;
				}
			}
			int slot;
			if (impactCount < MaxImpacts) {
				slot = impactCount++;
			} else {
				slot = 0;
				for (int i = 1; i < MaxImpacts; i++) {
					if (impacts[i].z < impacts[slot].z) {
						slot = i;
					}
				}
			}
			impacts[slot] = new Vector4(uv.x, uv.y, radius, seed % 997 * 0.731f);
			ApplyShaderState();
		}

		private void ApplyShaderState()
		{
			// Rebuilt from native code (token 0x0600029A, RVA 0x3117320)
			if (pane != null) {
				if (mpb == null) {
					mpb = new MaterialPropertyBlock();
				}
				pane.GetPropertyBlock(mpb);
				mpb.SetVector(GrahamVRBreakableWindow.PaneSizeId, new Vector4(paneSize.x, paneSize.y, 0, 0));
				mpb.SetVectorArray(GrahamVRBreakableWindow.ImpactsId, impacts);
				mpb.SetFloat(GrahamVRBreakableWindow.ImpactCountId, (float)impactCount);
				mpb.SetFloat(GrahamVRBreakableWindow.RespawnId, respawnT);
				pane.SetPropertyBlock(mpb);
			}
		}

		private void Shatter(Vector2 p, Vector3 localDir, float speed, int seed)
		{
			// Rebuilt from native code (token 0x0600029B, RVA 0x31193B4)
			broken = true;
			respawning = false;
			if (pane == null) {
				UpdateBarrier();
			} else {
				pane.enabled = false;
				UpdateBarrier();
			}
			var instance = GrahamVRGlassDirector.Instance;
			instance.StartTicking(this);
			if (!instance.WantShatterSound()) {
				shardSoundsLeft = 7;
			} else {
				PlayOneOf(shatterSounds, 1f, UnityEngine.Random.Range(0.94f, 1.04f));
				PlayOneOf(shatterLayerSounds, 0.55f, UnityEngine.Random.Range(0.9f, 1.05f));
				shardSoundsLeft = 7;
			}
			var vector3 = GrahamVRGlassDirector.ListenerPosition();
			var position = this.transform.position;
			var local2 = (vector3.z - position.z) * (vector3.z - position.z) + ((vector3.x - position.x) * (vector3.x - position.x) + (vector3.y - position.y) * (vector3.y - position.y));
			int num;
			if (!(Mathf.Sqrt(local2) < 10f)) {
				if (!(Mathf.Sqrt(local2) < 22f)) {
					num = shardsFar;
				} else {
					num = shardsMid;
				}
			} else {
				num = shardsNear;
			}
			var local3 = (num > 0 ? num : 1000);
			var num3 = instance.BreakBudgetScale();
			var num4 = (double)(num3 * (float)local3);
			var num5 = System.Math.Truncate(num4);
			var num6 = num4 - System.Math.Truncate(num4);
			double local;
			double num2;
			if (num3 * (float)local3 >= 0) {
				if (num6 != 0.5) {
					num2 = System.Math.Floor((double)(num3 * (float)local3) + 0.5);
					var liveShards = instance.LiveShards;
					pendingShatter = new PendingShatter(this, p, localDir, speed, seed, System.Math.Max((int)((num2 == double.PositiveInfinity ? -0x80000000 : (int)num2) < 360 - liveShards ? (num2 == double.PositiveInfinity ? -0x80000000 : (int)num2) : 360 - liveShards), 0));
					instance.Enqueue(pendingShatter);
					return;
				}
				local = 1.0;
				num2 = (((long)num5 & 1) == 0 ? num5 : num5 + local);
				var liveShards2 = instance.LiveShards;
				pendingShatter = new PendingShatter(this, p, localDir, speed, seed, System.Math.Max((int)((num2 == double.PositiveInfinity ? -0x80000000 : (int)num2) < 360 - liveShards2 ? (num2 == double.PositiveInfinity ? -0x80000000 : (int)num2) : 360 - liveShards2), 0));
				instance.Enqueue(pendingShatter);
				return;
			}
			if (num6 != -0.5) {
				num2 = System.Math.Ceiling((double)(num3 * (float)local3) + -0.5);
				var liveShards3 = instance.LiveShards;
				pendingShatter = new PendingShatter(this, p, localDir, speed, seed, System.Math.Max((int)((num2 == double.PositiveInfinity ? -0x80000000 : (int)num2) < 360 - liveShards3 ? (num2 == double.PositiveInfinity ? -0x80000000 : (int)num2) : 360 - liveShards3), 0));
				instance.Enqueue(pendingShatter);
				return;
			}
			local = -1.0;
			num2 = (((long)num5 & 1) == 0 ? num5 : num5 + local);
			var liveShards4 = instance.LiveShards;
			pendingShatter = new PendingShatter(this, p, localDir, speed, seed, System.Math.Max((int)((num2 == double.PositiveInfinity ? -0x80000000 : (int)num2) < 360 - liveShards4 ? (num2 == double.PositiveInfinity ? -0x80000000 : (int)num2) : 360 - liveShards4), 0));
			instance.Enqueue(pendingShatter);
		}

		public void Repair()
		{
			// Rebuilt from native code (token 0x0600029C, RVA 0x3117F54)
			if (pendingShatter != null) {
				pendingShatter.Cancel();
				pendingShatter = null;
			}
			foreach (var current in shards) {
				var value2 = current.Value;
				if (value2 == null) {
					continue;
				}
				value2.owner = null;
				value2.Recycle();
			}
			shards.Clear();
			broken = false;
			impactCount = 0;
			health = maxHealth;
			for (int local = 0; local < 8; local++) {
				impacts[local] = Vector4.zero;
			}
			if (pane != null) {
				pane.enabled = true;
			}
			if (box != null) {
				box.enabled = true;
			}
			respawning = respawnDuration > 0;
			respawnT = (respawnDuration > 0 ? 0 : 1f);
			ApplyShaderState();
		}

		internal GrahamVRGlassShard MakeShard(List<Vector2> poly, int index, int generation, bool stays)
		{
			// Rebuilt from native code (token 0x0600029E, RVA 0x3119AE4)
			var instance = GrahamVRGlassDirector.Instance;
			var grahamVRGlassShard = instance.RentShard();
			var vector2 = GrahamVRBreakableWindow.PolyCentroid(poly);
			if (!stays) {
				grahamVRGlassShard.transform.SetParent(null, false);
				grahamVRGlassShard.transform.SetPositionAndRotation(this.transform.TransformPoint(new Vector3(vector2.x, vector2.y, 0)), this.transform.rotation);
			} else {
				grahamVRGlassShard.transform.SetParent(this.transform, false);
				grahamVRGlassShard.transform.localPosition = new Vector3(vector2.x, vector2.y, 0);
				grahamVRGlassShard.transform.localRotation = Quaternion.identity;
			}
			grahamVRGlassShard.Setup(this, poly, vector2, index, generation, stays, this.ShardMaterial, thickness);
			grahamVRGlassShard.lifetime = shardLifetime;
			shards[index] = grahamVRGlassShard;
			if (!stays) {
				instance.Track(grahamVRGlassShard);
			}
			return grahamVRGlassShard;
		}

		internal void SpawnChildShard(List<Vector2> poly, GrahamVRGlassShard parent, int index, int generation, System.Random rng)
		{
			// Rebuilt from native code (token 0x0600029F, RVA 0x3119F4C)
			var instance = GrahamVRGlassDirector.Instance;
			if (instance.LiveShards > 0x167) return;
			var grahamVRGlassShard = instance.RentShard();
			var vector2 = GrahamVRBreakableWindow.PolyCentroid(poly);
			var x_2 = parent.Origin.x;
			var y_3 = parent.Origin.y;
			grahamVRGlassShard.transform.SetParent(null, false);
			grahamVRGlassShard.transform.SetPositionAndRotation(parent.transform.TransformPoint(new Vector3(vector2.x - x_2, vector2.y - y_3, 0)), parent.transform.rotation);
			grahamVRGlassShard.Setup(this, poly, vector2, index, generation, false, this.ShardMaterial, thickness);
			grahamVRGlassShard.lifetime = shardLifetime * 0.7f;
			shards[index] = grahamVRGlassShard;
			instance.Track(grahamVRGlassShard);
			var position = grahamVRGlassShard.transform.position;
			var position2 = parent.transform.position;
			var local = (position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y));
			float y;
			float x;
			float y_2;
			float z;
			if (!(local < 1e-04f)) {
				if (!(Mathf.Sqrt(local) > 1e-05f)) {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					y_2 = Vector3.zero.y;
					z = Vector3.zero.z;
				} else {
					x = (position.x - position2.x) / Mathf.Sqrt(local);
					y = (position.y - position2.y) / Mathf.Sqrt(local);
					y_2 = Mathf.Sqrt(local);
					z = (position.z - position2.z) / Mathf.Sqrt(local);
				}
			} else {
				var onUnitSphere = UnityEngine.Random.onUnitSphere;
				x = onUnitSphere.x;
				y = onUnitSphere.y;
				y_2 = onUnitSphere.x;
				z = onUnitSphere.z;
			}
			var num = rng.NextDouble();
			var onUnitSphere2 = UnityEngine.Random.onUnitSphere;
			grahamVRGlassShard.Launch(new Vector3(x * ((float)num * 1.2f + 0.8f) + Vector3.up.x * 0.9f, y * ((float)num * 1.2f + 0.8f) + Vector3.up.y * 0.9f, z * ((float)num * 1.2f + 0.8f) + Vector3.up.z * 0.9f), new Vector3(onUnitSphere2.x * 9f, onUnitSphere2.y * 9f, onUnitSphere2.z * 9f));
		}

		internal void ForgetShard(GrahamVRGlassShard s)
		{
			// Rebuilt from native code (token 0x060002A0, RVA 0x311A3B4)
			if (s == null) return;
			GrahamVRGlassShard grahamVRGlassShard = default;
			if (!shards.TryGetValue(s.shardIndex, out grahamVRGlassShard)) return;
			if (grahamVRGlassShard != s) return;
			shards.Remove(s.shardIndex);
		}

		internal void ShardBroke(Vector3 at, bool splits, int generation)
		{
			// Rebuilt from native code (token 0x060002A1, RVA 0x311A4B0)
			UnityEngine.AudioClip[] audioClipArray;
			if (shardBreakSounds != null && shardBreakSounds.Length != 0) {
				audioClipArray = shardBreakSounds;
			} else {
				var audioClipArray2 = crackSounds;
				if (audioClipArray2 == null) return;
				audioClipArray = audioClipArray2;
			}
			if (audioClipArray.Length == 0) return;
			var audioClip = audioClipArray[(int)UnityEngine.Random.Range(0, audioClipArray.Length)];
			var num = UnityEngine.Random.Range((float)generation * 0.12f + 0.95f, (float)generation * 0.12f + 1.12f);
			GrahamVRGlassDirector.Instance.PlayAt(audioClip, at, (splits ? 0.35f : 0.22f), num, audioSource);
		}

		internal void ReportShardBreak(int shardIndex, int seed)
		{
			// Rebuilt from native code (token 0x060002A2, RVA 0x311A600)
			if (!Photon.Pun.PhotonNetwork.InRoom) return;
			GrahamVRGlassDirector.Instance.SendShardBreak(windowId, shardIndex, seed);
		}

		internal void ApplyShardBreak(int shardIndex, int seed)
		{
			// Rebuilt from native code (token 0x060002A3, RVA 0x311A6C0)
			GrahamVRGlassShard grahamVRGlassShard = default;
			if (!shards.TryGetValue(shardIndex, out grahamVRGlassShard)) return;
			if (grahamVRGlassShard == null) return;
			grahamVRGlassShard.Break(seed);
		}

		internal void ShardLanded(Vector3 pos, float speed)
		{
			// Rebuilt from native code (token 0x060002A4, RVA 0x311A784)
			if (shardSoundsLeft < 1) return;
			var audioClipArray = shardLandSounds;
			if (audioClipArray == null) return;
			if (audioClipArray.Length == 0) return;
			shardSoundsLeft = shardSoundsLeft - 1;
			var audioClip = audioClipArray[(int)UnityEngine.Random.Range(0, audioClipArray.Length)];
			GrahamVRGlassDirector.Instance.PlayAt(audioClip, pos, ((speed * 0.08f + 0.15f) < 0 ? 0 : (speed * 0.08f + 0.15f > 1f ? 1f : speed * 0.08f + 0.15f)), UnityEngine.Random.Range(0.95f, 1.25f), audioSource);
		}

		private void PlayOneOf(AudioClip[] clips, float volume, float pitch)
		{
			// Rebuilt from native code (token 0x060002A5, RVA 0x311900C)
			if (clips == null) return;
			if (clips.Length == 0) return;
			var audioClip = clips[(int)UnityEngine.Random.Range(0, clips.Length)];
			if (audioClip != null) {
				GrahamVRGlassDirector.Instance.PlayAt(audioClip, this.transform.position, volume, pitch, audioSource);
			}
		}

		private static float Rand01(int seed, int index, int salt)
		{
			// Rebuilt from native code (token 0x060002A6, RVA 0x311A8C8)
			return (float)(uint)(((((index * 0x127409F ^ seed * 0x466F45D) ^ salt * 0x4F9FFB7) ^ (int)((uint)((index * 0x127409F ^ seed * 0x466F45D) ^ salt * 0x4F9FFB7) >> 13)) * 0x5BD1E995 & 0xFFFFFF) ^ (int)((uint)((((index * 0x127409F ^ seed * 0x466F45D) ^ salt * 0x4F9FFB7) ^ (int)((uint)((index * 0x127409F ^ seed * 0x466F45D) ^ salt * 0x4F9FFB7) >> 13)) * 0x5BD1E995) >> 15)) / 16777216f;
		}

		private static Vector2[] Corners(Vector2 size)
		{
			// Rebuilt from native code (token 0x060002A7, RVA 0x311A914)
			var vector2Array = new Vector2[4];
			vector2Array[0].x = -(size.x * 0.5f); vector2Array[0].y = -(size.y * 0.5f);
			vector2Array[1].x = size.x * 0.5f; vector2Array[1].y = -(size.y * 0.5f);
			vector2Array[2].x = size.x * 0.5f; vector2Array[2].y = size.y * 0.5f;
			vector2Array[3].x = -(size.x * 0.5f); vector2Array[3].y = size.y * 0.5f;
			return vector2Array;
		}

		private static List<List<Vector2>> Fracture(Vector2 hit, Vector2 size, System.Random rng)
		{
			// Rebuilt from native code (token 0x060002A8, RVA 0x311A9BC)
			Vector2 c = new Vector2(Mathf.Clamp(hit.x, 0.02f - size.x * 0.5f, size.x * 0.5f - 0.02f), Mathf.Clamp(hit.y, 0.02f - size.y * 0.5f, size.y * 0.5f - 0.02f));
			float reach = 0f;
			foreach (Vector2 corner in Corners(size)) {
				reach = Mathf.Max(reach, Vector2.Distance(corner, c));
			}
			int spokes = rng.Next(5) + 10;
			float spin = (float)rng.NextDouble() * Mathf.PI * 2f;
			Vector2[] dirs = new Vector2[spokes];
			float step = Mathf.PI * 2f / spokes;
			for (int i = 0; i < spokes; i++) {
				float angle = spin + step * i + step * ((float)rng.NextDouble() - 0.5f) * 0.6f;
				dirs[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
			}
			List<float> rings = new List<float>();
			rings.Add(0f);
			float ring = (float)rng.NextDouble() * 0.04f + 0.05f;
			while (ring < reach + 0.1f) {
				rings.Add(ring);
				ring *= (float)rng.NextDouble() * 0.45f + 1.55f;
			}
			rings.Add((reach + 0.1f) * 1.6f);
			int ringCount = rings.Count;
			float[,] radii = new float[spokes, ringCount];
			for (int i = 0; i < spokes; i++) {
				for (int j = 0; j < ringCount; j++) {
					radii[i, j] = j == 0 || j == ringCount - 1 ? rings[j] : rings[j] * ((float)rng.NextDouble() * 0.3f + 0.85f);
				}
			}
			List<List<Vector2>> cells = new List<List<Vector2>>();
			for (int i = 0; i < spokes; i++) {
				int next = i + 1 == spokes ? 0 : i + 1;
				for (int j = 0; j < ringCount - 1; j++) {
					List<Vector2> cell = new List<Vector2>();
					float last;
					if (j == 0) {
						cell.Add(c);
						cell.Add(c + dirs[i] * radii[i, 1]);
						last = radii[next, 1];
					} else {
						cell.Add(c + dirs[i] * radii[i, j]);
						cell.Add(c + dirs[i] * radii[i, j + 1]);
						cell.Add(c + dirs[next] * radii[next, j + 1]);
						last = radii[next, j];
					}
					cell.Add(c + dirs[next] * last);
					List<Vector2> clipped = ClipToRect(cell, new Vector2(-size.x * 0.5f, -size.y * 0.5f), new Vector2(size.x * 0.5f, size.y * 0.5f));
					if (clipped.Count >= 3) {
						cells.Add(clipped);
					}
				}
			}
			return cells;
		}

		private static List<Vector2> ClipToRect(List<Vector2> poly, Vector2 min, Vector2 max)
		{
			// Rebuilt from native code (token 0x060002A9, RVA 0x311B490)
			return GrahamVRBreakableWindow.ClipEdge(GrahamVRBreakableWindow.ClipEdge(GrahamVRBreakableWindow.ClipEdge(GrahamVRBreakableWindow.ClipEdge(poly, v => v.x - min.x, (a, b) => GrahamVRBreakableWindow.Lerp(a, b, (min.x - a.x) / (b.x - a.x))), v => max.x - v.x, (a, b) => GrahamVRBreakableWindow.Lerp(a, b, (max.x - a.x) / (b.x - a.x))), v => v.y - min.y, (a, b) => GrahamVRBreakableWindow.Lerp(a, b, (min.y - a.y) / (b.y - a.y))), v => max.y - v.y, (a, b) => GrahamVRBreakableWindow.Lerp(a, b, (max.y - a.y) / (b.y - a.y)));
		}

		private static Vector2 Lerp(Vector2 a, Vector2 b, float t)
		{
			// Rebuilt from native code (token 0x060002AA, RVA 0x311B9B8)
			return new Vector2(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t);
		}

		private static List<Vector2> ClipEdge(List<Vector2> poly, Func<Vector2, float> inside, Func<Vector2, Vector2, Vector2> cross)
		{
			// Rebuilt from native code (token 0x060002AB, RVA 0x311B754)
			List<Vector2> result = new List<Vector2>();
			for (int i = 0; i < poly.Count; i++) {
				Vector2 a = poly[i];
				Vector2 b = poly[(i + 1) % poly.Count];
				float da = inside(a);
				float db = inside(b);
				bool aInside = da >= 0f;
				if (aInside) {
					result.Add(a);
				}
				if (aInside != db >= 0f) {
					result.Add(cross(a, b));
				}
			}
			return result;
		}

		public static List<Vector2> HalfPlane(List<Vector2> poly, Vector2 point, Vector2 normal)
		{
			// Rebuilt from native code (token 0x060002AC, RVA 0x311B9D4)
			return GrahamVRBreakableWindow.ClipEdge(poly, v => (v.x - point.x) * normal.x + (v.y - point.y) * normal.y, (a, b) => {
				float local = default;
				var local2 = (Mathf.Abs((a.x - point.x) * normal.x + (a.y - point.y) * normal.y) > Mathf.Abs((b.x - point.x) * normal.x + (b.y - point.y) * normal.y) ? Mathf.Abs((a.x - point.x) * normal.x + (a.y - point.y) * normal.y) : Mathf.Abs((b.x - point.x) * normal.x + (b.y - point.y) * normal.y)) * 1e-06f;
				if (Mathf.Abs((b.x - point.x) * normal.x + (b.y - point.y) * normal.y - ((a.x - point.x) * normal.x + (a.y - point.y) * normal.y)) < (local2 > (Mathf.Epsilon * 8f) ? local2 : Mathf.Epsilon * 8f)) {
					local = 0.5f;
				} else {
					local = ((a.x - point.x) * normal.x + (a.y - point.y) * normal.y) / ((a.x - point.x) * normal.x + (a.y - point.y) * normal.y - ((b.x - point.x) * normal.x + (b.y - point.y) * normal.y));
				}
				return GrahamVRBreakableWindow.Lerp(a, b, local);
			});
		}

		public static float PolyArea(List<Vector2> p)
		{
			// Rebuilt from native code (token 0x060002AD, RVA 0x311BB24)
			float num;
			Vector2 vector2;
			Vector2 vector22;
			if (p.Count < 1) {
				num = 0;
			} else {
				float num2 = 0f;
				var local = 0;
				while (true) {
					vector2 = p[local];
					vector22 = p[local + 1 - (local + 1) / p.Count * p.Count];
					if (local + 1 < p.Count) {
						num2 += (vector2.x * vector22.y - vector2.y * vector22.x);
						local++;
						continue;
					}
					break;
				}
				num = num2 + (vector2.x * vector22.y - vector2.y * vector22.x);
			}
			return Mathf.Abs(num) * 0.5f;
		}

		public static Vector2 PolyCentroid(List<Vector2> p)
		{
			// Rebuilt from native code (token 0x060002AE, RVA 0x3119DC4)
			Vector2 sum = Vector2.zero;
			foreach (Vector2 v in p) {
				sum += v;
			}
			return sum / Mathf.Max(p.Count, 1);
		}

		private static bool TouchesEdge(List<Vector2> p, Vector2 size)
		{
			// Rebuilt from native code (token 0x060002AF, RVA 0x311BBF8)
			foreach (Vector2 v in p) {
				if (Mathf.Abs(Mathf.Abs(v.x) - size.x * 0.5f) < 0.01f || Mathf.Abs(Mathf.Abs(v.y) - size.y * 0.5f) < 0.01f) {
					return true;
				}
			}
			return false;
		}

		public static Mesh BuildPrism(List<Vector2> poly, Vector2 origin, Vector2 paneSize, float thick)
		{
			// Rebuilt from native code (token 0x060002B0, RVA 0x311BD64)
			var mesh = new UnityEngine.Mesh { name = "Glass Piece" };
			GrahamVRBreakableWindow.BuildPrismInto(mesh, poly, origin, paneSize, thick);
			return mesh;
		}

		public static void BuildPrismInto(Mesh m, List<Vector2> poly, Vector2 origin, Vector2 paneSize, float thick)
		{
			// Rebuilt from native code (token 0x060002B1, RVA 0x311BE58)
			float signedArea = 0f;
			for (int i = 0; i < poly.Count; i++) {
				Vector2 a = poly[i];
				Vector2 b = poly[(i + 1) % poly.Count];
				signedArea += a.x * b.y - a.y * b.x;
			}
			List<Vector2> ring = poly;
			if (signedArea < 0f) {
				ring = new List<Vector2>(poly);
				ring.Reverse();
			}
			vertBuf.Clear();
			normBuf.Clear();
			uvBuf.Clear();
			colBuf.Clear();
			triBuf.Clear();
			Vector2 center = PolyCentroid(ring);
			Func<Vector2, Vector2> uv = v => new Vector2((v.x + paneSize.x * 0.5f) / paneSize.x, (v.y + paneSize.y * 0.5f) / paneSize.y);
			for (int side = 0; side < 2; side++) {
				Vector3 normal = side == 0 ? Vector3.back : Vector3.forward;
				int start = vertBuf.Count;
				vertBuf.Add(new Vector3(center.x - origin.x, center.y - origin.y, side == 0 ? -thick * 0.5f : thick * 0.5f));
				normBuf.Add(normal);
				uvBuf.Add(uv(center));
				colBuf.Add(new Color(0f, 0f, 0f, 1f));
				float z = side == 0 ? -thick * 0.5f : thick * 0.5f;
				foreach (Vector2 v in ring) {
					vertBuf.Add(new Vector3(v.x - origin.x, v.y - origin.y, z));
					normBuf.Add(normal);
					uvBuf.Add(uv(v));
					colBuf.Add(new Color(0f, 0f, 0f, 1f));
				}
				for (int i = 1; i <= ring.Count; i++) {
					int next = i % ring.Count + (start + 1);
					if (side == 0) {
						triBuf.Add(start);
						triBuf.Add(next);
						triBuf.Add(start + i);
					} else {
						triBuf.Add(start);
						triBuf.Add(start + i);
						triBuf.Add(next);
					}
				}
			}
			for (int i = 0; i < ring.Count; i++) {
				Vector2 a = ring[i];
				Vector2 b = ring[(i + 1) % ring.Count];
				Vector2 edge = (b - a).normalized;
				int start = vertBuf.Count;
				vertBuf.Add(new Vector3(a.x - origin.x, a.y - origin.y, -thick * 0.5f));
				vertBuf.Add(new Vector3(b.x - origin.x, b.y - origin.y, -thick * 0.5f));
				vertBuf.Add(new Vector3(b.x - origin.x, b.y - origin.y, thick * 0.5f));
				vertBuf.Add(new Vector3(a.x - origin.x, a.y - origin.y, thick * 0.5f));
				for (int k = 0; k < 4; k++) {
					normBuf.Add(new Vector3(edge.y, -edge.x, 0f));
					colBuf.Add(new Color(1f, 0f, 0f, 1f));
				}
				uvBuf.Add(uv(a));
				uvBuf.Add(uv(b));
				uvBuf.Add(uv(b));
				uvBuf.Add(uv(a));
				triBuf.Add(start);
				triBuf.Add(start + 2);
				triBuf.Add(start + 1);
				triBuf.Add(start);
				triBuf.Add(start + 3);
				triBuf.Add(start + 2);
			}
			m.Clear(false);
			m.SetVertices(vertBuf);
			m.SetNormals(normBuf);
			m.SetUVs(0, uvBuf);
			m.SetColors(colBuf);
			m.SetTriangles(triBuf, 0, true);
			m.RecalculateBounds();
		}

		public GrahamVRBreakableWindow()
		{
			// Rebuilt from native code (token 0x060002B2, RVA 0x311D338)
			health = 100f; minHitSpeed = 1.4f; damagePerSpeed = 13f; bodyMultiplier = 2.6f;
			crackDamage = 7f; gunDamageMultiplier = 8f; repairAfter = 60f; respawnDuration = 2.5f;
			thickness = 0.008f;
			shardLayer = 9;
			shardLifetime = 7f; edgeShardStayChance = 0.55f;
			paneSize = new Vector2(2f, 2f);
			shardsFar = 24;
			impacts = new Vector4[8];
			lastHitBy = new Dictionary<Rigidbody, float>();
			shards = new Dictionary<int, GrahamVRGlassShard>();
			respawnT = 1f;
		}

		static GrahamVRBreakableWindow()
		{
			// Rebuilt from native code (token 0x060002B3, RVA 0x311D494)
			GrahamVRBreakableWindow.staleHits = new List<Rigidbody>();
			GrahamVRBreakableWindow.overlapBuffer = new Collider[16];
			GrahamVRBreakableWindow.Registry = new Dictionary<int, GrahamVRBreakableWindow>();
			GrahamVRBreakableWindow.PaneSizeId = Shader.PropertyToID("_PaneSize");
			GrahamVRBreakableWindow.ImpactsId = Shader.PropertyToID("_Impacts");
			GrahamVRBreakableWindow.ImpactCountId = Shader.PropertyToID("_ImpactCount");
			GrahamVRBreakableWindow.RespawnId = Shader.PropertyToID("_Respawn");
			GrahamVRBreakableWindow.vertBuf = new List<Vector3>();
			GrahamVRBreakableWindow.normBuf = new List<Vector3>();
			GrahamVRBreakableWindow.uvBuf = new List<Vector2>();
			GrahamVRBreakableWindow.colBuf = new List<Color>();
			GrahamVRBreakableWindow.triBuf = new List<int>();
		}
	}
}
