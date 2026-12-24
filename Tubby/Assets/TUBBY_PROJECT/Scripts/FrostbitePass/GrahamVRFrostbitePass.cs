using System;
using System.Collections.Generic;
using GrahamVR.Networking;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR.Company
{
	public class GrahamVRFrostbitePass : MonoBehaviour
	{
		[Serializable]
		public class Card
		{
			public Image column;

			public Image selection;

			public Image frame;

			public Image background;

			public Image icon;

			public TMP_Text bigText;

			public TMP_Text nameText;

			public Image lockIcon;

			public Image tick;

			public Image header;

			public TMP_Text headerText;

			public GrahamVRFrostbitePassButton button;

			public Card()
			{
				// Rebuilt from native code (token 0x0600136A, RVA 0x309D728): base constructor only
			}
		}

		public GrahamVRFrostbitePassSeason season;

		[Header("Header")]
		public TMP_Text goldText;

		public TMP_Text seasonText;

		public TMP_Text endsText;

		public GrahamVRFrostbitePassButton passTab;

		public GrahamVRFrostbitePassButton questsTab;

		public Image passTabImage;

		public Image questsTabImage;

		public TMP_Text passTabText;

		public TMP_Text questsTabText;

		[Header("Level")]
		public TMP_Text levelText;

		public TMP_Text xpText;

		public TMP_Text nextLevelText;

		public Image[] xpSegments;

		public TMP_Text bigLevelText;

		[Header("Rewards")]
		public GameObject passPanel;

		public Card[] cards;

		public Sprite snowflake;

		[Header("Bottom bar")]
		public GrahamVRIAPButton premiumButton;

		public TMP_Text premiumTitle;

		public GrahamVRFrostbitePassButton buyLevelButton;

		public TMP_Text buyLevelPrice;

		public Image infoIcon;

		public TMP_Text infoBig;

		public TMP_Text infoName;

		public TMP_Text infoLine;

		public TMP_Text infoStatus;

		public GrahamVRFrostbitePassButton claimButton;

		public TMP_Text pageText;

		public GrahamVRFrostbitePassButton prevPage;

		public GrahamVRFrostbitePassButton nextPage;

		[Header("Quests")]
		public GameObject questsPanel;

		public TMP_Text questsText;

		private static readonly Color Gold;

		private static readonly Color Navy;

		private static readonly Color FreeFrame;

		private static readonly Color Selected;

		private int xp;

		private int level;

		private readonly HashSet<int> claimed;

		private bool premiumFromServer;

		private bool loaded;

		private bool busy;

		private int page;

		private int selectedLevel;

		private bool questsOpen;

		private string message;

		private float messageUntil;

		private float nextClock;

		private bool editorPremium;

		private int editorGold;

		private bool Offline
		{
			get
			{
				// Rebuilt from native code (token 0x06001348, RVA 0x30992A8)
				return !GrahamVRPlayFab.LoggedIn;
			}
		}

		private bool Premium
		{
			get
			{
				// Rebuilt from native code (token 0x06001349, RVA 0x3099304)
				bool flag;
				if (!premiumFromServer) {
					if (season == null) {
					} else if (GrahamVRPlayFab.Owns(season.premiumItemId)) {
						flag = true;
						return flag;
					}
					if (!this.Offline || !UnityEngine.Application.isEditor) {
						flag = false;
						return flag;
					}
					flag = editorPremium;
					return flag;
				}
				flag = true;
				return flag;
			}
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x0600134A, RVA 0x309940C)
			if (season != null) {
				GrahamVRFrostbitePass.Hook(passTab, () => {
					questsOpen = false;
					Render();
				});
				GrahamVRFrostbitePass.Hook(questsTab, () => {
					questsOpen = true;
					Render();
				});
				GrahamVRFrostbitePass.Hook(prevPage, () => {
					var pages = season.Pages;
					var pages2 = season.Pages;
					page = page + pages - 1 - (page + pages - 1) / pages2 * pages2;
					Render();
				});
				GrahamVRFrostbitePass.Hook(nextPage, () => {
					var pages = season.Pages;
					page = page + 1 - (page + 1) / pages * pages;
					Render();
				});
				GrahamVRFrostbitePass.Hook(buyLevelButton, new Action(BuyLevel));
				GrahamVRFrostbitePass.Hook(claimButton, () => Claim(selectedLevel));
				for (int local = 0; local < cards.Length; local++) {
					int slot = local;
					GrahamVRFrostbitePass.Hook(cards[(int)local].button, () => this.Select(slot - this.page + (this.page << 3) + 1));
				}
				if (premiumButton != null) {
					premiumButton.onPurchase.AddListener(() => {
						editorPremium = true;
						Load();
					});
				}
				GrahamVRPlayFab.InventoryUpdated += OnInventory;
				GrahamVRPlayFab.Changed += OnInventory;
				FrostbitePassXp.Updated += Apply;
				if (FrostbitePassXp.Latest != null) {
					Apply(FrostbitePassXp.Latest);
				}
				Load();
				Render(); return;
			}
			Debug.LogWarning("[Frostbite Pass] No season set.");
			this.enabled = false;
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x0600134B, RVA 0x309AB48)
			GrahamVRPlayFab.InventoryUpdated -= OnInventory;
			GrahamVRPlayFab.Changed -= OnInventory;
			FrostbitePassXp.Updated -= Apply;
		}

		private void OnInventory()
		{
			// Rebuilt from native code (token 0x0600134C, RVA 0x309AD34)
			if (!loaded) {
				if (GrahamVRPlayFab.LoggedIn) {
					Load();
				}
			}
			Render();
		}

		private static void Hook(GrahamVRFrostbitePassButton b, Action a)
		{
			// Rebuilt from native code (token 0x0600134D, RVA 0x3099944)
			if (b == null) return;
			b.onPressed.AddListener(() => a.Invoke());
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600134E, RVA 0x309ADAC)
			if (Time.unscaledTime < nextClock) return;
			nextClock = Time.unscaledTime + 1f;
			RenderClock();
			if (message == null) return;
			if (!(Time.unscaledTime > messageUntil)) return;
			message = null;
			RenderInfo();
		}

		private void Load()
		{
			// Rebuilt from native code (token 0x0600134F, RVA 0x309A094)
			if (!this.Offline) {
				var dictionary = new Dictionary<string, object>();
				GrahamVRPlayFab.RunCloud("getPass", dictionary, (ok, res) => {
					if (!ok) return;
					loaded = true;
					Apply(res);
				}); return;
			}
			loaded = UnityEngine.Application.isEditor;
			Render();
		}

		private void Apply(Dictionary<string, object> res)
		{
			// Rebuilt from native code (token 0x06001350, RVA 0x3099B34)
			if (res == null || this == null) return;
			if (res.TryGetValue("xp", out var x)) {
				xp = ToInt(x);
			}
			if (res.TryGetValue("level", out var l)) {
				level = Mathf.Max(ToInt(l), 1);
			}
			if (res.TryGetValue("premium", out var p) && p is bool premium) {
				premiumFromServer = premium;
			}
			if (res.TryGetValue("claimed", out var c) && c is IList<object> list) {
				claimed.Clear();
				foreach (var o in list) {
					claimed.Add(ToInt(o));
				}
			}
			if (res.TryGetValue("error", out var e) && e != null) {
				Say(e.ToString().ToUpperInvariant());
			}
			loaded = true;
			Render();
		}

		private void BuyLevel()
		{
			// Rebuilt from native code (token 0x06001351, RVA 0x309B848)
			if (busy) return;
			if (level >= season.Levels) {
				Say("MAX LEVEL");
				return;
			}
			int price;
			int have;
			if (!this.Offline) {
				if (GrahamVRPlayFab.Gold >= season.levelCostGold) {
					busy = true;
					Say("BUYING...");
					GrahamVRPlayFab.RunCloud("buyPassLevel", new Dictionary<string, object>(), (ok, res) => {
						busy = false;
						Vector3? near = this ? this.transform.position : (Vector3?)null;
						if (!ok) {
							Say("TRY AGAIN");
							GrahamVRPurchaseNotice.Failed("The pass level", null, near);
							return;
						}
						Apply(res);
						if (res == null || !res.ContainsKey("bought")) {
							GrahamVRPurchaseNotice.Failed("The pass level", null, near);
						} else {
							Say("LEVEL " + level + "!");
							GrahamVRPurchaseNotice.Success("Frostbite Pass level " + level, near);
						}
						GrahamVRPlayFab.RefreshInventory(null);
					});
					return;
				}
				Say("NOT ENOUGH GD");
				price = season.levelCostGold;
				have = GrahamVRPlayFab.Gold;
			} else {
				if (!Application.isEditor) {
					Say("NOT SIGNED IN");
					return;
				}
				if (editorGold >= season.levelCostGold) {
					editorGold -= season.levelCostGold;
					xp = season.xpPerLevel * level;
					level = season.LevelForXp(xp);
					Say("LEVEL " + level + "!");
					GrahamVRPurchaseNotice.Success("Frostbite Pass level " + level, this.transform.position);
					Render();
					return;
				}
				Say("NOT ENOUGH GD");
				price = season.levelCostGold;
				have = editorGold;
			}
			GrahamVRPurchaseNotice.NotEnough("A pass level", price, have, this.transform.position);
		}

		private void Claim(int lvl)
		{
			// Rebuilt from native code (token 0x06001352, RVA 0x309BD98)
			if (busy) return;
			if (!CanClaim(lvl)) return;
			var reward = season.rewards[lvl - 1];
			if (!this.Offline) {
				busy = true;
				Say("CLAIMING...");
				var dictionary = new Dictionary<string, object>();
				dictionary.Add("level", (object)lvl);
				GrahamVRPlayFab.RunCloud("claimPassReward", dictionary, (ok, res) => {
					busy = false;
					if (!ok) {
						Say("TRY AGAIN"); return;
					}
					Apply(res);
					if (res != null) {
						if (res.ContainsKey("claimedLevel")) {
							Say("CLAIMED!");
						}
					}
					GrahamVRPlayFab.RefreshInventory(null);
				});
				return;
			}
			if (!UnityEngine.Application.isEditor) {
				Say("NOT SIGNED IN"); return;
			}
			claimed.Add(lvl);
			editorGold = reward.gold + editorGold;
			Say("CLAIMED!");
			Render();
		}

		private bool CanClaim(int lvl)
		{
			// Rebuilt from native code (token 0x06001353, RVA 0x309C040)
			bool flag;
			if (!(lvl < 1 || season.Levels < lvl || !loaded)) {
				var reward = season.rewards[lvl - 1];
				if ((!String.IsNullOrEmpty(reward.itemId) || !(reward.gold < 1)) && !(level < lvl)) {
					if (!claimed.Contains(lvl)) {
						if (!reward.premium) {
							flag = true;
							return flag;
						}
						return this.Premium;
					}
				}
			}
			flag = false;
			return flag;
		}

		private void Select(int lvl)
		{
			// Rebuilt from native code (token 0x06001354, RVA 0x309C17C)
			if (lvl < 1) return;
			if (season.Levels >= lvl) {
				if (!(selectedLevel != lvl)) {
					if (CanClaim(lvl)) {
						Claim(lvl);
						return;
					}
				}
				selectedLevel = lvl;
				message = null;
				Render();
			}
		}

		private void Say(string s)
		{
			// Rebuilt from native code (token 0x06001355, RVA 0x309B814)
			message = s;
			messageUntil = Time.unscaledTime + 3f;
			RenderInfo();
		}

		public void Render()
		{
			// Rebuilt from native code (token 0x06001356, RVA 0x309A1F0)
			int gold = default;
			int xpPerLevel = default;
			string text = default;
			string text2 = default;
			float b = default;
			float a = default;
			float r = default;
			float g = default;
			int num = default;
			if (season == null) return;
			var pages = season.Pages;
			page = (page < 0 ? 0 : (page < pages - 1 ? page : pages - 1));
			if ((bool)passPanel) {
				passPanel.SetActive(!questsOpen);
			}
			if ((bool)questsPanel) {
				questsPanel.SetActive(questsOpen);
			}
			GrahamVRFrostbitePass.Tab(passTab, passTabImage, passTabText, (!questsOpen));
			GrahamVRFrostbitePass.Tab(questsTab, questsTabImage, questsTabText, questsOpen);
			if (!this.Offline || !UnityEngine.Application.isEditor) {
				gold = GrahamVRPlayFab.Gold;
			} else {
				gold = editorGold;
			}
			var num2 = gold;
			GrahamVRFrostbitePass.Set(goldText, num2.ToString("N0") + " GD");
			GrahamVRFrostbitePass.Set(seasonText, "SEASON " + season.season.ToString());
			RenderClock();
			var num3 = level;
			var levels = season.Levels;
			if (num3 >= levels) {
				xpPerLevel = season.xpPerLevel;
			} else {
				xpPerLevel = xp - season.xpPerLevel * (level - 1);
			}
			GrahamVRFrostbitePass.Set(levelText, level.ToString());
			GrahamVRFrostbitePass.Set(bigLevelText, level.ToString());
			var tmP_Text = xpText;
			if (num3 >= levels) {
				text = "MAX LEVEL";
			} else {
				num = (xpPerLevel < 0 ? 0 : System.Math.Min(xpPerLevel, season.xpPerLevel));
				text = num.ToString() + " / " + season.xpPerLevel.ToString() + " XP";
			}
			GrahamVRFrostbitePass.Set(tmP_Text, text);
			var tmP_Text2 = nextLevelText;
			if (num3 >= levels) {
				text2 = "";
			} else {
				num = level + 1;
				text2 = num.ToString();
			}
			GrahamVRFrostbitePass.Set(tmP_Text2, text2);
			var local = (((float)xpPerLevel / (float)season.xpPerLevel) < 0 ? 0 : ((float)xpPerLevel / (float)season.xpPerLevel > 1f ? 1f : (float)xpPerLevel / (float)season.xpPerLevel));
			for (int local2 = 0; local2 < (int)xpSegments.Length; local2++) {
				if ((bool)xpSegments[local2]) {
					if (((float)local2 + 0.5f) / (float)xpSegments.Length <= local) {
						b = GrahamVRFrostbitePass.Gold.b;
						a = GrahamVRFrostbitePass.Gold.a;
						r = GrahamVRFrostbitePass.Gold.r;
						g = GrahamVRFrostbitePass.Gold.g;
					} else {
						b = GrahamVRFrostbitePass.Navy.b;
						a = GrahamVRFrostbitePass.Navy.a;
						r = GrahamVRFrostbitePass.Navy.r;
						g = GrahamVRFrostbitePass.Navy.g;
					}
					xpSegments[local2].color = new Color(r, g, b, a);
				}
			}
			for (int local3 = 0; local3 < (int)cards.Length; local3++) {
				RenderCard(cards[local3], local3 - page + (page << 3) + 1);
			}
			var tmP_Text3 = pageText;
			num = page + 1;
			var text3 = num.ToString();
			num = season.Pages;
			GrahamVRFrostbitePass.Set(tmP_Text3, "PAGE " + text3 + " / " + num.ToString());
			GrahamVRFrostbitePass.Set(buyLevelPrice, season.levelCostGold.ToString("N0") + " GD");
			GrahamVRFrostbitePass.Set(premiumTitle, (this.Premium ? "PREMIUM ACTIVE" : "UNLOCK PREMIUM"));
			var tmP_Text4 = questsText;
			var array = new string[7];
			array[0] = "<color=#F5C842>PLAY THE GAME</color>\n+";
			array[1] = season.playXp.ToString();
			array[2] = " XP every ";
			num = (season.playXpSeconds / 60 > 1 ? season.playXpSeconds / 60 : 1);
			array[3] = num.ToString();
			array[4] = " minutes you play\n\n<color=#F5C842>DAILY QUESTS</color>\nComing soon\n\n<color=#F5C842>WEEKLY QUESTS</color>\nComing soon\n\n<size=70%>Skip ahead with +1 LEVEL (";
			array[5] = season.levelCostGold.ToString("N0");
			array[6] = " GD)</size>";
			GrahamVRFrostbitePass.Set(tmP_Text4, string.Concat(array));
			RenderInfo();
		}

		private void RenderCard(Card c, int lvl)
		{
			// Rebuilt from native code (token 0x06001357, RVA 0x309C538)
			var levels = season.Levels;
			if (c.frame) {
				c.frame.gameObject.SetActive(levels >= lvl);
			}
			if (c.headerText) {
				c.headerText.enabled = levels >= lvl;
			}
			if (c.selection) {
				c.selection.gameObject.SetActive(false);
			}
			if (levels < lvl) return;
			var reward = season.rewards[lvl - 1];
			var selected = selectedLevel;
			var unlocked = level >= lvl && (!reward.premium || this.Premium);
			var done = claimed.Contains(lvl);
			if (c.frame) {
				c.frame.color = reward.premium ? Gold : FreeFrame;
				c.frame.rectTransform.sizeDelta = new Vector2(reward.premium ? 272f : 258f, reward.premium ? 650f : 360f);
			}
			if (c.selection) {
				c.selection.gameObject.SetActive(selected == lvl);
			}
			if (c.background) {
				c.background.color = new Color(unlocked ? 1f : 0.82f, unlocked ? 1f : 0.86f, unlocked ? 1f : 0.92f, 1f);
			}
			if (c.header) {
				c.header.color = selected == lvl ? new Color(0.92f, 0.95f, 1f, 1f) : (level == lvl ? Gold : Navy);
			}
			if (c.headerText) {
				c.headerText.text = lvl.ToString();
				c.headerText.color = selected == lvl || lvl == level ? new Color(0.45f, 0.55f, 0.68f, 1f) : new Color(0.6f, 0.8f, 1f, 1f);
			}
			if (c.lockIcon) {
				c.lockIcon.gameObject.SetActive(!(unlocked | done));
			}
			if (c.tick) {
				c.tick.enabled = done;
			}
			string big;
			if (reward.icon == null) {
				if (reward.gold < 1 || !String.IsNullOrEmpty(reward.itemId)) {
					SetIcon(c.icon, snowflake, 0.35f);
					big = "?";
				} else {
					SetIcon(c.icon, null, 0f);
					big = "GD";
				}
			} else {
				SetIcon(c.icon, reward.icon, done ? 0.55f : 1f);
				big = "";
			}
			Set(c.bigText, big);
			if (c.bigText) {
				c.bigText.color = new Color(1f, 1f, 1f, done ? 0.5f : 1f);
				c.bigText.fontSizeMax = reward.premium ? 150f : 130f;
			}
			Set(c.nameText, Name(reward));
			if (!c.button) return;
			c.button.CaptureBase();
		}

		private void RenderInfo()
		{
			// Rebuilt from native code (token 0x06001358, RVA 0x309B1C0)
			if (season == null) return;
			if (season.Levels == 0) return;
			var levels = season.Levels;
			var local = (selectedLevel >= 1 ? System.Math.Min(selectedLevel, levels) : 1);
			selectedLevel = local;
			var reward = season.rewards[local - 1];
			string text;
			if (reward.icon == null) {
				if (reward.gold < 1 || !String.IsNullOrEmpty(reward.itemId)) {
					GrahamVRFrostbitePass.SetIcon(infoIcon, snowflake, 0.5f);
					text = "?";
				} else {
					GrahamVRFrostbitePass.SetIcon(infoIcon, null, 0);
					text = "GD";
				}
			} else {
				GrahamVRFrostbitePass.SetIcon(infoIcon, reward.icon, 1f);
				text = "";
			}
			GrahamVRFrostbitePass.Set(infoBig, text);
			GrahamVRFrostbitePass.Set(infoName, GrahamVRFrostbitePass.Name(reward).ToUpperInvariant());
			var tmP_Text = infoLine;
			var array = new string[] { "LEVEL ", selectedLevel.ToString(), " / ", (reward.premium == false ? "FREE" : "PREMIUM"), " REWARD" };
			GrahamVRFrostbitePass.Set(tmP_Text, string.Concat(array));
			var canClaim = CanClaim(selectedLevel);
			bool num;
			if (!((bool)claimButton)) {
			} else if (!canClaim) {
				num = false;
				claimButton.gameObject.SetActive(num);
			} else {
				num = message == null;
				claimButton.gameObject.SetActive(num);
			}
			string text3;
			if (message != null) {
				text3 = message;
				GrahamVRFrostbitePass.Set(infoStatus, text3);
				return;
			}
			string text2;
			if (!loaded) {
				text2 = (this.Offline ? "SIGNING IN..." : "LOADING...");
				text3 = text2;
				GrahamVRFrostbitePass.Set(infoStatus, text3);
				return;
			}
			if (!claimed.Contains(selectedLevel)) {
				if (!String.IsNullOrEmpty(reward.itemId) || !(reward.gold <= 0)) {
					if (!reward.premium || this.Premium) {
						if (selectedLevel <= level) {
							text2 = "";
							text3 = text2;
							GrahamVRFrostbitePass.Set(infoStatus, text3);
							return;
						}
						text3 = "REACH LEVEL " + selectedLevel.ToString();
						GrahamVRFrostbitePass.Set(infoStatus, text3);
						return;
					}
					text2 = "PREMIUM REQUIRED";
					text3 = text2;
					GrahamVRFrostbitePass.Set(infoStatus, text3);
					return;
				}
				text2 = "COMING SOON";
				text3 = text2;
				GrahamVRFrostbitePass.Set(infoStatus, text3);
				return;
			}
			text2 = "CLAIMED";
			text3 = text2;
			GrahamVRFrostbitePass.Set(infoStatus, text3);
		}

		private void RenderClock()
		{
			// Rebuilt from native code (token 0x06001359, RVA 0x309AE24)
			if (season == null) return;
			if (endsText == null) return;
			var tmP_Text = endsText;
			var timeSpan = season.EndsUtc - DateTime.UtcNow;
			string text;
			string text2;
			if (timeSpan.TotalSeconds <= 0) {
				text2 = "SEASON OVER";
			} else {
				var array = new string[6];
				array[0] = "ENDS IN ";
				var totalDays = timeSpan.TotalDays;
				var num = (totalDays == double.PositiveInfinity ? -0x80000000 : (int)totalDays);
				array[1] = num.ToString();
				array[2] = "D ";
				num = timeSpan.Hours;
				array[3] = num.ToString();
				array[4] = "H";
				if (!(timeSpan.TotalDays < 1.0)) {
					text = "";
				} else {
					num = timeSpan.Minutes;
					text = " " + num.ToString() + "M";
				}
				array[5] = text;
				text2 = string.Concat(array);
			}
			tmP_Text.text = text2;
		}

		private static string Name(GrahamVRFrostbitePassSeason.Reward r)
		{
			// Rebuilt from native code (token 0x0600135A, RVA 0x309CE24)
			string displayName;
			if (!String.IsNullOrEmpty(r.displayName)) {
				displayName = r.displayName;
			} else {
				if (!(r.gold < 1)) {
					if (String.IsNullOrEmpty(r.itemId)) {
						return r.gold.ToString("N0") + " GD";
					}
				}
				if (!String.IsNullOrEmpty(r.itemId) || !(r.gold <= 0)) {
					displayName = r.itemId;
				} else {
					displayName = "Coming Soon";
				}
			}
			return displayName;
		}

		private static void Tab(GrahamVRFrostbitePassButton b, Image img, TMP_Text t, bool on)
		{
			// Rebuilt from native code (token 0x0600135B, RVA 0x309C2B8)
			float num;
			float num2;
			float num3;
			float num4;
			if (on) {
				num = 1f;
				num2 = 1f;
				num3 = 1f;
				num4 = 1f;
			} else {
				num = GrahamVRFrostbitePass.Navy.g;
				num2 = GrahamVRFrostbitePass.Navy.r;
				num3 = GrahamVRFrostbitePass.Navy.a;
				num4 = GrahamVRFrostbitePass.Navy.b;
			}
			if (!(bool)b) {
				if ((bool)img) {
					img.color = new Color(num2, num, num4, num3);
				}
			} else {
				b.SetBaseColour(new Color(num2, num, num4, num3));
			}
			if (!(bool)t) return;
			t.color = new Color((on ? 0.55f : 1f), (on ? 0.62f : 1f), (on ? 0.72f : 1f), 1f);
		}

		private static void SetIcon(Image img, Sprite s, float alpha)
		{
			// Rebuilt from native code (token 0x0600135C, RVA 0x309CD14)
			if (img != null) {
				img.sprite = s;
				img.enabled = (alpha > 0) & (s != null);
				img.color = new Color(1f, 1f, 1f, alpha);
				img.preserveAspect = true;
			}
		}

		private static void Set(TMP_Text t, string s)
		{
			// Rebuilt from native code (token 0x0600135D, RVA 0x309C478)
			if (t == null) return;
			if (t.text == s) return;
			t.text = s;
		}

		private static int ToInt(object o)
		{
			// Rebuilt from native code (token 0x0600135E, RVA 0x309B774)
			if (o == null) return 0;
			if (o is int i) return i;
			if (o is long l) return (int)l;
			if (o is double d) return (int)d;
			if (o is ulong u) return (int)u;
			int.TryParse(o.ToString(), out var n);
			return n;
		}

		public GrahamVRFrostbitePass()
		{
			// Rebuilt from native code (token 0x0600135F, RVA 0x309D16C)
			xpSegments = new UnityEngine.UI.Image[0];
			cards = new Card[0];
			level = 1;
			claimed = new HashSet<int>();
			selectedLevel = 1;
			editorGold = 5000;
		}

		static GrahamVRFrostbitePass()
		{
			// Rebuilt from native code (token 0x06001360, RVA 0x309D270)
			GrahamVRFrostbitePass.Gold = new Color(0.96f, 0.78f, 0.26f, 1f);
			GrahamVRFrostbitePass.Navy = new Color(0.07f, 0.16f, 0.29f, 1f);
			GrahamVRFrostbitePass.FreeFrame = new Color(0.75f, 0.88f, 1f, 0.55f);
			GrahamVRFrostbitePass.Selected = new Color(1f, 1f, 1f, 1f);
		}
	}
}
