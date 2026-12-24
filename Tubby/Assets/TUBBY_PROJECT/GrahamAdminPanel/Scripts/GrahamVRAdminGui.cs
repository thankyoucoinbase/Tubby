using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR.Admin
{
	public sealed class GrahamVRAdminGui
	{
		private struct AnimSlot
		{
			public float value;

			public int frame;
		}

		private struct Region
		{
			public Rect prevClip;

			public bool prevClipOn;

			public float startY;
		}

		private struct ChildFrame
		{
			public int id;

			public Rect rect;

			public Rect prevClip;

			public bool prevClipOn;

			public float contentX;

			public float contentWidth;

			public float cursorY;

			public float indentX;

			public float prevX;

			public float prevY;

			public float prevW;

			public float prevH;

			public float startY;

			public float padY;

			public float scroll;

			public bool lastRowControl;
		}

		internal struct StateMark
		{
			public int idDepth;

			public int childDepth;

			public int disabledCount;

			public int disabledDepth;

			public float indentX;
		}

		private const int MaxPopupRows = 8;

		private const float ScrollSpeed = 520f;

		private const int OnSalt = 1374772973;

		private const int PressSalt = 731459039;

		private const int ValueSalt = 1779033703;

		private const int OpenSalt = 1013904242;

		public readonly GrahamVRAdminText Fmt;

		private readonly GrahamVRAdminText labelBuf;

		private readonly GrahamVRAdminText valueBuf;

		private readonly int[] idStack;

		private readonly bool[] disabledStack;

		private readonly ChildFrame[] children;

		private readonly Dictionary<int, float> scrolls;

		private readonly Dictionary<int, float> scrollTargets;

		private readonly Dictionary<int, bool> openStates;

		private readonly Dictionary<int, AnimSlot> anims;

		private readonly List<int> staleAnims;

		internal GrahamVRAdminDrawList DL;

		internal GrahamVRAdminStyle Style;

		internal Vector2 Mouse;

		internal bool MouseValid;

		internal bool MouseInWindow;

		internal bool MouseDown;

		internal bool MouseClicked;

		internal float ScrollInput;

		internal int Nudge;

		internal float Time;

		internal float DeltaTime;

		internal bool AnimationsEnabled;

		internal Rect BlockRect;

		internal bool BlockActive;

		internal bool Overlay;

		internal float BaseAlpha;

		internal int Frame;

		internal Color32 cText;

		internal Color32 cTextDim;

		internal Color32 cTextMuted;

		internal Color32 cFrame;

		internal Color32 cFrameHovered;

		internal Color32 cFrameActive;

		internal Color32 cFieldBorder;

		internal Color32 cButton;

		internal Color32 cButtonHovered;

		internal Color32 cButtonActive;

		internal Color32 cHeader;

		internal Color32 cHeaderHovered;

		internal Color32 cHeaderActive;

		internal Color32 cAccent;

		internal Color32 cAccentBright;

		internal Color32 cAccentDark;

		internal Color32 cTrack;

		internal Color32 cKnob;

		internal Color32 cIcon;

		internal Color32 cSeparator;

		internal Color32 cBorder;

		internal Color32 cScrollBg;

		internal Color32 cScrollGrab;

		internal Color32 cScrollGrabHovered;

		internal Color32 cPlot;

		internal Color32 cPopupBg;

		internal Color32 cChildBg;

		internal Color32 cGood;

		internal Color32 cWarning;

		internal Color32 cError;

		internal Color32 cShadow;

		internal Color32 cCardBg;

		internal Color32 cCardBorder;

		internal Color32 cWindowBg;

		internal Color32 cSidebarBg;

		internal Color32 cWhite;

		private int idDepth;

		private int disabledDepth;

		private int disabledCount;

		private int childDepth;

		private Rect windowRect;

		private float contentX;

		private float contentWidth;

		private float cursorY;

		private float indentX;

		private float prevX;

		private float prevY;

		private float prevW;

		private float prevH;

		private bool sameLine;

		private float sameLineSpacing;

		private bool lastRowControl;

		private bool scrollConsumed;

		private float scrollGrabOffset;

		private Region region;

		private int popupId;

		private bool popupSeen;

		private string[] popupOptions;

		private int popupCount;

		private int popupSelected;

		private Rect popupAnchor;

		private Rect popupRect;

		private Rect popupRectPrev;

		private float popupScroll;

		private int popupResultId;

		private int popupResult;

		private int confirmId;

		private float confirmUntil;

		private string tooltip;

		private Vector2 tooltipAt;

		public int HotId { get; private set; }

		public int ActiveId { get; internal set; }

		public Rect LastItemRect { get; private set; }

		public bool LastItemHovered { get; private set; }

		public bool AnyPopupOpen
		{
			get
			{
				// Rebuilt from native code (token 0x06000FBC, RVA 0x303CB8C)
				return popupId != 0;
			}
		}

		public GrahamVRAdminDrawList Draw
		{
			get
			{
				// Rebuilt from native code (token 0x06000FBD, RVA 0x303CB9C)
				return DL;
			}
		}

		public GrahamVRAdminStyle CurrentStyle
		{
			get
			{
				// Rebuilt from native code (token 0x06000FBE, RVA 0x303CBA4)
				return Style;
			}
		}

		public float FontSize
		{
			get
			{
				// Rebuilt from native code (token 0x06000FBF, RVA 0x303CBAC)
				return Style.fontSize;
			}
		}

		public float SmallFontSize
		{
			get
			{
				// Rebuilt from native code (token 0x06000FC0, RVA 0x303CBC4)
				return Style.smallFontSize;
			}
		}

		public float FrameHeight
		{
			get
			{
				// Rebuilt from native code (token 0x06000FC1, RVA 0x303CBDC)
				return Style.controlHeight;
			}
		}

		public float RowHeight
		{
			get
			{
				// Rebuilt from native code (token 0x06000FC2, RVA 0x303CBF4)
				return Style.rowHeight;
			}
		}

		public float TextLineHeight
		{
			get
			{
				// Rebuilt from native code (token 0x06000FC3, RVA 0x303CC0C)
				return Style.fontSize + 7f;
			}
		}

		public float FullWidth
		{
			get
			{
				// Rebuilt from native code (token 0x06000FC4, RVA 0x303CC2C)
				return contentWidth - indentX;
			}
		}

		public float ItemWidth
		{
			get
			{
				// Rebuilt from native code (token 0x06000FC5, RVA 0x303CC3C)
				return Mathf.Floor((contentWidth - indentX) * Style.itemWidthFraction);
			}
		}

		public float Available
		{
			get
			{
				// Rebuilt from native code (token 0x06000FC6, RVA 0x303CC68)
				return contentX + contentWidth - this.NextX;
			}
		}

		internal float CursorY
		{
			get
			{
				// Rebuilt from native code (token 0x06000FC7, RVA 0x303CCDC)
				return cursorY;
			}
		}

		internal bool ScrollConsumed
		{
			get
			{
				// Rebuilt from native code (token 0x06000FC8, RVA 0x303CCE4)
				return scrollConsumed;
			}
		}

		private float NextX
		{
			get
			{
				// Rebuilt from native code (token 0x06000FC9, RVA 0x303CC90)
				if (!sameLine) {
					return contentX + indentX;
				}
				float num;
				if (sameLineSpacing >= 0) {
					num = sameLineSpacing;
				} else {
					num = Style.itemSpacing.x;
				}
				return prevX + prevW + num;
			}
		}

		internal void BeginFrame(Rect window, float time, float deltaTime)
		{
			// Rebuilt from native code (token 0x06000FCA, RVA 0x303CCEC)
			windowRect.x = window.x;
			windowRect.y = window.y;
			windowRect.width = window.width;
			Frame = Frame + 1;
			windowRect.height = window.height;
			Time = time;
			DeltaTime = deltaTime;
			HotId = 0;
			if (!MouseDown) {
				ActiveId = 0;
			}
			idDepth = 1;
			scrollConsumed = false;
			idStack[0] = 0x2D5A17;
			disabledDepth = 0;
			disabledCount = 0;
			childDepth = 0;
			popupSeen = false;
			tooltip = null;
			Overlay = false;
			BaseAlpha = 1f;
			DL.Alpha = 1f;
			CacheColors();
			if ((ulong)((int)(((uint)(0x1B4E818 + Frame * 0x962FC963) >> 2) | ((uint)(0x1B4E818 + Frame * 0x962FC963) << 30))) <= (ulong)0xDA740C) {
				PruneAnims();
			}
		}

		internal void EndFrame()
		{
			// Rebuilt from native code (token 0x06000FCB, RVA 0x303D3B0)
			if (popupId != 0 && !popupSeen)
			{
				popupId = 0;
			}
			bool overlay = Overlay;
			Overlay = true;
			DrawPopup();
			DrawTooltip();
			Overlay = overlay;
			popupRectPrev = popupId != 0 ? popupRect : default(Rect);
		}

		internal void SetLayout(float x, float y, float width)
		{
			// Rebuilt from native code (token 0x06000FCC, RVA 0x303DD9C)
			contentX = x;
			cursorY = y;
			contentWidth = width;
			indentX = 0f;
			sameLine = false;
			lastRowControl = false;
			prevX = x;
			prevY = y;
			prevW = 0f; prevH = 0f;
		}

		internal void BeginRegion(Rect area, Rect clipRect)
		{
			// Rebuilt from native code (token 0x06000FCD, RVA 0x303DDC8)
			region = new Region { startY = area.y, prevClip = DL.ClipRect, prevClipOn = DL.Clipping };
			DL.clip = new Rect(clipRect.x, clipRect.y, clipRect.width, clipRect.height);
			DL.clipOn = true;
			contentX = area.x;
			cursorY = area.y;
			contentWidth = area.width;
			indentX = 0f;
			sameLine = false;
			lastRowControl = false;
			prevX = area.x;
			prevY = area.y;
			prevW = 0f; prevH = 0f;
		}

		internal float EndRegion()
		{
			// Rebuilt from native code (token 0x06000FCE, RVA 0x303DE2C)
			DL.clip = region.prevClip;
			DL.clipOn = region.prevClipOn;
			return (cursorY - region.startY - Style.itemSpacing.y < 0 ? 0 : cursorY - region.startY - Style.itemSpacing.y);
		}

		internal void ClosePopup()
		{
			// Rebuilt from native code (token 0x06000FCF, RVA 0x303DE80)
			popupId = 0;
		}

		internal StateMark Mark()
		{
			// Rebuilt from native code (token 0x06000FD0, RVA 0x303DE88)
			return new StateMark
			{
				idDepth = idDepth,
				childDepth = childDepth,
				disabledCount = disabledCount,
				disabledDepth = disabledDepth,
				indentX = indentX
			};
		}

		internal void Restore(StateMark mark)
		{
			// Rebuilt from native code (token 0x06000FD1, RVA 0x303DEA8)
			while (childDepth > mark.childDepth) {
				EndChild();
			}
			idDepth = mark.idDepth;
			disabledCount = mark.disabledCount;
			var disabledDepth2 = mark.disabledDepth;
			disabledDepth = disabledDepth2;
			DL.Alpha = (disabledDepth2 > 0 ? 0.4f : 1f) * BaseAlpha;
			sameLine = false;
			indentX = mark.indentX;
		}

		internal float Anim(int id, float target, float rate)
		{
			// Rebuilt from native code (token 0x06000FD2, RVA 0x303E478)
			if (!anims.TryGetValue(id, out var slot) || !AnimationsEnabled)
			{
				slot.value = target;
			}
			else if (slot.frame != Frame)
			{
				slot.value = Mathf.Lerp(slot.value, target, 1f - Mathf.Exp(-rate * DeltaTime));
				if (Mathf.Abs(slot.value - target) < 0.0015f)
				{
					slot.value = target;
				}
			}
			slot.frame = Frame;
			anims[id] = slot;
			return slot.value;
		}

		internal void AnimSet(int id, float value)
		{
			// Rebuilt from native code (token 0x06000FD3, RVA 0x303E5A8)
			anims[id] = new AnimSlot { value = value, frame = Frame - 1 };
		}

		private void PruneAnims()
		{
			// Rebuilt from native code (token 0x06000FD4, RVA 0x303D134)
			staleAnims.Clear();
			foreach (var pair in anims)
			{
				if (Frame - pair.Value.frame > 300)
				{
					staleAnims.Add(pair.Key);
				}
			}
			for (int i = 0; i < staleAnims.Count; i++)
			{
				anims.Remove(staleAnims[i]);
			}
		}

		internal static float EaseOut(float t)
		{
			// Rebuilt from native code (token 0x06000FD5, RVA 0x303E61C)
			return 1f - (t < 0 ? 1f : 1f - (t > 1f ? 1f : t)) * ((t < 0 ? 1f : 1f - (t > 1f ? 1f : t)) * (t < 0 ? 1f : 1f - (t > 1f ? 1f : t)));
		}

		internal static Color32 Mix(Color32 a, Color32 b, float t)
		{
			// Rebuilt from native code (token 0x06000FD6, RVA 0x303E644)
			return Color32.Lerp(a, b, t);
		}

		internal static Color32 Fade(Color32 c, float alpha)
		{
			// Rebuilt from native code (token 0x06000FD7, RVA 0x303E730)
			c.a = (byte)Mathf.Clamp(c.a * alpha, 0f, 255f);
			return c;
		}

		public Color32 Vertex(Color color)
		{
			// Rebuilt from native code (token 0x06000FD8, RVA 0x303E7C8)
			return GrahamVRAdminDrawList.ToVertex(color);
		}

		public int GetId(string label)
		{
			// Rebuilt from native code (token 0x06000FD9, RVA 0x303E844)
			int num;
			char c;
			var local = idStack[(int)(idDepth - 1)] ^ 0x811C9DC5;
			if (label == null) {
				num = (int)local;
			} else {
				var num2 = label.IndexOf("###", System.StringComparison.Ordinal);
				if (System.Math.Max(num2, 0) >= label.Length) {
					num = (int)local;
				} else {
					var maxResult = System.Math.Max(num2, 0);
					var local2 = local;
					while (true) {
						c = label[maxResult];
						if (maxResult + 1 < label.Length) {
							maxResult = maxResult + 1;
							local2 = (local2 ^ (c & 0xFFFF)) * 0x1000193;
							continue;
						}
						break;
					}
					num = (int)((local2 ^ (c & 0xFFFF)) * 0x1000193);
				}
			}
			return ((ulong)num > (ulong)(1) ? num : 1);
		}

		public void PushId(int id)
		{
			// Rebuilt from native code (token 0x06000FDA, RVA 0x303E92C)
			if (idDepth >= idStack.Length) return;
			var num = idStack[(int)(idDepth - 1)];
			var num2 = idDepth;
			idDepth = idDepth + 1;
			idStack[num2] = (int)((ulong)(num * 0x1000193 ^ id * 0x9E3779B1) > (ulong)(1) ? (num * 0x1000193 ^ id * 0x9E3779B1) : 1);
		}

		public void PushId(string id)
		{
			// Rebuilt from native code (token 0x06000FDB, RVA 0x303E9A8)
			PushId(GetId(id));
		}

		public void PopId()
		{
			// Rebuilt from native code (token 0x06000FDC, RVA 0x303E9C4)
			if (idDepth < 2) return;
			idDepth = idDepth - 1;
		}

		public void SameLine(float spacing = -1f)
		{
			// Rebuilt from native code (token 0x06000FDD, RVA 0x303E9DC)
			sameLineSpacing = spacing;
			sameLine = true;
		}

		public void Spacing()
		{
			// Rebuilt from native code (token 0x06000FDE, RVA 0x303E9EC)
			ItemRect(0, Style.itemSpacing.y, false);
		}

		public void Dummy(float width, float height)
		{
			// Rebuilt from native code (token 0x06000FDF, RVA 0x303EB68)
			ItemRect(width, height, false);
		}

		public void Indent()
		{
			// Rebuilt from native code (token 0x06000FE0, RVA 0x303EB70)
			indentX = indentX + Style.indent;
		}

		public void Unindent()
		{
			// Rebuilt from native code (token 0x06000FE1, RVA 0x303EB94)
			indentX = (indentX - Style.indent < 0 ? 0 : indentX - Style.indent);
		}

		public float SplitWidth(int parts)
		{
			// Rebuilt from native code (token 0x06000FE2, RVA 0x303EBC4)
			return Mathf.Floor((contentX + contentWidth - this.NextX - Style.itemSpacing.x * (float)((parts > 1 ? parts : 1) - 1)) / (float)(parts > 1 ? parts : 1));
		}

		public void BeginDisabled(bool disabled = true)
		{
			// Rebuilt from native code (token 0x06000FE3, RVA 0x303EC30)
			int num;
			if (disabledCount >= disabledStack.Length) {
				num = disabledCount;
			} else {
				var num2 = disabledCount;
				disabledStack[disabledCount] = disabled;
				num = num2;
			}
			disabledCount = num + 1;
			if (disabled) {
				disabledDepth = disabledDepth + 1;
			}
			DL.Alpha = BaseAlpha * (disabledDepth > 0 ? 0.4f : 1f);
		}

		public void EndDisabled()
		{
			// Rebuilt from native code (token 0x06000FE4, RVA 0x303ECB4)
			if (disabledCount < 1) return;
			var num = disabledCount;
			var local = disabledCount - 1;
			disabledCount = local;
			if (!(num > disabledStack.Length || !disabledStack[(uint)local])) {
				disabledDepth = disabledDepth - 1;
			}
			DL.Alpha = BaseAlpha * (disabledDepth > 0 ? 0.4f : 1f);
		}

		public void Tooltip(string text)
		{
			// Rebuilt from native code (token 0x06000FE5, RVA 0x303ED38)

		}

		public void Text(string text)
		{
			// Rebuilt from native code (token 0x06000FE6, RVA 0x303ED3C)
			TextImpl(Load(text), cText, Style.fontSize);
		}

		public void Text(string text, Color color)
		{
			// Rebuilt from native code (token 0x06000FE7, RVA 0x303EEB8)
			TextImpl(Load(text), Vertex(color), Style.fontSize);
		}

		public void Text(GrahamVRAdminText text)
		{
			// Rebuilt from native code (token 0x06000FE8, RVA 0x303EF28)
			TextImpl(text, cText, Style.fontSize);
		}

		public void Text(GrahamVRAdminText text, Color color)
		{
			// Rebuilt from native code (token 0x06000FE9, RVA 0x303EF44)
			TextImpl(text, Vertex(color), Style.fontSize);
		}

		public void TextDim(string text)
		{
			// Rebuilt from native code (token 0x06000FEA, RVA 0x303EF80)
			TextImpl(Load(text), cTextDim, Style.smallFontSize);
		}

		public void TextDim(GrahamVRAdminText text)
		{
			// Rebuilt from native code (token 0x06000FEB, RVA 0x303EFB0)
			TextImpl(text, cTextDim, Style.smallFontSize);
		}

		public void TextWrapped(string text, Color color)
		{
			// Rebuilt from native code (token 0x06000FEC, RVA 0x303EFCC)
			WrappedImpl(text, Vertex(color));
		}

		public void TextWrapped(string text)
		{
			// Rebuilt from native code (token 0x06000FED, RVA 0x303F208)
			WrappedImpl(text, cTextDim);
		}

		public void Value(string label, GrahamVRAdminText value)
		{
			// Rebuilt from native code (token 0x06000FEE, RVA 0x303F210)
			ValueImpl(label, value, cText);
		}

		public void Value(string label, GrahamVRAdminText value, Color color)
		{
			// Rebuilt from native code (token 0x06000FEF, RVA 0x303F374)
			ValueImpl(label, value, Vertex(color));
		}

		public void Value(string label, string value)
		{
			// Rebuilt from native code (token 0x06000FF0, RVA 0x303F3AC)
			valueBuf.Clear().Append(value);
			ValueImpl(label, valueBuf, cText);
		}

		public void Value(string label, string value, Color color)
		{
			// Rebuilt from native code (token 0x06000FF1, RVA 0x303F400)
			valueBuf.Clear().Append(value);
			ValueImpl(label, valueBuf, Vertex(color));
		}

		public void Value(string label, float value, int decimals, string suffix = null)
		{
			// Rebuilt from native code (token 0x06000FF2, RVA 0x303F490)
			valueBuf.Clear().Append(value, decimals).Append(suffix);
			ValueImpl(label, valueBuf, cText);
		}

		public void Value(string label, int value, string suffix = null)
		{
			// Rebuilt from native code (token 0x06000FF3, RVA 0x303F510)
			valueBuf.Clear().Append(value).Append(suffix);
			ValueImpl(label, valueBuf, cText);
		}

		public void Value(string label, long value, string suffix = null)
		{
			// Rebuilt from native code (token 0x06000FF4, RVA 0x303F580)
			valueBuf.Clear().Append(value).Append(suffix);
			ValueImpl(label, valueBuf, cText);
		}

		public void Value(string label, bool value)
		{
			// Rebuilt from native code (token 0x06000FF5, RVA 0x303F5F0)
			valueBuf.Clear().Append(value ? "Yes" : "No");
			ValueImpl(label, valueBuf, value ? cGood : cTextDim);
		}

		public void Value(string label, Vector3 value, int decimals = 2)
		{
			// Rebuilt from native code (token 0x06000FF6, RVA 0x303F69C)
			var grahamVRAdminText = valueBuf.Clear().Append(value.x, decimals).Append("  ").Append(value.y, decimals).Append("  ").Append(value.z, decimals);
			ValueImpl(label, valueBuf, cText);
		}

		public void Separator()
		{
			// Rebuilt from native code (token 0x06000FF7, RVA 0x303F788)
			var rect = ItemRect(contentWidth - indentX, Style.itemSpacing.y + 1f, false);
			if (!IsVisible(rect)) return;
			DL.Rect(rect.x, Mathf.Floor(rect.y + rect.height * 0.5f), rect.width + rect.x, Mathf.Floor(rect.y + rect.height * 0.5f) + 1f, cSeparator);
		}

		public void SeparatorText(string label)
		{
			// Rebuilt from native code (token 0x06000FF8, RVA 0x303F884)
			var grahamVRAdminText = Load(label);
			var smallFontSize = Style.smallFontSize;
			var rect = ItemRect(contentWidth - indentX, 30f, false);
			if (!IsVisible(rect)) return;
			var num = DL.Measure(grahamVRAdminText.Chars, 0, grahamVRAdminText.Length, smallFontSize, 0.04f);
			DL.Text(rect.x, rect.height + rect.y + -8f, grahamVRAdminText.Chars, 0, grahamVRAdminText.Length, cTextDim, smallFontSize, 0.04f);
			DL.Rect(rect.x + num + 10f, Mathf.Floor(rect.height + rect.y + -8f + smallFontSize * -0.35f), rect.width + rect.x, Mathf.Floor(rect.height + rect.y + -8f + smallFontSize * -0.35f) + 1f, cSeparator);
		}

		public void BulletText(string text)
		{
			// Rebuilt from native code (token 0x06000FF9, RVA 0x303F9D4)
			var grahamVRAdminText = Load(text);
			var fontSize = Style.fontSize;
			var rect = ItemRect(contentWidth - indentX, fontSize + 7f, false);
			if (!IsVisible(rect)) return;
			DL.Box(new Vector2(rect.x + 5f, rect.y + rect.height * 0.5f), new Vector2(2.5f, 2.5f), 1f, 0, 2.5f, 0, 0f, cAccent, cAccent, cAccent, cAccent);
			float local;
			if (DL.Font == null) {
				local = 0.7f;
			} else if (!DL.Font.Valid) {
				local = 0.7f;
			} else {
				local = DL.Font.CapHeight;
			}
			DL.Text(rect.x + 16f, rect.y + rect.height * 0.5f + fontSize * local * 0.5f, grahamVRAdminText.Chars, 0, grahamVRAdminText.Length, cText, fontSize, 0);
		}

		public void DrawText(Rect rect, GrahamVRAdminText text, Color color, float align = 0f)
		{
			// Rebuilt from native code (token 0x06000FFA, RVA 0x303FB14)
			DL.TextInRect(rect, text.Chars, 0, text.Length, Vertex(color), Style.fontSize, align, 0);
		}

		public void DrawText(Rect rect, string text, Color color, float align = 0f)
		{
			// Rebuilt from native code (token 0x06000FFB, RVA 0x303FBC4)
			DL.TextInRect(rect, text, Vertex(color), Style.fontSize, align);
		}

		public bool Button(string label, float width = 0f)
		{
			// Rebuilt from native code (token 0x06000FFC, RVA 0x303FC58)
			return ButtonImpl(label, width, false);
		}

		public bool ToggleButton(string label, bool on, float width = 0f)
		{
			// Rebuilt from native code (token 0x06000FFD, RVA 0x3040060)
			return ButtonImpl(label, width, on);
		}

		public bool ConfirmButton(string label, float width = 0f)
		{
			// Rebuilt from native code (token 0x06000FFE, RVA 0x3040064)
			float num;
			float num2;
			var id = GetId(label);
			var num6 = GrahamVRAdminGui.LabelLength(label);
			var fontSize = Style.fontSize;
			var num7 = DL.Measure(label, 0, num6, fontSize);
			var num8 = DL.Measure("Confirm?", fontSize);
			if (width > 0) {
				num = (num7 > num8 ? num7 : num8);
				num2 = width;
			} else if (!(width < 0)) {
				num = (num7 > num8 ? num7 : num8);
				num2 = (num7 > num8 ? num7 : num8) + Style.framePadding.x * 2.4f;
			} else {
				var nextX = this.NextX;
				num2 = contentX + contentWidth - nextX;
			}
			var rect = ItemRect(num2, Style.controlHeight + 2f, false);
			bool flag;
			if (!IsVisible(rect)) {
				flag = false;
				return flag;
			}
			bool num3;
			if (confirmId != id) {
				num3 = true;
			} else {
				num3 = !(Time < confirmUntil);
			}
			LastItemHovered = false;
			var flag2 = Hoverable(rect, id);
			int num4;
			if (!flag2) {
				num4 = 0;
			} else if (!MouseClicked) {
				num4 = 0;
			} else {
				ActiveId = id;
				num4 = 1;
			}
			float num5;
			if (ActiveId != id) {
				num5 = 0;
			} else {
				num5 = (!MouseDown ? 0 : 1f);
			}
			var num9 = Anim(id, (flag2 ? 1f : 0), 18f);
			var num10 = Anim((id ^ 0x51F15EED), (num3 ? 0 : 1f), 14f);
			var num11 = Anim((id ^ 0x2B992DDF), num5, 26f);
			DrawButtonShape(rect, GrahamVRAdminGui.Mix(GrahamVRAdminGui.Mix(cButton, cButtonHovered, num9), GrahamVRAdminGui.Fade(cError, 0.55f), num10), GrahamVRAdminGui.Mix(GrahamVRAdminGui.Mix(cFieldBorder, cBorder, num9), cError, num10), num11);
			if (!(num10 > 0.5f)) {
				DL.TextInRect(new Rect(rect.x + Style.framePadding.x * 0.6f, rect.y + 0, (rect.width - (Style.framePadding.x * 0.6f + Style.framePadding.x * 0.6f) < 0 ? 0 : rect.width - (Style.framePadding.x * 0.6f + Style.framePadding.x * 0.6f)), (rect.height < 0 ? 0 : rect.height)), label, num6, cText, fontSize, 0.5f);
				if ((num4 & (1L << 0)) == 0) {
					flag = false;
					return flag;
				}
			} else {
				DL.TextInRect(new Rect(rect.x + Style.framePadding.x * 0.6f, rect.y + 0, (rect.width - (Style.framePadding.x * 0.6f + Style.framePadding.x * 0.6f) < 0 ? 0 : rect.width - (Style.framePadding.x * 0.6f + Style.framePadding.x * 0.6f)), (rect.height < 0 ? 0 : rect.height)), "Confirm?", cWhite, fontSize, 0.5f, 0.03f);
				if (num4 == 0) {
					flag = false;
					return flag;
				}
			}
			if (!num3) {
				confirmId = 0;
				flag = true;
				return flag;
			}
			confirmId = id;
			confirmUntil = Time + 3f;
			flag = false;
			return flag;
		}

		public bool Toggle(string label, ref bool value)
		{
			// Rebuilt from native code (token 0x06000FFF, RVA 0x30405E4)
			float num;
			var id = GetId(label);
			var num5 = GrahamVRAdminGui.LabelLength(label);
			var fontSize = Style.fontSize;
			if (num5 < 1) {
				num = 18f;
			} else {
				num = DL.Measure(label, 0, num5, fontSize) + 12f + 10f + 18f;
			}
			var rect = ItemRect(num, Style.rowHeight, true);
			int num2;
			float num3;
			float local;
			int num4;
			if (!IsVisible(rect)) {
				num4 = 0;
			} else {
				LastItemHovered = false;
				var flag = Hoverable(rect, id);
				if (!flag) {
					num2 = 0;
				} else if (!MouseClicked) {
					num2 = 0;
				} else {
					ActiveId = id;
					num2 = 1;
				}
				if (ActiveId != id) {
					num3 = 0;
				} else {
					num3 = (!MouseDown ? 0 : 1f);
				}
				if (num2 != 0) {
					value = value == false;
				}
				var num6 = Anim(id, (flag ? 1f : 0), 18f);
				var num7 = Anim((id ^ 0x51F15EED), (value == false ? 0 : 1f), 16f);
				var num8 = Anim((id ^ 0x2B992DDF), num3, 26f);
				var grahamVRAdminDrawList = DL;
				var color32 = GrahamVRAdminGui.Mix(cFrame, cFrameHovered, num6);
				grahamVRAdminDrawList.RoundRect(new Rect(rect.x + 9f - (num8 * -0.08f + 1f) * 18f * 0.5f, rect.y + rect.height * 0.5f + -9f + 9f - (num8 * -0.08f + 1f) * 18f * 0.5f, (num8 * -0.08f + 1f) * 18f, (num8 * -0.08f + 1f) * 18f), 5f, color32);
				var grahamVRAdminDrawList2 = DL;
				var color322 = GrahamVRAdminGui.Fade(GrahamVRAdminGui.Mix(cFieldBorder, cTextMuted, num6), 1f - num7);
				grahamVRAdminDrawList2.RoundRectBorder(new Rect(rect.x + 9f - (num8 * -0.08f + 1f) * 18f * 0.5f, rect.y + rect.height * 0.5f + -9f + 9f - (num8 * -0.08f + 1f) * 18f * 0.5f, (num8 * -0.08f + 1f) * 18f, (num8 * -0.08f + 1f) * 18f), 5f, 1.5f, color322);
				if (!(!(num7 > 0.01f))) {
					var grahamVRAdminDrawList3 = DL;
					var local2 = (num7 < 0 ? 1f : 1f - (num7 > 1f ? 1f : num7)) * ((num7 < 0 ? 1f : 1f - (num7 > 1f ? 1f : num7)) * (num7 < 0 ? 1f : 1f - (num7 > 1f ? 1f : num7)));
					var color323 = GrahamVRAdminGui.Fade(cAccentDark, num7);
					var color324 = GrahamVRAdminGui.Fade(cAccent, num7);
					grahamVRAdminDrawList3.RoundRect(new Rect((num8 * -0.08f + 1f) * 18f * 0.5f + (rect.x + 9f - (num8 * -0.08f + 1f) * 18f * 0.5f) - (num8 * -0.08f + 1f) * 18f * ((1f - local2) < 0 ? 0.5f : (1f - local2 > 1f ? 1f : 1f - local2) * 0.5f + 0.5f) * 0.5f, (num8 * -0.08f + 1f) * 18f * 0.5f + (rect.y + rect.height * 0.5f + -9f + 9f - (num8 * -0.08f + 1f) * 18f * 0.5f) - (num8 * -0.08f + 1f) * 18f * ((1f - local2) < 0 ? 0.5f : (1f - local2 > 1f ? 1f : 1f - local2) * 0.5f + 0.5f) * 0.5f, (num8 * -0.08f + 1f) * 18f * ((1f - local2) < 0 ? 0.5f : (1f - local2 > 1f ? 1f : 1f - local2) * 0.5f + 0.5f), (num8 * -0.08f + 1f) * 18f * ((1f - local2) < 0 ? 0.5f : (1f - local2 > 1f ? 1f : 1f - local2) * 0.5f + 0.5f)), 5f, color323, color324);
					var grahamVRAdminDrawList4 = DL;
					var color325 = GrahamVRAdminGui.Fade(cWhite, num7);
					GrahamVRAdminIcons.Draw(grahamVRAdminDrawList4, GrahamAdminIcon.Check, new Vector2((num8 * -0.08f + 1f) * 18f * 0.5f + (rect.x + 9f - (num8 * -0.08f + 1f) * 18f * 0.5f), (num8 * -0.08f + 1f) * 18f * 0.5f + (rect.y + rect.height * 0.5f + -9f + 9f - (num8 * -0.08f + 1f) * 18f * 0.5f)), ((1f - local2) < 0 ? 0.5f : (1f - local2 > 1f ? 1f : 1f - local2) * 0.5f + 0.5f) * 13f, color325);
				}
				if (num5 < 1) {
					num4 = (num5 >= 1 ? 0 : num2);
				} else {
					var grahamVRAdminDrawList5 = DL;
					if (grahamVRAdminDrawList5.Font == null) {
						local = 0.7f;
					} else if (!grahamVRAdminDrawList5.Font.Valid) {
						local = 0.7f;
					} else {
						local = grahamVRAdminDrawList5.Font.CapHeight;
					}
					var color326 = GrahamVRAdminGui.Mix(cText, cWhite, num6 * 0.5f);
					grahamVRAdminDrawList5.Text(rect.x + 18f + 12f, rect.y + rect.height * 0.5f + fontSize * local * 0.5f, label, 0, num5, color326, fontSize);
					num4 = (num5 <= 0 ? 0 : num2);
				}
			}
			return num4 != 0;
		}

		public bool Slider(string label, ref float value, float min, float max, int decimals = 2, string suffix = null)
		{
			// Rebuilt from native code (token 0x06001000, RVA 0x3040A88)
			bool flag;
			var id = GetId(label);
			var rect = ItemRect(contentWidth - indentX, Style.rowHeight, true);
			if (!IsVisible(rect)) {
				flag = false;
				return flag;
			}
			var flag2 = Hoverable(new Rect((rect.width + rect.x + -7f + -1f - (rect.x + rect.width * 0.62f) < 40f ? rect.width + rect.x + -7f + -1f + -40f : rect.x + rect.width * 0.62f) + -14f, rect.y, rect.width + rect.x - (rect.width + rect.x + -7f + -1f - (rect.x + rect.width * 0.62f) < 40f ? rect.width + rect.x + -7f + -1f + -40f : rect.x + rect.width * 0.62f) + 14f, rect.height), id);
			if (!(!flag2 || !MouseClicked)) {
				ActiveId = id;
			}
			float num;
			float num2;
			int num3;
			float num4;
			int num5;
			if (ActiveId != id) {
				num = value;
				if (!flag2) {
					num4 = num;
					num5 = 0;
				} else {
					num2 = num;
					num3 = 0;
					var num9 = Nudge;
					if (num9 == 0) {
						num4 = num2;
						num5 = num3;
					} else {
						num4 = num2 + GrahamVRAdminGui.NudgeStep(min, max, decimals) * (float)num9;
						num5 = num3;
					}
				}
			} else {
				var num10 = value;
				if (!MouseDown) {
					num = num10;
					if (!flag2) {
						num4 = num;
						num5 = 0;
					} else {
						num2 = num;
						num3 = 0;
						var num11 = Nudge;
						if (num11 == 0) {
							num4 = num2;
							num5 = num3;
						} else {
							num4 = num2 + GrahamVRAdminGui.NudgeStep(min, max, decimals) * (float)num11;
							num5 = num3;
						}
					}
				} else if ((rect.width + rect.x + -7f + -1f) > (rect.width + rect.x + -7f + -1f - (rect.x + rect.width * 0.62f) < 40f ? rect.width + rect.x + -7f + -1f + -40f : rect.x + rect.width * 0.62f) && MouseValid) {
					var local = rect.width + rect.x + -7f + -1f - (rect.width + rect.x + -7f + -1f - (rect.x + rect.width * 0.62f) < 40f ? rect.width + rect.x + -7f + -1f + -40f : rect.x + rect.width * 0.62f);
					var local2 = Mouse.x - (rect.width + rect.x + -7f + -1f - (rect.x + rect.width * 0.62f) < 40f ? rect.width + rect.x + -7f + -1f + -40f : rect.x + rect.width * 0.62f);
					num4 = (max - min) * (((local2 / local) < 0 ? 0 : (local2 / local > 1f ? 1f : local2 / local)) < 0 ? 0 : ((local2 / local) < 0 ? 0 : (local2 / local > 1f ? 1f : local2 / local))) + min;
					num5 = 1;
				} else if (flag2) {
					num2 = num10;
					num3 = 1;
					var num12 = Nudge;
					if (num12 == 0) {
						num4 = num2;
						num5 = num3;
					} else {
						num4 = num2 + GrahamVRAdminGui.NudgeStep(min, max, decimals) * (float)num12;
						num5 = num3;
					}
				} else {
					num4 = num10;
					num5 = 1;
				}
			}
			var num13 = GrahamVRAdminGui.Round((num4 < (min < max ? min : max) ? (min < max ? min : max) : (num4 > (min > max ? min : max) ? (min > max ? min : max) : num4)), decimals);
			var num14 = value;
			value = num13;
			float num6;
			float num7;
			if (max == min) {
				num7 = 0;
			} else {
				num6 = ((num13 - min) / (max - min) > 1f ? 1f : (num13 - min) / (max - min));
				num7 = (((num13 - min) / (max - min)) < 0 ? 0 : ((num13 - min) / (max - min) > 1f ? 1f : (num13 - min) / (max - min)));
			}
			float num8;
			if (num5 == 0) {
				num8 = 0;
			} else {
				AnimSet((id ^ 0x6A09E667), num7);
				num8 = 1f;
			}
			var num15 = Anim((id ^ 0x6A09E667), num7, 22f);
			var num16 = Anim(id, ((((flag2 ? 1 : 0) | num5) & 1) != 0 ? 1f : 0), 16f);
			var num17 = Anim((id ^ 0x2B992DDF), num8, 18f);
			var local3 = rect.width + rect.x + -7f + -1f - (rect.width + rect.x + -7f + -1f - (rect.x + rect.width * 0.62f) < 40f ? rect.width + rect.x + -7f + -1f + -40f : rect.x + rect.width * 0.62f);
			DL.RoundRect(new Rect((rect.width + rect.x + -7f + -1f - (rect.x + rect.width * 0.62f) < 40f ? rect.width + rect.x + -7f + -1f + -40f : rect.x + rect.width * 0.62f), rect.y + rect.height * 0.5f + -2f, local3, 4f), 2f, cTrack);
			var local4 = (rect.width + rect.x + -7f + -1f - (rect.x + rect.width * 0.62f) < 40f ? rect.width + rect.x + -7f + -1f + -40f : rect.x + rect.width * 0.62f) + local3 * (num15 < 0 ? 0 : (num15 > 1f ? 1f : num15));
			if (!(!(local4 > ((rect.width + rect.x + -7f + -1f - (rect.x + rect.width * 0.62f) < 40f ? rect.width + rect.x + -7f + -1f + -40f : rect.x + rect.width * 0.62f) + 0.5f)))) {
				DL.RoundRect(new Rect((rect.width + rect.x + -7f + -1f - (rect.x + rect.width * 0.62f) < 40f ? rect.width + rect.x + -7f + -1f + -40f : rect.x + rect.width * 0.62f), rect.y + rect.height * 0.5f + -2f, local4 - (rect.width + rect.x + -7f + -1f - (rect.x + rect.width * 0.62f) < 40f ? rect.width + rect.x + -7f + -1f + -40f : rect.x + rect.width * 0.62f), 4f), 2f, cAccentDark, cAccent);
			}
			if (!(!(num17 > 0.01f))) {
				var grahamVRAdminDrawList = DL;
				var color32 = GrahamVRAdminGui.Fade(cAccent, num17 * 0.22f);
				grahamVRAdminDrawList.Box(new Vector2(local4, rect.y + rect.height * 0.5f), new Vector2(num17 * 6f + 7f, num17 * 6f + 7f), 1f, 0, num17 * 6f + 7f, 0, 0f, color32, color32, color32, color32);
			}
			var grahamVRAdminDrawList2 = DL;
			var color322 = GrahamVRAdminGui.Fade(cShadow, 0.7f);
			grahamVRAdminDrawList2.Shadow(new Rect(local4 + -7f, rect.y + rect.height * 0.5f + -7f + 1.5f, 14f, 14f), 7f, 2.5f, color322);
			DL.Box(new Vector2(local4, rect.y + rect.height * 0.5f), new Vector2(num16 * 1.2f + 7f, num16 * 1.2f + 7f), 1f, 0, num16 * 1.2f + 7f, 0, 0f, cKnob, cKnob, cKnob, cKnob);
			var fontSize = Style.fontSize;
			valueBuf.Clear().Append(value, decimals).Append(suffix);
			var local5 = (rect.width + rect.x + -7f + -1f - (rect.x + rect.width * 0.62f) < 40f ? rect.width + rect.x + -7f + -1f + -40f : rect.x + rect.width * 0.62f) + -12f;
			var num18 = DL.Measure(valueBuf.Chars, 0, valueBuf.Length, fontSize, 0);
			var grahamVRAdminText2 = valueBuf;
			var grahamVRAdminDrawList3 = DL;
			var color323 = GrahamVRAdminGui.Mix(cText, cWhite, num16);
			grahamVRAdminDrawList3.TextInRect(new Rect(local5 - (num18 + 2f < (local5 - rect.x) * 0.6f ? num18 + 2f : (local5 - rect.x) * 0.6f), rect.y, (num18 + 2f < (local5 - rect.x) * 0.6f ? num18 + 2f : (local5 - rect.x) * 0.6f), rect.height), grahamVRAdminText2.Chars, 0, grahamVRAdminText2.Length, color323, fontSize, 1f, 0);
			var num19 = GrahamVRAdminGui.LabelLength(label);
			if (num19 < 1) {
				flag = num13 != num14;
				return flag;
			}
			var local6 = local5 - (num18 + 2f < (local5 - rect.x) * 0.6f ? num18 + 2f : (local5 - rect.x) * 0.6f) + -10f - rect.x;
			DL.TextInRect(new Rect(rect.x, rect.y, (local6 < 0 ? 0 : local6), rect.height), label, num19, cText, fontSize, 0);
			flag = num13 != num14;
			return flag;
		}

		public bool SliderInt(string label, ref int value, int min, int max, string suffix = null)
		{
			// Rebuilt from native code (token 0x06001001, RVA 0x30412C0)
			double local;
			double num;
			var num2 = (float)value;
			var flag = Slider(label, ref num2, (float)min, (float)max, 0, suffix);
			var num3 = num2;
			var num4 = (double)num3;
			var num5 = System.Math.Truncate(num4);
			var num6 = num4 - System.Math.Truncate(num4);
			if (num3 >= 0) {
				if (num6 != 0.5) {
					num = System.Math.Floor((double)num3 + 0.5);
					value = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
					return flag;
				}
				local = 1.0;
			} else {
				if (num6 != -0.5) {
					num = System.Math.Ceiling((double)num3 + -0.5);
					value = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
					return flag;
				}
				local = -1.0;
			}
			num = (((long)num5 & 1) == 0 ? num5 : num5 + local);
			value = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
			return flag;
		}

		public bool Dropdown(string label, ref int index, string[] options, int count = -1)
		{
			// Rebuilt from native code (token 0x06001002, RVA 0x30413D8)
			bool num;
			bool num2;
			bool num3;
			float num4;
			bool flag;
			if (options != null) {
				var local = (count < 0 ? options.Length : System.Math.Min(options.Length, count));
				var id = GetId(label);
				var num5 = GrahamVRAdminGui.LabelLength(label);
				var rect = ItemRect(contentWidth - indentX, Style.rowHeight, true);
				if (IsVisible(rect)) {
					LastItemHovered = false;
					var local2 = Style.controlHeight * 0.5f;
					var controlHeight = Style.controlHeight;
					var flag2 = Hoverable(new Rect(rect.x + (num5 > 0 ? rect.width * 0.46f : -0f), rect.y + rect.height * 0.5f - local2, rect.width + rect.x - (rect.x + (num5 > 0 ? rect.width * 0.46f : -0f)), Style.controlHeight), id);
					if (!flag2) {
						num = false;
					} else if (!MouseClicked) {
						if (Nudge == 0) {
							num = false;
						} else if (local < 1) {
							num = false;
						} else if (popupId == id) {
							num = false;
						} else {
							var local3 = (index + Nudge < 0 ? 0 : (index + Nudge < local - 1 ? index + Nudge : local - 1));
							var num6 = index;
							index = (index + Nudge < 0 ? 0 : (index + Nudge < local - 1 ? index + Nudge : local - 1));
							num = local3 != num6;
						}
					} else {
						ActiveId = id;
						if (popupId != id) {
							popupId = id;
							popupResultId = 0;
							popupScroll = (float)System.Math.Max((int)(index - 4), 0);
							AnimSet((id ^ 0x3C6EF372), 0);
							num = false;
						} else {
							popupId = 0;
							num = false;
						}
					}
					if (popupResultId != id) {
						num3 = num;
					} else if (popupResult < 0) {
						num2 = num;
						popupResultId = 0;
						popupResult = -1;
						num3 = num2;
					} else if (popupResult >= local) {
						num2 = num;
						popupResultId = 0;
						popupResult = -1;
						num3 = num2;
					} else if (popupResult == index) {
						num2 = num;
						popupResultId = 0;
						popupResult = -1;
						num3 = num2;
					} else {
						index = popupResult;
						num2 = true;
						popupResultId = 0;
						popupResult = -1;
						num3 = num2;
					}
					if (popupId != id) {
						num4 = 0;
					} else {
						popupSeen = true;
						popupOptions = options;
						popupCount = local;
						popupAnchor.x = rect.x + (num5 > 0 ? rect.width * 0.46f : -0f);
						popupAnchor.width = rect.width + rect.x - (rect.x + (num5 > 0 ? rect.width * 0.46f : -0f));
						popupAnchor.y = rect.y + rect.height * 0.5f - local2;
						popupSelected = index;
						popupAnchor.height = controlHeight;
						num4 = 1f;
					}
					var num7 = Anim(id, (flag2 ? 1f : 0), 18f);
					var num8 = Anim((id ^ 0x2B992DDF), num4, 16f);
					var grahamVRAdminStyle = Style;
					var grahamVRAdminDrawList = DL;
					var color32 = GrahamVRAdminGui.Mix(cFrame, cFrameHovered, (num7 > num8 ? num7 : num8));
					grahamVRAdminDrawList.RoundRect(new Rect(rect.x + (num5 > 0 ? rect.width * 0.46f : -0f), rect.y + rect.height * 0.5f - local2, rect.width + rect.x - (rect.x + (num5 > 0 ? rect.width * 0.46f : -0f)), controlHeight), grahamVRAdminStyle.controlRadius, color32);
					var grahamVRAdminStyle2 = Style;
					var grahamVRAdminDrawList2 = DL;
					var color322 = GrahamVRAdminGui.Mix(cFieldBorder, cAccent, num8 * 0.8f);
					grahamVRAdminDrawList2.RoundRectBorder(new Rect(rect.x + (num5 > 0 ? rect.width * 0.46f : -0f), rect.y + rect.height * 0.5f - local2, rect.width + rect.x - (rect.x + (num5 > 0 ? rect.width * 0.46f : -0f)), controlHeight), grahamVRAdminStyle2.controlRadius, 1f, color322);
					var local4 = rect.x + (num5 > 0 ? rect.width * 0.46f : -0f) + (rect.width + rect.x - (rect.x + (num5 > 0 ? rect.width * 0.46f : -0f)));
					var grahamVRAdminDrawList3 = DL;
					var color323 = GrahamVRAdminGui.Mix(cIcon, cText, (num7 > num8 ? num7 : num8));
					GrahamVRAdminIcons.Chevron(grahamVRAdminDrawList3, new Vector2(local4 + -15f, local2 + (rect.y + rect.height * 0.5f - local2)), 8f, 1.6f, color323, (num8 < 0 ? 1.5707964f : (num8 > 1f ? 1f : num8) * -3.1415927f + 1.5707964f));
					if (!((index & (1L << 31)) != 0 || index >= local || options[index] == null)) {
						DL.TextInRect(new Rect(rect.x + (num5 > 0 ? rect.width * 0.46f : -0f) + 11f, rect.y + rect.height * 0.5f - local2, rect.width + rect.x - (rect.x + (num5 > 0 ? rect.width * 0.46f : -0f)) + -38f, controlHeight), options[index], cText, Style.fontSize, 0);
					}
					if (num5 < 1) {
						flag = num3;
						return flag;
					}
					DL.TextInRect(new Rect(rect.x, rect.y, rect.x + (num5 > 0 ? rect.width * 0.46f : -0f) - rect.x + -10f, rect.height), label, num5, cText, Style.fontSize, 0);
					flag = num3;
					return flag;
				}
			}
			flag = false;
			return flag;
		}

		public bool Selectable(string label, bool selected, float width = -1f, float height = 0f)
		{
			// Rebuilt from native code (token 0x06001003, RVA 0x3041894)
			float num;
			var id = GetId(label);
			var num6 = GrahamVRAdminGui.LabelLength(label);
			var fontSize = Style.fontSize;
			if (!(width < 0)) {
				if (width > 0) {
					num = width;
				} else {
					num = DL.Measure(label, 0, num6, fontSize) + (Style.framePadding.x + Style.framePadding.x);
				}
			} else {
				num = contentX + contentWidth - this.NextX;
			}
			float num2;
			if (height > 0) {
				num2 = height;
			} else {
				num2 = Style.controlHeight;
			}
			var rect = ItemRect(num, num2, false);
			float num3;
			int num4;
			int num5;
			if (!IsVisible(rect)) {
				num5 = 0;
			} else {
				LastItemHovered = false;
				if (!Hoverable(rect, id)) {
					num3 = 0;
					num4 = 0;
				} else if (!MouseClicked) {
					num3 = 1f;
					num4 = 0;
				} else {
					ActiveId = id;
					num3 = 1f;
					num4 = 1;
				}
				var num7 = Anim(id, num3, 18f);
				var num8 = Anim((id ^ 0x51F15EED), (selected ? 1f : 0), 16f);
				if (!(!(num8 > 0.01f))) {
					DL.RoundRect(rect, 7f, GrahamVRAdminGui.Fade(cHeader, num8));
				}
				if (!(!(num7 > 0.01f))) {
					DL.RoundRect(rect, 7f, GrahamVRAdminGui.Fade(cHeaderActive, num7 * 0.7f));
				}
				if (!(!(num8 > 0.01f))) {
					DL.RoundRect(new Rect(rect.x + 4f, rect.y + rect.height * 0.5f + num8 * -7f, 3f, num8 * 14f), 1.5f, cAccent);
				}
				if (num6 < 1) {
					num5 = (num6 >= 1 ? 0 : num4);
				} else {
					var grahamVRAdminStyle = Style;
					var grahamVRAdminDrawList = DL;
					var color32 = GrahamVRAdminGui.Mix(cText, cAccentBright, num8);
					grahamVRAdminDrawList.TextInRect(new Rect(rect.x + grahamVRAdminStyle.framePadding.x + 2f, rect.y, rect.width - (grahamVRAdminStyle.framePadding.x + grahamVRAdminStyle.framePadding.x) + -2f, rect.height), label, num6, color32, fontSize, 0);
					num5 = (num6 <= 0 ? 0 : num4);
				}
			}
			return num5 != 0;
		}

		public bool CollapsingHeader(string label, bool defaultOpen = true)
		{
			// Rebuilt from native code (token 0x06001004, RVA 0x3041B88)
			bool flag = false;
			var id = GetId(label);
			if (!openStates.TryGetValue(id, out flag)) {
				flag = defaultOpen;
				openStates[id] = defaultOpen;
			}
			var rect = ItemRect(contentWidth - indentX, Style.rowHeight + -4f, false);
			float num;
			if (IsVisible(rect)) {
				LastItemHovered = false;
				if (!Hoverable(rect, id)) {
					num = 0;
				} else if (!MouseClicked) {
					num = 1f;
				} else {
					var local = flag;
					ActiveId = id;
					flag = !local;
					openStates[id] = !local;
					num = 1f;
				}
				var num2 = Anim(id, num, 18f);
				var num3 = Anim((id ^ 0x51F15EED), (!flag ? 0 : 1f), 14f);
				if (!(!(num2 > 0.01f))) {
					DL.RoundRect(rect, 8f, GrahamVRAdminGui.Fade(cFrameHovered, num2));
				}
				var grahamVRAdminDrawList = DL;
				var color32 = GrahamVRAdminGui.Mix(cIcon, cText, num2);
				GrahamVRAdminIcons.Chevron(grahamVRAdminDrawList, new Vector2(rect.width + rect.x + -14f, rect.y + rect.height * 0.5f), 8f, 1.6f, color32, num3 * 3.1415927f * 0.5f);
				var num4 = GrahamVRAdminGui.LabelLength(label);
				DL.TextInRect(new Rect(rect.x + 6f, rect.y, rect.width + -34f, rect.height), label, num4, cText, Style.fontSize, 0);
			}
			return flag;
		}

		public void ProgressBar(float fraction, GrahamVRAdminText overlay = null, float height = 0f)
		{
			// Rebuilt from native code (token 0x06001005, RVA 0x3041E80)
			float num;
			if (height > 0) {
				num = height;
			} else {
				num = Style.controlHeight + -4f;
			}
			var rect = ItemRect(contentWidth - indentX, num, false);
			if (!IsVisible(rect)) return;
			DL.RoundRect(rect, rect.height * 0.5f, cTrack);
			if (!(!((fraction < 0 ? 0 : (fraction > 1f ? 1f : fraction)) > 0))) {
				DL.RoundRect(new Rect(rect.x, rect.y, (rect.height > ((fraction < 0 ? 0 : (fraction > 1f ? 1f : fraction)) * rect.width) ? rect.height : (fraction < 0 ? 0 : (fraction > 1f ? 1f : fraction)) * rect.width), rect.height), rect.height * 0.5f, cAccentDark, cAccent);
			}
			if (overlay == null) return;
			DL.TextInRect(rect, overlay.Chars, 0, overlay.Length, cWhite, Style.smallFontSize, 0.5f, 0.03f);
		}

		public void PlotLines(string label, float[] values, int count, int offset, float min, float max, float height, GrahamVRAdminText overlay = null)
		{
			// Rebuilt from native code (token 0x06001006, RVA 0x3041FE4)
			PlotImpl(label, values, count, offset, min, max, height, overlay, false);
		}

		public void PlotHistogram(string label, float[] values, int count, int offset, float min, float max, float height, GrahamVRAdminText overlay = null)
		{
			// Rebuilt from native code (token 0x06001007, RVA 0x30423A8)
			PlotImpl(label, values, count, offset, min, max, height, overlay, true);
		}

		public void BeginChild(string id, float height, bool border = true)
		{
			// Rebuilt from native code (token 0x06001008, RVA 0x30423B0)
			var rect = ItemRect(contentWidth - indentX, height, false);
			BeginChildRect(GetId(id), rect, border, 10f, 6f);
		}

		public void EndChild()
		{
			// Rebuilt from native code (token 0x06001009, RVA 0x303DF38)
			if (childDepth < 1)
			{
				return;
			}
			childDepth--;
			ChildFrame frame = children[childDepth];
			int id = frame.id;
			Rect r = frame.rect;
			float contentHeight = cursorY + frame.scroll - frame.startY - Style.itemSpacing.y + (frame.padY + frame.padY);
			float maxScroll = Mathf.Max(0f, contentHeight - r.height);
			if (!scrollTargets.TryGetValue(id, out float target))
			{
				target = frame.scroll;
			}
			if (MouseInWindow && r.Contains(Mouse) && !Blocked() && !scrollConsumed && maxScroll > 0f && ScrollInput != 0f)
			{
				scrollConsumed = true;
				target += ScrollInput * -ScrollSpeed * DeltaTime;
			}
			DL.clip = frame.prevClipOn ? Intersect(r, frame.prevClip) : r;
			DL.clipOn = true;
			float scroll;
			if (maxScroll > 0f)
			{
				int barId = id ^ 1540483477;
				float barWidth = Style.scrollbarSize + 2f;
				float barX = r.x + r.width - Style.scrollbarSize - 4f;
				float trackY = r.y + 4f;
				float trackH = r.height - 8f;
				bool hovered = Hoverable(new Rect(barX - 4f, trackY, Mathf.Max(0f, barWidth + 8f), Mathf.Max(0f, trackH)), barId);
				float grabH = Mathf.Max(20f, r.height * trackH / Math.Max(contentHeight, 1f));
				if (hovered && MouseClicked)
				{
					ActiveId = barId;
					float grabY = trackY + (trackH - grabH) * Mathf.Clamp01(frame.scroll / maxScroll);
					scrollGrabOffset = Mouse.y <= grabY + grabH && Mouse.y >= grabY ? Mouse.y - grabY : grabH * 0.5f;
				}
				float from = frame.scroll;
				bool dragging = ActiveId == barId && MouseDown;
				if (dragging && MouseValid && trackH > grabH)
				{
					target = maxScroll * Mathf.Clamp01((Mouse.y - scrollGrabOffset - trackY) / (trackH - grabH));
					from = target;
				}
				target = Mathf.Clamp(target, 0f, maxScroll);
				float k = AnimationsEnabled ? 1f - Mathf.Exp(DeltaTime * -18f) : 1f;
				float hover = Anim(barId, hovered || dragging ? 1f : 0f, 14f);
				scroll = Mathf.Lerp(from, target, k);
				float size = Mathf.Lerp(Style.scrollbarSize, Style.scrollbarSize + 2f, hover);
				DL.RoundRect(new Rect(barX + barWidth - size - 1f, trackY + (trackH - grabH) * Mathf.Clamp01(scroll / maxScroll), size, grabH), size * 0.5f, dragging ? cAccent : Mix(cScrollGrab, cScrollGrabHovered, hover));
			}
			else
			{
				target = 0f;
				scroll = 0f;
			}
			scrolls[id] = Mathf.Clamp(scroll, 0f, maxScroll);
			scrollTargets[id] = target;
			DL.clipOn = frame.prevClipOn;
			DL.clip = frame.prevClip;
			lastRowControl = false;
			sameLine = false;
			contentX = frame.contentX;
			contentWidth = frame.contentWidth;
			cursorY = frame.cursorY;
			indentX = frame.indentX;
			prevX = frame.prevX;
			prevY = frame.prevY;
			prevW = frame.prevW;
			prevH = frame.prevH;
		}

		internal void BeginChildRect(int id, Rect r, bool border, float padX, float padY)
		{
			// Rebuilt from native code (token 0x0600100A, RVA 0x3042438)
			if (childDepth >= children.Length)
			{
				return;
			}
			var frame = new ChildFrame
			{
				id = id,
				rect = r,
				padY = padY,
				prevClip = DL.ClipRect,
				prevClipOn = DL.Clipping,
				contentX = contentX,
				contentWidth = contentWidth,
				cursorY = cursorY,
				indentX = indentX,
				prevX = prevX,
				prevY = prevY,
				prevW = prevW,
				prevH = prevH,
				lastRowControl = lastRowControl
			};
			scrolls.TryGetValue(id, out frame.scroll);
			if (border)
			{
				DL.RoundRect(r, 10f, cChildBg);
				DL.RoundRectBorder(r, 10f, 1f, cFieldBorder);
			}
			Rect inner = Inset(r, 2f, 2f);
			DL.clip = frame.prevClipOn ? Intersect(inner, frame.prevClip) : inner;
			DL.clipOn = true;
			contentX = r.x + padX;
			indentX = 0f;
			sameLine = false;
			lastRowControl = false;
			cursorY = r.y + padY - frame.scroll;
			contentWidth = r.width - (padX + padX) - Style.scrollbarSize - 2f;
			frame.startY = cursorY + frame.scroll;
			children[childDepth++] = frame;
		}

		internal void ResetScroll(string id)
		{
			// Rebuilt from native code (token 0x0600100B, RVA 0x3042794)
			var id2 = GetId(id);
			scrolls.Remove(id2);
			scrollTargets.Remove(id2);
		}

		internal bool DragArea(int id, Rect r, out bool started)
		{
			// Rebuilt from native code (token 0x0600100C, RVA 0x3042814)
			bool flag;
			if (!Hoverable(r, id)) {
				started = false;
			} else {
				started = MouseClicked;
				if (MouseClicked) {
					ActiveId = id;
					flag = MouseDown;
					return flag;
				}
			}
			if (ActiveId != id) {
				flag = false;
				return flag;
			}
			flag = MouseDown;
			return flag;
		}

		internal bool IconButton(int id, Rect r, GrahamAdminIcon icon, float iconSize, bool filled, bool active, out bool hovered)
		{
			// Rebuilt from native code (token 0x0600100D, RVA 0x3042874)
			bool flag = false;
			var flag2 = ButtonBehavior(r, id, out hovered, out flag);
			var num = Anim(id, (hovered == false ? 0 : 1f), 18f);
			var num2 = Anim((id ^ 0x2B992DDF), (!flag ? 0 : 1f), 26f);
			if (!filled) {
				if (!(!(num > 0.01f))) {
					var grahamVRAdminDrawList = DL;
					var color322 = GrahamVRAdminGui.Fade(cFrameHovered, num);
					grahamVRAdminDrawList.RoundRect(new Rect(r.x + r.width * 0.5f - r.width * (num2 * -0.06f + 1f) * 0.5f, r.y + r.height * 0.5f - r.height * (num2 * -0.06f + 1f) * 0.5f, r.width * (num2 * -0.06f + 1f), r.height * (num2 * -0.06f + 1f)), 6f, color322);
				}
			} else {
				var grahamVRAdminDrawList2 = DL;
				var color323 = GrahamVRAdminGui.Mix(cSidebarBg, cFrameHovered, num);
				grahamVRAdminDrawList2.RoundRect(new Rect(r.x + r.width * 0.5f - r.width * (num2 * -0.06f + 1f) * 0.5f, r.y + r.height * 0.5f - r.height * (num2 * -0.06f + 1f) * 0.5f, r.width * (num2 * -0.06f + 1f), r.height * (num2 * -0.06f + 1f)), 10f, color323);
				var grahamVRAdminDrawList3 = DL;
				var color324 = GrahamVRAdminGui.Mix(cCardBorder, cBorder, num);
				grahamVRAdminDrawList3.RoundRectBorder(new Rect(r.x + r.width * 0.5f - r.width * (num2 * -0.06f + 1f) * 0.5f, r.y + r.height * 0.5f - r.height * (num2 * -0.06f + 1f) * 0.5f, r.width * (num2 * -0.06f + 1f), r.height * (num2 * -0.06f + 1f)), 10f, 1f, color324);
			}
			var grahamVRAdminDrawList4 = DL;
			Color32 color32;
			if (!active) {
				color32 = GrahamVRAdminGui.Mix(cIcon, cText, num);
			} else {
				color32 = cAccentBright;
			}
			GrahamVRAdminIcons.Draw(grahamVRAdminDrawList4, icon, new Vector2(r.x + r.width * 0.5f, r.y + r.height * 0.5f), iconSize, color32);
			return flag2;
		}

		internal bool SmallIconButton(int id, Rect r, out bool hovered)
		{
			// Rebuilt from native code (token 0x0600100E, RVA 0x3042B48)
			return IconButton(id, r, GrahamAdminIcon.Close, r.height * 0.6f, true, false, out hovered);
		}

		internal bool Hoverable(Rect r, int id)
		{
			// Rebuilt from native code (token 0x0600100F, RVA 0x3041070)
			bool flag;
			if (disabledDepth <= 0 && MouseInWindow && (ActiveId == 0 || !(ActiveId != id))) {
				if (!(Mouse.x >= r.x)) {
					flag = false;
					return flag;
				}
				if (!(Mouse.x < r.x + r.width)) {
					flag = false;
					return flag;
				}
				if (!(Mouse.y >= r.y)) {
					flag = false;
					return flag;
				}
				if (!(Mouse.y < r.y + r.height)) {
					flag = false;
					return flag;
				}
				if (DL.Clipping) {
					if (!(Mouse.x >= DL.ClipRect.x)) {
						flag = false;
						return flag;
					}
					if (!(Mouse.x < DL.ClipRect.x + DL.ClipRect.width)) {
						flag = false;
						return flag;
					}
					if (!(Mouse.y >= DL.ClipRect.y)) {
						flag = false;
						return flag;
					}
					if (!(Mouse.y < DL.ClipRect.y + DL.ClipRect.height)) {
						flag = false;
						return flag;
					}
				}
				if (Blocked()) {
					flag = false;
					return flag;
				}
				HotId = id;
				LastItemHovered = true;
				flag = true;
				return flag;
			}
			flag = false;
			return flag;
		}

		internal bool ButtonBehavior(Rect r, int id, out bool hovered, out bool held)
		{
			// Rebuilt from native code (token 0x06001010, RVA 0x3040470)
			LastItemHovered = false;
			var flag3 = Hoverable(r, id);
			hovered = flag3;
			bool flag;
			if (!flag3) {
				flag = false;
			} else if (!MouseClicked) {
				flag = false;
			} else {
				ActiveId = id;
				flag = true;
			}
			bool flag2;
			if (ActiveId != id) {
				flag2 = false;
			} else {
				flag2 = MouseDown;
			}
			held = flag2;
			return flag;
		}

		private bool Blocked()
		{
			// Rebuilt from native code (token 0x06001011, RVA 0x3042698)
			if (!Overlay) {
				if (!BlockActive || !(Mouse.x >= BlockRect.x) || !(Mouse.x < BlockRect.x + BlockRect.width) || !(Mouse.y >= BlockRect.y) || !(Mouse.y < BlockRect.y + BlockRect.height)) {
					if (popupId == 0 || !(Mouse.x >= popupRectPrev.x) || !(Mouse.x < popupRectPrev.x + popupRectPrev.width) || !(Mouse.y >= popupRectPrev.y)) {
						return false;
					}
					return Mouse.y < popupRectPrev.y + popupRectPrev.height;
				}
				return true;
			}
			return false;
		}

		private void DrawButtonShape(Rect r, Color32 bg, Color32 border, float push)
		{
			// Rebuilt from native code (token 0x06001012, RVA 0x30404EC)
			DL.RoundRect(new Rect(r.x + r.width * 0.5f - r.width * (push * -0.035f + 1f) * 0.5f, r.y + r.height * 0.5f - r.height * (push * -0.035f + 1f) * 0.5f, r.width * (push * -0.035f + 1f), r.height * (push * -0.035f + 1f)), Style.controlRadius, bg);
			DL.RoundRectBorder(new Rect(r.x + r.width * 0.5f - r.width * (push * -0.035f + 1f) * 0.5f, r.y + r.height * 0.5f - r.height * (push * -0.035f + 1f) * 0.5f, r.width * (push * -0.035f + 1f), r.height * (push * -0.035f + 1f)), Style.controlRadius, 1f, border);
		}

		private bool ButtonImpl(string label, float width, bool on)
		{
			// Rebuilt from native code (token 0x06001013, RVA 0x303FC60)
			float num;
			var id = GetId(label);
			var num4 = GrahamVRAdminGui.LabelLength(label);
			var fontSize = Style.fontSize;
			if (width > 0) {
				num = width;
			} else if (!(width < 0)) {
				num = DL.Measure(label, 0, num4, fontSize) + Style.framePadding.x * 2.4f;
			} else {
				num = contentX + contentWidth - this.NextX;
			}
			var rect = ItemRect(num, Style.controlHeight + 2f, false);
			bool num2;
			float num3;
			bool flag;
			if (!IsVisible(rect)) {
				flag = false;
			} else {
				LastItemHovered = false;
				var flag2 = Hoverable(rect, id);
				if (!flag2) {
					num2 = false;
				} else if (!MouseClicked) {
					num2 = false;
				} else {
					ActiveId = id;
					num2 = true;
				}
				if (ActiveId != id) {
					num3 = 0;
				} else {
					num3 = (!MouseDown ? 0 : 1f);
				}
				var num5 = Anim(id, (flag2 ? 1f : 0), 18f);
				var num6 = Anim((id ^ 0x51F15EED), (on ? 1f : 0), 16f);
				var num7 = Anim((id ^ 0x2B992DDF), num3, 26f);
				var grahamVRAdminStyle = Style;
				var grahamVRAdminDrawList = DL;
				var color32 = GrahamVRAdminGui.Mix(GrahamVRAdminGui.Mix(cButton, cButtonHovered, num5), cButtonActive, num7 * 0.6f);
				grahamVRAdminDrawList.RoundRect(new Rect(rect.x + rect.width * 0.5f - rect.width * (num7 * -0.035f + 1f) * 0.5f, rect.y + rect.height * 0.5f - rect.height * (num7 * -0.035f + 1f) * 0.5f, rect.width * (num7 * -0.035f + 1f), rect.height * (num7 * -0.035f + 1f)), grahamVRAdminStyle.controlRadius, color32);
				if (!(!(num6 > 0.01f))) {
					var grahamVRAdminDrawList2 = DL;
					var controlRadius = Style.controlRadius;
					var color322 = GrahamVRAdminGui.Fade(cAccentDark, num6);
					var color323 = GrahamVRAdminGui.Fade(cAccent, num6);
					grahamVRAdminDrawList2.RoundRect(new Rect(rect.x + rect.width * 0.5f - rect.width * (num7 * -0.035f + 1f) * 0.5f, rect.y + rect.height * 0.5f - rect.height * (num7 * -0.035f + 1f) * 0.5f, rect.width * (num7 * -0.035f + 1f), rect.height * (num7 * -0.035f + 1f)), controlRadius, color322, color323);
				}
				var grahamVRAdminDrawList3 = DL;
				var controlRadius2 = Style.controlRadius;
				var color324 = cFieldBorder;
				var color325 = cBorder;
				var color326 = GrahamVRAdminGui.Fade(cAccentBright, 0.6f);
				var color327 = GrahamVRAdminGui.Mix(GrahamVRAdminGui.Mix(color324, color325, num5), color326, num6);
				grahamVRAdminDrawList3.RoundRectBorder(new Rect(rect.x + rect.width * 0.5f - rect.width * (num7 * -0.035f + 1f) * 0.5f, rect.y + rect.height * 0.5f - rect.height * (num7 * -0.035f + 1f) * 0.5f, rect.width * (num7 * -0.035f + 1f), rect.height * (num7 * -0.035f + 1f)), controlRadius2, 1f, color327);
				var grahamVRAdminStyle2 = Style;
				var grahamVRAdminDrawList4 = DL;
				var color328 = GrahamVRAdminGui.Mix(cText, cWhite, (num6 > (num5 * 0.5f) ? num6 : num5 * 0.5f));
				grahamVRAdminDrawList4.TextInRect(new Rect(rect.x + grahamVRAdminStyle2.framePadding.x * 0.5f, rect.y + 0, (rect.width - (grahamVRAdminStyle2.framePadding.x * 0.5f + grahamVRAdminStyle2.framePadding.x * 0.5f) < 0 ? 0 : rect.width - (grahamVRAdminStyle2.framePadding.x * 0.5f + grahamVRAdminStyle2.framePadding.x * 0.5f)), (rect.height < 0 ? 0 : rect.height)), label, num4, color328, fontSize, 0.5f);
				flag = num2;
			}
			return flag;
		}

		private void TextImpl(GrahamVRAdminText text, Color32 color, float size)
		{
			// Rebuilt from native code (token 0x06001014, RVA 0x303ED9C)
			float num;
			var local2 = Style.fontSize + 7f;
			if (!sameLine) {
				num = local2;
			} else if (!(prevH > local2)) {
				num = local2;
			} else {
				num = prevH;
			}
			var rect = ItemRect(DL.Measure(text.Chars, 0, text.Length, size, 0), num, false);
			if (!IsVisible(rect)) return;
			float local;
			if (DL.Font == null) {
				local = 0.7f;
			} else if (!DL.Font.Valid) {
				local = 0.7f;
			} else {
				local = DL.Font.CapHeight;
			}
			DL.Text(rect.x, rect.y + rect.height * 0.5f + local * size * 0.5f, text.Chars, 0, text.Length, color, size, 0);
		}

		private void WrappedImpl(string text, Color32 color)
		{
			// Rebuilt from native code (token 0x06001015, RVA 0x303EFF8)
			var buffer = Load(text);
			float width = Mathf.Max(20f, contentWidth - indentX);
			int length = buffer.Length;
			if (length < 1)
			{
				return;
			}
			char[] chars = buffer.Chars;
			float size = Style.smallFontSize;
			int start = 0;
			do
			{
				int end = start;
				int lastSpace = -1;
				float lineWidth = 0f;
				while (end < length && chars[end] != '\n')
				{
					float w = DL.Measure(chars, end, 1, size, 0f);
					if (end > start && lineWidth + w > width)
					{
						break;
					}
					if (chars[end] == ' ')
					{
						lastSpace = end;
					}
					lineWidth += w;
					end++;
				}
				if (end < length && lastSpace > start && chars[end] != '\n')
				{
					end = lastSpace;
				}
				Rect rect = ItemRect(width, size + 6f, false);
				if (IsVisible(rect))
				{
					DL.Text(rect.x, DL.CenteredBaseline(rect.y, rect.height, size), chars, start, end - start, color, size, 0f);
				}
				start = end < length && (chars[end] == ' ' || chars[end] == '\n') ? end + 1 : end;
			}
			while (start < length);
		}

		private void ValueImpl(string label, GrahamVRAdminText value, Color32 color)
		{
			// Rebuilt from native code (token 0x06001016, RVA 0x303F218)
			var fontSize = Style.fontSize;
			var rect = ItemRect(contentWidth - indentX, 26f, false);
			if (!IsVisible(rect)) return;
			var num = GrahamVRAdminGui.LabelLength(label);
			var num2 = DL.Measure(label, 0, num, fontSize);
			DL.TextInRect(new Rect(rect.x, rect.y, (num2 < rect.width * 0.5f ? num2 : rect.width * 0.5f) + 1f, rect.height), label, num, cTextDim, fontSize, 0);
			DL.TextInRect(new Rect(rect.x + (num2 < rect.width * 0.5f ? num2 : rect.width * 0.5f) + 12f, rect.y, rect.width - (num2 < rect.width * 0.5f ? num2 : rect.width * 0.5f) + -12f, rect.height), value.Chars, 0, value.Length, color, fontSize, 1f, 0);
		}

		private void PlotImpl(string label, float[] values, int count, int offset, float min, float max, float height, GrahamVRAdminText overlay, bool bars)
		{
			// Rebuilt from native code (token 0x06001017, RVA 0x3041FEC)
			var rect = ItemRect(contentWidth - indentX, height + 20f, false);
			var isVisible = IsVisible(rect);
			if (values == null) return;
			if (!isVisible) return;
			if (values.Length == 0) return;
			DL.RoundRect(new Rect(rect.x, rect.y + 18f, rect.width, rect.height + -18f), 8f, cChildBg);
			DL.RoundRectBorder(new Rect(rect.x, rect.y + 18f, rect.width, rect.height + -18f), 8f, 1f, cFieldBorder);
			var minResult = System.Math.Min(count, values.Length);
			float num;
			float num2;
			if (!(!(max - min > 0) || (minResult < 2))) {
				var x = Vector2.zero.x;
				var y = Vector2.zero.y;
				var local = 0;
				while (true) {
					var local2 = (rect.height + -18f + -12f < 0 ? 0 : rect.height + -18f + -12f) * (((values[(int)(offset + local - (offset + local) / values.Length * values.Length)] - min) / (max - min)) < 0 ? 0 : ((values[(int)(offset + local - (offset + local) / values.Length * values.Length)] - min) / (max - min) > 1f ? 1f : (values[(int)(offset + local - (offset + local) / values.Length * values.Length)] - min) / (max - min)));
					if (!bars) {
						if (local != 0) {
							DL.Capsule(new Vector2(x, y), new Vector2(rect.x + 6f + (rect.width + -12f < 0 ? 0 : rect.width + -12f) / (float)(minResult - ((true & !bars) ? 1 : 0)) * (float)local, rect.y + 18f + 6f + (rect.height + -18f + -12f < 0 ? 0 : rect.height + -18f + -12f) - local2), 1.6f, cPlot);
						}
						num = rect.x + 6f + (rect.width + -12f < 0 ? 0 : rect.width + -12f) / (float)(minResult - ((true & !bars) ? 1 : 0)) * (float)local;
						num2 = rect.y + 18f + 6f + (rect.height + -18f + -12f < 0 ? 0 : rect.height + -18f + -12f) - local2;
					} else {
						var local3 = rect.y + 18f + 6f + (rect.height + -18f + -12f < 0 ? 0 : rect.height + -18f + -12f) - (rect.y + 18f + 6f + (rect.height + -18f + -12f < 0 ? 0 : rect.height + -18f + -12f) - local2);
						if (!(local3 > 0.5f)) {
							num = x;
							num2 = y;
						} else {
							DL.RoundRectVertical(new Rect(rect.x + 6f + (rect.width + -12f < 0 ? 0 : rect.width + -12f) / (float)(minResult - ((true & !bars) ? 1 : 0)) * (float)local, rect.y + 18f + 6f + (rect.height + -18f + -12f < 0 ? 0 : rect.height + -18f + -12f) - local2, ((rect.width + -12f < 0 ? 0 : rect.width + -12f) / (float)(minResult - ((true & !bars) ? 1 : 0)) + -1f < 1f ? 1f : (rect.width + -12f < 0 ? 0 : rect.width + -12f) / (float)(minResult - ((true & !bars) ? 1 : 0)) + -1f), local3), (((rect.width + -12f < 0 ? 0 : rect.width + -12f) / (float)(minResult - ((true & !bars) ? 1 : 0)) * 0.4f) > 1.5f ? 1.5f : (rect.width + -12f < 0 ? 0 : rect.width + -12f) / (float)(minResult - ((true & !bars) ? 1 : 0)) * 0.4f), cAccent, cAccentDark);
							num = x;
							num2 = y;
						}
					}
					if (minResult != local + 1) {
						x = num;
						y = num2;
						local++;
						continue;
					}
					break;
				}
			}
			var smallFontSize = Style.smallFontSize;
			if (!System.String.IsNullOrEmpty(label)) {
				var grahamVRAdminDrawList = DL;
				var num3 = GrahamVRAdminGui.LabelLength(label);
				grahamVRAdminDrawList.TextInRect(new Rect(rect.x + 2f, rect.y, rect.width + -4f, 16f), label, num3, cTextDim, smallFontSize, 0);
			}
			if (overlay == null) return;
			DL.TextInRect(new Rect(rect.x + 2f, rect.y, rect.width + -4f, 16f), overlay.Chars, 0, overlay.Length, cText, smallFontSize, 1f, 0);
		}

		private void DrawPopup()
		{
			// Rebuilt from native code (token 0x06001018, RVA 0x303D430)
			if (popupId == 0 || popupOptions == null)
			{
				return;
			}
			int count = popupCount;
			float rowHeight = Style.controlHeight;
			float widest = 0f;
			for (int i = 0; i < popupCount; i++)
			{
				if (popupOptions[i] != null)
				{
					widest = Mathf.Max(widest, DL.Measure(popupOptions[i], Style.fontSize, 0.03f));
				}
			}
			int visible = Math.Min(count, MaxPopupRows);
			int overflow = count - visible;
			float itemHeight = rowHeight + 2f;
			float height = itemHeight * visible + 10f;
			float below = popupAnchor.yMax + 6f;
			popupRect.height = height;
			float width = Mathf.Min(Mathf.Max(popupAnchor.width, widest + 58f), windowRect.width - 20f);
			popupRect.width = width;
			popupRect.x = Mathf.Max(windowRect.x + 8f, popupAnchor.xMax - width);
			popupRect.y = Mathf.Max(below + height > windowRect.yMax - 4f ? popupAnchor.y - 6f - height : below, windowRect.y + 4f);
			float open = Anim(popupId ^ OpenSalt, 1f, 14f);
			DL.clipOn = false;
			float ease = EaseOut(open);
			float alpha = DL.Alpha;
			DL.Alpha = ease;
			var r = new Rect(popupRect.x, popupRect.y - (1f - ease) * 6f, width, height);
			DL.Shadow(new Rect(r.x, r.y + 6f, r.width, r.height), 10f, 14f, cShadow);
			DL.RoundRect(r, 10f, cPopupBg);
			DL.RoundRectBorder(r, 10f, 1f, cBorder);
			int maxFirst = Math.Max(overflow, 0);
			bool outside = !MouseInWindow || !popupRect.Contains(Mouse);
			if (!outside && overflow >= 1 && ScrollInput != 0f)
			{
				popupScroll = Mathf.Clamp(popupScroll + ScrollInput * DeltaTime * -14f, 0f, maxFirst);
			}
			popupScroll = Mathf.Clamp(popupScroll, 0f, maxFirst);
			int first = Mathf.Clamp(Mathf.RoundToInt(popupScroll), 0, maxFirst);
			DL.clip = r;
			DL.clipOn = true;
			bool picked = false;
			float rowWidth = width - 10f - (overflow < 1 ? 0f : 6f);
			for (int i = 0; i < visible; i++)
			{
				int index = first + i;
				var row = new Rect(r.x + 5f, r.y + 5f + itemHeight * i, rowWidth, itemHeight);
				bool hovered = !outside && row.Contains(Mouse);
				int rowId = popupId ^ ((index + 1) * 7919);
				float hover = Anim(rowId, hovered ? 1f : 0f, 20f);
				int selected = popupSelected;
				if (hover > 0.01f)
				{
					DL.RoundRect(row, 6f, Fade(cHeaderActive, hover));
				}
				if (hovered)
				{
					HotId = rowId;
					if (MouseClicked)
					{
						popupResult = index;
						popupResultId = popupId;
						picked = true;
					}
				}
				if (popupOptions[index] != null)
				{
					DL.TextInRect(new Rect(row.x + 10f, row.y, rowWidth - 34f, itemHeight), popupOptions[index], index == selected ? cAccentBright : cText, Style.fontSize, 0f, index == selected ? 0.03f : 0f);
				}
				if (index == selected)
				{
					GrahamVRAdminIcons.Draw(DL, GrahamAdminIcon.Check, new Vector2(row.x + rowWidth - 14f, row.y + itemHeight * 0.5f), 12f, cAccentBright);
				}
			}
			if (overflow >= 1)
			{
				float track = height - 12f;
				float grab = Mathf.Max(14f, track * visible / popupCount);
				DL.RoundRect(new Rect(r.x + width - 7f, r.y + 6f + (float)first / maxFirst * (track - grab), 3f, grab), 1.5f, cScrollGrabHovered);
			}
			DL.clipOn = false;
			DL.Alpha = alpha;
			if (picked || (MouseClicked && outside && !popupAnchor.Contains(Mouse)))
			{
				popupId = 0;
			}
		}

		private void DrawTooltip()
		{
			// Rebuilt from native code (token 0x06001019, RVA 0x303DC00)
			if (tooltip == null) return;
			var smallFontSize = Style.smallFontSize;
			var num = DL.Measure(tooltip, smallFontSize);
			var local = (tooltipAt.x + 14f + System.Math.Min(num + 20f, 320f) > (windowRect.width + windowRect.x + -6f) ? windowRect.width + windowRect.x + -6f - System.Math.Min(num + 20f, 320f) : tooltipAt.x + 14f);
			var local2 = (smallFontSize + 14f + (tooltipAt.y + 18f) > (windowRect.height + windowRect.y + -6f) ? tooltipAt.y + -10f - (smallFontSize + 14f) : tooltipAt.y + 18f);
			DL.clipOn = false;
			DL.Shadow(new Rect(local, local2 + 4f, System.Math.Min(num + 20f, 320f), smallFontSize + 14f), 8f, 10f, cShadow);
			DL.RoundRect(new Rect(local, local2, System.Math.Min(num + 20f, 320f), smallFontSize + 14f), 8f, cPopupBg);
			DL.RoundRectBorder(new Rect(local, local2, System.Math.Min(num + 20f, 320f), smallFontSize + 14f), 8f, 1f, cBorder);
			DL.TextInRect(new Rect(local + 10f, local2, (System.Math.Min(num + 20f, 320f) + -20f < 0 ? 0 : System.Math.Min(num + 20f, 320f) + -20f), (smallFontSize + 14f < 0 ? 0 : smallFontSize + 14f)), tooltip, cText, smallFontSize, 0);
		}

		private Rect ItemRect(float width, float height, bool controlRow)
		{
			// Rebuilt from native code (token 0x0600101A, RVA 0x303EA0C)
			float num;
			float num2;
			float num3;
			if (!sameLine) {
				var num4 = cursorY;
				var local = contentX + indentX;
				if (!(!controlRow || !lastRowControl || !(!DL.Clipping || !(!(Mathf.Floor(num4 + Style.itemSpacing.y * -0.5f) >= DL.ClipRect.y) || !(Mathf.Floor(num4 + Style.itemSpacing.y * -0.5f) <= DL.ClipRect.y + DL.ClipRect.height))))) {
					DL.Rect(local, Mathf.Floor(num4 + Style.itemSpacing.y * -0.5f), contentX + contentWidth, Mathf.Floor(num4 + Style.itemSpacing.y * -0.5f) + 1f, cSeparator);
				}
				lastRowControl = controlRow;
				num2 = local;
				num3 = num4;
			} else {
				if (sameLineSpacing >= 0) {
					num = sameLineSpacing;
				} else {
					num = Style.itemSpacing.x;
				}
				sameLine = false;
				num2 = prevX + prevW + num;
				num3 = prevY;
			}
			prevX = num2;
			prevY = num3;
			prevW = width;
			prevH = height;
			LastItemRect = new Rect(num2, num3, width, height);
			LastItemHovered = false;
			cursorY = (cursorY > (num3 + height + Style.itemSpacing.y) ? cursorY : num3 + height + Style.itemSpacing.y);
			return new Rect(num2, num3, width, height);
		}

		private bool IsVisible(Rect r)
		{
			// Rebuilt from native code (token 0x0600101B, RVA 0x303F838)
			if (!DL.Clipping) {
				return true;
			}
			if (!(r.height + r.y > DL.ClipRect.y)) {
				return false;
			}
			return r.y < DL.ClipRect.y + DL.ClipRect.height;
		}

		private GrahamVRAdminText Load(string text)
		{
			// Rebuilt from native code (token 0x0600101C, RVA 0x303ED6C)
			return labelBuf.Clear().Append(text);
		}

		private static int LabelLength(string label)
		{
			// Rebuilt from native code (token 0x0600101D, RVA 0x3040408)
			int num;
			if (label == null) {
				num = 0;
			} else {
				var num2 = label.IndexOf("##", System.StringComparison.Ordinal);
				if (num2 >= 0) {
					num = num2;
				} else {
					num = label.Length;
				}
			}
			return num;
		}

		private static float Round(float value, int decimals)
		{
			// Rebuilt from native code (token 0x0600101E, RVA 0x3041238)
			float num;
			if (decimals < 0) {
				num = value;
			} else {
				num = (float)System.Math.Round((double)value, System.Math.Min(decimals, 6), System.MidpointRounding.AwayFromZero);
			}
			return num;
		}

		private static float NudgeStep(float min, float max, int decimals)
		{
			// Rebuilt from native code (token 0x0600101F, RVA 0x3041154)
			float num;
			var num2 = Mathf.Pow(10f, (float)-System.Math.Max((int)System.Math.Min(decimals, 6), 0));
			if (Mathf.Abs(max - min) / 50f < num2) {
				num = num2;
			} else {
				num = (float)System.Math.Round((double)(Mathf.Abs(max - min) / 50f), System.Math.Max((int)System.Math.Min(decimals, 6), 0), System.MidpointRounding.ToEven);
			}
			return num;
		}

		internal static Rect Inset(Rect r, float x, float y)
		{
			// Rebuilt from native code (token 0x06001020, RVA 0x30405B4)
			return new Rect(r.x + x, r.y + y, (r.width - (x + x) < 0 ? 0 : r.width - (x + x)), (r.height - (y + y) < 0 ? 0 : r.height - (y + y)));
		}

		internal static Rect Scale(Rect r, float k)
		{
			// Rebuilt from native code (token 0x06001021, RVA 0x3040A50)
			return new Rect(r.x + r.width * 0.5f - r.width * k * 0.5f, r.y + r.height * 0.5f - r.height * k * 0.5f, r.width * k, r.height * k);
		}

		internal static Rect Intersect(Rect a, Rect b)
		{
			// Rebuilt from native code (token 0x06001022, RVA 0x3042744)
			return new Rect((a.x > b.x ? a.x : b.x), (a.y > b.y ? a.y : b.y), (((a.width + a.x < b.width + b.x ? a.width + a.x : b.width + b.x) - (a.x > b.x ? a.x : b.x)) < 0 ? 0 : (a.width + a.x < b.width + b.x ? a.width + a.x : b.width + b.x) - (a.x > b.x ? a.x : b.x)), (((a.height + a.y < b.height + b.y ? a.height + a.y : b.height + b.y) - (a.y > b.y ? a.y : b.y)) < 0 ? 0 : (a.height + a.y < b.height + b.y ? a.height + a.y : b.height + b.y) - (a.y > b.y ? a.y : b.y)));
		}

		internal static Color32 Blend(Color32 c, float alpha)
		{
			// Rebuilt from native code (token 0x06001023, RVA 0x3042B68)
			c.a = (byte)Mathf.Clamp(c.a * alpha, 0f, 255f);
			return c;
		}

		private void CacheColors()
		{
			// Rebuilt from native code (token 0x06001024, RVA 0x303CDD0)
			var grahamVRAdminStyle = Style;
			cText = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.text);
			cTextDim = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.textDim);
			cTextMuted = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.textMuted);
			cFrame = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.frameBg);
			cFrameHovered = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.frameBgHovered);
			cFrameActive = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.frameBgActive);
			cFieldBorder = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.fieldBorder);
			cButton = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.button);
			cButtonHovered = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.buttonHovered);
			cButtonActive = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.buttonActive);
			cHeader = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.header);
			cHeaderHovered = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.headerHovered);
			cHeaderActive = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.headerActive);
			cAccent = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.accent);
			cAccentBright = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.accentBright);
			cAccentDark = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.accentDark);
			cTrack = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.track);
			cKnob = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.knob);
			cIcon = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.icon);
			cSeparator = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.separator);
			cBorder = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.border);
			cScrollBg = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.scrollbarBg);
			cScrollGrab = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.scrollbarGrab);
			cScrollGrabHovered = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.scrollbarGrabHovered);
			cPlot = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.plot);
			cPopupBg = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.popupBg);
			cChildBg = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.childBg);
			cGood = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.good);
			cWarning = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.warning);
			cError = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.error);
			cShadow = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.shadow);
			cCardBg = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.cardBg);
			cCardBorder = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.cardBorder);
			cWindowBg = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.windowBg);
			cSidebarBg = GrahamVRAdminDrawList.ToVertex(grahamVRAdminStyle.sidebarBg);
			cWhite = new Color32(0xFF, 0xFF, 0xFF, 0xFF);
		}

		public GrahamVRAdminGui()
		{
			// Rebuilt from native code (token 0x06001025, RVA 0x3042C00)
			Fmt = new GrahamVRAdminText(0x80);
			labelBuf = new GrahamVRAdminText(0x80);
			valueBuf = new GrahamVRAdminText(0x80);
			idStack = new int[32];
			disabledStack = new bool[16];
			children = new ChildFrame[8];
			scrolls = new Dictionary<int, float>();
			scrollTargets = new Dictionary<int, float>();
			openStates = new Dictionary<int, bool>();
			anims = new Dictionary<int, AnimSlot>();
			staleAnims = new List<int>();
			AnimationsEnabled = true;
			BaseAlpha = 1f;
			popupResult = -1;
		}
	}
}
