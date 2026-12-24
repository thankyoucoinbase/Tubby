using System;
using System.Collections.Generic;
using GrahamVR.Company;
using Photon.Pun;
using TMPro;
using UnityEngine;

namespace GrahamVR.BTM
{
	public class GrahamVRBtmVoteBoard : MonoBehaviour
	{
		[Serializable]
		public class Pad
		{
			public GameObject root;

			public TMP_Text title;

			public TMP_Text sub;

			public Renderer signFrame;

			public Renderer rim;

			public Renderer holo;

			public float radius;

			public Pad()
			{
				// Rebuilt from native code (token 0x06000F4C, RVA 0x3037B20)
				radius = 0.75f;
			}
		}

		public Pad[] pads;

		public Color idle;

		public Color mine;

		public Color leading;

		private string[] shown;

		private MaterialPropertyBlock mpb;

		private float holoPhase;

		private string sentVote;

		private float sentAt;

		private static readonly int ColorId;

		private readonly List<string> enabledMaps;

		private string[] allMaps;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000F48, RVA 0x3036C48)
			var rm = GrahamVRBtmRoundManager.Instance;
			if (!rm) return;
			if (mpb == null) {
				mpb = new MaterialPropertyBlock();
			}
			bool live = rm.round.active;
			string liveMap = rm.round.map;
			bool voting = PhotonNetwork.InRoom && GrahamVRBtmRoundProps.VoteOpenedAt() > 0 && !live;
			if (!voting) {
				enabledMaps.Clear();
				foreach (var entry in rm.maps) {
					if (entry != null && entry.enabled) {
						enabledMaps.Add(entry.id);
					}
				}
				bool same = allMaps != null && enabledMaps.Count == allMaps.Length;
				for (int i = 0; same && i < allMaps.Length; i++) {
					same = allMaps[i] == enabledMaps[i];
				}
				if (!same) {
					allMaps = enabledMaps.ToArray();
				}
				shown = allMaps;
			} else {
				shown = GrahamVRBtmRoundProps.VoteMaps();
				var head = GrahamVRLocalPlayer.Head;
				if (head) {
					for (int i = 0; i < pads.Length && i < shown.Length; i++) {
						var pad = pads[i];
						if (!pad.root) continue;
						var a = head.position;
						var b = pad.root.transform.position;
						if (!(Mathf.Sqrt((a.x - b.x) * (a.x - b.x) + (a.z - b.z) * (a.z - b.z)) < pad.radius)) continue;
						if (GrahamVRBtmRoundProps.VoteOf(PhotonNetwork.LocalPlayer) == shown[i]) continue;
						if (sentVote == shown[i] && !(Time.unscaledTime > sentAt + 2f)) continue;
						GrahamVRBtmRoundProps.Vote(shown[i]);
						sentVote = shown[i];
						sentAt = Time.unscaledTime;
					}
				}
			}
			string myVote = PhotonNetwork.InRoom ? GrahamVRBtmRoundProps.VoteOf(PhotonNetwork.LocalPlayer) : "";
			int top = 0;
			if (voting) {
				foreach (var id in shown) {
					top = Mathf.Max(top, GrahamVRBtmRoundProps.VotesFor(id));
				}
			}
			holoPhase += Time.deltaTime;
			for (int i = 0; i < pads.Length; i++) {
				var pad = pads[i];
				if (pad == null || !pad.root) continue;
				bool on = i < shown.Length;
				if (pad.root.activeSelf != on) {
					pad.root.SetActive(on);
				}
				if (!on) continue;
				string id = shown[i];
				var map = rm.FindMap(id);
				int votes = voting ? GrahamVRBtmRoundProps.VotesFor(id) : 0;
				if (pad.title) {
					pad.title.text = (map != null ? map.displayName : id).ToUpperInvariant();
				}
				if (pad.sub) {
					if (live) {
						pad.sub.text = liveMap == id ? "ROUND LIVE" : "";
					} else if (voting) {
						pad.sub.text = votes + (votes == 1 ? " VOTE" : " VOTES");
					} else {
						pad.sub.text = "STAND HERE TO VOTE";
					}
				}
				Color c;
				if (voting && myVote == id) {
					c = mine;
				} else if ((voting && votes > 0 && votes == top) || (live && liveMap == id)) {
					c = leading;
				} else {
					c = idle;
				}
				Tint(pad.signFrame, c);
				Tint(pad.rim, c);
				if (!pad.holo) continue;
				float pulse = Mathf.Sin(holoPhase * 2.2f + i);
				Tint(pad.holo, new Color((c.r - 1f) * 0.35f + 1f, (c.g - 1f) * 0.35f + 1f, (c.b - 1f) * 0.35f + 1f, (voting ? 0.45f : 0.3f) + pulse * 0.06f));
			}
		}

		private void Tint(Renderer r, Color c)
		{
			// Rebuilt from native code (token 0x06000F49, RVA 0x303785C)
			if (!(bool)r) return;
			r.GetPropertyBlock(mpb);
			mpb.SetColor(GrahamVRBtmVoteBoard.ColorId, c);
			r.SetPropertyBlock(mpb);
		}

		public GrahamVRBtmVoteBoard()
		{
			// Rebuilt from native code (token 0x06000F4A, RVA 0x3037978)
			pads = new Pad[3];
			idle = new Color(0.35f, 0.38f, 0.4f, 1f);
			mine = new Color(0.165f, 0.84f, 0.92f, 1f);
			leading = new Color(1f, 0.85f, 0.2f, 1f);
			shown = new string[0];
			sentVote = "";
			sentAt = -99f;
			enabledMaps = new List<string>();
		}

		static GrahamVRBtmVoteBoard()
		{
			// Rebuilt from native code (token 0x06000F4B, RVA 0x3037AB8)
			GrahamVRBtmVoteBoard.ColorId = Shader.PropertyToID("_Color");
		}
	}
}
