using System.Collections.Generic;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

namespace GrahamVR.Company
{
	[DisallowMultipleComponent]
	[AddComponentMenu("Graham Company/Graham Menu")]
	public class GrahamVRMenu : MonoBehaviourPunCallbacks, IOnEventCallback
	{
		public enum ToggleInput
		{
			LeftMenuButton = 0,
			Y = 1,
			X = 2,
			B = 3,
			A = 4
		}

		public enum TextGlow
		{
			None = 0,
			Soft = 1,
			Strong = 2
		}

		public const string MetaIdKey = "MetaID";

		public const string PlayFabIdKey = "PlayFabID";

		public const string MetaPfpKey = "MetaPfp";

		private const string HideIdsPref = "GrahamMenu.HideIds";

		private const string ColourPref = "Colour";

		public const byte KickEventCode = 151;

		[Header("Open / Close")]
		public ToggleInput toggleButton;

		public KeyCode editorToggleKey;

		public bool startOpen;

		[Header("Placement")]
		public Transform head;

		public Transform followRoot;

		public float distance;

		public bool followWhileOpen;

		public float followAngle;

		public float followSpeed;

		public float heightOffset;

		public float tiltDegrees;

		public float unitSize;

		[Header("Look")]
		public TMP_FontAsset font;

		public Material glowMaterial;

		public Material softGlowMaterial;

		public Sprite outlineSprite;

		public Sprite glowSprite;

		public Sprite radialSprite;

		public Sprite discSprite;

		public Sprite ringSprite;

		public Sprite fadeSprite;

		[Header("Text (used when the UI is built)")]
		public string logoText;

		public string menuTitle;

		public Sprite titleLogo;

		public string taglineText;

		public string footerText;

		[Header("Updates (PlayFab)")]
		public string motdKey;

		[Header("Character colours (Account tab)")]
		public List<Color> characterColors;

		[Header("GrahamVR Remote (moderators)")]
		public List<string> moderatorIds;

		public string moderatorsKey;

		[Header("Buttons")]
		public string handTag;

		public string buttonLayer;

		public AudioClip pressSound;

		public AudioClip openSound;

		[Range(0f, 1f)]
		public float hapticStrength;

		[SerializeField]
		[HideInInspector]
		private RectTransform panel;

		[SerializeField]
		[HideInInspector]
		private GrahamVRMenuButton[] tabs;

		[SerializeField]
		[HideInInspector]
		private GrahamVRMenuPage[] pages;

		[SerializeField]
		[HideInInspector]
		private int remotePageIndex;

		private const float Width = 720f;

		private const float Height = 480f;

		private const float TopBarY = 210f;

		private const float TopBarBottom = 180f;

		private const float FooterTop = -206f;

		private const float TabGap = 4f;

		private const float PressFront = 14f;

		private const float PressBack = 6f;

		private const float ButtonGlowReach = 10f;

		private const float BorderThickness = 1.5f;

		private CanvasGroup panelGroup;

		private CanvasGroup[] pageGroups;

		private AudioSource audioSource;

		private int currentPage;

		private int buttonLayerIndex;

		private float openAnimT;

		private float pageAnimT;

		private float pressLockUntil;

		private bool catchingUp;

		private float roomMessageTime;

		private bool toggleWasDown;

		private const string DistancePref = "GrahamMenu.Distance";

		private const float MinDistance = 0.3f;

		private const float MaxDistance = 0.65f;

		private float nextTick;

		private string publishedMetaId;

		private string publishedPlayFabId;

		private string publishedPictureUrl;

		private bool remoteTabShown;

		private readonly HashSet<string> titleModerators;

		private bool titleDataInFlight;

		private float nextTitleDataFetch;

		private float lastTitleDataFetch;

		public const float FooterRoom = 64f;

		public static GrahamVRMenu Instance { get; private set; }

		public bool IsOpen { get; private set; }

		public bool IsBuilt
		{
			get
			{
				// Rebuilt from native code (token 0x060013B0, RVA 0x30A19B8)
				return panel != null;
			}
		}

		public Transform PanelTransform
		{
			get
			{
				// Rebuilt from native code (token 0x060013B1, RVA 0x30A1A18)
				return panel;
			}
		}

		public float PanelHalfWidth
		{
			get
			{
				// Rebuilt from native code (token 0x060013B2, RVA 0x30A14AC)
				return unitSize * 360f;
			}
		}

		public GrahamVRMenuAvatars Avatars { get; private set; }

		public bool HideIds
		{
			get
			{
				// Rebuilt from native code (token 0x060013B6, RVA 0x30A1A38)
				return PlayerPrefs.GetInt("GrahamMenu.HideIds", 0) == 1;
			}
			set
			{
				// Rebuilt from native code (token 0x060013B7, RVA 0x30A1A8C)
				PlayerPrefs.SetInt("GrahamMenu.HideIds", (value ? 1 : 0));
				PlayerPrefs.Save();
			}
		}

		public bool HasCharacterColour
		{
			get
			{
				// Rebuilt from native code (token 0x060013B8, RVA 0x30A1AE0)
				return !System.String.IsNullOrEmpty(PlayerPrefs.GetString("Colour"));
			}
		}

		public Color CharacterColour
		{
			get
			{
				// Rebuilt from native code (token 0x060013B9, RVA 0x30A1B38)
				float num;
				float num2;
				float num3;
				float num4;
				var string2 = PlayerPrefs.GetString("Colour");
				if (System.String.IsNullOrEmpty(string2)) {
					num = 1f;
					num2 = 1f;
					num3 = 1f;
					num4 = 1f;
				} else {
					var color = JsonUtility.FromJson<Color>(string2);
					num = color.r;
					num2 = color.g;
					num3 = color.b;
					num4 = color.a;
				}
				return new Color(num, num2, num3, num4);
			}
		}

		public Sprite OutlineSprite
		{
			get
			{
				// Rebuilt from native code (token 0x060013BD, RVA 0x30A1E94)
				if (outlineSprite == null) {
					return GrahamVRMenuTheme.Outline;
				}
				return outlineSprite;
			}
		}

		public Sprite GlowSprite
		{
			get
			{
				// Rebuilt from native code (token 0x060013BE, RVA 0x30A1F34)
				if (glowSprite == null) {
					return GrahamVRMenuTheme.SoftGlow;
				}
				return glowSprite;
			}
		}

		public Sprite RadialSprite
		{
			get
			{
				// Rebuilt from native code (token 0x060013BF, RVA 0x30A1FD4)
				if (radialSprite == null) {
					return GrahamVRMenuTheme.Radial;
				}
				return radialSprite;
			}
		}

		public Sprite DiscSprite
		{
			get
			{
				// Rebuilt from native code (token 0x060013C0, RVA 0x30A2074)
				if (discSprite == null) {
					return GrahamVRMenuTheme.Disc;
				}
				return discSprite;
			}
		}

		public Sprite RingSprite
		{
			get
			{
				// Rebuilt from native code (token 0x060013C1, RVA 0x30A2114)
				if (ringSprite == null) {
					return GrahamVRMenuTheme.Ring;
				}
				return ringSprite;
			}
		}

		public Sprite FadeSprite
		{
			get
			{
				// Rebuilt from native code (token 0x060013C2, RVA 0x30A21B4)
				if (fadeSprite == null) {
					return GrahamVRMenuTheme.Fade;
				}
				return fadeSprite;
			}
		}

		public string RoomMessage { get; private set; }

		public bool RoomMessageIsError { get; private set; }

		public bool HasFreshRoomMessage
		{
			get
			{
				// Rebuilt from native code (token 0x060013C7, RVA 0x30A227C)
				bool flag;
				if (!System.String.IsNullOrEmpty(RoomMessage)) {
					flag = Time.unscaledTime - roomMessageTime < 6f;
				} else {
					flag = false;
				}
				return flag;
			}
		}

		public string Motd { get; private set; }

		public bool UpdatesLoaded { get; private set; }

		public bool UpdatesFailed { get; private set; }

		public bool IsPlayFabLoggedIn
		{
			get
			{
				// Rebuilt from native code (token 0x060013CE, RVA 0x30A22F8)
				return PlayFab.PlayFabClientAPI.IsClientLoggedIn();
			}
		}

		private Transform Head
		{
			get
			{
				// Rebuilt from native code (token 0x060013D9, RVA 0x30A5CDC)
				Transform transform;
				if (head == null) {
					if (Camera.main == null) {
						transform = null;
						return transform;
					}
					return Camera.main.transform;
				}
				transform = head;
				return transform;
			}
		}

		public string LocalPlayFabId
		{
			get
			{
				// Rebuilt from native code (token 0x060013EB, RVA 0x30A708C)
				return GrahamVR.Networking.GrahamVRPlayFab.PlayFabId;
			}
		}

		public string LocalMetaId
		{
			get
			{
				// Rebuilt from native code (token 0x060013EC, RVA 0x30A7114)
				string metaUserId;
				if (GrahamVR.Networking.GrahamVRMetaAuth.Instance == null) {
					metaUserId = null;
				} else {
					metaUserId = GrahamVR.Networking.GrahamVRMetaAuth.Instance.MetaUserId;
				}
				return metaUserId;
			}
		}

		public string LocalMetaName
		{
			get
			{
				// Rebuilt from native code (token 0x060013ED, RVA 0x30A71E4)
				string metaDisplayName;
				if (GrahamVR.Networking.GrahamVRMetaAuth.Instance == null) {
					metaDisplayName = null;
				} else {
					metaDisplayName = GrahamVR.Networking.GrahamVRMetaAuth.Instance.MetaDisplayName;
				}
				return metaDisplayName;
			}
		}

		public string LocalPictureUrl
		{
			get
			{
				// Rebuilt from native code (token 0x060013EE, RVA 0x30A72B4)
				string metaImageUrl;
				if (GrahamVR.Networking.GrahamVRMetaAuth.Instance == null) {
					metaImageUrl = null;
				} else {
					metaImageUrl = GrahamVR.Networking.GrahamVRMetaAuth.Instance.MetaImageUrl;
				}
				return metaImageUrl;
			}
		}

		private string LocalSmallPictureUrl
		{
			get
			{
				// Rebuilt from native code (token 0x060013EF, RVA 0x30A7384)
				string text;
				var instance = GrahamVR.Networking.GrahamVRMetaAuth.Instance;
				if (instance == null) {
					text = null;
				} else {
					text = (System.String.IsNullOrEmpty(instance.MetaSmallImageUrl) ? instance.MetaImageUrl : instance.MetaSmallImageUrl);
				}
				return text;
			}
		}

		public bool IsLocalModerator
		{
			get
			{
				// Rebuilt from native code (token 0x060013F5, RVA 0x30A68EC)
				return GrahamVR.Networking.GrahamVRModPass.LocalIsModerator;
			}
		}

		public Vector3 PanelEdge(bool right)
		{
			// Rebuilt from native code (token 0x060013B3, RVA 0x30A1474)
			return panel.TransformPoint(new Vector3((right ? 360f : -360f), 0, 0));
		}

		public void SetCharacterColour(Color colour)
		{
			// Rebuilt from native code (token 0x060013BA, RVA 0x30A1BC0)
			if (GrahamVR.Networking.GrahamVRNetworkManager.Manager == null) {
				PlayerPrefs.SetString("Colour", JsonUtility.ToJson((object)new Color(colour.r, colour.g, colour.b, 1f)));
				PlayerPrefs.Save();
				return;
			}
			GrahamVR.Networking.GrahamVRNetworkManager.SetColour(new Color(colour.r, colour.g, colour.b, 1f));
		}

		public Color RandomCharacterColour()
		{
			// Rebuilt from native code (token 0x060013BB, RVA 0x30A1D4C)
			float num;
			var num2 = 0f;
			var num3 = 0f;
			if (!this.HasCharacterColour) {
				num = 0;
			} else {
				Color.RGBToHSV(this.CharacterColour, out var num4, out num2, out num3);
				num = num4;
			}
			var num5 = UnityEngine.Random.Range(0.12f, 0.88f);
			var num6 = UnityEngine.Random.Range(0.55f, 1f);
			var num7 = UnityEngine.Random.Range(0.75f, 1f);
			return Color.HSVToRGB(((num + num5 - Mathf.Floor(num + num5)) < 0 ? 0 : (num + num5 - Mathf.Floor(num + num5) > 1f ? 1f : num + num5 - Mathf.Floor(num + num5))), num6, num7, true);
		}

		public string DisplayId(string id, bool isYours)
		{
			// Rebuilt from native code (token 0x060013BC, RVA 0x30A1E10)
			string text;
			if (!isYours || !this.HideIds) {
				text = (System.String.IsNullOrEmpty(id) ? "-" : id);
			} else {
				text = "Hidden";
			}
			return text;
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x060013CF, RVA 0x30A2348)
			if (GrahamVRMenu.Instance != null) {
				if (GrahamVRMenu.Instance != this) {
					Debug.LogWarning("[GrahamMenu] More than one GrahamMenu in the scene.");
				}
			}
			GrahamVRMenu.Instance = this;
			Avatars = new GrahamVRMenuAvatars(this);
			if (!this.IsBuilt) {
				BuildUI();
			} else {
				MakeFooterRoom();
			}
			Bind();
			var float2 = PlayerPrefs.GetFloat("GrahamMenu.Distance", 0.55f);
			distance = (float2 < 0.3f ? 0.3f : (float2 > 0.65f ? 0.65f : float2));
			SetOpen(startOpen, false);
		}

		public override void OnDisable()
		{
			// Rebuilt from native code (token 0x060013D0, RVA 0x30A410C)
			base.OnDisable();
			if (panel != null) {
				panel.gameObject.SetActive(false);
			}
			IsOpen = false;
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x060013D1, RVA 0x30A41A8)
			if (UnityEngine.Application.isPlaying) {
				if (panel != null) {
					Object.Destroy(panel.gameObject);
				}
			}
			if (Avatars != null) {
				Avatars.Clear();
			}
			if (GrahamVRMenu.Instance != this) return;
			GrahamVRMenu.Instance = null;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060013D2, RVA 0x30A4330)
			HandleToggleInput();
			if (!(!(Time.unscaledTime >= nextTick))) {
				nextTick = Time.unscaledTime + 1f;
				PublishIdsIfChanged();
				FetchTitleDataIfDue();
				UpdateRemoteTab();
			}
			if (!IsOpen) return;
			if (followWhileOpen) {
				FollowPlayer();
			}
			if (!(!(openAnimT < 1f))) {
				var unscaledDeltaTime = Time.unscaledDeltaTime;
				var local = (openAnimT + unscaledDeltaTime / 0.18f > 1f ? 1f : openAnimT + unscaledDeltaTime / 0.18f);
				openAnimT = local;
				panelGroup.alpha = 1f - (1f - local) * ((1f - local) * (1f - local));
				var local2 = (1f - (1f - local) * ((1f - local) * (1f - local)) > 1f ? 1f : 1f - (1f - local) * ((1f - local) * (1f - local))) * 0.060000002f;
				panel.localScale = new Vector3((1f - (1f - local) * ((1f - local) * (1f - local)) < 0 ? 0.94f : local2 + 0.94f) * unitSize * Vector3.one.x, Vector3.one.y * ((1f - (1f - local) * ((1f - local) * (1f - local)) < 0 ? 0.94f : local2 + 0.94f) * unitSize), Vector3.one.z * ((1f - (1f - local) * ((1f - local) * (1f - local)) < 0 ? 0.94f : local2 + 0.94f) * unitSize));
			}
			if (!(pageAnimT < 1f)) return;
			var unscaledDeltaTime2 = Time.unscaledDeltaTime;
			var local3 = 1f - (pageAnimT + unscaledDeltaTime2 / 0.35f > 1f ? 1f : pageAnimT + unscaledDeltaTime2 / 0.35f);
			pageAnimT = (pageAnimT + unscaledDeltaTime2 / 0.35f > 1f ? 1f : pageAnimT + unscaledDeltaTime2 / 0.35f);
			if (pageGroups != null) {
				if (pageGroups[currentPage] != null) {
					pageGroups[currentPage].alpha = 1f - local3 * (local3 * local3);
				}
			}
			((RectTransform)pages[currentPage].transform).anchoredPosition = new Vector2(0, (1f - (1f - local3 * (local3 * local3))) * -14f);
		}

		private static float EaseOut(float t)
		{
			// Rebuilt from native code (token 0x060013D3, RVA 0x30A5364)
			return 1f - (1f - t) * ((1f - t) * (1f - t));
		}

		private void Bind()
		{
			// Rebuilt from native code (token 0x060013D4, RVA 0x30A395C)
			LoadDefaults();
			panelGroup = panel.GetComponent<CanvasGroup>();
			var componentsInChildren = panel.GetComponentsInChildren<GrahamVRMenuButton>(true);
			int num;
			if (componentsInChildren.Length < 1) {
				num = 0;
			} else {
				var local = 0;
				do {
					componentsInChildren[local].menu = this;
					local++;
				} while (local < componentsInChildren.Length);
				num = 0;
			}
			while (num < tabs.Length) {
				int pageIndex = num;
				tabs[num].onPressed.AddListener(() => this.ShowPage(pageIndex, true));
				num++;
			}
			pageGroups = new CanvasGroup[pages.Length];
			var local2 = 4;
			var local3 = 32;
			CanvasGroup canvasGroup;
			while (local2 - 4 < (int)pages.Length) {
				var canvasGroupArray = pageGroups;
				if (pages[local2 - 4] == null) {
					canvasGroup = null;
				} else {
					var canvasGroup2 = pages[local2 - 4].GetComponent<CanvasGroup>();
					if ((object)canvasGroup2 != null) {
						canvasGroup = canvasGroup2;
					} else {
						canvasGroup = pages[local2 - 4].gameObject.AddComponent<CanvasGroup>();
					}
				}
				canvasGroupArray[local2 - 4] = canvasGroup;
				local2++;
				local3 += 8;
			}
			var local4 = 0x6C0B628;
			var local5 = 4;
			int num2 = 0;
			while (local5 - 4 < (int)pages.Length) {
				if (pages[local5 - 4] == null) {
					num2 = local4;
					local4 = num2;
					local5++;
					continue;
				}
				try {
					pages[local5 - 4].Bind(this);
					num2 = local4;
					local4 = num2;
					local5++;
				} catch (System.Exception exception) {
					Debug.LogException(exception, pages[local5 - 4]);
					num2 = 0x6C0E8A8;
					local4 = num2;
					local5++;
				}
			}
			audioSource = panel.GetComponent<AudioSource>();
			if (audioSource == null) {
				if (pressSound != null) {
					audioSource = panel.gameObject.AddComponent<AudioSource>();
					audioSource.playOnAwake = false;
					audioSource.spatialBlend = 1f;
				} else if (openSound != null) {
					audioSource = panel.gameObject.AddComponent<AudioSource>();
					audioSource.playOnAwake = false;
					audioSource.spatialBlend = 1f;
				}
			}
			UpdateRemoteTab();
			var transform = panel.Find("Distance Bar");
			if (transform == null) return;
			Destroy(transform.gameObject);
		}

		public void Toggle()
		{
			// Rebuilt from native code (token 0x060013D5, RVA 0x30A5704)
			SetOpen((!IsOpen), true);
		}

		public void SetOpen(bool open, bool playSound)
		{
			// Rebuilt from native code (token 0x060013D6, RVA 0x30A3FA8)
			IsOpen = open;
			if (!open) {
				panel.gameObject.SetActive(false);
				if (!playSound) return;
			} else {
				PlaceInFrontOfPlayer();
				panel.gameObject.SetActive(true);
				openAnimT = 0f;
				panelGroup.alpha = 0;
				pressLockUntil = Time.unscaledTime + 0.4f;
				ShowPage(currentPage, true);
				if (!playSound) {
					return;
				}
			}
			if (openSound == null) return;
			if (audioSource == null) return;
			audioSource.PlayOneShot(openSound);
		}

		private void HandleToggleInput()
		{
			// Rebuilt from native code (token 0x060013D7, RVA 0x30A45FC)
			var flag = ReadToggleButton();
			if (!(!flag || toggleWasDown)) {
				SetOpen((!IsOpen), true);
			}
			toggleWasDown = flag;
			var current = UnityEngine.InputSystem.Keyboard.current;
			if (current == null) return;
			if (editorToggleKey == KeyCode.None) return;
			UnityEngine.InputSystem.Key key = default;
			if (!System.Enum.TryParse<UnityEngine.InputSystem.Key>(((KeyCode)editorToggleKey).ToString(), true, out key)) return;
			if (key == UnityEngine.InputSystem.Key.None) return;
			if (!current[key].wasPressedThisFrame) return;
			SetOpen((!IsOpen), true);
		}

		private bool ReadToggleButton()
		{
			// Rebuilt from native code (token 0x060013D8, RVA 0x30A5BC0)
			InputFeatureUsage<bool> usage;
			switch (toggleButton) {
				case ToggleInput.A:
				case ToggleInput.X:
					usage = CommonUsages.primaryButton;
					break;
				case ToggleInput.B:
				case ToggleInput.Y:
					usage = CommonUsages.secondaryButton;
					break;
				default:
					usage = CommonUsages.menuButton;
					break;
			}
			var right = toggleButton == ToggleInput.B || toggleButton == ToggleInput.A;
			return GrahamVRPCInput.Button(right ? XRNode.RightHand : XRNode.LeftHand, usage);
		}

		private void PlaceInFrontOfPlayer()
		{
			// Rebuilt from native code (token 0x060013DA, RVA 0x30A5718)
			Transform followRoot2;
			Quaternion quaternion = default;
			Vector3 vector3 = default;
			var head2 = this.Head;
			if (head2 != null) {
				if (followRoot == null) {
					followRoot2 = GrahamVRMenu.FindFollowRoot(head2);
				} else {
					followRoot2 = followRoot;
				}
				panel.SetParent(followRoot2, false);
				InFrontOf(head2, out vector3, out quaternion);
				panel.SetPositionAndRotation(vector3, quaternion);
				panel.localScale = new Vector3(unitSize * Vector3.one.x, unitSize * Vector3.one.y, Vector3.one.z * unitSize);
				catchingUp = false;
				return;
			}
			Debug.LogWarning("[GrahamMenu] No head/camera found to place the menu in front of.");
		}

		private void InFrontOf(Transform h, out Vector3 position, out Quaternion rotation)
		{
			// Rebuilt from native code (token 0x060013DB, RVA 0x30A5E98)
			float z;
			float x;
			float y;
			var forward = h.forward;
			var z_3 = Vector3.up.z;
			if (z_3 * z_3 + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y) < Mathf.Epsilon) {
				z = forward.z;
				x = forward.x;
				y = forward.y;
			} else {
				z = forward.z - z_3 * (forward.z * z_3 + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / (z_3 * z_3 + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y));
				x = forward.x - Vector3.up.x * (forward.z * z_3 + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / (z_3 * z_3 + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y));
				y = forward.y - Vector3.up.y * (forward.z * z_3 + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / (z_3 * z_3 + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y));
			}
			float num;
			float num2;
			float num3;
			if (!(x * x + y * y + z * z < 0.001f)) {
				num = z;
				num2 = x;
				num3 = y;
			} else {
				var up = h.up;
				var z_4 = Vector3.up.z;
				if (z_4 * z_4 + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y) < Mathf.Epsilon) {
					num = up.z;
					num2 = up.x;
					num3 = up.y;
				} else {
					num = up.z - z_4 * (up.z * z_4 + (up.x * Vector3.up.x + up.y * Vector3.up.y)) / (z_4 * z_4 + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y));
					num2 = up.x - Vector3.up.x * (up.z * z_4 + (up.x * Vector3.up.x + up.y * Vector3.up.y)) / (z_4 * z_4 + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y));
					num3 = up.y - Vector3.up.y * (up.z * z_4 + (up.x * Vector3.up.x + up.y * Vector3.up.y)) / (z_4 * z_4 + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y));
				}
			}
			float z_2;
			float x_2;
			float y_2;
			if (!(Mathf.Sqrt(num * num + (num2 * num2 + num3 * num3)) > 1e-05f)) {
				z_2 = Vector3.zero.z;
				x_2 = Vector3.zero.x;
				y_2 = Vector3.zero.y;
			} else {
				z_2 = num / Mathf.Sqrt(num * num + (num2 * num2 + num3 * num3));
				x_2 = num2 / Mathf.Sqrt(num * num + (num2 * num2 + num3 * num3));
				y_2 = num3 / Mathf.Sqrt(num * num + (num2 * num2 + num3 * num3));
			}
			float num4;
			if (panel.parent == null) {
				num4 = 1f;
			} else {
				num4 = panel.parent.lossyScale.y;
			}
			var position2 = h.position;
			position = new Vector3(position2.x + num4 * (x_2 * distance + Vector3.up.x * heightOffset), position2.y + num4 * (y_2 * distance + Vector3.up.y * heightOffset), position2.z + num4 * (z_2 * distance + Vector3.up.z * heightOffset));
			var quaternion = Quaternion.LookRotation(new Vector3(x_2, y_2, z_2), Vector3.up);
			var quaternion2 = Quaternion.Euler(tiltDegrees, 0f, 0f);
			rotation = new Quaternion(quaternion2.x * quaternion.w + quaternion2.w * quaternion.x + quaternion2.z * quaternion.y - quaternion2.y * quaternion.z, quaternion2.y * quaternion.w + quaternion.y * quaternion2.w + quaternion.z * quaternion2.x - quaternion.x * quaternion2.z, quaternion2.z * quaternion.w + quaternion.z * quaternion2.w + quaternion.x * quaternion2.y - quaternion.y * quaternion2.x, quaternion2.w * quaternion.w - quaternion.x * quaternion2.x - quaternion.y * quaternion2.y - quaternion.z * quaternion2.z);
		}

		private void FollowPlayer()
		{
			// Rebuilt from native code (token 0x060013DC, RVA 0x30A4D14)
			var head2 = this.Head;
			if (head2 == null) return;
			Quaternion quaternion = default;
			Vector3 vector3 = default;
			InFrontOf(head2, out vector3, out quaternion);
			float num;
			float num2;
			float num3;
			float num4;
			float num5;
			float num6;
			float num7;
			float num8;
			float num9;
			float num10;
			float z;
			if (!catchingUp) {
				if (panel.parent == null) {
					num = 1f;
				} else {
					num = panel.parent.lossyScale.y;
				}
				var position = panel.position;
				z = position.z;
				var position2 = head2.position;
				num10 = position.y - position2.y;
				var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
				if (!(local < Mathf.Epsilon)) {
					var local2 = (position.z - position2.z) * Vector3.up.z + ((position.x - position2.x) * Vector3.up.x + (position.y - position2.y) * Vector3.up.y);
					num9 = position.x - position2.x - Vector3.up.x * local2 / local;
					z = position.y - position2.y - Vector3.up.y * local2 / local;
					num3 = position.x - position2.x - Vector3.up.x * local2 / local;
					num2 = position.y - position2.y - Vector3.up.y * local2 / local;
					num4 = position.z - position2.z - Vector3.up.z * local2 / local;
				} else {
					num9 = position.x - position2.x;
					z = position.y - position2.y;
					num3 = position.x - position2.x;
					num2 = position.y - position2.y;
					num4 = position.z - position2.z;
				}
				var z_2 = vector3.z;
				var position3 = head2.position;
				var y = vector3.y;
				var x = vector3.x;
				var local3 = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
				if (local3 < Mathf.Epsilon) {
					num5 = z_2 - position3.z;
					num6 = y - position3.y;
					num7 = x - position3.x;
				} else {
					var local4 = (z_2 - position3.z) * Vector3.up.z + ((x - position3.x) * Vector3.up.x + (y - position3.y) * Vector3.up.y);
					num5 = z_2 - position3.z - Vector3.up.z * local4 / local3;
					num6 = y - position3.y - Vector3.up.y * local4 / local3;
					num7 = x - position3.x - Vector3.up.x * local4 / local3;
				}
				var local5 = (num4 * num4 + (num3 * num3 + num2 * num2)) * (num5 * num5 + (num7 * num7 + num6 * num6));
				if (Mathf.Sqrt(local5) < 1e-15f) {
					num8 = 0;
				} else {
					num8 = (float)System.Math.Acos((double)(((num4 * num5 + (num3 * num7 + num2 * num6)) / Mathf.Sqrt(local5)) < -1f ? -1f : ((num4 * num5 + (num3 * num7 + num2 * num6)) / Mathf.Sqrt(local5) > 1f ? 1f : (num4 * num5 + (num3 * num7 + num2 * num6)) / Mathf.Sqrt(local5)))) * 57.29578f;
				}
				catchingUp = (!(Mathf.Abs((position.y - position2.y) / num - heightOffset) > 0.35f) ? (!(Mathf.Abs(Mathf.Sqrt(num4 * num4 + (num3 * num3 + num2 * num2)) / num - distance) > 0.35f) ? (num8 > followAngle) : true) : true);
				if ((!(Mathf.Abs((position.y - position2.y) / num - heightOffset) > 0.35f) ? (!(Mathf.Abs(Mathf.Sqrt(num4 * num4 + (num3 * num3 + num2 * num2)) / num - distance) > 0.35f) ? (num8 > followAngle ? 1 : 0) : 1) : 1) == 0) return;
			}
			var num12 = Mathf.Exp(-(followSpeed * Time.unscaledDeltaTime));
			var rectTransform = panel;
			var position4 = rectTransform.position;
			var y_2 = vector3.y;
			var z_3 = vector3.z;
			var x_2 = vector3.x;
			var y_3 = quaternion.y;
			num10 = quaternion.x;
			float num11 = quaternion.z;
			z = quaternion.w;
			var quaternion2 = Quaternion.Slerp(panel.rotation, new Quaternion(quaternion.x, y_3, quaternion.z, quaternion.w), 1f - num12);
			rectTransform.SetPositionAndRotation(new Vector3(position4.x + ((1f - num12) < 0 ? 0 : (1f - num12 > 1f ? 1f : 1f - num12)) * (x_2 - position4.x), position4.y + ((1f - num12) < 0 ? 0 : (1f - num12 > 1f ? 1f : 1f - num12)) * (y_2 - position4.y), position4.z + ((1f - num12) < 0 ? 0 : (1f - num12 > 1f ? 1f : 1f - num12)) * (z_3 - position4.z)), quaternion2);
			var unscaledTime = Time.unscaledTime;
			pressLockUntil = (pressLockUntil > (unscaledTime + 0.2f) ? pressLockUntil : unscaledTime + 0.2f);
			var position5 = panel.position;
			if (!((position5.z - z_3) * (position5.z - z_3) + ((position5.x - x_2) * (position5.x - x_2) + (position5.y - y_2) * (position5.y - y_2)) < 4e-04f)) return;
			var rotation = panel.rotation;
			var local6 = z * rotation.w + (num11 * rotation.z + (num10 * rotation.x + y_3 * rotation.y));
			if (!(System.Math.Min(Mathf.Abs(local6), 1f) > 0.999999f)) {
				var num13 = Mathf.Acos(System.Math.Min(Mathf.Abs(local6), 1f));
				if (!((num13 + num13) * 57.29578f < 2f)) return;
			}
			catchingUp = false;
		}

		private static Transform FindFollowRoot(Transform camera)
		{
			// Rebuilt from native code (token 0x060013DD, RVA 0x30A5DA8)
			Transform parent;
			if (camera.parent == null) {
				parent = null;
				return parent;
			}
			if (camera.parent.parent == null) {
				parent = camera.parent;
				return parent;
			}
			return camera.parent.parent;
		}

		public void ShowPage(int index, bool animate)
		{
			// Rebuilt from native code (token 0x060013DE, RVA 0x30A58D8)
			currentPage = (index < 0 ? 0 : (index < pages.Length - 1 ? index : pages.Length - 1));
			if (!((index < 0 ? 0 : (index < pages.Length - 1 ? index : pages.Length - 1)) != remotePageIndex || remoteTabShown)) {
				currentPage = 0;
			}
			for (int local = 0; local < pages.Length; local++) {
				pages[(int)local].gameObject.SetActive(local == currentPage);
				tabs[(int)local].Selected = local == currentPage;
				((RectTransform)pages[(int)local].transform).anchoredPosition = Vector2.zero;
				if (pageGroups != null) {
					if (pageGroups[(int)local] != null) {
						pageGroups[(int)local].alpha = 1f;
					}
				}
			}
			pageAnimT = (animate ? 0 : 1f);
			if (pageGroups != null) {
				if (pageGroups[currentPage] != null) {
					pageGroups[currentPage].alpha = (animate ? 0 : 1f);
				}
			}
			var unscaledTime = Time.unscaledTime;
			pressLockUntil = (pressLockUntil > (unscaledTime + 0.25f) ? pressLockUntil : unscaledTime + 0.25f);
		}

		public bool RemoveTab(string tabName)
		{
			// Rebuilt from native code (token 0x060013DF, RVA 0x30A6360)
			GrahamVRMenuPage grahamVRMenuPage = default;
			bool flag = default;
			if (!(tabs == null || pages == null)) {
				var index = System.Array.FindIndex<GrahamVRMenuButton>(tabs, t => {
					if (t == null) {
						return false;
					}
					return t.name == tabName + " Tab";
				});
				if ((index & (1L << 31)) == 0) {
					var list = new List<GrahamVRMenuButton>(tabs);
					var list2 = new List<GrahamVRMenuPage>(pages);
					var grahamVRMenuButton = list[index];
					if (index >= list2.Count) {
						grahamVRMenuPage = null;
					} else {
						grahamVRMenuPage = list2[index];
					}
					list.RemoveAt(index);
					if (!(index >= list2.Count)) {
						list2.RemoveAt(index);
					}
					tabs = list.ToArray();
					pages = list2.ToArray();
					if (remotePageIndex <= index) {
					} else {
						remotePageIndex = remotePageIndex - 1;
					}
					if ((bool)grahamVRMenuButton) {
						Object.DestroyImmediate(grahamVRMenuButton.gameObject);
					}
					if ((bool)grahamVRMenuPage) {
						Object.DestroyImmediate(grahamVRMenuPage.gameObject);
					}
					LayoutTabs();
					for (int local = 4; (local - 4) < pages.Length; local++) {
						pages[local - 4].gameObject.SetActive(local == 4);
						tabs[local - 4].Selected = local == 4;
						tabs[local - 4].SnapVisuals();
					}
					currentPage = 0;
					flag = true;
					return flag;
				}
			}
			flag = false;
			return flag;
		}

		private void LayoutTabs()
		{
			// Rebuilt from native code (token 0x060013E0, RVA 0x30A67A4)
			if (tabs.Length < 1) return;
			var num2 = 340f;
			var length = tabs.Length;
			float num;
			while (true) {
				if (!tabs[length - 1].gameObject.activeSelf) {
					num = num2;
				} else {
					var rectTransform = (RectTransform)tabs[length - 1].transform;
					var sizeDelta = rectTransform.sizeDelta;
					rectTransform.anchoredPosition = new Vector2(num2 + sizeDelta.x * -0.5f, rectTransform.anchoredPosition.y);
					num = num2 - (sizeDelta.x + 4f);
				}
				if (length - 1 > 0) {
					num2 = num;
					length--;
					continue;
				}
				break;
			}
		}

		private void UpdateRemoteTab()
		{
			// Rebuilt from native code (token 0x060013E1, RVA 0x30A4C48)
			if (remotePageIndex < 0) return;
			if (remotePageIndex >= tabs.Length) return;
			var isLocalModerator = this.IsLocalModerator;
			if (remoteTabShown == isLocalModerator) return;
			remoteTabShown = isLocalModerator;
			tabs[remotePageIndex].gameObject.SetActive(isLocalModerator);
			LayoutTabs();
			if (isLocalModerator) return;
			if (!IsOpen) return;
			if (currentPage != remotePageIndex) return;
			ShowPage(0, true);
		}

		public void LockPresses(float seconds)
		{
			// Rebuilt from native code (token 0x060013E2, RVA 0x30A693C)
			var unscaledTime = Time.unscaledTime;
			pressLockUntil = (pressLockUntil > (unscaledTime + seconds) ? pressLockUntil : unscaledTime + seconds);
		}

		public bool TryBeginPress()
		{
			// Rebuilt from native code (token 0x060013E3, RVA 0x30A6974)
			if (!IsOpen) {
				return false;
			}
			bool flag;
			if (!(Time.unscaledTime < pressLockUntil)) {
				pressLockUntil = Time.unscaledTime + 0.12f;
				flag = true;
			} else {
				flag = false;
			}
			return flag;
		}

		public void PlayPressFeedback(bool leftHand)
		{
			// Rebuilt from native code (token 0x060013E4, RVA 0x30A69CC)
			if (!(hapticStrength > 0)) return;
			var deviceAtXRNode = UnityEngine.XR.InputDevices.GetDeviceAtXRNode((!leftHand ? UnityEngine.XR.XRNode.RightHand : UnityEngine.XR.XRNode.LeftHand));
			deviceAtXRNode.SendHapticImpulse(0, hapticStrength, 0.04f);
		}

		public void JoinCode(string code)
		{
			// Rebuilt from native code (token 0x060013E5, RVA 0x30A6A28)
			if (GrahamVR.Networking.GrahamVRNetworkManager.Manager != null) {
				if (!PhotonNetwork.InRoom || !(PhotonNetwork.CurrentRoom.Name == code)) {
					RoomMessage = "Joining " + code + "...";
					RoomMessageIsError = false;
					roomMessageTime = Time.unscaledTime;
					GrahamVR.Networking.GrahamVRNetworkManager.JoinRoomByCode(code); return;
				}
				RoomMessage = "You're already in " + code;
				RoomMessageIsError = false;
			} else {
				RoomMessage = "No GrahamNetworkManager in this scene";
				RoomMessageIsError = true;
			}
			roomMessageTime = Time.unscaledTime;
		}

		public void LeaveToPublic()
		{
			// Rebuilt from native code (token 0x060013E6, RVA 0x30A6C90)
			if (GrahamVR.Networking.GrahamVRNetworkManager.Manager != null) {
				RoomMessage = "Finding a public room...";
				RoomMessageIsError = false;
				roomMessageTime = Time.unscaledTime;
				GrahamVR.Networking.GrahamVRNetworkManager.JoinPublicRoom(); return;
			}
			RoomMessage = "No GrahamNetworkManager in this scene";
			RoomMessageIsError = true;
			roomMessageTime = Time.unscaledTime;
		}

		public void LeaveRoom()
		{
			// Rebuilt from native code (token 0x060013E7, RVA 0x30A6DE4)
			if (!PhotonNetwork.IsConnected) {
				RoomMessage = "You're not in a room";
				RoomMessageIsError = false;
				roomMessageTime = Time.unscaledTime;
				return;
			}
			RoomMessage = "You left the room";
			RoomMessageIsError = false;
			roomMessageTime = Time.unscaledTime;
			GrahamVR.Networking.GrahamVRNetworkManager.GoOffline();
		}

		public void PostRoomMessage(string message, bool isError = false)
		{
			// Rebuilt from native code (token 0x060013E8, RVA 0x30A6C58)
			RoomMessage = message;
			RoomMessageIsError = isError;
			roomMessageTime = Time.unscaledTime;
		}

		public override void OnJoinedRoom()
		{
			// Rebuilt from native code (token 0x060013E9, RVA 0x30A6EDC)
			publishedPictureUrl = null;
			publishedPlayFabId = null;
			publishedMetaId = null;
			nextTick = 0f;
			RoomMessage = "Joined " + PhotonNetwork.CurrentRoom.Name;
			RoomMessageIsError = false;
			roomMessageTime = Time.unscaledTime;
		}

		public override void OnJoinRoomFailed(short returnCode, string message)
		{
			// Rebuilt from native code (token 0x060013EA, RVA 0x30A6FB4)
			string text;
			if ((returnCode & 0xFFFF) == 0x7FFC) {
				text = "That room is closed";
			} else {
				if ((returnCode & 0xFFFF) != 0x7FFD) {
					RoomMessage = "Couldn't join: " + message;
					RoomMessageIsError = true;
					roomMessageTime = Time.unscaledTime;
					return;
				}
				text = "That room is full";
			}
			RoomMessage = text;
			RoomMessageIsError = true;
			roomMessageTime = Time.unscaledTime;
		}

		private void PublishIdsIfChanged()
		{
			// Rebuilt from native code (token 0x060013F0, RVA 0x30A4764)
			if (PhotonNetwork.LocalPlayer == null) return;
			var localMetaId = this.LocalMetaId;
			var localPlayFabId = this.LocalPlayFabId;
			var localSmallPictureUrl = this.LocalSmallPictureUrl;
			if (localMetaId == publishedMetaId) {
				if (localPlayFabId == publishedPlayFabId) {
					if (localSmallPictureUrl == publishedPictureUrl) return;
				}
			}
			var hashtable = new Hashtable();
			if (!System.String.IsNullOrEmpty(localMetaId)) {
				hashtable["MetaID"] = localMetaId;
			}
			if (!System.String.IsNullOrEmpty(localSmallPictureUrl)) {
				hashtable["MetaPfp"] = localSmallPictureUrl;
			}
			if (hashtable.Count == 0) return;
			PhotonNetwork.LocalPlayer.SetCustomProperties(hashtable, null, null);
			publishedMetaId = localMetaId;
			publishedPlayFabId = localPlayFabId;
			publishedPictureUrl = localSmallPictureUrl;
		}

		public static string GetPlayerProperty(Player player, string key)
		{
			// Rebuilt from native code (token 0x060013F1, RVA 0x30A7448)
			string text;
			object obj = default;
			if (player != null) {
				if (player.CustomProperties == null) {
					text = null;
					return text;
				}
				if (player.CustomProperties.TryGetValue(key, out obj)) {
					if (obj == null) {
						text = null;
						return text;
					}
					text = obj.ToString();
					return text;
				}
			}
			text = null;
			return text;
		}

		public void RequestUpdates()
		{
			// Rebuilt from native code (token 0x060013F2, RVA 0x30A74D4)
			if (!(Time.unscaledTime - lastTitleDataFetch > 60f)) return;
			nextTitleDataFetch = 0f;
		}

		private void FetchTitleDataIfDue()
		{
			// Rebuilt from native code (token 0x060013F3, RVA 0x30A4964)
			if (titleDataInFlight) return;
			if (Time.unscaledTime < nextTitleDataFetch) return;
			if (!this.IsPlayFabLoggedIn) return;
			var list = new List<string>();
			if (!System.String.IsNullOrEmpty(motdKey)) {
				list.Add(motdKey);
			}
			if (!System.String.IsNullOrEmpty(moderatorsKey)) {
				list.Add(moderatorsKey);
			}
			if (list.Count == 0) return;
			titleDataInFlight = true;
			lastTitleDataFetch = Time.unscaledTime;
			nextTitleDataFetch = Time.unscaledTime + 300f;
			PlayFab.PlayFabClientAPI.GetTitleData(new PlayFab.ClientModels.GetTitleDataRequest { Keys = list }, result => {
				string text = default;
				string text2 = default;
				string text3 = default;
				string text4 = default;
				text3 = default; text4 = default;
				titleDataInFlight = false;
				var text5 = motdKey;
				UpdatesLoaded = true; UpdatesFailed = false;
				if (System.String.IsNullOrEmpty(text5)) {
					text = null;
				} else if (result.Data == null) {
					text = null;
				} else {
					result.Data.TryGetValue(motdKey, out text4);
					text = text4;
				}
				if (!System.String.IsNullOrEmpty(text)) {
					text2 = text4.Replace("\\n", "\n").Trim();
				} else {
					text2 = "";
				}
				Motd = text2;
				titleModerators.Clear();
				if (!(System.String.IsNullOrEmpty(moderatorsKey) || result.Data == null)) {
					if (result.Data.TryGetValue(moderatorsKey, out text3)) {
						if (!System.String.IsNullOrEmpty(text3)) {
							var array = new char[] { ',', ';', '\u000A', ' ', '\u0009', '"', '[', ']' };
							var array2 = text3.Split(array);
							if (!(array2.Length < 1)) {
								var local = 0;
								var num = array2.Length & 0xFFFFFFFF;
								while (true) {
									var text6 = array2[local];
									if (!System.String.IsNullOrWhiteSpace(text6)) {
										titleModerators.Add(text6.Trim());
									}
									if (local + 1 < (int)array2.Length) {
										local = local + 1; num = array2.Length;
										continue;
									}
									break;
								}
							}
						}
					}
				}
				UpdateRemoteTab();
			}, error => {
				titleDataInFlight = false;
				UpdatesFailed = true;
				nextTitleDataFetch = Time.unscaledTime + 30f;
				Debug.LogWarning("[GrahamMenu] Couldn't load title data: " + error.GenerateErrorReport());
			}, null, null);
		}

		public bool IsModeratorId(string id)
		{
			// Rebuilt from native code (token 0x060013F4, RVA 0x30A7508)
			if (string.IsNullOrWhiteSpace(id)) return false;
			var trimmed = id.Trim();
			if (titleModerators.Contains(trimmed)) return true;
			foreach (var moderator in moderatorIds) {
				if (string.IsNullOrWhiteSpace(moderator)) continue;
				if (string.Equals(moderator.Trim(), trimmed, System.StringComparison.OrdinalIgnoreCase)) return true;
			}
			return false;
		}

		public bool IsModerator(Player player)
		{
			// Rebuilt from native code (token 0x060013F6, RVA 0x30A76E4)
			return GrahamVR.Networking.GrahamVRModPass.IsModerator(player);
		}

		public bool KickPlayer(Player target)
		{
			// Rebuilt from native code (token 0x060013F7, RVA 0x30A773C)
			bool flag;
			if (target == null) {
				flag = false;
				return flag;
			}
			if (!this.IsLocalModerator) {
				flag = false;
				return flag;
			}
			if (!target.IsLocal) {
				if (PhotonNetwork.InRoom) {
					var obj = (object)target.ActorNumber;
					var raiseEventOptions = new RaiseEventOptions();
					raiseEventOptions.TargetActors = new int[] { target.ActorNumber };
					flag = PhotonNetwork.RaiseEvent((byte)0x97, obj, raiseEventOptions, SendOptions.SendReliable);
					return flag;
				}
			}
			flag = false;
			return flag;
		}

		public void OnEvent(EventData photonEvent)
		{
			// Rebuilt from native code (token 0x060013F8, RVA 0x30A78C0)
			if (photonEvent.Code != 0x97) return;
			if (!PhotonNetwork.InRoom) return;
			var player = PhotonNetwork.CurrentRoom.GetPlayer(photonEvent.Sender, false);
			string nickName;
			if (!IsModerator(player)) {
				if (player == null) {
					nickName = null;
				} else {
					nickName = player.NickName;
				}
				var text = "[GrahamMenu] Ignored a kick from " + (nickName == null ? "unknown" : nickName) + " (not a moderator).";
				Debug.LogWarning(text);
				return;
			}
			Debug.Log("[GrahamMenu] Kicked by moderator " + player.NickName + ".");
			RoomMessage = "You were kicked by a moderator";
			RoomMessageIsError = true;
			roomMessageTime = Time.unscaledTime;
			PhotonNetwork.Disconnect();
		}

		private void LoadDefaults()
		{
			// Rebuilt from native code (token 0x060013F9, RVA 0x30A537C)
			if (font == null) {
				font = UnityEngine.Resources.Load<TMP_FontAsset>("KodeMono-VariableFont_wght SDF");
			}
			if (font == null) {
				Debug.LogWarning("[GrahamMenu] Kode Mono font asset not found, using the TMP default font.");
				font = TMP_Settings.defaultFontAsset;
			}
			if (glowMaterial == null) {
				glowMaterial = UnityEngine.Resources.Load<Material>("GrahamMenu/KodeMono Glow");
			}
			if (softGlowMaterial == null) {
				softGlowMaterial = UnityEngine.Resources.Load<Material>("GrahamMenu/KodeMono Glow Soft");
			}
			if (glowMaterial != null) {
				if (glowMaterial.mainTexture != font.material.mainTexture) {
					glowMaterial = null;
				}
			}
			if (softGlowMaterial != null) {
				if (softGlowMaterial.mainTexture != font.material.mainTexture) {
					softGlowMaterial = null;
				}
			}
			var num = LayerMask.NameToLayer(buttonLayer);
			buttonLayerIndex = num;
			if (num >= 0) return;
			buttonLayerIndex = this.gameObject.layer;
		}

		public void BuildUI()
		{
			// Rebuilt from native code (token 0x060013FA, RVA 0x30A2570)
			LoadDefaults();
			if (panel != null) {
				if (Application.isPlaying) {
					Destroy(panel.gameObject);
				} else {
					DestroyImmediate(panel.gameObject);
				}
			}
			var root = new GameObject("Graham Menu UI", typeof(RectTransform)) { layer = gameObject.layer };
			panel = (RectTransform)root.transform;
			panel.SetParent(transform, false);
			panel.sizeDelta = new Vector2(720f, 480f);
			panel.localScale = Vector3.one * unitSize;
			var canvas = root.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.WorldSpace;
			canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
			var group = root.AddComponent<CanvasGroup>();
			group.interactable = false;
			group.blocksRaycasts = false;
			var body = root.AddComponent<Rigidbody>();
			body.isKinematic = true;
			body.useGravity = false;
			var glow = CreateImage("Glow", panel, GlowSprite, GrahamVRMenuTheme.WithAlpha(GrahamVRMenuTheme.Cyan, 0.22f));
			MakeSliced(glow, 0.8f);
			Stretch(glow.rectTransform, 30f);
			CreateImage("Background", panel, null, GrahamVRMenuTheme.Background);
			Place(CreateImage("Bloom", panel, RadialSprite, GrahamVRMenuTheme.WithAlpha(GrahamVRMenuTheme.Cyan, 0.07f)).rectTransform, new Vector2(0f, 70f), new Vector2(700f, 380f));
			MakeSliced(CreateImage("Border", panel, OutlineSprite, GrahamVRMenuTheme.Line), 1.3333334f);
			Place(CreateImage("Logo Glow", panel, RadialSprite, GrahamVRMenuTheme.WithAlpha(GrahamVRMenuTheme.Cyan, 0.12f)).rectTransform, new Vector2(-294f, 210f), new Vector2(150f, 70f));
			CreateText("Logo", panel, logoText, new Vector2(-278f, 210f), new Vector2(120f, 44f), 22f, GrahamVRMenuTheme.Cyan, TextAlignmentOptions.Left, TextGlow.Strong, true).characterSpacing = 6f;
			var names = new string[] { "Updates", "Room", "Wardrobe", "Camera", "Settings", "Account" };
			tabs = new GrahamVRMenuButton[names.Length];
			for (var i = 0; i < names.Length; i++) {
				tabs[i] = CreateButton(names[i] + " Tab", panel, names[i], new Vector2(0f, 210f), new Vector2(Mathf.Ceil(names[i].Length * 8.32f + 16f), 44f), GrahamVRMenuButton.Style.Tab, 13f);
			}
			LayoutTabs();
			CreateLine("Top Bar Line", panel, new Vector2(0f, 180f), new Vector2(720f, 1.5f), GrahamVRMenuTheme.Line);
			CreateLine("Footer Line", panel, new Vector2(0f, -206f), new Vector2(720f, 1.5f), GrahamVRMenuTheme.Line);
			CreateText("Footer", panel, footerText, new Vector2(0f, -223f), new Vector2(680f, 24f), 11f, GrahamVRMenuTheme.CyanFaint, TextAlignmentOptions.Center, TextGlow.None, false).characterSpacing = 6f;
			var content = CreateRect("Pages", panel, new Vector2(0f, -13f), new Vector2(720f, 386f));
			pages = new GrahamVRMenuPage[] {
				AddPage<GrahamVRMenuUpdatesPage>(content, "Updates"),
				AddPage<GrahamVRMenuRoomPage>(content, "Room"),
				AddPage<GrahamVRMenuWardrobePage>(content, "Wardrobe"),
				AddPage<GrahamVRMenuCameraPage>(content, "Camera"),
				AddPage<GrahamVRMenuSettingsPage>(content, "Settings"),
				AddPage<GrahamVRMenuAccountPage>(content, "Account")
			};
			remotePageIndex = -1;
			for (var i = 0; i < pages.Length; i++) {
				pages[i].gameObject.SetActive(i == 0);
				tabs[i].Selected = i == 0;
				tabs[i].SnapVisuals();
			}
			currentPage = 0;
			MakeFooterRoom();
		}

		public void MakeFooterRoom()
		{
			// Rebuilt from native code (token 0x060013FB, RVA 0x30A33B8)
			if (panel == null) return;
			if (panel.sizeDelta.y > 481f) return;
			panel.sizeDelta = new Vector2(720f, 544f);
			var localPosition = panel.localPosition;
			var vector3 = panel.localRotation * Vector3.up;
			var localScale = panel.localScale;
			panel.localPosition = new Vector3(localPosition.x - vector3.x * (localScale.y * 32f), localPosition.y - vector3.y * (localScale.y * 32f), localPosition.z - vector3.z * (localScale.y * 32f));
			foreach (var current in panel) {
				var rectTransform3 = (RectTransform)current;
				var anchorMin = rectTransform3.anchorMin;
				var anchorMax = rectTransform3.anchorMax;
				if (!(!((anchorMin.x - anchorMax.x) * (anchorMin.x - anchorMax.x) + (anchorMin.y - anchorMax.y) * (anchorMin.y - anchorMax.y) < 9.9999994e-11f))) {
					var anchoredPosition = rectTransform3.anchoredPosition;
					rectTransform3.anchoredPosition = new Vector2(anchoredPosition.x + 0, anchoredPosition.y + 32f);
				}
			}
			var transform = panel.Find("Footer Line");
			RectTransform rectTransform;
			if ((object)transform == null) {
				rectTransform = null;
			} else {
				rectTransform = (transform.GetType() == typeof(RectTransform) ? (RectTransform)transform : null);
			}
			if (rectTransform != null) {
				rectTransform.anchoredPosition = new Vector2(0, -238f);
			}
			var transform2 = panel.Find("Footer");
			RectTransform rectTransform2;
			if ((object)transform2 == null) {
				rectTransform2 = null;
			} else {
				rectTransform2 = (transform2.GetType() == typeof(RectTransform) ? (RectTransform)transform2 : null);
			}
			if (rectTransform2 == null) return;
			rectTransform2.anchoredPosition = new Vector2(0, -255f);
		}

		private T AddPage<T>(RectTransform content, string pageName) where T : GrahamVRMenuPage
		{
			// Rebuilt from native code (token 0x060013FC, RVA 0x35747F8)
			var rect = CreateRect(pageName + " Page", content, Vector2.zero, content.sizeDelta);
			var canvasGroup = rect.gameObject.AddComponent<CanvasGroup>();
			canvasGroup.interactable = false;
			canvasGroup.blocksRaycasts = false;
			var t = rect.gameObject.AddComponent<T>();
			t.Build(this, false);
			return t;
		}

		public bool RebuildPage<T>() where T : GrahamVRMenuPage
		{
			// Rebuilt from native code (token 0x060013FD, RVA 0x3574964)
			bool flag;
			if (pages == null) {
				flag = false;
				return flag;
			}
			LoadDefaults();
			if (pages.Length < 1) {
				flag = false;
				return flag;
			}
			var local = 0;
			var num = pages.Length & 0xFFFFFFFF;
			GrahamVRMenuPage grahamVRMenuPage;
			while (true) {
				grahamVRMenuPage = pages[local];
				if ((grahamVRMenuPage as T) != null) {
					break;
				}
				if (local + 1 < (int)pages.Length) {
					local++;
					num = pages.Length;
					continue;
				}
				flag = false;
				return flag;
			}
			var childCount = grahamVRMenuPage.transform.childCount;
			if (childCount < 1) {
				grahamVRMenuPage.Build(this, false);
				flag = true;
				return flag;
			}
			var num2 = childCount;
			do {
				var child = grahamVRMenuPage.transform.GetChild(num2 - 1);
				if (!UnityEngine.Application.isPlaying) {
					Object.DestroyImmediate(child.gameObject);
				} else {
					Object.Destroy(child.gameObject);
				}
				num2--;
			} while (num2 > 0);
			grahamVRMenuPage.Build(this, false);
			flag = true;
			return flag;
		}

		public RectTransform CreateRect(string objectName, Transform parent, Vector2 center, Vector2 size)
		{
			// Rebuilt from native code (token 0x060013FE, RVA 0x30A83A4)
			var typeArray = new System.Type[] { typeof(RectTransform) };
			var rectTransform = (RectTransform)new GameObject(objectName, typeArray) { layer = this.gameObject.layer }.transform;
			rectTransform.SetParent(parent, false);
			GrahamVRMenu.Place(rectTransform, center, size);
			return rectTransform;
		}

		public Image CreateImage(string objectName, Transform parent, Sprite sprite, Color color)
		{
			// Rebuilt from native code (token 0x060013FF, RVA 0x30A7B04)
			var rect = CreateRect(objectName, parent, Vector2.zero, Vector2.zero);
			GrahamVRMenu.Stretch(rect, 0);
			var image = rect.gameObject.AddComponent<UnityEngine.UI.Image>();
			image.sprite = sprite;
			image.color = color;
			image.raycastTarget = false;
			return image;
		}

		public Image CreateLine(string objectName, Transform parent, Vector2 center, Vector2 size, Color color)
		{
			// Rebuilt from native code (token 0x06001400, RVA 0x30A8334)
			var image = CreateImage(objectName, parent, null, color);
			GrahamVRMenu.Place(image.rectTransform, center, size);
			return image;
		}

		public TextMeshProUGUI CreateText(string objectName, Transform parent, string text, Vector2 center, Vector2 size, float fontSize, Color color, TextAlignmentOptions alignment = TextAlignmentOptions.Center, TextGlow glow = TextGlow.None, bool bold = false)
		{
			// Rebuilt from native code (token 0x06001401, RVA 0x30A7E00)
			var label = CreateRect(objectName, parent, center, size).gameObject.AddComponent<TextMeshProUGUI>();
			label.font = font;
			label.fontSharedMaterial = MaterialFor(glow);
			label.text = text;
			label.fontSize = fontSize;
			label.color = color;
			label.alignment = alignment;
			label.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
			label.textWrappingMode = TextWrappingModes.NoWrap;
			label.overflowMode = TextOverflowModes.Ellipsis;
			label.raycastTarget = false;
			return label;
		}

		public Material MaterialFor(TextGlow glow)
		{
			// Rebuilt from native code (token 0x06001402, RVA 0x30A8584)
			Material material2;
			if (glow == TextGlow.Strong) {
				material2 = glowMaterial;
			} else if (glow != TextGlow.Soft) {
				material2 = null;
			} else {
				material2 = softGlowMaterial;
			}
			if (material2 != null) {
				return material2;
			}
			return font.material;
		}

		public void AddFrame(RectTransform box, out Image glow, out Image fill, out Image border)
		{
			// Rebuilt from native code (token 0x06001403, RVA 0x30A8628)
			glow = CreateImage("Glow", box, this.GlowSprite, new Color(0, 0, 0, 0));
			GrahamVRMenu.MakeSliced(glow, 2.4f);
			GrahamVRMenu.Stretch(glow.rectTransform, 10f);
			fill = CreateImage("Fill", box, null, new Color(0, 0, 0, 0));
			border = CreateImage("Border", box, this.OutlineSprite, GrahamVRMenuTheme.Line);
			GrahamVRMenu.MakeSliced(border, 1.3333334f);
		}

		public GrahamVRMenuButton CreateButton(string objectName, Transform parent, string text, Vector2 center, Vector2 size, GrahamVRMenuButton.Style style, float fontSize)
		{
			// Rebuilt from native code (token 0x06001404, RVA 0x30A7FC0)
			var rect = CreateRect(objectName, parent, center, size);
			rect.gameObject.layer = buttonLayerIndex;
			var grahamVRMenuButton = rect.gameObject.AddComponent<GrahamVRMenuButton>();
			grahamVRMenuButton.HandTag = handTag;
			grahamVRMenuButton.menu = this;
			grahamVRMenuButton.style = style;
			var boxCollider = rect.GetComponent<BoxCollider>();
			boxCollider.isTrigger = true;
			boxCollider.size = new Vector3(size.x, size.y, 20f);
			boxCollider.center = new Vector3(0, 0, -4f);
			if (style == GrahamVRMenuButton.Style.Tab) {
				grahamVRMenuButton.fill = CreateImage("Fill", rect, null, new Color(0, 0, 0, 0));
				grahamVRMenuButton.underline = CreateLine("Underline", rect, new Vector2(0, -15f), new Vector2(size.x + -24f, 2f), new Color(0, 0, 0, 0));
			} else {
				AddFrame(rect, out grahamVRMenuButton.glow, out grahamVRMenuButton.fill, out grahamVRMenuButton.border);
			}
			grahamVRMenuButton.label = CreateText("Label", rect, text, Vector2.zero, new Vector2(size.x + -12f, size.y), fontSize, GrahamVRMenuTheme.CyanSoft, TextAlignmentOptions.Center, ((TextGlow)(style == GrahamVRMenuButton.Style.Primary ? 1 : 0)), false);
			grahamVRMenuButton.label.characterSpacing = 4f;
			grahamVRMenuButton.SetLabelMaterials(MaterialFor((TextGlow)(style == GrahamVRMenuButton.Style.Primary ? 1 : 0)), MaterialFor(TextGlow.Soft));
			grahamVRMenuButton.SnapVisuals();
			return grahamVRMenuButton;
		}

		public void CreatePager(Transform parent, float y, out GrahamVRMenuButton prev, out TextMeshProUGUI label, out GrahamVRMenuButton next)
		{
			// Rebuilt from native code (token 0x06001405, RVA 0x30A87C0)
			prev = CreateButton("Prev Page", parent, "<", new Vector2(232f, y), new Vector2(44f, 32f), GrahamVRMenuButton.Style.Card, 16f);
			label = CreateText("Page", parent, "1/3", new Vector2(284f, y), new Vector2(52f, 20f), 13f, GrahamVRMenuTheme.CyanSoft, TextAlignmentOptions.Center, TextGlow.None, false);
			next = CreateButton("Next Page", parent, ">", new Vector2(336f, y), new Vector2(44f, 32f), GrahamVRMenuButton.Style.Card, 16f);
		}

		public static int UpdatePager(int page, int itemCount, int perPage, GrahamVRMenuButton prev, TextMeshProUGUI label, GrahamVRMenuButton next)
		{
			// Rebuilt from native code (token 0x06001406, RVA 0x30A89BC)
			var local = (Mathf.Ceil((float)itemCount / (float)perPage) != float.PositiveInfinity ? (Mathf.CeilToInt((float)itemCount / (float)perPage) > 1 ? Mathf.CeilToInt((float)itemCount / (float)perPage) : 1) : 1) - 1;
			var num2 = (page < 0 ? 0 : (page < local ? page : local)) + 1;
			int num = (Mathf.Ceil((float)itemCount / (float)perPage) != float.PositiveInfinity ? (Mathf.CeilToInt((float)itemCount / (float)perPage) > 1 ? Mathf.CeilToInt((float)itemCount / (float)perPage) : 1) : 1);
			label.text = num2.ToString() + "/" + num.ToString();
			prev.Interactable = (page < 0 ? 0 : (page < local ? page : local)) > 0;
			next.Interactable = (page < 0 ? 0 : (page < local ? page : local)) < num - 1;
			return (page < 0 ? 0 : (page < local ? page : local));
		}

		public GrahamAvatarView CreateAvatar(Transform parent, Vector2 center, float size)
		{
			// Rebuilt from native code (token 0x06001407, RVA 0x30A8B40)
			var grahamAvatarView = new GrahamAvatarView { root = CreateRect("Avatar", parent, center, new Vector2(size, size)) };
			GrahamVRMenu.Place(CreateImage("Halo", grahamAvatarView.root, this.RadialSprite, GrahamVRMenuTheme.WithAlpha(GrahamVRMenuTheme.Cyan, 0.16f)).rectTransform, Vector2.zero, new Vector2(size * 1.6f, size * 1.6f));
			var image = CreateImage("Background", grahamAvatarView.root, this.DiscSprite, new Color(0.02f, 0.07f, 0.09f, 1f));
			grahamAvatarView.initials = CreateText("Initial", grahamAvatarView.root, "?", Vector2.zero, new Vector2(size, size), size * 0.42f, GrahamVRMenuTheme.CyanDim, TextAlignmentOptions.Center, TextGlow.None, true);
			grahamAvatarView.initials.richText = false;
			grahamAvatarView.picture = CreateImage("Picture", grahamAvatarView.root, null, new Color(1f, 1f, 1f, 1f));
			GrahamVRMenu.Place(grahamAvatarView.picture.rectTransform, Vector2.zero, new Vector2(size + -4f, size + -4f));
			grahamAvatarView.picture.enabled = false;
			var image2 = CreateImage("Ring", grahamAvatarView.root, this.RingSprite, GrahamVRMenuTheme.WithAlpha(GrahamVRMenuTheme.Cyan, 0.8f));
			return grahamAvatarView;
		}

		public static void Place(RectTransform rt, Vector2 center, Vector2 size)
		{
			// Rebuilt from native code (token 0x06001408, RVA 0x30A7D6C)
			rt.pivot = new Vector2(0.5f, 0.5f);
			rt.anchorMax = new Vector2(0.5f, 0.5f);
			rt.anchorMin = new Vector2(0.5f, 0.5f);
			rt.anchoredPosition = center;
			rt.sizeDelta = size;
		}

		public static void Stretch(RectTransform rt, float outset)
		{
			// Rebuilt from native code (token 0x06001409, RVA 0x30A7C90)
			rt.anchorMin = Vector2.zero;
			rt.anchorMax = Vector2.one;
			rt.pivot = new Vector2(0.5f, 0.5f);
			rt.offsetMin = new Vector2(-outset, -outset);
			rt.offsetMax = new Vector2(outset, outset);
		}

		private static void MakeSliced(Image image, float pixelsPerUnitMultiplier)
		{
			// Rebuilt from native code (token 0x0600140A, RVA 0x30A7C44)
			image.type = UnityEngine.UI.Image.Type.Sliced;
			image.fillCenter = true;
			image.pixelsPerUnitMultiplier = pixelsPerUnitMultiplier;
		}

		public GrahamVRMenu()
		{
			// Rebuilt from native code (token 0x0600140B, RVA 0x30A8F34)
			editorToggleKey = KeyCode.M;
			followWhileOpen = true;
			distance = 0.55f;
			followAngle = 50f; followSpeed = 6f; heightOffset = -0.15f; tiltDegrees = 15f;
			unitSize = 0.001f;
			logoText = "=(G)=";
			menuTitle = "Tubby VR";
			taglineText = "Building the future of VR gaming";
			footerText = "(c) 2026 Graham VR. All rights reserved.";
			motdKey = "MOTD";
			var list = new List<Color>();
			list.Add(new Color(1f, 1f, 1f, 1f));
			list.Add(new Color(0.92f, 0.2f, 0.2f, 1f));
			list.Add(new Color(1f, 0.55f, 0.12f, 1f));
			list.Add(new Color(0.98f, 0.86f, 0.2f, 1f));
			list.Add(new Color(0.32f, 0.8f, 0.25f, 1f));
			list.Add(new Color(0.16f, 0.84f, 0.92f, 1f));
			list.Add(new Color(0.22f, 0.42f, 0.95f, 1f));
			list.Add(new Color(0.58f, 0.28f, 0.9f, 1f));
			list.Add(new Color(1f, 0.45f, 0.75f, 1f));
			characterColors = list;
			moderatorIds = new List<string>();
			moderatorsKey = "Moderators";
			handTag = "HandTag";
			buttonLayer = "Ignore Raycast";
			remotePageIndex = -1;
			hapticStrength = 0.3f;
			Motd = "";
			roomMessageTime = -100f;
			remoteTabShown = true;
			openAnimT = 1f; pageAnimT = 1f;
			titleModerators = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
			lastTitleDataFetch = -1000f;
		}
	}
}
