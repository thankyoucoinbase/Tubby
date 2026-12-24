using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR.Networking
{
	public class GrahamVRLauncher : MonoBehaviour
	{
		[Serializable]
		public class UpdateEntry
		{
			public string Tag;

			public string Date;

			public string Title;

			public UpdateEntry()
			{
				// Rebuilt from native code (token 0x06000B95, RVA 0x2FD19FC)
				Tag = "NEWS";
				Date = "26 NOV 2026";
				Title = "TUBBY VR IS HERE";
			}
		}

		private class Card
		{
			public GrahamVRBundleCatalog.Bundle Bundle;

			public RectTransform Rect;

			public TMP_Text Price;

			public GrahamVRPokeButton Buy;

			public Collider BuyCollider;
		}

		[Header("Game")]
		public string GameScene;

		[Header("Boot")]
		public CanvasGroup BootGroup;

		public TMP_Text BootText;

		public Image BootBar;

		public float MinBootSeconds;

		public float MaxWaitForLogin;

		[Header("Main menu panels (fly in, hidden while the shop is open)")]
		public List<CanvasGroup> Panels;

		public List<CanvasGroup> Chrome;

		[Header("Top bar navigation (website style)")]
		public GrahamVRPokeButton NavHome;

		public GrahamVRPokeButton NavPlay;

		public GrahamVRPokeButton NavShop;

		public Graphic NavHomeLine;

		public Graphic NavShopLine;

		[Header("Header / Footer")]
		public TMP_Text Title;

		public RectTransform TitleArt;

		private Vector3? titleArtPos;

		public TMP_Text VersionText;

		public TMP_Text PlayerNameText;

		[Header("Play")]
		public GrahamVRPokeButton PlayButton;

		public TMP_Text StatusText;

		public Image ProgressBar;

		public Renderer Fader;

		[Header("Updates (optional)")]
		public RectTransform UpdatesList;

		public GameObject UpdateTemplate;

		public List<UpdateEntry> Updates;

		[Header("Shop")]
		public GrahamVRBundleCatalog Catalog;

		public GrahamVRPokeButton ShopButton;

		public CanvasGroup ShopView;

		public GrahamVRPokeButton BackButton;

		public RectTransform ShopViewport;

		public RectTransform ShopContent;

		public GameObject CardTemplate;

		public GrahamVRPokeButton ScrollUpButton;

		public GrahamVRPokeButton ScrollDownButton;

		public TMP_Text ShopCount;

		[Header("=(G)= intro (plays before the menu; trigger / A / click skips it)")]
		public bool PlayIntro;

		public CanvasGroup IntroGroup;

		public RectTransform IntroLogo;

		public Image IntroLine;

		public Image IntroLineGlow;

		public Image IntroGlow;

		public Image IntroFull;

		public Image IntroLeft;

		public Image IntroG;

		public Image IntroRight;

		public Image IntroGlitchA;

		public Image IntroGlitchB;

		public AudioSource IntroAudio;

		public AudioClip IntroPowerOnClip;

		public AudioClip IntroFlickerClip;

		public AudioClip IntroSlideClip;

		public AudioClip IntroImpactClip;

		public AudioClip IntroGlitchClip;

		public AudioClip IntroWhooshClip;

		public float IntroImpactLead;

		public float IntroSlideDistance;

		public float IntroLineWidth;

		[Header("Settings page")]
		public GrahamVRPokeButton SettingsButton;

		public CanvasGroup SettingsView;

		public GrahamVRPokeButton SettingsBackButton;

		private bool settingsOpen;

		[Header("Wardrobe + Account pages (open like Settings)")]
		public GrahamVRPokeButton WardrobeButton;

		public CanvasGroup WardrobeView;

		public GrahamVRPokeButton WardrobeBackButton;

		public GrahamVRPokeButton AccountButton;

		public CanvasGroup AccountView;

		public GrahamVRPokeButton AccountBackButton;

		private CanvasGroup openView;

		private readonly List<CanvasGroup> viewStack;

		private readonly Dictionary<CanvasGroup, Vector3> viewScales;

		private Vector3 settingsViewScale;

		public int Columns;

		public Vector2 CardSpacing;

		public float ScrollSpeed;

		private bool loading;

		private bool shopOpen;

		private float scroll;

		private float scrollTarget;

		private float maxScroll;

		private readonly Dictionary<string, string> prices;

		private readonly HashSet<string> ownedSkus;

		private readonly List<Card> cards;

		private float titleGlitchAt;

		private Vector3 titlePos;

		private Vector3 shopViewScale;

		private const float IntroFlickerAt = 0.3f;

		private const float IntroSlideAt = 1.01f;

		private const float IntroImpactAt = 1.41f;

		private const float IntroGlitchAt = 2.35f;

		private const float IntroOutAt = 2.75f;

		private const float IntroEndAt = 3.2f;

		private bool introAtOut;

		private bool introDone;

		private bool skipHeld;

		private static readonly string[] StatusSpinner;

		private string lastStatus;

		private TMP_Text[] playLabels;

		private string[] playTexts;

		private int playWaiting;

		private bool switching;

		private static bool LoginPassed
		{
			get
			{
				// Rebuilt from native code (token 0x06000B70, RVA 0x2FCEF20)
				bool flag;
				if (GrahamVRSecureLogin.Instance == null) {
					flag = false;
				} else {
					flag = GrahamVRSecureLogin.Instance.Current == GrahamVRSecureLogin.Step.Done;
				}
				return flag;
			}
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x06000B5C, RVA 0x2FCB0D8)
			int num = default;
			if (String.IsNullOrEmpty(PlayerPrefs.GetString("Username"))) {
				num = UnityEngine.Random.Range(1000, 0x270F);
				PlayerPrefs.SetString("Username", "TUBBY" + num.ToString());
				PlayerPrefs.Save();
			}
			if ((bool)VersionText) {
				VersionText.text = "v" + UnityEngine.Application.version;
			}
			if ((bool)Title) {
				titlePos = Title.rectTransform.anchoredPosition3D;
			}
			titleGlitchAt = Time.time + 2f;
			if ((bool)PlayButton) {
				PlayButton.OnPressed.AddListener(new UnityEngine.Events.UnityAction(Play));
			}
			if ((bool)ShopButton) {
				GrahamVRLauncher.MakePlaceholder(ShopButton, "COMING SOON");
			}
			if ((bool)BackButton) {
				BackButton.OnPressed.AddListener(new UnityEngine.Events.UnityAction(CloseShop));
			}
			if ((bool)ScrollUpButton) {
				ScrollUpButton.OnPressed.AddListener(() => {
					var num = CardStep();
					scrollTarget = ((scrollTarget - num) < 0 ? 0 : (scrollTarget - num > maxScroll ? maxScroll : scrollTarget - num));
				});
			}
			if ((bool)ScrollDownButton) {
				ScrollDownButton.OnPressed.AddListener(() => {
					var num = CardStep();
					scrollTarget = ((num + scrollTarget) < 0 ? 0 : (num + scrollTarget > maxScroll ? maxScroll : num + scrollTarget));
				});
			}
			if ((bool)NavHome) {
				NavHome.OnPressed.AddListener(new UnityEngine.Events.UnityAction(CloseShop));
			}
			if ((bool)NavPlay) {
				NavPlay.OnPressed.AddListener(() => {
					if (!shopOpen) {
						Play(); return;
					}
					CloseShop();
				});
			}
			if ((bool)NavShop) {
				NavShop.gameObject.SetActive(false);
			}
			if ((bool)ShopView) {
				shopViewScale = ShopView.transform.localScale;
			}
			if ((bool)SettingsButton) {
				SettingsButton.OnPressed.AddListener(new UnityEngine.Events.UnityAction(OpenSettings));
			}
			if ((bool)SettingsBackButton) {
				SettingsBackButton.OnPressed.AddListener(new UnityEngine.Events.UnityAction(CloseSettings));
			}
			if ((bool)WardrobeButton) {
				WardrobeButton.OnPressed.AddListener(() => OpenView(WardrobeView));
			}
			if ((bool)WardrobeBackButton) {
				WardrobeBackButton.OnPressed.AddListener(new UnityEngine.Events.UnityAction(CloseView));
			}
			if ((bool)AccountButton) {
				AccountButton.OnPressed.AddListener(() => OpenView(AccountView));
			}
			if ((bool)AccountBackButton) {
				AccountBackButton.OnPressed.AddListener(new UnityEngine.Events.UnityAction(CloseView));
			}
			var canvasGroupArray = new CanvasGroup[] { SettingsView, WardrobeView, AccountView };
			num = 0;
			if (!(canvasGroupArray.Length < 1)) {
				var local = 0;
				while (true) {
					var canvasGroup = canvasGroupArray[(int)local];
					if ((bool)canvasGroup) {
						viewScales[canvasGroup] = canvasGroup.transform.localScale;
						canvasGroup.alpha = 0;
						canvasGroup.blocksRaycasts = false;
						GrahamVRLauncher.SetButtonsActive(canvasGroup, false);
					}
					var local2 = num + 1;
					num = local2;
					if (local2 < canvasGroupArray.Length) {
						local = local2;
						continue;
					}
					break;
				}
			}
			if ((bool)SettingsView) {
				settingsViewScale = SettingsView.transform.localScale;
			}
			UpdateNav();
			BuildUpdates();
			SetShopVisible(false, true);
			SetFade(1f);
			foreach (var current in Panels) {
				if (!(bool)current) {
					continue;
				}
				current.alpha = 0;
				current.interactable = false;
				GrahamVRLauncher.SetButtonsActive(current, false);
			}
			foreach (var current2 in Chrome) {
				if (!(bool)current2) {
					continue;
				}
				current2.alpha = 0;
				GrahamVRLauncher.SetButtonsActive(current2, false);
			}
			StartCoroutine(Boot());
			var instance = GrahamVRMetaAuth.Instance;
			if (instance == null) return;
			if (!instance.IsAuthComplete) {
				instance.OnAuthComplete += LoadStore;
				return;
			}
			LoadStore();
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000B5D, RVA 0x2FCCC34)
			if (GrahamVRMetaAuth.Instance == null) return;
			GrahamVRMetaAuth.Instance.OnAuthComplete -= LoadStore;
		}

		private IEnumerator Boot()
		{
			// Rebuilt from native code (token 0x06000B5E, RVA 0x2FCC934; MoveNext 0x2FD1BE0)
			if (PlayIntro && IntroGroup != null) {
				StartCoroutine(Fade(1f, 0f, 0.5f));
				yield return new WaitForSeconds(0.25f);
				StartCoroutine(IntroRoutine());
				while (!introAtOut) {
					yield return null;
				}
				GrahamVRMetaAuth auth = GrahamVRMetaAuth.Instance;
				if (auth != null && !auth.IsAuthComplete) {
					while (!introDone) {
						yield return null;
					}
					yield return BootTerminal(0.8f);
				}
				ShowMenu();
				yield break;
			}
			yield return Fade(1f, 0f, 0.8f);
			yield return BootTerminal(MinBootSeconds);
			ShowMenu();
		}

		private void ShowMenu()
		{
			// Rebuilt from native code (token 0x06000B5F, RVA 0x2FCCD98)
			var local = 0;
			foreach (var current in Chrome) {
				if (!(bool)current) {
					continue;
				}
				StartCoroutine(PanelIn(current, (float)local * 0.12f, true));
				local++;
			}
			var local2 = local;
			foreach (var current2 in Panels) {
				if (!(bool)current2) {
					continue;
				}
				StartCoroutine(PanelIn(current2, (float)local2 * 0.12f, false));
				local2++;
			}
			RefreshStatus();
		}

		private IEnumerator BootTerminal(float minSeconds)
		{
			// Rebuilt from native code (token 0x06000B60, RVA 0x2FCD778; MoveNext 0x2FD1F04)
			if ((bool)BootGroup) {
				BootGroup.alpha = 1f;
			}
			string[] lines = new string[] { "> GRAHAMVR", "> BOOTING TUBBY VR...", "> LOADING TUBBIES........ OK", "> SIGNING IN WITH META..." };
			float start = Time.time;
			StringBuilder sb = new StringBuilder();
			foreach (string line in lines) {
				for (int i = 0; i < line.Length; i++) {
					if ((bool)BootText) {
						BootText.text = sb + line.Substring(0, i + 1) + "_";
					}
					if ((bool)BootBar) {
						BootBar.fillAmount = Mathf.Clamp01((Time.time - start) / minSeconds) * 0.85f;
					}
					yield return new WaitForSeconds(0.018f);
				}
				sb.Append(line).Append('\n');
				yield return new WaitForSeconds(0.12f);
			}
			float waited = 0f;
			GrahamVRMetaAuth auth = GrahamVRMetaAuth.Instance;
			while (Time.time - start < minSeconds || (auth != null && !auth.IsAuthComplete && waited < MaxWaitForLogin)) {
				waited += Time.deltaTime;
				if ((bool)BootBar) {
					BootBar.fillAmount = Mathf.Lerp(BootBar.fillAmount, 0.95f, Time.deltaTime * 2f);
				}
				if ((bool)BootText) {
					BootText.text = sb + ((int)(Time.time * 2f) % 2 == 0 ? "_" : " ");
				}
				yield return null;
			}
			if ((bool)BootText) {
				BootText.text = sb + "> READY_";
			}
			if ((bool)BootBar) {
				BootBar.fillAmount = 1f;
			}
			yield return new WaitForSeconds(0.35f);
			for (float t = 0f; t < 1f; t += Time.deltaTime / 0.3f) {
				if ((bool)BootGroup) {
					BootGroup.alpha = 1f - t;
				}
				yield return null;
			}
			if ((bool)BootGroup) {
				BootGroup.alpha = 0f;
			}
		}

		private IEnumerator IntroRoutine()
		{
			// Rebuilt from native code (token 0x06000B61, RVA 0x2FCD81C; MoveNext 0x2FD2C78)
			introAtOut = false;
			introDone = false;
			IntroGroup.alpha = 1f;
			float[] cueAt = new float[] { 0f, IntroFlickerAt, IntroSlideAt, Mathf.Max(0f, IntroImpactAt - IntroImpactLead), IntroGlitchAt, IntroOutAt };
			AudioClip[] cue = new AudioClip[] { IntroPowerOnClip, IntroFlickerClip, IntroSlideClip, IntroImpactClip, IntroGlitchClip, IntroWhooshClip };
			int next = 0;
			float t = 0f;
			skipHeld = SkipHeld();
			while (t < IntroEndAt) {
				bool held = SkipHeld();
				if (t > 0.4f && held && t < IntroOutAt && !skipHeld) {
					if ((bool)IntroAudio) {
						IntroAudio.Stop();
					}
					t = IntroOutAt;
					while (next < cue.Length && cueAt[next] < IntroOutAt) {
						next++;
					}
				}
				skipHeld = held;
				while (next < cue.Length && t >= cueAt[next]) {
					if ((bool)IntroAudio && (bool)cue[next]) {
						IntroAudio.PlayOneShot(cue[next]);
					}
					next++;
				}
				if (t >= IntroOutAt) {
					introAtOut = true;
				}
				PoseIntro(t);
				yield return null;
				t += Time.deltaTime;
			}
			PoseIntro(IntroEndAt);
			IntroGroup.alpha = 0f;
			introAtOut = true;
			introDone = true;
		}

		private static bool SkipHeld()
		{
			// Rebuilt from native code (token 0x06000B62, RVA 0x2FCD8B0)
			var xrNodeArray = new UnityEngine.XR.XRNode[2];
			var length = xrNodeArray.Length;
			xrNodeArray[0] = UnityEngine.XR.XRNode.LeftHand;
			xrNodeArray[1] = UnityEngine.XR.XRNode.RightHand;
			int num;
			bool flag;
			bool flag2 = false;
			bool flag3 = false;
			if (length < 1) {
				flag = false;
			} else {
				var local = 0;
				var local2 = 0;
				var num2 = length & 0xFFFFFFFF;
				while (true) {
					var deviceAtXRNode = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(xrNodeArray[local2]);
					if (!deviceAtXRNode.isValid) {
						num = local;
					} else {
						var local3 = deviceAtXRNode.TryGetFeatureValue(UnityEngine.XR.CommonUsages.triggerButton, out flag3) & flag3;
						num = (((deviceAtXRNode.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primaryButton, out flag2) & flag2) | local3) ? 1 : 0) | local;
					}
					if (local2 + 1 < (int)xrNodeArray.Length) {
						local = num;
						local2++;
						num2 = xrNodeArray.Length;
						continue;
					}
					break;
				}
				flag = num != 0;
			}
			return flag;
		}

		private static float IntroFlicker(float ft)
		{
			// Rebuilt from native code (token 0x06000B63, RVA 0x2FCDA40)
			float num;
			if (!(ft < 0.06f)) {
				if (!(ft < 0.13f)) {
					if (!(ft < 0.165f)) {
						if (!(ft < 0.28f)) {
							if (ft < 0.38f) {
								num = 1f;
							} else if (!(ft < 0.43f)) {
								num = 1f;
							} else {
								num = 0.15f;
							}
							return num;
						}
						return 0.04f;
					}
					return 0.6f;
				}
				return 0.05f;
			}
			return 0.9f;
		}

		private static float EaseOut(float x)
		{
			// Rebuilt from native code (token 0x06000B64, RVA 0x2FCDAE4)
			return 1f - (1f - x) * ((1f - x) * (1f - x));
		}

		private static float EaseIn(float x)
		{
			// Rebuilt from native code (token 0x06000B65, RVA 0x2FCDAFC)
			return x * x * x;
		}

		private static void Alpha(Graphic g, float a)
		{
			// Rebuilt from native code (token 0x06000B66, RVA 0x2FCDB08)
			if (!(bool)g) return;
			var color = g.color;
			g.color = new Color(color.r, color.g, color.b, a);
		}

		private static void Size(Graphic g, float w, float h)
		{
			// Rebuilt from native code (token 0x06000B67, RVA 0x2FCDBB4)
			if (!(bool)g) return;
			g.rectTransform.sizeDelta = new Vector2(w, h);
		}

		private static void Pos(Graphic g, Vector2 p)
		{
			// Rebuilt from native code (token 0x06000B68, RVA 0x2FCDC58)
			if (!(bool)g) return;
			g.rectTransform.anchoredPosition = p;
		}

		private void PoseIntro(float t)
		{
			// Rebuilt from native code (token 0x06000B69, RVA 0x2FCDCFC)
			float num;
			float num2;
			float num3;
			float num16;
			float num17 = default;
			float num18 = default;
			float num19 = default;
			float num20 = default;
			float num21 = default;
			float num22 = default;
			float num23 = default;
			float num24 = default;
			float num25 = default;
			float num26 = default;
			float num27 = default;
			float num28 = default;
			if (!(t < 0.3f)) {
				if (!(t < 0.46f)) {
					num = 3f;
					num2 = 0;
					num3 = 0;
				} else {
					num = (((t + -0.3f) / 0.16f) < 0 ? 3f : ((t + -0.3f) / 0.16f > 1f ? 1f : (t + -0.3f) / 0.16f) * 47f + 3f);
					num2 = ((t + -0.3f) / 0.16f * 0.1f + 1f) * IntroLineWidth;
					num3 = 1f - (t + -0.3f) / 0.16f;
				}
			} else {
				var local4 = ((t / 0.28f) < 0 ? 1f : 1f - (t / 0.28f > 1f ? 1f : t / 0.28f)) * (((t / 0.28f) < 0 ? 1f : 1f - (t / 0.28f > 1f ? 1f : t / 0.28f)) * ((t / 0.28f) < 0 ? 1f : 1f - (t / 0.28f > 1f ? 1f : t / 0.28f)));
				num = ((1f - local4) < 0 ? 0 : (1f - local4 > 1f ? 1f : 1f - local4)) * -5f + 8f;
				num2 = ((1f - local4) < 0 ? 0 : (1f - local4 > 1f ? 1f : 1f - local4)) * (IntroLineWidth + -8f) + 8f;
				num3 = 1f;
			}
			float num4;
			float num5;
			float num6;
			if (!(t >= 2.91f)) {
				num4 = num;
				num5 = num2;
				num6 = num3;
			} else {
				var local5 = (((t + -2.75f + -0.16f) / 0.26f) < 0 ? 0 : ((t + -2.75f + -0.16f) / 0.26f > 1f ? 1f : (t + -2.75f + -0.16f) / 0.26f)) * (((t + -2.75f + -0.16f) / 0.26f) < 0 ? 0 : ((t + -2.75f + -0.16f) / 0.26f > 1f ? 1f : (t + -2.75f + -0.16f) / 0.26f));
				num4 = ((((t + -2.75f + -0.16f) / 0.26f) < 0 ? 0 : ((t + -2.75f + -0.16f) / 0.26f > 1f ? 1f : (t + -2.75f + -0.16f) / 0.26f)) < 0 ? 0 : (((t + -2.75f + -0.16f) / 0.26f) < 0 ? 0 : ((t + -2.75f + -0.16f) / 0.26f > 1f ? 1f : (t + -2.75f + -0.16f) / 0.26f))) * -3f + 5f;
				num5 = IntroLineWidth * 1.25f + (((((t + -2.75f + -0.16f) / 0.26f) < 0 ? 0 : ((t + -2.75f + -0.16f) / 0.26f > 1f ? 1f : (t + -2.75f + -0.16f) / 0.26f)) * local5) < 0 ? 0 : (((((t + -2.75f + -0.16f) / 0.26f) < 0 ? 0 : ((t + -2.75f + -0.16f) / 0.26f > 1f ? 1f : (t + -2.75f + -0.16f) / 0.26f)) * local5) > 1f ? 1f : (((t + -2.75f + -0.16f) / 0.26f) < 0 ? 0 : ((t + -2.75f + -0.16f) / 0.26f > 1f ? 1f : (t + -2.75f + -0.16f) / 0.26f)) * local5)) * (0 - IntroLineWidth * 1.25f);
				num6 = 1f - local5;
			}
			GrahamVRLauncher.Size(IntroLine, num5, num4);
			GrahamVRLauncher.Alpha(IntroLine, num6);
			GrahamVRLauncher.Size(IntroLineGlow, num5 * 1.3f + 80f, num4 + num4 + 70f);
			GrahamVRLauncher.Alpha(IntroLineGlow, num6 * 0.6f);
			float local;
			if (!(t >= 0.3f)) {
				local = 0;
			} else if (!(t + -0.3f < 0.06f)) {
				if (!(t + -0.3f < 0.13f)) {
					if (t + -0.3f < 0.165f) {
						local = 0.6f;
					} else if (!(t + -0.3f < 0.28f)) {
						if (t + -0.3f < 0.38f) {
							local = 1f;
						} else if (!(t + -0.3f < 0.43f)) {
							local = 1f;
						} else {
							local = 0.15f;
						}
					} else {
						local = 0.04f;
					}
				} else {
					local = 0.05f;
				}
			} else {
				local = 0.9f;
			}
			float num7;
			float num8;
			if (!(t >= 1.01f)) {
				num7 = 0;
				num8 = 1f;
				GrahamVRLauncher.Alpha(IntroG, (t >= 1.41f ? 0 : local));
				GrahamVRLauncher.Alpha(IntroLeft, (t >= 1.41f ? 0 : num7));
			} else if (!(t < 1.41f)) {
				num7 = 0;
				num8 = 1f;
				GrahamVRLauncher.Alpha(IntroG, (t >= 1.41f ? 0 : local));
				GrahamVRLauncher.Alpha(IntroLeft, (t >= 1.41f ? 0 : num7));
			} else {
				num7 = (((t + -1.01f) / 0.39999998f * 5f) < 0 ? 0 : ((t + -1.01f) / 0.39999998f * 5f > 1f ? 1f : (t + -1.01f) / 0.39999998f * 5f));
				num8 = 1f - (t + -1.01f) / 0.39999998f * ((t + -1.01f) / 0.39999998f * ((t + -1.01f) / 0.39999998f));
				GrahamVRLauncher.Alpha(IntroG, (t >= 1.41f ? 0 : local));
				GrahamVRLauncher.Alpha(IntroLeft, (t >= 1.41f ? 0 : num7));
			}
			GrahamVRLauncher.Alpha(IntroRight, (t >= 1.41f ? 0 : num7));
			GrahamVRLauncher.Pos(IntroLeft, new Vector2(-(IntroSlideDistance * num8), 0));
			GrahamVRLauncher.Pos(IntroRight, new Vector2(num8 * IntroSlideDistance, 0));
			float num9;
			float z;
			float x;
			float y;
			if (!(t >= 1.41f)) {
				num9 = local * 0.2f;
				z = Vector3.one.z;
				x = Vector3.one.x;
				y = Vector3.one.y;
			} else {
				var num29 = Mathf.Sin((t + -1.41f) * 5f);
				var num30 = Mathf.Exp((t + -1.41f) * -5f);
				var num31 = Mathf.Exp((t + -1.41f) * -9f);
				var num32 = Mathf.Cos((t + -1.41f) * 26f);
				num9 = num29 * 0.04f + (num30 * 0.42f + 0.18f);
				z = (num32 * (num31 * 0.07f) + 1f) * Vector3.one.z;
				x = (num32 * (num31 * 0.07f) + 1f) * Vector3.one.x;
				y = (num32 * (num31 * 0.07f) + 1f) * Vector3.one.y;
			}
			float local2;
			float num10;
			float num11;
			float num12;
			float num13;
			float num14;
			float num15;
			float local3;
			if (!(t >= 2.35f) || !(t < 2.4199998f)) {
				var x_2 = Vector2.zero.x;
				var y_2 = Vector2.zero.y;
				if (!(t >= 2.51f)) {
					num16 = (t >= 1.41f ? 1f : 0);
					num17 = y_2;
					num18 = x_2;
					num19 = y_2;
					num20 = x_2;
					num21 = y_2;
					num22 = x_2;
					num23 = 0;
				} else if (!(t < 2.57f)) {
					num16 = (t >= 1.41f ? 1f : 0);
					num17 = y_2;
					num18 = x_2;
					num19 = y_2;
					num20 = x_2;
					num21 = y_2;
					num22 = x_2;
					num23 = 0;
				} else {
					local2 = 0.75f;
					num10 = 2f;
					num11 = 9f;
					num12 = -4f;
					num13 = 24f;
					num14 = 2f;
					num15 = -12f;
					local3 = 0.8f;
					num16 = local2;
					num17 = num10;
					num18 = num11;
					num19 = num12;
					num20 = num13;
					num21 = num14;
					num22 = num15;
					num23 = local3;
				}
			} else {
				local2 = 0.8f;
				num10 = 0;
				num11 = -7f;
				num12 = 3f;
				num13 = -16f;
				num14 = -2f;
				num15 = 20f;
				local3 = 0.85f;
				num16 = local2;
				num17 = num10;
				num18 = num11;
				num19 = num12;
				num20 = num13;
				num21 = num14;
				num22 = num15;
				num23 = local3;
			}
			GrahamVRLauncher.Alpha(IntroGlitchA, num23);
			GrahamVRLauncher.Alpha(IntroGlitchB, num23);
			GrahamVRLauncher.Pos(IntroGlitchA, new Vector2(num22, num19));
			GrahamVRLauncher.Pos(IntroGlitchB, new Vector2(num20, num21));
			GrahamVRLauncher.Pos(IntroFull, new Vector2(num18, num17));
			if (t >= 2.75f) {
				var local6 = (((t + -2.75f) / 0.16f) < 0 ? 0 : ((t + -2.75f) / 0.16f > 1f ? 1f : (t + -2.75f) / 0.16f)) * (((t + -2.75f) / 0.16f) < 0 ? 0 : ((t + -2.75f) / 0.16f > 1f ? 1f : (t + -2.75f) / 0.16f));
				num24 = 1f;
				num25 = ((((t + -2.75f) / 0.16f) < 0 ? 0 : ((t + -2.75f) / 0.16f > 1f ? 1f : (t + -2.75f) / 0.16f)) < 1f ? 1f : 0);
				num26 = 0.2f - ((((t + -2.75f) / 0.16f) < 0 ? 0 : ((t + -2.75f) / 0.16f > 1f ? 1f : (t + -2.75f) / 0.16f)) < 0 ? 0 : (((t + -2.75f) / 0.16f) < 0 ? 0 : ((t + -2.75f) / 0.16f > 1f ? 1f : (t + -2.75f) / 0.16f))) * 0.2f;
				num27 = (((((t + -2.75f) / 0.16f) < 0 ? 0 : ((t + -2.75f) / 0.16f > 1f ? 1f : (t + -2.75f) / 0.16f)) * local6) < 0 ? 0 : (((((t + -2.75f) / 0.16f) < 0 ? 0 : ((t + -2.75f) / 0.16f > 1f ? 1f : (t + -2.75f) / 0.16f)) * local6) > 1f ? 1f : (((t + -2.75f) / 0.16f) < 0 ? 0 : ((t + -2.75f) / 0.16f > 1f ? 1f : (t + -2.75f) / 0.16f)) * local6)) * 0.25f + 1f;
				num28 = (((((t + -2.75f) / 0.16f) < 0 ? 0 : ((t + -2.75f) / 0.16f > 1f ? 1f : (t + -2.75f) / 0.16f)) * local6) < 0 ? 0 : (((((t + -2.75f) / 0.16f) < 0 ? 0 : ((t + -2.75f) / 0.16f > 1f ? 1f : (t + -2.75f) / 0.16f)) * local6) > 1f ? 1f : (((t + -2.75f) / 0.16f) < 0 ? 0 : ((t + -2.75f) / 0.16f > 1f ? 1f : (t + -2.75f) / 0.16f)) * local6)) * -0.98f + 1f;
				GrahamVRLauncher.Alpha(IntroFull, num25);
				GrahamVRLauncher.Alpha(IntroGlow, num26);
				if (!(bool)IntroLogo) return;
				IntroLogo.localScale = new Vector3(num27, num28, num24);
				return;
			}
			num24 = z;
			num25 = num16;
			num26 = num9;
			num27 = x;
			num28 = y;
			GrahamVRLauncher.Alpha(IntroFull, num25);
			GrahamVRLauncher.Alpha(IntroGlow, num26);
			if (!(bool)IntroLogo) return;
			IntroLogo.localScale = new Vector3(num27, num28, num24);
		}

		private IEnumerator PanelIn(CanvasGroup g, float delay, bool chrome = false)
		{
			// Rebuilt from native code (token 0x06000B6A, RVA 0x2FCD04C; MoveNext 0x2FD3464)
			yield return new WaitForSeconds(delay);
			RectTransform rt = (RectTransform)g.transform;
			Vector3 offset = rt.rotation * new Vector3(0f, -0.06f, 0.05f);
			Vector3 end = rt.localPosition;
			Vector3 from = end + (rt.parent == null ? offset : rt.parent.InverseTransformVector(offset));
			Vector3 s = rt.localScale;
			for (float t = 0f; t < 1f; t += Time.deltaTime / 0.45f) {
				float e = 1f - Mathf.Pow(1f - t, 3f);
				g.alpha = t < 0.15f ? Mathf.Round(t * 20f) % 2f : e;
				rt.localPosition = Vector3.Lerp(from, end, e);
				rt.localScale = s * Mathf.Lerp(0.94f, 1f, e);
				yield return null;
			}
			g.alpha = 1f;
			g.interactable = true;
			rt.localPosition = end;
			rt.localScale = s;
			SetButtonsActive(g, chrome || (!shopOpen && !settingsOpen));
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000B6B, RVA 0x2FCE52C)
			if ((bool)PlayerNameText) {
				PlayerNameText.text = "Player: " + GrahamVRNetworkManager.LocalPlayerName;
			}
			if ((bool)Title) {
				var num = Mathf.Sin(Time.time * 1.6f);
				var color = Title.color;
				Title.color = new Color(color.r, color.g, color.b, num * 0.25f + 0.75f);
				if (!(!(Time.time > titleGlitchAt))) {
					var y = titlePos.y;
					var z = titlePos.z;
					Title.rectTransform.anchoredPosition3D = new Vector3(titlePos.x + UnityEngine.Random.Range(-6f, 6f), y + UnityEngine.Random.Range(-2f, 2f), z + 0);
					if (!(!(Time.time > (titleGlitchAt + 0.12f)))) {
						Title.rectTransform.anchoredPosition3D = titlePos;
						titleGlitchAt = Time.time + UnityEngine.Random.Range(2.5f, 6f);
					}
				}
			}
			if ((bool)TitleArt) {
				if (!titleArtPos.HasValue) {
					titleArtPos = new Nullable<Vector3>(TitleArt.anchoredPosition3D);
				}
				if (!(!(Time.time > titleGlitchAt))) {
					var rectTransform = TitleArt;
					var value2 = titleArtPos.Value;
					var num2 = UnityEngine.Random.Range(-10f, 10f);
					var num3 = UnityEngine.Random.Range(-3f, 3f);
					rectTransform.anchoredPosition3D = new Vector3(value2.x + num2, value2.y + num3, value2.z + 0);
					if (!(!(Time.time > (titleGlitchAt + 0.1f)))) {
						TitleArt.anchoredPosition3D = titleArtPos.Value;
						titleGlitchAt = Time.time + UnityEngine.Random.Range(2.5f, 6f);
					}
				}
			}
			if (shopOpen) {
				UpdateScroll();
			}
			RefreshStatus();
		}

		private void RefreshStatus()
		{
			// Rebuilt from native code (token 0x06000B6C, RVA 0x2FCD0F0)
			if (loading || StatusText == null) return;
			GrahamVRSecureLogin login = GrahamVRSecureLogin.Instance;
			(GrahamVRSecureLogin.Step step, string label)[] lines = GrahamVRLoginPanel.Lines;
			string text;
			float progress;
			if (login == null) {
				text = "Starting...";
				progress = 0f;
			} else {
				string active = null;
				string failed = null;
				int done = 0;
				foreach ((GrahamVRSecureLogin.Step step, string label) line in lines) {
					if (login.Current > line.step) {
						done++;
					} else if (login.Current == line.step) {
						if (login.Error == null) {
							active = active ?? line.label;
						} else {
							failed = failed ?? line.label;
						}
					}
				}
				int percent = Mathf.RoundToInt(done * 100f / Mathf.Max(lines.Length, 1));
				if (login.Current == GrahamVRSecureLogin.Step.Done) {
					text = "[+] Login verified  -  Ready";
					progress = 1f;
				} else {
					progress = (float)done / Mathf.Max(lines.Length, 1);
					if (login.Error == null) {
						string spin = StatusSpinner[(int)(Time.unscaledTime * 10f) % StatusSpinner.Length];
						text = "[" + spin + "] " + (active ?? "Securing login") + "...  " + percent.ToString() + "%";
					} else {
						text = "[x] " + (failed ?? "Login") + ": <size=75%>" + ShortError(login.Error) + "</size>";
					}
				}
			}
			if (text != lastStatus) {
				StatusText.text = text;
				lastStatus = text;
			}
			if ((bool)ProgressBar) {
				ProgressBar.fillAmount = progress;
			}
			SetPlayWaiting(!LoginPassed);
		}

		private static string WaitText()
		{
			// Rebuilt from native code (token 0x06000B6D, RVA 0x2FCF33C)
			int dots = (int)(Time.unscaledTime * 2.5f) % 3 + 1;
			return "<size=55%>PLEASE WAIT" + new string('.', dots) + "<alpha=#00>" + new string('.', 3 - dots) + "</size>";
		}

		private void SetPlayWaiting(bool waiting)
		{
			// Rebuilt from native code (token 0x06000B6E, RVA 0x2FCEFF8)
			if (PlayButton == null) return;
			if (waiting && playWaiting == 1 && playLabels != null) {
				string wait = WaitText();
				foreach (TMP_Text label in playLabels) {
					if ((bool)label && label.text != wait) {
						label.text = wait;
					}
				}
				return;
			}
			if (playWaiting == (waiting ? 1 : 0)) return;
			if (playLabels == null) {
				playLabels = PlayButton.GetComponentsInChildren<TMP_Text>(true);
				playTexts = new string[playLabels.Length];
				for (int i = 0; i < playLabels.Length; i++) {
					playTexts[i] = playLabels[i].text;
				}
			}
			playWaiting = waiting ? 1 : 0;
			for (int i = 0; i < playLabels.Length; i++) {
				if ((bool)playLabels[i]) {
					playLabels[i].text = waiting ? WaitText() : playTexts[i];
				}
			}
			PlayButton.Interactable = !waiting;
		}

		private static string ShortError(string e)
		{
			// Rebuilt from native code (token 0x06000B6F, RVA 0x2FCEDFC)
			var text = (((e == null ? "" : e).Replace('\n', ' ')).Replace("<", "(")).Replace(">", ")");
			if (text.Length < 41) {
				return text;
			}
			return text.Substring(0, 37) + "...";
		}

		private static void MakePlaceholder(GrahamVRPokeButton button, string label)
		{
			// Rebuilt from native code (token 0x06000B71, RVA 0x2FCBEA4)
			var componentsInChildren = button.GetComponentsInChildren<TMP_Text>(true);
			for (int local = 0; local < componentsInChildren.Length; local++) {
				componentsInChildren[local].text = label;
			}
			button.Interactable = false;
		}

		public void Play()
		{
			// Rebuilt from native code (token 0x06000B72, RVA 0x2FCF4E4)
			PlayerPrefs.Save();
			if (!loading) {
				if (!GrahamVRLauncher.LoginPassed) {
					RefreshStatus();
					return;
				}
				loading = true;
				StartCoroutine(LoadGame());
			}
		}

		private IEnumerator LoadGame()
		{
			// Rebuilt from native code (token 0x06000B73, RVA 0x2FCF584)
			// Iterator rebuilt from _LoadGame_d__125.MoveNext.
			if ((bool)this.PlayButton) {
				this.PlayButton.Interactable = false;
			}
			var op = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(this.GameScene);
			if (op == null) {
				this.loading = false;
				if (!(bool)this.StatusText) {
					yield break;
				}
				this.StatusText.text = "Scene not in build";
				yield break;
			}
			op.allowSceneActivation = false;
			while (op.progress < 0.9f) {
				this.SetProgress(op.progress / 0.9f);
				yield return null;
			}
			this.SetProgress(1f);
			if ((bool)this.StatusText) {
				this.StatusText.text = "Entering...";
			}
			yield return this.Fade(0, 1f, 0.6f);
			op.allowSceneActivation = true;
		}

		private void SetProgress(float v)
		{
			// Rebuilt from native code (token 0x06000B74, RVA 0x2FCF618)
			if ((bool)ProgressBar) {
				ProgressBar.fillAmount = v;
			}
			if (!(bool)StatusText) return;
			var tmP_Text = StatusText;
			var num3 = (double)(v * 100f);
			var num4 = System.Math.Truncate(num3);
			var num5 = num3 - System.Math.Truncate(num3);
			double local;
			double num;
			int num2;
			if (v * 100f >= 0) {
				if (num5 != 0.5) {
					num = System.Math.Floor((double)(v * 100f) + 0.5);
					num2 = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
					tmP_Text.text = "Loading scene  " + num2.ToString() + "%";
					return;
				}
				local = 1.0;
				num = (((long)num4 & 1) == 0 ? num4 : num4 + local);
				num2 = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
				tmP_Text.text = "Loading scene  " + num2.ToString() + "%";
				return;
			}
			if (num5 != -0.5) {
				num = System.Math.Ceiling((double)(v * 100f) + -0.5);
				num2 = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
				tmP_Text.text = "Loading scene  " + num2.ToString() + "%";
				return;
			}
			local = -1.0;
			num = (((long)num4 & 1) == 0 ? num4 : num4 + local);
			num2 = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
			tmP_Text.text = "Loading scene  " + num2.ToString() + "%";
		}

		private IEnumerator Fade(float from, float to, float time)
		{
			// Rebuilt from native code (token 0x06000B75, RVA 0x2FCF808; MoveNext 0x2FD2B4C)
			for (float t = 0f; t < 1f; t += Time.deltaTime / time) {
				SetFade(Mathf.Lerp(from, to, t));
				yield return null;
			}
			SetFade(to);
		}

		private void SetFade(float a)
		{
			// Rebuilt from native code (token 0x06000B76, RVA 0x2FCC864)
			if (Fader != null) {
				Fader.enabled = a > 0.001f;
				Fader.material.color = new Color(0, 0, 0, a);
			}
		}

		private void BuildUpdates()
		{
			// Rebuilt from native code (token 0x06000B77, RVA 0x2FCC160)
			if (UpdatesList == null) return;
			if (UpdateTemplate == null) return;
			UpdateTemplate.SetActive(false);
			var sizeDelta = ((RectTransform)UpdateTemplate.transform).sizeDelta;
			float num = 0f;
			foreach (var current in Updates) {
				var spawned = Instantiate(UpdateTemplate, UpdatesList);
				spawned.SetActive(true);
				var rectTransform2 = (RectTransform)spawned.transform;
				rectTransform2.anchoredPosition = new Vector2(rectTransform2.anchoredPosition.x, -num);
				var componentsInChildren = spawned.GetComponentsInChildren<TMP_Text>(true);
				if (componentsInChildren.Length < 1) {
					num = sizeDelta.y + 18f + num;
					continue;
				}
				var num2 = sizeDelta.y + 18f + num;
				var local = 0;
				do {
					var tmP_Text = componentsInChildren[(int)local];
					if (tmP_Text.name != "Tag") {
						if (tmP_Text.name != "Date") {
							if (tmP_Text.name == "Title") {
								tmP_Text.text = current.Title;
							}
						} else {
							tmP_Text.text = current.Date;
						}
					} else {
						tmP_Text.text = current.Tag;
					}
					local++;
				} while (local < componentsInChildren.Length);
				num = num2;
			}
		}

		public void OpenShop()
		{
			// Rebuilt from native code (token 0x06000B78, RVA 0x2FCF8C0)
			if (loading) return;
			if (shopOpen) return;
			if (!settingsOpen) {
				StartCoroutine(SwapTo(true));
			}
		}

		public void CloseShop()
		{
			// Rebuilt from native code (token 0x06000B79, RVA 0x2FCF988)
			if (!shopOpen) return;
			StartCoroutine(SwapTo(false));
		}

		private IEnumerator SwapTo(bool shop)
		{
			// Rebuilt from native code (token 0x06000B7A, RVA 0x2FCF908; MoveNext 0x2FD396C)
			shopOpen = shop;
			UpdateNav();
			foreach (CanvasGroup panel in Panels) {
				SetButtonsActive(panel, !shop);
			}
			SetButtonsActive(ShopView, shop);
			if (shop) {
				scroll = 0f;
				scrollTarget = 0f;
				LayoutCards();
			}
			for (float t = 0f; t < 1f; t += Time.deltaTime * 4f) {
				float k = shop ? t : 1f - t;
				foreach (CanvasGroup panel in Panels) {
					if ((bool)panel) {
						panel.alpha = 1f - k;
					}
				}
				if ((bool)ShopView) {
					ShopView.alpha = k;
					ShopView.transform.localScale = Mathf.Lerp(0.96f, 1f, k) * shopViewScale;
				}
				yield return null;
			}
			SetShopVisible(shop, false);
		}

		private void SetShopVisible(bool shop, bool instant)
		{
			// Rebuilt from native code (token 0x06000B7B, RVA 0x2FCC5F0)
			foreach (var current in Panels) {
				if (!(bool)current || instant) {
					continue;
				}
				current.alpha = (shop ? 0 : 1f);
			}
			if ((bool)ShopView) {
				ShopView.alpha = (shop ? 1f : 0);
				ShopView.transform.localScale = shopViewScale;
				ShopView.blocksRaycasts = shop;
			}
			GrahamVRLauncher.SetButtonsActive(ShopView, shop);
		}

		public void OpenSettings()
		{
			// Rebuilt from native code (token 0x06000B7C, RVA 0x2FCF9E0)
			OpenView(SettingsView);
		}

		public void CloseSettings()
		{
			// Rebuilt from native code (token 0x06000B7D, RVA 0x2FCFB60)
			CloseView();
		}

		public void OpenView(CanvasGroup view)
		{
			// Rebuilt from native code (token 0x06000B7E, RVA 0x2FCF9E8)
			if (loading) return;
			if (shopOpen) return;
			if (view == null) return;
			if (!switching) {
				if (settingsOpen) {
					if (openView != null) {
						if (openView != view) {
							viewStack.Add(openView);
							StartCoroutine(CrossView(openView, view));
							return;
						}
					}
					if (settingsOpen) {
						return;
					}
				}
				viewStack.Clear();
				StartCoroutine(SwapView(view, true));
			}
		}

		public void CloseView()
		{
			// Rebuilt from native code (token 0x06000B7F, RVA 0x2FCFB64)
			if (!settingsOpen) return;
			if (openView == null) return;
			IEnumerator enumerator;
			if (!switching) {
				if (viewStack.Count < 1) {
					enumerator = SwapView(openView, false);
				} else {
					var canvasGroup = viewStack[viewStack.Count - 1];
					viewStack.RemoveAt(viewStack.Count - 1);
					enumerator = CrossView(openView, canvasGroup);
				}
				StartCoroutine(enumerator);
			}
		}

		private IEnumerator CrossView(CanvasGroup from, CanvasGroup to)
		{
			// Rebuilt from native code (token 0x06000B80, RVA 0x2FCFC8C; MoveNext 0x2FD27EC)
			switching = true;
			openView = to;
			Vector3 sf = viewScales.TryGetValue(from, out Vector3 fromScale) ? fromScale : from.transform.localScale;
			Vector3 st = viewScales.TryGetValue(to, out Vector3 toScale) ? toScale : to.transform.localScale;
			SetButtonsActive(from, false);
			from.blocksRaycasts = false;
			for (float t = 0f; t < 1f; t += Time.deltaTime * 4f) {
				from.alpha = 1f - t;
				to.alpha = t;
				to.transform.localScale = st * Mathf.Lerp(0.96f, 1f, t);
				yield return null;
			}
			from.alpha = 0f;
			from.transform.localScale = sf;
			to.alpha = 1f;
			to.transform.localScale = st;
			SetButtonsActive(to, true);
			to.blocksRaycasts = true;
			switching = false;
		}

		private IEnumerator SwapView(CanvasGroup view, bool open)
		{
			// Rebuilt from native code (token 0x06000B81, RVA 0x2FCFD28; MoveNext 0x2FD3DF0)
			settingsOpen = open;
			openView = open ? view : null;
			Vector3 scale = viewScales.TryGetValue(view, out Vector3 stored) ? stored : view.transform.localScale;
			foreach (CanvasGroup panel in Panels) {
				SetButtonsActive(panel, !open);
			}
			SetButtonsActive(view, open);
			view.blocksRaycasts = open;
			for (float t = 0f; t < 1f; t += Time.deltaTime * 4f) {
				float k = open ? t : 1f - t;
				foreach (CanvasGroup panel in Panels) {
					if ((bool)panel) {
						panel.alpha = 1f - k;
					}
				}
				view.alpha = k;
				view.transform.localScale = Mathf.Lerp(0.96f, 1f, k) * scale;
				yield return null;
			}
			foreach (CanvasGroup panel in Panels) {
				if ((bool)panel) {
					panel.alpha = open ? 0f : 1f;
				}
			}
			view.alpha = open ? 1f : 0f;
			view.transform.localScale = scale;
		}

		private void UpdateNav()
		{
			// Rebuilt from native code (token 0x06000B82, RVA 0x2FCC09C)
			if ((bool)NavHomeLine) {
				NavHomeLine.enabled = !shopOpen;
			}
			if (!(bool)NavShopLine) return;
			NavShopLine.enabled = shopOpen;
		}

		private static void SetButtonsActive(CanvasGroup g, bool on)
		{
			// Rebuilt from native code (token 0x06000B83, RVA 0x2FCBF60)
			if (g == null) return;
			var componentsInChildren = g.GetComponentsInChildren<GrahamVRPokeButton>(true);
			for (int local = 0; local < componentsInChildren.Length; local++) {
				var collider = componentsInChildren[(int)local].GetComponent<Collider>();
				if ((bool)collider) {
					collider.enabled = on;
				}
			}
		}

		private void BuildShop()
		{
			// Rebuilt from native code (token 0x06000B84, RVA 0x2FCFE0C)
			if (CardTemplate == null || ShopContent == null) return;
			CardTemplate.SetActive(false);
			int count = Catalog == null ? 0 : Catalog.Bundles.FindAll(GrahamVRBundleCatalog.IsShown).Count;
			if ((bool)ShopCount) {
				ShopCount.text = count.ToString() + (count == 1 ? " bundle" : " bundles") + " for your Tubby";
			}
			if (Catalog == null) return;
			foreach (GrahamVRBundleCatalog.Bundle b in Catalog.Bundles) {
				if (!GrahamVRBundleCatalog.IsShown(b)) continue;
				GameObject go = Instantiate(CardTemplate, ShopContent);
				go.name = "Card " + b.Id;
				go.SetActive(true);
				Card card = new Card { Bundle = b };
				card.Rect = (RectTransform)go.transform;
				foreach (TMP_Text text in go.GetComponentsInChildren<TMP_Text>(true)) {
					if (text.name == "Name") {
						text.text = String.IsNullOrEmpty(b.DisplayName) ? b.Id : b.DisplayName;
					} else if (text.name == "Price") {
						card.Price = text;
					}
				}
				foreach (Image image in go.GetComponentsInChildren<Image>(true)) {
					if (image.name == "Render") {
						image.sprite = b.Render;
						image.enabled = b.Render != null;
						image.preserveAspect = true;
					}
				}
				card.Buy = go.GetComponentInChildren<GrahamVRPokeButton>(true);
				if (card.Buy != null) {
					card.BuyCollider = card.Buy.GetComponent<Collider>();
					GrahamVRBundleCatalog.Bundle bundle = b;
					card.Buy.OnPressed.AddListener(() => Buy(bundle));
				}
				cards.Add(card);
			}
			LayoutCards();
			RefreshPrices();
		}

		private float CardStep()
		{
			// Rebuilt from native code (token 0x06000B85, RVA 0x2FD0DBC)
			float num;
			if (CardTemplate == null) {
				num = 300f;
			} else {
				num = ((RectTransform)CardTemplate.transform).sizeDelta.y + CardSpacing.y;
			}
			return num;
		}

		private void LayoutCards()
		{
			// Rebuilt from native code (token 0x06000B86, RVA 0x2FD0780)
			if (CardTemplate == null) return;
			if (ShopViewport == null) return;
			var rectTransform = (RectTransform)CardTemplate.transform;
			var sizeDelta = rectTransform.sizeDelta;
			var local = (Columns > 1 ? Columns : 1);
			var local2 = sizeDelta.x * 0.5f - (sizeDelta.x * (float)local + CardSpacing.x * (float)(local - 1)) * 0.5f;
			for (int local3 = 0; local3 < cards.Count; local3++) {
				cards[local3].Rect.anchoredPosition = new Vector2(local2 + (sizeDelta.x + CardSpacing.x) * (float)(local3 + -local * (int)((uint)local3 / (uint)local)), (sizeDelta.y + CardSpacing.y) * (float)-(int)((uint)local3 / (uint)local) - sizeDelta.y * 0.5f);
			}
			var local4 = sizeDelta.y * (float)(Mathf.Ceil((float)cards.Count / (float)local) == float.PositiveInfinity ? -0x80000000 : Mathf.CeilToInt((float)cards.Count / (float)local));
			var local5 = CardSpacing.y * (float)System.Math.Max((int)((Mathf.Ceil((float)cards.Count / (float)local) == float.PositiveInfinity ? -0x80000000 : Mathf.CeilToInt((float)cards.Count / (float)local)) - 1), 0);
			var rect = ShopViewport.rect;
			maxScroll = (local4 + local5 - rect.height < 0 ? 0 : local4 + local5 - rect.height);
		}

		private void ScrollBy(float amount)
		{
			// Rebuilt from native code (token 0x06000B87, RVA 0x2FD0E80)
			scrollTarget = ((scrollTarget + amount) < 0 ? 0 : (scrollTarget + amount > maxScroll ? maxScroll : scrollTarget + amount));
		}

		private void UpdateScroll()
		{
			// Rebuilt from native code (token 0x06000B88, RVA 0x2FCE908)
			var xrNodeArray = new UnityEngine.XR.XRNode[2];
			var length = xrNodeArray.Length;
			xrNodeArray[0] = UnityEngine.XR.XRNode.LeftHand;
			xrNodeArray[1] = UnityEngine.XR.XRNode.RightHand;
			float num;
			float num2;
			UnityEngine.XR.InputDevice deviceAtXRNode;
			Vector2 vector2 = default;
			if (length < 1) {
				num2 = 0;
			} else {
				float num4 = 0f;
				var local = 0;
				var num5 = length & 0xFFFFFFFF;
				while (true) {
					deviceAtXRNode = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(xrNodeArray[local]);
					if (!deviceAtXRNode.isValid) {
						num = num4;
					} else if (!deviceAtXRNode.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primary2DAxis, out vector2)) {
						num = num4;
					} else if (!(Mathf.Abs(vector2.y) > Mathf.Abs(num4))) {
						num = num4;
					} else {
						num = vector2.y;
					}
					if (local + 1 < (int)xrNodeArray.Length) {
						num4 = num;
						local++;
						num5 = xrNodeArray.Length;
						continue;
					}
					break;
				}
				num2 = num;
			}
			float num3;
			if (!(Mathf.Abs(num2) > 0.2f)) {
				num3 = scrollTarget;
			} else {
				var deltaTime = Time.deltaTime;
				var local2 = ((scrollTarget - num2 * ScrollSpeed * deltaTime) < 0 ? 0 : (scrollTarget - num2 * ScrollSpeed * deltaTime > maxScroll ? maxScroll : scrollTarget - num2 * ScrollSpeed * deltaTime));
				scrollTarget = local2;
				num3 = local2;
			}
			var deltaTime2 = Time.deltaTime;
			scroll = scroll + (num3 - scroll) * ((deltaTime2 * 10f) < 0 ? 0 : (deltaTime2 * 10f > 1f ? 1f : deltaTime2 * 10f));
			if ((bool)ShopContent) {
				ShopContent.anchoredPosition = new Vector2(0, scroll);
			}
			if (ShopViewport == null) return;
			var rect = ShopViewport.rect;
			bool flag;
			foreach (var current in cards) {
				var anchoredPosition = current.Rect.anchoredPosition;
				var num6 = scroll;
				var sizeDelta = current.Rect.sizeDelta;
				var sizeDelta2 = current.Rect.sizeDelta;
				if (!(bool)current.BuyCollider) {
					continue;
				}
				if (!(anchoredPosition.y + num6 + sizeDelta.y * 0.5f < 10f)) {
					flag = false;
				} else if (!(anchoredPosition.y + num6 + sizeDelta.y * 0.5f - sizeDelta2.y > (-10f - rect.height))) {
					flag = false;
				} else {
					flag = shopOpen;
				}
				current.BuyCollider.enabled = flag;
			}
			if ((bool)ScrollUpButton) {
				ScrollUpButton.Interactable = scrollTarget > 1f;
			}
			if (!(bool)ScrollDownButton) return;
			ScrollDownButton.Interactable = scrollTarget < maxScroll + -1f;
		}

		private void RefreshPrices()
		{
			// Rebuilt from native code (token 0x06000B89, RVA 0x2FD0A00)
			foreach (Card card in cards) {
				GrahamVRBundleCatalog.Bundle b = card.Bundle;
				bool owned = (!String.IsNullOrEmpty(b.Sku) && ownedSkus.Contains(b.Sku)) || (b.GrantItems != null && b.GrantItems.Length != 0 && Array.TrueForAll(b.GrantItems, GrahamVRPlayFab.Owns));
				string label;
				if (owned) {
					label = "Owned";
				} else if (String.IsNullOrWhiteSpace(b.Sku)) {
					label = "Soon";
				} else {
					label = prices.TryGetValue(b.Sku, out string price) ? price : "Buy";
				}
				if ((bool)card.Price) {
					card.Price.text = label;
				}
				if ((bool)card.Buy) {
					card.Buy.Interactable = !owned && !String.IsNullOrWhiteSpace(b.Sku);
				}
			}
		}

		private void LoadStore()
		{
			// Rebuilt from native code (token 0x06000B8A, RVA 0x2FCC9A0)
			RefreshStatus();
			if (Catalog == null) return;
			GrahamVRMetaStore.Changed -= OnStore;
			GrahamVRMetaStore.Changed += OnStore;
			foreach (var current2 in Catalog.Bundles) {
				if (current2 == null) {
					continue;
				}
				var current = current2;
				GrahamVRMetaStore.Want(new string[] { current.Sku });
			}
			OnStore();
		}

		private void OnStore()
		{
			// Rebuilt from native code (token 0x06000B8B, RVA 0x2FD0EA8)
			string text = default;
			if (this != null) {
				foreach (var current in Catalog.Bundles) {
					if (current == null) {
						continue;
					}
					if (String.IsNullOrWhiteSpace(current.Sku)) {
						continue;
					}
					if (GrahamVRMetaStore.Owns(current.Sku)) {
						ownedSkus.Add(current.Sku);
					}
					if (!GrahamVRMetaStore.TryPrice(current.Sku, out text)) {
						continue;
					}
					prices[current.Sku] = text;
				}
				RefreshPrices();
				return;
			}
			GrahamVRMetaStore.Changed -= OnStore;
		}

		public void Buy(GrahamVRBundleCatalog.Bundle b)
		{
			// Rebuilt from native code (token 0x06000B8C, RVA 0x2FD11A4)
			if (b == null || String.IsNullOrWhiteSpace(b.Sku)) return;
			if (!Oculus.Platform.Core.IsInitialized()) return;
			Oculus.Platform.IAP.LaunchCheckoutFlow(b.Sku).OnComplete(msg => {
				if (!msg.IsError) {
					OnBought(b);
					return;
				}
				Debug.LogWarning("[Graham Shop] Purchase failed: " + msg.GetError().Message);
				GrahamVRPurchaseNotice.Failed(b.DisplayName, null);
			});
		}

		private void OnBought(GrahamVRBundleCatalog.Bundle b)
		{
			// Rebuilt from native code (token 0x06000B8D, RVA 0x2FD1348)
			ownedSkus.Add(b.Sku);
			GrahamVRMetaStore.MarkOwned(b.Sku);
			GrahamVRPurchaseNotice.Success(b.DisplayName, default(Nullable<Vector3>));
			GrahamVRPlayFab.GrantPurchase(b.Sku, given => {
				if (!given) {
					GrahamVRPurchaseNotice.Pending(b.DisplayName, default(Nullable<Vector3>)); return;
				}
			});
			RefreshPrices();
		}

		public GrahamVRLauncher()
		{
			// Rebuilt from native code (token 0x06000B8E, RVA 0x2FD14DC)
			GameScene = "Main Scene";
			MinBootSeconds = 2.4f; MaxWaitForLogin = 6f;
			Panels = new List<CanvasGroup>();
			Chrome = new List<CanvasGroup>();
			Updates = new List<UpdateEntry>();
			PlayIntro = true;
			IntroLineWidth = 560f;
			IntroImpactLead = 0.45f; IntroSlideDistance = 520f;
			viewStack = new List<CanvasGroup>();
			viewScales = new Dictionary<CanvasGroup, Vector3>();
			Columns = 3;
			CardSpacing = new Vector2(30f, 30f);
			settingsViewScale = Vector3.one;
			ScrollSpeed = 900f;
			prices = new Dictionary<string, string>();
			ownedSkus = new HashSet<string>();
			cards = new List<Card>();
			playWaiting = -1;
			shopViewScale = Vector3.one;
		}

		static GrahamVRLauncher()
		{
			// Rebuilt from native code (token 0x06000B8F, RVA 0x2FD1820)
			GrahamVRLauncher.StatusSpinner = new string[] { "|", "/", "-", "\\" };
		}
	}
}
