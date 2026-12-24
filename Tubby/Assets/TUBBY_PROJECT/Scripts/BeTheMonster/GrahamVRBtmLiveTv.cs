using System.Collections.Generic;
using GrahamVR.Networking;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR.BTM
{
	public class GrahamVRBtmLiveTv : MonoBehaviour
	{
		public Camera tvCamera;

		public Renderer screen;

		public TMP_Text label;

		public int feedIndex;

		public int width;

		public int height;

		public float fps;

		public float shotSeconds;

		public float staticOnCut;

		public float sweepDegrees;

		public float followDistance;

		public float followHeight;

		private RenderTexture rt;

		private float staticLevel;

		private static readonly int StaticId;

		private Material mat;

		private float nextRender;

		private float shotStart;

		private float staticUntil;

		private int cycle;

		private Transform shot;

		private string shotMap;

		private GrahamVRNetworkPlayer target;

		private readonly List<Transform> tour;

		private readonly List<string> tourMaps;

		private bool hasFeedNow;

		private GameObject voteGroup;

		private RawImage voteCard;

		private Image[] voteFrame;

		private TMP_Text voteCount;

		private TMP_Text voteWord;

		private TMP_Text voteName;

		private TMP_Text voteHint;

		private string voteMapShown;

		private float nextVoteText;

		private static readonly Dictionary<string, Texture2D> cards;

		private void Start()
		{
			// Rebuilt from native code (token 0x06000DA7, RVA 0x300A534)
			rt = new RenderTexture(width, height, 16) { name = "BTM Live TV " + feedIndex.ToString(), antiAliasing = 1 };
			if ((bool)tvCamera) {
				tvCamera.enabled = false;
				tvCamera.targetTexture = rt;
			}
			if ((bool)screen) {
				mat = screen.material;
				mat.mainTexture = rt;
				mat.SetFloat(GrahamVRBtmLiveTv.StaticId, 1f);
			}
			shotStart = Time.time + shotSeconds * -0.5f * (float)feedIndex;
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000DA8, RVA 0x300A73C)
			if (!(bool)rt) return;
			rt.Release();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000DA9, RVA 0x300A7BC)
			float num;
			if (!hasFeedNow) {
				num = 1f;
			} else if (!(Time.time < staticUntil)) {
				num = 0.04f;
			} else {
				num = 0.9f;
			}
			var deltaTime = Time.deltaTime;
			var local = staticLevel + (!(num - staticLevel >= 0) ? -(deltaTime * (num > staticLevel ? 20f : 3.5f)) : deltaTime * (num > staticLevel ? 20f : 3.5f));
			staticLevel = (!(Mathf.Abs(num - staticLevel) <= deltaTime * (num > staticLevel ? 20f : 3.5f)) ? local : num);
			if (!(bool)mat) return;
			mat.SetFloat(GrahamVRBtmLiveTv.StaticId, staticLevel);
		}

		private static Texture2D CardFor(string id)
		{
			// Rebuilt from native code (token 0x06000DAA, RVA 0x300A908)
			Texture2D texture2D;
			Texture2D texture2D2 = default;
			if (System.String.IsNullOrEmpty(id)) {
				texture2D = null;
			} else {
				if (!GrahamVRBtmLiveTv.cards.TryGetValue(id, out texture2D2)) {
					var texture2D3 = UnityEngine.Resources.Load<Texture2D>("BTM/MapCards/" + id);
					texture2D2 = texture2D3;
					GrahamVRBtmLiveTv.cards[id] = texture2D3;
				}
				texture2D = texture2D2;
			}
			return texture2D;
		}

		private bool UpdateVote()
		{
			// Rebuilt from native code (token 0x06000DAB, RVA 0x300AA40)
			string[] array;
			string text;
			string[] array2;
			var instance = GrahamVRBtmRoundManager.Instance;
			if (!(bool)instance) {
				text = null;
				array2 = null;
			} else if (!Photon.Pun.PhotonNetwork.InRoom) {
				text = null;
				array2 = null;
			} else if (instance.round.active) {
				array = null;
				text = null;
				array2 = array;
			} else if (!(GrahamVRBtmRoundProps.VoteOpenedAt() > 0)) {
				text = null;
				array2 = null;
			} else {
				var array3 = GrahamVRBtmRoundProps.VoteMaps();
				if (feedIndex >= array3.Length) {
					array = array3;
					text = null;
					array2 = array;
				} else {
					text = array3[feedIndex];
					array2 = array3;
				}
			}
			var texture2D = GrahamVRBtmLiveTv.CardFor(text);
			bool flag;
			if (texture2D == null || label == null || label.canvas == null) {
				if (!(!((bool)voteGroup) || !voteGroup.activeSelf)) {
					voteGroup.SetActive(false);
					label.enabled = true;
				}
				flag = false;
				return flag;
			}
			RectTransform rectTransform;
			if (!((bool)voteGroup)) {
				var transform = label.canvas.transform;
				if ((object)transform == null) {
					rectTransform = null;
					BuildVote(rectTransform);
				} else {
					rectTransform = (transform.GetType() == typeof(RectTransform) ? (RectTransform)transform : null);
					BuildVote(rectTransform);
				}
			}
			if (!voteGroup.activeSelf) {
				voteGroup.SetActive(true);
				label.enabled = false;
			}
			string text2;
			int num3;
			if (voteMapShown != text) {
				voteMapShown = text;
				voteCard.texture = texture2D;
				var map = instance.FindMap(text);
				if (map == null) {
					text2 = text;
				} else {
					text2 = map.displayName;
				}
				voteName.text = text2.ToUpperInvariant();
				num3 = feedIndex + 1;
				voteHint.text = "STAND ON PAD " + num3.ToString() + " TO VOTE";
			}
			if (!(Time.time >= nextVoteText)) {
				flag = true;
				return flag;
			}
			nextVoteText = Time.time + 0.2f;
			var num4 = GrahamVRBtmRoundProps.VotesFor(text);
			var num5 = num4;
			num3 = 0;
			int num;
			int num2;
			if (array2.Length < 1) {
				num = 0;
			} else {
				var local = 0;
				var local2 = 0;
				while (true) {
					num2 = GrahamVRBtmRoundProps.VotesFor(array2[(int)local2]);
					var local3 = num3 + 1;
					num3 = local3;
					if (local3 < array2.Length) {
						local = (local > num2 ? local : num2);
						local2 = local3;
						continue;
					}
					break;
				}
				num = (local > num2 ? local : num2);
			}
			var flag2 = GrahamVRBtmRoundProps.VoteOf(Photon.Pun.PhotonNetwork.LocalPlayer) == text;
			voteCount.text = num5.ToString();
			voteWord.text = (num5 == 1 ? "VOTE" : "VOTES");
			var imageArray = voteFrame;
			num3 = 0;
			if (imageArray.Length < 1) {
				voteCount.color = new Color(1f, ((!(num4 >= 1) || num4 != num) ? 1f : 0.85f), ((!(num4 >= 1) || num4 != num) ? 1f : 0.2f), 1f);
				flag = true;
				return flag;
			}
			var local4 = 0;
			while (true) {
				imageArray[(int)local4].color = new Color((flag2 ? 0.165f : ((!(num4 >= 1) || num4 != num) ? 0.35f : 1f)), (flag2 ? 0.84f : ((!(num4 >= 1) || num4 != num) ? 0.38f : 0.85f)), (flag2 ? 0.92f : ((!(num4 >= 1) || num4 != num) ? 0.4f : 0.2f)), 1f);
				var local5 = num3 + 1;
				num3 = local5;
				if (local5 < imageArray.Length) {
					local4 = local5;
					continue;
				}
				break;
			}
			voteCount.color = new Color(1f, ((!(num4 >= 1) || num4 != num) ? 1f : 0.85f), ((!(num4 >= 1) || num4 != num) ? 1f : 0.2f), 1f);
			flag = true;
			return flag;
		}

		private void BuildVote(RectTransform canvas)
		{
			// Rebuilt from native code (token 0x06000DAC, RVA 0x300B14C)
			var rect = canvas.rect;
			var rect2 = canvas.rect;
			var typeArray = new System.Type[1];
			var type = typeof(RectTransform);
			if ((object)type != null) {
				if ((object)type == null) {
					throw new System.ArrayTypeMismatchException();
				}
			}
			typeArray[0] = type;
			voteGroup = new GameObject("Vote Card", typeArray);
			var rectTransform = (RectTransform)voteGroup.transform;
			rectTransform.SetParent(canvas, false);
			rectTransform.SetAsFirstSibling();
			rectTransform.anchorMin = Vector2.zero;
			rectTransform.anchorMax = Vector2.one;
			var x = Vector2.zero.x;
			var y = Vector2.zero.y;
			rectTransform.offsetMax = new Vector2(x, y);
			rectTransform.offsetMin = new Vector2(x, y);
			rectTransform.localPosition = new Vector3(rectTransform.localPosition.x, rectTransform.localPosition.y, -0.001f);
			GrahamVRBtmLiveTv.Box(rectTransform, new Color(0.02f, 0.02f, 0.03f, 1f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
			var local = rect2.height - (rect2.height * 0.06f + rect2.height * 0.06f) + (rect2.height - (rect2.height * 0.06f + rect2.height * 0.06f));
			var imageArray = new UnityEngine.UI.Image[1];
			var image2 = GrahamVRBtmLiveTv.Box(rectTransform, new Color(0.5f, 0.5f, 0.5f, 1f), new Vector2(0, 0), new Vector2(0, 0), new Vector2(rect2.height * 0.06f - rect2.height * 0.012f, rect2.height * 0.06f - rect2.height * 0.012f), new Vector2(rect2.height * 0.012f + (rect2.height * 0.06f + local / 3f), rect2.height * 0.012f + (rect2.height - rect2.height * 0.06f)));
			if ((object)image2 != null) {
				if ((object)image2 == null) {
					throw new System.ArrayTypeMismatchException();
				}
			}
			imageArray[0] = image2;
			voteFrame = imageArray;
			var typeArray2 = new System.Type[2];
			var type2 = typeof(RectTransform);
			if ((object)type2 != null) {
				if ((object)type2 == null) {
					throw new System.ArrayTypeMismatchException();
				}
			}
			typeArray2[0] = type2;
			var type3 = typeof(RawImage);
			if ((object)type3 != null) {
				if ((object)type3 == null) {
					throw new System.ArrayTypeMismatchException();
				}
			}
			typeArray2[1] = type3;
			var gameObject = new GameObject("Card", typeArray2);
			var rectTransform2 = (RectTransform)gameObject.transform;
			rectTransform2.SetParent(rectTransform, false);
			var x_2 = Vector2.zero.x;
			var y_2 = Vector2.zero.y;
			rectTransform2.anchorMax = new Vector2(x_2, y_2);
			rectTransform2.anchorMin = new Vector2(x_2, y_2);
			rectTransform2.offsetMin = new Vector2(rect2.height * 0.06f, rect2.height * 0.06f);
			rectTransform2.offsetMax = new Vector2(rect2.height * 0.06f + local / 3f, rect2.height - rect2.height * 0.06f);
			voteCard = gameObject.GetComponent<RawImage>();
			voteCard.raycastTarget = false;
			var num = feedIndex + 1;
			var tmP_Text = Text(rectTransform, "MAP " + num.ToString(), rect2.height * 0.07f, new Color(0.165f, 0.84f, 0.92f, 1f), rect2.height * 0.06f + rect2.height * 0.06f + local / 3f, rect2.height - rect2.height * 0.06f - rect2.height * 0.1f, rect.width - (rect2.height * 0.06f + rect2.height * 0.06f + local / 3f) - rect2.height * 0.06f, rect2.height * 0.1f);
			voteName = Text(rectTransform, "", rect2.height * 0.1f, new Color(1f, 1f, 1f, 1f), rect2.height * 0.06f + rect2.height * 0.06f + local / 3f, rect2.height - rect2.height * 0.06f + rect2.height * -0.26f, rect.width - (rect2.height * 0.06f + rect2.height * 0.06f + local / 3f) - rect2.height * 0.06f, rect2.height * 0.16f);
			voteCount = Text(rectTransform, "0", rect2.height * 0.32f, new Color(1f, 1f, 1f, 1f), rect2.height * 0.06f + rect2.height * 0.06f + local / 3f, rect2.height * 0.3f, rect.width - (rect2.height * 0.06f + rect2.height * 0.06f + local / 3f) - rect2.height * 0.06f, rect2.height * 0.3f);
			voteWord = Text(rectTransform, "VOTES", rect2.height * 0.08f, new Color(1f, 1f, 1f, 0.7f), rect2.height * 0.06f + rect2.height * 0.06f + local / 3f, rect2.height * 0.22f, rect.width - (rect2.height * 0.06f + rect2.height * 0.06f + local / 3f) - rect2.height * 0.06f, rect2.height * 0.09f);
			voteHint = Text(rectTransform, "", rect2.height * 0.055f, new Color(1f, 1f, 1f, 0.55f), rect2.height * 0.06f + rect2.height * 0.06f + local / 3f, rect2.height * 0.06f, rect.width - (rect2.height * 0.06f + rect2.height * 0.06f + local / 3f) - rect2.height * 0.06f, rect2.height * 0.14f);
			voteGroup.SetActive(false);
		}

		private static Image Box(RectTransform p, Color c, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
		{
			// Rebuilt from native code (token 0x06000DAD, RVA 0x300BA54)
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
			var gameObject = new GameObject("Box", typeArray);
			var rectTransform = (RectTransform)gameObject.transform;
			rectTransform.SetParent(p, false);
			rectTransform.anchorMin = aMin;
			rectTransform.anchorMax = aMax;
			rectTransform.offsetMin = oMin;
			rectTransform.offsetMax = oMax;
			var image = gameObject.GetComponent<UnityEngine.UI.Image>();
			image.color = c;
			image.raycastTarget = false;
			return image;
		}

		private TMP_Text Text(RectTransform p, string s, float size, Color c, float x, float y, float w, float h)
		{
			// Rebuilt from native code (token 0x06000DAE, RVA 0x300BD30)
			var gameObject = new GameObject("Text", new System.Type[] { typeof(RectTransform) });
			var rectTransform = (RectTransform)gameObject.transform;
			rectTransform.SetParent(p, false);
			var x_2 = Vector2.zero.x;
			var y_2 = Vector2.zero.y;
			rectTransform.pivot = new Vector2(x_2, y_2);
			rectTransform.anchorMax = new Vector2(x_2, y_2);
			rectTransform.anchorMin = new Vector2(x_2, y_2);
			rectTransform.anchoredPosition = new Vector2(x, y);
			rectTransform.sizeDelta = new Vector2(w, h);
			var textMeshProUGUI = gameObject.AddComponent<TextMeshProUGUI>();
			if ((bool)label) {
				textMeshProUGUI.font = label.font;
				textMeshProUGUI.fontSharedMaterial = label.fontSharedMaterial;
			}
			textMeshProUGUI.text = s;
			textMeshProUGUI.fontSize = size;
			textMeshProUGUI.color = c;
			textMeshProUGUI.raycastTarget = false;
			textMeshProUGUI.alignment = TextAlignmentOptions.BottomLeft;
			textMeshProUGUI.enableWordWrapping = true;
			textMeshProUGUI.enableAutoSizing = true;
			textMeshProUGUI.fontSizeMin = size * 0.4f;
			textMeshProUGUI.fontSizeMax = size;
			return textMeshProUGUI;
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000DAF, RVA 0x300C13C)
			if (UpdateVote()) {
				staticUntil = 0f;
				hasFeedNow = true;
				return;
			}
			if (!tvCamera || Time.time < nextRender) {
				return;
			}
			nextRender = Time.time + 1f / Mathf.Max(1f, fps);
			GrahamVRBtmRoundManager gm = GrahamVRBtmRoundManager.Instance;
			bool live = gm && Photon.Pun.PhotonNetwork.InRoom && gm.round.active;
			if (Time.time - shotStart > shotSeconds || (!live && target) || (live && !Alive(target))) {
				NextShot(gm, live);
			}
			if (target && target.Head) {
				Transform head = target.Head;
				Vector3 flat = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
				if (flat.sqrMagnitude < 0.01f) {
					flat = Vector3.forward;
				}
				Vector3 want = head.position - flat * followDistance + Vector3.up * followHeight;
				if (Physics.Linecast(head.position, want, out RaycastHit hit)) {
					want = hit.point + (head.position - want).normalized * 0.2f;
				}
				tvCamera.transform.position = Vector3.Lerp(tvCamera.transform.position, want, 0.5f);
				tvCamera.transform.rotation = Quaternion.LookRotation(head.position - tvCamera.transform.position);
				SetLabel("<color=#FF3B3B>LIVE</color>  " + NameOf(target));
				hasFeedNow = true;
			} else {
				if (!shot) {
					SetLabel("<color=#FF3B3B>NO SIGNAL</color>");
					hasFeedNow = false;
					return;
				}
				float sweep = (Mathf.Clamp01((Time.time - shotStart) / shotSeconds) - 0.5f) * sweepDegrees;
				tvCamera.transform.SetPositionAndRotation(shot.position, shot.rotation * Quaternion.Euler(0f, sweep, 0f));
				GrahamVRBtmRoundManager.MapEntry map = gm ? gm.FindMap(shotMap) : null;
				SetLabel("<color=#FF3B3B>CAM " + (feedIndex + 1).ToString() + "</color>  " + (map != null ? map.displayName.ToUpperInvariant() : ""));
				hasFeedNow = true;
			}
			if (!screen || screen.isVisible) {
				tvCamera.Render();
			}
		}

		private void SetLabel(string s)
		{
			// Rebuilt from native code (token 0x06000DB0, RVA 0x300D3B0)
			if (!(bool)label) return;
			if (label.text == s) return;
			label.text = s;
		}

		private void NextShot(GrahamVRBtmRoundManager gm, bool live)
		{
			// Rebuilt from native code (token 0x06000DB1, RVA 0x300CBC4)
			shotStart = Time.time;
			target = null;
			staticUntil = Time.time + staticOnCut;
			shot = null;
			cycle++;
			if (live) {
				List<GrahamVRNetworkPlayer> players = new List<GrahamVRNetworkPlayer>();
				GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
				if (manager != null) {
					foreach (int actor in gm.round.survivors) {
						GrahamVRNetworkPlayer p = manager.GetPlayerByActorId(actor);
						if (p && p.Head) {
							players.Add(p);
						}
					}
				}
				if (players.Count > 0) {
					target = players[(feedIndex + cycle) % players.Count];
					return;
				}
			}
			tour.Clear();
			tourMaps.Clear();
			if (gm) {
				foreach (GrahamVRBtmRoundManager.MapEntry m in gm.maps) {
					if (m == null || !m.enabled || (live && m.id != gm.round.map)) {
						continue;
					}
					foreach (Transform t in m.tvShots) {
						if (t) {
							tour.Add(t);
							tourMaps.Add(m.id);
						}
					}
				}
			}
			if (tour.Count == 0) {
				return;
			}
			int i = (feedIndex + feedIndex * (tour.Count / 2) + cycle * 2) % tour.Count;
			shot = tour[i];
			shotMap = tourMaps[i];
		}

		private static string NameOf(GrahamVRNetworkPlayer p)
		{
			// Rebuilt from native code (token 0x06000DB2, RVA 0x300D2DC)
			string name = "PLAYER";
			if (p.photonView) {
				Photon.Realtime.Player owner = p.photonView.Owner;
				if (owner != null && !string.IsNullOrEmpty(owner.NickName)) {
					name = owner.NickName;
				}
			}
			return name.ToUpperInvariant();
		}

		private bool Alive(GrahamVRNetworkPlayer p)
		{
			// Rebuilt from native code (token 0x06000DB3, RVA 0x300CA90)
			bool num;
			var instance = GrahamVRBtmRoundManager.Instance;
			if ((bool)p) {
				if ((bool)p.Head) {
					if ((bool)instance) {
						num = (int)System.Array.IndexOf<int>(instance.round.survivors, p.photonView.OwnerActorNr) >= 0;
						return num;
					}
				}
			}
			num = false;
			return num;
		}

		public GrahamVRBtmLiveTv()
		{
			// Rebuilt from native code (token 0x06000DB4, RVA 0x300D474)
			width = 0x200; height = 0x120;
			staticLevel = 1f;
			fps = 10f; shotSeconds = 8f; staticOnCut = 0.35f; sweepDegrees = 20f;
			followDistance = 2.4f; followHeight = 1f;
			shotStart = -999f;
			shotMap = "";
			tour = new List<Transform>();
			tourMaps = new List<string>();
		}

		static GrahamVRBtmLiveTv()
		{
			// Rebuilt from native code (token 0x06000DB5, RVA 0x300D5AC)
			GrahamVRBtmLiveTv.StaticId = Shader.PropertyToID("_Static");
			GrahamVRBtmLiveTv.cards = new Dictionary<string, Texture2D>();
		}
	}
}
