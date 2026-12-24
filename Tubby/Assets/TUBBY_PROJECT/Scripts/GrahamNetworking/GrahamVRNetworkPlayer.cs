using System;
using System.Collections;
using System.Collections.Generic;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using Photon.Voice.PUN;
using Photon.Voice.Unity;
using RootMotion.FinalIK;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;

namespace GrahamVR.Networking
{
	public class GrahamVRNetworkPlayer : MonoBehaviourPunCallbacks
	{
		[Serializable]
		public class CosmeticSlot
		{
			public string SlotName;

			public Transform Object;
		}

		[Serializable]
		public class CharacterBody
		{
			public string Id;

			public GameObject[] Objects;

			public CharacterBody()
			{
				// Rebuilt from native code (token 0x06000A01, RVA 0x2FB6878)
				Objects = new GameObject[0];
			}
		}

		[Serializable]
		public class MaterialTarget
		{
			public Renderer Renderer;

			public int MaterialIndex;
		}

		[Header("Tracking")]
		public Transform Head;

		public Transform Body;

		public Transform LeftHand;

		public Transform RightHand;

		[Header("Appearance")]
		public List<SkinnedMeshRenderer> ColourObjects;

		public TextMeshPro NameText;

		public GrahamVRPlayerName NameTag;

		public bool HideLocalPlayer;

		[Header("Cosmetics")]
		public List<CosmeticSlot> CosmeticSlots;

		[Header("Skins")]
		public List<MaterialTarget> SkinTargets;

		public List<Material> Skins;

		[Header("Eyes")]
		public List<MaterialTarget> EyeTargets;

		public List<Material> Eyes;

		[Header("Away screen (player is in the Meta menu / idle)")]
		public GameObject AwayScreen;

		public TMP_Text AwayText;

		[Header("Optimization")]
		public LODGroup PlayerLOD;

		public Action<int> OnLODChange;

		[Header("Characters (player models)")]
		public List<CharacterBody> Characters;

		private static readonly int BaseColorId;

		private static readonly int ColorId;

		private static readonly int ColorMapId;

		private MaterialPropertyBlock block;

		private MaterialPropertyBlock clearBlock;

		private readonly Dictionary<(Renderer, int), Material> originalMaterials;

		private bool hiddenAsLocal;

		private Coroutine rainbowRoutine;

		private Renderer[] poolRenderers;

		private bool[] poolRendererOn;

		private AudioSource voiceSource;

		private AudioMixerGroup voiceGroup;

		private bool started;

		private static Recorder addedRecorder;

		public static bool CullUnseenBodies;

		private const float AlwaysPosedWithin = 6f;

		private const float SeenMargin = 2.5f;

		private const float UnseenFor = 0.5f;

		private static readonly List<Plane[]> frustums;

		private static Camera[] cameras;

		private static int frustumFrame;

		private static int frustumCount;

		private readonly List<VRIK> sleepingIk;

		private float lastSeen;

		private float nextNetRefresh;

		public bool canTrack { get; set; }

		private void Awake()
		{
			// Rebuilt from native code (token 0x060009DF, RVA 0x2FB1E2C)
			block = new MaterialPropertyBlock();
			clearBlock = new MaterialPropertyBlock();
			if (ColourObjects == null || ColourObjects.Count == 0) {
				ColourObjects = FindColourRenderers();
			}
			poolRenderers = GetComponentsInChildren<Renderer>(true);
			poolRendererOn = new bool[poolRenderers.Length];
			var local = 0;
			var rendererArray = poolRenderers;
			while (local < rendererArray.Length) {
				var rendererArray2 = poolRenderers;
				poolRendererOn[local] = rendererArray[local].enabled;
				local++;
				rendererArray = rendererArray2;
			}
			var speaker = GetComponentInChildren<Speaker>(true);
			AudioSource audioSource;
			if (speaker == null) {
				audioSource = null;
			} else {
				audioSource = speaker.GetComponent<AudioSource>();
			}
			voiceSource = audioSource;
			if (voiceSource != null) {
				voiceGroup = voiceSource.outputAudioMixerGroup;
			}
			GrahamVRVoiceRange.Apply(voiceSource);
			if (GetComponent<GrahamVRNetworkFingers>() == null) {
				this.gameObject.AddComponent<GrahamVRNetworkFingers>();
			}
			if (GetComponent<GrahamVRNetworkSounds>() == null) {
				this.gameObject.AddComponent<GrahamVRNetworkSounds>();
			}
			if (GetComponentInChildren<GrahamVRLODBlendShapes>(true) != null) return;
			var lodGroup = GetComponentInChildren<LODGroup>(true);
			Component component;
			if (lodGroup == null) {
				component = this;
			} else {
				component = lodGroup;
			}
			component.gameObject.AddComponent<GrahamVRLODBlendShapes>();
		}

		public override void OnEnable()
		{
			// Rebuilt from native code (token 0x060009E0, RVA 0x2FB24E8)
			base.OnEnable();
			canTrack = true;
			lastSeen = Time.unscaledTime;
			var manager = GrahamVRNetworkManager.Manager;
			if (manager != null) {
				if (!manager.Players.Contains(this)) {
					manager.Players.Add(this);
				}
			}
			if (!this.photonView.IsMine) {
				SetBodyVisible(true);
				if (PlayerLOD != null) {
					InvokeRepeating("CheckLOD", 1f, 1f);
				}
			} else {
				if (manager != null) {
					manager.LocalPlayer = this;
				}
				if (HideLocalPlayer) {
					SetBodyVisible(false);
				}
			}
			StartCoroutine(WaitForOwnerAndRefresh());
			if (!started) return;
			Recycled();
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x060009E1, RVA 0x2FB2BF4)
			started = true;
		}

		private void Recycled()
		{
			// Rebuilt from native code (token 0x060009E2, RVA 0x2FB29B0)
			for (int local = 0; local < (int)poolRenderers.Length; local++) {
				var renderer = poolRenderers[local];
				if (!(renderer == null)) {
					renderer.forceRenderingOff = false;
					if (!(renderer.enabled == poolRendererOn[local])) {
						renderer.enabled = poolRendererOn[local];
					}
				}
			}
			var grahamVRLODBlendShapes = GetComponentInChildren<GrahamVRLODBlendShapes>(true);
			if (grahamVRLODBlendShapes != null) {
				grahamVRLODBlendShapes.Recheck();
			}
			var componentsInChildren = GetComponentsInChildren<Canvas>(true);
			for (int local2 = 0; local2 < componentsInChildren.Length; local2++) {
				componentsInChildren[local2].enabled = true;
			}
			if (voiceSource != null) {
				voiceSource.mute = false;
				voiceSource.outputAudioMixerGroup = voiceGroup;
			}
			StartCoroutine(RelinkVoice());
		}

		private IEnumerator RelinkVoice()
		{
			// Rebuilt from native code (token 0x060009E3, RVA 0x2FB2C00; MoveNext 0x2FB6B04)
			while (photonView == null || photonView.ViewID == 0) {
				yield return null;
			}
			PhotonVoiceView voiceView = GetComponent<PhotonVoiceView>();
			PunVoiceClient client = FindAnyObjectByType<PunVoiceClient>();
			if (voiceView == null || client == null) yield break;
			int id = photonView.ViewID;
			if (photonView.IsMine) {
				Recorder recorder = voiceView.RecorderInUse != null ? voiceView.RecorderInUse : client.PrimaryRecorder;
				if (recorder == null) yield break;
				if (!(recorder.UserData is int current) || current != id) {
					recorder.UserData = id;
				}
				if (voiceView.RecorderInUse == null && recorder != addedRecorder) {
					addedRecorder = recorder;
					client.AddRecorder(recorder);
				}
				yield break;
			}
			Speaker speaker = voiceView.SpeakerInUse;
			for (int i = 0; i < 20; i++) {
				if (speaker == null || !isActiveAndEnabled || photonView.ViewID != id) yield break;
				if (speaker.IsLinked && speaker.RemoteVoice != null && id.Equals(speaker.RemoteVoice.VoiceInfo.UserData)) yield break;
				if (!speaker.IsLinked && client.AddSpeaker(speaker, id)) yield break;
				yield return new WaitForSeconds(0.5f);
			}
		}

		public override void OnDisable()
		{
			// Rebuilt from native code (token 0x060009E4, RVA 0x2FB2C94)
			base.OnDisable();
			WakeBody();
			CancelInvoke();
			rainbowRoutine = null;
			this.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
			var manager = GrahamVRNetworkManager.Manager;
			if (manager == null) return;
			manager.Players.Remove(this);
			if (manager.LocalPlayer != this) return;
			manager.LocalPlayer = null;
		}

		private IEnumerator WaitForOwnerAndRefresh()
		{
			// Rebuilt from native code (token 0x060009E5, RVA 0x2FB2944)
			while (photonView == null || photonView.Owner == null) {
				yield return new WaitForSeconds(0.1f);
			}
			RefreshPlayerValuesLocal();
		}

		private static void ReadFrustums()
		{
			// Rebuilt from native code (token 0x060009E6, RVA 0x2FB30C8)
			GrahamVRNetworkPlayer.frustumFrame = Time.frameCount;
			if (!(Camera.allCamerasCount <= GrahamVRNetworkPlayer.cameras.Length)) {
				GrahamVRNetworkPlayer.cameras = new Camera[Camera.allCamerasCount + 4];
			}
			var allCameras = Camera.GetAllCameras(GrahamVRNetworkPlayer.cameras);
			GrahamVRNetworkPlayer.frustumCount = 0;
			for (int local = 0; local < allCameras; local++) {
				if (!(GrahamVRNetworkPlayer.cameras[local] == null)) {
					if (!(GrahamVRNetworkPlayer.frustums.Count > GrahamVRNetworkPlayer.frustumCount)) {
						var planeArray = new UnityEngine.Plane[6];
						GrahamVRNetworkPlayer.frustums.Add(planeArray);
					}
					var frustumCount2 = GrahamVRNetworkPlayer.frustumCount;
					GrahamVRNetworkPlayer.frustumCount = GrahamVRNetworkPlayer.frustumCount + 1;
					GeometryUtility.CalculateFrustumPlanes(GrahamVRNetworkPlayer.cameras[local], GrahamVRNetworkPlayer.frustums[frustumCount2]);
				}
			}
		}

		private bool CanBeSeen()
		{
			// Rebuilt from native code (token 0x060009E7, RVA 0x2FB33E4)
			bool num;
			bool num2;
			Bounds bounds = default;
			var manager = GrahamVRNetworkManager.Manager;
			var position = Head.position;
			var lossyScale = this.transform.lossyScale;
			if (!(manager == null)) {
				if (!(manager.Head == null)) {
					var position2 = manager.Head.position;
					if (!((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y)) < (lossyScale.y < 1f ? 1f : lossyScale.y) * ((lossyScale.y < 1f ? 1f : lossyScale.y) * 36f))) {
						if (GrahamVRNetworkPlayer.frustumFrame == Time.frameCount) {
						} else {
							GrahamVRNetworkPlayer.ReadFrustums();
						}
						var local = position.z + (lossyScale.y < 1f ? 1f : lossyScale.y) * 0.6f * Vector3.down.z;
						var local2 = position.x + Vector3.down.x * ((lossyScale.y < 1f ? 1f : lossyScale.y) * 0.6f);
						var local3 = position.y + Vector3.down.y * ((lossyScale.y < 1f ? 1f : lossyScale.y) * 0.6f);
						var local4 = Vector3.one.x * ((lossyScale.y < 1f ? 1f : lossyScale.y) * 5f) * 0.5f;
						var local5 = Vector3.one.y * ((lossyScale.y < 1f ? 1f : lossyScale.y) * 5f) * 0.5f;
						var local6 = (lossyScale.y < 1f ? 1f : lossyScale.y) * 5f * Vector3.one.z * 0.5f;
						var local7 = 0;
						while (true) {
							num2 = local7 < GrahamVRNetworkPlayer.frustumCount;
							if (local7 >= GrahamVRNetworkPlayer.frustumCount) {
								num = num2;
								return num;
							}
							bounds.center = new Vector3(local2, local3, local);
							bounds.extents = new Vector3(local4, local5, local6);
							if (!GeometryUtility.TestPlanesAABB(GrahamVRNetworkPlayer.frustums[local7], bounds)) {
								local7++;
								continue;
							}
							break;
						}
						num = num2;
						return num;
					}
				}
			}
			num = true;
			return num;
		}

		private void CullBody()
		{
			// Rebuilt from native code (token 0x060009E8, RVA 0x2FB3720)
			var manager = GrahamVRNetworkManager.Manager;
			if (GrahamVRNetworkPlayer.CullUnseenBodies) {
				if (Head != null) {
					if (manager != null) {
						if (manager.DefaultQueue != "BTM") {
							if (!CanBeSeen()) {
								if (sleepingIk.Count != 0) return;
								if (!(Time.unscaledTime - lastSeen > 0.5f)) return;
								var componentsInChildren = GetComponentsInChildren<VRIK>(false);
								for (int local = 0; local < componentsInChildren.Length; local++) {
									var vrik = componentsInChildren[(int)local];
									if (vrik.enabled) {
										vrik.enabled = false;
										sleepingIk.Add(vrik);
									}
								}
								return;
							}
						}
					}
				}
			}
			lastSeen = Time.unscaledTime;
			if (sleepingIk.Count < 1) return;
			WakeBody();
		}

		private void WakeBody()
		{
			// Rebuilt from native code (token 0x060009E9, RVA 0x2FB2EBC)
			foreach (var current in sleepingIk) {
				if (current == null) {
					continue;
				}
				current.enabled = true;
				if (!current.solver.initiated) {
					continue;
				}
				current.solver.Reset();
			}
			var count = sleepingIk.Count;
			sleepingIk.Clear();
			if (count < 1) return;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060009EA, RVA 0x2FB39F0)
			if (!this.photonView.IsMine) {
				CullBody();
				return;
			}
			if (!(sleepingIk.Count < 1)) {
				WakeBody();
			}
			if (!canTrack) return;
			var manager = GrahamVRNetworkManager.Manager;
			if (manager != null) {
				GrahamVRNetworkPlayer.Copy(manager.Head, Head);
				GrahamVRNetworkPlayer.Copy(manager.LeftHand, LeftHand);
				GrahamVRNetworkPlayer.Copy(manager.RightHand, RightHand);
			}
		}

		private static void Copy(Transform src, Transform dst)
		{
			// Rebuilt from native code (token 0x060009EB, RVA 0x2FB3B80)
			if (src == null) return;
			if (dst != null) {
				var position = src.position;
				var rotation = src.rotation;
				dst.SetPositionAndRotation(position, rotation);
			}
		}

		private void SetBodyVisible(bool visible)
		{
			// Rebuilt from native code (token 0x060009EC, RVA 0x2FB2774)
			if (visible) {
				if (!hiddenAsLocal) return;
			}
			if (Head != null) {
				Head.gameObject.SetActive(visible);
			}
			if (Body != null) {
				Body.gameObject.SetActive(visible);
			}
			if (LeftHand != null) {
				LeftHand.gameObject.SetActive(visible);
			}
			if (RightHand != null) {
				RightHand.gameObject.SetActive(visible);
			}
			if (NameText != null) {
				NameText.gameObject.SetActive(visible);
			}
			hiddenAsLocal = !visible;
		}

		public void RefreshPlayerValues()
		{
			// Rebuilt from native code (token 0x060009ED, RVA 0x2FAFE8C)
			this.photonView.RPC("RPCRefreshPlayerValues", RpcTarget.All, System.Array.Empty<object>());
		}

		[PunRPC]
		private void RPCRefreshPlayerValues()
		{
			// Rebuilt from native code (token 0x060009EE, RVA 0x2FB3CA0)
			QueueRefresh();
		}

		private void QueueRefresh()
		{
			// Rebuilt from native code (token 0x060009EF, RVA 0x2FB3CA4)
			if (!this.isActiveAndEnabled) return;
			if (!IsInvoking("RunQueuedRefresh")) {
				var time = Time.time;
				if (Time.time >= nextNetRefresh) {
					nextNetRefresh = time + 0.2f;
					RefreshPlayerValuesLocal();
					return;
				}
				Invoke("RunQueuedRefresh", nextNetRefresh - time);
			}
		}

		private void RunQueuedRefresh()
		{
			// Rebuilt from native code (token 0x060009F0, RVA 0x2FB3D74)
			nextNetRefresh = Time.time + 0.2f;
			RefreshPlayerValuesLocal();
		}

		public override void OnPlayerPropertiesUpdate(Player target, ExitGames.Client.Photon.Hashtable changed)
		{
			// Rebuilt from native code (token 0x060009F1, RVA 0x2FB44B8)
			if (this.photonView == null) return;
			if (this.photonView.Owner == target) {
				QueueRefresh();
			}
		}

		public void RefreshPlayerValuesLocal()
		{
			// Rebuilt from native code (token 0x060009F2, RVA 0x2FB3DA0)
			if (photonView == null || photonView.Owner == null) return;
			ExitGames.Client.Photon.Hashtable props = photonView.Owner.CustomProperties;
			if (NameText != null) {
				NameText.text = photonView.Owner.NickName;
			}
			if (NameTag == null) {
				NameTag = GetComponentInChildren<GrahamVRPlayerName>(true);
			}
			if (NameTag != null) {
				NameTag.SetAvatar(props.TryGetValue("Avatar", out object avatar) ? avatar as string : null, photonView.Owner.NickName);
				NameTag.SetStaffTag(GrahamVRStaffTag.ShownRole(photonView.Owner));
			}
			float scale = props.TryGetValue("Scale", out object scaleValue) && scaleValue is float s && s > 0f ? Mathf.Clamp(s, 0.05f, 20f) : 1f;
			transform.localScale = Vector3.one * scale;
			int away = props.TryGetValue("Away", out object awayValue) && awayValue is int a ? a : 0;
			if (AwayScreen != null) {
				AwayScreen.SetActive((away == (int)GrahamVRAwayStatus.AwayState.InMenu || away == (int)GrahamVRAwayStatus.AwayState.GameMenu) && !photonView.IsMine);
			}
			if (AwayText != null) {
				bool idle = away == (int)GrahamVRAwayStatus.AwayState.Idle;
				AwayText.text = idle ? "AWAY" : (away == (int)GrahamVRAwayStatus.AwayState.Here ? "" : "IN MENU");
				AwayText.color = idle ? new Color(1f, 0.81f, 0.23f, 1f) : new Color(0.6f, 0.77f, 1f, 1f);
			}
			ApplyCosmetics(ReadCosmetics());
			Color? colour = null;
			if (props.TryGetValue("Colour", out object colourValue) && colourValue is string json) {
				Color c = JsonUtility.FromJson<Color>(json);
				colour = new Color(Safe01(c.r), Safe01(c.g), Safe01(c.b), 1f);
			}
			ApplyColour(colour);
		}

		private static float Safe01(float v)
		{
			// Rebuilt from native code (token 0x060009F3, RVA 0x2FB4E54)
			return ((ulong)(BitConverter.SingleToInt32Bits(v) & 0x7FFFFFFF) > (ulong)(0x7F800000) ? 1f : (v < 0 ? 0 : (v > 1f ? 1f : v)));
		}

		private GrahamVRCosmeticsData ReadCosmetics()
		{
			// Rebuilt from native code (token 0x060009F4, RVA 0x2FB4A74)
			if (photonView.Owner.CustomProperties.TryGetValue("Cosmetics", out object value) && value is string json) {
				try {
					GrahamVRCosmeticsData data = JsonUtility.FromJson<GrahamVRCosmeticsData>(json);
					if (data != null) return data;
				} catch (Exception e) {
					Debug.LogWarning("[Graham Networking] Couldn't read cosmetics: " + e.Message);
				}
			}
			return new GrahamVRCosmeticsData();
		}

		private void ApplyCosmetics(GrahamVRCosmeticsData cosmetics)
		{
			// Rebuilt from native code (token 0x060009F5, RVA 0x2FB4C68)
			foreach (var current in CosmeticSlots) {
				if (current == null) {
					continue;
				}
				GrahamVRNetworkPlayer.ApplySlot(current.Object, cosmetics.Get(current.SlotName));
			}
			ApplyCharacter(cosmetics.Character);
			ApplyMaterials(SkinTargets, Skins, cosmetics.Skin, "Skin");
			ApplyMaterials(EyeTargets, Eyes, cosmetics.Eye, "Eye");
		}

		private static void ApplySlot(Transform parent, string value)
		{
			// Rebuilt from native code (token 0x060009F6, RVA 0x2FB51EC)
			if (parent == null) return;
			HashSet<string> hashSet;
			if (String.IsNullOrWhiteSpace(value)) {
				hashSet = null;
			} else {
				var hashSet2 = new HashSet<string>();
				hashSet2.Add(value.Trim());
				var array = value.Split(',', StringSplitOptions.None);
				if (array.Length < 1) {
					hashSet = hashSet2;
				} else {
					var local = 0;
					do {
						var text = array[(int)local];
						if (!(text.Trim().Length < 1)) {
							hashSet2.Add(text.Trim());
						}
						local++;
					} while (local < array.Length);
					hashSet = hashSet2;
				}
			}
			bool contains;
			foreach (var current in parent) {
				var transform = (Transform)current;
				var gameObject = transform.gameObject;
				if (hashSet == null) {
					contains = false;
				} else {
					contains = hashSet.Contains(transform.name);
				}
				gameObject.SetActive(contains);
			}
		}

		private void ApplyMaterials(List<MaterialTarget> targets, List<Material> options, string value, string what)
		{
			// Rebuilt from native code (token 0x060009F7, RVA 0x2FB5AC4)
			if (targets == null || targets.Count == 0) return;
			string wanted = String.IsNullOrWhiteSpace(value) ? null : value.Trim();
			Material chosen = options == null || wanted == null ? null : options.Find(x => x != null && x.name == wanted);
			if (wanted != null && chosen == null && !wanted.StartsWith("DEFAULT", StringComparison.OrdinalIgnoreCase)) {
				Debug.LogWarning("[Graham Networking] No " + what + " material named \"" + wanted + "\".", this);
			}
			foreach (MaterialTarget target in targets) {
				Renderer renderer = target == null ? null : target.Renderer;
				if (renderer == null) continue;
				Material[] materials = renderer.sharedMaterials;
				if (target.MaterialIndex < 0 || target.MaterialIndex >= materials.Length) continue;
				(Renderer, int) key = (renderer, target.MaterialIndex);
				if (!originalMaterials.ContainsKey(key)) {
					originalMaterials[key] = materials[target.MaterialIndex];
				}
				materials[target.MaterialIndex] = chosen != null ? chosen : originalMaterials[key];
				renderer.sharedMaterials = materials;
			}
		}

		[PunRPC]
		public void SetRGBMonkey(bool on)
		{
			// Rebuilt from native code (token 0x060009F8, RVA 0x2FB60DC)
			if (rainbowRoutine != null) {
				StopCoroutine(rainbowRoutine);
				rainbowRoutine = null;
			}
			if (!on) {
				QueueRefresh(); return;
			}
			rainbowRoutine = StartCoroutine(Rainbow());
		}

		private IEnumerator Rainbow()
		{
			// Rebuilt from native code (token 0x060009F9, RVA 0x2FB615C; MoveNext 0x2FB6988)
			float t = 0f;
			while (true) {
				t += Time.deltaTime;
				ApplyColour(Color.HSVToRGB(Mathf.Repeat(t / 5f, 1f), 1f, 1f, true));
				yield return null;
			}
		}

		private List<SkinnedMeshRenderer> FindColourRenderers()
		{
			// Rebuilt from native code (token 0x060009FA, RVA 0x2FB22B8)
			List<SkinnedMeshRenderer> list = new List<SkinnedMeshRenderer>();
			foreach (SkinnedMeshRenderer renderer in GetComponentsInChildren<SkinnedMeshRenderer>(true)) {
				foreach (Material material in renderer.sharedMaterials) {
					if (material != null && material.HasProperty(ColorMapId)) {
						list.Add(renderer);
						break;
					}
				}
			}
			return list;
		}

		private void ApplyColour(Color? colour)
		{
			// Rebuilt from native code (token 0x060009FB, RVA 0x2FB4E84)
			if (ColourObjects == null) return;
			if (colour.HasValue) {
				block.SetColor(BaseColorId, colour.Value);
				block.SetColor(ColorId, colour.Value);
			}
			MaterialPropertyBlock properties = colour.HasValue ? block : clearBlock;
			foreach (SkinnedMeshRenderer renderer in ColourObjects) {
				if (renderer == null) continue;
				Material[] materials = renderer.sharedMaterials;
				for (int i = 0; i < materials.Length; i++) {
					renderer.SetPropertyBlock(materials[i] != null && materials[i].HasProperty(ColorMapId) ? properties : null, i);
				}
			}
		}

		private void ApplyCharacter(string id)
		{
			// Rebuilt from native code (token 0x060009FC, RVA 0x2FB5658)
			if (Characters == null || Characters.Count == 0) return;
			int chosen = 0;
			for (int i = 0; i < Characters.Count; i++) {
				if (Characters[i] != null && !String.IsNullOrEmpty(id) && String.Equals(Characters[i].Id, id.Trim(), StringComparison.OrdinalIgnoreCase)) {
					chosen = i;
				}
			}
			for (int i = 0; i < Characters.Count; i++) {
				if (Characters[i] == null || i == chosen) continue;
				foreach (GameObject go in Characters[i].Objects) {
					if (go != null) {
						go.SetActive(false);
					}
				}
			}
			if (Characters[chosen] != null) {
				foreach (GameObject go in Characters[chosen].Objects) {
					if (go != null) {
						go.SetActive(true);
					}
				}
			}
			foreach (CosmeticSlot slot in CosmeticSlots) {
				if (slot == null || slot.Object == null) continue;
				if (slot.SlotName == "Head" || slot.SlotName == "Face" || slot.SlotName == "Body") {
					slot.Object.gameObject.SetActive(chosen == 0);
				}
			}
		}

		private void CheckLOD()
		{
			// Rebuilt from native code (token 0x060009FD, RVA 0x2FB61F0)
			if (PlayerLOD == null || OnLODChange == null || Camera.main == null) return;
			LOD[] lods = PlayerLOD.GetLODs();
			Vector3 eye = Camera.main.transform.position;
			Vector3 pos = (Head != null ? Head : PlayerLOD.transform).position;
			float height = PlayerLOD.size / Math.Max(Vector3.Distance(eye, pos), 0.001f);
			int level = lods.Length;
			for (int i = 0; i < lods.Length; i++) {
				if (height >= lods[i].screenRelativeTransitionHeight) {
					level = i;
					break;
				}
			}
			OnLODChange(level);
		}

		public GrahamVRNetworkPlayer()
		{
			// Rebuilt from native code (token 0x060009FE, RVA 0x2FB6434)
			ColourObjects = new List<SkinnedMeshRenderer>();
			CosmeticSlots = new List<CosmeticSlot>();
			SkinTargets = new List<MaterialTarget>();
			Skins = new List<Material>();
			EyeTargets = new List<MaterialTarget>();
			Eyes = new List<Material>();
			Characters = new List<CharacterBody>();
			canTrack = true;
			originalMaterials = new Dictionary<System.ValueTuple<Renderer, int>, Material>();
			sleepingIk = new List<VRIK>();
		}

		static GrahamVRNetworkPlayer()
		{
			// Rebuilt from native code (token 0x060009FF, RVA 0x2FB66EC)
			GrahamVRNetworkPlayer.BaseColorId = Shader.PropertyToID("_BaseColor");
			GrahamVRNetworkPlayer.ColorId = Shader.PropertyToID("_Color");
			GrahamVRNetworkPlayer.ColorMapId = Shader.PropertyToID("_ColorMap");
			GrahamVRNetworkPlayer.CullUnseenBodies = true;
			GrahamVRNetworkPlayer.frustums = new List<UnityEngine.Plane[]>();
			GrahamVRNetworkPlayer.cameras = new Camera[8];
			GrahamVRNetworkPlayer.frustumFrame = -1;
		}
	}
}
