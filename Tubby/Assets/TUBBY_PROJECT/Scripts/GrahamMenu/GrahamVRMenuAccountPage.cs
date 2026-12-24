using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR.Company
{
	public class GrahamVRMenuAccountPage : GrahamVRMenuPage
	{
		[SerializeField]
		private GrahamAvatarView avatar;

		[SerializeField]
		private TextMeshProUGUI metaName;

		[SerializeField]
		private TextMeshProUGUI playFabValue;

		[SerializeField]
		private TextMeshProUGUI metaIdValue;

		[SerializeField]
		private TextMeshProUGUI versionValue;

		[SerializeField]
		private TextMeshProUGUI colorHint;

		[SerializeField]
		private GrahamVRMenuButton hideButton;

		[SerializeField]
		private GrahamVRMenuButton randomButton;

		[SerializeField]
		private Image colorPreview;

		[SerializeField]
		private List<GrahamVRMenuButton> swatches;

		protected override void BuildUI(RectTransform root)
		{
			// Rebuilt from native code (token 0x06001412, RVA 0x30A9AD0)
			Menu.CreateText("Title", root, "Account", new Vector2(0f, 165f), new Vector2(560f, 44f), 32f, GrahamVRMenuTheme.Cyan, TextAlignmentOptions.Center, GrahamVRMenu.TextGlow.Strong, true).characterSpacing = 4f;
			var card = Menu.CreateRect("Account Card", root, new Vector2(0f, 40f), new Vector2(600f, 190f));
			Menu.AddFrame(card, out _, out var fill, out _);
			fill.color = GrahamVRMenuTheme.WithAlpha(GrahamVRMenuTheme.Cyan, 0.035f);
			avatar = Menu.CreateAvatar(card, new Vector2(-200f, 0f), 124f);
			metaName = Field(card, 76f, "META QUEST NAME", "Player", 22f, GrahamVRMenu.TextGlow.Soft);
			playFabValue = Field(card, 32f, "PLAYFAB ID", "-", 16f, GrahamVRMenu.TextGlow.None);
			metaIdValue = Field(card, -11f, "META USER ID", "-", 16f, GrahamVRMenu.TextGlow.None);
			versionValue = Field(card, -54f, "GAME VERSION", Application.version, 16f, GrahamVRMenu.TextGlow.None);
			Menu.CreateText("Color Label", root, "CHARACTER COLOR", new Vector2(-100f, -74f), new Vector2(400f, 16f), 11f, GrahamVRMenuTheme.CyanDim, TextAlignmentOptions.Left, GrahamVRMenu.TextGlow.None, false).characterSpacing = 8f;
			swatches.Clear();
			var colors = Menu.characterColors;
			var n = colors.Count;
			var w = Mathf.Min((376f - (n - 1) * 5f) / n, 48f);
			for (var i = 0; i < n; i++) {
				var color = colors[i];
				var hex = ColorUtility.ToHtmlStringRGB(color);
				var swatch = Menu.CreateButton("Color " + hex, root, "", new Vector2(-300f + w * 0.5f + (w + 5f) * i, -112f), new Vector2(w, 46f), GrahamVRMenuButton.Style.Card, 10f);
				swatch.value = hex;
				GrahamVRMenu.Place(Menu.CreateImage("Swatch", swatch.transform, null, new Color(color.r, color.g, color.b, 1f)).rectTransform, Vector2.zero, new Vector2(w - 10f, 36f));
				swatches.Add(swatch);
			}
			randomButton = Menu.CreateButton("Random", root, "Random", new Vector2(130f, -112f), new Vector2(92f, 46f), GrahamVRMenuButton.Style.Primary, 13f);
			colorPreview = Menu.CreateLine("Color Preview", root, new Vector2(-293f, -150f), new Vector2(14f, 14f), new Color(1f, 1f, 1f, 1f));
			colorHint = Menu.CreateText("Color Hint", root, "Pick a color or hit Random - everyone in your room sees it", new Vector2(-48f, -150f), new Vector2(460f, 18f), 12f, GrahamVRMenuTheme.CyanDim, TextAlignmentOptions.Left, GrahamVRMenu.TextGlow.None, false);
			colorHint.richText = false;
			hideButton = Menu.CreateButton("Hide IDs", root, "Hide IDs", new Vector2(242f, -112f), new Vector2(116f, 46f), GrahamVRMenuButton.Style.Card, 13f);
		}

		private TextMeshProUGUI Field(RectTransform card, float labelY, string label, string value, float valueSize, GrahamVRMenu.TextGlow glow)
		{
			// Rebuilt from native code (token 0x06001413, RVA 0x30AA420)
			Menu.CreateText(label + " Label", card, label, new Vector2(95f, labelY), new Vector2(370f, 16f), 11f, GrahamVRMenuTheme.CyanDim, TextAlignmentOptions.Left, GrahamVRMenu.TextGlow.None, false).characterSpacing = 8f;
			var text = Menu.CreateText(label + " Value", card, value, new Vector2(95f, labelY + -21f), new Vector2(370f, valueSize + 8f), valueSize, GrahamVRMenuTheme.Cyan, TextAlignmentOptions.Left, glow, false);
			text.richText = false;
			return text;
		}

		protected override void OnBind()
		{
			// Rebuilt from native code (token 0x06001414, RVA 0x30AA60C)
			hideButton.onPressed.AddListener(() => {
				Menu.HideIds = !Menu.HideIds;
				this.Refresh();
			});
			foreach (var current in swatches) {
				Color color = default;
				if (!ColorUtility.TryParseHtmlString(string.Concat("#", current.value), out color)) {
					continue;
				}
				current.onPressed.AddListener(() => {
					this.Menu.SetCharacterColour(color);
					this.Refresh();
				});
			}
			randomButton.onPressed.AddListener(() => {
				Menu.SetCharacterColour(Menu.RandomCharacterColour());
				this.Refresh();
			});
		}

		public override void Refresh()
		{
			// Rebuilt from native code (token 0x06001415, RVA 0x30AA8F8)
			var displayName = Menu.LocalMetaName;
			if (string.IsNullOrEmpty(displayName)) {
				displayName = Photon.Pun.PhotonNetwork.NickName;
			}
			metaName.text = string.IsNullOrEmpty(displayName) ? "Signing you in..." : displayName;
			avatar.Show(Menu, Menu.LocalPictureUrl, displayName);
			playFabValue.text = Menu.DisplayId(Menu.LocalPlayFabId, true);
			metaIdValue.text = Menu.DisplayId(Menu.LocalMetaId, true);
			versionValue.text = Application.version;
			hideButton.label.text = Menu.HideIds ? "Show IDs" : "Hide IDs";
			hideButton.Selected = Menu.HideIds;
			var hasColour = Menu.HasCharacterColour;
			var colour = Menu.CharacterColour;
			var hex = ColorUtility.ToHtmlStringRGB(colour);
			foreach (var swatch in swatches) {
				swatch.Selected = hasColour && swatch.value == hex;
			}
			colorPreview.enabled = hasColour;
			colorPreview.color = colour;
			colorHint.text = hasColour ? "Your color #" + hex + " - everyone in your room sees it" : "Pick a color or hit Random - everyone in your room sees it";
		}

		public GrahamVRMenuAccountPage()
		{
			// Rebuilt from native code (token 0x06001416, RVA 0x30AAFF4)
			swatches = new List<GrahamVRMenuButton>();
		}
	}
}
