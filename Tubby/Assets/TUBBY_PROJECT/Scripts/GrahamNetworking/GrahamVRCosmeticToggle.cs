using UnityEngine;

namespace GrahamVR.Networking
{
	public class GrahamVRCosmeticToggle : MonoBehaviour
	{
		[Header("Cosmetic")]
		public CosmeticType CosmeticType;

		public string CosmeticName;

		public bool RequiresOwnership;

		public string ItemId;

		[Header("Visuals")]
		public Color Pressed;

		public Color UnPressed;

		public Color Locked;

		public Renderer targetRenderer;

		[Header("Hand Trigger")]
		public float pressCooldown;

		public AudioSource pressAudio;

		public AudioClip pressSound;

		private float nextPressTime;

		private bool Unlocked
		{
			get
			{
				// Rebuilt from native code (token 0x060008BC, RVA 0x2F9E83C)
				if (!RequiresOwnership) {
					return true;
				}
				return GrahamVRInventory.Owns((System.String.IsNullOrWhiteSpace(ItemId) ? CosmeticName : ItemId));
			}
		}

		private bool IsWorn
		{
			get
			{
				// Rebuilt from native code (token 0x060008BD, RVA 0x2F9E924)
				string text;
				bool flag;
				bool flag2;
				var manager = GrahamVRNetworkManager.Manager;
				if (!(manager == null)) {
					if (CosmeticType != GrahamVR.Networking.CosmeticType.BothHands) {
						text = ((GrahamVR.Networking.CosmeticType)CosmeticType).ToString();
					} else {
						text = "LeftHand";
					}
					var text2 = manager.Cosmetics.Get(text);
					if (!System.String.IsNullOrEmpty(text2)) {
						var array = text2.Split(',', System.StringSplitOptions.None);
						if (!(array.Length < 1)) {
							var local = 0;
							do {
								flag2 = array[local].Trim() == CosmeticName;
								if (flag2) {
									flag = flag2;
									return flag;
								}
								local++;
							} while (local < array.Length);
							flag = flag2;
							return flag;
						}
					}
				}
				flag = false;
				return flag;
			}
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x060008BE, RVA 0x2F9EE2C)
			if (targetRenderer == null) {
				targetRenderer = GetComponent<Renderer>();
			}
			GrahamVRInventory.OnChanged += RefreshVisual;
			RefreshVisual();
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x060008BF, RVA 0x2F9F120)
			GrahamVRInventory.OnChanged -= RefreshVisual;
		}

		private void OnTriggerEnter(Collider other)
		{
			// Rebuilt from native code (token 0x060008C0, RVA 0x2F9F298)
			if (!other.CompareTag("HandTag")) return;
			if (Time.time < nextPressTime) return;
			nextPressTime = Time.time + pressCooldown;
			GrahamVRUISound.Play(transform.position);
			if (Unlocked && GrahamVRNetworkManager.Manager != null) {
				bool worn = IsWorn;
				string value;
				switch (CosmeticType) {
				case CosmeticType.Head:
				case CosmeticType.Face:
				case CosmeticType.Body:
					value = Stack(GrahamVRNetworkManager.Manager.Cosmetics.Get(CosmeticType.ToString()), CosmeticName, !worn);
					break;
				default:
					value = worn ? "" : CosmeticName;
					break;
				}
				GrahamVRNetworkManager.SetCosmetic(CosmeticType, value);
			}
			RefreshVisual();
		}

		private static string Stack(string current, string item, bool add)
		{
			// Rebuilt from native code (token 0x060008C1, RVA 0x2F9F524)
			var list = new System.Collections.Generic.List<string>();
			if (!System.String.IsNullOrEmpty(current)) {
				var array = current.Split(',', System.StringSplitOptions.None);
				for (int local = 0; local < array.Length; local++) {
					var text = array[(int)local];
					if (!(text.Trim().Length < 1)) {
						if (text.Trim() != item) {
							list.Add(text.Trim());
						}
					}
				}
			}
			if (add) {
				list.Add(item);
			}
			return System.String.Join(",", list);
		}

		private void RefreshVisual()
		{
			// Rebuilt from native code (token 0x060008C2, RVA 0x2F9F024)
			float b;
			float a;
			float r;
			float g;
			if (targetRenderer != null) {
				var material = targetRenderer.material;
				if (!this.Unlocked) {
					b = Locked.b;
					a = Locked.a;
					r = Locked.r;
					g = Locked.g;
				} else if (!this.IsWorn) {
					b = UnPressed.b;
					a = UnPressed.a;
					r = UnPressed.r;
					g = UnPressed.g;
				} else {
					b = Pressed.b;
					a = Pressed.a;
					r = Pressed.r;
					g = Pressed.g;
				}
				material.color = new Color(r, g, b, a);
			}
		}

		public GrahamVRCosmeticToggle()
		{
			// Rebuilt from native code (token 0x060008C3, RVA 0x2F9F750)
			Pressed = new Color(0f, 1f, 0f, 1f);
			UnPressed = new Color(1f, 1f, 1f, 1f); Locked = new Color(0.5f, 0.5f, 0.5f, 1f);
			pressCooldown = 0.5f;
		}
	}
}
