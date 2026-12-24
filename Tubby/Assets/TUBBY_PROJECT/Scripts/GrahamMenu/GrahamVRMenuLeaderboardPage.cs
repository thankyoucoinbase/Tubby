using System;
using System.Collections.Generic;
using Oculus.Platform;
using Oculus.Platform.Models;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Application = UnityEngine.Application;

namespace GrahamVR.Company
{
	public class GrahamVRMenuLeaderboardPage : GrahamVRMenuPage
	{
		[Serializable]
		private class Row
		{
			public RectTransform root;

			public TextMeshProUGUI rank;

			public TextMeshProUGUI name;

			public TextMeshProUGUI info;

			public TextMeshProUGUI badge;

			public GrahamAvatarView avatar;

			public GrahamVRMenuButton friend;

			[NonSerialized]
			public int actorNumber;

			public Row()
			{
				// Rebuilt from native code (token 0x06001461, RVA 0x30AF904)
				actorNumber = -1;
			}
		}

		private const int RowsPerColumn = 5;

		private const int PerPage = 10;

		private const float RowWidth = 340f;

		private const float RowHeight = 48f;

		private const float RowGap = 6f;

		[SerializeField]
		private List<Row> rows;

		[SerializeField]
		private TextMeshProUGUI subtitle;

		[SerializeField]
		private TextMeshProUGUI pageLabel;

		[SerializeField]
		private GrahamVRMenuButton prevButton;

		[SerializeField]
		private GrahamVRMenuButton nextButton;

		private readonly List<Player> players;

		private int page;

		private string friendStatus;

		private bool friendStatusIsError;

		private float friendStatusTime;

		private bool friendPopupOpen;

		protected override void BuildUI(RectTransform root)
		{
			// Rebuilt from native code (token 0x06001456, RVA 0x30AF05C)
			if (!Embedded)
			{
				Menu.CreateText("Title", root, "Leaderboard", new Vector2(0f, 165f), new Vector2(560f, 44f), 32f, GrahamVRMenuTheme.Cyan, TextAlignmentOptions.Center, GrahamVRMenu.TextGlow.Strong, true).characterSpacing = 4f;
			}
			subtitle = Menu.CreateText("Subtitle", root, "Room 12345 - 3/30 players", new Vector2(0f, 128f), new Vector2(400f, 22f), 14f, GrahamVRMenuTheme.CyanSoft);
			subtitle.richText = false;
			Menu.CreatePager(root, 128f, out prevButton, out pageLabel, out nextButton);
			rows.Clear();
			for (int i = 0; i < PerPage; i++)
			{
				Row row = new Row();
				row.root = Menu.CreateRect("Player " + (i + 1).ToString(), root, new Vector2(i < RowsPerColumn ? -176f : 176f, 76f - i % RowsPerColumn * (RowHeight + RowGap)), new Vector2(RowWidth, RowHeight));
				Menu.AddFrame(row.root, out Image glow, out Image fill, out Image border);
				fill.color = GrahamVRMenuTheme.WithAlpha(GrahamVRMenuTheme.Cyan, 0.035f);
				row.rank = Menu.CreateText("Rank", row.root, "#" + (i + 1).ToString(), new Vector2(-154f, 0f), new Vector2(28f, 20f), 11f, GrahamVRMenuTheme.CyanDim);
				row.avatar = Menu.CreateAvatar(row.root, new Vector2(-120f, 0f), 36f);
				row.name = Menu.CreateText("Name", row.root, "Player " + (i + 1).ToString(), new Vector2(-16f, 9f), new Vector2(156f, 20f), 14f, GrahamVRMenuTheme.Cyan, TextAlignmentOptions.Left);
				row.name.richText = false;
				row.info = Menu.CreateText("Info", row.root, i == 1 ? "HOST" : "", new Vector2(-16f, -10f), new Vector2(156f, 16f), 10f, GrahamVRMenuTheme.CyanDim, TextAlignmentOptions.Left);
				row.info.richText = false;
				row.badge = Menu.CreateText("Badge", row.root, i == 0 ? "YOU" : "", new Vector2(116f, 0f), new Vector2(92f, 30f), 11f, GrahamVRMenuTheme.CyanDim);
				row.badge.characterSpacing = 8f;
				row.friend = Menu.CreateButton("Add Friend", row.root, "Add Friend", new Vector2(116f, 0f), new Vector2(92f, 32f), GrahamVRMenuButton.Style.Primary, 11f);
				row.friend.label.characterSpacing = 0f;
				row.friend.gameObject.SetActive(i != 0);
				row.root.gameObject.SetActive(i < 3);
				rows.Add(row);
			}
		}

		protected override void OnBind()
		{
			// Rebuilt from native code (token 0x06001457, RVA 0x30AF914)
			for (int i = 0; i < rows.Count; i++)
			{
				int slot = i;
				rows[i].actorNumber = -1;
				rows[i].friend.onPressed.AddListener(() => AddFriend(slot));
			}
			prevButton.onPressed.AddListener(() => ChangePage(-1));
			nextButton.onPressed.AddListener(() => ChangePage(1));
		}

		public override void Refresh()
		{
			// Rebuilt from native code (token 0x06001458, RVA 0x30AFB30)
			string text = default;
			float b = default;
			float a_2 = default;
			float r = default;
			float g = default;
			int playerCount = default;
			int num = default;
			var count = players.Count;
			players.Clear();
			if (!(count < 1)) {
			}
			if (Photon.Pun.PhotonNetwork.InRoom) {
				players.AddRange(Photon.Pun.PhotonNetwork.PlayerList);
			}
			var list = players;
			list.Sort((a, b) => {
				var actorNumber = a.ActorNumber;
				return actorNumber.CompareTo(b.ActorNumber);
			});
			if (String.IsNullOrEmpty(friendStatus) || !(Time.unscaledTime - friendStatusTime < 6f)) {
				subtitle.color = GrahamVRMenuTheme.CyanSoft;
				if (!Photon.Pun.PhotonNetwork.InRoom) {
					subtitle.text = "Join a room to see who's here";
				} else {
					var currentRoom = Photon.Pun.PhotonNetwork.CurrentRoom;
					var textMeshProUGUI = subtitle;
					if (currentRoom.MaxPlayers <= 0) {
						playerCount = currentRoom.PlayerCount;
						text = String.Format("Room {0} - {1} players", currentRoom.Name, playerCount);
					} else {
						playerCount = currentRoom.PlayerCount;
						text = String.Format("Room {0} - {1}/{2} players", currentRoom.Name, playerCount, currentRoom.MaxPlayers);
					}
					textMeshProUGUI.text = text;
				}
			} else {
				subtitle.text = friendStatus;
				if (!friendStatusIsError) {
					b = GrahamVRMenuTheme.Cyan.b;
					a_2 = GrahamVRMenuTheme.Cyan.a;
					r = GrahamVRMenuTheme.Cyan.r;
					g = GrahamVRMenuTheme.Cyan.g;
				} else {
					b = GrahamVRMenuTheme.Error.b;
					a_2 = GrahamVRMenuTheme.Error.a;
					r = GrahamVRMenuTheme.Error.r;
					g = GrahamVRMenuTheme.Error.g;
				}
				subtitle.color = new Color(r, g, b, a_2);
			}
			page = GrahamVRMenu.UpdatePager(page, players.Count, 10, prevButton, pageLabel, nextButton);
			for (int local2 = 0; local2 < rows.Count; local2++) {
				var row = rows[local2];
				var count2 = players.Count;
				var local3 = page + (page << 2);
				row.root.gameObject.SetActive(local2 + (local3 << 1) < count2);
				if (local2 + (local3 << 1) >= count2) {
					row.actorNumber = -1;
				} else {
					var player = players[local2 + (local3 << 1)];
					var text2 = GrahamVRMenuLeaderboardPage.DisplayName(player);
					var rank = row.rank;
					row.actorNumber = player.ActorNumber;
					num = local2 + (local3 << 1) + 1;
					rank.text = "#" + num.ToString();
					row.name.text = text2;
					row.info.text = (player.IsMasterClient ? "HOST" : "");
					row.avatar.Show(Menu, GrahamVRMenu.GetPlayerProperty(player, "MetaPfp"), text2);
					row.badge.text = (player.IsLocal == false ? "" : "YOU");
					row.friend.gameObject.SetActive(player.IsLocal == false);
					row.friend.animating = true;
					row.friend.interactable = !friendPopupOpen;
				}
			}
		}

		private void ChangePage(int delta)
		{
			// Rebuilt from native code (token 0x06001459, RVA 0x30B02C4)
			page += delta;
			Refresh();
		}

		private void AddFriend(int slot)
		{
			// Rebuilt from native code (token 0x0600145A, RVA 0x30B02E0)
			int actor = rows[slot].actorNumber;
			Player player = players.Find(p => p.ActorNumber == actor);
			if (player == null || player.IsLocal) return;
			string targetName = DisplayName(player);
			if (!TryParseMetaId(GrahamVRMenu.GetPlayerProperty(player, "MetaID"), out ulong id))
			{
				SetFriendStatus(targetName + " has no Meta ID yet", true);
				return;
			}
			if (Application.isEditor)
			{
				SetFriendStatus("Friend requests only work in a Quest build", true);
				return;
			}
			if (!Core.IsInitialized())
			{
				SetFriendStatus("Meta platform isn't ready yet", true);
				return;
			}
			Request<LaunchFriendRequestFlowResult> request = Users.LaunchFriendRequestFlow(id);
			if (request == null)
			{
				SetFriendStatus("Couldn't open " + targetName + "'s profile", true);
				return;
			}
			friendPopupOpen = true;
			SetFriendStatus("Opening " + targetName + "'s profile...", false);
			request.OnComplete(message =>
			{
				friendPopupOpen = false;
				if (message.IsError)
				{
					SetFriendStatus("Friend request failed: " + message.GetError().Message, true);
				}
				else
				{
					SetFriendStatus(message.Data.DidSendRequest ? "Friend request sent to " + targetName + "!" : "Friend request cancelled", false);
				}
			});
		}

		private void SetFriendStatus(string message, bool isError)
		{
			// Rebuilt from native code (token 0x0600145B, RVA 0x30B06B8)
			friendStatus = message;
			friendStatusIsError = isError;
			friendStatusTime = Time.unscaledTime;
			if (!this.isActiveAndEnabled) return;
			this.Refresh();
		}

		private static string DisplayName(Player player)
		{
			// Rebuilt from native code (token 0x0600145C, RVA 0x30B0238)
			string nickName;
			if (!String.IsNullOrEmpty(player.NickName)) {
				nickName = player.NickName;
			} else {
				var actorNumber = player.ActorNumber;
				nickName = "Player " + actorNumber.ToString();
			}
			return nickName;
		}

		private static bool TryParseMetaId(string metaId, out ulong id)
		{
			// Rebuilt from native code (token 0x0600145D, RVA 0x30B0688)
			bool flag;
			if (!UInt64.TryParse(metaId, out id)) {
				flag = false;
			} else {
				flag = id != 0;
			}
			return flag;
		}

		public GrahamVRMenuLeaderboardPage()
		{
			// Rebuilt from native code (token 0x0600145E, RVA 0x30B0714)
			rows = new List<Row>();
			players = new List<Photon.Realtime.Player>();
			friendStatusTime = -100f;
		}
	}
}
