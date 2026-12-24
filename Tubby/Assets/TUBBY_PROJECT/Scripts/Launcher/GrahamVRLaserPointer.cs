using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR.Networking
{
	public class GrahamVRLaserPointer : MonoBehaviour
	{
		public XRNode Hand;

		public float MaxLength;

		public LayerMask Mask;

		public Transform Dot;

		public Color Colour;

		[Header("Size (metres)")]
		public float StartWidth;

		public float EndWidth;

		public float CursorSize;

		[Range(0f, 1f)]
		public float TriggerThreshold;

		private LineRenderer line;

		private Renderer dotRenderer;

		private bool wasDown;

		private GrahamVRPokeButton hovered;

		private static Texture2D ringTex;

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000B57, RVA 0x2FCA168)
			foreach (MonoBehaviour behaviour in GetComponents<MonoBehaviour>()) {
				if (behaviour != null && behaviour.GetType().Name == "XRInteractorLineVisual") {
					behaviour.enabled = false;
				}
			}
			LineRenderer existing = GetComponent<LineRenderer>();
			GameObject go = new GameObject("Laser Line");
			go.transform.SetParent(transform, false);
			line = go.AddComponent<LineRenderer>();
			if (existing != null) {
				line.sharedMaterial = existing.sharedMaterial;
				existing.enabled = false;
			}
			line.widthMultiplier = 1f;
			line.widthCurve = new AnimationCurve(new Keyframe(0f, StartWidth), new Keyframe(1f, EndWidth));
			line.numCapVertices = 0;
			line.alignment = LineAlignment.View;
			line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			line.receiveShadows = false;
			line.useWorldSpace = true;
			line.positionCount = 2;
			if (Dot == null) return;
			Dot.SetParent(null, true);
			dotRenderer = Dot.GetComponent<Renderer>();
			if (dotRenderer == null) return;
			Material material = dotRenderer.material;
			material.mainTexture = RingTexture();
			material.color = Colour;
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000B58, RVA 0x2FCA89C)
			if (Dot == null) return;
			Destroy(Dot.gameObject);
		}

		private static Texture2D RingTexture()
		{
			// Rebuilt from native code (token 0x06000B59, RVA 0x2FCA628)
			if (ringTex != null) {
				return ringTex;
			}
			ringTex = new Texture2D(128, 128, TextureFormat.RGBA32, true) { name = "Laser Ring", wrapMode = TextureWrapMode.Clamp };
			Color32[] pixels = new Color32[128 * 128];
			for (int y = 0; y < 128; y++) {
				float dy = (y + 0.5f) / 128f - 0.5f;
				for (int x = 0; x < 128; x++) {
					float dx = (x + 0.5f) / 128f - 0.5f;
					float r = Mathf.Sqrt(dy * dy + dx * dx) * 2f;
					float ring = Mathf.Clamp01(1f - Mathf.Abs(r - 0.8f) / 0.09f);
					float centre = Mathf.Clamp01(1f - (r - 0.12f) / 0.06f);
					pixels[y * 128 + x] = new Color32(255, 255, 255, (byte)(Mathf.Max(ring, centre) * 255f));
				}
			}
			ringTex.SetPixels32(pixels);
			ringTex.Apply(true, true);
			return ringTex;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000B5A, RVA 0x2FCA944)
			float num;
			GrahamVRPokeButton grahamVRPokeButton;
			var position = this.transform.position;
			var forward = this.transform.forward;
			var num3 = MaxLength;
			var flag = Physics.Raycast(position, forward, out var slot_20, num3, (int)Mask, QueryTriggerInteraction.Collide);
			if (!flag) {
				num = num3;
				grahamVRPokeButton = null;
			} else {
				var distance = slot_20.distance;
				var grahamVRPokeButton2 = slot_20.collider.GetComponentInParent<GrahamVRPokeButton>();
				num = distance;
				grahamVRPokeButton = grahamVRPokeButton2;
			}
			var deviceAtXRNode = InputDevices.GetDeviceAtXRNode(Hand);
			var num4 = GrahamVRPCInput.Trigger(Hand);
			var isValid = deviceAtXRNode.isValid;
			var num5 = TriggerThreshold;
			if (grahamVRPokeButton != hovered) {
				if (grahamVRPokeButton != null) {
					if (deviceAtXRNode.isValid) {
						if (GrahamVRSettingsData.Haptics) {
							deviceAtXRNode.SendHapticImpulse(0, 0.12f, 0.02f);
						}
					}
				}
				hovered = grahamVRPokeButton;
			}
			if (grahamVRPokeButton != null) {
				grahamVRPokeButton.LaserHover();
				if (!(!(num4 > num5) || wasDown)) {
					grahamVRPokeButton.LaserPress();
					if (deviceAtXRNode.isValid) {
						if (GrahamVRSettingsData.Haptics) {
							deviceAtXRNode.SendHapticImpulse(0, 0.4f, 0.06f);
						}
					}
				}
			}
			wasDown = num4 > num5;
			bool isEditor;
			if (!(isValid | (num4 > 0))) {
				isEditor = UnityEngine.Application.isEditor;
			} else {
				isEditor = true;
			}
			line.enabled = isEditor;
			if (!(line.positionCount == 2)) {
				line.positionCount = 2;
			}
			line.SetPosition(0, position);
			line.SetPosition(1, new Vector3(position.x + forward.x * num, position.y + forward.y * num, position.z + forward.z * num));
			var flag4 = grahamVRPokeButton != null;
			var g = Colour.g;
			var b = Colour.b;
			var r = Colour.r;
			line.startColor = new Color(r, g, b, (num4 > num5 ? 1f : (flag4 ? 0.9f : 0.5f)) * 0.35f);
			line.endColor = new Color(r, g, b, (flag ? (num4 > num5 ? 1f : (flag4 ? 0.9f : 0.5f)) : 0));
			if (Dot == null) return;
			if (!(((flag & isEditor ? true : false) & true) == Dot.gameObject.activeSelf)) {
				Dot.gameObject.SetActive(flag & isEditor);
			}
			if (!(flag & isEditor)) return;
			var normal = slot_20.normal;
			float z;
			float y;
			float x;
			if (!(forward.z * normal.z + (forward.x * normal.x + forward.y * normal.y) < 0)) {
				z = forward.z;
				y = forward.y;
				x = forward.x;
			} else {
				var normal2 = slot_20.normal;
				z = -normal2.z;
				y = -normal2.y;
				x = -normal2.x;
			}
			var point = slot_20.point;
			Dot.position = new Vector3(point.x - forward.x * 0.002f, point.y - forward.y * 0.002f, point.z - forward.z * 0.002f);
			Dot.rotation = Quaternion.LookRotation(new Vector3(x, y, z));
			var transform = Dot;
			var x_2 = Vector3.one.x;
			var y_2 = Vector3.one.y;
			var z_2 = Vector3.one.z;
			float local;
			float num2;
			if (num4 > num5) {
				local = 0.75f;
				num2 = CursorSize;
			} else {
				local = ((grahamVRPokeButton != null) ? 1.1f : 1f);
				num2 = CursorSize;
			}
			transform.localScale = new Vector3(x_2 * num2 * local, y_2 * num2 * local, z_2 * num2 * local);
			if (dotRenderer == null) return;
			dotRenderer.material.color = new Color(Colour.r, Colour.g, Colour.b, ((grahamVRPokeButton != null) ? 1f : 0.7f));
		}

		public GrahamVRLaserPointer()
		{
			// Rebuilt from native code (token 0x06000B5B, RVA 0x2FCB090)
			Hand = XRNode.RightHand; MaxLength = 6f;
			Mask = (LayerMask)0x20;
			StartWidth = 0.0022f; EndWidth = 8e-04f; CursorSize = 0.022f; TriggerThreshold = 0.6f;
			Colour = new Color(1f, 1f, 1f, 1f);
		}
	}
}
