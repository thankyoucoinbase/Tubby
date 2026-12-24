using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR.Networking
{
	public class GrahamVRLauncherUpdates : MonoBehaviour
	{
		[Serializable]
		public class Post
		{
			public string Tag;

			public string Date;

			public string Title;

			public Sprite Picture;

			[TextArea(4, 12)]
			public string Body;

			public Post()
			{
				// Rebuilt from native code (token 0x06000BE2, RVA 0x2FD73B4)
				Tag = "UPDATE";
				Date = "19 DEC 2026";
				Title = "TUBBY VR IS OUT";
			}
		}

		public List<Post> Posts;

		public TMP_FontAsset Font;

		public Sprite RoundFill;

		public Sprite RoundBorder;

		public Sprite White;

		public Sprite Fallback;

		public GrahamVRLauncher Launcher;

		public Vector3 PopupPosition;

		private const float Unit = 0.0014f;

		private static readonly Color Line;

		private static readonly Color Grey;

		private static readonly Color Dim;

		private CanvasGroup popup;

		private TMP_Text popTag;

		private TMP_Text popDate;

		private TMP_Text popTitle;

		private TMP_Text popBody;

		private Image popPicture;

		private RectTransform popTagBox;

		private bool bWas;

		public bool IsOpen
		{
			get
			{
				// Rebuilt from native code (token 0x06000BD8, RVA 0x2FD7120)
				if (popup == null) {
					return false;
				}
				return popup.gameObject.activeSelf;
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000BD3, RVA 0x2FD4400)
			if (Launcher == null) {
				Launcher = UnityEngine.Object.FindAnyObjectByType<GrahamVRLauncher>();
			}
			this.gameObject.layer = 5;
			var panel = BuildPanel();
			if (Launcher != null) {
				if (!Launcher.Panels.Contains(panel)) {
					Launcher.Panels.Add(panel);
				}
			}
			BuildPopup();
			Close();
		}

		private CanvasGroup BuildPanel()
		{
			// Rebuilt from native code (token 0x06000BD4, RVA 0x2FD45C8)
			var rectTransform = Canvas("Updates Panel", this.transform, new Vector2(420f, 820f));
			var canvasGroup = rectTransform.gameObject.AddComponent<CanvasGroup>();
			var image = Img(rectTransform, "Background", RoundFill, new Color(0, 0, 0, 0.92f), Vector2.zero, Vector2.zero, true, UnityEngine.UI.Image.Type.Sliced);
			var image2 = Img(rectTransform, "Border", RoundBorder, GrahamVRLauncherUpdates.Line, Vector2.zero, Vector2.zero, true, UnityEngine.UI.Image.Type.Sliced);
			Txt(rectTransform, "Label", "UPDATES", 24f, GrahamVRLauncherUpdates.Grey, new Vector2(-30f, 370f), new Vector2(330f, 34f), TextAlignmentOptions.Left).characterSpacing = 6f;
			int num = 0;
			var num2 = 300f;
			var local = 0;
			while (!(local > 5 || local >= Posts.Count)) {
				int idx = default;
				var post = Posts[num];
				idx = num;
				var text = "Post " + num.ToString();
				var typeArray = new System.Type[] { typeof(RectTransform), typeof(UnityEngine.UI.Image) };
				var gameObject = new GameObject(text, typeArray).GetComponent<RectTransform>();
				gameObject.SetParent(rectTransform, false);
				gameObject.anchoredPosition = new Vector2(0, num2 + -50f);
				gameObject.sizeDelta = new Vector2(380f, 116f);
				var image3 = gameObject.GetComponent<UnityEngine.UI.Image>();
				image3.sprite = RoundFill;
				image3.type = UnityEngine.UI.Image.Type.Sliced;
				image3.color = new Color(1f, 1f, 1f, 0);
				var image4 = Img(gameObject, "Border", RoundBorder, new Color(1f, 1f, 1f, 0), Vector2.zero, Vector2.zero, true, UnityEngine.UI.Image.Type.Sliced);
				gameObject.gameObject.AddComponent<BoxCollider>().size = new Vector3(380f, 116f, 20f);
				gameObject.gameObject.layer = this.gameObject.layer;
				var vector2 = TagBox(gameObject, post.Tag, new Vector2(-175f, 28f), 17f).sizeDelta;
				Txt(gameObject, "Date", post.Date, 18f, GrahamVRLauncherUpdates.Dim, new Vector2(vector2.x + -175f + 12f + 90f, 28f), new Vector2(180f, 26f), TextAlignmentOptions.Left).characterSpacing = 2f;
				Txt(gameObject, "Title", post.Title, 30f, new Color(1f, 1f, 1f, 1f), new Vector2(0, -14f), new Vector2(350f, 40f), TextAlignmentOptions.Left).characterSpacing = 3f;
				Dashes(gameObject, new Vector2(0, -54f), 350f);
				var grahamVRPokeButton = gameObject.gameObject.AddComponent<GrahamVRPokeButton>();
				grahamVRPokeButton.Border = image4;
				grahamVRPokeButton.Fill = image3;
				grahamVRPokeButton.Idle = new Color(1f, 1f, 1f, 0f);
				grahamVRPokeButton.Hover = new Color(1f, 1f, 1f, 0.5f);
				grahamVRPokeButton.FillIdle = new Color(1f, 1f, 1f, 0f);
				grahamVRPokeButton.FillHover = new Color(1f, 1f, 1f, 0.04f);
				grahamVRPokeButton.FillPress = new Color(1f, 1f, 1f, 0.15f);
				if (Launcher != null) {
					grahamVRPokeButton.Audio = Launcher.GetComponent<AudioSource>();
				}
				grahamVRPokeButton.OnPressed.AddListener(() => this.Open(idx));
				var local2 = num + 1;
				num = local2;
				num2 = num2 + -128f;
				local = local2;
			}
			if (Posts.Count == 0) {
				var tmP_Text = Txt(rectTransform, "Empty", "No news yet.", 20f, GrahamVRLauncherUpdates.Dim, new Vector2(0, 250f), new Vector2(360f, 30f), TextAlignmentOptions.Center);
			}
			return canvasGroup;
		}

		private void BuildPopup()
		{
			// Rebuilt from native code (token 0x06000BD5, RVA 0x2FD500C)
			var typeArray = new System.Type[1];
			var type = typeof(RectTransform);
			if ((object)type != null) {
				if ((object)type == null) {
					throw new ArrayTypeMismatchException();
				}
			}
			typeArray[0] = type;
			var gameObject = new GameObject("Update Popup", typeArray);
			gameObject.transform.SetParent(this.transform, false);
			gameObject.layer = this.gameObject.layer;
			gameObject.transform.position = PopupPosition;
			gameObject.transform.rotation = Quaternion.identity;
			var rectTransform = (RectTransform)gameObject.transform;
			rectTransform.sizeDelta = new Vector2(900f, 780f);
			var lossyScale = this.transform.lossyScale;
			rectTransform.localScale = new Vector3(Vector3.one.x * 0.0014f / (lossyScale.x < 1e-04f ? 1e-04f : lossyScale.x), Vector3.one.y * 0.0014f / (lossyScale.x < 1e-04f ? 1e-04f : lossyScale.x), Vector3.one.z * 0.0014f / (lossyScale.x < 1e-04f ? 1e-04f : lossyScale.x));
			var canvas = gameObject.AddComponent<UnityEngine.Canvas>();
			canvas.renderMode = UnityEngine.RenderMode.WorldSpace;
			canvas.sortingOrder = 20;
			popup = gameObject.AddComponent<CanvasGroup>();
			var image = Img(rectTransform, "Solid", White, new Color(0, 0, 0, 1f), Vector2.zero, Vector2.zero, true, UnityEngine.UI.Image.Type.Simple);
			image.rectTransform.offsetMin = new Vector2(6f, 6f);
			image.rectTransform.offsetMax = new Vector2(-6f, -6f);
			var image2 = Img(rectTransform, "Background", RoundFill, new Color(0, 0, 0, 1f), Vector2.zero, Vector2.zero, true, UnityEngine.UI.Image.Type.Sliced);
			var image3 = Img(rectTransform, "Border", RoundBorder, new Color(1f, 1f, 1f, 0.7f), Vector2.zero, Vector2.zero, true, UnityEngine.UI.Image.Type.Sliced);
			var typeArray2 = new System.Type[1];
			var type2 = typeof(RectTransform);
			if ((object)type2 != null) {
				if ((object)type2 == null) {
					throw new ArrayTypeMismatchException();
				}
			}
			typeArray2[0] = type2;
			var gameObject2 = new GameObject("Blocker", typeArray2) { layer = this.gameObject.layer };
			gameObject2.transform.SetParent(rectTransform, false);
			var boxCollider = gameObject2.AddComponent<BoxCollider>();
			boxCollider.isTrigger = true;
			boxCollider.center = new Vector3(0, 0, 14f);
			boxCollider.size = new Vector3(8000f, 8000f, 4f);
			popTagBox = TagBox(rectTransform, "UPDATE", new Vector2(-410f, 340f), 18f);
			popTag = popTagBox.GetComponentInChildren<TMP_Text>();
			popDate = Txt(rectTransform, "Date", "", 20f, GrahamVRLauncherUpdates.Grey, new Vector2(-120f, 340f), new Vector2(360f, 30f), TextAlignmentOptions.Left);
			popDate.characterSpacing = 3f;
			Txt(rectTransform, "Hint", "B  CLOSE", 15f, GrahamVRLauncherUpdates.Dim, new Vector2(250f, 340f), new Vector2(160f, 30f), TextAlignmentOptions.Right).characterSpacing = 4f;
			var typeArray3 = new System.Type[2];
			var type3 = typeof(RectTransform);
			if ((object)type3 != null) {
				if ((object)type3 == null) {
					throw new ArrayTypeMismatchException();
				}
			}
			typeArray3[0] = type3;
			var type4 = typeof(UnityEngine.UI.Image);
			if ((object)type4 != null) {
				if ((object)type4 == null) {
					throw new ArrayTypeMismatchException();
				}
			}
			typeArray3[1] = type4;
			var gameObject3 = new GameObject("Close", typeArray3).GetComponent<RectTransform>();
			gameObject3.SetParent(rectTransform, false);
			gameObject3.anchoredPosition = new Vector2(395f, 340f);
			gameObject3.sizeDelta = new Vector2(54f, 54f);
			gameObject3.gameObject.layer = this.gameObject.layer;
			var image4 = gameObject3.GetComponent<UnityEngine.UI.Image>();
			image4.sprite = RoundFill;
			image4.type = UnityEngine.UI.Image.Type.Sliced;
			image4.color = new Color(1f, 1f, 1f, 0);
			var image5 = Img(gameObject3, "Border", RoundBorder, new Color(1f, 1f, 1f, 0.6f), Vector2.zero, Vector2.zero, true, UnityEngine.UI.Image.Type.Sliced);
			var tmP_Text = Txt(gameObject3, "X", "X", 26f, new Color(1f, 1f, 1f, 1f), Vector2.zero, new Vector2(54f, 54f), TextAlignmentOptions.Center);
			gameObject3.gameObject.AddComponent<BoxCollider>().size = new Vector3(54f, 54f, 20f);
			var grahamVRPokeButton = gameObject3.gameObject.AddComponent<GrahamVRPokeButton>();
			grahamVRPokeButton.Border = image5;
			grahamVRPokeButton.Fill = image4;
			grahamVRPokeButton.Label = tmP_Text;
			grahamVRPokeButton.Idle = new Color(1f, 1f, 1f, 0.6f); grahamVRPokeButton.Hover = new Color(1f, 1f, 1f, 1f);
			grahamVRPokeButton.LabelIdle = new Color(1f, 1f, 1f, 1f);
			grahamVRPokeButton.LabelHover = new Color(1f, 1f, 1f, 1f);
			grahamVRPokeButton.FillIdle = new Color(1f, 1f, 1f, 0f); grahamVRPokeButton.FillHover = new Color(1f, 1f, 1f, 0.08f);
			grahamVRPokeButton.FillPress = new Color(1f, 1f, 1f, 0.3f);
			if (Launcher != null) {
				grahamVRPokeButton.Audio = Launcher.GetComponent<AudioSource>();
			}
			grahamVRPokeButton.OnPressed.AddListener(new UnityEngine.Events.UnityAction(Close));
			Dashes(rectTransform, new Vector2(0, 302f), 820f);
			popTitle = Txt(rectTransform, "Title", "", 42f, new Color(1f, 1f, 1f, 1f), new Vector2(0, 258f), new Vector2(820f, 56f), TextAlignmentOptions.Left);
			popTitle.characterSpacing = 5f;
			popTitle.fontStyle = FontStyles.Bold;
			popPicture = Img(Img(rectTransform, "Picture Frame", RoundFill, new Color(1f, 1f, 1f, 0.05f), new Vector2(0, 100f), new Vector2(820f, 240f), false, UnityEngine.UI.Image.Type.Sliced).rectTransform, "Picture", null, new Color(1f, 1f, 1f, 1f), Vector2.zero, new Vector2(820f, 240f), false, UnityEngine.UI.Image.Type.Simple);
			popPicture.preserveAspect = true;
			popBody = Txt(rectTransform, "Body", "", 21f, new Color(1f, 1f, 1f, 1f), new Vector2(0, -205f), new Vector2(820f, 320f), TextAlignmentOptions.TopLeft);
			popBody.textWrappingMode = TextWrappingModes.Normal;
			popBody.lineSpacing = 8f;
		}

		public void Open(int i)
		{
			// Rebuilt from native code (token 0x06000BD6, RVA 0x2FD6D84)
			if (i < 0 || i >= Posts.Count || popup == null) return;
			Post post = Posts[i];
			popTag.text = post.Tag.ToUpperInvariant();
			popTagBox.sizeDelta = new Vector2(TagWidth(post.Tag, 18f), popTagBox.sizeDelta.y);
			popTagBox.anchoredPosition = new Vector2(popTagBox.sizeDelta.x * 0.5f - 410f, 340f);
			popDate.rectTransform.anchoredPosition = new Vector2(popTagBox.sizeDelta.x - 410f + 14f + 180f, 340f);
			popDate.text = post.Date;
			popTitle.text = post.Title;
			popBody.text = post.Body;
			popPicture.sprite = post.Picture != null ? post.Picture : Fallback;
			popPicture.enabled = popPicture.sprite != null;
			popup.gameObject.SetActive(true);
			popup.alpha = 1f;
		}

		public void Close()
		{
			// Rebuilt from native code (token 0x06000BD7, RVA 0x2FD5F24)
			if (popup == null) return;
			popup.gameObject.SetActive(false);
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000BD9, RVA 0x2FD71B4)
			bool flag2;
			if (!this.IsOpen) {
				flag2 = false;
				bWas = flag2;
				return;
			}
			bool flag3 = false;
			var deviceAtXRNode = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(UnityEngine.XR.XRNode.RightHand);
			if (deviceAtXRNode.isValid) {
				deviceAtXRNode.TryGetFeatureValue(UnityEngine.XR.CommonUsages.secondaryButton, out flag3);
			}
			bool flag;
			if (!Input.GetKeyDown(KeyCode.Escape)) {
				if (!flag3) {
					flag2 = flag3;
					bWas = flag2;
					return;
				}
				flag = flag3;
			} else {
				flag3 = true;
				flag = true;
			}
			if (bWas) {
				flag2 = flag;
				bWas = flag2;
				return;
			}
			Close();
			flag2 = flag3;
			bWas = flag2;
		}

		private RectTransform Canvas(string name, Transform parent, Vector2 size)
		{
			// Rebuilt from native code (token 0x06000BDA, RVA 0x2FD5FB8)
			var typeArray = new System.Type[] { typeof(RectTransform) };
			var gameObject = new GameObject(name, typeArray) { layer = this.gameObject.layer };
			var rectTransform = (RectTransform)gameObject.transform;
			rectTransform.SetParent(parent, false);
			rectTransform.sizeDelta = size;
			var lossyScale = parent.lossyScale;
			rectTransform.localScale = new Vector3(Vector3.one.x * 0.0014f / (lossyScale.x < 1e-04f ? 1e-04f : lossyScale.x), Vector3.one.y * 0.0014f / (lossyScale.x < 1e-04f ? 1e-04f : lossyScale.x), Vector3.one.z * 0.0014f / (lossyScale.x < 1e-04f ? 1e-04f : lossyScale.x));
			gameObject.AddComponent<UnityEngine.Canvas>().renderMode = UnityEngine.RenderMode.WorldSpace;
			gameObject.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 4f;
			return rectTransform;
		}

		private RectTransform TagBox(RectTransform parent, string tag, Vector2 left, float size)
		{
			// Rebuilt from native code (token 0x06000BDB, RVA 0x2FD69D8)
			string text;
			var num = GrahamVRLauncherUpdates.TagWidth(tag, size);
			var rectTransform = Img(parent, "Tag", RoundBorder, new Color(1f, 1f, 1f, 0.8f), new Vector2(left.x + num * 0.5f, left.y), new Vector2(num, size + 14f), false, UnityEngine.UI.Image.Type.Sliced).rectTransform;
			if (tag != null) {
				text = tag;
			} else {
				text = "";
			}
			Txt(rectTransform, "Text", text.ToUpperInvariant(), size, new Color(1f, 1f, 1f, 1f), Vector2.zero, new Vector2(num, size + 14f), TextAlignmentOptions.Center).characterSpacing = 3f;
			return rectTransform;
		}

		private static float TagWidth(string tag, float size)
		{
			// Rebuilt from native code (token 0x06000BDC, RVA 0x2FD70A0)
			return (float)(tag == null ? "" : tag).Length * size * 0.66f + 20f;
		}

		private void Dashes(RectTransform parent, Vector2 centre, float width)
		{
			// Rebuilt from native code (token 0x06000BDD, RVA 0x2FD6BA4)
			double local;
			double num;
			var num2 = (double)(width / 22f);
			var num3 = System.Math.Truncate(num2);
			var num4 = num2 - System.Math.Truncate(num2);
			if (width / 22f >= 0) {
				if (num4 != 0.5) {
					num = System.Math.Floor((double)(width / 22f) + 0.5);
				} else {
					local = 1.0;
					num = (((long)num3 & 1) == 0 ? num3 : num3 + local);
				}
			} else if (num4 != -0.5) {
				num = System.Math.Ceiling((double)(width / 22f) + -0.5);
			} else {
				local = -1.0;
				num = (((long)num3 & 1) == 0 ? num3 : num3 + local);
			}
			if (!(num != double.PositiveInfinity) || (int)num < 1) return;
			var local2 = 0;
			var local3 = 0;
			while (true) {
				var image = Img(parent, "Dash", White, GrahamVRLauncherUpdates.Line, new Vector2(centre.x + width * -0.5f + 11f + (float)local2, centre.y), new Vector2(13f, 2f), false, UnityEngine.UI.Image.Type.Simple);
				if (local3 + 1 < (int)num) {
					local2 += 22;
					local3++;
					continue;
				}
				break;
			}
		}

		private Image Img(RectTransform parent, string name, Sprite s, Color c, Vector2 pos, Vector2 size, bool stretch, Image.Type type)
		{
			// Rebuilt from native code (token 0x06000BDE, RVA 0x2FD6274)
			var typeArray = new System.Type[2];
			var type2 = typeof(RectTransform);
			if ((object)type2 != null) {
				if ((object)type2 == null) {
					throw new ArrayTypeMismatchException();
				}
			}
			typeArray[0] = type2;
			var type3 = typeof(UnityEngine.UI.Image);
			if ((object)type3 != null) {
				if ((object)type3 == null) {
					throw new ArrayTypeMismatchException();
				}
			}
			typeArray[1] = type3;
			var gameObject = new GameObject(name, typeArray) { layer = this.gameObject.layer };
			var rectTransform = (RectTransform)gameObject.transform;
			rectTransform.SetParent(parent, false);
			if (!stretch) {
				rectTransform.anchoredPosition = pos;
				rectTransform.sizeDelta = size;
			} else {
				rectTransform.anchorMin = Vector2.zero;
				rectTransform.anchorMax = Vector2.one;
				var x = Vector2.zero.x;
				var y = Vector2.zero.y;
				rectTransform.offsetMax = new Vector2(x, y);
				rectTransform.offsetMin = new Vector2(x, y);
			}
			var image = gameObject.GetComponent<UnityEngine.UI.Image>();
			image.sprite = s;
			image.type = ((s != null) ? type : 0);
			image.color = c;
			image.raycastTarget = false;
			return image;
		}

		private TMP_Text Txt(RectTransform parent, string name, string text, float size, Color c, Vector2 pos, Vector2 box, TextAlignmentOptions align)
		{
			// Rebuilt from native code (token 0x06000BDF, RVA 0x2FD6678)
			var typeArray = new System.Type[] { typeof(RectTransform) };
			var gameObject = new GameObject(name, typeArray) { layer = this.gameObject.layer };
			var rectTransform = (RectTransform)gameObject.transform;
			rectTransform.SetParent(parent, false);
			rectTransform.anchoredPosition = pos;
			rectTransform.sizeDelta = box;
			var textMeshProUGUI = gameObject.AddComponent<TextMeshProUGUI>();
			if ((bool)Font) {
				textMeshProUGUI.font = Font;
			}
			textMeshProUGUI.text = text;
			textMeshProUGUI.fontSize = size;
			textMeshProUGUI.color = c;
			textMeshProUGUI.alignment = align;
			textMeshProUGUI.raycastTarget = false;
			textMeshProUGUI.textWrappingMode = TextWrappingModes.NoWrap;
			textMeshProUGUI.overflowMode = TextOverflowModes.Overflow;
			return textMeshProUGUI;
		}

		public GrahamVRLauncherUpdates()
		{
			// Rebuilt from native code (token 0x06000BE0, RVA 0x2FD72A0)
			Posts = new List<Post>();
			PopupPosition = new Vector3(0.38f, 1.4f, 1.18f);
		}

		static GrahamVRLauncherUpdates()
		{
			// Rebuilt from native code (token 0x06000BE1, RVA 0x2FD7340)
			GrahamVRLauncherUpdates.Line = new Color(1f, 1f, 1f, 0.16f);
			GrahamVRLauncherUpdates.Grey = new Color(0.72f, 0.72f, 0.72f, 1f);
			GrahamVRLauncherUpdates.Dim = new Color(0.5f, 0.5f, 0.5f, 1f);
		}
	}
}
