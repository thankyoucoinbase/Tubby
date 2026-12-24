using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR.Networking
{
	[DefaultExecutionOrder(-50)]
	public class GrahamVRLODBlendShapes : MonoBehaviour
	{
		public SkinnedMeshRenderer[] sources;

		public SkinnedMeshRenderer[] targets;

		public int[] targetSource;

		[Range(0.01f, 1f)]
		public float lod0Above;

		[Range(0.005f, 1f)]
		public float lod1Above;

		[Range(0.001f, 1f)]
		public float lod2Above;

		private int[] shapeCounts;

		private LODGroup group;

		private GrahamVRNetworkPlayer player;

		private float lodSize;

		private float nextLod;

		private Renderer[] lowRenderers;

		private int lowHidden;

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600092F, RVA 0x2FA46A8)
			Transform root = GetComponentInParent<GrahamVRNetworkPlayer>() != null ? GetComponentInParent<GrahamVRNetworkPlayer>().transform : transform.root;
			List<SkinnedMeshRenderer> lod1 = new List<SkinnedMeshRenderer>();
			List<SkinnedMeshRenderer> lod2 = new List<SkinnedMeshRenderer>();
			SkinnedMeshRenderer body = null;
			SkinnedMeshRenderer face = null;
			foreach (SkinnedMeshRenderer smr in root.GetComponentsInChildren<SkinnedMeshRenderer>(true)) {
				if (smr.name == "Tubby") {
					body = smr;
				} else if (smr.name == "Tubby.001") {
					face = smr;
				} else if (smr.name.EndsWith("_LOD1")) {
					lod1.Add(smr);
				} else if (smr.name.EndsWith("_LOD2")) {
					lod2.Add(smr);
				}
			}
			if (body == null || face == null || lod1.Count == 0) {
				enabled = false;
				return;
			}
			foreach (SkinnedMeshRenderer smr in lod1) {
				smr.gameObject.SetActive(true);
				smr.enabled = true;
			}
			foreach (SkinnedMeshRenderer smr in lod2) {
				smr.gameObject.SetActive(true);
				smr.enabled = true;
			}
			LODGroup lodGroup = GetComponent<LODGroup>();
			if (lodGroup == null) {
				lodGroup = root.GetComponentInChildren<LODGroup>(true);
			}
			if (lodGroup == null) {
				lodGroup = gameObject.AddComponent<LODGroup>();
			}
			lodGroup.fadeMode = LODFadeMode.None;
			lodGroup.SetLODs(new LOD[] {
				new LOD(lod0Above, new Renderer[] { body, face }),
				new LOD(lod1Above, lod1.ToArray()),
				new LOD(lod2Above, lod2.ToArray())
			});
			lodGroup.RecalculateBounds();
			foreach (LODGroup other in root.GetComponentsInChildren<LODGroup>(true)) {
				if (other != lodGroup) {
					Destroy(other);
				}
			}
			group = lodGroup;
			List<Renderer> low = new List<Renderer>();
			low.AddRange(lod1);
			low.AddRange(lod2);
			lowRenderers = low.ToArray();
			lodSize = Mathf.Max(lodGroup.size, 0.5f);
			lodGroup.ForceLOD(0);
			GrahamVRNetworkPlayer np = root.GetComponent<GrahamVRNetworkPlayer>();
			player = np;
			Material eye = face.sharedMaterials.Length >= 2 ? face.sharedMaterials[1] : null;
			if (np != null) {
				np.PlayerLOD = lodGroup;
				foreach (SkinnedMeshRenderer smr in lod1) {
					Register(np, smr, eye);
				}
				foreach (SkinnedMeshRenderer smr in lod2) {
					Register(np, smr, eye);
				}
			}
			sources = new SkinnedMeshRenderer[] { body, face };
			List<SkinnedMeshRenderer> lodTargets = new List<SkinnedMeshRenderer>();
			List<int> lodSources = new List<int>();
			foreach (SkinnedMeshRenderer smr in lod1) {
				lodTargets.Add(smr);
				lodSources.Add(smr.name.StartsWith("Tubby.001") ? 1 : 0);
			}
			foreach (SkinnedMeshRenderer smr in lod2) {
				lodTargets.Add(smr);
				lodSources.Add(smr.name.StartsWith("Tubby.001") ? 1 : 0);
			}
			targets = lodTargets.ToArray();
			targetSource = lodSources.ToArray();
			shapeCounts = new int[targets.Length];
			for (int i = 0; i < targets.Length; i++) {
				SkinnedMeshRenderer source = sources[targetSource[i]];
				shapeCounts[i] = targets[i].sharedMesh == null || source.sharedMesh == null ? 0 : Mathf.Min(targets[i].sharedMesh.blendShapeCount, source.sharedMesh.blendShapeCount);
			}
		}

		private static void Register(GrahamVRNetworkPlayer np, SkinnedMeshRenderer s, Material eye)
		{
			// Rebuilt from native code (token 0x06000930, RVA 0x2FA59F4)
			if (np.ColourObjects == null) {
				np.ColourObjects = new List<SkinnedMeshRenderer>();
			}
			if (!np.ColourObjects.Contains(s)) {
				np.ColourObjects.Add(s);
			}
			Material[] materials = s.sharedMaterials;
			for (int i = 0; i < materials.Length; i++) {
				List<GrahamVRNetworkPlayer.MaterialTarget> list = materials[i] != null && materials[i] == eye ? np.EyeTargets : np.SkinTargets;
				if (!list.Exists(x => x.Renderer == s && x.MaterialIndex == i)) {
					list.Add(new GrahamVRNetworkPlayer.MaterialTarget { Renderer = s, MaterialIndex = i });
				}
			}
		}

		public void Recheck()
		{
			// Rebuilt from native code (token 0x06000931, RVA 0x2FA5DB0)
			nextLod = 0f;
			lowHidden = -1;
		}

		private bool IsLocal()
		{
			// Rebuilt from native code (token 0x06000932, RVA 0x2FA5DC0)
			bool flag;
			if (player == null) {
				flag = true;
				return flag;
			}
			var manager = GrahamVRNetworkManager.Manager;
			if ((manager == null || !(manager.LocalPlayer == player)) && player.photonView != null && Photon.Pun.PhotonNetwork.InRoom) {
				flag = player.photonView.IsMine;
				return flag;
			}
			flag = true;
			return flag;
		}

		private int PickLOD()
		{
			// Rebuilt from native code (token 0x06000933, RVA 0x2FA5F80)
			Transform transform;
			int num;
			if (!IsLocal()) {
				var main = Camera.main;
				if (!(main == null)) {
					if (player.Head == null) {
						transform = this.transform;
					} else {
						transform = player.Head;
					}
					var position = transform.position;
					var position2 = main.transform.position;
					var local = (position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y));
					var lodBias = QualitySettings.lodBias;
					var num2 = Mathf.Tan(main.fieldOfView * 0.5f * 0.017453292f);
					if (!(lodSize * lodBias / ((System.Math.Max(Mathf.Sqrt(local), 0.01f) + System.Math.Max(Mathf.Sqrt(local), 0.01f)) * num2) >= lod0Above)) {
						num = (!(lodSize * lodBias / ((System.Math.Max(Mathf.Sqrt(local), 0.01f) + System.Math.Max(Mathf.Sqrt(local), 0.01f)) * num2) >= lod1Above) ? 2 : 1);
						return num;
					}
				}
			}
			num = 0;
			return num;
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000934, RVA 0x2FA617C)
			LODGroup lodGroup;
			int num;
			if (group != null) {
				var isLocal = IsLocal();
				if (!isLocal) {
					if (!(!(Time.unscaledTime >= nextLod))) {
						var lodGroup2 = group;
						nextLod = Time.unscaledTime + 0.2f;
						var num3 = PickLOD();
						lodGroup = lodGroup2;
						num = num3;
						lodGroup.ForceLOD(num);
					}
				} else {
					lodGroup = group;
					num = 0;
					lodGroup.ForceLOD(num);
				}
				if (!(lowHidden == (isLocal ? 1 : 0))) {
					var rendererArray = lowRenderers;
					lowHidden = (isLocal ? 1 : 0);
					if (!(rendererArray.Length < 1)) {
						var local = 0;
						var num4 = rendererArray.Length & 0xFFFFFFFF;
						while (true) {
							var renderer = rendererArray[local];
							if (renderer != null) {
								renderer.forceRenderingOff = isLocal;
							}
							if (local + 1 < (int)rendererArray.Length) {
								local++;
								num4 = rendererArray.Length;
								continue;
							}
							break;
						}
					}
				}
			}
			if (shapeCounts == null) return;
			var local2 = 0;
			int num2;
			while (local2 < (int)targets.Length) {
				var skinnedMeshRenderer = targets[local2];
				if (skinnedMeshRenderer == null) {
					num2 = local2;
					local2 = num2 + 1;
					continue;
				}
				if (shapeCounts[local2] == 0) {
					num2 = local2;
					local2 = num2 + 1;
					continue;
				}
				if (!skinnedMeshRenderer.isVisible) {
					num2 = local2;
					local2 = num2 + 1;
					continue;
				}
				var skinnedMeshRenderer2 = sources[targetSource[local2]];
				var local3 = 0;
				var local4 = local2;
				while (true) {
					if (local3 >= shapeCounts[local4]) {
						num2 = local4;
						break;
					}
					var blendShapeWeight = skinnedMeshRenderer2.GetBlendShapeWeight(local3);
					var blendShapeWeight2 = skinnedMeshRenderer.GetBlendShapeWeight(local3);
					if (Mathf.Abs(blendShapeWeight - blendShapeWeight2) < ((Mathf.Abs(blendShapeWeight2) > Mathf.Abs(blendShapeWeight) ? Mathf.Abs(blendShapeWeight2) : Mathf.Abs(blendShapeWeight)) * 1e-06f > (Mathf.Epsilon * 8f) ? (Mathf.Abs(blendShapeWeight2) > Mathf.Abs(blendShapeWeight) ? Mathf.Abs(blendShapeWeight2) : Mathf.Abs(blendShapeWeight)) * 1e-06f : Mathf.Epsilon * 8f)) {
						local3++;
						continue;
					}
					skinnedMeshRenderer.SetBlendShapeWeight(local3, blendShapeWeight);
					local3++;
				}
				local2 = num2 + 1;
			}
		}

		public GrahamVRLODBlendShapes()
		{
			// Rebuilt from native code (token 0x06000935, RVA 0x2FA64B4)
			sources = new SkinnedMeshRenderer[0];
			targets = new SkinnedMeshRenderer[0];
			targetSource = new int[0];
			lod0Above = 0.18f; lod1Above = 0.06f;
			lod2Above = 0.008f;
			lowRenderers = new Renderer[0];
			lowHidden = -1;
		}
	}
}
