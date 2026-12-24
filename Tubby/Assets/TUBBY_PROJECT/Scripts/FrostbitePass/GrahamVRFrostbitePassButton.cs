using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GrahamVR.Company
{
	[RequireComponent(typeof(BoxCollider))]
	public class GrahamVRFrostbitePassButton : MonoBehaviour
	{
		public string handTag;

		public float cooldown;

		public Graphic target;

		public bool interactable;

		public UnityEvent onPressed;

		private static float globalLock;

		private float nextPress;

		private int inside;

		private Color baseColour;

		private float flash;

		private bool hasBase;

		private void Awake()
		{
			// Rebuilt from native code (token 0x06001378, RVA 0x309DB90)
			GetComponent<BoxCollider>().isTrigger = true;
			CaptureBase();
		}

		public void CaptureBase()
		{
			// Rebuilt from native code (token 0x06001379, RVA 0x309CF18)
			if (target == null) return;
			baseColour = target.color;
			hasBase = true;
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x0600137A, RVA 0x309DBF4)
			inside = 0;
			Tint();
		}

		private void OnTriggerEnter(Collider other)
		{
			// Rebuilt from native code (token 0x0600137B, RVA 0x309DCF8)
			if (!other.CompareTag(handTag)) return;
			inside = inside + 1;
			Tint();
			Press(GrahamVRFrostbitePassButton.IsLeft(other));
		}

		private void OnTriggerExit(Collider other)
		{
			// Rebuilt from native code (token 0x0600137C, RVA 0x309DF3C)
			if (!other.CompareTag(handTag)) return;
			inside = System.Math.Max((int)(inside - 1), 0);
			Tint();
		}

		public void Press(bool leftHand = false)
		{
			// Rebuilt from native code (token 0x0600137D, RVA 0x309DE0C)
			if (!interactable) return;
			if (Time.unscaledTime < nextPress) return;
			if (Time.unscaledTime < GrahamVRFrostbitePassButton.globalLock) return;
			nextPress = Time.unscaledTime + cooldown;
			flash = 1f;
			GrahamVRFrostbitePassButton.globalLock = Time.unscaledTime + 0.12f;
			GrahamVRUISound.Play(this.transform.position);
			var deviceAtXRNode = UnityEngine.XR.InputDevices.GetDeviceAtXRNode((!leftHand ? UnityEngine.XR.XRNode.RightHand : UnityEngine.XR.XRNode.LeftHand));
			deviceAtXRNode.SendHapticImpulse(0, 0.35f, 0.04f);
			onPressed.Invoke();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600137E, RVA 0x309DF88)
			if (!(flash > 0)) return;
			var unscaledDeltaTime = Time.unscaledDeltaTime;
			flash = (flash + unscaledDeltaTime * -4f < 0 ? 0 : flash + unscaledDeltaTime * -4f);
			Tint();
		}

		private void Tint()
		{
			// Rebuilt from native code (token 0x0600137F, RVA 0x309DBFC)
			if (target == null) return;
			if (!hasBase) return;
			target.color = new Color(baseColour.r + (1f - baseColour.r) * (((inside > 0 ? 0.25f : 0) > (flash * 0.6f) ? (inside > 0 ? 0.25f : 0) : flash * 0.6f) < 0 ? 0 : (((inside > 0 ? 0.25f : 0) > (flash * 0.6f) ? (inside > 0 ? 0.25f : 0) : flash * 0.6f) > 1f ? 1f : ((inside > 0 ? 0.25f : 0) > (flash * 0.6f) ? (inside > 0 ? 0.25f : 0) : flash * 0.6f))), baseColour.g + (1f - baseColour.g) * (((inside > 0 ? 0.25f : 0) > (flash * 0.6f) ? (inside > 0 ? 0.25f : 0) : flash * 0.6f) < 0 ? 0 : (((inside > 0 ? 0.25f : 0) > (flash * 0.6f) ? (inside > 0 ? 0.25f : 0) : flash * 0.6f) > 1f ? 1f : ((inside > 0 ? 0.25f : 0) > (flash * 0.6f) ? (inside > 0 ? 0.25f : 0) : flash * 0.6f))), baseColour.b + (1f - baseColour.b) * (((inside > 0 ? 0.25f : 0) > (flash * 0.6f) ? (inside > 0 ? 0.25f : 0) : flash * 0.6f) < 0 ? 0 : (((inside > 0 ? 0.25f : 0) > (flash * 0.6f) ? (inside > 0 ? 0.25f : 0) : flash * 0.6f) > 1f ? 1f : ((inside > 0 ? 0.25f : 0) > (flash * 0.6f) ? (inside > 0 ? 0.25f : 0) : flash * 0.6f))), baseColour.a);
		}

		public void SetBaseColour(Color c)
		{
			// Rebuilt from native code (token 0x06001380, RVA 0x309D090)
			baseColour = c;
			hasBase = target != null;
			if (target != null) {
				target.color = c;
			}
			Tint();
		}

		private static bool IsLeft(Collider c)
		{
			// Rebuilt from native code (token 0x06001381, RVA 0x309DD64)
			var text = c.name.ToLowerInvariant();
			if (!text.Contains("left")) {
				return text.EndsWith(".l");
			}
			return true;
		}

		public GrahamVRFrostbitePassButton()
		{
			// Rebuilt from native code (token 0x06001382, RVA 0x309DFE0)
			handTag = "HandTag";
			interactable = true;
			cooldown = 0.35f;
			onPressed = new UnityEvent();
		}
	}
}
