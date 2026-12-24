using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR
{
	[RequireComponent(typeof(GrahamVRForklift))]
	public class GrahamVRForkliftUI : MonoBehaviour
	{
		private class SegBar
		{
			public Image back;

			public Image fill;

			public int n;

			public float seg;

			public float gap;

			public float width;
		}

		private class Gears
		{
			public Image[] chips;

			public TextMeshProUGUI[] letters;
		}

		public TMP_FontAsset font;

		public Material outlineMaterial;

		public float promptDistance;

		public float controlsTime;

		private static readonly Color Cyan;

		private static readonly Color Amber;

		private static readonly Color Red;

		private static readonly Color Green;

		private static readonly Color Ink;

		private static readonly Color InkText;

		private static readonly Color TextMain;

		private static readonly Color TextDim;

		private static readonly Color TextFaint;

		private static readonly Color TextKey;

		private static readonly Color Hairline;

		private static readonly Color ChipFill;

		private static readonly Color ChipEdge;

		private static readonly Color BarOff;

		private static readonly Color RingOff;

		private static readonly Color RingReach;

		private static readonly Color RingBusy;

		private const float HudW = 500f;

		private const float Pad = 26f;

		private const float HullY = 210f;

		private const float HullH = 56f;

		private const float ControlsTop = 214f;

		private const float ControlsTopDamaged = 274f;

		private const float ControlsH = 274f;

		private GrahamVRForklift fork;

		private Renderer wheelRenderer;

		private Material[] wheelMats;

		private Material[] wheelMatsOutlined;

		private bool outlined;

		private bool built;

		private CanvasGroup promptGroup;

		private RectTransform promptRect;

		private TextMeshProUGUI promptLabel;

		private TextMeshProUGUI promptTitle;

		private TextMeshProUGUI promptSub;

		private TextMeshProUGUI ringIcon;

		private Image ringBack;

		private Image ringFill;

		private CanvasGroup hudGroup;

		private RectTransform hudRect;

		private GameObject hudFull;

		private GameObject hudCompact;

		private RectTransform fullCard;

		private RectTransform fullEdge;

		private RectTransform hullGroup;

		private RectTransform controlsGroup;

		private TextMeshProUGUI hudSpeed;

		private TextMeshProUGUI hudSpeedSmall;

		private TextMeshProUGUI hullPct;

		private TextMeshProUGUI hullSmall;

		private SegBar speedBar;

		private SegBar speedBarSmall;

		private SegBar hullBar;

		private Gears gearsFull;

		private Gears gearsSmall;

		private float drivingSince;

		private float drivenTime;

		private int shownMph;

		private int shownPct;

		private int shownGear;

		private CanvasGroup healthGroup;

		private RectTransform healthRect;

		private TextMeshProUGUI healthText;

		private SegBar healthBar;

		private static Material onTopMat;

		private static readonly Dictionary<Material, Material> onTopText;

		private static readonly Dictionary<int, Sprite> rounded;

		private static readonly Dictionary<int, Sprite> segments;

		private static Sprite ringSprite;

		private static Sprite whiteSprite;

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600061C, RVA 0x3188ECC)
			fork = GetComponent<GrahamVRForklift>();
			BuildUI();
		}

		public void BuildUI()
		{
			// Rebuilt from native code (token 0x0600061D, RVA 0x3188F2C)
			if (!built) {
				built = true;
				if (fork == null) {
					fork = GetComponent<GrahamVRForklift>();
				}
				if (fork.steeringWheel != null) {
					wheelRenderer = fork.steeringWheel.GetComponent<Renderer>();
				}
				if (wheelRenderer != null) {
					wheelMats = wheelRenderer.sharedMaterials;
					wheelMatsOutlined = new Material[wheelMats.Length + 1];
					wheelMats.CopyTo(wheelMatsOutlined, 0);
					wheelMatsOutlined[(int)wheelMats.Length] = outlineMaterial;
				}
				BuildPrompt();
				BuildHud();
				BuildHealthCard();
			}
		}

		private void BuildPrompt()
		{
			// Rebuilt from native code (token 0x0600061E, RVA 0x3189174)
			promptRect = MakeCanvas("Drive Prompt", new Vector2(460f, 150f), 0.00105f, out promptGroup);
			RectTransform rectTransform = default;
			var card = MakeCard(promptRect, 0, 0, 460f, 150f, out rectTransform);
			ringBack = MakeRing(card, 20f, 19f, 112f, GrahamVRForkliftUI.RingOff);
			ringFill = MakeRing(card, 20f, 19f, 112f, GrahamVRForkliftUI.Cyan);
			ringFill.type = UnityEngine.UI.Image.Type.Filled;
			ringFill.fillMethod = UnityEngine.UI.Image.FillMethod.Radial360;
			ringFill.fillOrigin = 2;
			ringFill.fillClockwise = true;
			ringFill.fillAmount = 0;
			ringIcon = MakeText(card, "GRIP", 20f, GrahamVRForkliftUI.TextMain, 20f, 19f, 112f, 112f, TextAlignmentOptions.Center, true, 2f);
			promptLabel = MakeText(card, "FORKLIFT", 17f, GrahamVRForkliftUI.Cyan, 158f, 20f, 280f, 24f, TextAlignmentOptions.MidlineLeft, false, 8f);
			promptTitle = MakeText(card, "Drive", 50f, GrahamVRForkliftUI.TextMain, 155f, 44f, 290f, 60f, TextAlignmentOptions.MidlineLeft, true, 0f);
			promptSub = MakeText(card, "Hold grip on the wheel", 21f, GrahamVRForkliftUI.TextDim, 158f, 102f, 290f, 28f, TextAlignmentOptions.MidlineLeft, false, 0f);
			promptGroup.alpha = 0;
		}

		private void BuildHud()
		{
			// Rebuilt from native code (token 0x0600061F, RVA 0x318952C)
			hudRect = MakeCanvas("Driving HUD", new Vector2(HudW, 548f), 0.00055f, out hudGroup);
			hudFull = new GameObject("Full", typeof(RectTransform));
			hudFull.transform.SetParent(hudRect, false);
			Stretch((RectTransform)hudFull.transform);
			RectTransform full = (RectTransform)hudFull.transform;
			fullCard = MakeCard(full, 0f, 0f, HudW, 488f, out fullEdge);
			MakeText(fullCard, "FORKLIFT", 17f, Cyan, Pad, 22f, 200f, 34f, TextAlignmentOptions.MidlineLeft, false, 10f);
			gearsFull = MakeGears(fullCard, HudW - Pad, 22f, 34f, 6f, 20f);
			hudSpeed = MakeText(fullCard, "0", 104f, TextMain, 20f, 62f, 448f, 110f, TextAlignmentOptions.MidlineLeft, true, -8f);
			speedBar = MakeBar(fullCard, 24, Pad, 182f, 448f, 12f);
			hullGroup = Group(fullCard, "Hull", 0f, HullY, HudW, HullH);
			MakeText(hullGroup, "HULL", 16f, TextDim, Pad, 0f, 200f, 24f, TextAlignmentOptions.MidlineLeft, false, 8f);
			hullPct = MakeText(hullGroup, "100%", 20f, Green, 354f, 0f, 120f, 24f, TextAlignmentOptions.MidlineRight, true);
			hullBar = MakeBar(hullGroup, 20, Pad, 32f, 448f, 8f);
			controlsGroup = Group(fullCard, "Controls", 0f, ControlsTop, HudW, ControlsH);
			MakeImage(controlsGroup, "Divider", WhiteSprite(), Hairline, Pad, 0f, 448f, 2f, false);
			string[,] keys = new string[,] {
				{ "R TRIGGER", "Drive" },
				{ "L TRIGGER", "Brake / reverse" },
				{ "WHEEL", "Steer" },
				{ "R STICK", "Forks up / down" },
				{ "A", "Horn" },
				{ "X", "Get out" }
			};
			for (int i = 0; i < keys.GetLength(0); i++) {
				MakeKey(controlsGroup, keys[i, 0], Pad, i * 40f + 20f, 150f, 30f, 15f);
				MakeText(controlsGroup, keys[i, 1], 21f, TextMain, 194f, i * 40f + 20f, 280f, 30f);
			}
			LayoutFull(false);
			hudCompact = new GameObject("Compact", typeof(RectTransform));
			hudCompact.transform.SetParent(hudRect, false);
			RectTransform compact = (RectTransform)hudCompact.transform;
			compact.anchorMax = new Vector2(0.5f, 0f);
			compact.anchorMin = new Vector2(0.5f, 0f);
			compact.pivot = new Vector2(0.5f, 0f);
			compact.anchoredPosition = Vector2.zero;
			compact.sizeDelta = new Vector2(300f, 150f);
			RectTransform card = MakeCard(compact, 0f, 0f, 300f, 150f, out RectTransform _);
			hudSpeedSmall = MakeText(card, "0", 62f, TextMain, 16f, 10f, 160f, 84f, TextAlignmentOptions.MidlineLeft, true, -8f);
			gearsSmall = MakeGears(card, 282f, 22f, 30f, 5f, 17f);
			speedBarSmall = MakeBar(card, 16, 20f, 96f, 260f, 10f);
			MakeKey(card, "X", 20f, 116f, 30f, 22f, 13f);
			MakeText(card, "Get out", 17f, TextDim, 58f, 116f, 120f, 22f);
			hullSmall = MakeText(card, "", 15f, TextDim, 150f, 116f, 130f, 22f, TextAlignmentOptions.MidlineRight, false, 4f);
			hudCompact.SetActive(false);
			hudGroup.alpha = 0f;
		}

		private void BuildHealthCard()
		{
			// Rebuilt from native code (token 0x06000620, RVA 0x318A3C8)
			healthRect = MakeCanvas("Health Bar", new Vector2(300f, 80f), 0.0011f, out healthGroup);
			RectTransform rectTransform = default;
			var card = MakeCard(healthRect, 0, 0, 300f, 80f, out rectTransform);
			var text = MakeText(card, "FORKLIFT", 16f, GrahamVRForkliftUI.Cyan, 18f, 14f, 160f, 24f, TextAlignmentOptions.MidlineLeft, false, 10f);
			healthText = MakeText(card, "100%", 20f, GrahamVRForkliftUI.Green, 122f, 14f, 160f, 24f, TextAlignmentOptions.MidlineRight, true, 0f);
			healthBar = MakeBar(card, 20, 18f, 48f, 264f, 14f);
			healthGroup.alpha = 0;
		}

		private void LayoutFull(bool damaged)
		{
			// Rebuilt from native code (token 0x06000621, RVA 0x318BD34)
			hullGroup.gameObject.SetActive(damaged);
			GrahamVRForkliftUI.Place(controlsGroup, 0, (damaged ? 274f : 214f), 500f, 274f);
			GrahamVRForkliftUI.Place(fullCard, 0, 0, 500f, (damaged ? 274f : 214f) + 274f);
			GrahamVRForkliftUI.Place(fullEdge, 0, 0, 500f, (damaged ? 274f : 214f) + 274f);
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000622, RVA 0x318BEC4)
			var main = Camera.main;
			if (main == null) return;
			bool num;
			bool flag;
			float enterProgress;
			float num2;
			bool num3;
			if (fork != null) {
				var position = main.transform.position;
				var vector3 = WheelPos();
				var iDrive = fork.LocalDriving;
				UpdateHealthCard(position, iDrive);
				if (!iDrive) {
					if (!fork.Dead) {
						num = (position.z - vector3.z) * (position.z - vector3.z) + ((position.x - vector3.x) * (position.x - vector3.x) + (position.y - vector3.y) * (position.y - vector3.y)) < promptDistance * promptDistance;
					} else {
						num = false;
					}
					if (!fork.Occupied) {
						var flag2 = fork.LocalHandNearWheel(0.12f);
						SetOutline(flag2);
						if (!num) {
							num2 = 0;
						} else {
							flag = flag2;
							if (fork.Occupied) {
								enterProgress = 0;
							} else {
								enterProgress = fork.EnterProgress;
							}
							ShowPrompt(fork.Occupied, flag, enterProgress);
							PlacePrompt(position, vector3);
							num2 = 1f;
						}
					} else {
						SetOutline(false);
						if (num) {
							flag = false;
							if (fork.Occupied) {
								enterProgress = 0;
							} else {
								enterProgress = fork.EnterProgress;
							}
							ShowPrompt(fork.Occupied, flag, enterProgress);
							PlacePrompt(position, vector3);
							num2 = 1f;
						} else {
							num2 = 0;
						}
					}
				} else {
					SetOutline(false);
					num2 = 0;
				}
				var alpha = promptGroup.alpha;
				var deltaTime = Time.deltaTime;
				promptGroup.alpha = (!(Mathf.Abs(num2 - alpha) <= deltaTime * 4f) ? alpha + (!(num2 - alpha >= 0) ? -(deltaTime * 4f) : deltaTime * 4f) : num2);
				promptRect.gameObject.SetActive(promptGroup.alpha > 0.001f);
				if (!iDrive) {
					drivingSince = -1f;
					var alpha2 = hudGroup.alpha;
					var deltaTime2 = Time.deltaTime;
					hudGroup.alpha = (!(Mathf.Abs((iDrive ? 1f : 0) - alpha2) <= deltaTime2 * 3f) ? alpha2 + (!((iDrive ? 1f : 0) - alpha2 >= 0) ? -(deltaTime2 * 3f) : deltaTime2 * 3f) : (iDrive ? 1f : 0));
					var gameObject = hudRect.gameObject;
					var alpha3 = hudGroup.alpha;
					gameObject.SetActive(alpha3 > 0.001f);
					return;
				}
				if (!(!(drivingSince < 0))) {
					drivenTime = 0f;
					drivingSince = Time.time;
				}
				if (!(!(Mathf.Abs(fork.Speed) > 1.2f))) {
					drivenTime = drivenTime + Time.deltaTime;
				}
				var time = Time.time;
				if (!(time - drivingSince < 5f)) {
					if (!(drivenTime < 3f)) {
						num3 = false;
					} else {
						num3 = time - drivingSince < controlsTime + 5f;
					}
				} else {
					num3 = true;
				}
				if (!(num3 == hudFull.activeSelf)) {
					hudFull.SetActive(num3);
					hudCompact.SetActive(!num3);
				}
				RefreshHud(fork.Speed, fork.Reversing, Gear(), fork.Health01);
				PlaceHud();
				var alpha4 = hudGroup.alpha;
				var deltaTime3 = Time.deltaTime;
				hudGroup.alpha = (!(Mathf.Abs((iDrive ? 1f : 0) - alpha4) <= deltaTime3 * 3f) ? alpha4 + (!((iDrive ? 1f : 0) - alpha4 >= 0) ? -(deltaTime3 * 3f) : deltaTime3 * 3f) : (iDrive ? 1f : 0));
				var gameObject2 = hudRect.gameObject;
				var alpha5 = hudGroup.alpha;
				gameObject2.SetActive(alpha5 > 0.001f);
			}
		}

		private void ShowPrompt(bool busy, bool reach, float progress)
		{
			// Rebuilt from native code (token 0x06000623, RVA 0x318C72C)
			float b;
			float a;
			float r;
			float g;
			if (!busy) {
				b = GrahamVRForkliftUI.Cyan.b;
				a = GrahamVRForkliftUI.Cyan.a;
				r = GrahamVRForkliftUI.Cyan.r;
				g = GrahamVRForkliftUI.Cyan.g;
			} else {
				b = GrahamVRForkliftUI.Red.b;
				a = GrahamVRForkliftUI.Red.a;
				r = GrahamVRForkliftUI.Red.r;
				g = GrahamVRForkliftUI.Red.g;
			}
			promptLabel.color = new Color(r, g, b, a);
			promptTitle.text = (busy ? "In use" : "Drive");
			string text;
			if (!busy) {
				if (!(progress > 0.01f)) {
					text = (reach ? "Hold grip to get in" : "Hold grip on the wheel");
				} else {
					text = "Keep holding...";
				}
			} else {
				text = "Someone's driving";
			}
			promptSub.text = text;
			ringFill.fillAmount = progress;
			float r_2;
			float g_2;
			float b_2;
			float a_2;
			if (!busy) {
				if (!reach) {
					r_2 = GrahamVRForkliftUI.RingOff.r;
					g_2 = GrahamVRForkliftUI.RingOff.g;
					b_2 = GrahamVRForkliftUI.RingOff.b;
					a_2 = GrahamVRForkliftUI.RingOff.a;
				} else {
					var r_4 = GrahamVRForkliftUI.RingReach.r;
					var g_4 = GrahamVRForkliftUI.RingReach.g;
					var b_4 = GrahamVRForkliftUI.RingReach.b;
					var a_4 = GrahamVRForkliftUI.RingReach.a;
					var r_5 = GrahamVRForkliftUI.RingOff.r;
					var g_5 = GrahamVRForkliftUI.RingOff.g;
					var b_5 = GrahamVRForkliftUI.RingOff.b;
					var a_5 = GrahamVRForkliftUI.RingOff.a;
					var num = Mathf.Sin(Time.time * 6f);
					r_2 = r_5 + (r_4 - r_5) * ((num * 0.5f + 0.5f) < 0 ? 0 : (num * 0.5f + 0.5f > 1f ? 1f : num * 0.5f + 0.5f));
					g_2 = g_5 + (g_4 - g_5) * ((num * 0.5f + 0.5f) < 0 ? 0 : (num * 0.5f + 0.5f > 1f ? 1f : num * 0.5f + 0.5f));
					b_2 = b_5 + (b_4 - b_5) * ((num * 0.5f + 0.5f) < 0 ? 0 : (num * 0.5f + 0.5f > 1f ? 1f : num * 0.5f + 0.5f));
					a_2 = a_5 + (a_4 - a_5) * ((num * 0.5f + 0.5f) < 0 ? 0 : (num * 0.5f + 0.5f > 1f ? 1f : num * 0.5f + 0.5f));
				}
			} else {
				r_2 = GrahamVRForkliftUI.RingBusy.r;
				g_2 = GrahamVRForkliftUI.RingBusy.g;
				b_2 = GrahamVRForkliftUI.RingBusy.b;
				a_2 = GrahamVRForkliftUI.RingBusy.a;
			}
			ringBack.color = new Color(r_2, g_2, b_2, a_2);
			float b_3;
			float a_3;
			float r_3;
			float g_3;
			if (!busy) {
				b_3 = GrahamVRForkliftUI.TextMain.b;
				a_3 = GrahamVRForkliftUI.TextMain.a;
				r_3 = GrahamVRForkliftUI.TextMain.r;
				g_3 = GrahamVRForkliftUI.TextMain.g;
			} else {
				b_3 = GrahamVRForkliftUI.TextFaint.b;
				a_3 = GrahamVRForkliftUI.TextFaint.a;
				r_3 = GrahamVRForkliftUI.TextFaint.r;
				g_3 = GrahamVRForkliftUI.TextFaint.g;
			}
			ringIcon.color = new Color(r_3, g_3, b_3, a_3);
		}

		private int Gear()
		{
			// Rebuilt from native code (token 0x06000624, RVA 0x318CC3C)
			int num;
			if (!fork.Reversing) {
				if (fork.Speed > 0.3f || !(!(fork.Throttle > 0.05f))) {
					num = 2;
				} else {
					num = 1;
				}
			} else {
				num = 0;
			}
			return num;
		}

		private void RefreshHud(float speed, bool reversing, int gear, float health)
		{
			// Rebuilt from native code (token 0x06000625, RVA 0x318CCA8)
			int mph = Mathf.RoundToInt(Mathf.Abs(speed) * 2.23694f);
			if (mph != shownMph) {
				shownMph = mph;
				hudSpeed.text = mph.ToString() + "<space=14><size=26><cspace=0><color=#9EA6B3>mph</color></size>";
				hudSpeedSmall.text = mph.ToString() + "<space=10><size=19><cspace=0><color=#9EA6B3>mph</color></size>";
			}
			float fill = speed >= 0f ? speed / Mathf.Max(fork.maxSpeed, 0.1f) : -speed / Mathf.Max(fork.maxReverseSpeed, 0.1f);
			Color barColour = reversing ? Amber : Cyan;
			SetBar(speedBar, fill, barColour);
			SetBar(speedBarSmall, fill, barColour);
			if (shownGear != gear) {
				shownGear = gear;
				SetGears(gearsFull, gear);
				SetGears(gearsSmall, gear);
			}
			bool damaged = health < 0.999f;
			if (damaged != hullGroup.gameObject.activeSelf) {
				LayoutFull(damaged);
			}
			int pct = Mathf.CeilToInt(health * 100f);
			if (pct == shownPct) return;
			shownPct = pct;
			Color colour = HealthColour(health);
			hullPct.text = pct.ToString() + "%";
			hullPct.color = colour;
			hullSmall.text = damaged ? "HULL <color=#" + ColorUtility.ToHtmlStringRGB(colour) + ">" + pct.ToString() + "%</color>" : "";
			SetBar(hullBar, health, colour);
		}

		private void UpdateHealthCard(Vector3 head, bool driving)
		{
			// Rebuilt from native code (token 0x06000626, RVA 0x318C4E0)
			float num;
			var health01 = fork.Health01;
			if (driving) {
				num = 0;
				var alpha = healthGroup.alpha;
				var deltaTime = Time.deltaTime;
				healthGroup.alpha = (!(Mathf.Abs(num - alpha) <= deltaTime * 4f) ? alpha + (!(num - alpha >= 0) ? -(deltaTime * 4f) : deltaTime * 4f) : num);
				var gameObject = healthRect.gameObject;
				var alpha2 = healthGroup.alpha;
				gameObject.SetActive(alpha2 > 0.001f);
				return;
			}
			if (!fork.Dead) {
				if (!(health01 < 0.999f)) {
					num = 0;
					var alpha3 = healthGroup.alpha;
					var deltaTime2 = Time.deltaTime;
					healthGroup.alpha = (!(Mathf.Abs(num - alpha3) <= deltaTime2 * 4f) ? alpha3 + (!(num - alpha3 >= 0) ? -(deltaTime2 * 4f) : deltaTime2 * 4f) : num);
					var gameObject2 = healthRect.gameObject;
					var alpha4 = healthGroup.alpha;
					gameObject2.SetActive(alpha4 > 0.001f);
					return;
				}
				if (!(Time.time - fork.LastHitTime < 5f)) {
					num = 0;
					var alpha5 = healthGroup.alpha;
					var deltaTime3 = Time.deltaTime;
					healthGroup.alpha = (!(Mathf.Abs(num - alpha5) <= deltaTime3 * 4f) ? alpha5 + (!(num - alpha5 >= 0) ? -(deltaTime3 * 4f) : deltaTime3 * 4f) : num);
					var gameObject3 = healthRect.gameObject;
					var alpha6 = healthGroup.alpha;
					gameObject3.SetActive(alpha6 > 0.001f);
					return;
				}
			}
			SetHealthCard(health01, fork.Dead);
			PlaceHealthCard(head);
			num = 1f;
			var alpha7 = healthGroup.alpha;
			var deltaTime4 = Time.deltaTime;
			healthGroup.alpha = (!(Mathf.Abs(num - alpha7) <= deltaTime4 * 4f) ? alpha7 + (!(num - alpha7 >= 0) ? -(deltaTime4 * 4f) : deltaTime4 * 4f) : num);
			healthRect.gameObject.SetActive(healthGroup.alpha > 0.001f);
		}

		private void SetHealthCard(float h, bool dead)
		{
			// Rebuilt from native code (token 0x06000627, RVA 0x318D9A4)
			string text;
			var color = GrahamVRForkliftUI.HealthColour(h);
			var textMeshProUGUI = healthText;
			if (!dead) {
				var num = (Mathf.Ceil(h * 100f) == float.PositiveInfinity ? -0x80000000 : Mathf.CeilToInt(h * 100f));
				text = num.ToString() + "%";
			} else {
				text = "DESTROYED";
			}
			textMeshProUGUI.text = text;
			float r;
			float g;
			float b;
			float a;
			if (!dead) {
				r = color.r;
				g = color.g;
				b = color.b;
				a = color.a;
			} else {
				r = GrahamVRForkliftUI.Red.r;
				g = GrahamVRForkliftUI.Red.g;
				b = GrahamVRForkliftUI.Red.b;
				a = GrahamVRForkliftUI.Red.a;
			}
			healthText.color = new Color(r, g, b, a);
			GrahamVRForkliftUI.SetBar(healthBar, (dead ? 0 : h), color);
		}

		private void PlaceHealthCard(Vector3 head)
		{
			// Rebuilt from native code (token 0x06000628, RVA 0x318DB9C)
			var position = this.transform.position;
			healthRect.position = new Vector3(position.x + (fork.roofHeightLocal + 0.55f) * Vector3.up.x, position.y + Vector3.up.y * (fork.roofHeightLocal + 0.55f), position.z + Vector3.up.z * (fork.roofHeightLocal + 0.55f));
			var position2 = healthRect.position;
			var local = (position2.z - head.z) * (position2.z - head.z) + ((position2.x - head.x) * (position2.x - head.x) + (position2.y - head.y) * 0.4f * ((position2.y - head.y) * 0.4f));
			float x;
			float y;
			float z;
			if (!(!(local > 1e-04f))) {
				var rectTransform = healthRect;
				if (!(Mathf.Sqrt(local) > 1e-05f)) {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					z = Vector3.zero.z;
				} else {
					x = (position2.x - head.x) / Mathf.Sqrt(local);
					y = (position2.y - head.y) * 0.4f / Mathf.Sqrt(local);
					z = (position2.z - head.z) / Mathf.Sqrt(local);
				}
				rectTransform.rotation = Quaternion.LookRotation(new Vector3(x, y, z), Vector3.up);
			}
			var position3 = healthRect.position;
			var local2 = (head.z - position3.z) * (head.z - position3.z) + ((head.x - position3.x) * (head.x - position3.x) + (head.y - position3.y) * (head.y - position3.y));
			var local3 = ((Mathf.Sqrt(local2) * 0.0011f / 3f) < 9e-04f ? 9e-04f : (Mathf.Sqrt(local2) * 0.0011f / 3f > 0.0036f ? 0.0036f : Mathf.Sqrt(local2) * 0.0011f / 3f)) * Vector3.one.x;
			var local4 = ((Mathf.Sqrt(local2) * 0.0011f / 3f) < 9e-04f ? 9e-04f : (Mathf.Sqrt(local2) * 0.0011f / 3f > 0.0036f ? 0.0036f : Mathf.Sqrt(local2) * 0.0011f / 3f)) * Vector3.one.z;
			var local5 = ((Mathf.Sqrt(local2) * 0.0011f / 3f) < 9e-04f ? 9e-04f : (Mathf.Sqrt(local2) * 0.0011f / 3f > 0.0036f ? 0.0036f : Mathf.Sqrt(local2) * 0.0011f / 3f)) * Vector3.one.y;
			healthRect.localScale = new Vector3(local3, local5, local4);
		}

		private static Color HealthColour(float h)
		{
			// Rebuilt from native code (token 0x06000629, RVA 0x318D8D0)
			if (h > 0.5f) {
				return Color.Lerp(Amber, Green, (h - 0.5f) * 2f);
			}
			return Color.Lerp(Red, Amber, h * 2f);
		}

		private void SetOutline(bool on)
		{
			// Rebuilt from native code (token 0x0600062A, RVA 0x318C648)
			if (wheelRenderer == null) return;
			if (outlineMaterial == null) return;
			if (outlined != on) {
				outlined = on;
				wheelRenderer.sharedMaterials = (on ? wheelMatsOutlined : wheelMats);
			}
		}

		private Vector3 WheelPos()
		{
			// Rebuilt from native code (token 0x0600062B, RVA 0x318C3BC)
			if (fork.steeringWheel == null) {
				var position = this.transform.position;
				return new Vector3(position.x + Vector3.up.x * 1.5f, position.y + Vector3.up.y * 1.5f, position.z + Vector3.up.z * 1.5f);
			}
			return fork.steeringWheel.position;
		}

		private void PlacePrompt(Vector3 head, Vector3 wheel)
		{
			// Rebuilt from native code (token 0x0600062C, RVA 0x318CA3C)
			promptRect.position = new Vector3(wheel.x + Vector3.up.x * 0.4f, wheel.y + Vector3.up.y * 0.4f, wheel.z + Vector3.up.z * 0.4f);
			var position = promptRect.position;
			var local = (position.z - head.z) * (position.z - head.z) + ((position.x - head.x) * (position.x - head.x) + (position.y - head.y) * 0.5f * ((position.y - head.y) * 0.5f));
			if (!(local > 1e-04f)) return;
			var rectTransform = promptRect;
			float z;
			float x;
			float y;
			if (!(Mathf.Sqrt(local) > 1e-05f)) {
				z = Vector3.zero.z;
				x = Vector3.zero.x;
				y = Vector3.zero.y;
			} else {
				z = (position.z - head.z) / Mathf.Sqrt(local);
				x = (position.x - head.x) / Mathf.Sqrt(local);
				y = (position.y - head.y) * 0.5f / Mathf.Sqrt(local);
			}
			rectTransform.rotation = Quaternion.LookRotation(new Vector3(x, y, z), Vector3.up);
		}

		private void PlaceHud()
		{
			// Rebuilt from native code (token 0x0600062D, RVA 0x318D2C8)
			var rectTransform = hudRect;
			var vector3 = WheelPos();
			var right = this.transform.right;
			var up = this.transform.up;
			var forward = this.transform.forward;
			rectTransform.position = new Vector3(vector3.x + right.x * 0.36f + up.x * 0.06f + forward.x * 0.05f, vector3.y + right.y * 0.36f + up.y * 0.06f + forward.y * 0.05f, vector3.z + right.z * 0.36f + up.z * 0.06f + forward.z * 0.05f);
			var vector32 = Quaternion.AngleAxis(-25f, this.transform.up) * this.transform.forward;
			var up2 = this.transform.up;
			hudRect.rotation = Quaternion.LookRotation(Quaternion.AngleAxis(25f, new Vector3(vector32.z * up2.y - vector32.y * up2.z, vector32.x * up2.z - vector32.z * up2.x, vector32.y * up2.x - vector32.x * up2.y)) * vector32, this.transform.up);
		}

		private RectTransform MakeCanvas(string name, Vector2 size, float scale, out CanvasGroup group)
		{
			// Rebuilt from native code (token 0x0600062E, RVA 0x318A5CC)
			var typeArray = new System.Type[3];
			var type = typeof(RectTransform);
			if ((object)type != null) {
				if ((object)type == null) {
					throw new System.ArrayTypeMismatchException();
				}
			}
			typeArray[0] = type;
			var type2 = typeof(Canvas);
			if ((object)type2 != null) {
				if ((object)type2 == null) {
					throw new System.ArrayTypeMismatchException();
				}
			}
			typeArray[1] = type2;
			var type3 = typeof(CanvasGroup);
			if ((object)type3 != null) {
				if ((object)type3 == null) {
					throw new System.ArrayTypeMismatchException();
				}
			}
			typeArray[2] = type3;
			var gameObject = new GameObject(name, typeArray);
			gameObject.transform.SetParent(this.transform, false);
			var canvas = gameObject.GetComponent<Canvas>();
			canvas.renderMode = UnityEngine.RenderMode.WorldSpace;
			canvas.sortingOrder = 50;
			var rectTransform = (RectTransform)gameObject.transform;
			rectTransform.sizeDelta = size;
			rectTransform.localScale = new Vector3(Vector3.one.x * scale, Vector3.one.y * scale, Vector3.one.z * scale);
			group = gameObject.GetComponent<CanvasGroup>();
			group.interactable = false;
			group.blocksRaycasts = false;
			return rectTransform;
		}

		private RectTransform MakeCard(RectTransform parent, float x, float y, float w, float h, out RectTransform edge)
		{
			// Rebuilt from native code (token 0x0600062F, RVA 0x318A938)
			var image = MakeImage(parent, "Card", GrahamVRForkliftUI.Rounded(14, 0), GrahamVRForkliftUI.Ink, x, y, w, h, true);
			edge = MakeImage(image.rectTransform, "Edge", GrahamVRForkliftUI.Rounded(14, 1.5f), GrahamVRForkliftUI.Hairline, 0, 0, w, h, true).rectTransform;
			return image.rectTransform;
		}

		private void MakeKey(RectTransform parent, string label, float x, float y, float w, float h, float size)
		{
			// Rebuilt from native code (token 0x06000630, RVA 0x318BBAC)
			var image = MakeImage(parent, "Key", GrahamVRForkliftUI.Rounded(7, 0), GrahamVRForkliftUI.ChipFill, x, y, w, h, true);
			var image2 = MakeImage(parent, "KeyEdge", GrahamVRForkliftUI.Rounded(7, 1.5f), GrahamVRForkliftUI.ChipEdge, x, y, w, h, true);
			MakeText(parent, label, size, GrahamVRForkliftUI.TextKey, x, y, w, h, TextAlignmentOptions.Center, true, 3f);
		}

		private Gears MakeGears(RectTransform parent, float right, float y, float chip, float gap, float size)
		{
			// Rebuilt from native code (token 0x06000631, RVA 0x318B04C)
			Gears gears = new Gears { chips = new Image[3], letters = new TextMeshProUGUI[3] };
			string[] names = new string[] { "R", "N", "D" };
			for (int i = 0; i < 3; i++) {
				float x = right - (chip * 3f + gap * 2f) + (chip + gap) * i;
				gears.chips[i] = MakeImage(parent, "Gear " + names[i], Rounded(7), ChipFill, x, y, chip, chip);
				gears.letters[i] = MakeText(parent, names[i], size, TextFaint, x, y, chip, chip, TextAlignmentOptions.Center, true);
			}
			SetGears(gears, 1);
			return gears;
		}

		private static void SetGears(Gears g, int gear)
		{
			// Rebuilt from native code (token 0x06000632, RVA 0x318D68C)
			Color[] lit = new Color[] { Amber, new Color(0.9f, 0.92f, 0.94f, 1f), Cyan };
			for (int i = 0; i < 3; i++) {
				g.chips[i].color = gear == i ? lit[gear] : ChipFill;
				g.letters[i].color = gear == i ? InkText : TextFaint;
			}
		}

		private SegBar MakeBar(RectTransform parent, int segments, float x, float y, float w, float h)
		{
			// Rebuilt from native code (token 0x06000633, RVA 0x318B400)
			var sprite = GrahamVRForkliftUI.SegmentSprite(segments, 16, 5);
			var segBar = new SegBar { n = segments, seg = 16f, gap = 5f, width = (float)segments * 21f + -5f, back = MakeImage(parent, "BarBack", sprite, GrahamVRForkliftUI.BarOff, x, y, w, h, false), fill = MakeImage(parent, "BarFill", sprite, GrahamVRForkliftUI.Cyan, x, y, w, h, false) };
			segBar.fill.type = UnityEngine.UI.Image.Type.Filled;
			segBar.fill.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
			segBar.fill.fillOrigin = 0;
			segBar.fill.fillAmount = 0;
			return segBar;
		}

		private static void SetBar(SegBar b, float v, Color col)
		{
			// Rebuilt from native code (token 0x06000634, RVA 0x318D534)
			float num;
			int num2;
			if (v <= 0.001f) {
				num2 = 0;
			} else {
				num = Mathf.Ceil((v < 0 ? 0 : (v > 1f ? 1f : v)) * (float)b.n);
				num2 = ((Mathf.Ceil((v < 0 ? 0 : (v > 1f ? 1f : v)) * (float)b.n) == float.PositiveInfinity ? -0x80000000 : Mathf.CeilToInt((v < 0 ? 0 : (v > 1f ? 1f : v)) * (float)b.n)) >= 1 ? ((Mathf.Ceil((v < 0 ? 0 : (v > 1f ? 1f : v)) * (float)b.n) == float.PositiveInfinity ? -0x80000000 : Mathf.CeilToInt((v < 0 ? 0 : (v > 1f ? 1f : v)) * (float)b.n)) < b.n ? (Mathf.Ceil((v < 0 ? 0 : (v > 1f ? 1f : v)) * (float)b.n) == float.PositiveInfinity ? -0x80000000 : Mathf.CeilToInt((v < 0 ? 0 : (v > 1f ? 1f : v)) * (float)b.n)) : b.n) : 1);
			}
			float num3;
			if (num2 >= b.n) {
				num3 = 1f;
			} else {
				num3 = ((b.seg + b.gap) * (float)num2 + b.gap * -0.5f) / b.width;
			}
			b.fill.fillAmount = num3;
			b.fill.color = col;
		}

		private Image MakeRing(RectTransform parent, float x, float y, float size, Color col)
		{
			// Rebuilt from native code (token 0x06000635, RVA 0x318AA98)
			return MakeImage(parent, "Ring", RingSprite(), col, x, y, size, size, false);
		}

		private Image MakeImage(RectTransform parent, string name, Sprite sprite, Color col, float x, float y, float w, float h, bool sliced = true)
		{
			// Rebuilt from native code (token 0x06000636, RVA 0x318B8E4)
			GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
			go.transform.SetParent(parent, false);
			Image image = go.GetComponent<Image>();
			image.sprite = sprite;
			image.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
			image.color = col;
			image.raycastTarget = false;
			image.material = OnTop();
			Place(image.rectTransform, x, y, w, h);
			return image;
		}

		private TextMeshProUGUI MakeText(RectTransform parent, string text, float size, Color col, float x, float y, float w, float h, TextAlignmentOptions align = TextAlignmentOptions.MidlineLeft, bool bold = false, float spacing = 0f)
		{
			// Rebuilt from native code (token 0x06000637, RVA 0x318AB6C)
			GameObject go = new GameObject("Text", typeof(RectTransform));
			go.transform.SetParent(parent, false);
			TextMeshProUGUI label = go.AddComponent<TextMeshProUGUI>();
			if (font != null) {
				label.font = font;
			}
			label.text = text;
			label.fontSize = size;
			label.color = col;
			label.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
			label.alignment = align;
			label.textWrappingMode = TextWrappingModes.NoWrap;
			label.overflowMode = TextOverflowModes.Overflow;
			label.richText = true;
			label.characterSpacing = spacing;
			label.raycastTarget = false;
			Material material = OnTopText(label.fontSharedMaterial);
			if (material != null) {
				label.fontSharedMaterial = material;
			}
			Place(label.rectTransform, x, y, w, h);
			return label;
		}

		private RectTransform Group(RectTransform parent, string name, float x, float y, float w, float h)
		{
			// Rebuilt from native code (token 0x06000638, RVA 0x318B5F4)
			var typeArray = new System.Type[1];
			var type = typeof(RectTransform);
			typeArray[0] = type;
			var gameObject = new GameObject(name, typeArray);
			gameObject.transform.SetParent(parent, false);
			return GrahamVRForkliftUI.Place(((RectTransform)gameObject.transform), x, y, w, h);
		}

		private static RectTransform Place(RectTransform rt, float x, float y, float w, float h)
		{
			// Rebuilt from native code (token 0x06000639, RVA 0x318BE28)
			rt.anchorMax = new Vector2(0, 1f);
			rt.anchorMin = new Vector2(0, 1f);
			rt.pivot = new Vector2(0, 1f);
			rt.anchoredPosition = new Vector2(x, -y);
			rt.sizeDelta = new Vector2(w, h);
			return rt;
		}

		private static void Stretch(RectTransform rt)
		{
			// Rebuilt from native code (token 0x0600063A, RVA 0x318AF58)
			rt.anchorMin = Vector2.zero;
			rt.anchorMax = Vector2.one;
			var x = Vector2.zero.x;
			var y = Vector2.zero.y;
			rt.offsetMax = new Vector2(x, y);
			rt.offsetMin = new Vector2(x, y);
		}

		private static Material OnTop()
		{
			// Rebuilt from native code (token 0x0600063B, RVA 0x318EA30)
			if (GrahamVRForkliftUI.onTopMat == null) {
				GrahamVRForkliftUI.onTopMat = new Material(Canvas.GetDefaultCanvasMaterial()) { name = "Forklift UI (on top)" };
				GrahamVRForkliftUI.onTopMat.SetFloat("unity_GUIZTestMode", 8f);
			}
			return GrahamVRForkliftUI.onTopMat;
		}

		private static Material OnTopText(Material m)
		{
			// Rebuilt from native code (token 0x0600063C, RVA 0x318EBA4)
			Material material;
			Material material2 = default;
			if (m == null) {
				material = null;
			} else {
				if (!GrahamVRForkliftUI.onTopText.TryGetValue(m, out material2) || !(!(material2 == null))) {
					var material3 = new Material(m) { name = m.name + " (on top)" };
					material2 = material3;
					material3.SetFloat("unity_GUIZTestMode", 8f);
					GrahamVRForkliftUI.onTopText[m] = material3;
				}
				material = material2;
			}
			return material;
		}

		private static Sprite Rounded(int radius, float edge = 0f)
		{
			// Rebuilt from native code (token 0x0600063D, RVA 0x318DEAC)
			int key = radius * 1000 + Mathf.RoundToInt(edge * 10f);
			if (rounded.TryGetValue(key, out Sprite cached) && cached != null) return cached;
			int size = radius * 2 + 4;
			Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
			Color32[] pixels = new Color32[size * size];
			for (int y = 0; y < size; y++) {
				float dy = Mathf.Max(0f, Mathf.Max(radius - (y + 0.5f), y + 0.5f - (size - radius)));
				for (int x = 0; x < size; x++) {
					float dx = Mathf.Max(0f, Mathf.Max(radius - (x + 0.5f), x + 0.5f - (size - radius)));
					float d = Mathf.Sqrt(dy * dy + dx * dx);
					float a = Mathf.Clamp01(radius - d + 0.5f);
					if (edge > 0f) {
						a *= Mathf.Clamp01(edge - radius + d + 0.5f);
					}
					pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
				}
			}
			texture.SetPixels32(pixels);
			texture.Apply();
			Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(radius + 1, radius + 1, radius + 1, radius + 1));
			rounded[key] = sprite;
			return sprite;
		}

		private static Sprite SegmentSprite(int n, int seg, int gap)
		{
			// Rebuilt from native code (token 0x0600063E, RVA 0x318E3E4)
			if (segments.TryGetValue(n, out Sprite cached) && cached != null) return cached;
			int width = n * (seg + gap) - gap;
			Texture2D texture = new Texture2D(width, 8, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
			Color32[] pixels = new Color32[width * 8];
			for (int x = 0; x < width; x++) {
				Color32 c = x % (seg + gap) < seg ? new Color32(255, 255, 255, 255) : new Color32(255, 255, 255, 0);
				for (int y = 0; y < 8; y++) {
					pixels[y * width + x] = c;
				}
			}
			texture.SetPixels32(pixels);
			texture.Apply();
			Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, width, 8f), new Vector2(0.5f, 0.5f), 100f);
			segments[n] = sprite;
			return sprite;
		}

		private static Sprite RingSprite()
		{
			// Rebuilt from native code (token 0x0600063F, RVA 0x318E65C)
			if (ringSprite != null) return ringSprite;
			Texture2D texture = new Texture2D(128, 128, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
			Color32[] pixels = new Color32[128 * 128];
			for (int y = 0; y < 128; y++) {
				float dy = y + 0.5f - 64f;
				for (int x = 0; x < 128; x++) {
					float dx = x + 0.5f - 64f;
					float d = Mathf.Sqrt(dy * dy + dx * dx);
					float a = Mathf.Clamp01(62f - d + 0.5f) * Mathf.Clamp01(d - 55f + 0.5f);
					pixels[y * 128 + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
				}
			}
			texture.SetPixels32(pixels);
			texture.Apply();
			ringSprite = Sprite.Create(texture, new Rect(0f, 0f, 128f, 128f), new Vector2(0.5f, 0.5f), 100f);
			return ringSprite;
		}

		private static Sprite WhiteSprite()
		{
			// Rebuilt from native code (token 0x06000640, RVA 0x318B7D4)
			Sprite sprite;
			if (GrahamVRForkliftUI.whiteSprite == null) {
				var sprite2 = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4f, 4f), new Vector2(0.5f, 0.5f));
				GrahamVRForkliftUI.whiteSprite = sprite2;
				sprite = sprite2;
			} else {
				sprite = GrahamVRForkliftUI.whiteSprite;
			}
			return sprite;
		}

		public void PreviewState(Camera cam, bool near, bool reach, bool drivingHud, bool compactHud = false, float holdProgress = 0f, float health01 = 1f, bool busy = false)
		{
			// Rebuilt from native code (token 0x06000641, RVA 0x318ED88)
			BuildUI();
			var position = cam.transform.position;
			outlined = !reach;
			SetOutline(reach);
			promptGroup.alpha = (near ? 1f : 0);
			promptRect.gameObject.SetActive(near);
			if (near) {
				ShowPrompt(busy, reach, holdProgress);
				PlacePrompt(position, WheelPos());
			}
			hudGroup.alpha = (drivingHud ? 1f : 0);
			hudRect.gameObject.SetActive(drivingHud);
			if (drivingHud) {
				shownGear = -1;
				shownMph = -1; shownPct = -1;
				RefreshHud(6.3f, false, 2, health01);
				hudFull.SetActive(!compactHud);
				hudCompact.SetActive(compactHud);
				PlaceHud();
			}
			healthGroup.alpha = (((health01 < 0.999f ? 1 : 0) & (drivingHud ? 0 : 1)) != 0 ? 1f : 0);
			healthRect.gameObject.SetActive((health01 < 0.999f) & !drivingHud);
			if (((health01 < 0.999f ? 1 : 0) & (drivingHud ? 0 : 1)) != 0) {
				SetHealthCard(health01, (health01 <= 0));
				PlaceHealthCard(position);
			}
			var componentsInChildren = GetComponentsInChildren<TextMeshProUGUI>(true);
			for (int local = 0; local < componentsInChildren.Length; local++) {
				componentsInChildren[local].ForceMeshUpdate(false, false);
			}
			Canvas.ForceUpdateCanvases();
		}

		public GrahamVRForkliftUI()
		{
			// Rebuilt from native code (token 0x06000642, RVA 0x318F078)
			drivingSince = -1f;
			promptDistance = 2.6f; controlsTime = 10f;
			shownMph = -1; shownPct = -1;
			shownGear = -1;
		}

		static GrahamVRForkliftUI()
		{
			// Rebuilt from native code (token 0x06000643, RVA 0x318F0A4)
			GrahamVRForkliftUI.Cyan = new Color(0.16470589f, 0.8392157f, 0.91764706f, 1f);
			GrahamVRForkliftUI.Amber = new Color(1f, 0.6901961f, 0.1254902f, 1f);
			GrahamVRForkliftUI.Red = new Color(1f, 0.3529412f, 0.30588236f, 1f);
			GrahamVRForkliftUI.Green = new Color(0.23921569f, 0.8627451f, 0.5176471f, 1f);
			GrahamVRForkliftUI.Ink = new Color(0.043f, 0.055f, 0.071f, 1f);
			GrahamVRForkliftUI.InkText = new Color(0.05f, 0.06f, 0.08f, 1f);
			GrahamVRForkliftUI.TextMain = new Color(0.95f, 0.96f, 0.97f, 1f);
			GrahamVRForkliftUI.TextDim = new Color(0.62f, 0.65f, 0.7f, 1f);
			GrahamVRForkliftUI.TextFaint = new Color(0.4f, 0.43f, 0.48f, 1f);
			GrahamVRForkliftUI.TextKey = new Color(0.82f, 0.85f, 0.88f, 1f);
			GrahamVRForkliftUI.Hairline = new Color(0.17f, 0.19f, 0.23f, 1f);
			GrahamVRForkliftUI.ChipFill = new Color(0.12f, 0.14f, 0.17f, 1f);
			GrahamVRForkliftUI.ChipEdge = new Color(0.22f, 0.25f, 0.29f, 1f);
			GrahamVRForkliftUI.BarOff = new Color(0.16f, 0.18f, 0.22f, 1f);
			GrahamVRForkliftUI.RingOff = new Color(0.2f, 0.22f, 0.26f, 1f);
			GrahamVRForkliftUI.RingReach = new Color(0.32f, 0.35f, 0.4f, 1f);
			GrahamVRForkliftUI.RingBusy = new Color(0.45f, 0.16f, 0.14f, 1f);
			GrahamVRForkliftUI.onTopText = new Dictionary<Material, Material>();
			GrahamVRForkliftUI.rounded = new Dictionary<int, Sprite>();
			GrahamVRForkliftUI.segments = new Dictionary<int, Sprite>();
		}
	}
}
