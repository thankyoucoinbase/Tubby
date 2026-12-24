using System;
using System.Collections.Generic;
using GrahamVR.Networking;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GrahamVR.Company
{
	public class GrahamVRMenuWardrobePage : GrahamVRMenuPage
	{
		private const int Columns = 4;

		private const int Rows = 2;

		private const int PerPage = 8;

		private const float CardW = 138f;

		private const float CardH = 132f;

		private const float GapX = 14f;

		private const float GapY = 12f;

		public GrahamVRWardrobeCatalog catalog;

		[SerializeField]
		private GrahamVRMenuButton[] categoryButtons;

		[SerializeField]
		private GrahamVRMenuButton[] cards;

		[SerializeField]
		private Image[] pictures;

		[SerializeField]
		private TextMeshProUGUI[] names;

		[SerializeField]
		private TextMeshProUGUI[] states;

		[SerializeField]
		private GrahamVRMenuButton prevButton;

		[SerializeField]
		private GrahamVRMenuButton nextButton;

		[SerializeField]
		private TextMeshProUGUI pageLabel;

		[SerializeField]
		private TextMeshProUGUI infoLabel;

		private int category;

		private int page;

		private readonly List<GrahamVRWardrobeCatalog.Item> shown;

		private int menusTab;

		private readonly List<GrahamVRMods.MenuItem> ownedMenus;

		private int handsTab;

		private void AddExtraTabs()
		{
			// Rebuilt from native code (token 0x060014C0, RVA 0x30B8090)
			handsTab = AddTab("HANDS", "hands");
			menusTab = AddTab("MENUS", "menus");
			LayoutTabs();
		}

		private int AddTab(string title, string value)
		{
			// Rebuilt from native code (token 0x060014C1, RVA 0x30B814C)
			if (categoryButtons == null || categoryButtons.Length == 0) return -1;
			for (int i = 0; i < categoryButtons.Length; i++)
			{
				if (categoryButtons[i] != null && categoryButtons[i].value == value) return i;
			}
			GrahamVRMenuButton template = categoryButtons[categoryButtons.Length - 1];
			if (template == null) return -1;
			GrahamVRMenuButton tab = Instantiate(template, template.transform.parent);
			tab.name = title + " Button";
			tab.value = value;
			tab.menu = template.menu;
			tab.onPressed = new UnityEvent();
			if (tab.label != null)
			{
				tab.label.text = title;
			}
			List<GrahamVRMenuButton> list = new List<GrahamVRMenuButton>(categoryButtons);
			list.Add(tab);
			categoryButtons = list.ToArray();
			int idx = categoryButtons.Length - 1;
			tab.onPressed.AddListener(() =>
			{
				category = idx;
				page = 0;
				Refresh();
			});
			return idx;
		}

		private void LayoutTabs()
		{
			// Rebuilt from native code (token 0x060014C2, RVA 0x30B853C)
			var length = categoryButtons.Length;
			if (length == 0) return;
			if (categoryButtons[0] == null) return;
			var rectTransform = (RectTransform)categoryButtons[0].transform;
			var anchoredPosition = rectTransform.anchoredPosition;
			var sizeDelta = rectTransform.sizeDelta;
			if (length < 1) return;
			var local = 0;
			do {
				if (!(categoryButtons[local] == null)) {
					var rectTransform2 = (RectTransform)categoryButtons[local].transform;
					rectTransform2.anchoredPosition = new Vector2(660f / (float)length * ((float)local - (float)(length - 1) / 2f), anchoredPosition.y);
					rectTransform2.sizeDelta = new Vector2(660f / (float)length + -8f, sizeDelta.y);
					var boxCollider = categoryButtons[local].GetComponent<BoxCollider>();
					if (boxCollider != null) {
						var size = boxCollider.size;
						boxCollider.size = new Vector3((size.x < 660f / (float)length + -8f ? size.x : 660f / (float)length + -8f), boxCollider.size.y, boxCollider.size.z);
					}
					if (categoryButtons[local].label != null) {
						categoryButtons[local].label.enableAutoSizing = true;
						categoryButtons[local].label.fontSizeMin = 6f;
						categoryButtons[local].label.fontSizeMax = 12f;
					}
				}
				local++;
			} while ((length & 0xFFFFFFFF) != local);
		}

		private void RefreshMenus()
		{
			// Rebuilt from native code (token 0x060014C3, RVA 0x30B88E4)
			float b = default;
			float a = default;
			float r = default;
			float g = default;
			var instance = GrahamVRMods.Instance;
			if (instance == null) {
				var count = ownedMenus.Count;
				ownedMenus.Clear();
				if (!(count < 1)) {
				}
			} else {
				instance.GetOwnedMenus(ownedMenus);
			}
			var local = (float)ownedMenus.Count * 0.125f;
			var num = (Mathf.Ceil(local) != float.PositiveInfinity ? (Mathf.CeilToInt(local) > 1 ? Mathf.CeilToInt(local) : 1) : 1);
			page = (page < 0 ? 0 : (page < ((Mathf.Ceil(local) != float.PositiveInfinity ? (Mathf.CeilToInt(local) > 1 ? Mathf.CeilToInt(local) : 1) : 1) - 1) ? page : (Mathf.Ceil(local) != float.PositiveInfinity ? (Mathf.CeilToInt(local) > 1 ? Mathf.CeilToInt(local) : 1) : 1) - 1));
			if (pageLabel != null) {
				var num2 = page + 1;
				pageLabel.text = num2.ToString() + "/" + num.ToString();
			}
			if (prevButton != null) {
				prevButton.animating = true;
				prevButton.interactable = page > 0;
			}
			if (nextButton != null) {
				var local2 = page < num - 1;
				nextButton.animating = true;
				nextButton.interactable = local2;
			}
			for (int local3 = 0; local3 < (int)cards.Length; local3++) {
				var num3 = page;
				var count2 = ownedMenus.Count;
				if (!(cards[local3] == null)) {
					cards[local3].gameObject.SetActive(local3 + (num3 << 3) < count2);
					if (local3 + (num3 << 3) >= count2) {
					} else {
						var menuItem = ownedMenus[local3 + (num3 << 3)];
						var isMenuEnabled = GrahamVRMods.IsMenuEnabled(menuItem.playFabItemId);
						var sprite = PictureOf(menuItem.playFabItemId);
						pictures[local3].sprite = sprite;
						pictures[local3].enabled = sprite != null;
						pictures[local3].color = new Color((isMenuEnabled ? 1f : 0.35f), (isMenuEnabled ? 1f : 0.35f), (isMenuEnabled ? 1f : 0.4f), (isMenuEnabled ? 1f : 0.55f));
						names[local3].text = GrahamVRMods.MenuTitle(menuItem.menu);
						states[local3].text = (isMenuEnabled ? "ON  -  TAP TO TURN OFF" : "OFF  -  TAP TO TURN ON");
						if (!isMenuEnabled) {
							b = GrahamVRMenuTheme.CyanDim.b;
							a = GrahamVRMenuTheme.CyanDim.a;
							r = GrahamVRMenuTheme.CyanDim.r;
							g = GrahamVRMenuTheme.CyanDim.g;
						} else {
							b = GrahamVRMenuTheme.Cyan.b;
							a = GrahamVRMenuTheme.Cyan.a;
							r = GrahamVRMenuTheme.Cyan.r;
							g = GrahamVRMenuTheme.Cyan.g;
						}
						states[local3].color = new Color(r, g, b, a);
						cards[local3].animating = true;
						cards[local3].selected = isMenuEnabled;
						cards[local3].interactable = true;
					}
				}
			}
			if (infoLabel == null) return;
			infoLabel.text = (ownedMenus.Count == 0 ? "No mod menus yet. Buy one at the menu table!" : "Menus that are ON show on your hand when you hold the menu button");
		}

		private Sprite PictureOf(string itemId)
		{
			// Rebuilt from native code (token 0x060014C4, RVA 0x30B8FC4)
			if (catalog == null) return null;
			foreach (GrahamVRWardrobeCatalog.Item item in catalog.items)
			{
				if (item != null && string.Equals(item.id, itemId, StringComparison.OrdinalIgnoreCase)) return item.picture;
			}
			return null;
		}

		protected override void BuildUI(RectTransform root)
		{
			// Rebuilt from native code (token 0x060014C5, RVA 0x30B916C)
			Menu.CreateText("Title", root, "Wardrobe", new Vector2(0, 165f), new Vector2(560f, 44f), 32f, GrahamVRMenuTheme.Cyan, TextAlignmentOptions.Center, GrahamVRMenu.TextGlow.Strong, true).characterSpacing = 4f;
			var length = GrahamVRWardrobeCatalog.SlotTitles.Length;
			categoryButtons = new GrahamVRMenuButton[length];
			int num3 = 0;
			if (!(length < 1)) {
				var local = 0;
				while (true) {
					categoryButtons[(int)local] = Menu.CreateButton(GrahamVRWardrobeCatalog.SlotTitles[num3] + " Button", root, GrahamVRWardrobeCatalog.SlotTitles[num3], new Vector2(((float)local - (float)(length - 1) / 2f) * 132f, 120f), new Vector2(124f, 34f), GrahamVRMenuButton.Style.Card, 12f);
					categoryButtons[num3].value = num3.ToString();
					var local2 = num3 + 1;
					num3 = local2;
					if (local2 < length) {
						local = local2;
						continue;
					}
					break;
				}
			}
			cards = new GrahamVRMenuButton[8];
			pictures = new UnityEngine.UI.Image[8];
			names = new TextMeshProUGUI[8];
			states = new TextMeshProUGUI[8];
			int num2 = 0;
			var local3 = 0;
			int num;
			while (true) {
				var grahamVRMenu = Menu;
				var text = "Item " + num2.ToString();
				var button = grahamVRMenu.CreateButton(text, root, "", new Vector2((float)(local3 % 4) * 152f + -228f, (float)(local3 / 4) * -144f + 30f), new Vector2(138f, 132f), GrahamVRMenuButton.Style.Card, 10f);
				if ((object)button == null) {
					num = num2;
				} else {
					num = num2;
				}
				cards[num] = button;
				var image = Menu.CreateImage("Picture", button.transform, null, new Color(1f, 1f, 1f, 1f));
				GrahamVRMenu.Place(image.rectTransform, new Vector2(0, 14f), new Vector2(92f, 92f));
				image.preserveAspect = true;
				image.raycastTarget = false;
				var local5 = num2;
				pictures[local5] = image;
				var local6 = num2;
				names[local6] = Menu.CreateText("Name", button.transform, "", new Vector2(0, -41f), new Vector2(128f, 16f), 11f, GrahamVRMenuTheme.CyanSoft, TextAlignmentOptions.Center, GrahamVRMenu.TextGlow.None, false);
				var local7 = num2;
				states[local7] = Menu.CreateText("State", button.transform, "", new Vector2(0, -56f), new Vector2(128f, 14f), 9f, GrahamVRMenuTheme.CyanDim, TextAlignmentOptions.Center, GrahamVRMenu.TextGlow.None, false);
				states[num2].characterSpacing = 3f;
				var local8 = num2 + 1;
				num2 = local8;
				if (local8 < 8) {
					local3 = local8;
					continue;
				}
				break;
			}
			prevButton = Menu.CreateButton("Prev Page", root, "<", new Vector2(-60f, -206f), new Vector2(44f, 32f), GrahamVRMenuButton.Style.Card, 16f);
			pageLabel = Menu.CreateText("Page", root, "1/1", new Vector2(0, -206f), new Vector2(60f, 20f), 13f, GrahamVRMenuTheme.CyanSoft, TextAlignmentOptions.Center, GrahamVRMenu.TextGlow.None, false);
			nextButton = Menu.CreateButton("Next Page", root, ">", new Vector2(60f, -206f), new Vector2(44f, 32f), GrahamVRMenuButton.Style.Card, 16f);
			infoLabel = Menu.CreateText("Info", root, "", new Vector2(0, -236f), new Vector2(560f, 16f), 11f, GrahamVRMenuTheme.CyanDim, TextAlignmentOptions.Center, GrahamVRMenu.TextGlow.None, false);
		}

		protected override void OnBind()
		{
			// Rebuilt from native code (token 0x060014C6, RVA 0x30B9B98)
			for (int i = 0; i < categoryButtons.Length; i++)
			{
				int idx = i;
				if (categoryButtons[i] != null)
				{
					categoryButtons[i].onPressed.AddListener(() =>
					{
						category = idx;
						page = 0;
						Refresh();
					});
				}
			}
			for (int i = 0; i < cards.Length; i++)
			{
				int idx = i;
				if (cards[i] != null)
				{
					cards[i].onPressed.AddListener(() => Press(idx));
				}
			}
			AddExtraTabs();
			if (prevButton != null)
			{
				prevButton.onPressed.AddListener(() =>
				{
					page--;
					Refresh();
				});
			}
			if (nextButton != null)
			{
				nextButton.onPressed.AddListener(() =>
				{
					page++;
					Refresh();
				});
			}
			GrahamVRPlayFab.InventoryUpdated += OnInventory;
			GrahamVRInventory.OnChanged += OnInventory;
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x060014C7, RVA 0x30B9FFC)
			GrahamVR.Networking.GrahamVRPlayFab.InventoryUpdated -= OnInventory;
			GrahamVR.Networking.GrahamVRInventory.OnChanged -= OnInventory;
		}

		private void OnInventory()
		{
			// Rebuilt from native code (token 0x060014C8, RVA 0x30BA0F4)
			if (!this.isActiveAndEnabled) return;
			this.Refresh();
		}

		private static string Equipped(string slot)
		{
			// Rebuilt from native code (token 0x060014C9, RVA 0x30BA124)
			var manager = GrahamVR.Networking.GrahamVRNetworkManager.Manager;
			if (manager == null || manager.Cosmetics == null) {
				return null;
			}
			return manager.Cosmetics.Get(slot);
		}

		private void Press(int i)
		{
			// Rebuilt from native code (token 0x060014CA, RVA 0x30BA214)
			if (category == menusTab && menusTab >= 0)
			{
				if (i < 0 || i + page * PerPage >= ownedMenus.Count) return;
				string itemId = ownedMenus[i + page * PerPage].playFabItemId;
				GrahamVRMods.SetMenuEnabled(itemId, !GrahamVRMods.IsMenuEnabled(itemId));
				Refresh();
				return;
			}
			if (i < 0 || i + page * PerPage >= shown.Count) return;
			GrahamVRWardrobeCatalog.Item item = shown[i + page * PerPage];
			if (!GrahamVRWardrobeCatalog.Owns(item)) return;
			if (GrahamVRNetworkManager.Manager == null) return;
			bool wearing = string.Equals(Equipped(item.slot), item.id, StringComparison.OrdinalIgnoreCase);
			bool canTakeOff = GrahamVRWardrobeCatalog.CanTakeOff(item.slot);
			GrahamVRNetworkManager.SetCosmetic(item.slot, wearing && canTakeOff ? "" : item.id);
			Refresh();
		}

		public override void Refresh()
		{
			// Rebuilt from native code (token 0x060014CB, RVA 0x30BA618)
			if (cards == null || cards.Length == 0) return;
			for (int i = 0; i < categoryButtons.Length; i++)
			{
				if (categoryButtons[i] == null) continue;
				categoryButtons[i].Selected = i == category;
			}
			if (category == menusTab && menusTab >= 0)
			{
				RefreshMenus();
				return;
			}
			string slot = category == handsTab && handsTab >= 0 ? GrahamVRWardrobeCatalog.HandsTab : GrahamVRWardrobeCatalog.Slots[Mathf.Clamp(category, 0, GrahamVRWardrobeCatalog.Slots.Length - 1)];
			shown.Clear();
			if (catalog != null)
			{
				foreach (GrahamVRWardrobeCatalog.Item item in catalog.items)
				{
					if (GrahamVRWardrobeCatalog.InTab(item, slot) && GrahamVRWardrobeCatalog.Owns(item)) shown.Add(item);
				}
			}
			int pages = Mathf.Max(1, Mathf.CeilToInt(shown.Count / (float)PerPage));
			page = Mathf.Clamp(page, 0, pages - 1);
			if (pageLabel != null)
			{
				pageLabel.text = (page + 1).ToString() + "/" + pages.ToString();
			}
			if (prevButton != null)
			{
				prevButton.Interactable = page > 0;
			}
			if (nextButton != null)
			{
				nextButton.Interactable = page < pages - 1;
			}
			foreach (GrahamVRWardrobeCatalog.Item item in shown)
			{
				GrahamVRWardrobeCatalog.Owns(item);
			}
			for (int i = 0; i < cards.Length; i++)
			{
				int index = page * PerPage + i;
				if (cards[i] == null) continue;
				cards[i].gameObject.SetActive(index < shown.Count);
				if (index >= shown.Count) continue;
				GrahamVRWardrobeCatalog.Item item = shown[index];
				bool owned = GrahamVRWardrobeCatalog.Owns(item);
				bool wearing = owned && string.Equals(Equipped(item.slot), item.id, StringComparison.OrdinalIgnoreCase);
				string problem = item.slot == "Head" ? GrahamVRAntennaColour.MyProblem(item.id) : null;
				pictures[i].sprite = item.picture;
				pictures[i].enabled = item.picture != null;
				pictures[i].color = owned ? Color.white : new Color(0.35f, 0.35f, 0.4f, 0.55f);
				names[i].text = GrahamVRWardrobeCatalog.NameOf(item);
				states[i].text = wearing ? "EQUIPPED" : (!owned ? "LOCKED" : (problem ?? "TAP TO WEAR"));
				states[i].color = wearing ? GrahamVRMenuTheme.Cyan : (owned && problem == null ? GrahamVRMenuTheme.CyanDim : GrahamVRMenuTheme.Error);
				cards[i].Selected = wearing;
				cards[i].Interactable = owned && problem == null;
			}
			if (infoLabel == null) return;
			string info = shown.Count == 0 ? "Nothing here yet. Unlock items in the Shop!" : shown.Count.ToString() + (shown.Count == 1 ? " item" : " items");
			infoLabel.text = GrahamVRPlayFab.LoggedIn ? string.Format("{0}   \u00B7   {1} GOLD", info, GrahamVRPlayFab.Gold) : info;
		}

		public GrahamVRMenuWardrobePage()
		{
			// Rebuilt from native code (token 0x060014CC, RVA 0x30BB56C)
			categoryButtons = new GrahamVRMenuButton[0];
			cards = new GrahamVRMenuButton[0];
			pictures = new UnityEngine.UI.Image[0];
			names = new TextMeshProUGUI[0];
			states = new TextMeshProUGUI[0];
			shown = new List<GrahamVRWardrobeCatalog.Item>();
			menusTab = -1;
			ownedMenus = new List<GrahamVRMods.MenuItem>();
			handsTab = -1;
		}
	}
}
