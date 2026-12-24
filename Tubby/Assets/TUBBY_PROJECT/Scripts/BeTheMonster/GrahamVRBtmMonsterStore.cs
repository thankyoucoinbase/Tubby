using System;
using System.Collections.Generic;
using GrahamVR.Networking;
using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR.BTM
{
	public class GrahamVRBtmMonsterStore : MonoBehaviour
	{
		[Serializable]
		public class Card
		{
			public GameObject root;

			public RawImage picture;

			public TMP_Text title;

			public TMP_Text price;

			public TMP_Text category;

			public Graphic frame;

			public GrahamVRPokeButton button;
		}

		public bool testMode;

		[Header("Grid")]
		public GameObject gridPage;

		public GrahamVRPokeButton[] tabs;

		public Graphic[] tabFills;

		public TMP_Text[] tabLabels;

		public TMP_Text categoryTitle;

		public TMP_Text pageText;

		public TMP_Text footer;

		public Card[] cards;

		public GrahamVRPokeButton prev;

		public GrahamVRPokeButton next;

		[Header("Detail")]
		public GameObject detailPage;

		public GrahamVRPokeButton back;

		public RawImage detailPicture;

		public TMP_Text detailName;

		public TMP_Text detailTags;

		public TMP_Text detailTagline;

		public TMP_Text abilityName;

		public TMP_Text abilityText;

		public TMP_Text statValues;

		public GrahamVRPokeButton action;

		public TMP_Text actionLabel;

		[Header("Balance (screen header)")]
		public TMP_Text balance;

		public Color white;

		public Color dim;

		public Color gold;

		public Color selectedFill;

		private static readonly string[] TabNames;

		private static readonly GrahamVRBtmMonsterCatalog.Category[] TabCats;

		private GrahamVRBtmMonsterCatalog catalog;

		private int tab;

		private int page;

		[NonSerialized]
		private GrahamVRBtmMonsterCatalog.Monster open;

		private float confirmUntil;

		private bool buying;

		private string flash;

		private float flashUntil;

		private readonly List<GrahamVRBtmMonsterCatalog.Monster> filtered;

		private float nextTick;

		private bool wasInRoom;

		private void Start()
		{
			// Rebuilt from native code (token 0x06000E48, RVA 0x3020B38)
			catalog = GrahamVRBtmMonsterCatalog.Load();
			for (int local = 0; local < tabs.Length; local++) {
				int k2 = local;
				if ((bool)tabs[local]) {
					tabs[local].OnPressed.AddListener(() => {
						this.page = 0;
						this.tab = k2;
						this.Refresh();
					});
				}
			}
			for (int local2 = 0; local2 < cards.Length; local2++) {
				int k = local2;
				if ((bool)cards[(int)local2].button) {
					cards[(int)local2].button.OnPressed.AddListener(() => this.OpenCard(k));
				}
			}
			if ((bool)prev) {
				prev.OnPressed.AddListener(() => {
					page = page - 1;
					Refresh();
				});
			}
			if ((bool)next) {
				next.OnPressed.AddListener(() => {
					page = page + 1;
					Refresh();
				});
			}
			if ((bool)back) {
				back.OnPressed.AddListener(() => {
					open = null;
					Refresh();
				});
			}
			if ((bool)action) {
				action.OnPressed.AddListener(new UnityEngine.Events.UnityAction(OnAction));
			}
			GrahamVRPlayFab.InventoryUpdated += Refresh;
			GrahamVRPlayFab.Changed += Refresh;
			GrahamVRBtmMonsterCatalog.SelectionChanged += Refresh;
			GrahamVRBtmTestRoom.Changed += Refresh;
			if (testMode) {
				var componentsInChildren = GetComponentsInChildren<TMP_Text>(true);
				for (int local3 = 0; local3 < componentsInChildren.Length; local3++) {
					var tmP_Text = componentsInChildren[(int)local3];
					if (tmP_Text.text == "MONSTER STORE") {
						tmP_Text.text = "MONSTER TEST ROOM";
					}
				}
			}
			Refresh();
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000E49, RVA 0x3021324)
			GrahamVRPlayFab.InventoryUpdated -= Refresh;
			GrahamVRPlayFab.Changed -= Refresh;
			GrahamVRBtmMonsterCatalog.SelectionChanged -= Refresh;
			GrahamVRBtmTestRoom.Changed -= Refresh;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000E4A, RVA 0x302143C)
			var inRoom = Photon.Pun.PhotonNetwork.InRoom;
			if (!(!inRoom || wasInRoom)) {
				GrahamVRBtmMonsterCatalog.PublishSelection();
			}
			wasInRoom = inRoom;
			if (Time.time < nextTick) return;
			nextTick = Time.time + 0.5f;
			if (!(open == null || !(confirmUntil > 0) || !(Time.time > confirmUntil))) {
				confirmUntil = 0f;
				Refresh();
			}
			if (!(!(flashUntil > 0) || !(Time.time > flashUntil))) {
				flashUntil = 0f;
				flash = null;
				Refresh();
			}
			if (!(bool)balance) return;
			balance.text = BalanceText();
		}

		private string BalanceText()
		{
			// Rebuilt from native code (token 0x06000E4B, RVA 0x30215B0)
			string text;
			string text2;
			if (!testMode) {
				if (!GrahamVRPlayFab.LoggedIn) {
					text = "GD:  ---";
				} else {
					var gold2 = GrahamVRPlayFab.Gold;
					text2 = "GD:  " + gold2.ToString("N0");
					return text2;
				}
			} else {
				text = "TEST ROOM";
			}
			text2 = text;
			return text2;
		}

		private void OpenCard(int i)
		{
			// Rebuilt from native code (token 0x06000E4C, RVA 0x30216E8)
			if ((i + page * cards.Length & (1L << 31)) != 0) return;
			if (i + page * cards.Length >= filtered.Count) return;
			open = filtered[i + page * cards.Length];
			confirmUntil = 0f;
			Refresh();
		}

		private void OnAction()
		{
			// Rebuilt from native code (token 0x06000E4D, RVA 0x3021794)
			if (open == null || buying) {
				return;
			}
			if (testMode) {
				GrahamVRBtmTestRoom room = GrahamVRBtmTestRoom.Instance;
				if (!room) {
					Flash("NO TEST ROOM");
					return;
				}
				if (GrahamVRBtmTestRoom.TestMonsterId == open.id) {
					room.StopTesting();
					Flash("STOPPED TESTING");
					return;
				}
				if (!PhotonNetwork.InRoom) {
					Flash("JOIN A ROOM FIRST");
					return;
				}
				if (!room.Become(open.id)) {
					Flash("CAN'T TEST IN A ROUND");
					return;
				}
				Flash("YOU ARE " + open.displayName.ToUpperInvariant());
				return;
			}
			if (GrahamVRBtmMonsterCatalog.Owns(open)) {
				GrahamVRBtmMonsterCatalog.Select(open.id);
				Flash(open.displayName.ToUpperInvariant() + " EQUIPPED");
				return;
			}
			if (!GrahamVRPlayFab.LoggedIn) {
				Flash("NOT SIGNED IN");
				GrahamVRPurchaseNotice.Failed(open.displayName, "you're not signed in.", transform.position);
				return;
			}
			if (GrahamVRPlayFab.Gold < open.price) {
				Flash("NOT ENOUGH GD");
				GrahamVRPurchaseNotice.NotEnough(open.displayName, open.price, GrahamVRPlayFab.Gold, transform.position);
				return;
			}
			if (Time.time > confirmUntil) {
				confirmUntil = Time.time + 3f;
				Refresh();
				return;
			}
			confirmUntil = 0f;
			buying = true;
			GrahamVRBtmMonsterCatalog.Monster m = open;
			Refresh();
			GrahamVRPlayFab.PurchaseItem(m.itemId, m.price, ok => {
				buying = false;
				Vector3? near = this ? transform.position : (Vector3?)null;
				if (ok) {
					GrahamVRBtmMonsterCatalog.Select(m.id);
					Flash("BOUGHT " + m.displayName.ToUpperInvariant() + "!");
					GrahamVRPurchaseNotice.Success(m.displayName, near);
				} else {
					Flash("PURCHASE FAILED");
					GrahamVRPurchaseNotice.Failed(m.displayName, null, near);
				}
				Refresh();
			});
		}

		private void Flash(string s)
		{
			// Rebuilt from native code (token 0x06000E4E, RVA 0x3021CCC)
			flash = s;
			flashUntil = Time.time + 2.5f;
			Refresh();
		}

		public void Refresh()
		{
			// Rebuilt from native code (token 0x06000E4F, RVA 0x3021190)
			if (!((bool)catalog)) {
				catalog = GrahamVRBtmMonsterCatalog.Load();
			}
			if (!(bool)catalog) return;
			if ((bool)gridPage) {
				gridPage.SetActive(open == null);
			}
			if ((bool)detailPage) {
				detailPage.SetActive(open != null);
			}
			if ((bool)balance) {
				balance.text = BalanceText();
			}
			if (open == null) {
				DrawGrid(); return;
			}
			DrawDetail();
		}

		private void DrawGrid()
		{
			// Rebuilt from native code (token 0x06000E50, RVA 0x3021D00)
			filtered.Clear();
			GrahamVRBtmMonsterCatalog.Category cat = TabCats[tab];
			foreach (GrahamVRBtmMonsterCatalog.Monster m in catalog.monsters) {
				if (m != null && (cat == GrahamVRBtmMonsterCatalog.Category.None || (m.categories & cat) != 0)) {
					filtered.Add(m);
				}
			}
			filtered.Sort((a, b) => {
				if (a.isDefault != b.isDefault) {
					return a.isDefault ? -1 : 1;
				}
				return a.price.CompareTo(b.price);
			});
			int pages = Mathf.Max(1, Mathf.CeilToInt((float)filtered.Count / cards.Length));
			page = Mathf.Clamp(page, 0, pages - 1);
			if (categoryTitle) {
				categoryTitle.text = "CATEGORY:  " + TabNames[tab];
			}
			if (pageText) {
				pageText.text = "PAGE " + (page + 1) + " / " + pages;
			}
			if (prev) {
				prev.gameObject.SetActive(page > 0);
			}
			if (next) {
				next.gameObject.SetActive(page < pages - 1);
			}
			for (int i = 0; i < tabs.Length; i++) {
				bool sel = i == tab;
				Color fill = sel ? selectedFill : new Color(0f, 0f, 0f, 0.6f);
				if (tabFills[i]) {
					tabFills[i].color = fill;
				}
				if (tabs[i]) {
					tabs[i].FillIdle = fill;
					tabs[i].FillHover = sel ? selectedFill : new Color(1f, 1f, 1f, 0.12f);
				}
				if (tabLabels[i]) {
					tabLabels[i].color = sel ? Color.black : white;
				}
			}
			string selectedId = testMode ? GrahamVRBtmTestRoom.TestMonsterId : GrahamVRBtmMonsterCatalog.SelectedId;
			for (int i = 0; i < cards.Length; i++) {
				Card card = cards[i];
				int index = i + page * cards.Length;
				if (card.root) {
					card.root.SetActive(index < filtered.Count);
				}
				if (index >= filtered.Count) {
					continue;
				}
				GrahamVRBtmMonsterCatalog.Monster m = filtered[index];
				bool owned = GrahamVRBtmMonsterCatalog.Owns(m);
				if (card.picture) {
					card.picture.texture = m.render;
				}
				if (card.title) {
					card.title.text = m.displayName.ToUpperInvariant();
				}
				if (card.price && testMode) {
					card.price.text = m.id == selectedId ? "TESTING" : "TEST";
					card.price.color = m.id == selectedId ? gold : white;
				} else if (card.price) {
					card.price.text = m.id == selectedId ? "EQUIPPED" : owned ? (m.isDefault ? "FREE" : "OWNED") : m.price.ToString("N0") + " GD";
					card.price.color = owned ? dim : white;
				}
				if (card.category) {
					card.category.text = Cats(m) + "   " + Stars(m.tier);
				}
				if (card.frame) {
					card.frame.color = m.id == selectedId ? gold : white;
				}
			}
			GrahamVRBtmMonsterCatalog.Monster equipped = selectedId != null ? catalog.Find(selectedId) : null;
			if (footer && testMode) {
				footer.text = flash ?? (equipped == null ? "PICK A MONSTER TO TEST" : "TESTING  ·  " + equipped.displayName.ToUpperInvariant());
			} else if (footer) {
				footer.text = flash ?? (equipped == null ? "PICK A MONSTER" : equipped.displayName.ToUpperInvariant() + "  ·  EQUIPPED");
			}
		}

		private void DrawDetail()
		{
			// Rebuilt from native code (token 0x06000E51, RVA 0x3022B4C)
			var monster = open;
			var flag = GrahamVRBtmMonsterCatalog.Owns(monster);
			var flag2 = GrahamVRBtmMonsterCatalog.SelectedId == monster.id;
			if ((bool)detailPicture) {
				detailPicture.texture = monster.render;
			}
			if ((bool)detailName) {
				detailName.text = monster.displayName.ToUpperInvariant();
			}
			string text;
			string text2;
			if ((bool)detailTags) {
				var tmP_Text = detailTags;
				var array = new string[5];
				array[0] = GrahamVRBtmMonsterStore.Cats(monster);
				array[1] = "   ·   ";
				if (!flag) {
					text2 = monster.price.ToString("N0") + " GD";
					array[2] = text2;
					array[3] = "   ·   ";
				} else if (!monster.isDefault) {
					text = "OWNED";
					text2 = text;
					array[2] = text2;
					array[3] = "   ·   ";
				} else {
					text = "FREE";
					text2 = text;
					array[2] = text2;
					array[3] = "   ·   ";
				}
				array[4] = GrahamVRBtmMonsterStore.Stars(monster.tier);
				tmP_Text.text = string.Concat(array);
			}
			if ((bool)detailTagline) {
				detailTagline.text = monster.tagline;
			}
			string text3;
			if ((bool)abilityName) {
				var tmP_Text2 = abilityName;
				if (!String.IsNullOrEmpty(monster.abilityName)) {
					text3 = monster.abilityName.ToUpperInvariant();
					tmP_Text2.text = text3;
				} else {
					text3 = "";
					tmP_Text2.text = text3;
				}
			}
			if ((bool)abilityText) {
				abilityText.text = monster.abilityText;
			}
			if ((bool)statValues) {
				var tmP_Text3 = statValues;
				tmP_Text3.text = "<color=#8C8F94>MOVES</color>\t" + monster.moves + "\n<color=#8C8F94>SIZE</color>\t" + monster.size + "\n<color=#8C8F94>REACH</color>\t" + monster.reach + "\n<color=#8C8F94>SPEED</color>\t" + monster.speed;
			}
			string text6;
			string text8;
			bool num;
			string num2;
			if (!testMode) {
				if (!(bool)actionLabel) {
					if (!(bool)action) return;
					num = (!buying) & !flag2;
					action.Interactable = num;
					return;
				}
				var tmP_Text4 = actionLabel;
				if (flash != null) {
					text8 = flash;
					tmP_Text4.text = text8;
					if (!(bool)action) return;
					num = (!buying) & !flag2;
				} else if (!buying) {
					if (!flag2) {
						if (!flag) {
							var time = Time.time;
							var num3 = confirmUntil;
							var text9 = monster.price.ToString("N0");
							if (!(time < num3)) {
								num2 = "BUY  ·  ";
								text8 = num2 + text9 + " GD";
								tmP_Text4.text = text8;
								if (!(bool)action) return;
								num = (!buying) & !flag2;
								action.Interactable = num;
								return;
							}
							num2 = "PRESS AGAIN TO BUY  ·  ";
							text8 = num2 + text9 + " GD";
							tmP_Text4.text = text8;
							if (!(bool)action) return;
							num = (!buying) & !flag2;
							action.Interactable = num;
							return;
						}
						text6 = "EQUIP";
						text8 = text6;
						tmP_Text4.text = text8;
						if (!(bool)action) return;
						num = (!buying) & !flag2;
					} else {
						text6 = "EQUIPPED";
						text8 = text6;
						tmP_Text4.text = text8;
						if (!(bool)action) return;
						num = (!buying) & !flag2;
					}
				} else {
					text6 = "BUYING...";
					text8 = text6;
					tmP_Text4.text = text8;
					if (!(bool)action) return;
					num = (!buying) & !flag2;
					action.Interactable = num;
					return;
				}
				action.Interactable = num;
				return;
			}
			var flag3 = GrahamVRBtmTestRoom.TestMonsterId == monster.id;
			if ((bool)detailTags) {
				detailTags.text = GrahamVRBtmMonsterStore.Cats(monster) + "   ·   " + GrahamVRBtmMonsterStore.Stars(monster.tier);
			}
			if (!(bool)actionLabel) {
				if (!(bool)action) return;
				num = true;
				action.Interactable = num;
				return;
			}
			string text5;
			if (flash != null) {
				text5 = flash;
				actionLabel.text = text5;
				if (!(bool)action) return;
				num = true;
				action.Interactable = num;
				return;
			}
			string text4;
			if (!flag3) {
				text4 = "TEST AS MONSTER";
				text5 = text4;
				actionLabel.text = text5;
				if (!(bool)action) return;
				num = true;
				action.Interactable = num;
				return;
			}
			text4 = "STOP TESTING";
			text5 = text4;
			actionLabel.text = text5;
			if (!(bool)action) return;
			num = true;
			action.Interactable = num;
		}

		private static string Cats(GrahamVRBtmMonsterCatalog.Monster m)
		{
			// Rebuilt from native code (token 0x06000E52, RVA 0x30233D8)
			var list = new List<string>();
			if (((int)m.categories & (1L << 0)) != 0) {
				list.Add("ARMS");
			}
			if (((int)m.categories & (1L << 1)) != 0) {
				list.Add("LEGS");
			}
			if (((int)m.categories & (1L << 2)) != 0) {
				list.Add("ABILITY");
			}
			return String.Join(" · ", list);
		}

		private static string Stars(int tier)
		{
			// Rebuilt from native code (token 0x06000E53, RVA 0x30235FC)
			var num = (System.Math.Min(tier, 5) > 1 ? System.Math.Min(tier, 5) : 1);
			return "TIER " + num.ToString();
		}

		public GrahamVRBtmMonsterStore()
		{
			// Rebuilt from native code (token 0x06000E54, RVA 0x302367C)
			tabs = new GrahamVRPokeButton[4];
			tabFills = new Graphic[4];
			tabLabels = new TMP_Text[4];
			cards = new Card[3];
			white = new Color(0.93f, 0.93f, 0.93f, 1f);
			dim = new Color(0.55f, 0.56f, 0.58f, 1f);
			gold = new Color(1f, 0.85f, 0.3f, 1f);
			selectedFill = new Color(0.93f, 0.93f, 0.93f, 1f);
			filtered = new List<GrahamVRBtmMonsterCatalog.Monster>();
		}

		static GrahamVRBtmMonsterStore()
		{
			// Rebuilt from native code (token 0x06000E55, RVA 0x3023800)
			GrahamVRBtmMonsterStore.TabNames = new string[] { "ALL", "ARMS", "LEGS", "ABILITY" };
			var categoryArray = new GrahamVRBtmMonsterCatalog.Category[] { GrahamVRBtmMonsterCatalog.Category.None, GrahamVRBtmMonsterCatalog.Category.Arms, GrahamVRBtmMonsterCatalog.Category.Legs, GrahamVRBtmMonsterCatalog.Category.Ability };
			GrahamVRBtmMonsterStore.TabCats = categoryArray;
		}
	}
}
