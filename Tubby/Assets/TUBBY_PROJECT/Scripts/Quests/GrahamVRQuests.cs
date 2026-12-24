using System;
using System.Collections.Generic;
using GrahamVR.Networking;
using UnityEngine;

namespace GrahamVR.Quests
{
	public static class GrahamVRQuests
	{
		[Serializable]
		public class Quest
		{
			public string id;

			public string text;

			public string item;

			public string itemName;

			public int goal;

			public int progress;

			public int gold;

			public bool claimed;

			public bool Done
			{
				get
				{
					// Rebuilt from native code (token 0x06000741, RVA 0x2F731F8)
					return progress >= goal;
				}
			}
		}

		private class NoticeRunner : MonoBehaviour
		{
			public static NoticeRunner Instance;

			private float next;

			private void Awake()
			{
				// Rebuilt from native code (token 0x06000743, RVA 0x2F75870)
				GrahamVRQuests.NoticeRunner.Instance = this;
			}

			private void Update()
			{
				// Rebuilt from native code (token 0x06000744, RVA 0x2F758C8)
				if (pending.Count == 0 || Time.realtimeSinceStartup < next)
				{
					return;
				}
				(string title, string text, GrahamVRPurchaseNotice.Kind kind) = pending.Dequeue();
				GrahamVRPurchaseNotice.Show(title, text, kind);
				next = Time.realtimeSinceStartup + 4f;
			}
		}

		private static readonly Dictionary<string, float> gap;

		private static readonly Dictionary<string, float> last;

		private static readonly Queue<(string, string, GrahamVRPurchaseNotice.Kind)> pending;

		public static List<Quest> List { get; private set; }

		public static int EndsIn { get; private set; }

		public static float FetchedAt { get; private set; }

		public static event Action Updated;

		public static void Report(string evt)
		{
			// Rebuilt from native code (token 0x06000737, RVA 0x2F74140)
			var num = 0f;
			if (!GrahamVR.Networking.GrahamVRPlayFab.LoggedIn) return;
			if (!GrahamVRQuests.gap.TryGetValue(evt, out var num2)) return;
			var realtimeSinceStartup = Time.realtimeSinceStartup;
			if (GrahamVRQuests.last.TryGetValue(evt, out num)) {
				if (realtimeSinceStartup - num < num2) return;
			}
			GrahamVRQuests.last[evt] = realtimeSinceStartup;
			if (!(GrahamVRQuests.List.Count < 1)) {
				if (!GrahamVRQuests.List.Exists(q => {
					bool flag = default;
					if (GrahamVRQuests.EventOf(q.id) != evt) {
						flag = false;
					} else {
						flag = q.progress < q.goal;
					}
					return flag;
				})) return;
			}
			var dictionary = new Dictionary<string, object>();
			dictionary.Add("evt", evt);
			GrahamVR.Networking.GrahamVRPlayFab.RunCloud("questEvent", dictionary, (ok, res) => {
				if (!ok) return;
				GrahamVRQuests.Read(res);
			});
		}

		public static void Refresh()
		{
			// Rebuilt from native code (token 0x06000738, RVA 0x2F72FC4)
			if (!GrahamVR.Networking.GrahamVRPlayFab.LoggedIn) return;
			var dictionary = new Dictionary<string, object>();
			GrahamVR.Networking.GrahamVRPlayFab.RunCloud("getQuests", dictionary, (ok, res) => {
				if (!ok) return;
				GrahamVRQuests.Read(res);
			});
		}

		public static void Claim(string id, Vector3 at)
		{
			// Rebuilt from native code (token 0x06000739, RVA 0x2F73A98)
			GrahamVRPlayFab.RunCloud("claimQuest", new Dictionary<string, object> { { "id", id } }, (ok, res) =>
			{
				if (res == null || !ok)
				{
					GrahamVRPurchaseNotice.Failed("Quest reward", "No connection", at);
					return;
				}
				Read(res);
				if (res.TryGetValue("paid", out object paid))
				{
					string extra = res.TryGetValue("gotItem", out object got) && got is string item && item.Length > 0 ? "\n+ " + item : "";
					GrahamVRPurchaseNotice.Show("REWARD CLAIMED", "+" + Convert.ToInt32(paid) + " GOLD" + extra, GrahamVRPurchaseNotice.Kind.Success, at);
					GrahamVRPlayFab.RefreshInventory();
				}
				else if (res.TryGetValue("error", out object error))
				{
					GrahamVRPurchaseNotice.Failed("Quest reward", error as string, at);
				}
			});
		}

		private static string EventOf(string id)
		{
			// Rebuilt from native code (token 0x0600073A, RVA 0x2F7456C)
			string text;
			if (id != "play_short") {
				text = ((id == "recycle_short") ? "recycle" : id);
			} else {
				text = "play";
			}
			return text;
		}

		private static void Read(Dictionary<string, object> res)
		{
			// Rebuilt from native code (token 0x0600073B, RVA 0x2F74620)
			if (res == null || !res.TryGetValue("quests", out object raw) || !(raw is IList<object> items))
			{
				return;
			}
			List<Quest> list = new List<Quest>();
			foreach (object entry in items)
			{
				if (!(entry is IDictionary<string, object> d))
				{
					continue;
				}
				list.Add(new Quest
				{
					id = Str(d, "id"),
					text = Str(d, "text"),
					item = Str(d, "item"),
					itemName = Str(d, "itemName"),
					goal = Int(d, "goal"),
					progress = Int(d, "progress"),
					gold = Int(d, "gold"),
					claimed = d.TryGetValue("claimed", out object claimed) && claimed is bool flag && flag
				});
			}
			Notify(res.TryGetValue("week", out object week) ? Convert.ToInt32(week) : -1, list);
			List = list;
			EndsIn = res.TryGetValue("endsIn", out object endsIn) ? Convert.ToInt32(endsIn) : 0;
			FetchedAt = Time.realtimeSinceStartup;
			Updated?.Invoke();
		}

		private static void Notify(int week, List<Quest> list)
		{
			// Rebuilt from native code (token 0x0600073C, RVA 0x2F75098)
			if (week < 0)
			{
				return;
			}
			if (PlayerPrefs.GetInt("Quests_SeenWeek", -1) != week)
			{
				PlayerPrefs.SetInt("Quests_SeenWeek", week);
				PlayerPrefs.DeleteKey("Quests_Done");
				PlayerPrefs.Save();
				Queue("NEW QUESTS", list.Count + " new weekly quests at the Quest Board!", GrahamVRPurchaseNotice.Kind.Info);
			}
			string done = PlayerPrefs.GetString("Quests_Done", "");
			bool changed = false;
			foreach (Quest q in list)
			{
				if (!q.Done || q.claimed || done.Contains("|" + q.id + "|"))
				{
					continue;
				}
				done = done + "|" + q.id + "|";
				Queue("QUEST COMPLETE", q.text + " - claim " + q.gold + " GOLD at the Quest Board", GrahamVRPurchaseNotice.Kind.Success);
				changed = true;
			}
			if (changed)
			{
				PlayerPrefs.SetString("Quests_Done", done);
				PlayerPrefs.Save();
			}
		}

		private static void Queue(string title, string text, GrahamVRPurchaseNotice.Kind kind)
		{
			// Rebuilt from native code (token 0x0600073D, RVA 0x2F7547C)
			GrahamVRQuests.pending.Enqueue(new System.ValueTuple<string, string, GrahamVRPurchaseNotice.Kind>(title, text, kind));
			if (NoticeRunner.Instance != null) return;
			var gameObject = new GameObject("[Quest Notices]");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			gameObject.AddComponent<NoticeRunner>();
		}

		private static string Str(IDictionary<string, object> d, string k)
		{
			// Rebuilt from native code (token 0x0600073E, RVA 0x2F74EA8)
			return d.TryGetValue(k, out object v) && v != null ? v.ToString() : "";
		}

		private static int Int(IDictionary<string, object> d, string k)
		{
			// Rebuilt from native code (token 0x0600073F, RVA 0x2F74F98)
			return d.TryGetValue(k, out object v) && v != null ? Convert.ToInt32(v) : 0;
		}

		static GrahamVRQuests()
		{
			// Rebuilt from native code (token 0x06000740, RVA 0x2F75638)
			GrahamVRQuests.List = new System.Collections.Generic.List<Quest>();
			var dictionary = new Dictionary<string, float>();
			dictionary.Add("meet_monster", 31f);
			dictionary.Add("caught", 21f);
			dictionary.Add("generator", 31f);
			dictionary.Add("escape", 61f);
			GrahamVRQuests.gap = dictionary;
			GrahamVRQuests.last = new Dictionary<string, float>();
			GrahamVRQuests.pending = new System.Collections.Generic.Queue<System.ValueTuple<string, string, GrahamVRPurchaseNotice.Kind>>();
		}
	}
}
