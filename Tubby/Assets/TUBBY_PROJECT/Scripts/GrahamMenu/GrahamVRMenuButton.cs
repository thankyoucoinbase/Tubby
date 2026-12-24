using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GrahamVR.Company
{
	[RequireComponent(typeof(BoxCollider))]
	public class GrahamVRMenuButton : MonoBehaviour
	{
		public enum Style
		{
			Tab = 0,
			Primary = 1,
			Card = 2
		}

		[Header("Hand Trigger")]
		public string HandTag;

		public float pressCooldown;

		[Header("Look")]
		public Style style;

		public TMP_Text label;

		public Image fill;

		public Image border;

		public Image glow;

		public Image underline;

		[SerializeField]
		private Material labelMaterial;

		[SerializeField]
		private Material labelGlowMaterial;

		[Header("Data")]
		public string value;

		[Header("Events")]
		public UnityEvent onPressed;

		[HideInInspector]
		public GrahamVRMenu menu;

		[SerializeField]
		[HideInInspector]
		internal bool interactable;

		[SerializeField]
		[HideInInspector]
		internal bool selected;

		[SerializeField]
		[HideInInspector]
		private bool danger;

		[SerializeField]
		[HideInInspector]
		private Color accent;

		private int handsInside;

		private float nextPressTime;

		private float hoverT;

		private float selectT;

		private float flashT;

		private float enabledT;

		internal bool animating;

		public Func<bool> PressGate { get; set; }

		public Action<bool> PressFeedback { get; set; }

		public Color Accent
		{
			get
			{
				// Rebuilt from native code (token 0x0600142D, RVA 0x30ABE10)
				return accent;
			}
			set
			{
				// Rebuilt from native code (token 0x0600142E, RVA 0x30ABE1C)
				accent = value;
				animating = true;
			}
		}

		public bool Interactable
		{
			get
			{
				// Rebuilt from native code (token 0x0600142F, RVA 0x30ABE30)
				return interactable;
			}
			set
			{
				// Rebuilt from native code (token 0x06001430, RVA 0x30ABE38)
				interactable = value;
				animating = true;
			}
		}

		public bool Selected
		{
			get
			{
				// Rebuilt from native code (token 0x06001431, RVA 0x30ABE48)
				return selected;
			}
			set
			{
				// Rebuilt from native code (token 0x06001432, RVA 0x30AAFE4)
				selected = value;
				animating = true;
			}
		}

		public bool Danger
		{
			get
			{
				// Rebuilt from native code (token 0x06001433, RVA 0x30ABE50)
				return danger;
			}
			set
			{
				// Rebuilt from native code (token 0x06001434, RVA 0x30ABE58)
				danger = value;
				animating = true;
			}
		}

		public void SetLabelMaterials(Material normal, Material glowing)
		{
			// Rebuilt from native code (token 0x06001435, RVA 0x30ABE68)
			labelMaterial = normal;
			labelGlowMaterial = glowing;
		}

		public void MousePress()
		{
			// Rebuilt from native code (token 0x06001436, RVA 0x30ABE98)
			if (!interactable) return;
			if (Time.unscaledTime < nextPressTime) return;
			if (menu != null) {
				if (!menu.TryBeginPress()) return;
			}
			if (!(menu != null || (object)PressGate == null)) {
				if (!PressGate.Invoke()) return;
			}
			flashT = 1f;
			animating = true;
			nextPressTime = Time.unscaledTime + pressCooldown;
			GrahamVRUISound.Play(this.transform.position);
			if (menu == null) {
				PressFeedback?.Invoke(false);
			} else {
				menu.PlayPressFeedback(false);
			}
			onPressed.Invoke();
		}

		private void OnTriggerEnter(Collider other)
		{
			// Rebuilt from native code (token 0x06001437, RVA 0x30AC030)
			if (String.IsNullOrEmpty(HandTag)) return;
			if (!other.CompareTag(HandTag)) return;
			animating = true;
			handsInside = handsInside + 1;
			if (!interactable) return;
			if (Time.unscaledTime < nextPressTime) return;
			if (menu != null) {
				if (!menu.TryBeginPress()) return;
			}
			if (!(menu != null || (object)PressGate == null)) {
				if (!PressGate.Invoke()) return;
			}
			flashT = 1f;
			nextPressTime = Time.unscaledTime + pressCooldown;
			GrahamVRUISound.Play(this.transform.position);
			if (menu == null) {
				PressFeedback?.Invoke(GrahamVRMenuButton.IsLeftHand(other));
			} else {
				menu.PlayPressFeedback(GrahamVRMenuButton.IsLeftHand(other));
			}
			onPressed.Invoke();
		}

		private void OnTriggerExit(Collider other)
		{
			// Rebuilt from native code (token 0x06001438, RVA 0x30AC31C)
			if (String.IsNullOrEmpty(HandTag)) return;
			if (!other.CompareTag(HandTag)) return;
			animating = true;
			handsInside = System.Math.Max((int)(handsInside - 1), 0);
		}

		public void SnapVisuals()
		{
			// Rebuilt from native code (token 0x06001439, RVA 0x30AC37C)
			float num;
			if (handsInside < 1) {
				num = 0;
			} else {
				num = (!interactable ? 0 : 1f);
			}
			flashT = 0f;
			hoverT = num;
			selectT = (!selected ? 0 : 1f);
			enabledT = (!interactable ? 0 : 1f);
			ApplyVisuals(true);
			animating = false;
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x0600143A, RVA 0x30ACA94)
			handsInside = 0;
			SnapVisuals();
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x0600143B, RVA 0x30ACA9C)
			handsInside = 0;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600143C, RVA 0x30ACAA4)
			if (!animating) return;
			var unscaledDeltaTime = Time.unscaledDeltaTime;
			var local = (!interactable ? 0 : 1f);
			var local2 = ((!interactable || handsInside < 1) ? 0 : 1f);
			var local3 = (!selected ? 0 : 1f);
			hoverT = (!(Mathf.Abs(local2 - hoverT) <= unscaledDeltaTime * 12f) ? hoverT + (!(local2 - hoverT >= 0) ? -(unscaledDeltaTime * 12f) : unscaledDeltaTime * 12f) : local2);
			selectT = (!(Mathf.Abs(local3 - selectT) <= unscaledDeltaTime * 12f) ? selectT + (!(local3 - selectT >= 0) ? -(unscaledDeltaTime * 12f) : unscaledDeltaTime * 12f) : local3);
			enabledT = (!(Mathf.Abs(local - enabledT) <= unscaledDeltaTime * 12f) ? enabledT + (!(local - enabledT >= 0) ? -(unscaledDeltaTime * 12f) : unscaledDeltaTime * 12f) : local);
			var unscaledDeltaTime2 = Time.unscaledDeltaTime;
			flashT = (!(Mathf.Abs(0 - flashT) <= unscaledDeltaTime2 * 4f) ? flashT + (!(0 - flashT >= 0) ? -(unscaledDeltaTime2 * 4f) : unscaledDeltaTime2 * 4f) : 0);
			ApplyVisuals(false);
			bool num;
			if (hoverT != local2 || selectT != local3 || enabledT != local) {
				num = true;
			} else {
				num = flashT > 0;
			}
			animating = num;
		}

		private void ApplyVisuals(bool forceMaterial)
		{
			// Rebuilt from native code (token 0x0600143D, RVA 0x30AC3E8)
			float b;
			float a;
			float r;
			float g;
			float num14;
			float num15 = default;
			float num16 = default;
			float num17 = default;
			float num18 = default;
			float num19 = default;
			float num20 = default;
			float r_3 = default;
			float g_3 = default;
			float b_3 = default;
			float a_3 = default;
			float num21 = default;
			float num22 = default;
			float num23 = default;
			float num24 = default;
			float num25 = default;
			float num26 = default;
			var local = (hoverT > selectT ? hoverT : selectT);
			var local2 = (enabledT < 0 ? 0.3f : (enabledT > 1f ? 1f : enabledT) * 0.7f + 0.3f);
			if (!(accent.a > 0)) {
				b = GrahamVRMenuTheme.Cyan.b;
				a = GrahamVRMenuTheme.Cyan.a;
				r = GrahamVRMenuTheme.Cyan.r;
				g = GrahamVRMenuTheme.Cyan.g;
			} else {
				b = accent.b;
				a = 1f;
				r = accent.r;
				g = accent.g;
			}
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
			float num11;
			float num12;
			float b_2;
			float a_2;
			float r_2;
			float g_2;
			float num13;
			if (!danger) {
				var num27 = b;
				var num28 = a;
				var num29 = r;
				var num30 = g;
				if (!(accent.a > 0)) {
					num12 = num28;
					num11 = num27;
					num10 = num30;
					num9 = num29;
					b_2 = GrahamVRMenuTheme.CyanBright.b;
					a_2 = GrahamVRMenuTheme.CyanBright.a;
					r_2 = GrahamVRMenuTheme.CyanBright.r;
					g_2 = GrahamVRMenuTheme.CyanBright.g;
					num16 = num12;
					num15 = num11;
					num14 = num10;
					num13 = num9;
					num17 = b_2;
					num18 = a_2;
					num19 = r_2;
					num20 = g_2;
					r_3 = GrahamVRMenuTheme.CyanSoft.r;
					g_3 = GrahamVRMenuTheme.CyanSoft.g;
					b_3 = GrahamVRMenuTheme.CyanSoft.b;
					a_3 = GrahamVRMenuTheme.CyanSoft.a;
				} else {
					num4 = num28;
					num3 = num27;
					num2 = num30;
					num = num29;
					num5 = b + (1f - b) * 0.45f;
					num6 = a + (1f - a) * 0.45f;
					num7 = r + (1f - r) * 0.45f;
					num8 = g + (1f - g) * 0.45f;
					num16 = num4;
					num15 = num3;
					num14 = num2;
					num13 = num;
					num17 = num5;
					num18 = num6;
					num19 = num7;
					num20 = num8;
					r_3 = r + (0f - r) * 0.15f;
					g_3 = g + (0f - g) * 0.15f;
					b_3 = b + (0 - b) * 0.15f;
					a_3 = a + (1f - a) * 0.15f;
				}
			} else {
				var b_4 = GrahamVRMenuTheme.Error.b;
				var a_4 = GrahamVRMenuTheme.Error.a;
				var r_4 = GrahamVRMenuTheme.Error.r;
				var g_4 = GrahamVRMenuTheme.Error.g;
				if (!(accent.a > 0)) {
					num12 = GrahamVRMenuTheme.Error.a;
					num11 = GrahamVRMenuTheme.Error.b;
					num10 = GrahamVRMenuTheme.Error.g;
					num9 = GrahamVRMenuTheme.Error.r;
					b_2 = b_4;
					a_2 = a_4;
					r_2 = r_4;
					g_2 = g_4;
					num16 = num12;
					num15 = num11;
					num14 = num10;
					num13 = num9;
					num17 = b_2;
					num18 = a_2;
					num19 = r_2;
					num20 = g_2;
					r_3 = GrahamVRMenuTheme.CyanSoft.r;
					g_3 = GrahamVRMenuTheme.CyanSoft.g;
					b_3 = GrahamVRMenuTheme.CyanSoft.b;
					a_3 = GrahamVRMenuTheme.CyanSoft.a;
				} else {
					num4 = GrahamVRMenuTheme.Error.a;
					num3 = GrahamVRMenuTheme.Error.b;
					num2 = GrahamVRMenuTheme.Error.g;
					num = GrahamVRMenuTheme.Error.r;
					num5 = b_4;
					num6 = a_4;
					num7 = r_4;
					num8 = g_4;
					num16 = num4;
					num15 = num3;
					num14 = num2;
					num13 = num;
					num17 = num5;
					num18 = num6;
					num19 = num7;
					num20 = num8;
					r_3 = r + (0f - r) * 0.15f;
					g_3 = g + (0f - g) * 0.15f;
					b_3 = b + (0 - b) * 0.15f;
					a_3 = a + (1f - a) * 0.15f;
				}
			}
			if (style == Style.Primary) {
				GrahamVRMenuButton.SetColor(fill, new Color(num13, num14, num15, num16), local2 * (hoverT * 0.1f + selectT * 0.32f + flashT * 0.25f));
				GrahamVRMenuButton.SetColor(border, new Color(num13, num14, num15, num16), local2);
				GrahamVRMenuButton.SetColor(glow, new Color(num13, num14, num15, num16), local2 * (hoverT * 0.3f + 0.12f + selectT * 0.35f + flashT * 0.4f));
				num21 = num13 + (num19 - num13) * (local < 0 ? 0 : (local > 1f ? 1f : local));
				num22 = num14 + (num20 - num14) * (local < 0 ? 0 : (local > 1f ? 1f : local));
				num23 = num14 + (num20 - num14) * (local < 0 ? 0 : (local > 1f ? 1f : local));
				num24 = num15 + (num17 - num15) * (local < 0 ? 0 : (local > 1f ? 1f : local));
				num25 = num16 + (num18 - num16) * (local < 0 ? 0 : (local > 1f ? 1f : local));
				num26 = num16 + (num18 - num16) * (local < 0 ? 0 : (local > 1f ? 1f : local));
				GrahamVRMenuButton.SetColor(label, new Color(num21, num23, num24, num26), local2);
				return;
			}
			if (style != Style.Tab) {
				var a_5 = GrahamVRMenuTheme.Line.a;
				GrahamVRMenuButton.SetColor(fill, new Color(num13, num14, num15, num16), local2 * (local * 0.07f + 0.035f + flashT * 0.2f));
				GrahamVRMenuButton.SetColor(border, new Color(r + (local < 0 ? 0 : (local > 1f ? 1f : local)) * (num13 - r), g + (local < 0 ? 0 : (local > 1f ? 1f : local)) * (num14 - g), b + (local < 0 ? 0 : (local > 1f ? 1f : local)) * (num15 - b), a_5 + (local < 0 ? 0 : (local > 1f ? 1f : local)) * (num16 - a_5)), local2 * (a_5 + (local < 0 ? 0 : (local > 1f ? 1f : local)) * (1f - a_5)));
				GrahamVRMenuButton.SetColor(glow, new Color(num13, num14, num15, num16), local2 * (local * 0.3f + flashT * 0.35f));
				num21 = r_3 + (num13 - r_3) * (local < 0 ? 0 : (local > 1f ? 1f : local));
				num22 = g_3 + (num14 - g_3) * (local < 0 ? 0 : (local > 1f ? 1f : local));
				num23 = g_3 + (num14 - g_3) * (local < 0 ? 0 : (local > 1f ? 1f : local));
				num24 = b_3 + (local < 0 ? 0 : (local > 1f ? 1f : local)) * (num15 - b_3);
				num26 = a_3 + (local < 0 ? 0 : (local > 1f ? 1f : local)) * (num16 - a_3);
				GrahamVRMenuButton.SetColor(label, new Color(num21, num23, num24, num26), local2);
				return;
			}
			GrahamVRMenuButton.SetColor(label, new Color(r_3 + (num13 - r_3) * (local < 0 ? 0 : (local > 1f ? 1f : local)), g_3 + (num14 - g_3) * (local < 0 ? 0 : (local > 1f ? 1f : local)), b_3 + (local < 0 ? 0 : (local > 1f ? 1f : local)) * (num15 - b_3), a_3 + (local < 0 ? 0 : (local > 1f ? 1f : local)) * (num16 - a_3)), local2);
			GrahamVRMenuButton.SetColor(underline, new Color(num13, num14, num15, num16), local2 * selectT);
			GrahamVRMenuButton.SetColor(fill, new Color(num13, num14, num15, num16), local2 * (hoverT * 0.06f + flashT * 0.15f));
			if (label == null) return;
			if (labelMaterial == null) return;
			if (labelGlowMaterial == null) return;
			var local3 = (selectT > 0.5f ? labelGlowMaterial : labelMaterial);
			if (forceMaterial) {
				label.fontSharedMaterial = local3;
				return;
			}
			if (label.fontSharedMaterial == local3) return;
			label.fontSharedMaterial = local3;
		}

		private static void SetColor(Graphic graphic, Color color, float alpha)
		{
			// Rebuilt from native code (token 0x0600143E, RVA 0x30ACBF4)
			if (graphic == null) return;
			graphic.color = new Color(color.r, color.g, color.b, alpha);
		}

		private static bool IsLeftHand(Collider other)
		{
			// Rebuilt from native code (token 0x0600143F, RVA 0x30AC224)
			bool flag;
			var text = other.name.ToLowerInvariant();
			if (!text.Contains("left")) {
				if (!text.EndsWith(".l")) {
					var num = LayerMask.NameToLayer("Left");
					if (num < 0) {
						flag = false;
						return flag;
					}
					flag = other.gameObject.layer == num;
					return flag;
				}
			}
			flag = true;
			return flag;
		}

		public GrahamVRMenuButton()
		{
			// Rebuilt from native code (token 0x06001440, RVA 0x30ACCD8)
			HandTag = "HandTag";
			pressCooldown = 0.3f; style = Style.Card;
			onPressed = new UnityEvent();
			accent.b = 0f; accent.a = 0f;
			interactable = true;
			accent.r = 0f; accent.g = 0f;
			enabledT = 1f;
			animating = true;
		}
	}
}
