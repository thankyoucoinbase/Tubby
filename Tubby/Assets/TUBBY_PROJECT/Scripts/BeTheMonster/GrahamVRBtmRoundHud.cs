using System.Collections.Generic;
using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR.BTM
{
	public class GrahamVRBtmRoundHud : MonoBehaviour
	{
		public TMP_FontAsset font;

		public float distance;

		public float drop;

		public float goTime;

		public float finalSeconds;

		private static readonly Color Red;

		private static readonly Color Teal;

		private static readonly Color Yellow;

		private Canvas canvas;

		private CanvasGroup group;

		private Image frame;

		private TMP_Text title;

		private TMP_Text body;

		private TMP_Text statTime;

		private TMP_Text statMon;

		private TMP_Text statSurv;

		private TMP_Text footer;

		private GameObject bodyGo;

		private float alpha;

		private float nextFill;

		private bool showing;

		private Image border;

		private string lastBody;

		private Transform cam;

		public bool showPanel;

		private GrahamVRBtmRoundManager hooked;

		private bool wasMonster;

		private bool wasSurvivor;

		private void Build()
		{
			// Rebuilt from native code (token 0x06000E67, RVA 0x302432C)
			var typeArray = new System.Type[1];
			var type = typeof(RectTransform);
			if ((object)type != null) {
				if ((object)type == null) {
					throw new System.ArrayTypeMismatchException();
				}
			}
			typeArray[0] = type;
			var gameObject = new GameObject("BTM Round HUD", typeArray);
			gameObject.transform.SetParent(this.transform, false);
			canvas = gameObject.AddComponent<Canvas>();
			canvas.renderMode = UnityEngine.RenderMode.WorldSpace;
			canvas.sortingOrder = 50;
			group = gameObject.AddComponent<CanvasGroup>();
			group.alpha = 0;
			group.interactable = false;
			group.blocksRaycasts = false;
			var rectTransform = (RectTransform)gameObject.transform;
			rectTransform.sizeDelta = new Vector2(900f, 560f);
			rectTransform.localScale = new Vector3(Vector3.one.x * 0.001f, Vector3.one.y * 0.001f, Vector3.one.z * 0.001f);
			frame = GrahamVRBtmRoundHud.Img(rectTransform, "Frame", new Color(0.03f, 0.03f, 0.05f, 0.82f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
			border = GrahamVRBtmRoundHud.Img(rectTransform, "Border", GrahamVRBtmRoundHud.Red, new Vector2(0, 1f), Vector2.one, new Vector2(0f, -8f), Vector2.zero);
			border.raycastTarget = false;
			title = Txt(rectTransform, "Title", 64f, FontStyles.Bold, new Vector2(0, 1f), Vector2.one, new Vector2(30f, -110f), new Vector2(-30f, -20f));
			body = Txt(rectTransform, "Body", 30f, FontStyles.Normal, new Vector2(0, 0), Vector2.one, new Vector2(40f, 160f), new Vector2(-40f, -120f));
			body.alignment = TextAlignmentOptions.TopLeft;
			body.enableWordWrapping = true;
			bodyGo = body.gameObject;
			var typeArray2 = new System.Type[1];
			var type2 = typeof(RectTransform);
			if ((object)type2 != null) {
				if ((object)type2 == null) {
					throw new System.ArrayTypeMismatchException();
				}
			}
			typeArray2[0] = type2;
			var gameObject2 = new GameObject("Stats", typeArray2).GetComponent<RectTransform>();
			gameObject2.SetParent(rectTransform, false);
			gameObject2.anchorMin = new Vector2(0, 0);
			gameObject2.anchorMax = new Vector2(1f, 0);
			gameObject2.offsetMin = new Vector2(30f, 50f);
			gameObject2.offsetMax = new Vector2(-30f, 150f);
			statTime = Stat(gameObject2, 0, "TIME");
			statMon = Stat(gameObject2, 1, "MONSTERS");
			statSurv = Stat(gameObject2, 2, "SURVIVORS");
			footer = Txt(rectTransform, "Footer", 22f, FontStyles.Normal, new Vector2(0, 0), new Vector2(1f, 0), new Vector2(30f, 8f), new Vector2(-30f, 46f));
			footer.color = new Color(1f, 1f, 1f, 0.6f);
			gameObject.SetActive(false);
		}

		private TMP_Text Stat(RectTransform row, int i, string label)
		{
			// Rebuilt from native code (token 0x06000E68, RVA 0x30251E4)
			var image = GrahamVRBtmRoundHud.Img(row, label, new Color(1f, 1f, 1f, 0.07f), new Vector2((float)i / 3f, 0), new Vector2((float)(i + 1) / 3f, 1f), new Vector2(8f, 0f), new Vector2(-8f, float.NaN));
			var tmP_Text = Txt(((RectTransform)image.transform), "Label", 20f, FontStyles.Normal, new Vector2(0, 1f), Vector2.one, new Vector2(0, -34f), new Vector2(0f, -6f));
			tmP_Text.text = label;
			tmP_Text.color = new Color(1f, 1f, 1f, 0.65f);
			return Txt(((RectTransform)image.transform), "Value", 46f, FontStyles.Bold, Vector2.zero, Vector2.one, new Vector2(0, 4f), new Vector2(0f, -30f));
		}

		private static Image Img(RectTransform parent, string name, Color c, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
		{
			// Rebuilt from native code (token 0x06000E69, RVA 0x3024BEC)
			var typeArray = new System.Type[2];
			var type = typeof(RectTransform);
			if ((object)type != null) {
				if ((object)type == null) {
					throw new System.ArrayTypeMismatchException();
				}
			}
			typeArray[0] = type;
			var type2 = typeof(UnityEngine.UI.Image);
			if ((object)type2 != null) {
				if ((object)type2 == null) {
					throw new System.ArrayTypeMismatchException();
				}
			}
			typeArray[1] = type2;
			var gameObject = new GameObject(name, typeArray);
			var rectTransform = (RectTransform)gameObject.transform;
			rectTransform.SetParent(parent, false);
			rectTransform.anchorMin = aMin;
			rectTransform.anchorMax = aMax;
			rectTransform.offsetMin = oMin;
			rectTransform.offsetMax = oMax;
			var image = gameObject.GetComponent<UnityEngine.UI.Image>();
			image.color = c;
			image.raycastTarget = false;
			return image;
		}

		private TMP_Text Txt(RectTransform parent, string name, float size, FontStyles style, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
		{
			// Rebuilt from native code (token 0x06000E6A, RVA 0x3024EB8)
			var typeArray = new System.Type[] { typeof(RectTransform) };
			var gameObject = new GameObject(name, typeArray);
			var rectTransform = (RectTransform)gameObject.transform;
			rectTransform.SetParent(parent, false);
			rectTransform.anchorMin = aMin;
			rectTransform.anchorMax = aMax;
			rectTransform.offsetMin = oMin;
			rectTransform.offsetMax = oMax;
			var textMeshProUGUI = gameObject.AddComponent<TextMeshProUGUI>();
			if ((bool)font) {
				textMeshProUGUI.font = font;
			}
			textMeshProUGUI.fontSize = size;
			textMeshProUGUI.fontStyle = style;
			textMeshProUGUI.color = new Color(1f, 1f, 1f, 1f);
			textMeshProUGUI.alignment = TextAlignmentOptions.Center;
			textMeshProUGUI.enableWordWrapping = false;
			textMeshProUGUI.raycastTarget = false;
			textMeshProUGUI.richText = true;
			return textMeshProUGUI;
		}

		private void Hook()
		{
			// Rebuilt from native code (token 0x06000E6B, RVA 0x3025480)
			var instance = GrahamVRBtmRoundManager.Instance;
			if (instance == hooked) return;
			if ((bool)hooked) {
				var grahamVRBtmRoundManager = hooked;
				var action = new System.Action<int[], int[], string>(OnRoundStarted);
				grahamVRBtmRoundManager.RoundStarted -= action;
				hooked.RoundEnded -= OnRoundEnded;
			}
			hooked = instance;
			if (!(bool)instance) return;
			var action3 = new System.Action<int[], int[], string>(OnRoundStarted);
			instance.RoundStarted += action3;
			instance.RoundEnded += OnRoundEnded;
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000E6C, RVA 0x30256BC)
			if (!(bool)hooked) return;
			var grahamVRBtmRoundManager = hooked;
			var action = new System.Action<int[], int[], string>(OnRoundStarted);
			grahamVRBtmRoundManager.RoundStarted -= action;
			hooked.RoundEnded -= OnRoundEnded;
		}

		private void OnRoundStarted(int[] monsters, int[] survivors, string map)
		{
			// Rebuilt from native code (token 0x06000E6D, RVA 0x30257DC)
			var localActor = GrahamVRBtmRoundManager.LocalActor;
			wasMonster = (int)System.Array.IndexOf<int>(monsters, localActor) >= 0;
			var num = System.Array.IndexOf<int>(survivors, localActor);
			wasSurvivor = num >= 0;
			if (wasMonster || (num & (1L << 31)) == 0) {
				GrahamVRPurchaseNotice.Show((wasMonster ? "YOU ARE THE MONSTER" : "YOU ARE A SURVIVOR"), (wasMonster ? "Hunt the survivors, rip their arms off and kill them all to win." : "Run away, turn on the generators and escape."), (!wasMonster ? GrahamVRPurchaseNotice.Kind.Info : GrahamVRPurchaseNotice.Kind.Fail), default(System.Nullable<Vector3>));
			}
		}

		private void OnRoundEnded(string winner)
		{
			// Rebuilt from native code (token 0x06000E6E, RVA 0x3025900)
			var flag = winner == "survivors";
			var flag2 = winner == "monsters";
			if (!flag) {
				if (!flag2) return;
			}
			var local = (flag ? "SURVIVORS WIN" : "MONSTERS WIN");
			int num;
			int num2;
			string num3;
			int num4;
			string text;
			if (!flag) {
				if (!flag2) {
					num4 = 2;
					text = "Nobody escaped.";
					GrahamVRPurchaseNotice.Show(local, text, (GrahamVRPurchaseNotice.Kind)num4, default(System.Nullable<Vector3>));
					wasMonster = false;
					wasSurvivor = false;
					return;
				}
				if (wasMonster) {
					num2 = 0;
					num3 = " You won!";
					var text2 = string.Concat((flag ? "The survivors made it out." : "Nobody escaped."), num3);
					num4 = num2;
					text = text2;
					GrahamVRPurchaseNotice.Show(local, text, (GrahamVRPurchaseNotice.Kind)num4, default(System.Nullable<Vector3>));
					wasMonster = false;
					wasSurvivor = false;
					return;
				}
				num = (!wasSurvivor ? 1 : 0);
			} else if ((((!wasSurvivor) & flag2) != false ? wasMonster : wasSurvivor) == false) {
				num = (((!wasMonster) & flag2) != false ? (!wasSurvivor ? 1 : 0) : (!wasMonster ? 1 : 0));
			} else {
				num2 = 0;
				num3 = " You won!";
				var text3 = string.Concat((flag ? "The survivors made it out." : "Nobody escaped."), num3);
				num4 = num2;
				text = text3;
				GrahamVRPurchaseNotice.Show(local, text, (GrahamVRPurchaseNotice.Kind)num4, default(System.Nullable<Vector3>));
				wasMonster = false;
				wasSurvivor = false;
				return;
			}
			if ((num & (1L << 0)) == 0) {
				num2 = 1;
				num3 = " You lost.";
				var text4 = string.Concat((flag ? "The survivors made it out." : "Nobody escaped."), num3);
				num4 = num2;
				text = text4;
				GrahamVRPurchaseNotice.Show(local, text, (GrahamVRPurchaseNotice.Kind)num4, default(System.Nullable<Vector3>));
				wasMonster = false;
				wasSurvivor = false;
				return;
			}
			num4 = 2;
			text = (flag ? "The survivors made it out." : "Nobody escaped.");
			GrahamVRPurchaseNotice.Show(local, text, (GrahamVRPurchaseNotice.Kind)num4, default(System.Nullable<Vector3>));
			wasMonster = false;
			wasSurvivor = false;
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000E6F, RVA 0x3025ABC)
			Hook();
			if (!showPanel) {
				if (!(bool)canvas) return;
				if (!canvas.gameObject.activeSelf) return;
				canvas.gameObject.SetActive(false);
				return;
			}
			if (!((bool)canvas)) {
				Build();
			}
			bool flag;
			if (Time.unscaledTime >= nextFill) {
				nextFill = Time.unscaledTime + 0.15f;
				var flag2 = Fill();
				showing = flag2;
				flag = flag2;
			} else {
				flag = showing;
			}
			var unscaledDeltaTime = Time.unscaledDeltaTime;
			var local = (!(Mathf.Abs((!flag ? 0 : 1f) - alpha) <= unscaledDeltaTime * 3f) ? alpha + (!((!flag ? 0 : 1f) - alpha >= 0) ? -(unscaledDeltaTime * 3f) : unscaledDeltaTime * 3f) : (!flag ? 0 : 1f));
			alpha = local;
			group.alpha = local;
			if (!(canvas.gameObject.activeSelf ^ (!(alpha > 0.001f)))) {
				canvas.gameObject.SetActive(alpha > 0.001f);
			}
			if (alpha <= 0.001f) return;
			Transform transform;
			if (!(bool)cam || !cam.gameObject.activeInHierarchy) {
				if (!(bool)Camera.main) {
					transform = null;
				} else {
					transform = Camera.main.transform;
				}
				cam = transform;
			}
			if (!(bool)cam) return;
			var forward = cam.forward;
			float y;
			float x;
			float z;
			if (!(forward.x * forward.x + forward.z * forward.z < 0.01f)) {
				y = 0;
				x = forward.x;
				z = forward.z;
			} else {
				var up = cam.up;
				y = up.y;
				x = up.x;
				z = up.z;
			}
			float x_2;
			float y_2;
			float z_2;
			if (!(Mathf.Sqrt(z * z + (x * x + y * y)) > 1e-05f)) {
				x_2 = Vector3.zero.x;
				y_2 = Vector3.zero.y;
				z_2 = Vector3.zero.z;
			} else {
				x_2 = x / Mathf.Sqrt(z * z + (x * x + y * y));
				y_2 = y / Mathf.Sqrt(z * z + (x * x + y * y));
				z_2 = z / Mathf.Sqrt(z * z + (x * x + y * y));
			}
			var position = cam.position;
			var transform2 = canvas.transform;
			var position2 = transform2.position;
			float num;
			float num2;
			float num3;
			if ((position2.z - (position.z + z_2 * distance + Vector3.down.z * drop)) * (position2.z - (position.z + z_2 * distance + Vector3.down.z * drop)) + ((position2.x - (position.x + x_2 * distance + Vector3.down.x * drop)) * (position2.x - (position.x + x_2 * distance + Vector3.down.x * drop)) + (position2.y - (position.y + y_2 * distance + Vector3.down.y * drop)) * (position2.y - (position.y + y_2 * distance + Vector3.down.y * drop))) > 4f) {
				num = position.x + x_2 * distance + Vector3.down.x * drop;
				num2 = position.z + z_2 * distance + Vector3.down.z * drop;
				num3 = position.y + y_2 * distance + Vector3.down.y * drop;
			} else {
				var position3 = transform2.position;
				var unscaledDeltaTime2 = Time.unscaledDeltaTime;
				num = position3.x + (position.x + x_2 * distance + Vector3.down.x * drop - position3.x) * ((unscaledDeltaTime2 * 4f) < 0 ? 0 : (unscaledDeltaTime2 * 4f > 1f ? 1f : unscaledDeltaTime2 * 4f));
				num2 = position3.z + (position.z + z_2 * distance + Vector3.down.z * drop - position3.z) * ((unscaledDeltaTime2 * 4f) < 0 ? 0 : (unscaledDeltaTime2 * 4f > 1f ? 1f : unscaledDeltaTime2 * 4f));
				num3 = position3.y + (position.y + y_2 * distance + Vector3.down.y * drop - position3.y) * ((unscaledDeltaTime2 * 4f) < 0 ? 0 : (unscaledDeltaTime2 * 4f > 1f ? 1f : unscaledDeltaTime2 * 4f));
			}
			transform2.position = new Vector3(num, num3, num2);
			var position4 = transform2.position;
			var position5 = cam.position;
			transform2.rotation = Quaternion.LookRotation(new Vector3(position4.x - position5.x, position4.y - position5.y, position4.z - position5.z));
		}

		private bool Fill()
		{
			// Rebuilt from native code (token 0x06000E70, RVA 0x3026064)
			GrahamVRBtmRoundManager manager = GrahamVRBtmRoundManager.Instance;
			if (!manager || !PhotonNetwork.InRoom) {
				return false;
			}
			BtmRound r = manager.Round;
			if (!r.active) {
				return false;
			}
			bool monster = manager.LocalIsMonster;
			bool survivor = manager.LocalIsSurvivor;
			if (!monster && !survivor) {
				return false;
			}
			float prepLeft = GrahamVRBtmRoundProps.PrepLeft(r);
			float roundLeft = GrahamVRBtmRoundProps.RoundLeft(r);
			bool justStarted = goTime > (float)(PhotonNetwork.Time - GrahamVRBtmRoundProps.PlayStart(r));
			if (!(prepLeft > 0f) && roundLeft > finalSeconds && !justStarted) {
				return false;
			}
			Color accent = monster ? Red : Teal;
			border.color = accent;
			statMon.text = r.monsters.Length.ToString();
			statMon.color = Red;
			statSurv.text = r.survivors.Length + "/" + r.startSurvivors.Length;
			statSurv.color = Teal;
			if (prepLeft > 0f) {
				title.text = monster ? "YOU ARE THE MONSTER" : "YOU ARE A SURVIVOR";
				title.color = accent;
				string how = monster ? MonsterHow() : SurvivorHow();
				if (how != lastBody) {
					lastBody = how;
					body.text = how;
				}
				statTime.text = Clock(r.duration);
				statTime.color = Color.white;
				footer.text = (monster ? "YOU'RE LET LOOSE IN " : "THE MONSTER ARRIVES IN ") + "<color=#FFDB40>" + Mathf.CeilToInt(prepLeft) + "</color>";
			} else if (justStarted) {
				title.text = monster ? "HUNT THEM DOWN!" : "RUN! THE MONSTER IS LOOSE";
				title.color = accent;
				statTime.text = Clock(roundLeft);
				statTime.color = Color.white;
				int done = GrahamVRBtmGenerator.CountDone(r.map, out int total);
				footer.text = total > 0 ? "GENERATORS <color=#FFDB40>" + done + "/" + total + "</color>" : "";
			} else {
				bool lit = roundLeft > 10f || !(Mathf.Repeat(Time.unscaledTime, 1f) < 0.5f);
				title.text = Mathf.CeilToInt(roundLeft) + " SECONDS LEFT";
				title.color = lit ? Yellow : Color.white;
				statTime.text = Clock(roundLeft);
				statTime.color = Yellow;
				footer.text = monster ? "CATCH THEM BEFORE TIME RUNS OUT!" : "TURN ON THE GENERATORS AND ESCAPE!";
			}
			SetCompact(!(prepLeft > 0f));
			return true;
		}

		private void SetCompact(bool compact)
		{
			// Rebuilt from native code (token 0x06000E71, RVA 0x30270F4)
			int num;
			var transform = canvas.transform;
			if (!compact) {
				num = 0x440C0000;
			} else {
				num = 0x43960000;
			}
			((RectTransform)transform).sizeDelta = new Vector2(900f, System.BitConverter.Int32BitsToSingle(num));
			bodyGo.SetActive(!compact);
		}

		private static string MonsterHow()
		{
			// Rebuilt from native code (token 0x06000E72, RVA 0x3026B70)
			GrahamVRBtmMonsterCatalog.Monster m = GrahamVRBtmMonsterAvatars.LocalMonster;
			List<string> lines = new List<string> {
				"<color=#FF4D4D>GOAL:</color> catch every survivor before they power the generators and escape.",
				"<color=#FFDB40>GRIP</color> near a survivor to grab and carry them.",
				"Grab a limb with your <color=#FFDB40>OTHER HAND</color> and pull apart to rip it off.",
				"Rip off the head, split them, or tear 3 limbs = <color=#FF4D4D>KILL</color>.",
				"Punch forklifts to wreck them - they <color=#FF8030>EXPLODE</color> and hurt survivors nearby. You can't drive them."
			};
			if (m != null && m.ability != GrahamVRBtmMonsterCatalog.Ability.None) {
				if (m.ability == GrahamVRBtmMonsterCatalog.Ability.LongPinch) {
					lines.Add("Your long pincers grab from far away and rip easily.");
				} else {
					lines.Add("Press <color=#FFDB40>A</color> for " + (string.IsNullOrEmpty(m.abilityName) ? m.ability.ToString() : m.abilityName.ToUpper()) + ".");
				}
			}
			return "- " + string.Join("\n- ", lines);
		}

		private static string SurvivorHow()
		{
			// Rebuilt from native code (token 0x06000E73, RVA 0x3026B30)
			return "- <color=#2AD6EB>GOAL:</color> turn on all the <color=#FFDB40>GENERATORS</color>, then reach the <color=#33FF55>ESCAPE</color> point.\n- Grab the wheel on top of a generator and spin it round to 100%.\n- Run, hide and stick together - the monster can grab and carry you.\n- Losing an arm or leg won't kill you... losing 3, or your head, will.\n- Drive forklifts to escape - but stay away when one is about to <color=#FF8030>BLOW UP</color>.\n- If you die you go back to the waiting room.";
		}

		private static string Clock(float s)
		{
			// Rebuilt from native code (token 0x06000E74, RVA 0x3026FE4)
			int t = Mathf.Max(0, Mathf.CeilToInt(s));
			return t / 60 + ":" + (t % 60).ToString("00");
		}

		public GrahamVRBtmRoundHud()
		{
			// Rebuilt from native code (token 0x06000E75, RVA 0x30271AC)
			distance = 1.35f; drop = 0.12f; goTime = 4f; finalSeconds = 30f;
		}

		static GrahamVRBtmRoundHud()
		{
			// Rebuilt from native code (token 0x06000E76, RVA 0x30271C0)
			GrahamVRBtmRoundHud.Red = new Color(1f, 0.3f, 0.3f, 1f);
			GrahamVRBtmRoundHud.Teal = new Color(0.16f, 0.84f, 0.92f, 1f);
			GrahamVRBtmRoundHud.Yellow = new Color(1f, 0.86f, 0.25f, 1f);
		}
	}
}
