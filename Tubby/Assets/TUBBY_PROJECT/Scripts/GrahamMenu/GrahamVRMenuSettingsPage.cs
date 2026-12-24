using UnityEngine;

namespace GrahamVR.Company
{
	public class GrahamVRMenuSettingsPage : GrahamVRMenuPage
	{
		[SerializeField]
		private GrahamVRMenuOptionsPage optionsPage;

		protected override void BuildUI(RectTransform root)
		{
			// Rebuilt from native code (token 0x0600148B, RVA 0x30B2840)
			Menu.CreateText("Title", root, "Settings", new Vector2(0, 165f), new Vector2(560f, 44f), 32f, GrahamVRMenuTheme.Cyan, TMPro.TextAlignmentOptions.Center, GrahamVRMenu.TextGlow.Strong, true).characterSpacing = 4f;
			optionsPage = Menu.CreateRect("Options", root, Vector2.zero, root.sizeDelta).gameObject.AddComponent<GrahamVRMenuOptionsPage>();
			optionsPage.Build(Menu, true);
		}

		protected override void OnBind()
		{
			// Rebuilt from native code (token 0x0600148C, RVA 0x30B2A28)
			optionsPage.Bind(Menu);
		}

		public override void Refresh()
		{
			// Rebuilt from native code (token 0x0600148D, RVA 0x30B2A44)

		}
	}
}
