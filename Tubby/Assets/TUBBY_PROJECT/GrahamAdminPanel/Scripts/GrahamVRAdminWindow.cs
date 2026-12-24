using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR.Admin
{
	public sealed class GrahamVRAdminWindow
	{
		private const int PopupNone = 0;

		private const int PopupNotices = 1;

		private const int PopupCardMenu = 2;

		private const int PopupPills = 3;

		private const int PopupKeyboard = 4;

		private const int MaxSearch = 32;

		private const int NavSalt = 168939008;

		private const int PillSalt = 185315808;

		private const int CardSalt = 212127744;

		private const int KeySalt = 233573856;

		private const int PopupSalt = 251711488;

		private const int SearchId = 1587856385;

		private const int SearchClearId = 1587856386;

		private const int CloseId = 202399233;

		private const int GearId = 202399234;

		private const int BellId = 202399235;

		private const int DragId = 222978049;

		private const int HandleId = 222978050;

		private const int ScrollId = 96731409;

		private const int NavIndicatorId = 349293168;

		private const int PillIndicatorX = 349293169;

		private const int PillIndicatorW = 349293170;

		private const int ContentAnimId = 349293171;

		private const int PopupAnimId = 349293172;

		private static readonly string[] KeyRows;

		private static readonly Vector2[] Arrow;

		public string Title;

		public bool HasLogo;

		public string Version;

		public string Nickname;

		public Color AvatarColor;

		public readonly List<GrahamAdminTabInfo> Tabs;

		public int CurrentTab;

		public readonly HashSet<string> Favorites;

		public readonly List<GrahamAdminNotice> Notices;

		public int UnseenNotices;

		public bool Particles;

		public int ParticleCount;

		public float BackgroundOpacity;

		public float Width;

		public float Height;

		private readonly List<GrahamVRAdminSection> display;

		private readonly List<GrahamVRAdminSection> pillSections;

		private readonly char[] searchChars;

		private readonly char[] oneChar;

		private readonly GrahamVRAdminText scratch;

		private readonly Vector2[] cursorPoints;

		private readonly Vector2[] cursorOutline;

		private float[] navY;

		private float[] dividerY;

		private Vector4[] particleSeeds;

		private int searchLength;

		private string searchText;

		private int filter;

		private int pillFits;

		private int popup;

		private Rect popupAnchor;

		private Rect popupRect;

		private Rect popupRectPrev;

		private GrahamVRAdminSection menuSection;

		private float scroll;

		private float scrollTarget;

		private float scrollGrab;

		private bool switchedThisFrame;

		private int lastTab;

		private int lastFilter;

		private bool lastSearching;

		private GrahamVRAdminGui gui;

		private GrahamVRAdminDrawList dl;

		private GrahamVRAdminStyle style;

		public bool CloseRequested { get; private set; }

		public bool FavoritesChanged { get; private set; }

		public bool CollapseChanged { get; private set; }

		public bool DragStarted { get; private set; }

		public bool DragHeld { get; private set; }

		public int Frame { get; private set; }

		public Rect WindowRect
		{
			get
			{
				// Rebuilt from native code (token 0x06001124, RVA 0x306C9C8)
				return new Rect(0, 0, Width, Height);
			}
		}

		public Rect HandleHitRect
		{
			get
			{
				// Rebuilt from native code (token 0x06001125, RVA 0x306C9D8)
				return new Rect(Width * 0.5f + -95f, Height + 2f, 190f, 30f);
			}
		}

		public bool Searching
		{
			get
			{
				// Rebuilt from native code (token 0x06001126, RVA 0x306CA08)
				return searchLength > 0;
			}
		}

		public bool KeyboardOpen
		{
			get
			{
				// Rebuilt from native code (token 0x06001127, RVA 0x306CA18)
				return popup == 4;
			}
		}

		public Rect ParticleArea
		{
			get
			{
				// Rebuilt from native code (token 0x06001128, RVA 0x306CA28)
				return new Rect(style.sidebarWidth + 10f + 14f, 0, Width + -14f - (style.sidebarWidth + 10f + 14f), Height);
			}
		}

		private Rect Side
		{
			get
			{
				// Rebuilt from native code (token 0x06001129, RVA 0x306CA9C)
				return new Rect(10f, 10f, style.sidebarWidth, Height + -20f);
			}
		}

		private float MainX
		{
			get
			{
				// Rebuilt from native code (token 0x0600112A, RVA 0x306CA64)
				return style.sidebarWidth + 10f + 14f;
			}
		}

		private float MainRight
		{
			get
			{
				// Rebuilt from native code (token 0x0600112B, RVA 0x306CA8C)
				return Width + -14f;
			}
		}

		private GrahamAdminTabInfo Current
		{
			get
			{
				// Rebuilt from native code (token 0x0600112C, RVA 0x306CAC8)
				if (CurrentTab < 0 || CurrentTab >= Tabs.Count) {
					return null;
				}
				return Tabs[CurrentTab];
			}
		}

		private bool FavoritesTab
		{
			get
			{
				// Rebuilt from native code (token 0x0600112D, RVA 0x306CB48)
				if (this.Current == null) {
					return false;
				}
				return this.Current.Name == "Favorites";
			}
		}

		public bool Contains(Vector2 p)
		{
			// Rebuilt from native code (token 0x0600112E, RVA 0x306CBBC)
			if (!(p.x >= 0) || !(p.x < Width + 0) || !(p.y >= 0) || !(p.y < Height + 0)) {
				if (p.x >= Width * 0.5f + -95f && p.x < Width * 0.5f + -95f + 190f && p.y >= Height + 2f) {
					return p.y < Height + 2f + 30f;
				}
				return false;
			}
			return true;
		}

		public void GatherShown(List<GrahamVRAdminSection> into)
		{
			// Rebuilt from native code (token 0x0600112F, RVA 0x306CC4C)
			var count = into.Count;
			into.Clear();
			if (!(count < 1)) {
			}
			BuildDisplay();
			for (int local = 0; local < display.Count; local++) {
				if (!display[local].Collapsed) {
					into.Add(display[local]);
				}
			}
		}

		public void OnOpened(GrahamVRAdminGui g)
		{
			// Rebuilt from native code (token 0x06001130, RVA 0x306D194)
			g.AnimSet(0x14D1CA73, 0);
			popup = 0;
		}

		public void SelectTab(string tabName)
		{
			// Rebuilt from native code (token 0x06001131, RVA 0x306D1C8)
			var local = 0;
			while (true) {
				if (local >= Tabs.Count) return;
				if (Tabs[local].Name == tabName) {
					break;
				}
				local++;
			}
			SelectTab(local);
		}

		public void Type(char c)
		{
			// Rebuilt from native code (token 0x06001132, RVA 0x306D354)
			if ((ulong)(c & 0xFFFF) < (ulong)32) return;
			if (searchLength > 31) return;
			var num = (int)searchLength;
			searchLength = (int)searchLength + 1;
			searchChars[num] = c;
			SearchChanged();
		}

		public void Backspace()
		{
			// Rebuilt from native code (token 0x06001133, RVA 0x306D3EC)
			if (searchLength < 1) return;
			searchLength = searchLength - 1;
			SearchChanged();
		}

		public void ClearSearch()
		{
			// Rebuilt from native code (token 0x06001134, RVA 0x306D404)
			if (searchLength < 1) return;
			searchLength = 0;
			SearchChanged();
		}

		private void SearchChanged()
		{
			// Rebuilt from native code (token 0x06001135, RVA 0x306D3B0)
			searchText = new string(searchChars, 0, searchLength);
			scroll = 0f;
			scrollTarget = 0f;
		}

		public void Build(GrahamVRAdminGui g, float time, float deltaTime)
		{
			// Rebuilt from native code (token 0x06001136, RVA 0x306D41C)
			gui = g;
			dl = g.DL;
			style = g.Style;
			switchedThisFrame = false;
			var num = Width;
			var num2 = Height;
			CloseRequested = false; FavoritesChanged = false; CollapseChanged = false; DragStarted = false;
			DragHeld = false;
			g.BeginFrame(new Rect(0, 0, num, num2), time, deltaTime);
			Frame = g.Frame;
			g.BlockActive = popup != 0;
			g.BlockRect = popupRectPrev;
			dl.Clear();
			DrawBase();
			if (Particles) {
				DrawParticles();
			}
			DrawSidebar();
			DrawTopBar();
			BuildDisplay();
			DetectViewChange();
			if (!(searchLength > 0)) {
				DrawPills();
			}
			DrawBreadcrumb();
			DrawContent();
			DrawHandle();
			g.Overlay = true;
			DrawPopup();
			g.Overlay = false;
			g.EndFrame();
		}

		private void DrawBase()
		{
			// Rebuilt from native code (token 0x06001137, RVA 0x306D55C)
			var windowRadius = style.windowRadius;
			var num = Width;
			var num2 = Height;
			var grahamVRAdminDrawList = dl;
			var color32 = GrahamVRAdminGui.Fade(gui.cShadow, 0.9f);
			grahamVRAdminDrawList.Shadow(new Rect(8f, 16f, num + -16f, num2 + -10f), windowRadius + 4f, 26f, color32);
			var grahamVRAdminDrawList2 = dl;
			var color322 = GrahamVRAdminGui.Fade(gui.cWindowBg, BackgroundOpacity);
			grahamVRAdminDrawList2.RoundRect(new Rect(0, 0, num, num2), windowRadius, color322);
			var grahamVRAdminDrawList3 = dl;
			var color323 = GrahamVRAdminGui.Fade(gui.cAccent, BackgroundOpacity * 0.05f);
			var color324 = GrahamVRAdminGui.Fade(gui.cAccent, 0);
			grahamVRAdminDrawList3.RoundRectVertical(new Rect(0, 0, num, 180f), windowRadius, color323, color324);
			dl.RoundRectBorder(new Rect(0, 0, num, num2), windowRadius, 1f, gui.cBorder);
		}

		private void DrawParticles()
		{
			// Rebuilt from native code (token 0x06001138, RVA 0x306D6D8)
			int count = ParticleCount;
			if (particleSeeds == null || count != particleSeeds.Length)
			{
				particleSeeds = new Vector4[count];
				var random = new System.Random(1337);
				for (int i = 0; i < count; i++)
				{
					particleSeeds[i] = new Vector4((float)random.NextDouble(), (float)random.NextDouble(), (float)random.NextDouble(), (float)random.NextDouble() * 2f + 1.2f);
				}
			}
			Color32 color = GrahamVRAdminDrawList.ToVertex(style.particle);
			for (int i = 0; i < count; i++)
			{
				Vector4 seed = particleSeeds[i];
				dl.Particle(seed.w, new Vector2(seed.x, seed.y), seed.z, color);
			}
		}

		private void DrawSidebar()
		{
			// Rebuilt from native code (token 0x06001139, RVA 0x306D900)
			float width = style.sidebarWidth;
			Rect side = Side;
			dl.RoundRect(side, 14f, gui.cSidebarBg);
			dl.RoundRectBorder(side, 14f, 1f, gui.cCardBorder);
			if (HasLogo)
			{
				dl.Image(new Rect(17f, 17f, 52f, 52f), 6f, gui.cWhite);
			}
			else
			{
				dl.Shadow(new Rect(27f, 31f, 32f, 32f), 11f, 10f, GrahamVRAdminGui.Fade(gui.cAccent, 0.4f));
				dl.RoundRect(new Rect(24f, 24f, 38f, 38f), 11f, gui.cAccentDark, gui.cAccentBright);
				GrahamVRAdminIcons.Draw(dl, GrahamAdminIcon.Code, new Vector2(43f, 43f), 19f, gui.cWhite);
			}
			dl.Text(74f, 42f, Title, gui.cWhite, style.titleFontSize, 0.07f);
			dl.Text(74f, 58f, Version, gui.cTextDim, style.smallFontSize - 0.5f, 0f);
			if (Tabs.Count != navY.Length)
			{
				navY = new float[Tabs.Count];
				dividerY = new float[Tabs.Count];
			}
			int group = Tabs.Count > 0 ? Tabs[0].Group : 0;
			float y = 82f;
			for (int i = 0; i < Tabs.Count; i++)
			{
				dividerY[i] = -1f;
				if (Tabs[i].Group != group)
				{
					group = Tabs[i].Group;
					dividerY[i] = y + 5f;
					y += 11f;
				}
				navY[i] = y;
				y += 32f;
			}
			for (int i = 0; i < Tabs.Count; i++)
			{
				if (dividerY[i] >= 0f)
				{
					dl.Rect(26f, dividerY[i], side.xMax - 16f, dividerY[i] + 1f, gui.cSeparator);
				}
			}
			bool showSelection = false;
			if (searchLength <= 0 && CurrentTab >= 0 && CurrentTab < Tabs.Count)
			{
				float indicatorY = gui.Anim(NavIndicatorId, navY[CurrentTab], 16f);
				dl.RoundRect(new Rect(18f, indicatorY, width - 16f, 30f), 9f, gui.cHeader);
				dl.RoundRect(new Rect(19f, indicatorY + 15f - 7f, 3f, 14f), 1.5f, gui.cAccent);
				showSelection = true;
			}
			for (int i = 0; i < Tabs.Count; i++)
			{
				var tab = Tabs[i];
				float rowY = navY[i];
				int id = NavSalt ^ (i * 977 + 13);
				var row = new Rect(18f, rowY, width - 16f, 30f);
				bool clicked = gui.ButtonBehavior(row, id, out bool hovered, out _);
				float hover = gui.Anim(id, hovered ? 1f : 0f, 18f);
				bool selected = showSelection && i == CurrentTab;
				if (!selected && hover > 0.01f)
				{
					dl.RoundRect(row, 9f, GrahamVRAdminGui.Fade(gui.cHeaderHovered, hover));
				}
				GrahamVRAdminIcons.Draw(dl, tab.Icon, new Vector2(37f, rowY + 15f), 15f, selected ? gui.cAccentBright : GrahamVRAdminGui.Mix(gui.cIcon, gui.cText, hover));
				dl.TextInRect(new Rect(55f, rowY, width - 16f - 44f, 30f), tab.Name, selected ? gui.cWhite : GrahamVRAdminGui.Mix(gui.cTextDim, gui.cText, hover), style.fontSize, 0f, selected ? 0.04f : 0f);
				if (tab.Name == GrahamAdminTabs.Favorites && Favorites.Count > 0)
				{
					Badge(new Vector2(row.xMax - 14f, rowY + 15f), Favorites.Count, selected);
				}
				if (clicked)
				{
					SelectTab(i);
				}
			}
			float footerY = side.yMax - 54f;
			dl.Rect(24f, footerY - 7f, side.xMax - 14f, footerY - 6f, gui.cSeparator);
			Color32 avatar = GrahamVRAdminDrawList.ToVertex(AvatarColor);
			dl.Shadow(new Rect(25f, footerY + 23f - 13f, 30f, 30f), 15f, 6f, GrahamVRAdminGui.Fade(gui.cShadow, 0.6f));
			dl.Circle(new Vector2(40f, footerY + 23f), 16f, avatar);
			dl.Ring(new Vector2(40f, footerY + 23f), 16f, 1.2f, GrahamVRAdminGui.Fade(gui.cWhite, 0.2f));
			string nickname = string.IsNullOrEmpty(Nickname) ? "Player" : Nickname;
			oneChar[0] = char.ToUpperInvariant(nickname[0]);
			bool light = AvatarColor.r * 0.3f + AvatarColor.g * 0.59f + AvatarColor.b * 0.11f > 0.62f;
			Color32 initial = light ? GrahamVRAdminDrawList.ToVertex(new Color(0.08f, 0.08f, 0.1f, 1f)) : gui.cWhite;
			dl.TextInRect(new Rect(24f, footerY + 23f - 16f, 32f, 32f), oneChar, 0, 1, initial, 14.5f, 0.5f, 0.07f);
			dl.TextInRect(new Rect(65f, footerY, width - 16f - 52f, 46f), nickname, gui.cText, style.fontSize, 0f, 0.04f);
		}

		private void Badge(Vector2 center, int value, bool bright)
		{
			// Rebuilt from native code (token 0x0600113A, RVA 0x3070238)
			scratch.length = 0;
			scratch.Append((int)value);
			var local = style.smallFontSize + -1f;
			var num = dl.Measure(scratch.Chars, 0, scratch.Length, local);
			Color32 cFrameActive;
			if (!bright) {
				cFrameActive = gui.cFrameActive;
			} else {
				cFrameActive = gui.cAccent;
			}
			dl.RoundRect(new Rect(center.x + (num + 10f < 18f ? 18f : num + 10f) * -0.5f, center.y + -9f, (num + 10f < 18f ? 18f : num + 10f), 18f), 9f, cFrameActive);
			dl.TextInRect(new Rect(center.x + (num + 10f < 18f ? 18f : num + 10f) * -0.5f, center.y + -9f, (num + 10f < 18f ? 18f : num + 10f), 18f), scratch.Chars, 0, scratch.Length, gui.cWhite, local, 0.5f, 0.05f);
		}

		private void SelectTab(int index)
		{
			// Rebuilt from native code (token 0x0600113B, RVA 0x306D284)
			if (index < 0) return;
			if (Tabs.Count <= index) return;
			bool num;
			if (CurrentTab != index) {
				num = false;
			} else {
				num = searchLength < 1;
			}
			searchText = string.Empty;
			CurrentTab = index;
			searchLength = 0;
			filter = -1;
			if (!((ulong)(popup - 3) > (ulong)(1))) {
				popup = 0;
			}
			if (num) return;
			scroll = 0f;
			scrollTarget = 0f;
		}

		private void DrawTopBar()
		{
			// Rebuilt from native code (token 0x0600113C, RVA 0x306E488)
			bool num = default;
			bool flag = default;
			bool flag2 = default;
			bool flag3 = default;
			bool flag4 = default;
			bool flag5 = default;
			var local = Width + -14f;
			var local2 = style.sidebarWidth + 10f + 14f;
			var flag6 = gui.ButtonBehavior(new Rect(local2, 14f, (searchLength > 0 ? ((local - local2) * 0.46f > 330f ? 330f : (local - local2) * 0.46f) + -36f : ((local - local2) * 0.46f > 330f ? 330f : (local - local2) * 0.46f)), 38f), 0x5EA4C401, out flag4, out flag3);
			var num2 = gui.Anim(0x5EA4C401, (!flag4 ? 0 : 1f), 18f);
			var num3 = gui.Anim(0x5EA4C401 + 5, (popup == 4 ? 1f : 0), 14f);
			var grahamVRAdminDrawList = dl;
			var color32 = GrahamVRAdminGui.Mix(gui.cSidebarBg, gui.cFrame, (num2 * 0.6f > (num3 * 0.4f) ? num2 * 0.6f : num3 * 0.4f));
			grahamVRAdminDrawList.RoundRect(new Rect(local2, 14f, ((local - local2) * 0.46f > 330f ? 330f : (local - local2) * 0.46f), 38f), 11f, color32);
			var grahamVRAdminDrawList2 = dl;
			var color322 = GrahamVRAdminGui.Mix(GrahamVRAdminGui.Mix(gui.cCardBorder, gui.cBorder, num2), gui.cAccent, num3);
			grahamVRAdminDrawList2.RoundRectBorder(new Rect(local2, 14f, ((local - local2) * 0.46f > 330f ? 330f : (local - local2) * 0.46f), 38f), 11f, 1f, color322);
			var grahamVRAdminDrawList3 = dl;
			var color323 = GrahamVRAdminGui.Mix(gui.cIcon, gui.cText, (num2 > num3 ? num2 : num3));
			GrahamVRAdminIcons.Draw(grahamVRAdminDrawList3, GrahamAdminIcon.Search, new Vector2(local2 + 20f, 33f), 15f, color323);
			if (searchLength == 0) {
				dl.TextInRect(new Rect(local2 + 38f, 14f, ((local - local2) * 0.46f > 330f ? 330f : (local - local2) * 0.46f) + -72f, 38f), "Search function ...", gui.cTextMuted, style.fontSize, 0);
			} else {
				dl.TextInRect(new Rect(local2 + 38f, 14f, ((local - local2) * 0.46f > 330f ? 330f : (local - local2) * 0.46f) + -72f, 38f), searchChars, 0, searchLength, gui.cText, style.fontSize, 0);
				if (!(!gui.IconButton(0x5EA4C401 + 1, new Rect(local2 + ((local - local2) * 0.46f > 330f ? 330f : (local - local2) * 0.46f) + -32f, 21f, 24f, 24f), GrahamAdminIcon.Close, 10f, false, false, out flag) || (searchLength < 1))) {
					searchLength = 0;
					SearchChanged();
				}
			}
			if (!(popup != 4 || !(((gui.Time - Mathf.Floor(gui.Time / 1.1f) * 1.1f) < 0 ? 0 : (gui.Time - Mathf.Floor(gui.Time / 1.1f) * 1.1f > 1.1f ? 1.1f : gui.Time - Mathf.Floor(gui.Time / 1.1f) * 1.1f)) < 0.65f))) {
				var num4 = dl.Measure(searchChars, 0, searchLength, style.fontSize);
				dl.RoundRect(new Rect(((local2 + 38f + num4 + 1.5f) < (local2 + 38f + (((local - local2) * 0.46f > 330f ? 330f : (local - local2) * 0.46f) + -72f)) ? local2 + 38f + num4 + 1.5f : local2 + 38f + (((local - local2) * 0.46f > 330f ? 330f : (local - local2) * 0.46f) + -72f)), 25f, 1.6f, 16f), 0.8f, gui.cAccentBright);
			}
			if (flag6) {
				TogglePopup(4, new Rect(local2, 14f, ((local - local2) * 0.46f > 330f ? 330f : (local - local2) * 0.46f), 38f));
			}
			if (gui.IconButton(0xC105E01, new Rect(local + -38f, 14f, 38f, 38f), GrahamAdminIcon.Close, 13f, true, false, out flag2)) {
				CloseRequested = true;
			}
			if (this.Current == null || !(this.Current.Name == "Settings")) {
				num = false;
			} else {
				num = searchLength < 1;
			}
			if (gui.IconButton(0xC105E01 + 1, new Rect(local + -38f + -38f + -8f, 14f, 38f, 38f), GrahamAdminIcon.Gear, 17f, true, num, out flag2)) {
				SelectTab("Settings");
			}
			if (gui.IconButton(0xC105E01 + 2, new Rect(local + -38f + -38f + -8f + -38f + -8f, 14f, 38f, 38f), GrahamAdminIcon.Bell, 16f, true, (popup == 1), out flag2)) {
				TogglePopup(1, new Rect(local + -38f + -38f + -8f + -38f + -8f, 14f, 38f, 38f));
			}
			if (!(UnseenNotices < 1)) {
				var num5 = Mathf.Sin(gui.Time * 5f);
				var grahamVRAdminDrawList4 = dl;
				var color324 = GrahamVRAdminGui.Fade(gui.cAccent, (1f - (num5 * 0.5f + 0.5f) * 0.5f) * 0.25f);
				grahamVRAdminDrawList4.Circle(new Vector2(local + -38f + -38f + -8f + -38f + -8f + 38f + -11f, 25f), num5 * 0.5f + 0.5f + (num5 * 0.5f + 0.5f) + 6f, color324);
				dl.Circle(new Vector2(local + -38f + -38f + -8f + -38f + -8f + 38f + -11f, 25f), 4.5f, gui.cAccentBright);
			}
			var local3 = local + -38f + -38f + -8f + -38f + -8f - (local2 + ((local - local2) * 0.46f > 330f ? 330f : (local - local2) * 0.46f)) + -20f;
			if (!(local3 > 20f)) return;
			var flag7 = gui.DragArea(0xD4A6001, new Rect(local2 + ((local - local2) * 0.46f > 330f ? 330f : (local - local2) * 0.46f) + 10f, 14f, local3, 38f), out flag5);
			DragStarted = flag5 | DragStarted;
			DragHeld = flag7 | DragHeld;
			var num6 = gui.Anim(0xD4A6001, ((flag7 | (gui.HotId == 0xD4A6001)) ? 1f : 0), 14f);
			var color325 = GrahamVRAdminGui.Fade(gui.cIcon, (num6 < 0 ? 0.35f : (num6 > 1f ? 1f : num6) * 0.54999995f + 0.35f));
			for (int local4 = 0; local4 < 6; local4++) {
				dl.Circle(new Vector2(local2 + ((local - local2) * 0.46f > 330f ? 330f : (local - local2) * 0.46f) + 10f + local3 * 0.5f + (float)(((ulong)local4 >= (ulong)3 ? -4 : -1) + local4) * 7f, ((ulong)local4 < (ulong)3 ? 29.5f : 36.5f)), 1.5f, color325);
			}
		}

		private void DrawPills()
		{
			// Rebuilt from native code (token 0x0600113D, RVA 0x306ED6C)
			var sidebarWidth = style.sidebarWidth;
			var num8 = Width;
			var fontSize = style.fontSize;
			var count = pillSections.Count;
			pillSections.Clear();
			if (!(count < 1)) {
			}
			var current = this.Current;
			if (current == null) return;
			if (this.FavoritesTab) {
				BuildFavorites(pillSections);
			} else {
				var sections = current.Sections;
				if (sections == null) {
					BuildFavorites(pillSections);
				} else if (!(sections.Count < 1)) {
					var local = 0;
					do {
						if (sections[local].IsVisible) {
							pillSections.Add(sections[local]);
						}
						local++;
					} while (local < sections.Count);
				}
			}
			if (!(filter < pillSections.Count)) {
				filter = -1;
			}
			var num9 = dl.Measure("All", fontSize);
			int num;
			if (pillSections.Count < 1) {
				num = 0;
			} else {
				var num10 = num9 + 52f + 8f;
				var local2 = 0;
				while (true) {
					var num11 = dl.Measure(pillSections[local2].Name, fontSize);
					if (num10 + (num11 + 30f) > (num8 + -14f - (sidebarWidth + 10f + 14f) - (local2 == pillSections.Count - 1 ? 0 : 70f))) {
						num = local2;
						break;
					}
					if (local2 + 1 < pillSections.Count) {
						num10 = num10 + (num11 + 30f + 8f);
						local2++;
						continue;
					}
					num = local2 + 1;
					break;
				}
			}
			var num12 = num9 + 52f;
			var num13 = sidebarWidth + 10f + 14f;
			var num14 = sidebarWidth + 10f + 14f;
			var local3 = -1;
			float num2;
			float num6;
			float num7;
			while (true) {
				if ((local3 & (1L << 31)) != 0) {
					num2 = num9 + 52f;
				} else {
					num2 = dl.Measure(pillSections[local3].Name, fontSize) + 30f;
				}
				num6 = (local3 == filter ? num2 : num12);
				num7 = (local3 == filter ? num14 : num13);
				dl.RoundRect(new Rect(num14, 62f, num2, 32f), 10f, gui.cSidebarBg);
				dl.RoundRectBorder(new Rect(num14, 62f, num2, 32f), 10f, 1f, gui.cCardBorder);
				if (num != local3 + 1) {
					num12 = num6;
					num13 = num7;
					num14 = num14 + (num2 + 8f);
					local3 = local3 + 1;
					continue;
				}
				break;
			}
			var local4 = filter;
			float num3;
			float num4;
			if (num >= pillSections.Count) {
				num3 = num6;
				num4 = num7;
			} else {
				var local5 = (filter < num ? num7 : num14 + (num2 + 8f));
				var local6 = (filter < num ? num6 : 62f);
				dl.RoundRect(new Rect(num14 + (num2 + 8f), 62f, 62f, 32f), 10f, gui.cSidebarBg);
				dl.RoundRectBorder(new Rect(num14 + (num2 + 8f), 62f, 62f, 32f), 10f, 1f, gui.cCardBorder);
				num3 = local6;
				num4 = local5;
			}
			var num15 = gui.Anim(0x14D1CA71, num4, 16f);
			var num16 = gui.Anim(0x14D1CA71 + 1, num3, 16f);
			dl.RoundRect(new Rect(num15, 62f, num16, 32f), 10f, gui.cHeaderActive);
			var grahamVRAdminDrawList2 = dl;
			var color324 = GrahamVRAdminGui.Fade(gui.cAccent, 0.55f);
			grahamVRAdminDrawList2.RoundRectBorder(new Rect(num15, 62f, num16, 32f), 10f, 1f, color324);
			var num17 = sidebarWidth + 10f + 14f;
			var local7 = -1;
			var local8 = 0x83;
			float num5;
			string text;
			Color32 color32;
			Color32 color322;
			GrahamVRAdminDrawList grahamVRAdminDrawList;
			Color32 color323;
			bool flag3 = false;
			bool flag4 = false;
			while (true) {
				if ((local7 & (1L << 31)) != 0) {
					num5 = num9 + 52f;
					text = "All";
				} else {
					var name = pillSections[local7].Name;
					num5 = dl.Measure(name, fontSize) + 30f;
					text = name;
				}
				if (!(!gui.ButtonBehavior(new Rect(num17, 62f, num5, 32f), (local8 ^ 0xB0BB1E0), out flag4, out flag3) || local7 == filter)) {
					filter = local7;
					scroll = 0f;
					scrollTarget = 0f;
				}
				var num18 = gui.Anim((local8 ^ 0xB0BB1E0), (!flag4 ? 0 : 1f), 18f);
				var num19 = filter;
				if (local7 != num19) {
					var color325 = GrahamVRAdminGui.Mix(gui.cTextDim, gui.cText, num18);
					if ((local7 & (1L << 31)) != 0) {
						var grahamVRAdminDrawList3 = dl;
						var color326 = GrahamVRAdminGui.Mix(gui.cIcon, gui.cText, num18);
						color322 = color325;
						grahamVRAdminDrawList = grahamVRAdminDrawList3;
						color323 = color326;
						GrahamVRAdminIcons.Draw(grahamVRAdminDrawList, GrahamAdminIcon.Grid, new Vector2(num17 + 20f, 78f), 14f, color323);
						dl.TextInRect(new Rect(num17 + 34f, 62f, num5 + -40f, 32f), text, color322, fontSize, 0, (local7 == num19 ? 0.04f : 0));
					} else {
						color32 = color325;
						dl.TextInRect(new Rect(num17, 62f, num5, 32f), text, color32, fontSize, 0.5f, (local7 == num19 ? 0.04f : 0));
					}
				} else {
					var cWhite2 = gui.cWhite;
					if ((local7 & (1L << 31)) == 0) {
						color32 = cWhite2;
						dl.TextInRect(new Rect(num17, 62f, num5, 32f), text, color32, fontSize, 0.5f, (local7 == num19 ? 0.04f : 0));
					} else {
						color322 = cWhite2;
						grahamVRAdminDrawList = dl;
						color323 = gui.cAccentBright;
						GrahamVRAdminIcons.Draw(grahamVRAdminDrawList, GrahamAdminIcon.Grid, new Vector2(num17 + 20f, 78f), 14f, color323);
						dl.TextInRect(new Rect(num17 + 34f, 62f, num5 + -40f, 32f), text, color322, fontSize, 0, (local7 == num19 ? 0.04f : 0));
					}
				}
				if (num != local7 + 1) {
					num17 = num17 + (num5 + 8f);
					local7 = local7 + 1;
					local8 += 0x83;
					continue;
				}
				break;
			}
			pillFits = num;
			if (num >= pillSections.Count) return;
			bool flag = false;
			bool flag2 = false;
			if (gui.ButtonBehavior(new Rect(num17 + (num5 + 8f), 62f, 62f, 32f), 0xB0BC697, out flag2, out flag)) {
				TogglePopup(3, new Rect(num17 + (num5 + 8f), 62f, 62f, 32f));
			}
			var num20 = gui.Anim(0xB0BC697, (!flag2 ? 0 : 1f), 18f);
			scratch.length = 0;
			var grahamVRAdminText = scratch.Append('+').Append((int)(pillSections.Count - num));
			Color32 cWhite;
			if (local4 >= num) {
				cWhite = gui.cWhite;
				dl.TextInRect(new Rect(num17 + (num5 + 8f) + 12f, 62f, 24f, 32f), scratch.Chars, 0, scratch.Length, cWhite, fontSize, 0);
				GrahamVRAdminIcons.Chevron(dl, new Vector2(num17 + (num5 + 8f) + 62f + -17f, 78f), 7f, 1.5f, cWhite, 1.5707964f);
				return;
			}
			cWhite = GrahamVRAdminGui.Mix(gui.cTextDim, gui.cText, num20);
			dl.TextInRect(new Rect(num17 + (num5 + 8f) + 12f, 62f, 24f, 32f), scratch.Chars, 0, scratch.Length, cWhite, fontSize, 0);
			GrahamVRAdminIcons.Chevron(dl, new Vector2(num17 + (num5 + 8f) + 62f + -17f, 78f), 7f, 1.5f, cWhite, 1.5707964f);
		}

		private void SetFilter(int index)
		{
			// Rebuilt from native code (token 0x0600113E, RVA 0x3070618)
			if (filter == index) return;
			filter = index;
			scroll = 0f; scrollTarget = 0f;
		}

		private void DrawBreadcrumb()
		{
			// Rebuilt from native code (token 0x0600113F, RVA 0x306F6C0)
			float size = style.smallFontSize + 0.5f;
			float top = searchLength > 0 ? 64f : 104f;
			float baseline = top + 13f;
			float x = MainX + 4f;
			var current = Current;
			if (searchLength >= 1)
			{
				float iconY = top + 9f;
				GrahamVRAdminIcons.Draw(dl, GrahamAdminIcon.Search, new Vector2(x + 7f, iconY), 13f, gui.cAccentBright);
				dl.Text(x + 22f, baseline, "Search", gui.cTextDim, size, 0f);
				float searchWidth = dl.Measure("Search", size);
				GrahamVRAdminIcons.Chevron(dl, new Vector2(x + 22f + (searchWidth + 10f) + 2f, iconY), 5f, 1.4f, gui.cTextMuted, 0f);
				scratch.Clear().Append('"').Append(searchText).Append("\"   ").Append(display.Count).Append(display.Count == 1 ? " result" : " results");
				dl.Text(x + 22f + (searchWidth + 10f) + 14f, baseline, scratch.Chars, 0, scratch.Length, gui.cText, size, 0.02f);
				return;
			}
			if (current == null)
			{
				return;
			}
			float tabIconY = top + 9f;
			GrahamVRAdminIcons.Draw(dl, current.Icon, new Vector2(x + 7f, tabIconY), 13f, gui.cAccentBright);
			dl.Text(x + 22f, baseline, current.Name, gui.cTextDim, size, 0f);
			float nameWidth = dl.Measure(current.Name, size);
			GrahamVRAdminIcons.Chevron(dl, new Vector2(x + 22f + (nameWidth + 10f) + 2f, tabIconY), 5f, 1.4f, gui.cTextMuted, 0f);
			string section = filter >= 0 && filter < pillSections.Count ? pillSections[filter].Name : "All sections";
			dl.Text(x + 22f + (nameWidth + 10f) + 14f, baseline, section, gui.cText, size, 0.02f);
		}

		private void BuildDisplay()
		{
			// Rebuilt from native code (token 0x06001140, RVA 0x306CDA0)
			int num = default;
			var count = display.Count;
			display.Clear();
			if (!(count < 1)) {
			}
			if (searchLength < 1) {
				var current = this.Current;
				if (current == null) return;
				if (!this.FavoritesTab) {
					for (int local = 0; local < current.Sections.Count; local++) {
						if (current.Sections[local].IsVisible) {
							display.Add(current.Sections[local]);
						}
					}
				} else {
					BuildFavorites(display);
				}
				if (filter < 0) return;
				if (filter >= display.Count) {
					filter = -1;
					return;
				}
				var grahamVRAdminSection = display[filter];
				var count2 = display.Count;
				display.Clear();
				if (!(count2 < 1)) {
				}
				display.Add(grahamVRAdminSection);
				return;
			}
			var local2 = 0;
			while (!(local2 >= Tabs.Count)) {
				if (Tabs[local2].Name == "Favorites") {
					num = local2;
				} else {
					var sections = Tabs[local2].Sections;
					if (sections.Count < 1) {
						num = local2;
					} else {
						var local3 = local2;
						var local4 = 0;
						do {
							if (sections[local4].IsVisible) {
								if (sections[local4].Matches(searchText)) {
									display.Add(sections[local4]);
								}
							}
							local4++;
						} while (local4 < sections.Count);
						num = local3;
					}
				}
				local2 = num + 1;
			}
		}

		private void BuildFavorites(List<GrahamVRAdminSection> into)
		{
			// Rebuilt from native code (token 0x06001141, RVA 0x307040C)
			int num;
			var local = 0;
			while (!(local >= Tabs.Count)) {
				var sections = Tabs[local].Sections;
				if (sections.Count < 1) {
					num = local;
				} else {
					var local2 = local;
					var local3 = 0;
					do {
						if (!(!Favorites.Contains(sections[local3].Key) || !sections[local3].IsVisible)) {
							if (!into.Contains(sections[local3])) {
								into.Add(sections[local3]);
							}
						}
						local3++;
					} while (local3 < sections.Count);
					num = local2;
				}
				local = num + 1;
			}
		}

		private void DetectViewChange()
		{
			// Rebuilt from native code (token 0x06001142, RVA 0x306ECF0)
			if (!(CurrentTab != lastTab || filter != lastFilter)) {
				if (lastSearching == (searchLength > 0)) return;
			}
			lastTab = CurrentTab;
			lastFilter = filter;
			lastSearching = searchLength > 0;
			gui.AnimSet(0x14D1CA73, 0);
			switchedThisFrame = true;
		}

		private void DrawContent()
		{
			// Rebuilt from native code (token 0x06001143, RVA 0x306FB0C)
			bool wide;
			string text;
			var local = (searchLength > 0 ? 92f : 132f);
			if (!switchedThisFrame) {
				var num = Width;
				var num2 = Height;
				var sidebarWidth = style.sidebarWidth;
				var num3 = GrahamVRAdminGui.EaseOut(gui.Anim(0x14D1CA73, 1f, 9f));
				gui.BaseAlpha = num3;
				dl.Alpha = num3;
				if (display.Count == 0) {
					if (searchLength < 1) {
						text = (this.FavoritesTab ? "No favorites yet. Use the ... on any card to pin it here." : "No tools in this tab yet.");
					} else {
						text = "Nothing matches that search.";
					}
					dl.TextInRect(new Rect(sidebarWidth + 10f + 14f, local + 30f + (1f - num3) * 14f, num + -14f - (sidebarWidth + 10f + 14f), 24f), text, gui.cTextDim, style.fontSize, 0.5f);
					gui.BaseAlpha = 1f;
					dl.Alpha = 1f;
					return;
				}
				var local2 = !(num + -14f - (sidebarWidth + 10f + 14f) >= 560f) || display.Count < 2;
				var local3 = (1f - num3) * 14f + (local - scroll);
				var local4 = (local2 ? num + -14f - (sidebarWidth + 10f + 14f) + -10f : (num + -14f - (sidebarWidth + 10f + 14f) + -14f + -10f) * 0.5f) + (local2 ? num + -14f - (sidebarWidth + 10f + 14f) + -10f : (num + -14f - (sidebarWidth + 10f + 14f) + -14f + -10f) * 0.5f);
				var local5 = sidebarWidth + 10f + 14f + (local2 ? num + -14f - (sidebarWidth + 10f + 14f) + -10f : (num + -14f - (sidebarWidth + 10f + 14f) + -14f + -10f) * 0.5f);
				var num4 = num2 - local + -14f;
				var num5 = local3;
				var num6 = local3;
				var local6 = 0;
				while (!(local6 >= display.Count)) {
					var grahamVRAdminSection = display[local6];
					if (!local2) {
						wide = grahamVRAdminSection.Wide;
					} else {
						wide = true;
					}
					var local7 = (!wide ? (!(num5 <= num6 + 0.5f) ? num6 : num5) : (num5 > num6 ? num5 : num6)) + DrawCard(grahamVRAdminSection, new Rect(((wide | (num5 <= num6 + 0.5f)) == false ? local5 + 14f : sidebarWidth + 10f + 14f), (!wide ? (!(num5 <= num6 + 0.5f) ? num6 : num5) : (num5 > num6 ? num5 : num6)), (!wide ? (local2 ? num + -14f - (sidebarWidth + 10f + 14f) + -10f : (num + -14f - (sidebarWidth + 10f + 14f) + -14f + -10f) * 0.5f) : (local2 ? num + -14f - (sidebarWidth + 10f + 14f) + -10f : local4 + 14f)), 0), new Rect(sidebarWidth + 10f + 14f, local, num + -14f - (sidebarWidth + 10f + 14f), num2 - local + -14f));
					num4 = (num5 <= num6 + 0.5f ? local7 + 14f : num5);
					local6++;
					var local8 = num5;
					num5 = (!wide ? (local8 <= num6 + 0.5f ? local7 + 14f : local8) : local7 + 14f);
					num6 = ((!wide ? (local8 <= num6 + 0.5f ? 1 : 0) : 0) != 0 ? num6 : local7 + 14f);
				}
				gui.BaseAlpha = 1f;
				dl.Alpha = 1f;
				dl.DisableClip();
				Scrolling(new Rect(sidebarWidth + 10f + 14f, local, num + -14f - (sidebarWidth + 10f + 14f), num2 - local + -14f), (num5 > num6 ? num5 : num6) + -14f - local3);
			}
		}

		private float DrawCard(GrahamVRAdminSection s, Rect r, Rect area)
		{
			// Rebuilt from native code (token 0x06001144, RVA 0x3070630)
			float num2;
			var x = style.cardPadding.x;
			var y = style.cardPadding.y;
			var contains = Favorites.Contains(s.Key);
			var num3 = gui.Anim((s.Id ^ 0xCA4D000), (!s.Collapsed ? 1f : 0), 12f);
			if (!s.Measured) {
				num2 = 0x42A00000;
			} else {
				num2 = s.Height;
			}
			var num4 = GrahamVRAdminGui.EaseOut(num3);
			dl.SetClip(area);
			if (!(!(r.y + 26f > area.y) || !(r.y < area.height + area.y))) {
				DrawCardTitle(s, new Rect(r.x, r.y, r.width, 26f), contains, num3);
			}
			float num;
			if (num3 < 0.01f) {
				num = 26f;
				return num;
			}
			var local = num2 * num4;
			var local2 = y + y + local;
			if (!(r.y + 26f + 2f + local2 > area.y) || !(r.y + 26f + 2f < area.height + area.y)) {
				if (s.Measured) {
					dl.SetClip(area);
					num = local2 + 28f;
					return num;
				}
			} else {
				dl.RoundRect(new Rect(r.x, r.y + 26f + 2f, r.width, local2), style.cardRadius, gui.cCardBg);
				dl.RoundRectBorder(new Rect(r.x, r.y + 26f + 2f, r.width, local2), style.cardRadius, 1f, gui.cCardBorder);
			}
			if ((object)s.Draw == null || s.Collapsed) {
				dl.SetClip(area);
				num = local2 + 28f;
				return num;
			}
			var rect = GrahamVRAdminGui.Intersect(GrahamVRAdminGui.Inset(new Rect(r.x, r.y + 26f + 2f, r.width, local2), 1f, 1f), area);
			num2 = rect.y;
			gui.PushId(s.Id);
			gui.BeginRegion(new Rect(r.x + x, r.y + 26f + 2f + y, r.width - (x + x), System.Math.Max(local, 1f)), rect);
			var stateMark = gui.Mark();
			s.Draw.Invoke(gui);
			gui.Restore(stateMark);
			var num5 = gui.EndRegion();
			gui.PopId();
			s.Measured = true;
			s.DrawnFrame = Frame;
			s.Height = System.Math.Max(num5, 8f);
			dl.SetClip(area);
			num = local2 + 28f;
			return num;
		}

		private void DrawCardTitle(GrahamVRAdminSection s, Rect title, bool favorite, float open)
		{
			// Rebuilt from native code (token 0x06001145, RVA 0x3070DC8)
			bool flag = false;
			bool flag2 = false;
			var id = s.Id;
			var smallFontSize = style.smallFontSize;
			if (gui.ButtonBehavior(new Rect(title.x, title.y, title.width + title.x + -74f - title.x, title.height), (id ^ 0x71), out flag2, out flag)) {
				CollapseChanged = true;
				s.Collapsed = !s.Collapsed;
			}
			var num3 = gui.Anim((id ^ 0x71), (!flag2 ? 0 : 1f), 18f);
			var num4 = dl.Measure(s.Name, smallFontSize + 0.5f, 0.05f);
			var grahamVRAdminDrawList = dl;
			var name = s.Name;
			var color32 = GrahamVRAdminGui.Mix(gui.cTextDim, gui.cText, num3);
			grahamVRAdminDrawList.TextInRect(new Rect(title.x + 4f, title.y, (num4 < title.width + title.x + -74f - title.x + -40f ? num4 : title.width + title.x + -74f - title.x + -40f) + 2f, title.height), name, color32, smallFontSize + 0.5f, 0, 0.05f);
			float num;
			if (!favorite) {
				num = title.x + 4f + ((num4 < title.width + title.x + -74f - title.x + -40f ? num4 : title.width + title.x + -74f - title.x + -40f) + 8f);
			} else {
				GrahamVRAdminIcons.Star(dl, new Vector2(title.x + 4f + ((num4 < title.width + title.x + -74f - title.x + -40f ? num4 : title.width + title.x + -74f - title.x + -40f) + 8f) + 5f, title.y + title.height * 0.5f), 5.5f, gui.cAccentBright);
				num = title.x + 4f + ((num4 < title.width + title.x + -74f - title.x + -40f ? num4 : title.width + title.x + -74f - title.x + -40f) + 8f) + 16f;
			}
			if (searchLength > 0 || this.FavoritesTab) {
				if (!System.String.IsNullOrEmpty(s.Tab)) {
					var num5 = dl.Measure(s.Tab, smallFontSize + 0.5f + -1.5f);
					dl.RoundRect(new Rect(num, title.y + title.height * 0.5f + -9f, num5 + 14f, 18f), 6f, gui.cFrame);
					dl.TextInRect(new Rect(num, title.y + title.height * 0.5f + -9f, num5 + 14f, 18f), s.Tab, gui.cTextDim, smallFontSize + 0.5f + -1.5f, 0.5f);
				}
			}
			bool flag3 = false;
			if (gui.IconButton((s.Id ^ 0x72), new Rect(title.width + title.x + -12f + -12f, title.y + 1f, 24f, 24f), GrahamAdminIcon.None, 0, false, false, out flag3)) {
				CollapseChanged = true;
				s.Collapsed = !s.Collapsed;
			}
			var grahamVRAdminDrawList2 = dl;
			var color322 = GrahamVRAdminGui.Mix(gui.cIcon, gui.cText, (!flag3 ? num3 : 1f));
			GrahamVRAdminIcons.Chevron(grahamVRAdminDrawList2, new Vector2(title.width + title.x + -12f + -12f + 12f, title.y + 1f + 12f), 7f, 1.6f, color322, (open < 0 ? -1.5707964f : (open > 1f ? 1f : open) * 3.1415927f + -1.5707964f));
			bool num2;
			if (popup != 2) {
				num2 = false;
			} else {
				num2 = menuSection == s;
			}
			if (gui.IconButton((s.Id ^ 0x73), new Rect(title.width + title.x + -12f + -12f + -26f, title.y + 1f, 24f, 24f), GrahamAdminIcon.Dots, 14f, false, num2, out flag3)) {
				menuSection = s;
				TogglePopup(2, new Rect(title.width + title.x + -12f + -12f + -26f, title.y + 1f, 24f, 24f));
			}
			if (System.String.IsNullOrEmpty(s.Description)) return;
			gui.IconButton((s.Id ^ 0x74), new Rect(title.width + title.x + -12f + -12f + -26f + -24f, title.y + 2f, 22f, 22f), GrahamAdminIcon.Info, 13f, false, false, out flag3);
			gui.Tooltip(s.Description);
		}

		private void ToggleCollapse(GrahamVRAdminSection s)
		{
			// Rebuilt from native code (token 0x06001146, RVA 0x30712F4)
			CollapseChanged = true;
			s.Collapsed = !s.Collapsed;
		}

		private void Scrolling(Rect area, float contentHeight)
		{
			// Rebuilt from native code (token 0x06001147, RVA 0x3070A10)
			float num;
			var grahamVRAdminGui = gui;
			if (!grahamVRAdminGui.MouseInWindow) {
				num = contentHeight - area.height + 6f;
			} else if (!(grahamVRAdminGui.Mouse.x >= area.x)) {
				num = contentHeight - area.height + 6f;
			} else if (!(grahamVRAdminGui.Mouse.x < area.x + area.width)) {
				num = area.x + area.width;
			} else if (!(grahamVRAdminGui.Mouse.y >= area.y)) {
				num = grahamVRAdminGui.Mouse.y;
			} else if (!(grahamVRAdminGui.Mouse.y < area.y + area.height)) {
				num = grahamVRAdminGui.Mouse.y;
			} else if (!(!grahamVRAdminGui.BlockActive || !(grahamVRAdminGui.Mouse.x >= grahamVRAdminGui.BlockRect.x) || !(grahamVRAdminGui.Mouse.x < grahamVRAdminGui.BlockRect.x + grahamVRAdminGui.BlockRect.width) || !(grahamVRAdminGui.Mouse.y >= grahamVRAdminGui.BlockRect.y)) && grahamVRAdminGui.Mouse.y < grahamVRAdminGui.BlockRect.y + grahamVRAdminGui.BlockRect.height) {
				num = grahamVRAdminGui.Mouse.y;
			} else if (!((contentHeight - area.height + 6f < 0 ? 0 : contentHeight - area.height + 6f) > 0)) {
				num = grahamVRAdminGui.Mouse.y;
			} else if (grahamVRAdminGui.ScrollInput == 0) {
				num = grahamVRAdminGui.ScrollInput;
			} else if (grahamVRAdminGui.ScrollConsumed) {
				num = grahamVRAdminGui.ScrollInput;
			} else {
				scrollTarget = scrollTarget + grahamVRAdminGui.ScrollInput * -620f * grahamVRAdminGui.DeltaTime;
			}
			if ((contentHeight - area.height + 6f < 0 ? 0 : contentHeight - area.height + 6f) <= 0) {
				scroll = 0f;
				scrollTarget = 0f;
				return;
			}
			var flag = grahamVRAdminGui.Hoverable(GrahamVRAdminGui.Inset(new Rect(area.width + area.x + -5f, area.y + 2f, 5f, area.height + -4f), -6f, 0), 0x5C40111);
			if (!(!flag || !gui.MouseClicked)) {
				gui.ActiveId = 0x5C40111;
				var local2 = (area.height + -4f - (area.height * (area.height + -4f) / System.Math.Max(contentHeight, 1f) < 28f ? 28f : area.height * (area.height + -4f) / System.Math.Max(contentHeight, 1f))) * ((scroll / (contentHeight - area.height + 6f < 0 ? 0 : contentHeight - area.height + 6f)) < 0 ? 0 : ((scroll / (contentHeight - area.height + 6f < 0 ? 0 : contentHeight - area.height + 6f)) > 1f ? 1f : scroll / (contentHeight - area.height + 6f < 0 ? 0 : contentHeight - area.height + 6f)));
				var local3 = (area.height * (area.height + -4f) / System.Math.Max(contentHeight, 1f) < 28f ? 28f : area.height * (area.height + -4f) / System.Math.Max(contentHeight, 1f)) + (area.y + 2f + local2);
				scrollGrab = ((!(gui.Mouse.y <= local3) || !(gui.Mouse.y >= area.y + 2f + local2)) ? (area.height * (area.height + -4f) / System.Math.Max(contentHeight, 1f) < 28f ? 28f : area.height * (area.height + -4f) / System.Math.Max(contentHeight, 1f)) * 0.5f : gui.Mouse.y - (area.y + 2f + local2));
			}
			int num2;
			if (gui.ActiveId != 0x5C40111 || !gui.MouseDown) {
				num2 = 0;
			} else {
				if (gui.MouseValid) {
					var local4 = area.height + -4f - (area.height * (area.height + -4f) / System.Math.Max(contentHeight, 1f) < 28f ? 28f : area.height * (area.height + -4f) / System.Math.Max(contentHeight, 1f));
					var local5 = (contentHeight - area.height + 6f < 0 ? 0 : contentHeight - area.height + 6f) * (((gui.Mouse.y - scrollGrab - (area.y + 2f)) / local4) < 0 ? 0 : ((gui.Mouse.y - scrollGrab - (area.y + 2f)) / local4 > 1f ? 1f : (gui.Mouse.y - scrollGrab - (area.y + 2f)) / local4));
					scrollTarget = local5;
					scroll = local5;
				}
				num2 = 1;
			}
			var local6 = (scrollTarget < 0 ? 0 : (scrollTarget > (contentHeight - area.height + 6f < 0 ? 0 : contentHeight - area.height + 6f) ? (contentHeight - area.height + 6f < 0 ? 0 : contentHeight - area.height + 6f) : scrollTarget));
			scrollTarget = local6;
			float num3;
			if (!gui.AnimationsEnabled) {
				num3 = 1f;
			} else {
				num3 = 1f - Mathf.Exp(gui.DeltaTime * -16f);
			}
			scroll = scroll + (local6 - scroll) * (num3 < 0 ? 0 : (num3 > 1f ? 1f : num3));
			var num4 = gui.Anim(0x5C40111, ((((flag ? 1 : 0) | num2) & 1) != 0 ? 1f : 0), 14f);
			var grahamVRAdminDrawList = dl;
			var local7 = ((scroll / (contentHeight - area.height + 6f < 0 ? 0 : contentHeight - area.height + 6f)) < 0 ? 0 : ((scroll / (contentHeight - area.height + 6f < 0 ? 0 : contentHeight - area.height + 6f)) > 1f ? 1f : scroll / (contentHeight - area.height + 6f < 0 ? 0 : contentHeight - area.height + 6f)));
			Color32 color32;
			if ((num2 & (1L << 0)) == 0) {
				color32 = GrahamVRAdminGui.Mix(gui.cScrollGrab, gui.cScrollGrabHovered, num4);
			} else {
				color32 = gui.cAccent;
			}
			var local8 = area.height + -4f - (area.height * (area.height + -4f) / System.Math.Max(contentHeight, 1f) < 28f ? 28f : area.height * (area.height + -4f) / System.Math.Max(contentHeight, 1f));
			grahamVRAdminDrawList.RoundRect(new Rect(area.width + area.x + -5f + 5f - (num4 < 0 ? 3f : (num4 > 1f ? 1f : num4) + (num4 > 1f ? 1f : num4) + 3f), area.y + 2f + local8 * local7, (num4 < 0 ? 3f : (num4 > 1f ? 1f : num4) + (num4 > 1f ? 1f : num4) + 3f), (area.height * (area.height + -4f) / System.Math.Max(contentHeight, 1f) < 28f ? 28f : area.height * (area.height + -4f) / System.Math.Max(contentHeight, 1f))), (num4 < 0 ? 3f : (num4 > 1f ? 1f : num4) + (num4 > 1f ? 1f : num4) + 3f) * 0.5f, color32);
		}

		private void DrawHandle()
		{
			// Rebuilt from native code (token 0x06001148, RVA 0x306FEBC)
			bool flag = false;
			var flag2 = gui.DragArea(0xD4A6002, new Rect(Width * 0.5f + -95f, Height + 2f, 190f, 30f), out flag);
			DragStarted = flag | DragStarted;
			DragHeld = flag2 | DragHeld;
			var num = gui.Anim(0xD4A6002, ((flag2 | (gui.HotId == 0xD4A6002)) ? 1f : 0), 14f);
			var num2 = Width;
			var num3 = Height;
			var grahamVRAdminDrawList = dl;
			var color322 = GrahamVRAdminGui.Fade(gui.cShadow, 0.5f);
			grahamVRAdminDrawList.Shadow(new Rect(num2 * 0.5f - ((num < 0 ? 0 : (num > 1f ? 1f : num)) * 40f + 110f) * 0.5f, num3 + 14f + 2f, (num < 0 ? 0 : (num > 1f ? 1f : num)) * 40f + 110f, 7f), 3.5f, 5f, color322);
			var grahamVRAdminDrawList2 = dl;
			Color32 color32;
			if (!flag2) {
				color32 = GrahamVRAdminGui.Fade(gui.cWhite, (num < 0 ? 0 : (num > 1f ? 1f : num)) * 0.32000002f + 0.28f);
			} else {
				color32 = gui.cAccentBright;
			}
			grahamVRAdminDrawList2.RoundRect(new Rect(num2 * 0.5f - ((num < 0 ? 0 : (num > 1f ? 1f : num)) * 40f + 110f) * 0.5f, num3 + 14f, (num < 0 ? 0 : (num > 1f ? 1f : num)) * 40f + 110f, 7f), 3.5f, color32);
		}

		private void TogglePopup(int kind, Rect anchor)
		{
			// Rebuilt from native code (token 0x06001149, RVA 0x3070374)
			ref int grahamVRAdminWindow = ref popup;
			if (!(popup != kind)) {
				if (((popupAnchor.x == anchor.x && popupAnchor.y == anchor.y && popupAnchor.width == anchor.width && popupAnchor.height == anchor.height ? 0xFFFF : 0) & (1L << 0)) != 0) {
					grahamVRAdminWindow = ref popup;
					grahamVRAdminWindow = 0;
					return;
				}
			}
			popup = kind;
			popupAnchor = new Rect(anchor.x, anchor.y, anchor.width, anchor.height);
			gui.AnimSet(0x14D1CA74, 0);
			if (kind != 1) return;
			grahamVRAdminWindow = ref UnseenNotices;
			grahamVRAdminWindow = 0;
		}

		private void DrawPopup()
		{
			// Rebuilt from native code (token 0x0600114A, RVA 0x30700A0)
			popupRect = default(Rect);
			if (popup == PopupNone)
			{
				popupRectPrev = default(Rect);
				return;
			}
			float open = GrahamVRAdminGui.EaseOut(gui.Anim(PopupAnimId, 1f, 16f));
			switch (popup)
			{
				case PopupNotices:
					DrawNoticesPopup(open);
					break;
				case PopupCardMenu:
					DrawCardMenu(open);
					break;
				case PopupPills:
					DrawPillsPopup(open);
					break;
				case PopupKeyboard:
					DrawKeyboard(open);
					break;
			}
			if (gui.MouseClicked && popup != PopupNone && !popupRect.Contains(gui.Mouse) && !popupAnchor.Contains(gui.Mouse))
			{
				popup = PopupNone;
			}
			popupRectPrev = popup != PopupNone ? popupRect : default(Rect);
			dl.Alpha = 1f;
		}

		private Rect BeginPopupPanel(Rect r, float open)
		{
			// Rebuilt from native code (token 0x0600114B, RVA 0x3072140)
			popupRect = new Rect(r.x, r.y, r.width, r.height);
			dl.DisableClip();
			dl.Alpha = open;
			dl.Shadow(new Rect(r.x, r.y + (1f - open) * -8f + 8f, r.width, r.height), 12f, 18f, gui.cShadow);
			dl.RoundRect(new Rect(r.x, r.y + (1f - open) * -8f, r.width, r.height), 12f, gui.cPopupBg);
			dl.RoundRectBorder(new Rect(r.x, r.y + (1f - open) * -8f, r.width, r.height), 12f, 1f, gui.cBorder);
			return new Rect(r.x, r.y + (1f - open) * -8f, r.width, r.height);
		}

		private bool PopupRow(Rect row, string text, GrahamAdminIcon icon, int id, bool accent)
		{
			// Rebuilt from native code (token 0x0600114C, RVA 0x3072264)
			bool flag = false;
			bool flag2 = false;
			var flag3 = gui.ButtonBehavior(row, id, out flag2, out flag);
			var num2 = gui.Anim(id, (!flag2 ? 0 : 1f), 20f);
			if (!(!(num2 > 0.01f))) {
				dl.RoundRect(row, 7f, GrahamVRAdminGui.Fade(gui.cHeaderActive, num2));
			}
			Color32 color32;
			float num;
			if (icon == GrahamAdminIcon.None) {
				num = row.x + 10f;
			} else {
				var grahamVRAdminDrawList = dl;
				if (!accent) {
					color32 = GrahamVRAdminGui.Mix(gui.cIcon, gui.cText, num2);
				} else {
					color32 = gui.cAccentBright;
				}
				GrahamVRAdminIcons.Draw(grahamVRAdminDrawList, icon, new Vector2(row.x + 10f + 7f, row.y + row.height * 0.5f), 13f, color32);
				num = row.x + 10f + 22f;
			}
			Color32 cText;
			if (!accent) {
				cText = gui.cText;
			} else {
				cText = gui.cAccentBright;
			}
			dl.TextInRect(new Rect(num, row.y, row.width + row.x - num + -8f, row.height), text, cText, style.fontSize, 0);
			return flag3;
		}

		private void DrawNoticesPopup(float open)
		{
			// Rebuilt from native code (token 0x0600114D, RVA 0x3071318)
			int count = Notices.Count;
			Rect r = BeginPopupPanel(new Rect(popupAnchor.xMax - 330f, popupAnchor.yMax + 8f, 330f, count == 0 ? 96f : Math.Min(count, 7) * 34f + 48f + 8f), open);
			dl.Text(r.x + 16f, r.y + 28f, "Notifications", gui.cText, style.fontSize, 0.05f);
			if (Notices.Count >= 1 && PopupRow(new Rect(r.xMax - 70f, r.y + 10f, 58f, 26f), "Clear", GrahamAdminIcon.None, PopupSalt ^ 0x55, true))
			{
				Notices.Clear();
			}
			dl.Rect(r.x + 12f, r.y + 44f, r.xMax - 12f, r.y + 45f, gui.cSeparator);
			if (count == 0)
			{
				dl.TextInRect(new Rect(r.x, r.y + 50f, r.width, 36f), "Nothing yet.", gui.cTextDim, style.smallFontSize, 0.5f);
				return;
			}
			float innerX = r.x + 8f;
			float innerWidth = r.width - 16f;
			float y = r.y + 50f;
			for (int i = 0; i < Math.Min(count, 7); i++)
			{
				var notice = Notices[Notices.Count - 1 - i];
				dl.Circle(new Vector2(innerX + 10f, y + 16f), 3f, i == 0 ? gui.cAccent : gui.cTextMuted);
				scratch.Clear();
				float age = Mathf.Max(0f, gui.Time - notice.Time);
				float value;
				char unit;
				if (age < 60f)
				{
					value = age;
					unit = 's';
				}
				else if (age < 3600f)
				{
					value = age / 60f;
					unit = 'm';
				}
				else
				{
					value = age / 3600f;
					unit = 'h';
				}
				scratch.Append(Mathf.FloorToInt(value)).Append(unit);
				float ageWidth = dl.Measure(scratch.Chars, 0, scratch.Length, style.smallFontSize);
				dl.TextInRect(new Rect(innerX + 22f, y, innerWidth - 30f - (ageWidth + 4f), 32f), notice.Text, gui.cText, style.smallFontSize + 0.5f, 0f);
				dl.TextInRect(new Rect(innerX + innerWidth - (ageWidth + 4f) - 4f, y, ageWidth + 4f, 32f), scratch.Chars, 0, scratch.Length, gui.cTextMuted, style.smallFontSize, 1f);
				y += 34f;
			}
		}

		private void DrawCardMenu(float open)
		{
			// Rebuilt from native code (token 0x0600114E, RVA 0x30718B0)
			var grahamVRAdminSection = menuSection;
			if (grahamVRAdminSection != null) {
				var rect = BeginPopupPanel(new Rect((popupAnchor.width + popupAnchor.x + -220f < style.sidebarWidth + 10f + 14f ? style.sidebarWidth + 10f + 14f : popupAnchor.width + popupAnchor.x + -220f), popupAnchor.height + popupAnchor.y + 6f, 220f, 108f), open);
				var contains = Favorites.Contains(grahamVRAdminSection.Key);
				if (PopupRow(new Rect(rect.x + 6f, rect.y + 6f, rect.width + -12f, 32f), (contains ? "Remove from favorites" : "Add to favorites"), GrahamAdminIcon.Star, 0xF00D001, contains)) {
					if (!contains) {
						Favorites.Add(grahamVRAdminSection.Key);
					} else {
						Favorites.Remove(grahamVRAdminSection.Key);
					}
					popup = 0;
					FavoritesChanged = true;
				}
				if (PopupRow(new Rect(rect.x + 6f, rect.y + 6f + 32f, rect.width + -12f, 32f), (!grahamVRAdminSection.Collapsed ? "Collapse" : "Expand"), GrahamAdminIcon.ChevronDown, 0xF00D001 + 1, false)) {
					popup = 0;
					CollapseChanged = true;
					grahamVRAdminSection.Collapsed = !grahamVRAdminSection.Collapsed;
				}
				if (!PopupRow(new Rect(rect.x + 6f, rect.y + 6f + 32f + 32f, rect.width + -12f, 32f), "Collapse the others", GrahamAdminIcon.Grid, 0xF00D001 + 2, false)) return;
				for (int local = 0; local < display.Count; local++) {
					display[local].Collapsed = display[local] != grahamVRAdminSection;
				}
				CollapseChanged = true;
			}
			popup = 0;
		}

		private void DrawPillsPopup(float open)
		{
			// Rebuilt from native code (token 0x0600114F, RVA 0x3071BD8)
			var num = pillFits;
			var count = pillSections.Count;
			if (count - num <= 0) {
				popup = 0;
				return;
			}
			var rect = BeginPopupPanel(new Rect((popupAnchor.x < Width + -14f + -230f ? popupAnchor.x : Width + -14f + -230f), popupAnchor.height + popupAnchor.y + 6f, 230f, (float)(count - num) * 32f + 12f), open);
			var local = 0;
			do {
				if (PopupRow(new Rect(rect.x + 6f, rect.y + 6f + (float)local * 32f, rect.width + -12f, 32f), pillSections[num + local].Name, GrahamAdminIcon.None, (num + local + 100 ^ 0xF00D000), (num + local == filter))) {
					if (!(num + local == filter)) {
						filter = num + local;
						scroll = 0f; scrollTarget = 0f;
					}
					popup = 0;
				}
				local++;
			} while (num - count + local != 0);
		}

		private void DrawKeyboard(float open)
		{
			// Rebuilt from native code (token 0x06001150, RVA 0x3071D70)
			float num;
			float num2;
			float num3;
			int num4;
			int num5;
			var rect = BeginPopupPanel(new Rect(popupAnchor.x, popupAnchor.height + popupAnchor.y + 8f, 409f, 214f), open);
			var fontSize = style.fontSize;
			var local = 0;
			var local2 = 0;
			while (local2 < GrahamVRAdminWindow.KeyRows.Length) {
				var text = GrahamVRAdminWindow.KeyRows[(int)local2];
				if (text.Length < 1) {
					num = (local2 == 2 ? 17f : (local2 == 3 ? 34f : 0));
					num2 = rect.y + 12f + (float)local2 * 39f;
					num3 = rect.x + 12f + (local2 == 2 ? 17f : (local2 == 3 ? 34f : 0));
					num4 = local;
					num5 = local2;
				} else {
					var num6 = rect.y + 12f + (float)local2 * 39f;
					var num7 = rect.x + 12f + (local2 == 2 ? 17f : (local2 == 3 ? 34f : 0));
					var local3 = 0;
					var local4 = local;
					var local5 = local2;
					while (true) {
						var array = oneChar;
						oneChar[0] = text[local3];
						if (Key(new Rect(num7, num6, 34f, 34f), (local4 + local3 ^ 0xDEC0CE1 + 0xFF), array, null, fontSize, false)) {
							Type(text[local3]);
						}
						if (local3 + 1 < text.Length) {
							num7 = num7 + 39f;
							local3++;
							continue;
						}
						break;
					}
					num2 = num6;
					num3 = num7 + 39f;
					num4 = local4;
					num5 = local5;
				}
				if (num5 == 2) {
					if (!(!Key(new Rect(num3, num2, 51f, 34f), 0xDEC0CE1, null, "<", fontSize, false) || searchLength < 1)) {
						searchLength = searchLength - 1;
						SearchChanged();
					}
				}
				local = num4 + 64;
				local2 = num5 + 1;
			}
			if (!(!Key(new Rect(rect.x + 12f, rect.y + 12f + 156f, 74.8f, 34f), 0xDEC0CE1 + 1, null, "Clear", fontSize + -1f, false) || searchLength < 1)) {
				searchLength = 0;
				SearchChanged();
			}
			if (Key(new Rect(rect.x + 12f + 74.8f + 5f, rect.y + 12f + 156f, 218.6f, 34f), 0xDEC0CE1 + 2, null, "space", fontSize + -1f, false)) {
				Type(' ');
			}
			if (!Key(new Rect(rect.x + 12f + 74.8f + 5f + 218.6f + 5f, rect.y + 12f + 156f, 81.600006f, 34f), 0xDEC0CE1 + 3, null, "Done", fontSize + -1f, true)) return;
			popup = 0;
		}

		private bool Key(Rect r, int id, char[] glyph, string label, float size, bool accent = false)
		{
			// Rebuilt from native code (token 0x06001151, RVA 0x30724A0)
			bool flag = false;
			bool flag2 = false;
			var flag3 = gui.ButtonBehavior(r, id, out flag2, out flag);
			var num = gui.Anim(id, (!flag2 ? 0 : 1f), 20f);
			var num2 = gui.Anim((id ^ 0x55AA0000), (!flag ? 0 : 1f), 28f);
			var rect = GrahamVRAdminGui.Scale(r, num2 * -0.06f + 1f);
			var grahamVRAdminDrawList = dl;
			if (!accent) {
				grahamVRAdminDrawList.RoundRect(rect, 8f, GrahamVRAdminGui.Mix(GrahamVRAdminGui.Mix(gui.cFrame, gui.cFrameHovered, num), gui.cButtonActive, num2));
				dl.RoundRectBorder(rect, 8f, 1f, GrahamVRAdminGui.Mix(gui.cFieldBorder, gui.cBorder, num));
				if (glyph != null) {
					dl.TextInRect(rect, glyph, 0, 1, gui.cText, size, 0.5f, 0.02f);
					return flag3;
				}
			} else {
				grahamVRAdminDrawList.RoundRect(rect, 8f, gui.cAccentDark, gui.cAccent);
				if (glyph != null) {
					dl.TextInRect(rect, glyph, 0, 1, gui.cText, size, 0.5f, 0.02f);
					return flag3;
				}
			}
			Color32 cText;
			if (label != "<") {
				if (!accent) {
					cText = gui.cText;
					dl.TextInRect(rect, label, cText, size, 0.5f, (accent ? 0.04f : 0));
					return flag3;
				}
				cText = gui.cWhite;
				dl.TextInRect(rect, label, cText, size, 0.5f, (accent ? 0.04f : 0));
				return flag3;
			}
			GrahamVRAdminIcons.Chevron(dl, new Vector2(rect.x + rect.width * 0.5f + -2f, rect.y + rect.height * 0.5f + 0), 7f, 1.6f, gui.cText, 3.1415927f);
			dl.Capsule(new Vector2(rect.x + rect.width * 0.5f + -3f, rect.y + rect.height * 0.5f + 0), new Vector2(rect.x + rect.width * 0.5f + 8f, rect.y + rect.height * 0.5f + 0), 1.6f, gui.cText);
			return flag3;
		}

		public void DrawCursor(Vector2 tip, float press, float ripple, float alpha)
		{
			// Rebuilt from native code (token 0x06001152, RVA 0x3072874)
			if (alpha <= 0.01f)
			{
				return;
			}
			dl.DisableClip();
			float scale = (1f - press * 0.12f) * 1.05f;
			for (int i = 0; i < Arrow.Length; i++)
			{
				cursorPoints[i] = tip + Arrow[i] * scale;
			}
			Offset(cursorPoints, cursorOutline, 1.35f);
			if (ripple >= 0f && ripple < 1f)
			{
				float ease = GrahamVRAdminGui.EaseOut(ripple);
				dl.Ring(tip, ease * 16f + 4f, 1.6f, GrahamVRAdminGui.Fade(gui.cAccentBright, (1f - ease) * alpha));
			}
			Color32 outline = GrahamVRAdminGui.Fade(new Color32(0, 0, 0, 230), alpha);
			Color32 fill = GrahamVRAdminGui.Fade(GrahamVRAdminGui.Mix(gui.cWhite, gui.cAccentBright, press * 0.6f), alpha);
			DrawArrow(cursorOutline, outline);
			DrawArrow(cursorPoints, fill);
		}

		private void DrawArrow(Vector2[] p, Color32 color)
		{
			// Rebuilt from native code (token 0x06001153, RVA 0x3072E48)
			dl.TriangleAA(p[0], p[1], p[2], color, true, true, false);
			dl.TriangleAA(p[0], p[2], p[5], color, false, false, false);
			dl.TriangleAA(p[0], p[5], p[6], color, false, true, true);
			dl.TriangleAA(p[2], p[3], p[4], color, true, true, false);
			dl.TriangleAA(p[2], p[4], p[5], color, false, true, false);
		}

		private static void Offset(Vector2[] src, Vector2[] dst, float amount)
		{
			// Rebuilt from native code (token 0x06001154, RVA 0x3072AE8)
			int n = src.Length;
			if (n < 1)
			{
				return;
			}
			float area = 0f;
			for (int i = 0; i < n; i++)
			{
				Vector2 a = src[i];
				Vector2 b = src[i == n - 1 ? 0 : i + 1];
				area += a.x * b.y - a.y * b.x;
			}
			float sign = area > 0f ? -1f : 1f;
			for (int i = 0; i < n; i++)
			{
				Vector2 previous = src[(n - 1 + i) % n];
				Vector2 current = src[i];
				Vector2 next = src[i + 1 == n ? 0 : i + 1];
				Vector2 d0 = (current - previous).normalized;
				Vector2 d1 = (next - current).normalized;
				var n0 = new Vector2(sign * d0.y, -(d0.x * sign));
				var n1 = new Vector2(sign * d1.y, -(sign * d1.x));
				Vector2 miter = (n0 + n1).normalized;
				dst[i] = current + miter * (amount / Math.Max(Vector2.Dot(n0, miter), 0.35f));
			}
		}

		public GrahamVRAdminWindow()
		{
			// Rebuilt from native code (token 0x06001155, RVA 0x3072FCC)
			Title = "Tubby VR";
			Version = "v. 2.0.0";
			Nickname = "Player";
			AvatarColor = new Color(0.42352942f, 0.36078432f, 1f, 1f);
			Tabs = new List<GrahamAdminTabInfo>();
			Favorites = new HashSet<string>();
			Notices = new List<GrahamAdminNotice>();
			ParticleCount = 40;
			Height = 600f;
			BackgroundOpacity = 1f; Width = 920f;
			display = new List<GrahamVRAdminSection>();
			pillSections = new List<GrahamVRAdminSection>();
			searchChars = new char[32];
			oneChar = new char[1];
			scratch = new GrahamVRAdminText(0x80);
			cursorPoints = new Vector2[7];
			cursorOutline = new Vector2[7];
			navY = new float[0];
			dividerY = new float[0];
			searchText = string.Empty;
			filter = -1;
			lastTab = -1; lastFilter = -2;
		}

		static GrahamVRAdminWindow()
		{
			// Rebuilt from native code (token 0x06001156, RVA 0x3073358)
			GrahamVRAdminWindow.KeyRows = new string[] { "1234567890", "qwertyuiop", "asdfghjkl", "zxcvbnm-" };
			var vector2Array = new Vector2[7];
			vector2Array[0] = default;
			vector2Array[1].x = 0f;
			vector2Array[1].y = 17f;
			vector2Array[2].x = 4.1f;
			vector2Array[2].y = 13.3f;
			vector2Array[3].x = 6.9f;
			vector2Array[3].y = 19.6f;
			vector2Array[4].x = 9.3f;
			vector2Array[4].y = 18.5f;
			vector2Array[5].x = 6.5f;
			vector2Array[5].y = 12.4f;
			vector2Array[6].x = 12.2f;
			vector2Array[6].y = 12.4f;
			GrahamVRAdminWindow.Arrow = vector2Array;
		}
	}
}
