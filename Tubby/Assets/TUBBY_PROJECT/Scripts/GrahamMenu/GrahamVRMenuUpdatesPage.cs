using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR.Company
{
	public class GrahamVRMenuUpdatesPage : GrahamVRMenuPage
	{
		[SerializeField]
		private TextMeshProUGUI title;

		[SerializeField]
		private TextMeshProUGUI message;

		[SerializeField]
		private TextMeshProUGUI you;

		private Material titleMaterial;

		protected override void BuildUI(RectTransform root)
		{
			// Rebuilt from native code (token 0x060014B9, RVA 0x30B74F0)
			GrahamVRMenu.Place(Menu.CreateImage("Title Glow", root, Menu.RadialSprite, GrahamVRMenuTheme.WithAlpha(GrahamVRMenuTheme.Cyan, 0.1f)).rectTransform, new Vector2(0f, 150f), new Vector2(560f, 120f));
			title = Menu.CreateText("Title", root, Menu.menuTitle, new Vector2(0f, 152f), new Vector2(660f, 60f), 44f, GrahamVRMenuTheme.Cyan, TextAlignmentOptions.Center, GrahamVRMenu.TextGlow.Strong, true);
			title.characterSpacing = 4f;
			if (Menu.titleLogo != null)
			{
				Image logo = Menu.CreateImage("Title Logo", root, Menu.titleLogo, Color.white);
				GrahamVRMenu.Place(logo.rectTransform, new Vector2(0f, 153f), new Vector2(190f, 85f));
				logo.preserveAspect = true;
				title.text = "";
			}
			RectTransform card = Menu.CreateRect("Updates Card", root, new Vector2(0f, -8f), new Vector2(600f, 236f));
			Menu.AddFrame(card, out Image glow, out Image fill, out Image border);
			fill.color = GrahamVRMenuTheme.WithAlpha(GrahamVRMenuTheme.Cyan, 0.035f);
			Menu.CreateText("Label", card, "UPDATES", new Vector2(0f, 96f), new Vector2(560f, 18f), 12f, GrahamVRMenuTheme.CyanDim, TextAlignmentOptions.Left).characterSpacing = 10f;
			Menu.CreateLine("Label Line", card, new Vector2(0f, 80f), new Vector2(560f, 1.5f), GrahamVRMenuTheme.Line);
			message = Menu.CreateText("Message", card, "Loading updates...", new Vector2(0f, -18f), new Vector2(560f, 176f), 15f, GrahamVRMenuTheme.CyanSoft, TextAlignmentOptions.TopLeft);
			message.textWrappingMode = TextWrappingModes.Normal;
			message.lineSpacing = 10f;
			you = Menu.CreateText("You", root, "Welcome back, Player", new Vector2(0f, -164f), new Vector2(660f, 20f), 12f, GrahamVRMenuTheme.CyanDim);
			you.richText = false;
			you.characterSpacing = 2f;
		}

		protected override void OnBind()
		{
			// Rebuilt from native code (token 0x060014BA, RVA 0x30B7AC4)
			titleMaterial = title.fontMaterial;
		}

		protected override void OnEnable()
		{
			// Rebuilt from native code (token 0x060014BB, RVA 0x30B7AF4)
			base.OnEnable();
			if (Menu == null) return;
			Menu.RequestUpdates();
		}

		public override void Refresh()
		{
			// Rebuilt from native code (token 0x060014BC, RVA 0x30B7B80)
			string text;
			string text2;
			if (!Menu.IsPlayFabLoggedIn) {
				text = "Logging in...";
				text2 = text;
				message.text = text2;
			} else if (!Menu.UpdatesLoaded || System.String.IsNullOrEmpty(Menu.Motd)) {
				if (!Menu.UpdatesLoaded) {
					if (!Menu.UpdatesFailed) {
						text = "Loading updates...";
						text2 = text;
						message.text = text2;
					} else {
						text = "Couldn't load updates. Trying again...";
						text2 = text;
						message.text = text2;
					}
				} else {
					text = "No updates right now. Check back soon!";
					text2 = text;
					message.text = text2;
				}
			} else {
				text2 = Menu.Motd;
				message.text = text2;
			}
			var nickName = Photon.Pun.PhotonNetwork.NickName;
			string text3;
			if (!System.String.IsNullOrEmpty(nickName)) {
				text3 = nickName;
			} else if (GrahamVR.Networking.GrahamVRNetworkManager.Manager == null) {
				text3 = nickName;
			} else {
				text3 = GrahamVR.Networking.GrahamVRNetworkManager.Manager.CurrentUsername;
			}
			var textMeshProUGUI = you;
			string text4;
			if (!System.String.IsNullOrEmpty(text3)) {
				text4 = "Welcome back, " + text3;
				var text5 = text4 + "   |   v" + UnityEngine.Application.version;
				textMeshProUGUI.text = text5;
				return;
			}
			text4 = "Signing you in...";
			textMeshProUGUI.text = text4 + "   |   v" + UnityEngine.Application.version;
		}

		protected override void Update()
		{
			// Rebuilt from native code (token 0x060014BD, RVA 0x30B7E9C)
			base.Update();
			if (titleMaterial == null) return;
			var num = Mathf.Sin(Time.unscaledTime * 3.1415927f * 0.5f);
			titleMaterial.SetColor(ShaderUtilities.ID_UnderlayColor, new Color(GrahamVRMenuTheme.Cyan.r, GrahamVRMenuTheme.Cyan.g, GrahamVRMenuTheme.Cyan.b, (((num + 1f) * 0.5f) < 0 ? 0.45f : ((num + 1f) * 0.5f > 1f ? 1f : (num + 1f) * 0.5f) * 0.45f + 0.45f)));
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x060014BE, RVA 0x30B7FF8)
			if (titleMaterial == null) return;
			Destroy(titleMaterial);
		}
	}
}
