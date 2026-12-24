using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;

namespace GrahamVR.BTM
{
	public static class GrahamVRBtmRoundProps
	{
		private const string Active = "ra";

		private const string Start = "st";

		private const string End = "et";

		private const string Duration = "rd";

		private const string Prep = "pd";

		private const string Survivors = "ap";

		private const string Monsters = "cm";

		private const string StartSurvivors = "oap";

		private const string Map = "m";

		private const string Winner = "win";

		private const string VoteOpen = "vo";

		private const string Escaped = "esc";

		private const string GenPrefix = "gen_";

		private static readonly string[] VoteKeys;

		public const string VoteProp = "mv";

		public static int MaxVoteMaps
		{
			get
			{
				// Rebuilt from native code (token 0x06000EEB, RVA 0x302D674)
				return GrahamVRBtmRoundProps.VoteKeys.Length;
			}
		}

		public static bool TryRead(out BtmRound r)
		{
			// Rebuilt from native code (token 0x06000EEC, RVA 0x302D6D8)
			r = new BtmRound { endTime = 0.0, duration = 0, prep = 0f, survivors = null, monsters = null, startSurvivors = null, escaped = null, map = null, winner = null, active = false, startTime = 0.0 };
			var local = System.Array.Empty<int>();
			r.escaped = local;
			r.startSurvivors = local;
			r.monsters = local;
			r.survivors = local;
			r.winner = "";
			r.map = "";
			bool flag;
			if (!Photon.Pun.PhotonNetwork.InRoom) {
				flag = false;
			} else if (Photon.Pun.PhotonNetwork.CurrentRoom == null) {
				flag = false;
			} else {
				var customProperties = Photon.Pun.PhotonNetwork.CurrentRoom.CustomProperties;
				r = new BtmRound { active = GrahamVRBtmRoundProps.Get<bool>(customProperties, "ra", false), startTime = GrahamVRBtmRoundProps.Get<double>(customProperties, "st", 0), endTime = GrahamVRBtmRoundProps.Get<double>(customProperties, "et", 0), duration = GrahamVRBtmRoundProps.Get<int>(customProperties, "rd", 0), prep = GrahamVRBtmRoundProps.Get<float>(customProperties, "pd", 0), survivors = GrahamVRBtmRoundProps.Ints(customProperties, "ap"), monsters = GrahamVRBtmRoundProps.Ints(customProperties, "cm"), startSurvivors = GrahamVRBtmRoundProps.Ints(customProperties, "oap"), escaped = GrahamVRBtmRoundProps.Ints(customProperties, "esc"), map = GrahamVRBtmRoundProps.Get<string>(customProperties, "m", ""), winner = GrahamVRBtmRoundProps.Get<string>(customProperties, "win", "") };
				flag = true;
			}
			return flag;
		}

		public static void StartRound(int duration, float prep, int[] monsters, int[] survivors, string map)
		{
			// Rebuilt from native code (token 0x06000EED, RVA 0x302DC48)
			var hashtable = new Hashtable();
			hashtable[Active] = true;
			hashtable[Start] = PhotonNetwork.Time;
			hashtable[End] = 0.0;
			hashtable[Duration] = duration;
			hashtable[Prep] = prep;
			hashtable[Survivors] = survivors;
			hashtable[Monsters] = monsters;
			hashtable[StartSurvivors] = survivors;
			hashtable[Map] = map ?? "";
			hashtable[Winner] = "";
			hashtable[Escaped] = System.Array.Empty<int>();
			foreach (var key in PhotonNetwork.CurrentRoom.CustomProperties.Keys) {
				if (key is string name && name.StartsWith(GenPrefix)) {
					hashtable[name] = 0;
				}
			}
			foreach (var gen in GrahamVRBtmGenerator.All) {
				if (gen != null) {
					hashtable[gen.Key] = 0;
				}
			}
			PhotonNetwork.CurrentRoom.SetCustomProperties(hashtable);
		}

		public static void EndRound(string winner)
		{
			// Rebuilt from native code (token 0x06000EEE, RVA 0x302E334)
			var currentRoom = Photon.Pun.PhotonNetwork.CurrentRoom;
			var hashtable = new Hashtable();
			hashtable["ra"] = (object)false;
			hashtable["et"] = (object)Photon.Pun.PhotonNetwork.Time;
			hashtable["win"] = (winner == null ? "" : winner);
			currentRoom.SetCustomProperties(hashtable, null, null);
		}

		public static int GenProgress(string key)
		{
			// Rebuilt from native code (token 0x06000EEF, RVA 0x302E4D0)
			if (!Photon.Pun.PhotonNetwork.InRoom) {
				return 0;
			}
			if (Photon.Pun.PhotonNetwork.CurrentRoom == null) {
				return 0;
			}
			return GrahamVRBtmRoundProps.Get<int>(Photon.Pun.PhotonNetwork.CurrentRoom.CustomProperties, key, 0);
		}

		public static void SetGenProgress(string key, int percent)
		{
			// Rebuilt from native code (token 0x06000EF0, RVA 0x302E5C8)
			if (!Photon.Pun.PhotonNetwork.InRoom) return;
			var currentRoom = Photon.Pun.PhotonNetwork.CurrentRoom;
			var hashtable = new Hashtable();
			hashtable[key] = (object)((int)System.Math.Max((int)System.Math.Min(percent, 100), 0));
			currentRoom.SetCustomProperties(hashtable, null, null);
		}

		public static double GenAutoStart(string key)
		{
			// Rebuilt from native code (token 0x06000EF1, RVA 0x302E6DC)
			if (!Photon.Pun.PhotonNetwork.InRoom) {
				return 0;
			}
			if (Photon.Pun.PhotonNetwork.CurrentRoom == null) {
				return 0;
			}
			return GrahamVRBtmRoundProps.Get<double>(Photon.Pun.PhotonNetwork.CurrentRoom.CustomProperties, key + "_a", 0);
		}

		public static void SetGenAutoStart(string key, int percent)
		{
			// Rebuilt from native code (token 0x06000EF2, RVA 0x302E7FC)
			if (!Photon.Pun.PhotonNetwork.InRoom) return;
			var currentRoom = Photon.Pun.PhotonNetwork.CurrentRoom;
			var hashtable = new Hashtable();
			hashtable[key] = (object)((int)System.Math.Max((int)System.Math.Min(percent, 100), 0));
			hashtable[key + "_a"] = (object)Photon.Pun.PhotonNetwork.Time;
			currentRoom.SetCustomProperties(hashtable, null, null);
		}

		public static void WriteEscape(int[] survivors, int[] escaped)
		{
			// Rebuilt from native code (token 0x06000EF3, RVA 0x302E96C)
			if (!Photon.Pun.PhotonNetwork.InRoom) return;
			var currentRoom = Photon.Pun.PhotonNetwork.CurrentRoom;
			var hashtable = new Hashtable();
			hashtable["ap"] = survivors;
			hashtable["esc"] = escaped;
			currentRoom.SetCustomProperties(hashtable, null, null);
		}

		public static void WriteTeams(int[] survivors, int[] monsters)
		{
			// Rebuilt from native code (token 0x06000EF4, RVA 0x302EAA0)
			if (!Photon.Pun.PhotonNetwork.InRoom) return;
			var currentRoom = Photon.Pun.PhotonNetwork.CurrentRoom;
			var hashtable = new Hashtable();
			hashtable["ap"] = survivors;
			hashtable["cm"] = monsters;
			currentRoom.SetCustomProperties(hashtable, null, null);
		}

		public static double PlayStart(BtmRound r)
		{
			// Rebuilt from native code (token 0x06000EF5, RVA 0x302EBD4)
			return r.startTime + (double)r.prep;
		}

		public static float PrepLeft(BtmRound r)
		{
			// Rebuilt from native code (token 0x06000EF6, RVA 0x302D554)
			return (float)System.Math.Max(0, r.startTime + (double)r.prep - Photon.Pun.PhotonNetwork.Time);
		}

		public static float RoundLeft(BtmRound r)
		{
			// Rebuilt from native code (token 0x06000EF7, RVA 0x302EBE8)
			float num;
			if (!r.active) {
				num = 0;
			} else {
				num = (float)System.Math.Max(0, System.Math.Min(r.startTime + (double)r.prep + (double)r.duration - Photon.Pun.PhotonNetwork.Time, (double)(r.prep + (float)r.duration)));
			}
			return num;
		}

		public static float IntermissionLeft(BtmRound r, float intermission)
		{
			// Rebuilt from native code (token 0x06000EF8, RVA 0x302ECF8)
			float num;
			if (r.active) {
				num = 0;
			} else {
				num = (float)System.Math.Max(0, r.endTime + (double)intermission - Photon.Pun.PhotonNetwork.Time);
			}
			return num;
		}

		public static string[] VoteMaps()
		{
			// Rebuilt from native code (token 0x06000EF9, RVA 0x302EDB8)
			var list = new System.Collections.Generic.List<string>();
			if (Photon.Pun.PhotonNetwork.InRoom) {
				var voteKeys = GrahamVRBtmRoundProps.VoteKeys;
				if (!(voteKeys.Length < 1)) {
					var local = 0;
					var num = voteKeys.Length & 0xFFFFFFFF;
					while (true) {
						var text = GrahamVRBtmRoundProps.Get<string>(Photon.Pun.PhotonNetwork.CurrentRoom.CustomProperties, voteKeys[local], "");
						if (!System.String.IsNullOrEmpty(text)) {
							list.Add(text);
						}
						if (local + 1 < (int)voteKeys.Length) {
							local++;
							num = voteKeys.Length;
							continue;
						}
						break;
					}
				}
			}
			return list.ToArray();
		}

		public static void SetVoteMaps(string[] maps)
		{
			// Rebuilt from native code (token 0x06000EFA, RVA 0x302EFF0)
			if (!PhotonNetwork.InRoom) return;
			var hashtable = new Hashtable();
			for (int i = 0; i < VoteKeys.Length; i++) {
				hashtable[VoteKeys[i]] = maps != null && i < maps.Length ? maps[i] : "";
			}
			PhotonNetwork.CurrentRoom.SetCustomProperties(hashtable);
		}

		public static double VoteOpenedAt()
		{
			// Rebuilt from native code (token 0x06000EFB, RVA 0x302F1A4)
			if (!Photon.Pun.PhotonNetwork.InRoom) {
				return 0;
			}
			return GrahamVRBtmRoundProps.Get<double>(Photon.Pun.PhotonNetwork.CurrentRoom.CustomProperties, "vo", 0);
		}

		public static void SetVoteOpenedAt(double t)
		{
			// Rebuilt from native code (token 0x06000EFC, RVA 0x302F290)
			if (!Photon.Pun.PhotonNetwork.InRoom) return;
			var currentRoom = Photon.Pun.PhotonNetwork.CurrentRoom;
			var hashtable = new Hashtable();
			hashtable["vo"] = (object)t;
			currentRoom.SetCustomProperties(hashtable, null, null);
		}

		public static void Vote(string mapId)
		{
			// Rebuilt from native code (token 0x06000EFD, RVA 0x302F3A8)
			if (!Photon.Pun.PhotonNetwork.InRoom) return;
			var localPlayer = Photon.Pun.PhotonNetwork.LocalPlayer;
			var hashtable = new Hashtable();
			hashtable["mv"] = (mapId == null ? "" : mapId);
			localPlayer.SetCustomProperties(hashtable, null, null);
		}

		public static string VoteOf(Player p)
		{
			// Rebuilt from native code (token 0x06000EFE, RVA 0x302F4BC)
			string text;
			object obj = default;
			if (p != null) {
				if (!(!p.CustomProperties.TryGetValue("mv", out obj) || obj == null)) {
					if (obj.GetType() == typeof(string)) {
						text = (string)obj;
						return text;
					}
				}
			}
			text = "";
			return text;
		}

		public static int VotesFor(string mapId)
		{
			// Rebuilt from native code (token 0x06000EFF, RVA 0x302F570)
			int num;
			bool flag;
			if (Photon.Pun.PhotonNetwork.InRoom) {
				if (!System.String.IsNullOrEmpty(mapId)) {
					var playerList = Photon.Pun.PhotonNetwork.PlayerList;
					if (!(playerList.Length < 1)) {
						var local = 0;
						var local2 = 0;
						var num2 = playerList.Length & 0xFFFFFFFF;
						while (true) {
							flag = GrahamVRBtmRoundProps.VoteOf(playerList[local2]) == mapId;
							if (local2 + 1 < (int)playerList.Length) {
								local += (flag ? 1 : 0);
								local2++;
								num2 = playerList.Length;
								continue;
							}
							break;
						}
						num = local + (flag ? 1 : 0);
						return num;
					}
				}
			}
			num = 0;
			return num;
		}

		private static int[] Ints(Hashtable h, string key)
		{
			// Rebuilt from native code (token 0x06000F00, RVA 0x302DB48)
			int[] array;
			object obj = default;
			if (h.TryGetValue(key, out obj)) {
				var array2 = obj as int[];
				if (array2 != null) {
					array = array2;
					return array;
				}
			}
			array = System.Array.Empty<int>();
			return array;
		}

		private static T Get<T>(Hashtable h, string key, T fallback)
		{
			// Rebuilt from native code (token 0x06000F01, RVA 0x3574470)
			if (h != null && h.TryGetValue(key, out var value) && value is T t) {
				return t;
			}
			return fallback;
		}

		static GrahamVRBtmRoundProps()
		{
			// Rebuilt from native code (token 0x06000F02, RVA 0x302F698)
			GrahamVRBtmRoundProps.VoteKeys = new string[] { "vm0", "vm1", "vm2" };
		}
	}
}
