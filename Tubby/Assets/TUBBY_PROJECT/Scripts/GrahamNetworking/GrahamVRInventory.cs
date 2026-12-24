using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace GrahamVR.Networking
{
	public static class GrahamVRInventory
	{
		public static IEnumerable<string> All
		{
			get
			{
				// Rebuilt from native code (token 0x06000924, RVA 0x2FA3E84)
				var ownedItems = GrahamVRPlayFab.OwnedItems;
				var enumerable = System.Linq.Enumerable.Where<PlayFab.ClientModels.ItemInstance>(ownedItems, i => (i != null));
				return System.Linq.Enumerable.Select<PlayFab.ClientModels.ItemInstance, string>(enumerable, i => i.ItemId);
			}
		}

		public static event Action OnChanged;

		static GrahamVRInventory()
		{
			// Rebuilt from native code (token 0x06000922, RVA 0x2FA3D8C)
			GrahamVRPlayFab.InventoryUpdated += () => GrahamVRInventory.OnChanged?.Invoke();
			UnityEngine.PlayerPrefs.DeleteKey("OwnedItems");
		}

		public static bool Owns(string itemId)
		{
			// Rebuilt from native code (token 0x06000923, RVA 0x2F9E8CC)
			return GrahamVRPlayFab.Owns(itemId);
		}

		[Obsolete("Items only come from PlayFab's server now (Meta purchases are checked there).")]
		public static void Grant(params string[] itemIds)
		{
			// Rebuilt from native code (token 0x06000925, RVA 0x2FA409C)
			UnityEngine.Debug.LogWarning("[Graham Inventory] Grant ignored: items are given by PlayFab's server, not the game.");
		}
	}
}
