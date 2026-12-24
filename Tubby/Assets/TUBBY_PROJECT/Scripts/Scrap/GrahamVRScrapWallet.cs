using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace GrahamVR.Scrap
{
	public static class GrahamVRScrapWallet
	{
		public static bool Online
		{
			get
			{
				// Rebuilt from native code (token 0x06000701, RVA 0x2F708D4)
				return GrahamVR.Networking.GrahamVRPlayFab.LoggedIn;
			}
		}

		public static int Balance
		{
			get
			{
				// Rebuilt from native code (token 0x06000702, RVA 0x2F6C8F4)
				return GrahamVR.Networking.GrahamVRPlayFab.Scrap;
			}
		}

		public static bool Busy { get; private set; }

		public static event Action Changed;

		static GrahamVRScrapWallet()
		{
			// Rebuilt from native code (token 0x06000700, RVA 0x2F70804)
			GrahamVR.Networking.GrahamVRPlayFab.Changed += () => GrahamVRScrapWallet.Changed?.Invoke();
		}

		public static void Recycle(GrahamVRScrap.Kind kind, int shownValue, Action<int> done = null)
		{
			// Rebuilt from native code (token 0x06000705, RVA 0x2F6BC04)
			if (!GrahamVRScrapWallet.Online) {
				if ((object)done == null) return;
				done.Invoke(0); return;
			}
			var dictionary = new Dictionary<string, object>();
			dictionary.Add("kind", ((GrahamVRScrap.Kind)kind).ToString());
			GrahamVR.Networking.GrahamVRPlayFab.RunCloud("recycleScrap", dictionary, (ok, res) => {
				string text = default;
				int num = default;
				if (!ok) {
					num = 0;
				} else {
					var num2 = GrahamVRScrapWallet.Int(res, "added", 0);
					GrahamVR.Networking.GrahamVRPlayFab.ApplyScrap(GrahamVRScrapWallet.Int(res, "scrap", -1));
					if (!res.ContainsKey("error")) {
						num = num2;
					} else {
						var obj = res["error"];
						if (obj == null) {
							text = null;
						} else {
							text = obj.ToString();
						}
						UnityEngine.Debug.LogWarning("[Scrap] Recycle: " + text);
						num = num2;
					}
				}
				done?.Invoke(num);
			});
		}

		public static void Buy(string item, int shownPrice, Action<bool, string> done)
		{
			// Rebuilt from native code (token 0x06000706, RVA 0x2F6DEBC)
			if (Busy)
			{
				done(false, "ONE SEC...");
				return;
			}
			if (!Online)
			{
				done(false, "NOT SIGNED IN");
				return;
			}
			if (Balance < shownPrice)
			{
				done(false, "NEED " + (shownPrice - Balance) + " MORE SCRAP");
				return;
			}
			Busy = true;
			GrahamVR.Networking.GrahamVRPlayFab.RunCloud("buyScrapItem", new Dictionary<string, object> { { "item", item } }, (ok, res) =>
			{
				Busy = false;
				if (!ok)
				{
					done(false, "NO CONNECTION");
					return;
				}
				GrahamVR.Networking.GrahamVRPlayFab.ApplyScrap(Int(res, "scrap", -1));
				if (res.TryGetValue("bought", out object bought) && bought is bool flag && flag)
				{
					done(true, null);
					return;
				}
				int need = Int(res, "need");
				done(false, need > 0 ? "NEED " + need + " MORE SCRAP" : (res.TryGetValue("error", out object error) ? error.ToString().ToUpper() : "CAN'T BUY THAT"));
			});
		}

		private static int Int(Dictionary<string, object> d, string key, int fallback = 0)
		{
			// Rebuilt from native code (token 0x06000707, RVA 0x2F709EC)
			int num;
			object obj = default;
			int num2 = 0;
			if (d == null) {
				num = fallback;
			} else if (!d.TryGetValue(key, out obj)) {
				num = fallback;
			} else if (obj == null) {
				num = fallback;
			} else {
				num = (Int32.TryParse(obj.ToString(), out num2) ? num2 : fallback);
			}
			return num;
		}
	}
}
