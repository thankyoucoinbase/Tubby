using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR.Company
{
	[DisallowMultipleComponent]
	[AddComponentMenu("Graham Company/Mod Menu Display")]
	public class GrahamVRModMenuDisplay : MonoBehaviour
	{
		public enum MenuKind
		{
			MiniSize = 0,
			SuperSize = 1,
			Size = 2,
			Mini = 3,
			Mod = 4,
			Super = 5,
			Xmas = 6,
			NewYear = 7,
			Seasonal = 8,
			Punch = 9
		}

		public enum Theme
		{
			Normal = 0,
			Christmas = 1,
			NewYear = 2,
			Seasonal = 3
		}

		[Serializable]
		public class Button
		{
			public string label;

			public string input;

			public string action;

			public Color color;

			public Button()
			{
				// Rebuilt from native code (token 0x06001514, RVA 0x30C5938)
				color = new Color(0f, 0f, 0f, 0f);
			}
		}

		[Serializable]
		public class Row
		{
			public List<Button> buttons;

			public Row()
			{
				// Rebuilt from native code (token 0x06001515, RVA 0x30C5944)
				buttons = new List<GrahamVRModMenuDisplay.Button>();
			}
		}

		[Header("Content")]
		public MenuKind kind;

		public string title;

		public string subtitle;

		public string footer;

		public Color accent;

		public Theme theme;

		public List<Row> rows;

		[Header("Size")]
		public float width;

		public float unitSize;

		[Header("Hand menu")]
		public bool interactive;

		public string handTag;

		public string buttonLayer;

		public bool showSizeReadout;

		[Header("Look (filled in by the spawner)")]
		public TMP_FontAsset font;

		public Material titleMaterial;

		public Material labelMaterial;

		public Sprite outlineSprite;

		public Sprite glowSprite;

		public Sprite radialSprite;

		public Sprite discSprite;

		public Sprite treeSprite;

		public Sprite candyCaneSprite;

		public Sprite fireworkSprite;

		public Sprite iciclesSprite;

		public Sprite snowflakeSprite;

		[SerializeField]
		[HideInInspector]
		private RectTransform board;

		private GrahamVRMenuSnow effects;

		[SerializeField]
		[HideInInspector]
		private List<GrahamVRMenuButton> pokeButtons;

		[SerializeField]
		[HideInInspector]
		private TextMeshProUGUI sizeReadout;

		private const float Pad = 18f;

		private const float TitleH = 34f;

		private const float SubtitleH = 14f;

		private const float RowH = 40f;

		private const float RowGap = 10f;

		private const float ColGap = 10f;

		private const float GlowReach = 10f;

		private const float Border = 1.5f;

		private const float InputW = 22f;

		private const float ReadoutH = 18f;

		private const float PressFront = 14f;

		private const float PressBack = 6f;

		private const float Frame = 13f;

		private const float Rail = 24f;

		private const float RailGap = 8f;

		private const float PlateH = 30f;

		private const float SSubH = 11f;

		private const float SRowH = 34f;

		private const float SRowGap = 9f;

		private const float Depth = 4f;

		private const int RowsPerPage = 8;

		private const float ZBack = 9f;

		private const float ZBody = 5f;

		private const float ZRail = -2f;

		private const float ZFrame = -4f;

		private const float ZButton = 2f;

		private const float ZButtonFace = -5f;

		private const float ZPlate = -7f;

		private const float ZCaps = -6f;

		private const float ZLights = -8f;

		private const float ZSnow = -9f;

		[SerializeField]
		[HideInInspector]
		private List<RectTransform> pages;

		[SerializeField]
		[HideInInspector]
		private GrahamVRMenuButton prevArrow;

		[SerializeField]
		[HideInInspector]
		private GrahamVRMenuButton nextArrow;

		[SerializeField]
		[HideInInspector]
		private TextMeshProUGUI pageBadge;

		private int page;

		private static readonly Color SeasonGold;

		private static readonly Color SeasonGoldLight;

		private static readonly Color SeasonGoldDark;

		private static readonly Color SeasonRed;

		private static readonly Color SeasonGreen;

		private static readonly Color ChristmasRed;

		private static readonly Color ChristmasGreen;

		private static readonly Color ChristmasBlue;

		private static readonly Color Gold;

		private static readonly Color Silver;

		private static readonly Color Magenta;

		private static readonly Color Turquoise;

		private static readonly Color IceWhite;

		private static readonly Color IceBlue;

		public IReadOnlyList<GrahamVRMenuButton> PokeButtons
		{
			get
			{
				// Rebuilt from native code (token 0x060014EC, RVA 0x30BD06C)
				return pokeButtons;
			}
		}

		public TextMeshProUGUI SizeReadout
		{
			get
			{
				// Rebuilt from native code (token 0x060014ED, RVA 0x30BD074)
				return sizeReadout;
			}
		}

		public bool IsSizeMenu
		{
			get
			{
				// Rebuilt from native code (token 0x060014EE, RVA 0x30BD07C)
				return (ulong)kind < (ulong)3;
			}
		}

		public float BoardHeight
		{
			get
			{
				// Rebuilt from native code (token 0x060014EF, RVA 0x30BD0D8)
				float num;
				if (board == null) {
					num = 0;
				} else {
					num = board.sizeDelta.y * unitSize;
				}
				return num;
			}
		}

		public bool ManagedByMods { get; set; }

		public static bool IsSizeKind(MenuKind kind)
		{
			// Rebuilt from native code (token 0x060014EB, RVA 0x30BD060)
			return (ulong)kind < (ulong)3;
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x060014F2, RVA 0x30BD170)
			if (!interactive) return;
			if (!UnityEngine.Application.isPlaying) return;
			if (!ManagedByMods) {
				this.gameObject.SetActive(false);
			}
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x060014F3, RVA 0x30BD204)
			if (prevArrow != null) {
				prevArrow.onPressed.AddListener(() => ShowPage(page - 1));
			}
			if (nextArrow == null) return;
			nextArrow.onPressed.AddListener(() => ShowPage(page + 1));
		}

		public void ShowPage(int index)
		{
			// Rebuilt from native code (token 0x060014F4, RVA 0x30BD368)
			if (pages.Count == 0) return;
			page = index - index / pages.Count * pages.Count + pages.Count - (index - index / pages.Count * pages.Count + pages.Count) / pages.Count * pages.Count;
			for (int local = 0; local < pages.Count; local++) {
				if (pages[local] != null) {
					pages[local].gameObject.SetActive(local == page);
				}
			}
			if (pageBadge == null) return;
			var textMeshProUGUI = pageBadge;
			var num = page + 1;
			var text = num.ToString();
			num = pages.Count;
			textMeshProUGUI.text = text + "/" + num.ToString();
		}

		public void Build()
		{
			// Rebuilt from native code (token 0x060014F5, RVA 0x30BD540)
			if (board != null) {
				if (!UnityEngine.Application.isPlaying) {
					UnityEngine.Object.DestroyImmediate(board.gameObject);
				} else {
					UnityEngine.Object.Destroy(board.gameObject);
				}
			}
			var count = pokeButtons.Count;
			pokeButtons.Clear();
			if (!(count < 1)) {
			}
			var count2 = pages.Count;
			pages.Clear();
			if (!(count2 < 1)) {
			}
			nextArrow = null;
			prevArrow = null;
			pageBadge = null;
			sizeReadout = null;
			effects = null;
			page = 0;
			if (font == null) {
				font = UnityEngine.Resources.Load<TMP_FontAsset>("KodeMono-VariableFont_wght SDF");
			}
			if (theme == Theme.Normal) {
				BuildClassic(); return;
			}
			BuildSeasonal();
		}

		private void BuildClassic()
		{
			// Rebuilt from native code (token 0x060014F6, RVA 0x30BD798)
			float num;
			var theme2 = theme;
			var g = GrahamVRModMenuDisplay.Gold.g;
			var r = GrahamVRModMenuDisplay.Gold.r;
			var a = GrahamVRModMenuDisplay.Gold.a;
			var b = GrahamVRModMenuDisplay.Gold.b;
			var legend = BuildLegend();
			if (rows.Count < 1) {
				num = 0;
			} else {
				num = (float)rows.Count * 40f + (float)(rows.Count - 1) * 10f;
			}
			var local = (!showSizeReadout ? 0 : 30f);
			var isNullOrEmpty = String.IsNullOrEmpty(legend);
			MakeCanvas((isNullOrEmpty ? 0 : 26f) + (num + 97.5f + local) + 37.5f);
			var g_2 = accent.g;
			var b_2 = accent.b;
			var r_2 = accent.r;
			var g_3 = accent.g;
			var b_3 = accent.b;
			var a_2 = accent.a;
			var g_4 = accent.g;
			var b_4 = accent.b;
			var a_3 = accent.a;
			var image = Img("Glow", board, glowSprite, new Color(accent.r, g_2, b_2, 0.25f));
			GrahamVRModMenuDisplay.Sliced(image, 1f);
			GrahamVRModMenuDisplay.Stretch(image.rectTransform, 24f);
			var image2 = Img("Background", board, null, GrahamVRMenuTheme.Background);
			GrahamVRModMenuDisplay.Place(Img("Bloom", board, radialSprite, new Color(accent.r, accent.g, accent.b, 0.1f)).rectTransform, new Vector2(0, -60f), new Vector2(width * 1.1f, 160f));
			GrahamVRModMenuDisplay.Sliced(Img("Border", board, outlineSprite, new Color(accent.r, accent.g, accent.b, 0.45f)), 1.3333334f);
			float num2;
			if (theme2 != Theme.Christmas) {
				if (theme2 != Theme.NewYear) {
					num2 = width;
				} else {
					BuildFalling((isNullOrEmpty ? 0 : 26f) + (num + 97.5f + local) + 37.5f, true);
					var num16 = width;
					if (fireworkSprite == null) {
						num2 = num16;
					} else {
						GrahamVRModMenuDisplay.Place(Img("Title Firework", board, fireworkSprite, new Color(GrahamVRModMenuDisplay.Gold.r, GrahamVRModMenuDisplay.Gold.g, GrahamVRModMenuDisplay.Gold.b, 0.22f)).rectTransform, new Vector2(0, -35f), new Vector2(150f, 150f));
						num2 = num16;
					}
				}
			} else {
				BuildFalling((isNullOrEmpty ? 0 : 26f) + (num + 97.5f + local) + 37.5f, false);
				num2 = width;
			}
			GrahamVRModMenuDisplay.Place(Img("Title Glow", board, radialSprite, new Color(accent.r, accent.g, accent.b, 0.18f)).rectTransform, new Vector2(0, -35f), new Vector2(num2 + -36f, 74.8f));
			var textMeshProUGUI = Txt("Title", board, title, new Vector2(0, -35f), new Vector2(num2 + -36f, 34f), 24f, new Color(r_2 + (1f - r_2) * 0.25f, g_3 + (1f - g_3) * 0.25f, b_3 + (1f - b_3) * 0.25f, a_2 + (1f - a_2) * 0.25f), titleMaterial, true);
			textMeshProUGUI.characterSpacing = 4f;
			textMeshProUGUI.enableAutoSizing = true;
			textMeshProUGUI.fontSizeMin = 14f;
			textMeshProUGUI.fontSizeMax = 24f;
			if (theme2 != Theme.Christmas) {
				if (!(theme2 != Theme.NewYear)) {
					var r_3 = GrahamVRModMenuDisplay.Gold.r;
					var g_5 = GrahamVRModMenuDisplay.Gold.g;
					var b_5 = GrahamVRModMenuDisplay.Gold.b;
					var a_4 = GrahamVRModMenuDisplay.Gold.a;
					textMeshProUGUI.color = new Color(1f, 1f, 1f, 1f);
					textMeshProUGUI.enableVertexGradient = true;
					textMeshProUGUI.colorGradient = new VertexGradient(new Color(r_3, g_5, b_5, a_4), new Color(r_3, g_5, b_5, a_4), new Color(1f, 1f, 1f, 1f), new Color(1f, 1f, 1f, 1f));
				}
			} else {
				textMeshProUGUI.color = new Color(1f, 1f, 1f, 1f);
				textMeshProUGUI.richText = true;
				textMeshProUGUI.text = GrahamVRModMenuDisplay.AlternateColours(title, GrahamVRModMenuDisplay.ChristmasRed, GrahamVRModMenuDisplay.ChristmasGreen);
			}
			var rectTransform = board;
			string text;
			if (subtitle != null) {
				text = subtitle;
			} else {
				text = "";
			}
			var local2 = a_2 + 0.45f * (1f - a_2);
			var text2 = text.ToUpperInvariant();
			float num3;
			float num4;
			float num5;
			float num6;
			if ((ulong)(theme2 - 1) < (ulong)2) {
				num3 = a;
				num4 = b;
				num5 = g;
				num6 = r;
			} else {
				num3 = a_2 + 0.45f * (1f - a_2);
				num4 = b_2 + (0 - b_2) * 0.45f;
				num5 = g_2 + (0 - g_2) * 0.45f;
				num6 = r_2 + (0 - r_2) * 0.45f;
			}
			Txt("Subtitle", rectTransform, text2, new Vector2(0, -63f), new Vector2(num2 + -36f, 14f), 9.5f, new Color(num6, num5, num4, num3), null, false).characterSpacing = 8f;
			var r_4 = accent.r;
			var image3 = Line("Divider", board, new Vector2(0, -82.75f), new Vector2(num2 + -36f, 1.5f), new Color(r_4, accent.g, accent.b, 0.3f));
			var num17 = (num2 + -36f) * 0.5f;
			var local3 = -97.5f;
			var local4 = 0;
			float num7;
			int num8;
			while (!(local4 >= rows.Count)) {
				var buttons = rows[local4].buttons;
				if (buttons.Count < 1) {
					num7 = local3;
					num8 = local4;
				} else {
					var local5 = (num2 + -36f - (float)(buttons.Count - 1) * 10f) / (float)buttons.Count;
					var num18 = local3 + -20f;
					var num19 = local3;
					var local6 = local4;
					var local7 = 0;
					do {
						BuildClassicButton(buttons[local7], new Vector2(local5 * 0.5f - (num2 + -36f) * 0.5f + (local5 + 10f) * (float)local7, num18), new Vector2(local5, 40f));
						local7++;
					} while (local7 < buttons.Count);
					num7 = num19;
					num8 = local6;
				}
				local3 = num7 + -50f;
				local4 = num8 + 1;
			}
			var local8 = (rows.Count < 1 ? local3 : local3 + 10f);
			float num9;
			if (!showSizeReadout) {
				num9 = local8;
			} else {
				sizeReadout = Txt("Size Readout", board, "SIZE 1.00x", new Vector2(0, local8 + -12f + -9f), new Vector2(num2 + -36f, 18f), 14f, new Color(r_2 + (1f - r_2) * 0.25f, g_3 + (1f - g_3) * 0.25f, b_3 + (1f - b_3) * 0.25f, a_2 + (1f - a_2) * 0.25f), labelMaterial, true);
				sizeReadout.characterSpacing = 8f;
				num9 = local8 + -12f + -18f;
			}
			float num10;
			float num11;
			float num12;
			float num13;
			float num14;
			float num15;
			if (String.IsNullOrEmpty(legend)) {
				num15 = num9;
			} else {
				if ((ulong)(theme2 - 1) > (ulong)(1)) {
					num10 = a_2 + 0.45f * (1f - a_2);
					num12 = r_2 + (0 - r_2) * 0.45f;
					num13 = g_2 + (0 - g_2) * 0.45f;
					num14 = b_2 + (0 - b_2) * 0.45f;
				} else {
					local2 = a + (1f - a) * 0.35f;
					num10 = a + (1f - a) * 0.35f;
					num11 = a + (1f - a) * 0.35f;
					num12 = r + (0 - r) * 0.35f;
					num13 = g + (0 - g) * 0.35f;
					num14 = b + (0 - b) * 0.35f;
				}
				Txt("Legend", board, legend, new Vector2(0, num9 + -12f + -7f), new Vector2(num2 + -36f, 14f), 9.5f, new Color(num12, num13, num14, num10), null, false).characterSpacing = 4f;
				num15 = num9 + -12f + -14f;
			}
			var textMeshProUGUI2 = Txt("Footer", board, footer, new Vector2(0, num15 + -12f + -6f), new Vector2(num2 + -36f, 12f), 8.5f, new Color(((ulong)(theme2 - 1) < (ulong)2 ? r : r_2 + (0 - r_2) * 0.65f), ((ulong)(theme2 - 1) < (ulong)2 ? g : g_2 + (0 - g_2) * 0.65f), ((ulong)(theme2 - 1) < (ulong)2 ? b : b_2 + (0 - b_2) * 0.65f), ((ulong)(theme2 - 1) < (ulong)2 ? a : a_2 + 0.65f * (1f - a_2))), null, false);
			textMeshProUGUI2.characterSpacing = 10f;
			textMeshProUGUI2.enableAutoSizing = true;
			textMeshProUGUI2.fontSizeMax = textMeshProUGUI2.fontSize;
			textMeshProUGUI2.fontSizeMin = textMeshProUGUI2.fontSize * 0.5f;
			if (theme2 != Theme.Christmas) {
				if (theme2 != Theme.NewYear) return;
				var colorArray = new Color[] { GrahamVRModMenuDisplay.Gold, GrahamVRModMenuDisplay.Silver, GrahamVRModMenuDisplay.Magenta, GrahamVRModMenuDisplay.Turquoise };
				BuildBorderLights((isNullOrEmpty ? 0 : 26f) + (num + 97.5f + local) + 37.5f, colorArray);
				BuildNewYearDecor((isNullOrEmpty ? 0 : 26f) + (num + 97.5f + local) + 37.5f);
				return;
			}
			var colorArray2 = new Color[] { GrahamVRModMenuDisplay.ChristmasRed, GrahamVRModMenuDisplay.ChristmasGreen, GrahamVRModMenuDisplay.Gold, GrahamVRModMenuDisplay.ChristmasBlue };
			BuildBorderLights((isNullOrEmpty ? 0 : 26f) + (num + 97.5f + local) + 37.5f, colorArray2);
			BuildChristmasDecor((isNullOrEmpty ? 0 : 26f) + (num + 97.5f + local) + 37.5f);
		}

		private void MakeCanvas(float height)
		{
			// Rebuilt from native code (token 0x060014F7, RVA 0x30C0720)
			var typeArray = new System.Type[] { typeof(RectTransform) };
			var gameObject = new GameObject("Board", typeArray) { layer = this.gameObject.layer };
			board = (RectTransform)gameObject.transform;
			board.SetParent(this.transform, false);
			board.pivot = new Vector2(0.5f, 0);
			board.sizeDelta = new Vector2(width, height);
			board.localScale = new Vector3(unitSize * Vector3.one.x, unitSize * Vector3.one.y, Vector3.one.z * unitSize);
			var canvas = gameObject.AddComponent<Canvas>();
			canvas.renderMode = UnityEngine.RenderMode.WorldSpace;
			canvas.additionalShaderChannels = canvas.additionalShaderChannels | (AdditionalCanvasShaderChannels)0x19;
			if (!interactive) return;
			var rigidbody = gameObject.AddComponent<Rigidbody>();
			rigidbody.isKinematic = true;
			rigidbody.useGravity = false;
		}

		private void BuildClassicButton(Button button, Vector2 center, Vector2 size)
		{
			// Rebuilt from native code (token 0x060014F8, RVA 0x30C191C)
			float r;
			float g;
			float b;
			float a;
			if (!(button.color.a > 0)) {
				r = accent.r;
				g = accent.g;
				b = accent.b;
				a = accent.a;
			} else {
				r = button.color.r;
				g = button.color.g;
				b = button.color.b;
				a = 1f;
			}
			var rectTransform = Rect("Button " + button.label, board, center, size);
			var image = Img("Glow", rectTransform, glowSprite, new Color(r, g, b, 0.18f));
			GrahamVRModMenuDisplay.Sliced(image, 2.4f);
			GrahamVRModMenuDisplay.Stretch(image.rectTransform, 10f);
			var image2 = Img("Fill", rectTransform, null, new Color(r, g, b, 0.14f));
			var image3 = Img("Border", rectTransform, outlineSprite, new Color(r, g, b, 0.95f));
			GrahamVRModMenuDisplay.Sliced(image3, 1.3333334f);
			var isNullOrWhiteSpace = String.IsNullOrWhiteSpace(button.input);
			var text = (button.label == null ? "" : button.label);
			var num = text.Trim().Length;
			var textMeshProUGUI = Txt("Label", rectTransform, text, new Vector2((isNullOrWhiteSpace ? 0 : -14f), 0), new Vector2(size.x + -16f - (isNullOrWhiteSpace ? 0 : 28f), size.y), (num == 1 ? 26f : 15f), new Color(r + (1f - r) * 0.25f, g + (1f - g) * 0.25f, b + (1f - b) * 0.25f, a + (1f - a) * 0.25f), labelMaterial, true);
			textMeshProUGUI.characterSpacing = (num == 1 ? 0 : 2f);
			if (!isNullOrWhiteSpace) {
				var rectTransform2 = Rect("Input", rectTransform, new Vector2(size.x * 0.5f + -8f + -11f, 0), new Vector2(22f, 20f));
				var image4 = Img("Fill", rectTransform2, null, new Color(0, 0, 0, 0.45f));
				GrahamVRModMenuDisplay.Sliced(Img("Border", rectTransform2, outlineSprite, new Color(r, g, b, 0.6f)), 2f);
				var textMeshProUGUI2 = Txt("Text", rectTransform2, button.input.Trim().ToUpperInvariant(), Vector2.zero, new Vector2(22f, 20f), 11f, new Color(r, g, b, a), null, true);
			}
			if (!interactive) return;
			var num2 = LayerMask.NameToLayer(buttonLayer);
			if (num2 >= 0) {
				rectTransform.gameObject.layer = num2;
			}
			var grahamVRMenuButton = rectTransform.gameObject.AddComponent<GrahamVRMenuButton>();
			grahamVRMenuButton.HandTag = handTag;
			grahamVRMenuButton.style = GrahamVRMenuButton.Style.Primary;
			grahamVRMenuButton.Accent = new Color(r, g, b, a);
			grahamVRMenuButton.value = button.action;
			grahamVRMenuButton.label = textMeshProUGUI;
			grahamVRMenuButton.glow = image;
			grahamVRMenuButton.fill = image2;
			grahamVRMenuButton.border = image3;
			grahamVRMenuButton.SetLabelMaterials(textMeshProUGUI.fontSharedMaterial, textMeshProUGUI.fontSharedMaterial);
			var boxCollider = rectTransform.GetComponent<BoxCollider>();
			boxCollider.isTrigger = true;
			boxCollider.size = new Vector3(size.x, size.y, 20f);
			boxCollider.center = new Vector3(0, 0, -4f);
			grahamVRMenuButton.SnapVisuals();
			pokeButtons.Add(grahamVRMenuButton);
		}

		private void BuildSeasonal()
		{
			// Rebuilt from native code (token 0x060014F9, RVA 0x30BE530)
			int pageCount = Mathf.Max(1, Mathf.CeilToInt(rows.Count / (float)RowsPerPage));
			int count = rows.Count;
			string legend = BuildLegend();
			int shownRows = Mathf.Min(count, RowsPerPage);
			float rowsHeight = count < 1 ? 0f : shownRows * SRowH + (shownRows - 1) * SRowGap;
			float readout = showSizeReadout ? 26f : 0f;
			bool noLegend = string.IsNullOrEmpty(legend);
			float height = (noLegend ? 0f : 20f) + (rowsHeight + 78f + 4f + readout) + 40f;
			float inner = width - 98f;
			MakeCanvas(height);
			effects = Rect("Effects", board, Vector2.zero, Vector2.zero).gameObject.AddComponent<GrahamVRMenuSnow>();
			if (glowSprite != null)
			{
				Image shadow = Img("Shadow", board, glowSprite, new Color(0f, 0f, 0f, 0.55f));
				Sliced(shadow, 1.5f);
				Stretch(shadow.rectTransform, 16f);
				Z(shadow, 11f);
			}
			Image back = Img("Back", board, null, new Color(0.22f, 0.13f, 0.03f, 1f));
			Stretch(back.rectTransform, 2f);
			Z(back, ZBack);
			Image bodyEdge = Img("Body Edge", board, null, new Color(0.24f, 0.01f, 0.03f, 1f));
			Stretch(bodyEdge.rectTransform, -11f);
			Z(bodyEdge, ZBody);
			Image body = Img("Body", board, null, SeasonRed);
			Stretch(body.rectTransform, -15f);
			Z(body, ZBody);
			if (radialSprite != null)
			{
				Image bloom = Img("Bloom", board, radialSprite, new Color(1f, 0.4f, 0.35f, 0.2f));
				Place(bloom.rectTransform, new Vector2(0f, height * -0.45f), new Vector2(width * 0.95f, height * 0.85f));
				Z(bloom, ZBody);
			}
			Image frameShadow = Img("Frame Shadow Top", board, null, new Color(0f, 0f, 0f, 0.35f));
			Place(frameShadow.rectTransform, new Vector2(0f, -17f), new Vector2(width - 26f, 6f));
			Z(frameShadow, ZBody);
			for (int side = -1; side <= 1; side += 2)
			{
				BuildRail(side, (width * 0.5f - 13f - 4f - 12f) * side, -21f, -(height - 13f - 8f), pageCount > 1);
			}
			TextMeshProUGUI subtitleText = Txt("Subtitle", board, (subtitle ?? "").ToLowerInvariant(), new Vector2(0f, -62.5f), new Vector2(inner, SSubH), 8f, new Color(1f, 0.88f, 0.6f, 1f), null, false);
			subtitleText.characterSpacing = 3f;
			Z(subtitleText, ZBody);
			for (int p = 0; p < pageCount; p++)
			{
				RectTransform pageRoot = Rect("Page " + (p + 1), board, Vector2.zero, Vector2.zero);
				pageRoot.anchorMax = new Vector2(0.5f, 1f);
				pageRoot.anchorMin = new Vector2(0.5f, 1f);
				pages.Add(pageRoot);
				float y = -78f;
				for (int r = p * RowsPerPage; r < Mathf.Min(rows.Count, (p + 1) * RowsPerPage); r++)
				{
					List<Button> buttons = rows[r].buttons;
					if (buttons.Count >= 1)
					{
						float w = (inner - (buttons.Count - 1) * ColGap) / buttons.Count;
						for (int b = 0; b < buttons.Count; b++)
						{
							BuildSeasonButton(buttons[b], pageRoot, new Vector2(w * 0.5f - inner * 0.5f + (w + ColGap) * b, y - 17f), new Vector2(w, SRowH));
						}
					}
					y -= SRowH + SRowGap;
				}
				if (p != 0)
				{
					pageRoot.gameObject.SetActive(false);
				}
			}
			float below = -78f - (rowsHeight + 4f);
			if (showSizeReadout)
			{
				sizeReadout = Txt("Size Readout", board, "SIZE 1.00x", new Vector2(0f, below - 8f - 9f), new Vector2(inner, ReadoutH), 14f, SeasonGold, labelMaterial, true);
				sizeReadout.characterSpacing = 8f;
				Z(sizeReadout, ZBody);
				below = below - 8f - ReadoutH;
			}
			if (!string.IsNullOrEmpty(legend))
			{
				TextMeshProUGUI legendText = Txt("Legend", board, legend, new Vector2(0f, below - 8f - 6f), new Vector2(inner, 12f), 8.5f, new Color(1f, 0.88f, 0.6f, 1f), null, false);
				legendText.characterSpacing = 3f;
				Z(legendText, ZBody);
				below = below - 8f - 12f;
			}
			TextMeshProUGUI footerText = Txt("Footer", board, footer, new Vector2(0f, below - 8f - 5.5f), new Vector2(inner, 11f), 7.5f, SeasonGold, null, false);
			footerText.characterSpacing = 8f;
			footerText.enableAutoSizing = true;
			footerText.fontSizeMax = footerText.fontSize;
			footerText.fontSizeMin = footerText.fontSize * 0.5f;
			Z(footerText, ZBody);
			FrameBar("Frame Top", new Vector2(0f, -6.5f), new Vector2(width, Frame));
			FrameBar("Frame Bottom", new Vector2(0f, 6.5f - height), new Vector2(width, Frame));
			FrameBar("Frame Left", new Vector2(6.5f - width * 0.5f, height * -0.5f), new Vector2(Frame, height - 26f + 2f));
			FrameBar("Frame Right", new Vector2(width * 0.5f - 6.5f, height * -0.5f), new Vector2(Frame, height - 26f + 2f));
			float plateW = inner - 40f - 6f;
			RectTransform plate = Rect("Title Plate", board, new Vector2(-23f, -38f), new Vector2(plateW, PlateH));
			Z(plate, ZPlate);
			Image plateShadow = Img("Shadow", plate, null, new Color(0f, 0f, 0f, 0.45f));
			Place(plateShadow.rectTransform, new Vector2(2f, -3f), new Vector2(plateW + 4f, 34f));
			Z(plateShadow, 12f);
			Bevel(plate, SeasonGold, SeasonGoldLight, SeasonGoldDark, 2.5f);
			Stretch(Img("Fill", plate, null, new Color(0.05f, 0.14f, 0.07f, 1f)).rectTransform, -3.5f);
			Place(Img("Inner Shadow", plate, null, new Color(0f, 0f, 0f, 0.4f)).rectTransform, new Vector2(0f, 9.5f), new Vector2(plateW - 7f, 4f));
			for (int side = -1; side <= 1; side += 2)
			{
				RectTransform cap = Rect("End Cap", plate, new Vector2((plateW * 0.5f + 1f) * side, 0f), new Vector2(7f, 38f));
				Img("Rim", cap, null, SeasonGoldDark);
				RectTransform stripes = Img("Stripes", cap, null, Color.white).rectTransform;
				Stretch(stripes, -1f);
				stripes.gameObject.AddComponent<RectMask2D>();
				for (int y = -30; y < 30; y += 7)
				{
					Image stripe = Img("Stripe", stripes, null, new Color(0.88f, 0.1f, 0.14f, 1f));
					Place(stripe.rectTransform, new Vector2(0f, y), new Vector2(16f, 3f));
					stripe.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 35f);
				}
			}
			TextMeshProUGUI titleShadow = Txt("Title Shadow", plate, (title ?? "").ToUpperInvariant(), new Vector2(1.2f, -1f), new Vector2(plateW - 18f, 24f), 20f, new Color(0f, 0f, 0f, 0.7f), null, true);
			TextMeshProUGUI titleText = Txt("Title", plate, (title ?? "").ToUpperInvariant(), new Vector2(0f, 0.5f), new Vector2(plateW - 18f, 24f), 20f, SeasonGold, titleMaterial, true);
			foreach (TextMeshProUGUI t in new TextMeshProUGUI[] { titleShadow, titleText })
			{
				t.characterSpacing = 3f;
				t.enableAutoSizing = true;
				t.fontSizeMin = 9f;
				t.fontSizeMax = 20f;
			}
			titleText.enableVertexGradient = true;
			titleText.color = Color.white;
			titleText.colorGradient = new VertexGradient(SeasonGoldLight, SeasonGoldLight, SeasonGold, SeasonGold);
			RectTransform badge = Rect("Page Badge", board, new Vector2(plateW * 0.5f - 23f + 6f + 20f, -38f), new Vector2(40f, 26f));
			Z(badge, ZPlate);
			Bevel(badge, SeasonGold, SeasonGoldLight, SeasonGoldDark, 2f);
			Stretch(Img("Fill", badge, null, new Color(0.05f, 0.08f, 0.2f, 1f)).rectTransform, -3f);
			pageBadge = Txt("Text", badge, "1/" + pageCount, Vector2.zero, new Vector2(34f, 26f), 14f, Color.white, null, true);
			pageBadge.overflowMode = TextOverflowModes.Overflow;
			Vector2[] corners = new Vector2[]
			{
				new Vector2(6.5f - width * 0.5f, -6.5f),
				new Vector2(width * 0.5f - 6.5f, -6.5f),
				new Vector2(6.5f - width * 0.5f, 6.5f - height),
				new Vector2(width * 0.5f - 6.5f, 6.5f - height)
			};
			foreach (Vector2 corner in corners)
			{
				RectTransform plateCorner = Rect("Corner", board, corner, new Vector2(22f, 22f));
				Z(plateCorner, ZCaps);
				Bevel(plateCorner, SeasonGold, SeasonGoldLight, SeasonGoldDark, 2.5f);
				if (discSprite != null)
				{
					Place(Img("Bolt", plateCorner, discSprite, SeasonGoldDark).rectTransform, new Vector2(0f, -0.5f), new Vector2(8f, 8f));
					Place(Img("Bolt Shine", plateCorner, discSprite, SeasonGoldLight).rectTransform, new Vector2(-1f, 1f), new Vector2(4f, 4f));
				}
			}
			BuildSeasonDecor(height, -23f);
		}

		private static void Z(Component c, float z)
		{
			// Rebuilt from native code (token 0x060014FA, RVA 0x30C2CC8)
			var rectTransform = (RectTransform)c.transform;
			var anchoredPosition3D = rectTransform.anchoredPosition3D;
			rectTransform.anchoredPosition3D = new Vector3(anchoredPosition3D.x, anchoredPosition3D.y, z);
		}

		private void Bevel(RectTransform rt, Color face, Color light, Color dark, float edge)
		{
			// Rebuilt from native code (token 0x060014FB, RVA 0x30C4184)
			var image = Img("Rim", rt, null, dark);
			GrahamVRModMenuDisplay.Stretch(Img("Face", rt, null, face).rectTransform, -1.2f);
			var image2 = Img("Light Edge", rt, null, light);
			image2.rectTransform.anchorMin = new Vector2(0, 1f);
			image2.rectTransform.anchorMax = new Vector2(1f, 1f);
			image2.rectTransform.pivot = new Vector2(0.5f, 1f);
			image2.rectTransform.offsetMin = new Vector2(1.2f, -1.2f - edge);
			image2.rectTransform.offsetMax = new Vector2(-1.2f, -1.2f);
			var image3 = Img("Dark Edge", rt, null, new Color(dark.r + (face.r - dark.r) * 0.35f, dark.g + (face.g - dark.g) * 0.35f, dark.b + (face.b - dark.b) * 0.35f, dark.a + (face.a - dark.a) * 0.35f));
			image3.rectTransform.anchorMin = Vector2.zero;
			image3.rectTransform.anchorMax = new Vector2(1f, 0);
			image3.rectTransform.pivot = new Vector2(0.5f, 0);
			image3.rectTransform.offsetMin = new Vector2(1.2f, 1.2f);
			image3.rectTransform.offsetMax = new Vector2(-1.2f, edge + 1.2f);
		}

		private void FrameBar(string objectName, Vector2 center, Vector2 size)
		{
			// Rebuilt from native code (token 0x060014FC, RVA 0x30C3FC8)
			var rectTransform = Rect(objectName, board, center, size);
			GrahamVRModMenuDisplay.Z(rectTransform, -4f);
			Bevel(rectTransform, GrahamVRModMenuDisplay.SeasonGold, GrahamVRModMenuDisplay.SeasonGoldLight, GrahamVRModMenuDisplay.SeasonGoldDark, 3f);
			GrahamVRModMenuDisplay.Place(Img("Groove", rectTransform, null, new Color(GrahamVRModMenuDisplay.SeasonGoldDark.r, GrahamVRModMenuDisplay.SeasonGoldDark.g, GrahamVRModMenuDisplay.SeasonGoldDark.b, 0.6f)).rectTransform, Vector2.zero, new Vector2((size.x > size.y ? size.x + -8f : 1.5f), (size.x > size.y ? 1.5f : size.y + -8f)));
		}

		private void BuildRail(int side, float x, float top, float bottom, bool turnsPages)
		{
			// Rebuilt from native code (token 0x060014FD, RVA 0x30C2D60)
			float length = top - bottom;
			RectTransform rail = Rect(side >= 0 ? "Rail Right" : "Rail Left", board, new Vector2(x, (top + bottom) * 0.5f), new Vector2(Rail, length));
			Z(rail, ZRail);
			Bevel(rail, SeasonGold, SeasonGoldLight, SeasonGoldDark, 2f);
			RectTransform stripes = Img("Stripes", rail, null, Color.white).rectTransform;
			Stretch(stripes, -4f);
			stripes.gameObject.AddComponent<RectMask2D>();
			for (float y = -Rail - length * 0.5f; y < length * 0.5f + Rail; y += 15f)
			{
				Image stripe = Img("Stripe", stripes, null, new Color(0.88f, 0.1f, 0.14f, 1f));
				Place(stripe.rectTransform, new Vector2(0f, y), new Vector2(Rail * 2.2f, 6f));
				stripe.rectTransform.localRotation = Quaternion.Euler(0f, 0f, side * 35f);
			}
			Place(Img("Shine", stripes, null, new Color(1f, 1f, 1f, 0.35f)).rectTransform, new Vector2(-side * Rail * 0.18f, 0f), new Vector2(Rail * 0.18f, length));
			Place(Img("Shade", stripes, null, new Color(0.25f, 0f, 0f, 0.35f)).rectTransform, new Vector2(side * Rail * 0.3f, 0f), new Vector2(Rail * 0.3f, length));
			RectTransform arrow = Rect(side >= 0 ? "Arrow Next" : "Arrow Prev", board, new Vector2(x, (top + bottom) * 0.5f), new Vector2(34f, 34f));
			Z(arrow, ZPlate);
			RectTransform diamond = Rect("Diamond", arrow, Vector2.zero, new Vector2(26f, 26f));
			diamond.localRotation = Quaternion.Euler(0f, 0f, 45f);
			Bevel(diamond, SeasonGreen, new Color(0.45f, 0.85f, 0.5f, 1f), new Color(0.02f, 0.2f, 0.07f, 1f), 3f);
			Sliced(Img("Gold Rim", diamond, outlineSprite, SeasonGold), 1f);
			Image highlight = Img("Highlight", diamond, outlineSprite, new Color(1f, 1f, 1f, 0f));
			Sliced(highlight, 1.3333334f);
			TextMeshProUGUI chevron = Txt("Chevron", arrow, side >= 0 ? ">" : "<", new Vector2(side * 0.5f, 1f), new Vector2(34f, 34f), 20f, Color.white, null, true);
			chevron.overflowMode = TextOverflowModes.Overflow;
			if (!interactive || !turnsPages) return;
			int layer = LayerMask.NameToLayer(buttonLayer);
			if (layer >= 0)
			{
				arrow.gameObject.layer = layer;
			}
			GrahamVRMenuButton button = arrow.gameObject.AddComponent<GrahamVRMenuButton>();
			button.HandTag = handTag;
			button.style = GrahamVRMenuButton.Style.Card;
			button.Accent = Color.white;
			button.label = chevron;
			button.border = highlight;
			button.SetLabelMaterials(chevron.fontSharedMaterial, chevron.fontSharedMaterial);
			BoxCollider box = arrow.GetComponent<BoxCollider>();
			box.isTrigger = true;
			box.size = new Vector3(34f, 34f, 20f);
			box.center = new Vector3(0f, 0f, -4f);
			button.SnapVisuals();
			if (side >= 0)
			{
				nextArrow = button;
			}
			else
			{
				prevArrow = button;
			}
		}

		private void BuildSeasonButton(Button button, Transform parent, Vector2 center, Vector2 size)
		{
			// Rebuilt from native code (token 0x060014FE, RVA 0x30C35D4)
			var r = GrahamVRModMenuDisplay.SeasonGreen.r;
			var g = GrahamVRModMenuDisplay.SeasonGreen.g;
			var b = GrahamVRModMenuDisplay.SeasonGreen.b;
			var a = GrahamVRModMenuDisplay.SeasonGreen.a;
			var rectTransform = Rect("Button " + button.label, parent, center, size);
			GrahamVRModMenuDisplay.Z(rectTransform, 2f);
			GrahamVRModMenuDisplay.Place(Img("Side", rectTransform, null, new Color(0.02f, 0.2f, 0.07f, 1f)).rectTransform, new Vector2(0, -4f), size);
			GrahamVRModMenuDisplay.Place(Img("Drop Shadow", rectTransform, null, new Color(0, 0, 0, 0.35f)).rectTransform, new Vector2(2f, -6.5f), size);
			var rectTransform2 = Rect("Face", rectTransform, Vector2.zero, size);
			GrahamVRModMenuDisplay.Z(rectTransform2, -5f);
			Bevel(rectTransform2, new Color(r, g, b, a), new Color(0.45f, 0.85f, 0.5f, 1f), new Color(0.02f, 0.2f, 0.07f, 1f), 3f);
			GrahamVRModMenuDisplay.Place(Img("Shine", rectTransform2, null, new Color(1f, 1f, 1f, 0.12f)).rectTransform, new Vector2(0, size.y * 0.22f), new Vector2(size.x + -6f, size.y * 0.38f));
			GrahamVRModMenuDisplay.Sliced(Img("Gold Rim", rectTransform2, outlineSprite, new Color(GrahamVRModMenuDisplay.SeasonGold.r, GrahamVRModMenuDisplay.SeasonGold.g, GrahamVRModMenuDisplay.SeasonGold.b, 0.85f)), 1.3333334f);
			var image = Img("Fill", rectTransform2, null, new Color(1f, 1f, 1f, 0));
			var isNullOrWhiteSpace = String.IsNullOrWhiteSpace(button.input);
			var text = (button.label == null ? "" : button.label);
			var num = text.Trim().Length;
			var textMeshProUGUI = Txt("Label Shadow", rectTransform2, text, new Vector2((isNullOrWhiteSpace ? 0 : -14f) + 1.2f, -1.5f), new Vector2(size.x + -14f - (isNullOrWhiteSpace ? 0 : 28f), size.y), (num == 1 ? 24f : 14f), new Color(0f, 0.08f, 0.02f, 0.75f), null, true);
			var textMeshProUGUI2 = Txt("Label", rectTransform2, text, new Vector2((isNullOrWhiteSpace ? 0 : -14f), 0), new Vector2(size.x + -14f - (isNullOrWhiteSpace ? 0 : 28f), size.y), (num == 1 ? 24f : 14f), new Color(1f, 1f, 1f, 1f), null, true);
			foreach (var textMeshProUGUI3 in new TextMeshProUGUI[] { textMeshProUGUI, textMeshProUGUI2 }) {
				textMeshProUGUI3.characterSpacing = (num == 1 ? 0 : 1f);
				textMeshProUGUI3.enableAutoSizing = true;
				textMeshProUGUI3.fontSizeMin = 8f;
				textMeshProUGUI3.fontSizeMax = (num == 1 ? 24f : 14f);
			}
			if (!isNullOrWhiteSpace) {
				var rectTransform3 = Rect("Input", rectTransform2, new Vector2(size.x * 0.5f + -7f + -11f, 0), new Vector2(22f, 20f));
				var image2 = Img("Fill", rectTransform3, null, new Color(0, 0.1f, 0.03f, 0.55f));
				GrahamVRModMenuDisplay.Sliced(Img("Border", rectTransform3, outlineSprite, new Color(GrahamVRModMenuDisplay.SeasonGold.r, GrahamVRModMenuDisplay.SeasonGold.g, GrahamVRModMenuDisplay.SeasonGold.b, 0.7f)), 2f);
				var textMeshProUGUI4 = Txt("Text", rectTransform3, button.input.Trim().ToUpperInvariant(), Vector2.zero, new Vector2(22f, 20f), 10f, GrahamVRModMenuDisplay.SeasonGoldLight, null, true);
			}
			if (!interactive) return;
			var num2 = LayerMask.NameToLayer(buttonLayer);
			if (num2 >= 0) {
				rectTransform.gameObject.layer = num2;
			}
			var grahamVRMenuButton = rectTransform.gameObject.AddComponent<GrahamVRMenuButton>();
			grahamVRMenuButton.HandTag = handTag;
			grahamVRMenuButton.style = GrahamVRMenuButton.Style.Primary;
			grahamVRMenuButton.Accent = new Color(r + (1f - r) * 0.75f, g + (1f - g) * 0.75f, b + (1f - b) * 0.75f, a + (1f - a) * 0.75f);
			grahamVRMenuButton.value = button.action;
			grahamVRMenuButton.label = textMeshProUGUI2;
			grahamVRMenuButton.fill = image;
			grahamVRMenuButton.SetLabelMaterials(textMeshProUGUI2.fontSharedMaterial, textMeshProUGUI2.fontSharedMaterial);
			var boxCollider = rectTransform.GetComponent<BoxCollider>();
			boxCollider.isTrigger = true;
			boxCollider.size = new Vector3(size.x, size.y + 4f, 20f);
			boxCollider.center = new Vector3(0, -2f, -9f);
			grahamVRMenuButton.SnapVisuals();
			pokeButtons.Add(grahamVRMenuButton);
		}

		private void BuildSeasonDecor(float height, float plateX)
		{
			// Rebuilt from native code (token 0x060014FF, RVA 0x30C44E8)
			Color[] colours = new Color[]
			{
				new Color(0.95f, 0.15f, 0.18f, 1f),
				new Color(0.2f, 0.85f, 0.35f, 1f),
				new Color(1f, 0.85f, 0.25f, 1f),
				new Color(0.3f, 0.55f, 1f, 1f)
			};
			BuildBorderLights(height, colours);
			Transform lights = board.Find("Lights");
			if (lights != null)
			{
				Z(lights, ZLights);
			}
			int icicles = Mathf.Max(1, Mathf.FloorToInt((width - 6f) / 26f));
			for (int i = 0; i < icicles; i++)
			{
				Image icicle = Decor("Icicles", iciclesSprite, new Vector2((1 - icicles) * 26f * 0.5f + i * 26f, -13f - height + 5f), (i * 7 % 5 * 0.3f * 0.25f + 0.85f) * 26f, i % 2 == 0);
				if (icicle != null)
				{
					Z(icicle, ZFrame);
				}
			}
			RectTransform cap = Rect("Snow Cap", board, Vector2.zero, Vector2.zero);
			cap.anchorMax = new Vector2(0.5f, 1f);
			cap.anchorMin = new Vector2(0.5f, 1f);
			Z(cap, ZSnow);
			System.Random random = new System.Random(1225);
			Place(Img("Snow", cap, null, new Color(0.96f, 0.98f, 1f, 1f)).rectTransform, new Vector2(0f, 1f), new Vector2(width + 10f, 8f));
			if (discSprite == null) return;
			List<Vector3> lumps = new List<Vector3>();
			for (float x = -4f - width * 0.5f; x <= width * 0.5f + 4f; x += (float)random.NextDouble() * 6f + 9f)
			{
				lumps.Add(new Vector3(x, (float)random.NextDouble() * 3f + 2f, (float)random.NextDouble() * 12f + 10f));
			}
			foreach (Vector3 lump in lumps)
			{
				Place(Img("Snow Shade", cap, discSprite, new Color(0.7f, 0.82f, 0.95f, 1f)).rectTransform, new Vector2(lump.x, lump.y - 2f), new Vector2(lump.z * 1.4f, lump.z));
			}
			foreach (Vector3 lump in lumps)
			{
				Place(Img("Snow", cap, discSprite, new Color(0.97f, 0.99f, 1f, 1f)).rectTransform, new Vector2(lump.x, lump.y), new Vector2(lump.z * 1.35f, lump.z * 0.92f));
			}
			for (int side = -1; side <= 1; side += 2)
			{
				Image leaf = Img("Holly Leaf", cap, discSprite, new Color(0.1f, 0.48f, 0.18f, 1f));
				Place(leaf.rectTransform, new Vector2(side * 11f + plateX, 10f), new Vector2(24f, 10f));
				leaf.rectTransform.localRotation = Quaternion.Euler(0f, 0f, side * -25f);
				Place(Img("Vein", leaf.rectTransform, null, new Color(0.3f, 0.7f, 0.35f, 1f)).rectTransform, Vector2.zero, new Vector2(18f, 1.2f));
			}
			Vector2[] berries = new Vector2[]
			{
				new Vector2(-3.5f, 7f),
				new Vector2(3.5f, 7f),
				new Vector2(0f, 12f)
			};
			foreach (Vector2 berry in berries)
			{
				Place(Img("Holly Berry", cap, discSprite, new Color(0.8f, 0.04f, 0.09f, 1f)).rectTransform, new Vector2(berry.x + plateX, berry.y), new Vector2(7.5f, 7.5f));
				Place(Img("Glint", cap, discSprite, new Color(1f, 0.7f, 0.7f, 1f)).rectTransform, new Vector2(berry.x + plateX - 1.3f, berry.y + 1.3f), new Vector2(2.2f, 2.2f));
			}
		}

		private string BuildLegend()
		{
			// Rebuilt from native code (token 0x06001500, RVA 0x30BFDAC)
			List<string> inputs = new List<string>();
			foreach (Row row in rows)
			{
				foreach (Button button in row.buttons)
				{
					string input = (button.input ?? "").Trim().ToUpperInvariant();
					if (input.Length < 1 || inputs.Contains(input)) continue;
					inputs.Add(input);
				}
			}
			List<string> parts = new List<string>();
			foreach (string input in inputs)
			{
				switch (input)
				{
				case "A":
				case "B":
				case "X":
				case "Y":
					parts.Add(input + " = hold " + input);
					break;
				case "G":
					parts.Add("G = hold grip");
					break;
				case "T":
					parts.Add("T = toggle");
					break;
				case "SZ":
					parts.Add("SZ = size");
					break;
				default:
					parts.Add(input);
					break;
				}
			}
			return string.Join("   ", parts);
		}

		private void BuildFalling(float height, bool confetti)
		{
			// Rebuilt from native code (token 0x06001501, RVA 0x30C0E60)
			var local = (confetti ? "Confetti" : "Snow");
			var rectTransform = Rect(local, board, Vector2.zero, Vector2.zero);
			GrahamVRModMenuDisplay.Stretch(rectTransform, 0);
			effects = rectTransform.gameObject.AddComponent<GrahamVRMenuSnow>();
			var colorArray = new Color[] { GrahamVRModMenuDisplay.Gold, GrahamVRModMenuDisplay.Silver, GrahamVRModMenuDisplay.Magenta, GrahamVRModMenuDisplay.Turquoise, GrahamVRModMenuDisplay.ChristmasRed };
			var random = new System.Random((confetti ? 0x7EB : 0x4C9));
			var local2 = 0;
			float num;
			float num2;
			UnityEngine.UI.Image image;
			float num3;
			float num4;
			do {
				if (!confetti) {
					var num5 = random.NextDouble();
					var image2 = Img("Flake", rectTransform, discSprite, new Color(1f, 1f, 1f, (float)random.NextDouble() * 0.45f + 0.35f));
					num = (float)num5 * 4f + 2.5f;
					num2 = (float)num5 * 4f + 2.5f;
					image = image2;
				} else {
					var image3 = Img("Piece", rectTransform, null, new Color(colorArray[(uint)(local2 - local2 / colorArray.Length * colorArray.Length)].r, colorArray[(uint)(local2 - local2 / colorArray.Length * colorArray.Length)].g, colorArray[(uint)(local2 - local2 / colorArray.Length * colorArray.Length)].b, 0.85f));
					num = (float)random.NextDouble() * 3f + 5f;
					num2 = 2.5f;
					image = image3;
				}
				var rectTransform2 = image.rectTransform;
				rectTransform2.anchorMax = new Vector2(0, 0);
				rectTransform2.anchorMin = new Vector2(0, 0);
				rectTransform2.pivot = new Vector2(0.5f, 0.5f);
				rectTransform2.sizeDelta = new Vector2(num2, num);
				var num6 = random.NextDouble();
				rectTransform2.anchoredPosition = new Vector2(width * (float)num6, (float)random.NextDouble() * height);
				rectTransform2.localRotation = Quaternion.Euler(0f, 0f, (float)random.NextDouble() * 360f);
				var num7 = random.NextDouble();
				if (!confetti) {
					num3 = 0;
					num4 = (float)num7 * 14f + 6f;
				} else {
					num3 = ((float)random.NextDouble() + -0.5f) * 360f;
					num4 = (float)num7 * 12f + 10f;
				}
				effects.Add(rectTransform2, num4, num3);
				local2++;
			} while ((confetti ? 30 : 40) != local2);
		}

		private void BuildBorderLights(float height, Color[] colours)
		{
			// Rebuilt from native code (token 0x06001502, RVA 0x30C2018)
			float half = width * 0.5f;
			List<Vector2> spots = new List<Vector2>();
			int across = Mathf.Max(2, Mathf.RoundToInt(width / 20f));
			int down = Mathf.Max(2, Mathf.RoundToInt(height / 20f));
			for (int i = 0; i < across; i++)
			{
				spots.Add(new Vector2(width * i / across - half, 0f));
				spots.Add(new Vector2(half - width * i / across, -height));
			}
			for (int i = 0; i < down; i++)
			{
				spots.Add(new Vector2(half, -height * i / down));
				spots.Add(new Vector2(-half, -height - -height * i / down));
			}
			RectTransform lights = Rect("Lights", board, Vector2.zero, Vector2.zero);
			Stretch(lights, 0f);
			for (int i = 0; i < spots.Count; i++)
			{
				Color colour = colours[i % colours.Length];
				RectTransform light = Rect("Light", lights, Vector2.zero, new Vector2(7f, 7f));
				light.anchorMax = new Vector2(0.5f, 1f);
				light.anchorMin = new Vector2(0.5f, 1f);
				light.anchoredPosition = spots[i];
				Place(Img("Halo", light, radialSprite, WithAlpha(colour, 0.45f)).rectTransform, Vector2.zero, new Vector2(22f, 22f));
				Image bulb = Img("Bulb", light, discSprite, colour);
				if (effects != null)
				{
					effects.AddLight(bulb);
				}
			}
		}

		private void BuildChristmasDecor(float height)
		{
			// Rebuilt from native code (token 0x06001503, RVA 0x30C26F0)
			var local = width * 0.5f;
			var image = Decor("Tree", treeSprite, new Vector2(4f - local, 14f), 52f, false, new Color(0, 0, 0, 0));
			var image2 = Decor("Tree", treeSprite, new Vector2(local + -4f, 14f), 52f, false, new Color(0, 0, 0, 0));
			var image3 = Decor("Small Tree", treeSprite, new Vector2(46f - local, 8f - height), 30f, false, new Color(0, 0, 0, 0));
			var image4 = Decor("Small Tree", treeSprite, new Vector2(local + -46f, 8f - height), 30f, false, new Color(0, 0, 0, 0));
			var image5 = Decor("Candy Cane", candyCaneSprite, new Vector2(-2f - local, 14f - height), 40f, false, new Color(0, 0, 0, 0));
			var image6 = Decor("Candy Cane", candyCaneSprite, new Vector2(local + 2f, 14f - height), 40f, true, new Color(0, 0, 0, 0));
			var image7 = Decor("Candy Cane", candyCaneSprite, new Vector2(-8f - local, height * -0.5f), 32f, false, new Color(0, 0, 0, 0));
			Decor("Candy Cane", candyCaneSprite, new Vector2(local + 8f, height * -0.5f), 32f, true, new Color(0, 0, 0, 0));
		}

		private void BuildNewYearDecor(float height)
		{
			// Rebuilt from native code (token 0x06001504, RVA 0x30C2950)
			var local = width * 0.5f;
			var image = Decor("Firework", fireworkSprite, new Vector2(6f - local, 10f), 70f, false, GrahamVRModMenuDisplay.Gold);
			var image2 = Decor("Firework", fireworkSprite, new Vector2(local + -6f, 10f), 70f, false, GrahamVRModMenuDisplay.Magenta);
			var image3 = Decor("Firework", fireworkSprite, new Vector2(30f - local, 14f - height), 40f, false, GrahamVRModMenuDisplay.Turquoise);
			Decor("Firework", fireworkSprite, new Vector2(local + -30f, 14f - height), 40f, false, GrahamVRModMenuDisplay.Silver);
		}

		private void BuildWinterDecor(float height)
		{
			// Rebuilt from native code (token 0x06001505, RVA 0x30C5260)
			float half = width * 0.5f;
			int count = Mathf.Max(1, Mathf.FloorToInt((width - 10f) / 30f));
			for (int i = 0; i < count; i++)
			{
				float x = (1 - count) * 30f * 0.5f + i * 30f;
				Decor("Icicles", iciclesSprite, new Vector2(x, -11f), 30f, i % 2 != 0);
				Decor("Icicles", iciclesSprite, new Vector2(x, -15f - height + 4f), 30f, i % 2 == 0);
			}
			Vector2[] corners = new Vector2[]
			{
				new Vector2(-half, 0f),
				new Vector2(half, 0f),
				new Vector2(-half, -height),
				new Vector2(half, -height)
			};
			for (int i = 0; i < corners.Length; i++)
			{
				Image flake = Decor("Snowflake", snowflakeSprite, corners[i], 46f, false, i % 2 != 0 ? IceBlue : IceWhite);
				if (flake != null && effects != null)
				{
					effects.AddSpinner(flake.rectTransform, i % 2 == 0 ? 20f : -20f);
				}
			}
		}

		private static string AlternateColours(string text, Color first, Color second)
		{
			// Rebuilt from native code (token 0x06001506, RVA 0x30C1578)
			string text2;
			int num;
			var text3 = ColorUtility.ToHtmlStringRGB(first);
			var text4 = ColorUtility.ToHtmlStringRGB(second);
			var stringBuilder = new System.Text.StringBuilder();
			if (!((text == null ? "" : text).Length < 1)) {
				var local = 0;
				var local2 = 0;
				while (true) {
					var c = (text == null ? "" : text)[local];
					var c_2 = c;
					if (!Char.IsWhiteSpace(c)) {
						if (c == '<') {
							text2 = "&lt;";
						} else if (c != '>') {
							text2 = c_2.ToString();
						} else {
							text2 = "&gt;";
						}
						var stringBuilder2 = stringBuilder.Append("<color=#").Append(((local2 & 1) == 0 ? text3 : text4)).Append('>').Append(text2).Append("</color>");
						num = local2 + 1;
					} else {
						stringBuilder.Append(c);
						num = local2;
					}
					if (local + 1 < (text == null ? "" : text).Length) {
						local++;
						local2 = num;
						continue;
					}
					break;
				}
			}
			return stringBuilder.ToString();
		}

		private Image Decor(string objectName, Sprite sprite, Vector2 center, float size, bool mirror, Color tint = default(Color))
		{
			// Rebuilt from native code (token 0x06001507, RVA 0x30C50D0)
			float a;
			float b;
			float g;
			float r;
			UnityEngine.UI.Image image;
			if (sprite == null) {
				image = null;
			} else {
				if (tint.a > 0) {
					a = tint.a;
					b = tint.b;
					g = tint.g;
					r = tint.r;
				} else {
					a = 1f;
					b = 1f;
					g = 1f;
					r = 1f;
				}
				var image2 = Img(objectName, board, sprite, new Color(r, g, b, a));
				image2.preserveAspect = true;
				GrahamVRModMenuDisplay.Place(image2.rectTransform, center, new Vector2(size, size));
				if (!mirror) {
					image = image2;
				} else {
					image2.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
					image = image2;
				}
			}
			return image;
		}

		private RectTransform Rect(string objectName, Transform parent, Vector2 center, Vector2 size)
		{
			// Rebuilt from native code (token 0x06001508, RVA 0x30C2AC4)
			var typeArray = new System.Type[] { typeof(RectTransform) };
			var rectTransform = (RectTransform)new GameObject(objectName, typeArray) { layer = this.gameObject.layer }.transform;
			rectTransform.SetParent(parent, false);
			GrahamVRModMenuDisplay.Place(rectTransform, center, size);
			return rectTransform;
		}

		private static void Place(RectTransform rt, Vector2 center, Vector2 size)
		{
			// Rebuilt from native code (token 0x06001509, RVA 0x30C0CF0)
			float local;
			if (rt.parent == null) {
				local = 0.5f;
			} else {
				local = ((rt.parent.GetComponent<Canvas>() != null) ? 1f : 0.5f);
			}
			rt.anchorMax = new Vector2(0.5f, local);
			rt.anchorMin = new Vector2(0.5f, local);
			rt.pivot = new Vector2(0.5f, 0.5f);
			rt.anchoredPosition = center;
			rt.sizeDelta = size;
		}

		private static void Stretch(RectTransform rt, float outset)
		{
			// Rebuilt from native code (token 0x0600150A, RVA 0x30C0C14)
			rt.anchorMin = Vector2.zero;
			rt.anchorMax = Vector2.one;
			rt.pivot = new Vector2(0.5f, 0.5f);
			rt.offsetMin = new Vector2(-outset, -outset);
			rt.offsetMax = new Vector2(outset, outset);
		}

		private Image Img(string objectName, Transform parent, Sprite sprite, Color colour)
		{
			// Rebuilt from native code (token 0x0600150B, RVA 0x30C0A54)
			var rectTransform = Rect(objectName, parent, Vector2.zero, Vector2.zero);
			GrahamVRModMenuDisplay.Stretch(rectTransform, 0);
			var image = rectTransform.gameObject.AddComponent<UnityEngine.UI.Image>();
			image.sprite = sprite;
			image.color = colour;
			image.raycastTarget = false;
			return image;
		}

		private Image Line(string objectName, Transform parent, Vector2 center, Vector2 size, Color colour)
		{
			// Rebuilt from native code (token 0x0600150C, RVA 0x30C1820)
			var image = Img(objectName, parent, null, colour);
			GrahamVRModMenuDisplay.Place(image.rectTransform, center, size);
			return image;
		}

		private TextMeshProUGUI Txt(string objectName, Transform parent, string value, Vector2 center, Vector2 size, float fontSize, Color colour, Material material, bool bold)
		{
			// Rebuilt from native code (token 0x0600150D, RVA 0x30C137C)
			TextMeshProUGUI text = Rect(objectName, parent, center, size).gameObject.AddComponent<TextMeshProUGUI>();
			text.font = font;
			text.fontSharedMaterial = material != null ? material : font.material;
			text.text = value;
			text.fontSize = fontSize;
			text.color = colour;
			text.alignment = TextAlignmentOptions.Center;
			text.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
			text.textWrappingMode = TextWrappingModes.NoWrap;
			text.overflowMode = TextOverflowModes.Ellipsis;
			text.richText = false;
			text.raycastTarget = false;
			return text;
		}

		private static void Sliced(Image image, float pixelsPerUnitMultiplier)
		{
			// Rebuilt from native code (token 0x0600150E, RVA 0x30C0BC8)
			image.type = UnityEngine.UI.Image.Type.Sliced;
			image.fillCenter = true;
			image.pixelsPerUnitMultiplier = pixelsPerUnitMultiplier;
		}

		private static Color WithAlpha(Color c, float a)
		{
			// Rebuilt from native code (token 0x0600150F, RVA 0x30C0A4C)
			return new Color(c.r, c.g, c.b, a);
		}

		public GrahamVRModMenuDisplay()
		{
			// Rebuilt from native code (token 0x06001510, RVA 0x30C55F0)
			kind = MenuKind.Mod;
			title = "Mod Menu";
			subtitle = "Only works in normal gamemode";
			footer = "=(T)=  TUBBY";
			accent = new Color(0.72f, 0.35f, 1f, 1f);
			rows = new List<Row>();
			handTag = "HandTag";
			width = 300f; unitSize = 0.0015f;
			buttonLayer = "Ignore Raycast";
			pokeButtons = new List<GrahamVRMenuButton>();
			pages = new List<RectTransform>();
		}

		static GrahamVRModMenuDisplay()
		{
			// Rebuilt from native code (token 0x06001511, RVA 0x30C57FC)
			GrahamVRModMenuDisplay.SeasonGold = new Color(1f, 0.8f, 0.3f, 1f);
			GrahamVRModMenuDisplay.SeasonGoldLight = new Color(1f, 0.95f, 0.65f, 1f);
			GrahamVRModMenuDisplay.SeasonGoldDark = new Color(0.55f, 0.36f, 0.07f, 1f);
			GrahamVRModMenuDisplay.SeasonRed = new Color(0.56f, 0.06f, 0.09f, 1f);
			GrahamVRModMenuDisplay.SeasonGreen = new Color(0.09f, 0.5f, 0.21f, 1f);
			GrahamVRModMenuDisplay.ChristmasRed = new Color(0.95f, 0.22f, 0.25f, 1f);
			GrahamVRModMenuDisplay.ChristmasGreen = new Color(0.25f, 0.85f, 0.38f, 1f);
			GrahamVRModMenuDisplay.ChristmasBlue = new Color(0.35f, 0.62f, 1f, 1f);
			GrahamVRModMenuDisplay.Gold = new Color(1f, 0.82f, 0.35f, 1f);
			GrahamVRModMenuDisplay.Silver = new Color(0.85f, 0.9f, 1f, 1f);
			GrahamVRModMenuDisplay.Magenta = new Color(1f, 0.38f, 0.82f, 1f);
			GrahamVRModMenuDisplay.Turquoise = new Color(0.3f, 0.92f, 1f, 1f);
			GrahamVRModMenuDisplay.IceWhite = new Color(0.85f, 0.95f, 1f, 1f);
			GrahamVRModMenuDisplay.IceBlue = new Color(0.45f, 0.82f, 1f, 1f);
		}
	}
}
