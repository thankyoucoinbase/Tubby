using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR.Networking
{
	public class GrahamVRBundleInfoPanel : MonoBehaviour
	{
		public GrahamVRBundleCatalog Catalog;

		public string CatalogId;

		public GrahamVRIAPButton Button;

		public string[] IncludesList;

		public TMP_Text Title;

		public TMP_Text Includes;

		public TMP_Text Description;

		public TMP_Text Price;

		[TextArea]
		public string DisclaimerText;

		public TMP_Text Disclaimer;

		private void Start()
		{
			// Rebuilt from native code (token 0x060008AF, RVA 0x2F9D0DC)
			Refresh();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060008B0, RVA 0x2F9D4D8)
			if (!(bool)Price) return;
			if (!(bool)Button) return;
			if (!(bool)Button.price) return;
			if (Price.text == Button.price.text) return;
			Price.text = Button.price.text;
		}

		public void Refresh()
		{
			// Rebuilt from native code (token 0x060008B1, RVA 0x2F9D0E0)
			GrahamVRBundleCatalog.Bundle bundle = Catalog == null ? null : Catalog.Find(CatalogId);
			if ((bool)Title) {
				Title.text = bundle != null && !string.IsNullOrEmpty(bundle.DisplayName) ? bundle.DisplayName : CatalogId;
			}
			string[] lines;
			if (IncludesList != null && IncludesList.Length != 0) {
				lines = IncludesList;
			} else if (bundle != null && bundle.GrantItems != null && bundle.GrantItems.Length != 0) {
				lines = bundle.GrantItems;
			} else {
				lines = new string[] { "COMING SOON" };
			}
			string includes = string.Join("\n", lines);
			if (bundle != null && bundle.Gold >= 1) {
				includes = includes + "\n+" + bundle.Gold.ToString("N0", CultureInfo.InvariantCulture) + " GOLD";
			}
			if ((bool)Includes) {
				Includes.text = includes;
			}
			if ((bool)Description) {
				Description.text = "";
			}
			if ((bool)Disclaimer) {
				Disclaimer.text = DisclaimerText ?? "";
			}
			if ((bool)Price && (bool)Button && (bool)Button.price) {
				Price.text = Button.price.text;
			}
		}

		public static GrahamVRBundleInfoPanel Build(Transform parent, Vector3 worldPos, Quaternion worldRot, Vector2 size, Rect button, TMP_FontAsset font)
		{
			// Rebuilt from native code (token 0x060008B2, RVA 0x2F9D628)
			GameObject go = new GameObject("BundleInfoPanel", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
			go.transform.SetPositionAndRotation(worldPos, worldRot);
			go.transform.localScale = Vector3.one / 2000f;
			float w = size.x * 2000f;
			float h = size.y * 2000f;
			((RectTransform)go.transform).sizeDelta = new Vector2(w, h);
			go.transform.SetParent(parent, true);
			go.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
			go.GetComponent<CanvasScaler>().dynamicPixelsPerUnit = 4f;
			Image background = Rect(go.transform, "Background", 0f, 0f, w, h).gameObject.AddComponent<Image>();
			background.color = new Color(0f, 0f, 0f, 1f);
			background.raycastTarget = false;
			float left = button.x * 2000f;
			float bottom = button.y * 2000f;
			float right = button.width * 2000f + left;
			float top = button.height * 2000f + bottom;
			GrahamVRBundleInfoPanel panel = go.AddComponent<GrahamVRBundleInfoPanel>();
			panel.Title = Text(go.transform, "Title", font, 60f, h - 120f, w - 60f, h - 22f, 70f, FontStyles.Normal, TextAlignmentOptions.Center, new Color(1f, 1f, 1f, 1f));
			panel.Title.characterSpacing = 4f;
			TMP_Text header = Text(go.transform, "Includes Header", font, 60f, top + 8f, w - 60f, h - 128f, 30f, FontStyles.Normal, TextAlignmentOptions.Center, new Color(0.7f, 0.7f, 0.7f, 1f));
			header.text = "INCLUDES";
			header.characterSpacing = 8f;
			panel.Includes = Text(go.transform, "Includes Left", font, 60f, bottom + 10f, left - 70f, top + 4f, 30f, FontStyles.Normal, TextAlignmentOptions.Right, new Color(1f, 1f, 1f, 1f));
			panel.Includes.enableWordWrapping = false;
			panel.Includes.fontSizeMax = 28f;
			panel.Includes.fontSizeMin = 14f;
			panel.Includes.lineSpacing = 10f;
			panel.Description = Text(go.transform, "Includes Right", font, right + 70f, bottom + 10f, w - 60f, top, 30f, FontStyles.Normal, TextAlignmentOptions.Left, new Color(1f, 1f, 1f, 1f));
			panel.Description.enableWordWrapping = false;
			panel.Description.enableAutoSizing = false;
			panel.Description.fontSize = 26f;
			panel.Disclaimer = Text(go.transform, "Disclaimer", font, right + 40f, bottom, w - 40f, top, 20f, FontStyles.Normal, TextAlignmentOptions.BottomLeft, new Color(0.6f, 0.6f, 0.6f, 1f));
			panel.Disclaimer.fontSizeMin = 12f;
			panel.Disclaimer.lineSpacing = 6f;
			panel.Disclaimer.text = "";
			panel.Price = Text(go.transform, "Price", font, left + 8f, bottom + 8f, right - 8f, top - 8f, 40f, FontStyles.Normal, TextAlignmentOptions.Center, new Color(0.08f, 0.08f, 0.1f, 1f));
			Vector3 pricePos = panel.Price.rectTransform.localPosition;
			panel.Price.rectTransform.localPosition = new Vector3(pricePos.x, pricePos.y, -54f);
			panel.Price.text = "";
			return panel;
		}

		private static RectTransform Rect(Transform parent, string name, float x0, float y0, float x1, float y1)
		{
			// Rebuilt from native code (token 0x060008B3, RVA 0x2F9DF58)
			RectTransform rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
			rt.SetParent(parent, false);
			rt.anchorMin = rt.anchorMax = Vector2.zero;
			rt.pivot = Vector2.zero;
			rt.anchoredPosition = new Vector2(x0, y0);
			rt.sizeDelta = new Vector2(Mathf.Max(0f, x1 - x0), Mathf.Max(0f, y1 - y0));
			return rt;
		}

		private static TMP_Text Text(Transform parent, string name, TMP_FontAsset font, float x0, float y0, float x1, float y1, float size, FontStyles style, TextAlignmentOptions align, Color c)
		{
			// Rebuilt from native code (token 0x060008B4, RVA 0x2F9E1A4)
			TextMeshProUGUI text = Rect(parent, name, x0, y0, x1, y1).gameObject.AddComponent<TextMeshProUGUI>();
			if ((bool)font) {
				text.font = font;
			}
			text.fontSize = size;
			text.fontStyle = style;
			text.alignment = align;
			text.color = c;
			text.enableAutoSizing = true;
			text.fontSizeMin = 12f;
			text.fontSizeMax = size;
			text.raycastTarget = false;
			return text;
		}

		public GrahamVRBundleInfoPanel()
		{
			// Rebuilt from native code (token 0x060008B5, RVA 0x2F9E368)
			IncludesList = new string[0];
		}
	}
}
