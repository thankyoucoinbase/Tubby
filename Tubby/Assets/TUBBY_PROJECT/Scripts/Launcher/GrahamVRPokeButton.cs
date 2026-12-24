using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.XR;

namespace GrahamVR.Networking
{
	[RequireComponent(typeof(BoxCollider))]
	public class GrahamVRPokeButton : MonoBehaviour
	{
		public UnityEvent OnPressed;

		[Header("Look")]
		public Graphic Border;

		public Graphic Fill;

		public Color Idle;

		public Color Hover;

		public Color FillIdle;

		public Color FillHover;

		public Color FillPress;

		public Graphic Glow;

		public float GlowIdle;

		public float GlowHoverAlpha;

		public Graphic Label;

		public Color LabelIdle;

		public Color LabelHover;

		[Header("Press")]
		public float Cooldown;

		public AudioSource Audio;

		public AudioClip PressSound;

		public bool Interactable;

		private float nextPress;

		private float flash;

		private readonly HashSet<Collider> hands;

		private const float ArmDelay = 0.4f;

		private const float AnyPressGap = 0.25f;

		private float armedAt;

		private BoxCollider box;

		private static float anyPressUntil;

		private float laserHoverUntil;

		public static float HandOnUiUntil { get; private set; }

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000C07, RVA 0x2FD9FC8)
			GetComponent<BoxCollider>().isTrigger = true;
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000C08, RVA 0x2FDA024)
			hands.Clear();
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000C0B, RVA 0x2FDA110)
			armedAt = Time.unscaledTime + 0.4f;
		}

		private void OnTriggerEnter(Collider other)
		{
			// Rebuilt from native code (token 0x06000C0C, RVA 0x2FDA138)
			if (!other.CompareTag("HandTag")) return;
			var count = hands.Count;
			hands.Add(other);
			GrahamVRPokeButton.HandOnUiUntil = Time.unscaledTime + 0.3f;
			if (count != 0) return;
			if (Time.unscaledTime < armedAt) return;
			if (Time.unscaledTime < GrahamVRPokeButton.anyPressUntil) return;
			if (!Interactable) return;
			if (Time.unscaledTime < nextPress) return;
			GrahamVRPokeButton.anyPressUntil = Time.unscaledTime + 0.25f;
			flash = 1f;
			nextPress = Time.unscaledTime + Cooldown;
			GrahamVRUISound.Play(this.transform.position);
			GrahamVRPokeButton.Buzz(other.transform.position);
			if (OnPressed == null) return;
			OnPressed.Invoke();
		}

		private void OnTriggerExit(Collider other)
		{
			// Rebuilt from native code (token 0x06000C0D, RVA 0x2FDA4E8)
			hands.Remove(other);
		}

		public void LaserHover()
		{
			// Rebuilt from native code (token 0x06000C0E, RVA 0x2FDA540)
			laserHoverUntil = Time.unscaledTime + 0.1f;
		}

		public void LaserPress()
		{
			// Rebuilt from native code (token 0x06000C0F, RVA 0x2FDA568)
			if (!Interactable) return;
			if (Time.unscaledTime < nextPress) return;
			flash = 1f;
			nextPress = Time.unscaledTime + Cooldown;
			GrahamVRUISound.Play(this.transform.position);
			if (OnPressed == null) return;
			OnPressed.Invoke();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000C10, RVA 0x2FDA5E8)
			bool flag = default;
			ref float grahamVRPokeButton = ref Idle.b;
			ref float grahamVRPokeButton2 = ref Idle.a;
			ref float grahamVRPokeButton3 = ref Idle.g;
			float num = default;
			ref float grahamVRPokeButton4 = ref LabelIdle.b;
			ref float grahamVRPokeButton5 = ref LabelIdle.a;
			ref float grahamVRPokeButton6 = ref LabelIdle.g;
			var hashSet = hands;
			hashSet.RemoveWhere(h => {
				bool flag = default;
				if (h == null || !h.enabled) {
					flag = true;
				} else {
					flag = !h.gameObject.activeInHierarchy;
				}
				return flag;
			});
			if (!(hands.Count < 1)) {
				Bounds b = default;
				if (box == null) {
					box = GetComponent<BoxCollider>();
				}
				b = box.bounds;
				b.Expand(0.1f);
				hands.RemoveWhere(h => {
					bool num = default;
					var bounds = h.bounds;
					if (b.center.x - b.extents.x <= bounds.center.x + bounds.extents.x) {
						if (!(b.center.x + b.extents.x >= bounds.center.x - bounds.extents.x)) {
							num = true;
						} else if (!(b.center.y - b.extents.y <= bounds.center.y + bounds.extents.y)) {
							num = true;
						} else if (!(b.center.y + b.extents.y >= bounds.center.y - bounds.extents.y)) {
							num = true;
						} else {
							num = (b.center.z + b.extents.z >= bounds.center.z - bounds.extents.z ? (!(b.center.z - b.extents.z <= bounds.center.z + bounds.extents.z)) : true);
						}
					} else {
						num = true;
					}
					return num;
				});
			}
			if (!(hands.Count < 1)) {
				GrahamVRPokeButton.HandOnUiUntil = Time.unscaledTime + 0.3f;
			}
			if ((hands.Count > 0) || !(!(Time.unscaledTime < laserHoverUntil))) {
				flag = Interactable;
			} else {
				flag = false;
			}
			var unscaledDeltaTime = Time.unscaledDeltaTime;
			var local3 = (!Interactable ? 0.35f : 1f);
			flash = (!(Mathf.Abs(0 - flash) <= unscaledDeltaTime * 3f) ? flash + (!(0 - flash >= 0) ? -(unscaledDeltaTime * 3f) : unscaledDeltaTime * 3f) : 0);
			float r;
			if (Border != null) {
				if (!flag) {
					grahamVRPokeButton = ref Idle.b;
					grahamVRPokeButton2 = ref Idle.a;
					r = Idle.r;
					grahamVRPokeButton3 = ref Idle.g;
				} else {
					grahamVRPokeButton = ref Hover.b;
					grahamVRPokeButton2 = ref Hover.a;
					r = Hover.r;
					grahamVRPokeButton3 = ref Hover.g;
				}
				var graphic = Border;
				var local4 = r;
				var local5 = grahamVRPokeButton3;
				var local6 = grahamVRPokeButton;
				var local7 = local3 * grahamVRPokeButton2;
				var unscaledDeltaTime2 = Time.unscaledDeltaTime;
				graphic.color = GrahamVRPokeButton.Settle(graphic.color, new Color(local4, local5, local6, local7), unscaledDeltaTime2 * 14f);
			}
			float b2;
			float a;
			float r_2;
			float g;
			if (Fill != null) {
				if (!flag) {
					b2 = FillIdle.b;
					a = FillIdle.a;
					r_2 = FillIdle.r;
					g = FillIdle.g;
				} else {
					b2 = FillHover.b;
					a = FillHover.a;
					r_2 = FillHover.r;
					g = FillHover.g;
				}
				Fill.color = new Color(r_2 + (flash < 0 ? 0 : (flash > 1f ? 1f : flash)) * (FillPress.r - r_2), g + (flash < 0 ? 0 : (flash > 1f ? 1f : flash)) * (FillPress.g - g), b2 + (FillPress.b - b2) * (flash < 0 ? 0 : (flash > 1f ? 1f : flash)), a + (FillPress.a - a) * (flash < 0 ? 0 : (flash > 1f ? 1f : flash)));
			}
			float local2;
			float num2;
			float b_2;
			if (Glow != null) {
				var color = Glow.color;
				var local8 = local3 * (!flag ? GlowIdle : GlowHoverAlpha) + flash * 0.3f;
				if (Mathf.Abs(color.a - local8) < 0.002f) {
					num = Mathf.Abs(color.a - local8);
					num2 = local8;
					b_2 = color.b;
				} else {
					var unscaledDeltaTime3 = Time.unscaledDeltaTime;
					num = (local8 - color.a) * ((unscaledDeltaTime3 * 10f) < 0 ? 0 : (unscaledDeltaTime3 * 10f > 1f ? 1f : unscaledDeltaTime3 * 10f));
					local2 = local8 - color.a;
					num2 = color.a + (local8 - color.a) * ((unscaledDeltaTime3 * 10f) < 0 ? 0 : (unscaledDeltaTime3 * 10f > 1f ? 1f : unscaledDeltaTime3 * 10f));
				}
				var color2 = Glow.color;
				if (!((color2.a - num2) * (color2.a - num2) + ((color2.b - color.b) * (color2.b - color.b) + ((color2.r - color.r) * (color2.r - color.r) + (color2.g - color.g) * (color2.g - color.g))) < 9.9999994e-11f)) {
					Glow.color = new Color(color.r, color.g, color.b, num2);
				}
			}
			if (Label == null) return;
			float r_3;
			if (!flag) {
				grahamVRPokeButton4 = ref LabelIdle.b;
				grahamVRPokeButton5 = ref LabelIdle.a;
				r_3 = LabelIdle.r;
				grahamVRPokeButton6 = ref LabelIdle.g;
			} else {
				grahamVRPokeButton4 = ref LabelHover.b;
				grahamVRPokeButton5 = ref LabelHover.a;
				r_3 = LabelHover.r;
				grahamVRPokeButton6 = ref LabelHover.g;
			}
			var graphic2 = Label;
			var local9 = r_3;
			var local10 = grahamVRPokeButton4;
			var local11 = grahamVRPokeButton6;
			var local12 = local3 * grahamVRPokeButton5;
			var unscaledDeltaTime4 = Time.unscaledDeltaTime;
			graphic2.color = GrahamVRPokeButton.Settle(graphic2.color, new Color(local9, local11, local10, local12), unscaledDeltaTime4 * 14f);
		}

		private static Color Settle(Color from, Color to, float t)
		{
			// Rebuilt from native code (token 0x06000C11, RVA 0x2FDAD14)
			float r;
			float g;
			float b;
			float a;
			if (!(!(Mathf.Abs(from.r - to.r) < 0.002f) || !(Mathf.Abs(from.g - to.g) < 0.002f) || !(Mathf.Abs(from.b - to.b) < 0.002f))) {
				if (Mathf.Abs(from.a - to.a) < 0.002f) {
					r = to.r;
					g = to.g;
					b = to.b;
					a = to.a;
					return new Color(r, g, b, a);
				}
			}
			r = from.r + (to.r - from.r) * (t < 0 ? 0 : (t > 1f ? 1f : t));
			g = from.g + (to.g - from.g) * (t < 0 ? 0 : (t > 1f ? 1f : t));
			b = from.b + (to.b - from.b) * (t < 0 ? 0 : (t > 1f ? 1f : t));
			a = from.a + (to.a - from.a) * (t < 0 ? 0 : (t > 1f ? 1f : t));
			return new Color(r, g, b, a);
		}

		private static void Buzz(Vector3 at)
		{
			// Rebuilt from native code (token 0x06000C12, RVA 0x2FDA318)
			List<InputDevice> devices = new List<InputDevice>();
			InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Controller, devices);
			foreach (InputDevice device in devices)
			{
				if (device.TryGetHapticCapabilities(out HapticCapabilities capabilities) && capabilities.supportsImpulse)
				{
					device.SendHapticImpulse(0u, 0.35f, 0.06f);
				}
			}
		}

		public GrahamVRPokeButton()
		{
			// Rebuilt from native code (token 0x06000C13, RVA 0x2FDADAC)
			OnPressed = new UnityEvent();
			Idle = new Color(0.165f, 0.84f, 0.92f, 0.55f);
			FillIdle = new Color(0.165f, 0.84f, 0.92f, 0f);
			FillHover = new Color(0.165f, 0.84f, 0.92f, 0.12f);
			Hover = new Color(0.55f, 0.93f, 0.98f, 1f);
			FillPress = new Color(0.165f, 0.84f, 0.92f, 0.45f);
			GlowHoverAlpha = 0.35f;
			LabelIdle = new Color(0.165f, 0.84f, 0.92f, 1f); LabelHover = new Color(0.55f, 0.93f, 0.98f, 1f);
			Cooldown = 0.35f;
			Interactable = true;
			hands = new HashSet<Collider>();
		}
	}
}
