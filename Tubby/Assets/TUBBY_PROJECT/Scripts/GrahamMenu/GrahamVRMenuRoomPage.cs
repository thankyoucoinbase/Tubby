using UnityEngine;

namespace GrahamVR.Company
{
	public class GrahamVRMenuRoomPage : GrahamVRMenuPage
	{
		[SerializeField]
		private GrahamVRMenuCodePage joinPage;

		[SerializeField]
		private GrahamVRMenuLeaderboardPage playersPage;

		[SerializeField]
		private GrahamVRMenuButton joinButton;

		[SerializeField]
		private GrahamVRMenuButton playersButton;

		private bool showingPlayers;

		protected override void BuildUI(RectTransform root)
		{
			// Rebuilt from native code (token 0x06001483, RVA 0x30B2428)
			joinButton = Menu.CreateButton("Join Button", root, "Join", new Vector2(-88f, 168f), new Vector2(168f, 36f), GrahamVRMenuButton.Style.Primary, 16f);
			playersButton = Menu.CreateButton("Players Button", root, "Players", new Vector2(88f, 168f), new Vector2(168f, 36f), GrahamVRMenuButton.Style.Primary, 16f);
			joinPage = AddSubPage<GrahamVRMenuCodePage>(root, "Join");
			playersPage = AddSubPage<GrahamVRMenuLeaderboardPage>(root, "Players");
			joinPage.gameObject.SetActive(true);
			playersPage.gameObject.SetActive(false);
			joinButton.Selected = true;

			joinButton.SnapVisuals();
			playersButton.SnapVisuals();
		}

		private T AddSubPage<T>(RectTransform root, string pageName) where T : GrahamVRMenuPage
		{
			// Rebuilt from native code (token 0x06001484, RVA 0x3574B2C)
			var t = Menu.CreateRect(pageName, root, Vector2.zero, root.sizeDelta).gameObject.AddComponent<T>();
			t.Build(Menu, true);
			return t;
		}

		protected override void OnBind()
		{
			// Rebuilt from native code (token 0x06001485, RVA 0x30B2640)
			joinPage.Bind(Menu);
			playersPage.Bind(Menu);
			joinButton.onPressed.AddListener(() => Show(false));
			playersButton.onPressed.AddListener(() => Show(true));
			Show(showingPlayers);
		}

		private void Show(bool players)
		{
			// Rebuilt from native code (token 0x06001486, RVA 0x30B2754)
			if (!(showingPlayers == players)) {
				Menu.LockPresses(0.25f);
			}
			showingPlayers = players;
			joinPage.gameObject.SetActive(!players);
			playersPage.gameObject.SetActive(players);
			this.Refresh();
		}

		public override void Refresh()
		{
			// Rebuilt from native code (token 0x06001487, RVA 0x30B27EC)
			joinButton.animating = true;
			joinButton.selected = !showingPlayers;
			playersButton.Selected = showingPlayers;

		}
	}
}
