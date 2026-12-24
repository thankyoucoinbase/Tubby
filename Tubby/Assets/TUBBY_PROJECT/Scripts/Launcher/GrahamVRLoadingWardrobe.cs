using System;
using System.Collections.Generic;
using GrahamVR.Company;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR.Networking
{
	public class GrahamVRLoadingWardrobe : MonoBehaviour
	{
		[Serializable]
		public class Card
		{
			public GrahamVRPokeButton Button;

			public Image Picture;

			public TMP_Text Name;

			public TMP_Text State;
		}

		public GrahamVRWardrobeCatalog Catalog;

		public GrahamVRPokeButton[] Categories;

		public List<Card> Cards;

		public GrahamVRPokeButton PrevButton;

		public GrahamVRPokeButton NextButton;

		public TMP_Text PageText;

		public TMP_Text InfoText;

		public Color Selected;

		public Color Idle;

		private int category;

		private int page;

		private readonly List<GrahamVRWardrobeCatalog.Item> shown;

		private float nextRefresh;

		private void Start()
		{
			// Rebuilt from native code (token 0x06000BF8, RVA 0x2FD8920)
			for (int local = 0; local < Categories.Length; local++) {
				int idx2 = local;
				if ((bool)Categories[local]) {
					Categories[local].OnPressed.AddListener(() => {
						this.category = idx2; this.page = 0;
						this.Refresh();
					});
				}
			}
			for (int local2 = 0; local2 < Cards.Count; local2++) {
				int idx = local2;
				if ((bool)Cards[local2].Button) {
					Cards[local2].Button.OnPressed.AddListener(() => this.Press(idx));
				}
			}
			if ((bool)PrevButton) {
				PrevButton.OnPressed.AddListener(() => {
					page = page - 1;
					Refresh();
				});
			}
			if ((bool)NextButton) {
				NextButton.OnPressed.AddListener(() => {
					page = page + 1;
					Refresh();
				});
			}
			GrahamVRPlayFab.InventoryUpdated += Refresh;
			GrahamVRInventory.OnChanged += Refresh;
			Refresh();
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000BF9, RVA 0x2FD97D8)
			GrahamVRPlayFab.InventoryUpdated -= Refresh;
			GrahamVRInventory.OnChanged -= Refresh;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000BFA, RVA 0x2FD98D0)
			if (!(Time.unscaledTime < nextRefresh)) {
				nextRefresh = Time.unscaledTime + 1f;
				Refresh();
			}
		}

		private static GrahamVRCosmeticsData Load()
		{
			// Rebuilt from native code (token 0x06000BFB, RVA 0x2FD9914)
			GrahamVRCosmeticsData cosmetics = default;
			var manager = GrahamVRNetworkManager.Manager;
			if (manager != null && manager.Cosmetics != null) {
				cosmetics = manager.Cosmetics;
				return cosmetics;
			}
			var string2 = PlayerPrefs.GetString("Cosmetics");
			if (String.IsNullOrEmpty(string2)) {
				cosmetics = new GrahamVRCosmeticsData();
				return cosmetics;
			}
			if (!string2.TrimStart().StartsWith("{")) {
				cosmetics = new GrahamVRCosmeticsData();
				return cosmetics;
			}
			try {
				var grahamVRCosmeticsData = JsonUtility.FromJson<GrahamVRCosmeticsData>(string2);
				if (grahamVRCosmeticsData != null) {
					cosmetics = grahamVRCosmeticsData;
					return cosmetics;
				}
				cosmetics = new GrahamVRCosmeticsData();
				return cosmetics;
			} catch {
				cosmetics = new GrahamVRCosmeticsData();
				return cosmetics;
			}
		}

		private static void Wear(string slot, string id)
		{
			// Rebuilt from native code (token 0x06000BFC, RVA 0x2FD9B2C)
			CosmeticType cosmeticType = default;
			if (GrahamVRNetworkManager.Manager == null) {
				if (!Enum.TryParse<CosmeticType>(slot, true, out cosmeticType)) return;
				var grahamVRCosmeticsData = GrahamVRLoadingWardrobe.Load();
				grahamVRCosmeticsData.Set(cosmeticType, id);
				PlayerPrefs.SetString("Cosmetics", JsonUtility.ToJson(grahamVRCosmeticsData));
				PlayerPrefs.Save();
				return;
			}
			GrahamVRNetworkManager.SetCosmetic(slot, id);
		}

		private void Press(int i)
		{
			// Rebuilt from native code (token 0x06000BFD, RVA 0x2FD9CD0)
			if (i >= Cards.Count) return;
			int index = i + page * Cards.Count;
			if (index >= shown.Count) return;
			GrahamVRWardrobeCatalog.Item item = shown[index];
			if (!GrahamVRWardrobeCatalog.Owns(item)) return;
			bool worn = String.Equals(Load().Get(item.slot), item.id, StringComparison.OrdinalIgnoreCase);
			Wear(item.slot, worn && GrahamVRWardrobeCatalog.CanTakeOff(item.slot) ? "" : item.id);
			Refresh();
		}

		public void Refresh()
		{
			// Rebuilt from native code (token 0x06000BFE, RVA 0x2FD8D98)
			if (this == null) return;
			for (int i = 0; i < Categories.Length; i++) {
				if ((bool)Categories[i] && (bool)Categories[i].Label) {
					Categories[i].Label.color = i == category ? Selected : Idle;
				}
			}
			string slot = GrahamVRWardrobeCatalog.Slots[Mathf.Clamp(category, 0, GrahamVRWardrobeCatalog.Slots.Length - 1)];
			shown.Clear();
			if (Catalog != null) {
				foreach (GrahamVRWardrobeCatalog.Item item in Catalog.items) {
					if (item == null) continue;
					if (!GrahamVRWardrobeCatalog.InTab(item, slot) && (slot != "Body" || !GrahamVRWardrobeCatalog.InTab(item, "Hands"))) continue;
					if (!GrahamVRWardrobeCatalog.Owns(item)) continue;
					shown.Add(item);
				}
			}
			int perPage = Mathf.Max(Cards.Count, 1);
			int pages = Mathf.Max(Mathf.CeilToInt((float)shown.Count / perPage), 1);
			page = Mathf.Clamp(page, 0, pages - 1);
			if ((bool)PageText) {
				PageText.text = (page + 1).ToString() + "/" + pages.ToString();
			}
			if ((bool)PrevButton) {
				PrevButton.gameObject.SetActive(pages > 1);
			}
			if ((bool)NextButton) {
				NextButton.gameObject.SetActive(pages > 1);
			}
			GrahamVRCosmeticsData worn = Load();
			for (int i = 0; i < Cards.Count; i++) {
				Card card = Cards[i];
				int index = i + page * perPage;
				if ((bool)card.Button) {
					card.Button.gameObject.SetActive(index < shown.Count);
				}
				if (index >= shown.Count) continue;
				GrahamVRWardrobeCatalog.Item item = shown[index];
				bool equipped = String.Equals(worn.Get(item.slot), item.id, StringComparison.OrdinalIgnoreCase);
				if ((bool)card.Picture) {
					card.Picture.sprite = item.picture;
					card.Picture.enabled = item.picture != null;
				}
				if ((bool)card.Name) {
					card.Name.text = GrahamVRWardrobeCatalog.NameOf(item);
				}
				if ((bool)card.State) {
					card.State.text = equipped ? "EQUIPPED" : "TAP TO WEAR";
					card.State.color = equipped ? Selected : Idle;
				}
			}
			if ((bool)InfoText) {
				InfoText.text = shown.Count == 0 ? "Nothing here yet. Unlock items in the Shop!" : shown.Count.ToString() + (shown.Count == 1 ? " item" : " items");
			}
		}

		public GrahamVRLoadingWardrobe()
		{
			// Rebuilt from native code (token 0x06000BFF, RVA 0x2FD9E40)
			Categories = new GrahamVRPokeButton[0];
			Cards = new List<Card>();
			Selected = new Color(0.165f, 0.84f, 0.92f, 1f);
			Idle = new Color(0.24f, 0.52f, 0.59f, 1f);
			shown = new List<GrahamVRWardrobeCatalog.Item>();
		}
	}
}
