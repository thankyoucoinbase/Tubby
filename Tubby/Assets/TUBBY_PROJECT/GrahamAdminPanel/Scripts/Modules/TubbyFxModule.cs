using System.Collections.Generic;
using ExitGames.Client.Photon;
using GrahamVR.Networking;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class TubbyFxModule : GrahamVRAdminModule, IInRoomCallbacks
	{
		private sealed class Overlay
		{
			public Renderer source;

			public SkinnedMeshRenderer sourceSkin;

			public Renderer renderer;

			public SkinnedMeshRenderer skin;

			public int shapes;

			public bool hidSource;

			public int wireFrom;
		}

		private sealed class Target
		{
			public int key;

			public bool seen;

			public bool offline;

			public Transform root;

			public TubbyFxSettings settings;

			public Material wire;

			public Material trail;

			public readonly List<Overlay> overlays;

			public TrailRenderer leftTrail;

			public TrailRenderer rightTrail;

			public Transform leftHand;

			public Transform rightHand;

			public Target()
			{
				// Rebuilt from native code (token 0x060012C3, RVA 0x308AC04)
				overlays = new List<TubbyFxModule.Overlay>();
			}
		}

		public const string OverlayName = "GrahamAdminPanel FX";

		public const string TrailName = "GrahamAdminPanel Trail";

		public const string PropertyKey = "dp.fx";

		private const string PrefsKey = "GrahamAdminPanel.apefx";

		private const int OfflineKey = -1;

		private static readonly string[] ModeNames;

		private static readonly string[] PaletteNames;

		private static readonly Color[] PaletteColors;

		private static readonly int ColorAId;

		private static readonly int ColorBId;

		private static readonly int ColorCId;

		private static readonly int RainbowId;

		private static readonly int SpeedId;

		private static readonly int SpreadId;

		private static readonly int LinesId;

		private static readonly int LineWidthId;

		private static readonly int IntensityId;

		private static readonly int GlowId;

		private static readonly int RimId;

		private static readonly int InflateId;

		private static readonly int CullId;

		private static readonly int BandsId;

		private readonly Dictionary<int, Target> targets;

		private readonly List<int> removeKeys;

		private readonly List<Renderer> sources;

		private readonly List<Renderer> found;

		private readonly Dictionary<Mesh, Mesh> runtimeWire;

		private readonly HashSet<Mesh> unreadable;

		private readonly Dictionary<int, GrahamVRNetworkPlayer> avatars;

		private TubbyFxSettings mine;

		private TubbyFxSettings published;

		private bool publishedShared;

		private bool share;

		private bool showOthers;

		private bool dirty;

		private bool waitingForAvatars;

		private bool publishPending;

		private float publishAt;

		private float nextReconcile;

		private float nextAvatarScan;

		private MaterialPropertyBlock noLines;

		private AnimationCurve trailWidthCurve;

		private Gradient trailGradient;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x06001298, RVA 0x30877A4)
				return "Style";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x06001299, RVA 0x30877E4)
				return "Tubby FX";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x0600129A, RVA 0x3087824)
				return 0;
			}
		}

		public override string Description
		{
			get
			{
				// Rebuilt from native code (token 0x0600129B, RVA 0x308782C)
				return "Glowing RGB wireframe and hand trails on your tubby. Everyone in the room sees it.";
			}
		}

		protected override void OnInit()
		{
			// Rebuilt from native code (token 0x0600129C, RVA 0x308786C)
			noLines = new MaterialPropertyBlock();
			noLines.SetFloat(LinesId, 0f);
			trailWidthCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f));
			trailGradient = new Gradient();
			trailGradient.SetKeys(new GradientColorKey[]
			{
				new GradientColorKey(Color.white, 0f),
				new GradientColorKey(Color.white, 1f)
			}, new GradientAlphaKey[]
			{
				new GradientAlphaKey(1f, 0f),
				new GradientAlphaKey(0.6f, 0.35f),
				new GradientAlphaKey(0f, 1f)
			});
			mine = TubbyFxSettings.FromPrefs(PlayerPrefs.GetString("GrahamAdminPanel.apefx", string.Empty));
			share = PlayerPrefs.GetInt("GrahamAdminPanel.apefx.share", 1) == 1;
			showOthers = PlayerPrefs.GetInt("GrahamAdminPanel.apefx.others", 1) == 1;
			PhotonNetwork.AddCallbackTarget(this);
			if (mine.Active)
			{
				Changed(true);
			}
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x0600129D, RVA 0x3087DE4)
			Photon.Pun.PhotonNetwork.RemoveCallbackTarget(this);
			foreach (var current in targets) {
				RemoveTarget(current.Value);
			}
			targets.Clear();
			foreach (var current2 in runtimeWire) {
				Object.Destroy(current2.Value);
			}
			runtimeWire.Clear();
			if (Photon.Pun.PhotonNetwork.InRoom) {
				if (!(Photon.Pun.PhotonNetwork.LocalPlayer == null || !publishedShared)) {
					var hashtable = new Hashtable();
					hashtable["dp.fx"] = null;
					Photon.Pun.PhotonNetwork.LocalPlayer.SetCustomProperties(hashtable, null, null);
				}
			}
			publishedShared = false;
			this.Ticking = false;
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x0600129E, RVA 0x30882D4)
			int mode;
			var style = gui.Style;
			if (Panel.wireframeMaterial != null) {
				gui.SeparatorText("Effect");
				mode = mine.mode;
			} else {
				gui.Text("Assign the wireframe material on the GrahamAdminPanel.", style.error);
				gui.SeparatorText("Effect");
				mode = mine.mode;
			}
			int palette;
			if (!gui.Dropdown("Effect##fx", ref mode, TubbyFxModule.ModeNames, -1)) {
				palette = mine.palette;
			} else {
				mine.mode = mode;
				Changed(true);
				palette = mine.palette;
			}
			if (gui.Dropdown("Colours##fx", ref palette, TubbyFxModule.PaletteNames, -1)) {
				mine.palette = palette;
				Changed(false);
			}
			if (!(mine.palette != 7)) {
				SliderInt(gui, "Hue##fx", ref mine.hue, 0, 360, " deg");
			}
			SliderInt(gui, "Colour speed##fx", ref mine.speed, 0, 300, " %");
			SliderInt(gui, "Colour bands##fx", ref mine.spread, 10, 400, " %");
			var num4 = (float)mine.width / 10f;
			double local;
			double num;
			double num3;
			if (gui.Slider("Line width##fx", ref num4, 0.5f, 5f, 1, " px")) {
				var num5 = num4;
				var num6 = (double)(num5 * 10f);
				num3 = System.Math.Truncate(num6);
				var num7 = num6 - System.Math.Truncate(num6);
				if (num5 * 10f >= 0) {
					if (num7 != 0.5) {
						num = System.Math.Floor((double)(num5 * 10f) + 0.5);
						mine.width = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
						Changed(false);
					} else {
						local = 1.0;
						num = (((long)num3 & 1) == 0 ? num3 : num3 + local);
						mine.width = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
						Changed(false);
					}
				} else if (num7 != -0.5) {
					num = System.Math.Ceiling((double)(num5 * 10f) + -0.5);
					mine.width = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
					Changed(false);
				} else {
					local = -1.0;
					num = (((long)num3 & 1) == 0 ? num3 : num3 + local);
					mine.width = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
					Changed(false);
				}
			}
			SliderInt(gui, "Brightness##fx", ref mine.brightness, 20, 300, " %");
			SliderInt(gui, "Glow##fx", ref mine.glow, 0, 300, " %");
			SliderInt(gui, "Rim glow##fx", ref mine.rim, 0, 300, " %");
			gui.SeparatorText("Hand trails");
			var flag = mine.trails != 0;
			if (gui.Toggle("Glowing hand trails##fx", ref flag)) {
				mine.trails = (flag ? 1 : 0);
				Changed(true);
			}
			var num8 = (float)mine.trailLength / 100f;
			double local2;
			double num2;
			if (gui.Slider("Trail length##fx", ref num8, 0.1f, 2f, 2, " s")) {
				var num9 = num8;
				var num10 = (double)(num9 * 100f);
				num3 = System.Math.Truncate(num10);
				var num11 = num10 - System.Math.Truncate(num10);
				if (num9 * 100f >= 0) {
					if (num11 != 0.5) {
						num2 = System.Math.Floor((double)(num9 * 100f) + 0.5);
						mine.trailLength = (num2 == double.PositiveInfinity ? -0x80000000 : (int)num2);
						Changed(false);
					} else {
						local2 = 1.0;
						num2 = (((long)num3 & 1) == 0 ? num3 : num3 + local2);
						mine.trailLength = (num2 == double.PositiveInfinity ? -0x80000000 : (int)num2);
						Changed(false);
					}
				} else if (num11 != -0.5) {
					num2 = System.Math.Ceiling((double)(num9 * 100f) + -0.5);
					mine.trailLength = (num2 == double.PositiveInfinity ? -0x80000000 : (int)num2);
					Changed(false);
				} else {
					local2 = -1.0;
					num2 = (((long)num3 & 1) == 0 ? num3 : num3 + local2);
					mine.trailLength = (num2 == double.PositiveInfinity ? -0x80000000 : (int)num2);
					Changed(false);
				}
			}
			SliderInt(gui, "Trail width##fx", ref mine.trailWidth, 1, 12, " cm");
			gui.SeparatorText("Presets");
			var num12 = gui.SplitWidth(4);
			if (gui.Button("Gamer RGB", num12)) {
				mine.trailWidth = 4;
				mine.mode = 1;
				mine.palette = 0;
				mine.speed = 130;
				mine.spread = 100;
				mine.width = 15;
				mine.brightness = 100;
				mine.glow = 160;
				mine.rim = 100;
				mine.trails = 1;
				mine.trailLength = 60;
				Changed(true);
			}
			gui.SameLine(-1f);
			if (gui.Button("Hologram", num12)) {
				mine.mode = 2;
				mine.palette = 3;
				mine.speed = 60;
				mine.spread = 100;
				mine.width = 15;
				mine.brightness = 100;
				mine.glow = 120;
				mine.rim = 100;
				mine.trails = 0;
				mine.trailLength = 60;
				mine.trailWidth = 4;
				Changed(true);
			}
			gui.SameLine(-1f);
			if (gui.Button("Inferno", num12)) {
				mine.mode = 3;
				mine.palette = 2;
				mine.speed = 150;
				mine.spread = 100;
				mine.width = 15;
				mine.brightness = 100;
				mine.glow = 120;
				mine.rim = 100;
				mine.trails = 1;
				mine.trailLength = 60;
				mine.trailWidth = 4;
				Changed(true);
			}
			gui.SameLine(-1f);
			if (gui.Button("All off##fx", num12)) {
				mine.mode = 0;
				mine.trails = 0;
				Changed(true);
			}
			gui.SeparatorText("Sharing");
			if (gui.Toggle("Other players see my FX", ref share)) {
				PlayerPrefs.SetInt("GrahamAdminPanel.apefx.share", (share ? 1 : 0));
				Changed(false);
			}
			if (!gui.Toggle("Show other players' FX", ref showOthers)) {
				gui.Value("Tubbies with FX", targets.Count, null);
				WireStatus(gui, style);
				return;
			}
			PlayerPrefs.SetInt("GrahamAdminPanel.apefx.others", (showOthers ? 1 : 0));
			dirty = true;
			this.Ticking = true;
			gui.Value("Tubbies with FX", targets.Count, null);
			WireStatus(gui, style);
		}

		public override void OnUpdate()
		{
			// Rebuilt from native code (token 0x0600129F, RVA 0x3088FA4)
			var unscaledTime = Time.unscaledTime;
			if (!(!publishPending || !(unscaledTime >= publishAt))) {
				Publish();
			}
			if (dirty || !(!(unscaledTime >= nextReconcile))) {
				dirty = false;
				nextReconcile = unscaledTime + 1f;
				Reconcile();
			}
			bool num;
			if (targets.Count > 0 || mine.mode != 0 || mine.trails != 0 || publishPending || waitingForAvatars) {
				num = true;
			} else {
				num = dirty;
			}
			this.Ticking = num;
		}

		public override void OnLateUpdate()
		{
			// Rebuilt from native code (token 0x060012A0, RVA 0x3089940)
			foreach (KeyValuePair<int, Target> pair in targets)
			{
				List<Overlay> overlays = pair.Value.overlays;
				for (int i = 0; i < overlays.Count; i++)
				{
					Overlay o = overlays[i];
					if (o.source == null || o.renderer == null)
					{
						dirty = true;
						continue;
					}
					bool enabled = o.source.enabled;
					if (o.renderer.enabled != enabled)
					{
						o.renderer.enabled = enabled;
					}
					if (o.hidSource && !o.source.forceRenderingOff)
					{
						o.source.forceRenderingOff = true;
					}
					for (int s = 0; s < o.shapes; s++)
					{
						o.skin.SetBlendShapeWeight(s, o.sourceSkin.GetBlendShapeWeight(s));
					}
				}
			}
		}

		public void OnPlayerEnteredRoom(Player newPlayer)
		{
			// Rebuilt from native code (token 0x060012A1, RVA 0x3089CB4)
			dirty = true;
			this.Ticking = true;
		}

		public void OnPlayerLeftRoom(Player otherPlayer)
		{
			// Rebuilt from native code (token 0x060012A2, RVA 0x3089CC8)
			dirty = true;
			this.Ticking = true;
		}

		public void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
		{
			// Rebuilt from native code (token 0x060012A3, RVA 0x3089CDC)

		}

		public void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
		{
			// Rebuilt from native code (token 0x060012A4, RVA 0x3089CE0)
			if (changedProps == null) return;
			if (!changedProps.ContainsKey("dp.fx")) return;
			dirty = true;
			this.Ticking = true;
		}

		public void OnMasterClientSwitched(Player newMasterClient)
		{
			// Rebuilt from native code (token 0x060012A5, RVA 0x3089D70)

		}

		private void SliderInt(GrahamVRAdminGui gui, string label, ref int value, int min, int max, string suffix)
		{
			// Rebuilt from native code (token 0x060012A6, RVA 0x3088C8C)
			if (!gui.SliderInt(label, ref value, min, max, suffix)) return;
			Changed(false);
		}

		private void Preset(int mode, int palette, int speed, int glow, bool trails)
		{
			// Rebuilt from native code (token 0x060012A7, RVA 0x3088CD8)
			mine.mode = mode; mine.palette = palette;
			mine.speed = speed;
			mine.spread = 100; mine.width = 15;
			mine.brightness = 100; mine.glow = glow;
			mine.rim = 100; mine.trails = (trails ? 1 : 0);
			mine.trailLength = 60; mine.trailWidth = 4;
			Changed(true);
		}

		private void Changed(bool structural)
		{
			// Rebuilt from native code (token 0x060012A8, RVA 0x3087CE4)
			if (!structural && targets.TryGetValue(LocalKey(), out Target t))
			{
				t.settings = mine;
				ApplyLook(t);
				UpdateTrailShape(t);
			}
			else
			{
				dirty = true;
			}
			publishPending = true;
			publishAt = Time.unscaledTime + 0.35f;
			Ticking = true;
		}

		private void MarkDirty()
		{
			// Rebuilt from native code (token 0x060012A9, RVA 0x3088D10)
			dirty = true;
			this.Ticking = true;
		}

		private void Publish()
		{
			// Rebuilt from native code (token 0x060012AA, RVA 0x3089098)
			publishPending = false;
			PlayerPrefs.SetString("GrahamAdminPanel.apefx", mine.ToPrefs());
			bool want = share && mine.Active;
			if (want == publishedShared && (!want || published.Equals(mine))) return;
			if (PhotonNetwork.LocalPlayer == null) return;
			Hashtable props = new Hashtable();
			props["dp.fx"] = want ? mine.Pack() : null;
			PhotonNetwork.LocalPlayer.SetCustomProperties(props);
			publishedShared = want;
			published = mine;
		}

		private static int LocalKey()
		{
			// Rebuilt from native code (token 0x060012AB, RVA 0x3089D74)
			int actorNumber;
			if (Photon.Pun.PhotonNetwork.InRoom) {
				if (Photon.Pun.PhotonNetwork.LocalPlayer != null) {
					actorNumber = Photon.Pun.PhotonNetwork.LocalPlayer.ActorNumber;
					return actorNumber;
				}
			}
			actorNumber = -1;
			return actorNumber;
		}

		private void Reconcile()
		{
			// Rebuilt from native code (token 0x060012AC, RVA 0x3089254)
			foreach (KeyValuePair<int, Target> pair in targets)
			{
				pair.Value.seen = false;
			}
			waitingForAvatars = false;
			Room room = PhotonNetwork.CurrentRoom;
			bool inRoom = PhotonNetwork.InRoom && room != null;
			if (mine.Active)
			{
				if (!inRoom)
				{
					Ensure(OfflineKey, mine, null, true);
				}
				else
				{
					GrahamVRNetworkPlayer me = Avatar(PhotonNetwork.LocalPlayer.ActorNumber);
					if (me == null)
					{
						waitingForAvatars = true;
					}
					else
					{
						Ensure(PhotonNetwork.LocalPlayer.ActorNumber, mine, me, false);
					}
				}
			}
			if (inRoom && showOthers)
			{
				foreach (KeyValuePair<int, Player> pair in room.Players)
				{
					Player player = pair.Value;
					if (player == null || player.IsLocal || player.CustomProperties == null || !player.CustomProperties.TryGetValue("dp.fx", out object value) || !TubbyFxSettings.TryUnpack(value, out TubbyFxSettings settings) || !settings.Active)
					{
						continue;
					}
					GrahamVRNetworkPlayer avatar = Avatar(player.ActorNumber);
					if (avatar == null)
					{
						waitingForAvatars = true;
						continue;
					}
					Ensure(player.ActorNumber, settings, avatar, false);
				}
			}
			removeKeys.Clear();
			foreach (KeyValuePair<int, Target> pair in targets)
			{
				if (!pair.Value.seen)
				{
					removeKeys.Add(pair.Key);
				}
			}
			for (int i = 0; i < removeKeys.Count; i++)
			{
				RemoveTarget(targets[removeKeys[i]]);
				targets.Remove(removeKeys[i]);
			}
		}

		private void Ensure(int key, TubbyFxSettings settings, GrahamVRNetworkPlayer avatar, bool offline)
		{
			// Rebuilt from native code (token 0x060012AD, RVA 0x308A78C)
			bool existed = targets.TryGetValue(key, out Target t);
			if (!existed)
			{
				t = new Target { key = key };
				if (Panel.wireframeMaterial != null)
				{
					t.wire = new Material(Panel.wireframeMaterial);
					t.wire.name = "GrahamAdminPanel FX (Instance)";
				}
				if (Panel.trailMaterial != null)
				{
					t.trail = new Material(Panel.trailMaterial);
					t.trail.name = "GrahamAdminPanel Trail (Instance)";
				}
				targets.Add(key, t);
			}
			t.seen = true;
			Transform root = avatar != null ? avatar.transform : null;
			bool same = existed && t.settings.mode == settings.mode && t.root == root && t.offline == offline;
			t.root = root;
			t.settings = settings;
			t.offline = offline;
			ApplyLook(t);
			if (!same)
			{
				ClearOverlays(t);
			}
			if (settings.mode != 0 && t.wire != null)
			{
				SyncOverlays(t);
			}
			else
			{
				ClearOverlays(t);
			}
			if (settings.trails != 0 && t.trail != null)
			{
				EnsureTrails(t, avatar);
			}
			else
			{
				RemoveTrails(t);
			}
		}

		private void RemoveTarget(Target t)
		{
			// Rebuilt from native code (token 0x060012AE, RVA 0x30881C0)
			TubbyFxModule.ClearOverlays(t);
			TubbyFxModule.RemoveTrails(t);
			if (t.wire != null) {
				Object.Destroy(t.wire);
			}
			if (t.trail == null) return;
			Object.Destroy(t.trail);
		}

		private GrahamVRNetworkPlayer Avatar(int actor)
		{
			// Rebuilt from native code (token 0x060012AF, RVA 0x308A56C)
			if (avatars.TryGetValue(actor, out GrahamVRNetworkPlayer avatar) && avatar != null)
			{
				return avatar;
			}
			if (Time.unscaledTime < nextAvatarScan)
			{
				return null;
			}
			nextAvatarScan = Time.unscaledTime + 1f;
			avatars.Clear();
			foreach (GrahamVRNetworkPlayer player in Object.FindObjectsByType<GrahamVRNetworkPlayer>(FindObjectsSortMode.None))
			{
				PhotonView view = player.photonView;
				if (view != null && view.Owner != null)
				{
					avatars[view.Owner.ActorNumber] = player;
				}
			}
			avatars.TryGetValue(actor, out avatar);
			return avatar;
		}

		private void SyncOverlays(Target t)
		{
			// Rebuilt from native code (token 0x060012B0, RVA 0x308AD88)
			var count = sources.Count;
			sources.Clear();
			if (!(count < 1)) {
			}
			CollectSources(t, sources);
			if (!(t.overlays.Count < 1)) {
				var count2 = t.overlays.Count;
				do {
					var overlay = t.overlays[count2 - 1];
					if (overlay.source == null || overlay.renderer == null || !sources.Contains(overlay.source)) {
						TubbyFxModule.DestroyOverlay(overlay);
						t.overlays.RemoveAt(count2 - 1);
					}
					count2--;
				} while (count2 > 0);
			}
			for (int local = 0; local < sources.Count; local++) {
				if (!TubbyFxModule.HasOverlay(t, sources[local])) {
					var overlay2 = CreateOverlay(t, sources[local]);
					if (overlay2 != null) {
						t.overlays.Add(overlay2);
					}
				}
			}
		}

		private void CollectSources(Target t, List<Renderer> list)
		{
			// Rebuilt from native code (token 0x060012B1, RVA 0x308B3A8)
			Transform transform = default;
			bool num = default;
			if (t.root == null) {
				if (!t.offline) return;
				var instance = GrahamVRNetworkManager.Instance;
				if (!(instance == null || instance.OfflineColourObjects == null)) {
					for (int local = 0; local < instance.OfflineColourObjects.Count; local++) {
						var skinnedMeshRenderer = instance.OfflineColourObjects[local];
						if (skinnedMeshRenderer != null) {
							if (Accept(skinnedMeshRenderer, false)) {
								if (!list.Contains(skinnedMeshRenderer)) {
									list.Add(skinnedMeshRenderer);
								}
							}
						}
					}
				}
				var grahamVROfflineRig = Object.FindAnyObjectByType<GrahamVROfflineRig>();
				if (grahamVROfflineRig == null) return;
				transform = grahamVROfflineRig.transform;
				num = true;
			} else {
				transform = t.root;
				num = false;
			}
			AddRenderers(transform, list, num);
		}

		private void AddRenderers(Transform root, List<Renderer> list, bool requireKnown)
		{
			// Rebuilt from native code (token 0x060012B2, RVA 0x308BDFC)
			if (root != null) {
				var count = found.Count;
				found.Clear();
				if (!(count < 1)) {
				}
				root.GetComponentsInChildren<Renderer>(true, found);
				for (int local = 0; local < found.Count; local++) {
					if (Accept(found[local], requireKnown)) {
						if (!list.Contains(found[local])) {
							list.Add(found[local]);
						}
					}
				}
				return;
			}
		}

		private bool Accept(Renderer r, bool requireKnown)
		{
			// Rebuilt from native code (token 0x060012B3, RVA 0x308C008)
			bool flag;
			SkinnedMeshRenderer skinnedMeshRenderer;
			if (!(r == null)) {
				var name = r.gameObject.name;
				if (!(name == "GrahamAdminPanel FX" || !(!(name == "GrahamAdminPanel Trail")))) {
					skinnedMeshRenderer = r as SkinnedMeshRenderer;
					if (skinnedMeshRenderer == null) {
						if (!(!(r is MeshRenderer))) {
							if (!(r.GetComponent<TMPro.TMP_Text>() != null)) {
								var meshFilter = r.GetComponent<MeshFilter>();
								if (!(meshFilter == null)) {
									var flag2 = meshFilter.sharedMesh == null;
									if (flag2) {
										flag = !flag2;
										return flag;
									}
									if (!requireKnown) {
										flag = !flag2;
										return flag;
									}
									if (Panel.wireLibrary != null) {
										return Panel.wireLibrary.Find(meshFilter.sharedMesh) != null;
									}
								}
							}
						}
					} else {
						return skinnedMeshRenderer.sharedMesh != null;
					}
				}
			}
			flag = false;
			return flag;
		}

		private static bool HasOverlay(Target t, Renderer source)
		{
			// Rebuilt from native code (token 0x060012B4, RVA 0x308B744)
			int count;
			var local = 0;
			while (true) {
				count = t.overlays.Count;
				if (local >= count) {
					break;
				}
				if (t.overlays[local].source == source) {
					break;
				}
				local++;
			}
			return local < count;
		}

		private Overlay CreateOverlay(Target t, Renderer source)
		{
			// Rebuilt from native code (token 0x060012B5, RVA 0x308B828)
			SkinnedMeshRenderer sourceSkin = source as SkinnedMeshRenderer;
			Mesh mesh = sourceSkin != null ? sourceSkin.sharedMesh : source.GetComponent<MeshFilter>().sharedMesh;
			int mode = t.settings.mode;
			int from = 0;
			Mesh wire = mode == 1 || mode == 2 ? Wire(mesh, out from) : null;
			bool lines = wire != null;
			Mesh use = lines ? wire : mesh;
			GameObject go = new GameObject(OverlayName) { layer = source.gameObject.layer };
			go.transform.SetParent(source.transform, false);
			Overlay overlay = new Overlay { source = source, sourceSkin = sourceSkin, wireFrom = from };
			Renderer renderer;
			if (sourceSkin != null)
			{
				SkinnedMeshRenderer skin = go.AddComponent<SkinnedMeshRenderer>();
				skin.sharedMesh = use;
				skin.bones = sourceSkin.bones;
				skin.rootBone = sourceSkin.rootBone;
				skin.localBounds = sourceSkin.localBounds;
				skin.updateWhenOffscreen = sourceSkin.updateWhenOffscreen;
				skin.quality = sourceSkin.quality;
				overlay.skin = skin;
				overlay.shapes = Mathf.Min(use.blendShapeCount, mesh.blendShapeCount);
				renderer = skin;
			}
			else
			{
				go.AddComponent<MeshFilter>().sharedMesh = use;
				renderer = go.AddComponent<MeshRenderer>();
			}
			Material[] materials = new Material[lines ? 1 : Mathf.Max(use.subMeshCount, 1)];
			for (int i = 0; i < materials.Length; i++)
			{
				materials[i] = t.wire;
			}
			renderer.sharedMaterials = materials;
			renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			renderer.receiveShadows = false;
			renderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
			renderer.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
			renderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
			renderer.allowOcclusionWhenDynamic = false;
			if (!lines)
			{
				renderer.SetPropertyBlock(noLines);
			}
			renderer.enabled = source.enabled;
			overlay.renderer = renderer;
			if (mode == 2)
			{
				source.forceRenderingOff = true;
				overlay.hidSource = true;
			}
			return overlay;
		}

		private static void DestroyOverlay(Overlay o)
		{
			// Rebuilt from native code (token 0x060012B6, RVA 0x308B654)
			if (o.hidSource) {
				if (o.source != null) {
					o.source.forceRenderingOff = false;
				}
			}
			if (o.renderer == null) return;
			Object.Destroy(o.renderer.gameObject);
		}

		private static void ClearOverlays(Target t)
		{
			// Rebuilt from native code (token 0x060012B7, RVA 0x308AC8C)
			for (int local = 0; local < t.overlays.Count; local++) {
				TubbyFxModule.DestroyOverlay(t.overlays[local]);
			}
			var count = t.overlays.Count;
			t.overlays.Clear();
			if (count < 1) return;
		}

		private Mesh Wire(Mesh source, out int from)
		{
			// Rebuilt from native code (token 0x060012B8, RVA 0x308C320)
			from = 0;
			UnityEngine.Mesh mesh2;
			UnityEngine.Mesh mesh5;
			if (Panel.wireLibrary == null) {
				mesh2 = null;
				mesh5 = mesh2;
			} else {
				mesh2 = Panel.wireLibrary.Find(source);
				mesh5 = mesh2;
			}
			UnityEngine.Mesh mesh3;
			int num;
			UnityEngine.Mesh mesh4;
			if (mesh2 == null) {
				if (!runtimeWire.TryGetValue(source, out mesh5)) {
					if (unreadable.Contains(source)) {
						mesh4 = null;
						return mesh4;
					}
					if (GrahamVRAdminWireMesh.CanRead(source)) {
						try {
							mesh5 = GrahamVRAdminWireMesh.Build(source, 25f);
						} catch (System.Exception exception) {
							Debug.LogWarning("[GrahamAdminPanel] Couldn't build a wire mesh for " + source.name + ": " + exception.Message);
						}
					}
					if (mesh5 != null) {
						runtimeWire[source] = mesh5;
						mesh3 = mesh5;
						num = 2;
					} else {
						unreadable.Add(source);
						mesh4 = null;
						return mesh4;
					}
				} else {
					mesh3 = mesh5;
					num = 2;
				}
			} else {
				mesh3 = mesh2;
				num = 1;
			}
			from = num;
			mesh4 = mesh3;
			return mesh4;
		}

		private void WireStatus(GrahamVRAdminGui gui, GrahamVRAdminStyle style)
		{
			// Rebuilt from native code (token 0x060012B9, RVA 0x3088D24)
			Target target = default;
			if (!targets.TryGetValue(TubbyFxModule.LocalKey(), out target)) return;
			if (target.overlays.Count == 0) return;
			var local = 0;
			var local2 = 0;
			var local3 = 0;
			var local4 = 0;
			var local5 = target.settings.mode - 1;
			var local6 = ((ulong)(target.settings.mode - 1) < (ulong)2 ? 1 : 0);
			int num;
			int num2;
			int num3;
			while (!(local4 >= target.overlays.Count)) {
				var overlay = target.overlays[local4];
				if (overlay.wireFrom == 2) {
					num = local;
					num2 = local2 + 1;
					num3 = local3;
				} else if (overlay.wireFrom != 1) {
					num = local + local6;
					num2 = local2;
					num3 = local3;
				} else {
					num = local;
					num2 = local2;
					num3 = local3 + 1;
				}
				local = num;
				local2 = num2;
				local3 = num3;
				local4++;
			}
			if ((ulong)local5 > (ulong)(1)) return;
			gui.Value("Wire meshes", gui.Fmt.Clear().Append(local3).Append(" baked, ").Append(local2).Append(" built now, ").Append(local).Append(" missing"));
			if (local < 1) return;
			gui.TextWrapped("Missing meshes glow without lines. Bake them in the editor: Tools > Tubby > Admin Panel > Bake Tubby Wireframes.", style.warning);
		}

		private void ApplyLook(Target t)
		{
			// Rebuilt from native code (token 0x060012BA, RVA 0x3089E14)
			TubbyFxSettings s = t.settings;
			Color a;
			Color b;
			Color c;
			float rainbow = 0f;
			if (s.palette == 0)
			{
				a = Color.white;
				b = Color.white;
				c = Color.white;
				rainbow = 1f;
			}
			else if (s.palette == TubbyFxSettings.PaletteSingle)
			{
				Color colour = Color.HSVToRGB(s.hue / 360f, 0.85f, 1f);
				a = colour;
				b = Color.Lerp(colour, Color.white, 0.45f);
				c = colour * 0.65f;
			}
			else
			{
				int i = Mathf.Clamp(s.palette, 0, PaletteColors.Length / 3 - 1) * 3;
				a = PaletteColors[i];
				b = PaletteColors[i + 1];
				c = PaletteColors[i + 2];
			}
			float speed = s.speed * 0.45f / 100f;
			float intensity = s.brightness / 100f;
			if (t.wire != null)
			{
				Material wire = t.wire;
				wire.SetColor(ColorAId, a);
				wire.SetColor(ColorBId, b);
				wire.SetColor(ColorCId, c);
				wire.SetFloat(RainbowId, rainbow);
				wire.SetFloat(SpeedId, speed);
				wire.SetFloat(SpreadId, s.spread * 1.2f / 100f);
				wire.SetFloat(LineWidthId, s.width / 10f);
				wire.SetFloat(IntensityId, intensity * 1.6f);
				wire.SetFloat(GlowId, s.glow * 0.9f / 100f);
				wire.SetFloat(RimId, intensity * ((s.mode == TubbyFxSettings.ModeNeon ? 1.4f : s.mode == TubbyFxSettings.ModeHologram ? 0.6f : 0.25f) * s.rim / 100f));
				wire.SetFloat(InflateId, s.mode == TubbyFxSettings.ModeNeon ? 0.004f : s.mode == TubbyFxSettings.ModeHologram ? 0f : 0.002f);
				wire.SetFloat(CullId, s.mode == TubbyFxSettings.ModeHologram ? 0f : 2f);
			}
			if (t.trail != null)
			{
				Material trail = t.trail;
				trail.SetColor(ColorAId, a);
				trail.SetColor(ColorBId, b);
				trail.SetColor(ColorCId, c);
				trail.SetFloat(RainbowId, rainbow);
				trail.SetFloat(SpeedId, speed * 2f);
				trail.SetFloat(BandsId, s.spread * 1.5f / 100f);
				trail.SetFloat(IntensityId, intensity * 1.4f);
			}
		}

		private void EnsureTrails(Target t, GrahamVRNetworkPlayer avatar)
		{
			// Rebuilt from native code (token 0x060012BB, RVA 0x308B080)
			this.Rig.Refresh();
			Transform transform;
			if (avatar == null) {
				transform = this.Rig.HandFollower(GrahamAdminHand.Left);
			} else {
				transform = avatar.LeftHand;
			}
			Transform transform2;
			if (avatar == null) {
				transform2 = this.Rig.HandFollower(GrahamAdminHand.Right);
			} else {
				transform2 = avatar.RightHand;
			}
			if (t.leftTrail == null || !(!(t.leftHand != transform))) {
				TubbyFxModule.DestroyTrail(t.leftTrail);
				t.leftTrail = CreateTrail(transform, t.trail);
				t.leftHand = transform;
			}
			if (!(t.rightTrail == null)) {
				if (t.rightHand == transform2) {
					UpdateTrailShape(t);
					return;
				}
			}
			TubbyFxModule.DestroyTrail(t.rightTrail);
			t.rightTrail = CreateTrail(transform2, t.trail);
			t.rightHand = transform2;
			UpdateTrailShape(t);
		}

		private void UpdateTrailShape(Target t)
		{
			// Rebuilt from native code (token 0x060012BC, RVA 0x308A448)
			var local = (float)t.settings.trailLength / 100f;
			var local2 = (float)t.settings.trailWidth / 100f;
			if (t.leftTrail != null) {
				t.leftTrail.time = local;
				t.leftTrail.widthMultiplier = local2;
			}
			if (t.rightTrail == null) return;
			t.rightTrail.time = local;
			t.rightTrail.widthMultiplier = local2;
		}

		private TrailRenderer CreateTrail(Transform hand, Material material)
		{
			// Rebuilt from native code (token 0x060012BD, RVA 0x308C6F4)
			TrailRenderer trailRenderer;
			if (hand == null) {
				trailRenderer = null;
			} else {
				var gameObject = new GameObject("GrahamAdminPanel Trail") { layer = Panel.renderLayer };
				gameObject.transform.SetParent(hand, false);
				var trailRenderer2 = gameObject.AddComponent<TrailRenderer>();
				trailRenderer2.sharedMaterial = material;
				trailRenderer2.widthCurve = trailWidthCurve;
				trailRenderer2.colorGradient = trailGradient;
				trailRenderer2.minVertexDistance = 0.015f;
				trailRenderer2.numCapVertices = 2;
				trailRenderer2.alignment = LineAlignment.View;
				trailRenderer2.textureMode = LineTextureMode.Stretch;
				trailRenderer2.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
				trailRenderer2.receiveShadows = false;
				trailRenderer2.generateLightingData = false;
				trailRenderer2.autodestruct = false;
				trailRenderer2.emitting = true;
				trailRenderer = trailRenderer2;
			}
			return trailRenderer;
		}

		private static void DestroyTrail(TrailRenderer trail)
		{
			// Rebuilt from native code (token 0x060012BE, RVA 0x308C650)
			if (trail == null) return;
			Object.Destroy(trail.gameObject);
		}

		private static void RemoveTrails(Target t)
		{
			// Rebuilt from native code (token 0x060012BF, RVA 0x308B2F8)
			TubbyFxModule.DestroyTrail(t.leftTrail);
			TubbyFxModule.DestroyTrail(t.rightTrail);
			t.leftTrail = null;
			t.rightTrail = null;
			t.leftHand = null;
			t.rightHand = null;
		}

		public TubbyFxModule()
		{
			// Rebuilt from native code (token 0x060012C0, RVA 0x308C8D8)
			targets = new Dictionary<int, Target>();
			removeKeys = new List<int>();
			sources = new List<Renderer>();
			found = new List<Renderer>();
			runtimeWire = new Dictionary<UnityEngine.Mesh, UnityEngine.Mesh>();
			unreadable = new HashSet<UnityEngine.Mesh>();
			avatars = new Dictionary<int, GrahamVRNetworkPlayer>();
			mine = new TubbyFxSettings { mode = 0, palette = 0, hue = 280, speed = 100, spread = 100, width = 15, brightness = 100, glow = 100, rim = 100, trails = 0, trailLength = 60, trailWidth = 4 };
			published.mode = 0; published.palette = 0; published.hue = 280; published.speed = 100;
			share = true; showOthers = true;
			published.spread = 100; published.width = 15; published.brightness = 100; published.glow = 100; published.rim = 100; published.trails = 0; published.trailLength = 60; published.trailWidth = 4;
		}

		static TubbyFxModule()
		{
			// Rebuilt from native code (token 0x060012C1, RVA 0x308CB44)
			TubbyFxModule.ModeNames = new string[] { "Off", "RGB wireframe", "Hologram (wire only)", "Neon glow" };
			TubbyFxModule.PaletteNames = new string[] { "Rainbow", "Synthwave", "Fire", "Ice", "Toxic", "Gold", "Purple", "Single colour" };
			var colorArray = new Color[21];
			colorArray[0].r = 1f;
			colorArray[0].g = 1f;
			colorArray[0].b = 1f;
			colorArray[0].a = 1f;
			colorArray[1].r = 1f;
			colorArray[1].g = 1f;
			colorArray[1].b = 1f;
			colorArray[1].a = 1f;
			colorArray[2].r = 1f;
			colorArray[2].g = 1f;
			colorArray[2].b = 1f;
			colorArray[2].a = 1f;
			colorArray[3].r = 1f;
			colorArray[3].g = 0.2f;
			colorArray[3].b = 0.75f;
			colorArray[3].a = 1f;
			colorArray[4].r = 0.1f;
			colorArray[4].g = 0.85f;
			colorArray[4].b = 1f;
			colorArray[4].a = 1f;
			colorArray[5].r = 0.55f;
			colorArray[5].g = 0.2f;
			colorArray[5].b = 1f;
			colorArray[5].a = 1f;
			colorArray[6].r = 1f;
			colorArray[6].g = 0.15f;
			colorArray[6].b = 0.02f;
			colorArray[6].a = 1f;
			colorArray[7].r = 1f;
			colorArray[7].g = 0.55f;
			colorArray[7].b = 0.05f;
			colorArray[7].a = 1f;
			colorArray[8].r = 1f;
			colorArray[8].g = 0.9f;
			colorArray[8].b = 0.3f;
			colorArray[8].a = 1f;
			colorArray[9].r = 0.3f;
			colorArray[9].g = 0.8f;
			colorArray[9].b = 1f;
			colorArray[9].a = 1f;
			colorArray[10].r = 0.85f;
			colorArray[10].g = 0.97f;
			colorArray[10].b = 1f;
			colorArray[10].a = 1f;
			colorArray[11].r = 0.2f;
			colorArray[11].g = 0.4f;
			colorArray[11].b = 1f;
			colorArray[11].a = 1f;
			colorArray[12].r = 0.3f;
			colorArray[12].g = 1f;
			colorArray[12].b = 0.2f;
			colorArray[12].a = 1f;
			colorArray[13].r = 0.8f;
			colorArray[13].g = 1f;
			colorArray[13].b = 0.1f;
			colorArray[13].a = 1f;
			colorArray[14].r = 0.1f;
			colorArray[14].g = 0.7f;
			colorArray[14].b = 0.3f;
			colorArray[14].a = 1f;
			colorArray[15].r = 1f;
			colorArray[15].g = 0.75f;
			colorArray[15].b = 0.2f;
			colorArray[15].a = 1f;
			colorArray[16].r = 1f;
			colorArray[16].g = 0.95f;
			colorArray[16].b = 0.6f;
			colorArray[16].a = 1f;
			colorArray[17].r = 0.8f;
			colorArray[17].g = 0.45f;
			colorArray[17].b = 0.05f;
			colorArray[17].a = 1f;
			colorArray[18].r = 0.63f;
			colorArray[18].g = 0.47f;
			colorArray[18].b = 0.96f;
			colorArray[18].a = 1f;
			colorArray[19].r = 0.85f;
			colorArray[19].g = 0.7f;
			colorArray[19].b = 1f;
			colorArray[19].a = 1f;
			colorArray[20].r = 0.4f;
			colorArray[20].g = 0.22f;
			colorArray[20].b = 0.85f;
			colorArray[20].a = 1f;
			TubbyFxModule.PaletteColors = colorArray;
			TubbyFxModule.ColorAId = Shader.PropertyToID("_ColorA");
			TubbyFxModule.ColorBId = Shader.PropertyToID("_ColorB");
			TubbyFxModule.ColorCId = Shader.PropertyToID("_ColorC");
			TubbyFxModule.RainbowId = Shader.PropertyToID("_Rainbow");
			TubbyFxModule.SpeedId = Shader.PropertyToID("_Speed");
			TubbyFxModule.SpreadId = Shader.PropertyToID("_Spread");
			TubbyFxModule.LinesId = Shader.PropertyToID("_Lines");
			TubbyFxModule.LineWidthId = Shader.PropertyToID("_LineWidth");
			TubbyFxModule.IntensityId = Shader.PropertyToID("_Intensity");
			TubbyFxModule.GlowId = Shader.PropertyToID("_Glow");
			TubbyFxModule.RimId = Shader.PropertyToID("_Rim");
			TubbyFxModule.InflateId = Shader.PropertyToID("_Inflate");
			TubbyFxModule.CullId = Shader.PropertyToID("_Cull");
			TubbyFxModule.BandsId = Shader.PropertyToID("_Bands");
		}
	}
}
