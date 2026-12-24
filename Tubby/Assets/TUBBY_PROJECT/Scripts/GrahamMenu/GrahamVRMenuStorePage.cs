using System.Collections.Generic;
using GrahamVR.Networking;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR.Company
{
	public class GrahamVRMenuStorePage : GrahamVRMenuPage
	{
		private const int Columns = 4;

		private const int Rows = 2;

		private const int PerPage = 8;

		private const float CardW = 138f;

		private const float CardH = 132f;

		private const float GapX = 14f;

		private const float GapY = 12f;

		public GrahamVRBundleCatalog catalog;

		[SerializeField]
		private GrahamVRMenuButton[] cards;

		[SerializeField]
		private Image[] pictures;

		[SerializeField]
		private TextMeshProUGUI[] names;

		[SerializeField]
		private TextMeshProUGUI[] prices;

		[SerializeField]
		private GrahamVRMenuButton prevButton;

		[SerializeField]
		private GrahamVRMenuButton nextButton;

		[SerializeField]
		private TextMeshProUGUI pageLabel;

		[SerializeField]
		private TextMeshProUGUI infoLabel;

		private int page;

		private readonly List<GrahamVRBundleCatalog.Bundle> shown;

		private readonly Dictionary<string, GrahamVRIAPButton> buyers;

		private readonly Dictionary<string, TMP_Text> priceTexts;

		private float nextPoll;

		protected override void BuildUI(RectTransform root)
		{
			// Rebuilt from native code (token 0x0600148F, RVA 0x30B2A50)
			Menu.CreateText("Title", root, "Shop", new Vector2(0, 165f), new Vector2(560f, 44f), 32f, GrahamVRMenuTheme.Cyan, TextAlignmentOptions.Center, GrahamVRMenu.TextGlow.Strong, true).characterSpacing = 4f;
			var text = Menu.CreateText("Lead", root, "Tap a bundle to buy it. Items go straight to your Wardrobe.", new Vector2(0, 128f), new Vector2(560f, 22f), 13f, GrahamVRMenuTheme.CyanSoft, TextAlignmentOptions.Center, GrahamVRMenu.TextGlow.None, false);
			cards = new GrahamVRMenuButton[8];
			pictures = new UnityEngine.UI.Image[8];
			names = new TextMeshProUGUI[8];
			prices = new TextMeshProUGUI[8];
			int num2 = 0;
			var local = 0;
			int num;
			while (true) {
				var grahamVRMenu = Menu;
				var text2 = "Bundle " + num2.ToString();
				var button = grahamVRMenu.CreateButton(text2, root, "", new Vector2((float)(local % 4) * 152f + -228f, (float)(local / 4) * -144f + 30f), new Vector2(138f, 132f), GrahamVRMenuButton.Style.Card, 10f);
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
				var local3 = num2;
				pictures[local3] = image;
				var local4 = num2;
				names[local4] = Menu.CreateText("Name", button.transform, "", new Vector2(0, -41f), new Vector2(128f, 16f), 11f, GrahamVRMenuTheme.CyanSoft, TextAlignmentOptions.Center, GrahamVRMenu.TextGlow.None, false);
				var local5 = num2;
				prices[local5] = Menu.CreateText("Price", button.transform, "", new Vector2(0, -56f), new Vector2(128f, 14f), 10f, GrahamVRMenuTheme.Cyan, TextAlignmentOptions.Center, GrahamVRMenu.TextGlow.None, false);
				prices[num2].characterSpacing = 2f;
				var local6 = num2 + 1;
				num2 = local6;
				if (local6 < 8) {
					local = local6;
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
			// Rebuilt from native code (token 0x06001490, RVA 0x30B332C)
			for (int i = 0; i < cards.Length; i++)
			{
				int idx = i;
				if (cards[i] != null)
				{
					cards[i].onPressed.AddListener(() => Press(idx));
				}
			}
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
			GrahamVRInventory.OnChanged += OnInventory;
			BuildBuyers();
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06001491, RVA 0x30B3AFC)
			GrahamVRInventory.OnChanged -= OnInventory;
		}

		private void OnInventory()
		{
			// Rebuilt from native code (token 0x06001492, RVA 0x30B3BA0)
			if (!this.isActiveAndEnabled) return;
			this.Refresh();
		}

		private void BuildBuyers()
		{
			// Rebuilt from native code (token 0x06001493, RVA 0x30B3628)
			if (catalog == null) return;
			if (buyers.Count > 0) return;
			var gameObject = new GameObject("Shop Checkout");
			gameObject.transform.SetParent(this.transform, false);
			foreach (var current in catalog.Bundles) {
				if (current == null) {
					continue;
				}
				if (System.String.IsNullOrEmpty(current.Id)) {
					continue;
				}
				if (buyers.ContainsKey(current.Id)) {
					continue;
				}
				var gameObject2 = new GameObject(current.Id);
				gameObject2.SetActive(false);
				gameObject2.transform.SetParent(gameObject.transform, false);
				var textMeshPro = gameObject2.AddComponent<TextMeshPro>();
				textMeshPro.enabled = false;
				textMeshPro.text = "";
				var grahamVRIAPButton = gameObject2.AddComponent<GrahamVRIAPButton>();
				grahamVRIAPButton.Catalog = catalog;
				grahamVRIAPButton.CatalogId = current.Id;
				grahamVRIAPButton.price = textMeshPro;
				grahamVRIAPButton.onPurchase.AddListener(new UnityEngine.Events.UnityAction(Refresh));
				gameObject2.SetActive(true);
				buyers[current.Id] = grahamVRIAPButton;
				priceTexts[current.Id] = textMeshPro;
			}
		}

		private bool Owned(GrahamVRBundleCatalog.Bundle b)
		{
			// Rebuilt from native code (token 0x06001494, RVA 0x30B3BD0)
			if (priceTexts.TryGetValue(b.Id, out TMP_Text t) && t != null && t.text == "Owned") return true;
			string[] items = b.GrantItems;
			if (items == null || items.Length == 0) return false;
			foreach (string item in items)
			{
				if (!GrahamVRInventory.Owns(item)) return false;
			}
			return true;
		}

		private string PriceOf(GrahamVRBundleCatalog.Bundle b)
		{
			// Rebuilt from native code (token 0x06001495, RVA 0x30B3D4C)
			if (Owned(b)) return "OWNED";
			if (string.IsNullOrWhiteSpace(b.Sku)) return "N/A";
			if (priceTexts.TryGetValue(b.Id, out TMP_Text t) && t != null && !string.IsNullOrEmpty(t.text)) return t.text;
			return "BUY";
		}

		private void Press(int i)
		{
			// Rebuilt from native code (token 0x06001496, RVA 0x30B3EA4)
			if (shown.Count <= i) return;
			var bundle = shown[i];
			if (Owned(bundle)) return;
			if (System.String.IsNullOrWhiteSpace(bundle.Sku)) return;
			GrahamVRIAPButton grahamVRIAPButton = default;
			if (!buyers.TryGetValue(bundle.Id, out grahamVRIAPButton)) return;
			if (grahamVRIAPButton == null) return;
			grahamVRIAPButton.OnButtonPressed();
		}

		protected override void Update()
		{
			// Rebuilt from native code (token 0x06001497, RVA 0x30B3FC8)
			base.Update();
			if (Time.unscaledTime >= nextPoll)
			{
				nextPoll = Time.unscaledTime + 1f;
				Refresh();
			}
		}

		public override void Refresh()
		{
			// Rebuilt from native code (token 0x06001498, RVA 0x30B4018)
			if (cards == null || cards.Length == 0) return;
			shown.Clear();
			if (catalog != null)
			{
				foreach (GrahamVRBundleCatalog.Bundle b in catalog.Bundles)
				{
					if (GrahamVRBundleCatalog.IsShown(b)) shown.Add(b);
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
			int ownedCount = 0;
			foreach (GrahamVRBundleCatalog.Bundle b in shown)
			{
				if (Owned(b)) ownedCount++;
			}
			for (int i = 0; i < cards.Length; i++)
			{
				int index = page * PerPage + i;
				if (cards[i] == null) continue;
				cards[i].gameObject.SetActive(index < shown.Count);
				if (index >= shown.Count) continue;
				GrahamVRBundleCatalog.Bundle bundle = shown[index];
				bool owned = Owned(bundle);
				bool forSale = !string.IsNullOrWhiteSpace(bundle.Sku);
				pictures[i].sprite = bundle.Render;
				pictures[i].enabled = bundle.Render != null;
				pictures[i].color = owned || forSale ? Color.white : new Color(0.55f, 0.55f, 0.6f, 0.8f);
				names[i].text = string.IsNullOrEmpty(bundle.DisplayName) ? bundle.Id : bundle.DisplayName;
				prices[i].text = PriceOf(bundle);
				prices[i].color = owned || !forSale ? GrahamVRMenuTheme.CyanDim : GrahamVRMenuTheme.Cyan;
				cards[i].Selected = owned;
				cards[i].Interactable = !owned && forSale;
			}
			if (infoLabel == null) return;
			infoLabel.text = string.Format("{0} bundles   \u00B7   {1} owned", shown.Count, ownedCount);
		}

		public GrahamVRMenuStorePage()
		{
			// Rebuilt from native code (token 0x06001499, RVA 0x30B495C)
			cards = new GrahamVRMenuButton[0];
			pictures = new UnityEngine.UI.Image[0];
			names = new TextMeshProUGUI[0];
			prices = new TextMeshProUGUI[0];
			shown = new List<GrahamVRBundleCatalog.Bundle>();
			buyers = new Dictionary<string, GrahamVRIAPButton>();
			priceTexts = new Dictionary<string, TMP_Text>();
		}
	}
}
