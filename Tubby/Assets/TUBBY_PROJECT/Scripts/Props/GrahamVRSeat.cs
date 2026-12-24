using System.Collections.Generic;
using GrahamVR.Networking;
using Photon.Pun;
using RootMotion.FinalIK;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR
{
	public class GrahamVRSeat : MonoBehaviour
	{
		private class Saved
		{
			public Transform pelvisTarget;

			public float pelvisPos;

			public float pelvisRot;

			public Transform lTarget;

			public Transform rTarget;

			public Transform lBend;

			public Transform rBend;

			public float lPos;

			public float lRot;

			public float rPos;

			public float rRot;

			public float lBendW;

			public float rBendW;

			public float loco;

			public bool plant;

			public Transform laTarget;

			public Transform raTarget;

			public float laPos;

			public float laRot;

			public float raPos;

			public float raRot;

			public Transform root;

			public Vector3 rootLocalPos;

			public Quaternion rootLocalRot;
		}

		private static class Prompt
		{
			private static Canvas canvas;

			private static CanvasGroup group;

			private static Image ringFill;

			private static Image ringBack;

			private static TextMeshProUGUI title;

			private static TextMeshProUGUI sub;

			private static TextMeshProUGUI labelText;

			private static float alpha;

			private static Sprite ring;

			public static void Show(GrahamVRSeat s, float p)
			{
				// Rebuilt from native code (token 0x06000316, RVA 0x3127960)
				if (s == null && canvas == null) return;
				if (canvas == null)
				{
					Build(s.font);
				}
				var sitting = LocalSeat != null;
				var shown = s != null && (!sitting || p > 0.01f);
				alpha = Mathf.MoveTowards(alpha, shown ? 1f : 0f, Time.deltaTime * 5f);
				group.alpha = alpha;
				canvas.gameObject.SetActive(alpha > 0.001f);
				if (s == null) return;
				if (alpha <= 0.001f) return;
				labelText.text = s.label;
				title.text = sitting ? "Stand up" : "Sit";
				sub.text = p > 0.01f ? "Keep holding..." : "Hold grip";
				ringFill.fillAmount = p;
				ringBack.color = new Color(1f, 1f, 1f, 0.18f + Mathf.Sin(Time.time * 6f) * 0.1f);
				var cam = Camera.main ? Camera.main.transform : null;
				if (!cam) return;
				var pos = sitting
					? cam.position + Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized * 0.6f + Vector3.down * 0.25f
					: s.SeatWorld + Vector3.up * 0.35f;
				canvas.transform.position = pos;
				canvas.transform.rotation = Quaternion.LookRotation(pos - cam.position);
			}

			private static void Build(TMP_FontAsset font)
			{
				// Rebuilt from native code (token 0x06000317, RVA 0x3128CC0)
				var gameObject = new GameObject("Seat Prompt", new System.Type[] { typeof(RectTransform) });
				Object.DontDestroyOnLoad(gameObject);
				GrahamVRSeat.Prompt.canvas = gameObject.AddComponent<Canvas>();
				GrahamVRSeat.Prompt.canvas.renderMode = UnityEngine.RenderMode.WorldSpace;
				GrahamVRSeat.Prompt.group = gameObject.AddComponent<CanvasGroup>();
				GrahamVRSeat.Prompt.group.interactable = false;
				GrahamVRSeat.Prompt.group.blocksRaycasts = false;
				var rectTransform = (RectTransform)gameObject.transform;
				rectTransform.sizeDelta = new Vector2(360f, 120f);
				rectTransform.localScale = new Vector3(Vector3.one.x * 0.001f, Vector3.one.y * 0.001f, Vector3.one.z * 0.001f);
				var image = Prompt.Img(rectTransform, null, new Color(0.03f, 0.04f, 0.06f, 0.85f), 0, 0, 360f, 120f);
				GrahamVRSeat.Prompt.ring = Prompt.MakeRing();
				GrahamVRSeat.Prompt.ringBack = Prompt.Img(image, GrahamVRSeat.Prompt.ring, new Color(1f, 1f, 1f, 0.2f), 14f, 14f, 92f, 92f);
				GrahamVRSeat.Prompt.ringFill = Prompt.Img(image, GrahamVRSeat.Prompt.ring, new Color(0.16f, 0.84f, 0.92f, 1f), 14f, 14f, 92f, 92f);
				GrahamVRSeat.Prompt.ringFill.type = UnityEngine.UI.Image.Type.Filled;
				GrahamVRSeat.Prompt.ringFill.fillMethod = UnityEngine.UI.Image.FillMethod.Radial360;
				GrahamVRSeat.Prompt.ringFill.fillOrigin = 2;
				GrahamVRSeat.Prompt.ringFill.fillAmount = 0;
				Prompt.Txt(image, font, "GRIP", 18f, 14f, 14f, 92f, 92f).alignment = TextAlignmentOptions.Center;
				GrahamVRSeat.Prompt.labelText = Prompt.Txt(image, font, "CHAIR", 15f, 122f, 12f, 220f, 22f);
				GrahamVRSeat.Prompt.labelText.color = new Color(0.16f, 0.84f, 0.92f, 1f);
				GrahamVRSeat.Prompt.title = Prompt.Txt(image, font, "Sit", 40f, 120f, 32f, 230f, 50f);
				GrahamVRSeat.Prompt.sub = Prompt.Txt(image, font, "Hold grip", 17f, 122f, 82f, 220f, 24f);
				GrahamVRSeat.Prompt.sub.color = new Color(1f, 1f, 1f, 0.6f);
			}

			private static Image Img(RectTransform parent, Sprite sp, Color c, float x, float y, float w, float h)
			{
				// Rebuilt from native code (token 0x06000318, RVA 0x3129320)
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
				var gameObject = new GameObject("Img", typeArray);
				var rectTransform = (RectTransform)gameObject.transform;
				rectTransform.SetParent(parent, false);
				rectTransform.pivot = new Vector2(0, 1f);
				rectTransform.anchorMax = new Vector2(0, 1f);
				rectTransform.anchorMin = new Vector2(0, 1f);
				rectTransform.anchoredPosition = new Vector2(x, -y);
				rectTransform.sizeDelta = new Vector2(w, h);
				var image = gameObject.GetComponent<UnityEngine.UI.Image>();
				image.sprite = sp;
				image.color = c;
				image.raycastTarget = false;
				return image;
			}

			private static RectTransform Img(RectTransform parent, Sprite sp, Color c, float x, float y, float w, float h, bool _)
			{
				// Rebuilt from native code (token 0x06000319, RVA 0x31299E8)
				return (RectTransform)Prompt.Img(parent, sp, c, x, y, w, h).transform;
			}

			private static TextMeshProUGUI Txt(Image parent, TMP_FontAsset font, string s, float size, float x, float y, float w, float h)
			{
				// Rebuilt from native code (token 0x0600031A, RVA 0x3129924)
				return Prompt.Txt((RectTransform)parent.transform, font, s, size, x, y, w, h);
			}

			private static TextMeshProUGUI Txt(RectTransform parent, TMP_FontAsset font, string s, float size, float x, float y, float w, float h)
			{
				// Rebuilt from native code (token 0x0600031B, RVA 0x3129AC0)
				var gameObject = new GameObject("Text", new System.Type[] { typeof(RectTransform) });
				var rectTransform = (RectTransform)gameObject.transform;
				rectTransform.SetParent(parent, false);
				rectTransform.pivot = new Vector2(0, 1f);
				rectTransform.anchorMax = new Vector2(0, 1f);
				rectTransform.anchorMin = new Vector2(0, 1f);
				rectTransform.anchoredPosition = new Vector2(x, -y);
				rectTransform.sizeDelta = new Vector2(w, h);
				var textMeshProUGUI = gameObject.AddComponent<TextMeshProUGUI>();
				if ((bool)font) {
					textMeshProUGUI.font = font;
				}
				textMeshProUGUI.text = s;
				textMeshProUGUI.fontSize = size;
				textMeshProUGUI.color = new Color(1f, 1f, 1f, 1f);
				textMeshProUGUI.raycastTarget = false;
				textMeshProUGUI.alignment = TextAlignmentOptions.MidlineLeft;
				textMeshProUGUI.enableWordWrapping = false;
				return textMeshProUGUI;
			}

			private static Image Img(Image parent, Sprite sp, Color c, float x, float y, float w, float h)
			{
				// Rebuilt from native code (token 0x0600031C, RVA 0x3129850)
				return Prompt.Img((RectTransform)parent.transform, sp, c, x, y, w, h);
			}

			private static Sprite MakeRing()
			{
				// Rebuilt from native code (token 0x0600031D, RVA 0x312961C)
				var texture = new Texture2D(128, 128, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
				var pixels = new Color32[128 * 128];
				for (int y = 0; y < 128; y++)
				{
					var dy = y + 0.5f - 64f;
					for (int x = 0; x < 128; x++)
					{
						var dx = x + 0.5f - 64f;
						var d = Mathf.Sqrt(dy * dy + dx * dx);
						var a = Mathf.Clamp01(63f - d) * Mathf.Clamp01(d - 52f);
						pixels[y * 128 + x] = new Color32(255, 255, 255, (byte)(a * 255f));
					}
				}
				texture.SetPixels32(pixels);
				texture.Apply();
				return Sprite.Create(texture, new Rect(0f, 0f, 128f, 128f), new Vector2(0.5f, 0.5f));
			}
		}

		public const string PropKey = "seat";

		public int seatId;

		public Vector3 seatLocal;

		public float floorLocalY;

		public string label;

		public float reach;

		public float holdTime;

		public float seatedEyeHeight;

		public TMP_FontAsset font;

		public static readonly Dictionary<int, GrahamVRSeat> All;

		private static GrahamVRContinuousMovementPhysics move;

		private static Rigidbody body;

		private static Behaviour turn;

		private static bool wasKinematic;

		private static float standY;

		private static readonly List<Collider> myCols;

		private static float progress;

		private static float blockUntil;

		private static GrahamVRSeat progressSeat;

		private static GrahamVRGrabPhysics[] hands;

		private static float nextHandSearch;

		private static int lastFrame;

		private int occupant;

		private float nextOccupantCheck;

		private readonly List<VRIK> bodies;

		private readonly Dictionary<VRIK, Saved> seated;

		private Transform pelvis;

		private Transform footL;

		private Transform footR;

		private Transform kneeL;

		private Transform kneeR;

		private Transform lapL;

		private Transform lapR;

		private float weight;

		private static float nextPropCheck;

		public static GrahamVRSeat LocalSeat { get; private set; }

		private Vector3 SeatWorld
		{
			get
			{
				// Rebuilt from native code (token 0x060002FB, RVA 0x3123D64)
				return this.transform.TransformPoint(seatLocal);
			}
		}

		private Vector3 Forward
		{
			get
			{
				// Rebuilt from native code (token 0x060002FC, RVA 0x3123D90)
				float z;
				float x;
				float y;
				var forward = this.transform.forward;
				var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
				if (local < Mathf.Epsilon) {
					z = forward.z;
					x = forward.x;
					y = forward.y;
				} else {
					z = forward.z - Vector3.up.z * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local;
					x = forward.x - Vector3.up.x * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local;
					y = forward.y - Vector3.up.y * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local;
				}
				float x_2;
				float y_2;
				float z_2;
				if (!(x * x + y * y + z * z > 1e-04f)) {
					x_2 = Vector3.forward.x;
					y_2 = Vector3.forward.y;
					z_2 = Vector3.forward.z;
				} else if (!(Mathf.Sqrt(x * x + y * y + z * z) > 1e-05f)) {
					x_2 = Vector3.zero.x;
					y_2 = Vector3.zero.y;
					z_2 = Vector3.zero.z;
				} else {
					x_2 = x / Mathf.Sqrt(x * x + y * y + z * z);
					y_2 = y / Mathf.Sqrt(x * x + y * y + z * z);
					z_2 = z / Mathf.Sqrt(x * x + y * y + z * z);
				}
				return new Vector3(x_2, y_2, z_2);
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x060002F7, RVA 0x3122F18)
			var local = seatLocal.y - floorLocalY;
			pelvis = Target("Seat Hips", new Vector3(seatLocal.x + 0, seatLocal.y + 0.1f, seatLocal.z + -0.06f));
			footL = Target("Seat Foot L", new Vector3(seatLocal.x + -0.13f, floorLocalY + 0.05f, (local * 0.9f < 0.3f ? 0.3f : local * 0.9f) + seatLocal.z));
			footR = Target("Seat Foot R", new Vector3(seatLocal.x + 0.13f, floorLocalY + 0.05f, (local * 0.9f < 0.3f ? 0.3f : local * 0.9f) + seatLocal.z));
			kneeL = Target("Seat Knee L", new Vector3(seatLocal.x + -0.18f, seatLocal.y + 0.4f, seatLocal.z + 0.9f));
			lapL = Target("Seat Lap L", new Vector3(seatLocal.x + -0.14f, seatLocal.y + 0.16f, seatLocal.z + 0.22f));
			lapR = Target("Seat Lap R", new Vector3(seatLocal.x + 0.14f, seatLocal.y + 0.16f, seatLocal.z + 0.22f));
			lapL.localRotation = Quaternion.Euler(0f, 0f, 90f);
			lapR.localRotation = Quaternion.Euler(0f, 0f, -90f);
			kneeR = Target("Seat Knee R", new Vector3(seatLocal.x + 0.18f, seatLocal.y + 0.4f, seatLocal.z + 0.9f));
		}

		private Transform Target(string n, Vector3 local)
		{
			// Rebuilt from native code (token 0x060002F8, RVA 0x312322C)
			var gameObject = new GameObject(n).transform;
			gameObject.SetParent(this.transform, false);
			gameObject.localPosition = local;
			return gameObject;
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060002F9, RVA 0x3123304)
			if (seatId < 0) return;
			GrahamVRSeat.All[seatId] = this;
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x060002FA, RVA 0x312339C)
			GrahamVRSeat grahamVRSeat = default;
			if (GrahamVRSeat.All.TryGetValue(seatId, out grahamVRSeat)) {
				if (grahamVRSeat == this) {
					GrahamVRSeat.All.Remove(seatId);
				}
			}
			if (GrahamVRSeat.LocalSeat == this) {
				Stand(false);
			}
			StandAll();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060002FD, RVA 0x3123F84)
			if (lastFrame != Time.frameCount)
			{
				lastFrame = Time.frameCount;
				LocalTick();
			}
			if (Time.unscaledTime >= nextOccupantCheck)
			{
				nextOccupantCheck = Time.unscaledTime + 0.25f;
				occupant = FindOccupant();
				FindBodies();
			}
			var target = occupant != -1 && bodies.Count > 0 ? 1f : 0f;
			weight = Mathf.MoveTowards(weight, target, Time.deltaTime / 0.3f);
			if (seated.Count > 0)
			{
				var gone = new List<VRIK>();
				foreach (var pair in seated)
				{
					if (pair.Key == null || !bodies.Contains(pair.Key))
					{
						gone.Add(pair.Key);
					}
				}
				foreach (var ik in gone)
				{
					if (ik != null)
					{
						Restore(seated[ik]);
					}
					seated.Remove(ik);
				}
			}
			if (weight <= 0f)
			{
				StandAll();
				return;
			}
			foreach (var ik in bodies)
			{
				if (ik == null || !ik.isActiveAndEnabled) continue;
				if (!seated.TryGetValue(ik, out var saved))
				{
					saved = Save(ik);
					seated[ik] = saved;
				}
				Sit(ik, saved, weight);
			}
		}

		private int FindOccupant()
		{
			// Rebuilt from native code (token 0x060002FE, RVA 0x3125068)
			if (LocalSeat == this)
			{
				return PhotonNetwork.InRoom ? PhotonNetwork.LocalPlayer.ActorNumber : 0;
			}
			if (!PhotonNetwork.InRoom) return -1;
			foreach (var player in PhotonNetwork.PlayerListOthers)
			{
				if (player.CustomProperties.TryGetValue(PropKey, out var value) && value is int id && id == seatId && HeadIsHere(player.ActorNumber))
				{
					return player.ActorNumber;
				}
			}
			return -1;
		}

		private bool HeadIsHere(int actor)
		{
			// Rebuilt from native code (token 0x060002FF, RVA 0x3125F3C)
			GrahamVR.Networking.GrahamVRNetworkPlayer playerByActorId;
			var manager = GrahamVR.Networking.GrahamVRNetworkManager.Manager;
			if (manager == null) {
				playerByActorId = null;
			} else {
				playerByActorId = manager.GetPlayerByActorId(actor);
			}
			bool flag;
			if (!(playerByActorId == null)) {
				if (playerByActorId.Head != null) {
					var lossyScale = playerByActorId.transform.lossyScale;
					var position = playerByActorId.Head.position;
					var seatWorld = this.SeatWorld;
					flag = (position.z - seatWorld.z) * (position.z - seatWorld.z) + ((position.x - seatWorld.x) * (position.x - seatWorld.x) + (position.y - seatWorld.y) * (position.y - seatWorld.y)) < ((lossyScale.y < 1f ? 1f : lossyScale.y) + (lossyScale.y < 1f ? 1f : lossyScale.y)) * ((lossyScale.y < 1f ? 1f : lossyScale.y) + (lossyScale.y < 1f ? 1f : lossyScale.y));
					return flag;
				}
			}
			flag = false;
			return flag;
		}

		private void FindBodies()
		{
			// Rebuilt from native code (token 0x06000300, RVA 0x31252AC)
			if (occupant == -1)
			{
				if (weight <= 0f)
				{
					bodies.Clear();
				}
				return;
			}
			bodies.Clear();
			var manager = GrahamVRNetworkManager.Manager;
			GrahamVRNetworkPlayer player;
			if (LocalSeat == this)
			{
				foreach (var ik in FindObjectsByType<VRIK>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
				{
					if (ik.GetComponentInParent<GrahamVRNetworkPlayer>() == null)
					{
						bodies.Add(ik);
					}
				}
				if (manager == null) return;
				if (manager.LocalPlayer == null) return;
				player = manager.LocalPlayer;
			}
			else
			{
				if (manager == null) return;
				player = manager.GetPlayerByActorId(occupant);
				if (!player) return;
			}
			bodies.AddRange(player.GetComponentsInChildren<VRIK>(false));
		}

		private static void LocalTick()
		{
			// Rebuilt from native code (token 0x06000301, RVA 0x31246E4)
			if (LocalSeat == null && Time.unscaledTime >= nextPropCheck)
			{
				nextPropCheck = Time.unscaledTime + 1f;
				if (PhotonNetwork.LocalPlayer != null && PhotonNetwork.LocalPlayer.CustomProperties.TryGetValue(PropKey, out var value) && value is int id && id != -1)
				{
					Publish(-1);
				}
			}
			if (LocalSeat != null && MustStand())
			{
				LocalSeat.Stand(true);
				return;
			}
			var grip = Grip(true) || Grip(false);
			GrahamVRSeat target;
			if (LocalSeat == null)
			{
				target = grip && Time.unscaledTime >= blockUntil && !BodyTaken() ? NearestInReach() : null;
			}
			else
			{
				target = grip ? LocalSeat : null;
			}
			if (target != null && (progressSeat == null || target == progressSeat))
			{
				progressSeat = target;
				var step = Mathf.FloorToInt(progress * 4f);
				progress = Mathf.MoveTowards(progress, 1f, Time.deltaTime / Mathf.Max(0.05f, target.holdTime));
				if (step < Mathf.FloorToInt(progress * 4f))
				{
					Haptic(0.1f + step * 0.05f, 0.03f);
				}
				if (progress >= 1f)
				{
					progressSeat = null;
					progress = 0f;
					if (LocalSeat == null)
					{
						target.SitLocal();
					}
					else
					{
						LocalSeat.Stand(true);
					}
				}
			}
			else
			{
				progress = Mathf.MoveTowards(progress, 0f, Time.deltaTime * 3f);
				if (progress <= 0f)
				{
					progressSeat = null;
				}
			}
			GrahamVRSeat shown;
			if (LocalSeat != null)
			{
				shown = LocalSeat;
			}
			else if (progressSeat != null)
			{
				shown = progressSeat;
			}
			else
			{
				shown = NearestInReach();
			}
			Prompt.Show(shown, progress);
		}

		private static bool MustStand()
		{
			// Rebuilt from native code (token 0x06000302, RVA 0x3126258)
			if (GrahamVRSeat.body == null) {
				return true;
			}
			if (GrahamVRSeat.move != null) {
				return GrahamVRSeat.BodyTaken();
			}
			return true;
		}

		private static bool BodyTaken()
		{
			// Rebuilt from native code (token 0x06000303, RVA 0x31263C4)
			int num;
			if (!GrahamVR.BTM.BtmLocalFreeze.Active) {
				var instance = GrahamVR.BTM.GrahamVRBtmMonsterGrab.Instance;
				if (instance == null || !instance.LocalIsCarried) {
					if (!Photon.Pun.PhotonNetwork.InRoom) {
						num = -1;
					} else {
						num = Photon.Pun.PhotonNetwork.LocalPlayer.ActorNumber;
					}
					return GrahamVR.Bots.GrahamVRKill.IsDead(num);
				}
			}
			return true;
		}

		public static void StandActor(int actor)
		{
			// Rebuilt from native code (token 0x06000304, RVA 0x31280E8)
			foreach (var seat in All.Values)
			{
				if (seat == null || seat.occupant != actor) continue;
				if (seat == LocalSeat) continue;
				seat.StandAll();
				seat.bodies.Clear();
				seat.occupant = -1;
				seat.nextOccupantCheck = Time.unscaledTime + 1f;
			}
		}

		private static GrahamVRSeat NearestInReach()
		{
			// Rebuilt from native code (token 0x06000305, RVA 0x3126598)
			GrahamVRSeat.FindHands();
			var num2 = float.MaxValue;
			GrahamVRSeat grahamVRSeat2 = null;
			float num;
			GrahamVRSeat grahamVRSeat;
			foreach (var current in GrahamVRSeat.All.Values) {
				if (current == null || current.occupant != -1) {
					continue;
				}
				var seatWorld = current.SeatWorld;
				var hands2 = GrahamVRSeat.hands;
				if (hands2.Length < 1) {
					continue;
				}
				var num3 = num2;
				var grahamVRSeat3 = grahamVRSeat2;
				var local = 0;
				var num4 = hands2.Length & 0xFFFFFFFF;
				while (true) {
					var grahamVRGrabPhysics = hands2[local];
					if (grahamVRGrabPhysics == null) {
						num = num3;
						grahamVRSeat = grahamVRSeat3;
					} else {
						var position = grahamVRGrabPhysics.transform.position;
						var local2 = (position.z - seatWorld.z) * (position.z - seatWorld.z) + ((position.x - seatWorld.x) * (position.x - seatWorld.x) + (position.y - seatWorld.y) * (position.y - seatWorld.y));
						var local3 = (((Mathf.Sqrt(local2) < current.reach ? 1 : 0) & (Mathf.Sqrt(local2) < num3 ? 1 : 0)) != 0 ? Mathf.Sqrt(local2) : num3);
						var local4 = (((Mathf.Sqrt(local2) < current.reach ? 1 : 0) & (Mathf.Sqrt(local2) < num3 ? 1 : 0)) != 0 ? current : grahamVRSeat3);
						num = local3;
						grahamVRSeat = local4;
					}
					if (local + 1 < (int)hands2.Length) {
						num3 = num;
						grahamVRSeat3 = grahamVRSeat;
						local++;
						num4 = hands2.Length;
						continue;
					}
					break;
				}
				num2 = num;
				grahamVRSeat2 = grahamVRSeat;
			}
			return grahamVRSeat2;
		}

		private static void FindHands()
		{
			// Rebuilt from native code (token 0x06000306, RVA 0x31283C8)
			if (!(!(Time.unscaledTime < GrahamVRSeat.nextHandSearch))) {
				if (GrahamVRSeat.hands.Length != 0) {
					return;
				}
			}
			GrahamVRSeat.nextHandSearch = Time.unscaledTime + 2f;
			var list = new List<GrahamVRGrabPhysics>();
			var objectsByType = Object.FindObjectsByType<GrahamVRGrabPhysics>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			for (int local = 0; local < objectsByType.Length; local++) {
				var grahamVRGrabPhysics = objectsByType[(int)local];
				if (grahamVRGrabPhysics.GetComponentInParent<GrahamVR.Networking.GrahamVRNetworkPlayer>() == null) {
					list.Add(grahamVRGrabPhysics);
				}
			}
			GrahamVRSeat.hands = list.ToArray();
		}

		private void SitLocal()
		{
			// Rebuilt from native code (token 0x06000307, RVA 0x3126A1C)
			Rigidbody rigidbody = default;
			Transform directionSource = default;
			float local = default;
			Transform transform = default;
			float z = default;
			float x = default;
			float y = default;
			float z_2 = default;
			float x_2 = default;
			float y_2 = default;
			float x_3 = default;
			float y_3 = default;
			float z_3 = default;
			int actorNumber = default;
			GrahamVRSeat.move = null;
			var objectsByType = Object.FindObjectsByType<GrahamVRContinuousMovementPhysics>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			for (int local2 = 0; local2 < objectsByType.Length; local2++) {
				var grahamVRContinuousMovementPhysics = objectsByType[(int)local2];
				if (grahamVRContinuousMovementPhysics.GetComponentInParent<GrahamVR.Networking.GrahamVRNetworkPlayer>() == null) {
					GrahamVRSeat.move = grahamVRContinuousMovementPhysics;
					break;
				}
			}
			if (GrahamVRSeat.move == null) return;
			if (GrahamVRSeat.move.rb == null) {
				rigidbody = GrahamVRSeat.move.GetComponent<Rigidbody>();
			} else {
				rigidbody = GrahamVRSeat.move.rb;
			}
			GrahamVRSeat.body = rigidbody;
			if (GrahamVRSeat.body == null) return;
			var camera = GrahamVRSeat.move.GetComponentInChildren<Camera>();
			if (camera == null) {
				directionSource = GrahamVRSeat.move.directionSource;
			} else {
				directionSource = camera.transform;
			}
			GrahamVRSeat.turn = GrahamVRSeat.move.GetComponent<GrahamVRTurn>();
			var position = GrahamVRSeat.body.position;
			if (!Physics.Raycast(new Vector3(position.x + Vector3.up.x * 0.5f, position.y + Vector3.up.y * 0.5f, position.z + Vector3.up.z * 0.5f), Vector3.down, out var raycastHit, 4f, -1, QueryTriggerInteraction.Ignore)) {
				local = 0.05f;
			} else {
				local = GrahamVRSeat.body.position.y - raycastHit.point.y;
			}
			GrahamVRSeat.standY = local;
			GrahamVRSeat.move.enabled = false;
			if (GrahamVRSeat.turn != null) {
				GrahamVRSeat.turn.enabled = false;
			}
			GrahamVRSeat.wasKinematic = GrahamVRSeat.body.isKinematic;
			GrahamVRSeat.body.linearVelocity = Vector3.zero;
			GrahamVRSeat.body.isKinematic = true;
			var count = GrahamVRSeat.myCols.Count;
			GrahamVRSeat.myCols.Clear();
			if (!(count < 1)) {
			}
			GrahamVRSeat.body.transform.root.GetComponentsInChildren<Collider>(true, GrahamVRSeat.myCols);
			var componentsInChildren = GetComponentsInChildren<Collider>(true);
			foreach (var current2 in GrahamVRSeat.myCols) {
				if (componentsInChildren.Length < 1) {
					continue;
				}
				var current = current2;
				var local3 = 0;
				var num = componentsInChildren.Length & 0xFFFFFFFF;
				while (true) {
					var collider = componentsInChildren[local3];
					if ((bool)current) {
						if ((bool)collider) {
							Physics.IgnoreCollision(current, collider, true);
						}
					}
					if (local3 + 1 < (int)componentsInChildren.Length) {
						local3 = local3 + 1; num = componentsInChildren.Length;
						continue;
					}
					break;
				}
			}
			if (directionSource == null) {
				transform = GrahamVRSeat.body.transform;
			} else {
				transform = directionSource;
			}
			var forward = transform.forward;
			var local4 = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
			if (local4 < Mathf.Epsilon) {
				z = forward.z; x = forward.x; y = forward.y;
			} else {
				z = forward.z - Vector3.up.z * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local4;
				x = forward.x - Vector3.up.x * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local4;
				y = forward.y - Vector3.up.y * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local4;
			}
			if (!(x * x + y * y + z * z > 1e-04f)) {
				z_2 = Vector3.forward.z;
				x_2 = Vector3.forward.x;
				y_2 = Vector3.forward.y;
			} else if (!(Mathf.Sqrt(x * x + y * y + z * z) > 1e-05f)) {
				z_2 = Vector3.zero.z;
				x_2 = Vector3.zero.x;
				y_2 = Vector3.zero.y;
			} else {
				z_2 = z / Mathf.Sqrt(x * x + y * y + z * z);
				x_2 = x / Mathf.Sqrt(x * x + y * y + z * z);
				y_2 = y / Mathf.Sqrt(x * x + y * y + z * z);
			}
			var quaternion = Quaternion.FromToRotation(new Vector3(x_2, y_2, z_2), this.Forward);
			if (directionSource == null) {
				var position2 = GrahamVRSeat.body.position;
				x_3 = position2.x;
				y_3 = position2.y;
				z_3 = position2.z;
			} else {
				var position3 = directionSource.position;
				x_3 = position3.x;
				y_3 = position3.y;
				z_3 = position3.z;
			}
			var position4 = GrahamVRSeat.body.position;
			var vector3 = quaternion * new Vector3(position4.x - x_3, position4.y - y_3, position4.z - z_3);
			var rotation = GrahamVRSeat.body.rotation;
			var seatWorld = this.SeatWorld;
			var forward2 = this.Forward;
			var lossyScale = GrahamVRSeat.body.transform.lossyScale;
			var local5 = y_3 + vector3.y + (seatWorld.y - forward2.y * 0.05f + Vector3.up.y * seatedEyeHeight * (lossyScale.y < 0.3f ? 0.3f : lossyScale.y) - y_3);
			var local6 = x_3 + vector3.x + (seatWorld.x - forward2.x * 0.05f + Vector3.up.x * seatedEyeHeight * (lossyScale.y < 0.3f ? 0.3f : lossyScale.y) - x_3);
			var local7 = z_3 + vector3.z + (seatWorld.z - forward2.z * 0.05f + Vector3.up.z * seatedEyeHeight * (lossyScale.y < 0.3f ? 0.3f : lossyScale.y) - z_3);
			GrahamVRSeat.body.position = new Vector3(local6, local5, local7);
			GrahamVRSeat.body.rotation = new Quaternion(quaternion.y * rotation.z + (quaternion.w * rotation.x + quaternion.x * rotation.w) - quaternion.z * rotation.y, quaternion.z * rotation.x + (quaternion.w * rotation.y + quaternion.y * rotation.w) - quaternion.x * rotation.z, quaternion.x * rotation.y + (quaternion.w * rotation.z + quaternion.z * rotation.w) - quaternion.y * rotation.x, quaternion.w * rotation.w - quaternion.x * rotation.x - quaternion.y * rotation.y - quaternion.z * rotation.z);
			GrahamVRSeat.body.transform.SetPositionAndRotation(new Vector3(local6, local5, local7), new Quaternion(quaternion.y * rotation.z + (quaternion.w * rotation.x + quaternion.x * rotation.w) - quaternion.z * rotation.y, quaternion.z * rotation.x + (quaternion.w * rotation.y + quaternion.y * rotation.w) - quaternion.x * rotation.z, quaternion.x * rotation.y + (quaternion.w * rotation.z + quaternion.z * rotation.w) - quaternion.y * rotation.x, quaternion.w * rotation.w - quaternion.x * rotation.x - quaternion.y * rotation.y - quaternion.z * rotation.z));
			GrahamVRSeat.LocalSeat = this;
			if (!Photon.Pun.PhotonNetwork.InRoom) {
				actorNumber = 0;
			} else {
				actorNumber = Photon.Pun.PhotonNetwork.LocalPlayer.ActorNumber;
			}
			occupant = actorNumber; nextOccupantCheck = 0f;
			GrahamVRSeat.Publish(seatId);
			GrahamVRSeat.Haptic(0.35f, 0.1f);
		}

		public static void ReleaseLocal(bool moveOut = false)
		{
			// Rebuilt from native code (token 0x06000308, RVA 0x3128698)
			if (GrahamVRSeat.LocalSeat == null) return;
			GrahamVRSeat.LocalSeat.Stand(moveOut);
		}

		private void Stand(bool moveOut)
		{
			// Rebuilt from native code (token 0x06000309, RVA 0x3123538)
			if (GrahamVRSeat.LocalSeat != this) return;
			GrahamVRSeat.LocalSeat = null;
			GrahamVRSeat.blockUntil = Time.unscaledTime + 1f;
			if (GrahamVRSeat.body != null) {
				if (moveOut) {
					var position = GrahamVRSeat.body.position;
					var forward = this.Forward;
					var local = this.transform.TransformPoint(new Vector3(seatLocal.x, floorLocalY, seatLocal.z)).y + GrahamVRSeat.standY;
					GrahamVRSeat.body.position = new Vector3(position.x + forward.x * 0.6f, local, position.z + forward.z * 0.6f);
					GrahamVRSeat.body.transform.position = new Vector3(position.x + forward.x * 0.6f, local, position.z + forward.z * 0.6f);
				}
				GrahamVRSeat.body.isKinematic = GrahamVRSeat.wasKinematic;
				if (!GrahamVRSeat.body.isKinematic) {
					GrahamVRSeat.body.linearVelocity = Vector3.zero;
				}
			}
			var componentsInChildren = GetComponentsInChildren<Collider>(true);
			foreach (var current2 in GrahamVRSeat.myCols) {
				if (componentsInChildren.Length < 1) {
					continue;
				}
				var current = current2;
				var local2 = 0;
				var num = componentsInChildren.Length & 0xFFFFFFFF;
				while (true) {
					var collider = componentsInChildren[local2];
					if ((bool)current) {
						if ((bool)collider) {
							Physics.IgnoreCollision(current, collider, false);
						}
					}
					if (local2 + 1 < (int)componentsInChildren.Length) {
						local2++;
						num = componentsInChildren.Length;
						continue;
					}
					break;
				}
			}
			if (GrahamVRSeat.move != null) {
				GrahamVRSeat.move.enabled = true;
			}
			if (GrahamVRSeat.turn != null) {
				GrahamVRSeat.turn.enabled = true;
			}
			occupant = -1;
			nextOccupantCheck = float.NaN;
			GrahamVRSeat.Publish(-1);
			GrahamVRSeat.Haptic(0.25f, 0.08f);
		}

		private static void Publish(int id)
		{
			// Rebuilt from native code (token 0x0600030A, RVA 0x3126110)
			if (Photon.Pun.PhotonNetwork.LocalPlayer == null) return;
			if (!(id == -1)) {
				if (!Photon.Pun.PhotonNetwork.InRoom) return;
			}
			var localPlayer = Photon.Pun.PhotonNetwork.LocalPlayer;
			var hashtable = new ExitGames.Client.Photon.Hashtable();
			hashtable.Add("seat", (object)id);
			localPlayer.SetCustomProperties(hashtable, null, null);
		}

		private Saved Save(VRIK ik)
		{
			// Rebuilt from native code (token 0x0600030B, RVA 0x3125940)
			Transform transform;
			var leftLeg = ik.solver.leftLeg;
			var rightLeg = ik.solver.rightLeg;
			var spine = ik.solver.spine;
			if (ik.references.root == null) {
				transform = ik.transform;
			} else {
				transform = ik.references.root;
			}
			var saved = new Saved { pelvisTarget = spine.pelvisTarget, pelvisPos = spine.pelvisPositionWeight, pelvisRot = spine.pelvisRotationWeight, lTarget = leftLeg.target, lBend = leftLeg.bendGoal, lPos = leftLeg.positionWeight, lRot = leftLeg.rotationWeight, lBendW = leftLeg.bendGoalWeight, rTarget = rightLeg.target, rBend = rightLeg.bendGoal, rPos = rightLeg.positionWeight, rRot = rightLeg.rotationWeight, rBendW = rightLeg.bendGoalWeight, loco = ik.solver.locomotion.weight, plant = ik.solver.plantFeet, laTarget = ik.solver.leftArm.target };
			var rightArm = ik.solver.rightArm;
			saved.laPos = ik.solver.leftArm.positionWeight;
			saved.laRot = ik.solver.leftArm.rotationWeight;
			saved.raTarget = rightArm.target;
			saved.root = transform;
			saved.raPos = ik.solver.rightArm.positionWeight;
			saved.raRot = ik.solver.rightArm.rotationWeight;
			var localPosition = transform.localPosition;
			saved.rootLocalPos = localPosition;
			var localRotation = transform.localRotation;
			saved.rootLocalRot = localRotation;
			return saved;
		}

		private void Sit(VRIK ik, Saved s, float w)
		{
			// Rebuilt from native code (token 0x0600030C, RVA 0x3125B74)
			ik.solver.spine.pelvisTarget = pelvis;
			var rightLeg = ik.solver.rightLeg;
			var leftLeg = ik.solver.leftLeg;
			ik.solver.spine.pelvisPositionWeight = s.pelvisPos + (1f - s.pelvisPos) * (w < 0 ? 0 : (w > 1f ? 1f : w)); ik.solver.spine.pelvisRotationWeight = s.pelvisRot + (0f - s.pelvisRot) * (w < 0 ? 0 : (w > 1f ? 1f : w));
			leftLeg.target = footL;
			leftLeg.bendGoal = kneeL;
			leftLeg.positionWeight = s.lPos + (1f - s.lPos) * (w < 0 ? 0 : (w > 1f ? 1f : w)); leftLeg.rotationWeight = s.lRot + (0f - s.lRot) * (w < 0 ? 0 : (w > 1f ? 1f : w));
			leftLeg.bendGoalWeight = s.lBendW + (w < 0 ? 0 : (w > 1f ? 1f : w)) * (1f - s.lBendW);
			rightLeg.target = footR;
			rightLeg.bendGoal = kneeR;
			rightLeg.positionWeight = s.rPos + (1f - s.rPos) * (w < 0 ? 0 : (w > 1f ? 1f : w)); rightLeg.rotationWeight = s.rRot + (0f - s.rRot) * (w < 0 ? 0 : (w > 1f ? 1f : w));
			rightLeg.bendGoalWeight = s.rBendW + (w < 0 ? 0 : (w > 1f ? 1f : w)) * (1f - s.rBendW);
			ik.solver.plantFeet = false;
			ik.solver.locomotion.weight = s.loco + (w < 0 ? 0 : (w > 1f ? 1f : w)) * (0 - s.loco);
			if (GrahamVRSeat.LocalSeat == this) {
				ik.solver.leftArm.target = (GrahamVRSeat.Tracked(true) ? s.laTarget : lapL);
				ik.solver.rightArm.target = (GrahamVRSeat.Tracked(false) ? s.raTarget : lapR);
				ik.solver.rightArm.positionWeight = 1f;
				ik.solver.rightArm.rotationWeight = 1f;
				ik.solver.leftArm.positionWeight = 1f; ik.solver.leftArm.rotationWeight = 1f;
			}
			var vector3 = this.transform.TransformPoint(new Vector3(seatLocal.x, floorLocalY, seatLocal.z));
			s.root.SetPositionAndRotation(vector3, Quaternion.LookRotation(this.Forward, Vector3.up));
		}

		private static void Restore(Saved s)
		{
			// Rebuilt from native code (token 0x0600030D, RVA 0x31256E0)
			VRIK vrik;
			if (s.root != null) {
				var vrik2 = s.root.GetComponentInChildren<VRIK>();
				if (vrik2 != null) {
					vrik = vrik2;
				} else {
					vrik = s.root.GetComponent<VRIK>();
				}
				if (vrik != null) {
					vrik.solver.leftArm.target = s.laTarget;
					var rightArm = vrik.solver.rightArm;
					vrik.solver.leftArm.positionWeight = s.laPos;
					vrik.solver.leftArm.rotationWeight = s.laRot;
					rightArm.target = s.raTarget;
					var spine = vrik.solver.spine;
					var solver = vrik.solver;
					vrik.solver.rightArm.positionWeight = s.raPos;
					vrik.solver.rightArm.rotationWeight = s.raRot;
					spine.pelvisTarget = s.pelvisTarget;
					var rightLeg = solver.rightLeg;
					var leftLeg = solver.leftLeg;
					spine.pelvisPositionWeight = s.pelvisPos;
					spine.pelvisRotationWeight = s.pelvisRot;
					leftLeg.target = s.lTarget;
					leftLeg.bendGoal = s.lBend;
					leftLeg.positionWeight = s.lPos;
					leftLeg.rotationWeight = s.lRot;
					leftLeg.bendGoalWeight = s.lBendW;
					rightLeg.target = s.rTarget;
					rightLeg.bendGoal = s.rBend;
					rightLeg.positionWeight = s.rPos;
					rightLeg.rotationWeight = s.rRot;
					rightLeg.bendGoalWeight = s.rBendW;
					vrik.solver.locomotion.weight = s.loco;
					vrik.solver.plantFeet = s.plant;
				}
				s.root.localPosition = s.rootLocalPos;
				s.root.localRotation = s.rootLocalRot;
			}
		}

		private void StandAll()
		{
			// Rebuilt from native code (token 0x0600030E, RVA 0x3123B7C)
			foreach (var current in seated) {
				var key = current.Key;
				var value2 = current.Value;
				if (key == null) {
					continue;
				}
				GrahamVRSeat.RestoreFor(key, value2);
			}
			seated.Clear();
			weight = 0f;
		}

		private static void RestoreFor(VRIK ik, Saved s)
		{
			// Rebuilt from native code (token 0x0600030F, RVA 0x3128898)
			ik.solver.leftArm.target = s.laTarget;
			var rightArm = ik.solver.rightArm;
			ik.solver.leftArm.positionWeight = s.laPos; ik.solver.leftArm.rotationWeight = s.laRot;
			rightArm.target = s.raTarget;
			var spine = ik.solver.spine;
			var solver = ik.solver;
			ik.solver.rightArm.positionWeight = s.raPos; ik.solver.rightArm.rotationWeight = s.raRot;
			spine.pelvisTarget = s.pelvisTarget;
			var rightLeg = solver.rightLeg;
			var leftLeg = solver.leftLeg;
			spine.pelvisPositionWeight = s.pelvisPos; spine.pelvisRotationWeight = s.pelvisRot;
			leftLeg.target = s.lTarget;
			leftLeg.bendGoal = s.lBend;
			leftLeg.positionWeight = s.lPos; leftLeg.rotationWeight = s.lRot;
			leftLeg.bendGoalWeight = s.lBendW;
			rightLeg.target = s.rTarget;
			rightLeg.bendGoal = s.rBend;
			rightLeg.positionWeight = s.rPos; rightLeg.rotationWeight = s.rRot;
			rightLeg.bendGoalWeight = s.rBendW;
			ik.solver.locomotion.weight = s.loco;
			ik.solver.plantFeet = s.plant;
			if (s.root == null) return;
			s.root.localPosition = s.rootLocalPos;
			s.root.localRotation = s.rootLocalRot;
		}

		private static bool Grip(bool left)
		{
			// Rebuilt from native code (token 0x06000310, RVA 0x3126350)
			return GrahamVRPCInput.Grip((!left ? UnityEngine.XR.XRNode.RightHand : UnityEngine.XR.XRNode.LeftHand)) > 0.7f;
		}

		private static bool Tracked(bool left)
		{
			// Rebuilt from native code (token 0x06000311, RVA 0x31287D4)
			bool flag;
			bool flag2 = false;
			var deviceAtXRNode = UnityEngine.XR.InputDevices.GetDeviceAtXRNode((!left ? UnityEngine.XR.XRNode.RightHand : UnityEngine.XR.XRNode.LeftHand));
			if (!deviceAtXRNode.isValid) {
				flag = false;
			} else {
				var tryGetFeatureValue = deviceAtXRNode.TryGetFeatureValue(UnityEngine.XR.CommonUsages.isTracked, out flag2);
				flag = (flag2 | (true & !tryGetFeatureValue)) != false;
			}
			return flag;
		}

		private static void Haptic(float a, float t)
		{
			// Rebuilt from native code (token 0x06000312, RVA 0x3126928)
			var xrNodeArray = new UnityEngine.XR.XRNode[2];
			var length = xrNodeArray.Length;
			xrNodeArray[0] = UnityEngine.XR.XRNode.LeftHand;
			xrNodeArray[1] = UnityEngine.XR.XRNode.RightHand;
			if (length < 1) return;
			var local = 0;
			var num = length & 0xFFFFFFFF;
			while (true) {
				var deviceAtXRNode = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(xrNodeArray[local]);
				if (deviceAtXRNode.isValid) {
					deviceAtXRNode.SendHapticImpulse(0, a, t);
				}
				if (local + 1 < (int)xrNodeArray.Length) {
					local++;
					num = xrNodeArray.Length;
					continue;
				}
				break;
			}
		}

		public GrahamVRSeat()
		{
			// Rebuilt from native code (token 0x06000313, RVA 0x3128A60)
			seatId = -1;
			label = "CHAIR";
			occupant = -1;
			seatedEyeHeight = 0.72f;
			reach = 0.45f; holdTime = 0.7f;
			bodies = new List<VRIK>();
			seated = new Dictionary<VRIK, Saved>();
		}

		static GrahamVRSeat()
		{
			// Rebuilt from native code (token 0x06000314, RVA 0x3128B84)
			GrahamVRSeat.All = new Dictionary<int, GrahamVRSeat>();
			GrahamVRSeat.myCols = new List<Collider>();
			GrahamVRSeat.hands = new GrahamVRGrabPhysics[0];
			GrahamVRSeat.lastFrame = -1;
		}
	}
}
