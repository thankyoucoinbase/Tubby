using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;

namespace GrahamVR.BTM
{
	public class GrahamVRBtmStatusTv : MonoBehaviour
	{
		public TMP_Text label1;

		public TMP_Text value1;

		public TMP_Text label2;

		public TMP_Text value2;

		public TMP_Text label3;

		public TMP_Text value3;

		public TMP_Text footer;

		public Color yellow;

		public Color white;

		public Color teal;

		public Color red;

		public Color green;

		private float next;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000F0F, RVA 0x30315A8)
			if (Time.time < next) return;
			next = Time.time + 0.2f;
			var rm = GrahamVRBtmRoundManager.Instance;
			Row3("", "", white);
			if (!PhotonNetwork.InRoom || !rm) {
				Set("BE THE", "MONSTER", red, "", "", white, PhotonNetwork.IsConnected ? "FINDING A ROOM..." : "CONNECTING...");
				return;
			}
			var round = rm.round;
			int players = PhotonNetwork.CurrentRoom.PlayerCount;
			if (round.active) {
				float prep = GrahamVRBtmRoundProps.PrepLeft(round);
				string foot;
				if (rm.LocalIsMonster) {
					foot = "<color=#FF4D4D>YOU ARE THE MONSTER</color>";
				} else if (rm.LocalIsSurvivor) {
					foot = "<color=#2AD6EB>SURVIVE!</color>";
				} else {
					foot = "MONSTER: <color=#FF4D4D>" + Names(round.monsters) + "</color>";
				}
				int done = GrahamVRBtmGenerator.CountDone(round.map, out int total);
				if (total > 0) {
					Row3("GENERATORS", done + "/" + total, done < total ? white : green);
				}
				if (prep > 0) {
					Set("MONSTER ARRIVES", Mathf.CeilToInt(prep).ToString(), red, "SURVIVORS", round.survivors.Length + "/" + round.startSurvivors.Length, white, foot);
				} else {
					Set("TIME LEFT", Clock(GrahamVRBtmRoundProps.RoundLeft(round)), yellow, "SURVIVORS", round.survivors.Length + "/" + round.startSurvivors.Length, white, foot);
				}
				return;
			}
			float left = GrahamVRBtmRoundProps.IntermissionLeft(round, rm.intermission);
			if (left > 0 && !string.IsNullOrEmpty(round.winner)) {
				bool monsters = round.winner == "monsters";
				Set("WINNER", monsters ? "MONSTERS" : "SURVIVORS", monsters ? red : teal, "NEXT VOTE", Mathf.CeilToInt(left).ToString(), white, "");
				return;
			}
			if (players < rm.minPlayers) {
				Set("WAITING FOR", "PLAYERS", yellow, "IN ROOM", players + "/" + rm.minPlayers, white, "ROUND STARTS WHEN ENOUGH PLAYERS JOIN");
				return;
			}
			double opened = GrahamVRBtmRoundProps.VoteOpenedAt();
			if (opened > 0) {
				Set("VOTE ENDS IN", Clock(Mathf.Max(rm.voteDuration - (float)(PhotonNetwork.Time - opened), 0f)), yellow, "PLAYERS", players.ToString(), white, "STAND ON A PAD TO VOTE");
				return;
			}
			Set("GET READY", "...", yellow, "PLAYERS", players.ToString(), white, "");
		}

		private void Set(string l1, string v1, Color c1, string l2, string v2, Color c2, string foot)
		{
			// Rebuilt from native code (token 0x06000F10, RVA 0x3032144)
			if ((bool)label1) {
				label1.text = l1;
			}
			if ((bool)value1) {
				value1.text = v1;
				value1.color = c1;
			}
			if ((bool)label2) {
				label2.text = l2;
			}
			if ((bool)value2) {
				value2.text = v2;
				value2.color = c2;
			}
			if (!(bool)footer) return;
			footer.text = foot;
		}

		private void Row3(string l, string v, Color c)
		{
			// Rebuilt from native code (token 0x06000F11, RVA 0x3032014)
			if ((bool)label3) {
				label3.text = l;
			}
			if (!(bool)value3) return;
			value3.text = v;
			value3.color = c;
		}

		private static string Clock(float s)
		{
			// Rebuilt from native code (token 0x06000F12, RVA 0x30325A8)
			int seconds = Mathf.CeilToInt(s);
			return seconds / 60 + ":" + (seconds % 60).ToString("00");
		}

		private static string Names(int[] actors)
		{
			// Rebuilt from native code (token 0x06000F13, RVA 0x30323A8)
			if (actors == null || actors.Length == 0) return "-";
			var names = new string[actors.Length];
			for (int i = 0; i < actors.Length; i++) {
				Player player = PhotonNetwork.CurrentRoom != null ? PhotonNetwork.CurrentRoom.GetPlayer(actors[i]) : null;
				names[i] = (player != null && !string.IsNullOrEmpty(player.NickName) ? player.NickName : "PLAYER " + actors[i]).ToUpperInvariant();
			}
			return string.Join(", ", names);
		}

		public GrahamVRBtmStatusTv()
		{
			// Rebuilt from native code (token 0x06000F14, RVA 0x30326C4)
			yellow = new Color(1f, 0.86f, 0.25f, 1f);
			white = new Color(0.95f, 0.95f, 0.95f, 1f);
			teal = new Color(0.3f, 0.85f, 0.75f, 1f);
			red = new Color(1f, 0.3f, 0.3f, 1f);
			green = new Color(0.25f, 0.9f, 0.45f, 1f);
		}
	}
}
