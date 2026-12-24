using System;
using System.Collections;
using System.Collections.Generic;
using GrahamVR.Company;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace GrahamVR.Networking
{
	public class GrahamVRLoadingAccount : MonoBehaviour
	{
		public RawImage Avatar;

		public TMP_Text NameText;

		public TMP_Text PlayFabText;

		public TMP_Text MetaIdText;

		public TMP_Text GoldText;

		public TMP_Text ScrapText;

		public TMP_Text OwnedText;

		public Image ColourPreview;

		public List<GrahamVRPokeButton> Swatches;

		public List<Color> Colours;

		public GrahamVRPokeButton RandomButton;

		public GrahamVRWardrobeCatalog Catalog;

		private bool avatarAsked;

		private float nextRefresh;

		private void Start()
		{
			// Rebuilt from native code (token 0x06000BE5, RVA 0x2FD7478)
			for (int local2 = 0; (local2 < Swatches.Count) && local2 < Colours.Count; local2++) {
				Color c = default;
				var color = Colours[local2];
				c = color;
				if ((bool)Swatches[local2]) {
					Swatches[local2].OnPressed.AddListener(() => GrahamVRLoadingAccount.SetColour(c));
				}
			}
			if ((bool)RandomButton) {
				var onPressed = RandomButton.OnPressed;
				onPressed.AddListener(() => GrahamVRLoadingAccount.SetColour(Color.HSVToRGB(UnityEngine.Random.value, UnityEngine.Random.Range(0.45f, 0.9f), UnityEngine.Random.Range(0.75f, 1f), true)));
			}
			Refresh();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000BE6, RVA 0x2FD7F58)
			if (!(Time.unscaledTime < nextRefresh)) {
				nextRefresh = Time.unscaledTime + 0.5f;
				Refresh();
			}
		}

		private static Color CurrentColour()
		{
			// Rebuilt from native code (token 0x06000BE7, RVA 0x2FD7F9C)
			float g = 0f;
			float b = 0f;
			float a = 0f;
			float r = 0f;
			var manager = GrahamVRNetworkManager.Manager;
			if (manager == null) {
				var string2 = PlayerPrefs.GetString("Colour");
				if (!String.IsNullOrEmpty(string2)) {
					try {
						var color = JsonUtility.FromJson<Color>(string2);
						g = color.g;
						b = color.b;
						a = color.a;
						r = color.r;
						return new Color(r, g, b, a);
					} catch {
						g = 1f;
						b = 1f;
						a = 1f;
						r = 1f;
						return new Color(r, g, b, a);
					}
				}
				g = 1f;
				b = 1f;
				a = 1f;
				r = 1f;
				return new Color(r, g, b, a);
			}
			g = manager.Colour.g;
			b = manager.Colour.b;
			a = manager.Colour.a;
			r = manager.Colour.r;
			return new Color(r, g, b, a);
		}

		private static void SetColour(Color c)
		{
			// Rebuilt from native code (token 0x06000BE8, RVA 0x2FD8158)
			if (GrahamVRNetworkManager.Manager == null) {
				PlayerPrefs.SetString("Colour", JsonUtility.ToJson((object)c));
				PlayerPrefs.Save();
				return;
			}
			GrahamVRNetworkManager.SetColour(c);
		}

		private void Refresh()
		{
			// Rebuilt from native code (token 0x06000BE9, RVA 0x2FD7724)
			GrahamVRMetaAuth auth = GrahamVRMetaAuth.Instance;
			string name;
			if (auth != null && !String.IsNullOrEmpty(auth.MetaDisplayName)) {
				name = auth.MetaDisplayName;
			} else if (auth != null && !String.IsNullOrEmpty(auth.MetaUserName)) {
				name = auth.MetaUserName;
			} else {
				name = PlayerPrefs.GetString("Username", "Player");
			}
			if ((bool)NameText) {
				NameText.text = name;
			}
			if ((bool)MetaIdText) {
				MetaIdText.text = auth == null || String.IsNullOrEmpty(auth.MetaUserId) ? "Not signed in" : auth.MetaUserId;
			}
			if ((bool)PlayFabText) {
				PlayFabText.text = !String.IsNullOrEmpty(GrahamVRPlayFab.PlayFabId) ? GrahamVRPlayFab.PlayFabId : GrahamVRPlayFab.Status;
			}
			if ((bool)GoldText) {
				GoldText.text = GrahamVRPlayFab.LoggedIn ? GrahamVRPlayFab.Gold.ToString() : "-";
			}
			if ((bool)ScrapText) {
				ScrapText.text = GrahamVRPlayFab.LoggedIn ? GrahamVRPlayFab.Scrap.ToString() : "-";
			}
			if ((bool)OwnedText && Catalog != null) {
				int owned = 0;
				foreach (GrahamVRWardrobeCatalog.Item item in Catalog.items) {
					if (item != null && GrahamVRWardrobeCatalog.Owns(item)) {
						owned++;
					}
				}
				OwnedText.text = owned.ToString() + " / " + Catalog.items.Count.ToString();
			}
			if ((bool)ColourPreview) {
				ColourPreview.color = CurrentColour();
			}
			if (avatarAsked || !(bool)Avatar || auth == null) return;
			string url = String.IsNullOrEmpty(auth.MetaImageUrl) ? auth.MetaSmallImageUrl : auth.MetaImageUrl;
			if (String.IsNullOrEmpty(url)) return;
			avatarAsked = true;
			StartCoroutine(LoadAvatar(url));
		}

		private IEnumerator LoadAvatar(string url)
		{
			// Rebuilt from native code (token 0x06000BEA, RVA 0x2FD82E4; MoveNext 0x2FD8628)
			using (UnityWebRequest req = UnityWebRequestTexture.GetTexture(url)) {
				yield return req.SendWebRequest();
				if (req.result == UnityWebRequest.Result.Success && (bool)Avatar) {
					Avatar.texture = DownloadHandlerTexture.GetContent(req);
					Avatar.color = new Color(1f, 1f, 1f, 1f);
				}
			}
		}

		public GrahamVRLoadingAccount()
		{
			// Rebuilt from native code (token 0x06000BEB, RVA 0x2FD8374)
			Swatches = new List<GrahamVRPokeButton>();
			Colours = new List<Color>();
		}
	}
}
