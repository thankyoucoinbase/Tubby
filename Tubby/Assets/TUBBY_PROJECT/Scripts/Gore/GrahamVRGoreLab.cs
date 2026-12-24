using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GrahamVR
{
	public class GrahamVRGoreLab : MonoBehaviour
	{
		private class Hold
		{
			public Rigidbody body;

			public Rigidbody handle;

			public ConfigurableJoint joint;

			public Vector3 local;

			public Vector3 target;

			public LineRenderer line;

			public float pull;
		}

		public GameObject bodyPrefab;

		public Transform spawnPoint;

		public Font font;

		public float grabSpring;

		public float grabMaxForce;

		public float hardPull;

		public float orbitDistance;

		private static readonly Color Back;

		private static readonly Color Strip;

		private static readonly Color Tile;

		private static readonly Color Face;

		private static readonly Color Ink;

		private static readonly Color Dim;

		private static readonly Color Frame;

		private static readonly Color Green;

		private static readonly Color Red;

		private static readonly Color Amber;

		private static readonly Color Light;

		private static readonly string[] ArmKeys;

		private static readonly string[] LegKeys;

		private static readonly string[] HeadKeys;

		private static readonly string[] BodyKeys;

		private static readonly string[] Hints;

		private GrahamVRGoreRagdoll body;

		private Camera cam;

		private bool ownCamera;

		private bool slowMo;

		private bool pinned;

		private bool hard;

		private bool showPanel;

		private Vector3 orbitTarget;

		private float yaw;

		private float pitch;

		private float distance;

		private float grabDist;

		private float baseFixed;

		private float k;

		private Hold grab;

		private readonly List<Hold> kept;

		private Material lineMaterial;

		private AudioSource speaker;

		private AudioClip click;

		private GUIStyle style;

		private Rect panel;

		private readonly GUIContent wide;

		private readonly Dictionary<char, string> glyphs;

		private void Start()
		{
			// Rebuilt from native code (token 0x060000EA, RVA 0x2F63940)
			baseFixed = Time.fixedDeltaTime;
			if (bodyPrefab == null) {
				bodyPrefab = UnityEngine.Resources.Load<GameObject>("Gore/GoreTubbyStanding");
			}
			lineMaterial = new Material(Shader.Find("Sprites/Default"));
			speaker = this.gameObject.AddComponent<AudioSource>();
			speaker.spatialBlend = 0;
			var array = new float[1200];
			int length;
			if (array.Length < 1) {
				length = array.Length;
			} else {
				var length2 = array.Length;
				var local = 0;
				var local2 = 0;
				var maxResult = System.Math.Max(array.Length, 0);
				var local3 = array.Length & 0xFFFFFFFF;
				while (true) {
					array[local2] = Mathf.Sin((float)local2 * 0.55f) * Mathf.Exp((float)local / 140f) * 0.6f;
					if (maxResult != local2 + 1) {
						local--;
						local2++;
						continue;
					}
					break;
				}
				length = length2;
			}
			click = UnityEngine.AudioClip.Create("Key Click", length, 1, 44100, false);
			click.SetData(array, 0);
			SetUpCamera();
			Spawn();
		}

		private void SetUpCamera()
		{
			// Rebuilt from native code (token 0x060000EB, RVA 0x2F63BF0)
			cam = Camera.main;
			if (UnityEngine.XR.XRSettings.isDeviceActive) {
				if (cam != null) return;
			}
			var gameObject = new GameObject("Gore Test Camera");
			gameObject.transform.SetParent(this.transform, false);
			cam = gameObject.AddComponent<Camera>();
			cam.depth = 50f;
			cam.nearClipPlane = 0.02f;
			cam.farClipPlane = 200f;
			cam.fieldOfView = 55f;
			if (RenderSettings.skybox == null) {
				cam.clearFlags = CameraClearFlags.Color;
				cam.backgroundColor = new Color(0.1f, 0.1f, 0.12f, 1f);
			}
			if (Object.FindFirstObjectByType<AudioListener>() == null) {
				gameObject.AddComponent<AudioListener>();
			}
			ownCamera = true;
			distance = orbitDistance;
			Transform transform;
			if (spawnPoint == null) {
				transform = this.transform;
			} else {
				transform = spawnPoint;
			}
			yaw = transform.eulerAngles.y + 180f;
		}

		private void Spawn()
		{
			// Rebuilt from native code (token 0x060000EC, RVA 0x2F63ED0)
			if (bodyPrefab == null) {
				Debug.LogError("[Gore Test] Resources/Gore/GoreTubbyStanding is missing (Tools > Tubby > Gore > Build Gore Tubby).");
				return;
			}
			var at = spawnPoint == null ? transform : spawnPoint;
			var spawned = Instantiate(bodyPrefab, at.position + Vector3.up * 0.6f, at.rotation);
			spawned.name = "Gore Test Body";
			Physics.SyncTransforms();
			float bottom = spawned.GetComponentsInChildren<Collider>().Min(c => c.bounds.min.y);
			var hits = Physics.RaycastAll(at.position + Vector3.up * 2f, Vector3.down, 8f, -1, QueryTriggerInteraction.Ignore)
				.Where(h => h.rigidbody == null)
				.OrderBy(h => h.distance)
				.ToArray();
			if (hits.Length != 0) {
				spawned.transform.position += Vector3.up * (hits[0].point.y - bottom + 0.01f);
			}
			Physics.SyncTransforms();
			body = spawned.GetComponent<GrahamVRGoreRagdoll>();
			body.Pin();
			pinned = true;
			orbitTarget = body.chest != null ? body.chest.worldCenterOfMass : spawned.transform.position + Vector3.up * 0.8f;
		}

		private void NewBody()
		{
			// Rebuilt from native code (token 0x060000ED, RVA 0x2F6468C)
			Release();
			LetGo();
			var objectsByType = Object.FindObjectsByType<GrahamVRGoreRagdoll>(FindObjectsSortMode.None);
			for (int local = 0; local < objectsByType.Length; local++) {
				Object.Destroy(objectsByType[(int)local].gameObject);
			}
			var objectsByType2 = Object.FindObjectsByType<GrahamGoreDebris>(FindObjectsSortMode.None);
			for (int local2 = 0; local2 < objectsByType2.Length; local2++) {
				Object.Destroy(objectsByType2[(int)local2].gameObject);
			}
			GrahamVRGoreBlood.Clear();
			Spawn();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060000EE, RVA 0x2F64A90)
			k = (float)Screen.height / 1080f;
			var current = Keyboard.current;
			if (current != null) {
				Keys(current);
			}
			var current2 = Mouse.current;
			if (current2 == null || cam == null || !ownCamera) {
				DrawLines();
				return;
			}
			var vector2 = current2.position.ReadValue();
			int num;
			if (!showPanel) {
				num = 0;
			} else {
				var height = Screen.height;
				if (!(vector2.x >= panel.x) || !(vector2.x < panel.x + panel.width) || !((float)height - vector2.y >= panel.y)) {
					num = 0;
				} else {
					num = ((float)height - vector2.y < panel.y + panel.height ? 1 : 0);
				}
			}
			if (((num | ((!current2.leftButton.wasPressedThisFrame) ? 1 : 0)) & (1L << 0)) == 0) {
				TryGrab(vector2);
			}
			if (current2.leftButton.wasReleasedThisFrame) {
				Release();
			}
			var vector22 = current2.scroll.ReadValue();
			var hold = grab;
			bool isPressed;
			if (hold == null) {
				if (((Mathf.Abs(vector22.y) > 0.01f ? num : 1) & (1L << 0)) == 0) {
					distance = (((vector22.y > 0 ? 0.9f : 1.11f) * distance) < 0.25f ? 0.25f : ((vector22.y > 0 ? 0.9f : 1.11f) * distance > 12f ? 12f : (vector22.y > 0 ? 0.9f : 1.11f) * distance));
				}
			} else {
				if (!(!(Mathf.Abs(vector22.y) > 0.01f))) {
					grabDist = (((vector22.y > 0 ? 0.06f : -0.06f) + grabDist) < 0.15f ? 0.15f : ((vector22.y > 0 ? 0.06f : -0.06f) + grabDist > 15f ? 15f : (vector22.y > 0 ? 0.06f : -0.06f) + grabDist));
				}
				var point = cam.ScreenPointToRay(new Vector3(vector2.x, vector2.y, 0)).GetPoint(grabDist);
				hold.target = point;
				if (current == null) {
					isPressed = false;
					hard = isPressed;
				} else {
					isPressed = current.leftShiftKey.isPressed;
					hard = isPressed;
				}
			}
			var vector23 = current2.delta.ReadValue();
			if (current2.rightButton.isPressed) {
				yaw = vector23.x * 0.25f + yaw;
				pitch = ((pitch + vector23.y * -0.2f) < -70f ? -70f : (pitch + vector23.y * -0.2f > 80f ? 80f : pitch + vector23.y * -0.2f));
			}
			if (current2.middleButton.isPressed) {
				var right = cam.transform.right;
				var up = cam.transform.up;
				var local = orbitTarget.z + distance * ((vector23.x * right.z + vector23.y * up.z) * -0.0015f);
				orbitTarget.x = orbitTarget.x + (right.x * vector23.x + up.x * vector23.y) * -0.0015f * distance;
				orbitTarget.y = orbitTarget.y + (right.y * vector23.x + up.y * vector23.y) * -0.0015f * distance;
				orbitTarget.z = local;
			}
			var quaternion = Quaternion.Euler(pitch, yaw, 0f);
			var vector3 = quaternion * Vector3.forward;
			cam.transform.SetPositionAndRotation(new Vector3(orbitTarget.x - vector3.x * distance, orbitTarget.y - vector3.y * distance, orbitTarget.z - vector3.z * distance), quaternion);
			DrawLines();
		}

		private void Keys(Keyboard kb)
		{
			// Rebuilt from native code (token 0x060000EF, RVA 0x2F65010)
			if (kb.rKey.wasPressedThisFrame) {
				NewBody();
			}
			if (kb.gKey.wasPressedThisFrame) {
				showPanel = !showPanel;
			}
			if (kb.tKey.wasPressedThisFrame) {
				SlowMo();
			}
			if (kb.cKey.wasPressedThisFrame) {
				GrahamVRGoreBlood.Clear();
			}
			if (kb.xKey.wasPressedThisFrame) {
				LetGo();
			}
			if (!(!kb.spaceKey.wasPressedThisFrame || grab == null)) {
				kept.Add(grab);
				grab = null;
			}
			if (body == null) return;
			if (kb.pKey.wasPressedThisFrame) {
				Pin();
			}
			if (kb.digit1Key.wasPressedThisFrame) {
				body.AutoPull(body.head);
			}
			if (kb.digit2Key.wasPressedThisFrame) {
				body.AutoPull(body.armL);
			}
			if (kb.digit3Key.wasPressedThisFrame) {
				body.AutoPull(body.armR);
			}
			if (kb.digit4Key.wasPressedThisFrame) {
				body.AutoPull(body.legL);
			}
			if (kb.digit5Key.wasPressedThisFrame) {
				body.AutoPull(body.legR);
			}
			if (!(!kb.digit6Key.wasPressedThisFrame || body.IsTorsoSplit)) {
				body.AutoSplit();
			}
			if (!kb.digit7Key.wasPressedThisFrame) return;
			body.AutoPullAll();
		}

		private void Pin()
		{
			// Rebuilt from native code (token 0x060000F0, RVA 0x2F65BD4)
			var flag = pinned;
			pinned = !pinned;
			if (!flag) {
				body.Pin(); return;
			}
			body.Unpin();
		}

		private void SlowMo()
		{
			// Rebuilt from native code (token 0x060000F1, RVA 0x2F65B84)
			var local = (!slowMo ? 0.25f : 1f);
			slowMo = !slowMo;
			Time.timeScale = local;
			Time.fixedDeltaTime = baseFixed * Time.timeScale;
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x060000F2, RVA 0x2F65C14)
			if (!slowMo) return;
			slowMo = false;
			Time.timeScale = 1f;
			Time.fixedDeltaTime = baseFixed;
		}

		private void TryGrab(Vector2 mp)
		{
			// Rebuilt from native code (token 0x060000F3, RVA 0x2F6562C)
			var hit = Physics.RaycastAll(cam.ScreenPointToRay(new Vector3(mp.x, mp.y, 0f)), 60f, -1, QueryTriggerInteraction.Ignore)
				.Where(h => h.rigidbody != null && !h.rigidbody.isKinematic)
				.OrderBy(h => h.distance)
				.FirstOrDefault();
			if (hit.rigidbody == null) return;
			grab = new Hold {
				body = hit.rigidbody,
				local = hit.rigidbody.transform.InverseTransformPoint(hit.point),
				target = hit.point,
				line = Line()
			};
			grab.line.transform.position = hit.point;
			grab.handle = grab.line.gameObject.AddComponent<Rigidbody>();
			grab.handle.isKinematic = true;
			grab.joint = grab.line.gameObject.AddComponent<ConfigurableJoint>();
			grab.joint.autoConfigureConnectedAnchor = false;
			grab.joint.anchor = Vector3.zero;
			grab.joint.connectedBody = grab.body;
			grab.joint.connectedAnchor = grab.local;
			grabDist = hit.distance;
		}

		private LineRenderer Line()
		{
			// Rebuilt from native code (token 0x060000F4, RVA 0x2F65C48)
			var gameObject = new GameObject("Gore Test Pull Line").AddComponent<LineRenderer>();
			gameObject.transform.SetParent(this.transform, false);
			gameObject.useWorldSpace = true;
			gameObject.positionCount = 2;
			gameObject.sharedMaterial = lineMaterial;
			gameObject.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			return gameObject;
		}

		private void Release()
		{
			// Rebuilt from native code (token 0x060000F5, RVA 0x2F6484C)
			if (grab == null) return;
			Object.Destroy(grab.line.gameObject);
			grab = null;
			hard = false;
		}

		private void LetGo()
		{
			// Rebuilt from native code (token 0x060000F6, RVA 0x2F648E4)
			foreach (var current in kept) {
				Object.Destroy(current.line.gameObject);
			}
			var count = kept.Count;
			kept.Clear();
			if (count < 1) return;
		}

		private void DrawLines()
		{
			// Rebuilt from native code (token 0x060000F7, RVA 0x2F65384)
			float g;
			float b;
			float a;
			float r;
			if (grab != null) {
				if (!hard) {
					g = GrahamVRGoreLab.Ink.g;
					b = GrahamVRGoreLab.Ink.b;
					a = GrahamVRGoreLab.Ink.a;
					r = GrahamVRGoreLab.Ink.r;
				} else {
					g = GrahamVRGoreLab.Red.g;
					b = GrahamVRGoreLab.Red.b;
					a = GrahamVRGoreLab.Red.a;
					r = GrahamVRGoreLab.Red.r;
				}
				GrahamVRGoreLab.Draw(grab, GrahamVRGoreLab.Ink, new Color(r, g, b, a), (!hard ? 0.005f : 0.009f));
			}
			foreach (var current in kept) {
				GrahamVRGoreLab.Draw(current, GrahamVRGoreLab.Amber, GrahamVRGoreLab.Amber, 0.005f);
			}
		}

		private static void Draw(Hold h, Color from, Color to, float width)
		{
			// Rebuilt from native code (token 0x060000F8, RVA 0x2F65D60)
			var line = h.line;
			if (h.body != null) {
				line.SetPosition(0, h.body.transform.TransformPoint(h.local));
				h.line.SetPosition(1, h.target);
				h.line.startColor = from;
				h.line.endColor = to;
				h.line.widthMultiplier = width; return;
			}
			line.enabled = false;
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x060000F9, RVA 0x2F65EE8)
			if (body != null) {
				body.grips.Clear();
				if (grab != null) {
					body.grips.Add(grab.body);
				}
				foreach (var h in kept) {
					body.grips.Add(h.body);
				}
			}
			if (grab != null) {
				Pull(grab, hard ? hardPull : 1f);
			}
			foreach (var h in kept) {
				Pull(h, 1f);
			}
		}

		private void Pull(Hold h, float mult)
		{
			// Rebuilt from native code (token 0x060000FA, RVA 0x2F66274)
			if (h.body == null || h.body.isKinematic) return;
			h.handle.MovePosition(Vector3.Lerp(h.handle.position, h.target, 1f - Mathf.Exp(Time.fixedDeltaTime * -30f)));
			if (h.pull == mult) return;
			h.pull = mult;
			float spring = grabSpring * mult;
			var drive = new JointDrive {
				positionSpring = spring,
				positionDamper = Mathf.Sqrt(spring * Mathf.Max(h.body.mass, 0.4f)) * 2.5f,
				maximumForce = grabMaxForce * mult
			};
			h.joint.xDrive = h.joint.yDrive = h.joint.zDrive = drive;
		}

		private void Fill(Rect r, Color c)
		{
			// Rebuilt from native code (token 0x060000FB, RVA 0x2F66474)
			GUI.color = c;
			GUI.DrawTexture(r, Texture2D.whiteTexture);
		}

		private void Text(Rect r, string s, float size, Color c, bool bold, float spacing, int align = 0)
		{
			// Rebuilt from native code (token 0x060000FC, RVA 0x2F66534)
			style.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
			style.fontSize = Mathf.Max(6, Mathf.RoundToInt(k * size));
			float gap = k * spacing;
			float cell = gap + style.CalcSize(wide).x;
			float total = cell * s.Length - gap;
			if (total > r.width) {
				float shrink = r.width / total;
				style.fontSize = Mathf.Max(6, Mathf.FloorToInt(shrink * style.fontSize));
				gap *= shrink;
				cell = gap + style.CalcSize(wide).x;
				total = cell * s.Length - gap;
			}
			float x = align == 1 ? r.x + (r.width - total) * 0.5f : align == 2 ? r.xMax - total : r.x;
			float lineHeight = style.lineHeight;
			GUI.color = c;
			foreach (char ch in s) {
				if (ch != ' ') {
					if (!glyphs.TryGetValue(ch, out var glyph)) {
						glyph = ch.ToString();
						glyphs[ch] = glyph;
					}
					GUI.Label(new Rect(x, r.y + (r.height - lineHeight) * 0.5f, cell + 4f, lineHeight), glyph, style);
				}
				x += cell;
			}
		}

		private bool Key(Rect r, string label, bool selected = false, bool off = false)
		{
			// Rebuilt from native code (token 0x060000FD, RVA 0x2F6695C)
			float y;
			float y_2;
			float b;
			float a;
			float r_2;
			float g;
			if (Mouse.current == null || off || !Mouse.current.leftButton.isPressed) {
				if (!selected) {
					y_2 = r.y;
					b = GrahamVRGoreLab.Face.b;
					a = GrahamVRGoreLab.Face.a;
					r_2 = GrahamVRGoreLab.Face.r;
					g = GrahamVRGoreLab.Face.g;
				} else {
					y = r.y;
					y_2 = y;
					b = GrahamVRGoreLab.Light.b;
					a = GrahamVRGoreLab.Light.a;
					r_2 = GrahamVRGoreLab.Light.r;
					g = GrahamVRGoreLab.Light.g;
				}
			} else {
				var mousePosition = Event.current.mousePosition;
				if (!(mousePosition.x >= r.x) || !(mousePosition.x < r.x + r.width) || !(mousePosition.y >= r.y) || !(mousePosition.y < r.y + r.height)) {
					if (!selected) {
						y_2 = r.y;
						b = GrahamVRGoreLab.Face.b;
						a = GrahamVRGoreLab.Face.a;
						r_2 = GrahamVRGoreLab.Face.r;
						g = GrahamVRGoreLab.Face.g;
					} else {
						y = r.y;
						y_2 = y;
						b = GrahamVRGoreLab.Light.b;
						a = GrahamVRGoreLab.Light.a;
						r_2 = GrahamVRGoreLab.Light.r;
						g = GrahamVRGoreLab.Light.g;
					}
				} else {
					var local = r.y + k * 3f;
					if (selected) {
						y = local;
						y_2 = y;
						b = GrahamVRGoreLab.Light.b;
						a = GrahamVRGoreLab.Light.a;
						r_2 = GrahamVRGoreLab.Light.r;
						g = GrahamVRGoreLab.Light.g;
					} else {
						y_2 = local;
						b = GrahamVRGoreLab.Tile.b;
						a = GrahamVRGoreLab.Tile.a;
						r_2 = GrahamVRGoreLab.Tile.r;
						g = GrahamVRGoreLab.Tile.g;
					}
				}
			}
			Fill(new Rect(r.x, y_2, r.width, r.height), new Color(r_2, g, b, a));
			float b_2;
			float a_2;
			float r_3;
			float g_2;
			if (!off) {
				if (!selected) {
					b_2 = GrahamVRGoreLab.Ink.b;
					a_2 = GrahamVRGoreLab.Ink.a;
					r_3 = GrahamVRGoreLab.Ink.r;
					g_2 = GrahamVRGoreLab.Ink.g;
					Text(new Rect(r.x + k * 6f, y_2, r.width + k * -12f, r.height), label, 15f, new Color(r_3, g_2, b_2, a_2), true, 4f, 1);
				} else {
					b_2 = GrahamVRGoreLab.Back.b;
					a_2 = GrahamVRGoreLab.Back.a;
					r_3 = GrahamVRGoreLab.Back.r;
					g_2 = GrahamVRGoreLab.Back.g;
					Text(new Rect(r.x + k * 6f, y_2, r.width + k * -12f, r.height), label, 15f, new Color(r_3, g_2, b_2, a_2), true, 4f, 1);
				}
			} else {
				b_2 = GrahamVRGoreLab.Frame.b;
				a_2 = GrahamVRGoreLab.Frame.a;
				r_3 = GrahamVRGoreLab.Frame.r;
				g_2 = GrahamVRGoreLab.Frame.g;
				Text(new Rect(r.x + k * 6f, y_2, r.width + k * -12f, r.height), label, 15f, new Color(r_3, g_2, b_2, a_2), true, 4f, 1);
			}
			GUI.color = new Color(1f, 1f, 1f, 1f);
			bool flag;
			if (off || !GUI.Button(r, GUIContent.none, GUIStyle.none)) {
				flag = false;
				return flag;
			}
			speaker.PlayOneShot(click, 0.5f);
			flag = true;
			return flag;
		}

		private void Row(Rect r, string digit, string name, GrahamVRGoreRagdoll.Limb limb, string[] keys)
		{
			// Rebuilt from native code (token 0x060000FE, RVA 0x2F66D24)
			bool gone = limb == null ? body.IsTorsoSplit : limb.severed;
			bool stretching = !gone && limb != null && limb.stretch > 0.02f;
			var state = gone ? Red : stretching ? Amber : Green;
			Fill(r, Strip);
			Fill(new Rect(r.x, r.y, k * 6f, r.height), state);
			float box = r.height - k * 16f;
			float boxX = r.x + k * 20f;
			float boxY = r.y + k * 8f;
			Fill(new Rect(boxX, boxY, box, box), Tile);
			Text(new Rect(boxX, boxY, box, box), digit, 22f, Ink, true, 0f, 1);
			float keyW = k * 92f;
			float keyGap = k * 8f;
			float keysX = r.xMax - k * 12f - keyW * keys.Length - keyGap * (keys.Length - 1);
			float nameX = boxX + box + k * 16f;
			Text(new Rect(nameX, r.y + k * 8f, keysX - nameX - k * 10f, k * 26f), name, 18f, Ink, true, 5f);
			Fill(new Rect(nameX, r.yMax - k * 23f, k * 9f, k * 9f), state);
			Text(new Rect(nameX + k * 17f, r.yMax - k * 28f, keysX - nameX - k * 27f, k * 18f), gone ? "TORN OFF" : stretching ? "STRETCHING" : "ATTACHED", 12f, Dim, false, 3f);
			for (int i = 0; i < keys.Length; i++) {
				bool off = limb == null ? gone : i == 0 ? limb.severed : i <= limb.parts.Length ? limb.parts[i - 1].severed : true;
				if (Key(new Rect(keysX + (keyW + keyGap) * i, r.y + k * 11f, keyW, r.height - k * 22f), keys[i], false, off)) {
					if (limb == null) {
						body.AutoSplit();
					} else if (i == 0) {
						body.AutoPull(limb);
					} else {
						body.AutoPull(limb, i - 1);
					}
				}
			}
		}

		private void OnGUI()
		{
			// Rebuilt from native code (token 0x060000FF, RVA 0x2F6728C)
			if (!showPanel || body == null) return;
			if (style == null) {
				style = new GUIStyle {
					font = font != null ? font : GUI.skin.font,
					alignment = TextAnchor.UpperLeft,
					wordWrap = false,
					clipping = TextClipping.Overflow
				};
			}
			style.normal.textColor = Color.white;
			float pad = k * 28f;
			float rowH = k * 64f;
			float rowGap = k * 10f;
			float height = pad + k * 56f + k * 18f + rowH * 6f + rowGap * 5f + k * 18f + k * (Hints.Length * 20f) + k * 18f + k * 58f;
			float width = k * 600f;
			panel = new Rect(k * 40f, k * 40f, width, pad + height);
			Fill(new Rect(k * 40f - 3f, k * 40f - 3f, width + 6f, pad + height + 6f), Frame);
			Fill(panel, Back);
			float x = pad + panel.x;
			float y = pad + panel.y;
			float inner = width - (pad + pad);
			Text(new Rect(x, y, k * 250f, k * 56f), "GORE TEST", 30f, Ink, true, 10f);
			float countY = y + k * 6f;
			float countW = k * 104f;
			float countH = k * 44f;
			float countX = x + k * 262f;
			Fill(new Rect(countX, countY, countW, countH), Frame);
			Fill(new Rect(countX + 3f, countY + 3f, countW - 6f, countH - 6f), Back);
			var limbs = body.AllLimbs;
			int torn = limbs.Count(l => l.severed) + (body.IsTorsoSplit ? 1 : 0);
			Text(new Rect(countX, countY, countW, countH), torn + "/" + (limbs.Length + 1), 18f, torn > 0 ? Red : Ink, true, 4f, 1);
			Text(new Rect(x + inner - k * 160f, y + k * 6f, k * 160f, k * 20f), pinned ? "PINNED UPRIGHT" : "LOOSE", 13f, pinned ? Green : Dim, false, 4f, 2);
			Text(new Rect(x + inner - k * 160f, y + k * 30f, k * 160f, k * 20f), slowMo ? "SLOW-MO ON" : "FULL SPEED", 13f, slowMo ? Amber : Dim, false, 4f, 2);
			float rowY = y + (k * 56f + k * 18f);
			Row(new Rect(x, rowY, inner, rowH), "1", "HEAD", body.head, HeadKeys);
			rowY += rowH + rowGap;
			Row(new Rect(x, rowY, inner, rowH), "2", "LEFT ARM", body.armL, ArmKeys);
			rowY += rowH + rowGap;
			Row(new Rect(x, rowY, inner, rowH), "3", "RIGHT ARM", body.armR, ArmKeys);
			rowY += rowH + rowGap;
			Row(new Rect(x, rowY, inner, rowH), "4", "LEFT LEG", body.legL, LegKeys);
			rowY += rowH + rowGap;
			Row(new Rect(x, rowY, inner, rowH), "5", "RIGHT LEG", body.legR, LegKeys);
			rowY += rowH + rowGap;
			Row(new Rect(x, rowY, inner, rowH), "6", "BODY", null, BodyKeys);
			float hintY = rowY + (rowH + k * 18f);
			foreach (var hint in Hints) {
				Text(new Rect(x, hintY, inner, k * 20f), hint, 12f, Dim, false, 3f);
				hintY += k * 20f;
			}
			float gap = k * 10f;
			float buttonY = hintY + k * 18f;
			float buttonH = k * 58f;
			float buttonW = (inner - gap * 4f) / 5f;
			if (Key(new Rect(x, buttonY, buttonW, buttonH), "NEW BODY")) {
				NewBody();
			}
			if (Key(new Rect(x + (gap + buttonW), buttonY, buttonW, buttonH), "EVERYTHING")) {
				body.AutoPullAll();
			}
			if (Key(new Rect(x + (gap + buttonW) * 2f, buttonY, buttonW, buttonH), "PIN", pinned)) {
				Pin();
			}
			if (Key(new Rect(x + (gap + buttonW) * 3f, buttonY, buttonW, buttonH), "SLOW-MO", slowMo)) {
				SlowMo();
			}
			if (Key(new Rect(x + (gap + buttonW) * 4f, buttonY, buttonW, buttonH), "CLEAR BLOOD")) {
				GrahamVRGoreBlood.Clear();
			}
			GUI.color = Color.white;
		}

		public GrahamVRGoreLab()
		{
			// Rebuilt from native code (token 0x06000100, RVA 0x2F67FC8)
			showPanel = true;
			pitch = 10f;
			grabSpring = 1600f; grabMaxForce = 3500f; hardPull = 3f; orbitDistance = 2.2f;
			k = 1f;
			kept = new List<Hold>();
			wide = new GUIContent("M");
			glyphs = new Dictionary<char, string>();
		}

		static GrahamVRGoreLab()
		{
			// Rebuilt from native code (token 0x06000101, RVA 0x2F68120)
			GrahamVRGoreLab.Back = new Color(0.059f, 0.055f, 0.075f, 1f);
			GrahamVRGoreLab.Strip = new Color(0.075f, 0.068f, 0.125f, 1f);
			GrahamVRGoreLab.Tile = new Color(0.063f, 0.063f, 0.078f, 1f);
			GrahamVRGoreLab.Face = new Color(0.118f, 0.122f, 0.145f, 1f);
			GrahamVRGoreLab.Ink = new Color(0.9f, 0.9f, 0.92f, 1f);
			GrahamVRGoreLab.Dim = new Color(0.55f, 0.55f, 0.6f, 1f);
			GrahamVRGoreLab.Frame = new Color(0.33f, 0.33f, 0.37f, 1f);
			GrahamVRGoreLab.Green = new Color(0.4f, 0.87f, 0.47f, 1f);
			GrahamVRGoreLab.Red = new Color(0.96f, 0.37f, 0.37f, 1f);
			GrahamVRGoreLab.Amber = new Color(1f, 0.81f, 0.23f, 1f);
			GrahamVRGoreLab.Light = new Color(0.91f, 0.92f, 0.918f, 1f);
			GrahamVRGoreLab.ArmKeys = new string[] { "ARM", "FOREARM", "HAND" };
			GrahamVRGoreLab.LegKeys = new string[] { "LEG", "SHIN", "FOOT" };
			GrahamVRGoreLab.HeadKeys = new string[] { "PULL" };
			GrahamVRGoreLab.BodyKeys = new string[] { "IN HALF" };
			var array5 = new string[] { "LEFT DRAG  GRAB AND PULL     SHIFT  PULL HARD", "SPACE  KEEP THIS HOLD AND GRAB AGAIN     X  LET GO", "TWO HOLDS ON ONE LIMB RIP THE JOINT BETWEEN THEM", "RIGHT DRAG  LOOK     MIDDLE DRAG  MOVE     WHEEL  ZOOM", "R NEW BODY   7 EVERYTHING   P PIN   T SLOW-MO   C BLOOD   G HIDE" };
			GrahamVRGoreLab.Hints = array5;
		}
	}
}
