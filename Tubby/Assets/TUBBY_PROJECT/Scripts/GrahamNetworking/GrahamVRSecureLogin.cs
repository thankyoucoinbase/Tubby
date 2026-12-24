using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Oculus.Platform;
using Photon.Pun;
using Photon.Realtime;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;
using UnityEngine.Networking;

namespace GrahamVR.Networking
{
	public class GrahamVRSecureLogin : MonoBehaviour
	{
		public enum Step
		{
			Backend = 0,
			Meta = 1,
			Integrity = 2,
			Token = 3,
			PlayFab = 4,
			BanCheck = 5,
			Done = 6
		}

		public enum State
		{
			Waiting = 0,
			Working = 1,
			Done = 2,
			Failed = 3
		}

		[Serializable]
		private class ChallengeReply
		{
			public string challenge;
		}

		[Serializable]
		private class LoginBody
		{
			public int v;

			public int checks;

			public string os;

			public string challenge;

			public string metaUserId;

			public string userProof;

			public string attestation;
		}

		[Serializable]
		private class DevLoginBody
		{
			public string devKey;

			public string name;
		}

		[Serializable]
		private class LoginReply
		{
			public bool ok;

			public string playFab;

			public string step;

			public string code;

			public string error;
		}

		private GrahamVRSecureLoginSettings settings;

		private string challenge;

		private string playFabJson;

		private string sessionTicket;

		private bool watching;

		private const float RetrySeconds = 6f;

		public static GrahamVRSecureLogin Instance { get; private set; }

		public Step Current { get; private set; }

		public string Error { get; private set; }

		public bool Finished
		{
			get
			{
				// Rebuilt from native code (token 0x06000B1B, RVA 0x2FC68AC)
				return Current == Step.Done;
			}
		}

		public string PhotonRefusal { get; private set; }

		private bool NewLogin
		{
			get
			{
				// Rebuilt from native code (token 0x06000B28, RVA 0x2FC7238)
				return !String.IsNullOrEmpty(settings.ApiPath);
			}
		}

		public static event Action Changed;

		public State StateOf(Step s)
		{
			// Rebuilt from native code (token 0x06000B1C, RVA 0x2FC68BC)
			if (Current > s)
			{
				return State.Done;
			}
			if (Current < s)
			{
				return State.Waiting;
			}
			return Error != null ? State.Failed : State.Working;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Boot()
		{
			// Rebuilt from native code (token 0x06000B1D, RVA 0x2FC68F0)
			if (GrahamVRSecureLogin.Instance == null) {
				var gameObject = new GameObject("[Graham Secure Login]");
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				GrahamVRSecureLogin.Instance = gameObject.AddComponent<GrahamVRSecureLogin>();
			}
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x06000B1E, RVA 0x2FC6A50)
			settings = UnityEngine.Resources.Load<GrahamVRSecureLoginSettings>("SecureLogin");
			StartCoroutine(Run());
		}

		private void Set(Step s, string error = null)
		{
			// Rebuilt from native code (token 0x06000B1F, RVA 0x2FC6B48)
			Error = error;
			Current = s;
			GrahamVRSecureLogin.Changed?.Invoke();
		}

		private IEnumerator Fail(string code, string detail = null)
		{
			// Rebuilt from native code (token 0x06000B20, RVA 0x2FC6BD8)
			// Iterator rebuilt from _Fail_d__29.MoveNext.
			string text = default;
			if (!UnityEngine.Debug.isDebugBuild) {
				text = "[Secure Login] " + code;
			} else {
				text = String.Format("[Secure Login] {0} failed: {1} {2}", this.Current, code, detail);
			}
			UnityEngine.Debug.LogWarning(text);
			this.Error = "Error " + code;
			GrahamVRSecureLogin.Changed?.Invoke();
			yield return new WaitForSecondsRealtime(6f);
			this.StartCoroutine(this.Run());
		}

		private IEnumerator Run()
		{
			// Rebuilt from native code (token 0x06000B21, RVA 0x2FC6ADC)
			if (settings == null || string.IsNullOrEmpty(settings.WorkerUrl))
			{
				Set(Step.Backend);
				yield return Fail("C-10", "no SecureLogin settings");
				yield break;
			}
			Set(Step.Backend);
			using (UnityWebRequest web = UnityWebRequest.Get(Url("c", "/challenge")))
			{
				web.timeout = 10;
				yield return web.SendWebRequest();
				if (web.result != UnityWebRequest.Result.Success)
				{
					yield return Fail("C-11", web.error);
					yield break;
				}
				challenge = Parse<ChallengeReply>(web.downloadHandler.text)?.challenge;
				if (string.IsNullOrEmpty(challenge))
				{
					yield return Fail("C-40", "no challenge");
					yield break;
				}
			}
			Set(Step.Meta);
			GrahamVRMetaAuth meta = GrahamVRMetaAuth.Instance;
			float wait = 0f;
			while (meta == null || !meta.IsAuthComplete)
			{
				yield return null;
				meta = GrahamVRMetaAuth.Instance;
				wait += Time.unscaledDeltaTime;
				if (wait > 30f)
				{
					break;
				}
			}
			if (meta == null || string.IsNullOrEmpty(meta.MetaUserId))
			{
				yield return Fail("C-20", "no Meta user");
				yield break;
			}
			Task<int> scan = GrahamVRDeviceChecks.Scan();
			while (!scan.IsCompleted)
			{
				yield return null;
			}
			int checks = scan.IsFaulted ? 0 : scan.Result;
			string os = GrahamVRDeviceChecks.OsPatch();
			string nonceSource = NewLogin ? challenge + "|" + meta.MetaUserId + "|" + checks + "|" + os : challenge;
			string proof = null;
			string attestation = null;
			string attErr = null;
			bool proofDone = false;
			bool attDone = false;
			meta.GetUserProof(p =>
			{
				proof = p;
				proofDone = true;
			});
			DeviceApplicationIntegrity.GetIntegrityToken(NonceFor(nonceSource)).OnComplete(m =>
			{
				if (m.IsError)
				{
					attErr = m.GetError().Message;
				}
				else
				{
					attestation = m.Data;
				}
				attDone = true;
			});
			while (!proofDone)
			{
				yield return null;
			}
			if (string.IsNullOrEmpty(proof))
			{
				yield return Fail("C-21", "no user proof");
				yield break;
			}
			Set(Step.Integrity);
			while (!attDone)
			{
				yield return null;
			}
			if (attestation == null)
			{
				yield return Fail("C-30", MetaErrorText(attErr));
				yield break;
			}
			Set(Step.Token);
			LoginBody body = new LoginBody
			{
				v = NewLogin ? 2 : 1,
				checks = checks,
				os = os,
				challenge = challenge,
				metaUserId = meta.MetaUserId,
				userProof = proof,
				attestation = attestation
			};
			yield return Post(Url("l", "/login"), JsonUtility.ToJson(body));
			if (playFabJson == null)
			{
				yield break;
			}
			Set(Step.PlayFab);
			LoginResult login;
			try
			{
				login = PluginManager.GetPlugin<ISerializerPlugin>(PluginContract.PlayFab_Serializer).DeserializeObject<LoginResult>(playFabJson);
			}
			catch (Exception e)
			{
				Debug.LogWarning("[Secure Login] " + e.Message);
				login = null;
			}
			if (login == null || string.IsNullOrEmpty(login.SessionTicket))
			{
				yield return Fail("C-41", "no session");
				yield break;
			}
			PlayFabSettings.staticPlayer.ClientSessionTicket = login.SessionTicket;
			PlayFabSettings.staticPlayer.PlayFabId = login.PlayFabId;
			if (login.EntityToken != null)
			{
				PlayFabSettings.staticPlayer.EntityToken = login.EntityToken.EntityToken;
				PlayFabSettings.staticPlayer.EntityId = login.EntityToken.Entity?.Id;
				PlayFabSettings.staticPlayer.EntityType = login.EntityToken.Entity?.Type;
			}
			sessionTicket = login.SessionTicket;
			Set(Step.BanCheck);
			GrahamVRPlayFab.Instance?.OnSignedIn(login);
			AuthenticationValues auth = new AuthenticationValues();
			auth.AuthType = CustomAuthenticationType.Custom;
			auth.AddAuthParameter("ticket", sessionTicket);
			auth.AddAuthParameter("playFabId", login.PlayFabId);
			PhotonNetwork.AuthValues = auth;
			Set(Step.Done);
			if (!watching)
			{
				watching = true;
				StartCoroutine(GrahamVRDeviceChecks.Watch());
			}
			GrahamVRNetworkManager manager = GrahamVRNetworkManager.Instance;
			if (manager != null && manager.ConnectOnStart)
			{
				GrahamVRNetworkManager.Connect();
			}
		}

		public void OnPhotonAuthFailed(string why)
		{
			// Rebuilt from native code (token 0x06000B24, RVA 0x2FC6CD4)
			PhotonRefusal = (String.IsNullOrEmpty(why) ? "Error T-501" : why);
			UnityEngine.Debug.LogWarning("[Secure Login] Photon refused: " + PhotonRefusal);
		}

		private IEnumerator Post(string url, string body)
		{
			// Rebuilt from native code (token 0x06000B25, RVA 0x2FC6DA4)
			playFabJson = null;
			using (UnityWebRequest web = new UnityWebRequest(url, "POST"))
			{
				web.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
				web.downloadHandler = new DownloadHandlerBuffer();
				web.SetRequestHeader("Content-Type", "application/json");
				web.timeout = 20;
				yield return web.SendWebRequest();
				LoginReply reply = Parse<LoginReply>(web.downloadHandler.text) ?? new LoginReply();
				if (reply.ok && !string.IsNullOrEmpty(reply.playFab))
				{
					playFabJson = reply.playFab;
					yield break;
				}
				if (reply.step == "attestation")
				{
					Current = Step.Integrity;
				}
				else if (reply.step == "meta")
				{
					Current = Step.Meta;
				}
				else if (reply.step == "playfab")
				{
					Current = Step.PlayFab;
				}
				else if (reply.step == "ban")
				{
					Set(Step.BanCheck, string.IsNullOrEmpty(reply.error) ? "This account is banned" : reply.error);
					yield break;
				}
				yield return Fail(string.IsNullOrEmpty(reply.code) ? "C-40" : reply.code, reply.error ?? web.error);
			}
		}

		private static string NonceFor(string challenge)
		{
			// Rebuilt from native code (token 0x06000B26, RVA 0x2FC6E68)
			string text;
			using (var shA2562 = System.Security.Cryptography.SHA256.Create()) {
				text = Convert.ToBase64String(shA2562.ComputeHash(System.Text.Encoding.UTF8.GetBytes(challenge))).Replace('+', '-').Replace('/', '_');
			}
			return text;
		}

		private static string MetaErrorText(string raw)
		{
			// Rebuilt from native code (token 0x06000B27, RVA 0x2FC7044)
			string text;
			string text2;
			string text3;
			if (!String.IsNullOrEmpty(raw)) {
				var num = raw.IndexOf("\"message\":\"", StringComparison.Ordinal);
				if (num < 0) {
					text = raw;
					return text;
				}
				var num2 = raw.IndexOf('"', num + 11);
				if (!raw.Contains("\"code\":")) {
					text2 = "";
				} else {
					var text4 = raw.Substring(raw.IndexOf("\"code\":", StringComparison.Ordinal) + 7);
					var array = new char[] { ',', '}' };
					text2 = text4.Split(array)[0] + ": ";
				}
				if (num2 <= num + 11) {
					text3 = raw.Substring(num + 11);
					return text2 + text3;
				}
				text3 = raw.Substring(num + 11, num2 - (num + 11));
				return text2 + text3;
			}
			text = "unknown error";
			return text;
		}

		private string Url(string route, string oldPath)
		{
			// Rebuilt from native code (token 0x06000B29, RVA 0x2FC7264)
			string text;
			var text2 = settings.WorkerUrl.TrimEnd('/');
			if (!this.NewLogin) {
				text = oldPath;
			} else {
				text = "/" + settings.ApiPath + "/" + route;
			}
			return text2 + text;
		}

		private static T Parse<T>(string text) where T : class
		{
			// Rebuilt from native code (token 0x06000B2A, RVA 0x3574C28)
			T t = default;
			try {
				t = JsonUtility.FromJson<T>(text);
			} catch {
				t = default;
			}
			return t;
		}
	}
}
