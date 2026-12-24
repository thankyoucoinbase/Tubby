using System;
using System.Collections;
using System.Collections.Generic;
using ExitGames.Client.Photon;
using GrahamVR.Networking;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GrahamVR
{
	public class GrahamVRSandboxSpawner : MonoBehaviour, IOnEventCallback, IInRoomCallbacks
	{
		[Serializable]
		public class Entry
		{
			public string id;

			public string title;

			public string category;

			public string prefab;

			public int limit;

			public bool living;

			public float lift;

			public Entry()
			{
				// Rebuilt from native code (token 0x060004E9, RVA 0x315ADFC)
				limit = 3;
			}
		}

		private class CardUi
		{
			public GameObject root;

			public GrahamVRPokeButton button;

			public TextMeshProUGUI title;

			public TextMeshProUGUI count;

			public Entry entry;
		}

		public const byte SandboxEvent = 191;

		public const string Tag = "sbx";

		private const byte KDestroy = 0;

		private const byte KSpawn = 1;

		public List<Entry> entries;

		public TMP_FontAsset font;

		public Material ghostMaterial;

		public Material lineMaterial;

		public int totalLimit;

		public int roomLimit;

		public int startNpcs;

		public float startMonsterChance;

		public float fallenY;

		public float reach;

		public float menuDistance;

		private static readonly string[] CategoryOrder;

		private readonly Dictionary<string, List<GameObject>> mine;

		private readonly Dictionary<string, GameObject> prefabs;

		private readonly HashSet<int> seenViews;

		private Transform leftHand;

		private Transform rightHand;

		private float nextHandSearch;

		private float nextViewScan;

		private GameObject menu;

		private Transform cardRoot;

		private TextMeshProUGUI footerText;

		private readonly List<GrahamVRPokeButton> tabButtons;

		private readonly List<CardUi> cards;

		private GrahamVRPokeButton destroyButton;

		private GrahamVRPokeButton pvpButton;

		private GrahamVRPokeButton voteButton;

		private bool pvpOn;

		private string category;

		private int page;

		private Entry placing;

		private GameObject ghost;

		private Bounds ghostBounds;

		private readonly List<Renderer> ghostRenderers;

		private MaterialPropertyBlock block;

		private LineRenderer line;

		private TextMeshPro hint;

		private float yaw;

		private bool destroying;

		private bool triggerWas;

		private bool menuWas;

		private bool cancelWas;

		private float messageUntil;

		private string message;

		private GrahamVRPokeButton hovered;

		private UnityEngine.Object keepLoaded;

		private readonly Dictionary<string, int> living;

		private float livingAt;

		private int roomCount;

		private const float W = 640f;

		private const float H = 522f;

		private const int AimMask = -4965;

		private readonly List<PhotonView> fallen;

		public const string PopulatedKey = "sbxInit";

		private bool populated;

		private string populatedRoom;

		private float inRoomSince;

		private int population;

		private Coroutine clearing;

		public static GrahamVRSandboxSpawner Instance { get; private set; }

		public bool MenuOpen
		{
			get
			{
				// Rebuilt from native code (token 0x060004A2, RVA 0x315AE0C)
				if (menu == null) {
					return false;
				}
				return menu.activeSelf;
			}
		}

		public bool Placing
		{
			get
			{
				// Rebuilt from native code (token 0x060004A3, RVA 0x315AE94)
				return placing != null;
			}
		}

		public bool Destroying
		{
			get
			{
				// Rebuilt from native code (token 0x060004A4, RVA 0x315AEA4)
				return destroying;
			}
		}

		private static int Me
		{
			get
			{
				// Rebuilt from native code (token 0x060004AF, RVA 0x315BAF0)
				int num;
				if (PhotonNetwork.LocalPlayer == null) {
					num = -1;
				} else {
					num = PhotonNetwork.LocalPlayer.ActorNumber;
				}
				return num;
			}
		}

		public static List<Entry> Defaults()
		{
			// Rebuilt from native code (token 0x060004A1, RVA 0x3159644)
			var list = new List<Entry>();
			list.Add(new Entry { id = "forklift", title = "FORKLIFT", category = "VEHICLES", prefab = "Vehicles/Forklift", limit = 3, lift = 0.05f });
			list.Add(new Entry { id = "ar", title = "GRAHAM AR", category = "WEAPONS", prefab = "Weapons/Graham AR", limit = 2, lift = 0.3f });
			list.Add(new Entry { id = "smg", title = "GRAHAM SMG", category = "WEAPONS", prefab = "Weapons/Graham SMG", limit = 2, lift = 0.3f });
			list.Add(new Entry { id = "launcher", title = "GRENADE LAUNCHER", category = "WEAPONS", prefab = "Weapons/Grenade Launcher", limit = 1, lift = 0.3f });
			list.Add(new Entry { id = "snowcannon", title = "SNOWBALL LAUNCHER", category = "WEAPONS", prefab = "Weapons/Tubby Snow Cannon", limit = 2, lift = 0.3f });
			list.Add(new Entry { id = "grenade", title = "GRENADE", category = "WEAPONS", prefab = "Weapons/Grenade", limit = 4, lift = 0.3f });
			list.Add(new Entry { id = "grappler", title = "GRAPPLER", category = "WEAPONS", prefab = "Weapons/Grappler", limit = 2, lift = 0.3f });
			list.Add(new Entry { id = "bat", title = "WOODEN BAT", category = "MELEE", prefab = "Weapons/WoodBat", limit = 2, lift = 0.25f });
			list.Add(new Entry { id = "boombox", title = "BOOM BOX", category = "ITEMS", prefab = "Weapons/GrahamBoombox", limit = 1, lift = 0.3f });
			list.Add(new Entry { id = "tracker", title = "MONSTER TRACKER", category = "ITEMS", prefab = "Items/MonsterTracker", limit = 1, lift = 0.3f });
			list.Add(new Entry { id = "vape", title = "TUBBY VAPE", category = "ITEMS", prefab = "Items/TubbyVape", limit = 2, lift = 0.25f });
			list.Add(new Entry { id = "cone", title = "TRAFFIC CONE", category = "PROPS", prefab = "Sandbox/Props/TrafficCone", limit = 6, lift = 0.03f });
			list.Add(new Entry { id = "crate", title = "CRATE", category = "PROPS", prefab = "Sandbox/Props/Crate", limit = 4, lift = 0.03f });
			list.Add(new Entry { id = "opencrate", title = "OPEN CRATE", category = "PROPS", prefab = "Sandbox/Props/OpenCrate", limit = 2, lift = 0.03f });
			list.Add(new Entry { id = "chair", title = "CHAIR", category = "PROPS", prefab = "Sandbox/Props/Chair", limit = 4, lift = 0.03f });
			list.Add(new Entry { id = "sofa", title = "SOFA", category = "PROPS", prefab = "Sandbox/Props/Sofa", limit = 2, lift = 0.03f });
			list.Add(new Entry { id = "table", title = "GRAHAM DESK", category = "PROPS", prefab = "Sandbox/Props/Table", limit = 2, lift = 0.03f });
			list.Add(new Entry { id = "tank", title = "TINKY TANK", category = "MONSTERS", prefab = "Sandbox/Monsters/TinkyTank", limit = 1, living = true });
			list.Add(new Entry { id = "po", title = "PO PINCHER", category = "MONSTERS", prefab = "Sandbox/Monsters/PoPincher", limit = 1, living = true });
			list.Add(new Entry { id = "twitcher", title = "LAALAA TWITCHER", category = "MONSTERS", prefab = "Sandbox/Monsters/LaaLaaTwitcher", limit = 1, living = true });
			list.Add(new Entry { id = "friend", title = "FRIENDLY NPC", category = "NPCS", prefab = "Sandbox/NPCs/SandboxNpcFriendly", living = true, limit = 3 });
			list.Add(new Entry { id = "enemy", title = "HOSTILE NPC", category = "NPCS", prefab = "Sandbox/NPCs/SandboxNpcHostile", living = true, limit = 3 });
			return list;
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x060004A5, RVA 0x315AEAC)
			GrahamVRSandboxSpawner.Instance = this;
			if (entries == null || entries.Count == 0) {
				entries = GrahamVRSandboxSpawner.Defaults();
			}
			block = new MaterialPropertyBlock();
			if (GetComponent<GrahamVRSandboxVote>() != null) return;
			this.gameObject.AddComponent<GrahamVRSandboxVote>();
		}

		public void RefreshVote()
		{
			// Rebuilt from native code (token 0x060004A6, RVA 0x315B074)
			var instance = GrahamVRSandboxVote.Instance;
			if (voteButton == null) return;
			if (instance == null) return;
			var textMeshProUGUI = (TextMeshProUGUI)voteButton.Label;
			if ((object)textMeshProUGUI == null) {
				var text = instance.ButtonText();
				throw new NullReferenceException();
			}
			var text2 = instance.ButtonText();
			if (textMeshProUGUI.text != text2) {
				textMeshProUGUI.text = text2;
			}
			bool num;
			if (!PhotonNetwork.InRoom) {
				num = false;
			} else if (!instance.Active) {
				num = instance.CooldownLeft == 0;
			} else {
				num = true;
			}
			voteButton.Interactable = num;
			voteButton.Idle.b = 1f;
			var local = (!instance.Active ? 0.45f : 1f);
			var grahamVRPokeButton = voteButton;
			grahamVRPokeButton.Idle.r = 1f;
			grahamVRPokeButton.Idle.g = 1f;
			grahamVRPokeButton.Idle.a = local;
			float num2;
			if (!instance.Active) {
				num2 = 0;
			} else {
				num2 = (instance.Voted ? 0.2f : 0);
			}
			voteButton.FillIdle = new Color(1f, 1f, 1f, num2);
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060004A7, RVA 0x315B2F4)
			PhotonNetwork.AddCallbackTarget(this);
		}

		private IEnumerator Start()
		{
			// Rebuilt from native code (token 0x060004A8, RVA 0x315B34C)
			yield return new WaitForSeconds(1f);
			var gore = Resources.LoadAsync<GameObject>("Gore/GoreTubby");
			yield return gore;
			keepLoaded = gore.asset;
			foreach (var e in entries)
			{
				if (prefabs.ContainsKey(e.id)) continue;
				var load = Resources.LoadAsync<GameObject>(e.prefab);
				yield return load;
				prefabs[e.id] = load.asset as GameObject;
				yield return null;
			}
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x060004A9, RVA 0x315B3E0)
			PhotonNetwork.RemoveCallbackTarget(this);
			StopPlacing();
			if (menu == null) return;
			menu.SetActive(false);
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x060004AA, RVA 0x315B5F4)
			if (GrahamVRSandboxSpawner.Instance != this) return;
			GrahamVRSandboxSpawner.Instance = null;
		}

		private GameObject Prefab(Entry e)
		{
			// Rebuilt from native code (token 0x060004AB, RVA 0x315B720)
			GameObject gameObject = default;
			if (!prefabs.TryGetValue(e.id, out gameObject)) {
				var gameObject2 = UnityEngine.Resources.Load<GameObject>(e.prefab);
				gameObject = gameObject2;
				prefabs[e.id] = gameObject2;
			}
			return gameObject;
		}

		public bool Available(Entry e)
		{
			// Rebuilt from native code (token 0x060004AC, RVA 0x315B7EC)
			if (e == null) {
				return false;
			}
			return Prefab(e) != null;
		}

		public Entry Find(string id)
		{
			// Rebuilt from native code (token 0x060004AD, RVA 0x315B874)
			for (int local = 0; local < entries.Count; local++) {
				if (entries[local].id == id) {
					return entries[local];
				}
			}
			return null;
		}

		private List<GameObject> Mine(string id)
		{
			// Rebuilt from native code (token 0x060004AE, RVA 0x315B93C)
			List<GameObject> list = default;
			if (!mine.TryGetValue(id, out list)) {
				var dictionary = mine;
				var list2 = new List<GameObject>();
				list = list2;
				dictionary[id] = list2;
			}
			var list3 = list;
			list3.RemoveAll(g => (g == null));
			return list;
		}

		public static int AskedBy(PhotonView pv)
		{
			// Rebuilt from native code (token 0x060004B0, RVA 0x315BB74)
			var data = pv == null ? null : pv.InstantiationData;
			return IsSandbox(pv) && data.Length >= 3 && data[2] is int actor ? actor : -1;
		}

		private static string IdOf(PhotonView pv)
		{
			// Rebuilt from native code (token 0x060004B1, RVA 0x315BD34)
			var data = pv == null ? null : pv.InstantiationData;
			return IsSandbox(pv) && data.Length >= 2 ? data[1] as string : null;
		}

		private static int CountAsked(string id, int actor)
		{
			// Rebuilt from native code (token 0x060004B2, RVA 0x315BE10)
			var local = 0;
			foreach (var current in PhotonNetwork.PhotonViewCollection) {
				if (current == null) {
					continue;
				}
				if (GrahamVRSandboxSpawner.AskedBy(current) != actor) {
					continue;
				}
				local += ((GrahamVRSandboxSpawner.IdOf(current) == id) ? 1 : 0);
			}
			return local;
		}

		public int Count(string id)
		{
			// Rebuilt from native code (token 0x060004B3, RVA 0x315C044)
			int num;
			int num2 = 0;
			int num3 = 0;
			var num4 = Mine(id).Count;
			if (!PhotonNetwork.InRoom) {
				num = num4;
			} else {
				if (!(!(Time.unscaledTime - livingAt > 0.25f))) {
					livingAt = Time.unscaledTime;
					living.Clear();
					roomCount = 0;
					foreach (var current in PhotonNetwork.PhotonViewCollection) {
						if (current == null) {
							continue;
						}
						if (!GrahamVRSandboxSpawner.IsSandbox(current)) {
							continue;
						}
						roomCount = roomCount + 1;
						if (GrahamVRSandboxSpawner.AskedBy(current) != GrahamVRSandboxSpawner.Me) {
							continue;
						}
						var text = GrahamVRSandboxSpawner.IdOf(current);
						if (text == null) {
							continue;
						}
						living.TryGetValue(text, out num2);
						living[text] = num2 + 1;
					}
				}
				living.TryGetValue(id, out num3);
				num = num3 + num4;
			}
			return num;
		}

		public int RoomCount()
		{
			// Rebuilt from native code (token 0x060004B4, RVA 0x315C3E8)
			if (!PhotonNetwork.InRoom) {
				return TotalCount();
			}
			var num = Count("");
			return roomCount;
		}

		public int TotalCount()
		{
			// Rebuilt from native code (token 0x060004B5, RVA 0x315C478)
			var local = 0;
			foreach (var current in entries) {
				local = Count(current.id) + local;
			}
			return local;
		}

		private void FindHands()
		{
			// Rebuilt from native code (token 0x060004B6, RVA 0x315C5C0)
			if (leftHand != null && rightHand != null) return;
			if (Time.unscaledTime < nextHandSearch) return;
			nextHandSearch = Time.unscaledTime + 1f;
			foreach (var grab in FindObjectsByType<GrahamVRGrabPhysics>(FindObjectsSortMode.None))
			{
				if (grab.eh == easyInputs.EasyHand.LeftHand)
				{
					leftHand = grab.transform;
				}
				else
				{
					rightHand = grab.transform;
				}
			}
		}

		private static bool Key(Key key)
		{
			// Rebuilt from native code (token 0x060004B7, RVA 0x315C71C)
			if (Keyboard.current == null) {
				return false;
			}
			return Keyboard.current[key].isPressed;
		}

		private bool Aim(out Vector3 from, out Vector3 dir)
		{
			// Rebuilt from native code (token 0x060004B8, RVA 0x315C790)
			from = Vector3.zero;
			dir = Vector3.forward;
			var head = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			var flag = head == null;
			float x;
			float y;
			float z;
			float z_2;
			float x_2;
			float y_2;
			float num;
			float num2;
			float num3;
			float x_3;
			float y_3;
			float z_3;
			if (!flag) {
				if (rightHand != null) {
					var right = head.right;
					var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
					if (local < Mathf.Epsilon) {
						x = right.x;
						y = right.y;
						z = right.z;
					} else {
						x = right.x - Vector3.up.x * (right.z * Vector3.up.z + (right.x * Vector3.up.x + right.y * Vector3.up.y)) / local;
						y = right.y - Vector3.up.y * (right.z * Vector3.up.z + (right.x * Vector3.up.x + right.y * Vector3.up.y)) / local;
						z = right.z - Vector3.up.z * (right.z * Vector3.up.z + (right.x * Vector3.up.x + right.y * Vector3.up.y)) / local;
					}
					if (!(Mathf.Sqrt(z * z + (x * x + y * y)) > 1e-05f)) {
						z_2 = Vector3.zero.z;
						x_2 = Vector3.zero.x;
						y_2 = Vector3.zero.y;
					} else {
						z_2 = z / Mathf.Sqrt(z * z + (x * x + y * y));
						x_2 = x / Mathf.Sqrt(z * z + (x * x + y * y));
						y_2 = y / Mathf.Sqrt(z * z + (x * x + y * y));
					}
					var position = head.position;
					var position2 = rightHand.position;
					var local2 = x_2 * 0.16f + (position.x + Vector3.down.x * 0.22f);
					var local3 = y_2 * 0.16f + (position.y + Vector3.down.y * 0.22f);
					from.x = position2.x;
					from.y = position2.y;
					var local4 = position2.z - (z_2 * 0.16f + (position.z + Vector3.down.z * 0.22f));
					from.z = position2.z;
					dir = new Vector3(position2.x - local2, position2.y - local3, local4);
					if (!(local4 * local4 + ((position2.y - local3) * (position2.y - local3) + (position2.x - local2) * (position2.x - local2)) < 0.01f)) {
						num = position2.x - local2;
						num2 = local4;
						num3 = position2.y - local3;
					} else {
						var forward = head.forward;
						dir = forward;
						num = forward.x;
						num2 = forward.z;
						num3 = forward.y;
					}
					if (!(Mathf.Sqrt(num2 * num2 + (num * num + num3 * num3)) > 1e-05f)) {
						x_3 = Vector3.zero.x;
						y_3 = Vector3.zero.y;
						z_3 = Vector3.zero.z;
					} else {
						x_3 = dir.x / Mathf.Sqrt(num2 * num2 + (num * num + num3 * num3));
						y_3 = dir.y / Mathf.Sqrt(num2 * num2 + (num * num + num3 * num3));
						z_3 = dir.z / Mathf.Sqrt(num2 * num2 + (num * num + num3 * num3));
					}
				} else {
					var position3 = head.position;
					var local5 = position3.z + Vector3.down.z * 0.15f;
					from = new Vector3(position3.x + Vector3.down.x * 0.15f, position3.y + Vector3.down.y * 0.15f, local5);
					var forward2 = head.forward;
					x_3 = forward2.x;
					y_3 = forward2.y;
					z_3 = forward2.z;
				}
				dir = new Vector3(x_3, y_3, z_3);
			}
			return !flag;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060004B9, RVA 0x315CCB8)
			FindHands();
			if (!(!(Time.unscaledTime >= nextViewScan))) {
				nextViewScan = Time.unscaledTime + 1f;
				ScanViews();
			}
			bool num;
			if (GrahamVRPCInput.Button(UnityEngine.XR.XRNode.LeftHand, UnityEngine.XR.CommonUsages.primaryButton) || GrahamVRSandboxSpawner.Key(UnityEngine.InputSystem.Key.Tab)) {
				if (!menuWas) {
					ToggleMenu();
				}
				num = true;
			} else {
				num = false;
			}
			menuWas = num;
			bool flag;
			bool num2;
			if (GrahamVRPCInput.Trigger(UnityEngine.XR.XRNode.RightHand) > 0.6f || GrahamVRSandboxSpawner.Key(UnityEngine.InputSystem.Key.Enter)) {
				flag = !triggerWas;
				num2 = true;
			} else {
				flag = false;
				num2 = false;
			}
			triggerWas = num2;
			bool num3;
			bool num4;
			if (GrahamVRPCInput.Button(UnityEngine.XR.XRNode.RightHand, UnityEngine.XR.CommonUsages.secondaryButton) || GrahamVRSandboxSpawner.Key(UnityEngine.InputSystem.Key.Backspace)) {
				num3 = cancelWas;
				num4 = true;
			} else {
				num3 = true;
				num4 = false;
			}
			cancelWas = num4;
			if (!this.MenuOpen) {
				if (placing == null) {
					if (!destroying) return;
					if (num3) {
						DestroyUpdate(flag);
						return;
					}
				} else if (num3) {
					PlaceUpdate(flag);
					return;
				}
				StopPlacing();
				return;
			}
			MenuPointer(flag);
			var head = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			if (head != null) {
				var position = head.position;
				var position2 = menu.transform.position;
				if (!(!((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)) > 9f))) {
					menu.SetActive(false);
				}
			}
			if (!num3) {
				menu.SetActive(false);
			}
			ShowLine(false);
		}

		public void ToggleMenu()
		{
			// Rebuilt from native code (token 0x060004BA, RVA 0x315D9D4)
			if (!this.MenuOpen) {
				OpenMenu(); return;
			}
			menu.SetActive(false);
		}

		public void OpenMenu()
		{
			// Rebuilt from native code (token 0x060004BB, RVA 0x315E820)
			float z;
			float x;
			float y;
			float num;
			float num2;
			float num3;
			float z_2;
			float x_2;
			float y_2;
			var head = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			if (head != null) {
				StopPlacing();
				if (menu == null) {
					BuildMenu();
				}
				var forward = head.forward;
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
				if (!(x * x + y * y + z * z < 0.01f)) {
					num = z;
					num2 = x;
					num3 = y;
				} else {
					num = Vector3.forward.z;
					num2 = Vector3.forward.x;
					num3 = Vector3.forward.y;
				}
				if (!(Mathf.Sqrt(num * num + (num2 * num2 + num3 * num3)) > 1e-05f)) {
					z_2 = Vector3.zero.z;
					x_2 = Vector3.zero.x;
					y_2 = Vector3.zero.y;
				} else {
					z_2 = num / Mathf.Sqrt(num * num + (num2 * num2 + num3 * num3));
					x_2 = num2 / Mathf.Sqrt(num * num + (num2 * num2 + num3 * num3));
					y_2 = num3 / Mathf.Sqrt(num * num + (num2 * num2 + num3 * num3));
				}
				var position = head.position;
				menu.transform.position = new Vector3(position.x + x_2 * menuDistance + Vector3.down.x * 0.22f, position.y + y_2 * menuDistance + Vector3.down.y * 0.22f, position.z + z_2 * menuDistance + Vector3.down.z * 0.22f);
				var transform = menu.transform;
				var quaternion = Quaternion.LookRotation(new Vector3(x_2, y_2, z_2), Vector3.up);
				var quaternion2 = Quaternion.Euler(18f, 0f, 0f);
				transform.rotation = new Quaternion(quaternion.y * quaternion2.z + (quaternion.w * quaternion2.x + quaternion.x * quaternion2.w) - quaternion.z * quaternion2.y, quaternion.z * quaternion2.x + (quaternion.w * quaternion2.y + quaternion.y * quaternion2.w) - quaternion.x * quaternion2.z, quaternion.x * quaternion2.y + (quaternion.w * quaternion2.z + quaternion.z * quaternion2.w) - quaternion.y * quaternion2.x, quaternion.w * quaternion2.w - quaternion.x * quaternion2.x - quaternion.y * quaternion2.y - quaternion.z * quaternion2.z);
				menu.SetActive(true);
				Refresh();
				GrahamVRUISound.Play(menu.transform.position);
			}
		}

		private void MenuPointer(bool pressed)
		{
			// Rebuilt from native code (token 0x060004BC, RVA 0x315DA0C)
			GrahamVRPokeButton grahamVRPokeButton;
			Vector3 vector3 = default;
			Vector3 vector32 = default;
			if (!Aim(out vector32, out vector3)) {
				grahamVRPokeButton = null;
			} else if (!Physics.Raycast(vector32, vector3, out var raycastHit, 3f, 32, QueryTriggerInteraction.Collide)) {
				grahamVRPokeButton = null;
			} else {
				grahamVRPokeButton = raycastHit.collider.GetComponentInParent<GrahamVRPokeButton>();
			}
			hovered = grahamVRPokeButton;
			if (grahamVRPokeButton == null) return;
			grahamVRPokeButton.LaserHover();
			if (!pressed) return;
			grahamVRPokeButton.LaserPress();
		}

		private void BuildMenu()
		{
			// Rebuilt from native code (token 0x060004BD, RVA 0x315ECC8)
			TextMeshProUGUI textMeshProUGUI = default;
			menu = new GameObject("Sandbox Menu");
			menu.layer = 5;
			menu.AddComponent<Canvas>().renderMode = UnityEngine.RenderMode.WorldSpace;
			var rectTransform = (RectTransform)menu.transform;
			rectTransform.sizeDelta = new Vector2(640f, 522f);
			menu.transform.localScale = new Vector3(Vector3.one.x * 0.001f, Vector3.one.y * 0.001f, Vector3.one.z * 0.001f);
			var image = Box(rectTransform, "Back", Vector2.zero, new Vector2(640f, 522f), new Color(0, 0, 0, 0.97f));
			var image2 = Box(rectTransform, "Top", new Vector2(0, 259.5f), new Vector2(640f, 3f), new Color(1f, 1f, 1f, 1f));
			var image3 = Box(rectTransform, "Bottom", new Vector2(0, -259.5f), new Vector2(640f, 3f), new Color(1f, 1f, 1f, 1f));
			var image4 = Box(rectTransform, "Left", new Vector2(-318.5f, 0), new Vector2(3f, 522f), new Color(1f, 1f, 1f, 1f));
			var image5 = Box(rectTransform, "Right", new Vector2(318.5f, 0), new Vector2(3f, 522f), new Color(1f, 1f, 1f, 1f));
			var textMeshProUGUI2 = Label(rectTransform, "SANDBOX", new Vector2(-292f, 217f), new Vector2(300f, 44f), 34f, TextAlignmentOptions.Left, new Color(1f, 1f, 1f, 1f), FontStyles.Bold);
			var textMeshProUGUI3 = Label(rectTransform, "SPAWN MENU", new Vector2(92f, 217f), new Vector2(200f, 44f), 16f, TextAlignmentOptions.Right, new Color(1f, 1f, 1f, 0.55f), FontStyles.Normal);
			var image6 = Box(rectTransform, "Rule", new Vector2(0, 199f), new Vector2(584f, 2f), new Color(1f, 1f, 1f, 0.35f));
			var local2 = (584f - (float)(GrahamVRSandboxSpawner.CategoryOrder.Length - 1) * 8f) / (float)GrahamVRSandboxSpawner.CategoryOrder.Length;
			for (int local3 = 0; local3 < GrahamVRSandboxSpawner.CategoryOrder.Length; local3++) {
				string cat = GrahamVRSandboxSpawner.CategoryOrder[local3];
				var grahamVRPokeButton = Button(rectTransform, cat, new Vector2(local2 * 0.5f + -292f + (local2 + 8f) * (float)local3, 169f), new Vector2(local2, 40f), 10f);
				grahamVRPokeButton.OnPressed.AddListener(() => {
					this.category = cat;
					this.page = 0;
					this.Refresh();
				});
				tabButtons.Add(grahamVRPokeButton);
			}
			var typeArray = new System.Type[] { typeof(RectTransform) };
			var gameObject = new GameObject("Cards", typeArray) { layer = 5 };
			gameObject.transform.SetParent(rectTransform, false);
			cardRoot = gameObject.transform;
			for (int local4 = 0; local4 < 6; local4++) {
				CardUi card = default;
				var cardUi = new CardUi { button = Button(((RectTransform)cardRoot), "", new Vector2((float)((uint)local4 % 3U) * 198.66667f + -198.66666f, (float)((ulong)local4 / 3UL) * -108f + 85f), new Vector2(186.66667f, 96f), 15f) };
				cardUi.root = cardUi.button.gameObject;
				if ((object)cardUi.button.Label == null) {
					cardUi.title = null;
					textMeshProUGUI = null;
				} else {
					cardUi.title = (TextMeshProUGUI)cardUi.button.Label;
					textMeshProUGUI = (TextMeshProUGUI)((TextMeshProUGUI)cardUi.button.Label);
				}
				cardUi.title.rectTransform.anchoredPosition = new Vector2(0, 12f);
				var rectTransform2 = (RectTransform)cardUi.root.transform;
				cardUi.count = Label(rectTransform2, "0/0", new Vector2(0, -26f), new Vector2(170.66667f, 24f), 13f, TextAlignmentOptions.Center, new Color(1f, 1f, 1f, 0.6f), FontStyles.Normal);
				card = cardUi;
				cardUi.button.OnPressed.AddListener(() => {
					if (card.entry == null) return;
					this.Select(card.entry.id);
				});
				cards.Add(cardUi);
			}
			voteButton = Button(rectTransform, "", new Vector2(0, -221f), new Vector2(584f, 40f), 13f);
			var onPressed = voteButton.OnPressed;
			onPressed.AddListener(() => {
				if (GrahamVRSandboxVote.Instance == null) return;
				GrahamVRSandboxVote.Instance.Press();
			});
			RefreshVote();
			destroyButton = Button(rectTransform, "DESTROY", new Vector2(-237f, -165f), new Vector2(110f, 44f), 13f);
			destroyButton.OnPressed.AddListener(new UnityEngine.Events.UnityAction(StartDestroying));
			Button(rectTransform, "CLEAR MINE", new Vector2(-105f, -165f), new Vector2(130f, 44f), 13f).OnPressed.AddListener(() => {
				ClearMine();
				Refresh();
			});
			Button(rectTransform, "MORE", new Vector2(12f, -165f), new Vector2(80f, 44f), 13f).OnPressed.AddListener(() => {
				page = page + 1;
				Refresh();
			});
			pvpButton = Button(rectTransform, "PVP: ON", new Vector2(124f, -165f), new Vector2(120f, 44f), 13f);
			pvpButton.OnPressed.AddListener(() => {
				GrahamVRSandboxCombat.LocalPvp = !pvpOn;
				pvpOn = !pvpOn;
				Refresh();
			});
			Button(rectTransform, "CLOSE", new Vector2(247f, -165f), new Vector2(90f, 44f), 13f).OnPressed.AddListener(() => menu.SetActive(false));
			footerText = Label(rectTransform, "", new Vector2(-292f, -121f), new Vector2(584f, 22f), 12f, TextAlignmentOptions.Left, new Color(1f, 1f, 1f, 0.55f), FontStyles.Normal);
		}

		private Image Box(RectTransform parent, string name, Vector2 pos, Vector2 size, Color colour)
		{
			// Rebuilt from native code (token 0x060004BE, RVA 0x316062C)
			var typeArray = new System.Type[] { typeof(RectTransform) };
			var gameObject = new GameObject(name, typeArray) { layer = 5 };
			gameObject.transform.SetParent(parent, false);
			var rectTransform = (RectTransform)gameObject.transform;
			rectTransform.anchoredPosition = pos;
			rectTransform.sizeDelta = size;
			var image = gameObject.AddComponent<UnityEngine.UI.Image>();
			image.color = colour;
			image.raycastTarget = false;
			return image;
		}

		private TextMeshProUGUI Label(RectTransform parent, string text, Vector2 pos, Vector2 size, float fontSize, TextAlignmentOptions align, Color colour, FontStyles style)
		{
			// Rebuilt from native code (token 0x060004BF, RVA 0x3160884)
			var typeArray = new System.Type[1];
			var type = typeof(RectTransform);
			typeArray[0] = type;
			var gameObject = new GameObject("Text", typeArray) { layer = 5 };
			gameObject.transform.SetParent(parent, false);
			var rectTransform = (RectTransform)gameObject.transform;
			float x;
			float y;
			if (align != TextAlignmentOptions.Left) {
				x = Vector2.zero.x;
				y = Vector2.zero.y;
			} else {
				x = size.x * 0.5f;
				y = 0;
			}
			rectTransform.anchoredPosition = new Vector2(pos.x + x, pos.y + y);
			rectTransform.sizeDelta = size;
			var textMeshProUGUI = gameObject.AddComponent<TextMeshProUGUI>();
			if (font != null) {
				textMeshProUGUI.font = font;
			}
			textMeshProUGUI.text = text;
			textMeshProUGUI.fontSize = fontSize;
			textMeshProUGUI.alignment = align;
			textMeshProUGUI.color = colour;
			textMeshProUGUI.fontStyle = style;
			textMeshProUGUI.raycastTarget = false;
			textMeshProUGUI.enableWordWrapping = true;
			return textMeshProUGUI;
		}

		private GrahamVRPokeButton Button(RectTransform parent, string text, Vector2 pos, Vector2 size, float fontSize)
		{
			// Rebuilt from native code (token 0x060004C0, RVA 0x3160C0C)
			var border = Box(parent, "Button", pos, size, new Color(1f, 1f, 1f, 0.5f));
			var go = border.gameObject;
			Box((RectTransform)go.transform, "Inner", Vector2.zero, new Vector2(size.x - 4f, size.y - 4f), new Color(0f, 0f, 0f, 1f));
			var fill = Box((RectTransform)go.transform, "Fill", Vector2.zero, new Vector2(size.x - 4f, size.y - 4f), new Color(1f, 1f, 1f, 0f));
			var label = Label((RectTransform)go.transform, text, Vector2.zero, new Vector2(size.x - 12f, size.y - 8f), fontSize, TextAlignmentOptions.Center, new Color(1f, 1f, 1f, 1f), FontStyles.Bold);
			var box = go.AddComponent<BoxCollider>();
			box.size = new Vector3(size.x, size.y, 24f);
			box.isTrigger = true;
			var button = go.AddComponent<GrahamVRPokeButton>();
			button.Border = border;
			button.Fill = fill;
			button.Label = label;
			button.Idle = new Color(1f, 1f, 1f, 0.45f);
			button.FillIdle = new Color(1f, 1f, 1f, 0f);
			button.FillHover = new Color(1f, 1f, 1f, 0.14f);
			button.FillPress = new Color(1f, 1f, 1f, 0.5f);
			button.Hover = new Color(1f, 1f, 1f, 1f);
			button.Cooldown = 0.3f;
			button.LabelIdle = new Color(1f, 1f, 1f, 0.85f);
			button.LabelHover = new Color(1f, 1f, 1f, 1f);
			return button;
		}

		private void Refresh()
		{
			// Rebuilt from native code (token 0x060004C1, RVA 0x315FD00)
			string text = default;
			string text2 = default;
			int num = default;
			if (menu == null) return;
			for (int local = 0; local < tabButtons.Count; local++) {
				var flag = GrahamVRSandboxSpawner.CategoryOrder[local] == category;
				var grahamVRPokeButton = tabButtons[local];
				grahamVRPokeButton.Idle = new Color(1f, 1f, 1f, (flag ? 1f : 0.35f));
				var grahamVRPokeButton2 = tabButtons[local];
				grahamVRPokeButton2.LabelIdle = new Color(1f, 1f, 1f, (flag ? 1f : 0.6f));
				var grahamVRPokeButton3 = tabButtons[local];
				grahamVRPokeButton3.FillIdle = new Color(1f, 1f, 1f, (flag ? 0.16f : 0));
			}
			RefreshVote();
			if (pvpButton != null) {
				if (PhotonNetwork.InRoom) {
					pvpOn = GrahamVRSandboxCombat.LocalPvp;
				}
				if (!pvpOn) {
					text = "PVP: OFF";
				} else {
					text = "PVP: ON";
				}
				((TextMeshProUGUI)pvpButton.Label).text = text;
				var flag2 = pvpOn;
				var grahamVRPokeButton4 = pvpButton;
				grahamVRPokeButton4.Idle = new Color(1f, 1f, 1f, (!flag2 ? 1f : 0.45f));
				var flag3 = pvpOn;
				var grahamVRPokeButton5 = pvpButton;
				grahamVRPokeButton5.FillIdle = new Color(1f, 1f, 1f, (!flag3 ? 0.2f : 0));
			}
			var list = new List<Entry>();
			foreach (var current in entries) {
				if (current.category != category) {
					continue;
				}
				if (!Available(current)) {
					continue;
				}
				list.Add(current);
			}
			if (!(page < (Mathf.Ceil((float)list.Count / (float)cards.Count) != float.PositiveInfinity ? (Mathf.CeilToInt((float)list.Count / (float)cards.Count) > 1 ? Mathf.CeilToInt((float)list.Count / (float)cards.Count) : 1) : 1))) {
				page = 0;
			}
			for (int local2 = 0; local2 < cards.Count; local2++) {
				var cardUi = cards[local2];
				var local3 = local2 + page * cards.Count;
				var count = list.Count;
				cardUi.root.SetActive(local3 < count);
				if (local3 >= count) {
					cardUi.entry = null;
				} else {
					cardUi.entry = list[local3];
					var num2 = Count(cardUi.entry.id);
					cardUi.title.text = cardUi.entry.title;
					cardUi.count.text = num2.ToString() + "/" + cardUi.entry.limit.ToString();
					cardUi.button.Interactable = num2 < cardUi.entry.limit;
				}
			}
			var textMeshProUGUI = footerText;
			if (list.Count == 0) {
				text2 = "NOTHING HERE YET";
			} else {
				var array = new string[5];
				array[0] = "PLACED ";
				num = TotalCount();
				array[1] = num.ToString();
				array[2] = "/";
				array[3] = totalLimit.ToString();
				array[4] = "   TRIGGER: PLACE   STICK: TURN   B: CANCEL";
				text2 = string.Concat(array);
			}
			textMeshProUGUI.text = text2;
		}

		public void Select(string id)
		{
			// Rebuilt from native code (token 0x060004C2, RVA 0x3160FB4)
			var entry = Find(id);
			if (!Available(entry)) return;
			if (!(Count(entry.id) >= entry.limit)) {
				if (!(TotalCount() >= totalLimit)) {
					StopPlacing();
					placing = entry;
					yaw = 0f;
					if (menu != null) {
						menu.SetActive(false);
					}
					BuildGhost(Prefab(entry));
					triggerWas = true;
					return;
				}
			}
			message = "LIMIT REACHED";
			messageUntil = Time.unscaledTime + 1.5f;
			Refresh();
		}

		public void StartDestroying()
		{
			// Rebuilt from native code (token 0x060004C3, RVA 0x3161964)
			StopPlacing();
			destroying = true;
			if (menu != null) {
				menu.SetActive(false);
			}
			triggerWas = true;
		}

		public void StopPlacing()
		{
			// Rebuilt from native code (token 0x060004C4, RVA 0x315B4A0)
			placing = null;
			destroying = false;
			if (ghost != null) {
				UnityEngine.Object.Destroy(ghost);
			}
			ghost = null;
			var count = ghostRenderers.Count;
			ghostRenderers.Clear();
			if (!(count < 1)) {
			}
			ShowLine(false);
			if (hint == null) return;
			hint.gameObject.SetActive(false);
		}

		private void BuildGhost(GameObject prefab)
		{
			// Rebuilt from native code (token 0x060004C5, RVA 0x316114C)
			ghost = new GameObject("Sandbox Ghost");
			var toPrefab = prefab.transform.worldToLocalMatrix;
			ghostBounds = new Bounds(Vector3.zero, Vector3.zero);
			var any = false;
			foreach (var r in prefab.GetComponentsInChildren<Renderer>(false))
			{
				var filter = r.GetComponent<MeshFilter>();
				var skin = r as SkinnedMeshRenderer;
				var mesh = r is MeshRenderer && filter != null ? filter.sharedMesh : (skin != null ? skin.sharedMesh : null);
				if (mesh == null) continue;
				var m = toPrefab * r.transform.localToWorldMatrix;
				var part = new GameObject(r.name);
				part.transform.SetParent(ghost.transform, false);
				part.transform.localPosition = m.GetColumn(3);
				part.transform.localRotation = m.rotation;
				part.transform.localScale = m.lossyScale;
				part.AddComponent<MeshFilter>().sharedMesh = mesh;
				var mr = part.AddComponent<MeshRenderer>();
				var materials = new Material[mesh.subMeshCount];
				for (int i = 0; i < materials.Length; i++)
				{
					materials[i] = ghostMaterial;
				}
				mr.sharedMaterials = materials;
				mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
				mr.receiveShadows = false;
				ghostRenderers.Add(mr);
				var b = mesh.bounds;
				for (int c = 0; c < 8; c++)
				{
					var p = m.MultiplyPoint3x4(new Vector3(
						b.center.x + ((c & 1) == 0 ? -b.extents.x : b.extents.x),
						b.center.y + ((c & 2) == 0 ? -b.extents.y : b.extents.y),
						b.center.z + (c < 4 ? -b.extents.z : b.extents.z)));
					if (!any)
					{
						ghostBounds = new Bounds(p, Vector3.zero);
						any = true;
					}
					else
					{
						ghostBounds.Encapsulate(p);
					}
				}
			}
			if (any) return;
			ghostBounds = new Bounds(new Vector3(0f, 0.5f, 0f), Vector3.one);
		}

		private void ShowLine(bool on)
		{
			// Rebuilt from native code (token 0x060004C6, RVA 0x315DBA0)
			if (line == null)
			{
				if (!on) return;
				line = new GameObject("Sandbox Aim Line").AddComponent<LineRenderer>();
				line.sharedMaterial = lineMaterial;
				line.positionCount = 2;
				line.useWorldSpace = true;
				line.widthCurve = new AnimationCurve(new Keyframe[]
				{
					new Keyframe(0f, 0.006f),
					new Keyframe(1f, 0.02f)
				});
				line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
				line.receiveShadows = false;
				line.alignment = LineAlignment.View;
			}
			if (line.enabled == on) return;
			line.enabled = on;
		}

		private void Hint(Vector3 at, string text, Color colour)
		{
			// Rebuilt from native code (token 0x060004C7, RVA 0x31619FC)
			if (hint == null) {
				hint = new GameObject("Sandbox Hint").AddComponent<TextMeshPro>();
				if (font != null) {
					hint.font = font;
				}
				hint.fontSize = 1.6f;
				hint.alignment = TextAlignmentOptions.Center;
				hint.fontStyle = FontStyles.Bold;
				hint.enableWordWrapping = false;
				hint.rectTransform.sizeDelta = new Vector2(6f, 1f);
			}
			if (!hint.gameObject.activeSelf) {
				hint.gameObject.SetActive(true);
			}
			var head = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			hint.transform.position = at;
			if (head != null) {
				var position = head.position;
				var position2 = head.position;
				hint.transform.rotation = Quaternion.LookRotation(new Vector3(at.x - position2.x, at.y - position2.y, at.z - position2.z), Vector3.up);
				var local = Mathf.Sqrt((position.z - at.z) * (position.z - at.z) + ((position.x - at.x) * (position.x - at.x) + (position.y - at.y) * (position.y - at.y))) * 0.12f;
				hint.transform.localScale = new Vector3((local < 0.25f ? 0.25f : (local > 2.5f ? 2.5f : local)) * Vector3.one.x, (local < 0.25f ? 0.25f : (local > 2.5f ? 2.5f : local)) * Vector3.one.y, (local < 0.25f ? 0.25f : (local > 2.5f ? 2.5f : local)) * Vector3.one.z);
			}
			if (hint.text != text) {
				hint.text = text;
			}
			hint.color = colour;
		}

		private void Say(string text)
		{
			// Rebuilt from native code (token 0x060004C8, RVA 0x316111C)
			message = text;
			messageUntil = Time.unscaledTime + 1.5f;
		}

		private void Tint(Color c)
		{
			// Rebuilt from native code (token 0x060004C9, RVA 0x3161E84)
			block.SetColor("_Color", c);
			for (int local = 0; local < ghostRenderers.Count; local++) {
				ghostRenderers[local].SetPropertyBlock(block);
			}
			if (line == null) return;
			line.startColor = new Color(c.r, c.g, c.b, 0.25f);
			line.endColor = new Color(c.r, c.g, c.b, 0.9f);
		}

		private void PlaceUpdate(bool pressed)
		{
			// Rebuilt from native code (token 0x060004CA, RVA 0x315DE40)
			if (!Aim(out var from, out var dir)) return;
			var device = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(UnityEngine.XR.XRNode.RightHand);
			if (device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primary2DAxis, out var stick) && Mathf.Abs(stick.y) > 0.35f)
			{
				yaw += stick.y * 140f * Time.unscaledDeltaTime;
			}
			if (Key(UnityEngine.InputSystem.Key.LeftBracket))
			{
				yaw += Time.unscaledDeltaTime * -140f;
			}
			if (Key(UnityEngine.InputSystem.Key.RightBracket))
			{
				yaw += Time.unscaledDeltaTime * 140f;
			}
			var onSurface = Physics.Raycast(from, dir, out var hit, reach, AimMask, QueryTriggerInteraction.Ignore);
			var point = onSurface ? hit.point : from + dir * 6f;
			var ok = Valid(placing, onSurface, hit, point, from, out var pos, out var rot, out var why);
			ghost.transform.SetPositionAndRotation(pos, rot);
			ShowLine(true);
			line.SetPosition(0, from);
			line.SetPosition(1, point);
			Tint(new Color(1f, ok ? 1f : 0.15f, ok ? 1f : 0.1f, 0.3f));
			string text;
			if (Time.unscaledTime < messageUntil)
			{
				text = message;
			}
			else
			{
				text = ok ? placing.title + "  " + Count(placing.id).ToString() + "/" + placing.limit.ToString() : why;
			}
			Hint(pos + Vector3.up * (ghostBounds.max.y + 0.35f), text, new Color(1f, ok ? 1f : 0.35f, ok ? 1f : 0.3f, 1f));
			if (!pressed) return;
			if (!ok)
			{
				message = why;
				messageUntil = Time.unscaledTime + 1.5f;
				return;
			}
			Spawn(placing, pos, rot);
			GrahamVRUISound.Play(pos);
			if (placing.living)
			{
				message = "PLACED";
				messageUntil = Time.unscaledTime + 1.5f;
			}
			if (Count(placing.id) + (placing.living ? 1 : 0) >= placing.limit)
			{
				StopPlacing();
				return;
			}
			if (TotalCount() < totalLimit) return;
			StopPlacing();
		}

		private bool Valid(Entry e, bool onSurface, RaycastHit hit, Vector3 point, Vector3 from, out Vector3 pos, out Quaternion rot, out string why)
		{
			// Rebuilt from native code (token 0x060004CB, RVA 0x3162008)
			var head = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			var facing = head == null ? Vector3.forward : Vector3.ProjectOnPlane(point - head.position, Vector3.up);
			if (facing.sqrMagnitude < 0.001f)
			{
				facing = Vector3.forward;
			}
			rot = Quaternion.LookRotation(facing.normalized, Vector3.up) * Quaternion.Euler(0f, yaw, 0f);
			pos = point + Vector3.up * (e.lift - ghostBounds.min.y);
			why = "";
			if (!onSurface)
			{
				why = "AIM AT THE GROUND";
				return false;
			}
			if (hit.normal.y < 0.6f)
			{
				why = "TOO STEEP";
				return false;
			}
			if (Count(e.id) >= e.limit)
			{
				why = "LIMIT " + e.limit.ToString() + "/" + e.limit.ToString();
				return false;
			}
			if (TotalCount() >= totalLimit)
			{
				why = "TOO MANY THINGS PLACED";
				return false;
			}
			if (RoomCount() >= roomLimit)
			{
				why = "THE ROOM IS FULL OF THINGS";
				return false;
			}
			if (e.living && GrahamVRSandboxSafeZone.Inside(point))
			{
				why = "NOT IN THE SAFE ZONE";
				return false;
			}
			if (head != null && Vector3.ProjectOnPlane(point - head.position, Vector3.up).magnitude < Mathf.Max(1.2f, ghostBounds.extents.z + 0.6f))
			{
				why = "TOO CLOSE";
				return false;
			}
			var half = new Vector3(ghostBounds.extents.x * 0.92f, Mathf.Max(0.05f, ghostBounds.extents.y * 0.92f - 0.12f), ghostBounds.extents.z * 0.92f);
			if (Physics.CheckBox(pos + rot * ghostBounds.center + Vector3.up * 0.12f, half, rot, -4133, QueryTriggerInteraction.Ignore))
			{
				why = "NO ROOM HERE";
				return false;
			}
			return true;
		}

		public GameObject Spawn(Entry e, Vector3 pos, Quaternion rot)
		{
			// Rebuilt from native code (token 0x060004CC, RVA 0x3162800)
			var prefab = Prefab(e);
			if (prefab == null) return null;
			if (e.living && PhotonNetwork.InRoom && prefab.GetComponent<PhotonView>() != null)
			{
				livingAt = -1f;
				if (!PhotonNetwork.IsMasterClient)
				{
					PhotonNetwork.RaiseEvent(SandboxEvent, new object[] { KSpawn, e.id, pos, rot.eulerAngles.y }, new RaiseEventOptions { Receivers = ReceiverGroup.MasterClient }, SendOptions.SendReliable);
					return null;
				}
				return SpawnRoom(e, pos, rot, Me);
			}
			GameObject go;
			if (!PhotonNetwork.InRoom || prefab.GetComponent<PhotonView>() == null)
			{
				go = Instantiate(prefab, pos, rot);
			}
			else
			{
				go = PhotonNetwork.Instantiate(e.prefab, pos, rot, 0, new object[] { Tag, e.id });
			}
			Mine(e.id).Add(go);
			return go;
		}

		private GameObject SpawnRoom(Entry e, Vector3 pos, Quaternion rot, int askedBy)
		{
			// Rebuilt from native code (token 0x060004CD, RVA 0x3162E4C)
			var array = new object[3];
			var prefab = e.prefab;
			array[0] = "sbx";
			array[1] = e.id;
			array[2] = (object)askedBy;
			return PhotonNetwork.InstantiateRoomObject(prefab, pos, rot, (byte)0, array);
		}

		public GameObject PlaceAt(string id, Vector3 pos, float yawDegrees)
		{
			// Rebuilt from native code (token 0x060004CE, RVA 0x3163024)
			var entry = Find(id);
			if (!Available(entry)) {
				return null;
			}
			if (Count(id) >= entry.limit) {
				return null;
			}
			if (TotalCount() >= totalLimit) {
				return null;
			}
			if (RoomCount() >= roomLimit) {
				return null;
			}
			return Spawn(entry, pos, Quaternion.Euler(0f, yawDegrees, 0f));
		}

		private void ScanViews()
		{
			// Rebuilt from native code (token 0x060004CF, RVA 0x315D080)
			foreach (var pair in mine)
			{
				var list = pair.Value;
				for (int i = list.Count - 1; i >= 0; i--)
				{
					var go = list[i];
					if (go != null && go.transform.position.y < fallenY && go.GetComponent<PhotonView>() == null)
					{
						list.RemoveAt(i);
						Destroy(go);
					}
				}
			}
			if (!PhotonNetwork.InRoom)
			{
				seenViews.Clear();
				populatedRoom = null;
				return;
			}
			fallen.Clear();
			foreach (var pv in PhotonNetwork.PhotonViewCollection)
			{
				if (pv == null) continue;
				if (!IsSandbox(pv)) continue;
				if (pv.IsMine && pv.transform.position.y < fallenY)
				{
					fallen.Add(pv);
					continue;
				}
				if (seenViews.Contains(pv.ViewID)) continue;
				seenViews.Add(pv.ViewID);
				if (pv.OwnershipTransfer == OwnershipOption.Fixed)
				{
					pv.OwnershipTransfer = OwnershipOption.Takeover;
				}
				var body = pv.GetComponent<Rigidbody>();
				if (body != null && body.sleepThreshold < 0.02f)
				{
					body.sleepThreshold = 0.02f;
				}
			}
			foreach (var pv in fallen)
			{
				foreach (var pair in mine)
				{
					pair.Value.Remove(pv.gameObject);
				}
				NetDestroy(pv);
			}
			if (fallen.Count > 0)
			{
				livingAt = -1f;
			}
			Populate();
		}

		private void Populate()
		{
			// Rebuilt from native code (token 0x060004D0, RVA 0x3163234)
			var currentRoom = PhotonNetwork.CurrentRoom;
			if (currentRoom == null) return;
			if (currentRoom.Name != populatedRoom) {
				populatedRoom = currentRoom.Name;
				populated = false;
				population = 1;
				inRoomSince = Time.unscaledTime;
			}
			if (populated) return;
			if (!PhotonNetwork.IsMasterClient) return;
			if (GrahamVRSandboxSpawner.Populations(currentRoom) >= population) {
				populated = true;
				return;
			}
			if (Time.unscaledTime - inRoomSince < 2f) return;
			populated = true;
			var hashtable = new ExitGames.Client.Photon.Hashtable();
			hashtable["sbxInit"] = (object)population;
			PhotonNetwork.CurrentRoom.SetCustomProperties(hashtable, null, null);
			var instance = GrahamVRSandboxCombat.Instance;
			float z;
			float x;
			float y;
			if (instance == null) {
				var position = this.transform.position;
				z = position.z;
				x = position.x;
				y = position.y;
			} else {
				z = instance.respawnPoint.z;
				x = instance.respawnPoint.x;
				y = instance.respawnPoint.y;
			}
			var entry = Find("friend");
			Vector3 vector32 = default;
			if (!(startNpcs < 1 || entry == null)) {
				var local = 0;
				while (Available(entry)) {
					if (GrahamVRSandboxSpawner.Spot(new Vector3(x, y, z), 20f, 34f, out vector32)) {
						var z_2 = vector32.z;
						var x_2 = vector32.x;
						var y_2 = vector32.y;
						var quaternion = Quaternion.Euler(0f, UnityEngine.Random.Range(0, 360f), 0f);
						SpawnRoom(entry, new Vector3(x_2, y_2, z_2), quaternion, 0);
					}
					if (local + 1 < startNpcs) {
						local++;
						continue;
					}
					break;
				}
			}
			Vector3 vector3 = default;
			if (!(!(UnityEngine.Random.value < startMonsterChance))) {
				var array = new string[] { "tank", "po", "twitcher" };
				var entry2 = Find(array[(int)UnityEngine.Random.Range(0, array.Length)]);
				if (entry2 != null) {
					if (Available(entry2)) {
						if (GrahamVRSandboxSpawner.Spot(new Vector3(x, y, z), 70f, 110f, out vector3)) {
							var z_3 = vector3.z;
							var x_3 = vector3.x;
							var y_3 = vector3.y;
							var quaternion2 = Quaternion.Euler(0f, UnityEngine.Random.Range(0, 360f), 0f);
							SpawnRoom(entry2, new Vector3(x_3, y_3, z_3), quaternion2, 0);
						}
					}
				}
			}
			livingAt = -1f;
		}

		private static int Populations(Room room)
		{
			// Rebuilt from native code (token 0x060004D1, RVA 0x31637B4)
			return room != null && room.CustomProperties.TryGetValue(PopulatedKey, out var value) && value is int number ? number : 0;
		}

		public int NextPopulation()
		{
			// Rebuilt from native code (token 0x060004D2, RVA 0x31639F8)
			return System.Math.Max(population, GrahamVRSandboxSpawner.Populations(PhotonNetwork.CurrentRoom)) + 1;
		}

		public void ResetRoom(int number)
		{
			// Rebuilt from native code (token 0x060004D3, RVA 0x3163A94)
			StopPlacing();
			populated = false;
			population = System.Math.Max(population, number);
			inRoomSince = Time.unscaledTime;
			if (clearing != null) {
				StopCoroutine(clearing);
			}
			clearing = StartCoroutine(ClearRoom());
			if (GrahamVRSandboxCombat.Instance == null) return;
			GrahamVRSandboxCombat.Instance.ClearGore();
		}

		private static bool Spawned(PhotonView pv)
		{
			// Rebuilt from native code (token 0x060004D4, RVA 0x3163C90)
			if (pv == null || pv.ViewID == 0 || pv.sceneViewId != 0 || pv.InstantiationId < 1) {
				return false;
			}
			return pv.GetComponentInParent<GrahamVRNetworkPlayer>() == null;
		}

		private IEnumerator ClearRoom()
		{
			// Rebuilt from native code (token 0x060004D5, RVA 0x3163C24)
			var ids = new HashSet<int>();
			foreach (var pv in PhotonNetwork.PhotonViewCollection)
			{
				if (Spawned(pv))
				{
					ids.Add(pv.ViewID);
				}
			}
			foreach (var pair in mine)
			{
				foreach (var go in pair.Value)
				{
					if (go == null) continue;
					if (go.GetComponent<PhotonView>() != null) continue;
					Destroy(go);
				}
			}
			var wait = new WaitForSeconds(0.5f);
			for (int pass = 0; pass <= 13; pass++)
			{
				if (pass >= 4 && ids.Count < 1) break;
				if (!PhotonNetwork.InRoom) break;
				var hands = FindObjectsByType<GrahamVRGrabPhysics>(FindObjectsSortMode.None);
				foreach (var id in new List<int>(ids))
				{
					var pv = PhotonView.Find(id);
					if (pv == null)
					{
						ids.Remove(id);
						continue;
					}
					if (!pv.IsMine) continue;
					var kill = pv.GetComponent<GrahamVR.Bots.GrahamVRKill>();
					if (kill != null && kill.Playing) continue;
					foreach (var hand in hands)
					{
						if (hand != null && hand.isGrabbing && hand.fixedJoint != null && hand.fixedJoint.connectedBody != null && hand.fixedJoint.connectedBody.transform.IsChildOf(pv.transform))
						{
							hand.ForceRelease();
						}
					}
					ids.Remove(id);
					NetDestroy(pv);
				}
				livingAt = -1f;
				yield return wait;
			}
			clearing = null;
			livingAt = -1f;
			if (GrahamVRSandboxCombat.Instance != null)
			{
				GrahamVRSandboxCombat.Instance.ClearGore();
			}
			if (MenuOpen)
			{
				Refresh();
			}
		}

		private static bool Spot(Vector3 centre, float near, float far, out Vector3 at)
		{
			// Rebuilt from native code (token 0x060004D6, RVA 0x3163860)
			float x;
			float z;
			float y;
			bool flag;
			float num;
			var local = 0;
			var local2 = true;
			while (true) {
				var num2 = UnityEngine.Random.Range(0, 6.2831855f);
				var num3 = UnityEngine.Random.Range(near, far);
				var sinResult = Mathf.Sin(num2);
				num = Mathf.Cos(num2);
				if (UnityEngine.AI.NavMesh.SamplePosition(new Vector3(centre.x + num * num3, centre.y + num3 * 0, centre.z + sinResult * num3), out var navMeshHit, 6f, -1)) {
					if (!GrahamVRSandboxSafeZone.Inside(new Vector3(navMeshHit.position.x, navMeshHit.position.y, navMeshHit.position.z))) {
						x = navMeshHit.position.x;
						z = navMeshHit.position.z;
						y = navMeshHit.position.y;
						flag = local2;
						break;
					}
				}
				if (local + 1 != 24) {
					local2 = (ulong)local < (ulong)23;
					local++;
					continue;
				}
				x = centre.x;
				z = centre.z;
				y = centre.y;
				flag = (ulong)local < (ulong)23;
				break;
			}
			at = new Vector3(x, y, z);
			return flag;
		}

		public static bool IsSandbox(PhotonView pv)
		{
			// Rebuilt from native code (token 0x060004D7, RVA 0x315BC58)
			if (pv == null || pv.InstantiationData == null || pv.InstantiationData.Length == 0) return false;
			return Tag.Equals(pv.InstantiationData[0] as string);
		}

		private void DestroyUpdate(bool pressed)
		{
			// Rebuilt from native code (token 0x060004D8, RVA 0x315E4B0)
			Vector3 vector3 = default;
			Vector3 vector32 = default;
			if (!Aim(out vector32, out vector3)) return;
			var x = vector32.x;
			var y = vector32.y;
			var x_2 = vector3.x;
			var y_2 = vector3.y;
			var z = vector32.z;
			var z_2 = vector3.z;
			float num;
			float num2;
			float num3;
			GameObject gameObject;
			if (!Physics.Raycast(new Vector3(x, y, z), new Vector3(x_2, y_2, z_2), out var raycastHit, reach, -101, QueryTriggerInteraction.Ignore)) {
				num = y + y_2 * 6f;
				num2 = x + x_2 * 6f;
				num3 = z + z_2 * 6f;
				gameObject = null;
			} else {
				var point = raycastHit.point;
				var gameObject2 = OwnedRoot(raycastHit.collider);
				num = point.y;
				num2 = point.x;
				num3 = point.z;
				gameObject = gameObject2;
			}
			ShowLine(true);
			line.SetPosition(0, new Vector3(x, y, z));
			line.SetPosition(1, new Vector3(num2, num, num3));
			var flag = gameObject != null;
			line.startColor = new Color(1f, (flag ? 0.15f : 1f), (flag ? 0.1f : 1f), 0.25f);
			line.endColor = new Color(1f, (flag ? 0.15f : 1f), (flag ? 0.1f : 1f), (flag ? 1f : 0.6f));
			var local = num2 + Vector3.up.x * 0.4f;
			var local2 = num + Vector3.up.y * 0.4f;
			var local3 = num3 + Vector3.up.z * 0.4f;
			var flag2 = gameObject != null;
			Hint(new Vector3(local, local2, local3), (flag2 ? "TRIGGER TO DESTROY" : "DESTROY: AIM AT YOUR THING   B CANCEL"), new Color(1f, (flag ? 0.15f : 1f), (flag ? 0.1f : 1f), (flag ? 1f : 0.6f)));
			if (!pressed) return;
			if (gameObject == null) return;
			Remove(gameObject);
			GrahamVRUISound.Play(new Vector3(num2, num, num3));
		}

		private GameObject OwnedRoot(Collider col)
		{
			// Rebuilt from native code (token 0x060004D9, RVA 0x3163D94)
			var pv = col.GetComponentInParent<PhotonView>();
			if (pv != null && AskedBy(pv) == Me) return pv.gameObject;
			foreach (var pair in mine)
			{
				foreach (var go in pair.Value)
				{
					if (go == null) continue;
					if (col.transform.IsChildOf(go.transform)) return go;
				}
			}
			return null;
		}

		public void ClearMine()
		{
			// Rebuilt from native code (token 0x060004DA, RVA 0x3164578)
			NonAllocDictionary<int, PhotonView>.ValueIterator photonViewCollection = default;
			foreach (var current2 in mine) {
				var gameObjectArray = current2.Value.ToArray();
				if (gameObjectArray.Length < 1) {
					continue;
				}
				var local = 0;
				var num = gameObjectArray.Length & 0xFFFFFFFF;
				while (true) {
					var gameObject = gameObjectArray[local];
					if (gameObject != null) {
						Remove(gameObject);
					}
					if (local + 1 < (int)gameObjectArray.Length) {
						local++;
						num = gameObjectArray.Length;
						continue;
					}
					break;
				}
			}
			if (!PhotonNetwork.InRoom) return;
			var list = new List<GameObject>();
			photonViewCollection = PhotonNetwork.PhotonViewCollection;
			foreach (var current in photonViewCollection) {
				if (current == null) {
					continue;
				}
				if (GrahamVRSandboxSpawner.AskedBy(current) != GrahamVRSandboxSpawner.Me) {
					continue;
				}
				list.Add(current.gameObject);
			}
			foreach (var current3 in list) {
				Remove(current3);
			}
			livingAt = -1f;
		}

		public void Remove(GameObject go)
		{
			// Rebuilt from native code (token 0x060004DB, RVA 0x3164180)
			if (go == null) return;
			foreach (var current in mine) {
				current.Value.Remove(go);
			}
			var photonView = go.GetComponent<PhotonView>();
			if (photonView == null) {
			} else if (!PhotonNetwork.InRoom || photonView.ViewID == 0) {
			} else {
				if (!photonView.IsMine) {
					var array = new object[2];
					var obj = (object)(byte)0;
					array[0] = obj;
					var obj2 = (object)photonView.ViewID;
					array[1] = obj2;
					PhotonNetwork.RaiseEvent((byte)0xBF, array, new RaiseEventOptions { Receivers = ReceiverGroup.Others }, SendOptions.SendReliable);
					return;
				}
				GrahamVRSandboxSpawner.NetDestroy(photonView);
				return;
			}
			UnityEngine.Object.Destroy(go);
		}

		private static void NetDestroy(PhotonView pv)
		{
			// Rebuilt from native code (token 0x060004DC, RVA 0x3163128)
			var grahamVRForklift = pv.GetComponent<GrahamVRForklift>();
			if (!(grahamVRForklift == null || !grahamVRForklift.LocalDriving)) {
				GrahamVRForklift.ForceLocalExit();
			}
			Destroy(pv.gameObject);
		}

		public void OnPlayerLeftRoom(Player other)
		{
			// Rebuilt from native code (token 0x060004DD, RVA 0x3164B08)
			if (!PhotonNetwork.IsMasterClient) return;
			var list = new List<PhotonView>();
			foreach (var current in PhotonNetwork.PhotonViewCollection) {
				if (current == null) {
					continue;
				}
				if (GrahamVRSandboxSpawner.AskedBy(current) != other.ActorNumber) {
					continue;
				}
				list.Add(current);
			}
			foreach (var current2 in list) {
				PhotonNetwork.Destroy(current2.gameObject);
			}
		}

		public void OnPlayerEnteredRoom(Player newPlayer)
		{
			// Rebuilt from native code (token 0x060004DE, RVA 0x3164F04)

		}

		public void OnRoomPropertiesUpdate(ExitGames.Client.Photon.Hashtable changed)
		{
			// Rebuilt from native code (token 0x060004DF, RVA 0x3164F08)

		}

		public void OnPlayerPropertiesUpdate(Player target, ExitGames.Client.Photon.Hashtable changed)
		{
			// Rebuilt from native code (token 0x060004E0, RVA 0x3164F0C)

		}

		public void OnMasterClientSwitched(Player newMaster)
		{
			// Rebuilt from native code (token 0x060004E1, RVA 0x3164F10)

		}

		public void OnEvent(EventData e)
		{
			// Rebuilt from native code (token 0x060004E2, RVA 0x3164F14)
			if (e.Code != SandboxEvent) return;
			if (!(e.CustomData is object[] d) || d.Length < 2) return;
			if (!(d[0] is byte kind)) return;
			if (kind == KDestroy && d[1] is int viewId)
			{
				var pv = PhotonView.Find(viewId);
				if (pv == null) return;
				if (!pv.IsMine) return;
				if (!IsSandbox(pv)) return;
				if (AskedBy(pv) != e.Sender)
				{
					if (AskedBy(pv) >= 0) return;
					if (pv.CreatorActorNr != e.Sender) return;
				}
				NetDestroy(pv);
				return;
			}
			if (kind != KSpawn) return;
			if (d.Length < 4) return;
			if (!PhotonNetwork.IsMasterClient) return;
			if (!(d[1] is string id) || !(d[2] is Vector3 pos) || !(d[3] is float yawDegrees)) return;
			var entry = Find(id);
			if (entry == null) return;
			if (!entry.living) return;
			if (!Available(entry)) return;
			if (CountAsked(entry.id, e.Sender) >= entry.limit) return;
			if (GrahamVRSandboxSafeZone.Inside(pos)) return;
			if (RoomCount() >= roomLimit) return;
			SpawnRoom(entry, pos, Quaternion.Euler(0f, yawDegrees, 0f), e.Sender);
		}

		public GrahamVRSandboxSpawner()
		{
			// Rebuilt from native code (token 0x060004E3, RVA 0x31653A8)
			entries = new List<Entry>();
			startNpcs = 2;
			totalLimit = 24; roomLimit = 120;
			startMonsterChance = 0.35f; fallenY = -30f; reach = 30f; menuDistance = 0.55f;
			mine = new Dictionary<string, List<GameObject>>();
			prefabs = new Dictionary<string, GameObject>();
			seenViews = new HashSet<int>();
			tabButtons = new List<GrahamVRPokeButton>();
			cards = new List<CardUi>();
			pvpOn = true;
			category = "VEHICLES";
			ghostRenderers = new List<Renderer>();
			living = new Dictionary<string, int>();
			livingAt = -1f;
			fallen = new List<PhotonView>();
			population = 1;
		}

		static GrahamVRSandboxSpawner()
		{
			// Rebuilt from native code (token 0x060004E4, RVA 0x3165700)
			GrahamVRSandboxSpawner.CategoryOrder = new string[] { "VEHICLES", "WEAPONS", "MELEE", "ITEMS", "PROPS", "MONSTERS", "NPCS" };
		}
	}
}
