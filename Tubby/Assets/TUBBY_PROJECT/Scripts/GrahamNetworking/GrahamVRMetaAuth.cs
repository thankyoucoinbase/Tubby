using System;
using System.Collections;
using Oculus.Platform;
using Oculus.Platform.Models;
using UnityEngine;

namespace GrahamVR.Networking
{
	public class GrahamVRMetaAuth : MonoBehaviour
	{
		public string MetaAppId;

		public bool UseMetaNameIfUnset;

		public static GrahamVRMetaAuth Instance { get; private set; }

		public string MetaUserId { get; private set; }

		public string MetaUserName { get; private set; }

		public string MetaDisplayName { get; private set; }

		public string MetaImageUrl { get; private set; }

		public string MetaSmallImageUrl { get; private set; }

		public string AttestationToken { get; private set; }

		public bool IsAuthComplete { get; private set; }

		public event Action OnAuthComplete;

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600095C, RVA 0x2FA8BC0)
			if (GrahamVRMetaAuth.Instance != null) {
				if (GrahamVRMetaAuth.Instance != this) {
					Destroy(this); return;
				}
			}
			if ((GetComponents<Component>().Length > 2) || this.transform.childCount != 0) {
				var gameObject = new GameObject("Graham Meta Login").AddComponent<GrahamVRMetaAuth>();
				gameObject.MetaAppId = MetaAppId;
				gameObject.UseMetaNameIfUnset = UseMetaNameIfUnset;
				Destroy(this); return;
			}
			GrahamVRMetaAuth.Instance = this;
			this.transform.SetParent(null, true);
			UnityEngine.Object.DontDestroyOnLoad(this.gameObject);
		}

		private IEnumerator Start()
		{
			// Rebuilt from native code (token 0x0600095D, RVA 0x2FA8E40)
			yield return null;
			StartMetaLogin();
		}

		public void StartMetaLogin()
		{
			// Rebuilt from native code (token 0x0600095E, RVA 0x2FA8ED4)
			string message = default;
			if (!String.IsNullOrEmpty(MetaAppId)) {
				try {
					Core.AsyncInitialize(MetaAppId, null).OnComplete(new Oculus.Platform.Message<PlatformInitialize>.Callback(OnInit));
					return;
				} catch (Exception exception) {
					message = exception.Message;
					Fail(message); return;
				}
			}
			message = "no Meta App ID set on GrahamMetaAuth";
			Fail(message);
		}

		private void OnInit(Message msg)
		{
			// Rebuilt from native code (token 0x0600095F, RVA 0x2FA9154)
			if (!msg.IsError) {
				var loggedInUser = Users.GetLoggedInUser();
				var callback = new Oculus.Platform.Message<User>.Callback(OnUser);
				loggedInUser.OnComplete(callback); return;
			}
			Fail(msg.GetError().Message);
		}

		private void OnUser(Message<User> msg)
		{
			// Rebuilt from native code (token 0x06000960, RVA 0x2FA9240)
			if (msg.IsError) {
				Fail(msg.GetError().Message);
				return;
			}
			string id = msg.Data.ID.ToString();
			if (String.IsNullOrEmpty(id) || id == "0") {
				Fail("no logged in user");
				return;
			}
			MetaUserId = id;
			MetaUserName = msg.Data.OculusID;
			MetaDisplayName = !String.IsNullOrEmpty(msg.Data.DisplayName) ? msg.Data.DisplayName : msg.Data.OculusID;
			MetaImageUrl = msg.Data.ImageURL;
			MetaSmallImageUrl = msg.Data.SmallImageUrl;
			Debug.Log("[Graham Networking] Meta login OK.");
			Complete(id);
			RequestAttestationToken();
		}

		private void RequestAttestationToken()
		{
			// Rebuilt from native code (token 0x06000961, RVA 0x2FA9538)
			var array = new byte[16];
			using (var randomNumberGenerator2 = System.Security.Cryptography.RandomNumberGenerator.Create()) {
				randomNumberGenerator2.GetBytes(array);
			}
			var request = DeviceApplicationIntegrity.GetIntegrityToken(Convert.ToBase64String(array).Replace('+', '-').Replace('/', '_')).OnComplete(m => {
				if (!m.IsError) {
					AttestationToken = m.Data;
					return;
				}
				Debug.LogWarning("[Graham Networking] Attestation failed: " + m.GetError().Message);
			});
		}

		public void GetUserProof(Action<string> done)
		{
			// Rebuilt from native code (token 0x06000962, RVA 0x2FA9768)
			if (!Core.IsInitialized() || String.IsNullOrEmpty(MetaUserId)) {
				done?.Invoke(null);
				return;
			}
			Users.GetUserProof().OnComplete(m => {
				if (m.IsError) {
					Debug.LogWarning("[Graham Networking] User proof failed: " + m.GetError().Message);
					done?.Invoke(null);
					return;
				}
				done?.Invoke(m.Data.Value);
			});
		}

		private void Fail(string why)
		{
			// Rebuilt from native code (token 0x06000963, RVA 0x2FA9080)
			if (!IsAuthComplete) {
				Debug.LogWarning("[Graham Networking] Meta login failed (" + why + ").");
				IsAuthComplete = true;
				if ((object)OnAuthComplete == null) {
					return;
				}
				OnAuthComplete.Invoke();
			}
		}

		private void Complete(string userId)
		{
			// Rebuilt from native code (token 0x06000964, RVA 0x2FA9428)
			if (!IsAuthComplete) {
				IsAuthComplete = true;
				if (UseMetaNameIfUnset) {
					if (!String.IsNullOrEmpty(MetaUserName)) {
						if (PlayerPrefs.GetString("Username").StartsWith("TUBBY")) {
							PlayerPrefs.SetString("Username", MetaUserName.ToUpperInvariant());
						}
					}
				}
				OnAuthComplete?.Invoke();
				GrahamVRNetworkManager.SyncLocalName();
			}
		}

		public GrahamVRMetaAuth()
		{
			// Rebuilt from native code (token 0x06000965, RVA 0x2FA9910)
			MetaAppId = "";
			UseMetaNameIfUnset = true;
		}
	}
}
