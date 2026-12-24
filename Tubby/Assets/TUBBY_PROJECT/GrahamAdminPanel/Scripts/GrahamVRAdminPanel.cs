using System;
using System.Collections.Generic;
using System.Reflection;
using GrahamVR.Networking;
using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

namespace GrahamVR.Admin
{
	[DefaultExecutionOrder(100)]
	[DisallowMultipleComponent]
	public class GrahamVRAdminPanel : MonoBehaviour
	{
		private struct SettingsSnapshot
		{
			public GrahamAdminButton toggleButton;

			public GrahamAdminButton toggleModifier;

			public GrahamAdminHand pointerHand;

			public GrahamAdminAnchor anchor;

			public float panelScale;

			public float backgroundOpacity;

			public float brightness;

			public float pointerSmoothing;

			public float pointerTilt;

			public bool rayFromVisibleHand;

			public bool particles;

			public bool haptics;

			public bool alwaysOnTop;

			public bool animations;

			public bool hoverSounds;

			public float uiVolume;
		}

		public const string Version = "2.0";

		private const string PrefsPrefix = "GrahamAdminPanel.";

		private const float OpenSeconds = 0.26f;

		private const float CloseSeconds = 0.17f;

		private static readonly List<GrahamVRAdminModule> pending;

		[Header("Controls")]
		public GrahamAdminButton toggleButton;

		public GrahamAdminButton toggleModifier;

		[Range(0f, 2f)]
		public float toggleHoldTime;

		public GrahamAdminHand pointerHand;

		[Range(0f, 135f)]
		public float pointerTilt;

		public bool rayFromVisibleHand;

		public Vector3 pointerRotationOffset;

		public Vector3 pointerPositionOffset;

		[Range(0f, 0.95f)]
		public float pointerSmoothing;

		public float maxPointerDistance;

		public bool haptics;

		public Key desktopToggleKey;

		public bool rememberSettings;

		[Header("Placement")]
		public GrahamAdminAnchor anchor;

		public float openDistance;

		public float openHeight;

		[Range(0.5f, 1.6f)]
		public float panelScale;

		public float metersPerUnit;

		public Vector2 panelSize;

		public int renderLayer;

		public bool alwaysOnTop;

		[Header("Look")]
		public string title;

		public Texture2D logo;

		public TMP_FontAsset font;

		public Material material;

		public Material outlineMaterial;

		public Material wireframeMaterial;

		public Material trailMaterial;

		public Material mirrorMaterial;

		public GrahamVRAdminWireLibrary wireLibrary;

		public bool particles;

		[Range(0f, 160f)]
		public int particleCount;

		[Range(0.2f, 1f)]
		public float backgroundOpacity;

		[Range(0.5f, 2.5f)]
		public float brightness;

		public bool animations;

		public GrahamVRAdminStyle style;

		[Header("Soundboard")]
		public AudioClip[] soundboardClips;

		[Header("Sound")]
		public AudioClip openSound;

		public AudioClip closeSound;

		public AudioClip hoverSound;

		public AudioClip pressSound;

		public AudioClip releaseSound;

		public AudioClip clickSound;

		[Range(0f, 1f)]
		public float uiVolume;

		[Range(0f, 1f)]
		public float clickVolume;

		public bool hoverSounds;

		[Header("Moderation")]
		public bool masterClientIsModerator;

		public bool adminOnly;

		public bool editorIsAdmin;

		public bool editorPreviewModerator;

		public string[] moderatorUserIds;

		[Header("World")]
		public Transform[] teleportPoints;

		private readonly List<GrahamVRAdminModule> modules;

		private readonly List<GrahamVRAdminModule> tickers;

		private readonly Dictionary<GrahamVRAdminModule, GrahamVRAdminSection> sections;

		private readonly List<GrahamVRAdminSection> shownNow;

		private readonly List<GrahamVRAdminSection> shownBefore;

		private GrahamVRAdminModule[] tickArray;

		private bool tickDirty;

		private bool modulesReady;

		private GameObject window;

		private Transform windowTransform;

		private Material panelMaterial;

		private Material shapeMaterial;

		private GrahamVRAdminDrawList draw;

		private GrahamVRAdminGui gui;

		private GrahamVRAdminWindow ui;

		private GrahamVRAdminHud hud;

		private GrahamVRAdminDebugDraw debugDraw;

		private AudioSource audioSource;

		private SettingsSnapshot inspectorSettings;

		private string factoryStyle;

		private float factoryHoldTime;

		private bool factoryResetPending;

		private bool placed;

		private Vector3 bodyLocalPosition;

		private Quaternion bodyLocalRotation;

		private Vector3 worldPosition;

		private Quaternion worldRotation;

		private bool dragging;

		private bool gripDragging;

		private Vector3 dragLocalPosition;

		private Vector3 smoothPosition;

		private Quaternion smoothRotation;

		private float settle;

		private float draggedDistance;

		private float draggedHeight;

		private bool visible;

		private float openAmount;

		private float shownFade;

		private bool toggleWasDown;

		private bool toggleConsumed;

		private float toggleDownTime;

		private bool triggerDown;

		private bool gripDown;

		private bool hasRay;

		private bool pointerOnPlane;

		private Vector2 smoothedPointer;

		private Vector3 rayOrigin;

		private Vector3 rayEnd;

		private Vector3 rayDirection;

		private bool rayHitsPanel;

		private float rayAlpha;

		private int lastHotId;

		private int nudgeDirection;

		private float nextNudge;

		private float lastClickTime;

		private float pressAmount;

		private float nextHoverSound;

		private bool wasActive;

		private float nextProfileRefresh;

		private static readonly HashSet<string> ModeratorModules;

		private bool builtFull;

		public static GrahamVRAdminPanel Instance { get; private set; }

		public bool IsOpen { get; private set; }

		public GrahamVRAdminRig Rig { get; private set; }

		public GrahamVRAdminNet Net { get; private set; }

		public GrahamVRAdminStats Stats { get; private set; }

		public GrahamAdminFont Font { get; private set; }

		public GrahamVRAdminHud Hud
		{
			get
			{
				// Rebuilt from native code (token 0x0600107D, RVA 0x3048CD4)
				return hud;
			}
		}

		public GrahamVRAdminWindow Window
		{
			get
			{
				// Rebuilt from native code (token 0x0600107E, RVA 0x3048CDC)
				return ui;
			}
		}

		public bool PointerOverPanel { get; private set; }

		public bool HasPointer
		{
			get
			{
				// Rebuilt from native code (token 0x06001081, RVA 0x3048CF4)
				if (!IsOpen) {
					return false;
				}
				return hasRay;
			}
		}

		public Ray PointerRay
		{
			get
			{
				// Rebuilt from native code (token 0x06001082, RVA 0x3048D14)
				Ray result = default;
				var x_2 = rayOrigin.x;
				var y_2 = rayOrigin.y;
				{
					var __copy6_3 = result.origin;
					__copy6_3.z = 0f;
					result.origin = __copy6_3;
				}
				result.direction = new Vector3(0f, 0f, 0f);
				var z_2 = rayOrigin.z;
				var x_3 = rayDirection.x;
				var y_3 = rayDirection.y;
				var z_3 = rayDirection.z;
				result.origin = new Vector3(x_2, y_2, z_2);
				float x;
				float y;
				float z;
				if (!(Mathf.Sqrt(z_3 * z_3 + (x_3 * x_3 + y_3 * y_3)) > 1e-05f)) {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					z = Vector3.zero.z;
				} else {
					x = x_3 / Mathf.Sqrt(z_3 * z_3 + (x_3 * x_3 + y_3 * y_3));
					y = y_3 / Mathf.Sqrt(z_3 * z_3 + (x_3 * x_3 + y_3 * y_3));
					z = z_3 / Mathf.Sqrt(z_3 * z_3 + (x_3 * x_3 + y_3 * y_3));
				}
				result.direction = new Vector3(x, y, z);
				return result;
			}
		}

		public bool PointerClickedOffPanel { get; private set; }

		public bool InVR
		{
			get
			{
				// Rebuilt from native code (token 0x06001085, RVA 0x3048E0C)
				return UnityEngine.XR.XRSettings.isDeviceActive;
			}
		}

		public IList<GrahamVRAdminModule> Modules
		{
			get
			{
				// Rebuilt from native code (token 0x06001086, RVA 0x3048E14)
				return modules;
			}
		}

		public string CurrentTab
		{
			get
			{
				// Rebuilt from native code (token 0x06001087, RVA 0x3048E1C)
				if (ui == null || ui.CurrentTab < 0 || ui.CurrentTab >= ui.Tabs.Count)
				{
					return string.Empty;
				}
				return ui.Tabs[ui.CurrentTab].Name;
			}
		}

		public GrahamVRAdminDebugDraw DebugDraw
		{
			get
			{
				// Rebuilt from native code (token 0x06001088, RVA 0x3048EB8)
				if (debugDraw == null) {
					if (material != null) {
						debugDraw = new GrahamVRAdminDebugDraw(material, renderLayer);
					}
				}
				return debugDraw;
			}
		}

		public Material SharedShapeMaterial
		{
			get
			{
				// Rebuilt from native code (token 0x06001089, RVA 0x3048F7C)
				if (shapeMaterial == null) {
					if (material != null) {
						shapeMaterial = new Material(material);
						shapeMaterial.name = "GrahamAdminPanel Shapes";
						shapeMaterial.renderQueue = 2450;
						shapeMaterial.SetFloat("_ZTest", 4f);
						shapeMaterial.SetFloat("_ZWrite", 1f);
						shapeMaterial.SetFloat("_Cull", 2f);
						shapeMaterial.SetFloat("_Fade", 1f);
					}
				}
				return shapeMaterial;
			}
		}

		public Transform HeadTransform
		{
			get
			{
				// Rebuilt from native code (token 0x0600108A, RVA 0x3049140)
				Transform head;
				if (Rig != null) {
					if (Rig.Refresh()) {
						head = Rig.Head;
						return head;
					}
				}
				var main = Camera.main;
				if (main == null) {
					head = null;
					return head;
				}
				return main.transform;
			}
		}

		public bool LocalFullAccess
		{
			get
			{
				// Rebuilt from native code (token 0x060010A6, RVA 0x304E6FC)
				bool flag;
				if (!UnityEngine.Application.isEditor || !editorIsAdmin) {
					var localRole = GrahamVR.Networking.GrahamVRModPass.LocalRole;
					if (!GrahamVR.Networking.GrahamVRModPass.LocalIsModerator) {
						flag = false;
						return flag;
					}
					if (localRole != "admin") {
						return localRole == "owner";
					}
					flag = true;
					return flag;
				}
				flag = !editorPreviewModerator;
				return flag;
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			// Rebuilt from native code (token 0x0600108B, RVA 0x30491F8)
			GrahamVRAdminPanel.Instance = null;
			var count = GrahamVRAdminPanel.pending.Count;
			GrahamVRAdminPanel.pending.Clear();
			if (count < 1) return;
		}

		public static void Register(GrahamVRAdminModule module)
		{
			// Rebuilt from native code (token 0x0600108C, RVA 0x30492D4)
			if (module == null) return;
			if (GrahamVRAdminPanel.Instance != null) {
				if (GrahamVRAdminPanel.Instance.modulesReady) {
					GrahamVRAdminPanel.Instance.AddModule(module);
					GrahamVRAdminPanel.Instance.BuildTabs();
					return;
				}
			}
			if (!GrahamVRAdminPanel.pending.Contains(module)) {
				GrahamVRAdminPanel.pending.Add(module);
			}
		}

		public T GetModule<T>() where T : GrahamVRAdminModule
		{
			// Rebuilt from native code (token 0x0600108D, RVA 0x35740B0)
			T t;
			var local = 0;
			while (true) {
				if (local >= modules.Count) {
					t = default;
					break;
				}
				var t_2 = modules[local] as T;
				if (t_2 != null) {
					t = t_2;
					break;
				}
				local++;
			}
			return t;
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600108E, RVA 0x3049FD0)
			if (Instance != null && Instance != this)
			{
				Debug.LogWarning("[GrahamAdminPanel] More than one GrahamAdminPanel in the scene; disabling " + name + ".");
				enabled = false;
				return;
			}
			Instance = this;
			GrahamVRAdminDrawList.LinearColorSpace = QualitySettings.activeColorSpace == ColorSpace.Linear;
			inspectorSettings = CaptureSettings();
			factoryStyle = JsonUtility.ToJson(style);
			factoryHoldTime = toggleHoldTime;
			LoadSettings();
			Rig = new GrahamVRAdminRig();
			Net = new GrahamVRAdminNet(this);
			Stats = new GrahamVRAdminStats();
			Font = GrahamAdminFont.Create(font);
			if (!Font.Valid)
			{
				Debug.LogWarning("[GrahamAdminPanel] No usable font: assign a TextMeshPro SDF font asset with a static ASCII atlas. Text will be missing.");
			}
			if (material == null)
			{
				var shader = Shader.Find("GrahamVR/Admin Panel UI");
				if (shader == null)
				{
					Debug.LogError("[GrahamAdminPanel] No material assigned and the Graham/Admin Panel UI shader wasn't found.");
				}
				else
				{
					material = new Material(shader);
				}
			}
			draw = new GrahamVRAdminDrawList("GrahamAdminPanel");
			draw.Font = Font;
			gui = new GrahamVRAdminGui();
			gui.DL = draw;
			gui.Style = style;
			ui = new GrahamVRAdminWindow();
			ui.Title = string.IsNullOrEmpty(title) ? "Tubby VR" : title;
			ui.HasLogo = logo != null;
			ui.Version = "Admin  v. 2.0.0";
			ui.Width = panelSize.x;
			ui.Height = panelSize.y;
			CreateWindow();
			if (material == null)
			{
				return;
			}
			hud = new GrahamVRAdminHud(material, Font, renderLayer);
			ApplyLook();
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x0600108F, RVA 0x304B1C4)
			if (GrahamVRAdminPanel.Instance == this) {
				Rig.Refresh();
				EnsureModules();
			}
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06001090, RVA 0x304B594)
			if (GrahamVRAdminPanel.Instance != this) return;
			if (Net == null) return;
			Net.Enable();
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06001091, RVA 0x304B670)
			if (GrahamVRAdminPanel.Instance != this) return;
			SetOpen(false);
			HideWindowNow();
			if (Net != null) {
				Net.Disable();
			}
			for (int local = 0; local < modules.Count; local++) {
				try {
					modules[local].OnShutdown();
				} catch (Exception exception) {
					Debug.LogException(exception);
				}
			}
			if (Rig == null) return;
			Rig.gravityHolds = 0;
			var grahamVRAdminRig = Rig;
			grahamVRAdminRig.GravityScale = 1f; grahamVRAdminRig.LowGravityFactor = 1f;
			grahamVRAdminRig.RestoreGravity();
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06001092, RVA 0x304BC08)
			if (Instance != this)
			{
				return;
			}
			Instance = null;
			if (window != null)
			{
				Destroy(window);
			}
			if (audioSource != null)
			{
				Destroy(audioSource.gameObject);
			}
			if (draw != null)
			{
				Destroy(draw.Mesh);
			}
			if (panelMaterial != null)
			{
				Destroy(panelMaterial);
			}
			if (shapeMaterial != null)
			{
				Destroy(shapeMaterial);
			}
			if (hud != null)
			{
				hud.Destroy();
			}
			if (debugDraw != null)
			{
				debugDraw.Destroy();
			}
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06001093, RVA 0x304BEB4)
			if (factoryResetPending) {
				factoryResetPending = false;
				DoFactoryReset();
			}
			PollToggle();
			if (Net.Frozen) {
				Net.Tick();
			}
			if (tickDirty) {
				tickArray = tickers.ToArray();
				tickDirty = false;
			}
			var local = 0;
			while (local < (int)tickArray.Length) {
				try {
					tickArray[local].OnUpdate();
					local++;
				} catch (Exception exception) {
					ModuleFailed(tickArray[local], exception);
					local++;
				}
			}
			if (!visible) {
				if (hud == null) return;
				if (hud.ShowFps) {
					var unscaledDeltaTime = Time.unscaledDeltaTime;
					Stats.Sample(unscaledDeltaTime);
					return;
				}
				return;
			}
			Stats.Sample(Time.unscaledDeltaTime);
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x06001094, RVA 0x304CDF8)
			if (Rig.Player != null) {
				if (!(Rig.gravityHolds == 0 && !(Rig.GravityScale != 1f) && !(Rig.LowGravityFactor != 1f) && !Rig.gravityOverridden)) {
					Rig.FixedTick();
				}
			}
			for (int local = 0; local < (int)tickArray.Length; local++) {
				try {
					tickArray[local].OnFixedUpdate();
				} catch (Exception exception) {
					ModuleFailed(tickArray[local], exception);
				}
			}
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06001095, RVA 0x304D24C)
			for (int local = 0; local < (int)tickArray.Length; local++) {
				try {
					tickArray[local].OnLateUpdate();
				} catch (Exception exception) {
					ModuleFailed(tickArray[local], exception);
				}
			}
			if (debugDraw != null) {
				debugDraw.Flush();
			}
			if (hud != null) {
				if (hud.NeedsTick) {
					hud.LateTick(this.HeadTransform, Stats, style, Rig);
				}
			}
			if (!visible) return;
			AnimateOpen();
			if (!visible) return;
			UpdatePlacement();
			UpdatePointer();
			BuildWindow();
		}

		public void Toggle()
		{
			// Rebuilt from native code (token 0x06001096, RVA 0x304E6EC)
			SetOpen(!IsOpen);
		}

		public void SetOpen(bool open)
		{
			// Rebuilt from native code (token 0x06001097, RVA 0x304B8A8)
			if (IsOpen == open) return;
			if (window != null) {
				if (!open) {
					IsOpen = false;
					gui.ClosePopup();
					gui.ActiveId = 0;
					if (dragging) {
						EndDrag();
					}
					PointerOverPanel = false; PointerClickedOffPanel = false;
					UpdateShown(false);
					for (int local = 0; local < modules.Count; local++) {
						SafeCall(modules[local], 1);
					}
					Play(closeSound, 1f); return;
				}
				if (!adminOnly || Net.LocalIsAdmin) {
					EnsureModules();
					if (!(builtFull == this.LocalFullAccess)) {
						BuildTabs();
					}
					IsOpen = true;
					Rig.Refresh();
					if (!visible) {
						if (!placed || !(anchor == GrahamAdminAnchor.WorldLocked)) {
							PlaceInFront();
							if (!visible) {
								openAmount = 0f;
								var position = windowTransform.position;
								smoothPosition = position;
								var rotation = windowTransform.rotation;
								smoothRotation = rotation;
							}
						} else {
							openAmount = 0f;
							var position2 = windowTransform.position;
							smoothPosition = position2;
							var rotation2 = windowTransform.rotation;
							smoothRotation = rotation2;
						}
					}
					visible = true;
					window.SetActive(true);
					var grahamVRAdminWindow = ui;
					triggerDown = true; gripDown = true;
					grahamVRAdminWindow.OnOpened(gui);
					RefreshProfile();
					for (int local2 = 0; local2 < modules.Count; local2++) {
						SafeCall(modules[local2], 0);
					}
					Play(openSound, 1f);
					Haptic(0.3f, 0.03f); return;
				}
				return;
			}
		}

		public void SelectTab(string tabName)
		{
			// Rebuilt from native code (token 0x06001098, RVA 0x304F4F0)
			if (ui == null) return;
			ui.SelectTab(tabName);
		}

		public void Notify(string message)
		{
			// Rebuilt from native code (token 0x06001099, RVA 0x3047538)
			if (hud != null)
			{
				hud.Notify(message);
			}
			if (ui != null && !string.IsNullOrEmpty(message))
			{
				ui.Notices.Add(new GrahamAdminNotice { Text = message, Time = Time.unscaledTime });
				if (ui.Notices.Count > 30)
				{
					ui.Notices.RemoveAt(0);
				}
				ui.UnseenNotices++;
			}
			Debug.Log("[GrahamAdminPanel] " + message);
		}

		public void Haptic(float amplitude, float seconds)
		{
			// Rebuilt from native code (token 0x0600109A, RVA 0x304EF60)
			if (!haptics) return;
			if (!UnityEngine.XR.XRSettings.isDeviceActive) return;
			GrahamVRAdminInput.Haptic(pointerHand, amplitude, seconds);
		}

		public void ResetPlacement()
		{
			// Rebuilt from native code (token 0x0600109B, RVA 0x304F504)
			placed = false;
			draggedDistance = -1f;
			if (!IsOpen) return;
			PlaceInFront();
			smoothPosition = windowTransform.position;
			smoothRotation = windowTransform.rotation;
		}

		public void ApplyLook()
		{
			// Rebuilt from native code (token 0x0600109C, RVA 0x304B0EC)
			if (panelMaterial != null) {
				panelMaterial.SetFloat("_ZTest", (!alwaysOnTop ? 4f : 8f));
				ApplyBrightness(panelMaterial);
			}
			if (hud != null) {
				ApplyBrightness(hud.Material);
			}
			if (gui == null) return;
			gui.AnimationsEnabled = animations;
		}

		private void ApplyBrightness(Material target)
		{
			// Rebuilt from native code (token 0x0600109D, RVA 0x304F56C)
			var local = (brightness < 0.25f ? 0.25f : (brightness > 4f ? 4f : brightness));
			target.SetFloat("_Brightness", local);
			target.SetFloat("_Lift", 1f / Mathf.Sqrt(local));
		}

		public void SaveSettings()
		{
			// Rebuilt from native code (token 0x0600109E, RVA 0x304F61C)
			ApplyLook();
			if (!rememberSettings) return;
			PlayerPrefs.SetInt("GrahamAdminPanel.toggleButton", (int)toggleButton);
			PlayerPrefs.SetInt("GrahamAdminPanel.toggleModifier", (int)toggleModifier);
			PlayerPrefs.SetInt("GrahamAdminPanel.pointerHand", (int)pointerHand);
			PlayerPrefs.SetInt("GrahamAdminPanel.anchor", (int)anchor);
			PlayerPrefs.SetFloat("GrahamAdminPanel.panelScale", panelScale);
			PlayerPrefs.SetFloat("GrahamAdminPanel.backgroundOpacity2", backgroundOpacity);
			PlayerPrefs.SetFloat("GrahamAdminPanel.brightness", brightness);
			PlayerPrefs.SetFloat("GrahamAdminPanel.pointerSmoothing", pointerSmoothing);
			PlayerPrefs.SetFloat("GrahamAdminPanel.pointerTilt", pointerTilt);
			PlayerPrefs.SetInt("GrahamAdminPanel.rayFromVisibleHand", (rayFromVisibleHand ? 1 : 0));
			PlayerPrefs.SetInt("GrahamAdminPanel.particles2", (particles ? 1 : 0));
			PlayerPrefs.SetInt("GrahamAdminPanel.haptics", (haptics ? 1 : 0));
			PlayerPrefs.SetInt("GrahamAdminPanel.alwaysOnTop", (alwaysOnTop ? 1 : 0));
			PlayerPrefs.SetInt("GrahamAdminPanel.animations", (animations ? 1 : 0));
			PlayerPrefs.SetInt("GrahamAdminPanel.hoverSounds", (hoverSounds ? 1 : 0));
			PlayerPrefs.SetFloat("GrahamAdminPanel.uiVolume", uiVolume);
			PlayerPrefs.SetInt("GrahamAdminPanel.saved", 1);
			PlayerPrefs.Save();
		}

		public void ResetSettings()
		{
			// Rebuilt from native code (token 0x0600109F, RVA 0x304F8FC)
			toggleButton = inspectorSettings.toggleButton;
			toggleModifier = inspectorSettings.toggleModifier;
			pointerHand = inspectorSettings.pointerHand;
			anchor = inspectorSettings.anchor;
			panelScale = inspectorSettings.panelScale;
			backgroundOpacity = inspectorSettings.backgroundOpacity;
			brightness = inspectorSettings.brightness;
			pointerSmoothing = inspectorSettings.pointerSmoothing;
			pointerTilt = inspectorSettings.pointerTilt;
			rayFromVisibleHand = inspectorSettings.rayFromVisibleHand;
			particles = inspectorSettings.particles;
			haptics = inspectorSettings.haptics;
			alwaysOnTop = inspectorSettings.alwaysOnTop;
			animations = inspectorSettings.animations;
			hoverSounds = inspectorSettings.hoverSounds;
			uiVolume = inspectorSettings.uiVolume;
			PlayerPrefs.DeleteKey("GrahamAdminPanel.saved");
			PlayerPrefs.Save();
			ApplyLook();
			ResetPlacement();
		}

		public void FactoryReset()
		{
			// Rebuilt from native code (token 0x060010A0, RVA 0x304F9E8)
			factoryResetPending = true;
		}

		private void DoFactoryReset()
		{
			// Rebuilt from native code (token 0x060010A1, RVA 0x304C080)
			var list = new List<GrahamVRAdminModule>();
			for (int local = 0; local < modules.Count; local++) {
				try {
					modules[local].OnShutdown();
				} catch (Exception exception) {
					Debug.LogException(exception);
				}
				modules[local].ticking = false;
				if (modules[local].GetType().IsDefined(typeof(GrahamAdminModuleIgnoreAttribute), false)) {
					list.Add(modules[local]);
				}
			}
			if (Net != null) {
				Net.SetFrozen(false);
			}
			if (Rig != null) {
				Rig.gravityHolds = 0;
				var grahamVRAdminRig = Rig;
				grahamVRAdminRig.GravityScale = 1f; grahamVRAdminRig.LowGravityFactor = 1f;
				grahamVRAdminRig.RestoreGravity();
			}
			var count = tickers.Count;
			tickers.Clear();
			if (!(count < 1)) {
			}
			tickDirty = true;
			var count2 = modules.Count;
			modules.Clear();
			if (!(count2 < 1)) {
			}
			sections.Clear();
			var count3 = shownBefore.Count;
			shownBefore.Clear();
			if (!(count3 < 1)) {
			}
			var count4 = shownNow.Count;
			shownNow.Clear();
			if (!(count4 < 1)) {
			}
			var array = new string[] { "saved", "toggleButton", "toggleModifier", "pointerHand", "anchor", "panelScale", "backgroundOpacity2", "brightness", "pointerSmoothing", "pointerTilt", "rayFromVisibleHand", "particles2", "haptics", "alwaysOnTop", "animations", "hoverSounds", "uiVolume", "favorites", "collapsed", "theme", "apefx", "apefx.share", "apefx.others" };
			if (!(array.Length < 1)) {
				var local2 = 0;
				var num = array.Length & 0xFFFFFFFF;
				while (true) {
					PlayerPrefs.DeleteKey("GrahamAdminPanel." + array[local2]);
					if (local2 + 1 < (int)array.Length) {
						local2 = local2 + 1; num = array.Length;
						continue;
					}
					break;
				}
			}
			GrahamVR.Networking.GrahamVRStaffTag.LocalShown = true;
			JsonUtility.FromJsonOverwrite(factoryStyle, style);
			toggleHoldTime = factoryHoldTime;
			ResetSettings();
			modulesReady = false;
			for (int local3 = 0; local3 < list.Count; local3++) {
				if (!GrahamVRAdminPanel.pending.Contains(list[local3])) {
					GrahamVRAdminPanel.pending.Add(list[local3]);
				}
			}
			EnsureModules();
			Notify("Admin panel reset to factory settings");
		}

		internal void SetTicking(GrahamVRAdminModule module, bool on)
		{
			// Rebuilt from native code (token 0x060010A2, RVA 0x3047344)
			if (!on) {
				tickers.Remove(module);
			} else if (!tickers.Contains(module)) {
				tickers.Add(module);
			}
			tickDirty = true;
		}

		internal static void ConfigureRenderer(MeshRenderer renderer)
		{
			// Rebuilt from native code (token 0x060010A3, RVA 0x3043510)
			renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			renderer.receiveShadows = false;
			renderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
			renderer.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
			renderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
			renderer.allowOcclusionWhenDynamic = false;
		}

		private void EnsureModules()
		{
			// Rebuilt from native code (token 0x060010A4, RVA 0x304B2AC)
			if (modulesReady)
			{
				return;
			}
			modulesReady = true;
			var types = FindModuleTypes();
			for (int i = 0; i < types.Count; i++)
			{
				GrahamVRAdminModule module;
				try
				{
					module = (GrahamVRAdminModule)Activator.CreateInstance(types[i]);
				}
				catch (Exception e)
				{
					Debug.LogException(e);
					continue;
				}
				AddModule(module);
			}
			for (int i = 0; i < pending.Count; i++)
			{
				AddModule(pending[i]);
			}
			pending.Clear();
			BuildTabs();
		}

		private void AddModule(GrahamVRAdminModule module)
		{
			// Rebuilt from native code (token 0x060010A5, RVA 0x3049584)
			if (modules.Contains(module))
			{
				return;
			}
			modules.Add(module);
			try
			{
				module.Attach(this);
			}
			catch (Exception e)
			{
				ModuleFailed(module, e);
			}
			var section = new GrahamVRAdminSection
			{
				Owner = module,
				Key = module.GetType().FullName,
				Name = module.Name,
				Tab = string.IsNullOrEmpty(module.Tab) ? GrahamAdminTabs.Experimental : module.Tab,
				Description = module.Description,
				Keywords = module.Keywords,
				Wide = module.Wide
			};
			section.Id = Hash(section.Key);
			section.Collapsed = !module.DefaultOpen;
			section.Visible = () => module.Visible;
			section.Draw = g => DrawModule(module, g);
			sections[module] = section;
		}

		private bool ModuleAllowed(GrahamVRAdminModule module, bool full)
		{
			// Rebuilt from native code (token 0x060010A7, RVA 0x304FDDC)
			if (!full) {
				return GrahamVRAdminPanel.ModeratorModules.Contains(module.GetType().Name);
			}
			return true;
		}

		private void BuildTabs()
		{
			// Rebuilt from native code (token 0x060010A8, RVA 0x30499F4)
			bool flag = default;
			modules.Sort(new System.Comparison<GrahamVRAdminModule>(GrahamVRAdminPanel.CompareModules));
			var currentTab = this.CurrentTab;
			var localFullAccess = this.LocalFullAccess;
			builtFull = localFullAccess;
			var grahamVRAdminWindow = ui;
			grahamVRAdminWindow.Version = (localFullAccess ? "Admin  v. " : "Moderator  v. ") + "2.0.0";
			var count = ui.Tabs.Count;
			ui.Tabs.Clear();
			if (!(count < 1)) {
			}
			var local = 0;
			while (local < GrahamAdminTabs.BuiltIn.Length) {
				var text = GrahamAdminTabs.BuiltIn[local];
				var local2 = 0;
				var local3 = local;
				var flag2 = localFullAccess;
				while (!(local2 >= modules.Count || flag2)) {
					if (sections[modules[local2]].Tab != text) {
						flag = false;
					} else {
						flag = ModuleAllowed(modules[local2], false);
					}
					local2 = local2 + 1;
					flag2 = flag;
				}
				if (flag2) {
					GetTab(text);
				}
				local = local3 + 1;
			}
			for (int local4 = 0; local4 < modules.Count; local4++) {
				var grahamVRAdminSection = sections[modules[local4]];
				if (grahamVRAdminSection.Tab != "Settings") {
					if (ModuleAllowed(modules[local4], localFullAccess)) {
						GetTab(grahamVRAdminSection.Tab).Sections.Add(grahamVRAdminSection);
					}
				}
			}
			var tab2 = GetTab("Favorites");
			var tab3 = GetTab("Settings");
			for (int local5 = 0; local5 < modules.Count; local5++) {
				var grahamVRAdminSection2 = sections[modules[local5]];
				if (grahamVRAdminSection2.Tab == "Settings") {
					if (ModuleAllowed(modules[local5], localFullAccess)) {
						tab3.Sections.Add(grahamVRAdminSection2);
					}
				}
			}
			LoadCardState();
			var local6 = 0;
			var local7 = false;
			while (!(local6 >= ui.Tabs.Count)) {
				var flag3 = ui.Tabs[local6].Name == currentTab;
				local6 = local6 + 1;
				local7 = local7 | flag3;
			}
			ui.SelectTab((local7 ? currentTab : "Players"));
		}

		private GrahamAdminTabInfo GetTab(string tabName)
		{
			// Rebuilt from native code (token 0x060010A9, RVA 0x304FE98)
			int num = default;
			for (int local = 0; local < ui.Tabs.Count; local++) {
				if (ui.Tabs[local].Name == tabName) {
					return ui.Tabs[local];
				}
			}
			var grahamAdminTabInfo = new GrahamAdminTabInfo { Name = tabName, Icon = GrahamVRAdminIcons.ForTab(tabName) };
			var num2 = GrahamAdminTabs.GroupOf(tabName);
			grahamAdminTabInfo.Group = num2;
			if (num2 <= 2) {
				for (int local2 = 0; local2 < ui.Tabs.Count; local2++) {
					if (ui.Tabs[local2].Group > grahamAdminTabInfo.Group) {
						num = local2;
						ui.Tabs.Insert(num, grahamAdminTabInfo);
						return grahamAdminTabInfo;
					}
				}
			}
			num = ui.Tabs.Count;
			ui.Tabs.Insert(num, grahamAdminTabInfo);
			return grahamAdminTabInfo;
		}

		private static int CompareModules(GrahamVRAdminModule a, GrahamVRAdminModule b)
		{
			// Rebuilt from native code (token 0x060010AA, RVA 0x3050614)
			int num;
			var num2 = a.Order.CompareTo(b.Order);
			if (num2 != 0) {
				num = num2;
			} else {
				num = String.CompareOrdinal(a.Name, b.Name);
			}
			return num;
		}

		private static int Hash(string text)
		{
			// Rebuilt from native code (token 0x060010AB, RVA 0x304FD64)
			int num;
			char c;
			if (text.Length < 1) {
				num = -0x7EE3623B;
			} else {
				var local = 0x811C9DC5;
				var local2 = 0;
				while (true) {
					c = text[local2];
					if (local2 + 1 < text.Length) {
						local = (uint)((local ^ (c & 0xFFFF)) * 0x1000193);
						local2++;
						continue;
					}
					break;
				}
				num = (int)((local ^ (c & 0xFFFF)) * 0x1000193);
			}
			return num;
		}

		private void DrawModule(GrahamVRAdminModule module, GrahamVRAdminGui g)
		{
			// Rebuilt from native code (token 0x060010AC, RVA 0x30506A8)
			if (!module.Failed) {
				try {
					module.OnGUI(g);
					return;
				} catch (Exception exception) {
					ModuleFailed(module, exception); return;
				}
			}
			g.Text("This tool threw an exception (see the log) and was switched off.", style.error);
			if (!g.Button("Retry", 0)) return;
			module.Failed = false;
		}

		private static List<Type> FindModuleTypes()
		{
			// Rebuilt from native code (token 0x060010AD, RVA 0x304F9F4)
			var result = new List<Type>();
			var baseType = typeof(GrahamVRAdminModule);
			Type[] types;
			try
			{
				types = baseType.Assembly.GetTypes();
			}
			catch (ReflectionTypeLoadException e)
			{
				types = e.Types;
			}
			foreach (var type in types)
			{
				// TODO(recon): virtual Type getter at vtable 0x298 read as ContainsGenericParameters; could be IsGenericTypeDefinition (token 0x060010AD)
				if (type != null && !type.IsAbstract && !type.ContainsGenericParameters && baseType.IsAssignableFrom(type) && !type.IsDefined(typeof(GrahamAdminModuleIgnoreAttribute), false) && type.GetConstructor(Type.EmptyTypes) != null)
				{
					result.Add(type);
				}
			}
			return result;
		}

		private void UpdateShown(bool open)
		{
			// Rebuilt from native code (token 0x060010AE, RVA 0x304F264)
			var count = shownNow.Count;
			shownNow.Clear();
			if (!(count < 1)) {
			}
			if (open) {
				ui.GatherShown(shownNow);
			}
			for (int local = 0; local < shownBefore.Count; local++) {
				if (!shownNow.Contains(shownBefore[local])) {
					SafeCall(((GrahamVRAdminModule)shownBefore[local].Owner), 3);
				}
			}
			for (int local2 = 0; local2 < shownNow.Count; local2++) {
				if (!shownBefore.Contains(shownNow[local2])) {
					SafeCall(((GrahamVRAdminModule)shownNow[local2].Owner), 2);
				}
			}
			var count2 = shownBefore.Count;
			shownBefore.Clear();
			if (!(count2 < 1)) {
			}
			shownBefore.AddRange(shownNow);
		}

		private void SafeCall(GrahamVRAdminModule module, int callback)
		{
			// Rebuilt from native code (token 0x060010AF, RVA 0x304ED08)
			if (module == null) return;
			if (!module.Failed) {
				try {
					switch (callback) {
						case 0:
							module.OnPanelOpened();
							return;
						case 1:
							module.OnPanelClosed();
							return;
						case 2:
							module.OnTabShown();
							return;
						case 3:
							module.OnTabHidden();
							return;
					}
					return;
				} catch (Exception exception) {
					ModuleFailed(module, exception); return;
				}
			}
		}

		private void ModuleFailed(GrahamVRAdminModule module, Exception e)
		{
			// Rebuilt from native code (token 0x060010B0, RVA 0x304CBEC)
			if (!module.Failed) {
				Debug.LogError("[GrahamAdminPanel] Tool '" + module.Name + "' threw and was switched off.");
				Debug.LogException(e);
			}
			module.Failed = true;
			module.ticking = false;
			SetTicking(module, false);
		}

		private void LoadCardState()
		{
			// Rebuilt from native code (token 0x060010B1, RVA 0x30500C0)
			ui.Favorites.Clear();
			string favorites = PlayerPrefs.GetString("GrahamAdminPanel.favorites", string.Empty);
			if (favorites.Length > 0)
			{
				foreach (string key in favorites.Split('|'))
				{
					if (key.Length > 0)
					{
						ui.Favorites.Add(key);
					}
				}
			}
			string collapsed = PlayerPrefs.GetString("GrahamAdminPanel.collapsed", null);
			if (collapsed == null)
			{
				return;
			}
			foreach (var pair in sections)
			{
				var section = pair.Value;
				section.Collapsed = collapsed.IndexOf("|" + section.Key + "|", StringComparison.Ordinal) >= 0;
			}
		}

		private void SaveCardState(bool favorites, bool collapsed)
		{
			// Rebuilt from native code (token 0x060010B2, RVA 0x3050804)
			if (favorites) {
				PlayerPrefs.SetString("GrahamAdminPanel.favorites", String.Join("|", ui.Favorites));
			}
			if (collapsed) {
				var stringBuilder = new System.Text.StringBuilder("|");
				foreach (var current in sections) {
					if (!current.Value.Collapsed) {
						continue;
					}
					var stringBuilder2 = stringBuilder.Append(current.Value.Key).Append('|');
				}
				PlayerPrefs.SetString("GrahamAdminPanel.collapsed", stringBuilder.ToString());
			}
			PlayerPrefs.Save();
		}

		private void PollToggle()
		{
			// Rebuilt from native code (token 0x060010B3, RVA 0x304CAF8)
			bool num;
			if (toggleButton == GrahamAdminButton.None || !GrahamVRAdminInput.Get(toggleButton) || !(toggleModifier == GrahamAdminButton.None || GrahamVRAdminInput.Get(toggleModifier))) {
				toggleConsumed = false;
				num = false;
			} else {
				if (!toggleWasDown) {
					toggleDownTime = Time.unscaledTime;
				}
				if (!toggleConsumed) {
					if (!(Time.unscaledTime - toggleDownTime >= toggleHoldTime)) {
						num = true;
					} else {
						toggleConsumed = true;
						SetOpen(!IsOpen);
						num = true;
					}
				} else {
					num = true;
				}
			}
			toggleWasDown = num;
		}

		private void UpdatePointer()
		{
			// Rebuilt from native code (token 0x060010B4, RVA 0x304D878)
			bool valid = XRSettings.isDeviceActive && Rig.Valid;
			Vector3 origin = Vector3.zero;
			Vector3 direction = Vector3.forward;
			bool wasTrigger = triggerDown;
			bool wasGrip = gripDown;
			Vector2 stick = Vector2.zero;
			bool onPlane = false;
			bool over = false;
			hasRay = false;
			if (!IsOpen)
			{
				triggerDown = false;
			}
			else if (!valid)
			{
				triggerDown = false;
				gripDown = false;
			}
			else
			{
				var hand = Rig.Hand(pointerHand);
				var follower = rayFromVisibleHand ? Rig.HandFollower(pointerHand) : null;
				if (hand != null)
				{
					Quaternion rotation = hand.rotation;
					var source = follower != null ? follower : hand;
					origin = source.position + rotation * pointerPositionOffset;
					direction = rotation * Quaternion.Euler(pointerTilt, 0f, 0f) * Quaternion.Euler(pointerRotationOffset) * Vector3.forward;
					hasRay = true;
				}
				float trigger = GrahamVRAdminInput.Trigger(pointerHand);
				triggerDown = triggerDown ? trigger > 0.35f : trigger > 0.65f;
				float grip = GrahamVRAdminInput.Grip(pointerHand);
				gripDown = gripDown ? grip > 0.45f : grip > 0.7f;
				stick = GrahamVRAdminInput.Stick(pointerHand);
				if (hasRay)
				{
					Vector3 forward = windowTransform.forward;
					float denominator = Vector3.Dot(direction, forward);
					if (Mathf.Abs(denominator) > 1e-05f)
					{
						float distance = Vector3.Dot(forward, windowTransform.position - origin) / denominator;
						if (distance > 0f && distance < maxPointerDistance)
						{
							Vector3 local = windowTransform.InverseTransformPoint(origin + direction * distance);
							var target = new Vector2(panelSize.x * 0.5f + local.x, panelSize.y * 0.5f - local.y);
							if (pointerOnPlane && pointerSmoothing > 0f)
							{
								target = Vector2.Lerp(smoothedPointer, target, 1f - Mathf.Pow(pointerSmoothing, Time.unscaledDeltaTime * 60f));
							}
							smoothedPointer = target;
							pointerOnPlane = true;
							over = ui.Contains(smoothedPointer);
							onPlane = true;
						}
					}
				}
			}
			if (!onPlane)
			{
				pointerOnPlane = false;
			}
			PointerOverPanel = over;
			gui.Mouse = smoothedPointer;
			gui.MouseValid = onPlane;
			gui.MouseInWindow = over && !dragging;
			gui.MouseDown = triggerDown && !dragging;
			gui.MouseClicked = triggerDown && !wasTrigger && over && !dragging;
			if (gripDown && !wasGrip && over && !dragging)
			{
				BeginDrag(true);
			}
			else if (dragging && !gripDown && gripDragging)
			{
				EndDrag();
			}
			gui.ScrollInput = 0f;
			gui.Nudge = 0;
			if (dragging)
			{
				if (Mathf.Abs(stick.y) > 0.25f)
				{
					float deltaTime = Time.unscaledDeltaTime;
					float length = dragLocalPosition.magnitude;
					if (length > 0.0001f)
					{
						dragLocalPosition *= Mathf.Clamp(length * (stick.y * deltaTime * 1.6f + 1f), 0.25f, 2.5f) / length;
					}
				}
			}
			else if (over)
			{
				if (Mathf.Abs(stick.y) > 0.25f && Mathf.Abs(stick.y) > Mathf.Abs(stick.x))
				{
					gui.ScrollInput = stick.y;
				}
				int nudge = stick.x > 0.6f ? 1 : (stick.x < -0.6f ? -1 : 0);
				if (nudge == 0)
				{
					nudgeDirection = 0;
				}
				else if (nudge != nudgeDirection)
				{
					nudgeDirection = nudge;
					gui.Nudge = nudge;
					nextNudge = Time.unscaledTime + 0.4f;
				}
				else if (Time.unscaledTime >= nextNudge)
				{
					gui.Nudge = nudge;
					nextNudge = Time.unscaledTime + 0.08f;
				}
			}
			else
			{
				nudgeDirection = 0;
			}
			rayOrigin = origin;
			rayDirection = direction;
			PointerClickedOffPanel = IsOpen && hasRay && triggerDown && !wasTrigger && !over && gui.ActiveId == 0;
			rayHitsPanel = onPlane && (over || gui.ActiveId != 0 || dragging);
			rayEnd = rayHitsPanel
				? windowTransform.TransformPoint(new Vector3(smoothedPointer.x - panelSize.x * 0.5f, panelSize.y * 0.5f - smoothedPointer.y, 0f))
				: origin + direction * 0.4f;
			if (gui.MouseClicked)
			{
				lastClickTime = Time.unscaledTime;
			}
			if (!triggerDown && wasActive)
			{
				Play(releaseSound, 0.8f);
			}
			wasActive = triggerDown && gui.ActiveId != 0;
		}

		private void CreateWindow()
		{
			// Rebuilt from native code (token 0x060010B5, RVA 0x304AD54)
			window = new GameObject("GrahamAdminPanel Window");
			window.layer = renderLayer;
			windowTransform = window.transform;
			window.AddComponent<MeshFilter>().sharedMesh = draw.Mesh;
			var meshRenderer = window.AddComponent<MeshRenderer>();
			GrahamVRAdminPanel.ConfigureRenderer(meshRenderer);
			if (material != null) {
				panelMaterial = new Material(material);
				panelMaterial.name = "GrahamAdminPanel (Instance)";
				if (Font.Valid) {
					panelMaterial.mainTexture = Font.Atlas;
				}
				if (logo != null) {
					panelMaterial.SetTexture("_LogoTex", logo);
				}
				meshRenderer.sharedMaterial = panelMaterial;
			}
			audioSource = new GameObject("GrahamAdminPanel Audio").AddComponent<AudioSource>();
			audioSource.playOnAwake = false;
			audioSource.spatialBlend = 0.35f;
			audioSource.dopplerLevel = 0;
			audioSource.minDistance = 0.6f;
			audioSource.maxDistance = 6f;
			audioSource.rolloffMode = AudioRolloffMode.Linear;
			draw.SetCanvas(panelSize.x, panelSize.y, 10f);
			ApplyLook();
			window.SetActive(false);
		}

		private void Play(AudioClip clip, float volume)
		{
			// Rebuilt from native code (token 0x060010B6, RVA 0x304EE48)
			if (clip == null) return;
			if (audioSource == null) return;
			if (!(uiVolume > 0)) return;
			audioSource.transform.position = windowTransform.position;
			audioSource.PlayOneShot(clip, uiVolume * volume);
		}

		private void AnimateOpen()
		{
			// Rebuilt from native code (token 0x060010B7, RVA 0x304D3DC)
			var unscaledDeltaTime = Time.unscaledDeltaTime;
			if (!IsOpen) {
				if (!animations || !(!(openAmount + unscaledDeltaTime / -0.17f < 0))) {
					openAmount = 0f;
					HideWindowNow();
					return;
				}
				var local = openAmount + unscaledDeltaTime / -0.17f;
				openAmount = openAmount + unscaledDeltaTime / -0.17f;
				if (local <= 0) {
					HideWindowNow();
					return;
				}
				return;
			}
			float num;
			if (!animations) {
				num = 1f;
			} else {
				num = (unscaledDeltaTime / 0.26f + openAmount > 1f ? 1f : unscaledDeltaTime / 0.26f + openAmount);
			}
			openAmount = num;
		}

		private void HideWindowNow()
		{
			// Rebuilt from native code (token 0x060010B8, RVA 0x304BB68)
			visible = false;
			openAmount = 0f;
			if (window == null) return;
			window.SetActive(false);
		}

		private void PlaceInFront()
		{
			// Rebuilt from native code (token 0x060010B9, RVA 0x304E83C)
			var headTransform = this.HeadTransform;
			if (headTransform == null) return;
			var forward = headTransform.forward;
			float x;
			float z;
			if (!(forward.x * forward.x + forward.z * forward.z < 1e-04f)) {
				x = forward.x;
				z = forward.z;
			} else {
				var up = headTransform.up;
				x = up.x;
				z = up.z;
			}
			float z_2;
			float x_2;
			float y;
			if (!(Mathf.Sqrt(x * x + z * z) > 1e-05f)) {
				z_2 = Vector3.zero.z;
				x_2 = Vector3.zero.x;
				y = Vector3.zero.y;
			} else {
				z_2 = z / Mathf.Sqrt(x * x + z * z);
				x_2 = x / Mathf.Sqrt(x * x + z * z);
				y = 0f / Mathf.Sqrt(x * x + z * z);
			}
			var local = (draggedDistance > 0 ? draggedDistance : openDistance);
			var local2 = (draggedDistance > 0 ? draggedHeight : openHeight);
			var position = headTransform.position;
			var local3 = z_2 * local + position.z + local2 * Vector3.up.z;
			var local4 = x_2 * local + position.x + Vector3.up.x * local2;
			var local5 = y * local + position.y + Vector3.up.y * local2;
			var position2 = headTransform.position;
			var quaternion = GrahamVRAdminPanel.FaceAway(new Vector3(local4, local5, local3), position2);
			windowTransform.SetPositionAndRotation(new Vector3(local4, local5, local3), quaternion);
			worldPosition = new Vector3(local4, local5, local3);
			worldRotation = quaternion;
			StoreBodyPose(new Vector3(local4, local5, local3), quaternion);
			placed = true;
		}

		private void StoreBodyPose(Vector3 position, Quaternion rotation)
		{
			// Rebuilt from native code (token 0x060010BA, RVA 0x3050F78)
			worldPosition.x = position.x;
			worldPosition.y = position.y;
			worldRotation.y = rotation.y;
			worldPosition.z = position.z;
			worldRotation.x = rotation.x;
			worldRotation.z = rotation.z;
			worldRotation.w = rotation.w;
			if (Rig.Root == null) return;
			var quaternion = Quaternion.Inverse(Rig.Root.rotation);
			var position2 = Rig.Root.position;
			bodyLocalPosition = quaternion * new Vector3(position.x - position2.x, position.y - position2.y, position.z - position2.z);
			bodyLocalRotation = new Quaternion(rotation.x * quaternion.w + rotation.w * quaternion.x + rotation.z * quaternion.y - rotation.y * quaternion.z, rotation.w * quaternion.y + rotation.y * quaternion.w + rotation.x * quaternion.z - rotation.z * quaternion.x, rotation.z * quaternion.w + rotation.w * quaternion.z + rotation.y * quaternion.x - rotation.x * quaternion.y, rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z);
		}

		private bool TargetPose(out Vector3 position, out Quaternion rotation)
		{
			// Rebuilt from native code (token 0x060010BB, RVA 0x3051154)
			var head = HeadTransform;
			position = worldPosition;
			rotation = worldRotation;
			if (dragging)
			{
				var pointer = PointerTransform();
				if (pointer == null || head == null)
				{
					return false;
				}
				position = pointer.position + pointer.rotation * dragLocalPosition;
			}
			else if (anchor == GrahamAdminAnchor.OffHand)
			{
				var hand = Rig.Valid ? Rig.Hand(GrahamVRAdminInput.Other(pointerHand)) : null;
				if (hand == null || head == null)
				{
					return true;
				}
				position = hand.position + Vector3.up * (panelSize.y * metersPerUnit * panelScale * 0.5f + 0.08f);
			}
			else
			{
				if (anchor != GrahamAdminAnchor.FollowBody || Rig.Root == null)
				{
					return true;
				}
				position = Rig.Root.position + Rig.Root.rotation * bodyLocalPosition;
				rotation = Rig.Root.rotation * bodyLocalRotation;
				return true;
			}
			rotation = FaceAway(position, head.position);
			return true;
		}

		private void UpdatePlacement()
		{
			// Rebuilt from native code (token 0x060010BC, RVA 0x304D46C)
			TargetPose(out var position, out var rotation);
			float deltaTime = Time.unscaledDeltaTime;
			if (dragging || settle > 0f)
			{
				float k = animations ? 1f - Mathf.Exp(deltaTime * -18f) : 1f;
				smoothPosition = Vector3.Lerp(smoothPosition, position, k);
				smoothRotation = Quaternion.Slerp(smoothRotation, rotation, k);
				settle -= deltaTime;
			}
			else
			{
				smoothPosition = position;
				smoothRotation = rotation;
			}
			float t = openAmount;
			float grow = IsOpen ? EaseOutBack(t) : GrahamVRAdminGui.EaseOut(t);
			Vector3 up = smoothRotation * Vector3.up;
			windowTransform.SetPositionAndRotation(smoothPosition + up * ((1f - GrahamVRAdminGui.EaseOut(t)) * -0.035f), smoothRotation);
			windowTransform.localScale = Vector3.one * (Mathf.LerpUnclamped(IsOpen ? 0.9f : 0.95f, 1f, grow) * (metersPerUnit * panelScale));
			float fade = IsOpen ? GrahamVRAdminGui.EaseOut(t) : t * t * (3f - 2f * t);
			if (panelMaterial != null && Mathf.Abs(fade - shownFade) > 0.001f)
			{
				shownFade = fade;
				panelMaterial.SetFloat("_Fade", fade);
			}
		}

		private static float EaseOutBack(float t)
		{
			// Rebuilt from native code (token 0x060010BD, RVA 0x305161C)
			return (t < 0 ? -1f : (t > 1f ? 1f : t) + -1f) * ((t < 0 ? -1f : (t > 1f ? 1f : t) + -1f) * 1.4f) + ((t < 0 ? -1f : (t > 1f ? 1f : t) + -1f) * ((t < 0 ? -1f : (t > 1f ? 1f : t) + -1f) * ((t < 0 ? -1f : (t > 1f ? 1f : t) + -1f) * 2.4f)) + 1f);
		}

		private void BeginDrag(bool fromGrip)
		{
			// Rebuilt from native code (token 0x060010BE, RVA 0x3050CEC)
			var transform = PointerTransform();
			if (transform != null) {
				dragging = true;
				gripDragging = fromGrip;
				var quaternion = Quaternion.Inverse(transform.rotation);
				var position = transform.position;
				dragLocalPosition = quaternion * new Vector3(smoothPosition.x - position.x, smoothPosition.y - position.y, smoothPosition.z - position.z);
				if (!(anchor != GrahamAdminAnchor.OffHand)) {
					anchor = GrahamAdminAnchor.FollowBody;
				}
				gui.ActiveId = 0;
				Play(((pressSound != null) ? pressSound : clickSound), 0.8f);
				Haptic(0.25f, 0.03f);
			}
		}

		private void EndDrag()
		{
			// Rebuilt from native code (token 0x060010BF, RVA 0x304EFF4)
			dragging = false; gripDragging = false;
			var transform = PointerTransform();
			var headTransform = this.HeadTransform;
			if (transform != null) {
				if (headTransform != null) {
					var position = transform.position;
					var vector3 = transform.rotation * dragLocalPosition;
					var position2 = headTransform.position;
					var quaternion = GrahamVRAdminPanel.FaceAway(new Vector3(position.x + vector3.x, position.y + vector3.y, position.z + vector3.z), position2);
					StoreBodyPose(new Vector3(position.x + vector3.x, position.y + vector3.y, position.z + vector3.z), quaternion);
					var position3 = headTransform.position;
					draggedHeight = ((position.y + vector3.y - position3.y) < -0.8f ? -0.8f : (position.y + vector3.y - position3.y > 0.6f ? 0.6f : position.y + vector3.y - position3.y));
					var local = (position.x + vector3.x - position3.x) * (position.x + vector3.x - position3.x) + (position.z + vector3.z - position3.z) * (position.z + vector3.z - position3.z);
					draggedDistance = (Mathf.Sqrt(local) < 0.25f ? 0.25f : (Mathf.Sqrt(local) > 2.5f ? 2.5f : Mathf.Sqrt(local)));
				}
			}
			placed = true;
			settle = 0.35f;
			Play(releaseSound, 0.7f);
		}

		private Transform PointerTransform()
		{
			// Rebuilt from native code (token 0x060010C0, RVA 0x3051554)
			if (!UnityEngine.XR.XRSettings.isDeviceActive || !Rig.Valid) {
				var main = Camera.main;
				if (main == null) {
					return null;
				}
				return main.transform;
			}
			return Rig.Hand(pointerHand);
		}

		private static Quaternion FaceAway(Vector3 position, Vector3 eye)
		{
			// Rebuilt from native code (token 0x060010C1, RVA 0x3050EA4)
			float x;
			float y;
			float z;
			float w;
			if (!((position.z - eye.z) * (position.z - eye.z) + ((position.x - eye.x) * (position.x - eye.x) + (position.y - eye.y) * (position.y - eye.y)) > 1e-06f)) {
				x = Quaternion.identity.x;
				y = Quaternion.identity.y;
				z = Quaternion.identity.z;
				w = Quaternion.identity.w;
			} else {
				var quaternion = Quaternion.LookRotation(new Vector3(position.x - eye.x, position.y - eye.y, position.z - eye.z), Vector3.up);
				x = quaternion.x;
				y = quaternion.y;
				z = quaternion.z;
				w = quaternion.w;
			}
			return new Quaternion(x, y, z, w);
		}

		private void BuildWindow()
		{
			// Rebuilt from native code (token 0x060010C2, RVA 0x304E370)
			if (!(!(Time.unscaledTime >= nextProfileRefresh))) {
				RefreshProfile();
			}
			gui.Style = style;
			gui.AnimationsEnabled = animations;
			var num3 = particleCount;
			var grahamVRAdminWindow = ui;
			var flag = particles;
			grahamVRAdminWindow.Width = panelSize.x;
			grahamVRAdminWindow.Height = panelSize.y;
			grahamVRAdminWindow.Particles = flag;
			grahamVRAdminWindow.ParticleCount = num3;
			grahamVRAdminWindow.BackgroundOpacity = backgroundOpacity;
			if (!(!flag || panelMaterial == null)) {
				var particleArea = ui.ParticleArea;
				panelMaterial.SetVector("_ParticleRect", new Vector4(particleArea.x - panelSize.x * 0.5f, panelSize.y * 0.5f - (particleArea.height + particleArea.y), particleArea.width, particleArea.height));
			}
			draw.SetCanvas(panelSize.x, panelSize.y, 10f);
			UpdateShown(IsOpen);
			ui.Build(gui, Time.unscaledTime, Time.unscaledDeltaTime);
			DrawPointer();
			draw.Upload();
			if (ui.CloseRequested) {
				SetOpen(false);
			}
			if (!ui.DragStarted) {
				if (dragging) {
					if (!(gripDragging || triggerDown)) {
						EndDrag();
					}
				}
			} else if (dragging) {
				if (!(gripDragging || triggerDown)) {
					EndDrag();
				}
			} else {
				BeginDrag(false);
			}
			bool num;
			if (!ui.FavoritesChanged) {
				if (ui.CollapseChanged) {
					num = true;
					SaveCardState(ui.FavoritesChanged, num);
				}
			} else {
				num = ui.CollapseChanged;
				SaveCardState(ui.FavoritesChanged, num);
			}
			var hotId = gui.HotId;
			if (!(hotId == 0 || hotId == lastHotId || !IsOpen)) {
				Haptic(0.06f, 0.01f);
				if (!(!hoverSounds || !(Time.unscaledTime >= nextHoverSound))) {
					Play(hoverSound, 0.45f);
					nextHoverSound = Time.unscaledTime + 0.06f;
				}
			}
			if (hotId == 0 || !gui.MouseClicked) {
				lastHotId = hotId;
				return;
			}
			Haptic(0.22f, 0.02f);
			var local = ((pressSound != null) ? pressSound : clickSound);
			float num2;
			if (pressSound == null) {
				num2 = clickVolume * 4f;
				Play(local, num2);
				lastHotId = hotId;
				return;
			}
			num2 = 0.9f;
			Play(local, num2);
			lastHotId = hotId;
		}

		private void RefreshProfile()
		{
			// Rebuilt from native code (token 0x060010C3, RVA 0x304EB50)
			nextProfileRefresh = Time.unscaledTime + 1f;
			string nickName = PhotonNetwork.LocalPlayer != null ? PhotonNetwork.LocalPlayer.NickName : null;
			string text = !string.IsNullOrEmpty(nickName) ? nickName : PlayerPrefs.GetString("Username", string.Empty);
			ui.Nickname = string.IsNullOrEmpty(text) ? "Player" : text;
			var manager = GrahamVRNetworkManager.Instance;
			if (manager == null)
			{
				return;
			}
			var colour = manager.Colour;
			ui.AvatarColor = new Color(colour.r, colour.g, colour.b, 1f);
		}

		private void DrawPointer()
		{
			// Rebuilt from native code (token 0x060010C4, RVA 0x3051668)
			float num;
			if (!IsOpen) {
				num = 0;
			} else {
				num = (!hasRay ? 0 : 1f);
			}
			var unscaledDeltaTime = Time.unscaledDeltaTime;
			Mathf.Abs(num - rayAlpha);
			rayAlpha = (!(Mathf.Abs(num - rayAlpha) <= unscaledDeltaTime * 8f) ? rayAlpha + (!(num - rayAlpha >= 0) ? -(unscaledDeltaTime * 8f) : unscaledDeltaTime * 8f) : num);
			float num2;
			if (!triggerDown) {
				num2 = 0;
			} else {
				num2 = (!rayHitsPanel ? 0 : 1f);
			}
			var unscaledDeltaTime2 = Time.unscaledDeltaTime;
			pressAmount = (!(Mathf.Abs(num2 - pressAmount) <= unscaledDeltaTime2 * 12f) ? pressAmount + (!(num2 - pressAmount >= 0) ? -(unscaledDeltaTime2 * 12f) : unscaledDeltaTime2 * 12f) : num2);
			if (rayAlpha <= 0.01f) return;
			var headTransform = this.HeadTransform;
			var vector3 = windowTransform.InverseTransformPoint(rayOrigin);
			var vector32 = windowTransform.InverseTransformPoint(rayEnd);
			float num3;
			float num4;
			float num5;
			if (headTransform == null) {
				num3 = vector3.x + Vector3.back.x;
				num4 = vector3.y + Vector3.back.y;
				num5 = vector3.z + Vector3.back.z;
			} else {
				var vector33 = windowTransform.InverseTransformPoint(headTransform.position);
				num3 = vector33.x;
				num4 = vector33.y;
				num5 = vector33.z;
			}
			var lossyScale = windowTransform.lossyScale;
			var local = (Vector3.zero.z + 5f > vector3.z ? Vector3.zero.z + 5f : vector3.z) - (Vector3.zero.z + -5f < vector3.z ? Vector3.zero.z + -5f : vector3.z);
			var local2 = (Vector3.zero.x + panelSize.x * 1.6f * 0.5f > vector3.x ? Vector3.zero.x + panelSize.x * 1.6f * 0.5f : vector3.x) - (vector3.x > (Vector3.zero.x - panelSize.x * 1.6f * 0.5f) ? Vector3.zero.x - panelSize.x * 1.6f * 0.5f : vector3.x);
			var local3 = (Vector3.zero.y + panelSize.y * 1.6f * 0.5f > vector3.y ? Vector3.zero.y + panelSize.y * 1.6f * 0.5f : vector3.y) - (vector3.y > (Vector3.zero.y - panelSize.y * 1.6f * 0.5f) ? Vector3.zero.y - panelSize.y * 1.6f * 0.5f : vector3.y);
			var local4 = (vector3.x > (Vector3.zero.x - panelSize.x * 1.6f * 0.5f) ? Vector3.zero.x - panelSize.x * 1.6f * 0.5f : vector3.x) + local2 * 0.5f;
			var local5 = (vector3.y > (Vector3.zero.y - panelSize.y * 1.6f * 0.5f) ? Vector3.zero.y - panelSize.y * 1.6f * 0.5f : vector3.y) + local3 * 0.5f;
			var local6 = ((local * 0.5f + ((Vector3.zero.z + -5f < vector3.z ? Vector3.zero.z + -5f : vector3.z) + local * 0.5f)) > vector32.z ? local * 0.5f + ((Vector3.zero.z + -5f < vector3.z ? Vector3.zero.z + -5f : vector3.z) + local * 0.5f) : vector32.z) - ((Vector3.zero.z + -5f < vector3.z ? Vector3.zero.z + -5f : vector3.z) + local * 0.5f - local * 0.5f < vector32.z ? (Vector3.zero.z + -5f < vector3.z ? Vector3.zero.z + -5f : vector3.z) + local * 0.5f - local * 0.5f : vector32.z);
			var local7 = (local2 * 0.5f + local4 > vector32.x ? local2 * 0.5f + local4 : vector32.x) - (vector32.x > (local4 - local2 * 0.5f) ? local4 - local2 * 0.5f : vector32.x);
			var local8 = (local3 * 0.5f + local5 > vector32.y ? local3 * 0.5f + local5 : vector32.y) - (vector32.y > (local5 - local3 * 0.5f) ? local5 - local3 * 0.5f : vector32.y);
			var local9 = ((Vector3.zero.z + -5f < vector3.z ? Vector3.zero.z + -5f : vector3.z) + local * 0.5f - local * 0.5f < vector32.z ? (Vector3.zero.z + -5f < vector3.z ? Vector3.zero.z + -5f : vector3.z) + local * 0.5f - local * 0.5f : vector32.z) + local6 * 0.5f;
			{
				var __copy47_3 = draw.bounds.extents;
				__copy47_3.z = local6 * 0.5f;
				draw.bounds.extents = __copy47_3;
			}
			var grahamVRAdminDrawList = draw;
			{
				var __copy49_3 = grahamVRAdminDrawList.bounds.extents;
				__copy49_3.x = local7 * 0.5f;
				grahamVRAdminDrawList.bounds.extents = __copy49_3;
			}
			{
				var __copy49_61 = grahamVRAdminDrawList.bounds.extents;
				__copy49_61.y = local8 * 0.5f;
				grahamVRAdminDrawList.bounds.extents = __copy49_61;
			}
			grahamVRAdminDrawList.bounds.center = new Vector3((vector32.x > (local4 - local2 * 0.5f) ? local4 - local2 * 0.5f : vector32.x) + local7 * 0.5f, (vector32.y > (local5 - local3 * 0.5f) ? local5 - local3 * 0.5f : vector32.y) + local8 * 0.5f, local9);
			float x;
			float y;
			float z;
			if (UnityEngine.XR.XRSettings.isDeviceActive) {
				var local10 = ((vector32.y - vector3.y) * (num5 - vector3.z) - (vector32.z - vector3.z) * (num4 - vector3.y)) * ((vector32.y - vector3.y) * (num5 - vector3.z) - (vector32.z - vector3.z) * (num4 - vector3.y));
				var local11 = ((vector32.z - vector3.z) * (num3 - vector3.x) - (vector32.x - vector3.x) * (num5 - vector3.z)) * ((vector32.z - vector3.z) * (num3 - vector3.x) - (vector32.x - vector3.x) * (num5 - vector3.z));
				var local12 = ((vector32.x - vector3.x) * (num4 - vector3.y) - (vector32.y - vector3.y) * (num3 - vector3.x)) * ((vector32.x - vector3.x) * (num4 - vector3.y) - (vector32.y - vector3.y) * (num3 - vector3.x));
				if (!(!(local12 + (local10 + local11) > 1e-08f))) {
					if (!(Mathf.Sqrt(local12 + (local10 + local11)) > 1e-05f)) {
						x = Vector3.zero.x;
						y = Vector3.zero.y;
						z = Vector3.zero.z;
					} else {
						var local13 = ((vector32.y - vector3.y) * (num5 - vector3.z) - (vector32.z - vector3.z) * (num4 - vector3.y)) / Mathf.Sqrt(local12 + (local10 + local11));
						var local14 = ((vector32.z - vector3.z) * (num3 - vector3.x) - (vector32.x - vector3.x) * (num5 - vector3.z)) / Mathf.Sqrt(local12 + (local10 + local11));
						var local15 = ((vector32.x - vector3.x) * (num4 - vector3.y) - (vector32.y - vector3.y) * (num3 - vector3.x)) / Mathf.Sqrt(local12 + (local10 + local11));
						x = local13;
						y = local14;
						z = local15;
					}
					var color32 = GrahamVRAdminDrawList.ToVertex(style.pointerRay);
					var color322 = GrahamVRAdminGui.Fade(color32, rayAlpha * 0.05f);
					var color323 = GrahamVRAdminGui.Fade(color32, rayAlpha * (!rayHitsPanel ? 0 : 1f));
					var grahamVRAdminDrawList2 = draw;
					var color324 = GrahamVRAdminGui.Fade(color322, 0.5f);
					var color325 = GrahamVRAdminGui.Fade(color323, 0.35f);
					grahamVRAdminDrawList2.LocalStrip(new Vector3(vector3.x + 0.0045f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * x, vector3.y + 0.0045f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * y, vector3.z + 0.0045f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * z), new Vector3(vector3.x - 0.0045f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * x, vector3.y - 0.0045f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * y, vector3.z - 0.0045f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * z), new Vector3(vector32.x - 0.0045f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * x, vector32.y - 0.0045f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * y, vector32.z - 0.0045f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * z), new Vector3(vector32.x + 0.0045f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * x, vector32.y + 0.0045f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * y, vector32.z + 0.0045f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * z), 0.0045f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) + 0.0045f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x), 0.0045f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x), color324, color325);
					draw.LocalStrip(new Vector3(vector3.x + 0.0011f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * x, vector3.y + 0.0011f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * y, vector3.z + 0.0011f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * z), new Vector3(vector3.x - 0.0011f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * x, vector3.y - 0.0011f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * y, vector3.z - 0.0011f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * z), new Vector3(vector32.x - 0.0011f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * x, vector32.y - 0.0011f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * y, vector32.z - 0.0011f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * z), new Vector3(vector32.x + 0.0011f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * x, vector32.y + 0.0011f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * y, vector32.z + 0.0011f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) * z), 0.0011f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x) + 0.0011f / (lossyScale.x < 1e-06f ? 1e-06f : lossyScale.x), 0f, color322, color323);
				}
			}
			if (!rayHitsPanel) return;
			if (!IsOpen) return;
			var unscaledTime = Time.unscaledTime;
			ui.DrawCursor(smoothedPointer, pressAmount, (!((unscaledTime - lastClickTime) / 0.35f <= 1f) ? -1f : (unscaledTime - lastClickTime) / 0.35f), rayAlpha);
		}

		private SettingsSnapshot CaptureSettings()
		{
			// Rebuilt from native code (token 0x060010C5, RVA 0x304A720)
			return new SettingsSnapshot
			{
				toggleButton = toggleButton,
				toggleModifier = toggleModifier,
				pointerHand = pointerHand,
				anchor = anchor,
				panelScale = panelScale,
				backgroundOpacity = backgroundOpacity,
				brightness = brightness,
				pointerSmoothing = pointerSmoothing,
				pointerTilt = pointerTilt,
				rayFromVisibleHand = rayFromVisibleHand,
				particles = particles,
				haptics = haptics,
				alwaysOnTop = alwaysOnTop,
				animations = animations,
				hoverSounds = hoverSounds,
				uiVolume = uiVolume
			};
		}

		private void LoadSettings()
		{
			// Rebuilt from native code (token 0x060010C6, RVA 0x304A794)
			if (!rememberSettings) return;
			if (PlayerPrefs.GetInt("GrahamAdminPanel.saved", 0) != 1) return;
			var int2 = PlayerPrefs.GetInt("GrahamAdminPanel.toggleButton", (int)toggleButton);
			toggleButton = (GrahamAdminButton)(int2 < 0 ? 0 : (int2 < GrahamVRAdminInput.ButtonNames.Length - 1 ? int2 : GrahamVRAdminInput.ButtonNames.Length - 1));
			var int3 = PlayerPrefs.GetInt("GrahamAdminPanel.toggleModifier", (int)toggleModifier);
			toggleModifier = (GrahamAdminButton)(int3 < 0 ? 0 : (int3 < GrahamVRAdminInput.ButtonNames.Length - 1 ? int3 : GrahamVRAdminInput.ButtonNames.Length - 1));
			pointerHand = (GrahamAdminHand)(PlayerPrefs.GetInt("GrahamAdminPanel.pointerHand", (int)pointerHand) > 0 ? 1 : 0);
			anchor = (GrahamAdminAnchor)System.Math.Max((int)System.Math.Min(PlayerPrefs.GetInt("GrahamAdminPanel.anchor", (int)anchor), 2), 0);
			var float2 = PlayerPrefs.GetFloat("GrahamAdminPanel.panelScale", panelScale);
			panelScale = (float2 < 0.5f ? 0.5f : (float2 > 1.6f ? 1.6f : float2));
			var float3 = PlayerPrefs.GetFloat("GrahamAdminPanel.backgroundOpacity2", backgroundOpacity);
			backgroundOpacity = (float3 < 0.2f ? 0.2f : (float3 > 1f ? 1f : float3));
			var float4 = PlayerPrefs.GetFloat("GrahamAdminPanel.brightness", brightness);
			brightness = (float4 < 0.5f ? 0.5f : (float4 > 2.5f ? 2.5f : float4));
			var float5 = PlayerPrefs.GetFloat("GrahamAdminPanel.pointerSmoothing", pointerSmoothing);
			pointerSmoothing = (float5 < 0 ? 0 : (float5 > 0.95f ? 0.95f : float5));
			var float6 = PlayerPrefs.GetFloat("GrahamAdminPanel.pointerTilt", pointerTilt);
			pointerTilt = (float6 < 0 ? 0 : (float6 > 135f ? 135f : float6));
			rayFromVisibleHand = PlayerPrefs.GetInt("GrahamAdminPanel.rayFromVisibleHand", (rayFromVisibleHand ? 1 : 0)) == 1;
			particles = PlayerPrefs.GetInt("GrahamAdminPanel.particles2", (particles ? 1 : 0)) == 1;
			haptics = PlayerPrefs.GetInt("GrahamAdminPanel.haptics", (haptics ? 1 : 0)) == 1;
			alwaysOnTop = PlayerPrefs.GetInt("GrahamAdminPanel.alwaysOnTop", (alwaysOnTop ? 1 : 0)) == 1;
			animations = PlayerPrefs.GetInt("GrahamAdminPanel.animations", (animations ? 1 : 0)) == 1;
			hoverSounds = PlayerPrefs.GetInt("GrahamAdminPanel.hoverSounds", (hoverSounds ? 1 : 0)) == 1;
			var float7 = PlayerPrefs.GetFloat("GrahamAdminPanel.uiVolume", uiVolume);
			uiVolume = (float7 < 0 ? 0 : (float7 > 1f ? 1f : float7));
			if (toggleButton != GrahamAdminButton.None) return;
			toggleButton = inspectorSettings.toggleButton;
		}

		public GrahamVRAdminPanel()
		{
			// Rebuilt from native code (token 0x060010C7, RVA 0x3051D40)
			pointerHand = GrahamAdminHand.Right; pointerTilt = 90f;
			toggleButton = GrahamAdminButton.LeftMenu;
			rayFromVisibleHand = true;
			var z = Vector3.zero.z;
			var x = Vector3.zero.x;
			var y = Vector3.zero.y;
			pointerPositionOffset = new Vector3(0f, -0.03f, -0.03f); pointerSmoothing = 0.45f;
			maxPointerDistance = 4f;
			desktopToggleKey = UnityEngine.InputSystem.Key.F2;
			openDistance = 0.62f; openHeight = -0.12f; panelScale = 1f; metersPerUnit = 0.00062f;
			panelSize = new Vector2(920f, 600f);
			haptics = true;
			rememberSettings = true;
			pointerRotationOffset = new Vector3(x, y, z);
			renderLayer = 5;
			title = "Tubby VR";
			particleCount = 40;
			animations = true;
			backgroundOpacity = 1f; brightness = 1.5f;
			style = new GrahamVRAdminStyle();
			hoverSounds = true;
			adminOnly = true; editorIsAdmin = true;
			uiVolume = 0.6f; clickVolume = 0.25f;
			moderatorUserIds = new string[0];
			teleportPoints = new Transform[0];
			modules = new List<GrahamVRAdminModule>();
			tickers = new List<GrahamVRAdminModule>();
			sections = new Dictionary<GrahamVRAdminModule, GrahamVRAdminSection>();
			shownNow = new List<GrahamVRAdminSection>();
			shownBefore = new List<GrahamVRAdminSection>();
			tickArray = new GrahamVRAdminModule[0];
			bodyLocalRotation = Quaternion.identity;
			worldRotation = Quaternion.identity;
			draggedDistance = -1f;
			shownFade = -1f;
			smoothRotation = Quaternion.identity;
			lastClickTime = -10f;
			rayDirection = Vector3.forward;
			builtFull = true;
		}

		static GrahamVRAdminPanel()
		{
			// Rebuilt from native code (token 0x060010C8, RVA 0x3052310)
			GrahamVRAdminPanel.pending = new List<GrahamVRAdminModule>();
			var hashSet = new HashSet<string>();
			var flag = hashSet.Add("PlayerListModule");
			var flag2 = hashSet.Add("SelectedPlayerModule");
			var flag3 = hashSet.Add("RoomModerationModule");
			var flag4 = hashSet.Add("ModeratorAccessModule");
			var flag5 = hashSet.Add("TeleportModule");
			var flag6 = hashSet.Add("NoclipModule");
			var flag7 = hashSet.Add("JoystickFlyModule");
			var flag8 = hashSet.Add("OutlineModule");
			var flag9 = hashSet.Add("ConnectionModule");
			var flag10 = hashSet.Add("PanelSettingsModule");
			var flag11 = hashSet.Add("PointerSettingsModule");
			var flag12 = hashSet.Add("PlacementSettingsModule");
			var flag13 = hashSet.Add("LookSettingsModule");
			var flag14 = hashSet.Add("SoundSettingsModule");
			var flag15 = hashSet.Add("HelpModule");
			var flag16 = hashSet.Add("ThemeModule");
			GrahamVRAdminPanel.ModeratorModules = hashSet;
		}
	}
}
