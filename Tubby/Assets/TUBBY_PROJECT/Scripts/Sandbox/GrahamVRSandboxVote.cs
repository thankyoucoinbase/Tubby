using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRSandboxVote : MonoBehaviourPunCallbacks, IOnEventCallback
	{
		public const byte VoteEvent = 193;

		private const byte KVote = 0;

		private const byte KState = 1;

		private const byte Running = 0;

		private const byte Expired = 1;

		private const byte Withdrawn = 2;

		private const byte Passed = 3;

		public float voteSeconds;

		public float cooldownSeconds;

		public float share;

		private readonly List<int> voters;

		private readonly Dictionary<int, float> cooldowns;

		private readonly Dictionary<int, float> lastVote;

		private int starter;

		private float endsAt;

		private Coroutine clock;

		[NonSerialized]
		public int testNeeded;

		public static GrahamVRSandboxVote Instance { get; private set; }

		public bool Active { get; private set; }

		public int Votes
		{
			get
			{
				// Rebuilt from native code (token 0x06000549, RVA 0x31713D0)
				return voters.Count;
			}
		}

		public int Needed { get; private set; }

		public bool Voted
		{
			get
			{
				// Rebuilt from native code (token 0x0600054C, RVA 0x3171428)
				return voters.Contains(GrahamVRSandboxVote.Me);
			}
		}

		public int SecondsLeft
		{
			get
			{
				// Rebuilt from native code (token 0x0600054D, RVA 0x3171508)
				if (!Active) {
					return 0;
				}
				var unscaledTime = Time.unscaledTime;
				return (Mathf.Ceil(endsAt - unscaledTime) == float.PositiveInfinity ? 0 : System.Math.Max((int)Mathf.CeilToInt(endsAt - unscaledTime), 0));
			}
		}

		private static int Me
		{
			get
			{
				// Rebuilt from native code (token 0x0600054E, RVA 0x3171484)
				int num;
				if (PhotonNetwork.LocalPlayer == null) {
					num = -1;
				} else {
					num = PhotonNetwork.LocalPlayer.ActorNumber;
				}
				return num;
			}
		}

		public int CooldownLeft
		{
			get
			{
				// Rebuilt from native code (token 0x0600054F, RVA 0x3171594)
				int num;
				var num2 = 0f;
				if (!cooldowns.TryGetValue(GrahamVRSandboxVote.Me, out num2)) {
					num = 0;
				} else {
					var unscaledTime = Time.unscaledTime;
					var num3 = num2;
					num = (Mathf.Ceil(num3 - unscaledTime) == float.PositiveInfinity ? 0 : System.Math.Max((int)Mathf.CeilToInt(num3 - unscaledTime), 0));
				}
				return num;
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000550, RVA 0x3171678)
			GrahamVRSandboxVote.Instance = this;
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000551, RVA 0x31716D0)
			if (GrahamVRSandboxVote.Instance != this) return;
			GrahamVRSandboxVote.Instance = null;
		}

		public int NeededFor(int players)
		{
			// Rebuilt from native code (token 0x06000552, RVA 0x31717AC)
			if (testNeeded <= 0) {
				return (players < (Mathf.Floor(share * (float)players) == float.PositiveInfinity ? -0x7FFFFFFF : Mathf.FloorToInt(share * (float)players) + 1) ? players : (Mathf.Floor(share * (float)players) == float.PositiveInfinity ? -0x7FFFFFFF : Mathf.FloorToInt(share * (float)players) + 1));
			}
			return testNeeded;
		}

		public void Press()
		{
			// Rebuilt from native code (token 0x06000553, RVA 0x3171848)
			if (!PhotonNetwork.InRoom) return;
			if (!Active && CooldownLeft > 0) return;
			PhotonNetwork.RaiseEvent(VoteEvent, new object[] { KVote, !Voted }, new RaiseEventOptions { Receivers = ReceiverGroup.MasterClient }, SendOptions.SendReliable);
		}

		public string ButtonText()
		{
			// Rebuilt from native code (token 0x06000554, RVA 0x3171A40)
			string text;
			if (!Active) {
				var cooldownLeft = this.CooldownLeft;
				var num = cooldownLeft;
				if (cooldownLeft <= 0) {
					text = "VOTE RESET: CLEARS EVERYTHING FOR EVERYONE";
				} else {
					text = "VOTE RESET: WAIT " + num.ToString() + "s";
				}
			} else {
				var array = new string[8];
				array[0] = "RESET VOTE ";
				var votes = this.Votes;
				array[1] = votes.ToString();
				array[2] = "/";
				votes = Needed;
				array[3] = votes.ToString();
				array[4] = "   ";
				votes = this.SecondsLeft;
				array[5] = votes.ToString();
				array[6] = "s   ";
				var local = (this.Voted ? "PRESS TO TAKE BACK" : "PRESS TO VOTE");
				array[7] = local;
				text = string.Concat(array);
			}
			return text;
		}

		private void Count(int actor, bool yes)
		{
			// Rebuilt from native code (token 0x06000555, RVA 0x3171D00)
			var room = PhotonNetwork.CurrentRoom;
			if (room == null) return;
			if (room.GetPlayer(actor, false) == null) return;
			var now = Time.unscaledTime;
			if (lastVote.TryGetValue(actor, out var last) && now - last < 0.2f) return;
			lastVote[actor] = now;
			if (!Active)
			{
				if (!yes) return;
				if (cooldowns.TryGetValue(actor, out var until) && now < until) return;
				starter = actor;
				voters.Clear();
				endsAt = now + voteSeconds;
			}
			else if (!yes)
			{
				voters.Remove(actor);
				Tally();
				return;
			}
			if (!voters.Contains(actor))
			{
				voters.Add(actor);
			}
			Tally();
		}

		private void Tally()
		{
			// Rebuilt from native code (token 0x06000556, RVA 0x3171F48)
			var room = PhotonNetwork.CurrentRoom;
			if (room == null) return;
			voters.RemoveAll(a => room.GetPlayer(a, false) == null);
			var needed = NeededFor(room.PlayerCount);
			Tell(voters.Count >= needed ? Passed : (voters.Count == 0 ? Withdrawn : Running), needed);
		}

		private void Tell(byte what, int needed)
		{
			// Rebuilt from native code (token 0x06000557, RVA 0x31720D0)
			var population = (what == Passed && GrahamVRSandboxSpawner.Instance != null) ? GrahamVRSandboxSpawner.Instance.NextPopulation() : 0;
			var data = new object[] { KState, what, starter, voters.ToArray(), needed, Mathf.Max(0f, endsAt - Time.unscaledTime), population };
			Apply(data);
			PhotonNetwork.RaiseEvent(VoteEvent, data, new RaiseEventOptions { Receivers = ReceiverGroup.Others }, SendOptions.SendReliable);
		}

		public void OnEvent(EventData e)
		{
			// Rebuilt from native code (token 0x06000558, RVA 0x3172A30)
			if (e.Code != VoteEvent) return;
			if (!(e.CustomData is object[] d) || d.Length < 2) return;
			if (!(d[0] is byte kind)) return;
			if (kind == KVote)
			{
				if (PhotonNetwork.IsMasterClient && d[1] is bool yes)
				{
					Count(e.Sender, yes);
				}
				return;
			}
			var room = PhotonNetwork.CurrentRoom;
			if (kind != KState || room == null || e.Sender != room.MasterClientId || e.Sender == Me || d.Length < 7) return;
			if (!(d[1] is byte) || !(d[2] is int) || !(d[3] is int[]) || !(d[4] is int) || !(d[5] is float) || !(d[6] is int)) return;
			Apply(d);
		}

		private void Apply(object[] d)
		{
			// Rebuilt from native code (token 0x06000559, RVA 0x3172548)
			var what = (byte)d[1];
			var wasActive = Active;
			starter = (int)d[2];
			var ids = (int[])d[3];
			Needed = (int)d[4];
			// The shipped build compares the incoming array with the list before copying it.
			if (!ReferenceEquals(ids, voters))
			{
				voters.Clear();
				voters.AddRange(ids);
			}
			if (what == Running)
			{
				Active = true;
				endsAt = Time.unscaledTime + Mathf.Clamp((float)d[5], 0f, voteSeconds);
				if (!wasActive)
				{
					GrahamVRPurchaseNotice.Show("RESET VOTE", NameOf(starter) + " wants to reset the server. Open the spawn menu to vote.", GrahamVRPurchaseNotice.Kind.Info);
				}
			}
			else
			{
				Active = false;
				cooldowns[starter] = Time.unscaledTime + cooldownSeconds;
				voters.Clear();
				if (what == Passed)
				{
					if (GrahamVRSandboxSpawner.Instance != null)
					{
						GrahamVRSandboxSpawner.Instance.ResetRoom((int)d[6]);
					}
					GrahamVRPurchaseNotice.Show("SERVER RESET", "Everything has been cleared away.", GrahamVRPurchaseNotice.Kind.Success);
				}
				else if (wasActive)
				{
					GrahamVRPurchaseNotice.Show("RESET VOTE", what == Expired ? "Not enough votes. Nothing was cleared." : "The vote was taken back.", GrahamVRPurchaseNotice.Kind.Info);
				}
			}
			Show();
			if (clock == null && isActiveAndEnabled)
			{
				clock = StartCoroutine(Clock());
			}
		}

		private static string NameOf(int actor)
		{
			// Rebuilt from native code (token 0x0600055A, RVA 0x3172CE4)
			string nickName;
			if (PhotonNetwork.CurrentRoom == null) {
				nickName = null;
			} else {
				var player = PhotonNetwork.CurrentRoom.GetPlayer(actor, false);
				if (player == null) {
					nickName = null;
				} else {
					nickName = player.NickName;
				}
			}
			string text;
			if (!String.IsNullOrEmpty(nickName)) {
				var text2 = nickName.Replace("<", "").Replace(">", "");
				if (text2.Length < 21) {
					text = text2;
					return text;
				}
				return text2.Substring(0, 20);
			}
			text = "Someone";
			return text;
		}

		private IEnumerator Clock()
		{
			// Rebuilt from native code (token 0x0600055B, RVA 0x31733E4)
			var tick = new WaitForSecondsRealtime(0.25f);
			while (Active || CooldownLeft > 0)
			{
				if (Active && PhotonNetwork.IsMasterClient && Time.unscaledTime >= endsAt)
				{
					Tell(Expired, Needed);
				}
				else if (Active && Time.unscaledTime > endsAt + 6f)
				{
					Drop();
				}
				Show();
				yield return tick;
			}
			clock = null;
			Show();
		}

		private void Show()
		{
			// Rebuilt from native code (token 0x0600055C, RVA 0x3173014)
			string text;
			if (GrahamVRSandboxCombat.Instance != null) {
				var instance = GrahamVRSandboxCombat.Instance;
				if (!Active) {
					text = null;
				} else {
					var array = new string[7];
					array[0] = "RESET VOTE ";
					var votes = this.Votes;
					array[1] = votes.ToString();
					array[2] = "/";
					votes = Needed;
					array[3] = votes.ToString();
					array[4] = "  ";
					votes = this.SecondsLeft;
					array[5] = votes.ToString();
					array[6] = "s";
					text = string.Concat(array);
				}
				instance.SetVoteLine(text);
			}
			if (GrahamVRSandboxSpawner.Instance == null) return;
			GrahamVRSandboxSpawner.Instance.RefreshVote();
		}

		private void Drop()
		{
			// Rebuilt from native code (token 0x0600055D, RVA 0x3173478)
			Active = false;
			voters.Clear();
		}

		public override void OnPlayerEnteredRoom(Player newPlayer)
		{
			// Rebuilt from native code (token 0x0600055E, RVA 0x31734CC)
			if (!Active) return;
			if (!PhotonNetwork.IsMasterClient) return;
			Tally();
		}

		public override void OnPlayerLeftRoom(Player other)
		{
			// Rebuilt from native code (token 0x0600055F, RVA 0x3173540)
			lastVote.Remove(other.ActorNumber);
			if (!Active) return;
			if (!PhotonNetwork.IsMasterClient) return;
			Tally();
		}

		public override void OnMasterClientSwitched(Player newMaster)
		{
			// Rebuilt from native code (token 0x06000560, RVA 0x31735E8)
			if (!Active) return;
			if (!PhotonNetwork.IsMasterClient) return;
			Tally();
		}

		public override void OnLeftRoom()
		{
			// Rebuilt from native code (token 0x06000561, RVA 0x317365C)
			Drop();
			cooldowns.Clear();
			lastVote.Clear();
			Show();
		}

		public GrahamVRSandboxVote()
		{
			// Rebuilt from native code (token 0x06000562, RVA 0x31736CC)
			share = 0.5f;
			voteSeconds = 30f; cooldownSeconds = 60f;
			voters = new List<int>();
			cooldowns = new Dictionary<int, float>();
			lastVote = new Dictionary<int, float>();
			starter = -1;
		}
	}
}
