using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Oculus.Platform;
using Oculus.Platform.Models;
using UnityEngine;

namespace GrahamVR.Networking
{
	public class GrahamVRMetaStore : MonoBehaviour
	{
		private static readonly HashSet<string> wanted;

		private static readonly Dictionary<string, string> prices;

		private static readonly HashSet<string> owned;

		private static readonly HashSet<string> notSold;

		private static GrahamVRMetaStore instance;

		private static bool purchasesKnown;

		public static event Action Changed;

		public static bool TryPrice(string sku, out string price)
		{
			// Rebuilt from native code (token 0x06000971, RVA 0x2F98A18)
			price = null;
			if (!String.IsNullOrEmpty(sku)) {
				return GrahamVRMetaStore.prices.TryGetValue(sku, out price);
			}
			return false;
		}

		public static bool Owns(string sku)
		{
			// Rebuilt from native code (token 0x06000972, RVA 0x2FA2FF8)
			if (!String.IsNullOrEmpty(sku)) {
				return GrahamVRMetaStore.owned.Contains(sku);
			}
			return false;
		}

		public static bool NotSold(string sku)
		{
			// Rebuilt from native code (token 0x06000973, RVA 0x2FA30E0)
			if (!String.IsNullOrEmpty(sku)) {
				return GrahamVRMetaStore.notSold.Contains(sku);
			}
			return false;
		}

		public static void MarkOwned(string sku)
		{
			// Rebuilt from native code (token 0x06000974, RVA 0x2FA3720)
			if (!String.IsNullOrEmpty(sku)) {
				GrahamVRMetaStore.owned.Add(sku);
			}
		}

		public static void Want(params string[] skus)
		{
			// Rebuilt from native code (token 0x06000975, RVA 0x2F96F20)
			if (!(skus.Length < 1)) {
				var local = 0;
				var num = skus.Length & 0xFFFFFFFF;
				while (true) {
					var text = skus[local];
					if (!String.IsNullOrWhiteSpace(text)) {
						GrahamVRMetaStore.wanted.Add(text);
					}
					if (local + 1 < (int)skus.Length) {
						local++;
						num = skus.Length;
						continue;
					}
					break;
				}
			}
			if (GrahamVRMetaStore.instance == null) {
				var gameObject = new GameObject("[Graham Meta Store]");
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				GrahamVRMetaStore.instance = gameObject.AddComponent<GrahamVRMetaStore>();
			}
		}

		private IEnumerator Start()
		{
			// Rebuilt from native code (token 0x06000976, RVA 0x2FA9BF0; MoveNext 0x2FAAD70)
			yield return null;
			float wait = 2f;
			while (true) {
				string[] missing = wanted.Where(s => !prices.ContainsKey(s) && !notSold.Contains(s)).ToArray();
				bool failed = false;
				if ((missing.Length != 0 || !purchasesKnown) && !Ready()) {
					yield return new WaitForSecondsRealtime(0.5f);
					continue;
				}
				if (!purchasesKnown) {
					bool? ok = null;
					IAP.GetViewerPurchases().OnComplete(m => OnPurchases(m, r => ok = r));
					float end = Time.realtimeSinceStartup + 20f;
					while (!ok.HasValue && Time.realtimeSinceStartup < end) {
						yield return null;
					}
					if (ok == true) {
						purchasesKnown = true;
						Changed?.Invoke();
					} else {
						failed = true;
					}
				}
				if (missing.Length != 0) {
					bool? ok = null;
					IAP.GetProductsBySKU(missing).OnComplete(m => OnProducts(m, r => ok = r));
					float end = Time.realtimeSinceStartup + 20f;
					while (!ok.HasValue && Time.realtimeSinceStartup < end) {
						yield return null;
					}
					if (ok == true) {
						foreach (string sku in missing) {
							if (!prices.ContainsKey(sku)) {
								notSold.Add(sku);
								Debug.LogWarning("[Graham IAP] Meta has no product called " + sku);
							}
						}
						Changed?.Invoke();
					} else {
						failed = true;
					}
				}
				if (failed) {
					yield return new WaitForSecondsRealtime(wait);
					wait = Math.Min(wait + wait, 30f);
					continue;
				}
				wait = 2f;
				float until = Time.realtimeSinceStartup + 120f;
				while (Time.realtimeSinceStartup < until && wanted.All(s => prices.ContainsKey(s) || notSold.Contains(s))) {
					yield return new WaitForSecondsRealtime(0.5f);
				}
				if (Time.realtimeSinceStartup >= until) {
					notSold.Clear();
				}
			}
		}

		private static bool Ready()
		{
			// Rebuilt from native code (token 0x06000977, RVA 0x2FA9C70)
			GrahamVRMetaAuth auth = GrahamVRMetaAuth.Instance;
			return Core.IsInitialized() && auth != null && !String.IsNullOrEmpty(auth.MetaUserId);
		}

		private static void OnPurchases(Message<PurchaseList> msg, Action<bool> done)
		{
			// Rebuilt from native code (token 0x06000978, RVA 0x2FA9D8C)
			if (!msg.IsError) {
				foreach (var current in msg.Data) {
					GrahamVRMetaStore.owned.Add(current.Sku);
				}
				if (!msg.Data.HasNextPage) {
					done.Invoke(true);
					return;
				}
				IAP.GetNextPurchaseListPage(msg.Data).OnComplete(m => GrahamVRMetaStore.OnPurchases(m, done));
				return;
				return;
			}
			Debug.LogWarning("[Graham IAP] Purchases: " + msg.GetError().Message);
			done.Invoke(false);
		}

		private static void OnProducts(Message<ProductList> msg, Action<bool> done)
		{
			// Rebuilt from native code (token 0x06000979, RVA 0x2FAA230)
			if (!msg.IsError) {
				foreach (var current in msg.Data) {
					GrahamVRMetaStore.prices[current.Sku] = current.FormattedPrice;
				}
				if (!msg.Data.HasNextPage) {
					done.Invoke(true);
					return;
				}
				IAP.GetNextProductListPage(msg.Data).OnComplete(m => GrahamVRMetaStore.OnProducts(m, done));
				return;
				return;
			}
			Debug.LogWarning("[Graham IAP] Prices: " + msg.GetError().Message);
			done.Invoke(false);
		}

		static GrahamVRMetaStore()
		{
			// Rebuilt from native code (token 0x0600097B, RVA 0x2FAA6E0)
			GrahamVRMetaStore.wanted = new HashSet<string>();
			GrahamVRMetaStore.prices = new Dictionary<string, string>();
			GrahamVRMetaStore.owned = new HashSet<string>();
			GrahamVRMetaStore.notSold = new HashSet<string>();
		}
	}
}
