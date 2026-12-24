using TMPro;
using UnityEngine;

namespace GrahamVR
{
	[CreateAssetMenu(menuName = "Tubby/Purchase Notice Settings", fileName = "PurchaseNotice")]
	public class GrahamVRPurchaseNotice : ScriptableObject
	{
		public enum Kind
		{
			Success = 0,
			Fail = 1,
			Info = 2
		}

		private class Card : MonoBehaviour
		{
			private const float Unit = 0.001f;

			private const float Pad = 18f;

			private const float Gap = 6f;

			private const float PopTime = 0.16f;

			private const float FadeTime = 0.3f;

			private GrahamVRPurchaseNotice s;

			private RectTransform rect;

			private CanvasGroup group;

			private TextMeshProUGUI title;

			private TextMeshProUGUI body;

			private Transform hand;

			private float shownAt;

			private bool snap;

			public void Build(GrahamVRPurchaseNotice look)
			{
				// Rebuilt from native code (token 0x06000591, RVA 0x3175164)
				s = look;
				var gameObject = new GameObject("Card", new System.Type[] { typeof(RectTransform) });
				gameObject.transform.SetParent(this.transform, false);
				var canvas = gameObject.AddComponent<Canvas>();
				canvas.renderMode = UnityEngine.RenderMode.WorldSpace;
				canvas.sortingOrder = 500;
				group = gameObject.AddComponent<CanvasGroup>();
				group.interactable = false;
				group.blocksRaycasts = false;
				rect = (RectTransform)gameObject.transform;
				rect.pivot = new Vector2(0.5f, 0);
				rect.localScale = new Vector3(Vector3.one.x * 0.001f, Vector3.one.y * 0.001f, Vector3.one.z * 0.001f);
				var gameObject2 = new GameObject("Background", new System.Type[] { typeof(RectTransform) }).AddComponent<UnityEngine.UI.Image>();
				gameObject2.transform.SetParent(rect, false);
				gameObject2.color = s.background;
				gameObject2.raycastTarget = false;
				var rectTransform2 = gameObject2.rectTransform;
				rectTransform2.anchorMin = Vector2.zero;
				rectTransform2.anchorMax = Vector2.one;
				var x = Vector2.zero.x;
				var y = Vector2.zero.y;
				rectTransform2.offsetMax = new Vector2(x, y);
				rectTransform2.offsetMin = new Vector2(x, y);
				title = Text("Title", 24f, FontStyles.Bold);
				title.characterSpacing = 4f;
				body = Text("Body", 19f, FontStyles.Normal);
				body.color = s.body;
				body.lineSpacing = 8f;
				this.gameObject.SetActive(false);
			}

			private TextMeshProUGUI Text(string n, float size, FontStyles style)
			{
				// Rebuilt from native code (token 0x06000592, RVA 0x3175AD0)
				var typeArray = new System.Type[] { typeof(RectTransform) };
				var gameObject = new GameObject(n, typeArray).AddComponent<TextMeshProUGUI>();
				gameObject.transform.SetParent(rect, false);
				if (s.font != null) {
					gameObject.font = s.font;
				}
				gameObject.fontSize = size;
				gameObject.fontStyle = style;
				gameObject.alignment = TextAlignmentOptions.TopLeft;
				gameObject.textWrappingMode = TextWrappingModes.Normal;
				gameObject.raycastTarget = false;
				var rectTransform = gameObject.rectTransform;
				rectTransform.anchorMax = new Vector2(0, 1f);
				rectTransform.anchorMin = new Vector2(0, 1f);
				rectTransform.pivot = new Vector2(0, 1f);
				return gameObject;
			}

			public void Show(string heading, string text, Kind kind, Vector3? near)
			{
				// Rebuilt from native code (token 0x06000593, RVA 0x3175748)
				title.text = (heading == null ? "" : heading).ToUpperInvariant();
				float b;
				float a;
				float r;
				float g;
				if (kind == GrahamVRPurchaseNotice.Kind.Success) {
					b = s.success.b;
					a = s.success.a;
					r = s.success.r;
					g = s.success.g;
				} else if (kind != GrahamVRPurchaseNotice.Kind.Fail) {
					b = s.info.b;
					a = s.info.a;
					r = s.info.r;
					g = s.info.g;
				} else {
					b = s.fail.b;
					a = s.fail.a;
					r = s.fail.r;
					g = s.fail.g;
				}
				title.color = new Color(r, g, b, a);
				body.text = (text == null ? "" : text);
				var local = s.width / 0.001f;
				var preferredValues = title.GetPreferredValues(title.text, local + -36f, 0);
				float num;
				if (System.String.IsNullOrEmpty(body.text)) {
					num = 0;
				} else {
					num = body.GetPreferredValues(body.text, local + -36f, 0).y;
				}
				title.rectTransform.anchoredPosition = new Vector2(18f, -18f);
				title.rectTransform.sizeDelta = new Vector2(local + -36f, preferredValues.y);
				body.rectTransform.anchoredPosition = new Vector2(18f, -(preferredValues.y + 18f + 6f));
				body.rectTransform.sizeDelta = new Vector2(local + -36f, num);
				rect.sizeDelta = new Vector2(local, preferredValues.y + 18f + (num > 0 ? num + 6f : 0) + 18f);
				hand = Card.PickHand(near);
				shownAt = Time.unscaledTime;
				snap = true;
				this.gameObject.SetActive(true);
				Place();
			}

			private static Transform PickHand(Vector3? near)
			{
				// Rebuilt from native code (token 0x06000594, RVA 0x3175D4C)
				Transform transform;
				var nullable = near;
				var movement = GrahamVR.Company.GrahamVRLocalPlayer.Movement;
				if (movement == null) {
					transform = null;
					return transform;
				}
				var leftHand = movement.leftHand;
				var rightHand = movement.rightHand;
				if (leftHand == null) {
				} else if (rightHand != null) {
					if (!near.HasValue) {
						transform = rightHand;
						return transform;
					}
					var position = leftHand.position;
					var value2 = nullable.Value;
					var position2 = rightHand.position;
					var value3 = nullable.Value;
					transform = ((position.z - value2.z) * (position.z - value2.z) + ((position.x - value2.x) * (position.x - value2.x) + (position.y - value2.y) * (position.y - value2.y)) < (position2.z - value3.z) * (position2.z - value3.z) + ((position2.x - value3.x) * (position2.x - value3.x) + (position2.y - value3.y) * (position2.y - value3.y)) ? leftHand : rightHand);
					return transform;
				}
				transform = ((rightHand != null) ? rightHand : leftHand);
				return transform;
			}

			private void LateUpdate()
			{
				// Rebuilt from native code (token 0x06000595, RVA 0x31766C4)
				Place();
			}

			private void Place()
			{
				// Rebuilt from native code (token 0x06000596, RVA 0x3175F2C)
				Transform transform2;
				float z;
				float x;
				float y;
				float z_2;
				float x_2;
				float y_2;
				float num;
				float num2;
				float num3;
				float num4;
				float num5;
				float num6;
				var local = Time.unscaledTime - shownAt;
				if (!(local > (s.seconds + 0.3f))) {
					if (GrahamVR.Company.GrahamVRLocalPlayer.Head == null) {
						if (Camera.main == null) {
							transform2 = null;
						} else {
							transform2 = Camera.main.transform;
						}
					} else {
						transform2 = GrahamVR.Company.GrahamVRLocalPlayer.Head;
					}
					if (transform2 != null) {
						var lossyScale = transform2.lossyScale;
						if (hand == null) {
							var forward = transform2.forward;
							if (!(forward.x * forward.x + forward.z * forward.z > 1e-04f)) {
								z = Vector3.forward.z;
								x = Vector3.forward.x;
								y = Vector3.forward.y;
							} else if (!(Mathf.Sqrt(forward.x * forward.x + forward.z * forward.z) > 1e-05f)) {
								z = Vector3.zero.z;
								x = Vector3.zero.x;
								y = Vector3.zero.y;
							} else {
								z = forward.z / Mathf.Sqrt(forward.x * forward.x + forward.z * forward.z);
								x = forward.x / Mathf.Sqrt(forward.x * forward.x + forward.z * forward.z);
								y = 0f / Mathf.Sqrt(forward.x * forward.x + forward.z * forward.z);
							}
							var position = transform2.position;
							num2 = y * ((lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * 0.5f) + position.y - Vector3.up.y * ((lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * 0.2f);
							num = x * ((lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * 0.5f) + position.x - Vector3.up.x * ((lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * 0.2f);
							num3 = (lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * 0.5f * z + position.z - (lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * 0.2f * Vector3.up.z;
						} else {
							var position2 = hand.position;
							var local2 = position2.x + Vector3.up.x * ((lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * s.aboveHand);
							var local3 = position2.y + Vector3.up.y * ((lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * s.aboveHand);
							var position3 = transform2.position;
							var local4 = (position3.z - (position2.z + Vector3.up.z * ((lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * s.aboveHand))) * (position3.z - (position2.z + Vector3.up.z * ((lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * s.aboveHand)));
							if (!((position3.x - local2) * (position3.x - local2) + local4 > 1e-04f)) {
								num2 = local3;
								num = local2;
								num3 = position2.z + Vector3.up.z * ((lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * s.aboveHand);
							} else {
								if (!(Mathf.Sqrt((position3.x - local2) * (position3.x - local2) + local4) > 1e-05f)) {
									z_2 = Vector3.zero.z;
									x_2 = Vector3.zero.x;
									y_2 = Vector3.zero.y;
								} else {
									z_2 = (position3.z - (position2.z + Vector3.up.z * ((lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * s.aboveHand))) / Mathf.Sqrt((position3.x - local2) * (position3.x - local2) + local4);
									x_2 = (position3.x - local2) / Mathf.Sqrt((position3.x - local2) * (position3.x - local2) + local4);
									y_2 = 0f / Mathf.Sqrt((position3.x - local2) * (position3.x - local2) + local4);
								}
								num2 = local3 + y_2 * ((lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * 0.04f);
								num = local2 + x_2 * ((lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * 0.04f);
								num3 = position2.z + Vector3.up.z * ((lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * s.aboveHand) + (lossyScale.y < 0.01f ? 0.01f : lossyScale.y) * 0.04f * z_2;
							}
						}
						var transform3 = this.transform;
						if (!snap) {
							var position4 = this.transform.position;
							var num7 = Mathf.Exp(Time.unscaledDeltaTime * -18f);
							num4 = position4.x + (num - position4.x) * ((1f - num7) < 0 ? 0 : (1f - num7 > 1f ? 1f : 1f - num7));
							num5 = position4.y + (num2 - position4.y) * ((1f - num7) < 0 ? 0 : (1f - num7 > 1f ? 1f : 1f - num7));
							num6 = position4.z + (num3 - position4.z) * ((1f - num7) < 0 ? 0 : (1f - num7 > 1f ? 1f : 1f - num7));
						} else {
							num4 = num;
							num5 = num2;
							num6 = num3;
						}
						transform3.position = new Vector3(num4, num5, num6);
						snap = false;
						var position5 = this.transform.position;
						var position6 = transform2.position;
						if (!(!((position5.z - position6.z) * (position5.z - position6.z) + ((position5.x - position6.x) * (position5.x - position6.x) + (position5.y - position6.y) * (position5.y - position6.y)) > 1e-06f))) {
							this.transform.rotation = Quaternion.LookRotation(new Vector3(position5.x - position6.x, position5.y - position6.y, position5.z - position6.z), Vector3.up);
						}
						var num8 = Mathf.Pow(((local / 0.16f) < 0 ? 0 : (local / 0.16f > 1f ? 1f : local / 0.16f)) + -1f, 3f);
						var local5 = (((local / 0.16f) < 0 ? 0 : (local / 0.16f > 1f ? 1f : local / 0.16f)) + -1f) * (((local / 0.16f) < 0 ? 0 : (local / 0.16f > 1f ? 1f : local / 0.16f)) + -1f);
						var local6 = (local5 * 1.2f + (num8 * 2.2f + 1f) < 0.001f ? 0.001f : local5 * 1.2f + (num8 * 2.2f + 1f)) * (lossyScale.y < 0.01f ? 0.01f : lossyScale.y);
						this.transform.localScale = new Vector3(local6 * Vector3.one.x, local6 * Vector3.one.y, local6 * Vector3.one.z);
						var local7 = ((local / 0.16f) < 0 ? 0 : (local / 0.16f > 1f ? 1f : local / 0.16f)) + ((local / 0.16f) < 0 ? 0 : (local / 0.16f > 1f ? 1f : local / 0.16f));
						var local8 = (local7 < 0 ? 0 : (local7 > 1f ? 1f : local7)) * (((local - s.seconds) / 0.3f) < 0 ? 1f : 1f - ((local - s.seconds) / 0.3f > 1f ? 1f : (local - s.seconds) / 0.3f));
						group.alpha = local8;
						return;
					}
					return;
				}
				this.gameObject.SetActive(false);
			}

			public Card()
			{
				// Rebuilt from native code (token 0x06000597, RVA 0x31766C8)
				shownAt = -100f;
			}
		}

		public TMP_FontAsset font;

		public Color background;

		public Color success;

		public Color fail;

		public Color info;

		public Color body;

		public float width;

		public float seconds;

		public float aboveHand;

		private static GrahamVRPurchaseNotice settings;

		private static bool loaded;

		private static Card card;

		private static GrahamVRPurchaseNotice Settings
		{
			get
			{
				// Rebuilt from native code (token 0x06000588, RVA 0x3174A9C)
				if (!GrahamVRPurchaseNotice.loaded) {
					GrahamVRPurchaseNotice.settings = UnityEngine.Resources.Load<GrahamVRPurchaseNotice>("PurchaseNotice");
					GrahamVRPurchaseNotice.loaded = true;
				}
				if (GrahamVRPurchaseNotice.settings == null) {
					GrahamVRPurchaseNotice.settings = ScriptableObject.CreateInstance<GrahamVRPurchaseNotice>();
				}
				return GrahamVRPurchaseNotice.settings;
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			// Rebuilt from native code (token 0x06000589, RVA 0x3174BC8)
			GrahamVRPurchaseNotice.settings = null;
			GrahamVRPurchaseNotice.card = null;
			GrahamVRPurchaseNotice.loaded = false;
		}

		public static void Success(string item, Vector3? near = null)
		{
			// Rebuilt from native code (token 0x0600058A, RVA 0x3174C34)
			GrahamVRPurchaseNotice.Show("PURCHASE SUCCESSFUL", "You bought " + GrahamVRPurchaseNotice.Name(item) + ".", Kind.Success, near);
		}

		public static void Pending(string item, Vector3? near = null)
		{
			// Rebuilt from native code (token 0x0600058B, RVA 0x3174D5C)
			GrahamVRPurchaseNotice.Show("PURCHASE PENDING", "Paid! " + GrahamVRPurchaseNotice.Name(item) + " is on its way. It arrives in a few minutes, or when you next log in.", Kind.Info, near);
		}

		public static void Failed(string item, string why = null, Vector3? near = null)
		{
			// Rebuilt from native code (token 0x0600058C, RVA 0x3174E14)
			string text;
			var isNullOrWhiteSpace = System.String.IsNullOrWhiteSpace(why);
			var text2 = GrahamVRPurchaseNotice.Name(item);
			if (!isNullOrWhiteSpace) {
				text = text2 + ": " + why;
			} else {
				text = text2 + " didn't go through.";
			}
			GrahamVRPurchaseNotice.Show("PURCHASE FAILED", text, Kind.Fail, near);
		}

		public static void NotEnough(string item, int price, int have, Vector3? near = null, string currency = "GD", string currencyName = "GOLD")
		{
			// Rebuilt from native code (token 0x0600058D, RVA 0x3174EEC)
			var num = price;
			var num2 = System.Math.Max((int)(price - have), 0);
			var text = "NOT ENOUGH " + currencyName;
			var array = new string[] { GrahamVRPurchaseNotice.Name(item), " costs ", num.ToString("N0"), " ", currency, ": you're ", num2.ToString("N0"), " short." };
			GrahamVRPurchaseNotice.Show(text, string.Concat(array), Kind.Fail, near);
		}

		public static void Show(string title, string text, Kind kind, Vector3? near = null)
		{
			// Rebuilt from native code (token 0x0600058E, RVA 0x3172E40)
			if (!UnityEngine.Application.isPlaying) return;
			if (GrahamVRPurchaseNotice.card == null) {
				var gameObject = new GameObject("Purchase Notice");
				Object.DontDestroyOnLoad(gameObject);
				GrahamVRPurchaseNotice.card = gameObject.AddComponent<Card>();
				GrahamVRPurchaseNotice.card.Build(GrahamVRPurchaseNotice.Settings);
			}
			GrahamVRPurchaseNotice.card.Show(title, text, kind, near);
		}

		private static string Name(string item)
		{
			// Rebuilt from native code (token 0x0600058F, RVA 0x3174CEC)
			if (!System.String.IsNullOrWhiteSpace(item)) {
				return item.Trim();
			}
			return "That";
		}

		public GrahamVRPurchaseNotice()
		{
			// Rebuilt from native code (token 0x06000590, RVA 0x3175A80)
			background = new Color(0f, 0f, 0f, 0.96f); success = new Color(0.24f, 1f, 0.54f, 1f);
			body = new Color(1f, 1f, 1f, 1f);
			fail = new Color(1f, 0.23f, 0.31f, 1f); info = new Color(1f, 0.81f, 0.23f, 1f);
			aboveHand = 0.13f;
			width = 0.33f; seconds = 3.5f;
		}
	}
}
