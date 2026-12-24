using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace GrahamVR.BTM
{
	[RequireComponent(typeof(PhotonView))]
	public class GrahamVRBtmRoundManager : MonoBehaviourPunCallbacks
	{
		[Serializable]
		public class MapEntry
		{
			public string id;

			public string displayName;

			public bool enabled;

			public GameObject root;

			public Transform[] survivorSpawns;

			public Transform[] monsterSpawns;

			public Transform[] tvShots;

			public MapEntry()
			{
				// Rebuilt from native code (token 0x06000EB7, RVA 0x302C70C)
				id = "map";
				displayName = "Map";
				enabled = true;
				survivorSpawns = new Transform[0];
				monsterSpawns = new Transform[0];
				tvShots = new Transform[0];
			}
		}

		[Header("Maps")]
		public List<MapEntry> maps;

		[Header("Waiting room")]
		public Transform lobbySpawn;

		[Header("Timing (seconds)")]
		public int roundDuration;

		public float prepDuration;

		public float voteDuration;

		public float intermission;

		public float deathDelay;

		[Header("Rules")]
		public int minPlayers;

		public int playersPerMonster;

		internal BtmRound round;

		private double seenStart;

		private bool seenActive;

		private bool endQueued;

		private int[] lastOrder;

		private readonly Dictionary<GameObject, bool> rootWasActive;

		private Coroutine monsterArrival;

		[Header("Where you should be")]
		public Vector3 lobbyMin;

		public Vector3 lobbyMax;

		private float nextPlaceCheck;

		private float placeGraceUntil;

		private float wrongSince;

		private GameObject boundsFor;

		private Bounds mapBounds;

		private readonly HashSet<int> gone;

		private readonly HashSet<int> escapedNow;

		private float masterWaitUntil;

		private Coroutine makeSure;

		public static GrahamVRBtmRoundManager Instance { get; private set; }

		public BtmRound Round
		{
			get
			{
				// Rebuilt from native code (token 0x06000E81, RVA 0x302740C)
				return round;
			}
		}

		public bool LocalIsMonster
		{
			get
			{
				// Rebuilt from native code (token 0x06000E82, RVA 0x3013674)
				return GrahamVRBtmRoundManager.Contains(round.monsters, GrahamVRBtmRoundManager.LocalActor);
			}
		}

		public bool LocalIsSurvivor
		{
			get
			{
				// Rebuilt from native code (token 0x06000E83, RVA 0x3026B14)
				return GrahamVRBtmRoundManager.Contains(round.survivors, GrahamVRBtmRoundManager.LocalActor);
			}
		}

		public static int LocalActor
		{
			get
			{
				// Rebuilt from native code (token 0x06000E84, RVA 0x3013884)
				int num;
				if (PhotonNetwork.LocalPlayer == null) {
					num = -1;
				} else {
					num = PhotonNetwork.LocalPlayer.ActorNumber;
				}
				return num;
			}
		}

		private bool AnyEscaped
		{
			get
			{
				// Rebuilt from native code (token 0x06000E8D, RVA 0x3028B08)
				bool flag;
				if (escapedNow.Count <= 0) {
					if (round.escaped == null) {
						flag = false;
					} else {
						flag = round.escaped.Length != 0;
					}
				} else {
					flag = true;
				}
				return flag;
			}
		}

		public event Action<int[], int[], string> RoundStarted;

		public event Action<string> RoundEnded;

		public event Action<int, int> PlayerKilled;

		public event Action LocalPlayerKilled;

		public event Action<int> PlayerEscaped;

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000E85, RVA 0x3027484)
			GrahamVRBtmRoundManager.Instance = this;
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000E86, RVA 0x30274DC)
			if (GrahamVRBtmRoundManager.Instance != this) return;
			GrahamVRBtmRoundManager.Instance = null;
		}

		public MapEntry FindMap(string id)
		{
			// Rebuilt from native code (token 0x06000E87, RVA 0x30275B8)
			return maps.Find(m => {
				if (m == null) {
					return false;
				}
				return m.id == id;
			});
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000E88, RVA 0x302769C)
			if (!PhotonNetwork.InRoom) return;
			GrahamVRBtmRoundProps.TryRead(out round);
			var array = Alive(round.survivors);
			round.survivors = array;
			ApplyRoundChanges();
			KeepInRightPlace();
			if (!PhotonNetwork.IsMasterClient) return;
			MasterTick();
		}

		private bool InLobby(Vector3 p)
		{
			// Rebuilt from native code (token 0x06000E89, RVA 0x30282D8)
			if (!(p.x > lobbyMin.x) || !(p.x < lobbyMax.x) || !(p.y > lobbyMin.y) || !(p.y < lobbyMax.y) || !(p.z > lobbyMin.z)) {
				return false;
			}
			return p.z < lobbyMax.z;
		}

		private void KeepInRightPlace()
		{
			// Rebuilt from native code (token 0x06000E8A, RVA 0x30278F8)
			if (Time.unscaledTime < nextPlaceCheck) return;
			nextPlaceCheck = Time.unscaledTime + 0.5f;
			var body = GrahamVR.Company.GrahamVRLocalPlayer.Body;
			if (!((bool)body) || Time.unscaledTime < placeGraceUntil || BtmLocalFreeze.Active || lobbySpawn == null) {
				wrongSince = -1f;
				return;
			}
			var position = body.position;
			int num;
			if (!(position.x > lobbyMin.x) || !(position.x < lobbyMax.x) || !(position.y > lobbyMin.y) || !(position.y < lobbyMax.y) || !(position.z > lobbyMin.z)) {
				num = 0;
			} else {
				num = (position.z < lobbyMax.z ? 1 : 0);
			}
			int num2;
			bool flag;
			bool localIsMonster;
			bool flag2;
			Transform[] monsterSpawns;
			int[] monsters;
			Transform transform;
			if (!round.active) {
				flag = false;
				if ((((flag ? 1 : 0) | num) & (1L << 0)) == 0) {
					if (GrahamVRBtmTestRoom.LocalTesting) {
						transform = null;
					} else {
						transform = lobbySpawn;
					}
				} else {
					transform = null;
				}
			} else {
				if (!this.LocalIsSurvivor) {
					if (!this.LocalIsMonster) {
						num2 = 0;
					} else {
						num2 = (GrahamVRBtmRoundProps.PrepLeft(round) <= 0 ? 1 : 0);
					}
				} else {
					num2 = 1;
				}
				if (!round.active) {
					flag = false;
					if ((((flag ? 1 : 0) | num) & (1L << 0)) == 0) {
						if (GrahamVRBtmTestRoom.LocalTesting) {
							transform = null;
						} else {
							transform = lobbySpawn;
						}
					} else {
						transform = null;
					}
				} else {
					if (!this.LocalIsSurvivor) {
						localIsMonster = this.LocalIsMonster;
					} else {
						localIsMonster = true;
					}
					if (!round.active) {
						flag = localIsMonster;
						if ((((flag ? 1 : 0) | num) & (1L << 0)) == 0) {
							if (GrahamVRBtmTestRoom.LocalTesting) {
								transform = null;
							} else {
								transform = lobbySpawn;
							}
						} else {
							transform = null;
						}
					} else {
						var map = FindMap(round.map);
						if (map == null) {
							flag = localIsMonster;
							if ((((flag ? 1 : 0) | num) & (1L << 0)) == 0) {
								if (GrahamVRBtmTestRoom.LocalTesting) {
									transform = null;
								} else {
									transform = lobbySpawn;
								}
							} else {
								transform = null;
							}
						} else {
							if (map.root == null) {
								flag2 = false;
							} else {
								flag2 = !OnMap(map, body.position);
							}
							if ((num2 & (num | (flag2 ? 1 : 0))) != 1) {
								flag = localIsMonster;
								if ((((flag ? 1 : 0) | num) & (1L << 0)) == 0) {
									if (GrahamVRBtmTestRoom.LocalTesting) {
										transform = null;
									} else {
										transform = lobbySpawn;
									}
								} else {
									transform = null;
								}
							} else if (!this.LocalIsSurvivor) {
								monsterSpawns = map.monsterSpawns;
								monsters = round.monsters;
								transform = GrahamVRBtmRoundManager.Pick(monsterSpawns, monsters, GrahamVRBtmRoundManager.LocalActor);
							} else {
								monsterSpawns = map.survivorSpawns;
								monsters = round.survivors;
								transform = GrahamVRBtmRoundManager.Pick(monsterSpawns, monsters, GrahamVRBtmRoundManager.LocalActor);
							}
						}
					}
				}
			}
			if (transform != null) {
				if (!(wrongSince < 0)) {
					if (Time.unscaledTime - wrongSince < 1f) {
						return;
					}
					UnityEngine.Debug.Log("[BTM] In the wrong place for this point of the round: teleporting to " + transform.name);
					wrongSince = -1f;
					placeGraceUntil = Time.unscaledTime + 3f;
					GrahamVRBtmRoundManager.TeleportTo(transform);
					return;
				}
				wrongSince = Time.unscaledTime;
				return;
			}
			wrongSince = -1f;
		}

		private bool OnMap(MapEntry map, Vector3 p)
		{
			// Rebuilt from native code (token 0x06000E8B, RVA 0x302832C)
			if (boundsFor != map.root) {
				var renderers = map.root.GetComponentsInChildren<Renderer>(false);
				if (renderers.Length == 0) return true;
				mapBounds = renderers[0].bounds;
				for (int i = 0; i < renderers.Length; i++) {
					if (renderers[i] is ParticleSystemRenderer) continue;
					if (renderers[i].bounds.size.sqrMagnitude < 1e7f) {
						mapBounds.Encapsulate(renderers[i].bounds);
					}
				}
				mapBounds.Expand(6f);
				boundsFor = map.root;
			}
			return mapBounds.Contains(p);
		}

		private int[] Alive(int[] team)
		{
			// Rebuilt from native code (token 0x06000E8C, RVA 0x3027784)
			if (!(team.Length < 1)) {
				var local = 0;
				var num = team.Length & 0xFFFFFFFF;
				while (true) {
					if (gone.Contains(team[local])) {
						return System.Linq.Enumerable.ToArray<int>(System.Linq.Enumerable.Where<int>(team, x => !gone.Contains(x)));
					}
					if (local + 1 < (int)team.Length) {
						local++;
						num = team.Length;
						continue;
					}
					break;
				}
			}
			return team;
		}

		private void MasterWait()
		{
			// Rebuilt from native code (token 0x06000E8E, RVA 0x3028B7C)
			masterWaitUntil = Time.unscaledTime + 1.5f;
		}

		private void MasterTick()
		{
			// Rebuilt from native code (token 0x06000E8F, RVA 0x3027D40)
			if (Time.unscaledTime < masterWaitUntil) return;
			var playerCount = PhotonNetwork.CurrentRoom.PlayerCount;
			if (!round.active) {
				endQueued = false;
				if (GrahamVRBtmRoundProps.IntermissionLeft(round, intermission) > 0) return;
				var num = GrahamVRBtmRoundProps.VoteOpenedAt();
				if (playerCount >= minPlayers) {
					if (num <= 0) {
						var list = maps;
						var enumerable = System.Linq.Enumerable.Where<MapEntry>(list, m => {
							if (m == null) {
								return false;
							}
							return m.enabled != false;
						});
						var enumerable2 = System.Linq.Enumerable.Take<MapEntry>(System.Linq.Enumerable.OrderBy<MapEntry, float>(enumerable, _ => UnityEngine.Random.value), GrahamVRBtmRoundProps.MaxVoteMaps);
						var array = System.Linq.Enumerable.ToArray<string>(System.Linq.Enumerable.Select<MapEntry, string>(enumerable2, m => m.id));
						if (array.Length == 0) return;
						GrahamVRBtmRoundProps.SetVoteMaps(array);
						GrahamVRBtmRoundProps.SetVoteOpenedAt(PhotonNetwork.Time);
					} else {
						if (PhotonNetwork.Time - num < (double)voteDuration) return;
						MasterStart(TallyVotes());
						return;
					}
				} else {
					if (!(num > 0)) return;
					GrahamVRBtmRoundProps.SetVoteOpenedAt(0);
					GrahamVRBtmRoundProps.SetVoteMaps(null);
				}
				masterWaitUntil = Time.unscaledTime + 1.5f;
				return;
			}
			if (endQueued) return;
			if (DropLeavers()) return;
			if (GrahamVRBtmRoundProps.RoundLeft(round) <= 0 || round.monsters.Length == 0) {
				MasterEnd("survivors");
				return;
			}
			if (round.survivors.Length != 0) return;
			endQueued = true;
			StartCoroutine(EndSoon(null));
		}

		private bool DropLeavers()
		{
			// Rebuilt from native code (token 0x06000E90, RVA 0x3028BA0)
			int num;
			int num2;
			Room room = PhotonNetwork.CurrentRoom;
			var survivors = round.survivors;
			if (survivors.Length < 1) {
				num2 = 0;
			} else {
				var local = 0;
				var local2 = 0;
				var num4 = survivors.Length & 0xFFFFFFFF;
				while (true) {
					var num5 = survivors[local2];
					if (room.GetPlayer(num5, false) != null) {
						num = local;
					} else {
						gone.Add(num5);
						num = 1;
					}
					if (local2 + 1 < (int)survivors.Length) {
						local = num;
						local2++;
						num4 = survivors.Length;
						continue;
					}
					break;
				}
				num2 = num;
			}
			var monsters = round.monsters;
			int num3;
			Photon.Realtime.Player player;
			if (monsters.Length < 1) {
				num3 = 0;
			} else {
				var local3 = 0;
				var local4 = 0;
				var num6 = monsters.Length & 0xFFFFFFFF;
				while (true) {
					player = room.GetPlayer(monsters[local4], false);
					if (local4 + 1 < (int)monsters.Length) {
						local3 = (player == null ? 1 : 0) | local3;
						local4++;
						num6 = monsters.Length;
						continue;
					}
					break;
				}
				num3 = (player == null ? 1 : 0) | local3;
			}
			if (((num2 | num3) & (1L << 0)) != 0) {
				GrahamVRBtmRoundProps.WriteTeams(Alive(round.survivors), System.Linq.Enumerable.ToArray<int>(System.Linq.Enumerable.Where<int>(round.monsters, a => (room.GetPlayer(a, false) != null))));
				masterWaitUntil = Time.unscaledTime + 1.5f;
			}
			return ((num2 | num3) & 1) != 0;
		}

		public override void OnMasterClientSwitched(Player newMasterClient)
		{
			// Rebuilt from native code (token 0x06000E91, RVA 0x3029AA0)
			endQueued = false;
			masterWaitUntil = Time.unscaledTime + 1.5f;
		}

		private string TallyVotes()
		{
			// Rebuilt from native code (token 0x06000E92, RVA 0x302901C)
			var options = GrahamVRBtmRoundProps.VoteMaps();
			var counts = new Dictionary<string, int>();
			foreach (var player in PhotonNetwork.PlayerList) {
				string vote = GrahamVRBtmRoundProps.VoteOf(player);
				if (Array.IndexOf(options, vote) >= 0) {
					counts[vote] = counts.TryGetValue(vote, out int n) ? n + 1 : 1;
				}
			}
			if (counts.Count == 0) {
				if (options.Length == 0) return maps[0].id;
				return options[UnityEngine.Random.Range(0, options.Length)];
			}
			int max = counts.Values.Max();
			var top = counts.Where(kv => kv.Value == max).Select(kv => kv.Key).ToArray();
			return top[UnityEngine.Random.Range(0, top.Length)];
		}

		private void MasterStart(string mapId)
		{
			// Rebuilt from native code (token 0x06000E93, RVA 0x3029470)
			var playerList = PhotonNetwork.PlayerList;
			var array = System.Linq.Enumerable.ToArray<int>(System.Linq.Enumerable.Distinct<int>(System.Linq.Enumerable.Select<Photon.Realtime.Player, int>(playerList, p => p.ActorNumber)));
			var list = System.Linq.Enumerable.ToList<int>(System.Linq.Enumerable.OrderBy<int, float>(array, a => {
				float num = default;
				var num2 = System.Array.IndexOf<int>(lastOrder, a);
				if ((num2 & (1L << 31)) != 0) {
					num = -1f;
				} else {
					num = UnityEngine.Random.value * 0.5f + (float)num2;
				}
				return num;
			}));
			var local2 = (array.Length / System.Math.Max(playersPerMonster, 2) > 1 ? array.Length / System.Math.Max(playersPerMonster, 2) : 1);
			var array2 = System.Linq.Enumerable.ToArray<int>(System.Linq.Enumerable.Take<int>(list, local2));
			var array3 = System.Linq.Enumerable.ToArray<int>(System.Linq.Enumerable.Skip<int>(list, local2));
			var list2 = new List<int>(array3);
			list2.AddRange(array2);
			lastOrder = list2.ToArray();
			endQueued = false;
			GrahamVRBtmRoundProps.SetVoteOpenedAt(0);
			GrahamVRBtmRoundProps.SetVoteMaps(null);
			GrahamVRBtmRoundProps.StartRound(roundDuration, prepDuration, array2, array3, mapId);
			masterWaitUntil = Time.unscaledTime + 1.5f;
			this.photonView.RPC("RPC_ClearVote", RpcTarget.All, System.Array.Empty<object>());
			var array4 = new string[7];
			array4[0] = "[BTM] Round started on ";
			array4[1] = mapId;
			array4[2] = ": ";
			var length = array2.Length;
			array4[3] = length.ToString();
			array4[4] = " monster(s), ";
			length = array3.Length;
			array4[5] = length.ToString();
			array4[6] = " survivor(s)";
			UnityEngine.Debug.Log(string.Concat(array4));
		}

		private IEnumerator EndSoon(string winner)
		{
			// Rebuilt from native code (token 0x06000E94, RVA 0x3028F8C)
			yield return new WaitForSeconds(3f);
			if (winner == null) {
				winner = (this.AnyEscaped ? "survivors" : "monsters");
			}
			this.MasterEnd(winner);
		}

		public void MasterEnd(string winner)
		{
			// Rebuilt from native code (token 0x06000E95, RVA 0x3028E50)
			if (!PhotonNetwork.IsMasterClient) return;
			if (!round.active) return;
			endQueued = true;
			GrahamVRBtmRoundProps.EndRound(winner);
			masterWaitUntil = Time.unscaledTime + 1.5f;
			UnityEngine.Debug.Log("[BTM] Round over: " + winner + " win");
		}

		public void DebugStartNow(bool localIsMonster)
		{
			// Rebuilt from native code (token 0x06000E96, RVA 0x3029AC8)
			if (!PhotonNetwork.IsMasterClient) return;
			int me = LocalActor;
			var all = PhotonNetwork.PlayerList.Select(p => p.ActorNumber).ToArray();
			int[] monsters = localIsMonster ? new int[] { me } : all.Where(a => a != me).Take(1).ToArray();
			var survivors = all.Where(a => !monsters.Contains(a)).ToArray();
			var map = maps.FirstOrDefault(x => x != null && x.enabled);
			endQueued = false;
			GrahamVRBtmRoundProps.SetVoteOpenedAt(0);
			GrahamVRBtmRoundProps.StartRound(roundDuration, prepDuration, monsters, survivors, map != null ? map.id : "");
		}

		public void MasterStartWith(int[] monsterActors, string mapId)
		{
			// Rebuilt from native code (token 0x06000E97, RVA 0x3029F34)
			if (!PhotonNetwork.IsMasterClient) return;
			var all = PhotonNetwork.PlayerList.Select(p => p.ActorNumber).Distinct().ToArray();
			var monsters = (monsterActors ?? new int[0]).Where(a => all.Contains(a)).Distinct().ToArray();
			if (monsters.Length == 0) {
				monsters = all.OrderBy(a => {
					int i = Array.IndexOf(lastOrder, a);
					return (float)(i >= 0 ? i : -1);
				}).Take(Mathf.Max(all.Length / Mathf.Max(playersPerMonster, 2), 1)).ToArray();
			}
			var survivors = all.Where(a => !monsters.Contains(a)).ToArray();
			var map = FindMap(mapId);
			if (map == null || !map.enabled) {
				map = maps.FirstOrDefault(x => x != null && x.enabled);
			}
			var order = new List<int>(survivors);
			order.AddRange(monsters);
			lastOrder = order.ToArray();
			endQueued = false;
			GrahamVRBtmRoundProps.SetVoteOpenedAt(0);
			GrahamVRBtmRoundProps.SetVoteMaps(null);
			GrahamVRBtmRoundProps.StartRound(roundDuration, prepDuration, monsters, survivors, map != null ? map.id : "");
			masterWaitUntil = Time.unscaledTime + 1.5f;
			photonView.RPC("RPC_ClearVote", RpcTarget.All);
			Debug.Log("[BTM] Round started from Tubby Sim on " + (map != null ? map.id : "?") + ": monsters " + string.Join(",", monsters));
		}

		[ContextMenu("Test: start round as monster")]
		private void TestMonster()
		{
			// Rebuilt from native code (token 0x06000E98, RVA 0x302A6CC)
			DebugStartNow(true);
		}

		[ContextMenu("Test: start round as survivor")]
		private void TestSurvivor()
		{
			// Rebuilt from native code (token 0x06000E99, RVA 0x302A6D4)
			DebugStartNow(false);
		}

		[ContextMenu("Test: end round")]
		private void TestEnd()
		{
			// Rebuilt from native code (token 0x06000E9A, RVA 0x302A6DC)
			MasterEnd("survivors");
		}

		[PunRPC]
		private void RPC_ClearVote()
		{
			// Rebuilt from native code (token 0x06000E9B, RVA 0x302A724)
			GrahamVRBtmRoundProps.Vote("");
		}

		public void RequestKill(int victim)
		{
			// Rebuilt from native code (token 0x06000E9C, RVA 0x302A78C)
			if (!round.active) return;
			if (!GrahamVRBtmRoundManager.Contains(round.monsters, GrahamVRBtmRoundManager.LocalActor)) return;
			var photonView = this.photonView;
			var array = new object[] { victim };
			photonView.RPC("RPC_RequestKill", RpcTarget.MasterClient, array);
		}

		[PunRPC]
		private void RPC_RequestKill(int victim, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x06000E9D, RVA 0x302A8B0)
			if (info.Sender == null) return;
			if (!GrahamVRBtmRoundManager.Contains(round.monsters, info.Sender.ActorNumber)) return;
			MasterKill(victim, info.Sender.ActorNumber);
		}

		public void RequestEscape()
		{
			// Rebuilt from native code (token 0x06000EA0, RVA 0x302AC90)
			if (!round.active) return;
			if (!GrahamVRBtmRoundManager.Contains(round.survivors, GrahamVRBtmRoundManager.LocalActor)) return;
			this.photonView.RPC("RPC_RequestEscape", RpcTarget.MasterClient, System.Array.Empty<object>());
		}

		[PunRPC]
		private void RPC_RequestEscape(PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x06000EA1, RVA 0x302AD90)
			if (!PhotonNetwork.IsMasterClient) return;
			if (info.Sender == null) return;
			var actorNumber = info.Sender.ActorNumber;
			var num = actorNumber;
			if (!round.active) return;
			if (!GrahamVRBtmRoundManager.Contains(round.survivors, actorNumber)) return;
			if (!GrahamVRBtmGenerator.AllDone(round.map)) return;
			if (!gone.Add(actorNumber)) return;
			escapedNow.Add(actorNumber);
			GrahamVRBtmRoundProps.WriteEscape(Alive(round.survivors), System.Linq.Enumerable.ToArray<int>(System.Linq.Enumerable.Union<int>(round.escaped, escapedNow)));
			var photonView = this.photonView;
			var array = new object[] { actorNumber };
			photonView.RPC("RPC_Escaped", RpcTarget.All, array);
			UnityEngine.Debug.Log("[BTM] Actor " + num.ToString() + " escaped");
		}

		[PunRPC]
		private void RPC_Escaped(int actor)
		{
			// Rebuilt from native code (token 0x06000EA2, RVA 0x302B058)
			PlayerEscaped?.Invoke(actor);
			if (GrahamVRBtmRoundManager.LocalActor != actor) return;
			GrahamVRBtmRoundManager.TeleportTo(lobbySpawn);
		}

		public void MasterKill(int victim, int killer)
		{
			// Rebuilt from native code (token 0x06000EA3, RVA 0x302A90C)
			if (!PhotonNetwork.IsMasterClient) return;
			if (!round.active) return;
			if (!GrahamVRBtmRoundManager.Contains(round.survivors, victim)) return;
			if (!gone.Add(victim)) return;
			var array = Alive(round.survivors);
			round.survivors = array;
			var photonView = this.photonView;
			var array2 = new object[] { victim, killer };
			photonView.RPC("RPC_Killed", RpcTarget.All, array2);
			GrahamVRBtmRoundProps.WriteTeams(round.survivors, round.monsters);
		}

		[PunRPC]
		private void RPC_Killed(int victim, int killer)
		{
			// Rebuilt from native code (token 0x06000EA4, RVA 0x302B0B4)
			PlayerKilled?.Invoke(victim, killer);
			if (GrahamVRBtmRoundManager.LocalActor != victim) return;
			placeGraceUntil = Time.unscaledTime + 3f;
			LocalPlayerKilled?.Invoke();
			StartCoroutine(BackToLobbyAfter(0));
		}

		private IEnumerator BackToLobbyAfter(float delay)
		{
			// Rebuilt from native code (token 0x06000EA5, RVA 0x302B148)
			yield return new WaitForSeconds(delay);
			this.TeleportToLobby();
		}

		private void ApplyRoundChanges()
		{
			// Rebuilt from native code (token 0x06000EA6, RVA 0x30278B8)
			if (!round.active) {
				if (!seenActive) return;
				seenActive = false;
				OnRoundEndLocal(); return;
			}
			if (seenActive) {
				if (round.startTime == seenStart) return;
			}
			seenStart = round.startTime;
			seenActive = true;
			OnRoundStartLocal();
		}

		private void OnRoundStartLocal()
		{
			// Rebuilt from native code (token 0x06000EA7, RVA 0x302B1CC)
			gone.Clear();
			escapedNow.Clear();
			placeGraceUntil = Time.unscaledTime + 3f;
			var map = FindMap(round.map);
			if (map == null) {
				var localActor = GrahamVRBtmRoundManager.LocalActor;
			} else {
				if (map.root != null) {
					rootWasActive[map.root] = map.root.activeSelf;
					map.root.SetActive(true);
				}
				var localActor2 = GrahamVRBtmRoundManager.LocalActor;
				if (!GrahamVRBtmRoundManager.Contains(round.survivors, localActor2)) {
					if (GrahamVRBtmRoundManager.Contains(round.monsters, localActor2)) {
						if (monsterArrival != null) {
							StopCoroutine(monsterArrival);
						}
						monsterArrival = StartCoroutine(MonsterArrives(GrahamVRBtmRoundManager.Pick(map.monsterSpawns, round.monsters, localActor2)));
					}
				} else {
					GrahamVRBtmRoundManager.TeleportTo(GrahamVRBtmRoundManager.Pick(map.survivorSpawns, round.survivors, localActor2));
				}
			}
			RoundStarted?.Invoke(round.monsters, round.survivors, round.map);
		}

		private IEnumerator MonsterArrives(Transform spawn)
		{
			// Rebuilt from native code (token 0x06000EA8, RVA 0x302B6CC)
			if (!(bool)GrahamVR.Company.GrahamVRLocalPlayer.Body || !this.InLobby(GrahamVR.Company.GrahamVRLocalPlayer.Body.position)) {
				this.TeleportToLobby();
			}
			while (this.round.active) {
				if (!(GrahamVRBtmRoundProps.PrepLeft(this.round) > 0)) {
					if (!this.round.active || !this.LocalIsMonster) {
						this.monsterArrival = null;
						yield break;
					}
					GrahamVRBtmRoundManager.TeleportTo(spawn);
					this.monsterArrival = null;
					yield break;
				}
				yield return null;
			}
			this.monsterArrival = null;
		}

		private void OnRoundEndLocal()
		{
			// Rebuilt from native code (token 0x06000EA9, RVA 0x302B3C0)
			placeGraceUntil = Time.unscaledTime + 3f;
			if (monsterArrival != null) {
				StopCoroutine(monsterArrival);
				monsterArrival = null;
			}
			foreach (var kv in rootWasActive) {
				if (kv.Key != null) {
					kv.Key.SetActive(kv.Value);
				}
			}
			rootWasActive.Clear();
			gone.Clear();
			escapedNow.Clear();
			if (!GrahamVR.Company.GrahamVRLocalPlayer.Body || !InLobby(GrahamVR.Company.GrahamVRLocalPlayer.Body.position)) {
				TeleportTo(lobbySpawn);
			}
			RoundEnded?.Invoke(round.winner);
		}

		public void TeleportToLobby()
		{
			// Rebuilt from native code (token 0x06000EAA, RVA 0x302B0AC)
			GrahamVRBtmRoundManager.TeleportTo(lobbySpawn);
		}

		private static void TeleportTo(Transform t)
		{
			// Rebuilt from native code (token 0x06000EAB, RVA 0x30286B0)
			float z = 0f;
			float x = 0f;
			float y = 0f;
			if (t != null) {
				try {
					BtmLocalFreeze.Release(Vector3.zero);
					GrahamVRBtmRoundManager.LetGoOfEverything();
				} catch (Exception exception2) {
					UnityEngine.Debug.LogWarning("[BTM] Letting go before a teleport failed: " + exception2.Message);
				}
				var position = t.position;
				try {
					var vector3 = GrahamVRBtmRoundManager.SafeSpot(t.position);
					z = vector3.z;
					x = vector3.x;
					y = vector3.y;
				} catch (Exception exception) {
					UnityEngine.Debug.LogWarning("[BTM] SafeSpot failed: " + exception.Message);
					z = position.z;
					x = position.x;
					y = position.y;
				}
				GrahamVR.Company.GrahamVRLocalPlayer.TeleportTo(new Vector3(x, y, z), t.rotation);
				if (!(bool)GrahamVRBtmRoundManager.Instance) return;
				if (GrahamVRBtmRoundManager.Instance.makeSure != null) {
					GrahamVRBtmRoundManager.Instance.StopCoroutine(GrahamVRBtmRoundManager.Instance.makeSure);
				}
				var instance = GrahamVRBtmRoundManager.Instance;
				instance.makeSure = instance.StartCoroutine(instance.MakeSureTeleported(t));
				return;
			}
			UnityEngine.Debug.LogWarning("[BTM] Teleport target missing (check the map's spawn points / lobby spawn).");
		}

		private static Vector3 SafeSpot(Vector3 p)
		{
			// Rebuilt from native code (token 0x06000EAC, RVA 0x302B8C8)
			Physics.SyncTransforms();
			Transform rig = GrahamVR.Company.GrahamVRLocalPlayer.Root ? GrahamVR.Company.GrahamVRLocalPlayer.Root.root : null;
			var hits = Physics.RaycastAll(p + Vector3.up * 1.8f, Vector3.down, 8f, -1, QueryTriggerInteraction.Ignore);
			Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
			foreach (var hit in hits) {
				if (rig && hit.collider.transform.IsChildOf(rig)) continue;
				var body = hit.collider.attachedRigidbody;
				if (!body || body.isKinematic) {
					return hit.point + Vector3.up * 0.05f;
				}
			}
			Debug.LogWarning("[BTM] No floor under spawn point " + p + " - check it in the scene.");
			return p;
		}

		private static void LetGoOfEverything()
		{
			// Rebuilt from native code (token 0x06000EAD, RVA 0x302B75C)
			GrahamVRForklift.ForceLocalExit();
			var objectsByType = UnityEngine.Object.FindObjectsByType<GrahamVRGrabPhysics>(FindObjectsSortMode.None);
			if (objectsByType.Length < 1) return;
			var local = 0;
			var num = objectsByType.Length & 0xFFFFFFFF;
			while (true) {
				var grahamVRGrabPhysics = objectsByType[local];
				if (!(!((bool)grahamVRGrabPhysics) || !grahamVRGrabPhysics.isGrabbing)) {
					if (!((bool)grahamVRGrabPhysics.GetComponentInParent<GrahamVR.Networking.GrahamVRNetworkPlayer>())) {
						grahamVRGrabPhysics.ForceRelease();
					}
				}
				if (local + 1 < (int)objectsByType.Length) {
					local++;
					num = objectsByType.Length;
					continue;
				}
				break;
			}
		}

		private IEnumerator MakeSureTeleported(Transform t)
		{
			// Rebuilt from native code (token 0x06000EAE, RVA 0x302BD8C)
			for (int i = 0; ; ) {
				yield return new WaitForSeconds(0.25f);
				var body = GrahamVR.Company.GrahamVRLocalPlayer.Body;
				if (!body || !t) yield break;
				var a = body.position;
				var b = t.position;
				float off = Mathf.Sqrt((a.x - b.x) * (a.x - b.x) + (a.z - b.z) * (a.z - b.z));
				if (off < 3f) yield break;
				Debug.Log("[BTM] Teleport didn't stick (" + off.ToString("F1") + " m off), trying again");
				try {
					BtmLocalFreeze.Release(Vector3.zero);
					LetGoOfEverything();
				} catch (Exception) {
				}
				GrahamVR.Company.GrahamVRLocalPlayer.TeleportTo(SafeSpot(t.position), t.rotation);
				if (++i >= 8) {
					makeSure = null;
					yield break;
				}
			}
		}

		private static Transform Pick(Transform[] points, int[] team, int me)
		{
			// Rebuilt from native code (token 0x06000EAF, RVA 0x3028618)
			Transform transform;
			if (points == null || points.Length == 0) {
				transform = null;
			} else {
				var num = System.Array.IndexOf<int>(team, me);
				transform = points[(uint)(System.Math.Max(num, 0) - System.Math.Max(num, 0) / points.Length * points.Length)];
			}
			return transform;
		}

		private static bool Contains(int[] a, int x)
		{
			// Rebuilt from native code (token 0x06000EB0, RVA 0x302741C)
			bool num;
			if (a == null) {
				num = false;
			} else {
				num = (int)System.Array.IndexOf<int>(a, x) >= 0;
			}
			return num;
		}

		public override void OnJoinedRoom()
		{
			// Rebuilt from native code (token 0x06000EB1, RVA 0x302BE1C)
			GrahamVRBtmRoundProps.TryRead(out round);
			seenActive = round.active;
			seenStart = round.startTime;
		}

		public override void OnLeftRoom()
		{
			// Rebuilt from native code (token 0x06000EB2, RVA 0x302BE88)
			if (seenActive) {
				OnRoundEndLocal();
			}
			seenActive = false;
		}

		public override void OnPlayerLeftRoom(Player other)
		{
			// Rebuilt from native code (token 0x06000EB3, RVA 0x302BEAC)
			int a = default;
			if (!PhotonNetwork.IsMasterClient) return;
			if (!round.active) return;
			a = other.ActorNumber;
			gone.Add(other.ActorNumber);
			GrahamVRBtmRoundProps.WriteTeams(Alive(round.survivors), System.Linq.Enumerable.ToArray<int>(System.Linq.Enumerable.Where<int>(round.monsters, x => (a != x))));
		}

		public GrahamVRBtmRoundManager()
		{
			// Rebuilt from native code (token 0x06000EB4, RVA 0x302C060)
			maps = new List<MapEntry>();
			roundDuration = 300;
			prepDuration = 15f; voteDuration = 15f; intermission = 10f; deathDelay = 3f;
			minPlayers = 2; playersPerMonster = 5;
			seenStart = -1.0;
			lastOrder = System.Array.Empty<int>();
			rootWasActive = new Dictionary<GameObject, bool>();
			wrongSince = -1f;
			lobbyMin = new Vector3(-15f, 28.5f, -43.5f); lobbyMax = new Vector3(16.5f, 37f, -12.5f);
			gone = new HashSet<int>();
			escapedNow = new HashSet<int>();
		}
	}
}
