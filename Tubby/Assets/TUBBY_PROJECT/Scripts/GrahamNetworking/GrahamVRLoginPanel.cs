using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GrahamVR.Networking
{
	public class GrahamVRLoginPanel : MonoBehaviour
	{
		public static readonly (GrahamVRSecureLogin.Step step, string label)[] Lines;

		private static readonly string[] Spinner;

		private const string White = "#f2f2f2";

		private const string Grey = "#5a5a5a";

		private const string Green = "#5dff8a";

		private const string Red = "#ff5a5a";

		private TextMeshProUGUI title;

		private TextMeshProUGUI body;

		private RectTransform scan;

		private CanvasGroup group;

		private Transform eye;

		private float doneAt;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Boot()
		{
			// Rebuilt from native code (token 0x06000938, RVA 0x2FA6654)
			if (Object.FindFirstObjectByType<GrahamVRLoginPanel>() != null) return;
			if (Object.FindFirstObjectByType<GrahamVRLauncher>() != null) return;
			if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex != 0) return;
			var gameObject = new GameObject("[Graham Login Panel]");
			Object.DontDestroyOnLoad(gameObject);
			gameObject.AddComponent<GrahamVRLoginPanel>();
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000939, RVA 0x2FA67D0)
			var grahamVRSecureLoginSettings = UnityEngine.Resources.Load<GrahamVRSecureLoginSettings>("SecureLogin");
			var canvas = this.gameObject.AddComponent<Canvas>();
			canvas.renderMode = UnityEngine.RenderMode.WorldSpace;
			canvas.sortingOrder = 500;
			group = this.gameObject.AddComponent<CanvasGroup>();
			var rectTransform = (RectTransform)this.transform;
			rectTransform.sizeDelta = new Vector2(520f, 400f);
			rectTransform.localScale = new Vector3(Vector3.one.x * 0.001f, Vector3.one.y * 0.001f, Vector3.one.z * 0.001f);
			var rectTransform2 = GrahamVRLoginPanel.Image(this.transform, "Border", new Color(1f, 1f, 1f, 1f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
			var rectTransform3 = GrahamVRLoginPanel.Image(this.transform, "Card", new Color(0, 0, 0, 1f), Vector2.zero, Vector2.one, new Vector2(3f, 3f), new Vector2(-3f, -3f));
			title = GrahamVRLoginPanel.Text(this.transform, "Title", 40f, FontStyles.Bold, new Vector2(0, 1f), new Vector2(1f, 1f), new Vector2(32f, -90f), new Vector2(-32f, -26f), grahamVRSecureLoginSettings);
			scan = GrahamVRLoginPanel.Image(this.transform, "Scan", new Color(1f, 1f, 1f, 1f), new Vector2(0, 1f), new Vector2(0, 1f), new Vector2(32f, -100f), new Vector2(112f, -97f));
			var rectTransform4 = GrahamVRLoginPanel.Image(this.transform, "Rule", new Color(1f, 1f, 1f, 0.15f), new Vector2(0, 1f), new Vector2(1f, 1f), new Vector2(32f, -100f), new Vector2(-32f, -97f));
			body = GrahamVRLoginPanel.Text(this.transform, "Steps", 26f, FontStyles.Normal, Vector2.zero, Vector2.one, new Vector2(32f, 24f), new Vector2(-32f, -118f), grahamVRSecureLoginSettings);
			body.lineSpacing = 18f;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600093A, RVA 0x2FA7344)
			if (SceneManager.GetActiveScene().buildIndex != 0) {
				Destroy(gameObject);
				return;
			}
			Follow();
			GrahamVRSecureLogin login = GrahamVRSecureLogin.Instance;
			if (login == null) return;
			string error = login.Error;
			Vector2 size = ((RectTransform)transform).sizeDelta;
			float x = Mathf.PingPong(Time.unscaledTime * 260f, size.x - 64f - 80f);
			scan.offsetMin = new Vector2(x + 32f, scan.offsetMin.y);
			scan.offsetMax = new Vector2(x + 32f + 80f, scan.offsetMax.y);
			scan.GetComponent<UnityEngine.UI.Image>().color = new Color(1f, error == null ? 1f : 0.35f, error == null ? 1f : 0.35f, 1f);
			scan.gameObject.SetActive(!login.Finished);
			title.text = login.Finished ? "Ready. Press PLAY" : (error == null ? "Securing login" : "Login problem");
			StringBuilder sb = new StringBuilder();
			float now = Time.unscaledTime;
			foreach ((GrahamVRSecureLogin.Step step, string label) line in Lines) {
				switch (login.StateOf(line.step)) {
				case GrahamVRSecureLogin.State.Working:
					sb.Append("<color=" + White + ">[" + Spinner[(int)(now * 10f) % Spinner.Length] + "] " + line.label + "</color>\n");
					break;
				case GrahamVRSecureLogin.State.Failed:
					sb.Append("<color=" + Red + ">[x] " + line.label + "</color>\n");
					sb.Append("<size=75%><color=" + Red + ">    <noparse>" + Short(login.Error) + "</noparse></color></size>\n");
					break;
				case GrahamVRSecureLogin.State.Done:
					sb.Append("<color=" + Green + ">[+]</color> <color=" + White + ">" + line.label + "</color>\n");
					break;
				default:
					sb.Append("<color=" + Grey + ">[ ] " + line.label + "</color>\n");
					break;
				}
			}
			body.text = sb.ToString();
			if (!login.Finished) return;
			if (doneAt < 0f) {
				doneAt = Time.unscaledTime;
			}
			group.alpha = 1f - Mathf.Clamp01((Time.unscaledTime - doneAt - 1.8f) / 0.6f);
			if (group.alpha <= 0f) {
				Destroy(gameObject);
			}
		}

		private void Follow()
		{
			// Rebuilt from native code (token 0x0600093B, RVA 0x2FA7A94)
			if (eye != null) {
				Place(Time.unscaledDeltaTime * 3f);
				return;
			}
			var main = Camera.main;
			if (main != null) {
				eye = main.transform;
				Place(1f);
				Place(Time.unscaledDeltaTime * 3f);
			}
		}

		private void Place(float t)
		{
			// Rebuilt from native code (token 0x0600093C, RVA 0x2FA7C3C)
			float y;
			float z;
			float x;
			var forward = eye.forward;
			var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
			if (local < Mathf.Epsilon) {
				y = forward.y;
				z = forward.z;
				x = forward.x;
			} else {
				y = forward.y - Vector3.up.y * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local;
				z = forward.z - Vector3.up.z * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local;
				x = forward.x - Vector3.up.x * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local;
			}
			float y_2;
			float z_2;
			float x_2;
			if (!(Mathf.Sqrt(z * z + (x * x + y * y)) > 1e-05f)) {
				y_2 = Vector3.zero.y;
				z_2 = Vector3.zero.z;
				x_2 = Vector3.zero.x;
			} else {
				y_2 = y / Mathf.Sqrt(z * z + (x * x + y * y));
				z_2 = z / Mathf.Sqrt(z * z + (x * x + y * y));
				x_2 = x / Mathf.Sqrt(z * z + (x * x + y * y));
			}
			float num;
			float num2;
			float num3;
			if (!(x_2 * x_2 + y_2 * y_2 + z_2 * z_2 < 0.01f)) {
				num = y_2;
				num2 = z_2;
				num3 = x_2;
			} else {
				num = Vector3.forward.y;
				num2 = Vector3.forward.z;
				num3 = Vector3.forward.x;
			}
			var position = eye.position;
			var position2 = this.transform.position;
			this.transform.position = new Vector3(position2.x + (t < 0 ? 0 : (t > 1f ? 1f : t)) * (num3 * 1.2f + position.x + Vector3.down.x * 0.1f - position2.x), position2.y + (t < 0 ? 0 : (t > 1f ? 1f : t)) * (num * 1.2f + position.y + Vector3.down.y * 0.1f - position2.y), position2.z + (t < 0 ? 0 : (t > 1f ? 1f : t)) * (num2 * 1.2f + position.z + Vector3.down.z * 0.1f - position2.z));
			this.transform.rotation = Quaternion.Slerp(this.transform.rotation, Quaternion.LookRotation(new Vector3(num3, num, num2)), t);
		}

		private static string Short(string s)
		{
			// Rebuilt from native code (token 0x0600093D, RVA 0x2FA7B90)
			var text = (s == null ? "" : s).Replace('\n', ' ');
			if (text.Length < 49) {
				return text;
			}
			return text.Substring(0, 45) + "...";
		}

		private static RectTransform Image(Transform parent, string name, Color c, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
		{
			// Rebuilt from native code (token 0x0600093E, RVA 0x2FA6D64)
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
			gameObject.transform.SetParent(parent, false);
			gameObject.GetComponent<UnityEngine.UI.Image>().color = c;
			var rectTransform = (RectTransform)gameObject.transform;
			rectTransform.anchorMin = aMin;
			rectTransform.anchorMax = aMax;
			rectTransform.offsetMin = oMin;
			rectTransform.offsetMax = oMax;
			return rectTransform;
		}

		private static TextMeshProUGUI Text(Transform parent, string name, float size, FontStyles style, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax, GrahamVRSecureLoginSettings s)
		{
			// Rebuilt from native code (token 0x0600093F, RVA 0x2FA7018)
			var typeArray = new System.Type[] { typeof(RectTransform) };
			var gameObject = new GameObject(name, typeArray);
			gameObject.transform.SetParent(parent, false);
			var textMeshProUGUI = gameObject.AddComponent<TextMeshProUGUI>();
			if (!(s == null || s.Font == null)) {
				textMeshProUGUI.font = s.Font;
			}
			textMeshProUGUI.fontSize = size;
			textMeshProUGUI.fontStyle = style;
			textMeshProUGUI.color = new Color(1f, 1f, 1f, 1f);
			textMeshProUGUI.richText = true;
			textMeshProUGUI.alignment = TextAlignmentOptions.TopLeft;
			var rectTransform = (RectTransform)gameObject.transform;
			rectTransform.anchorMin = aMin;
			rectTransform.anchorMax = aMax;
			rectTransform.offsetMin = oMin;
			rectTransform.offsetMax = oMax;
			return textMeshProUGUI;
		}

		public GrahamVRLoginPanel()
		{
			// Rebuilt from native code (token 0x06000940, RVA 0x2FA7FDC)
			doneAt = -1f;
		}

		static GrahamVRLoginPanel()
		{
			// Rebuilt from native code (token 0x06000941, RVA 0x2FA7FEC)
			Lines = new (GrahamVRSecureLogin.Step, string)[] {
				(GrahamVRSecureLogin.Step.Backend, "Tubby servers"),
				(GrahamVRSecureLogin.Step.Meta, "Meta account"),
				(GrahamVRSecureLogin.Step.Integrity, "Device integrity"),
				(GrahamVRSecureLogin.Step.Token, "Secure token"),
				(GrahamVRSecureLogin.Step.PlayFab, "PlayFab sign-in"),
				(GrahamVRSecureLogin.Step.BanCheck, "Ban check")
			};
			Spinner = new string[] { "|", "/", "-", "\\" };
		}
	}
}
