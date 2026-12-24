using System.Collections.Generic;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace GrahamVR
{
	[DefaultExecutionOrder(-50)]
	public class GrahamVRGlassDirector : MonoBehaviourPunCallbacks, IOnEventCallback
	{
		public const int ShardsPerFrame = 10;

		public const int MaxLiveShards = 360;

		public const int MaxShattersPerFrame = 3;

		private static GrahamVRGlassDirector instance;

		private static bool quitting;

		private readonly List<GrahamVRBreakableWindow> ticking;

		private readonly Queue<GrahamVRBreakableWindow.PendingShatter> pending;

		private readonly List<GrahamVRGlassShard> live;

		private readonly Stack<GrahamVRGlassShard> pool;

		private readonly Stack<AudioSource> audioPool;

		private readonly List<AudioSource> playing;

		private int shattersThisFrame;

		private int breaksThisFrame;

		private static readonly List<int> hitInts;

		private static readonly List<float> hitFloats;

		private static readonly List<int> shardInts;

		private static Hashtable roomProps;

		public static GrahamVRGlassDirector Instance
		{
			get
			{
				// Rebuilt from native code (token 0x060002C6, RVA 0x311E76C)
				if (GrahamVRGlassDirector.instance == null) {
					if (!GrahamVRGlassDirector.quitting) {
						GrahamVRGlassDirector.instance = new GameObject("Glass Director") { hideFlags = HideFlags.DontSave }.AddComponent<GrahamVRGlassDirector>();
					}
				}
				return GrahamVRGlassDirector.instance;
			}
		}

		public static GrahamVRGlassDirector Existing
		{
			get
			{
				// Rebuilt from native code (token 0x060002C7, RVA 0x311E8EC)
				return GrahamVRGlassDirector.instance;
			}
		}

		public int LiveShards
		{
			get
			{
				// Rebuilt from native code (token 0x060002CE, RVA 0x311EE4C)
				return live.Count;
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			// Rebuilt from native code (token 0x060002C8, RVA 0x311E944)
			GrahamVRGlassDirector.instance = null;
			GrahamVRGlassDirector.quitting = false;
			GrahamVRGlassDirector.hitInts.Clear();
			GrahamVRGlassDirector.hitFloats.Clear();
			GrahamVRGlassDirector.roomProps = null;
			GrahamVRGlassDirector.shardInts.Clear();
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x060002C9, RVA 0x311EA18)
			if (GrahamVRGlassDirector.instance != null) {
				if (GrahamVRGlassDirector.instance != this) {
					Destroy(this.gameObject); return;
				}
			}
			GrahamVRGlassDirector.instance = this;
		}

		private void OnApplicationQuit()
		{
			// Rebuilt from native code (token 0x060002CA, RVA 0x311EB60)
			GrahamVRGlassDirector.quitting = true;
		}

		public static Vector3 ListenerPosition()
		{
			// Rebuilt from native code (token 0x060002CB, RVA 0x311EBBC)
			UnityEngine.Behaviour behaviour;
			float x;
			float y;
			float z;
			var main = Camera.main;
			if (main != null) {
				behaviour = main;
			} else {
				var audioListener = Object.FindAnyObjectByType<AudioListener>();
				if (audioListener == null) {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					z = Vector3.zero.z;
					return new Vector3(x, y, z);
				}
				behaviour = audioListener;
			}
			var position = behaviour.transform.position;
			x = position.x;
			y = position.y;
			z = position.z;
			return new Vector3(x, y, z);
		}

		public void StartTicking(GrahamVRBreakableWindow w)
		{
			// Rebuilt from native code (token 0x060002CC, RVA 0x311ECC8)
			if (w == null) return;
			if (!ticking.Contains(w)) {
				ticking.Add(w);
			}
		}

		public void StopTicking(GrahamVRBreakableWindow w)
		{
			// Rebuilt from native code (token 0x060002CD, RVA 0x311EDF4)
			ticking.Remove(w);
		}

		public void Enqueue(GrahamVRBreakableWindow.PendingShatter p)
		{
			// Rebuilt from native code (token 0x060002CF, RVA 0x311EE94)
			if (p == null) return;
			pending.Enqueue(p);
		}

		public void Track(GrahamVRGlassShard s)
		{
			// Rebuilt from native code (token 0x060002D0, RVA 0x311EEFC)
			int num;
			if (s != null) {
				live.Add(s);
				var local = 0;
				var local2 = live.Count - 360;
				while (!(local >= live.Count || local2 <= 0)) {
					var grahamVRGlassShard = live[local];
					if (grahamVRGlassShard == null) {
						num = local2;
					} else if (grahamVRGlassShard.Retiring) {
						num = local2;
					} else {
						grahamVRGlassShard.retiring = true;
						grahamVRGlassShard.retireT = 0f;
						num = local2 - 1;
					}
					local++;
					local2 = num;
				}
			}
		}

		public void Untrack(GrahamVRGlassShard s)
		{
			// Rebuilt from native code (token 0x060002D1, RVA 0x311F0B4)
			live.Remove(s);
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060002D2, RVA 0x311F10C)
			var list = ticking;
			shattersThisFrame = 0;
			breaksThisFrame = 0;
			if (!(list.Count < 1)) {
				var count = list.Count;
				do {
					var grahamVRBreakableWindow = ticking[count - 1];
					if (grahamVRBreakableWindow != null) {
						grahamVRBreakableWindow.Tick(Time.deltaTime);
					} else {
						ticking.RemoveAt(count - 1);
					}
					count--;
				} while (count > 0);
			}
			var local = 10;
			while (pending.Count > 0) {
				var pendingShatter = pending.Peek();
				if (!pendingShatter.Finished) {
					pendingShatter.SpawnNext();
					if ((ulong)local >= (ulong)2) {
						local--;
						continue;
					}
					break;
				}
				pending.Dequeue();
			}
			if (live.Count < 1) return;
			var count2 = live.Count;
			do {
				if (live[count2 - 1] == null) {
					live.RemoveAt(count2 - 1);
				}
				count2--;
			} while (count2 > 0);
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x060002D3, RVA 0x311F364)
			FlushNetwork();
		}

		public GrahamVRGlassShard RentShard()
		{
			// Rebuilt from native code (token 0x060002D4, RVA 0x311F804)
			while (pool.Count > 0) {
				var grahamVRGlassShard = pool.Pop();
				if (grahamVRGlassShard == null) {
					continue;
				}
				grahamVRGlassShard.gameObject.SetActive(true);
				return grahamVRGlassShard;
			}
			return GrahamVRGlassShard.CreatePooled();
		}

		public void ReturnShard(GrahamVRGlassShard s)
		{
			// Rebuilt from native code (token 0x060002D5, RVA 0x311FCE0)
			if (s != null) {
				Untrack(s);
				if (GrahamVRGlassDirector.quitting || pool.Count >= 0x141) {
					Destroy(s.gameObject);
					return;
				}
				s.transform.SetParent(this.transform, false);
				s.gameObject.SetActive(false);
				pool.Push(s);
			}
		}

		public bool WantShatterSound()
		{
			// Rebuilt from native code (token 0x060002D6, RVA 0x311FE7C)
			int num;
			if (shattersThisFrame > 2) {
				num = shattersThisFrame;
			} else {
				var num2 = shattersThisFrame;
				shattersThisFrame = shattersThisFrame + 1;
				num = num2;
			}
			return num < 3;
		}

		public float BreakBudgetScale()
		{
			// Rebuilt from native code (token 0x060002D7, RVA 0x311FE9C)
			var num = (float)breaksThisFrame;
			breaksThisFrame = breaksThisFrame + 1;
			return 1f / (num * 0.6f + 1f);
		}

		public void PlayAt(AudioClip clip, Vector3 pos, float volume, float pitch, AudioSource template)
		{
			// Rebuilt from native code (token 0x060002D8, RVA 0x311FEC8)
			AudioSource audioSource;
			AudioRolloffMode rolloffMode;
			if (clip != null) {
				AudioSource audioSource2 = null;
				while (audioPool.Count >= 1) {
					if (audioSource2 != null) {
						break;
					}
					audioSource2 = audioPool.Pop();
				}
				if (audioSource2 != null) {
					audioSource = audioSource2;
				} else {
					var gameObject = new GameObject("Glass Sound") { hideFlags = HideFlags.DontSave };
					gameObject.transform.SetParent(this.transform, false);
					var audioSource3 = gameObject.AddComponent<AudioSource>();
					audioSource3.playOnAwake = false;
					audioSource = audioSource3;
				}
				audioSource.transform.SetParent(null, false);
				audioSource.transform.position = pos;
				if (template == null) {
					audioSource.minDistance = 1.5f;
					audioSource.maxDistance = 35f;
					rolloffMode = 0;
				} else {
					audioSource.outputAudioMixerGroup = template.outputAudioMixerGroup;
					audioSource.minDistance = template.minDistance;
					audioSource.maxDistance = template.maxDistance;
					rolloffMode = template.rolloffMode;
				}
				audioSource.rolloffMode = rolloffMode;
				audioSource.spatialBlend = 1f;
				audioSource.dopplerLevel = 0;
				audioSource.clip = clip;
				audioSource.volume = volume;
				audioSource.pitch = pitch;
				audioSource.gameObject.SetActive(true);
				audioSource.Play();
				playing.Add(audioSource);
			}
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x060002D9, RVA 0x31202F8)
			if (playing.Count < 1) return;
			var count = playing.Count;
			do {
				var audioSource = playing[count - 1];
				if (audioSource != null) {
					if (!audioSource.isPlaying) {
						playing.RemoveAt(count - 1);
						audioSource.clip = null;
						audioSource.transform.SetParent(this.transform, false);
						if (audioPool.Count <= 23) {
							audioPool.Push(audioSource);
						} else {
							Object.Destroy(audioSource.gameObject);
						}
					}
				} else {
					playing.RemoveAt(count - 1);
				}
				count--;
			} while (count > 0);
		}

		public void SendHit(int windowId, Vector2 local, float damage, Vector3 localDir, float speed, int seed, bool breaks, int stamp)
		{
			// Rebuilt from native code (token 0x060002DA, RVA 0x31204E0)
			hitInts.Add(windowId);
			hitInts.Add(seed);
			hitInts.Add(stamp);
			hitInts.Add(breaks ? 1 : 0);
			hitFloats.Add(local.x);
			hitFloats.Add(local.y);
			hitFloats.Add(damage);
			hitFloats.Add(localDir.x);
			hitFloats.Add(localDir.y);
			hitFloats.Add(localDir.z);
			hitFloats.Add(speed);
		}

		public void SendShardBreak(int windowId, int shardIndex, int seed)
		{
			// Rebuilt from native code (token 0x060002DB, RVA 0x3120A10)
			if (shardInts.Count > 89) return;
			shardInts.Add(windowId);
			shardInts.Add(shardIndex);
			shardInts.Add(seed);
		}

		public void SetRoomProperty(string key, int stamp)
		{
			// Rebuilt from native code (token 0x060002DC, RVA 0x3120BEC)
			if (GrahamVRGlassDirector.roomProps == null) {
				GrahamVRGlassDirector.roomProps = new Hashtable();
			}
			GrahamVRGlassDirector.roomProps[key] = (object)stamp;
		}

		private void FlushNetwork()
		{
			// Rebuilt from native code (token 0x060002DD, RVA 0x311F368)
			if (!(GrahamVRGlassDirector.hitInts.Count != 0 || GrahamVRGlassDirector.shardInts.Count != 0)) {
				if (GrahamVRGlassDirector.roomProps == null) return;
			}
			if (!PhotonNetwork.InRoom) {
				GrahamVRGlassDirector.hitInts.Clear();
				GrahamVRGlassDirector.hitFloats.Clear();
				GrahamVRGlassDirector.shardInts.Clear();
			} else {
				if ((GrahamVRGlassDirector.hitInts.Count > 0) || !(GrahamVRGlassDirector.shardInts.Count < 1)) {
					var array = new object[] { GrahamVRGlassDirector.hitInts.ToArray(), GrahamVRGlassDirector.hitFloats.ToArray(), GrahamVRGlassDirector.shardInts.ToArray() };
					PhotonNetwork.RaiseEvent((byte)0x99, array, new RaiseEventOptions { Receivers = ReceiverGroup.Others }, SendOptions.SendReliable);
					GrahamVRGlassDirector.hitInts.Clear();
					GrahamVRGlassDirector.hitFloats.Clear();
					GrahamVRGlassDirector.shardInts.Clear();
				}
				if (GrahamVRGlassDirector.roomProps == null) return;
				if (PhotonNetwork.CurrentRoom != null) {
					PhotonNetwork.CurrentRoom.SetCustomProperties(GrahamVRGlassDirector.roomProps, null, null);
				}
			}
			GrahamVRGlassDirector.roomProps = null;
		}

		public void OnEvent(EventData e)
		{
			// Rebuilt from native code (token 0x060002DE, RVA 0x3120CF4)
			if (e.Code != 153) return;
			if (!(e.CustomData is object[] data) || data.Length < 3) return;
			if (data[0] is int[] ints && data[1] is float[] floats) {
				int hits = Mathf.Min(ints.Length / 4, floats.Length / 7);
				for (int i = 0; i < hits; i++) {
					int n = i * 4;
					int f = i * 7;
					if (GrahamVRBreakableWindow.Registry.TryGetValue(ints[n], out GrahamVRBreakableWindow window) && window != null) {
						window.ApplyHit(new Vector2(floats[f], floats[f + 1]), floats[f + 2], new Vector3(floats[f + 3], floats[f + 4], floats[f + 5]), floats[f + 6], ints[n + 1], ints[n + 3] != 0, ints[n + 2], true);
					}
				}
			}
			if (!(data[2] is int[] shards)) return;
			for (int i = 2; i < shards.Length; i += 3) {
				if (GrahamVRBreakableWindow.Registry.TryGetValue(shards[i - 2], out GrahamVRBreakableWindow window) && window != null) {
					window.ApplyShardBreak(shards[i - 1], shards[i]);
				}
			}
		}

		public override void OnJoinedRoom()
		{
			// Rebuilt from native code (token 0x060002DF, RVA 0x3121128)
			foreach (var current in GrahamVRBreakableWindow.Registry.Values) {
				if (current == null) {
					continue;
				}
				current.SyncFromRoom();
			}
		}

		public GrahamVRGlassDirector()
		{
			// Rebuilt from native code (token 0x060002E0, RVA 0x31212EC)
			ticking = new List<GrahamVRBreakableWindow>();
			pending = new Queue<GrahamVRBreakableWindow.PendingShatter>();
			live = new List<GrahamVRGlassShard>();
			pool = new Stack<GrahamVRGlassShard>();
			audioPool = new Stack<AudioSource>();
			playing = new List<AudioSource>();
		}

		static GrahamVRGlassDirector()
		{
			// Rebuilt from native code (token 0x060002E1, RVA 0x3121508)
			GrahamVRGlassDirector.hitInts = new List<int>();
			GrahamVRGlassDirector.hitFloats = new List<float>();
			GrahamVRGlassDirector.shardInts = new List<int>();
		}
	}
}
