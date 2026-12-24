using System;
using System.Collections.Generic;
using GrahamVR.Networking;
using PlayFab.ClientModels;
using UnityEngine;

namespace GrahamVR.Company
{
	[CreateAssetMenu(menuName = "Tubby/Wardrobe Catalog", fileName = "WardrobeCatalog")]
	public class GrahamVRWardrobeCatalog : ScriptableObject
	{
		[Serializable]
		public class Item
		{
			public string id;

			public string slot;

			public string displayName;

			public Sprite picture;

			public bool free;
		}

		public List<Item> items;

		public static readonly string[] Slots;

		public static readonly string[] SlotTitles;

		public const string HandsTab = "Hands";

		public static bool InTab(Item item, string tabSlot)
		{
			// Rebuilt from native code (token 0x060014D5, RVA 0x30BB29C)
			bool flag;
			if (item == null) {
				flag = false;
				return flag;
			}
			if (item.slot != tabSlot) {
				if (tabSlot != "Hands") {
					flag = false;
					return flag;
				}
				if (!(item.slot == "LeftHand")) {
					return item.slot == "RightHand";
				}
			}
			flag = true;
			return flag;
		}

		public static bool CanTakeOff(string slot)
		{
			// Rebuilt from native code (token 0x060014D6, RVA 0x30BA51C)
			switch (slot) {
				case "Head":
					return true;
				case "Body":
					return true;
				case "Face":
					return true;
			}
			if (slot != "LeftHand") {
				return slot == "RightHand";
			}
			return true;
		}

		public static bool Owns(Item item)
		{
			// Rebuilt from native code (token 0x060014D7, RVA 0x30BA49C)
			bool flag;
			if (item == null) {
				flag = false;
				return flag;
			}
			if (!item.free) {
				return GrahamVR.Networking.GrahamVRPlayFab.Owns(item.id);
			}
			flag = true;
			return flag;
		}

		public static string NameOf(Item item)
		{
			// Rebuilt from native code (token 0x060014D8, RVA 0x30BB36C)
			if (item == null) return "";
			if (!string.IsNullOrEmpty(item.displayName)) return item.displayName;
			foreach (CatalogItem c in GrahamVRPlayFab.Catalog)
			{
				if (c != null && string.Equals(c.ItemId, item.id, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(c.DisplayName))
				{
					return c.DisplayName;
				}
			}
			return item.displayName;
		}

		public GrahamVRWardrobeCatalog()
		{
			// Rebuilt from native code (token 0x060014D9, RVA 0x30BB7C0)
			items = new List<Item>();
		}

		static GrahamVRWardrobeCatalog()
		{
			// Rebuilt from native code (token 0x060014DA, RVA 0x30BB848)
			GrahamVRWardrobeCatalog.Slots = new string[] { "Character", "Head", "Body", "Skin", "Eye" };
			GrahamVRWardrobeCatalog.SlotTitles = new string[] { "CHARACTERS", "HATS", "BODY", "SKINS", "EYES" };
		}
	}
}
