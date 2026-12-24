using TMPro;
using UnityEngine;

namespace GrahamVR.Admin
{
	public sealed class GrahamAdminFont
	{
		internal struct Glyph
		{
			public bool valid;

			public bool visible;

			public float x0;

			public float yTop;

			public float x1;

			public float yBottom;

			public float u0;

			public float vTop;

			public float u1;

			public float vBottom;

			public float advance;
		}

		internal const int EllipsisIndex = 128;

		internal const char Ellipsis = '…';

		internal readonly Glyph[] glyphs;

		private float unit;

		public bool Valid { get; private set; }

		public float Ascent { get; private set; }

		public float Descent { get; private set; }

		public float CapHeight { get; private set; }

		public float LineHeight { get; private set; }

		public Texture Atlas { get; private set; }

		public static GrahamAdminFont Create(TMP_FontAsset asset)
		{
			// Rebuilt from native code (token 0x06000F67, RVA 0x3039724)
			var font = new GrahamAdminFont();
			if (asset == null || asset.atlasTexture == null || asset.characterTable == null)
			{
				return font;
			}
			var faceInfo = asset.faceInfo;
			font.Atlas = asset.atlasTexture;
			font.Begin(faceInfo.pointSize, faceInfo.scale, faceInfo.ascentLine, faceInfo.descentLine, faceInfo.lineHeight, faceInfo.capLine);
			int padding = asset.atlasPadding;
			int atlasWidth = asset.atlasWidth > 0 ? asset.atlasWidth : asset.atlasTexture.width;
			int atlasHeight = asset.atlasHeight > 0 ? asset.atlasHeight : asset.atlasTexture.height;
			foreach (var character in asset.characterTable)
			{
				if (character == null || character.glyph == null)
				{
					continue;
				}
				var metrics = character.glyph.metrics;
				var rect = character.glyph.glyphRect;
				font.AddGlyph(character.unicode, metrics.horizontalBearingX, metrics.horizontalBearingY, metrics.horizontalAdvance, rect.x, rect.y, rect.width, rect.height, padding, atlasWidth, atlasHeight);
			}
			font.Finish();
			return font;
		}

		internal void Begin(float pointSize, float scale, float ascent, float descent, float lineHeight, float capLine)
		{
			// Rebuilt from native code (token 0x06000F68, RVA 0x3039C00)
			unit = (scale > 0f ? scale : 1f) / (pointSize > 0f ? pointSize : 1f);
			Ascent = unit * ascent;
			Descent = unit * descent;
			CapHeight = capLine > 0f ? unit * capLine : unit * ascent * 0.72f;
			LineHeight = unit * lineHeight;
		}

		internal void AddGlyph(uint code, float bearingX, float bearingY, float advance, float rx, float ry, float rw, float rh, float pad, float atlasWidth, float atlasHeight)
		{
			// Rebuilt from native code (token 0x06000F69, RVA 0x3039C58)
			if (code >= 128 && code != Ellipsis)
			{
				return;
			}
			float x0 = (bearingX - pad) * unit;
			float yTop = (bearingY + pad) * unit;
			ref Glyph glyph = ref glyphs[code < 128 ? (int)code : EllipsisIndex];
			glyph.valid = true;
			glyph.visible = rw > 0f && rh > 0f;
			glyph.x0 = x0;
			glyph.yTop = yTop;
			glyph.advance = advance * unit;
			glyph.x1 = x0 + (pad + pad + rw) * unit;
			glyph.yBottom = yTop - (pad + pad + rh) * unit;
			glyph.u0 = (rx - pad) / atlasWidth;
			glyph.vTop = (ry + rh + pad) / atlasHeight;
			glyph.u1 = (rx + rw + pad) / atlasWidth;
			glyph.vBottom = (ry - pad) / atlasHeight;
		}

		internal void Finish()
		{
			// Rebuilt from native code (token 0x06000F6A, RVA 0x3039D44)
			Valid = glyphs[63].valid;
		}

		internal Glyph Get(char c)
		{
			// Rebuilt from native code (token 0x06000F6B, RVA 0x3039D74)
			int index = c < 128 ? c : (c == Ellipsis ? EllipsisIndex : '?');
			return glyphs[index].valid ? glyphs[index] : glyphs['?'];
		}

		public GrahamAdminFont()
		{
			// Rebuilt from native code (token 0x06000F6C, RVA 0x3039B9C)
			glyphs = new Glyph[0x81];
		}
	}
}
