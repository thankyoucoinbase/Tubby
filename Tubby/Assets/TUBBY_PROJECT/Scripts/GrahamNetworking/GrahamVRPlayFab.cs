using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using PlayFab.ClientModels;
using UnityEngine;

namespace GrahamVR.Networking
{
	public class GrahamVRPlayFab : MonoBehaviour
	{
		public const string CatalogVersion = "Main";

		public static readonly GetPlayerCombinedInfoRequestParams LoginInfo;

		private static readonly HashSet<string> pending;

		private static bool needSync;

		private static bool inventoryStale;

		private static float syncStarted;

		private static int syncRun;

		private static readonly List<Action<bool>> syncWaiters;

		private static readonly float[] RetryAfter;

		private static bool syncAgain;

		public static GrahamVRPlayFab Instance { get; private set; }

		public static string PlayFabId { get; private set; }

		public static string Status { get; private set; }

		public static bool LoggedIn
		{
			get
			{
				// Rebuilt from native code (token 0x06000A27, RVA 0x2FB877C)
				return PlayFab.PlayFabClientAPI.IsClientLoggedIn();
			}
		}

		public static List<ItemInstance> OwnedItems { get; private set; }

		public static List<CatalogItem> Catalog { get; private set; }

		public static int Gold { get; private set; }

		public static int Scrap { get; private set; }

		public static bool IsModerator
		{
			get
			{
				// Rebuilt from native code (token 0x06000A34, RVA 0x2FB8E14)
				return GrahamVRPlayFab.Owns("MODERATOR");
			}
		}

		public static bool IsVIP
		{
			get
			{
				// Rebuilt from native code (token 0x06000A35, RVA 0x2FB9014)
				return GrahamVRPlayFab.Owns("VIP");
			}
		}

		public static bool Syncing { get; private set; }

		private static string PendingKey
		{
			get
			{
				// Rebuilt from native code (token 0x06000A4A, RVA 0x2FBB288)
				return "GrahamIAP.Pending." + GrahamVRPlayFab.PlayFabId;
			}
		}

		private static bool MetaReady
		{
			get
			{
				// Rebuilt from native code (token 0x06000A4E, RVA 0x2FBB49C)
				GrahamVRMetaAuth auth = GrahamVRMetaAuth.Instance;
				return auth != null && !string.IsNullOrEmpty(auth.MetaUserId) && !auth.MetaUserId.StartsWith("EDITOR_") && Oculus.Platform.Core.IsInitialized();
			}
		}

		public static event Action Changed;

		public static event Action InventoryUpdated;

		public static event Action<string> DateGiftReceived;

		public static event Action<string[]> ItemsRemoved;

		public static event Action<string> RandomBundleOpened;

		public static event Action<int> GoldPacksRedeemed;

		public static bool Owns(string itemId)
		{
			// Rebuilt from native code (token 0x06000A36, RVA 0x2FB8E78)
			if (String.IsNullOrEmpty(itemId)) {
				return false;
			}
			if (GrahamVRPlayFab.OwnedItems == null) {
				return false;
			}
			return System.Linq.Enumerable.Any<ItemInstance>(GrahamVRPlayFab.OwnedItems, i => {
				if (i == null) {
					return false;
				}
				return String.Equals(i.ItemId, itemId, StringComparison.OrdinalIgnoreCase);
			});
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Boot()
		{
			// Rebuilt from native code (token 0x06000A37, RVA 0x2FB9080)
			if (GrahamVRPlayFab.Instance == null) {
				var gameObject = new GameObject("[Graham PlayFab]");
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				GrahamVRPlayFab.Instance = gameObject.AddComponent<GrahamVRPlayFab>();
			}
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x06000A38, RVA 0x2FB9234)
			GrahamVRPlayFab.Set((String.IsNullOrEmpty(PlayFab.PlayFabSettings.staticSettings.TitleId) ? "No PlayFab Title ID set" : "Signing in..."));
			StartCoroutine(FinishPurchases());
		}

		public void OnSignedIn(LoginResult r)
		{
			// Rebuilt from native code (token 0x06000A39, RVA 0x2FB943C)
			GrahamVRPlayFab.PlayFabId = r.PlayFabId;
			var infoResultPayload = r.InfoResultPayload;
			List<ItemInstance> userInventory;
			if (infoResultPayload != null) {
				if (infoResultPayload.UserInventory != null) {
					userInventory = infoResultPayload.UserInventory;
				} else {
					userInventory = new List<ItemInstance>();
				}
				GrahamVRPlayFab.OwnedItems = userInventory;
				GrahamVRPlayFab.ReadCurrency(infoResultPayload.UserVirtualCurrency);
			}
			GrahamVRPlayFab.Set("Signed in");
			GrahamVRPlayFab.InventoryUpdated?.Invoke();
			LoadCatalog();
			GrahamVRPlayFab.LoadPending();
			GrahamVRPlayFab.needSync = true;
			GrahamVRPlayFab.SyncMetaPurchases(null);
			CancelInvoke("CheckDateGifts");
			InvokeRepeating("CheckDateGifts", 3f, 600f);
		}

		private void CheckDateGifts()
		{
			// Rebuilt from native code (token 0x06000A3A, RVA 0x2FBA010)
			GrahamVRPlayFab.ClaimDateGifts(null);
		}

		public static void ClaimDateGifts(Action<string[]> done = null)
		{
			// Rebuilt from native code (token 0x06000A3D, RVA 0x2FBA060)
			if (!LoggedIn)
			{
				done?.Invoke(new string[0]);
				return;
			}
			int offset = (int)Math.Round(TimeZoneInfo.Local.GetUtcOffset(DateTime.UtcNow).TotalMinutes);
			RunCloud("claimDateGifts", new Dictionary<string, object> { { "utcOffsetMinutes", offset } }, (ok, res) =>
			{
				List<string> got = new List<string>();
				List<string[]> notices = new List<string[]>();
				if (res != null && ok && res.TryGetValue("granted", out object granted) && granted is IList<object> list)
				{
					foreach (object entry in list)
					{
						if (!(entry is IDictionary<string, object> gift) || !gift.TryGetValue("item", out object item) || item == null)
						{
							continue;
						}
						got.Add(item.ToString());
						notices.Add(new string[2]
						{
							gift.TryGetValue("title", out object title) ? title?.ToString() : "GIFT",
							gift.TryGetValue("text", out object text) ? text?.ToString() : item.ToString()
						});
					}
				}
				if (got.Count == 0)
				{
					done?.Invoke(new string[0]);
					return;
				}
				RefreshInventory(() =>
				{
					for (int i = 0; i < got.Count; i++)
					{
						GrahamVRPurchaseNotice.Show(notices[i][0], notices[i][1], GrahamVRPurchaseNotice.Kind.Success);
						DateGiftReceived?.Invoke(got[i]);
					}
					done?.Invoke(got.ToArray());
				});
			});
		}

		private void LoadCatalog()
		{
			// Rebuilt from native code (token 0x06000A3E, RVA 0x2FB97BC)
			var getCatalogItemsRequest = new GetCatalogItemsRequest { CatalogVersion = "Main" };
			PlayFab.PlayFabClientAPI.GetCatalogItems(getCatalogItemsRequest, r => {
				List<PlayFab.ClientModels.CatalogItem> catalog = default;
				if (r.Catalog != null) {
					catalog = r.Catalog;
				} else {
					catalog = new List<PlayFab.ClientModels.CatalogItem>();
				}
				GrahamVRPlayFab.Catalog = catalog;
				GrahamVRPlayFab.InventoryUpdated?.Invoke();
			}, e => UnityEngine.Debug.LogWarning("[Graham PlayFab] Catalog: " + e.ErrorMessage), null, null);
		}

		public static void RefreshInventory(Action onComplete = null)
		{
			// Rebuilt from native code (token 0x06000A3F, RVA 0x2FBA7A4)
			GrahamVRPlayFab.RefreshInventory(onComplete, 0);
		}

		private static void RefreshInventory(Action onComplete, int attempt)
		{
			// Rebuilt from native code (token 0x06000A40, RVA 0x2FBA7FC)
			if (!GrahamVRPlayFab.LoggedIn) {
				if ((object)onComplete == null) return;
				onComplete.Invoke(); return;
			}
			PlayFab.PlayFabClientAPI.GetUserInventory(new GetUserInventoryRequest(), r => {
				List<ItemInstance> inventory = default;
				if (r.Inventory != null) {
					inventory = r.Inventory;
				} else {
					inventory = new List<ItemInstance>();
				}
				GrahamVRPlayFab.OwnedItems = inventory;
				GrahamVRPlayFab.ReadCurrency(r.VirtualCurrency);
				GrahamVRPlayFab.inventoryStale = false;
				GrahamVRPlayFab.InventoryUpdated?.Invoke();
				GrahamVRPlayFab.Changed?.Invoke();
				onComplete?.Invoke();
			}, e => {
				UnityEngine.Debug.LogWarning("[Graham PlayFab] Inventory: " + e.ErrorMessage);
				if (!(attempt > 2)) {
					if (GrahamVRPlayFab.Instance != null) {
						var num = attempt;
						var instance = GrahamVRPlayFab.Instance;
						var enumerator = GrahamVRPlayFab.Later((float)(num + 1) * 1.5f, () => GrahamVRPlayFab.RefreshInventory(onComplete, attempt + 1));
						instance.StartCoroutine(enumerator); return;
					}
				}
				GrahamVRPlayFab.inventoryStale = true;
				onComplete?.Invoke();
			}, null, null);
		}

		public static void PurchaseItem(string itemId, int price, Action<bool> onComplete = null)
		{
			// Rebuilt from native code (token 0x06000A41, RVA 0x2FBA9D0)
			if (!GrahamVRPlayFab.LoggedIn) {
				if ((object)onComplete == null) return;
				onComplete.Invoke(false); return;
			}
			PlayFab.PlayFabClientAPI.PurchaseItem(new PurchaseItemRequest { ItemId = itemId, Price = price, VirtualCurrency = "GD", CatalogVersion = "Main" }, r => GrahamVRPlayFab.RefreshInventory(() => onComplete?.Invoke(true)), e => {
				UnityEngine.Debug.LogWarning("[Graham PlayFab] Purchase: " + e.ErrorMessage);
				onComplete?.Invoke(false);
			}, null, null);
		}

		private static void LoadPending()
		{
			// Rebuilt from native code (token 0x06000A4B, RVA 0x2FB99B8)
			var array = PlayerPrefs.GetString(GrahamVRPlayFab.PendingKey, "").Split(',', StringSplitOptions.None);
			for (int local = 0; local < array.Length; local++) {
				if (!(array[(int)local].Length < 1)) {
					GrahamVRPlayFab.pending.Add(array[(int)local]);
				}
			}
		}

		private static void SavePending()
		{
			// Rebuilt from native code (token 0x06000A4C, RVA 0x2FBB32C)
			if (!String.IsNullOrEmpty(GrahamVRPlayFab.PlayFabId)) {
				if (GrahamVRPlayFab.pending.Count == 0) {
					PlayerPrefs.DeleteKey(GrahamVRPlayFab.PendingKey);
				} else {
					PlayerPrefs.SetString(GrahamVRPlayFab.PendingKey, String.Join(",", GrahamVRPlayFab.pending));
				}
				PlayerPrefs.Save();
			}
		}

		private IEnumerator FinishPurchases()
		{
			// Rebuilt from native code (token 0x06000A4D, RVA 0x2FB93E4)
			// Iterator rebuilt from _FinishPurchases_d__77.MoveNext.
			var wait = 20f;
			float num = 20f;
			while (true) {
				yield return new WaitForSecondsRealtime(num);
				if (!GrahamVRPlayFab.LoggedIn) {
					wait = 20f;
					num = 20f;
				} else {
					if (GrahamVRPlayFab.inventoryStale) {
						GrahamVRPlayFab.RefreshInventory(null);
					}
					if (GrahamVRPlayFab.needSync || !(GrahamVRPlayFab.pending.Count < 1)) {
						GrahamVRPlayFab.SyncMetaPurchases(null);
						var minResult = System.Math.Min(wait + wait, 300f);
						wait = minResult;
						num = minResult;
					} else {
						wait = 20f;
						num = 20f;
					}
				}
			}
		}

		private static IEnumerator Later(float seconds, Action then)
		{
			// Rebuilt from native code (token 0x06000A4F, RVA 0x2FBB5E4)
			// Iterator rebuilt from _Later_d__83.MoveNext.
			yield return new WaitForSecondsRealtime(seconds);
			then.Invoke();
		}

		private static void AskServer(string fn, Func<Dictionary<string, object>, bool> good, Action<Dictionary<string, object>> done, int attempt = 0)
		{
			// Rebuilt from native code (token 0x06000A50, RVA 0x2FBB688)
			Action<Dictionary<string, object>> answer = default;
			if (!GrahamVRPlayFab.LoggedIn) {
				done.Invoke(null); return;
			}
			if (!GrahamVRPlayFab.MetaReady) {
				done.Invoke(null); return;
			}
			answer = res => {
				if (res != null) {
					if (good.Invoke(res)) {
						done.Invoke(res); return;
					}
				}
				if (attempt >= GrahamVRPlayFab.RetryAfter.Length) {
					done.Invoke(res); return;
				}
				if (GrahamVRPlayFab.Instance != null) {
					var instance = GrahamVRPlayFab.Instance;
					var num = GrahamVRPlayFab.RetryAfter[attempt];
					var enumerator = GrahamVRPlayFab.Later(num, () => GrahamVRPlayFab.AskServer(fn, good, done, attempt + 1));
					instance.StartCoroutine(enumerator); return;
				}
				done.Invoke(res);
			};
			GrahamVRMetaAuth.Instance.GetUserProof(proof => {
				if (!String.IsNullOrEmpty(proof)) {
					var text = fn;
					var dictionary = new Dictionary<string, object>();
					dictionary.Add("metaUserId", GrahamVRMetaAuth.Instance.MetaUserId);
					dictionary.Add("nonce", proof);
					GrahamVRPlayFab.RunCloud(text, dictionary, (ok, res) => answer.Invoke((ok ? res : null))); return;
				}
				answer.Invoke(null);
			});
		}

		private static bool Flag(Dictionary<string, object> res, string key)
		{
			// Rebuilt from native code (token 0x06000A51, RVA 0x2FBB88C)
			return res.TryGetValue(key, out object value) && value is bool flag && flag;
		}

		private static string[] Strings(Dictionary<string, object> res, string key)
		{
			// Rebuilt from native code (token 0x06000A52, RVA 0x2FBB938)
			if (res.TryGetValue(key, out object value) && value is IList<object> list)
			{
				return list.Where(x => x != null).Select(x => x.ToString()).ToArray();
			}
			return new string[0];
		}

		public static void GrantPurchase(string sku, Action<bool> done = null)
		{
			// Rebuilt from native code (token 0x06000A53, RVA 0x2FBBB98)
			Action<bool> action = default;
			if (!String.IsNullOrEmpty(sku)) {
				GrahamVRPlayFab.pending.Add(sku);
				GrahamVRPlayFab.SavePending();
			}
			if ((object)done == null) {
				action = null;
			} else {
				action = ok => {
					bool flag = default;
					var action = done;
					if (!ok) {
						flag = false;
					} else {
						flag = !GrahamVRPlayFab.pending.Contains(sku);
					}
					action.Invoke(flag);
				};
			}
			GrahamVRPlayFab.SyncMetaPurchases(action);
		}

		public static void SyncMetaPurchases(Action<bool> done = null)
		{
			// Rebuilt from native code (token 0x06000A54, RVA 0x2FB9AD4)
			if (done != null)
			{
				syncWaiters.Add(done);
			}
			if (Syncing && Time.realtimeSinceStartup - syncStarted < 120f)
			{
				syncAgain = true;
				return;
			}
			Action<bool>[] waiters = syncWaiters.ToArray();
			syncWaiters.Clear();
			syncAgain = false;
			if (!LoggedIn || !MetaReady)
			{
				needSync = true;
				Syncing = false;
				foreach (Action<bool> waiter in waiters)
				{
					waiter(false);
				}
				return;
			}
			Syncing = true;
			syncStarted = Time.realtimeSinceStartup;
			int run = ++syncRun;
			string[] expected = pending.ToArray();
			Func<Dictionary<string, object>, bool> complete = r => r != null && (!r.ContainsKey("complete") || Flag(r, "complete"));
			AskServer("syncMetaPurchases", res => complete(res) && expected.All(Strings(res, "ownedSkus").Contains), res => RefreshInventory(() =>
			{
				bool ok = complete(res);
				if (ok)
				{
					string[] owned = Strings(res, "ownedSkus");
					string[] unknown = Strings(res, "unknownSkus");
					foreach (string sku in expected)
					{
						if (owned.Contains(sku) && !unknown.Contains(sku))
						{
							pending.Remove(sku);
						}
					}
					SavePending();
				}
				if (run == syncRun)
				{
					Syncing = false;
					needSync = !ok;
				}
				if (res != null)
				{
					string[] removed = Strings(res, "removed");
					if (removed.Length != 0)
					{
						ItemsRemoved?.Invoke(removed);
					}
				}
				foreach (Action<bool> waiter in waiters)
				{
					waiter(ok);
				}
				if (res != null && Flag(res, "unopenedRandom"))
				{
					RedeemRandomBundle(null);
				}
				if (res != null && Flag(res, "unredeemedGold"))
				{
					RedeemGoldPacks(null);
				}
				if (run == syncRun && syncAgain)
				{
					syncAgain = false;
					SyncMetaPurchases(null);
				}
			}));
		}

		public static void RedeemRandomBundle(Action<string> done)
		{
			// Rebuilt from native code (token 0x06000A55, RVA 0x2FBBD08)
			string prize = null;
			GrahamVRPlayFab.AskServer("redeemRandomBundle", res => {
				object obj = default;
				bool flag = default;
				object obj2 = default;
				if (!res.TryGetValue("prize", out obj2) || obj2 == null) {
					obj = null;
				} else {
					obj = (obj2.GetType() == typeof(string) ? obj2 : null);
				}
				prize = (string)obj;
				if (prize == null) {
					flag = (object)done == null;
				} else {
					flag = true;
				}
				return flag;
			}, res => {
				if (prize == null) {
					if (res != null) {
						if ((object)done == null) return;
					}
					GrahamVRPlayFab.needSync = true;
					if ((object)done == null) return;
					done.Invoke(null); return;
				}
				GrahamVRPlayFab.RefreshInventory(() => {
					GrahamVRPlayFab.RandomBundleOpened?.Invoke(prize);
					done?.Invoke(prize);
				});
			}, 0);
		}

		public static void RedeemGoldPacks(Action<int> done)
		{
			// Rebuilt from native code (token 0x06000A56, RVA 0x2FBBE74)
			int gold = 0;
			GrahamVRPlayFab.AskServer("redeemGoldPacks", res => {
				int num = default;
				bool flag = default;
				object obj = default;
				if (!res.TryGetValue("gold", out obj) || obj == null) {
					num = 0;
				} else {
					num = Convert.ToInt32(obj);
				}
				gold = num;
				if (num <= 0) {
					flag = (object)done == null;
				} else {
					flag = true;
				}
				return flag;
			}, res => {
				if (gold <= 0) {
					if (res != null) {
						if ((object)done == null) return;
					}
					GrahamVRPlayFab.needSync = true;
					if ((object)done == null) return;
					done.Invoke(0); return;
				}
				GrahamVRPlayFab.RefreshInventory(() => {
					GrahamVRPlayFab.GoldPacksRedeemed?.Invoke(gold);
					done?.Invoke(gold);
				});
			}, 0);
		}

		public static void RunCloud(string fn, Dictionary<string, object> args, Action<bool, Dictionary<string, object>> done)
		{
			// Rebuilt from native code (token 0x06000A57, RVA 0x2FBA5B8)
			var executeCloudScriptRequest = new ExecuteCloudScriptRequest { FunctionName = fn, FunctionParameter = args };
			Nullable<bool> nullable = new Nullable<bool>(true);
			executeCloudScriptRequest.GeneratePlayStreamEvent = nullable;
			PlayFab.PlayFabClientAPI.ExecuteCloudScript(executeCloudScriptRequest, r => {
				Dictionary<string, object> dictionary = default;
				bool num = default;
				Dictionary<string, object> dictionary2 = default;
				if (r.Error == null) {
					try {
						var plugin = PlayFab.PluginManager.GetPlugin<PlayFab.ISerializerPlugin>(PlayFab.PluginContract.PlayFab_Serializer, "");
						if (r.FunctionResult == null) {
							dictionary = new Dictionary<string, object>();
						} else {
							dictionary = plugin.DeserializeObject<Dictionary<string, object>>(plugin.SerializeObject(r.FunctionResult));
						}
					} catch {
						dictionary = new Dictionary<string, object>();
					}
					num = true;
					dictionary2 = dictionary;
				} else {
					UnityEngine.Debug.LogWarning("[Graham PlayFab] " + fn + ": " + r.Error.Error + " " + r.Error.Message);
					num = false;
					dictionary2 = null;
				}
				done.Invoke(num, dictionary2);
			}, e => {
				UnityEngine.Debug.LogWarning("[Graham PlayFab] " + fn + ": " + e.ErrorMessage);
				done.Invoke(false, null);
			}, null, null);
		}

		private static void ReadCurrency(Dictionary<string, int> vc)
		{
			// Rebuilt from native code (token 0x06000A58, RVA 0x2FB9648)
			if (vc == null) return;
			GrahamVRPlayFab.Gold = (vc.TryGetValue("GD", out var num2) ? num2 : 0);
			int num = 0;
			GrahamVRPlayFab.Scrap = (vc.TryGetValue("SP", out num) ? num : 0);
		}

		public static void ApplyScrap(int balance)
		{
			// Rebuilt from native code (token 0x06000A59, RVA 0x2FBBFDC)
			if (balance < 0) return;
			if (GrahamVRPlayFab.Scrap == balance) return;
			GrahamVRPlayFab.Scrap = balance;
			GrahamVRPlayFab.Changed?.Invoke();
		}

		private static void Set(string s)
		{
			// Rebuilt from native code (token 0x06000A5A, RVA 0x2FB9328)
			GrahamVRPlayFab.Status = s;
			GrahamVRPlayFab.Changed?.Invoke();
		}

		static GrahamVRPlayFab()
		{
			// Rebuilt from native code (token 0x06000A5C, RVA 0x2FBC0E4)
			GrahamVRPlayFab.Status = "Not signed in";
			GrahamVRPlayFab.OwnedItems = new List<ItemInstance>();
			GrahamVRPlayFab.Catalog = new List<PlayFab.ClientModels.CatalogItem>();
			GrahamVRPlayFab.LoginInfo = new GetPlayerCombinedInfoRequestParams { GetUserAccountInfo = true, GetPlayerProfile = true, GetUserInventory = true, GetUserVirtualCurrency = true };
			GrahamVRPlayFab.pending = new HashSet<string>();
			GrahamVRPlayFab.syncWaiters = new List<Action<bool>>();
			GrahamVRPlayFab.RetryAfter = new float[] { 1.5f, 3f, 5f, 8f };
		}
	}
}
