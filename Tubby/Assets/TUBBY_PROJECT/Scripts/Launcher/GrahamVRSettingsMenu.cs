using System;
using System.Collections;
using System.Collections.Generic;
using Oculus.Platform;
using Oculus.Platform.Models;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace GrahamVR.Networking
{
	public class GrahamVRSettingsMenu : MonoBehaviour
	{
		[Serializable]
		public class Row
		{
			public string Key;

			public TMP_Text Value;

			public GrahamVRPokeButton Prev;

			public GrahamVRPokeButton Next;
		}

		[Header("Profile")]
		public RawImage Avatar;

		public TMP_Text NameText;

		public TMP_Text MetaIdText;

		public TMP_Text OrgIdText;

		public TMP_Text OrganizationText;

		public TMP_Text PlayFabText;

		public TMP_Text VersionText;

		public TMP_Text DeviceText;

		public List<Row> Rows;

		private bool profileAsked;

		private void Start()
		{
			// Rebuilt from native code (token 0x06000C3C, RVA 0x2FDC600)
			foreach (Row row in Rows) {
				if ((bool)row.Prev) {
					row.Prev.OnPressed.AddListener(() => GrahamVRSettingsMenu.Step(row.Key, -1));
				}
				if (!(bool)row.Next) {
					continue;
				}
				row.Next.OnPressed.AddListener(() => GrahamVRSettingsMenu.Step(row.Key, 1));
			}
			GrahamVRSettingsData.Changed += Refresh;
			GrahamVRPlayFab.Changed += Refresh;
			Refresh();
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000C3D, RVA 0x2FDD02C)
			GrahamVRSettingsData.Changed -= Refresh;
			GrahamVRPlayFab.Changed -= Refresh;
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000C3E, RVA 0x2FDD120)
			if (!profileAsked) {
				StartCoroutine(AskProfile());
			}
		}

		private IEnumerator AskProfile()
		{
			// Rebuilt from native code (token 0x06000C3F, RVA 0x2FDD14C)
			profileAsked = true;
			GrahamVRMetaAuth auth = GrahamVRMetaAuth.Instance;
			float wait = 0f;
			while (auth != null && !auth.IsAuthComplete && wait < 10f)
			{
				wait += Time.deltaTime;
				yield return null;
			}
			Refresh();
			if (!Core.IsInitialized())
			{
				yield break;
			}
			try
			{
				Users.GetLoggedInUser().OnComplete(msg =>
				{
					if (msg.IsError)
					{
						return;
					}
					User user = msg.Data;
					if (user == null)
					{
						return;
					}
					if ((bool)NameText)
					{
						NameText.text = string.IsNullOrEmpty(user.DisplayName) ? user.OculusID : user.DisplayName;
					}
					if ((bool)MetaIdText)
					{
						MetaIdText.text = user.ID.ToString();
					}
					ManagedInfo managed = user.ManagedInfoOptional;
					if ((bool)OrganizationText)
					{
						OrganizationText.text = managed == null || string.IsNullOrEmpty(managed.OrganizationName) ? "None (personal account)" : managed.OrganizationName;
					}
					string url = string.IsNullOrEmpty(user.ImageURL) ? user.SmallImageUrl : user.ImageURL;
					if (!string.IsNullOrEmpty(url) && (bool)Avatar)
					{
						StartCoroutine(LoadAvatar(url));
					}
					Users.GetOrgScopedID(user.ID).OnComplete(o =>
					{
						if (o.IsError || o.Data == null || !(bool)OrgIdText)
						{
							return;
						}
						OrgIdText.text = o.Data.ID.ToString();
					});
				});
			}
			catch (Exception e)
			{
				Debug.LogWarning("[Settings] Meta profile: " + e.Message);
			}
		}

		private IEnumerator LoadAvatar(string url)
		{
			// Rebuilt from native code (token 0x06000C40, RVA 0x2FDD1E0)
			// Iterator rebuilt from _LoadAvatar_d__15.MoveNext.
			using (var req = UnityWebRequestTexture.GetTexture(url)) {
				yield return req.SendWebRequest();
				if (!(req.result != UnityWebRequest.Result.Success)) {
					if ((bool)this.Avatar) {
						this.Avatar.texture = DownloadHandlerTexture.GetContent(req);
						this.Avatar.color = new Color(1f, 1f, 1f, 1f);
					}
				}
			}
		}

		private void Refresh()
		{
			// Rebuilt from native code (token 0x06000C41, RVA 0x2FDCA04)
			GrahamVRMetaAuth auth = GrahamVRMetaAuth.Instance;
			if ((bool)NameText && (NameText.text == "" || NameText.text == "-"))
			{
				NameText.text = auth != null && !string.IsNullOrEmpty(auth.MetaUserName) ? auth.MetaUserName : PlayerPrefs.GetString("Username", "Player");
			}
			if ((bool)MetaIdText && (MetaIdText.text == "" || MetaIdText.text == "-"))
			{
				MetaIdText.text = auth != null && !string.IsNullOrEmpty(auth.MetaUserId) ? auth.MetaUserId : "Not signed in";
			}
			if ((bool)PlayFabText)
			{
				PlayFabText.text = !string.IsNullOrEmpty(GrahamVRPlayFab.PlayFabId) ? GrahamVRPlayFab.PlayFabId : GrahamVRPlayFab.Status;
			}
			if ((bool)VersionText)
			{
				VersionText.text = "v" + UnityEngine.Application.version;
			}
			if ((bool)DeviceText)
			{
				DeviceText.text = SystemInfo.deviceModel;
			}
			foreach (Row row in Rows)
			{
				if ((bool)row.Value)
				{
					row.Value.text = ValueOf(row.Key);
				}
			}
		}

		public static string ValueOf(string key)
		{
			// Rebuilt from native code (token 0x06000C42, RVA 0x2FDD290)
			string text = default;
			string num = default;
			int graphics2 = default;
			string[] graphicsNames = default;
			string text2 = default;
			string text3 = default;
			int snapAngle = default;
			switch (key) {
				case "fps":
					if (!GrahamVRSettingsData.ShowFps) {
						text2 = "Off";
						text3 = text2;
						return text3;
					}
					break;
				case "graphics":
					graphics2 = GrahamVRSettingsData.Graphics;
					graphicsNames = GrahamVRSettingsData.GraphicsNames;
					text3 = graphicsNames[(int)graphics2];
					return text3;
				case "haptics":
					if (!GrahamVRSettingsData.Haptics) {
						text2 = "Off";
						text3 = text2;
						return text3;
					}
					break;
				default:
					switch (key) {
						case "snap":
							snapAngle = GrahamVRSettingsData.SnapAngle;
							text = snapAngle.ToString();
							num = "°";
							break;
						case "turn":
							text3 = ((GrahamVRSettingsData.TurnMode)GrahamVRSettingsData.Turn).ToString();
							return text3;
						case "turnspeed":
							graphics2 = GrahamVRSettingsData.TurnSpeedIndex;
							graphicsNames = GrahamVRSettingsData.TurnSpeedNames;
							text3 = graphicsNames[(int)graphics2];
							return text3;
						case "volume":
							snapAngle = GrahamVRSettingsData.Volume * 10;
							text = snapAngle.ToString();
							num = "%";
							break;
						default:
							text2 = "";
							text3 = text2;
							return text3;
					}
					var text4 = text + num;
					text3 = text4;
					return text3;
			}
			text2 = "On";
			text3 = text2;
			return text3;
		}

		private static int Wrap(int v, int n)
		{
			// Rebuilt from native code (token 0x06000C43, RVA 0x2FDD674)
			return (v % n + n) % n;
		}

		public static void Step(string key, int d)
		{
			// Rebuilt from native code (token 0x06000C44, RVA 0x2FDD68C)
			switch (key)
			{
				case "graphics":
					GrahamVRSettingsData.Graphics = Wrap(GrahamVRSettingsData.Graphics + d, GrahamVRSettingsData.GraphicsCount);
					break;
				case "turn":
					GrahamVRSettingsData.Turn = (GrahamVRSettingsData.TurnMode)Wrap((int)GrahamVRSettingsData.Turn + d, 3);
					break;
				case "snap":
					GrahamVRSettingsData.SnapIndex = Wrap(GrahamVRSettingsData.SnapIndex + d, GrahamVRSettingsData.SnapAngles.Length);
					break;
				case "turnspeed":
					GrahamVRSettingsData.TurnSpeedIndex = Wrap(GrahamVRSettingsData.TurnSpeedIndex + d, GrahamVRSettingsData.TurnSpeeds.Length);
					break;
				case "volume":
					GrahamVRSettingsData.Volume = Math.Max(Math.Min(GrahamVRSettingsData.Volume + d, 10), 0);
					break;
				case "haptics":
					GrahamVRSettingsData.Haptics = !GrahamVRSettingsData.Haptics;
					break;
				case "fps":
					GrahamVRSettingsData.ShowFps = !GrahamVRSettingsData.ShowFps;
					break;
			}
		}

		public GrahamVRSettingsMenu()
		{
			// Rebuilt from native code (token 0x06000C45, RVA 0x2FDDA64)
			Rows = new List<Row>();
		}
	}
}
