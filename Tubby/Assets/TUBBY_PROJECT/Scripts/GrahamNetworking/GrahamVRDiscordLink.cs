using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

namespace GrahamVR.Networking
{
	public class GrahamVRDiscordLink : MonoBehaviour
	{
		[Serializable]
		private class Stats
		{
			public bool ok;

			public int online;

			public int members;
		}

		[Serializable]
		private class Body
		{
			public string ticket;
		}

		[Serializable]
		private class Reply
		{
			public bool ok;

			public bool linked;

			public bool member;

			public bool booster;

			public string code;
		}

		public string workerUrl;

		public TMP_Text codeText;

		public float refreshSeconds;

		public TMP_Text statsText;

		public float statsSeconds;

		private int lastOnline;

		private int lastMembers;

		private static bool syncedThisSession;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060008DD, RVA 0x2FA1020)
			if (!(bool)statsText) return;
			StartCoroutine(StatsLoop());
		}

		private IEnumerator StatsLoop()
		{
			// Rebuilt from native code (token 0x060008DE, RVA 0x2FA10A4; MoveNext 0x2FA1D84)
			WaitForSecondsRealtime wait = new WaitForSecondsRealtime(statsSeconds);
			while (true) {
				using (UnityWebRequest req = UnityWebRequest.Get(workerUrl.TrimEnd('/') + "/stats")) {
					req.timeout = 10;
					yield return req.SendWebRequest();
					if (req.result == UnityWebRequest.Result.Success) {
						Stats stats;
						try {
							stats = JsonUtility.FromJson<Stats>(req.downloadHandler.text);
						} catch {
							stats = null;
						}
						if (stats != null && stats.ok && (stats.online != lastOnline || stats.members != lastMembers)) {
							lastOnline = stats.online;
							lastMembers = stats.members;
							statsText.text = "<color=#43B581>●</color> " + stats.online.ToString("N0") + " online    " + stats.members.ToString("N0") + " members";
						}
					}
				}
				yield return wait;
			}
		}

		private IEnumerator Start()
		{
			// Rebuilt from native code (token 0x060008DF, RVA 0x2FA1138; MoveNext 0x2FA1A78)
			while (GrahamVRSecureLogin.Instance == null || !GrahamVRSecureLogin.Instance.Finished) {
				yield return new WaitForSeconds(1f);
			}
			if (!syncedThisSession) {
				syncedThisSession = true;
				yield return Post("/sync", null);
			}
			while (true) {
				yield return Post("/code", ShowCode);
				yield return new WaitForSeconds(refreshSeconds);
			}
		}

		private void ShowCode(Reply r)
		{
			// Rebuilt from native code (token 0x060008E0, RVA 0x2FA11CC)
			if (!(bool)codeText) return;
			if (r == null || !r.ok) {
				codeText.text = "Link Code: <color=#FFE24A>offline</color>";
			} else {
				codeText.text = (r.linked ? "Linked  <color=#7CFF7C>✓</color>   Code: <color=#FFE24A>" : "Link Code: <color=#FFE24A>") + r.code + "</color>";
			}
		}

		private IEnumerator Post(string path, Action<Reply> done)
		{
			// Rebuilt from native code (token 0x060008E1, RVA 0x2FA1304; MoveNext 0x2FA146C)
			string ticket = PlayFab.PlayFabSettings.staticPlayer.ClientSessionTicket;
			if (String.IsNullOrEmpty(ticket)) {
				done?.Invoke(null);
				yield break;
			}
			byte[] body = Encoding.UTF8.GetBytes(JsonUtility.ToJson(new Body { ticket = ticket }));
			using (UnityWebRequest req = new UnityWebRequest(workerUrl.TrimEnd('/') + path, "POST")) {
				req.uploadHandler = new UploadHandlerRaw(body);
				req.downloadHandler = new DownloadHandlerBuffer();
				req.SetRequestHeader("Content-Type", "application/json");
				req.timeout = 15;
				yield return req.SendWebRequest();
				Reply reply;
				if (req.result != UnityWebRequest.Result.Success) {
					reply = null;
				} else {
					try {
						reply = JsonUtility.FromJson<Reply>(req.downloadHandler.text);
					} catch {
						reply = null;
					}
				}
				done?.Invoke(reply);
			}
		}

		public GrahamVRDiscordLink()
		{
			// Rebuilt from native code (token 0x060008E2, RVA 0x2FA13C8)
			workerUrl = "https://tubby-discord.YOUR-NAME.workers.dev";
			refreshSeconds = 300f;
			statsSeconds = 60f;
			lastOnline = -1; lastMembers = -1;
		}
	}
}
