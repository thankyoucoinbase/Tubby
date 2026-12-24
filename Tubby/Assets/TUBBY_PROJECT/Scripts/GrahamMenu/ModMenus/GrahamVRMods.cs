using System;
using System.Collections.Generic;
using System.Globalization;
using GrahamVR.Networking;
using Photon.Pun;
using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR.Company
{
	[DisallowMultipleComponent]
	[AddComponentMenu("Graham Company/Graham Mods")]
	public class GrahamVRMods : MonoBehaviourPunCallbacks
	{
		[Serializable]
		public class MenuItem
		{
			public GrahamVRModMenuDisplay.MenuKind menu;

			public string playFabItemId;
		}

		public enum OpenMode
		{
			Hold = 0,
			Toggle = 1
		}

		public enum MenuButtons
		{
			XAndA = 0,
			YAndB = 1
		}

		[Header("Menus")]
		public List<GrahamVRModMenuDisplay> handMenus;

		public List<MenuItem> menuItems;

		public List<GrahamVRModMenuDisplay.MenuKind> leftPriority;

		public List<GrahamVRModMenuDisplay.MenuKind> stackedMenus;

		public float stackGap;

		public List<GrahamVRModMenuDisplay.MenuKind> rightPriority;

		public bool unlockAllInEditor;

		[Header("Opening the menus (in game they're hidden until you press)")]
		public OpenMode openMode;

		public MenuButtons menuButtons;

		public KeyCode editorLeftKey;

		public KeyCode editorRightKey;

		public bool forceShowMenus;

		[Header("When mods are allowed")]
		public bool requireRoomForMods;

		[Header("Speed Boost")]
		public float speedBoostMultiplier;

		public float extraSpeedBoostMultiplier;

		[Header("Long Arms")]
		public float longArmsReach;

		[Header("Fly (hold B)")]
		public float flySpeed;

		public float flyAcceleration;

		[Header("Gravity")]
		public float lowGravityFactor;

		[Header("Air Swimming")]
		public float airSwimAcceleration;

		public float airSwimMinHandSpeed;

		[Header("Platforms (hold grip)")]
		public GameObject platformPrefab;

		public Vector3 platformSize;

		[Header("Size")]
		public float minSize;

		public float maxSize;

		public float sizeStep;

		public float sizeChangeSpeed;

		public bool limitSizeToRoom;

		public float playerHeight;

		public bool scaleGravityWithSize;

		[Header("Slow Mo")]
		public float slowMoTimeScale;

		[Header("Dash (press B + Y together)")]
		public float dashSpeed;

		public float dashCooldown;

		[Header("Size Spam")]
		public float sizeSpamMin;

		public float sizeSpamMax;

		public float sizeSpamSpeed;

		[Header("Feedback")]
		[Range(0f, 1f)]
		public float hapticStrength;

		private const string ScaleKey = "Scale";

		private const string LeftMenuPref = "GrahamMods.LeftMenu";

		private const string RightMenuPref = "GrahamMods.RightMenu";

		private float originalTimeScale;

		private float originalFixedDeltaTime;

		private float lastDashTime;

		private float sizeSpamTime;

		private float sizeBeforeSpam;

		private float nextSpamPublish;

		private readonly HashSet<GrahamVRModMenuDisplay.MenuKind> owned;

		private float nextOwnershipCheck;

		private float nextHighlight;

		private readonly Dictionary<GrahamVRHandFollower, float> baseHeights;

		private GrahamVRPunch punch;

		private float pressLockUntil;

		private Vector3 originalGravity;

		private Vector3 lastWrittenGravity;

		private bool gravityOverridden;

		private GrahamVRContinuousMovementPhysics movementStored;

		private float originalWalkSpeed;

		private float originalSprintSpeed;

		private float originalStepHeight;

		private Transform scaledRoot;

		private Vector3 rootBaseScale;

		private GrahamVRPhysicsRig rig;

		private GameObject leftPlatform;

		private GameObject rightPlatform;

		private GrahamVRNetworkPlayer trackedAvatar;

		private bool trackingWritten;

		private bool forceTrackingWrite;

		private bool leftOpen;

		private bool rightOpen;

		private bool leftWasDown;

		private bool rightWasDown;

		private float rgbResendAt;

		private bool scalePublished;

		private float nextResizePublish;

		private readonly RaycastHit[] roomHits;

		private readonly Collider[] roomOverlaps;

		private readonly List<GrahamVRModMenuDisplay> nowLeft;

		private readonly List<GrahamVRModMenuDisplay> nowRight;

		private readonly List<GrahamVRModMenuDisplay> shownLeftMenus;

		private readonly List<GrahamVRModMenuDisplay> shownRightMenus;

		private readonly List<GrahamVRModMenuDisplay> stackRest;

		private const string MenuOffPref = "GrahamMods.MenuOff.";

		private readonly HashSet<GrahamVRModMenuDisplay.MenuKind> ownedBefore;

		private float signedInAt;

		public static GrahamVRMods Instance { get; private set; }

		public bool SpeedBoost { get; private set; }

		public bool ExtraSpeedBoost { get; private set; }

		public bool LongArms { get; private set; }

		public bool Platforms { get; private set; }

		public bool Rgb { get; private set; }

		public bool Fly { get; private set; }

		public bool LowGravity { get; private set; }

		public bool FlipGravity { get; private set; }

		public bool AirSwim { get; private set; }

		public bool GhostMonkey { get; private set; }

		public bool SlowMo { get; private set; }

		public bool Dash { get; private set; }

		public bool SizeSpam { get; private set; }

		public bool Punching { get; private set; }

		public float TargetSize { get; private set; }

		public float CurrentSize { get; private set; }

		public bool ModsAllowed { get; private set; }

		public bool SizeLimitedByRoom { get; private set; }

		private static GrahamVRNetworkPlayer LocalAvatar
		{
			get
			{
				// Rebuilt from native code (token 0x06001586, RVA 0x30C71B8)
				GrahamVRNetworkPlayer localPlayer;
				if (GrahamVRNetworkManager.Manager == null) {
					localPlayer = null;
				} else {
					localPlayer = GrahamVRNetworkManager.Manager.LocalPlayer;
				}
				return localPlayer;
			}
		}

		public static string DefaultItemId(GrahamVRModMenuDisplay.MenuKind kind)
		{
			// Rebuilt from native code (token 0x06001518, RVA 0x30C5A6C)
			string text = default;
			string text2 = default;
			switch (kind) {
				case GrahamVRModMenuDisplay.MenuKind.MiniSize:
					text = "MiniSizeMenu";
					break;
				case GrahamVRModMenuDisplay.MenuKind.SuperSize:
					text = "SSZMNU";
					break;
				case GrahamVRModMenuDisplay.MenuKind.Size:
					text = "SMNU";
					break;
				case GrahamVRModMenuDisplay.MenuKind.Mini:
					text = "MINIMENU";
					break;
				case GrahamVRModMenuDisplay.MenuKind.Mod:
					text = "MODMENU";
					break;
				case GrahamVRModMenuDisplay.MenuKind.Super:
					text = "SUPERMENU";
					break;
				case GrahamVRModMenuDisplay.MenuKind.Xmas:
					text = "XMASMENU2026";
					break;
				case GrahamVRModMenuDisplay.MenuKind.NewYear:
					text = "NEWYEARMENU2027";
					break;
				case GrahamVRModMenuDisplay.MenuKind.Seasonal:
					text = "WINTERMENU";
					break;
				case GrahamVRModMenuDisplay.MenuKind.Punch:
					text = "PUNCHMENU";
					break;
				default:
					text2 = (((GrahamVRModMenuDisplay.MenuKind)kind).ToString()).ToUpperInvariant();
					return text2;
			}
			text2 = text;
			return text2;
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600153D, RVA 0x30C5D58)
			Instance = this;
			originalGravity = Physics.gravity;
			originalTimeScale = Time.timeScale;
			originalFixedDeltaTime = Time.fixedDeltaTime;
			lastWrittenGravity = originalGravity;
			foreach (GrahamVRModMenuDisplay.MenuKind kind in new GrahamVRModMenuDisplay.MenuKind[] { GrahamVRModMenuDisplay.MenuKind.Punch })
			{
				if (!menuItems.Exists(m => m != null && m.menu == kind))
				{
					menuItems.Add(new MenuItem { menu = kind, playFabItemId = DefaultItemId(kind) });
				}
			}
			punch = GetComponent<GrahamVRPunch>();
			if (punch != null) return;
			punch = gameObject.AddComponent<GrahamVRPunch>();
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x0600153E, RVA 0x30C60E0)
			if (handMenus.Count == 0)
			{
				foreach (GrahamVRModMenuDisplay menu in GetComponentsInChildren<GrahamVRModMenuDisplay>(true))
				{
					if (menu.interactive)
					{
						handMenus.Add(menu);
					}
				}
			}
			foreach (GrahamVRModMenuDisplay menu in handMenus)
			{
				if (menu == null) continue;
				foreach (GrahamVRMenuButton button in menu.PokeButtons)
				{
					if (button == null) continue;
					string action = button.value;
					button.onPressed.AddListener(() => Perform(action));
					button.PressGate = TryBeginPress;
					button.PressFeedback = Buzz;
				}
				menu.ManagedByMods = true;
				menu.gameObject.SetActive(false);
			}
			CheckOwnership();
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x0600153F, RVA 0x30C6EE4)
			if (gravityOverridden) {
				Physics.gravity = originalGravity;
			}
			if (SlowMo) {
				Time.timeScale = originalTimeScale;
				Time.fixedDeltaTime = originalFixedDeltaTime;
			}
			if (GrahamVRMods.Instance != this) return;
			GrahamVRMods.Instance = null;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06001540, RVA 0x30C7068)
			var localAvatar = GrahamVRMods.LocalAvatar;
			if (localAvatar != trackedAvatar) {
				OnLocalAvatarChanged(localAvatar);
			}
			var flag3 = AreModsAllowed();
			if (!(flag3 == ModsAllowed)) {
				ModsAllowed = flag3;
				if (!flag3) {
					ResetAllMods();
				}
			}
			if (!(!(Time.unscaledTime >= nextOwnershipCheck))) {
				CheckOwnership();
			}
			bool flag = false;
			bool flag2 = false;
			ReadMenuButtons(flag3, out flag2, out flag);
			UpdateMenus(flag2, flag);
			if (!flag3) return;
			HandlePlatforms();
			HandleGhostMonkey(localAvatar);
			ProcessRgbResend();
			KeepGravity();
			if (!SlowMo) return;
			if (!GrahamVRMods.IsHostOfSharedRoom()) return;
			ToggleSlowMo();
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x06001541, RVA 0x30C810C)
			UpdateSize();
			if (!ModsAllowed) return;
			var body = GrahamVRLocalPlayer.Body;
			if (body == null) return;
			if (body.isKinematic) return;
			if (Fly) {
				HandleFly(body);
			}
			if (Dash) {
				HandleDash(body);
			}
			if (!AirSwim) return;
			HandleAirSwim(body);
		}

		public void Perform(string action)
		{
			// Rebuilt from native code (token 0x06001542, RVA 0x30C8F68)
			if (string.IsNullOrWhiteSpace(action)) return;
			if (!ModsAllowed) return;
			string text = action.Trim();
			if (text.StartsWith("Size:", StringComparison.OrdinalIgnoreCase))
			{
				if (float.TryParse(text.Substring(5), NumberStyles.Float, CultureInfo.InvariantCulture, out float size))
				{
					SetSize(size);
				}
				return;
			}
			switch (text.ToLowerInvariant())
			{
			case "speedboost":
				ToggleSpeedBoost();
				break;
			case "extraspeedboost":
				ToggleExtraSpeedBoost();
				break;
			case "longarms":
				ToggleLongArms();
				break;
			case "platforms":
				TogglePlatforms();
				break;
			case "rgb":
				ToggleRgb();
				break;
			case "fly":
				ToggleFly();
				break;
			case "lowgravity":
				ToggleLowGravity();
				break;
			case "flipgravity":
				ToggleFlipGravity();
				break;
			case "airswim":
				ToggleAirSwim();
				break;
			case "ghostmonkey":
				ToggleGhostMonkey();
				break;
			case "slowmo":
				ToggleSlowMo();
				break;
			case "dash":
				ToggleDash();
				break;
			case "punching":
				TogglePunching();
				break;
			case "sizespam":
				ToggleSizeSpam();
				break;
			case "sizeup":
				IncreaseSize();
				break;
			case "sizedown":
				DecreaseSize();
				break;
			case "sizereset":
				SetSize(1f);
				break;
			default:
				Debug.LogWarning("[GrahamMods] Unknown menu action '" + action + "'.");
				break;
			}
		}

		public bool IsOn(string action)
		{
			// Rebuilt from native code (token 0x06001543, RVA 0x30C9978)
			bool flag = default;
			bool flag2 = default;
			var num = 0f;
			if (String.IsNullOrWhiteSpace(action)) {
				flag2 = false;
				return flag2;
			}
			var text = action.Trim();
			if (!text.StartsWith("Size:", StringComparison.OrdinalIgnoreCase)) {
				var text2 = text.ToLowerInvariant();
				switch (text2) {
					case "airswim":
						flag = AirSwim;
						flag2 = flag;
						return flag2;
					case "dash":
						flag = Dash;
						flag2 = flag;
						return flag2;
					case "extraspeedboost":
						flag = ExtraSpeedBoost;
						flag2 = flag;
						return flag2;
					case "flipgravity":
						flag = FlipGravity;
						flag2 = flag;
						return flag2;
					case "fly":
						flag = Fly;
						flag2 = flag;
						return flag2;
					case "ghostmonkey":
						flag = GhostMonkey;
						flag2 = flag;
						return flag2;
					case "longarms":
						flag = LongArms;
						flag2 = flag;
						return flag2;
					case "lowgravity":
						flag = LowGravity;
						flag2 = flag;
						return flag2;
					case "platforms":
						flag = Platforms;
						flag2 = flag;
						return flag2;
					case "punching":
						flag = Punching;
						flag2 = flag;
						return flag2;
					case "rgb":
						flag = Rgb;
						flag2 = flag;
						return flag2;
					case "sizespam":
						flag = SizeSpam;
						flag2 = flag;
						return flag2;
					case "slowmo":
						flag = SlowMo;
						flag2 = flag;
						return flag2;
					case "speedboost":
						flag = SpeedBoost;
						flag2 = flag;
						return flag2;
				}
				flag2 = false;
				return flag2;
			}
			if (!Single.TryParse(text.Substring(5), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out num)) {
				flag2 = false;
				return flag2;
			}
			flag2 = Mathf.Abs(TargetSize - num) < 0.01f;
			return flag2;
		}

		private void ReadMenuButtons(bool allowed, out bool showLeft, out bool showRight)
		{
			// Rebuilt from native code (token 0x06001544, RVA 0x30C7578)
			InputFeatureUsage<bool> usage = menuButtons == MenuButtons.YAndB ? CommonUsages.secondaryButton : CommonUsages.primaryButton;
			bool left = ReadButton(XRNode.LeftHand, usage);
			bool right = ReadButton(XRNode.RightHand, usage);
			if (openMode == OpenMode.Toggle)
			{
				if (left && !leftWasDown) leftOpen = !leftOpen;
				if (right && !rightWasDown) rightOpen = !rightOpen;
			}
			else
			{
				leftOpen = left;
				rightOpen = right;
			}
			leftWasDown = left;
			rightWasDown = right;
			if (!allowed)
			{
				leftOpen = false;
				rightOpen = false;
			}
			bool force = forceShowMenus && Application.isEditor;
			showLeft = allowed && (leftOpen || force);
			showRight = allowed && (rightOpen || force);
		}

		private void UpdateMenus(bool leftHeld, bool rightHeld)
		{
			// Rebuilt from native code (token 0x06001545, RVA 0x30C76F0)
			Collect(nowLeft, leftHeld, false);
			Collect(nowRight, rightHeld, true);
			Stack(nowLeft);
			Stack(nowRight);
			foreach (GrahamVRModMenuDisplay menu in handMenus)
			{
				if (menu == null) continue;
				bool show = nowLeft.Contains(menu) || nowRight.Contains(menu);
				if (show == menu.gameObject.activeSelf) continue;
				menu.gameObject.SetActive(show);
				if (show)
				{
					pressLockUntil = Mathf.Max(pressLockUntil, Time.unscaledTime + 0.3f);
				}
			}
			if (!Same(nowLeft, shownLeftMenus) || !Same(nowRight, shownRightMenus))
			{
				shownLeftMenus.Clear();
				shownLeftMenus.AddRange(nowLeft);
				shownRightMenus.Clear();
				shownRightMenus.AddRange(nowRight);
			}
			else if (Time.unscaledTime < nextHighlight)
			{
				return;
			}
			nextHighlight = Time.unscaledTime + 0.15f;
			foreach (GrahamVRModMenuDisplay menu in nowLeft)
			{
				RefreshMenu(menu);
			}
			foreach (GrahamVRModMenuDisplay menu in nowRight)
			{
				RefreshMenu(menu);
			}
		}

		private static bool Same(List<GrahamVRModMenuDisplay> a, List<GrahamVRModMenuDisplay> b)
		{
			// Rebuilt from native code (token 0x06001546, RVA 0x30CA4C4)
			bool flag;
			bool flag2;
			if (a.Count != b.Count) {
				flag = false;
			} else if (a.Count < 1) {
				flag = true;
			} else {
				var local = 0;
				do {
					flag2 = a[local] != b[local];
					if (flag2) {
						break;
					}
					local++;
				} while (local < a.Count);
				flag = !flag2;
			}
			return flag;
		}

		private void Collect(List<GrahamVRModMenuDisplay> into, bool held, bool sizeHand)
		{
			// Rebuilt from native code (token 0x06001547, RVA 0x30C9EEC)
			into.Clear();
			if (!held) return;
			Add(into, EquippedMenu(sizeHand ? RightMenuPref : LeftMenuPref), sizeHand);
			foreach (GrahamVRModMenuDisplay.MenuKind kind in sizeHand ? rightPriority : leftPriority)
			{
				Add(into, OwnedMenu(kind), sizeHand);
			}
			foreach (GrahamVRModMenuDisplay.MenuKind kind in stackedMenus)
			{
				Add(into, OwnedMenu(kind), sizeHand);
			}
			foreach (GrahamVRModMenuDisplay menu in handMenus)
			{
				if (menu == null || !owned.Contains(menu.kind)) continue;
				Add(into, menu, sizeHand);
			}
		}

		private void Add(List<GrahamVRModMenuDisplay> into, GrahamVRModMenuDisplay menu, bool sizeHand)
		{
			// Rebuilt from native code (token 0x06001548, RVA 0x30CAC68)
			if (menu == null) return;
			if (menu.IsSizeMenu ^ sizeHand) return;
			if (into.Contains(menu)) return;
			if (!IsKindEnabled(menu.kind)) return;
			into.Add(menu);
		}

		private void Stack(List<GrahamVRModMenuDisplay> menus)
		{
			// Rebuilt from native code (token 0x06001549, RVA 0x30CA348)
			if (menus.Count == 0) return;
			var count = stackRest.Count;
			stackRest.Clear();
			if (!(count < 1)) {
			}
			for (int local = 1; local < menus.Count; local++) {
				stackRest.Add(menus[local]);
			}
			StackAbove(menus[0], stackRest);
		}

		public static bool IsMenuEnabled(string itemId)
		{
			// Rebuilt from native code (token 0x0600154A, RVA 0x30CB3B8)
			bool flag;
			if (!String.IsNullOrEmpty(itemId)) {
				flag = PlayerPrefs.GetInt("GrahamMods.MenuOff." + itemId.ToUpperInvariant(), 0) == 0;
			} else {
				flag = true;
			}
			return flag;
		}

		public static void SetMenuEnabled(string itemId, bool on)
		{
			// Rebuilt from native code (token 0x0600154B, RVA 0x30CB44C)
			if (!String.IsNullOrEmpty(itemId)) {
				var text = "GrahamMods.MenuOff." + itemId.ToUpperInvariant();
				if (!on) {
					PlayerPrefs.SetInt(text, 1);
				} else {
					PlayerPrefs.DeleteKey(text);
				}
				PlayerPrefs.Save();
			}
		}

		private bool IsKindEnabled(GrahamVRModMenuDisplay.MenuKind kind)
		{
			// Rebuilt from native code (token 0x0600154C, RVA 0x30CAF88)
			foreach (MenuItem item in menuItems)
			{
				if (item != null && item.menu == kind)
				{
					return IsMenuEnabled(item.playFabItemId);
				}
			}
			return true;
		}

		public void GetOwnedMenus(List<MenuItem> into)
		{
			// Rebuilt from native code (token 0x0600154D, RVA 0x30CB4F4)
			var count = into.Count;
			into.Clear();
			if (!(count < 1)) {
			}
			foreach (MenuItem item in menuItems) {
				if (item == null) {
					continue;
				}
				if (!owned.Contains(item.menu)) {
					continue;
				}
				if (into.Exists(x => (x.menu == item.menu))) {
					continue;
				}
				into.Add(item);
			}
		}

		public static string MenuTitle(GrahamVRModMenuDisplay.MenuKind kind)
		{
			// Rebuilt from native code (token 0x0600154E, RVA 0x30CB7F4)
			string text = default;
			string text2 = default;
			switch (kind) {
				case GrahamVRModMenuDisplay.MenuKind.MiniSize:
					text = "Mini Size Menu";
					break;
				case GrahamVRModMenuDisplay.MenuKind.SuperSize:
					text = "Super Size Menu";
					break;
				case GrahamVRModMenuDisplay.MenuKind.Size:
					text = "Size Menu";
					break;
				case GrahamVRModMenuDisplay.MenuKind.Mini:
					text = "Mini Menu";
					break;
				case GrahamVRModMenuDisplay.MenuKind.Mod:
					text = "Mod Menu";
					break;
				case GrahamVRModMenuDisplay.MenuKind.Super:
					text = "Super Menu";
					break;
				case GrahamVRModMenuDisplay.MenuKind.Xmas:
					text = "Xmas Menu";
					break;
				case GrahamVRModMenuDisplay.MenuKind.NewYear:
					text = "New Year Menu";
					break;
				case GrahamVRModMenuDisplay.MenuKind.Seasonal:
					text = "Winter Menu";
					break;
				case GrahamVRModMenuDisplay.MenuKind.Punch:
					text = "Punch Menu";
					break;
				default:
					text2 = ((GrahamVRModMenuDisplay.MenuKind)kind).ToString() + " Menu";
					return text2;
			}
			text2 = text;
			return text2;
		}

		private GrahamVRModMenuDisplay OwnedMenu(GrahamVRModMenuDisplay.MenuKind kind)
		{
			// Rebuilt from native code (token 0x0600154F, RVA 0x30CADC8)
			if (!owned.Contains(kind)) return null;
			foreach (GrahamVRModMenuDisplay menu in handMenus)
			{
				if (menu != null && menu.kind == kind)
				{
					return menu;
				}
			}
			return null;
		}

		private void StackAbove(GrahamVRModMenuDisplay bottom, List<GrahamVRModMenuDisplay> stacked)
		{
			// Rebuilt from native code (token 0x06001550, RVA 0x30CB0E4)
			GrahamVRHandFollower grahamVRHandFollower;
			if (bottom == null) {
				grahamVRHandFollower = null;
			} else {
				grahamVRHandFollower = bottom.GetComponent<GrahamVRHandFollower>();
			}
			float num;
			if (grahamVRHandFollower == null) {
				num = 0;
			} else {
				num = BaseHeight(grahamVRHandFollower) + bottom.BoardHeight + stackGap;
			}
			ResetHeight(bottom);
			var num2 = num;
			foreach (var current in stacked) {
				var grahamVRHandFollower2 = current.GetComponent<GrahamVRHandFollower>();
				if (grahamVRHandFollower2 == null) {
					continue;
				}
				BaseHeight(grahamVRHandFollower2);
				if (grahamVRHandFollower != null) {
					grahamVRHandFollower2.heightAboveHand = num2;
					grahamVRHandFollower2.hand = grahamVRHandFollower.hand;
				}
				num2 += (current.BoardHeight + stackGap);
			}
		}

		private float BaseHeight(GrahamVRHandFollower f)
		{
			// Rebuilt from native code (token 0x06001551, RVA 0x30CB9D0)
			var num = 0f;
			if (!baseHeights.TryGetValue(f, out num)) {
				num = f.heightAboveHand;
				baseHeights[f] = f.heightAboveHand;
			}
			return num;
		}

		private void ResetHeight(GrahamVRModMenuDisplay menu)
		{
			// Rebuilt from native code (token 0x06001552, RVA 0x30CBA78)
			GrahamVRHandFollower grahamVRHandFollower;
			if (menu == null) {
				grahamVRHandFollower = null;
			} else {
				grahamVRHandFollower = menu.GetComponent<GrahamVRHandFollower>();
			}
			if (grahamVRHandFollower == null) return;
			grahamVRHandFollower.heightAboveHand = BaseHeight(grahamVRHandFollower);
		}

		public void EquipMenu(string itemId, bool equip)
		{
			// Rebuilt from native code (token 0x06001553, RVA 0x30CBB50)
			var menuItem = FindMenuItem(itemId);
			if (menuItem == null) {
				var text = "[GrahamMods] '" + itemId + "' isn't one of the Menu Items.";
				Debug.LogWarning(text); return;
			}
			var local = ((ulong)menuItem.menu < (ulong)3 ? "GrahamMods.RightMenu" : "GrahamMods.LeftMenu");
			if (!equip) {
				if (PlayerPrefs.GetString(local) == menuItem.playFabItemId) {
					PlayerPrefs.DeleteKey(local);
				}
			} else {
				PlayerPrefs.SetString(local, menuItem.playFabItemId);
			}
			PlayerPrefs.Save();
		}

		public bool IsMenuEquipped(string itemId)
		{
			// Rebuilt from native code (token 0x06001554, RVA 0x30CBE30)
			var menuItem = FindMenuItem(itemId);
			if (menuItem == null) {
				return false;
			}
			return PlayerPrefs.GetString(((ulong)menuItem.menu < (ulong)3 ? "GrahamMods.RightMenu" : "GrahamMods.LeftMenu")) == menuItem.playFabItemId;
		}

		private MenuItem FindMenuItem(string itemId)
		{
			// Rebuilt from native code (token 0x06001555, RVA 0x30CBCC0)
			if (string.IsNullOrEmpty(itemId)) return null;
			foreach (MenuItem item in menuItems)
			{
				if (string.Equals(item.playFabItemId, itemId, StringComparison.OrdinalIgnoreCase))
				{
					return item;
				}
			}
			return null;
		}

		private GrahamVRModMenuDisplay EquippedMenu(string pref)
		{
			// Rebuilt from native code (token 0x06001556, RVA 0x30CAA84)
			MenuItem item = FindMenuItem(PlayerPrefs.GetString(pref));
			return item != null ? OwnedMenu(item.menu) : null;
		}

		private void RefreshMenu(GrahamVRModMenuDisplay menu)
		{
			// Rebuilt from native code (token 0x06001557, RVA 0x30CA5D8)
			if (menu == null) return;
			foreach (GrahamVRMenuButton button in menu.PokeButtons)
			{
				if (button == null) continue;
				bool on = IsOn(button.value);
				if (on != button.Selected)
				{
					button.Selected = on;
				}
			}
			if (menu.SizeReadout == null) return;
			string text = SizeLimitedByRoom
				? "SIZE " + CurrentSize.ToString("0.00", CultureInfo.InvariantCulture) + "x NO ROOM"
				: "SIZE " + TargetSize.ToString("0.00", CultureInfo.InvariantCulture) + "x";
			if (menu.SizeReadout.text == text) return;
			menu.SizeReadout.text = text;
		}

		private void CheckOwnership()
		{
			// Rebuilt from native code (token 0x06001558, RVA 0x30C6804)
			nextOwnershipCheck = Time.unscaledTime + 2f;
			owned.Clear();
			if (Application.isEditor && unlockAllInEditor)
			{
				foreach (MenuItem item in menuItems)
				{
					owned.Add(item.menu);
				}
				return;
			}
			var ownedItems = GrahamVRPlayFab.OwnedItems;
			if (ownedItems == null) return;
			foreach (MenuItem item in menuItems)
			{
				if (string.IsNullOrEmpty(item.playFabItemId)) continue;
				if (ownedItems.Exists(i => i.ItemId == item.playFabItemId))
				{
					owned.Add(item.menu);
				}
			}
			if (!GrahamVRPlayFab.LoggedIn)
			{
				signedInAt = -1f;
				return;
			}
			if (signedInAt < 0f)
			{
				signedInAt = Time.unscaledTime;
			}
			if (Time.unscaledTime - signedInAt > 15f)
			{
				string unlocked = null;
				foreach (MenuItem item in menuItems)
				{
					if (item == null || !owned.Contains(item.menu) || ownedBefore.Contains(item.menu)) continue;
					SetMenuEnabled(item.playFabItemId, true);
					unlocked = (unlocked == null ? "" : unlocked + " + ") + MenuTitle(item.menu).ToUpperInvariant();
				}
				if (unlocked != null)
				{
					GrahamVRPurchaseNotice.Show(unlocked + " UNLOCKED", "It's in your Wardrobe under MENUS and already switched on. Turn it off or on there any time.", GrahamVRPurchaseNotice.Kind.Success);
				}
			}
			ownedBefore.Clear();
			ownedBefore.UnionWith(owned);
		}

		private bool TryBeginPress()
		{
			// Rebuilt from native code (token 0x06001559, RVA 0x30CBEF8)
			float num;
			var unscaledTime = Time.unscaledTime;
			if (unscaledTime < pressLockUntil) {
				num = pressLockUntil;
			} else {
				var num2 = pressLockUntil;
				pressLockUntil = Time.unscaledTime + 0.12f;
				num = num2;
			}
			return !(unscaledTime < num);
		}

		private void Buzz(bool leftHand)
		{
			// Rebuilt from native code (token 0x0600155A, RVA 0x30CBF48)
			if (!(hapticStrength > 0)) return;
			InputDevices.GetDeviceAtXRNode((!leftHand ? XRNode.RightHand : XRNode.LeftHand)).SendHapticImpulse(0, hapticStrength, 0.04f);
		}

		private bool AreModsAllowed()
		{
			// Rebuilt from native code (token 0x0600155B, RVA 0x30C7384)
			bool flag;
			if (requireRoomForMods) {
				if (!PhotonNetwork.InRoom) {
					flag = false;
					return flag;
				}
			}
			flag = true;
			return flag;
		}

		public override void OnJoinedRoom()
		{
			// Rebuilt from native code (token 0x0600155C, RVA 0x30CBFA4)
			if (!AreModsAllowed()) {
				ResetAllMods();
			}
		}

		public void ToggleSpeedBoost()
		{
			// Rebuilt from native code (token 0x0600155D, RVA 0x30C96F8)
			SpeedBoost = !SpeedBoost;
			ApplyMovement();
		}

		public void ToggleExtraSpeedBoost()
		{
			// Rebuilt from native code (token 0x0600155E, RVA 0x30C9708)
			ExtraSpeedBoost = !ExtraSpeedBoost;
			ApplyMovement();
		}

		public void ToggleLongArms()
		{
			// Rebuilt from native code (token 0x0600155F, RVA 0x30C9718)
			LongArms = !LongArms;
			ApplyLongArms();
		}

		public void TogglePlatforms()
		{
			// Rebuilt from native code (token 0x06001560, RVA 0x30C9728)
			var flag = Platforms;
			Platforms = !Platforms;
			if (!flag) return;
			HidePlatforms();
		}

		public void ToggleRgb()
		{
			// Rebuilt from native code (token 0x06001561, RVA 0x30C9740)
			rgbResendAt = -1f;
			var local = !Rgb;
			Rgb = !Rgb;
			SendRgb(local);
		}

		public void ToggleFly()
		{
			// Rebuilt from native code (token 0x06001562, RVA 0x30C9760)
			Fly = !Fly;
		}

		public void ToggleLowGravity()
		{
			// Rebuilt from native code (token 0x06001563, RVA 0x30C9770)
			LowGravity = !LowGravity;
			ApplyGravity();
		}

		public void ToggleFlipGravity()
		{
			// Rebuilt from native code (token 0x06001564, RVA 0x30C9780)
			FlipGravity = !FlipGravity;
			ApplyGravity();
		}

		public void ToggleAirSwim()
		{
			// Rebuilt from native code (token 0x06001565, RVA 0x30C9790)
			AirSwim = !AirSwim;
			var body = GrahamVRLocalPlayer.Body;
			if (body == null) return;
			body.useGravity = !AirSwim;
		}

		public void ToggleGhostMonkey()
		{
			// Rebuilt from native code (token 0x06001566, RVA 0x30C9838)
			forceTrackingWrite = true;
			GhostMonkey = !GhostMonkey;
		}

		public void ToggleSlowMo()
		{
			// Rebuilt from native code (token 0x06001567, RVA 0x30C8010)
			float num;
			if (!SlowMo) {
				if (!GrahamVRMods.IsHostOfSharedRoom()) {
					var flag = SlowMo;
					SlowMo = !SlowMo;
					if (!flag) {
						var local = (slowMoTimeScale < 0.05f ? 0.05f : (slowMoTimeScale > 1f ? 1f : slowMoTimeScale));
						Time.timeScale = originalTimeScale * local;
						num = originalFixedDeltaTime * local;
						Time.fixedDeltaTime = num;
						return;
					}
				} else {
					Debug.Log("[GrahamMods] Slow Mo refused: you're the room host (you run the game for everyone).");
					return;
				}
			} else {
				SlowMo = !SlowMo;
			}
			Time.timeScale = originalTimeScale;
			num = originalFixedDeltaTime;
			Time.fixedDeltaTime = num;
		}

		public void ToggleDash()
		{
			// Rebuilt from native code (token 0x06001568, RVA 0x30C9850)
			Dash = !Dash;
		}

		public void TogglePunching()
		{
			// Rebuilt from native code (token 0x06001569, RVA 0x30C988C)
			Punching = !Punching;
			if (punch == null) return;
			punch.SetActive(Punching);
		}

		public void ToggleSizeSpam()
		{
			// Rebuilt from native code (token 0x0600156A, RVA 0x30C9860)
			var flag = SizeSpam;
			SizeSpam = !SizeSpam;
			if (!flag) {
				sizeSpamTime = 0f;
				sizeBeforeSpam = TargetSize;
				return;
			}
			TargetSize = sizeBeforeSpam;
		}

		public void SetSize(float size)
		{
			// Rebuilt from native code (token 0x0600156B, RVA 0x30C96D8)
			SizeSpam = false;
			TargetSize = (minSize > size ? minSize : (maxSize < size ? maxSize : size));
		}

		public void IncreaseSize()
		{
			// Rebuilt from native code (token 0x0600156C, RVA 0x30C9920)
			SizeSpam = false;
			TargetSize = (minSize > (TargetSize + sizeStep) ? minSize : (maxSize < TargetSize + sizeStep ? maxSize : TargetSize + sizeStep));
		}

		public void DecreaseSize()
		{
			// Rebuilt from native code (token 0x0600156D, RVA 0x30C994C)
			SizeSpam = false;
			TargetSize = (minSize > (TargetSize - sizeStep) ? minSize : (maxSize < TargetSize - sizeStep ? maxSize : TargetSize - sizeStep));
		}

		private void RestoreTime()
		{
			// Rebuilt from native code (token 0x0600156E, RVA 0x30C7044)
			Time.timeScale = originalTimeScale;
			Time.fixedDeltaTime = originalFixedDeltaTime;
		}

		private static bool IsHostOfSharedRoom()
		{
			// Rebuilt from native code (token 0x0600156F, RVA 0x30C7F64)
			bool flag;
			if (PhotonNetwork.InRoom) {
				if (PhotonNetwork.IsMasterClient) {
					flag = PhotonNetwork.CurrentRoom.PlayerCount > 1;
					return flag;
				}
			}
			flag = false;
			return flag;
		}

		public void ResetAllMods()
		{
			// Rebuilt from native code (token 0x06001570, RVA 0x30C73F4)
			if (Rgb)
			{
				SendRgb(false);
			}
			Rgb = false;
			rgbResendAt = -1f;
			SpeedBoost = false;
			ExtraSpeedBoost = false;
			ApplyMovement();
			LongArms = false;
			ApplyLongArms();
			Platforms = false;
			HidePlatforms();
			Fly = false;
			LowGravity = false;
			FlipGravity = false;
			ApplyGravity();
			if (AirSwim)
			{
				Rigidbody body = GrahamVRLocalPlayer.Body;
				if (body != null)
				{
					body.useGravity = true;
				}
			}
			AirSwim = false;
			GhostMonkey = false;
			forceTrackingWrite = true;
			HandleGhostMonkey(LocalAvatar);
			if (SlowMo)
			{
				RestoreTime();
			}
			SlowMo = false;
			Dash = false;
			if (Punching && punch != null)
			{
				punch.SetActive(false);
			}
			Punching = false;
			SetSize(1f);
		}

		private void ApplyMovement()
		{
			// Rebuilt from native code (token 0x06001571, RVA 0x30CBFC8)
			var movement = GrahamVRLocalPlayer.Movement;
			if (movement == null) return;
			if (movement != movementStored) {
				movementStored = movement;
				originalWalkSpeed = movement.walkMaxSpeed;
				originalSprintSpeed = movement.sprintMaxSpeed;
				originalStepHeight = movement.stepHeight;
			}
			float num;
			if (!SpeedBoost) {
				num = 1f;
			} else {
				num = (speedBoostMultiplier < 1f ? 1f : speedBoostMultiplier);
			}
			float num2;
			if (!ExtraSpeedBoost) {
				num2 = num;
			} else {
				num2 = (num > extraSpeedBoostMultiplier ? num : extraSpeedBoostMultiplier);
			}
			var num3 = CurrentSize;
			movement.walkMaxSpeed = originalWalkSpeed * num2 * Mathf.Sqrt(CurrentSize);
			movement.sprintMaxSpeed = originalSprintSpeed * num2 * Mathf.Sqrt(CurrentSize);
			movement.stepHeight = num3 * originalStepHeight;
		}

		private void ApplyLongArms()
		{
			// Rebuilt from native code (token 0x06001572, RVA 0x30CC0E8)
			if (rig == null) {
				rig = UnityEngine.Object.FindAnyObjectByType<GrahamVRPhysicsRig>();
			}
			if (rig == null) return;
			float num;
			if (!LongArms) {
				num = 0;
			} else {
				num = longArmsReach;
			}
			rig.handReach = num;
		}

		private void ApplyGravity()
		{
			// Rebuilt from native code (token 0x06001573, RVA 0x30CC528)
			float x;
			float y;
			float z;
			if (!LowGravity) {
				x = originalGravity.x;
				y = originalGravity.y;
				z = originalGravity.z;
			} else {
				x = originalGravity.x * lowGravityFactor;
				y = originalGravity.y * lowGravityFactor;
				z = originalGravity.z * lowGravityFactor;
			}
			var local = (!FlipGravity ? z : -z);
			var local2 = (((!FlipGravity ? 1 : 0) & 1) != 0 ? x : -x);
			var local3 = (((!FlipGravity ? 1 : 0) & 1) != 0 ? y : -y);
			Physics.gravity = new Vector3((((!FlipGravity ? 1 : 0) & 1) != 0 ? x : -x), (((!FlipGravity ? 1 : 0) & 1) != 0 ? y : -y), local);
			lastWrittenGravity.z = local;
			var flag = LowGravity;
			lastWrittenGravity.x = local2;
			lastWrittenGravity.y = local3;
			bool num;
			if (!flag) {
				num = FlipGravity;
			} else {
				num = true;
			}
			gravityOverridden = num;
		}

		private void KeepGravity()
		{
			// Rebuilt from native code (token 0x06001574, RVA 0x30C7E60)
			if (!gravityOverridden) return;
			var gravity = Physics.gravity;
			if ((gravity.z - lastWrittenGravity.z) * (gravity.z - lastWrittenGravity.z) + ((gravity.x - lastWrittenGravity.x) * (gravity.x - lastWrittenGravity.x) + (gravity.y - lastWrittenGravity.y) * (gravity.y - lastWrittenGravity.y)) < 9.9999994e-11f) return;
			var gravity2 = Physics.gravity;
			if (!((gravity2.z - originalGravity.z) * (gravity2.z - originalGravity.z) + ((gravity2.x - originalGravity.x) * (gravity2.x - originalGravity.x) + (gravity2.y - originalGravity.y) * (gravity2.y - originalGravity.y)) < 9.9999994e-11f)) return;
			ApplyGravity();
		}

		private void HandleDash(Rigidbody body)
		{
			// Rebuilt from native code (token 0x06001575, RVA 0x30C8AE4)
			if (Time.time - lastDashTime < dashCooldown) return;
			if (!GrahamVRMods.ReadButton(XRNode.RightHand, UnityEngine.XR.CommonUsages.secondaryButton)) return;
			if (!GrahamVRMods.ReadButton(XRNode.LeftHand, UnityEngine.XR.CommonUsages.secondaryButton)) return;
			var head = GrahamVRLocalPlayer.Head;
			if (head == null) return;
			lastDashTime = Time.time;
			var linearVelocity = body.linearVelocity;
			var forward = head.forward;
			GrahamVRLocalPlayer.SetVelocity(new Vector3(linearVelocity.x + forward.x * dashSpeed, linearVelocity.y + forward.y * dashSpeed, linearVelocity.z + forward.z * dashSpeed));
			var movement = GrahamVRLocalPlayer.Movement;
			if (movement == null) return;
			movement.AddKnockback(0.5f);
		}

		private void HandleFly(Rigidbody body)
		{
			// Rebuilt from native code (token 0x06001576, RVA 0x30C88B4)
			if (!GrahamVRMods.ReadButton(XRNode.RightHand, UnityEngine.XR.CommonUsages.secondaryButton)) return;
			var head = GrahamVRLocalPlayer.Head;
			float num;
			float num2;
			float num3;
			if (head != null) {
				var forward = head.forward;
				var linearVelocity = body.linearVelocity;
				var num4 = flyAcceleration;
				var fixedDeltaTime = Time.fixedDeltaTime;
				var local = (forward.x * flySpeed - linearVelocity.x) * (forward.x * flySpeed - linearVelocity.x) + (forward.y * flySpeed - linearVelocity.y) * (forward.y * flySpeed - linearVelocity.y);
				if ((forward.z * flySpeed - linearVelocity.z) * (forward.z * flySpeed - linearVelocity.z) + local == 0) {
					num = forward.z * flySpeed;
					num2 = forward.x * flySpeed;
					num3 = forward.y * flySpeed;
					GrahamVRLocalPlayer.SetVelocity(new Vector3(num2, num3, num));
					GrahamVRMods.KeepMomentum();
					return;
				}
				if (!(num4 * fixedDeltaTime >= 0)) {
				} else if ((forward.z * flySpeed - linearVelocity.z) * (forward.z * flySpeed - linearVelocity.z) + local <= num4 * fixedDeltaTime * (num4 * fixedDeltaTime)) {
					num = forward.z * flySpeed;
					num2 = forward.x * flySpeed;
					num3 = forward.y * flySpeed;
					GrahamVRLocalPlayer.SetVelocity(new Vector3(num2, num3, num));
					GrahamVRMods.KeepMomentum();
					return;
				}
				var local2 = (forward.x * flySpeed - linearVelocity.x) / Mathf.Sqrt((forward.z * flySpeed - linearVelocity.z) * (forward.z * flySpeed - linearVelocity.z) + local);
				var local3 = (forward.y * flySpeed - linearVelocity.y) / Mathf.Sqrt((forward.z * flySpeed - linearVelocity.z) * (forward.z * flySpeed - linearVelocity.z) + local);
				var local4 = (forward.z * flySpeed - linearVelocity.z) / Mathf.Sqrt((forward.z * flySpeed - linearVelocity.z) * (forward.z * flySpeed - linearVelocity.z) + local);
				num = linearVelocity.z + num4 * fixedDeltaTime * local4;
				num2 = linearVelocity.x + num4 * fixedDeltaTime * local2;
				num3 = linearVelocity.y + num4 * fixedDeltaTime * local3;
				GrahamVRLocalPlayer.SetVelocity(new Vector3(num2, num3, num));
				GrahamVRMods.KeepMomentum();
			}
		}

		private void HandleAirSwim(Rigidbody body)
		{
			// Rebuilt from native code (token 0x06001577, RVA 0x30C8CB0)
			var vector3 = GrahamVRMods.ReadVelocity(XRNode.LeftHand);
			var vector32 = GrahamVRMods.ReadVelocity(XRNode.RightHand);
			if (!(!(Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)) <= airSwimMinHandSpeed))) {
				if (Mathf.Sqrt(vector32.z * vector32.z + (vector32.x * vector32.x + vector32.y * vector32.y)) <= airSwimMinHandSpeed) return;
			}
			if (rig == null) {
				rig = UnityEngine.Object.FindAnyObjectByType<GrahamVRPhysicsRig>();
			}
			Transform transform;
			if (rig == null || rig.leftController == null) {
				transform = body.transform;
			} else {
				transform = rig.leftController.parent;
			}
			float num;
			float num2;
			float num3;
			if (transform == null) {
				num = vector3.x + vector32.x;
				num2 = vector3.y + vector32.y;
				num3 = vector3.z + vector32.z;
			} else {
				var vector33 = transform.TransformDirection(new Vector3(vector3.x + vector32.x, vector3.y + vector32.y, vector3.z + vector32.z));
				num = vector33.x;
				num2 = vector33.y;
				num3 = vector33.z;
			}
			body.AddForce(new Vector3(-(num * airSwimAcceleration), -(num2 * airSwimAcceleration), -(num3 * airSwimAcceleration)), ForceMode.Acceleration);
			GrahamVRMods.KeepMomentum();
		}

		private static void KeepMomentum()
		{
			// Rebuilt from native code (token 0x06001578, RVA 0x30CC614)
			var movement = GrahamVRLocalPlayer.Movement;
			if (movement == null) return;
			movement.AddKnockback(0.15f);
		}

		private void HandlePlatforms()
		{
			// Rebuilt from native code (token 0x06001579, RVA 0x30C7BE4)
			if (!Platforms) return;
			if (rig == null) {
				rig = UnityEngine.Object.FindAnyObjectByType<GrahamVRPhysicsRig>();
			}
			if (rig != null) {
				var leftController = rig.leftController;
				var flag = GrahamVRMods.ReadGrip(XRNode.LeftHand);
				UpdatePlatform(ref leftPlatform, leftController, flag);
				var rightController = rig.rightController;
				var flag2 = GrahamVRMods.ReadGrip(XRNode.RightHand);
				UpdatePlatform(ref rightPlatform, rightController, flag2);
			}
		}

		private void UpdatePlatform(ref GameObject platform, Transform hand, bool gripHeld)
		{
			// Rebuilt from native code (token 0x0600157A, RVA 0x30CC7E4)
			float num;
			float num2;
			float num3;
			float x;
			float y;
			float z;
			float num4;
			float num5;
			float num6;
			float x_2;
			float y_2;
			float z_2;
			bool num7;
			if (hand != null) {
				if (platform == null) {
					platform = MakePlatform();
				}
				if (!gripHeld) {
					if (!platform.activeSelf) {
						return;
					}
					num7 = false;
					platform.SetActive(num7);
					return;
				}
				if (platform.activeSelf) {
					return;
				}
				if (platformPrefab == null) {
					num = platformSize.y * CurrentSize;
					num2 = platformSize.z * CurrentSize;
					num3 = platformSize.x * CurrentSize;
				} else {
					var localScale = platformPrefab.transform.localScale;
					num = localScale.y * CurrentSize;
					num2 = localScale.z * CurrentSize;
					num3 = localScale.x * CurrentSize;
				}
				var forward = hand.forward;
				var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
				if (local < Mathf.Epsilon) {
					x = forward.x;
					y = forward.y;
					z = forward.z;
				} else {
					x = forward.x - Vector3.up.x * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local;
					y = forward.y - Vector3.up.y * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local;
					z = forward.z - Vector3.up.z * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local;
				}
				if (!(x * x + y * y + z * z < 0.001f)) {
					num4 = x;
					num5 = y;
					num6 = z;
				} else {
					var up = hand.up;
					var local2 = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
					if (local2 < Mathf.Epsilon) {
						num4 = up.x;
						num5 = up.y;
						num6 = up.z;
					} else {
						num4 = up.x - Vector3.up.x * (up.z * Vector3.up.z + (up.x * Vector3.up.x + up.y * Vector3.up.y)) / local2;
						num5 = up.y - Vector3.up.y * (up.z * Vector3.up.z + (up.x * Vector3.up.x + up.y * Vector3.up.y)) / local2;
						num6 = up.z - Vector3.up.z * (up.z * Vector3.up.z + (up.x * Vector3.up.x + up.y * Vector3.up.y)) / local2;
					}
				}
				if (!(Mathf.Sqrt(num6 * num6 + (num4 * num4 + num5 * num5)) > 1e-05f)) {
					x_2 = Vector3.zero.x;
					y_2 = Vector3.zero.y;
					z_2 = Vector3.zero.z;
				} else {
					x_2 = num4 / Mathf.Sqrt(num6 * num6 + (num4 * num4 + num5 * num5));
					y_2 = num5 / Mathf.Sqrt(num6 * num6 + (num4 * num4 + num5 * num5));
					z_2 = num6 / Mathf.Sqrt(num6 * num6 + (num4 * num4 + num5 * num5));
				}
				var quaternion = Quaternion.LookRotation(new Vector3(x_2, y_2, z_2), Vector3.up);
				var position = hand.position;
				platform.transform.SetPositionAndRotation(new Vector3(Vector3.down.x * (Mathf.Abs(num) * 0.5f + CurrentSize * 0.04f) + position.x, Vector3.down.y * (Mathf.Abs(num) * 0.5f + CurrentSize * 0.04f) + position.y, Vector3.down.z * (Mathf.Abs(num) * 0.5f + CurrentSize * 0.04f) + position.z), quaternion);
				platform.transform.localScale = new Vector3(num3, num, num2);
				num7 = true;
				platform.SetActive(num7);
			}
		}

		private GameObject MakePlatform()
		{
			// Rebuilt from native code (token 0x0600157B, RVA 0x30CCD3C)
			GameObject gameObject;
			if (platformPrefab == null) {
				var primitive = GameObject.CreatePrimitive(PrimitiveType.Cube);
				primitive.name = "Mod Platform";
				gameObject = primitive;
			} else {
				gameObject = Instantiate(platformPrefab);
			}
			Rigidbody rigidbody = default;
			if (gameObject.TryGetComponent<Rigidbody>(out rigidbody)) {
				rigidbody.isKinematic = true;
				rigidbody.useGravity = false;
			}
			var body = GrahamVRLocalPlayer.Body;
			int num;
			if (body != null) {
				var componentsInChildren = body.GetComponentsInChildren<Collider>(true);
				if (!(componentsInChildren.Length < 1)) {
					var local = 0;
					while (true) {
						var collider = componentsInChildren[(int)local];
						if (collider.attachedRigidbody != body) {
							num = local;
						} else {
							var componentsInChildren2 = gameObject.GetComponentsInChildren<Collider>(true);
							if (componentsInChildren2.Length < 1) {
								num = local;
							} else {
								var local2 = local;
								var local3 = 0;
								var num2 = componentsInChildren2.Length & 0xFFFFFFFF;
								while (true) {
									Physics.IgnoreCollision(componentsInChildren2[local3], collider, true);
									if (local3 + 1 < (int)componentsInChildren2.Length) {
										local3++;
										num2 = componentsInChildren2.Length;
										continue;
									}
									break;
								}
								num = local2;
							}
						}
						if (num + 1 < componentsInChildren.Length) {
							local = num + 1;
							continue;
						}
						break;
					}
				}
			}
			gameObject.SetActive(false);
			return gameObject;
		}

		private void HidePlatforms()
		{
			// Rebuilt from native code (token 0x0600157C, RVA 0x30CC1D8)
			if (leftPlatform != null) {
				leftPlatform.SetActive(false);
			}
			if (rightPlatform == null) return;
			rightPlatform.SetActive(false);
		}

		private void HandleGhostMonkey(GrahamVRNetworkPlayer local)
		{
			// Rebuilt from native code (token 0x0600157D, RVA 0x30C7D14)
			if (local == null) return;
			bool flag;
			if (!GhostMonkey) {
				flag = true;
			} else {
				flag = !GrahamVRMods.ReadButton(XRNode.LeftHand, UnityEngine.XR.CommonUsages.secondaryButton);
			}
			if (!(trackingWritten != flag)) {
				if (!forceTrackingWrite) return;
			}
			local.canTrack = flag;
			trackingWritten = flag;
			forceTrackingWrite = false;
		}

		private void OnLocalAvatarChanged(GrahamVRNetworkPlayer local)
		{
			// Rebuilt from native code (token 0x0600157E, RVA 0x30C72D8)
			trackedAvatar = local;
			forceTrackingWrite = true;
			float num;
			if (!Rgb) {
				num = -1f;
			} else if (local == null) {
				num = -1f;
			} else {
				num = Time.unscaledTime + 2.5f;
			}
			rgbResendAt = num;
			scalePublished = false;
		}

		private void ProcessRgbResend()
		{
			// Rebuilt from native code (token 0x0600157F, RVA 0x30C7DFC)
			if (rgbResendAt < 0f) return;
			if (Time.unscaledTime < rgbResendAt) return;
			rgbResendAt = !Rgb || SendRgb(true) ? -1f : Time.unscaledTime + 0.5f;
		}

		private bool SendRgb(bool on)
		{
			// Rebuilt from native code (token 0x06001580, RVA 0x30CC29C)
			bool flag;
			var localAvatar = GrahamVRMods.LocalAvatar;
			if (!(localAvatar == null)) {
				if (!(localAvatar.photonView == null || localAvatar.photonView.ViewID == 0)) {
					if (!PhotonNetwork.InRoom) {
						localAvatar.SetRGBMonkey(on);
						flag = true;
					} else {
						if (localAvatar.photonView.IsMine) {
							var flag2 = PhotonNetwork.RemoveBufferedRPCs(localAvatar.photonView.ViewID, "SetRGBMonkey", null);
						}
						var photonView = localAvatar.photonView;
						var array = new object[] { on };
						photonView.RPC("SetRGBMonkey", (on ? RpcTarget.AllBuffered : RpcTarget.All), array);
						if (on || !localAvatar.photonView.IsMine) {
							flag = true;
						} else {
							localAvatar.RefreshPlayerValues();
							flag = true;
						}
					}
					return flag;
				}
			}
			flag = false;
			return flag;
		}

		private void UpdateSize()
		{
			// Rebuilt from native code (token 0x06001581, RVA 0x30C81EC)
			var body = GrahamVRLocalPlayer.Body;
			var root = GrahamVRLocalPlayer.Root;
			if (body == null) return;
			if (root == null) return;
			if (root != scaledRoot) {
				scaledRoot = root;
				rootBaseScale = root.localScale;
				CurrentSize = 1f;
			}
			if (!(!SizeSpam || !ModsAllowed)) {
				var local = sizeSpamTime + Time.fixedDeltaTime * sizeSpamSpeed;
				sizeSpamTime = local;
				var local2 = ((sizeSpamMax - sizeSpamMin < 0.01f ? 0.01f : sizeSpamMax - sizeSpamMin) + (sizeSpamMax - sizeSpamMin < 0.01f ? 0.01f : sizeSpamMax - sizeSpamMin)) * Mathf.Floor(local / ((sizeSpamMax - sizeSpamMin < 0.01f ? 0.01f : sizeSpamMax - sizeSpamMin) + (sizeSpamMax - sizeSpamMin < 0.01f ? 0.01f : sizeSpamMax - sizeSpamMin)));
				var local3 = (sizeSpamMax - sizeSpamMin < 0.01f ? 0.01f : sizeSpamMax - sizeSpamMin) - Mathf.Abs(((local - local2) < 0 ? 0 : ((local - local2) > ((sizeSpamMax - sizeSpamMin < 0.01f ? 0.01f : sizeSpamMax - sizeSpamMin) + (sizeSpamMax - sizeSpamMin < 0.01f ? 0.01f : sizeSpamMax - sizeSpamMin)) ? (sizeSpamMax - sizeSpamMin < 0.01f ? 0.01f : sizeSpamMax - sizeSpamMin) + (sizeSpamMax - sizeSpamMin < 0.01f ? 0.01f : sizeSpamMax - sizeSpamMin) : local - local2)) - (sizeSpamMax - sizeSpamMin < 0.01f ? 0.01f : sizeSpamMax - sizeSpamMin));
				TargetSize = ((sizeSpamMin + local3) < minSize ? minSize : (sizeSpamMin + local3 > maxSize ? maxSize : sizeSpamMin + local3));
				if (!(!(Time.unscaledTime >= nextSpamPublish))) {
					nextSpamPublish = Time.unscaledTime + 0.5f;
					PublishSize();
				}
			}
			var num2 = TargetSize;
			float num;
			if (!limitSizeToRoom) {
				num = num2;
			} else if (!(num2 > minSize)) {
				num = num2;
			} else {
				var num3 = CeilingRoom(body, root);
				if (!((num2 < (num3 < 1f ? 1f : num3) ? num2 : (num3 < 1f ? 1f : num3)) > CurrentSize)) {
					num = (num2 < (num3 < 1f ? 1f : num3) ? num2 : (num3 < 1f ? 1f : num3));
				} else {
					var local4 = CurrentSize + (!((num2 < (num3 < 1f ? 1f : num3) ? num2 : (num3 < 1f ? 1f : num3)) - CurrentSize >= 0) ? -0.05f : 0.05f);
					if (SpaceToGrow(body, root, (!(Mathf.Abs((num2 < (num3 < 1f ? 1f : num3) ? num2 : (num3 < 1f ? 1f : num3)) - CurrentSize) <= 0.05f) ? local4 : (num2 < (num3 < 1f ? 1f : num3) ? num2 : (num3 < 1f ? 1f : num3))))) {
						num = (num2 < (num3 < 1f ? 1f : num3) ? num2 : (num3 < 1f ? 1f : num3));
					} else {
						num = CurrentSize;
					}
				}
			}
			SizeLimitedByRoom = num < TargetSize + -0.01f;
			if (!(Mathf.Abs(num - CurrentSize) < ((Mathf.Abs(CurrentSize) > Mathf.Abs(num) ? Mathf.Abs(CurrentSize) : Mathf.Abs(num)) * 1e-06f > (Mathf.Epsilon * 8f) ? (Mathf.Abs(CurrentSize) > Mathf.Abs(num) ? Mathf.Abs(CurrentSize) : Mathf.Abs(num)) * 1e-06f : Mathf.Epsilon * 8f))) {
				var fixedDeltaTime = Time.fixedDeltaTime;
				var local5 = CurrentSize + (!(num - CurrentSize >= 0) ? -(fixedDeltaTime * (sizeChangeSpeed * (CurrentSize < 1f ? 1f : CurrentSize))) : fixedDeltaTime * (sizeChangeSpeed * (CurrentSize < 1f ? 1f : CurrentSize)));
				CurrentSize = (!(Mathf.Abs(num - CurrentSize) <= fixedDeltaTime * (sizeChangeSpeed * (CurrentSize < 1f ? 1f : CurrentSize))) ? local5 : num);
				var position = body.transform.position;
				root.localScale = new Vector3(CurrentSize * rootBaseScale.x, CurrentSize * rootBaseScale.y, rootBaseScale.z * CurrentSize);
				var position2 = root.position;
				var position3 = body.transform.position;
				root.position = new Vector3(position2.x + (position.x - position3.x), position2.y + (position.y - position3.y), position2.z + (position.z - position3.z));
				Physics.SyncTransforms();
				ApplyMovement();
				scalePublished = false;
				var localAvatar = GrahamVRMods.LocalAvatar;
				if (localAvatar != null) {
					localAvatar.transform.localScale = new Vector3(CurrentSize * Vector3.one.x, CurrentSize * Vector3.one.y, Vector3.one.z * CurrentSize);
				}
				if (!(!(Time.unscaledTime >= nextResizePublish))) {
					nextResizePublish = Time.unscaledTime + 0.3f;
					PublishSize();
				}
			}
			if (!scalePublished) {
				if (!(!(Mathf.Abs(num - CurrentSize) < ((Mathf.Abs(CurrentSize) > Mathf.Abs(num) ? Mathf.Abs(CurrentSize) : Mathf.Abs(num)) * 1e-06f > (Mathf.Epsilon * 8f) ? (Mathf.Abs(CurrentSize) > Mathf.Abs(num) ? Mathf.Abs(CurrentSize) : Mathf.Abs(num)) * 1e-06f : Mathf.Epsilon * 8f)))) {
					PublishSize();
				}
			}
			if (!scaleGravityWithSize) return;
			if (Mathf.Abs(1f - CurrentSize) < (System.Math.Max(Mathf.Abs(CurrentSize), 1f) * 1e-06f > (Mathf.Epsilon * 8f) ? System.Math.Max(Mathf.Abs(CurrentSize), 1f) * 1e-06f : Mathf.Epsilon * 8f)) return;
			var gravity = Physics.gravity;
			var bodies = GrahamVRLocalPlayer.Bodies;
			if (bodies.Length < 1) return;
			var local6 = gravity.z * (CurrentSize + -1f);
			var local7 = gravity.y * (CurrentSize + -1f);
			var local8 = gravity.x * (CurrentSize + -1f);
			var local9 = 0;
			var num4 = bodies.Length & 0xFFFFFFFF;
			while (true) {
				var rigidbody = bodies[local9];
				if (!(rigidbody == null || rigidbody.isKinematic || !rigidbody.useGravity)) {
					rigidbody.AddForce(new Vector3(local8, local7, local6), ForceMode.Acceleration);
				}
				if (local9 + 1 < (int)bodies.Length) {
					local9++;
					num4 = bodies.Length;
					continue;
				}
				break;
			}
		}

		private float CeilingRoom(Rigidbody body, Transform root)
		{
			// Rebuilt from native code (token 0x06001582, RVA 0x30CD1E4)
			float height = Mathf.Max(0.5f, playerHeight);
			float reach = height * maxSize + 0.5f;
			int count = Physics.SphereCastNonAlloc(body.position + Vector3.up * (CurrentSize * 0.25f), Mathf.Min(CurrentSize, 1f) * 0.15f, Vector3.up, roomHits, reach, -1, QueryTriggerInteraction.Ignore);
			float nearest = reach;
			for (int i = 0; i < count; i++)
			{
				RaycastHit hit = roomHits[i];
				if (hit.distance <= 0f) continue;
				if (IsPlayerOrProp(hit.collider, root)) continue;
				if (hit.distance < Mathf.Max(CurrentSize, 0.5f) * 1.4f) continue;
				nearest = Mathf.Min(nearest, hit.distance);
			}
			return nearest >= reach ? maxSize : (nearest + CurrentSize * 0.25f - 0.1f) / height;
		}

		private bool SpaceToGrow(Rigidbody body, Transform root, float size)
		{
			// Rebuilt from native code (token 0x06001583, RVA 0x30CD468)
			bool flag;
			var position = body.position;
			var position2 = body.position;
			if (position2.y + ((playerHeight < 0.5f ? 0.5f : playerHeight) * size - size * 0.35f) * Vector3.up.y <= position.y + size * 0.6f * Vector3.up.y) {
				flag = true;
			} else {
				var num = Physics.OverlapCapsuleNonAlloc(new Vector3(position.x + size * 0.6f * Vector3.up.x, position.y + size * 0.6f * Vector3.up.y, position.z + size * 0.6f * Vector3.up.z), new Vector3(position2.x + ((playerHeight < 0.5f ? 0.5f : playerHeight) * size - size * 0.35f) * Vector3.up.x, position2.y + ((playerHeight < 0.5f ? 0.5f : playerHeight) * size - size * 0.35f) * Vector3.up.y, position2.z + ((playerHeight < 0.5f ? 0.5f : playerHeight) * size - size * 0.35f) * Vector3.up.z), size * 0.35f, roomOverlaps, -1, QueryTriggerInteraction.Ignore);
				if (num < 1) {
					flag = true;
				} else {
					var local = 0;
					while (true) {
						var isPlayerOrProp = IsPlayerOrProp(roomOverlaps[local], root);
						if (!isPlayerOrProp) {
							flag = isPlayerOrProp;
							break;
						}
						if (num - 1 != local) {
							local++;
							continue;
						}
						flag = isPlayerOrProp;
						break;
					}
				}
			}
			return flag;
		}

		private bool IsPlayerOrProp(Collider c, Transform root)
		{
			// Rebuilt from native code (token 0x06001584, RVA 0x30CD6B8)
			bool flag;
			if (c == null || c.attachedRigidbody != null || !(!(root != null) || !c.transform.IsChildOf(root)) || !(!(leftPlatform != null) || !c.transform.IsChildOf(leftPlatform.transform))) {
				flag = true;
			} else if (rightPlatform == null) {
				flag = false;
			} else {
				return c.transform.IsChildOf(rightPlatform.transform);
			}
			return flag;
		}

		private void PublishSize()
		{
			// Rebuilt from native code (token 0x06001585, RVA 0x30CD018)
			if (PhotonNetwork.LocalPlayer == null) return;
			var localPlayer = PhotonNetwork.LocalPlayer;
			var hashtable = new ExitGames.Client.Photon.Hashtable();
			hashtable["Scale"] = (object)CurrentSize;
			localPlayer.SetCustomProperties(hashtable, null, null);
			scalePublished = true;
			var localAvatar = GrahamVRMods.LocalAvatar;
			if (!PhotonNetwork.InRoom) return;
			if (localAvatar == null) return;
			if (localAvatar.photonView == null) return;
			if (localAvatar.photonView.ViewID == 0) return;
			localAvatar.RefreshPlayerValues();
		}

		private static bool ReadButton(XRNode node, InputFeatureUsage<bool> usage)
		{
			// Rebuilt from native code (token 0x06001587, RVA 0x30C9E84)
			return GrahamVRPCInput.Button(node, usage);
		}

		private static bool ReadGrip(XRNode node)
		{
			// Rebuilt from native code (token 0x06001588, RVA 0x30CC77C)
			return GrahamVRPCInput.Grip(node) > 0.5f;
		}

		private static Vector3 ReadVelocity(XRNode node)
		{
			// Rebuilt from native code (token 0x06001589, RVA 0x30CC6A8)
			return InputDevices.GetDeviceAtXRNode(node).TryGetFeatureValue(CommonUsages.deviceVelocity, out Vector3 velocity) ? velocity : Vector3.zero;
		}

		public GrahamVRMods()
		{
			// Rebuilt from native code (token 0x0600158A, RVA 0x30CD88C)
			handMenus = new List<GrahamVRModMenuDisplay>();
			menuItems = new List<MenuItem>
			{
				new MenuItem { playFabItemId = "MiniSizeMenu", menu = GrahamVRModMenuDisplay.MenuKind.MiniSize },
				new MenuItem { playFabItemId = "SMNU", menu = GrahamVRModMenuDisplay.MenuKind.Size },
				new MenuItem { playFabItemId = "SSZMNU", menu = GrahamVRModMenuDisplay.MenuKind.SuperSize },
				new MenuItem { playFabItemId = "MINIMENU", menu = GrahamVRModMenuDisplay.MenuKind.Mini },
				new MenuItem { playFabItemId = "MODMENU", menu = GrahamVRModMenuDisplay.MenuKind.Mod },
				new MenuItem { playFabItemId = "SUPERMENU", menu = GrahamVRModMenuDisplay.MenuKind.Super },
				new MenuItem { playFabItemId = "WINTERMENU", menu = GrahamVRModMenuDisplay.MenuKind.Seasonal },
				new MenuItem { playFabItemId = "PUNCHMENU", menu = GrahamVRModMenuDisplay.MenuKind.Punch }
			};
			leftPriority = new List<GrahamVRModMenuDisplay.MenuKind>
			{
				GrahamVRModMenuDisplay.MenuKind.Seasonal,
				GrahamVRModMenuDisplay.MenuKind.Super,
				GrahamVRModMenuDisplay.MenuKind.Mod,
				GrahamVRModMenuDisplay.MenuKind.Mini
			};
			stackedMenus = new List<GrahamVRModMenuDisplay.MenuKind> { GrahamVRModMenuDisplay.MenuKind.Punch };
			stackGap = 0.02f;
			rightPriority = new List<GrahamVRModMenuDisplay.MenuKind>
			{
				GrahamVRModMenuDisplay.MenuKind.SuperSize,
				GrahamVRModMenuDisplay.MenuKind.Size,
				GrahamVRModMenuDisplay.MenuKind.MiniSize
			};
			unlockAllInEditor = true;
			editorLeftKey = KeyCode.Z;
			editorRightKey = KeyCode.C;
			speedBoostMultiplier = 2f;
			extraSpeedBoostMultiplier = 3f;
			longArmsReach = 0.25f;
			flySpeed = 12f;
			flyAcceleration = 60f;
			lowGravityFactor = 0.69418955f;
			airSwimAcceleration = 1.43f;
			airSwimMinHandSpeed = 3.5f;
			platformSize = new Vector3(0.3f, 0.03f, 0.3f);
			minSize = 0.25f;
			maxSize = 3f;
			sizeStep = 0.1f;
			sizeChangeSpeed = 2f;
			limitSizeToRoom = true;
			playerHeight = 1.8f;
			scaleGravityWithSize = true;
			slowMoTimeScale = 0.3f;
			dashSpeed = 15f;
			dashCooldown = 1f;
			sizeSpamMin = 0.5f;
			sizeSpamMax = 2.5f;
			sizeSpamSpeed = 2f;
			hapticStrength = 0.3f;
			originalTimeScale = 1f;
			originalFixedDeltaTime = 0.02f;
			lastDashTime = -100f;
			sizeBeforeSpam = 1f;
			owned = new HashSet<GrahamVRModMenuDisplay.MenuKind>();
			baseHeights = new Dictionary<GrahamVRHandFollower, float>();
			trackingWritten = true;
			forceTrackingWrite = true;
			rgbResendAt = -1f;
			scalePublished = true;
			roomHits = new RaycastHit[16];
			roomOverlaps = new Collider[16];
			nowLeft = new List<GrahamVRModMenuDisplay>();
			nowRight = new List<GrahamVRModMenuDisplay>();
			shownLeftMenus = new List<GrahamVRModMenuDisplay>();
			shownRightMenus = new List<GrahamVRModMenuDisplay>();
			stackRest = new List<GrahamVRModMenuDisplay>();
			ownedBefore = new HashSet<GrahamVRModMenuDisplay.MenuKind>();
			signedInAt = -1f;
			TargetSize = 1f;
			CurrentSize = 1f;
			ModsAllowed = true;
		}
	}
}
