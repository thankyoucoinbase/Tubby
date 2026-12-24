using System;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class PlayerListModule : GrahamVRAdminModule
	{
		internal const string PingKey = "dp.ping";

		private static readonly Comparison<Player> ByActor;

		private readonly List<Player> players;

		private readonly GrahamVRAdminText row;

		private readonly GrahamVRAdminText tags;

		private int lastCount;

		private Room lastRoom;

		private float nextRefresh;

		private int selectedActor;

		private bool sharePing;

		private float nextShare;

		private int lastSharedPing;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x06001223, RVA 0x30816F8)
				return "Players";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x06001224, RVA 0x3081738)
				return "Player List";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x06001225, RVA 0x3081778)
				return 0;
			}
		}

		public override bool Wide
		{
			get
			{
				// Rebuilt from native code (token 0x06001226, RVA 0x3081780)
				return true;
			}
		}

		public override string Description
		{
			get
			{
				// Rebuilt from native code (token 0x06001227, RVA 0x3081788)
				return "Everyone in the room. Moderation needs a moderator id or master client.";
			}
		}

		public Player Selected
		{
			get
			{
				// Rebuilt from native code (token 0x06001228, RVA 0x30817C8)
				var currentRoom = Photon.Pun.PhotonNetwork.CurrentRoom;
				if (currentRoom == null || selectedActor < 0) {
					return null;
				}
				return currentRoom.GetPlayer(selectedActor, false);
			}
		}

		protected override void OnInit()
		{
			// Rebuilt from native code (token 0x06001229, RVA 0x3081848)
			this.Ticking = sharePing;
		}

		public override void OnUpdate()
		{
			// Rebuilt from native code (token 0x0600122A, RVA 0x3081854)
			if (UnityEngine.Time.unscaledTime < nextShare) return;
			nextShare = UnityEngine.Time.unscaledTime + 5f;
			if (!Photon.Pun.PhotonNetwork.InRoom) {
				lastSharedPing = -1000;
				return;
			}
			var ping = Photon.Pun.PhotonNetwork.GetPing();
			if ((ping - lastSharedPing < 0 ? -(ping - lastSharedPing) : ping - lastSharedPing) < 8) return;
			lastSharedPing = ping;
			var hashtable = new ExitGames.Client.Photon.Hashtable();
			hashtable["dp.ping"] = (object)ping;
			Photon.Pun.PhotonNetwork.LocalPlayer.SetCustomProperties(hashtable, null, null);
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x0600122B, RVA 0x3081A04)
			var room = PhotonNetwork.CurrentRoom;
			if (!PhotonNetwork.InRoom || room == null)
			{
				gui.TextDim(PhotonNetwork.IsConnected ? "Connected, but not in a room." : "Offline.");
				players.Clear();
				return;
			}
			RefreshList(room);
			gui.Value("Room", room.Name);
			gui.Value("Players", gui.Fmt.Clear().Append(room.PlayerCount).Append(" / ").Append(room.MaxPlayers));
			int rows = Math.Max(Math.Min(players.Count, 8), 1);
			gui.BeginChild("##players", (gui.FrameHeight + gui.Style.itemSpacing.y) * rows + 6f, true);
			var style = gui.Style;
			for (int i = 0; i < players.Count; i++)
			{
				var player = players[i];
				gui.PushId(player.ActorNumber);
				bool isSelected = player.ActorNumber == selectedActor;
				if (gui.Selectable("##row", isSelected))
				{
					selectedActor = isSelected ? -1 : player.ActorNumber;
				}
				Rect rect = gui.LastItemRect;
				row.Clear().Append('#').Append(player.ActorNumber).Append("  ").Append(string.IsNullOrEmpty(player.NickName) ? "(no name)" : player.NickName);
				tags.Clear();
				if (player.IsMasterClient)
				{
					tags.Append("MASTER ");
				}
				if (Panel.Net.IsModerator(player))
				{
					tags.Append("MOD ");
				}
				if (player.IsLocal)
				{
					tags.Append("YOU ");
				}
				AppendPing(tags, player);
				gui.DrawText(new Rect(rect.xMin + 8f, rect.yMin, (rect.width - 14f) * 0.58f, rect.height), row, isSelected ? style.accentBright : style.text);
				gui.DrawText(new Rect(rect.xMin + 8f, rect.yMin, rect.width - 14f, rect.height), tags, style.textDim, 1f);
				gui.PopId();
			}
			gui.EndChild();
			if (gui.Toggle("Share my ping with other panels", ref sharePing))
			{
				Ticking = sharePing;
			}
		}

		internal static void AppendPing(GrahamVRAdminText text, Player p)
		{
			// Rebuilt from native code (token 0x0600122C, RVA 0x3082350)
			if (p.IsLocal)
			{
				text.Append(PhotonNetwork.GetPing()).Append("ms");
				return;
			}
			if (p.CustomProperties != null && p.CustomProperties.TryGetValue(PingKey, out object value) && value is int ping)
			{
				text.Append(ping).Append("ms");
				return;
			}
			text.Append("--ms");
		}

		private void RefreshList(Room room)
		{
			// Rebuilt from native code (token 0x0600122D, RVA 0x3082078)
			if (lastRoom == room) {
				if (!(room.PlayerCount != lastCount)) {
					if (UnityEngine.Time.unscaledTime < nextRefresh) return;
				}
				lastRoom = room;
			} else {
				lastRoom = room;
			}
			lastCount = room.PlayerCount;
			nextRefresh = UnityEngine.Time.unscaledTime + 2f;
			var count = players.Count;
			players.Clear();
			if (!(count < 1)) {
			}
			foreach (var current in room.Players) {
				if (current.Value == null) {
					continue;
				}
				players.Add(current.Value);
			}
			players.Sort(PlayerListModule.ByActor);
		}

		public PlayerListModule()
		{
			// Rebuilt from native code (token 0x0600122E, RVA 0x30824BC)
			players = new List<Photon.Realtime.Player>();
			row = new GrahamVRAdminText(0x80);
			tags = new GrahamVRAdminText(0x80);
			lastCount = -1;
			selectedActor = -1;
			sharePing = true;
			lastSharedPing = -1000;
		}

		static PlayerListModule()
		{
			// Rebuilt from native code (token 0x0600122F, RVA 0x30825C4)
			PlayerListModule.ByActor = new System.Comparison<Photon.Realtime.Player>((a, b) => {
				var actorNumber = a.ActorNumber;
				return actorNumber.CompareTo(b.ActorNumber);
			});
		}
	}
}
