using System.Collections.Generic;
using GrahamVR.Networking;
using UnityEngine;

namespace GrahamVR.BTM
{
	[DefaultExecutionOrder(32050)]
	public class GrahamVRBtmBloodSplash : MonoBehaviour
	{
		private class Stain
		{
			public float handL;

			public float handR;

			public float body;

			public Vector3 bodyLocal;

			public readonly Dictionary<Renderer, Renderer> overlays;

			public float nextScan;

			public Stain()
			{
				// Rebuilt from native code (token 0x06000C88, RVA 0x2FE0594)
				overlays = new Dictionary<Renderer, Renderer>();
			}
		}

		public static float nearRange;

		public static float touchRange;

		private float nextTouch;

		private static GrahamVRBtmBloodSplash inst;

		private readonly Dictionary<int, Stain> stains;

		private Material mat;

		private MaterialPropertyBlock block;

		private readonly Vector4[] spots;

		private GrahamVRBtmRoundManager hooked;

		private static readonly int SpotsId;

		public static bool Mute;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			// Rebuilt from native code (token 0x06000C6F, RVA 0x2FDF68C)
			GrahamVRBtmBloodSplash.inst = null;
		}

		public static void Splash(Vector3 at, int killer, int victim, bool kill, bool leftHand, bool rightHand)
		{
			// Rebuilt from native code (token 0x06000C70, RVA 0x2FDF6E8)
			if (GrahamVRBtmBloodSplash.Mute) return;
			if (!UnityEngine.Application.isPlaying) return;
			if (!GrahamVRBtmBloodSplash.Ensure()) return;
			GrahamVRBtmBloodSplash.inst.Add(at, killer, victim, kill, leftHand, rightHand);
		}

		private static bool Ensure()
		{
			// Rebuilt from native code (token 0x06000C71, RVA 0x2FDF82C)
			bool flag;
			if (!((bool)GrahamVRBtmBloodSplash.inst)) {
				var shader = Shader.Find("GrahamVR/Gore Blood Skin");
				if (!(bool)shader) {
					flag = false;
					return flag;
				}
				var gameObject = new GameObject("BTM Blood Splash");
				Object.DontDestroyOnLoad(gameObject);
				GrahamVRBtmBloodSplash.inst = gameObject.AddComponent<GrahamVRBtmBloodSplash>();
				GrahamVRBtmBloodSplash.inst.mat = new Material(shader);
				var a = GrahamVRGoreFX.A;
				if (a != null) {
					if (a.strand != null) {
						if (a.strand.HasProperty("_GoreNoiseTex")) {
							GrahamVRBtmBloodSplash.inst.mat.SetTexture("_GoreNoiseTex", a.strand.GetTexture("_GoreNoiseTex"));
						}
					}
				}
				GrahamVRBtmBloodSplash.inst.block = new MaterialPropertyBlock();
			}
			flag = true;
			return flag;
		}

		private static Vector3 Chest(GrahamVRNetworkPlayer p)
		{
			// Rebuilt from native code (token 0x06000C72, RVA 0x2FE01A8)
			if (!(bool)p.Head) {
				return p.transform.position;
			}
			var position = p.Head.position;
			return new Vector3(position.x + Vector3.down.x * 0.4f, position.y + Vector3.down.y * 0.4f, position.z + Vector3.down.z * 0.4f);
		}

		private static Quaternion Yaw(GrahamVRNetworkPlayer p)
		{
			// Rebuilt from native code (token 0x06000C73, RVA 0x2FE02C0)
			Transform transform;
			if (!(bool)p.Head) {
				transform = p.transform;
			} else {
				transform = p.Head;
			}
			return Quaternion.LookRotation(GrahamVRBtmBloodSplash.Flat(transform.forward));
		}

		private Stain Of(int actor)
		{
			// Rebuilt from native code (token 0x06000C74, RVA 0x2FE04C8)
			Stain stain = default;
			if (!stains.TryGetValue(actor, out stain)) {
				var dictionary = stains;
				var stain2 = new Stain();
				stain = stain2;
				dictionary[actor] = stain2;
			}
			return stain;
		}

		private void Add(Vector3 at, int killer, int victim, bool kill, bool leftHand, bool rightHand)
		{
			// Rebuilt from native code (token 0x06000C75, RVA 0x2FDFB58)
			var manager = GrahamVRNetworkManager.Manager;
			if (manager == null) return;
			float x;
			float y;
			float z;
			foreach (var current in manager.Players) {
				if (!(bool)current) {
					continue;
				}
				if (!(bool)current.photonView) {
					continue;
				}
				var ownerActorNr = current.photonView.OwnerActorNr;
				if (ownerActorNr == victim) {
					continue;
				}
				if (ownerActorNr != killer) {
					var vector3 = GrahamVRBtmBloodSplash.Chest(current);
					var local = Mathf.Sqrt((at.z - vector3.z) * (at.z - vector3.z) + ((at.x - vector3.x) * (at.x - vector3.x) + (at.y - vector3.y) * (at.y - vector3.y))) / GrahamVRBtmBloodSplash.nearRange;
					if (((1f - local) < 0 ? 0 : (1f - local > 1f ? 1f : 1f - local)) <= 0) {
						continue;
					}
					var stain = Of(ownerActorNr);
					var quaternion = Quaternion.Inverse(GrahamVRBtmBloodSplash.Yaw(current));
					if (!((at.z - vector3.z) * (at.z - vector3.z) + ((at.x - vector3.x) * (at.x - vector3.x) + (at.y - vector3.y) * (at.y - vector3.y)) > 1e-04f)) {
						x = Vector3.forward.x;
						y = Vector3.forward.y;
						z = Vector3.forward.z;
					} else if (!(Mathf.Sqrt((at.z - vector3.z) * (at.z - vector3.z) + ((at.x - vector3.x) * (at.x - vector3.x) + (at.y - vector3.y) * (at.y - vector3.y))) > 1e-05f)) {
						x = Vector3.zero.x;
						y = Vector3.zero.y;
						z = Vector3.zero.z;
					} else {
						var local2 = (at.x - vector3.x) / Mathf.Sqrt((at.z - vector3.z) * (at.z - vector3.z) + ((at.x - vector3.x) * (at.x - vector3.x) + (at.y - vector3.y) * (at.y - vector3.y)));
						var local3 = (at.y - vector3.y) / Mathf.Sqrt((at.z - vector3.z) * (at.z - vector3.z) + ((at.x - vector3.x) * (at.x - vector3.x) + (at.y - vector3.y) * (at.y - vector3.y)));
						var local4 = (at.z - vector3.z) / Mathf.Sqrt((at.z - vector3.z) * (at.z - vector3.z) + ((at.x - vector3.x) * (at.x - vector3.x) + (at.y - vector3.y) * (at.y - vector3.y)));
						x = local2;
						y = local3;
						z = local4;
					}
					var vector32 = quaternion * new Vector3(x, y, z);
					if (!(!(stain.body <= 0))) {
						stain.bodyLocal = new Vector3(vector32.x * 0.16f, ((vector32.y * 0.16f) < -0.2f ? -0.2f : (vector32.y * 0.16f > 0.2f ? 0.2f : vector32.y * 0.16f)), vector32.z * 0.16f);
					}
					stain.body = (((kill ? 0.6f : 0.4f) * ((1f - local) < 0 ? 0 : (1f - local > 1f ? 1f : 1f - local)) + stain.body) < 0 ? 0 : (((kill ? 0.6f : 0.4f) * ((1f - local) < 0 ? 0 : (1f - local > 1f ? 1f : 1f - local)) + stain.body) > 1f ? 1f : (kill ? 0.6f : 0.4f) * ((1f - local) < 0 ? 0 : (1f - local > 1f ? 1f : 1f - local)) + stain.body));
					continue;
				}
				var stain2 = Of(killer);
				if (leftHand) {
					stain2.handL = (((kill ? 0.6f : 0.45f) + stain2.handL) < 0 ? 0 : ((kill ? 0.6f : 0.45f) + stain2.handL > 1f ? 1f : (kill ? 0.6f : 0.45f) + stain2.handL));
				}
				if (!rightHand) {
					continue;
				}
				stain2.handR = (((kill ? 0.6f : 0.45f) + stain2.handR) < 0 ? 0 : ((kill ? 0.6f : 0.45f) + stain2.handR > 1f ? 1f : (kill ? 0.6f : 0.45f) + stain2.handR));
			}
		}

		private void Touch(GrahamVRNetworkManager nm)
		{
			// Rebuilt from native code (token 0x06000C76, RVA 0x2FE061C)
			List<Transform> roots = GrahamVRGoreInsides.Roots;
			roots.RemoveAll(r => !(bool)r);
			if (roots.Count == 0) return;
			foreach (GrahamVRNetworkPlayer p in nm.Players)
			{
				if (!(bool)p) continue;
				for (int h = 0; h < 2; h++)
				{
					Transform hand = h == 0 ? p.LeftHand : p.RightHand;
					if (!(bool)hand) continue;
					foreach (Transform root in roots)
					{
						Vector3 local = root.InverseTransformPoint(hand.position);
						local.y -= Mathf.Clamp(local.y, -0.3f, 0.3f);
						if (local.sqrMagnitude > touchRange * touchRange) continue;
						Stain stain = Of(p.photonView.OwnerActorNr);
						if (h == 0)
						{
							stain.handL = Mathf.Clamp01(stain.handL + 0.12f);
						}
						else
						{
							stain.handR = Mathf.Clamp01(stain.handR + 0.12f);
						}
						break;
					}
				}
			}
		}

		public static void Clear()
		{
			// Rebuilt from native code (token 0x06000C77, RVA 0x2FE0BD4)
			if (!(bool)GrahamVRBtmBloodSplash.inst) return;
			GrahamVRBtmBloodSplash.inst.ClearAll();
		}

		public static void StageCover(Transform root, Vector3 handL, Vector3 handR, Vector3 splash, float hands, float body)
		{
			// Rebuilt from native code (token 0x06000C78, RVA 0x2FE0FEC)
			if (!GrahamVRBtmBloodSplash.Ensure()) return;
			var stain = new Stain();
			GrahamVRBtmBloodSplash.inst.Cover(root, stain);
			var vector4Array = new Vector4[3];
			vector4Array[0].x = handL.x; vector4Array[0].y = handL.y;
			vector4Array[0].z = handL.z; vector4Array[0].w = (hands > 0 ? hands * 0.09f + 0.06f : 0);
			vector4Array[1].x = handR.x; vector4Array[1].y = handR.y;
			vector4Array[1].z = handR.z;
			vector4Array[1].w = 0f;
			vector4Array[2].x = splash.x; vector4Array[2].y = splash.y;
			vector4Array[2].z = splash.z; vector4Array[2].w = (body > 0 ? body * 0.09f + 0.05f : 0);
			var materialPropertyBlock = new MaterialPropertyBlock();
			materialPropertyBlock.SetVectorArray(GrahamVRBtmBloodSplash.SpotsId, vector4Array);
			foreach (var current in stain.overlays.Values) {
				current.SetPropertyBlock(materialPropertyBlock);
			}
		}

		private static float HandR(float a)
		{
			// Rebuilt from native code (token 0x06000C79, RVA 0x2FE18A8)
			return (a > 0 ? a * 0.09f + 0.06f : 0);
		}

		private static float BodyR(float a)
		{
			// Rebuilt from native code (token 0x06000C7A, RVA 0x2FE18D4)
			return (a > 0 ? a * 0.09f + 0.05f : 0);
		}

		private void ClearAll()
		{
			// Rebuilt from native code (token 0x06000C7B, RVA 0x2FE0C94)
			foreach (var current2 in stains.Values) {
				foreach (var current in current2.overlays.Values) {
					if (!(bool)current) {
						continue;
					}
					Object.Destroy(current.gameObject);
				}
			}
			stains.Clear();
		}

		private void OnRoundStarted(int[] s, int[] m, string map)
		{
			// Rebuilt from native code (token 0x06000C7C, RVA 0x2FE18FC)
			ClearAll();
		}

		private void OnRoundEnded(string winner)
		{
			// Rebuilt from native code (token 0x06000C7D, RVA 0x2FE1900)
			Invoke("ClearAll", 8f);
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000C7E, RVA 0x2FE1950)
			if ((bool)hooked) {
				var grahamVRBtmRoundManager = hooked;
				var action = new System.Action<int[], int[], string>(OnRoundStarted);
				grahamVRBtmRoundManager.RoundStarted -= action;
				hooked.RoundEnded -= OnRoundEnded;
			}
			ClearAll();
			if (!(bool)mat) return;
			Destroy(mat);
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000C7F, RVA 0x2FE1AD0)
			GrahamVRBtmRoundManager instance = GrahamVRBtmRoundManager.Instance;
			if (instance != hooked)
			{
				if ((bool)hooked)
				{
					hooked.RoundStarted -= OnRoundStarted;
					hooked.RoundEnded -= OnRoundEnded;
				}
				hooked = instance;
				if ((bool)hooked)
				{
					hooked.RoundStarted += OnRoundStarted;
					hooked.RoundEnded += OnRoundEnded;
				}
			}
			GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
			if (manager == null) return;
			if (Time.time >= nextTouch)
			{
				nextTouch = Time.time + 0.25f;
				Touch(manager);
			}
			if (stains.Count == 0) return;
			List<int> gone = null;
			foreach (KeyValuePair<int, Stain> pair in stains)
			{
				GrahamVRNetworkPlayer p = manager.GetPlayerByActorId(pair.Key);
				if (!(bool)p)
				{
					if (gone == null)
					{
						gone = new List<int>();
					}
					gone.Add(pair.Key);
					continue;
				}
				Stain stain = pair.Value;
				if (Time.time >= stain.nextScan)
				{
					stain.nextScan = Time.time + 1f;
					Scan(p, pair.Key, stain);
				}
				spots[0] = (bool)p.LeftHand ? Spot(p.LeftHand.position, HandR(stain.handL)) : Vector4.zero;
				spots[1] = (bool)p.RightHand ? Spot(p.RightHand.position, HandR(stain.handR)) : Vector4.zero;
				spots[2] = Spot(Chest(p) + Yaw(p) * stain.bodyLocal, BodyR(stain.body));
				block.SetVectorArray(SpotsId, spots);
				foreach (KeyValuePair<Renderer, Renderer> overlay in stain.overlays)
				{
					if (!(bool)overlay.Key || !(bool)overlay.Value) continue;
					bool show = overlay.Key.enabled && overlay.Key.gameObject.activeInHierarchy;
					if (overlay.Value.enabled != show)
					{
						overlay.Value.enabled = show;
					}
					if (show)
					{
						overlay.Value.SetPropertyBlock(block);
					}
				}
			}
			if (gone == null) return;
			foreach (int actor in gone)
			{
				foreach (Renderer r in stains[actor].overlays.Values)
				{
					if ((bool)r)
					{
						Destroy(r.gameObject);
					}
				}
				stains.Remove(actor);
			}
		}

		private static Vector4 Spot(Vector3 p, float r)
		{
			// Rebuilt from native code (token 0x06000C80, RVA 0x2FE18D0)
			return new Vector4(p.x, p.y, p.z, r);
		}

		private static Vector3 Flat(Vector3 v)
		{
			// Rebuilt from native code (token 0x06000C81, RVA 0x2FE03A0)
			float x;
			float y;
			float z;
			if (!(v.x * v.x + v.z * v.z > 1e-04f)) {
				x = Vector3.forward.x;
				y = Vector3.forward.y;
				z = Vector3.forward.z;
			} else if (!(Mathf.Sqrt(v.x * v.x + v.z * v.z) > 1e-05f)) {
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			} else {
				x = v.x / Mathf.Sqrt(v.x * v.x + v.z * v.z);
				y = 0f / Mathf.Sqrt(v.x * v.x + v.z * v.z);
				z = v.z / Mathf.Sqrt(v.x * v.x + v.z * v.z);
			}
			return new Vector3(x, y, z);
		}

		private void Scan(GrahamVRNetworkPlayer p, int actor, Stain s)
		{
			// Rebuilt from native code (token 0x06000C82, RVA 0x2FE28D4)
			Cover(p.transform, s);
			if (GrahamVRBtmRoundManager.LocalActor == actor && (bool)GrahamVR.Company.GrahamVRLocalPlayer.Root)
			{
				Cover(GrahamVR.Company.GrahamVRLocalPlayer.Root.root, s);
			}
			List<Renderer> dead = null;
			foreach (KeyValuePair<Renderer, Renderer> overlay in s.overlays)
			{
				if ((bool)overlay.Key && (bool)overlay.Value) continue;
				if (dead == null)
				{
					dead = new List<Renderer>();
				}
				dead.Add(overlay.Key);
			}
			if (dead == null) return;
			foreach (Renderer r in dead)
			{
				if ((bool)s.overlays[r])
				{
					Destroy(s.overlays[r].gameObject);
				}
				s.overlays.Remove(r);
			}
		}

		private void Cover(Transform root, Stain s)
		{
			// Rebuilt from native code (token 0x06000C83, RVA 0x2FE1300)
			Renderer renderer = default;
			var componentsInChildren = root.GetComponentsInChildren<Renderer>(false);
			for (int local = 0; local < componentsInChildren.Length; local++) {
				var renderer2 = componentsInChildren[(int)local];
				if (!(!renderer2.enabled || s.overlays.ContainsKey(renderer2))) {
					if (!((bool)renderer2.GetComponent<BtmBloodOverlay>())) {
						if (!((bool)renderer2.GetComponentInParent<Canvas>())) {
							if (!((bool)renderer2.GetComponent<TMPro.TMP_Text>())) {
								if (!(renderer2 is SkinnedMeshRenderer) || !(bool)((SkinnedMeshRenderer)renderer2).sharedMesh) {
									if (renderer2 is MeshRenderer) {
										if (!(bool)renderer2.GetComponent<MeshFilter>()) {
											renderer = null;
										} else if (!(bool)renderer2.GetComponent<MeshFilter>().sharedMesh) {
											renderer = null;
										} else {
											var mesh = renderer2.GetComponent<MeshFilter>().sharedMesh;
											var gameObject = GrahamVRBtmBloodSplash.Make(renderer2);
											gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
											var meshRenderer = gameObject.AddComponent<MeshRenderer>();
											Fill(meshRenderer, mesh.subMeshCount);
											renderer = meshRenderer;
										}
									} else {
										renderer = null;
									}
								} else {
									var skinnedMeshRenderer = GrahamVRBtmBloodSplash.Make(renderer2).AddComponent<SkinnedMeshRenderer>();
									skinnedMeshRenderer.sharedMesh = ((SkinnedMeshRenderer)renderer2).sharedMesh;
									skinnedMeshRenderer.bones = ((SkinnedMeshRenderer)renderer2).bones;
									skinnedMeshRenderer.rootBone = ((SkinnedMeshRenderer)renderer2).rootBone;
									skinnedMeshRenderer.localBounds = renderer2.localBounds;
									skinnedMeshRenderer.updateWhenOffscreen = ((SkinnedMeshRenderer)renderer2).updateWhenOffscreen;
									skinnedMeshRenderer.quality = ((SkinnedMeshRenderer)renderer2).quality;
									Fill(skinnedMeshRenderer, ((SkinnedMeshRenderer)renderer2).sharedMesh.subMeshCount);
									renderer = skinnedMeshRenderer;
								}
								if ((bool)renderer) {
									s.overlays[renderer2] = renderer;
								}
							}
						}
					}
				}
			}
		}

		private static GameObject Make(Renderer r)
		{
			// Rebuilt from native code (token 0x06000C84, RVA 0x2FE2DF0)
			var gameObject = new GameObject("Blood") { layer = r.gameObject.layer };
			gameObject.transform.SetParent(r.transform, false);
			gameObject.AddComponent<BtmBloodOverlay>();
			return gameObject;
		}

		private void Fill(Renderer c, int subMeshes)
		{
			// Rebuilt from native code (token 0x06000C85, RVA 0x2FE2EF0)
			Material[] materials = new Material[Mathf.Max(subMeshes, 1)];
			for (int i = 0; i < materials.Length; i++)
			{
				materials[i] = mat;
			}
			c.sharedMaterials = materials;
			c.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			c.receiveShadows = false;
		}

		public GrahamVRBtmBloodSplash()
		{
			// Rebuilt from native code (token 0x06000C86, RVA 0x2FE300C)
			stains = new Dictionary<int, Stain>();
			spots = new Vector4[3];
		}

		static GrahamVRBtmBloodSplash()
		{
			// Rebuilt from native code (token 0x06000C87, RVA 0x2FE30C4)
			GrahamVRBtmBloodSplash.nearRange = 1.5f; GrahamVRBtmBloodSplash.touchRange = 0.2f;
			GrahamVRBtmBloodSplash.SpotsId = Shader.PropertyToID("_BloodSpots");
		}
	}
}
