using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR.Company
{
	public class GrahamVRMenuCodePage : GrahamVRMenuPage
	{
		private const int MaxCodeLength = 10;

		private static readonly string[] KeyRows;

		private const float KeyWidth = 47f;

		private const float KeyHeight = 50f;

		private const float KeyGap = 7f;

		[SerializeField]
		private TextMeshProUGUI display;

		[SerializeField]
		private TextMeshProUGUI status;

		[SerializeField]
		private GrahamVRMenuButton clearButton;

		[SerializeField]
		private GrahamVRMenuButton publicButton;

		[SerializeField]
		private GrahamVRMenuButton leaveButton;

		[SerializeField]
		private GrahamVRMenuButton deleteButton;

		[SerializeField]
		private GrahamVRMenuButton joinButton;

		[SerializeField]
		private List<GrahamVRMenuButton> keys;

		private string code;

		protected override float RefreshInterval
		{
			get
			{
				// Rebuilt from native code (token 0x06001448, RVA 0x30ADA8C)
				return 0.25f;
			}
		}

		protected override void BuildUI(RectTransform root)
		{
			// Rebuilt from native code (token 0x06001449, RVA 0x30ADA94)
			if (!Embedded)
			{
				Menu.CreateText("Title", root, "Room Code", new Vector2(0f, 165f), new Vector2(560f, 44f), 32f, GrahamVRMenuTheme.Cyan, TextAlignmentOptions.Center, GrahamVRMenu.TextGlow.Strong, true).characterSpacing = 4f;
			}
			RectTransform box = Menu.CreateRect("Code Display", root, new Vector2(-122f, 116f), new Vector2(289f, 48f));
			Menu.AddFrame(box, out Image glow, out Image fill, out Image border);
			glow.color = GrahamVRMenuTheme.WithAlpha(GrahamVRMenuTheme.Cyan, 0.25f);
			fill.color = GrahamVRMenuTheme.WithAlpha(GrahamVRMenuTheme.Cyan, 0.05f);
			border.color = GrahamVRMenuTheme.Cyan;
			display = Menu.CreateText("Code", box, "<color=#2b5f6c>ENTER CODE</color>", Vector2.zero, new Vector2(269f, 40f), 24f, GrahamVRMenuTheme.Cyan, TextAlignmentOptions.Center, GrahamVRMenu.TextGlow.Soft);
			display.characterSpacing = 12f;
			clearButton = Menu.CreateButton("Clear", root, "Clear", new Vector2(65.5f, 116f), new Vector2(70f, 48f), GrahamVRMenuButton.Style.Card, 14f);
			publicButton = Menu.CreateButton("Public", root, "Public", new Vector2(148.5f, 116f), new Vector2(80f, 48f), GrahamVRMenuButton.Style.Card, 14f);
			leaveButton = Menu.CreateButton("Leave", root, "Leave", new Vector2(231.5f, 116f), new Vector2(70f, 48f), GrahamVRMenuButton.Style.Card, 14f);
			status = Menu.CreateText("Status", root, "Not in a room", new Vector2(0f, 78f), new Vector2(560f, 20f), 13f, GrahamVRMenuTheme.CyanDim);
			status.richText = false;
			keys.Clear();
			for (int row = 0; row < KeyRows.Length; row++)
			{
				string letters = KeyRows[row];
				float y = 36f - row * (KeyHeight + KeyGap);
				for (int c = 0; c < letters.Length; c++)
				{
					string key = letters[c].ToString();
					GrahamVRMenuButton button = Menu.CreateButton("Key " + key, root, key, new Vector2(KeyX(-266.5f, c), y), new Vector2(KeyWidth, KeyHeight), GrahamVRMenuButton.Style.Card, 20f);
					button.value = key;
					keys.Add(button);
				}
				if (row == 2)
				{
					deleteButton = Menu.CreateButton("Key Delete", root, "Del", new Vector2(KeyX(-266.5f, 9), y), new Vector2(KeyWidth, KeyHeight), GrahamVRMenuButton.Style.Card, 15f);
				}
				else if (row == 3)
				{
					joinButton = Menu.CreateButton("Join", root, "Join", new Vector2(KeyX(-266.5f, 8), y), new Vector2(155f, KeyHeight), GrahamVRMenuButton.Style.Primary, 20f);
				}
			}
		}

		private static float KeyX(float left, int index)
		{
			// Rebuilt from native code (token 0x0600144A, RVA 0x30AE32C)
			return left + 23.5f + (float)index * 54f;
		}

		protected override void OnBind()
		{
			// Rebuilt from native code (token 0x0600144B, RVA 0x30AE350)
			foreach (var current in keys) {
				string value = current.value;
				current.onPressed.AddListener(() => this.Type(value));
			}
			clearButton.onPressed.AddListener(() => {
				code = "";
				this.Refresh();
			});
			publicButton.onPressed.AddListener(new UnityEngine.Events.UnityAction(Menu.LeaveToPublic));
			leaveButton.onPressed.AddListener(new UnityEngine.Events.UnityAction(Menu.LeaveRoom));
			deleteButton.onPressed.AddListener(new UnityEngine.Events.UnityAction(Backspace));
			joinButton.onPressed.AddListener(new UnityEngine.Events.UnityAction(Join));
		}

		private void Type(string key)
		{
			// Rebuilt from native code (token 0x0600144C, RVA 0x30AE704)
			if (System.String.IsNullOrEmpty(key)) return;
			if (key.Length + code.Length <= 10) {
				code = code + key.ToUpperInvariant();
				this.Refresh();
			}
		}

		private void Backspace()
		{
			// Rebuilt from native code (token 0x0600144D, RVA 0x30AE7CC)
			if (code.Length < 1) return;
			code = code.Substring(0, code.Length - 1);
			this.Refresh();
		}

		private void SetCode(string value)
		{
			// Rebuilt from native code (token 0x0600144E, RVA 0x30AE7A8)
			code = value;
			this.Refresh();
		}

		private void Join()
		{
			// Rebuilt from native code (token 0x0600144F, RVA 0x30AE834)
			if (code.Length == 0) {
				Menu.PostRoomMessage("Type a code first", true);
			} else {
				Menu.JoinCode(code);
			}
			this.Refresh();
		}

		public override void Refresh()
		{
			// Rebuilt from native code (token 0x06001450, RVA 0x30AE8BC)
			float now = Time.unscaledTime;
			display.text = code.Length == 0 ? "<color=#2b5f6c>ENTER CODE</color>" : code + (Mathf.Repeat(now, 1f) < 0.5f ? "_" : "<alpha=#00>_");
			if (Menu.HasFreshRoomMessage)
			{
				status.text = Menu.RoomMessage;
				status.color = Menu.RoomMessageIsError ? GrahamVRMenuTheme.Error : GrahamVRMenuTheme.Cyan;
				return;
			}
			if (PhotonNetwork.InRoom)
			{
				Room room = PhotonNetwork.CurrentRoom;
				status.text = string.Format("You're in {0} ({1}) - {2}/{3} players", room.Name, room.IsVisible ? "public" : "private", room.PlayerCount, room.MaxPlayers);
				status.color = GrahamVRMenuTheme.CyanDim;
				return;
			}
			if (PhotonNetwork.NetworkClientState == ClientState.Disconnected)
			{
				status.text = "Offline - press Public or type a code";
			}
			else
			{
				status.text = PhotonNetwork.IsConnected ? "Not in a room" : "Connecting...";
			}
			status.color = GrahamVRMenuTheme.CyanDim;
		}

		public GrahamVRMenuCodePage()
		{
			// Rebuilt from native code (token 0x06001451, RVA 0x30AEDEC)
			keys = new List<GrahamVRMenuButton>();
			code = "";
		}

		static GrahamVRMenuCodePage()
		{
			// Rebuilt from native code (token 0x06001452, RVA 0x30AEE98)
			GrahamVRMenuCodePage.KeyRows = new string[] { "1234567890", "QWERTYUIOP", "ASDFGHJKL", "ZXCVBNM" };
		}
	}
}
