using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR.Bots
{
	public class GrahamVRMonsterSoak : MonoBehaviour
	{
		private class Wound
		{
			public Transform at;

			public float radius;

			public float born;

			public float scale0;

			public Wound()
			{
				// Rebuilt from native code (token 0x06000849, RVA 0x2F962D8): base constructor only
			}
		}

		private const int Max = 16;

		private static readonly int SoakP;

		private static Material mat;

		private readonly List<Wound> wounds;

		private readonly List<SkinnedMeshRenderer> sources;

		private readonly List<SkinnedMeshRenderer> covers;

		private readonly Vector4[] data;

		private MaterialPropertyBlock block;

		public static Material Mat
		{
			get
			{
				// Rebuilt from native code (token 0x06000843, RVA 0x2F95B8C)
				if (GrahamVRMonsterSoak.mat == null) {
					GrahamVRMonsterSoak.mat = UnityEngine.Resources.Load<Material>("Gore/MonsterBloodSoak");
				}
				return GrahamVRMonsterSoak.mat;
			}
		}

		public void Cover(SkinnedMeshRenderer src)
		{
			// Rebuilt from native code (token 0x06000844, RVA 0x2F95C9C)
			if (src == null || Mat == null || sources.Contains(src)) return;
			var go = new GameObject("Blood Soak") { layer = src.gameObject.layer };
			go.transform.SetParent(src.transform, false);
			var cover = go.AddComponent<SkinnedMeshRenderer>();
			cover.sharedMesh = src.sharedMesh;
			cover.bones = src.bones;
			cover.rootBone = src.rootBone;
			cover.localBounds = src.localBounds;
			cover.updateWhenOffscreen = true;
			cover.quality = src.quality;
			var mats = new Material[Mathf.Max(src.sharedMesh.subMeshCount, 1)];
			for (var i = 0; i < mats.Length; i++) {
				mats[i] = Mat;
			}
			cover.sharedMaterials = mats;
			cover.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			cover.receiveShadows = false;
			cover.enabled = false;
			sources.Add(src);
			covers.Add(cover);
		}

		public void Bleed(Transform at, float radius)
		{
			// Rebuilt from native code (token 0x06000845, RVA 0x2F96110)
			if (at != null) {
				if (!(wounds.Count < 16)) {
					wounds.RemoveAt(0);
				}
				var list = wounds;
				var wound = new Wound { at = at, radius = radius, born = Time.time, scale0 = System.Math.Max(at.lossyScale.x, 1e-05f) };
				list.Add(wound);
			}
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000846, RVA 0x2F962E0)
			for (var i = wounds.Count - 1; i >= 0; i--) {
				if (wounds[i].at == null) {
					wounds.RemoveAt(i);
				}
			}
			var count = wounds.Count;
			for (var i = 0; i < covers.Count; i++) {
				if (covers[i] == null) continue;
				var on = count >= 1 && sources[i] != null && sources[i].enabled && sources[i].gameObject.activeInHierarchy;
				if (on != covers[i].enabled) {
					covers[i].enabled = on;
				}
			}
			if (count < 1) return;
			for (var i = 0; i < Max; i++) {
				if (i >= wounds.Count) {
					data[i] = Vector4.zero;
					continue;
				}
				var w = wounds[i];
				var age = Time.time - w.born;
				var scale = w.at.lossyScale;
				var p = w.at.position;
				data[i] = new Vector4(p.x, p.y, p.z, Mathf.SmoothStep(0.3f, 1f, age / 5f) * w.radius * Mathf.Clamp01(scale.x / w.scale0));
			}
			if (block == null) {
				block = new MaterialPropertyBlock();
			}
			block.SetVectorArray(SoakP, data);
			foreach (var c in covers) {
				if (c == null || !c.enabled) continue;
				c.SetPropertyBlock(block);
			}
		}

		public GrahamVRMonsterSoak()
		{
			// Rebuilt from native code (token 0x06000847, RVA 0x2F968DC)
			wounds = new List<Wound>();
			sources = new List<SkinnedMeshRenderer>();
			covers = new List<SkinnedMeshRenderer>();
			data = new Vector4[16];
		}

		static GrahamVRMonsterSoak()
		{
			// Rebuilt from native code (token 0x06000848, RVA 0x2F96A0C)
			GrahamVRMonsterSoak.SoakP = Shader.PropertyToID("_SoakP");
		}
	}
}
