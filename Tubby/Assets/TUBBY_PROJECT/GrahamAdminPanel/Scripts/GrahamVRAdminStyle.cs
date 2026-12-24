using System;
using UnityEngine;

namespace GrahamVR.Admin
{
	[Serializable]
	public class GrahamVRAdminStyle
	{
		[Header("Window")]
		public Color windowBg;

		public Color sidebarBg;

		public Color cardBg;

		public Color cardBorder;

		public Color titleBg;

		public Color statusBg;

		public Color border;

		public Color separator;

		public Color shadow;

		[Header("Text")]
		public Color text;

		public Color textDim;

		public Color textMuted;

		public Color good;

		public Color warning;

		public Color error;

		[Header("Widgets")]
		public Color frameBg;

		public Color frameBgHovered;

		public Color frameBgActive;

		public Color fieldBorder;

		public Color button;

		public Color buttonHovered;

		public Color buttonActive;

		public Color header;

		public Color headerHovered;

		public Color headerActive;

		public Color accent;

		public Color accentBright;

		public Color accentDark;

		public Color track;

		public Color knob;

		public Color icon;

		public Color scrollbarBg;

		public Color scrollbarGrab;

		public Color scrollbarGrabHovered;

		public Color plot;

		public Color popupBg;

		public Color childBg;

		[Header("Effects")]
		public Color particle;

		public Color pointerRay;

		public Color cursor;

		[Header("Metrics")]
		public float fontSize;

		public float smallFontSize;

		public float titleFontSize;

		public Vector2 windowPadding;

		public Vector2 framePadding;

		public Vector2 itemSpacing;

		[Range(0.3f, 0.7f)]
		public float itemWidthFraction;

		public float indent;

		public float rowHeight;

		public float controlHeight;

		public float scrollbarSize;

		public float grabMinSize;

		public float windowRadius;

		public float cardRadius;

		public float controlRadius;

		public Vector2 cardPadding;

		public float titleBarHeight;

		public float statusBarHeight;

		public float sidebarWidth;

		public GrahamVRAdminStyle()
		{
			// Rebuilt from native code (token 0x06001104, RVA 0x3052124)
			windowBg = new Color(0.0627451f, 0.0627451f, 0.07450981f, 0.96862745f); sidebarBg = new Color(0.08627451f, 0.08627451f, 0.101960786f, 1f);
			cardBg = new Color(0.09019608f, 0.09019608f, 0.105882354f, 1f); cardBorder = new Color(0.1254902f, 0.1254902f, 0.14901961f, 1f);
			itemSpacing = new Vector2 { x = 8f, y = 6f };
			titleBg = new Color(0.11764706f, 0.101960786f, 0.20392157f, 0.9607843f); statusBg = new Color(0.050980393f, 0.050980393f, 0.0627451f, 0.9019608f);
			border = new Color(0.14901961f, 0.14901961f, 0.1764706f, 1f); separator = new Color(0.12941177f, 0.12941177f, 0.15294118f, 1f);
			shadow = new Color(0f, 0f, 0f, 0.5882353f); text = new Color(0.9254902f, 0.9254902f, 0.94509804f, 1f);
			textDim = new Color(0.54509807f, 0.54509807f, 0.58431375f, 1f); textMuted = new Color(0.36078432f, 0.36078432f, 0.4f, 1f);
			good = new Color(0.27450982f, 0.8392157f, 0.54901963f, 1f); warning = new Color(0.9607843f, 0.7176471f, 0.2901961f, 1f);
			error = new Color(1f, 0.3529412f, 0.4f, 1f); frameBg = new Color(0.11764706f, 0.11764706f, 0.13725491f, 1f);
			frameBgHovered = new Color(0.14117648f, 0.14117648f, 0.16470589f, 1f); frameBgActive = new Color(0.16470589f, 0.16470589f, 0.19607843f, 1f);
			fieldBorder = new Color(0.17254902f, 0.17254902f, 0.20392157f, 1f); button = new Color(0.1254902f, 0.1254902f, 0.14901961f, 1f);
			buttonHovered = new Color(0.16078432f, 0.16078432f, 0.1882353f, 1f); buttonActive = new Color(0.22745098f, 0.19607843f, 0.4392157f, 1f);
			header = new Color(0.13333334f, 0.13333334f, 0.15686275f, 1f); headerHovered = new Color(0.10980392f, 0.10980392f, 0.12941177f, 1f);
			headerActive = new Color(0.15686275f, 0.15686275f, 0.1882353f, 1f); accent = new Color(0.42352942f, 0.36078432f, 1f, 1f);
			accentBright = new Color(0.5882353f, 0.5411765f, 1f, 1f); accentDark = new Color(0.32156864f, 0.2509804f, 0.9411765f, 1f);
			track = new Color(0.16470589f, 0.16470589f, 0.19607843f, 1f); knob = new Color(1f, 1f, 1f, 1f);
			icon = new Color(0.4392157f, 0.4392157f, 0.47843137f, 1f); scrollbarBg = new Color(1f, 1f, 1f, 0.023529412f);
			scrollbarGrab = new Color(0.23529412f, 0.23529412f, 0.27450982f, 1f); scrollbarGrabHovered = new Color(0.32941177f, 0.32941177f, 0.3764706f, 1f);
			plot = new Color(0.49019608f, 0.42745098f, 1f, 1f); popupBg = new Color(0.09411765f, 0.09411765f, 0.11372549f, 0.9882353f);
			childBg = new Color(0.06666667f, 0.06666667f, 0.078431375f, 1f); particle = new Color(0.54901963f, 0.47058824f, 1f, 0.11764706f);
			titleFontSize = 17f;
			pointerRay = new Color(0.6666667f, 0.627451f, 1f, 0.8627451f); cursor = new Color(1f, 1f, 1f, 1f);
			fontSize = 13.5f; smallFontSize = 12f;
			windowPadding = new Vector2(14f, 12f); framePadding = new Vector2(10f, 7f);
			itemWidthFraction = 0.5f; indent = 14f; rowHeight = 38f; controlHeight = 28f;
			scrollbarSize = 4f; grabMinSize = 14f; windowRadius = 16f; cardRadius = 12f;
			titleBarHeight = 38f;
			controlRadius = 8f;
			cardPadding = new Vector2(14f, 4f);
			sidebarWidth = 190f;
		}
	}
}
